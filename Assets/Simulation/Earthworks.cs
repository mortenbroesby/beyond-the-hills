using System;
using System.Collections.Generic;

namespace Hills
{
    public enum Grade { Raise, Lower, Level, Ledge, Fill }

    [Serializable]
    public struct GroundEdit
    {
        public int X,Z,Height;
    }

    internal sealed partial class ValleyTerrain
    {
        // Routing reads a dense array on every step. Only copy it when the first
        // change is made. Shores and channels never change during earthworks.
        internal ValleyTerrain(ValleyTerrain source)
        {
            first=source.first;
            last=source.last;
            hasPass=source.hasPass;
            coast=source.coast;
            stream=source.stream;
            widths=source.widths;
            Array.Copy(source.heights,heights,Cells);
        }

        internal bool CanStep(int a,int b) => Math.Abs(heights[a]-heights[b])<=Town.WalkableRise;

        internal bool CanStride(int a,int b,int dx)
        {
            if(dx==0 || Math.Abs(b-a)==1) return CanStep(a,b);
            return CanStep(a,a+dx) && CanStep(a,b-dx) && CanStep(a+dx,b) && CanStep(b-dx,b);
        }

        internal void SetRise(int x,int z,int height) => heights[Row(x)+Row(z)*Width]=(sbyte)height;
    }

    public partial class Town
    {
        public const int MinGrade=-4,MaxGrade=48;
        public const int WalkableRise=1;
        public const float LevelHeight=.5f;
        public List<GroundEdit> Earth=new();
        ValleyTerrain editedLand;
        public int GroundRevision { get; private set; }

        ValleyTerrain ValleyGround()
        {
            var original=ValleyTerrain.Journey.Value;
            if(Earth==null || Earth.Count==0 && !BankCut) return editedLand=original;
            editedLand=new ValleyTerrain(original);
            foreach(var e in Earth) editedLand.SetRise(e.X,e.Z,e.Height);
            if(BankCut) CutBank(true);
            return editedLand;
        }

        // The two vertices behind the lintel are protected from general grading.
        bool BankCut => DiggingHill && StopTicks<=DigTicks*3/5 || Sites.Exists(s=>s!=null && s.Hillside);
        void CutBank(bool cut)
        {
            if(editedLand==null || editedLand==ValleyTerrain.Journey.Value) editedLand=new ValleyTerrain(ValleyTerrain.Journey.Value);
            for(int x=HillX-1;x<=HillX;x++) editedLand.SetRise(x,HillZ-2,cut ? 4 : 7);
            GroundRevision++;
        }

        static bool ProtectedBank(int x,int z) =>
            x>=HillX-2 && x<=HillX+2 && z>=HillZ-3 && z<=HillZ+2 ||
            Math.Abs(x-BakerX)<=2 && Math.Abs(z-BakerZ)<=3 || x==-1 && z==-2;

        public bool CanGrade => OpenMeadow && FoundedVillage && HallReady && !Planning;
        public static GridFootprint Brush(int x,int z,int radius) =>
            Shelf(x-radius,z-radius,2*radius+1,2*radius+1);

        public int FillHeight(GridFootprint area)
        {
            int height=MinGrade;
            for(int z=Parent(area.GZ)-1;z<=Parent(area.MaxGZ)+1;z++)
            for(int x=Parent(area.GX)-1;x<=Parent(area.MaxGX)+1;x++)
                if(Known(x,z) && !OnCliff(x,z)) height=Math.Max(height,Rise(x,z));
            return height;
        }

        public int ProposedHeight(int x,int z,Grade mode,int level,GridFootprint area) => mode switch {
            Grade.Level => level,
            Grade.Fill => Math.Max(level,Rise(x,z)),
            Grade.Ledge => level+(z==Parent(area.MaxGZ) && x==Parent(area.GX+area.Width/2) ? 1 : 2),
            _ => Rise(x,z)+(mode==Grade.Raise ? 1 : -1)
        };

        public string GradeIssue(GridFootprint area,Grade mode,int level,out int amount)
        {
            amount=0;
            if(!CanGrade) return Planning ? "Pause the mayor’s plans first" : "Build the village hall first";
            if((uint)mode>4 || level<MinGrade || level>MaxGrade || area.Width<2 || area.Height<2 ||
                area.Width>14 || area.Height>14 || (area.GX|area.GZ|area.Width|area.Height)%2!=0)
                return "Choose a smaller area";
            int left=Parent(area.GX),right=Parent(area.MaxGX),back=Parent(area.GZ),front=Parent(area.MaxGZ);
            bool ledge=false;
            int Next(int x,int z) => x>=left && x<=right && z>=back && z<=front ?
                ProposedHeight(x,z,mode,level,area) : Rise(x,z);
            for(int z=back;z<=front;z++)
            for(int x=left;x<=right;x++)
            {
                if(!Inside(x,z) || !Known(x,z) || AcrossRiver(x,z)) return "Choose explored land you can reach";
                int h=Next(x,z);
                if(h==Rise(x,z)) continue;
                if(h<MinGrade || h>MaxGrade) return h<0 ? "At the digging limit" : "At the height limit";
                if(Water(x,z) || Bank(x,z) || NearBridge(x,z)) return "Keep the river banks clear";
                if(ProtectedBank(x,z) || OnCliff(x,z)) return "Leave the pass intact";
                if(Occupied(StepArea(x,z)) || FieldIn(StepArea(x,z))) return "Keep buildings, paths and crops clear";
                int drop=Math.Max(Math.Max(Math.Abs(Next(x+1,z)-h),Math.Abs(Next(x-1,z)-h)),
                    Math.Max(Math.Abs(Next(x,z+1)-h),Math.Abs(Next(x,z-1)-h)));
                if(drop>4) return "Too steep · shape a wider slope first";
                if(drop>WalkableRise) ledge=true;
                amount+=Math.Abs(h-Rise(x,z));
            }
            if(amount==0) return "Already level";
            if(!ledge) return "";
            // Every previously open edge must have a detour within a band
            // around the cut. This also protects future destinations.
            foreach(var w in Workers)
            {
                if(w.Steps<=0 || w.Cursor>=w.Path.Count) continue;
                int dest=w.Path[w.Cursor],nx=CellX(dest),nz=CellZ(dest);
                // Walk interpolates between adjacent cell centres. Rounding
                // changes cells halfway through, before the edge is clear.
                int x=nx+Math.Sign(w.X-nx),z=nz+Math.Sign(w.Z-nz);
                if(Math.Abs(Next(x,z)-Next(nx,z))>WalkableRise || Math.Abs(Next(x,z)-Next(x,nz))>WalkableRise ||
                    Math.Abs(Next(nx,nz)-Next(nx,z))>WalkableRise || Math.Abs(Next(nx,nz)-Next(x,nz))>WalkableRise)
                    return "Wait for the walker to pass";
            }
            var queue=new Queue<int>();
            var seen=new HashSet<int>();
            bool Open(int x,int z) => Inside(x,z) && !SiteIn(StepArea(x,z),false);
            for(int z=back;z<=front;z++)
            for(int x=left;x<=right;x++)
            {
                if(!Open(x,z) || seen.Contains(Cell(x,z))) continue;
                queue.Enqueue(Cell(x,z));
                seen.Add(Cell(x,z));
                while(queue.Count>0)
                {
                    int c=queue.Dequeue(),cx=CellX(c),cz=CellZ(c);
                    for(int i=0;i<4;i++)
                    {
                        int n=c+Directions[i],nx=CellX(n),nz=CellZ(n);
                        if(nx<left-2 || nx>right+2 || nz<back-2 || nz>front+2 ||
                            seen.Contains(n) || Math.Abs(Next(cx,cz)-Next(nx,nz))>WalkableRise || !Open(nx,nz)) continue;
                        seen.Add(n);
                        queue.Enqueue(n);
                    }
                }
                // Compare every boundary of this component with the old graph.
                foreach(int c in seen)
                {
                    int cx=CellX(c),cz=CellZ(c);
                    for(int i=0;i<4;i++)
                    {
                        int n=c+Directions[i],nx=CellX(n),nz=CellZ(n);
                        if(!seen.Contains(n) && (cx>=left && cx<=right && cz>=back && cz<=front ||
                            nx>=left && nx<=right && nz>=back && nz<=front) &&
                            Open(nx,nz) && Math.Abs(Rise(cx,cz)-Rise(nx,nz))<=WalkableRise)
                            return "Leave a walking ramp to the shelf";
                    }
                }
            }
            return "";
        }

        (int low,int high) YardRange(GridFootprint yard)
        {
            int low=MaxGrade,high=MinGrade;
            for(int z=Parent(yard.GZ);z<=Parent(yard.MaxGZ);z++)
            for(int x=Parent(yard.GX);x<=Parent(yard.MaxGX);x++)
            {
                int h=Rise(x,z);
                low=Math.Min(low,h);
                high=Math.Max(high,h);
            }
            return (low,high);
        }

        public int FloorLevel(int x,int z,Kind kind,int facing) => YardRange(Yard(x,z,kind,facing)).high;

        bool CanSupport(int x,int z,Kind kind,int facing,int low,int high)
        {
            if(!OpenMeadow || !FoundedVillage || kind<=Kind.Hall || kind>Kind.Forager ||
                low==high || high-low>2 || high-Rise(GateX(x,facing,kind),GateZ(z,facing,kind))>WalkableRise ||
                kind==Kind.Sawmill && MillBank(x,z,facing)!=0) return false;
            var yard=Yard(x,z,kind,facing);
            for(int j=Parent(yard.GZ);j<=Parent(yard.MaxGZ);j++)
            for(int i=Parent(yard.GX);i<=Parent(yard.MaxGX);i++)
                if(ProtectedBank(i,j) || OnCliff(i,j) || Water(i,j) || Bank(i,j)) return false;
            return true;
        }

        internal bool ValidFloor(int x,int z,Kind kind,int facing,bool foundation)
        {
            if(!foundation) return LevelYard(x,z,kind,facing);
            var (low,high)=YardRange(Yard(x,z,kind,facing));
            return CanSupport(x,z,kind,facing,low,high);
        }

        public (bool cut,bool support,int low,int high) SlopeOptions(int x,int z,Kind kind,int facing,bool allowClearing=true)
        {
            if(!CanGrade || !YardInBounds(x,z,kind,facing) || LevelYard(x,z,kind,facing)) return default;
            var yard=Yard(x,z,kind,facing);
            var (low,high)=YardRange(yard);
            bool cut=GradeIssue(yard,Grade.Level,low,out _)=="" &&
                CheckPlacement(kind,x,z,facing,out _,allowClearing,grading:true,cutLevel:low);
            bool support=CanSupport(x,z,kind,facing,low,high) &&
                CheckPlacement(kind,x,z,facing,out _,allowClearing,grading:true);
            return (cut,support,low,high);
        }

        public bool Shape(GridFootprint area,Grade mode,int level)
        {
            if(GradeIssue(area,mode,level,out _)!="") return false;
            var original=ValleyTerrain.Journey.Value;
            if(Land==original) editedLand=new ValleyTerrain(original);
            for(int z=Parent(area.GZ);z<=Parent(area.MaxGZ);z++)
            for(int x=Parent(area.GX);x<=Parent(area.MaxGX);x++)
            {
                int h=ProposedHeight(x,z,mode,level,area);
                if(h==Rise(x,z)) continue;
                int index=Earth.FindIndex(e=>e.X==x && e.Z==z);
                var edit=new GroundEdit { X=x,Z=z,Height=h };
                if(index<0) Earth.Add(edit);
                else if(h==original.Rise(x,z)) Earth.RemoveAt(index);
                else Earth[index]=edit;
                editedLand.SetRise(x,z,h);
            }
            GroundRevision++;
            MapRevision++;
            return true;
        }

        internal bool ValidEarth()
        {
            if(Earth==null) return false;
            if(Earth.Count==0) return true;
            if(!OpenMeadow || !FoundedVillage || Earth.Count>Width*Width) return false;
            var used=new HashSet<int>();
            foreach(var e in Earth)
            {
                int x=e.X,z=e.Z,h=e.Height;
                if(!Inside(x,z) || !Known(x,z) || h<MinGrade || h>MaxGrade || !used.Add(Cell(x,z)) ||
                    Water(x,z) || Bank(x,z) || ProtectedBank(x,z) || OnCliff(x,z) ||
                    h==ValleyTerrain.Journey.Value.Rise(x,z) || h!=Rise(x,z) ||
                    Math.Abs(Rise(x+1,z)-h)>4 || Math.Abs(Rise(x-1,z)-h)>4 ||
                    Math.Abs(Rise(x,z+1)-h)>4 || Math.Abs(Rise(x,z-1)-h)>4) return false;
            }
            return true;
        }
    }
}
