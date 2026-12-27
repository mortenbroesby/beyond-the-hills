using System;

namespace Hills
{
    public partial class Town
    {
        static bool InGrove(Site s,int x,int z) => s.GroveSet &&
            Math.Abs(x-s.GroveX)<=1 && Math.Abs(z-s.GroveZ)<=1;

        public int GroveCount(Site lodge)
        {
            int count=0;
            foreach(var tree in Trees)
                if(InGrove(lodge,Parent(tree.GX),Parent(tree.GZ))) count++;
            return count;
        }

        bool GroveLocation(Site lodge,int x,int z)
        {
            if(lodge.Kind!=Kind.Forester || !lodge.Complete || !Known(x,z) || !Inside(lodge.X,lodge.Z)) return false;
            int distance=Math.Max(Math.Abs(x-lodge.X),Math.Abs(z-lodge.Z));
            if(distance<3 || distance>7 || FieldIn(Yard(x,z))) return false;
            foreach(var s in Sites)
                if(s!=lodge && s.GroveSet && Math.Abs((long)s.GroveX-x)<=2 && Math.Abs((long)s.GroveZ-z)<=2) return false;
            for(int i=x-1;i<=x+1;i++)
            for(int j=z-1;j<=z+1;j++)
                if(!Known(i,j) || RiverStrip(i,j)) return false;
            return true;
        }

        public bool CanSetGrove(int index,int x,int z)
        {
            if(index<=0 || index>=Sites.Count || !Learned(Study.Nursery)) return false;
            var lodge=Sites[index];
            if(!GroveLocation(lodge,x,z) || AcrossRiver(x,z)) return false;
            bool available=false;
            for(int i=x-1;i<=x+1;i++)
            for(int j=z-1;j<=z+1;j++)
                if(TreeAt(i,j)!=null || (GardenGround(i,j) && !PlotIn(StepArea(i,j)))) available=true;
            return available;
        }

        public bool SetGrove(int index,int x,int z,bool birch)
        {
            if(!CanSetGrove(index,x,z)) return false;
            var lodge=Sites[index];
            lodge.MayorField=false;
            lodge.GroveSet=true;
            lodge.GroveX=x;
            lodge.GroveZ=z;
            lodge.Birch=birch;
            return true;
        }

        public bool ValidGroves()
        {
            foreach(var s in Sites)
                if(s.GroveSet && (!Learned(Study.Nursery) || !GroveLocation(s,s.GroveX,s.GroveZ))) return false;
            foreach(var tree in Trees)
                if(tree==null || ((tree.Birch || tree.LodgeFir) &&
                    (!Learned(Study.Nursery) || (tree.Birch && tree.LodgeFir)))) return false;
            return true;
        }

        bool CanReplant(Site s,int x,int z) => s.Kind==Kind.Forester && !s.Suspended && s.Complete &&
            InGrove(s,x,z) && FirSeeds>0 && !AcrossRiver(x,z) && GardenGround(x,z) && !PlotIn(StepArea(x,z));

        void PlanGrove()
        {
            int index=Sites.FindIndex(s=>s.Kind==Kind.Forester && s.Complete && !s.Suspended && s.MayorField && !s.GroveSet);
            if(index<0) return;
            var lodge=Sites[index];
            int best=0,bx=0,bz=0;
            for(int x=lodge.X-7;x<=lodge.X+7;x++)
            for(int z=lodge.Z-7;z<=lodge.Z+7;z++)
            {
                if(!CanSetGrove(index,x,z)) continue;
                int score=-Math.Abs(lodge.X-x)-Math.Abs(lodge.Z-z);
                for(int i=x-1;i<=x+1;i++)
                for(int j=z-1;j<=z+1;j++)
                    if(GardenGround(i,j) && !PlotIn(StepArea(i,j))) score+=20;
                if(score>best) { best=score; bx=x; bz=z; }
            }
            if(best>0) SetGrove(index,bx,bz,Trees.Count==0);
        }

        void StaffGrove(Site s,int index,Worker free)
        {
            if(!s.GroveSet) { s.Status="Choose a grove"; return; }
            if(FirSeeds==0) { s.Status="Needs fir seeds"; return; }
            for(int x=s.GroveX-1;x<=s.GroveX+1;x++)
            for(int z=s.GroveZ-1;z<=s.GroveZ+1;z++)
            {
                if(!CanReplant(s,x,z) || Claimed(x,z)) continue;
                if(free==null) { s.Status="Waiting for a forester"; return; }
                free.SiteIndex=index;
                free.Task=Work.Replant;
                free.PickupX=x;
                free.PickupZ=z;
                free.Revision=-1;
                free.Timer=VillageWork(free,40);
                free.Status=s.Status=s.Birch?"Planting birch":"Planting fir";
                return;
            }
            s.Status="No clear planting space";
        }
    }
}
