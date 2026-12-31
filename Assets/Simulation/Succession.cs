namespace Hills
{
    public partial class Worker
    {
        public int RetirementDay, InheritedDay;
        public int Successor, Predecessor; // Roster faces plus one survive departures.
        public bool Retired => RetirementDay!=0;
        internal bool OffDuty => Task is Work.Idle or Work.Rest or Work.Sleeping;
    }

    public partial class Town
    {
        int ActiveAdults
        {
            get
            {
                int count=Adults;
                foreach(var w in Workers) if(w.Retired) count--;
                return count;
            }
        }

        public string SuccessorName(Worker w) => w.Successor==0 ? "" : ResidentName(w.Successor-1);
        public string PredecessorName(Worker w) => w.Predecessor==0 ? "" : ResidentName(w.Predecessor-1);

        public string HandoverIssue(Worker elder,Worker next)
        {
            if(elder==null || elder.BuilderSlot==0 || Builder(elder.BuilderSlot)!=elder || elder.Retired)
                return "Choose a named builder.";
            if(Day-elder.AdultSince<SeasonDays) return $"Ready on day {elder.AdultSince+SeasonDays}.";
            if(Workers.IndexOf(elder)==Steward) return "Choose another mayor first.";
            int available=WorkingPopulation;
            foreach(var w in Workers)
                if(!w.Adventurer && (AwayFromVillage(w) || w.Task==Work.Studying)) available--;
            if(available<3) return "Keep two workers on duty.";
            if(Haulers>WorkingPopulation-2) return "Release a hauling post first.";
            int index=Workers.IndexOf(next);
            if(index<0 || next==elder || next.FirstBuildDay==0 || next.Predecessor!=0 || next.Retired) return "Choose a local who grew up and built here.";
            if(!CanStaffHut(index)) return "Release the successor from other duties.";
            if(HomeOf(elder)==null || HomeOf(next)==null) return "Both builders need beds.";
            if(!elder.OffDuty || !next.OffDuty) return "Wait for both builders to finish work.";
            return "";
        }

        public bool RetireBuilder(Worker elder,Worker next)
        {
            if(HandoverIssue(elder,next)!="") return false;
            next.BuilderSlot=elder.BuilderSlot;
            elder.BuilderSlot=0;
            elder.RetirementDay=Day;
            elder.Successor=next.Face+1;
            next.Predecessor=elder.Face+1;
            next.InheritedDay=Day;
            if(elder.Task==Work.Idle) elder.GoHome();
            return true;
        }

        bool ValidSuccession(Worker w)
        {
            // Faces may be reused after departure. Only cross-check overlapping lives.
            if(w.Predecessor!=0)
            {
                if(w.FirstBuildDay==0 || !InRoster(w.Predecessor-1) || w.Predecessor==w.Face+1 ||
                    w.InheritedDay<w.FirstBuildDay || w.InheritedDay>Day) return false;
                foreach(var elder in Workers)
                    if(elder.Face+1==w.Predecessor && elder.AdultSince<=w.InheritedDay &&
                        (elder.Successor!=w.Face+1 || elder.RetirementDay!=w.InheritedDay)) return false;
            }
            else if(w.InheritedDay!=0) return false;
            if(!w.Retired) return w.Successor==0 && w.Task!=Work.Retired;
            foreach(var next in Workers)
                if(next.Face+1==w.Successor && next.AdultSince<=w.RetirementDay &&
                    (next.Predecessor!=w.Face+1 || next.InheritedDay!=w.RetirementDay)) return false;
            return !w.Adventurer && SquareOpen && w.RetirementDay>=w.InheritedDay &&
                w.RetirementDay-w.AdultSince>=SeasonDays &&
                w.RetirementDay<=Day && InRoster(w.Successor-1) && w.Successor!=w.Face+1 &&
                w.BuilderSlot==0 && w.HaulSlot==0 && !HasHut(w) && w.Cargo==Good.None &&
                (Steward<0 || Workers[Steward]!=w) && (Controlled<0 || Workers[Controlled]!=w) &&
                (w.Task is Work.Rest or Work.Sleeping || w.Task==Work.Retired && w.SiteIndex==-1);
        }
    }
}
