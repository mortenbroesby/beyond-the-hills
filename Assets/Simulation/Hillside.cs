using System;
using System.Collections.Generic;
using static System.Math;

namespace Hills
{
    public enum Earthwork { Raise,Lower,Level,Smooth,Terrace,Ramp }

    [Serializable]
    public struct LandHeight
    {
        public int X,Z,Height;
    }

    public partial class Town
    {
        public bool Hillside;
        // Absent in older saves, which must keep their original shelves.
        public bool SunlitRidge;
        public int LandRevision;
        public List<LandHeight> LandEdits=new();
        [NonSerialized] ValleyTerrain uplands;
        public int HighlandX => -9;
        public int HighlandZ => -10;

        public static Town RiverMeadow(int seed,Difficulty mode,bool village,bool highlands=true)
        {
            var t=village ? InhabitedVillage(seed,mode) : NewJourney(seed,mode);
            t.Hillside=t.SunlitRidge=highlands;
            return t;
        }

        public static Town HillsideVillage()
        {
            var t=NewVillage(9,Difficulty.Easy);
            t.Hillside=t.SunlitRidge=true;
            t.Reveal(-9,-10,28);
            t.Trees.RemoveAll(p=>Parent(p.GX)>=-20 && Parent(p.GX)<=0 && Parent(p.GZ)>=-17 && Parent(p.GZ)<=1);
            t.SetStock(Good.Plank,16);
            if(!t.BuildSquare(0,3)) throw new InvalidOperationException("Missing hillside square");
            t.FinishedSite(Kind.Cottage,-9,-14);
            t.FinishedSite(Kind.Cottage,-4,-8);
            t.FinishedSite(Kind.FamilyCottage,-13,-9);
            t.FinishedSite(Kind.Quarry,-9,-9);
            foreach(var (a,b,c,d) in new[]{(0,1,-4,-7),(-4,-5,-13,-8),(-9,-5,-9,-8),
                (-11,-5,-11,-13),(-11,-13,-9,-13)})
                if(!t.BuildRoad(a,b,c,d)) throw new InvalidOperationException("Missing hillside road "+(a,b,c,d));
            var farm=t.FinishedSite(Kind.Farm,-10,-2);
            if(!t.MarkField(t.Sites.IndexOf(farm),new CropSquare(-8,-2),new CropSquare(-7,-2),
                new CropSquare(-6,-2),new CropSquare(-8,-1),new CropSquare(-7,-1),new CropSquare(-6,-1)))
                throw new InvalidOperationException("Missing hillside grain");
            for(int i=0;i<farm.Beds.Length;i++)
            {
                farm.Field[i].Tilled=true;
                farm.Beds[i]=Site.Ripe-40*i;
            }
            while(t.Villagers<t.Beds) t.JoinVillage(t.NextNeighbour());
            t.FillHomes();
            t.SetStock(Good.Bread,32);
            t.OpenDay();
            t.Tick(1);
            return t;
        }

        // A long curved back, rolling into a shallow saddle above the village.
        // Taper both ends and the valley flank smoothly into the pasture.
        public static double RidgeRow(int x)
        {
            double along=(x+20)/15.0;
            return -20.4+1.6*along+.85*Sin(5*along);
        }

        static int GrassySpine(int x,int z)
        {
            double along=(x+20)/15.0;
            double across=(z-RidgeRow(x))/11.0;
            double cap=along*along*along;
            double radius=Min(1,Sqrt(cap*cap+across*across));
            return (int)Round(14*(1-radius*radius*(3-2*radius)));
        }

        static int OldShelves(int x,int z)
        {
            int Shelf(int cx,int cz,int top,double lean)
            {
                double u=x-cx,v=z-cz;
                double edge=Max(Abs(u+lean*v)*1.32,Abs(v-.32*u)*1.54);
                double seam=.67*Sin(.72*x+.37*z)+.48*Cos(.52*z-.83*x);
                double shelf=top-edge+seam;
                if(u+lean*v>0 && v>0) shelf-=Min(3,Max(0,(edge+seam-3)*2));
                return (int)Round(Min(top-1,shelf));
            }
            return Max(Shelf(-22,-18,15,.58),Max(Shelf(-17,-21,12,-.41),Shelf(-26,-13,10,.36)));
        }

        ValleyTerrain MakeUplands()
        {
            var land=ValleyTerrain.Journey.Value.CopyHeights();
            for(int z=-34;z<-2;z++)
            for(int x=-35;x<6;x++)
            {
                int dx=x+9,dz=z+14;
                int crest=12-(int)Round(Sqrt(dx*dx*.55+dz*dz));
                int spur=SunlitRidge ? GrassySpine(x,z) : OldShelves(x,z);
                int height=Min(Max(crest,spur),land.RiverDistance(x,z)-1);
                // A flat shelf for the working quarry, beneath the crest.
                if(Abs(x+9)<=1 && Abs(z+9)<=1) height=7;
                if(height>land.Rise(x,z)) land.SetRise(x,z,height);
            }
            foreach(var e in LandEdits) land.SetRise(e.X,e.Z,e.Height);
            return land;
        }

        // The family cottage has a second row behind its anchor. At a full
        // two steps of rise the rear wall meets the hillside.
        public bool InsetHome(Site site) => InsetHome(site.X,site.Z,site.Kind,site.Facing);

        public bool InsetHome(int x,int z,Kind kind,int facing) => Hillside && kind==Kind.FamilyCottage &&
            Rise(x+2*(x-GateX(x,facing,kind)),z+2*(z-GateZ(z,facing,kind)))>=Rise(x,z)+2;

        bool SupportsHome(int x,int z,Kind kind,int facing)
        {
            int floor=Rise(x,z),low=floor,high=floor;
            if(Abs(Rise(GateX(x,facing,kind),GateZ(z,facing,kind))-floor)>1) return false;
            var yard=Yard(x,z,kind,facing);
            for(int j=Parent(yard.GZ);j<=Parent(yard.MaxGZ);j++)
            for(int i=Parent(yard.GX);i<=Parent(yard.MaxGX);i++)
            {
                int h=Rise(i,j);
                low=Min(low,h);
                high=Max(high,h);
            }
            return high-low<=3 && high-floor<=2 && floor-low<=2;
        }

        static bool OnRidge(int x,int z) => x>=-24 && x<=0 && z>=-22 && z<=0;

        public string LandIssue(int x,int z,Earthwork tool,int facing) => Sculpt(x,z,tool,facing,false);
        public string ShapeLand(int x,int z,Earthwork tool,int facing) => Sculpt(x,z,tool,facing,true);

        string Sculpt(int x,int z,Earthwork tool,int facing,bool apply)
        {
            if(!Hillside || !Known(x,z) || (uint)tool>(uint)Earthwork.Ramp || (uint)facing>3) return "Choose explored hillside land";
            int radius=tool is Earthwork.Raise or Earthwork.Lower ? 0 : 1;
            var changes=new List<LandHeight>(9);
            int center=Rise(x,z);
            for(int j=z-radius;j<=z+radius;j++)
            for(int i=x-radius;i<=x+radius;i++)
            {
                if(!OnRidge(i,j)) return "Stay within the highlands";
                if(!Known(i,j)) return "Explore this ground first";
                var area=StepArea(i,j);
                if(FieldIn(area)) return "Keep the field clear";
                if(SiteIn(area,true)) return "Keep the site and gate clear";
                if(Road(i,j)) return "Keep the road clear";
                if(RiverStrip(i,j)) return "Keep the bank clear";
                if(MachineIn(area) || PoleIn(area)) return "Keep power equipment clear";
                if(Occupied(area) || BoulderAt(i,j)) return "Choose open ground";
                int h=Rise(i,j);
                int next=tool switch
                {
                    Earthwork.Raise => h+1,
                    Earthwork.Lower => h-1,
                    Earthwork.Level => center,
                    Earthwork.Smooth => (h+Rise(i-1,j)+Rise(i+1,j)+Rise(i,j-1)+Rise(i,j+1)+2)/5,
                    Earthwork.Terrace => h-h%2,
                    _ => center+(facing switch {0=>z-j,1=>i-x,2=>j-z,_=>x-i})
                };
                if((uint)next>48) return "Height limit reached";
                if(next!=h) changes.Add(new LandHeight{X=i,Z=j,Height=next});
            }
            if(changes.Count==0) return "The ground already matches";
            int Proposed(int i,int j)
            {
                foreach(var e in changes) if(e.X==i && e.Z==j) return e.Height;
                return Rise(i,j);
            }
            foreach(var e in changes)
                if(!Gentle(e,Proposed)) return "Smooth the surrounding slope first";
            if(apply)
            {
                foreach(var e in changes)
                {
                    int index=LandEdits.FindIndex(old=>old.X==e.X && old.Z==e.Z);
                    if(index<0) LandEdits.Add(e);
                    else LandEdits[index]=e;
                    Land.SetRise(e.X,e.Z,e.Height);
                }
                LandRevision++;
                MapRevision++;
            }
            return null;
        }

        static bool Gentle(LandHeight e,Func<int,int,int> sample) =>
            Abs(e.Height-sample(e.X-1,e.Z))<=3 && Abs(e.Height-sample(e.X+1,e.Z))<=3 &&
            Abs(e.Height-sample(e.X,e.Z-1))<=3 && Abs(e.Height-sample(e.X,e.Z+1))<=3;

        internal bool ValidHighlands()
        {
            if(!Hillside) return !SunlitRidge && LandRevision==0 && (LandEdits==null || LandEdits.Count==0);
            if(!OpenMeadow || LandEdits==null || LandRevision<0 || LandRevision==int.MaxValue ||
                LandEdits.Count>9L*LandRevision || (LandEdits.Count==0)!=(LandRevision==0)) return false;
            var seen=new HashSet<int>();
            foreach(var e in LandEdits)
                if((uint)e.Height>48 || !OnRidge(e.X,e.Z) || !Known(e.X,e.Z) || !seen.Add(Cell(e.X,e.Z))) return false;
            foreach(var e in LandEdits)
                if(RiverStrip(e.X,e.Z) || !Gentle(e,Rise)) return false;
            return true;
        }
    }
}
