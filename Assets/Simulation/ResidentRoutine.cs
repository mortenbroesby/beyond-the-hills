namespace Hills
{
    public enum ResidentFocus { Garden, Gather, Harvest, Fish }

    public partial class Town
    {
        public bool Independent;
        public ResidentFocus Focus;
        // A shared garden can pass to the next resident. Only seed gathered
        // or returned by this routine can pay for its next planting.
        public int GardenSeeds;
        public string GardenIntent;

        public void CarryOn()
        {
            if (Controlled < 0 || Depth > 0 || HeadingUnderground) return;
            Independent = true;
            Focus=ResidentFocus.Garden;
            GardenIntent = "Checking the garden";
        }

        public void Hold()
        {
            if (!Independent) return;
            Independent = false;
            StopFishing();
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

        public bool SetFocus(ResidentFocus focus)
        {
            if(Controlled<0 || Depth>0 || HeadingUnderground || HasTarget ||
                Workers[Controlled].Task!=Work.Manual || Workers[Controlled].Adventurer ||
                focus<ResidentFocus.Garden || focus>ResidentFocus.Fish) return false;
            Focus=focus;
            Independent=true;
            GardenIntent=focus switch {
                ResidentFocus.Fish=>"Finding a bank", ResidentFocus.Gather=>"Looking for seeds",
                ResidentFocus.Harvest=>"Looking for grain", _=>"Checking the garden"
            };
            return true;
        }

        void FocusWork(Worker w)
        {
            if(!Independent) return;
            if(Focus==ResidentFocus.Garden) { TendGarden(w); return; }
            if(HasTarget || Depth>0 || HeadingUnderground || DayTick%20!=0) return;
            if(DayTick>=NightTick) { GardenIntent="Resting until dawn"; return; }
            if(Focus==ResidentFocus.Fish)
            {
                GardenIntent=FishFromShore() ? "Fishing" : "Explore near water";
                Independent=true;
                return;
            }
            bool gather=Focus==ResidentFocus.Gather;
            var kind=gather ? PlotKind.Gather : PlotKind.Harvest;
            int x=Parent(Fine(w.X)), z=Parent(Fine(w.Z)), best=int.MaxValue, gx=0, gz=0;
            void Consider(int i,int j)
            {
                int a=Parent(i), b=Parent(j);
                int distance=System.Math.Abs(a-x)+System.Math.Abs(b-z);
                if(distance>=best || Claimed(a,b) || SpotIssue(i,j,kind)!=null || TravelTime(x,z,a,b)<0) return;
                best=distance;
                gx=i;
                gz=j;
            }
            if(gather)
            {
                foreach(var patch in Finds) Consider(Fine(patch.X),Fine(patch.Z));
            }
            else
            {
                foreach(var crop in Plots)
                    if(crop.Kind==PlotKind.Plant && crop.Ripe) Consider(crop.GX,crop.GZ);
            }
            if(best==int.MaxValue)
            {
                GardenIntent=gather ? "Explore for seeds" : "Waiting for grain";
                return;
            }
            if(Tend(gx,gz,kind)!="") return;
            Independent=true;
            GardenIntent=gather ? "Gathering wild seed" : "Harvesting grain";
        }

        void TendGarden(Worker w)
        {
            if (!Independent || HasTarget || Depth > 0 || HeadingUnderground || DayTick % 20 != 0) return;
            if (DayTick >= NightTick) { GardenIntent = "Resting until dawn"; return; }

            bool Visit(int gx, int gz, PlotKind kind, string intent)
            {
                int x = Parent(gx), z = Parent(gz);
                if (Claimed(x,z) || SpotIssue(gx,gz,kind) != null ||
                    TravelTime(Parent(Fine(w.X)),Parent(Fine(w.Z)),x,z) < 0) return false;
                if (Tend(gx,gz,kind) != "") return false;
                Independent = true;
                GardenIntent = intent;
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
