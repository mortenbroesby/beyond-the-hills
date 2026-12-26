namespace Hills
{
    public enum HandBatch { None, Ingot, Wire, Gear }

    public partial class Site
    {
        public bool CopperOrder;
        public int OtherTarget;
        public Good Output => CopperOrder ? Good.Copper : ProductionCatalog.Building(Kind).Product;
    }

    public partial class Town
    {
        public int Wire, Gears, BenchTicks;
        public HandBatch Bench;
        const int HandTicks=80;

        public bool SetCopper(Site site,bool copper)
        {
            if(site==null || !site.Complete || site.Kind!=Kind.Quarry || !Sites.Contains(site) ||
                site.CopperOrder==copper) return false;
            (site.StockTarget,site.OtherTarget)=(site.OtherTarget,site.StockTarget);
            site.CopperOrder=copper;
            return true;
        }

        // A swing already under way at depth one owns the last unit until it finishes.
        bool CopperLeft => Veins[0]>(Depth==1 && MiningTicks>0 ? 1 : 0);
        bool NeedsBenchLog => Bench==HandBatch.Ingot && BenchTicks==0 && Available(Good.Copper)>=2 &&
            WorkshopLogs==0 && InboundLogs()==0 && HallRoom()>0;

        public bool OrderBench(HandBatch batch)
        {
            if(!HallReady || Bench!=HandBatch.None || batch<HandBatch.Ingot || batch>HandBatch.Gear) return false;
            Bench=batch;
            return true;
        }

        public bool CancelBench()
        {
            if(BenchTicks!=0 || Bench==HandBatch.None) return false;
            Bench=HandBatch.None;
            return true;
        }

        string BenchShortage => Bench switch
        {
            HandBatch.Ingot when Available(Good.Copper)<2 => "Need 2 copper · Quarry",
            HandBatch.Ingot when WorkshopLogs==0 => InboundLogs()>0 ? "Log on the way" :
                HallRoom()<=0 ? "Make room for logs" : Haulers==0 ? "Assign a hauler" :
                HallLogSource()==null ? "Need a spare rack log" : "Waiting for a hauler",
            HandBatch.Wire when CopperIngots==0 => "Smelt an ingot first",
            HandBatch.Gear when SparePlanks==0 => "Need a spare plank",
            _ => ""
        };

        public string BenchStatus
        {
            get
            {
                if(Bench==HandBatch.None) return "Choose one batch";
                var worker=Workers.Find(w=>w.Task==Work.Bench);
                if(worker!=null) return $"{worker.Name} · {Bench} {100-100*BenchTicks/HandTicks}%";
                if(BenchTicks==0 && BenchShortage!="") return BenchShortage;
                return "Waiting for a worker";
            }
        }

        void StaffBench(WorkerScheduler scheduler)
        {
            if(Bench==HandBatch.None || Workers.Exists(w=>w.Task==Work.Bench) ||
                BenchTicks==0 && BenchShortage!="") return;
            foreach(var w in Workers)
            {
                if(w.Adventurer || !scheduler.Available(w)) continue;
                // Paid work belongs to the hall, so a change of worker never charges twice.
                if(BenchTicks==0)
                {
                    if(Bench==HandBatch.Ingot) PaySmelt(Ingot.Copper,1);
                    else if(Bench==HandBatch.Wire) CopperIngots--;
                    else { Take(Good.Plank,1); Today.Consume(Good.Plank); }
                    BenchTicks=HandTicks;
                }
                w.SiteIndex=0;
                w.Task=Work.Bench;
                w.Revision=-1;
                w.Status=Bench==HandBatch.Ingot ? "Smelting copper" : Bench==HandBatch.Wire ? "Drawing wire" : "Carving a gear";
                return;
            }
        }

        void WorkBench(Worker w)
        {
            if(!Walk(w,Sites[0].GateX,Sites[0].GateZ) || --BenchTicks>0) return;
            if(Bench==HandBatch.Ingot) FinishSmelt(Ingot.Copper,1);
            else if(Bench==HandBatch.Wire) Wire+=4;
            else Gears++;
            Bench=HandBatch.None;
            w.GoHome();
        }

        public bool ValidBench()
        {
            if(Wire<0 || Gears<0 || (uint)Bench>(uint)HandBatch.Gear || (uint)BenchTicks>HandTicks ||
                (Bench==HandBatch.None ? BenchTicks!=0 : !HallReady)) return false;
            foreach(var s in Sites)
                if((uint)s.OtherTarget>s.MaxTarget || (s.OtherTarget!=0 && s.Kind!=Kind.Quarry) || s.CopperOrder &&
                    (s.Kind!=Kind.Quarry || !s.Complete)) return false;
            int staff=0;
            foreach(var w in Workers)
                if(w.Task==Work.Bench && (++staff>1 || w.SiteIndex!=0 || w.Cargo!=Good.None ||
                    w.Adventurer || BenchTicks==0)) return false;
            return true;
        }
    }
}
