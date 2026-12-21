namespace Hills
{
    public partial class Town
    {
        public bool Independent;
        // A shared garden can pass to the next resident. Only seed gathered
        // or returned by this routine can pay for its next planting.
        public int GardenSeeds, NextGardener;
        public string GardenIntent;

        public void CarryOn()
        {
            if (Controlled < 0 || Depth > 0 || HeadingUnderground) return;
            Independent = true;
            GardenIntent = "Checking the garden";
        }

        public void Hold()
        {
            if (!Independent) return;
            Independent = false;
            if (Controlled < 0 || Workers[Controlled].Task != Work.Manual) return;
            HasTarget = false;
            Tool = PlotKind.Walk;
        }

        public string GuidePlant(int gx, int gz)
        {
            string issue = Tend(gx,gz,PlotKind.Plant);
            if (issue == "")
            {
                CarryOn();
                GardenIntent = "Planting your seed";
            }
            return issue;
        }

        public bool ValidGardenWork()
        {
            if(NextGardener<0 || NextGardener>Worker.HeroFace) return false;
            foreach(var s in Sites) if(s.NextFarmer<0 || s.NextFarmer>Worker.HeroFace) return false;
            int jobs=0;
            foreach(var w in Workers)
                if(w.Task==Work.Garden && (++jobs>1 || w.Adventurer || w.Cargo!=Good.None ||
                    w.SiteIndex!=-1 || !Known(Parent(w.PickupX),Parent(w.PickupZ)) ||
                    (w.GardenJob!=PlotKind.Harvest && w.GardenJob!=PlotKind.Plant && w.GardenJob!=PlotKind.Gather))) return false;
            return true;
        }

        void SharedGarden(Worker w)
        {
            int gx=w.PickupX,gz=w.PickupZ,x=Parent(gx),z=Parent(gz);
            Plot plot=PlotAt(gx,gz);
            if(!Independent || HasTarget || DayTick>=NightTick || SpotIssue(gx,gz,w.GardenJob)!=null ||
                (w.GardenJob==PlotKind.Plant && GardenSeeds<=0) ||
                (w.GardenJob==PlotKind.Harvest && !plot.Tended))
            {
                w.GoHome();
                return;
            }
            if(!Walk(w,x,z))
            {
                if(w.Steps==0 && w.Path.Count==0 && w.Revision==MapRevision) w.GoHome();
                return;
            }
            if(w.GardenJob==PlotKind.Gather) CollectSeeds(w,FindAt(x,z));
            else if(w.GardenJob==PlotKind.Plant)
            {
                GrainSeeds--;
                GardenSeeds--;
                Plots.Add(new Plot { GX=gx,GZ=gz,Kind=PlotKind.Plant,Tended=true });
            }
            else
            {
                Plots.Remove(plot);
                w.Cargo=Good.Grain;
                w.GardenHarvest=w.CarriesSeed=true;
            }
            w.GoHome();
        }

        void TendGarden(Worker w)
        {
            if (!Independent || HasTarget || Depth > 0 || HeadingUnderground || DayTick % 20 != 0) return;
            if (DayTick >= NightTick) { GardenIntent = "Resting until dawn"; return; }

            foreach(var worker in Workers)
                if(worker.Task==Work.Garden || worker.GardenHarvest) return;
            var scheduler=new WorkerScheduler(this);
            int next=NextGardener%Workers.Count;
            while(Workers[next]!=w && !scheduler.Available(Workers[next])) next=(next+1)%Workers.Count;
            var gardener=Workers[next];

            bool Visit(int gx, int gz, PlotKind kind, string intent)
            {
                int x = Parent(gx), z = Parent(gz);
                if (Claimed(x,z) || SpotIssue(gx,gz,kind) != null ||
                    TravelTime(Parent(Fine(gardener.X)),Parent(Fine(gardener.Z)),x,z) < 0) return false;
                if(gardener==w)
                {
                    if (Tend(gx,gz,kind) != "") return false;
                    Independent = true;
                }
                else
                {
                    gardener.Task=Work.Garden;
                    gardener.GardenJob=kind;
                    gardener.PickupX=gx;
                    gardener.PickupZ=gz;
                    gardener.Revision=-1;
                    gardener.Status=intent;
                }
                NextGardener=(next+1)%Workers.Count;
                GardenIntent = gardener==w ? intent : gardener.Name+" · "+intent;
                return true;
            }

            var crop = Plots.Find(p => p.Tended && p.Ripe) ?? Plots.Find(p => p.Tended);
            if (crop != null)
            {
                if (!crop.Ripe) GardenIntent = "Waiting for grain";
                else if (!Visit(crop.GX,crop.GZ,PlotKind.Harvest,"Harvesting grain"))
                    GardenIntent = "Can't reach the crop";
                return;
            }
            if (GardenSeeds <= 0 || GrainSeeds <= 0)
            {
                foreach (var patch in Finds)
                    if (Visit(Fine(patch.X),Fine(patch.Z),PlotKind.Gather,"Gathering wild seed")) return;
                GardenIntent = "Explore for wild seed";
                return;
            }
            int cx = Parent(Fine(w.X)), cz = Parent(Fine(w.Z));
            for (int r = 0; r <= 4; r++)
                for (int z = cz-r; z <= cz+r; z++)
                    for (int x = cx-r; x <= cx+r; x++)
                    {
                        if (System.Math.Abs(x-cx) < r && System.Math.Abs(z-cz) < r) continue;
                        if (!Inside(x,z) || PlotIn(StepArea(x,z))) continue;
                        if (Visit(Fine(x),Fine(z),PlotKind.Plant,"Planting grain")) return;
                    }
            GardenIntent = "Needs clear ground";
        }
    }
}
