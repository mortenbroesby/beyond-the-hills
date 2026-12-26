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
