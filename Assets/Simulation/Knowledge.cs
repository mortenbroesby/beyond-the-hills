namespace Hills
{
    public enum Study { Practice, Milling, Sawing }

    public partial class Town
    {
        public Study Topic;
        public int QueuedStudy=-1;

        public bool QueueStudy(Study next)
        {
            if(Scholar<0 || (uint)next>2 || next==Topic || Learned(next)) return false;
            QueuedStudy=(int)next;
            return true;
        }

        public int[] StudyProgress=new int[3];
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
                return school.Complete && !school.Suspended && w.X==school.X && w.Z==school.Z+1;
            }
        }

        public static Study? RequiredStudy(Kind kind) => kind switch
        {
            Kind.Fishery => Study.Practice,
            Kind.Warehouse => Study.Sawing,
            _ => null
        };

        public bool Unlocked(Kind kind) => RequiredStudy(kind) is not Study required || Learned(required);

        public int StudyCost(Study topic) => topic==Study.Practice ? 400 : 800;
        public int StudyTicks(Study topic) => StudyProgress[(int)topic];
        public bool Learned(Study topic) => StudyTicks(topic)==StudyCost(topic);

        public bool StartStudy(Study topic)
        {
            if(!HallReady || (uint)topic>2 || Learned(topic) ||
                (topic!=Study.Practice && !Learned(Study.Practice))) return false;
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
            if((uint)Topic>2 || StudyProgress?.Length!=3) return false;
            for(int i=0;i<StudyProgress.Length;i++)
                if(StudyProgress[i]<0 || StudyProgress[i]>StudyCost((Study)i) ||
                    (StudyProgress[i]>0 && !HallReady)) return false;
            if(QueuedStudy < -1 || QueuedStudy>2 || (QueuedStudy>=0 &&
                (QueuedStudy==(int)Topic || Learned(Topic) || Learned((Study)QueuedStudy)))) return false;
            if(!Learned(Study.Practice) && (Topic!=Study.Practice ||
                StudyTicks(Study.Milling)>0 || StudyTicks(Study.Sawing)>0)) return false;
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
