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
        public bool CrowdsWall(float x,float z) =>
            Math.Abs(x-CentreX)<ClearX && Math.Abs(z-CentreZ)<ClearZ;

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
        public static GridFootprint Yard(int x, int z) =>
            new GridFootprint((x - Parcel / 2) * Subdivisions, (z - Parcel / 2) * Subdivisions, GardenSide, GardenSide);
        // Quarter turns about the centre. Positive world yaw turns +grid Z toward -grid X.
        public static int GateX(int x,int facing) => facing==1 ? x-1 : facing==3 ? x+1 : x;
        public static int GateZ(int z,int facing) => facing==0 ? z+1 : facing==2 ? z-1 : z;

        public static GridFootprint Body(int x, int z, int facing=0)
        {
            var yard = Yard(x, z);
            // The entire row on the gate side remains open for walking and roads.
            return (facing & 1)==0
                ? new GridFootprint(yard.GX, yard.GZ+(facing==2 ? Subdivisions : 0), yard.Width, yard.Height-Subdivisions)
                : new GridFootprint(yard.GX+(facing==1 ? Subdivisions : 0), yard.GZ, yard.Width-Subdivisions, yard.Height);
        }

        public static bool InParcel(int x, int z, int centreX, int centreZ) => Yard(centreX, centreZ).Overlaps(StepArea(x, z));
        // Banks stay free of permanent occupation, but walkers can reach the bridge.
        bool RiverStrip(int x,int z) => SeaDistance(x,z)<=1 || Math.Abs(x-RiverX(z))<=HalfWidth(z)+1;
        public bool Bank(int x, int z) => RiverStrip(x,z) && (!Bridges.Contains(z) || SeaDistance(x,z)<=1);

        bool PlotIn(GridFootprint area,Site except=null)
        {
            if(FieldIn(area,except)) return true;
            foreach (WildFind find in Finds)
                if (area.Overlaps(StepArea(find.X, find.Z))) return true;
            foreach (Plot tree in Trees)
                if (area.Overlaps(StepArea(Parent(tree.GX), Parent(tree.GZ)))) return true;
            foreach (Plot p in Plots)
                if (area.Contains(p.GX, p.GZ)) return true;
            return false;
        }

        // The independent mill follows the same west-bank setback as a sawmill.
        public int MillZ => -8;
        public int MillX => RiverX(MillZ)-HalfWidth(MillZ)-Parcel/2-2;
        public int PartZ => -14;
        public int PartX => RiverX(PartZ)-HalfWidth(PartZ)-1;

        bool PartApproach(GridFootprint area) => OpenMeadow && !PartRecovered &&
            (area.Overlaps(StepArea(PartX,PartZ)) || area.Overlaps(StepArea(PartX-1,PartZ)));

        public int InnX => -14;
        public int InnZ => 9;

        bool Unclaimed(GridFootprint ground)
        {
            if(TemporaryFire && ground.Overlaps(Yard(FireX,FireZ)) ||
                BuildingStop && ground.Overlaps(Yard(BuildX,BuildZ))) return false;
            foreach(var site in Sites) if(ground.Overlaps(Yard(site.X,site.Z))) return false;
            foreach(var shell in Dismantling) if(ground.Overlaps(Yard(shell.X,shell.Z))) return false;
            return !PlotIn(ground) && !PatchIn(ground);
        }

        public bool ValidInnGround() => !OpenMeadow || Unclaimed(Yard(InnX,InnZ));

        public bool ValidMillGround() => !OpenMeadow ||
            Unclaimed(Yard(MillX,MillZ)) && !NearBridge(MillX,MillZ) &&
            (PartRecovered || Unclaimed(StepArea(PartX,PartZ)) &&
                Unclaimed(StepArea(PartX-1,PartZ)) && !NearBridge(PartX,PartZ));

        // All solid footprints participate in routing, free walking and worker spacing.
        int SolidCount => Sites.Count+Dismantling.Count+(TemporaryFire ? 1 : 0)+(OpenMeadow ? 2 : 0);
        GridFootprint SolidArea(int index,bool yard=false)
        {
            if(index<Sites.Count)
            {
                var s=Sites[index];
                return yard ? Yard(s.X,s.Z) : Body(s.X,s.Z,s.Facing);
            }
            index-=Sites.Count;
            if(index<Dismantling.Count)
            {
                var d=Dismantling[index];
                return yard ? Yard(d.X,d.Z) : Body(d.X,d.Z,d.Facing);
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

        bool SiteIn(GridFootprint area, bool includeFront)
        {
            if(includeFront && PartApproach(area)) return true;
            if(area.Overlaps(includeFront ? Yard(PostX,PostZ) : Body(PostX,PostZ))) return true;
            for(int i=0;i<Town.LeadCount;i++)
            {
                var place=Lead(i);
                if(area.Overlaps(place.Body) || (includeFront && area.Overlaps(StepArea(place.X,place.Z+1)))) return true;
            }
            for(int n=0;n<SolidCount;n++)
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

        public bool Occupied(GridFootprint area,Site except=null)
        {
            if (SiteIn(area, true) || PlotIn(area,except) || PatchIn(area)) return true;
            for (int z = Parent(area.GZ); z <= Parent(area.MaxGZ); z++)
                for (int x = Parent(area.GX); x <= Parent(area.MaxGX); x++)
                    if (RiverStrip(x,z) || Road(x, z)) return true;
            return false;
        }

        public bool CanRoad(int x, int z) => Known(x,z) && !AcrossRiver(x,z) && Inside(x, z) && !Bank(x, z) &&
            !SiteIn(StepArea(x, z), false) && !PartApproach(StepArea(x,z)) && !PlotIn(StepArea(x, z));

        public bool GardenGround(int x, int z) =>
            Inside(x, z) && !RiverStrip(x,z) && !Road(x, z) && !FieldIn(StepArea(x,z)) && !SiteIn(StepArea(x, z), true);
    }
}
