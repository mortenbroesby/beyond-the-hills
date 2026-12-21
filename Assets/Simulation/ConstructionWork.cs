namespace Hills
{
    internal static class ConstructionWork
    {
        public static bool Staged(Site site) => !site.Complete && site.Planks>0 &&
            site.Stones>=ConstructionPlanner.StoneCost(site.Kind);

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
