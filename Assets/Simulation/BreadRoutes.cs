using System.Collections.Generic;

namespace Hills
{
    internal static class FoodDelivery
    {
        public static bool Accepts(Site s,Good g) => s.Complete && !s.Suspended && s.Ready==Good.None &&
            s.Stores[(int)g]==0 && (g==Good.Grain && s.Kind==Kind.Windmill ||
            g==Good.Flour && s.Kind==Kind.Bakery && s.Stores[(int)Good.Bread]==0);

        public static bool Reserved(List<Worker> workers,int index)
        {
            foreach(var w in workers)
                if(w.SiteIndex==index && w.Task is Work.Out or Work.Processing or Work.FetchFood or Work.DeliverFood)
                    return true;
            return false;
        }
    }

    public partial class Town
    {
        public bool Baking(Site site)
        {
            if(site.Kind!=Kind.Bakery || !site.Complete || site.Suspended) return false;
            foreach(var w in Workers)
                if(w.Task==Work.Processing && w.Product is Good.Bread or Good.Biscuit && Sites[w.SiteIndex]==site)
                    return true;
            return false;
        }

        static bool FoodSite(Site s) => s.Kind is Kind.Farm or Kind.Windmill or Kind.Bakery;
        bool GateReachable(Site s)
        {
            if(s.ReachableAtRevision==MapRevision) return true;
            if(s.BlockedAtRevision==MapRevision) return false;
            if(TravelTime(0,1,s.GateX,s.GateZ)<0) { s.BlockedAtRevision=MapRevision; return false; }
            s.ReachableAtRevision=MapRevision;
            return true;
        }

        // A job owns the receiver until delivery. No separate stock or reservation ledger.
        int Customer(Site source,Good good)
        {
            if(good is not (Good.Grain or Good.Flour)) return -1;
            int best=-1;
            float shortest=float.MaxValue;
            for(int i=1;i<Sites.Count;i++)
            {
                var s=Sites[i];
                if(!FoodDelivery.Accepts(s,good) || Stocked(i,ProductionCatalog.Building(s.Kind).Product) || !GateReachable(s)) continue;
                if(good==Good.Flour && Recipe && BakeBiscuits && Available(Good.Bread)>=4 && Available(Good.Biscuit)<6) continue;
                if(FoodDelivery.Reserved(Workers,i)) continue;
                float time=TravelTime(source.GateX,source.GateZ,s.GateX,s.GateZ);
                if(time<0 || (i!=HaulPriority && time>=shortest)) continue;
                if(i==HaulPriority) return i;
                best=i;
                shortest=time;
            }
            return best;
        }

        bool HallRoom(Good good,Worker ownClaim=null)
        {
            int room=SpaceFor(good);
            foreach(var w in Workers)
                if(w.Task==Work.Back && w.Cargo==good) room-=w.LoadCount;
                else if(w!=ownClaim && w.Task==Work.FetchFood && w.SiteIndex==0 && w.Product==good) room--;
            return room>0;
        }

        static bool Fetching(Worker w,Site s) => w.Task==Work.FetchFood && w.PickupX==s.X && w.PickupZ==s.Z;

        void SendFood(Site source,Worker producer=null)
        {
            Good good=source.Ready;
            int target=Customer(source,good);
            if(target<0)
            {
                if(!HallRoom(good) || !GateReachable(source))
                {
                    producer?.GoHome();
                    source.Status="Waiting for storage";
                    return;
                }
                target=0;
            }
            Worker carrier=null;
            int post=PostIndex;
            if(post>0 && Sites[post].Complete && !Sites[post].Suspended)
                foreach(var w in Workers)
                    if(w.Task==Work.Idle && FreeHaulSlot(w)>0 && !HasHut(w))
                    {
                        carrier=w;
                        w.HaulTrip=FreeHaulSlot(w);
                        break;
                    }
            if(carrier==null && producer!=null) carrier=producer;
            if(carrier==null)
            {
                var named=HutWorker(source,source.Kind==Kind.Farm);
                carrier=named ?? Workers.Find(w=>w.Task==Work.Idle && !w.Adventurer);
                if(carrier==null || carrier.Task!=Work.Idle) { source.Status="Waiting for pickup"; return; }
            }
            if(carrier!=producer) producer?.GoHome();
            carrier.SiteIndex=target;
            carrier.Product=good;
            carrier.PickupX=source.X;
            carrier.PickupZ=source.Z;
            carrier.Revision=-1;
            carrier.Task=Work.FetchFood;
            carrier.Status="Collecting "+good;
            source.Status=carrier.Name+" collecting "+good;
            if(target>0) Sites[target].Status=good+" incoming";
            if(carrier==producer) LoadFood(carrier,source);
        }

        void LoadFood(Worker w,Site source)
        {
            w.Cargo=source.Ready;
            w.CarriesSeed=w.Cargo==Good.Grain;
            if(--source.ReadyCount==0) source.Ready=Good.None;
            w.Revision=-1;
            if(w.SiteIndex==0) w.GoHome();
            else
            {
                w.Task=Work.DeliverFood;
                w.Status=w.Cargo+" to "+Sites[w.SiteIndex].Kind;
            }
        }

        void CarryFood(Worker w)
        {
            var target=Sites[w.SiteIndex];
            if(w.SiteIndex!=0 && (!FoodDelivery.Accepts(target,w.Product) || !GateReachable(target))) { w.GoHome(); return; }
            if(w.Task==Work.FetchFood)
            {
                var source=Sites.Find(s=>s.X==w.PickupX && s.Z==w.PickupZ);
                if(source==null || source.Suspended || source.Ready!=w.Product || !GateReachable(source)) { w.GoHome(); return; }
                if(!Walk(w,source.GateX,source.GateZ)) return;
                // Public chests may have filled while the porter walked to the gate.
                if(w.SiteIndex==0 && !HallRoom(w.Product,w)) { w.GoHome(); return; }
                LoadFood(w,source);
                return;
            }
            if(!Walk(w,target.GateX,target.GateZ)) return;
            target.Stores[(int)w.Cargo]++;
            if(w.CarriesSeed) { GrainSeeds++; w.CarriesSeed=false; }
            w.Cargo=Good.None;
            w.GoHome();
        }

        public bool ValidBreadRoutes()
        {
            var pickups=new HashSet<(int,int)>();
            var targets=new HashSet<int>();
            foreach(var s in Sites)
            {
                if(!FoodSite(s)) continue;
                Good output=ProductionCatalog.Building(s.Kind).Product;
                if(s.Ready!=Good.None && (s.Ready!=output && !(s.Kind==Kind.Bakery && s.Ready==Good.Biscuit) || !s.Complete)) return false;
                int capacity=s.Kind==Kind.Farm ? 1 : ProductionCatalog.Batch(s.Ready==Good.None ? output : s.Ready).Yield+(s.Kind==Kind.Windmill ? 1 : 0);
                if(s.ReadyCount<0 || s.ReadyCount>capacity || (s.Ready==Good.None)!=(s.ReadyCount==0)) return false;
                foreach(var g in new[]{Good.Grain,Good.Flour,Good.Bread})
                {
                    int limit=s.Kind==Kind.Windmill && g==Good.Grain ? 1 : s.Kind==Kind.Bakery && g==Good.Flour ? 1 :
                        s.Kind==Kind.Bakery && g==Good.Bread ? ProductionCatalog.Batch(Good.Biscuit).Amount : 0;
                    if(s.Stores[(int)g]<0 || s.Stores[(int)g]>limit) return false;
                }
            }
            foreach(var w in Workers)
            {
                if(w.Task is not (Work.FetchFood or Work.DeliverFood)) continue;
                if(w.Adventurer || w.CartLog || !w.Freight.Empty || w.SiteIndex<0 || w.SiteIndex>=Sites.Count || w.Product is not (Good.Grain or Good.Flour or Good.Bread or Good.Biscuit)) return false;
                if(w.SiteIndex!=0 && (!FoodDelivery.Accepts(Sites[w.SiteIndex],w.Product) || !targets.Add(w.SiteIndex))) return false;
                if(w.Task==Work.FetchFood)
                {
                    var s=Sites.Find(p=>p.X==w.PickupX && p.Z==w.PickupZ);
                    if(w.Cargo!=Good.None || s==null || !FoodSite(s) || s.Suspended || s.Ready!=w.Product || !pickups.Add((s.X,s.Z))) return false;
                }
                else if(w.SiteIndex==0 || w.Cargo!=w.Product || w.CarriesSeed!=(w.Cargo==Good.Grain)) return false;
            }
            return true;
        }
    }
}
