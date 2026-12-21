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

        public bool AutomaticField(int index,bool harvest)
        {
            if(index<=0 || index>=Sites.Count || Sites[index].Kind!=Kind.Farm || !Sites[index].Complete) return false;
            if(harvest) Sites[index].HarvestFace=-1;
            else Sites[index].HutFace=-1;
            return true;
        }

        void AssignField(Site farm,int index,Worker free,bool appointment)
        {
            int empty=GrainSeeds>0 ? Array.IndexOf(farm.Beds,0) : -1;
            int ripe=Array.IndexOf(farm.Beds,Site.Ripe);
            int dry=Array.IndexOf(farm.Beds,Site.NeedsCare);
            int bed=farm.SowFirst && empty>=0 ? empty : ripe>=0 ? ripe : dry>=0 ? dry : empty;
            if(SpaceFor(Good.Grain)==0 && Customer(farm,Good.Grain)<0) { farm.Status="Grain store full"; return; }
            if(Stocked(index,Good.Grain) && Customer(farm,Good.Grain)<0) { farm.Status="Well stocked"; return; }
            if(bed<0) { farm.Status=farm.Sown ? "Grain growing" : "Needs grain seeds"; return; }
            Work job=bed==ripe ? Work.Harvest : bed==dry ? Work.TendField : Work.Sow;
            // Resolve the role after the bed. Never substitute an idle worker for a busy appointee.
            bool harvest=job==Work.Harvest;
            bool named=(harvest ? farm.HarvestFace : farm.HutFace)>=0;
            if(named!=appointment) return;
            if(named)
            {
                free=HutWorker(farm,harvest);
                if(free!=null && free.Task!=Work.Idle)
                {
                    farm.Status=free.Name+(free.Task is Work.Rest or Work.Sleeping ? " · resting" : " · finishing another job");
                    return;
                }
            }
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
            if(!Walk(w,farm.GateX,farm.GateZ) || --w.Timer>0) return;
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
                farm.Ready=Good.Grain;
                farm.ReadyCount=1;
                SendFood(farm,w);
                return;
            }
            w.GoHome();
        }
    }
}
