using System.Collections.Generic;

namespace Hills
{
    public partial class Town
    {
        public const int BoulderYield=2, BoulderSpacing=20;
        public List<int> BrokenBoulders=new List<int>();

        // Repeat a sparse set of offsets, anchored to the land rather than the hall.
        static readonly (int x,int z)[] Outcrops={(-3,2),(4,-4),(-7,-6)};

        static bool Outcrop(int x,int z)
        {
            foreach(var p in Outcrops)
                if((x-p.x)%BoulderSpacing==0 && (z-p.z)%BoulderSpacing==0) return true;
            return false;
        }

        public bool BoulderAt(int x,int z) =>
            Adventurer>=0 && Known(x,z) && Outcrop(x,z) && !BrokenBoulders.Contains(Cell(x,z)) &&
            !(HasStop && StopX==x && StopZ==z) && GardenGround(x,z) && !PlotIn(StepArea(x,z)) &&
            TreeAt(x,z)==null && FindAt(x,z)==null && !FishingSpot(x,z);

        public IEnumerable<(int x,int z)> BouldersNear(int cx,int cz,int range)
        {
            int span=range/BoulderSpacing+1;
            for(int i=cx/BoulderSpacing-span;i<=cx/BoulderSpacing+span;i++)
            for(int j=cz/BoulderSpacing-span;j<=cz/BoulderSpacing+span;j++)
            foreach(var p in Outcrops)
            {
                int x=i*BoulderSpacing+p.x,z=j*BoulderSpacing+p.z;
                if(System.Math.Abs(x-cx)<=range && System.Math.Abs(z-cz)<=range && BoulderAt(x,z))
                    yield return (x,z);
            }
        }

        public string BreakNearbyBoulder()
        {
            if(!GuidingHero || !CanArrangePack) return "Guide Runa first";
            var w=Workers[Controlled];
            float best=float.MaxValue;
            int x=0,z=0;
            foreach(var rock in BouldersNear(Parent(Fine(w.X)),Parent(Fine(w.Z)),BoulderSpacing))
            {
                float dx=rock.x-w.X,dz=rock.z-w.Z;
                if(dx*dx+dz*dz>=best || AcrossRiver(rock.x,rock.z)) continue;
                best=dx*dx+dz*dz;
                x=rock.x;
                z=rock.z;
            }
            return best==float.MaxValue ? "Explore farther to find a boulder" : Tend(Fine(x),Fine(z),PlotKind.Break);
        }

        public bool ValidBoulders()
        {
            if(BrokenBoulders==null) return false;
            var seen=new HashSet<int>();
            foreach(int cell in BrokenBoulders)
                if((uint)cell>=Cells || !seen.Add(cell) || !Known(CellX(cell),CellZ(cell)) ||
                    !Outcrop(CellX(cell),CellZ(cell))) return false;
            return Tool!=PlotKind.Break || !HasTarget || (GuidingHero && Depth==0 && PackHarvest &&
                BoulderAt(Parent(TargetGX),Parent(TargetGZ)));
        }

        void BreakBoulder(Worker w,int x,int z)
        {
            PackHarvest=false;
            Tool=PlotKind.Walk;
            if(w.Room(Good.Stone)<BoulderYield || !w.Add(Good.Stone,BoulderYield))
            { w.Status="Pack full"; return; }
            BrokenBoulders.Add(Cell(x,z));
            w.Status=$"Packed {BoulderYield} stone";
        }
    }
}
