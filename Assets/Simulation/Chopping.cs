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
            int strikes = w.Gear == Gear.Axe ? (w.IronTool ? 1 : 2) : 3;
            int rhythm = w.WorkTicks(Gear.Axe,StrikeTicks);
            if(SlowWork && DayTick%2!=0) return false;
            if (++ChopTicks >= strikes * rhythm)
            {
                ChopTicks = 0;
                return true;
            }
            w.Status = "Chopping · " + (1 + (ChopTicks - 1) / rhythm) + " / " + strikes;
            return false;
        }
    }
}
