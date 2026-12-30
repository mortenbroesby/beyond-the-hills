using System;
using System.Text.Json;
using Hills;

static class GemMineChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }

    static Town Restore(Town town)
    {
        var options=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
        var restored=JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(town,options),options);
        Check(restored.ValidCave(),"Restore cave");
        return restored;
    }

    static void WalkToArch(Town t)
    {
        var runa=t.Workers[t.Adventurer];
        float x=runa.X,z=runa.Z;
        int revision=t.DiscoveryRevision;
        Check(t.WalkToDungeon()=="" && t.GuidingHero && t.HasTarget && !t.Cave.Active,"Route to dungeon");
        Check(!t.EnterCave() && runa.X==x && runa.Z==z && t.DiscoveryRevision==revision,"No remote entry or discovery");
        for(int i=0;i<2000 && t.HasTarget;i++) t.Tick(.05f);
        Check(t.AtSecret(Secret.Ruins) && !t.Cave.Active && t.Ruin==RuinOutcome.Open,"Reach arch without entry or loot");
    }

    static void CheckLayout()
    {
        var shafts=new System.Collections.Generic.HashSet<int>();
        for(int seed=0;seed<64;seed++)
        for(int level=0;level<GemMine.Levels;level++)
        {
            var f=new CaveTrail(seed,level);
            var same=new CaveTrail(seed,level);
            Check(same.DownX==f.DownX && same.Deposits[0]==f.Deposits[0] &&
                same.Hidden==f.Hidden && f.HasDown==(level+1<GemMine.Levels),"stable galleries");
            shafts.Add(f.DownX);
            var reachable=new System.Collections.Generic.HashSet<(int x,int z)>();
            var queue=new System.Collections.Generic.Queue<(int x,int z)>();
            void Visit(int x,int z)
            {
                if(f.Open(x,z) && reachable.Add((x,z))) queue.Enqueue((x,z));
            }
            Visit(f.UpX,f.UpZ-1);
            while(queue.Count>0)
            {
                var (x,z)=queue.Dequeue();
                Visit(x+1,z); Visit(x-1,z); Visit(x,z+1); Visit(x,z-1);
            }
            Check(!f.Open(f.TrolleyX,f.UpZ) && f.Open(-f.TrolleyX,f.UpZ) && f.Open(f.UpX,f.UpZ+1) &&
                f.Open(f.DownX,f.DownZ)!=f.HasDown,"only the visible cart and shaft block their footprints");
            Check(reachable.Contains((f.UpX,f.UpZ)) &&
                reachable.Contains((f.DownX,f.DownZ+1)),"no trapped explorer");
            Check(reachable.Contains((2,18)) && !f.Open(CaveTrail.DoorX,CaveTrail.DoorZ),
                "Reach the round door without crossing it");
            foreach(var d in f.Deposits)
                Check(reachable.Contains((d.x+1,d.z)) && !f.Open(d.x,d.z) &&
                    (d.gem==level || d.ore!=Good.None),"seam reach and depth");
        }
        Check(shafts.Count>=5,"varied shafts");
    }

    static void CrossMinedTile(Town town,int index)
    {
        var t=Restore(town);
        var c=t.Cave;
        var d=c.Floor.Deposits[index];
        Stand(c,d.x+1,d.z);
        for(int i=0;i<7;i++) t.Tick(.05f,-1,0);
        Check(Math.Abs(c.X-d.x)<.15f && c.Mined(index),"walk onto spent seam");
        var restored=Restore(t);
        Check(restored.Cave.Open(d.x,d.z) && SettlementCheckpoint.Accepts(restored,false),"recover on spent seam");
        // The copper seam borders a wall to the west. Leave it to the north.
        bool west=c.Floor.Floor(d.x-1,d.z);
        for(int i=0;i<7;i++) restored.Tick(.05f,west ? -1 : 0,west ? 0 : 1);
        Check(west ? restored.Cave.X<d.x-.7f : restored.Cave.Z>d.z+.7f,"cross spent seam");
        var other=c.Floor.Deposits[1];
        Check(!c.Open(other.x,other.z),"unworked seam remains blocked");
    }

    static void Stand(GemMine c,int x,int z)
    {
        Check(c.Open(x,z),"clear footing");
        c.X=x; c.Z=z;
    }

    static void PostOrders()
    {
        var t=Town.NewValley(0);
        var w=t.Workers[t.Controlled];
        w.X=t.PostX;
        w.Z=Town.PostZ+1;
        t.SetStock(Good.Bread,3);
        t.SetStock(Good.Copper,2);
        t.Coins=int.MaxValue-4;
        Check(t.AtPost && t.OrderGood==Good.Bread && t.TradeIssue(Good.Bread,false)=="Purse full" &&
            !t.Trade(Good.Bread,false) && t.SalesLeft==4 && t.OrderLeft==2,"Protect premium payout");
        t.Coins=0;
        Check(t.Trade(Good.Bread,false) && t.Coins==5,"First loaf");
        t=Restore(t);
        Check(t.OrderLeft==1 && t.Trade(Good.Bread,false) && t.Coins==10 &&
            t.TradePrice(Good.Bread,false)==3 && t.Trade(Good.Bread,false) && t.Coins==13,"Two premium loaves only");
        Check(t.Trade(Good.Copper,false) && t.Coins==15,"Shared fourth sale");
        t=Restore(t);
        Check(t.SalesLeft==0 && !t.Trade(Good.Copper,false) && t.Available(Good.Copper)==1 &&
            t.Trade(Good.Bread,true) && t.Coins==10 && t.ValidMarket(),"Purchases stay open");
        t.OrderSales=3;
        Check(!t.ValidMarket(),"Reject impossible order");
        t.OrderSales=2;
        t.PostSales=5;
        Check(!t.ValidMarket(),"Reject excess sales");
        t.PostSales=4;
        t.Tick(Town.DaySeconds);
        Check(t.SalesLeft==4 && t.OrderLeft==2 && t.OrderGood==Good.Flour,"Refresh demand at dawn");
        for(int day=1;day<=9;day++)
        {
            t.Day=day;
            var good=t.OrderGood;
            Check(t.TradePrice(good,false)>Town.Price(good,false) &&
                t.TradePrice(good,false)<=t.TradePrice(good,true),"No profitable round trip");
        }
    }

    static void CollectAndTrade()
    {
        var t=Town.NewJourney(9);
        WalkToArch(t);
        Check(t.EnterCave() && !t.DescendMine(),"start at entry");
        var c=t.Cave;
        var unearned=Restore(t);
        unearned.Coins=10;
        Stand(unearned.Cave,2,18);
        Check(unearned.Cave.FoundCount==0 && unearned.Cave.CanVisitShop,"Visit Mosgrim before mining");
        Check(!unearned.BuyRootSeeds(0),"undiscovered seed");
        unearned.Cave.RootSecrets=1;
        Check(!unearned.ValidCave(),"unearned planting secret");
        for(int i=0;i<GemMine.Levels;i++)
        {
            Check(c.Level==i && c.AtArrival && c.FoundCount==i,"new gallery");
            var leaving=Restore(t);
            var unworked=leaving.Cave.Floor.Deposits[0];
            Stand(leaving.Cave,unworked.x+1,unworked.z);
            Check(leaving.MineCaveOre(),"begin stroke before leaving");
            leaving.LeaveCave();
            Check(leaving.Cave.ExtractionTicks==0 && !leaving.Cave.Mined(0) &&
                leaving.Workers[0].X==0 && leaving.Workers[0].Z==1 &&
                SettlementCheckpoint.Accepts(Restore(leaving),false),"return mid-stroke from "+i);
            foreach(var d in c.Floor.Deposits)
            {
                Stand(c,d.x+1,d.z);
                if(d.ore!=Good.None)
                {
                    Check(t.CaveYield==0 && !t.MineCaveOre(),"borrowed pick cannot extract metal");
                    continue;
                }
                Check(t.CaveYield==1 && t.MineCaveOre() && !t.MineCaveOre(),"mine gem once");
                t.Tick(4);
                if(c.Gems[i]==1) CrossMinedTile(t,0);
                Check(c.Found(i) && !t.MineCaveOre() && !t.SellGem(i),"record found gem and require merchant");
            }
            Check(c.Gems[i]==2 && t.Workers[0].Gear==Gear.Axe,"loan pick stays underground");
            var guest=Restore(t);
            guest.Coins=30;
            Check(!guest.Cave.AtShop && !guest.BuyRootSeeds(i),"No remote sale");
            Stand(guest.Cave,2,18);
            Check(guest.Cave.CanVisitShop,"Reach shop from each landing");
            var crop=Town.RootCrop(i);
            int before=guest.Seeds(crop);
            int price=new[]{3,6,10,15,21,28}[i];
            int refill=GemMine.Prices[i];
            Check(guest.RootPrice(i)==price,"initial seed price");
            guest.Coins=price-1;
            Check(!guest.BuyRootSeeds(i) && guest.Seeds(crop)==before && guest.Coins==price-1 &&
                !guest.Cave.Learned(i),"insufficient coins");
            guest.Coins=price+refill;
            guest.Cave.Gems[i]=0;
            Check(guest.BuyRootSeeds(i) && guest.Seeds(crop)==before+3 && guest.Coins==refill && guest.RootPrice(i)==refill &&
                guest.Cave.Gems[i]==0,"sold gems still unlock stock");
            guest=Restore(guest);
            Check(guest.RootStart(crop) && guest.BuyRootSeeds(i) && !guest.BuyRootSeeds(i) &&
                guest.Seeds(crop)==before+6 && guest.Coins==0,"paid restock");
            var full=Restore(t);
            Stand(full.Cave,2,18);
            full.Coins=price;
            if(crop.Grain()) full.GrainSeeds=int.MaxValue;
            else full.MixedSeeds=int.MaxValue;
            Check(!full.BuyRootSeeds(i) && full.Coins==price && full.Cave.Gems[i]==2,"no seed space");
            guest.LeaveCave();
            guest.Coins=price;
            Check(!guest.BuyRootSeeds(i) && Restore(guest).RootStart(crop),"carry the secret home");
            int stock=guest.Seeds(crop);
            Check(!guest.FarmTurnips,"Purchase alone cannot teach farmers");
            if(crop==Crop.Turnip)
            {
                var ordinary=Restore(guest);
                ordinary.Cave.RootSecrets=0;
                Check(ordinary.Tend(6,6,PlotKind.Plant,crop:crop)=="","Ordinary turnip");
                for(int step=0;step<500 && ordinary.HasTarget;step++) ordinary.Tick(.05f);
                Check(!ordinary.FarmTurnips && ordinary.MixedSeeds==stock-1,"Ordinary roots stay personal");
                ordinary.FarmTurnips=true;
                Check(!ordinary.ValidCrops(),"Reject missing seed knowledge");
                var cancel=Restore(guest);
                Check(cancel.Tend(6,6,PlotKind.Plant,crop:crop)=="" && cancel.MoveTo(2,2)=="","Walk instead");
                cancel.Tick(10);
                Check(!cancel.FarmTurnips && cancel.MixedSeeds==stock,"Cancelled sowing teaches nothing");
            }
            Check(guest.Tend(6,6,PlotKind.Plant,crop:crop)=="","plant at home");
            for(int step=0;step<500 && guest.HasTarget;step++) guest.Tick(.05f);
            Check(guest.Seeds(crop)==stock-1 && guest.Plots[0].Growth>=.25f && guest.Plots[0].Growth<.27f &&
                guest.ValidCrops(),"one regular seed for a quarter-grown crop");
            Check(Restore(guest).FarmTurnips==(crop==Crop.Turnip),"Introduce only the demonstrated turnip");
            guest.Cave.RootSecrets|=1<<GemMine.Levels;
            Check(!guest.ValidCave(),"reject unknown secrets");
            Stand(c,c.Floor.DownX,c.Floor.DownZ+1);
            if(!c.Floor.HasDown)
            {
                var budget=Restore(t);
                Stand(budget.Cave,2,18);
                budget.Coins=21;
                int personal=budget.Purse;
                for(int n=0;n<GemMine.Levels;n++)
                    Check(budget.BuyRootSeeds(n)==(n<3),"first three prices from one collection");
                Check(budget.Coins==2 && budget.Purse==personal,"separate purse and two coins left");
                Check(!t.DescendMine(),"deepest chamber");
                break;
            }
            if(c.Covered)
            {
                Check(!t.DescendMine() && t.MineCaveOre(),"blocked shaft");
                t.Tick(4);
                Check(!c.Covered && !t.MineCaveOre(),"clear rock once");
            }
            Check(t.DescendMine(),"descend");
            t=Restore(t);
            c=t.Cave;
            Check(c.AtArrival && c.Level==i+1,"arrive below");
        }
        t.LeaveCave();
        Check(t.Workers[0].X==0 && t.Workers[0].Z==1 && !t.EnterCave(),"return to starting place");
        WalkToArch(t);
        Check(t.EnterCave() && c.Mined(0) && c.Level==0,"no entry reset");
        t.LeaveCave();
        Check(t.MoveTo(t.PostX,Town.PostZ+1)=="","visit post");
        for(int i=0;i<3000 && t.HasTarget;i++) t.Tick(.05f);
        Check(t.AtPost && !t.SellGem(-1) && !t.SellGem(GemMine.Levels),"post reached");
        for(int gem=0;gem<GemMine.Levels;gem++)
        {
            int before=t.Coins;
            t.Coins=int.MaxValue;
            Check(!t.SellGem(gem) && c.Gems[gem]==2,"full purse keeps gem");
            t.Coins=before;
            Check(t.SellGem(gem) && t.SellGem(gem) && !t.SellGem(gem) &&
                t.Coins==before+2*GemMine.Prices[gem] && c.Gems[gem]==0,"sell all exactly once");
        }
        Check(Restore(t).Cave.FoundCount==GemMine.Levels && SettlementCheckpoint.Accepts(t,false),"lasting collection");
        var invalid=Restore(t);
        invalid.Cave.Gems[0]=3;
        Check(!invalid.ValidCave(),"unearned inventory");
        invalid=Restore(t); invalid.Cave.Gems[1]=-1;
        Check(!invalid.ValidCave(),"negative inventory");
        invalid=Restore(t); invalid.Cave.Level=GemMine.Levels;
        Check(!invalid.ValidCave(),"unknown level");
        invalid=Restore(t); invalid.Cave.ClearedCovers=0;
        Check(!invalid.ValidCave(),"unopened path to hidden level");
        invalid=Restore(t); invalid.Cave.MinedMasks[1]|=4;
        Check(!invalid.ValidCave(),"nonexistent seam");
        invalid=Restore(t); invalid.Cave.X=float.NaN;
        Check(!invalid.ValidCave(),"bad position");
    }

    public static void Run()
    {
        CheckLayout();
        CollectAndTrade();
        PostOrders();
        var solo=Town.NewJourney(9);
        Check(solo.WalkToDungeon()=="","Start solo walk");
        solo.Tick(.5f);
        Check(solo.MoveTo(solo.InnX,solo.InnZ+1)=="","Redirect to inn");
        for(int i=0;i<2000 && solo.HasTarget;i++) solo.Tick(.05f);
        Check(!solo.HasTarget && !solo.EnterCave(),"No entry after changing destination");
        solo.Cave.Active=true;
        Check(!solo.ValidCave(),"Reject a remote cave checkpoint");

        var t=Town.NewValley();
        t.ReleaseControl();
        WalkToArch(t);
        Check(t.EnterCave(),"Enter mine");
        t.Tick(1,-1,0);
        t.Tick(.35f,0,-1);
        Check(t.Cave.VeinOre==Good.Copper && !t.MineCaveOre(),"steering alone never mines");
        var miner=t.Workers[t.Adventurer];
        miner.Slots[0]=new PackSlot {Tool=Gear.Pickaxe,Count=1};
        miner.Equipped=0;
        var packed=Restore(t);
        Array.Fill(packed.Workers[packed.Adventurer].Slots,new PackSlot{Tool=Gear.Pickaxe,Count=1});
        Check(!packed.MineCaveOre(),"full pack");
        var fitted=Restore(t);
        var equipped=fitted.Workers[fitted.Adventurer];
        equipped.Slots[0].Fit=Fitting.Gold;
        Check(fitted.CaveYield==3 && fitted.MineCaveOre(),"gold bonus");
        fitted.Tick(4);
        Check(equipped.Count(Good.Copper)==3 && !fitted.MineCaveOre(),"bonus once");
        Check(t.MineCaveOre(),"swing");
        t.Tick(.05f,1,0);
        Check(t.Cave.ExtractionTicks==0 && !t.Cave.Mined(2),"steering cancels");
        Check(t.MineCaveOre() && !t.MineCaveOre(),"single swing");
        t.Tick(.5f);
        t=Restore(t);
        t.Tick(4);
        Check(t.Workers[t.Adventurer].Count(Good.Copper)==2 && t.Cave.Mined(2) && !t.MineCaveOre(),"complete once");
        CrossMinedTile(t,2);
        for(int i=0;i<3;i++)
        {
            var c=t.Cave;
            Stand(c,c.Floor.DownX,c.Floor.DownZ+1);
            if(c.Covered)
            {
                Check(t.MineCaveOre(),"clear rock with owned pick");
                t.Tick(4);
            }
            Check(t.DescendMine(),"reach gold gallery");
        }
        var gold=t.Cave.Floor.Deposits[2];
        Stand(t.Cave,gold.x+1,gold.z);
        Check(t.Cave.VeinOre==Good.Gold && t.MineCaveOre(),"extract gold");
        t.Tick(4);
        Check(t.Cave.Mined(2) && t.Workers[t.Adventurer].Count(Good.Gold)==2 &&
            t.ValidCave(),"gold recovered");
        foreach(var map in Enum.GetValues<Valley>())
        foreach(var mode in Enum.GetValues<Difficulty>())
        {
            var chart=Town.NewValley(0,map,mode);
            chart.ReleaseControl();
            if(map==Valley.Meadow && mode==Difficulty.Easy)
            {
                Check(chart.SendHero(chart.Adventurer,0) && chart.WalkToDungeon()!="" &&
                    chart.Workers[chart.Adventurer].Task==Work.Explore && chart.Destination==0 && chart.Controlled<0,
                    "protect scouting trip");
                for(int i=0;i<2000 && chart.Hero!=null;i++) chart.Tick(.05f);
            }
            WalkToArch(chart);
            Check(chart.EnterCave(),"enter after walking");
            chart=Restore(chart);
            chart.LeaveCave();
            Check(chart.GuidingHero && chart.AtHall && SettlementCheckpoint.Accepts(chart,false),"return to hall");
        }
        Console.WriteLine("Passed safe mine routes, six galleries, gem collection, sales, ore and recovery.");
    }
}
