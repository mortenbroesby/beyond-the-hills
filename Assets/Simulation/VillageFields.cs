using System;

namespace Hills
{
    public partial class Town
    {
        public bool RiverSoil((int x,int z) bed)
        {
            int distance=Math.Abs(bed.x-RiverX(bed.z))-HalfWidth(bed.z);
            return distance>0 && distance<=3 && SeaDistance(bed.x,bed.z)>0;
        }

        public int RiverBeds(int x,int z,int facing) =>
            (RiverSoil(Site.FrontBed(x,z,facing,0)) ? 1 : 0)+(RiverSoil(Site.FrontBed(x,z,facing,1)) ? 1 : 0);

        int FieldGrowth(int tick,bool barley,bool river,bool winter)
        {
            if(barley)
            {
                if(tick%2!=0) return 0;
                tick/=2;
            }
            if(winter) return WinterStep(tick) ? 1 : 0;
            return river && tick%4==0 ? 2 : 1;
        }

        // At most one dawn separates a planted bed from its next growth boundary.
        public int FieldTicks(Site farm,int i)
        {
            int n=farm.Beds[i];
            bool barley=farm.IsBarley(i);
            if(n<=0 || n>=Site.Ripe || (!barley && n==Site.NeedsCare)) return 0;
            int left=(!barley && n<Site.NeedsCare ? Site.NeedsCare : Site.Ripe)-n;
            bool river=RiverSoil(farm.BedAt(i)),winter=CurrentSeason==Season.Winter;
            int tick=DayTick,steps=0;
            while(left>0)
            {
                if(++tick==DaySeconds*20)
                {
                    tick=0;
                    if(DaysToChange==1) winter=NextSeason==Season.Winter;
                }
                left-=FieldGrowth(tick,barley,river,winter);
                steps++;
            }
            return steps;
        }

        // Growth stops at the care boundary. Only an on-site worker can advance it.
        void GrowFields()
        {
            foreach(var farm in Sites)
                if(farm.Kind==Kind.Farm && farm.Complete)
                {
                    if(farm.SowDelay>0) farm.SowDelay--;
                    for(int i=0;i<farm.Beds.Length;i++)
                    {
                        int n=farm.Beds[i];
                        if(n<=0 || n>=Site.Ripe) continue;
                        bool barley=farm.IsBarley(i);
                        if(!barley && n==Site.NeedsCare) continue;
                        int limit=!barley && n<Site.NeedsCare ? Site.NeedsCare : Site.Ripe;
                        int growth=FieldGrowth(DayTick,barley,RiverSoil(farm.BedAt(i)),CurrentSeason==Season.Winter);
                        farm.Beds[i]=Math.Min(limit,n+growth);
                    }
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
            if(farm.MayorField)
            {
                farm.MayorField=false;
                PlanGrain(index);
            }
            if(!farm.Extended) { farm.Status="Choose Fields to paint crops"; farm.Observation=SiteActivity.Order; return; }
            bool reserved=false;
            int sowing=0;
            foreach(var w in Workers)
            {
                if(w.Task==Work.Sow) sowing++;
                if(w.SiteIndex==index && w.Task is Work.Harvest or Work.CarrySheaf) reserved=true;
            }
            int empty=-1,ripe=-1,dry=-1,grass=-1;
            for(int n=0;n<farm.Field.Length;n++)
            {
                int i=(farm.NextBed+n)%farm.Field.Length;
                int growth=farm.Beds[i];
                if(growth!=0 && growth!=Site.Ripe && (growth!=Site.NeedsCare || farm.IsBarley(i))) continue;
                bool taken=false;
                foreach(var worker in Workers)
                    if(worker.SiteIndex==index && worker.Field==i && FieldJob(worker.Task)) { taken=true; break; }
                if(taken) continue;
                if(growth==Site.Ripe) { if(!reserved && ripe<0) ripe=i; }
                else if(growth==Site.NeedsCare) { if(dry<0) dry=i; }
                else if(farm.Policy!=Planting.Finish && !farm.Field[i].Spent)
                {
                    if(!farm.Field[i].Tilled) { if(grass<0) grass=i; }
                    else if(empty<0 && GrainSeeds>sowing && farm.SowDelay==0) empty=i;
                }
            }
            int bed=farm.SowFirst && empty>=0 ? empty : ripe>=0 ? ripe : dry>=0 ? dry : empty>=0 ? empty : grass;
            if(!Supply.HasSpace(Good.Grain) && Customer(farm,Good.Grain)<0) { farm.Observation=SiteActivity.Full; farm.Status="Grain store full"; return; }
            if(Stocked(index,Good.Grain) && Customer(farm,Good.Grain)<0) { farm.Observation=SiteActivity.Stocked; farm.Status="Well stocked"; return; }
            if(bed<0)
            {
                foreach(var active in Workers)
                    if(active.SiteIndex==index && FieldJob(active.Task)) { farm.Observation=AtWork(farm,active); return; }
                farm.Observation=farm.Sown || farm.SowDelay>0 ? SiteActivity.Growing :
                    farm.NextEmpty()<0 ? SiteActivity.Resting : SiteActivity.Seeds;
                farm.Status=farm.Sown ? "Grain growing" : farm.NextEmpty()<0 ? "Field resting" :
                farm.SowDelay>0 ? "Spacing sowings" : "Needs grain seeds";
                return;
            }
            Work job=bed==ripe ? Work.Harvest : bed==dry ? Work.TendField : bed==grass ? Work.Till : Work.Sow;
            // The planting farm retains sole custody of the job and its delivery gate.
            bool harvest=job==Work.Harvest;
            var booked=HutWorker(farm,harvest);
            if(appointment && booked==null) return;
            farm.Observation=SiteActivity.Labour;
            if(booked!=null && booked.Task==Work.Idle) free=booked;
            else
            {
                if(appointment) return; // Give every crew its own work first.
                if(booked!=null || free==null)
                {
                    Worker helper=null;
                    var plot=farm.BedAt(bed);
                    foreach(var neighbour in Sites)
                    {
                        if(neighbour==farm || neighbour.Kind!=Kind.Farm || !neighbour.Complete || neighbour.Suspended ||
                            !WithinFarm(neighbour,plot.x,plot.z)) continue;
                        var worker=HutWorker(neighbour,harvest) ?? free;
                        if(worker?.Task!=Work.Idle || TravelTime(neighbour.GateX,neighbour.GateZ,plot.x,plot.z)<0) continue;
                        helper=worker;
                        break;
                    }
                    free=helper;
                    if(free==null && booked!=null)
                    {
                        farm.Status=booked.Name+(booked.Task is Work.Rest or Work.Sleeping ? " · resting" : " · finishing another job");
                        return;
                    }
                }
            }
            if(free==null) { farm.Status=job==Work.Harvest ? "Needs a harvester" : "Needs a farmer"; return; }
            farm.NextFarmer=(Workers.IndexOf(free)+1)%Workers.Count;
            free.Task=job;
            free.Field=bed;
            farm.Observation=AtWork(farm,free);
            free.SiteIndex=index;
            free.Revision=-1;
            free.Timer=VillageWork(free,job==Work.Harvest ? 32 : job==Work.Till ? 40 : 20);
            string task=(job==Work.Till ? "Tilling" : job==Work.Sow ? "Sowing" : job==Work.Harvest ? "Harvesting" : "Tending")+" plot "+(bed+1);
            free.Status=(job==Work.Harvest ? "Harvester · " : "Farmer · ")+task;
            farm.Status=free.Name+" · "+task;
        }

        void WorkField(Worker w,Site farm)
        {
            if(w.Task==Work.CarrySheaf)
            {
                if(!Walk(w,farm.GateX,farm.GateZ)) return;
                w.Cargo=Good.None;
                w.CarriesSeed=false;
                GateHarvest(w,farm);
                return;
            }
            var (x,z)=farm.BedAt(w.Field);
            if(!Walk(w,x,z) || --w.Timer>0) return;
            ref int bed=ref farm.Beds[w.Field];
            if(w.Task==Work.Till && farm.Policy!=Planting.Finish)
            {
                farm.Field[w.Field].Tilled=true;
                farm.FieldRevision++;
            }
            else if(w.Task==Work.Sow && bed==0 && GrainSeeds>0 && farm.Policy!=Planting.Finish)
            {
                GrainSeeds--;
                GardenSeeds=Math.Min(GardenSeeds,GrainSeeds);
                bed=1;
                farm.NextBed=(w.Field+1)%farm.Beds.Length;
                farm.SowDelay=60;
            }
            else if(w.Task==Work.TendField && bed==Site.NeedsCare) bed++;
            else if(w.Task==Work.Harvest && bed==Site.Ripe)
            {
                bed=0;
                if(farm.Policy==Planting.Once) farm.Field[w.Field].Spent=true;
                Today.Produce(Good.Grain);
                w.Task=Work.CarrySheaf;
                w.Cargo=Good.Grain;
                w.CarriesSeed=true;
                w.Revision=-1;
                farm.Status=w.Status=w.Name+" to farm gate";
                return;
            }
            w.GoHome();
        }

        void GateHarvest(Worker w,Site farm)
        {
            farm.Ready=Good.Grain;
            farm.ReadyCount=1;
            farm.MadeToday++;
            SendFood(farm,w);
        }
    }
}
