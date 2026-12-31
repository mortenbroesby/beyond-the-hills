using System;

namespace Hills
{
    public partial class Town
    {
        public int SawTicks(int x,int z,int facing=0)
        {
            int ticks=ProductionCatalog.Batch(Good.Plank).Ticks;
            return CraftTicks(RegionalCraft.Millwrights,MillBank(x,z,facing)==0 ? ticks : ticks*3/4);
        }

        public int QuarryBatchTicks(Worker w) =>
            VillageWork(w,CraftTicks(RegionalCraft.Stonecutters,w.QuarryTicks(ProductionCatalog.Batch(w.Product).Ticks)));

        void StartBatch(Worker w,Site s)
        {
            if(s.Feeder && (s.Ready==Good.None || DeliveryRoom(Good.Plank,w)<=0))
            { w.GoHome(); return; }
            if (w.Cargo != Good.None) s.Stores[(int)w.Cargo]++;
            w.Cargo = Good.None;
            if (s.Ready != Good.None) { Collect(w, s); return; }
            var recipe = ProductionCatalog.Batch(w.Product);
            if (s.Stores[(int)recipe.Input] < recipe.Amount) { w.GoHome(); return; }
            w.Timer = w.Product==Good.Plank ? SawTicks(s.X,s.Z,s.Facing) : recipe.Ticks;
            if(s.Kind==Kind.Sawmill) ProductionWork.SetDrive(w);
            w.Task = Work.Processing;
            // As with the saw, the craft choice is frozen for this batch.
            w.Stonecutting=s.Kind==Kind.Quarry && RiverCraft==RegionalCraft.Stonecutters;
            w.Timer = s.Kind==Kind.Quarry ? QuarryBatchTicks(w) : VillageWork(w,w.Timer);
            s.Status=w.Status="Making "+w.Product;
        }

        void ProcessBatch(Worker w,Site s)
        {
            bool motor=s.Kind==Kind.Sawmill && HasPowerEquipment && driven.Contains(w);
            bool shaft=s.Kind!=Kind.Sawmill && s.Adapter && HasPowerEquipment && driven.Contains(w);
            if(!ProductionWork.Advance(w,motor,shaft || s.DistrictKit && DriveRunning(s))) return;
            if(w.Product==Good.Copper)
            {
                if(!CopperLeft) { w.GoHome(); return; }
                Veins[0]--;
            }
            if(s.Kind==Kind.Quarry && w.Product==Good.Stone && s.QuarryCuts<Site.QuarryLimit)
                s.QuarryCuts++;
            s.RichPairReady=w.Product==Good.Stone && CutSeam(s);
            ProductionWork.Finish(s,w.Product,Studies,Today,ref MillGifts,w.Fitted,s.RichPairReady);
            RememberBatch(w);
            if(FoodSite(s)) SendFood(s,w);
            else Collect(w,s);
        }

        void Collect(Worker w, Site s)
        {
            if(s.Ready==Good.Copper && DeliveryRoom(Good.Copper)<=0) { w.GoHome(); return; }
            if(s.Ready==Good.Stone)
            {
                int room=DeliveryRoom(Good.Stone);
                if(room<=0) { w.GoHome(); return; }
                w.PairedStone=s.RichPairReady && room>=2;
                s.RichPairReady=false;
            }
            s.ReadyCount-=w.PairedStone ? 2 : 1;
            if(s.ReadyCount==0) s.Ready=Good.None;
            w.Cargo = w.Product;
            BeginDelivery(w,s,Sites[0]);
            w.GoHome();
            if(w.PairedStone) w.Status="Carrying 2 stone";
        }
    }

    internal static class ProductionWork
    {
        internal static int SawBoost(int ticks) => Math.Max(0,4*ticks/ProductionCatalog.Batch(Good.Plank).Ticks-2);

        internal static void SetDrive(Worker w)
        {
            // Freeze drive ratios at the start of this batch, just like the ordinary timer.
            w.SawBoost=SawBoost(w.Timer);
            w.SawRemainder=0;
        }

        internal static bool Advance(Worker w,bool motor,bool extraTick)
        {
            if(motor)
            {
                w.SawRemainder+=w.SawBoost;
                w.Timer-=w.SawRemainder/2;
                w.SawRemainder%=2;
            }
            if(extraTick) w.Timer--;
            return --w.Timer<=0;
        }

        internal static int PlankYield(StudyRules studies,int millGifts) =>
            ProductionCatalog.Batch(Good.Plank).Yield+(studies.Learned(Study.Sawing) ? 1 : 0)+(millGifts>0 ? 1 : 0);

        internal static int Output(Site s,Good product,StudyRules studies,int millGifts,Fitting fitting,bool richStone)
        {
            if(product==Good.Plank) return PlankYield(studies,millGifts);
            int units=ProductionCatalog.Batch(product).Yield;
            if(richStone && product==Good.Stone) units++;
            if((product==Good.Stone && fitting==Fitting.Gold) ||
                (product==Good.Flour && studies.Learned(Study.Milling))) units++;
            if(product==Good.Bread && studies.Learned(Study.BatchBaking) && s.NextBreadBonus) units++;
            return units;
        }

        public static void Finish(Site s,Good product,StudyRules studies,EconomyDay today,ref int millGifts,Fitting fitting,bool richStone=false)
        {
            var batch = ProductionCatalog.Batch(product);
            if (batch.Input != Good.None) s.Stores[(int)batch.Input] -= batch.Amount;
            s.Ready = product;
            s.ReadyCount=Output(s,product,studies,millGifts,fitting,richStone);
            if(product==Good.Bread)
            {
                if(studies.Learned(Study.BatchBaking))
                {
                    s.NextBreadBonus=!s.NextBreadBonus;
                }
                today.Baked+=s.ReadyCount;
            }
            if(product==Good.Plank && millGifts>0) millGifts--;
            if(batch.Input!=Good.None) today.Consume(batch.Input,batch.Amount);
            today.Produce(product,s.ReadyCount);
            s.MadeToday+=s.ReadyCount;
        }
    }
}
