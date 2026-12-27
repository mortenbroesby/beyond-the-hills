using System;
using System.Collections.Generic;

namespace Hills
{
    internal static class ConstructionWork
    {
        public static bool Staged(Site site,Good arriving=Good.None)
        {
            var cost=new BuildingCost(site.Kind);
            return !site.Complete && site.Planks+(arriving==Good.Plank ? 1 : 0)>=cost.Planks &&
                site.Stones+(arriving==Good.Stone ? 1 : 0)>=cost.Stone;
        }

        public static bool Deliver(Site site,Worker worker)
        {
            if(worker.Cargo==Good.Plank) site.Planks++;
            if(worker.Cargo==Good.Stone) site.Stones++;
            worker.Cargo=Good.None;
            if(Staged(site)) return true;
            worker.GoHome();
            return false;
        }

        public static int Duration(Site site,Worker worker)
        {
            int ticks=worker.Gear==Gear.Hammer ? (worker.IronTool ? 60 : 80) :
                worker.BorrowedHammer ? 120 : 360;
            return new BuildingCost(site.Kind).Planks*worker.WorkTicks(Gear.Hammer,ticks);
        }

        public static void Start(Site site,Worker worker,int duration,bool framing=false)
        {
            // Freeze the discount after tool, training and village adjustments.
            if(framing) duration=Math.Max(1,duration-duration/5);
            worker.Task=Work.Processing;
            worker.BuildTicks=duration;
            worker.Timer=Math.Max(1,(int)Math.Round(duration*(1-site.Progress)));
            worker.Status=worker.HasHammer ? "Hammering · "+site.Kind : "By hand · slow";
            site.Status=worker.Name+" building";
        }

        public static void Release(List<Worker> workers,int finished)
        {
            foreach(var builder in workers)
            {
                if(builder.SiteIndex!=finished) continue;
                if(builder.Task==Work.Processing) builder.Learn(Gear.Hammer);
                if(builder.Task==Work.Processing || builder.Task==Work.Out) builder.GoHome();
            }
        }

        // Only called after arrival. Finishing a site can release other builders in the same step.
        public static bool Advance(Site s,Worker w)
        {
            s.Progress+=1f/w.BuildTicks;
            w.Timer--;
            if(s.Progress<.99999f) return false;
            s.Progress=1;
            s.Complete=true;
            s.BuildPriority=0;
            s.Furnish();
            return true;
        }
    }
}
