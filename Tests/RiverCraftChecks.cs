using System;
using System.Text.Json;
using Hills;

static class RiverCraftChecks
{
    static readonly JsonSerializerOptions Fields=new(){IncludeFields=true,IgnoreReadOnlyProperties=true};
    static Town Copy(Town t) => JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,Fields),Fields);
    static void Check(bool ok,string message)
    {
        if(!ok) throw new Exception(message);
    }
    static void Until(Town t,Func<bool> done)
    {
        for(int i=0;i<3200 && !done();i++) t.Tick(.05f);
        Check(done(),"Stalled on "+t.Map+" "+t.Hero?.Status);
    }
    static Town Discover(Valley map)
    {
        var t=Town.NewValley(7,map,Difficulty.Easy);
        t.SetPlanning(false);
        t.ReleaseControl();
        t.SetStock(Good.Bread,12);
        int target=t.RiverDestination;
        Check(target>=0 && t.BeyondRiver(target),"Far destination on "+map);
        int scout=t.Adventurer;
        Check(t.SendHero(scout,target) && t.RecallHero(),"Recall before scouting");
        Until(t,()=>t.Destination<0);
        Check(t.RiverSource<0 && t.SendHero(scout,target),"Recall gives no notes");
        Until(t,()=>t.FindInTransit);
        Check(t.RiverSource<0 && t.ValidJourney(),"Notes still in transit");
        t=Copy(t);
        Until(t,()=>t.Destination<0);
        Check(t.RiverSource==target && t.ValidStudy() && !t.StartStudy(Study.Rivercraft),"Returned discovery needs school");
        return t;
    }

    static int FirstDelivery(Town source,Kind kind,RegionalCraft craft)
    {
        var t=Copy(source);
        if(craft!=RegionalCraft.None) Check(t.AdoptCraft(craft),"Adopt trade");
        t.DayTick=1200;
        var good=kind==Kind.Quarry ? Good.Stone : Good.Plank;
        t.SetStock(good,0);
        t.SetStock(Good.Log,1);
        t.MillGifts=0;
        Check(t.CanPlace(kind,3,-7,1),"Matched yard");
        t.Sites.Add(new Site {Kind=kind,X=3,Z=-7,Facing=1,Complete=true});
        int ticks=0,work=0;
        while(ticks<600 && t.Available(good)==0)
        {
            t.Tick(.05f);
            ticks++;
            if(t.Workers.Exists(w=>w.Task==Work.Processing && w.SiteIndex==2))
            {
                work++;
                if(work==5)
                {
                    if(craft==RegionalCraft.None) Check(t.AdoptCraft(kind==Kind.Quarry ?
                        RegionalCraft.Stonecutters : RegionalCraft.Millwrights),"Switch mid-cut");
                    t=Copy(t);
                }
            }
        }
        Check(t.Available(good)>0 && t.ValidStudy() && t.Sites[2].MadeToday==ProductionCatalog.Batch(good).Yield,
            "Delivery after recovery "+kind);
        Console.WriteLine($"{kind} with {craft} processed {work}, first delivery {ticks}");
        return ticks;
    }

    static void WorkshopEvidence(Town source)
    {
        var t=Copy(source);
        Check(t.CraftShift(RegionalCraft.Millwrights,false).Observed==0,"Absent mill has no shift");
        var first=new Site{Kind=Kind.Sawmill,Complete=true,MadeToday=2,X=3,Z=1};
        var later=new Site{Kind=Kind.Sawmill,Complete=true,X=0,Z=-5};
        t.RegisterSite(first);
        t.RegisterSite(later);
        first.Shift.Time[(int)SiteActivity.Sawing]=60;
        first.Shift.Time[(int)SiteActivity.Delivery]=40;
        later.Shift.Time[(int)SiteActivity.Logs]=50;
        first.PreviousShift.Time[(int)SiteActivity.Logs]=70;
        first.PreviousShift.Made=0;
        var today=t.CraftShift(RegionalCraft.Millwrights,false);
        Check(today.Observed==150 && today.Cutting==60 && today.Made==2 &&
            today.Other==SiteActivity.Logs && today.OtherTicks==50,"Aggregate recorded time before comparing delays");
        t=Copy(t);
        var closed=t.CraftShift(RegionalCraft.Millwrights,true);
        Check(closed.Observed==70 && closed.Made==0 && closed.Cutting==0,"Yesterday is separate after restore");
        Check(t.Demolish(3) && t.CraftShift(RegionalCraft.Millwrights,false).Other==SiteActivity.Delivery,
            "Remaining sites only");
    }

    static int RunShift(Town source,Kind kind,int logs,bool adopt)
    {
        var t=Copy(source);
        var craft=kind==Kind.Quarry ? RegionalCraft.Stonecutters : RegionalCraft.Millwrights;
        if(adopt) Check(t.AdoptCraft(craft),"Adopt before the shift");
        t.DayTick=1200;
        var good=kind==Kind.Quarry ? Good.Stone : Good.Plank;
        t.SetStock(good,0);
        t.SetStock(Good.Log,logs);
        t.MillGifts=0;
        t.RegisterSite(new Site {Kind=kind,X=3,Z=1,Facing=1,Complete=true});
        t.Tick(50);
        var shift=t.CraftShift(craft,false);
        int delivered=t.Available(good);
        Console.WriteLine($"{kind} logs {logs} craft {adopt} cut {shift.Cutting} other {shift.Other} {shift.OtherTicks} made {shift.Made} delivered {delivered}");
        Check(shift.Observed==1000 && shift.Made==t.Sites[2].MadeToday && shift.Made>=delivered,"Actual workshop record");
        if(kind==Kind.Sawmill && logs==0)
            Check(shift.Cutting==0 && shift.Other==SiteActivity.Logs && delivered==0,"Craft cannot replace a log");
        return delivered;
    }

    static void LearnRiver(Town t)
    {
        for(int i=0;i<1000 && !t.Learned(Study.Rivercraft);i++)
        {
            if(t.Bridges.Count==0 && t.BridgeBuilder==null) t.BuildBridge(t.SuggestBridge());
            else if(t.RiverSource<0 && t.Destination<0) t.SendHero(t.Adventurer,t.RiverDestination);
            if(t.SchoolIndex<0) GrowthChecks.Place(t,Kind.School);
            else if(t.Scholar<0 && t.NextRiverStudy is Study next) t.StartStudy(next);
            t.Tick(1);
        }
    }

    public static void Expand()
    {
        foreach(var map in Enum.GetValues<Valley>())
        {
            var t=Town.NewValley(7,map,Difficulty.Normal);
            t.DayTick=1200;
            t.ReleaseControl();
            for(int i=0;i<5*Town.DaySeconds;i+=10)
            {
                foreach(var s in t.Sites)
                    if(s.Complete && s.Kind is Kind.Sawmill or Kind.Quarry) s.StockTarget=4;
                t.Tick(10);
            }
            t.TakeCharge();
            Check(t.HallReady && t.Beds==8 && GrowthChecks.PlaceSquare(t),"Ordinary town before study");
            LearnRiver(t);
            while(t.Day==6) t.Tick(1);
            Check(t.Day==7 && t.Learned(Study.Rivercraft),"Day seven decision");
            foreach(var craft in new[]{RegionalCraft.Stonecutters,RegionalCraft.Millwrights})
            foreach(bool adjust in new[]{false,true}) Expand(Copy(t),craft,adjust);
        }
    }

    static void Expand(Town t,RegionalCraft craft,bool adjust)
    {
        Check(t.AdoptCraft(craft),"Choose before expansion");
        int paid=0,housing=0,missed=0,changes=0;
        for(int second=1;second<=2*Town.DaySeconds;second++)
        {
            if(second%5==1) GrowthChecks.Build(t,16);
            t.WelcomeVisitor(false);
            if(adjust && t.HallTargetSite() is int index)
            {
                t.Sites[index].StockTarget=0;
                changes++;
            }
            if(t.HallStage==0 && t.RaiseHall()) paid=SimulationClock.NormalSeconds((second-1)*20);
            t.Tick(1);
            if(t.Beds==16 && housing==0) housing=SimulationClock.NormalSeconds(second*20);
            if(t.DayTick==Town.SupperTick) missed+=t.LastDiners-t.LastSupper;
        }
        Console.WriteLine($"{t.Map} {craft} auto {changes} paid {paid}s beds {housing}s missed {missed} people {t.Villagers} stock {t.Available(Good.Plank)}/{t.Available(Good.Stone)}");
        Check(t.ValidHall() && t.ValidEconomy() && t.ValidHomes() && housing>0 && missed==0,"Housing and meals");
        Check(adjust ? paid>0 && changes==2 : t.HallStage==0,"Targets govern the hall");
    }

    static void LowTargets(Town t)
    {
        Check(t.AdoptCraft(RegionalCraft.Millwrights),"Active craft");
        t.SetStock(Good.Plank,4);
        t.SetStock(Good.Stone,20);
        t.RegisterSite(new Site {Kind=Kind.Sawmill,X=3,Z=1,Complete=true,StockTarget=4});
        int mill=t.Sites.Count-1;
        Check(t.HallTargetSite()==mill,"Find the limited mill");
        t.RegisterSite(new Site {Kind=Kind.Sawmill,X=8,Z=1,Complete=true});
        var other=t.Sites[^1];
        Check(t.HallTargetSite()==null,"An automatic mill can still supply");
        other.StockTarget=8;
        Check(t.HallTargetSite()==null,"A higher order can help");
        other.Suspended=true;
        var before=JsonSerializer.Serialize(t,Fields);
        Check(t.HallTargetSite()==mill && JsonSerializer.Serialize(t,Fields)==before,"Read only");
        var copy=Copy(t);
        copy.Workers[0].Task=Work.Back;
        copy.Workers[0].Cargo=Good.Plank;
        Check(copy.HallTargetSite()==null,"Wait for delivery");
        t.Sites[mill].Ready=Good.Plank;
        Check(t.HallTargetSite()==null,"Wait for output");
        t.Sites[mill].Ready=Good.None;
        t.SetStock(Good.Plank,6);
        Check(t.HallTargetSite()==mill,"Woodcutter plank remains protected");
        t.SetStock(Good.Plank,7);
        t.SetStock(Good.Stone,8);
        t.RegisterSite(new Site {Kind=Kind.Quarry,X=0,Z=6,Complete=true,StockTarget=8});
        Check(Copy(t).HallTargetSite()==t.Sites.Count-1,"Restore quarry limit");
    }

    static void Opening(Valley map)
    {
        var t=Town.NewValley(7,map,Difficulty.Normal);
        t.DayTick=1200;
        t.ReleaseControl();
        t.Tick(5*Town.DaySeconds);
        t.TakeCharge();
        Check(t.HallReady && t.Beds==8 && t.Bridges.Count==0,"Ordinary opening");
        var home=Copy(t);
        Check(t.NextRiverStudy==Study.Practice && SimulationClock.NormalSeconds(t.RemainingStudy(Study.Rivercraft))==120,
            "Unstarted river study includes both prerequisites");
        int stock=t.Available(Good.Plank),row=t.SuggestBridge();
        Check(t.Available(Good.Plank)==stock && t.BridgeBuilder==null,"Preview spends nothing");
        if(map==Valley.Meadow) Check(row!=t.CrossingZ && t.BridgeIssue(row)==null,"Suggest an open row");
        LearnRiver(t);
        Check(t.NextRiverStudy==null && t.Day==6 && t.RiverSource>=0,"Choice reached on day six");
        int elapsed=t.DayTick-home.DayTick;
        Console.WriteLine($"{map} river choice after {SimulationClock.NormalSeconds(elapsed)}s at 1x");
        CompareCrossing(home,RegionalCraft.None);
        CompareCrossing(Copy(t),RegionalCraft.Stonecutters);
        CompareCrossing(Copy(t),RegionalCraft.Millwrights);
        Check(t.AdoptCraft(RegionalCraft.Millwrights) && t.ValidStudy(),"Normal progression "+map);
        for(int i=0;i<720 && !t.OrderPickup(Good.Plank);i++) t.Tick(1);
        Check(t.PickupWaiting,"Normal opening order "+map+" "+t.PickupIssue(Good.Plank));
        Until(t,()=>t.PickupDay>0);
        Civic(Copy(t));
        Console.WriteLine($"{map} Normal traded on day {t.Day} via {Town.Places[t.RiverSource].Name}");
    }

    static void CompareCrossing(Town t,RegionalCraft craft)
    {
        bool crossed=craft!=RegionalCraft.None;
        if(crossed) Check(t.AdoptCraft(craft),"Select regional craft");
        t.Tick(Town.DaySeconds-t.DayTick/20);
        Check(t.Day==7 && t.DayTick==0 && t.LastDiners==8 && t.LastSupper==8,"Same fed dawn");
        int planks=t.CraftShift(RegionalCraft.Millwrights,true).Made;
        int stone=t.CraftShift(RegionalCraft.Stonecutters,true).Made;
        bool trade=t.PickupIssue(Good.Plank)=="",hall=t.HallIssue()=="";
        Console.WriteLine($"{t.Map} {craft} day 6 output {planks} planks {stone} stone, stored {t.Available(Good.Plank)}/{t.Available(Good.Stone)}, trade {trade} hall {hall}");
        Check(crossed==trade && crossed==hall,"Only a selected craft opens both rewards");
        if(!crossed) return;
        Check(t.RaiseHall(),"Fund the same footings");
        int stoneStart=t.Available(Good.Stone),plankStart=t.Available(Good.Plank);
        int plankTime=0,stoneTime=0;
        for(int second=1;second<=Town.DaySeconds;second++)
        {
            t.Tick(1);
            if(t.Available(Good.Plank)>=plankStart+6 && plankTime==0) plankTime=second;
            // Pine brought an extra stone home, so its quarry stops before replacing all 18.
            if(t.Available(Good.Stone)>=stoneStart+16 && stoneTime==0) stoneTime=second;
        }
        Check(plankTime>0 && stoneTime>0,"Reach both restocking targets");
        Console.WriteLine($"{t.Map} {craft} after footings at 1x, 6 planks in {SimulationClock.NormalSeconds(plankTime*20)}s, 16 stone in {SimulationClock.NormalSeconds(stoneTime*20)}s, net {t.Available(Good.Plank)-plankStart}/{t.Available(Good.Stone)-stoneStart}");
        Check(t.HallStage==1 && t.LastSupper==8,"Fed after payment");
    }

    static void Civic(Town t)
    {
        var shortYear=Copy(t);
        shortYear.ShortFirstYear=true;
        Check(shortYear.RaiseHall(),"Short first spring");
        shortYear.Day=8;
        Check(shortYear.RaiseHall() && shortYear.ValidHall(),"Short summer");
        shortYear.FrameDay=7;
        Check(!shortYear.ValidHall(),"No two stages in one season");
        var hungry=Copy(t);
        hungry.SetStock(Good.Bread,0);
        Check(!hungry.RaiseHall() && hungry.HallStage==0,"Suppers before civic work");
        var scarce=Copy(t);
        scarce.SetStock(Good.Stone,17);
        Check(!scarce.RaiseHall() && scarce.Available(Good.Plank)==t.Available(Good.Plank),"No partial charge");

        int stone=t.Available(Good.Stone);
        Check(t.RaiseHall() && !t.RaiseHall() && t.Available(Good.Stone)==stone-18,"Footings once");
        t=Copy(t);
        t.Tick(t.DaysToChange*Town.DaySeconds);
        Check(t.ValidHall() && t.RaiseHall() && t.HallStage==2,"Summer frame "+t.HallIssue());
        t.Tick(t.DaysToChange*Town.DaySeconds);
        Check(!t.RaiseHall() && t.Available(Good.Biscuit)==0,"Opening needs a bakery");
        t.BakeBiscuits=true;
        Until(t,()=>t.Available(Good.Biscuit)>=4);
        t.BakeBiscuits=false;
        int before=t.WorkSaving(t.Workers[0]);
        Check(before>0 && t.RaiseHall() && !t.RaiseHall() && !t.RingBell(),"Open "+t.HallIssue());
        t=Copy(t);
        Check(t.ValidHall() && t.WorkSaving(t.Workers[0])==before+5,"Lasting work saving");
        Check(t.TakeControl(t.Adventurer),"Guide Runa");
        if(!t.AtDoor(t.Sites[0])) Check(t.MoveTo(0,1)=="","Return to hall");
        Until(t,()=>t.AtDoor(t.Sites[0]));
        Check(t.RingBell() && !t.RingBell() && t.WorkSaving(t.Workers[0])==before+10,"Opening day");
        t=Copy(t);
        t.Tick(Town.DaySeconds);
        Check(t.ValidHall() && !t.RingBell() && t.HallBonus==5,"Continue playing");
        Console.WriteLine($"Passed seasonal hall, bakery, recovery and celebration on {t.Map} day {t.Day}.");
    }

    static void HallTrade(Town t)
    {
        t.DayTick=1200;
        t.SetStock(Good.Plank,12);
        t.SetStock(Good.Stone,18);
        t.SetStock(Good.Bread,12);
        var control=Copy(t);
        var before=JsonSerializer.Serialize(t,Fields);
        var right=t.HallBalance(Good.Plank);
        var wrong=t.HallBalance(Good.Stone);
        Check(right.Planks==0 && right.Stone==0 && wrong.Planks==3 && wrong.Stone==-3 &&
            JsonSerializer.Serialize(t,Fields)==before,"Project both offers after timber protection without spending");
        Check(t.OrderPickup(Good.Plank) && t.HallBalance().Stone==-1 && !t.RaiseHall(),"A promise buys nothing yet");
        t.Tick(5);
        var cancelled=Copy(t);
        t=Copy(t);
        Check(cancelled.CancelPickup() && cancelled.HallBalance().Planks==2 && cancelled.HallBalance().Stone==-1,
            "Cancellation leaves the stage budget untouched");
        t.SetStock(Good.Plank,11);
        Check(t.HallBalance(Good.Plank).Planks==-1,"Export can consume planned civic timber");
        t.SetStock(Good.Plank,12);
        t.Tick(15);
        control.Tick(20);
        Check(t.PickupDay==t.Day && t.HallBalance().Stone==0 && t.HallBalance().Planks==0 &&
            t.HallStage==0 && t.RaiseHall() && !control.RaiseHall(),"Only the delivered offer enables payment");
        Check(t.Available(Good.Plank)==4 && t.Available(Good.Stone)==1 && t.HallStage==1,"Footings preserve timber");
        t.SetStock(Good.Plank,27);
        t.SetStock(Good.Stone,11);
        var frame=t.HallBalance(Good.Stone);
        Check(frame.Planks==0 && frame.Stone==0 && !t.RaiseHall(),"Frame needs a new season");
        t.RegisterSite(new Site {Kind=Kind.Cottage,X=3,Z=1});
        Check(t.HallBalance(Good.Stone).Planks==-1,"Count earlier cottage");
        Console.WriteLine("Passed matched hall trade, reserve, restore and separate civic payment.");
    }

    static void Orders(Town t)
    {
        t.SetStock(Good.Plank,8);
        t.SetStock(Good.Stone,4);
        t.SetStock(Good.Bread,12);
        Check(!t.OrderPickup(Good.Plank) && t.AdoptCraft(RegionalCraft.Millwrights),"Choose a craft first");
        HallTrade(Copy(t));
        Check(!t.OrderPickup(Good.Log) && t.OrderPickup(Good.Stone) && !t.OrderPickup(Good.Plank),"One batch");
        t.Tick(1);
        Check(t.CancelPickup() && !t.CancelPickup() && t.Available(Good.Stone)==4,"Withdraw without charge");
        t.SetStock(Good.Plank,5);
        Check(!t.OrderPickup(Good.Plank),"Keep timber for suppliers");
        t.SetStock(Good.Plank,6);
        t.Sites.Add(new Site {Kind=Kind.Cottage,X=3,Z=1});
        Check(!t.OrderPickup(Good.Plank),"Keep building promises");
        t.Sites.RemoveAt(t.Sites.Count-1);
        var full=Copy(t);
        full.SetStock(Good.Stone,4+full.SpaceFor(Good.Stone));
        Check(!full.OrderPickup(Good.Plank) && full.PickupIssue(Good.Plank)=="Make room in stores","Storage");
        Check(t.OrderPickup(Good.Plank),"Call merchant");
        t.Tick(5);
        t=Copy(t);
        Check(t.ValidPickup() && t.PickupTicks==300,"Restore arrival");
        t.SetStock(Good.Bread,0);
        t.Tick(16);
        Check(t.PickupTicks==0 && t.PickupWaiting && t.Available(Good.Plank)==6,"Wait for suppers");
        t.SetStock(Good.Plank,4);
        t.SetStock(Good.Bread,12);
        t.Tick(1);
        Check(t.PickupWaiting && t.Available(Good.Stone)==4,"Wait for stock");
        t=Copy(t);
        t.DayTick=Town.DaySeconds*20-1;
        t.SetStock(Good.Plank,6);
        t.Tick(.1f);
        Check(t.PickupDay==t.Day && t.Available(Good.Plank)==4 && t.Available(Good.Stone)==5 &&
            t.Today.Goods[(int)Good.Plank].Trade==-2 && t.Today.Goods[(int)Good.Stone].Trade==1,"Trade on delivery day");
        t=Copy(t);
        Check(t.ValidPickup() && !t.CancelPickup() && !t.OrderPickup(Good.Stone),"Receipt locks both offers");
        t.DayTick=Town.DaySeconds*20-1;
        t.Tick(.05f);
        Check(t.OrderPickup(Good.Stone),"Next day");
        t.Tick(21);
        Check(t.Available(Good.Plank)==5 && t.Available(Good.Stone)==3 && t.Contract==ContractState.Open,"Reverse order");
        t.PickupTicks=1;
        Check(!t.ValidPickup(),"Reject timer on receipt");
        Console.WriteLine("PASS regional pickup, reserves, cancellation, dawn and recovery");
    }

    static void OpeningChoice()
    {
        var t=Town.OpeningValley();
        Check(t.ValidBridges() && t.ValidHall() && t.ValidStudy() && t.ValidPickup() &&
            t.HallTargetSite()!=null && t.HallExchange()==Good.Plank,"Opening alternatives");
        var local=Copy(t);
        var order=local.Sites[local.HallTargetSite().Value];
        order.StockTarget=0;
        Check(!local.RaiseHall(),"Orders are not stock");
        var blocked=Copy(t);
        blocked.SetStock(Good.Plank,19);
        Check(blocked.HallExchange()==Good.None,"Keep opening timber");
        blocked.SetStock(Good.Plank,20);
        blocked.SetStock(Good.Bread,0);
        Check(blocked.HallExchange()==Good.None,"Protect suppers");
        blocked.SetStock(Good.Bread,16);
        blocked.FrameDay=blocked.Day;
        Check(blocked.HallExchange()==Good.None,"Keep season blocker");
        Check(t.OrderPickup(Good.Plank) && t.HallExchange()==Good.None && !t.RaiseHall(),"Pending exchange");
        t=Copy(t);
        t.Tick(21);
        local.Tick(90);
        foreach(var path in new[]{t,local})
        {
            Check(path.HallStage==2 && path.RaiseHall() && !path.RaiseHall() && path.HallBonus==5 &&
                path.Available(Good.Biscuit)==0 && path.StoredSuppers>=2,"Pay separately after delivery");
        }
        Check(local.Available(Good.Plank)==t.Available(Good.Plank)+2,"Production preserves two planks");
    }

    static void CrossingChoice()
    {
        var t=Town.CrossingValley();
        int lead=t.RiverDestination;
        Check(lead==1 && t.Bridges.Count==0 && t.ValidStudy() && t.ValidBridges() &&
            !t.StartStudy(Study.Rivercraft) && !t.SendHero(t.Adventurer,lead),"Crossing required");
        int bread=t.Available(Good.Bread);
        Check(t.BuildBridge(t.SuggestBridge()),"Order crossing");
        t=Copy(t);
        Until(t,()=>t.Bridges.Count>0);
        Check(t.Destination<0 && t.Available(Good.Bread)==bread && t.SendHero(t.Adventurer,lead),
            "Only explicit scouting costs bread");
        Until(t,()=>t.FindInTransit);
        Check(!t.StartStudy(Study.Rivercraft),"Discovery still in transit");
        Until(t,()=>t.RiverSource==lead);
        Check(t.Available(Good.Bread)==bread-1 && t.Scholar<0 && t.StartStudy(Study.Rivercraft),"Notes to school");
        t=Copy(t);
        Until(t,()=>t.Learned(Study.Rivercraft));
        Check(t.RiverCraft==RegionalCraft.None && t.ValidStudy(),"Scholar cannot choose");
        foreach(var craft in new[]{RegionalCraft.Stonecutters,RegionalCraft.Millwrights})
        {
            var branch=Copy(t);
            var shift=branch.CraftShift(craft,false);
            Check(shift.Cutting>0 && branch.AdoptCraft(craft) && branch.ValidStudy(),"Observed craft "+craft);
            Console.WriteLine($"Crossing {craft}: {shift.Made} made, {shift.Cutting}/{shift.Observed} cutting ticks");
        }
    }

    public static void Run()
    {
        CrossingChoice();
        OpeningChoice();
        foreach(var map in new[]{Valley.Pine,Valley.Inlet,Valley.Crown}) Discover(map);
        var local=Town.NewValley(7,Valley.Meadow,Difficulty.Easy);
        local.TakeCharge();
        Check(local.SendHero(local.Adventurer,0),"Local journey");
        Until(local,()=>local.Destination<0);
        Check(local.RiverSource<0 && local.Slate==2,"A local find is not a far bank discovery");
        var t=Discover(Valley.Meadow);
        t.Trees.Clear();
        t.Sites.Add(new Site {Kind=Kind.School,X=-5,Z=0,Complete=true});
        Check(t.StartStudy(Study.Practice) && !t.QueueStudy(Study.Rivercraft) && t.QueueStudy(Study.Handcarts),"Prerequisites");
        Until(t,()=>t.Topic==Study.Handcarts);
        var empty=Copy(t);
        empty.RiverSource=-1;
        Check(!empty.QueueStudy(Study.Rivercraft),"Cannot queue without discovery");
        Check(t.QueueStudy(Study.Rivercraft),"Queue from Handcarts");
        Until(t,()=>t.StudyTicks(Study.Rivercraft)>0);
        t.PauseStudy();
        t=Copy(t);
        Check(t.NextRiverStudy==Study.Rivercraft && t.RemainingStudy(Study.Rivercraft)==
            t.StudyCost(Study.Rivercraft)-t.StudyTicks(Study.Rivercraft),"Paused chain after restore");
        int progress=t.StudyTicks(Study.Rivercraft);
        t.Tick(2);
        Check(t.StudyTicks(Study.Rivercraft)==progress && !t.AdoptCraft(RegionalCraft.Stonecutters),"No unattended learning");
        Check(t.StartStudy(Study.Rivercraft),"Resume");
        Until(t,()=>t.Learned(Study.Rivercraft));
        Check(t.RiverCraft==RegionalCraft.None && t.ValidStudy(),"No automatic choice");
        LowTargets(Copy(t));
        WorkshopEvidence(t);
        RunShift(t,Kind.Sawmill,0,false);
        RunShift(t,Kind.Sawmill,0,true);
        foreach(var kind in new[]{Kind.Quarry,Kind.Sawmill})
        {
            int baseline=RunShift(t,kind,12,false);
            Check(RunShift(t,kind,12,true)>baseline,"Productive shift gains deliveries");
            int ordinary=FirstDelivery(t,kind,RegionalCraft.None);
            int stone=FirstDelivery(t,kind,RegionalCraft.Stonecutters);
            int planks=FirstDelivery(t,kind,RegionalCraft.Millwrights);
            Check(kind==Kind.Quarry ? stone==ordinary-40 && planks==ordinary :
                planks==ordinary-40 && stone==ordinary,"Only the chosen craft changes timing");
        }
        foreach(var map in Enum.GetValues<Valley>()) Opening(map);
        Orders(Copy(t));
        var mill=Copy(t);
        Check(mill.AdoptCraft(RegionalCraft.Millwrights) && t.AdoptCraft(RegionalCraft.Stonecutters),"Both trades available");
        Check(!t.AdoptCraft(RegionalCraft.Millwrights) && t.ValidStudy(),"One choice today");
        t=Copy(t);
        Check(t.RiverCraft==RegionalCraft.Stonecutters && t.ValidStudy(),"Persist trade");
        Check(t.SawTicks(-4,0)==mill.SawTicks(-4,0)*2,"Only millwrights shorten sawing");
        t.Day++;
        Check(t.AdoptCraft(RegionalCraft.Millwrights) && t.ValidStudy(),"Change next day");
        t.RiverSource=-1;
        Check(!t.ValidStudy(),"Reject orphan study");
        Console.WriteLine("Passed returning scouts, staffed regional study, pause, choice and recovery.");
    }
}
