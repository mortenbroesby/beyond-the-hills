namespace Hills
{
    public partial class Town
    {
        public const int StrikeTicks = 12;
        public const int ChopDuration = 3 * StrikeTicks;
        public int ChopTicks;

        // Only count work at a valid tree. StepControl owns the tree and cargo.
        public bool ChopReady(Worker w)
        {
            if (++ChopTicks >= ChopDuration)
            {
                ChopTicks = 0;
                return true;
            }
            w.Status = "Chopping · " + (1 + (ChopTicks - 1) / StrikeTicks) + " / 3";
            return false;
        }
    }
}
