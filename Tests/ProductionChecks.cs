using System;
using System.Linq;
using Hills;

static class ProductionChecks
{
    // These checks also run against a regenerated catalog with non-default values.
    public static void Verify()
    {
        if (ProductionCatalog.GoodSlots != Enum.GetValues<Good>().Length)
            throw new Exception("Missing inventory slot");
        foreach (var good in Enum.GetValues<Good>())
        {
            var item = ProductionCatalog.Item(good);
            if ((good != Good.None && item.Stack <= 0) || new PackSlot { Good = good }.Limit != item.Stack ||
                Town.Price(good, true) != item.Buy || Town.Price(good, false) != item.Sell)
                throw new Exception($"Missing pack or trade data for {good}");
        }
        foreach (var kind in Enum.GetValues<Kind>())
        {
            var building = ProductionCatalog.Building(kind);
            if (string.IsNullOrEmpty(building.Job) || building.Stone != Town.StoneCost(kind))
                throw new Exception($"Missing building data for {kind}");
        }

        var timber = new Town();
        var rack = new Site { Kind = Kind.Woodcutter, Complete = true, X = -7, Z = 4 };
        var mill = new Site { Kind = Kind.Sawmill, Complete = true, X = -4, Z = -1 };
        rack.Stores[(int)Good.Log] = Site.LogCapacity;
        timber.Sites.Add(rack);
        timber.Sites.Add(mill);
        int logs = ProductionCatalog.Batch(Good.Plank).Amount;
        for (int i = 0; i < 2000 && !timber.Workers.Any(w => w.Task == Work.Processing && w.SiteIndex == 2); i++)
            timber.Tick(.05f);
        if (mill.Logs != logs || !timber.Workers.Any(w => w.Task == Work.Processing && w.SiteIndex == 2))
            throw new Exception("Mill did not receive a full batch from the rack");

        var town = new Town();
        var oven = new Site { Kind = Kind.Bakery, Complete = true, X = -5 };
        town.Sites.Add(oven);
        town.SetStock(Good.Bread,4);
        town.SetStock(Good.Flour,1);
        var batch = ProductionCatalog.Batch(Good.Bread);
        for (int i = 0; i < 2000; i++)
        {
            town.Tick(.05f);
            var baker = town.Workers.FirstOrDefault(w => w.Task == Work.Processing && w.SiteIndex == 1);
            if (baker == null) continue;
            if (baker.Timer != batch.Ticks || oven.Stores[(int)batch.Input] != batch.Amount)
                throw new Exception("Incorrect bread delivery or work duration");
            town.Tick(batch.Ticks / 20f);
            if (town.Today.Baked != batch.Yield || town.Available(Good.Bread)+oven.ReadyCount+town.Carried(Good.Bread) != 4+batch.Yield ||
                oven.Stores[(int)batch.Input] != 0)
                throw new Exception("Incorrect bread consumption, daily report or yield");
            Console.WriteLine("Passed production catalog and bakery batch checks.");
            return;
        }
        throw new Exception("Bakery never started");
    }
}
