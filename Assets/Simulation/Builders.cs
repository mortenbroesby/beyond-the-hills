namespace Hills
{
    public partial class Worker
    {
        public int BuilderSlot;
    }

    public partial class Town
    {
        // Zero retains the automatic labour pool. Site limits always apply.
        public int BuilderLimit;
        public int BuilderPositions => BuilderLimit==0 ? 3 : BuilderLimit;

        public Worker Builder(int slot)
        {
            if(slot<1 || slot>BuilderPositions) return null;
            foreach(var w in Workers) if(w.BuilderSlot==slot) return w;
            return null;
        }

        public bool SetBuilderLimit(int limit)
        {
            if(limit<0 || limit>3) return false;
            BuilderLimit=limit;
            foreach(var w in Workers) if(w.BuilderSlot>BuilderPositions) w.BuilderSlot=0;
            return true;
        }

        public bool AssignBuilder(int slot,int worker)
        {
            if(slot<1 || slot>BuilderPositions || (worker!=-1 && !CanStaffHut(worker))) return false;
            var old=Builder(slot);
            if(old!=null) old.BuilderSlot=0;
            if(worker>=0) Workers[worker].BuilderSlot=slot;
            return true;
        }

        public int ActiveBuilders
        {
            get
            {
                int count=0;
                foreach(var w in Workers)
                    if(w.SiteIndex>=0 && !Sites[w.SiteIndex].Complete && w.Task is Work.Out or Work.Processing) count++;
                return count;
            }
        }

        public bool ValidBuilders()
        {
            if(BuilderLimit<0 || BuilderLimit>3) return false;
            int slots=0;
            foreach(var w in Workers)
            {
                if(w.BuilderSlot==0) continue;
                if(w.BuilderSlot<1 || w.BuilderSlot>BuilderPositions || w.Adventurer || w.HaulSlot!=0 || HasHut(w) ||
                    (slots & (1<<w.BuilderSlot))!=0) return false;
                slots|=1<<w.BuilderSlot;
            }
            foreach(var s in Sites)
                if(s.BuildPriority< -2 || s.BuildPriority>2 || (s.Complete && s.BuildPriority!=0)) return false;
            return true;
        }

        // Keep the ordinary mixed work order until a player directs construction.
        bool DispatchProjects(WorkerScheduler scheduler)
        {
            if(!HallReady || (BuilderLimit==0 && !Workers.Exists(w=>w.BuilderSlot>0) &&
                !Sites.Exists(s=>s.BuildPriority!=0))) return false;
            for(int rank=2;rank>=-2;rank--)
                for(int i=1;i<Sites.Count;i++)
                {
                    var s=Sites[i];
                    if(s.Complete || s.BuildPriority!=rank) continue;
                    FillProjectCrew(i,s.CrewLimit,scheduler);
                }
            return true;
        }

        void FillProjectCrew(int index,int limit,WorkerScheduler scheduler)
        {
            // Always try once so a blocked or fully staffed site reports its status.
            int assigned=Crew(index);
            while(true)
            {
                Assign(index,scheduler);
                if(assigned+1>=limit) return;
                int current=Crew(index);
                if(current<=assigned) return;
                assigned=current;
            }
        }
    }
}
