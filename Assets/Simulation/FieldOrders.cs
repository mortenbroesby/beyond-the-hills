using System;

namespace Hills
{
    public enum Planting { Repeat, Once, Finish }

    [Serializable]
    public struct CropSquare
    {
        public int X,Z;
        public bool Barley;
        public CropSquare(int x,int z,bool barley=false) { X=x; Z=z; Barley=barley; }
    }

    public partial class Site
    {
        public CropSquare[] Field=Array.Empty<CropSquare>();
        public int BarleyBeds,SpentBeds,NextBed,SowDelay;
        public bool SowBarley;
        public Planting Policy;
        public bool IsBarley(int i) => (BarleyBeds & (1<<i))!=0;
        public bool Extended => Field.Length>0;
        public bool HasSquare(int x,int z)
        {
            foreach(var p in Field) if(p.X==x && p.Z==z) return true;
            return false;
        }
        public static (int x,int z) FrontBed(int x,int z,int facing,int i)
        {
            int gx=Town.GateX(x,facing),gz=Town.GateZ(z,facing),side=i==0 ? -1 : 1;
            return (gx+side*(gz-z),gz-side*(gx-x));
        }
        public (int x,int z) BedAt(int i) => i<2 ? FrontBed(X,Z,Facing,i) :
            (Field[i-2].X,Field[i-2].Z);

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
                if(farm!=except && farm.Extended)
                    foreach(var p in farm.Field)
                        if(StepArea(p.X,p.Z).Overlaps(area)) return true;
            return false;
        }

        public const int FieldLimit=6;
        static bool WithinFarm(Site farm,int x,int z) =>
            Math.Max(Math.Abs(farm.GateX-x),Math.Abs(farm.GateZ-z))<=6;

        string CheckField(Site farm,CropSquare[] squares,bool restore)
        {
            if(squares==null || squares.Length==0 || squares.Length+(restore ? 0 : farm.Field.Length)>FieldLimit)
                return "Choose up to six squares per farm";
            for(int n=0;n<squares.Length;n++)
            {
                int i=squares[n].X,j=squares[n].Z;
                if(!Inside(i,j) || !WithinFarm(farm,i,j)) return "Stay within six tiles of the farm";
                for(int k=0;k<n;k++) if(squares[k].X==i && squares[k].Z==j) return "Already painted";
                if(!Known(i,j)) return "Explore the ground first";
                if(Occupied(StepArea(i,j),restore ? farm : null) || (!restore && Claimed(i,j))) return "Choose clear ground away from roads";
                foreach(var s in Sites) if(InGrove(s,i,j)) return "Keep groves clear";
                if(TravelTime(farm.GateX,farm.GateZ,i,j)<0) return "No path from farm";
            }
            return null;
        }

        public string FieldIssue(int index,CropSquare[] squares)
        {
            if(index<=0 || index>=Sites.Count) return "Choose a farm";
            var farm=Sites[index];
            if(farm.Kind!=Kind.Farm || !farm.Complete || farm.Suspended) return "Choose an active farm";
            return CheckField(farm,squares,false);
        }

        public bool MarkField(int index,params CropSquare[] squares)
        {
            if(FieldIssue(index,squares)!=null) return false;
            var farm=Sites[index];
            int old=farm.Field.Length;
            Array.Resize(ref farm.Field,old+squares.Length);
            squares.CopyTo(farm.Field,old);
            Array.Resize(ref farm.Beds,2+farm.Field.Length);
            farm.NextBed=2+old;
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
            farm.Field=Array.Empty<CropSquare>();
            farm.NextBed=farm.SowDelay=0;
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
                if(s.Field==null || s.Field.Length>FieldLimit) return false;
            foreach(var s in Sites)
            {
                if(s.Beds==null || s.Beds.Length<2 || s.Beds.Length>8 || s.NextBed<0 || s.NextBed>=s.Beds.Length ||
                    s.SowDelay<0 || s.SowDelay>60 || s.Policy<Planting.Repeat || s.Policy>Planting.Finish ||
                    (s.Policy!=Planting.Once && s.SpentBeds!=0) || ((s.BarleyBeds|s.SpentBeds)>>s.Beds.Length)!=0) return false;
                if(s.Beds.Length!=2+s.Field.Length || (s.Extended && (s.Kind!=Kind.Farm || !s.Complete ||
                    CheckField(s,s.Field,true)!=null))) return false;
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
