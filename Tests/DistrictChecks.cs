using System;
using System.Linq;
using Hills;

static class DistrictChecks
{
    static void Check(bool ok,string why)
    {
        if(!ok) throw new Exception(why);
    }

    static Town Restore(Town t)
    {
        var copy=BreadRouteChecks.Copy(t);
        Check(SettlementCheckpoint.Accepts(copy,false),"district reload "+copy.Leader+" "+copy.DayTick);
        return copy;
    }

    static Town Start()
    {
        var t=Town.RiverMeadow(9,Difficulty.Normal,true);
        Check(t.TakeControl(t.Adventurer) && t.MoveTo(t.PostX,Town.PostZ+1)=="","post walk");
        t.Tick(22,busy:true);
        Check(t.AtPost,"at post");
        return Restore(t);
    }

    static Site Add(Town t,TradeDistrict d)
    {
        var kind=Town.Specialty(d).Anchor;
        if(Town.RequiredStudy(kind) is Study study) t.Knowledge[(int)study]=true;
        for(int z=-12;z<=12;z++)
        for(int x=-12;x<=12;x++)
            if(t.Place(kind,x,z))
            {
                var s=t.Sites[^1];
                s.Complete=true;
                s.Furnish();
                return s;
            }
        throw new Exception("No room for "+kind);
    }

    static bool Sell(Town t,Good good) => good==Good.None ? t.SellSmokedFish() : t.Trade(good,false);

    static void ChangeTrade(Town t)
    {
        Add(t,TradeDistrict.Trading);
        Add(t,TradeDistrict.Farming);
        t.SetStock(Good.Stone,4);
        t.SetStock(Good.Grain,6);
        t.Coins=10;
        Check(t.Trade(Good.Stone,true) && t.Exports[(int)TradeDistrict.Trading]==0,"purchases");
        t.Tick((Town.SupperTick-t.DayTick)*.05f,busy:true);
        Check(t.Trade(Good.Stone,false) && t.Trade(Good.Stone,false) &&
            t.Trade(Good.Grain,false) && t.Trade(Good.Grain,false),"late sales");
        t=Restore(t);
        Check(t.Leader==TradeDistrict.Trading && t.FairPending && t.FairDay==0,"tie keeps first");
        for(int i=0;i<4600 && t.FairDay==0;i++) t.Tick(.05f,busy:true);
        Check(t.FairDay==2 && t.FairHost==TradeDistrict.Trading && t.AtPost,"next free day");
        Check(t.Trade(Good.Grain,false) && t.FairHost==TradeDistrict.Trading &&
            t.Leader==TradeDistrict.Farming && t.FairPending,"overtake");
        t=Restore(t);
        t.Exports[(int)TradeDistrict.Farming]--;
        Check(!SettlementCheckpoint.Accepts(t,false),"impossible overtake");
        t.Exports[(int)TradeDistrict.Farming]++;
        Check(t.Trade(Good.Stone,false) && t.Leader==TradeDistrict.Farming,"former host can tie again");
        t=Restore(t);
        while(t.Day==2) t.Tick(.05f,busy:true);
        var dawn=Restore(t);
        dawn.FairHost=dawn.Leader;
        dawn.FairDay=dawn.Day;
        dawn.FairPending=false;
        Check(!SettlementCheckpoint.Accepts(dawn,false),"no fair before first break");
        Check(t.FairPending && t.FairDay==2 && t.FairHost==TradeDistrict.Trading,"one host per day");
        t.Exports[(int)TradeDistrict.Trading]=4;
        Check(!SettlementCheckpoint.Accepts(t,false),"corrupt lead");
    }

    static void FirstGathering(Town t)
    {
        Add(t,TradeDistrict.Trading);
        t.SetStock(Good.Stone,4);
        t.SetStock(Good.Bread,20);
        t.InviteForDistrictTest();
        Check(t.Villagers>=10 && t.Trade(Good.Stone,false) && t.Trade(Good.Stone,false),"ten residents");
        while(t.Day==1) t.Tick(.05f,busy:true);
        Check(t.GatheringDay==1 && t.FairPending && t.FairDay==0 && t.ChooseDirection(Pathway.Craft) &&
            !t.ChooseDirection(Pathway.Trade),"first celebration keeps its choice");
        for(int i=0;i<3400 && t.FairDay==0;i++) t.Tick(.05f,busy:true);
        Check(t.FairDay==2 && t.Direction==Pathway.Craft && t.GatheringDay==1,"deferred until after first");
    }

    public static void Run()
    {
        var start=Start();
        ChangeTrade(Restore(start));
        FirstGathering(Restore(start));
        var busy=Town.RiverMeadow(9,Difficulty.Normal,true);
        Check(busy.TakeControl(busy.Adventurer),"staffing setup");
        busy.Workers[busy.Controlled].X=busy.PostX;
        busy.Workers[busy.Controlled].Z=Town.PostZ+1;
        Add(busy,TradeDistrict.Trading);
        busy.SetStock(Good.Stone,4);
        Check(busy.Trade(Good.Stone,false) && busy.Trade(Good.Stone,false),"busy village");
        busy.BreakWith(3);
        Check(busy.FairPending && busy.FairDay==0,"keep two hands free");
        busy=Restore(busy);
        busy.BreakWith(4);
        Check(!busy.FairPending && busy.Workers.Count(busy.AtFair)==2,"pair after release");
        var empty=Restore(start);
        Check(!empty.SellSmokedFish() && empty.PostSales==0,"no smoked fish");
        empty.SetStock(Good.Stone,3);
        Check(empty.Trade(Good.Stone,false) && empty.Exports.Sum()==0,"no warehouse");
        foreach(var d in Enum.GetValues<TradeDistrict>().Skip(1))
        {
            var t=Restore(start);
            var (_,good,activity)=Town.Specialty(d);
            var s=Add(t,d);
            if(good==Good.None) { t.Knowledge[(int)Study.Smoking]=true; t.SmokedFish=5; }
            else t.SetStock(good,8);
            int price=good==Good.None ? 1 : t.TradePrice(good,false);
            int coins=t.Coins;
            s.Complete=false;
            Check(Sell(t,good) && t.Exports[(int)d]==0,"frame "+d);
            s.Complete=true;
            s.Suspended=true;
            Check(Sell(t,good) && t.Exports[(int)d]==0,"pause "+d);
            s.Suspended=false;
            Check(Sell(t,good) && t.Leader==TradeDistrict.None,"first "+d);
            t=Restore(t);
            Check(Sell(t,good) && t.Leader==d && t.FairPending && t.Coins==coins+4*price &&
                !Sell(t,good) && t.Exports[(int)d]==2,"sales "+d);
            if(good==Good.None) Check(t.SmokedFish==1 && t.Coins==coins+4 && t.Flow(0).Trade==-4,"smoked supper trade");
            else Check(t.Today.Goods[(int)good].Trade==-4,"exports");
            t=Restore(t);
            for(int i=0;i<4800 && t.Workers.Count(w=>w.Status==activity)<2;i++) t.Tick(.05f,busy:true);
            Check(t.Workers.Count(w=>w.Status==activity)==2 && t.FairHost==d && !t.FairPending &&
                t.FairAtFire==(d is TradeDistrict.Fishing or TradeDistrict.Forestry) && t.GatheringDay==0,
                "attendance "+d+" "+string.Join(",",t.Workers.Select(w=>w.Status)));
            t=Restore(t);
            Console.WriteLine($"{d} day {t.Day} tick {t.DayTick} · {activity}");
        }
    }
}

namespace Hills
{
    public partial class Town
    {
        internal void BreakWith(int hands)
        {
            DayTick=hands==3 ? 1680 : 1920;
            for(int i=0;i<Adults;i++)
            {
                var w=Workers[i];
                w.BuilderSlot=i<hands ? 0 : i-hands+1;
            }
            var roster=Roster(false);
            if(Workers.Count(w=>FreeForWalk(w,roster))!=hands) throw new Exception("Free hands");
            StartVisit(roster);
        }

        internal void InviteForDistrictTest()
        {
            while(Villagers<10) JoinVillage(NextNeighbour(),settled:true);
        }
    }
}
