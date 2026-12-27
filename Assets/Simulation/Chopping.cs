namespace Hills
{
    public partial class Town
    {
        public const int StrikeTicks = 12;
        public const int ChopDuration = 7 * StrikeTicks;
        public int ChopTicks;

        // Count only uninterrupted strikes at the target.
        public bool ChopReady(Worker w)
        {
            bool stone=Tool==PlotKind.Break;
            int strikes = !stone && w.Gear == Gear.Axe ? (w.IronTool ? 1 : 2) : 3;
            if(!stone) strikes+=TreeAt(Parent(TargetGX),Parent(TargetGZ)).ExtraStrikes;
            int rhythm = stone ? StrikeTicks : w.WorkTicks(Gear.Axe,StrikeTicks);
            if(SlowWork && DayTick%2!=0) return false;
            if (++ChopTicks >= strikes * rhythm)
            {
                ChopTicks = 0;
                return true;
            }
            w.Status = (stone ? "Breaking · " : "Chopping · ") + (1 + (ChopTicks - 1) / rhythm) + " / " + strikes;
            return false;
        }
    }
}
