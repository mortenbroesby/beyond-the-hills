using System;

namespace Hills
{
    public partial class Town
    {
        public bool RiverSoil((int x,int z) bed)
        {
            int distance=RiverDistance(bed.x,bed.z);
            return distance>0 && distance<=3 && SeaDistance(bed.x,bed.z)>0;
        }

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
            if(n<=0) return 0;
            int left=GrowthLimit(farm,i)-n;
            bool barley=farm.Field[i].Crop==Crop.Barley;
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

        // Only wheat waits for a farmer at the care boundary.
        static int GrowthLimit(Site farm,int i) =>
            farm.Field[i].Crop==Crop.Wheat && farm.Beds[i]<=Site.NeedsCare ? Site.NeedsCare : farm.RipeAt(i);

        void GrowFields()
        {
            foreach(var farm in Sites)
                if(farm.Kind==Kind.Farm && farm.Complete)
                {
                    if(farm.SowDelay>0) farm.SowDelay--;
                    for(int i=0;i<farm.Beds.Length;i++)
                    {
                        int n=farm.Beds[i];
                        if(n<=0) continue;
                        int limit=GrowthLimit(farm,i);
                        if(n>=limit) continue;
                        bool barley=farm.Field[i].Crop==Crop.Barley;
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
            int grainSowing=0,mixedSowing=0;
            foreach(var w in Workers)
            {
                if(w.Task==Work.Sow)
                {
                    if(Sites[w.SiteIndex].Field[w.Field].Crop.Grain()) grainSowing++;
                    else mixedSowing++;
                }
                if(w.SiteIndex==index && w.Task is Work.Harvest or Work.CarrySheaf) reserved=true;
            }
            // Roots go directly into the pantry, even if grain has no destination.
            bool full=!Supply.HasSpace(Good.Grain);
            bool stocked=Stocked(index,Good.Grain);
            bool grainBlocked=farm.Ready!=Good.None || farm.StockTarget>0 && stocked ||
                (full || stocked) && Customer(farm,Good.Grain)<0;
            int empty=-1,ripe=-1,dry=-1,grass=-1;
            bool rootOrder=false;
            int RootRank(int index) => (index-farm.NextRoot+farm.Field.Length)%farm.Field.Length;
            for(int n=0;n<farm.Field.Length;n++)
            {
                int i=(farm.NextBed+n)%farm.Field.Length;
                int growth=farm.Beds[i];
                Crop crop=farm.Field[i].Crop;
                if(crop.Grain() && grainBlocked) continue;
                if(!crop.Grain() && !farm.Field[i].Spent) rootOrder=true;
                if(growth!=0 && growth!=farm.RipeAt(i) && (growth!=Site.NeedsCare || crop!=Crop.Wheat)) continue;
                bool taken=false;
                foreach(var worker in Workers)
                    if(worker.SiteIndex==index && worker.Field==i && FieldJob(worker.Task)) { taken=true; break; }
                if(taken) continue;
                if(growth==farm.RipeAt(i)) { if(!reserved && ripe<0) ripe=i; }
                else if(growth==Site.NeedsCare) { if(dry<0) dry=i; }
                else if(farm.Policy!=Planting.Finish && !farm.Field[i].Spent)
                {
                    if(!farm.Field[i].Tilled) { if(grass<0) grass=i; }
                    else if(farm.SowDelay==0 && Seeds(crop)>(crop.Grain() ? grainSowing : mixedSowing))
                    {
                        // Grain sowings must not keep the only mixed seed cycling on the same root.
                        if(empty<0 || !crop.Grain() && !farm.Field[empty].Crop.Grain() && RootRank(i)<RootRank(empty)) empty=i;
                    }
                }
            }
            int bed=farm.SowFirst && empty>=0 ? empty : ripe>=0 ? ripe : dry>=0 ? dry : empty>=0 ? empty : grass;
            if(grainBlocked && !rootOrder && full) { farm.Observation=SiteActivity.Full; farm.Status="Grain store full"; return; }
            if(grainBlocked && !rootOrder) { farm.Observation=SiteActivity.Stocked; farm.Status="Well stocked"; return; }
            if(bed<0)
            {
                foreach(var active in Workers)
                    if(active.SiteIndex==index && FieldJob(active.Task)) { farm.Observation=AtWork(farm,active); return; }
                farm.Observation=farm.Sown || farm.SowDelay>0 ? SiteActivity.Growing :
                    farm.NextEmpty()<0 ? SiteActivity.Resting : SiteActivity.Seeds;
                farm.Status=farm.Sown ? "Crops growing" : farm.NextEmpty()<0 ? "Field resting" :
                farm.SowDelay>0 ? "Spacing sowings" : rootOrder && MixedSeeds==0 ? "Needs mixed seeds" : "Needs grain seeds";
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
            int ticks=job switch
            {
                Work.Harvest=>IsSnowGrower(free) ? 24 : 32,
                Work.Till=>40,
                _=>20
            };
            free.Timer=VillageWork(free,ticks);
            string task=(job==Work.Till ? "Tilling" : job==Work.Sow ? "Sowing" : job==Work.Harvest ? "Harvesting" : "Tending")+" plot "+(bed+1);
            free.Status=(job==Work.Harvest ? "Harvester · " : "Farmer · ")+task;
            farm.Status=free.Name+" · "+task;
        }

        void WorkField(Worker w,Site farm)
        {
            if(w.Task==Work.CarrySheaf)
            {
                if(!Walk(w,farm.GateX,farm.GateZ)) return;
                if(w.Produce!=Crop.None)
                {
                    StoreProduce(w);
                    farm.MadeToday++;
                    w.GoHome();
                    return;
                }
                w.Cargo=Good.None;
                w.CarriesSeed=false;
                GateHarvest(w,farm);
                return;
            }
            var (x,z)=farm.BedAt(w.Field);
            if(!Walk(w,x,z) || --w.Timer>0) return;
            ref int bed=ref farm.Beds[w.Field];
            Crop crop=farm.Field[w.Field].Crop;
            if(w.Task==Work.Till && farm.Policy!=Planting.Finish)
            {
                farm.Field[w.Field].Tilled=true;
            }
            else if(w.Task==Work.Sow && bed==0 && Seeds(crop)>0 && farm.Policy!=Planting.Finish)
            {
                if(crop.Grain())
                {
                    GrainSeeds--;
                    GardenSeeds=Math.Min(GardenSeeds,GrainSeeds);
                }
                else
                {
                    MixedSeeds--;
                    farm.NextRoot=(w.Field+1)%farm.Beds.Length;
                }
                farm.Field[w.Field].Stubble=false;
                bed=1;
                farm.NextBed=(w.Field+1)%farm.Beds.Length;
                farm.SowDelay=60;
            }
            else if(w.Task==Work.TendField && bed==Site.NeedsCare) bed++;
            else if(w.Task==Work.Harvest && bed==farm.RipeAt(w.Field))
            {
                bed=0;
                if(farm.Policy==Planting.Once) farm.Field[w.Field].Spent=true;
                if(crop.Grain())
                {
                    farm.Field[w.Field].Stubble=true;
                    Today.Produce(Good.Grain);
                    w.Cargo=Good.Grain;
                    w.CarriesSeed=true;
                }
                else w.Produce=crop;
                w.Task=Work.CarrySheaf;
                w.Revision=-1;
                farm.Status=w.Status=w.Name+" · "+crop+" to farm gate";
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
