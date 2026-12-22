namespace Hills
{
    public enum Study { Practice, Milling, Sawing, Smoking, Nursery, Handcarts, Metalworking, Joinery, Hospitality, Rivercraft }
    public enum RegionalCraft { None, Stonecutters, Millwrights }

    public partial class Town
    {
        public RegionalCraft RiverCraft;
        public int CraftDay;

        public bool AdoptCraft(RegionalCraft craft)
        {
            if(craft is not (RegionalCraft.Stonecutters or RegionalCraft.Millwrights) || RiverCraft==craft ||
                !Learned(Study.Rivercraft) || CraftDay>=Day) return false;
            RiverCraft=craft;
            CraftDay=Day;
            return true;
        }

        int CraftTicks(RegionalCraft craft,int ticks) => RiverCraft==craft ? (ticks+1)/2 : ticks;

        public Study Topic;
        public int QueuedStudy=-1;

        StudyRules Studies => new StudyRules(StudyProgress);
        bool HasDiscovery(Study topic) => topic!=Study.Rivercraft || RiverSource>=0;
        public bool CanStudy(Study topic) => HasDiscovery(topic) && Studies.CanStudy(topic);

        public bool CanQueue(Study next) => Scholar>=0 && HasDiscovery(next) && Studies.Follows(Topic,next);

        public bool QueueStudy(Study next)
        {
            if(!CanQueue(next)) return false;
            QueuedStudy=(int)next;
            return true;
        }

        public int[] StudyProgress=new int[StudyRules.Count];
        // Derive the assignment from the worker. Taking control interrupts work,
        // and a neighbour moving away cannot leave a stale worker index.
        public int Scholar => Workers.FindIndex(w=>w.Task==Work.Studying);
        public int SchoolIndex => Sites.FindIndex(s=>s.Kind==Kind.School);
        public bool ScholarPresent
        {
            get
            {
                int index=Scholar;
                if(index<0) return false;
                Worker w=Workers[index];
                Site school=Sites[w.SiteIndex];
                return school.Complete && !school.Suspended && w.X==school.GateX && w.Z==school.GateZ;
            }
        }

        public static Study? RequiredStudy(Kind kind) => kind switch
        {
            Kind.Fishery => Study.Practice,
            Kind.Carpenter => Study.Joinery,
            Kind.HaulingPost => Study.Handcarts,
            Kind.Tavern => Study.Hospitality,
            Kind.Forester => Study.Nursery,
            Kind.Warehouse => Study.Sawing,
            Kind.Kiln or Kind.Blacksmith => Study.Metalworking,
            _ => null
        };

        public bool Unlocked(Kind kind) => RequiredStudy(kind) is not Study required || Learned(required);

        public int StudyCost(Study topic) => StudyRules.Cost(topic);
        public int StudyTicks(Study topic) => StudyProgress[(int)topic];
        public bool Learned(Study topic) => Studies.Learned(topic);

        public Study? NextRiverStudy
        {
            get
            {
                if(Learned(Study.Rivercraft)) return null;
                var next=Study.Rivercraft;
                while(StudyRules.Prerequisite(next) is Study prior && !Learned(prior)) next=prior;
                return next;
            }
        }

        public int RemainingStudy(Study topic)
        {
            int ticks=0;
            for(Study? next=topic;next.HasValue;next=StudyRules.Prerequisite(next.Value))
                ticks+=StudyCost(next.Value)-StudyTicks(next.Value);
            return ticks;
        }

        public bool StartStudy(Study topic)
        {
            if(!HallReady || !CanStudy(topic) || Learned(topic)) return false;
            int school=SchoolIndex;
            if(school<0 || !Sites[school].Complete || Sites[school].Suspended) return false;
            int index=Scholar;
            if(index<0) index=Workers.FindIndex(w=>w.Task==Work.Idle && !w.Adventurer);
            if(index<0) return false;
            if(topic!=Topic) QueuedStudy=-1;
            Topic=topic;
            Workers[index].Task=Work.Studying;
            Workers[index].SiteIndex=school;
            Workers[index].Revision=-1;
            Workers[index].Status=ScholarPresent ? "Studying" : "Walking to school";
            return true;
        }

        public void PauseStudy()
        {
            int index=Scholar;
            if(index>=0) Workers[index].GoHome();
        }

        public bool ValidStudy()
        {
            if(RiverSource!=-1 && (!BeyondRiver(RiverSource) || Bridges.Count==0 ||
                !Known(Places[RiverSource].X,Places[RiverSource].Z))) return false;
            if(StudyProgress?.Length!=StudyRules.Count || !CanStudy(Topic)) return false;
            for(int i=0;i<StudyProgress.Length;i++)
                if(StudyProgress[i]<0 || StudyProgress[i]>StudyCost((Study)i) ||
                    (StudyProgress[i]>0 && (!HallReady || !CanStudy((Study)i)))) return false;
            if(QueuedStudy != -1 && (!HallReady || Learned(Topic) || !HasDiscovery((Study)QueuedStudy) || !Studies.Follows(Topic,(Study)QueuedStudy))) return false;
            if((uint)RiverCraft>(uint)RegionalCraft.Millwrights || CraftDay<0 || CraftDay>Day ||
                (RiverCraft==RegionalCraft.None ? CraftDay!=0 : CraftDay==0 || !Learned(Study.Rivercraft))) return false;
            if(SmokedFish<0 || (SmokedFish>0 && !Learned(Study.Smoking))) return false;
            foreach(var carrier in Workers)
                if(carrier.CartLog && (!Learned(Study.Handcarts) || carrier.Cargo!=Good.Log ||
                    carrier.CarriesSeed || (carrier.Task!=Work.HaulLog && carrier.Task!=Work.Back))) return false;
            int school=SchoolIndex;
            if(Sites.Exists(s=>!Unlocked(s.Kind)) || (school>=0 &&
                Sites.FindIndex(school+1,s=>s.Kind==Kind.School)>=0)) return false;
            int scholar=Scholar;
            if(scholar<0) return true;
            Worker w=Workers[scholar];
            return HallReady && !Learned(Topic) && scholar!=Controlled && !w.Adventurer &&
                school>=0 && Sites[school].Complete && !Sites[school].Suspended &&
                w.SiteIndex==school && w.Cargo==Good.None &&
                Workers.FindIndex(scholar+1,other=>other.Task==Work.Studying)<0;
        }
    }
}
