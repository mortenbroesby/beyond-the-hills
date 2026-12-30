using System;
using Hills;

static class VillageReplayChecks
{
    internal static void Run()
    {
        foreach(int count in new[]{8,32})
        foreach(bool mayor in new[]{false,true})
        {
            var t=mayor ? Town.MayorTrial(count,2200) : Town.FlourTrial(count);
            Console.WriteLine($"{count} {mayor} actual {t.Villagers} valid {SettlementCheckpoint.Accepts(t,false)} beds {t.Beds} preview {t.NextOrder()}");
            if(!SettlementCheckpoint.Accepts(t,false) || t.Villagers!=count) throw new Exception("Invalid fixture");
            t.Tick(.05f,busy:mayor);
            Console.WriteLine($"Actual {t.Sites[^1].Kind}, at {t.Sites[^1].X},{t.Sites[^1].Z} planks {t.Claims.Materials(t.Sites.Count-1).Planks}");
            t.Tick((Town.SupperTick-t.DayTick)/20f,busy:mayor);
            Console.WriteLine($"Fed {t.LastSupper} of {t.Today.Diners} baked {t.Today.Baked} tick {t.DayTick}");
        }
    }
}
