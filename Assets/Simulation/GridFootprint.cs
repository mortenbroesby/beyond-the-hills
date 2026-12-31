using System;

namespace Hills
{
    // One coordinate system for all overlap checks. Integer cells include both endpoints.
    public readonly struct GridFootprint
    {
        public readonly int GX, GZ, Width, Height;
        public int MaxGX => GX + Width - 1;
        public int MaxGZ => GZ + Height - 1;
        public float CentreX => (Town.FineCentre(GX) + Town.FineCentre(MaxGX)) * .5f;
        public float CentreZ => (Town.FineCentre(GZ) + Town.FineCentre(MaxGZ)) * .5f;

        public GridFootprint(int gx, int gz, int width, int height)
        {
            if (width <= 0 || height <= 0) throw new ArgumentOutOfRangeException();
            GX = gx;
            GZ = gz;
            Width = width;
            Height = height;
        }

        // Leave room for both boots, including when passing along a wall.
        public float ClearX => .5f*Width/Town.Subdivisions+.2f;
        public float ClearZ => .5f*Height/Town.Subdivisions+.2f;
        public bool CrowdsWall(float x,float z) => new WallClearance(this).CrowdsWall(x,z);

        // A spacing pass tests the same wall against many moving feet.
        internal readonly struct WallClearance
        {
            internal readonly float CentreX,CentreZ,ClearX,ClearZ;

            internal WallClearance(GridFootprint body)
            {
                CentreX=body.CentreX;
                CentreZ=body.CentreZ;
                ClearX=body.ClearX;
                ClearZ=body.ClearZ;
            }

            internal bool CrowdsWall(float x,float z) =>
                Math.Abs(x-CentreX)<ClearX && Math.Abs(z-CentreZ)<ClearZ;
        }

        public bool Contains(int gx, int gz) => GX <= gx && gx <= MaxGX && GZ <= gz && gz <= MaxGZ;
        public bool Overlaps(GridFootprint other) =>
            GX <= other.MaxGX && other.GX <= MaxGX && GZ <= other.MaxGZ && other.GZ <= MaxGZ;
    }

    public partial class Town
    {
        public const int Parcel = 3, Subdivisions = 2, GardenSide = Parcel * Subdivisions;
        public static int Fine(float position) => (int)Math.Floor((position + .5d) * Subdivisions);
        public static float FineCentre(int cell) => (cell + .5f) / Subdivisions - .5f;
        public static int Parent(int cell) => (int)Math.Floor((double)cell / Subdivisions);

        public static GridFootprint StepArea(int x, int z) =>
            new GridFootprint(x * Subdivisions, z * Subdivisions, Subdivisions, Subdivisions);
        public static (int Width,int Depth) Dimensions(Kind kind)
        {
            var layout=BuildingLayout.For(kind);
            return (layout.Width,layout.Depth);
        }

        // The extra cell of an even span starts to the left or behind the anchor.
        // Rotate those offsets with the entrance so four turns restore the same cells.
        public static GridFootprint Yard(int x,int z,Kind? kind=null,int facing=0)
        {
            var (width,depth)=kind.HasValue ? Dimensions(kind.Value) : (Parcel,Parcel);
            if((facing&1)!=0) (width,depth)=(depth,width);
            int left=facing==1 || facing==2 ? (width-1)/2 : width/2;
            int back=facing>=2 ? (depth-1)/2 : depth/2;
            // The hall grows behind its founding marker, keeping the approach fixed.
            if(kind==Kind.Hall) { x-=GateX(0,facing); z-=GateZ(0,facing); }
            // A compact farm anchors the single covered row, with the lane one step forward.
            if(kind==Kind.Farm) { x=GateX(x,facing); z=GateZ(z,facing); }
            return new GridFootprint((x-left)*Subdivisions,(z-back)*Subdivisions,
                width*Subdivisions,depth*Subdivisions);
        }

        static int GateOffset(Kind? kind) => !kind.HasValue || kind is Kind.Farm or Kind.Hall ? 1 : (Dimensions(kind.Value).Depth-1)/2;
        public static int GateX(int x,int facing,Kind? kind=null) =>
            x+(facing==1 ? -1 : facing==3 ? 1 : 0)*GateOffset(kind);
        public static int GateZ(int z,int facing,Kind? kind=null) =>
            z+(facing==2 ? -1 : facing==0 ? 1 : 0)*GateOffset(kind);

        public static GridFootprint Body(int x,int z,int facing=0,Kind? kind=null)
        {
            var yard=Yard(x,z,kind,facing);
            // The entire row on the gate side remains open for walking and roads.
            return (facing & 1)==0
                ? new GridFootprint(yard.GX, yard.GZ+(facing==2 ? Subdivisions : 0), yard.Width, yard.Height-Subdivisions)
                : new GridFootprint(yard.GX+(facing==1 ? Subdivisions : 0), yard.GZ, yard.Width-Subdivisions, yard.Height);
        }

        public static bool InParcel(int x, int z, int centreX, int centreZ) => Yard(centreX, centreZ).Overlaps(StepArea(x, z));
        // Banks stay free of permanent occupation, but walkers can reach the bridge.
        bool RiverStrip(int x,int z) => SeaDistance(x,z)<=1 || RiverDistance(x,z)<=1;
        public bool Bank(int x, int z) => RiverStrip(x,z) && (!Bridges.Contains(z) || Math.Abs(x-RiverX(z))>DeckReach(z) || SeaDistance(x,z)<=1);

        bool PlotIn(GridFootprint area,Site except=null,bool allowClearing=false,bool ignoreGroves=false)
        {
            if(!ignoreGroves)
                foreach(var lodge in Sites)
                    if(lodge!=except && lodge.Kind==Kind.Forester)
                        foreach(var p in lodge.Grove)
                            if(area.Overlaps(StepArea(p.X,p.Z))) return true;
            if(FieldIn(area,except)) return true;
            foreach (WildFind find in Finds)
                if (area.Overlaps(StepArea(find.X, find.Z))) return true;
            foreach (Plot tree in Trees)
                if (area.Overlaps(StepArea(Parent(tree.GX), Parent(tree.GZ))) &&
                    (!allowClearing || ProtectedTree(Parent(tree.GX),Parent(tree.GZ)) || Claimed(Parent(tree.GX),Parent(tree.GZ)))) return true;
            foreach (Plot p in Plots)
                if (area.Contains(p.GX, p.GZ)) return true;
            return false;
        }

        // The independent mill follows the same west-bank setback as a sawmill.
        public int MillZ => -14;
        public int MillX => RiverX(MillZ)-HalfWidth(MillZ)-Parcel/2-2;
        public int PartZ => -8;
        public int PartX => RiverX(PartZ)-HalfWidth(PartZ)-1;

        bool PartApproach(GridFootprint area) => OpenMeadow && !PartRecovered &&
            (area.Overlaps(StepArea(PartX,PartZ)) || area.Overlaps(StepArea(PartX-1,PartZ)));

        public int InnX => -34;
        public int InnZ => 7;

        bool Unclaimed(GridFootprint ground)
        {
            if(TemporaryFire && ground.Overlaps(Yard(FireX,FireZ)) ||
                BuildingStop && ground.Overlaps(Yard(BuildX,BuildZ))) return false;
            foreach(var site in Sites) if(ground.Overlaps(Yard(site.X,site.Z,PlotKindFor(site),site.Facing))) return false;
            foreach(var shell in Dismantling) if(ground.Overlaps(Yard(shell.X,shell.Z,shell.Kind,shell.Facing))) return false;
            return !PlotIn(ground) && !PatchIn(ground);
        }

        public bool ValidInnGround() => !OpenMeadow || Unclaimed(Yard(InnX,InnZ));

        public bool ValidMillGround() => !OpenMeadow ||
            Unclaimed(Yard(MillX,MillZ)) && !NearBridge(MillX,MillZ) &&
            (PartRecovered || Unclaimed(StepArea(PartX,PartZ)) &&
                Unclaimed(StepArea(PartX-1,PartZ)) && !NearBridge(PartX,PartZ));

        // All solid footprints participate in routing, free walking and worker spacing.
        // The only player structure on a solo journey is the stop, listed before landmarks.
        int FirstSolid(bool replaceStop) => replaceStop && HasStop ? 1 : 0;
        // A solo tent uses a suspended hall record until the cart is invited.
        internal Kind? PlotKindFor(Site site) => SoloJourney && !InvitationSent && site.Kind==Kind.Hall ? null : site.Kind;

        int SolidCount => Sites.Count+Dismantling.Count+(TemporaryFire ? 1 : 0)+(OpenMeadow ? 2 : 0);
        GridFootprint SolidArea(int index,bool yard=false)
        {
            if(index<Sites.Count)
            {
                var s=Sites[index];
                var kind=PlotKindFor(s);
                return yard ? Yard(s.X,s.Z,kind,s.Facing) : Body(s.X,s.Z,s.Facing,kind);
            }
            index-=Sites.Count;
            if(index<Dismantling.Count)
            {
                var d=Dismantling[index];
                return yard ? Yard(d.X,d.Z,d.Kind,d.Facing) : Body(d.X,d.Z,d.Facing,d.Kind);
            }
            index-=Dismantling.Count;
            if(TemporaryFire)
            {
                if(index==0) return yard ? Yard(FireX,FireZ) : Body(FireX,FireZ);
                index--;
            }
            if(index==0) return yard ? Yard(MillX,MillZ) : Body(MillX,MillZ);
            return yard ? Yard(InnX,InnZ) : Body(InnX,InnZ);
        }

        bool SiteIn(GridFootprint area, bool includeFront,bool replaceStop=false,bool ignoreSquare=false,bool ignoreBonfire=false)
        {
            // Reserve the square for placement only. It never becomes a wall for walkers.
            if(includeFront && (PartApproach(area) ||
                !ignoreBonfire && BonfireOpen && area.Overlaps(Yard(BonfireX,BonfireZ)) ||
                !ignoreSquare && SquareOpen && area.Overlaps(Yard(SquareX,SquareZ)))) return true;
            if(area.Overlaps(includeFront ? Yard(PostX,PostZ) : Body(PostX,PostZ))) return true;
            for(int i=0;i<LeadCount;i++)
            {
                var place=Lead(i);
                if(includeFront && place.Kind==Secret.Snowstead)
                {
                    if(area.Overlaps(place.SnowRow(true))) return true;
                }
                else if(area.Overlaps(place.Body) || (includeFront && area.Overlaps(StepArea(place.X,place.Z+1)))) return true;
            }
            for(int n=FirstSolid(replaceStop);n<SolidCount;n++)
                if(area.Overlaps(SolidArea(n,includeFront))) return true;
            return false;
        }

        bool PatchIn(GridFootprint area)
        {
            foreach(var s in Sites)
                if(s.Kind==Kind.Forager)
                    foreach(var patch in s.Patches)
                        if(area.Overlaps(StepArea(patch.X,patch.Z))) return true;
            return false;
        }

        public bool Occupied(GridFootprint area,Site except=null) => Occupied(area,except,false);

        bool Occupied(GridFootprint area,Site except,bool ignoreSquare,bool ignoreBonfire=false)
        {
            if (MachineIn(area) || PoleIn(area) || SiteIn(area,true,ignoreSquare:ignoreSquare,ignoreBonfire:ignoreBonfire) || PlotIn(area,except) || PatchIn(area)) return true;
            for (int z = Parent(area.GZ); z <= Parent(area.MaxGZ); z++)
                for (int x = Parent(area.GX); x <= Parent(area.MaxGX); x++)
                    if (RiverStrip(x,z) || Road(x, z)) return true;
            return false;
        }

        public bool CanRoad(int x, int z) => Known(x,z) && !AcrossRiver(x,z) && Inside(x, z) && !Bank(x, z) &&
            !InSquare(x,z) && !(BonfireOpen && InParcel(x,z,BonfireX,BonfireZ)) && !HasPole(x,z) && !HasTurbine(x,z) && MachineAt(x,z)==null && !SiteIn(StepArea(x, z), false) && !PartApproach(StepArea(x,z)) && !PlotIn(StepArea(x, z));

        public bool GardenGround(int x, int z) =>
            Inside(x, z) && !RiverStrip(x,z) && !Road(x, z) && !HasPole(x,z) && !HasTurbine(x,z) && MachineAt(x,z)==null && !FieldIn(StepArea(x,z)) && !SiteIn(StepArea(x, z), true);
    }
}
