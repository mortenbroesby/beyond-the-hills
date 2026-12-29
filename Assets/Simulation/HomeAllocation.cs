using System;
using System.Collections.Generic;

namespace Hills
{
    public partial class Site
    {
        public static int CapacityOf(Kind kind) => BuildingLayout.For(kind).Beds;
        public bool IsHome => CapacityOf(Kind)>0;
        public int HomeBeds => Complete && !PersonalHome ? CapacityOf(Kind) : 0;
        public int Occupants
        {
            get
            {
                int count=0;
                for(long mask=ResidentFaces;mask!=0;mask&=mask-1) count++;
                return count;
            }
        }
    }

    public partial class Town
    {
        public int Beds
        {
            get
            {
                int beds = 0;
                foreach (Site s in Sites) beds += s.HomeBeds;
                return beds;
            }
        }

        public Site HomeOf(Worker w) => w.Adventurer ? null : HomeForFace(w.Face);
        public Site ChildHome(Child child) => HomeForFace(child.Face);

        Site HomeForFace(int face)
        {
            long bit=1L<<face;
            foreach(var site in Sites)
                if((site.ResidentFaces & bit)!=0) return site;
            return null;
        }

        internal void FillHomes() => HomeAllocation.Fill(Sites,Children,Workers);

        public bool ValidHomes()
        {
            long eligible=0;
            foreach(var child in Children) eligible|=1L<<child.Face;
            foreach(var worker in Workers)
            {
                if(!worker.Meals.Valid || (worker.Adventurer && worker.Meals.Latest!=Plate.None)) return false;
                if(!worker.Adventurer) eligible|=1L<<worker.Face;
            }
            return HomeAllocation.Valid(Sites,eligible,Villagers);
        }
    }

    internal static class HomeAllocation
    {
        internal static void Fill(List<Site> sites,List<Child> children,List<Worker> workers)
        {
            // Reserve every existing claim before considering earlier vacancies.
            long housed=0;
            foreach(var site in sites) housed|=site.ResidentFaces;

            // Claims can only increase in this pass. Never revisit a full home.
            int next=0,free=0;
            Site home=null;
            foreach(var child in children) Assign(child.Face);
            foreach(var worker in workers)
                if(!worker.Adventurer) Assign(worker.Face);

            void Assign(int face)
            {
                long bit=1L<<face;
                if((housed & bit)!=0) return;
                while(free<=0)
                {
                    if(next==sites.Count) return;
                    home=sites[next++];
                    free=home.HomeBeds-home.Occupants;
                }
                home.ResidentFaces|=bit;
                housed|=bit;
                free--;
            }
        }

        internal static bool Valid(List<Site> sites,long eligible,int population)
        {
            int beds=0,housed=0;
            foreach(var site in sites)
            {
                int capacity=site.HomeBeds;
                beds+=capacity;
                long claims=site.ResidentFaces;
                if(claims==0) continue;
                if((claims & ~eligible)!=0) return false;
                eligible&=~claims;
                int count=site.Occupants;
                if(count>capacity) return false;
                housed+=count;
            }
            return housed==Math.Min(beds,population);
        }
    }
}
