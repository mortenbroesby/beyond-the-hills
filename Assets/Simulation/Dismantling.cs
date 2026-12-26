using System;
using System.Collections.Generic;

namespace Hills
{
    // Removed from production immediately. The shell still owns the yard and
    // stores progress independently of the worker currently at its gate.
    [Serializable]
    public sealed class DismantleSite
    {
        public const int Duration=120;
        public int X,Z,Remaining=Duration;
        public int Facing;
        public int GateX => Town.GateX(X,Facing,Kind);
        public int GateZ => Town.GateZ(Z,Facing,Kind);
        public Kind Kind;
        public int Stage => (Remaining+Duration/3-1)/(Duration/3);
    }

    public partial class Town
    {
        public List<DismantleSite> Dismantling=new List<DismantleSite>();
        public long[] RebuildAfter=new long[(int)Kind.Forager+1];
        long VillageTime => (long)Day*DaySeconds*20+DayTick;

        public bool DismantlingAt(int x,int z)
        {
            foreach(var d in Dismantling) if(d.X==x && d.Z==z) return true;
            return false;
        }

        public DismantleSite DismantlingGate(int x,int z)
        {
            foreach(var d in Dismantling) if(d.GateX==x && d.GateZ==z) return d;
            return null;
        }

        void BeginDismantling(Site s)
        {
            RebuildAfter[(int)s.Kind]=VillageTime+DaySeconds*20;
            s.HutFace=s.HarvestFace=-1;
            // Porters heading to this rack are assigned to a different building.
            if(s.Kind==Kind.Woodcutter)
                foreach(var w in Workers)
                    if((w.Task==Work.FetchLog || w.Task==Work.FetchHall || w.Task==Work.FetchFuel) && w.PickupX==s.X && w.PickupZ==s.Z)
                        w.GoHome();
            if(s.Complete) Dismantling.Add(new DismantleSite{Kind=s.Kind,X=s.X,Z=s.Z,Facing=s.Facing});
        }

        static bool Removing(Worker w,DismantleSite d) =>
            w.Task==Work.Dismantle && w.PickupX==d.GateX && w.PickupZ==d.GateZ;

        void ScheduleDismantling()
        {
            foreach(var d in Dismantling)
            {
                if(Workers.Exists(w=>Removing(w,d))) continue;
                var worker=Workers.Find(w=>w.Task==Work.Idle && !HasHut(w)) ??
                    Workers.Find(w=>w.Task==Work.Idle);
                if(worker==null) return;
                worker.Task=Work.Dismantle;
                worker.Status="Walking to dismantle "+d.Kind;
                worker.BorrowedHammer=worker.Gear!=Gear.Hammer && FreeHammers>0;
                if(worker.BorrowedHammer) worker.HammerPickup=Worker.PickupDuration;
                worker.SiteIndex=-1;
                worker.PickupX=d.GateX;
                worker.PickupZ=d.GateZ;
                worker.Timer=d.Remaining;
                worker.Revision=-1;
            }
        }

        void StepDismantling(Worker w)
        {
            if(w.HammerPickup>0) { w.HammerPickup--; return; }
            if(!Walk(w,w.PickupX,w.PickupZ)) return;
            var d=Dismantling.Find(site=>Removing(w,site));
            if(d==null) { w.GoHome(); return; }
            w.Status=d.Stage==3 ? "Removing roof" : d.Stage==2 ? "Taking down walls" : "Clearing foundation";
            w.Timer=--d.Remaining;
            if(d.Remaining>0) return;
            Dismantling.Remove(d);
            MapRevision++;
            w.GoHome();
        }

        public bool ValidDismantling()
        {
            if(Dismantling==null || RebuildAfter?.Length!=(int)Kind.Forager+1) return false;
            foreach(long deadline in RebuildAfter)
                if(deadline<0 || deadline>VillageTime+DaySeconds*20) return false;
            for(int i=0;i<Dismantling.Count;i++)
            {
                var d=Dismantling[i];
                if(d==null || (uint)d.Facing>3 || d.Kind<=Kind.Hall || d.Kind>Kind.Forager ||
                    d.Remaining<1 || d.Remaining>DismantleSite.Duration ||
                    !YardInBounds(d.X,d.Z,d.Kind,d.Facing)) return false;
                var yard=Yard(d.X,d.Z,d.Kind,d.Facing);
                foreach(var s in Sites) if(yard.Overlaps(Yard(s.X,s.Z,s.Kind,s.Facing))) return false;
                for(int j=0;j<i;j++)
                    if(yard.Overlaps(Yard(Dismantling[j].X,Dismantling[j].Z,Dismantling[j].Kind,Dismantling[j].Facing))) return false;
                bool staffed=false;
                foreach(var w in Workers)
                    if(Removing(w,d))
                    {
                        if(staffed || w.Timer!=d.Remaining) return false;
                        staffed=true;
                    }
            }
            foreach(var w in Workers)
                if(w.Task==Work.Dismantle && (w.SiteIndex!=-1 || w.Cargo!=Good.None ||
                    DismantlingGate(w.PickupX,w.PickupZ)==null)) return false;
            return true;
        }
    }
}
