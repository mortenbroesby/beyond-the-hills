using System;
using System.Text.Json;
using Hills;

static class SalvageChecks
{
    static void Check(bool ok,string why)
    {
        if(!ok) throw new Exception(why);
    }

    static Town Restore(Town town)
    {
        var o=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
        var t=JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(town,o),o);
        Check(t.ValidSalvage() && t.ValidDismantling(),"Invalid recovery");
        return t;
    }

    static void RebuildFromSalvage()
    {
        var t=new Town();
        // Keep only workshop reserves plus one family cottage. No production sites.
        var reserve=t.Projects(Kind.FamilyCottage).Timber;
        t.SetStock(Good.Plank,reserve.Planks+2);
        t.SetStock(Good.Stone,reserve.Stone+1);
        void Balance(int planks,int stone)
        {
            Check(t.Available(Good.Plank)==reserve.Planks+planks &&
                t.Available(Good.Stone)==reserve.Stone+stone &&
                t.SparePlanks==planks && t.Transferable(Good.Stone)==stone,
                $"Expected spendable balance {planks} planks and {stone} stone");
        }
        void Build()
        {
            Balance(2,1);
            Check(t.Place(Kind.FamilyCottage,-5,0),"Order family cottage");
            t.Tick(90);
            Check(t.Sites[1].Complete,"Finish using only available materials");
            Balance(0,0);
        }
        Build();
        Check(t.Demolish(1) && !t.Demolish(1),"Confirm demolition once");
        Balance(0,0);
        t=Restore(t);
        t.Tick(90);
        Check(t.Dismantling.Count==0 && t.Recoveries.Count==0 && t.SalvagePiles.Count==0,
            "Clear and deliver the entire pile");
        Build();
        Console.WriteLine("Passed family cottage demolition, restore and rebuild from returned materials.");
    }

    public static void Run()
    {
        RebuildFromSalvage();
        var t=new Town();
        var home=new Site { Kind=Kind.Cottage, Complete=true, X=-5, Planks=1, Furnished=true };
        home.Furnish();
        t.Sites.Add(home);
        var chest=home.Chests[0];
        chest.Slots[0]=new PackSlot{Good=Good.Log,Count=3};
        chest.Slots[1]=new PackSlot{IsOre=true,Count=2};
        chest.Slots[2]=new PackSlot{Tool=Gear.Axe,Iron=true,Count=1};
        home.Floor[chest.Cell]=Furnishing.Chest;
        Check(!t.Demolish(1) && t.Sites.Count==2 && t.Recoveries.Count==0,"Private property blocked");
        home.Floor[chest.Cell]=Furnishing.Store;
        int planks=t.Available(Good.Plank);
        Check(t.Demolish(1) && !t.Demolish(1) && t.Available(Good.Log)==0 && t.Ore==0 &&
            t.SalvagePiles.Count==0,"Sealed goods unavailable");
        t=Restore(t);
        for(int i=0;i<1200 && t.Dismantling.Count>0;i++) t.Tick(.05f);
        Check(t.SalvagePiles.Count==1 && t.SalvagePiles[0].Count==8,"One pile at gate");
        t=Restore(t);
        for(int i=0;i<600 && !t.Workers.Exists(w=>w.Task==Work.Back && !w.Freight.Empty);i++)
            t.Tick(.05f);
        Check(t.Workers.Exists(w=>w.Task==Work.Back && !w.Freight.Empty),"Worker carrying public stack");
        t=Restore(t);
        t.Tick(30);
        Check(t.Available(Good.Log)==3 && t.Ore==2 && t.Available(Good.Plank)==planks+1 &&
            t.SpareFurniture==1 && t.SalvagePiles.Count==0,"Deliver once");
        Check(t.Sites[0].Chests.Exists(c=>Array.Exists(c.Slots,p=>p.Tool==Gear.Axe && p.Iron)),"Upgrade retained");
        t.Sites.Add(new Site {Kind=Kind.Carpenter, Complete=true, X=-5});
        t.Sites.Add(new Site {Kind=Kind.Tavern, Complete=true, X=5});
        Check(t.OrderFurniture(1,2),"Reuse recovered furniture");
        t.Tick(24);
        Check(t.Sites[2].Furnished && t.SpareFurniture==0 && t.Available(Good.Plank)==planks+1,"No second charge");
        t=new Town();
        var plank=new Recovery{X=-5,Z=1,Good=Good.Plank,Salvage=true};
        t.Recoveries.Add(plank);
        Check(t.TakeControl(0) && !t.PackSalvage(plank),"Must reach gate first");
        var player=t.Workers[0];
        player.X=-5;
        player.Z=1;
        Check(t.PackSalvage(plank) && !t.PackSalvage(plank) && player.Count(Good.Plank)==1,"Pack only once");
        t=new Town();
        foreach(var c in t.Sites[0].Chests)
            Array.Fill(c.Slots,new PackSlot{Tool=Gear.Axe,Count=1});
        t.Recoveries.Add(new Recovery {X=-5,Z=1,Salvage=true,
            Freight=new PackSlot{Tool=Gear.Hammer,Iron=true,Count=1}});
        t.Tick(10);
        Check(t.Recoveries.Count==1 && t.SalvagePiles[0].Count==1,"Full hall leaves tool at gate");
        var storage=t.Sites[0].Chests[0].Slots;
        storage[0]=default;
        for(int i=0;i<400 && t.Recoveries.Count!=0;i++) t.Tick(.05f);
        Check(t.Recoveries.Count==0,"Worker claimed tool");
        storage[0]=storage[1];
        t.Tick(20);
        Check(t.Recoveries.Count==1 && t.Recoveries[0].X==0 && t.Recoveries[0].Freight.Iron,
            "Hall filled during return, upgraded tool waits outside");
        storage[0]=default;
        t.Tick(10);
        Check(storage[0].Tool==Gear.Hammer && storage[0].Iron && t.SalvagePiles.Count==0,
            "Deposit after space opens");
        Console.WriteLine("Passed private veto, public gate salvage, ore, upgraded tools, recovery and furniture reuse.");
    }
}
