using System;
using System.Linq;
using FsCheck;
using FsCheck.Fluent;
using Hills;

static class Program
{
    enum Action { Walk, ReachPickup, ToggleFarm, ToggleMill, Restore }

    static int Main(string[] args)
    {
        ulong seed=1739;
        if(args.Length>1 || args.Length==1 && !ulong.TryParse(args[0],out seed))
        {
            Console.Error.WriteLine("Expected one optional unsigned seed");
            return 2;
        }
        try
        {
            Run<int[]>("Inventory capacity and seeds",seed,300,Inventory);
            Run<(byte,byte,byte,byte,byte,byte,bool)>("Supper portions",seed,300,Supper);
            Run<Action[]>("Delivery custody and restore",seed,80,Delivery);
            return 0;
        }
        catch(Exception e)
        {
            Console.Error.WriteLine(e.Message);
            return 1;
        }
    }

    static void Run<T>(string name,ulong seed,int count,Func<T,bool> property)
    {
        Console.WriteLine($"{name} · replay with dotnet run --project Tools/SimulationProperties -c Release -- {seed}");
        var config=Config.QuickThrowOnFailure.WithName(name).WithMaxTest(count)
            .WithEndSize(12).WithReplay(new Replay(new Rnd(seed),null));
        Check.One(config,Prop.ForAll(property));
    }

    static bool Inventory(int[] operations)
    {
        var slots=new PackSlot[3];
        int limit=new PackSlot {Good=Good.Grain}.Limit;
        int grains=0,seeds=0;
        foreach(int n in operations)
        {
            int amount=1+Math.Abs(n%(limit+1));
            int fresh=n<0 ? amount : 0;
            var before=slots.ToArray();
            bool accepted=SlotInventory.AddStack(slots,new PackSlot {Good=Good.Grain,Count=amount,Fresh=fresh});
            if(accepted!=(grains+amount<=slots.Length*limit)) return false;
            if(accepted) { grains+=amount; seeds+=fresh; }
            else if(!slots.SequenceEqual(before)) return false;
            if(slots.Any(s=>!s.Valid()) || slots.Sum(s=>s.Count)!=grains || slots.Sum(s=>s.Fresh)!=seeds) return false;
        }
        return true;
    }

    static bool Supper((byte diners,byte fish,byte smoked,byte fruit,byte roots,byte bread,bool packed) input)
    {
        var (diners,fish,smoked,fruit,roots,bread,packed)=input;
        var meal=SupperPlan.Serve(diners,fish,smoked,fruit,roots,bread,packed);
        int portions=meal.Fish+meal.Smoked+meal.Fruit+meal.Roots+2*meal.Loaves;
        if(packed) return meal.Served==diners && portions==0;
        int available=fish+smoked+fruit+roots+2*bread;
        return meal.Served==Math.Min(diners,available) &&
            portions>=meal.Served && portions<=meal.Served+(meal.Loaves>0 ? 1 : 0) &&
            (uint)meal.Fish<=fish && (uint)meal.Smoked<=smoked && (uint)meal.Fruit<=fruit &&
            (uint)meal.Roots<=roots && (uint)meal.Loaves<=bread;
    }

    static bool Delivery(Action[] actions)
    {
        var direct=Trip(actions,false);
        var restored=Trip(actions,true);
        return direct==restored;
    }

    // Follow one ripe bed up to the first deposit, before the mill can consume it.
    static (int tick,int mill,int hall,int reissued) Trip(Action[] actions,bool restore)
    {
        var t=BreadRouteChecks.Chain(true);
        var farm=t.Sites[1];
        farm.Policy=Planting.Finish;
        farm.Beds[0]=0;
        farm.Ready=Good.Grain;
        farm.ReadyCount=1;
        int Mill() => t.Sites[2].Stores[(int)Good.Grain];
        int Hall() => t.Available(Good.Grain);
        // Dispatch can spend the returned grain in the very tick the porter gets home.
        int Reissued() => t.Workers.Count(w=>w.Task==Work.Out && w.Cargo==Good.Grain);
        bool Deposited() => Mill()+Hall()+Reissued()>0;
        void Verify()
        {
            int gate=t.Sites[1].ReadyCount;
            int porters=t.Workers.Count(w=>w.Cargo==Good.Grain);
            int credited=Mill()+Hall()+Reissued();
            if(gate+porters+Mill()+Hall()!=1 || t.GrainSeeds!=credited ||
                t.Workers.Count(w=>w.CarriesSeed)!=porters-Reissued() ||
                !t.ValidBreadRoutes() || !t.ValidHauling())
                throw new Exception($"Invalid load or claim at tick {t.DayTick}, gate {gate}, "+
                    $"carried {porters}, deposited {credited}, seeds {t.GrainSeeds}");
        }
        void Walk(int ticks)
        {
            for(int i=0;i<ticks && !Deposited();i++)
            {
                t.Tick(.05f);
                Verify();
            }
        }

        Walk(1);
        foreach(var action in actions)
        {
            if(Deposited()) break;
            switch(action)
            {
                case Action.Walk: Walk(12); break;
                case Action.ReachPickup:
                    for(int i=0;i<600 && t.Workers.Any(w=>w.Task==Work.FetchFood);i++) Walk(1);
                    break;
                case Action.ToggleFarm: t.Suspend(1); break;
                case Action.ToggleMill: t.Suspend(2); break;
                case Action.Restore: if(restore) t=BreadRouteChecks.Copy(t); break;
            }
            Verify();
        }
        if(!Deposited() && t.Sites[1].Suspended) t.Suspend(1);
        Walk(900);
        if(!Deposited()) throw new Exception("Stranded harvest");
        return (t.DayTick,Mill(),Hall(),Reissued());
    }
}
