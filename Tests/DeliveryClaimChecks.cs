using System;
using Hills;

static class DeliveryClaimChecks
{
    static void Check(bool ok,string detail)
    {
        if(!ok) throw new Exception(detail);
    }

    static void LastSlot()
    {
        var t=BreadRouteChecks.Chain(true);
        var claims=t.Claims;
        var carrier=t.Workers[6];
        var second=t.Workers[2];
        t.SetStock(Good.Bread,t.SpaceFor(Good.Bread)-1);
        var bakery=t.Sites[3];
        bakery.Ready=Good.Bread;
        bakery.ReadyCount=1;
        FoodDelivery.Begin(carrier,bakery,t.Sites,0);
        Check(t.SpaceFor(Good.Bread)==1 && claims.Inbound(Good.Bread,second)==1 &&
            claims.Inbound(Good.Bread,carrier)==0,"Last slot belongs only to the scheduled pickup");
        carrier.GoHome();
        Check(claims.Inbound(Good.Bread)==0 && bakery.ReadyCount==1,"Cancel must leave the loaf on the rack");
        FoodDelivery.Begin(second,bakery,t.Sites,0);
        FoodDelivery.Load(second,bakery,t.Sites);
        Check(claims.Inbound(Good.Bread,second)==1 && t.Carried(Good.Bread)==1 &&
            bakery.ReadyCount==0,"A loaded return must still need its slot");

        var late=new Town {DayTick=Town.SupperTick-1};
        var w=late.Workers[1];
        w.Cargo=Good.Bread;
        w.GoHome();
        w.X=late.HomeX;
        w.Z=late.HomeZ;
        Check(late.Claims.Inbound(Good.Bread)==1 && late.CoveredAtNextSupper()==0,"No supper on credit");
        late.Tick(.05f);
        Check(late.LastSupper==0 && late.Available(Good.Bread)==1 && late.Claims.Inbound(Good.Bread)==0,
            "Deposit replaces the incoming quantity");
    }

    static void DivertedGrain()
    {
        var t=BreadRouteChecks.Chain(true);
        t.Sites[1].Number=12;
        for(int i=0;i<1800 && t.Workers[6].Task!=Work.DeliverFood;i++) t.Tick(.05f);
        Check(t.FoodPickupNumber(t.Workers[6])==12,"Loaded grain must identify the farm");
        Check(t.Workers[6].Cargo==Good.Grain && t.Claims.FoodReceiverBusy(2) &&
            t.Claims.Inbound(Good.Grain)==0,"Grain belongs to the mill route");
        t.Suspend(1);
        t.Suspend(2);
        t.Sites[1]=new Site {Kind=Kind.Farm,X=-5,Z=-5,Number=17,Complete=true,Suspended=true};
        t=BreadRouteChecks.Copy(t);
        Check(t.FoodPickupNumber(t.Workers[6])==12,"Replacement farm cannot own an older sack");
        Check(!t.Claims.FoodReceiverBusy(2) && t.Claims.Inbound(Good.Grain)==1 && t.Available(Good.Grain)==0 &&
            t.Carried(Good.Grain)==1 && t.Reserved(Good.Grain)==0,"Restore one diverted sack");
        for(int i=0;i<1800 && t.Carried(Good.Grain)>0;i++) t.Tick(.05f);
        Check(t.Claims.Inbound(Good.Grain)==0 && t.Available(Good.Grain)==1 && t.GrainSeeds==1,
            "Diverted sack becomes stored stock once");
        Check(t.Workers[6].FoodOrigin==0,"Hall deposit clears the origin");

        t=BreadRouteChecks.Chain(true);
        var mill=t.Sites[2];
        mill.Number=21;
        mill.Ready=Good.Flour;
        mill.ReadyCount=1;
        var carrier=t.Workers[6];
        var oven=t.Sites[3];
        Check(t.WaitingForFlour(3) && t.UnclaimedFlour()==mill,"Idle oven and available mill");
        oven.Suspended=true;
        Check(!t.WaitingForFlour(3),"Closed ovens do not request flour");
        oven.Suspended=false;
        oven.Ready=Good.Bread;
        oven.ReadyCount=1;
        Check(!t.WaitingForFlour(3),"Clear the bread rack before requesting flour");
        oven.Ready=Good.None;
        oven.ReadyCount=0;
        FoodDelivery.Begin(carrier,mill,t.Sites,3);
        Check(!t.WaitingForFlour(3) && t.UnclaimedFlour()==null,"Assigned sack covers the order before collection");
        Check(t.FoodPickupNumber(carrier)==21 && carrier.FoodOrigin==0,"Empty pickup uses its reservation");
        FoodDelivery.Load(carrier,mill,t.Sites);
        Check(!t.WaitingForFlour(3),"Claim stays with the loaded carrier");
        FoodDelivery.HandOff(carrier,t.Sites,ref t.GrainSeeds);
        Check(!t.WaitingForFlour(3),"Local input covers the batch");
        Check(carrier.FoodOrigin==0,"Direct delivery clears the origin");
    }

    static void Timber()
    {
        var t=new Town();
        var claims=t.Claims;
        var shed=new Site { Kind=Kind.Woodcutter,X=-4,Complete=true };
        shed.Stores[(int)Good.Log]=1;
        t.Sites.Add(shed);
        var w=t.Workers[1];
        w.PickupX=shed.X;
        w.PickupZ=shed.Z;
        w.Task=Work.FetchHall;
        Check(claims.FreeLogs(shed)==0 && claims.Inbound(Good.Log)==1,"Sawmill cannot take a heating log");
        w.Task=Work.FetchFuel;
        Check(claims.FreeLogs(shed)==0 && claims.Inbound(Good.Log)==0,"Fuel is reserved outside the Hall");
        w.Task=Work.FetchLog;
        w.SiteIndex=2;
        Check(claims.TimberStopBusy(2) && !claims.FoodReceiverBusy(2) && claims.FreeLogs(shed)==0,"Log trip owns the timber stop");
        w.Cargo=Good.Log;
        w.CartLog=true;
        w.GoHome();
        Check(!claims.TimberStopBusy(2) && claims.Inbound(Good.Log)==2,"Returning cart holds two units");
    }

    public static void Run()
    {
        LastSlot();
        DivertedGrain();
        Timber();
        Console.WriteLine("Passed live Hall room, custody, diversion, supper and timber queries.");
    }
}
