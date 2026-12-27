namespace Hills
{
    internal enum HelpOrder { TimberOnly, TimberThenFish, FishThenTimber }

    // Only the simulation applies orders and owns workers, sites and inventory.
    internal static class SettlementPolicy
    {
        public const int MinReviewTicks=10*20;
        const int RegularReviewTicks=33*20, ReviewVariation=4*20;
        public const int MaxReviewTicks=RegularReviewTicks+ReviewVariation;

        // A camp spends its first order on the hall. Check again during
        // the mill deliveries and when the first planks arrive.
        public static int ReviewInterval(int seed,int review,Difficulty mode,bool foundedVillage=false)
        {
            int minimum=review switch
            {
                1 when !foundedVillage && mode!=Difficulty.Easy => MinReviewTicks,
                2 when mode!=Difficulty.Easy => MinReviewTicks,
                >=3 and <6 when mode!=Difficulty.Easy => 12*20,
                >=2 and <8 => 16*20,
                _ => RegularReviewTicks
            };
            return minimum+(int)(SettlementOrder.Preference(seed,review,0x4D4159)%(ReviewVariation+1));
        }

        public static bool NeedsForager(int adults,bool squareOpen,int suppers) =>
            adults==2 ? suppers<=1 : adults>=3 && squareOpen;

        public static int BerryReserve(int villagers,int bedGoal,bool delegated) =>
            delegated && bedGoal>villagers ? 2*villagers+1 : villagers;

        public static HelpOrder Assistance(int villagers,int freshPortions,int suppers)
        {
            if(freshPortions>=2*villagers) return HelpOrder.TimberOnly;
            return suppers==0 ? HelpOrder.FishThenTimber : HelpOrder.TimberThenFish;
        }
    }
}
