using System;
using Hills;

static class PassChecks
{
    static void Check(bool ok,string detail)
    {
        if(!ok) throw new Exception("Rowan Pass: "+detail);
    }

    static void Walk(Town t,int x,int z)
    {
        string issue=t.MoveTo(x,z);
        Check(issue=="",$"walk to {x},{z} {issue}");
        for(int i=0;i<2400 && t.HasTarget;i++) t.Tick(.05f);
        Check(!t.HasTarget,"arrive");
    }

    static void PrepareTrade(Town t)
    {
        int row=t.SuggestBridge();
        Check(t.BridgeSiteIssue(row)==null,"bridge");
        t.Bridges.Add(row);
        int lead=t.RiverDestination;
        Check(lead>=0,"river source");
        t.RiverSource=lead;
        Array.Fill(t.Discovered,-1);
        t.Knowledge[(int)Study.Rivercraft]=true;
        Check(t.AdoptCraft(RegionalCraft.Millwrights),"craft");
        t.SetStock(Good.Plank,8);
        t.SetStock(Good.Stone,4);
        t.SetStock(Good.Bread,12);
        Check(SettlementCheckpoint.Accepts(t,false),"valid trade fixture");
    }

    static void Dispatch(Town t)
    {
        PrepareTrade(t);
        var road=BreadRouteChecks.Copy(t);
        Check(road.OrderPickup(Good.Plank) && road.PickupTicks==400 && !road.ViaPass,"ordinary road");
        Check(road.MarkPass() && !road.ViaPass && road.PickupTicks==400,"no change to dispatched order");
        Check(t.MarkPass() && t.PassConnected && t.OrderPickup(Good.Plank) && t.ViaPass &&
            t.PickupTicks==200,"relay "+t.PickupIssue(Good.Plank));
        t.ReleaseControl();
        t.Tick(5);
        t=BreadRouteChecks.Copy(t);
        Check(t.PickupTicks==100 && t.ViaPass && SettlementCheckpoint.Accepts(t,true),"restore relay");
        var bad=BreadRouteChecks.Copy(t);
        bad.PickupTicks=201;
        Check(!bad.ValidPickup(),"impossible duration");
        bad.PickupTicks=1;
        bad.PassOpen=false;
        Check(!bad.ValidPickup(),"missing pass");
        var blocked=BreadRouteChecks.Copy(t);
        blocked.RegisterSite(new Site {Kind=Kind.Cottage,X=t.PassEnd().x,Z=t.PassEnd().z,Complete=true});
        Check(!blocked.PassConnected && blocked.ViaPass && blocked.PickupTicks==100,"blocked after dispatch");
        Check(blocked.CancelPickup() && !blocked.ViaPass && blocked.OrderPickup(Good.Plank) &&
            blocked.PickupTicks==400,"next trip takes ordinary road");
        var shortfall=BreadRouteChecks.Copy(t);
        shortfall.SetStock(Good.Bread,0);
        shortfall.Tick(5);
        Check(shortfall.PickupWaiting && shortfall.PickupTicks==0 && shortfall.CancelPickup(),"reserve and cancel");
        t.Tick(5);
        road.Tick(10);
        Check(t.PickupDay==t.Day && !t.OrderPickup(Good.Stone) && road.PickupTicks==200 &&
            road.PickupWaiting && t.Today.Goods[(int)Good.Plank].Trade==-2 &&
            t.Today.Goods[(int)Good.Stone].Trade==1,"one early exchange");
        road.Tick(10);
        Check(road.PickupDay==road.Day && !road.ViaPass,"ordinary exchange");
    }

    public static void Run()
    {
        for(int seed=0;seed<12;seed++)
        {
            var trial=Town.RiverMeadow(seed,Difficulty.Normal,false);
            var ridge=trial.SecretAt(Secret.Lookout);
            Check(trial.TravelTime(ridge.X,ridge.Z+1,trial.PassEnd().x,trial.PassEnd().z)>0,"trail on seed "+seed);
        }
        Check(SimulationClock.NormalSeconds(Town.SkiffTicks)==12 &&
            SimulationClock.NormalSeconds(Town.SkiffTicks*2-100)==18 &&
            SimulationClock.NormalSeconds(Town.MerchantJourney)==24 &&
            SimulationClock.NormalSeconds(Town.RelayJourney)==12,"normal speed");
        foreach(bool village in new[]{false,true})
        foreach(bool hills in new[]{false,true})
        {
            var t=Town.RiverMeadow(9,Difficulty.Normal,village,hills);
            if(village) Check(t.TakeControl(t.Player),"guide");
            var tower=t.SecretAt(Secret.Lookout);
            Check(!t.MarkPass(),"closed");
            Walk(t,tower.X,tower.Z+1);
            Check(t.Discover(Secret.Lookout) && !t.PassOpen && !t.MarkPass(),"survey only");
            Walk(t,t.PassEnd().x,t.PassEnd().z);
            Check(t.AtPass && !t.PassOpen && t.Workers[t.Player].Count(Good.Log)==1,"free arrival");
            var poor=BreadRouteChecks.Copy(t);
            poor.Workers[poor.Player].Spend(Good.Log,1);
            Check(!poor.MarkPass() && !poor.PassOpen,"pack required");
            if(village) Dispatch(BreadRouteChecks.Copy(t));
            Check(t.MarkPass() && !t.MarkPass() && t.Workers[t.Player].Count(Good.Log)==0,"one marker");
            t=BreadRouteChecks.Copy(t);
            Check(t.PassOpen && SettlementCheckpoint.Accepts(t,false),"persist opening");
            if(!village)
            {
                Walk(t,0,1);
                Check(t.OrderVillage(-5,0,0),"found");
                t.Tick(5);
                for(int i=0;i<2400 && !t.HallReady;i++) t.Tick(.05f);
                Check(t.FoundedVillage && t.PassOpen && t.PassConnected,"keep on founding");
            }
            t.LookoutSurveyed=false;
            Check(!SettlementCheckpoint.Accepts(t,false),"missing survey");
        }
        Console.WriteLine("Passed Rowan Pass, two openings, trade route, reserve and recovery.");
    }
}
