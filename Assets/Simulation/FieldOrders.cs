using System;

namespace Hills
{
    public enum Planting { Repeat, Once, Finish }

    [Serializable]
    public struct CropSquare
    {
        public int X,Z;
        public Crop Crop;
        public bool Tilled,Spent,Stubble;
        public CropSquare(int x,int z,Crop crop=Crop.Wheat) { X=x; Z=z; Crop=crop; Tilled=Spent=Stubble=false; }
    }

    public partial class Site
    {
        public CropSquare[] Field=Array.Empty<CropSquare>();
        public int FieldCrew=2,NextBed,NextRoot,SowDelay;
        public bool MayorField;
        public Planting Policy;
        // Sowing starts at one. Roots grow for their full garden duration.
        public int RipeAt(int i) => Field[i].Crop.Grain() ? Ripe : 1+20*Field[i].Crop.Seconds();
        public bool NeedsSeed(bool grain)
        {
            if(Policy==Planting.Finish) return false;
            bool waiting=false;
            for(int i=0;i<Field.Length;i++)
                if(Field[i].Crop.Grain()==grain && !Field[i].Spent)
                {
                    if(Beds[i]>0) return false; // The next harvest returns this kind of seed.
                    waiting=true;
                }
            return waiting;
        }
        public bool HasRootOrder => Array.Exists(Field,p=>p.Crop.FieldRoot() && !p.Spent);
        public bool Extended => Field.Length>0;
        public bool HasSquare(int x,int z)
        {
            foreach(var p in Field) if(p.X==x && p.Z==z) return true;
            return false;
        }
        public (int x,int z) BedAt(int i) => (Field[i].X,Field[i].Z);

        public int NextEmpty()
        {
            if(Policy==Planting.Finish) return -1;
            for(int n=0;n<Beds.Length;n++)
            {
                int i=(NextBed+n)%Beds.Length;
                if(Beds[i]==0 && !Field[i].Spent) return i;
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

        public const int FieldRange=12;
        public const int MaxFarmCrew=4;
        public static bool FieldJob(Work job) => job is Work.Till or Work.Sow or Work.Harvest or Work.TendField or Work.CarrySheaf;
        public int WorkingField(int index)
        {
            int count=0;
            foreach(var w in Workers) if(w.SiteIndex==index && FieldJob(w.Task)) count++;
            return count;
        }

        public bool SetFarmCrew(int index,int count)
        {
            if(index<=0 || index>=Sites.Count || Sites[index].Kind!=Kind.Farm || !Sites[index].Complete ||
                count<1 || count>MaxFarmCrew) return false;
            Sites[index].FieldCrew=count;
            return true;
        }

        // Delegated construction includes a land order. Manual barns wait for the player.
        public void PlanGrain(int index)
        {
            var farm=Sites[index];
            if(farm.Kind!=Kind.Farm || !farm.Complete || farm.Suspended || farm.Extended) return;
            // Prefer the side facing the hall to shorten the approach for each visit.
            int dx=farm.GateX<HomeX ? -1 : 1,dz=farm.GateZ<HomeZ ? -1 : 1;
            for(int r=1;r<=FieldRange && farm.Field.Length<2;r++)
            for(int j=-r;j<=r && farm.Field.Length<2;j++)
            for(int i=-r;i<=r && farm.Field.Length<2;i++)
                if(Math.Max(Math.Abs(i),Math.Abs(j))==r)
                    MarkField(index,new CropSquare(farm.GateX+i*dx,farm.GateZ+j*dz));
        }

        static bool WithinFarm(Site farm,int x,int z)
        {
            int dx=x-farm.GateX,dz=z-farm.GateZ;
            return dx*dx+dz*dz<=FieldRange*FieldRange;
        }

        string CheckField(Site farm,CropSquare[] squares,bool restore)
        {
            if(squares==null || squares.Length==0 || squares.Length>(2*FieldRange+1)*(2*FieldRange+1))
                return "Choose ground within reach";
            for(int n=0;n<squares.Length;n++)
            {
                if(farm.Kind==Kind.Farm && squares[n].Crop==Crop.Turnip && !FarmTurnips)
                    return "Plant Mosgrim’s turnips as Runa first";
                if(farm.Kind==Kind.Farm && !squares[n].Crop.Grain() && !squares[n].Crop.FieldRoot())
                    return "Choose a field crop";
                if(!restore && (squares[n].Tilled || squares[n].Spent || squares[n].Stubble)) return "Choose unworked ground";
                int i=squares[n].X,j=squares[n].Z;
                if(!Inside(i,j) || !WithinFarm(farm,i,j)) return "Stay within 12 tiles of the door";
                for(int k=0;k<n;k++) if(squares[k].X==i && squares[k].Z==j) return "Already painted";
                if(!Known(i,j)) return "Explore the ground first";
                if(CrowdsSquare(StepArea(i,j)) || Occupied(StepArea(i,j),restore ? farm : null) || (!restore && Claimed(i,j))) return "Choose clear ground away from roads";
                foreach(var s in Sites) if(InGrove(s,i,j)) return "Keep groves clear";
                if(TravelTime(farm.GateX,farm.GateZ,i,j)<0) return farm.Kind==Kind.Forager ? "No path from hut" : "No path from farm";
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
            Array.Resize(ref farm.Beds,farm.Field.Length);
            farm.NextBed=old;
            if(Array.Exists(squares,p=>p.Crop.FieldRoot())) farm.NextRoot=old;
            farm.MayorField=false;
            MapRevision++;
            return true;
        }

        public bool ClearField(int index)
        {
            if(index<=0 || index>=Sites.Count) return false;
            var farm=Sites[index];
            if(!farm.Extended || farm.Sown || WorkingField(index)>0) return false;
            farm.Beds=Array.Empty<int>();
            farm.Field=Array.Empty<CropSquare>();
            farm.NextRoot=farm.NextBed=farm.SowDelay=0;
            MapRevision++;
            return true;
        }

        public bool SetPlanting(int index,Planting policy)
        {
            if(index<=0 || index>=Sites.Count || policy<Planting.Repeat || policy>Planting.Finish) return false;
            var farm=Sites[index];
            if(farm.Kind!=Kind.Farm || !farm.Complete) return false;
            if(farm.Policy!=policy) for(int i=0;i<farm.Field.Length;i++) farm.Field[i].Spent=false;
            farm.Policy=policy;
            return true;
        }

        public bool ValidFields()
        {
            foreach(var s in Sites) if(s.Field==null || s.Field.Length>(2*FieldRange+1)*(2*FieldRange+1)) return false;
            foreach(var s in Sites)
            {
                if(s.Beds==null || s.Beds.Length!=s.Field.Length || s.NextBed<0 || s.NextBed>=Math.Max(1,s.Beds.Length) ||
                    s.NextRoot<0 || s.NextRoot>=Math.Max(1,s.Beds.Length) || s.FieldCrew<1 || s.FieldCrew>MaxFarmCrew || s.SowDelay<0 || s.SowDelay>60 ||
                    s.Policy<Planting.Repeat || s.Policy>Planting.Finish) return false;
                if(s.Extended && (s.Kind!=Kind.Farm || CheckField(s,s.Field,true)!=null)) return false;
                if(s.Extended && !s.Complete && (!s.MayorField || s.Sown || Array.Exists(s.Field,p=>p.Tilled))) return false;
                for(int i=0;i<s.Beds.Length;i++)
                {
                    int n=s.Beds[i];
                    if(n<0 || n>s.RipeAt(i) || (n>0 && !s.Field[i].Tilled) ||
                        (s.Field[i].Stubble && (n!=0 || !s.Field[i].Tilled || !s.Field[i].Crop.Grain())) ||
                        (s.Field[i].Spent && (s.Policy!=Planting.Once || n!=0 || !s.Field[i].Tilled))) return false;
                }
            }
            var active=new System.Collections.Generic.HashSet<(int,int)>();
            var loads=new System.Collections.Generic.HashSet<int>();
            foreach(var w in Workers)
            {
                if(!FieldJob(w.Task)) continue;
                if(w.SiteIndex<=0 || w.SiteIndex>=Sites.Count || !active.Add((w.SiteIndex,w.Field)) || w.Adventurer) return false;
                var farm=Sites[w.SiteIndex];
                if(farm.Kind!=Kind.Farm || !farm.Complete || farm.Suspended || w.Field<0 || w.Field>=farm.Beds.Length ||
                    (w.Task==Work.Till)==farm.Field[w.Field].Tilled || WorkingField(w.SiteIndex)>MaxFarmCrew) return false;
                if(w.Task is Work.Harvest or Work.CarrySheaf && !loads.Add(w.SiteIndex)) return false;
                int progress=farm.Beds[w.Field];
                Crop crop=farm.Field[w.Field].Crop;
                if(w.Task==Work.CarrySheaf)
                {
                    if(progress!=0 || w.PersonalGrain || w.GardenHarvest || w.CartLog || !w.Freight.Empty) return false;
                    if(crop.Grain())
                    {
                        if(w.Cargo!=Good.Grain || !w.CarriesSeed || w.Produce!=Crop.None || farm.Ready!=Good.None) return false;
                    }
                    else if(w.Produce!=crop || w.Cargo!=Good.None || w.CarriesSeed) return false;
                }
                else if(w.Cargo!=Good.None || w.Produce!=Crop.None || w.Timer<=0 || (w.Task is Work.Sow or Work.Till && (progress!=0 || farm.Field[w.Field].Spent)) ||
                    (w.Task==Work.Harvest && progress!=farm.RipeAt(w.Field)) ||
                    (w.Task==Work.TendField && (progress!=Site.NeedsCare || crop!=Crop.Wheat))) return false;
            }
            return true;
        }
    }
}
