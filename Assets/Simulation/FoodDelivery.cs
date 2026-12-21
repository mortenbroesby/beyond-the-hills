using System;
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

        // The worker is the claim. GoHome releases it and keeps any cargo in transit.
        public static void Begin(Worker w,Site source,List<Site> sites,int target)
        {
            if(w.Task is not (Work.Idle or Work.Harvest or Work.CarrySheaf or Work.Processing) ||
                w.Cargo!=Good.None || w.CarriesSeed || source.Ready==Good.None || source.ReadyCount<1)
                throw new InvalidOperationException("Invalid food assignment");
            w.SiteIndex=target;
            w.Product=source.Ready;
            w.PickupX=source.X;
            w.PickupZ=source.Z;
            w.Revision=-1;
            w.Task=Work.FetchFood;
            w.Status="Collecting "+w.Product;
            source.Status=w.Name+" collecting "+w.Product;
            if(target>0) sites[target].Status=w.Product+" incoming";
        }

        public static bool CanLoad(Worker w,Site source) =>
            w.Task==Work.FetchFood && w.Cargo==Good.None && !w.CarriesSeed &&
            source.X==w.PickupX && source.Z==w.PickupZ && !source.Suspended &&
            source.Ready==w.Product && source.ReadyCount>0;

        public static void Load(Worker w,Site source,List<Site> sites)
        {
            if(!CanLoad(w,source)) throw new InvalidOperationException("Invalid food pickup");
            w.Cargo=source.Ready;
            w.CarriesSeed=w.Cargo==Good.Grain;
            if(--source.ReadyCount==0) source.Ready=Good.None;
            w.Revision=-1;
            if(w.SiteIndex==0) w.GoHome();
            else
            {
                w.Task=Work.DeliverFood;
                w.Status=w.Cargo+" to "+sites[w.SiteIndex].Kind;
            }
        }

        public static bool Loaded(Worker w) =>
            w.Task==Work.DeliverFood && w.SiteIndex>0 && w.Cargo!=Good.None &&
            w.Cargo==w.Product && w.CarriesSeed==(w.Cargo==Good.Grain);

        public static void HandOff(Worker w,List<Site> sites,ref int grainSeeds)
        {
            if(!Loaded(w) || !Accepts(sites[w.SiteIndex],w.Cargo))
                throw new InvalidOperationException("Invalid food handoff");
            sites[w.SiteIndex].Stores[(int)w.Cargo]++;
            if(w.CarriesSeed) { grainSeeds++; w.CarriesSeed=false; }
            w.Cargo=Good.None;
            w.GoHome();
        }
    }
}
