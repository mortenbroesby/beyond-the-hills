using System;
using System.Collections.Generic;

namespace Hills
{
    public partial class Site
    {
        public bool Adapter;
    }

    public partial class Worker
    {
        public bool Stonecutting;
    }

    public partial class Town
    {
        // Keep the connection through a pause or an empty rack. A nearer machine
        // changes the route, but a tie keeps the first one placed.
        YardMachine SteamLink(Machine kind,int x,int z,YardMachine preview)
        {
            int best=LeadRange*LeadRange+1;
            YardMachine nearest=null;
            void Consider(YardMachine m)
            {
                if(m.Kind!=kind) return;
                int distance=(m.X-x)*(m.X-x)+(m.Z-z)*(m.Z-z);
                if(distance>=best) return;
                best=distance;
                nearest=m;
            }
            foreach(var m in Machines) Consider(m);
            if(preview!=null) Consider(preview);
            return nearest;
        }

        public YardMachine BoilerFor(YardMachine converter,YardMachine preview=null) =>
            converter?.Kind is Machine.Engine or Machine.Dynamo ?
                SteamLink(Machine.Boiler,converter.X,converter.Z,preview) : null;

        public static bool SupportsAdapter(Kind kind) =>
            kind is Kind.Sawmill or Kind.Quarry or Kind.Windmill or Kind.Bakery or Kind.Blacksmith or Kind.Carpenter;

        public YardMachine EngineFor(Site site,YardMachine preview=null) =>
            site!=null && SupportsAdapter(site.Kind) ?
                SteamLink(Machine.Engine,site.X,site.Z,preview) : null;

        public string AdapterIssue(Site s,bool remove)
        {
            if(!HallReady || s==null || !SupportsAdapter(s.Kind) || !s.Complete || !Sites.Contains(s))
                return "Select a finished workshop";
            if(s.Adapter!=remove) return remove ? "No adapter fitted" : "Adapter already fitted";
            if(remove)
            {
                if(Gears==int.MaxValue) return "Make room in public stores";
                int index=Sites.IndexOf(s);
                foreach(var w in Workers)
                    if(w.SiteIndex==index && w.Task is Work.Processing or Work.Joinery or Work.Fire) return "Finish the batch first";
                return null;
            }
            if(s.DistrictKit) return "Already using district equipment";
            if(s.Motor || s.Feeder) return "Recover the motor first";
            return Gears<1 ? "Carve 1 gear at the hall" : null;
        }

        public bool ChangeAdapter(Site s,bool remove)
        {
            if(AdapterIssue(s,remove)!=null) return false;
            s.Adapter=!remove;
            Gears+=remove ? 1 : -1;
            MapRevision++;
            return true;
        }

        public bool SteamRunning(YardMachine m) => MachineRunning(m);

        public bool AdapterRunning(Site s)
        {
            AllocatePower();
            return AdapterPowered(s);
        }

        public bool AdapterPowered(Site s) => drivenSites!=null && drivenSites.Contains(s);

        [NonSerialized] HashSet<Site> drivenSites;
        [NonSerialized] Dictionary<YardMachine,int> steamDraw;
        [NonSerialized] List<(YardMachine boiler,YardMachine dynamo,int group)> dynamos;

        int SteamLeft(YardMachine boiler)
        {
            steamDraw.TryGetValue(boiler,out int used);
            return Math.Min(boiler.Twin ? 2*DeviceRate : DeviceRate,boiler.Fuel+boiler.Logs*LogEnergy)-used;
        }

        void DrawSteam(YardMachine boiler,YardMachine converter,int draw)
        {
            steamDraw.TryGetValue(boiler,out int used);
            steamDraw[boiler]=used+draw;
            powered.Add(boiler);
            powered.Add(converter);
        }

        // First reserve local shaft work, including in villages without poles.
        void StartSteam()
        {
            drivenSites??=new();
            steamDraw??=new();
            dynamos??=new();
            drivenSites.Clear();
            steamDraw.Clear();
            dynamos.Clear();
            if(Machines.Count==0) return;
            foreach(var w in Workers)
            {
                if(w.Stonecutting || w.Timer<=1 || (uint)w.SiteIndex>=Sites.Count) continue;
                var s=Sites[w.SiteIndex];
                if(!s.Adapter || s.Suspended || s.Motor || s.Feeder || s.DistrictKit) continue;
                // Fire and Joinery include the trip to the gate. Neither that
                // trip nor collecting the completed bar uses the drive.
                if(s.Kind is Kind.Blacksmith or Kind.Carpenter)
                {
                    if(w.X!=s.GateX || w.Z!=s.GateZ || w.Steps!=0) continue;
                    if(s.Kind==Kind.Carpenter ? w.Task!=Work.Joinery :
                        w.Task!=Work.Fire || w.Metal!=MetalLoad.Charge) continue;
                }
                else if(w.Task!=Work.Processing) continue;
                if(s.Kind==Kind.Sawmill && (w.SawBoost==0 || s.Logs==0)) continue;
                var engine=EngineFor(s);
                var boiler=BoilerFor(engine);
                if(boiler==null || boiler.Suspended || engine.Suspended || SteamLeft(boiler)<10) continue;
                DrawSteam(boiler,engine,10);
                driven.Add(w);
                drivenSites.Add(s);
            }
        }

        // At most one connection per boiler per grid. A second grid may use
        // remaining pressure, but cannot claim the same energy twice.
        void LinkDynamo(YardMachine dynamo,int group)
        {
            var boiler=BoilerFor(dynamo);
            if(boiler==null || boiler.Suspended || SteamLeft(boiler)==0) return;
            foreach(var link in dynamos)
                if(link.boiler==boiler && link.group==group) return;
            dynamos.Add((boiler,dynamo,group));
        }

        bool RequestPower(int group,ref GridFlow local,bool feeder=false,int amount=10)
        {
            local.Demand+=amount;
            int available=feeder ? local.Potential : local.Potential-Math.Max(0,local.Limited-local.ProtectedDraw);
            int need=local.Used+amount-available;
            if(need>0)
            {
                // Commit only complete loads, after wind, eligible batteries
                // and the independent backup generators have been counted.
                int total=0;
                foreach(var link in dynamos)
                    if(link.group==group) total+=SteamLeft(link.boiler);
                if(total<need) return false;
                local.Potential+=need;
                local.StorageDraw+=need;
                foreach(var link in dynamos)
                {
                    if(link.group!=group) continue;
                    int draw=Math.Min(need,SteamLeft(link.boiler));
                    if(draw<=0) continue;
                    DrawSteam(link.boiler,link.dynamo,draw);
                    need-=draw;
                    if(need==0) break;
                }
            }
            if(feeder) local.Essential+=amount;
            local.Used+=amount;
            return true;
        }

        void BurnFuel(YardMachine source,int draw)
        {
            if(source.Fuel<draw)
            {
                source.Fuel+=LogEnergy;
                source.Logs--;
                Today.Consume(Good.Log);
            }
            source.Fuel-=draw;
        }
    }
}
