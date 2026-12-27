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
            else if(Hour>=8 && Hour<16 && DayTick%(2*HalfHour)==60)
                FindWildBerries(scheduler);
        }

        static void SendToOuting(Worker w,Work task,int x,int z,int duration,string status)
        {
            w.Task=task;
            w.PickupX=x;
            w.PickupZ=z;
            w.Timer=duration;
            w.Revision=-1;
            w.Status=status;
        }

        void JoinOuting(WorkerScheduler scheduler)
        {
            Worker host=null, guest=null;
            foreach(var w in Workers)
            {
                if(w.Task is Work.Bonfire or Work.Square or Work.Recreation)
                {
                    if(host!=null) return;
                    host=w;
                }
                else if(guest==null && FreeForWalk(w,scheduler)) guest=w;
            }
            if(host==null || guest==null) return;
            int x=host.PickupX,z=host.PickupZ;
            int walk=Route(Cell(HomeX,HomeZ),Cell(x,z),null);
            int remaining=Math.Min(SupperTick-DayTick,host.Timer)-walk;
            if(walk>=0 && remaining>=ConversationTicks)
                SendToOuting(guest,host.Task,x,z,remaining,"Joining "+host.Name);
        }

        bool StartOuting(WorkerScheduler scheduler,bool games)
        {
            // Keep the founding pair available for Runa’s explicit Lantern invitation.
            if(Adults<=2 && InvitedDay==Day && AtInn) return false;
            if(Workers.Exists(w=>w.Task is Work.Bonfire or Work.Square or Work.Recreation)) return false;
            Worker first=null, second=null;
            for(int i=0;i<Adults;i++)
            {
                var w=Workers[(i+Day+(games ? 2 : 0))%Adults];
                if(!FreeForWalk(w,scheduler)) continue;
                if(first==null) first=w;
                else { second=w; break; }
            }
            if(first==null) return false;
            int end=games ? GamesStart+FunTime*HalfHour : GamesStart;
            bool TryPlace(Work task,int x,int z,string place)
            {
                int walk=Route(Cell(HomeX,HomeZ),Cell(x,z),null);
                if(walk<0 || DayTick+walk>=SupperTick) return false;
                string status="Walking to the "+place;
                SendToOuting(first,task,x,z,end-DayTick,status);
                if(second!=null) SendToOuting(second,task,x,z,end-DayTick,status);
                return true;
            }
            if(games)
            {
                foreach(var site in Sites)
                    if(site.Kind==Kind.Tavern && site.Complete && !site.Suspended &&
                        TryPlace(Work.Recreation,site.GateX,site.GateZ,"tavern")) return true;
                if(SquareOpen && TryPlace(Work.Square,SquareX,SquareZ,"square")) return true;
            }
            return BonfireOpen && TryPlace(Work.Bonfire,BonfireX,BonfireZ,"bonfire") ||
                SquareOpen && TryPlace(Work.Square,SquareX,SquareZ,"square") ||
                InnGuest==null && TryPlace(Work.Recreation,InnX,InnZ+1,"Lantern Inn");
        }

        void Recreation(Worker w)
        {
            int x=w.PickupX,z=w.PickupZ;
            bool inn=x==InnX && z==InnZ+1;
            if(DayTick>=SupperTick || !inn && !Sites.Exists(s=>s.Kind==Kind.Tavern && s.Complete &&
                !s.Suspended && s.GateX==x && s.GateZ==z)) { w.GoHome(); return; }
            if(!Walk(w,x,z)) return;
            w.Status=inn ? "Chatting outside the Lantern Inn" : "Playing dice at the tavern";
            if(--w.Timer<=0) w.GoHome();
        }

        void FindWildBerries(WorkerScheduler scheduler)
        {
            // Supplement the kitchen, leaving large reserves to staffed huts.
            int room=Math.Min(4,Villagers/2)-Berries;
            foreach(var w in Workers) if(w.Basket || w.Task==Work.WildBerries) room--;
            if(room<=0) return;
            foreach(var tree in Trees)
            {
                int x=Parent(tree.GX),z=Parent(tree.GZ);
                if(!tree.Ripe || tree.Tended || !Known(x,z) || Math.Abs(x-HomeX)+Math.Abs(z-HomeZ)>14 ||
                    Claimed(x,z) || Workers.Exists(w=>w.Task==Work.WildBerries && w.PickupX==x && w.PickupZ==z) ||
                    Route(Cell(HomeX,HomeZ),Cell(x,z),null)<0) continue;
                for(int i=0;i<Adults;i++)
                {
                    var w=Workers[(i+Day)%Adults];
                    if(!FreeForWalk(w,scheduler)) continue;
                    w.Task=Work.WildBerries;
                    w.PickupX=x;
                    w.PickupZ=z;
                    w.Timer=60;
                    w.Revision=-1;
                    w.Status="Looking for wild berries";
                    if(--room==0) return;
                    break;
                }
            }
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
