using System;
using System.Text.Json;
using Hills;

static class FlowChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }

    static void CheckStock(Town town)
    {
        for(Good good=Good.Log;good<=Good.Gold;good++)
        {
            int total=town.Inventory(good),free=town.Transferable(good),road=town.Carried(good);
            int held=town.Reserved(good)+town.Available(good)-free;
            Check(total==free+road+held && held>=0 && free>=0,"Reconcile "+good);
            Check(town.GoodsReport(good,false)==(total,free,road,held,town.Balance(good)) &&
                town.GoodsReport(good,true)==(total,free,road,held,town.Balance(good,true)),"Goods periods "+good);
        }
    }

    public static void Run()
    {
        CheckStock(Town.NewValley(7));
        var mixed=new Town();
        mixed.SetStock(Good.Plank,8);
        mixed.RegisterSite(new Site {Kind=Kind.Sawmill,Planks=1});
        mixed.Workers[1].Cargo=Good.Plank;
        mixed.Machines.Add(new YardMachine {Kind=Machine.Factory,Logs=2,Boards=3});
        mixed.Recoveries.Add(new Recovery {Good=Good.Plank});
        Check(mixed.Inventory(Good.Plank)==14 && mixed.Transferable(Good.Plank)==5 &&
            mixed.Carried(Good.Plank)==1 && mixed.Reserved(Good.Plank)==5,"Public plank custody");
        Check(mixed.Reserved(Good.Log)==2,"Machine input");
        CheckStock(mixed);
        var stores=new Town();
        stores.SetStock(Good.Plank,5);
        var house=new Site { Kind=Kind.Cottage, Complete=true };
        house.Furnish();
        stores.Sites.Add(house);
        var visit=new RoomVisit(house);
        Check(visit.Toggle(79),"Make the cottage chest private");
        visit.SelectChest(79);
        visit.ChestSlots[0]=new PackSlot {Good=Good.Plank,Count=2};
        stores.Workers[stores.Player].Add(Good.Plank,1);
        Check(stores.Inventory(Good.Plank)==5,"Private and pack supplies stay separate");
        CheckStock(stores);
        stores.SetStock(Good.Plank,4);
        var porter=stores.Workers[1];
        porter.Cargo=Good.Plank;
        Check(stores.Inventory(Good.Plank)==5 && stores.Available(Good.Plank)==4,"Owned in transit");
        porter.Cargo=Good.None;
        var order=new Site { Kind=Kind.Sawmill, Planks=1 };
        stores.Sites.Add(order);
        Check(stores.Inventory(Good.Plank)==5 && stores.Reserved(Good.Plank)==1,"Staged supplies remain owned");
        order.Complete=true;
        Check(stores.Inventory(Good.Plank)==4,"Spent materials leave stock");
        porter.Metal=MetalLoad.Charge;
        stores.Workers[2].Produce=Crop.Potato;
        stores.Recoveries.Add(new Recovery {Furniture=true});
        visit.ChestSlots[1]=new PackSlot {Tool=Gear.Axe,Count=1};
        var loads=stores.Loads();
        Check(loads.Ore==2 && loads.Charcoal==1 && loads.Roots==4 && loads.Furniture==1 &&
            loads.Berries==0 && stores.StoredTools().Axes==0,"Special loads exclude private gear");
        porter.Cargo=Good.Grain;
        porter.CarriesSeed=true;
        var logger=stores.Workers[3];
        logger.Cargo=Good.Log;
        logger.CarriesSeed=true;
        var seeds=stores.Loads();
        Check(seeds.GrainSeeds==1 && seeds.FirSeeds==1 && seeds.MixedSeeds==1,"Count seeds on returning loads");
        porter.CarriesSeed=logger.CarriesSeed=false;
        Check(stores.Loads().GrainSeeds==0 && stores.Loads().FirSeeds==0,"Ordinary loads carry no seed");
        var t=new Town();
        t.Workers.RemoveRange(3,t.Workers.Count-3);
        Check(t.History.Count==0 && t.Yesterday==null,"No invented history");
        t.Sites.Add(new Site { Kind=Kind.Bakery, Complete=true, X=-5 });
        t.SetStock(Good.Flour,1);
        t.OpenDay();
        for(int i=0;i<2000 && t.Carried(Good.Bread)==0;i++) t.Tick(.05f);
        Check(t.Carried(Good.Bread)>0 && t.Flow(0).Made==4 && t.Flow(0).Other==0 &&
            t.Flow(0,Good.Flour).Used==1,"Baked portions count while on the road");
        void Dawn()
        {
            t.DayTick=Town.DaySeconds*20-1;
            t.Tick(.05f);
        }
        Dawn();
        for(int i=0;i<2000 && t.Available(Good.Bread)<2;i++) t.Tick(.05f);
        Check(t.Flow(1).Closing==4 && t.Flow(0).Made==0 && t.Flow(0).Net==0 &&
            t.Available(Good.Bread)==2,"Delivery after dawn is not new food");
        t.DayTick=Town.SupperTick-1;
        t.Tick(.05f);
        Check(t.LastSupper==3 && t.Flow(0).Used==4 && t.Flow(0).Other==0,"Odd supper uses two loaves");
        for(int i=2;i<=9;i++)
        {
            t.SetStock(Good.Stone,i+1);
            Dawn();
        }
        var options=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
        t=JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,options),options);
        string before=JsonSerializer.Serialize(t,options);
        Check(t.ValidEconomy() && t.History.Count==7 && t.Flow(0,Good.Stone).Opening==10,"Bounded restored history");
        for(int i=1;i<=7;i++)
        {
            var row=t.Flow(i,Good.Stone);
            Check(row.Closing==11-i && row.Other==1 && row.Made==0,"Unclassified stock remains visible in order");
        }
        CheckStock(t);
        Check(JsonSerializer.Serialize(t,options)==before,"Inspection is read only");
        t.History.Add(new EconomyDay());
        Check(!t.ValidEconomy(),"Reject eighth day");
        t.History.RemoveAt(7);
        t.History[6].Goods[1].Made=-1;
        Check(!t.ValidEconomy(),"Reject negative production");
        t.History[6].Goods=null;
        Check(!t.ValidEconomy(),"Reject missing counts");
        Console.WriteLine("Passed seven-day material and food accounts.");
    }
}
