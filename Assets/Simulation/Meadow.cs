using System;
using System.Collections.Generic;

namespace Hills
{
    public enum PlotKind { Walk, Plant, Harvest, Flowers, Fence, Clear, Stone, Sapling, Fell, Gather, Hoe, Break, Scarecrow, Haystack, FlowerTub, Hedge, StoneWall, Lantern }

    [Serializable]
    public class Plot
    {
        public int GX, GZ;
        public PlotKind Kind;
        public Crop Crop=Crop.Wheat;
        public float Growth;
        public bool Ripe, Tended, Cultivated, Communal;
        public WoodOrder Species;
        public bool Wild => !Cultivated && Species==WoodOrder.Fir;
        public int Logs => Wild ? 1 : Species.Yield();
        public int ExtraStrikes => Logs/2;
        public int Age, PickedDay;
    }

    public partial class Town
    {
        public List<Plot> Plots = new List<Plot>();
        public int GrainSeeds = 4, FirSeeds = 3;
        public List<Plot> Trees = new List<Plot> { Fir(-3,3,true), Fir(-5,3,true), Fir(-3,5,true) };
        static Plot Fir(int x, int z, bool ripe = false) => new Plot {
            GX = Fine(x), GZ = Fine(z), Kind = PlotKind.Sapling, Ripe = ripe, Growth = ripe ? 1 : 0
        };

        Plot TreeAt(int x, int z)
        {
            foreach (Plot tree in Trees)
                if (Parent(tree.GX) == x && Parent(tree.GZ) == z) return tree;
            return null;
        }

        void PlantFir(int x, int z, Site lodge=null)
        {
            FirSeeds--;
            var tree=Fir(x,z);
            tree.Cultivated=lodge!=null;
            if(lodge!=null) tree.Species=lodge.Grove[AtWood(lodge.Grove,x,z)].Order;
            Trees.Add(tree);
            forestryRevision++;
        }

        void FellFir(Worker worker, int x, int z,Site yard=null)
        {
            var tree=TreeAt(x,z);
            // The extra trunk section needs its own trip, just like salvaged timber.
            for(int i=1;i<tree.Logs;i++)
                Recoveries.Add(new Recovery { X=yard?.GateX ?? x, Z=yard?.GateZ ?? z, Good=Good.Log });
            Trees.Remove(tree);
            if(SoloJourney) Trees.Add(Fir(x,z));
            forestryRevision++;
            worker.Learn(Gear.Axe);
            worker.Cargo = Good.Log;
            Today.Produce(Good.Log,tree.Logs);
            worker.CarriesSeed = true;
        }

        public int Controlled = -1;
        public int TargetGX, TargetGZ;
        public PlotKind Tool;
        public bool HasTarget;

        void GrowPlots()
        {
            foreach (Plot tree in Trees)
                if (!tree.Ripe)
                {
                    tree.Growth = ++tree.Age / (float)tree.Species.GrowthTicks();
                    tree.Ripe = tree.Growth >= 1;
                }
            if(!CropStep(DayTick)) return;
            foreach (Plot p in Plots)
            {
                if (p.Kind != PlotKind.Plant || p.Ripe) continue;
                int duration=p.Crop.Seconds()*20;
                p.Growth = ++p.Age / (float)duration;
                if (p.Age == duration)
                {
                    p.Ripe = true;
                }
            }
        }

        public bool TakeControl(int index,bool keepFishing=false)
        {
            if (index < 0 || index >= Workers.Count || Workers[index].Retired || (Adventurer>=0 && index!=Adventurer)) return false;
            if(keepFishing && VillageJob && ShoreCast && ReelTicks>0 && index==Player)
            {
                Controlled=index;
                return true;
            }
            if(FoundedVillage) ResumeRuna();
            if (Controlled == index) return true;
            if(OpenMeadow) ResumeControlOfCare(Workers[index]);
            ReleaseControl();
            Controlled = index;
            Worker w = Workers[index];
            if(w.Adventurer && w.Task==Work.Out && w.Cargo==Good.Log) return true;
            // Leave a salvager's pickup intact. Finish custody before accepting a new task.
            if (w.WoodBasket!=WoodLoad.None || w.Produce!=Crop.None || w.Task == Work.Recover || (w.Task==Work.Forage && w.Basket)) return true;
            if (Travelling(w)) { RecallHero(); return true; }
            w.GoHome();
            if (w.Cargo == Good.None && w.Metal==MetalLoad.None && !w.Catch && !w.Basket && !w.BorrowedHammer && !w.Salvaging && !w.SalvagedSet) BeginManual(w);
            return true;
        }

        static void BeginManual(Worker w)
        {
            w.Task = Work.Manual;
            w.Status = "Under your control";
            w.Revision = -1;
        }

        public void ReleaseControl(bool keepFishing=false)
        {
            if (Controlled < 0) return;
            if(keepFishing && VillageJob && Reeling)
            {
                Controlled=-1;
                return;
            }
            Worker w = Workers[Controlled];
            if(FoundedVillage) ResumeRuna();
            KitchenTicks=0;
            ClearLine();
            ReelTicks=ReelAttempt=0;
            if (w.Task == Work.Manual || w.Task==Work.Fishing)
            {
                w.GoHome();
                if(w.Adventurer && w.Cargo==Good.None && !w.Catch) w.StandBy();
            }
            ChopTicks = 0;
            Surface();
            PackHarvest = false;
            Independent = false;
            Controlled = -1;
            RowLeft=0;
            HasTarget = false;
        }

        public string MoveTo(int x, int z)
        {
            if (!Inside(x, z)) return "Choose land or the bridge";
            return Tend(Fine(x), Fine(z), PlotKind.Walk);
        }

        static bool IsDecoration(PlotKind kind) =>
            kind == PlotKind.Flowers || kind == PlotKind.Fence || kind == PlotKind.Stone ||
            kind is >= PlotKind.Scarecrow and <= PlotKind.Lantern;

        Plot PlotAt(int gx, int gz)
        {
            foreach (Plot p in Plots)
                if (p.GX == gx && p.GZ == gz) return p;
            return null;
        }

        public string DecorationIssue(int gx, int gz, PlotKind tool) =>
            DecorationIssue(gx, gz, tool, PlotAt(gx, gz));

        string DecorationIssue(int gx, int gz, PlotKind tool, Plot plot)
        {
            if (tool != PlotKind.Clear && !IsDecoration(tool)) return "Choose a decoration";
            if (plot != null && !IsDecoration(plot.Kind)) return "Leave garden beds for Runa";
            return Obstacle(gx, gz, tool, plot);
        }

        public bool Decorate(int gx, int gz, PlotKind tool)
        {
            Plot plot = PlotAt(gx, gz);
            if (DecorationIssue(gx, gz, tool, plot) != null) return false;
            if (tool == PlotKind.Clear) Plots.Remove(plot);
            else Plots.Add(new Plot { GX = gx, GZ = gz, Kind = tool });
            return true;
        }

        string Obstacle(int gx, int gz, PlotKind tool, Plot plot,Crop crop=Crop.Wheat)
        {
            int x = Parent(gx), z = Parent(gz);
            if (!Inside(x, z)) return "Choose land or the bridge";
            if (tool != PlotKind.Walk && !Known(x,z)) return "Explore this ground first";
            if (AcrossRiver(x,z)) return "Build a bridge first";
            if (SiteIn(StepArea(x, z), false)) return "Choose ground beside the building";
            if (tool == PlotKind.Walk) return null;
            if (tool==PlotKind.Break)
                return !BoulderAt(x,z) ? "Choose a boulder" :
                    !GuidingHero || !Workers[Controlled].HasFlintPick ? "Guide Runa first" :
                    Workers[Controlled].Room(Good.Stone)<BoulderYield ? "Pack full" : null;
            if (!GardenGround(x,z)) return "Keep building yards, roads and the bridge clear";
            var find = FindAt(x,z);
            if (tool == PlotKind.Gather) return find == null ? "Choose a wild seed patch" : null;
            if (find != null) return "Gather the wild seeds first";
            Plot tree = TreeAt(x,z);
            if (tool == PlotKind.Fell)
                return ProtectedTree(x,z) ? "Protected woodland" : tree == null ? "Choose a managed tree" : tree.Ripe ? null : tree.Species+" is still growing";
            if (tree != null) return tree.Species+" grows here";
            foreach(var lodge in Sites) if(InGrove(lodge,x,z)) return "Reserved for forestry";
            if(tool==PlotKind.Plant)
            {
                if(crop<Crop.Wheat || crop>Crop.Carrot) return "Choose a crop";
                if(Seeds(crop)<=0) return crop.Grain() ? "No grain seeds left" : "Gather mixed seed in the wild";
                if(plot?.Kind==PlotKind.Hoe) return null;
            }
            if (tool == PlotKind.Sapling && FirSeeds <= 0) return "No fir seeds left";
            if (tool == PlotKind.Sapling) return PlotIn(StepArea(x,z)) ? "Choose a clear patch" : null;
            if (tool == PlotKind.Clear) return plot == null ? "Already clear" : null;
            if (tool == PlotKind.Harvest)
            {
                if (plot == null || plot.Kind != PlotKind.Plant) return "Choose a crop";
                return plot.Ripe ? null : plot.Crop+" is still growing";
            }
            if (tool != PlotKind.Plant && tool!=PlotKind.Hoe && !IsDecoration(tool)) return "Choose a tool";
            return plot == null ? null : "Clear this spot first";
        }

        public string SpotIssue(int gx, int gz, PlotKind tool,Crop crop=Crop.Wheat) => Obstacle(gx,gz,tool,PlotAt(gx,gz),crop);

        public string Tend(int gx, int gz, PlotKind tool, bool pack = false,Crop crop=Crop.Wheat,bool row=false)
        {
            if (Depth > 0) return "Return to the surface first";
            if (Controlled < 0) return "Guide Runa first";
            Plot p = PlotAt(gx, gz);
            string reason = Obstacle(gx, gz, tool, p,crop);
            if (reason != null) return reason;
            if (pack && tool==PlotKind.Harvest && !p.Crop.Grain()) return "Bring the harvest home";
            if (tool==PlotKind.Break) pack=true;
            else if (pack && tool != PlotKind.Harvest && tool != PlotKind.Fell) return "Choose grain or a fir";
            if (pack && tool!=PlotKind.Break && Workers[Controlled].Room(tool==PlotKind.Fell ? Good.Log : Good.Grain)==0) return "Pack full";
            Worker w = Workers[Controlled];
            if(VillageJob) ResumeRuna();
            if (w.Task is not (Work.Manual or Work.Fishing) && tool!=PlotKind.Walk) return "Returning goods first";
            int length=row ? RowLength(gx,gz,tool,crop) : 1;
            if(length<1) return "Choose prepared soil";
            Sowing=tool==PlotKind.Plant ? crop : Crop.Wheat;
            RowStart=gx;
            RowLeft=length-1;
            PreparedOrder=row && tool==PlotKind.Plant;
            Independent = false;
            StopFishing();
            HeadingUnderground = false;
            PackHarvest = pack;
            ChopTicks = 0;
            TargetGX = gx;
            TargetGZ = gz;
            Tool = tool;
            HasTarget = true;
            if(w.Task!=Work.Manual) return "Returning goods first";
            w.Revision = -1;
            w.Status = tool == PlotKind.Walk ? "Walking" : "Approaching plot";
            return "";
        }

        void ClearManualRoute(Worker w)
        {
            Independent=false;
            HasTarget=HeadingUnderground=PackHarvest=false;
            RowLeft=0;
            ChopTicks=0;
            Tool=PlotKind.Walk;
            w.Steps=w.Cursor=0;
            w.Path.Clear();
            w.Revision=-1;
        }

        public bool StopCutting()
        {
            if(!GuidingHero || !HasTarget || Tool!=PlotKind.Fell || Independent || !PackHarvest) return false;
            var w=Workers[Controlled];
            if(w.Task!=Work.Manual) return false;
            ClearManualRoute(w);
            w.Status="Under your control";
            return true;
        }

        void StepControl(Worker w,float steerX,float steerZ)
        {
            if (Depth > 0) { StepMine(w); return; }
            if(steerX!=0 || steerZ!=0)
            {
                ClearManualRoute(w);
                WalkFree(w,steerX,steerZ);
                return;
            }
            if (!HasTarget)
            {
                if(Tool==PlotKind.Walk) w.Status="Under your control";
                // Finish a step interrupted during takeover, then wait on the cell.
                if (w.Steps > 0) Walk(w, CellX(w.Path[w.Cursor]), CellZ(w.Path[w.Cursor]));
                return;
            }
            int x = Parent(TargetGX), z = Parent(TargetGZ);
            if (!Walk(w, x, z))
            {
                if (w.Steps == 0 && w.Path.Count == 0 && w.Revision==MapRevision)
                {
                    HasTarget = false;
                    RowLeft=0;
                    HeadingUnderground = false;
                    w.Status = "Route blocked";
                }
                return;
            }
            Plot p = PlotAt(TargetGX, TargetGZ);
            string reason = Obstacle(TargetGX, TargetGZ, Tool, p,Sowing);
            if(Tool==PlotKind.Plant && PreparedOrder && p?.Kind!=PlotKind.Hoe) reason="Row interrupted";
            if (reason == null && (Tool is PlotKind.Fell or PlotKind.Break) && !ChopReady(w)) return;
            HasTarget = false;
            ChopTicks = 0;
            if (reason != null) { RowLeft=0; HeadingUnderground = false; w.Status = reason; return; }
            if (HeadingUnderground) { EnterMine(w); return; }
            if (Tool == PlotKind.Break) { BreakBoulder(w,x,z); return; }
            if (Tool == PlotKind.Gather) { Gather(w,FindAt(x,z)); return; }
            if (Tool == PlotKind.Walk) { w.Status = "Under your control"; return; }
            if (Tool == PlotKind.Sapling)
            {
                PlantFir(x,z);
                w.Status = "Fir planted";
            }
            else if (Tool == PlotKind.Fell)
            {
                FellFir(w,x,z);
                FinishHarvest(w);
            }
            else if (Tool == PlotKind.Harvest)
            {
                Plots.Remove(p);
                if(!p.Crop.Grain())
                {
                    w.Produce=p.Crop;
                    w.GoHome();
                    w.Status="Bringing "+p.Crop+" home";
                    return;
                }
                w.GardenHarvest = p.Tended && !PackHarvest;
                w.PersonalGrain = !PackHarvest;
                w.Cargo = Good.Grain;
                Today.Produce(Good.Grain);
                w.CarriesSeed = true;
                FinishHarvest(w);
            }
            else if (Tool == PlotKind.Clear)
            {
                Plots.Remove(p);
                w.Status = "Cleared";
            }
            else if(Tool is PlotKind.Plant or PlotKind.Hoe) WorkRow(w,p);
            else
            {
                Plots.Add(new Plot { GX=TargetGX, GZ=TargetGZ, Kind=Tool });
                w.Status="Placed "+Tool;
            }
        }
    }
}
