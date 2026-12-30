using System;
using System.Collections.Generic;

namespace Hills
{
    public partial class Town
    {
        // A suggestion for a sustainable bread line. Inspection never reserves a site or stock.
        public (Kind Kind,int Index) BreadStep()
        {
            if(!HallReady) return (Kind.Hall,0);
            bool Running(int index) => index>=0 && Sites[index].Complete && !Sites[index].Suspended;
            int Find(Kind kind)
            {
                int best=-1;
                for(int i=1;i<Sites.Count;i++)
                {
                    var site=Sites[i];
                    if(site.Kind!=kind) continue;
                    if(best<0 || (!Running(best) && Running(i))) best=i;
                    if(Running(i) && (site.ReadyCount>0 ||
                        kind==Kind.Bakery && (site.Stores[(int)Good.Flour]>0 || Baking(site)) ||
                        kind==Kind.Windmill && site.Stores[(int)Good.Grain]>0)) return i;
                }
                return best;
            }
            int oven=Find(Kind.Bakery),mill=Find(Kind.Windmill),farm=Find(Kind.Farm);
            bool Supplied(Good good,int supplier,int customer) =>
                Available(good)>0 || Carried(good)>0 ||
                supplier>=0 && Sites[supplier].Ready==good && Sites[supplier].ReadyCount>0 ||
                customer>=0 && Sites[customer].Stores[(int)good]>0;
            if(oven>=0 && (Baking(Sites[oven]) || Sites[oven].ReadyCount>0)) return (Kind.Bakery,oven);
            bool flour=Supplied(Good.Flour,mill,oven);
            bool grain=Supplied(Good.Grain,farm,mill);
            Kind target=flour ? Kind.Bakery : grain ? Kind.Windmill :
                !Running(farm) ? Kind.Farm : !Running(mill) ? Kind.Windmill :
                !Running(oven) ? Kind.Bakery : Kind.Farm;
            int index=target==Kind.Farm ? farm : target==Kind.Windmill ? mill : oven;
            if(index>=0) return (target,index);
            int wood=Find(Kind.Woodcutter);
            if(!Running(wood)) return (Kind.Woodcutter,wood);
            int saw=Find(Kind.Sawmill);
            if(!Running(saw)) return (Kind.Sawmill,saw);
            if(StoneCost(target)>0 && Projects().Left.Stone<StoneCost(target))
                return (Kind.Quarry,Find(Kind.Quarry));
            return (target,-1);
        }

        public bool Baking(Site site)
        {
            if(site.Kind!=Kind.Bakery || !site.Complete || site.Suspended) return false;
            foreach(var w in Workers)
                if(w.Task==Work.Processing && w.Product==Good.Bread && Sites[w.SiteIndex]==site)
                    return true;
            return false;
        }

        static bool FoodSite(Site s) => s.Kind is Kind.Farm or Kind.Windmill or Kind.Bakery;
        // Physical proximity for planning. Customer chooses a delivery when a batch is ready.
        public int FoodDistance(int x,int z,int facing,Kind neighbour)
        {
            int gx=GateX(x,facing),gz=GateZ(z,facing),best=int.MaxValue;
            foreach(var s in Sites)
            {
                if(s.Kind!=neighbour || !s.Complete || s.Suspended || !GateReachable(s)) continue;
                int distance=System.Math.Abs(gx-s.GateX)+System.Math.Abs(gz-s.GateZ);
                if(distance<best) best=distance;
            }
            return best==int.MaxValue ? -1 : best;
        }

        bool GateReachable(Site s)
        {
            if(s.ReachableAtRevision==MapRevision) return true;
            if(s.BlockedAtRevision==MapRevision) return false;
            if(TravelTime(HomeX,HomeZ,s.GateX,s.GateZ)<0) { s.BlockedAtRevision=MapRevision; return false; }
            s.ReachableAtRevision=MapRevision;
            return true;
        }

        internal enum FoodOption { Ineligible, Stocked, Reserved, Blocked, NoRoute, Reachable, Priority, Candidate, Selected }
        partial void ObserveFood(Site source,Good good,int site,FoodOption result,float cost);

        // A job owns the receiver until delivery. No separate stock or reservation ledger.
        int Customer(Site source,Good good,bool anyReachable=false,Worker carrier=null)
        {
            if(good is not (Good.Grain or Good.Flour)) return -1;
            Span<int> ovens=stackalloc int[BatchOptions.Limit];
            int count=0;
            bool compare=good==Good.Flour && carrier!=null && carrier.Task==Work.Idle &&
                DayTick<SupperTick && HaulPriority==0 && Priority==0 && source.HutFace<0 && source.StockTarget==0;
            int best=-1;
            float shortest=float.MaxValue;
            // Visit the preferred receiver once, then preserve site order on ties.
            for(int order=0;order<Sites.Count;order++)
            {
                int i=DeliveryIndex(order);
                if(i==0) continue; // Hall storage is a separate fallback.
                var s=Sites[i];
                if(!FoodDelivery.Accepts(s,good))
                {
                    ObserveFood(source,good,i,FoodOption.Ineligible,-1);
                    continue;
                }
                if(Stocked(i,ProductionCatalog.Building(s.Kind).Product))
                {
                    ObserveFood(source,good,i,FoodOption.Stocked,-1);
                    continue;
                }
                if(Claims.FoodReceiverBusy(i))
                {
                    ObserveFood(source,good,i,FoodOption.Reserved,-1);
                    continue;
                }
                if(!GateReachable(s))
                {
                    ObserveFood(source,good,i,FoodOption.Blocked,-1);
                    continue;
                }
                float time=TravelTime(source.GateX,source.GateZ,s.GateX,s.GateZ);
                if(time<0)
                {
                    ObserveFood(source,good,i,FoodOption.NoRoute,time);
                    continue;
                }
                if(anyReachable || i==HaulPriority)
                {
                    ObserveFood(source,good,i,anyReachable ? FoodOption.Reachable : FoodOption.Priority,time);
                    return i;
                }
                ObserveFood(source,good,i,FoodOption.Candidate,time);
                if(compare)
                {
                    if(count==ovens.Length || s.HutFace>=0 || s.StockTarget!=0) compare=false;
                    else ovens[count++]=i;
                }
                if(time>=shortest) continue;
                best=i;
                shortest=time;
            }
            if(good==Good.Flour && carrier!=null) ObserveReceipt(best,best,0,0);
            if(compare && count>1)
                best=SupperOven(source,carrier,best,ovens.Slice(0,count),ref shortest);
            ObserveFood(source,good,best,FoodOption.Selected,best<0 ? -1 : shortest);
            return best;
        }

        partial void ObserveReceipt(int nearest,int selected,int first,int other);

        // Only divert a new automatic pickup if its normal trip misses supper entirely.
        // The worker loop remains the sole owner of both the claim and later staffing.
        int SupperOven(Site source,Worker carrier,int nearest,ReadOnlySpan<int> ovens,ref float tripSeconds)
        {
            if(PostIndex>=0 || FullSuppers()>0 || !CanStaffHut(Workers.IndexOf(carrier))) return nearest;
            var roster=DispatchRoster();
            Worker baker=null;
            // All ovens have the same employment score. Keep the roster tie order.
            for(int i=0;i<Adults;i++)
            {
                var w=Workers[i];
                if(w==carrier || !roster.Available(w)) continue;
                if(!CanStaffHut(i)) return nearest;
                baker=w;
                break;
            }
            if(baker==null) return nearest;
            var options=CompareOvens(Sites.IndexOf(source),ovens,new BatchCrew(carrier,baker,carrier),SupperTick);
            int current=ovens.IndexOf(nearest);
            if(current<0 || options.Count==0 || options[current].Units>0) return nearest;
            int winner=current;
            for(int i=0;i<options.Count;i++)
            {
                var option=options[i];
                if(option.Status!=BatchStatus.Conditional) return nearest;
                if(option.Units>0 && option.First<options[winner].First) winner=i;
            }
            if(winner!=current) tripSeconds=(options[winner].Input-options[winner].Pickup)/20f;
            ObserveReceipt(nearest,ovens[winner],options[current].First,options[winner].First);
            return ovens[winner];
        }

        int DeliveryRoom(Good good,Worker ownClaim=null) => SpaceFor(good)-Claims.Inbound(good,ownClaim);

        static bool Fetching(Worker w,Site s) => w.Task==Work.FetchFood && w.PickupX==s.X && w.PickupZ==s.Z;

        // The hauling assignment survives a diversion to the hall. Food
        // still travels one unit at a time, independently of two-log carts.
        public bool UsesFoodCart(Worker w) => w.HaulTrip>0 && Learned(Study.Handcarts) &&
            (w.Task==Work.FetchFood || w.Task is Work.DeliverFood or Work.Back &&
                w.Cargo is Good.Grain or Good.Flour or Good.Bread);

        // GoHome invalidates a route immediately but the last step can
        // still point at the old receiver until the next junction.
        public bool ApproachingFoodGate(Worker w)
        {
            if(!UsesFoodCart(w) || w.Revision<0 || w.Cursor>=w.Path.Count) return false;
            var gate=w.Task==Work.FetchFood ? FoodSource(w) : Sites[w.Task==Work.Back ? 0 : w.SiteIndex];
            return gate!=null && w.Path[w.Path.Count-1]==Cell(gate.GateX,gate.GateZ);
        }

        // A choice lasts only until this call commits the trip. Earlier jobs in
        // this tick already own their slots and receivers through Worker.Task.
        (Worker carrier,int slot) ChooseFoodCarrier(Site source,Worker producer)
        {
            int post=PostIndex;
            if(post>0 && Sites[post].Complete && !Sites[post].Suspended)
            {
                var porter=FreePorter(Roster(true),excludeHuts:true);
                if(porter.carrier!=null) return porter;
            }
            if(producer!=null) return (producer,0);
            var named=HutWorker(source,source.Kind==Kind.Farm);
            if(named!=null) return (named.Task==Work.Idle ? named : null,0);

            // Avoid an empty walk without routing every candidate across the map.
            Worker first=null;
            int x=source.GateX,z=source.GateZ;
            for(int i=0;i<Workers.Count;i++)
            {
                var w=Workers[i];
                if(w.Task!=Work.Idle || w.Adventurer || i==Controlled) continue;
                if(w.X==x && w.Z==z) return (w,0);
                first??=w;
            }
            return (first,0);
        }

        int FoodDestination(Site source,Worker carrier)
        {
            Good good=source.Ready;
            // A waiting source only needs to know whether any destination has
            // room. Don't search routes to ovens until someone can leave.
            if(carrier==null) return DeliveryRoom(good)>0 ? 0 : Customer(source,good,anyReachable:true);
            int target=Customer(source,good,carrier:carrier);
            if(target>0) return target;
            return DeliveryRoom(good)>0 && GateReachable(source) ? 0 : -1;
        }

        void SendFood(Site source,Worker producer=null)
        {
#if VALLEY_PROFILE
            PickupDecisions++;
#endif
            var (carrier,slot)=ChooseFoodCarrier(source,producer);
            int target=FoodDestination(source,carrier);
            if(target<0)
            {
                producer?.GoHome();
                source.Observation=SiteActivity.Full;
                source.Status="Waiting for storage";
                return;
            }
            if(carrier==null)
            {
                source.Observation=SiteActivity.Pickup;
                source.Status="Waiting for pickup";
                return;
            }
            if(slot>0) carrier.HaulTrip=slot;
            if(carrier!=producer) producer?.GoHome();
#if VALLEY_PROFILE
            PickupClaims++;
#endif
            FoodDelivery.Begin(carrier,source,Sites,target);
            if(carrier==producer) LoadFood(carrier,source);
        }

        void LoadFood(Worker w,Site source)
        {
            var destination=Sites[w.SiteIndex];
            FoodDelivery.Load(w,source,Sites);
            BeginDelivery(w,source,destination);
        }

        public int FoodPickupNumber(Worker w) => w.Task==Work.FetchFood ? FoodSource(w)?.Number ?? 0 :
            w.Task is Work.DeliverFood or Work.Back && w.Cargo is Good.Grain or Good.Flour or Good.Bread ? w.FoodOrigin : 0;

        Site FoodSource(Worker w)
        {
            foreach(var s in Sites)
                if(s.X==w.PickupX && s.Z==w.PickupZ) return s;
            return null;
        }

        void CarryFood(Worker w)
        {
            var target=Sites[w.SiteIndex];
            if(w.SiteIndex!=0 && (!FoodDelivery.Accepts(target,w.Product) || !GateReachable(target))) { w.GoHome(); return; }
            if(w.Task==Work.FetchFood)
            {
                var source=FoodSource(w);
                if(source==null || !FoodDelivery.CanLoad(w,source) || !GateReachable(source)) { w.GoHome(); return; }
                if(!Walk(w,source.GateX,source.GateZ)) return;
                // Public chests may have filled while the porter walked to the gate.
                if(w.SiteIndex==0 && DeliveryRoom(w.Product,w)<=0) { w.GoHome(); return; }
                LoadFood(w,source);
                return;
            }
            if(!Walk(w,target.GateX,target.GateZ)) return;
            ReceiveDelivery(w,target);
            FoodDelivery.HandOff(w,Sites,ref GrainSeeds);
        }

        public int FoodRackCapacity(Site site) => site.Kind switch
        {
            Kind.Bakery => ProductionCatalog.Batch(Good.Bread).Yield+(Learned(Study.BatchBaking) ? 1 : 0),
            Kind.Windmill => ProductionCatalog.Batch(Good.Flour).Yield+(Learned(Study.Milling) ? 1 : 0),
            Kind.Farm => 1,
            _ => 0
        };

        public bool ValidBreadRoutes()
        {
            var pickups=new HashSet<(int,int)>();
            var targets=new HashSet<int>();
            foreach(var s in Sites)
            {
                if(s.NextBreadBonus && (s.Kind!=Kind.Bakery || !s.Complete || !Learned(Study.BatchBaking))) return false;
                if(!FoodSite(s)) continue;
                Good output=ProductionCatalog.Building(s.Kind).Product;
                if(s.Ready!=Good.None && (s.Ready!=output || !s.Complete)) return false;
                // A pending bonus means the last batch was ordinary.
                int capacity=FoodRackCapacity(s)-(s.NextBreadBonus ? 1 : 0);
                if(s.ReadyCount<0 || s.ReadyCount>capacity || (s.Ready==Good.None)!=(s.ReadyCount==0)) return false;
                foreach(var g in new[]{Good.Grain,Good.Flour,Good.Bread})
                {
                    int limit=s.Kind==Kind.Windmill && g==Good.Grain ? 1 : s.Kind==Kind.Bakery && g==Good.Flour ? 1 : 0;
                    if(s.Stores[(int)g]<0 || s.Stores[(int)g]>limit) return false;
                }
            }
            foreach(var w in Workers)
            {
                if(w.Task is not (Work.FetchFood or Work.DeliverFood)) continue;
                if(w.Adventurer || w.CartLog || !w.Freight.Empty || w.SiteIndex<0 || w.SiteIndex>=Sites.Count || w.Product is not (Good.Grain or Good.Flour or Good.Bread)) return false;
                if(w.SiteIndex!=0 && (!FoodDelivery.Accepts(Sites[w.SiteIndex],w.Product) || !targets.Add(w.SiteIndex))) return false;
                if(w.Task==Work.FetchFood)
                {
                    var s=FoodSource(w);
                    if(s==null || !FoodSite(s) || !FoodDelivery.CanLoad(w,s) || !pickups.Add((s.X,s.Z))) return false;
                }
                else if(!FoodDelivery.Loaded(w)) return false;
            }
            return true;
        }
    }
}
