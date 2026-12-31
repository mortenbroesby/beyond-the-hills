using System;
using Hills;

static class ExchangeChecks
{
    static void Check(bool ok,string detail)
    {
        if(!ok) throw new Exception("Exchange · "+detail);
    }

    static Town Restore(Town t)
    {
        var copy=BreadRouteChecks.Copy(t);
        Check(SettlementCheckpoint.Accepts(copy,copy.Controlled<0),"reload "+copy.Day+"/"+copy.DayTick);
        return copy;
    }

    static void Dawn(Town t)
    {
        t.Tick(Town.DaySeconds-t.DayTick*.05f);
    }

    static void Reverse(Town t)
    {
        void Ship(Good good)
        {
            t.SetStock(Good.Plank,10);
            t.SetStock(Good.Stone,8);
            t.SetStock(Good.Bread,20);
            Check(t.ProposeSnowTrade(good),"return agreement "+t.Day);
            t.ReleaseControl();
            Check(t.DispatchSnowTrade(),"repeat order "+t.SnowTradeIssue());
            t.Tick(50);
            Check(t.SnowTrade.LastDay==t.Day && t.TakeControl(t.Player),"completed repeat shipment");
            Dawn(t);
            t=Restore(t);
        }
        for(int i=0;i<3;i++) Ship(Good.Flour);
        for(int i=0;i<2;i++) Ship(Good.Grain);
        Check(t.SnowTrade.Specialty==Good.Flour && t.SnowTrade.Grain==2,"secondary recovery");
        Check(t.ProposeSnowTrade(Good.Grain),"third grain request");
        t.ReleaseControl();
        Check(!t.DispatchSnowTrade() && t.SnowTradeIssue().Contains("Snowstead stock"),"short grain");
        t.SetStock(Good.Bread,20);
        Dawn(t);
        t=Restore(t);
        Check(t.SnowTrade.Grain==3 && t.DispatchSnowTrade(),"grain ready "+t.SnowTradeIssue());
        t.Tick(50);
        Check(t.SnowTrade.Specialty==Good.Grain && t.SnowTrade.GrainLots==3 && t.SnowTrade.FlourLots==3,
            "latest delivery breaks the tie");
        Dawn(t);
        t=Restore(t);
        Check(t.SnowTrade.Flour==9 && t.SnowTrade.Grain==3,"new leading trade "+t.SnowTrade.Flour);
    }

    static void Grower(Town t)
    {
        Dawn(t);
        Check(t.VisitingPair && t.OfferLodging(false),"family first");
        int party=t.WaitingFace;
        for(int i=0;i<2;i++)
        {
            t.SetStock(Good.Bread,20);
            Dawn(t);
            Check(t.VisitingPair && t.WaitingFace==party && t.SnowTrade.Grower==0,"lodging respected");
        }
        t.SetStock(Good.Bread,20);
        var blocked=Restore(t);
        var c=blocked.SecretAt(Secret.Snowstead);
        blocked.RegisterSite(new Site{Kind=Kind.Cottage,X=c.X,Z=c.Z+1,Suspended=true});
        blocked.MapRevision++;
        Dawn(blocked);
        Check(blocked.VisitorWaiting && blocked.SnowTrade.Grower==0,"local visitor during closure");
        int local=blocked.WaitingFace;
        blocked.Sites.RemoveAt(blocked.Sites.Count-1);
        blocked.MapRevision++;
        blocked=Restore(blocked);
        Dawn(blocked);
        Check(blocked.WaitingFace==local && blocked.SnowTrade.Grower==0,"reconnection preserves guest");
        Dawn(t);
        t=Restore(t);
        int face=t.WaitingFace,people=t.Villagers;
        Check(t.GrowerWaiting && t.VisitorWaiting && t.VisitorName==t.GrowerName,"grower waiting");
        var bad=Restore(t);
        bad.SnowTrade.GrowerDay=1;
        Check(!SettlementCheckpoint.Accepts(bad,true),"arrival before delivery");
        t.SetStock(Good.Bread,0);
        Check(!t.WelcomeVisitor(false) && t.Villagers==people,"food required");
        t.SetStock(Good.Bread,20);
        Dawn(t);
        t=Restore(t);
        Check(t.GrowerWaiting && t.WaitingFace==face && t.Villagers==people && t.WelcomeVisitor(false),"explicit invitation");
        t.Tick(25);
        t=Restore(t);
        int index=t.Workers.FindIndex(w=>w.Face==face);
        var guest=t.Workers[index];
        Check(!t.GrowerWaiting && t.IsSnowGrower(guest) && t.Villagers==people+1 && t.HomeOf(guest)!=null,"one bed");
        Harvest(Restore(t),index,24);
        Dawn(t);
        Check(t.LastDiners==people+1 && t.LastSupper==t.LastDiners,"one supper");
        t.Tick(25);
        t.ReviewRoofDeparture(face);
        t=Restore(t);
        Check(!t.Workers.Exists(w=>w.Face==face),"left");
        // Force a later applicant to draw the same roster slot.
        t.WaitingFace=face;
        t.SetStock(Good.Bread,20);
        Check(t.WelcomeVisitor(false),"slot available again");
        t.Tick(25);
        t=Restore(t);
        index=t.Workers.FindIndex(w=>w.Face==face);
        Check(!t.IsSnowGrower(t.Workers[index]),"no inherited experience");
        Harvest(t,index,32);
    }

    static void Harvest(Town t,int index,int ticks)
    {
        int site=t.Sites.Count;
        Check(t.Place(Kind.Farm,6,7),"farm");
        var farm=t.Sites[site];
        farm.Complete=true;
        farm.Furnish();
        farm.Policy=Planting.Finish;
        for(int x=2;x<=10 && farm.Field.Length==0;x++)
        for(int z=3;z<=11 && farm.Field.Length==0;z++) t.MarkField(site,new CropSquare(x,z));
        Check(farm.Field.Length==1 && t.AssignHut(site,index,true),"appoint harvester");
        farm.Field[0].Tilled=true;
        farm.Beds[0]=Site.Ripe;
        int grain=t.Available(Good.Grain),seeds=t.GrainSeeds;
        for(int i=0;i<600 && t.Workers[index].Task!=Work.Harvest;i++) t.Tick(.05f);
        var w=t.Workers[index];
        Check(w.Task==Work.Harvest && w.Timer==ticks-ticks*t.WorkSaving(w)/100,"harvest "+w.Status+" "+w.Timer);
        t=Restore(t);
        t.Tick(35);
        Check(t.Available(Good.Grain)==grain+1 && t.GrainSeeds==seeds+1,"one sheaf and seed");
    }

    public static void Run()
    {
        var start=Town.RiverMeadow(9,Difficulty.Normal,true);
        start.SetPlanning(false);
        start.SetStock(Good.Plank,9);
        start.SetStock(Good.Stone,7);
        start.SetStock(Good.Bread,20);
        var c=start.SecretAt(Secret.Snowstead);
        Check(start.TakeControl(start.Player) && !start.ProposeSnowTrade(Good.Grain),"no remote terms");
        Check(start.MoveTo(c.X,c.Z+1)=="","walk");
        for(int i=0;i<2400 && start.HasTarget;i++) start.Tick(.05f);
        Check(!start.ProposeSnowTrade(Good.Grain) && start.VisitSnowstead(SnowOffer.Straw),"gift first");
        Reverse(Restore(start));
        foreach(bool grain in new[]{true,false})
        {
            var t=Restore(start);
            var give=grain ? Good.Plank : Good.Stone;
            var receive=grain ? Good.Grain : Good.Flour;
            int sent=t.Available(give),stock=t.Available(receive),amount=grain ? 3 : 2;
            int pack=t.Workers[t.Player].Packed,purse=t.Purse;
            Check(!t.ProposeSnowTrade(Good.Log) && t.ProposeSnowTrade(receive) &&
                !t.DispatchSnowTrade() && !t.ProposeSnowTrade(receive),"village approval");
            t.ReleaseControl();
            t=Restore(t);
            Check(t.CancelSnowTrade() && t.Available(give)==sent && !t.DispatchSnowTrade(),"decline");
            Check(t.TakeControl(t.Player) && t.ProposeSnowTrade(receive),"renegotiate");
            t.ReleaseControl();
            Check(t.DispatchSnowTrade() && !t.DispatchSnowTrade(),"one trip "+t.SnowTradeIssue());
            int duration=t.SnowTrade.Ticks;
            var shortage=Restore(t);
            shortage.SetStock(Good.Bread,0);
            Check(shortage.SnowTradeIssue().Contains("suppers"),"food reserve");
            shortage=Restore(t);
            shortage.SetStock(Good.Plank,4);
            if(grain) Check(shortage.SnowTradeIssue().Contains("spare"),"protected timber");
            var full=Restore(t);
            full.Tick((duration-1)*.05f);
            full.SetStock(receive,full.Available(receive)+full.SpaceFor(receive));
            Check(full.SnowTradeIssue().Contains("room"),"full store "+full.SnowTradeIssue());
            full.Tick(.05f);
            Check(full.SnowTrade.Dispatched && full.Available(give)==sent,"full on arrival");
            full.SetStock(receive,full.Available(receive)-amount);
            Check(full.SnowTradeIssue()=="","just enough space");
            var inbound=BreadRouteChecks.Copy(full);
            inbound.Workers[0].Task=Work.Back;
            inbound.Workers[0].Cargo=receive;
            Check(inbound.SnowTradeIssue().Contains("room"),"reserved for a carrier");
            full.Tick(1);
            Check(!full.SnowTrade.Dispatched && full.Available(give)==sent-2,"released storage");
            var bad=Restore(t);
            bad.SnowTrade.Duration=bad.SnowTrade.Ticks=1;
            Check(!SettlementCheckpoint.Accepts(bad,true),"impossible shortcut");
            bad=Restore(t);
            bad.SnowTrade.Ticks++;
            Check(!SettlementCheckpoint.Accepts(bad,true),"impossible remaining trip");
            Check(duration==(int)Math.Round(20*(t.TravelTime(c.X,c.Z+1,t.HomeX,t.HomeZ)+
                t.TravelTime(t.HomeX,t.HomeZ,c.X,c.Z+1))),"measure both legs");
            t.Tick(5);
            t=Restore(t);
            var cancel=Restore(t);
            Check(cancel.CancelSnowTrade() && cancel.Available(give)==sent && cancel.SnowTrade.Ticks==0,"cancel in transit");
            // Inject a route failure. Normal placement reserves Snowstead's frontage.
            var wall=new Site{Kind=Kind.Cottage,X=c.X,Z=c.Z+1,Suspended=true};
            t.RegisterSite(wall);
            t.MapRevision++;
            t.Tick(3);
            Check(t.SnowTrade.Ticks==duration-100 && t.SnowTradeIssue()!="" && t.Available(give)==sent,"route interrupted");
            t=Restore(t);
            Check(t.SnowTradeIssue()!="" && t.SnowTrade.Ticks==duration-100,"reload while disconnected");
            t.Sites.RemoveAt(t.Sites.Count-1);
            t.MapRevision++;
            t.SetStock(give,1);
            t.Tick(duration*.05f);
            Check(t.SnowTrade.Ticks==0 && t.SnowTrade.Dispatched && t.Available(receive)==stock &&
                t.SnowTradeIssue()!="","late shortage");
            t.SetStock(give,sent);
            t=Restore(t);
            t.Tick(2);
            Check(t.SnowTrade.LastDay==t.Day && t.SnowTrade.Specialty==receive &&
                t.Available(give)==sent-2 && t.Available(receive)==stock+amount &&
                t.Today.Goods[(int)give].Trade==-2 && t.Today.Goods[(int)receive].Trade==amount &&
                t.SnowTrade.Grain==(grain ? 0 : 3) && t.SnowTrade.Flour==(grain ? 2 : 0) &&
                t.SnowTrade.Planks==(grain ? 2 : 0) && t.SnowTrade.Stone==(grain ? 0 : 2) &&
                t.Purse==purse && t.Workers[t.Player].Packed==pack,"both balances");
            t=Restore(t);
            var early=BreadRouteChecks.Copy(t);
            early.Day=early.SnowTrade.FirstDay=early.SnowTrade.LastDay=5;
            early.SnowTrade.Harvested=3;
            Check(!SettlementCheckpoint.Accepts(early,true),"no harvest before first trade");
            if(grain) Grower(Restore(t));
            Check(t.TakeControl(t.Player) && !t.ProposeSnowTrade(receive),"no repeat");
            Check(t.MoveTo(t.HomeX,t.HomeZ)=="","head home");
            Dawn(t);
            Check(t.AtHall && t.SnowTrade.Grain==(grain ? 3 : 4) && t.SnowTrade.Flour==(grain ? 3 : 2) &&
                t.SnowTrade.Milled==(grain ? 1 : 2),"work away");
            t=Restore(t);
            for(int i=0;i<7;i++)
            {
                t.SetStock(Good.Bread,20);
                Dawn(t);
            }
            Check((grain ? t.SnowTrade.Grain : t.SnowTrade.Flour)==12,"storage limit");
            t=Restore(t);
            t.SnowTrade.Milled=100;
            Check(!SettlementCheckpoint.Accepts(t,false),"impossible stores");
            Console.WriteLine($"Snowstead {receive}, {duration} ticks, delivered {amount} for 2 {give}");
        }
    }
}
