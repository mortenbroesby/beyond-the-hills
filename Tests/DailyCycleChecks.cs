using System;
using System.Linq;
using System.Text.Json;
using Hills;

static class DailyCycleChecks
{
    static readonly JsonSerializerOptions Fields=new() {IncludeFields=true,IgnoreReadOnlyProperties=true};

    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception("Daily cycle: "+reason);
    }

    static void Batch()
    {
        var t=Town.CrowdedValley();
        Check(t.ValidBridges(),"Both approaches clear of the full village");
        t.DayTick=Town.SupperTick-1;
        Check(!t.Tick(.025f).SupperServed && t.Fraction==.5 && t.DayTick==Town.SupperTick-1,
            "first half of supper tick");
        var save=JsonSerializer.SerializeToUtf8Bytes(t,Fields);
        var resumed=JsonSerializer.Deserialize<Town>(save,Fields);
        Check(t.Tick(0).Equals(default(TickChanges)) &&
            save.SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(t,Fields)),"paused state");
        Check(resumed.Tick(.025f).SupperServed && resumed.Fraction==0,"finish supper after restore");
        int served=resumed.LastSupper;
        var day=t.Day;
        for(int i=0;i<1420;i++) resumed.Tick(.05f);
        var changes=t.Tick(71.025f);
        Check(changes.NewDay && !changes.SupperServed && t.Day==day+1 && t.DayTick==20,
            "one notice for the batch endpoints");
        Check(t.Yesterday.Fed==served && t.Today.Fed==0 && t.Fraction==0,"rotate the ledger exactly once");
        Check(JsonSerializer.SerializeToUtf8Bytes(t,Fields).SequenceEqual(
            JsonSerializer.SerializeToUtf8Bytes(resumed,Fields)),"batched state matches single ticks");
    }

    static void Supper(int portions,bool packed)
    {
        var t=new Town {DayTick=Town.SupperTick-1,Fish=portions,PackedSupper=packed};
        t.SetStock(Good.Bread,0);
        t.Children.Add(new Child {Face=12});
        t.Children.Add(new Child {Face=16,Missed=2});
        var hero=new Worker { Face=Worker.HeroFace,Task=Work.Standby };
        t.Workers.Add(hero);
        var original=t.Workers.ToArray();
        for(int i=0;i<t.Adults;i++) t.Workers[i].MissedMeals=i;
        Check(t.Tick(.05f).SupperServed && !t.PackedSupper,"supper tick");
        int served=packed ? t.Villagers : Math.Min(t.Villagers,portions);
        Check(t.Fish==(packed ? portions : portions-served) && t.Today.Fed==served &&
            t.LastSupper==served && t.Today.Diners==t.Villagers,"withdraw once");
        Check(t.Children[0].Face==16 && t.Workers.SequenceEqual(original) && hero.Meals.Latest==Plate.None,
            "prioritize hungry child, preserve worker order and exclude hero");
        Plate Expected(int seat) => seat>=served ? Plate.Missed : packed ? Plate.Packed : Plate.Fish;
        for(int i=0;i<t.Children.Count;i++)
        {
            var c=t.Children[i];
            Check(c.Meals.Latest==Expected(i) && c.Fed==(i<served) &&
                c.Missed==(c.Fed ? 0 : i==0 ? 3 : 1),"child plate and hunger");
        }
        for(int i=0;i<t.Adults;i++)
        {
            int seat=t.Villagers-1-i;
            var w=t.Workers[i];
            Check(w.Meals.Latest==Expected(seat) && w.MissedMeals==(seat<served ? 0 : i+1),
                "adult plate and hunger");
        }
    }

    public static void Run()
    {
        Batch();
        for(int portions=0;portions<=11;portions++)
        {
            Supper(portions,false);
            Supper(portions,true);
        }
        Console.WriteLine("Passed fractional pause, supper, recovery, dawn and mixed roster receipts.");
    }
}
