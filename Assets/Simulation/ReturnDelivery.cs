namespace Hills
{
    public partial class Town
    {
        void CollectRecovery(Worker w)
        {
            if (!Walk(w, w.PickupX, w.PickupZ)) return;
            w.Basket = w.Product==Good.None && w.Freight.Empty && !w.SalvagedSet;
            w.Cargo = w.Product;
            w.GoHome();
        }

        void ReturnToHall(Worker w)
        {
            if (Sites.Count==0 || !Walk(w,HomeX,HomeZ)) return;
            if(w.HaulTrip>0 && w.Cargo==Good.Plank && !Supply.HasSpace(Good.Plank))
            { w.Status="Make room for planks"; return; }
            w.HaulTrip=0;
            w.ReturningFromInn=false;
            w.BorrowedHammer=false;
            if(w.Task==Work.Homeward) DeliverFind();
            ReceiveDelivery(w,Sites[0]);
            UnloadCargo(w);
            if (Controlled >= 0 && Workers[Controlled] == w) BeginManual(w);
            else if(w.Adventurer) w.StandBy();
            else
            {
                w.Task = Work.Idle;
                // The original two rows have eight standing places.
                if(Adults>8) w.ArrivalTicks=Worker.ArrivalLimit;
                w.Status = "Available";
            }
        }

        void UnloadCargo(Worker w)
        {
            if(w.Produce!=Crop.None) StoreProduce(w);
            if(w.WoodBasket==WoodLoad.Resin) Resin++;
            else if(w.WoodBasket!=WoodLoad.None) { Berries++; Today.Fresh.Made++; }
            w.WoodBasket=WoodLoad.None;
            if(w.Basket) { Berries++; Today.Fresh.Made++; w.Basket=false; }
            if(w.Catch) { Fish++; Today.Fresh.Made++; w.Catch=false; }
            if(w.Metal!=MetalLoad.None) UnloadMetal(w);
            if (w.Cargo != Good.None) Supply.Deposit(w.Cargo,w.LoadCount);
            if(w.Salvaging || w.SalvagedSet) UnloadSalvage(w);
            w.CartLog=w.PairedStone=false;
            if(w.CarriesSeed) ReturnSeeds(w);
            w.Cargo=Good.None;
            w.FoodOrigin=0;
        }

        void ReturnSeeds(Worker w)
        {
            // Only freshly harvested loads include seed. A returned delivery or
            // salvaged log must never replenish seed a second time.
            if (w.Cargo == Good.Grain)
            {
                GrainSeeds++;
                if (w.GardenHarvest) { GardenSeeds++; DeliveredGrain=true; w.GardenHarvest = false; }
            }
            if (w.PersonalGrain) { DeliveredGrain = true; w.PersonalGrain = false; }
            if (w.Cargo == Good.Log) FirSeeds++;
            w.CarriesSeed = false;
        }
    }
}
