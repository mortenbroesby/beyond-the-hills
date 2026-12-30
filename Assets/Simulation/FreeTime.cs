using System;

namespace Hills
{
    public partial class Town
    {
        // Half-hour increments. Social time leads into 18:00, games follow it.
        const int HalfHour=DaySeconds*20/48, GamesStart=15*2*HalfHour;
        public int PreferredSocialTime=2, PreferredFunTime=1, SocialDay, FunDay;
        public bool MayorSavingFood => Steward>=0 && CoveredAtNextSupper()<Villagers;
        public int SocialTime => Steward<0 ? PreferredSocialTime : MayorSavingFood ? 1 : 2;
        public int FunTime => Steward<0 ? PreferredFunTime : MayorSavingFood ? 0 : 1;

        public bool SetFreeTime(bool social,int halfHours)
        {
            if(!NeighboursOpen || Steward>=0 || (uint)halfHours>4) return false;
            if(social) PreferredSocialTime=halfHours;
            else PreferredFunTime=halfHours;
            return true;
        }

        void FreeTime(WorkerScheduler scheduler)
        {
            if(!NeighboursOpen || DayTick%20!=0) return;
            foreach(var w in Workers)
                if(w.Task==Work.Idle && !w.Adventurer && (w.X!=HomeX || w.Z!=HomeZ)) w.GoHome();
            if(DayTick>=SupperTick) return;
            if(DayTick>=GamesStart-4*HalfHour && (SocialDay==Day || FunDay==Day))
                JoinOuting(scheduler);
            if(DayTick>=GamesStart)
            {
                if(FunDay!=Day && DayTick<GamesStart+FunTime*HalfHour && StartOuting(scheduler,true)) FunDay=Day;
            }
            else if(DayTick>=GamesStart-SocialTime*HalfHour)
            {
                if(SocialDay!=Day && StartOuting(scheduler,false)) SocialDay=Day;
            }
        }

        static void SendToOuting(Worker w,Work task,int x,int z,int duration,string status)
        {
            w.Task=task;
            w.TimedOuting=true;
            w.PickupX=x;
            w.PickupZ=z;
            w.Timer=duration;
            w.Revision=-1;
            w.Status=status;
        }

        Worker OutingCompanion(Worker lead,WorkerScheduler scheduler,int start)
        {
            // Keep the first free candidate on equal terms. A single meeting is an acquaintance.
            Worker choice=null;
            int best=1;
            for(int i=0;i<Adults;i++)
            {
                var other=Workers[(start+i)%Adults];
                if(other==lead || !FreeForWalk(other,scheduler)) continue;
                var days=Meetings(lead,other);
                if(choice==null || days>best) choice=other;
                if(days>best) best=days;
            }
            return choice;
        }

        void JoinOuting(WorkerScheduler scheduler)
        {
            Worker host=null;
            foreach(var w in Workers)
                if(w.TimedOuting)
                {
                    if(host!=null) return;
                    host=w;
                }
            if(host==null) return;
            var guest=OutingCompanion(host,scheduler,0);
            if(guest==null) return;
            int x=host.PickupX,z=host.PickupZ;
            int walk=Route(Cell(HomeX,HomeZ),Cell(x,z),null);
            if(walk>=0 && host.Timer-walk>=ConversationTicks)
                SendToOuting(guest,host.Task,x,z,host.Timer,"Joining "+host.Name);
        }

        bool StartOuting(WorkerScheduler scheduler,bool games)
        {
            // Keep the founding pair available for Runa’s explicit Lantern invitation.
            if(Adults<=2 && InvitedDay==Day && AtInn) return false;
            if(Workers.Exists(w=>w.Task is Work.Bonfire or Work.Square or Work.Recreation)) return false;
            Worker first=null;
            int start=(Day+(games ? 2 : 0))%Adults;
            for(int i=0;i<Adults;i++)
            {
                var w=Workers[(i+start)%Adults];
                if(!FreeForWalk(w,scheduler)) continue;
                first=w;
                break;
            }
            if(first==null) return false;
            var second=OutingCompanion(first,scheduler,start);
            int end=games ? GamesStart+FunTime*HalfHour : GamesStart;
            bool TryPlace(Work task,int x,int z,string place,int stay=0)
            {
                int walk=Route(Cell(HomeX,HomeZ),Cell(x,z),null);
                if(walk<0 || DayTick+walk+stay>=end) return false;
                string status="Walking to the "+place;
                SendToOuting(first,task,x,z,end-DayTick,status);
                if(second!=null) SendToOuting(second,task,x,z,end-DayTick,status);
                return true;
            }
            bool lantern=InnGuest==null && Known(InnX,InnZ+1);
            // On odd days try the saunas first, rotating among open decks.
            // On even days keep the other social destinations first.
            bool TrySauna()
            {
                static bool Open(Site s) => s.Kind==Kind.Sauna && s.Complete && !s.Suspended;
                int count=0;
                foreach(var s in Sites) if(Open(s)) count++;
                if(count==0) return false;
                int skip=(Day/2)%count, startAt=0;
                while(skip>0) if(Open(Sites[startAt++])) skip--;
                for(int n=0;n<Sites.Count;n++)
                {
                    var s=Sites[(startAt+n)%Sites.Count];
                    if(Open(s) && TryPlace(Work.Recreation,s.GateX,s.GateZ,"sauna",ConversationTicks)) return true;
                }
                return false;
            }
            if(!games && Day%2!=0 && TrySauna()) return true;
            if(!games && WeatherToday==Weather.Rain && lantern &&
                TryPlace(Work.Recreation,InnX,InnZ+1,"Lantern Inn",ConversationTicks)) return true;
            if(games)
            {
                foreach(var site in Sites)
                    if(site.Kind==Kind.Tavern && site.Complete && !site.Suspended &&
                        TryPlace(Work.Recreation,site.GateX,site.GateZ,"tavern")) return true;
                if(SquareOpen && TryPlace(Work.Square,SquareX,SquareZ,"square")) return true;
            }
            return BonfireOpen && TryPlace(Work.Bonfire,BonfireX,BonfireZ,"bonfire") ||
                SquareOpen && TryPlace(Work.Square,SquareX,SquareZ,"square") ||
                lantern && TryPlace(Work.Recreation,InnX,InnZ+1,"Lantern Inn") ||
                !games && Day%2==0 && TrySauna();
        }

        static bool SaunaTrip(Worker w,Site s) => s.Kind==Kind.Sauna && w.Task==Work.Recreation &&
            w.PickupX==s.GateX && w.PickupZ==s.GateZ;

        public int SaunaSeat(Worker w,Site s)
        {
            if(!s.Complete || s.Suspended || !SaunaTrip(w,s) || w.Steps!=0 || w.X!=s.GateX || w.Z!=s.GateZ) return -1;
            int seat=0;
            foreach(var neighbour in Workers)
            {
                if(neighbour==w) return seat;
                if(SaunaTrip(neighbour,s)) seat++;
            }
            return -1;
        }

        void Recreation(Worker w)
        {
            int x=w.PickupX,z=w.PickupZ;
            bool inn=x==InnX && z==InnZ+1;
            Site venue=null;
            if(!inn)
                foreach(var s in Sites)
                    if(s.Kind is Kind.Tavern or Kind.Sauna && s.Complete && !s.Suspended && s.GateX==x && s.GateZ==z)
                    { venue=s; break; }
            if(DayTick>=SupperTick || !inn && venue==null) { w.GoHome(); return; }
            if(Walk(w,x,z)) w.Status=inn ? "Chatting outside the Lantern Inn" :
                venue.Kind==Kind.Sauna ? "Relaxing at the sauna" : "Playing dice at the tavern";
            if(--w.Timer<=0) w.GoHome();
        }

        // Send one neighbour each second. Finish before the earliest evening outing.
        void Provision(WorkerScheduler scheduler)
        {
            if(!NeighboursOpen || DayTick%20!=0 || Hour<7 || Hour>=15) return;
            for(int i=0;i<Adults;i++)
            {
                var w=Workers[(i+Day+DayTick/20)%Adults];
                if(!FreeForWalk(w,scheduler)) continue;
                if(SendHarvester(w) || SendPicker(w)) return;
                if(Fish+SmokedFish<Math.Min(4,(Villagers+1)/2) &&
                    !Workers.Exists(other=>other.Catch || other.Task==Work.Fishing) &&
                    !Sites.Exists(s=>s.Kind==Kind.Fishery && s.Complete && !s.Suspended && s.HutFace>=0) &&
                    Shore(HomeX,HomeZ,18,out int x,out int z) && TravelTime(HomeX,HomeZ,x,z)>=0)
                    StartCast(w,-1,x,z);
                return;
            }
        }

        bool ReadyForKitchen(Plot p) => p!=null && p.Communal && p.Ripe &&
            !(HasTarget && TargetGX==p.GX && TargetGZ==p.GZ);

        bool SendHarvester(Worker w)
        {
            if(Roots>=Villagers || Workers.Exists(other=>other.Task==Work.KitchenHarvest || other.Produce!=Crop.None)) return false;
            foreach(var p in Plots)
            {
                if(!ReadyForKitchen(p)) continue;
                int x=Parent(p.GX),z=Parent(p.GZ);
                if(!Known(x,z) || TravelTime(HomeX,HomeZ,x,z)<0) continue;
                w.Task=Work.KitchenHarvest;
                w.PickupX=p.GX;
                w.PickupZ=p.GZ;
                w.Timer=40;
                w.Revision=-1;
                w.Status="Harvesting "+p.Crop;
                return true;
            }
            return false;
        }

        void PickRoots(Worker w)
        {
            var p=PlotAt(w.PickupX,w.PickupZ);
            if(!ReadyForKitchen(p)) { w.GoHome(); return; }
            if(!Walk(w,Parent(p.GX),Parent(p.GZ)))
            {
                if(w.Steps==0 && w.Path.Count==0 && w.Revision==MapRevision) w.GoHome();
                return;
            }
            if(--w.Timer>0) return;
            Plots.Remove(p);
            w.Produce=p.Crop;
            w.GoHome();
            w.Status="Bringing "+p.Crop+" home";
        }

        bool SendPicker(Worker w)
        {
            if(Berries>=Math.Min(4,Villagers/2) || Workers.Exists(other=>other.Basket || other.Task==Work.WildBerries)) return false;
            foreach(var tree in Trees)
            {
                int x=Parent(tree.GX),z=Parent(tree.GZ);
                if(tree.Species is WoodOrder.Apple or WoodOrder.Oak or WoodOrder.Pine || !tree.Ripe || tree.Tended ||
                    !Known(x,z) || Math.Abs(x-HomeX)+Math.Abs(z-HomeZ)>14 || Claimed(x,z) ||
                    Route(Cell(HomeX,HomeZ),Cell(x,z),null)<0) continue;
                w.Task=Work.WildBerries;
                w.PickupX=x;
                w.PickupZ=z;
                w.Timer=60;
                w.Revision=-1;
                w.Status="Looking for wild berries";
                return true;
            }
            return false;
        }

        void PickWildBerries(Worker w)
        {
            int x=w.PickupX,z=w.PickupZ;
            if(Claimed(x,z) || !Trees.Exists(t=>t.Ripe && !t.Tended && Parent(t.GX)==x && Parent(t.GZ)==z))
            { w.GoHome(); return; }
            if(!Walk(w,x,z))
            {
                if(w.Steps==0 && w.Path.Count==0 && w.Revision==MapRevision) w.GoHome();
                return;
            }
            w.Status="Picking wild berries";
            if(--w.Timer>0) return;
            w.Basket=true;
            w.GoHome();
        }
    }
}
