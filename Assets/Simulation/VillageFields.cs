using System;

namespace Hills
{
    public partial class Town
    {
        // Growth stops at the care boundary. Only an on-site worker can advance it.
        void GrowFields()
        {
            foreach(var farm in Sites)
                if(farm.Kind==Kind.Farm && farm.Complete)
                    for(int i=0;i<farm.Beds.Length;i++)
                    {
                        int n=farm.Beds[i];
                        if(n>0 && n!=Site.NeedsCare && n<Site.Ripe) farm.Beds[i]++;
                    }
        }

        void AssignField(Site farm,int index,Worker free)
        {
            int empty=GrainSeeds>0 ? Array.IndexOf(farm.Beds,0) : -1;
            int ripe=Array.IndexOf(farm.Beds,Site.Ripe);
            int dry=Array.IndexOf(farm.Beds,Site.NeedsCare);
            int bed=farm.SowFirst && empty>=0 ? empty : ripe>=0 ? ripe : dry>=0 ? dry : empty;
            if(SpaceFor(Good.Grain)==0) { farm.Status="Grain store full"; return; }
            if(Stocked(index,Good.Grain)) { farm.Status="Well stocked"; return; }
            if(bed<0) { farm.Status=farm.Sown ? "Grain growing" : "Needs grain seeds"; return; }
            Work job=bed==ripe ? Work.Harvest : bed==dry ? Work.TendField : Work.Sow;
            if(free==null) { farm.Status=job==Work.Harvest ? "Needs a harvester" : "Needs a farmer"; return; }
            farm.NextFarmer=(Workers.IndexOf(free)+1)%Workers.Count;
            free.Task=job;
            free.Field=bed;
            free.SiteIndex=index;
            free.Revision=-1;
            free.Timer=VillageWork(free,job==Work.Harvest ? 32 : 20);
            string task=(job==Work.Sow ? "Sowing" : job==Work.Harvest ? "Harvesting" : "Tending")+" bed "+(bed+1);
            free.Status=(job==Work.Harvest ? "Harvester · " : "Farmer · ")+task;
            farm.Status=free.Name+" · "+task;
        }

        void WorkField(Worker w,Site farm)
        {
            if(!Walk(w,farm.X,farm.Z+1) || --w.Timer>0) return;
            ref int bed=ref farm.Beds[w.Field];
            if(w.Task==Work.Sow && bed==0 && GrainSeeds>0)
            {
                GrainSeeds--;
                GardenSeeds = System.Math.Min(GardenSeeds,GrainSeeds);
                bed=1;
            }
            else if(w.Task==Work.TendField && bed==Site.NeedsCare) bed++;
            else if(w.Task==Work.Harvest && bed==Site.Ripe)
            {
                bed=0;
                w.Cargo=Good.Grain;
                w.CarriesSeed=true;
            }
            w.GoHome();
        }
    }
}
