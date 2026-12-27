namespace Hills
{
    internal static class ProductionWork
    {
        public static void Finish(Site s,Good product,StudyRules studies,EconomyDay today,ref int millGifts,Fitting fitting,bool richStone=false)
        {
            var batch = ProductionCatalog.Batch(product);
            if (batch.Input != Good.None) s.Stores[(int)batch.Input] -= batch.Amount;
            s.Ready = product;
            s.ReadyCount = batch.Yield;
            if(richStone && product==Good.Stone) s.ReadyCount++;
            if((product==Good.Plank && studies.Learned(Study.Sawing)) ||
                (product==Good.Stone && fitting==Fitting.Gold) ||
                (product==Good.Flour && studies.Learned(Study.Milling))) s.ReadyCount++;
            if(product==Good.Bread)
            {
                if(studies.Learned(Study.BatchBaking))
                {
                    if(s.NextBreadBonus) s.ReadyCount++;
                    s.NextBreadBonus=!s.NextBreadBonus;
                }
                today.Baked+=s.ReadyCount;
            }
            if(product==Good.Plank && millGifts>0) { s.ReadyCount++; millGifts--; }
            if(batch.Input!=Good.None) today.Consume(batch.Input,batch.Amount);
            today.Produce(product,s.ReadyCount);
            s.MadeToday+=s.ReadyCount;
        }
    }
}
