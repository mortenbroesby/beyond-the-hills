using System;
using System.Text.Json;
using Hills;

static class SupplyShiftChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }

    static void Stops()
    {
        foreach(Kind kind in Enum.GetValues<Kind>())
        {
            var site=new Site { Kind=kind, Suspended=true };
            Check(Town.StopAt(site)==WorkshopStop.None,"Unfinished "+kind);
            site.Complete=true;
            site.Furnish();
            bool tracked=kind is Kind.Woodcutter or Kind.Sawmill or Kind.Quarry or Kind.Farm or
                Kind.Windmill or Kind.Bakery or Kind.Kiln or Kind.Blacksmith;
            Check(Town.StopAt(site)==(tracked ? WorkshopStop.Suspended : WorkshopStop.None),"Close "+kind);
            site.Suspended=false;
            Check(Town.StopAt(site)==WorkshopStop.None,"No shift yet "+kind);
            foreach(SiteActivity state in Enum.GetValues<SiteActivity>())
            {
                site.Shift.Last=state;
                site.Shift.Time[(int)state]++;
                bool blocked=site.Shift.Missing>0 || state is SiteActivity.Route or SiteActivity.Full or SiteActivity.Rack;
                Check(Town.StopAt(site)==(tracked && blocked ? WorkshopStop.Blocked : WorkshopStop.None),kind+" "+state);
                site.Shift.Time[(int)state]=0;
            }
        }
    }

    static void PublicStores()
    {
        var t=new Town();
        var store=new Site { Kind=Kind.Warehouse, Complete=true, X=-5 };
        t.RegisterSite(store);
        store.Furnish();
        var hall=t.Sites[0];
        foreach(var site in new[]{hall,store})
        {
            Check(Town.StopAt(site)==WorkshopStop.None,"New public chests");
            foreach(var chest in site.Chests)
                Array.Fill(chest.Slots,new PackSlot {Good=Good.Log,Count=ProductionCatalog.Item(Good.Log).Stack});
            Check(Town.StopAt(site)==WorkshopStop.Blocked,"Last full stack at "+site.Kind);
            var slots=site.Chests[^1].Slots;
            slots[^1].Count--;
            Check(Town.StopAt(site)==WorkshopStop.None,"One more log fits");
            slots[^1]=new PackSlot {Tool=Gear.Axe,Count=1};
            Check(Town.StopAt(site)==WorkshopStop.Blocked,"Single tool fills slot");
        }
        var bin=store.Chests[^1];
        bin.Slots[^1]=default;
        Check(t.SpaceFor(Good.Bread)==10 && Town.StopAt(hall)==WorkshopStop.Blocked &&
            Town.StopAt(store)==WorkshopStop.None,"Room only at the warehouse");
        Array.Clear(bin.Slots);
        var room=new RoomVisit(store);
        Check(room.Toggle(bin.Cell) && Town.StopAt(store)==WorkshopStop.Blocked &&
            t.SpaceFor(Good.Bread)==0,"Private room cannot receive public deliveries");
        foreach(var chest in store.Chests) store.Floor[chest.Cell]=Furnishing.Chest;
        Check(Town.StopAt(store)==WorkshopStop.Blocked,"All storage private");
        store.Chests.Clear();
        Check(Town.StopAt(store)==WorkshopStop.Blocked,"No chests");
    }

    static void YardStops()
    {
        var t=new Town();
        var yard=new Site { Kind=Kind.Warehouse,X=-5 };
        t.RegisterSite(yard);
        t.SetStock(Good.Plank,0);
        Check(t.ConstructionStop(1)==WorkshopStop.Blocked,"No first plank");
        t.SetStock(Good.Plank,1);
        Check(t.ConstructionStop(1)==WorkshopStop.Blocked,"Last plank protected for timber");
        yard.Brush.Add(new BrushCell(-5,0));
        Check(t.ConstructionStop(1)==WorkshopStop.None,"Clear the yard before deliveries");
        t.Suspend(1);
        Check(t.ConstructionStop(1)==WorkshopStop.Suspended,"Suspension wins during clearing");
        t.Suspend(1);
        yard.Brush.Clear();
        t.SetStock(Good.Plank,8);
        Check(t.ConstructionStop(1)==WorkshopStop.None,"Planks available even without a carrier");
        yard.Planks=4;
        t.SetStock(Good.Stone,1);
        Check(t.ConstructionStop(1)==WorkshopStop.Blocked,"Last stone protected for mill");
        t.SetStock(Good.Stone,2);
        Check(t.ConstructionStop(1)==WorkshopStop.None,"Spare stone");
        t.Tick(.05f);
        Check(t.Workers.Exists(w=>w.SiteIndex==1 && w.Cargo==Good.Stone) &&
            t.Available(Good.Stone)==1 && t.ConstructionStop(1)==WorkshopStop.None,"Stone on the road");
        for(int i=0;i<500 && yard.Stones==0;i++) t.Tick(.05f);
        Check(yard.Stones==1 && t.ConstructionStop(1)==WorkshopStop.Blocked,"Next stone protected after arrival");
        t.Suspend(1);
        Check(t.ConstructionStop(1)==WorkshopStop.Suspended,"Close during shortage");
        t.Suspend(1);
        Check(t.ConstructionStop(1)==WorkshopStop.Blocked,"Reassess on resume");
        yard.Stones=2;
        Check(t.ConstructionStop(1)==WorkshopStop.None,"Staged");
        yard.Complete=true;
        Check(t.ConstructionStop(1)==WorkshopStop.None,"Hand over to storage");
        t.RegisterSite(new Site {Kind=Kind.Sawmill,Planks=3,X=6});
        Check(t.ConstructionStop(2)==WorkshopStop.None,"Sawmill may use its reserved stone");
        t.SetStock(Good.Stone,0);
        Check(t.ConstructionStop(2)==WorkshopStop.Blocked,"Sawmill stone missing");
    }

    public static void Run()
    {
        Stops();
        YardStops();
        PublicStores();
        var t=new Town();
        t.Trees.Clear();
        var rack=new Site{Kind=Kind.Woodcutter,X=-7,Z=4,Complete=true};
        var mill=new Site{Kind=Kind.Sawmill,X=-4,Z=-1,Complete=true};
        var quarry=new Site{Kind=Kind.Quarry,X=5,Complete=true,StockTarget=2};
        t.Sites.AddRange(new[]{rack,mill,quarry});
        t.SetStock(Good.Stone,2);
        t.SetStock(Good.Log,0);
        t.SetStock(Good.Plank,0);
        rack.Stores[(int)Good.Log]=1;
        t.SetHaulers(0);
        t.Tick(.05f);
        Check(rack.Shift.Last==SiteActivity.Trees && mill.Shift.Last==SiteActivity.Logs &&
            quarry.Shift.Last==SiteActivity.Target,"Different suppliers have different bottlenecks");
        Check(Town.StopAt(rack)==WorkshopStop.Blocked && Town.StopAt(mill)==WorkshopStop.Blocked &&
            Town.StopAt(quarry)==WorkshopStop.None,"Missing resources versus met target");
        var fields=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
        Town Copy(Town source) => JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(source,fields),fields);
        var control=Copy(t);
        control.Tick(40);
        t.SetHaulers(1);
        t.Tick(.05f);
        Check(mill.Shift.Last==SiteActivity.Delivery && rack.Logs==1,"Booked rack pickup at the destination");
        Check(Town.StopAt(mill)==WorkshopStop.None,"Pickup under way");
        t.Tick(39.95f);
        Check(mill.Shift.Ticks(SiteActivity.Sawing)>0 && mill.MadeToday==2 && t.Available(Good.Plank)==2 &&
            control.Available(Good.Plank)==0 && control.Sites[1].Logs==1,"One hauler converts the same log into two planks");
        rack.Stores[(int)Good.Log]=Site.LogCapacity;
        t.SetHaulers(0);
        t.Suspend(2);
        quarry.StockTarget=0;
        t.Tick(10);
        Check(rack.Shift.Last==SiteActivity.Rack && mill.Shift.Last==SiteActivity.Paused &&
            quarry.Shift.Ticks(SiteActivity.Quarrying)>0,"Rack capacity, mill pause and quarry production");
        Check(Town.StopAt(rack)==WorkshopStop.Blocked && Town.StopAt(mill)==WorkshopStop.Suspended,
            "Full rack and suspended saw");
        t.DayTick=Town.DaySeconds*20-1;
        t.Tick(.05f);
        var restored=Copy(t);
        Check(restored.ValidEconomy() && restored.Sites[2].PreviousShift.Made==2 &&
            restored.Sites[2].PreviousShift.Observed==1001 && restored.Sites[3].PreviousShift.Made>0 &&
            restored.Sites[1].Shift.Observed==1,"Closed supply day retained across recovery");
        Console.WriteLine("Passed rack, haul intervention, sawmill, quarry, paused orders and supply history.");
    }
}
