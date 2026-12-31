using System;

namespace Hills
{
    public partial class Town
    {
        static bool AwayFromVillage(Worker w) => Travelling(w) || w.Task is Work.PassWalk or Work.PassHome;

        const int PassVisit=1300, HeadStart=12;
        public int MarkerFace=-1;
        public string PassSigner => MarkerFace<0 ? null : ResidentName(MarkerFace);
        public Worker PassWalker => Workers.Find(w=>w.Task==Work.PassWalk);
        (int x,int z) MarkerSide()
        {
            var end=PassEnd();
            return (end.x-Math.Sign(end.x),end.z);
        }

        bool WalkingTogether()
        {
            foreach(var w in Workers)
            {
                if(w.Task==Work.PassHome && TargetGX==Fine(HomeX) && TargetGZ==Fine(HomeZ)) return true;
                if(w.Task!=Work.PassWalk) continue;
                var end=PassEnd();
                return TargetGX==Fine(end.x) && TargetGZ==Fine(end.z);
            }
            return false;
        }

        public Worker PassGuest()
        {
            if(!NeighboursOpen || !AtHall || !OnFoot || MarkerFace!=-1 || Workers[Player].Gear!=Gear.Hammer ||
                DayTick+PassVisit>=NightTick || Workers.Exists(w=>w.Task is Work.PassWalk or Work.PassHome) ||
                !PassConnected) return null;
            var side=MarkerSide();
            int ticks=Route(Cell(HomeX,HomeZ),Cell(side.x,side.z),null);
            if(ticks<0 || ticks+HeadStart>=PassVisit || DayTick+PassVisit+ticks>=NightTick) return null;
            var scheduler=DispatchRoster();
            foreach(var w in Workers) if(FreeForWalk(w,scheduler)) return w;
            return null;
        }

        public bool BeginPassWalk(Worker guest)
        {
            if(guest==null || PassGuest()!=guest) return false;
            var end=PassEnd();
            if(MoveTo(end.x,end.z)!="") return false;
            guest.Task=Work.PassWalk;
            guest.Status="Walking to Rowan Pass";
            guest.SiteIndex=-1;
            guest.Revision=-1;
            guest.Timer=PassVisit;
            return true;
        }

        public bool EndPassWalk()
        {
            var guest=PassWalker;
            if(guest==null) return false;
            guest.GoHome();
            guest.Task=Work.PassHome;
            guest.Status="Home from Rowan Pass";
            return true;
        }

        void WalkToPass(Worker w)
        {
            if(--w.Timer<=0 || w.Revision!=MapRevision && !PassConnected)
            {
                EndPassWalk();
                return;
            }
            if(w.Timer>=PassVisit-HeadStart) return;
            var side=MarkerSide();
            if(Walk(w,side.x,side.z))
            {
                w.Revision=MapRevision;
                w.Status="At Rowan Pass";
            }
            else if(w.Steps==0 && w.Path.Count==0 && w.Revision==MapRevision) EndPassWalk();
        }

        public bool AtMarkerTogether => AtPass && PassWalker is Worker w && w.Steps==0 &&
            (w.X,w.Z)==MarkerSide();

        public bool SignPass()
        {
            if(!AtMarkerTogether || Workers[Player].Gear!=Gear.Hammer || !PassConnected ||
                MoveTo(HomeX,HomeZ)!="") return false;
            MarkerFace=PassWalker.Face;
            return EndPassWalk();
        }

        internal bool ValidPassWalk()
        {
            if(MarkerFace!=-1 && (!PassOpen || !NeighboursOpen || !InRoster(MarkerFace))) return false;
            bool found=false;
            foreach(var w in Workers)
            {
                if(w.Task is not (Work.PassWalk or Work.PassHome)) continue;
                if(found || !PassOpen || !NeighboursOpen || w.Adventurer || w.Cargo!=Good.None ||
                    w.Steps<0 || w.Steps>0 && w.Cursor>=w.Path.Count ||
                    w.BuilderSlot!=0 || w.HaulSlot!=0 || HasHut(w) || Steward>=0 && Workers[Steward]==w ||
                    w.SiteIndex!=-1 || w.Basket || w.Catch || !w.Freight.Empty ||
                    (w.Task==Work.PassWalk ? MarkerFace!=-1 || w.Timer<1 || w.Timer>PassVisit : w.Timer!=0)) return false;
                found=true;
            }
            return true;
        }
    }
}
