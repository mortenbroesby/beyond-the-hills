using System;

namespace Hills
{
    // Search only the seven opening projects. The rest of the village still
    // contributes to seeded preferences, but stays fixed throughout the search.
    internal readonly struct ProjectSearch
    {
        readonly int seed,round,millStone,spareStone;
        readonly bool sparePlank;

        public ProjectSearch(int seed,int round,bool sparePlank,int millStone,int spareStone)
        {
            this.seed=seed;
            this.round=round;
            this.sparePlank=sparePlank;
            this.millStone=millStone;
            this.spareStone=spareStone;
        }

        const int Wood=1<<(int)Kind.Woodcutter;
        const int Timber=Wood | (1<<(int)Kind.Sawmill);
        const int Combinations=1<<((int)Kind.Cottage-(int)Kind.Woodcutter+1);

        bool CanAdd(Kind kind,int facts,int start)
        {
            int needs=kind switch
            {
                Kind.Woodcutter => 0,
                Kind.Sawmill => Wood,
                Kind.Cottage when sparePlank => 0,
                Kind.Windmill => Timber | (1<<(int)Kind.Farm),
                Kind.Bakery => Timber | (1<<(int)Kind.Windmill),
                _ => Timber
            };
            if((facts & needs)!=needs) return false;
            int price=Town.StoneCost(kind);
            if(price==0 || (facts & (1<<(int)Kind.Quarry))!=0) return true;
            int stone=kind==Kind.Sawmill ? millStone : spareStone;
            if((facts & ~start & (1<<(int)Kind.Windmill))!=0) stone-=Town.StoneCost(Kind.Windmill);
            return stone>=price;
        }

        public Kind FirstOrder(int start,int goal,int delayed)
        {
            Span<bool> seen=stackalloc bool[Combinations];
            seen.Clear();
            Span<(int Facts,int Cost,Kind First)> open=stackalloc (int,int,Kind)[Combinations];
            open[0]=(start,0,Kind.Hall);
            int count=1;
            while(count>0)
            {
                // Keep discovery order on equal costs, including after removal.
                int best=0;
                for(int i=1;i<count;i++)
                    if(open[i].Cost<open[best].Cost) best=i;
                var plan=open[best];
                if((plan.Facts & goal)==goal) return plan.First;
                count--;
                open.Slice(best+1,count-best).CopyTo(open.Slice(best));

                for(Kind kind=Kind.Woodcutter;kind<=Kind.Cottage;kind++)
                {
                    int bit=1<<(int)kind;
                    if((plan.Facts & bit)!=0 || (plan.First==Kind.Hall && (delayed & bit)!=0)) continue;
                    int next=plan.Facts|bit;
                    int index=(next>>(int)Kind.Woodcutter) & (Combinations-1);
                    if(seen[index] || !CanAdd(kind,plan.Facts,start)) continue;

                    // Every path entering this same set pays the same final
                    // step. The cheapest predecessor is popped first, so a
                    // later visit cannot improve the cost or win a tie.
                    seen[index]=true;
                    int cost=plan.Cost+100+(int)(SettlementOrder.Preference(seed,round,next)%10);
                    open[count++]=(next,cost,plan.First==Kind.Hall ? kind : plan.First);
                }
            }
            return Kind.Hall;
        }
    }
}
