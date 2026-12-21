namespace Hills
{
    public enum Study { Practice, Milling, Sawing, Smoking, Nursery, Handcarts, Metalworking, Joinery, Hospitality }

    public partial class Town
    {
        public Study Topic;
        public int QueuedStudy=-1;

        StudyRules Studies => new StudyRules(StudyProgress);
        public bool CanStudy(Study topic) => Studies.CanStudy(topic);

        public bool CanQueue(Study next) => Scholar>=0 && Studies.Follows(Topic,next);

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
            if(StudyProgress?.Length!=StudyRules.Count || !CanStudy(Topic)) return false;
            for(int i=0;i<StudyProgress.Length;i++)
                if(StudyProgress[i]<0 || StudyProgress[i]>StudyCost((Study)i) ||
                    (StudyProgress[i]>0 && (!HallReady || !CanStudy((Study)i)))) return false;
            if(QueuedStudy != -1 && (!HallReady || Learned(Topic) || !Studies.Follows(Topic,(Study)QueuedStudy))) return false;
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
