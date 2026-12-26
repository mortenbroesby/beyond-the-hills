using System;

namespace Hills
{
    public enum Planting { Repeat, Once, Finish }

    public partial class Site
    {
        public int FieldX,FieldZ,FieldWidth,FieldDepth;
        public int BarleyBeds,SpentBeds,NextBed,SowDelay;
        public bool SowBarley;
        public Planting Policy;
        public bool IsBarley(int i) => (BarleyBeds & (1<<i))!=0;
        public bool Extended => FieldWidth>0;
        public GridFootprint FieldArea() => new GridFootprint(FieldX*Town.Subdivisions,FieldZ*Town.Subdivisions,
            FieldWidth*Town.Subdivisions,FieldDepth*Town.Subdivisions);
        public static (int x,int z) FrontBed(int x,int z,int facing,int i)
        {
            int gx=Town.GateX(x,facing),gz=Town.GateZ(z,facing),side=i==0 ? -1 : 1;
            return (gx+side*(gz-z),gz-side*(gx-x));
        }
        public (int x,int z) BedAt(int i) => i<2 ? FrontBed(X,Z,Facing,i) :
            (FieldX+(i-2)%FieldWidth,FieldZ+(i-2)/FieldWidth);

        public int NextEmpty()
        {
            if(Policy==Planting.Finish) return -1;
            for(int n=0;n<Beds.Length;n++)
            {
                int i=(NextBed+n)%Beds.Length;
                if(Beds[i]==0 && (SpentBeds & (1<<i))==0) return i;
            }
            return -1;
        }
    }

    public partial class Town
    {
        bool FieldIn(GridFootprint area,Site except=null)
        {
            foreach(var farm in Sites)
                if(farm!=except && farm.Extended && farm.FieldArea().Overlaps(area)) return true;
            return false;
        }

        string CheckField(Site farm,int x,int z,int width,int depth,bool restore)
        {
            if(width<1 || width>6 || depth<1 || depth>6 || width*depth>6) return "Choose up to six tiles";
            if(!Inside(x,z) || !Inside(x+width-1,z+depth-1)) return "Choose land inside the valley";
            var yard=Yard(farm.X,farm.Z,Kind.Farm,farm.Facing);
            int left=Parent(yard.GX),right=Parent(yard.MaxGX),back=Parent(yard.GZ),front=Parent(yard.MaxGZ);
            bool alongX=x<=right && x+width>left, alongZ=z<=front && z+depth>back;
            if(!(alongX && ((z+depth==back && farm.Facing!=2) || (z==front+1 && farm.Facing!=0)) ||
                 alongZ && ((x+width==left && farm.Facing!=1) || (x==right+1 && farm.Facing!=3))))
                return "Touch the back or side of the barn";
            for(int i=x;i<x+width;i++)
            for(int j=z;j<z+depth;j++)
            {

                if(!Known(i,j)) return "Explore the ground first";
                if(Occupied(StepArea(i,j),farm) || (!restore && Claimed(i,j))) return "Choose clear ground away from roads";
                foreach(var s in Sites) if(InGrove(s,i,j)) return "Keep groves clear";
                if(!(navigation ??= new RouteSearch()).Connected(this,Cell(farm.GateX,farm.GateZ),Cell(i,j),Body(farm.X,farm.Z,farm.Facing,Kind.Farm))) return "No path from farm";
            }
            return null;
        }

        public string FieldIssue(int index,int x,int z,int endX,int endZ)
        {
            if(index<=0 || index>=Sites.Count) return "Choose a farm";
            var farm=Sites[index];
            if(farm.Kind!=Kind.Farm || !farm.Complete || farm.Suspended) return "Choose an active farm";
            if(farm.Extended) return "Release the old field first";
            if(!Inside(x,z) || !Inside(endX,endZ)) return "Choose land inside the valley";
            return CheckField(farm,Math.Min(x,endX),Math.Min(z,endZ),Math.Abs(x-endX)+1,Math.Abs(z-endZ)+1,false);
        }

        public bool MarkField(int index,int x,int z,int endX,int endZ)
        {
            if(FieldIssue(index,x,z,endX,endZ)!=null) return false;
            var farm=Sites[index];
            ReserveField(farm,x,z,endX,endZ);
            MapRevision++;
            return true;
        }

        static void ReserveField(Site farm,int x,int z,int endX,int endZ)
        {
            farm.FieldX=Math.Min(x,endX);
            farm.FieldZ=Math.Min(z,endZ);
            farm.FieldWidth=Math.Abs(x-endX)+1;
            farm.FieldDepth=Math.Abs(z-endZ)+1;
            Array.Resize(ref farm.Beds,2+farm.FieldWidth*farm.FieldDepth);
            farm.NextBed=2;
        }

        public static (int x,int z,int endX,int endZ) DefaultField(int x,int z,int facing) => facing switch
        {
            1 => (x+2,z-2,x+2,z+2),
            2 => (x-2,z+2,x+2,z+2),
            3 => (x-2,z-2,x-2,z+2),
            _ => (x-2,z-2,x+2,z-2)
        };

        public string FarmIssue(int x,int z,int facing,int a,int b,int c,int d)
        {
            if(!CanPlace(Kind.Farm,x,z,facing)) return "Choose a clear barn site";
            if(!Inside(a,b) || !Inside(c,d)) return "Choose land inside the valley";
            var farm=new Site { Kind=Kind.Farm,X=x,Z=z,Facing=facing };
            return CheckField(farm,Math.Min(a,c),Math.Min(b,d),Math.Abs(c-a)+1,Math.Abs(d-b)+1,false);
        }

        public bool PlaceFarm(int x,int z,int facing,int a,int b,int c,int d)
        {
            if(FarmIssue(x,z,facing,a,b,c,d)!=null) return false;
            var farm=new Site { Kind=Kind.Farm,X=x,Z=z,Facing=facing };
            ReserveField(farm,a,b,c,d);
            RegisterSite(farm);
            MapRevision++;
            return true;
        }

        public bool ClearField(int index)
        {
            if(index<=0 || index>=Sites.Count) return false;
            var farm=Sites[index];
            if(!farm.Extended || Array.FindIndex(farm.Beds,2,n=>n>0)>=0) return false;
            foreach(var w in Workers)
                if(w.SiteIndex==index && w.Field>=2 && w.Task is Work.Sow or Work.Harvest or Work.TendField or Work.CarrySheaf) return false;
            Array.Resize(ref farm.Beds,2);
            farm.FieldX=farm.FieldZ=farm.FieldWidth=farm.FieldDepth=farm.NextBed=farm.SowDelay=0;
            farm.SpentBeds&=3;
            MapRevision++;
            return true;
        }

        public bool SetPlanting(int index,Planting policy)
        {
            if(index<=0 || index>=Sites.Count || policy<Planting.Repeat || policy>Planting.Finish) return false;
            var farm=Sites[index];
            if(farm.Kind!=Kind.Farm || !farm.Complete) return false;
            if(farm.Policy!=policy) farm.SpentBeds=0;
            farm.Policy=policy;
            return true;
        }

        public bool ValidFields()
        {
            foreach(var s in Sites)
                if(s.FieldWidth<0 || s.FieldWidth>6 || s.FieldDepth<0 || s.FieldDepth>6 ||
                    (s.FieldWidth==0)!=(s.FieldDepth==0)) return false;
            foreach(var s in Sites)
            {
                if(s.Beds==null || s.Beds.Length<2 || s.Beds.Length>8 || s.NextBed<0 || s.NextBed>=s.Beds.Length ||
                    s.SowDelay<0 || s.SowDelay>60 || s.Policy<Planting.Repeat || s.Policy>Planting.Finish ||
                    (s.Policy!=Planting.Once && s.SpentBeds!=0) || ((s.BarleyBeds|s.SpentBeds)>>s.Beds.Length)!=0) return false;
                if(s.Extended)
                {
                    if(s.Kind!=Kind.Farm || CheckField(s,s.FieldX,s.FieldZ,s.FieldWidth,s.FieldDepth,true)!=null ||
                        s.Beds.Length!=2+s.FieldWidth*s.FieldDepth) return false;
                }
                else if(s.FieldWidth!=0 || s.FieldDepth!=0 || s.Beds.Length!=2 || s.FieldX!=0 || s.FieldZ!=0) return false;
                for(int i=0;i<s.Beds.Length;i++)
                {
                    int n=s.Beds[i];
                    if(n<0 || n>Site.Ripe || (n==0 && s.IsBarley(i)) || (n>0 && (s.SpentBeds&(1<<i))!=0)) return false;
                }
            }
            var active=new System.Collections.Generic.HashSet<int>();
            foreach(var w in Workers)
            {
                if(w.Task is not (Work.Sow or Work.Harvest or Work.TendField or Work.CarrySheaf)) continue;
                if(w.SiteIndex<=0 || w.SiteIndex>=Sites.Count || !active.Add(w.SiteIndex) || w.Adventurer) return false;
                var farm=Sites[w.SiteIndex];
                if(farm.Kind!=Kind.Farm || !farm.Complete || farm.Suspended || w.Field<0 || w.Field>=farm.Beds.Length) return false;
                int progress=farm.Beds[w.Field];
                if(w.Task==Work.CarrySheaf)
                {
                    if(w.Field<2 || w.Cargo!=Good.Grain || !w.CarriesSeed || progress!=0 || w.PersonalGrain ||
                        w.GardenHarvest || w.CartLog || !w.Freight.Empty || farm.Ready!=Good.None) return false;
                }
                else if(w.Cargo!=Good.None || w.Timer<=0 || (w.Task==Work.Sow && progress!=0) ||
                    (w.Task==Work.Harvest && progress!=Site.Ripe) ||
                    (w.Task==Work.TendField && (progress!=Site.NeedsCare || farm.IsBarley(w.Field)))) return false;
            }
            return true;
        }
    }
}
