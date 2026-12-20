namespace Hills
{
    public enum Study { Practice, Milling, Sawing }

    public partial class Town
    {
        public Study Topic;
        public int[] StudyProgress=new int[3];
        // Derive the assignment from the worker. Taking control interrupts work,
        // and a neighbour moving away cannot leave a stale worker index.
        public int Scholar => Workers.FindIndex(w=>w.Task==Work.Studying);
        public int StudyCost(Study topic) => topic==Study.Practice ? 400 : 800;
        public int StudyTicks(Study topic) => StudyProgress[(int)topic];
        public bool Learned(Study topic) => StudyTicks(topic)==StudyCost(topic);

        public bool StartStudy(Study topic)
        {
            if(!HallReady || (uint)topic>2 || Learned(topic) ||
                (topic!=Study.Practice && !Learned(Study.Practice))) return false;
            int index=Scholar;
            if(index<0) index=Workers.FindIndex(w=>w.Task==Work.Idle && !w.Adventurer);
            if(index<0) return false;
            Topic=topic;
            Workers[index].Task=Work.Studying;
            Workers[index].Status="Studying at the hall";
            return true;
        }

        public void PauseStudy()
        {
            int index=Scholar;
            if(index<0) return;
            Workers[index].Task=Work.Idle;
            Workers[index].Status="Available";
        }

        public bool ValidStudy()
        {
            if((uint)Topic>2 || StudyProgress?.Length!=3) return false;
            for(int i=0;i<StudyProgress.Length;i++)
                if(StudyProgress[i]<0 || StudyProgress[i]>StudyCost((Study)i) ||
                    (StudyProgress[i]>0 && !HallReady)) return false;
            if(!Learned(Study.Practice) && (Topic!=Study.Practice ||
                StudyTicks(Study.Milling)>0 || StudyTicks(Study.Sawing)>0)) return false;
            int scholar=Scholar;
            if(scholar<0) return true;
            Worker w=Workers[scholar];
            return HallReady && !Learned(Topic) && scholar!=Controlled && !w.Adventurer &&
                w.SiteIndex==-1 && w.Cargo==Good.None && w.X==0 && w.Z==1 &&
                Workers.FindIndex(scholar+1,other=>other.Task==Work.Studying)<0;
        }
    }
}
