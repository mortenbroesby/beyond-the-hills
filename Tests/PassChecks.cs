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

    static void Reserved(Town t,Worker w)
    {
        int i=t.Workers.IndexOf(w);
        Check(!t.CanStaffHut(i) && !t.AssignBuilder(1,i) && !t.AssignHauler(1,i) &&
            !t.Appoint(i) && !t.Eligible(w),"busy "+w.Task);
        var bad=BreadRouteChecks.Copy(t);
        bad.Workers[i].BuilderSlot=1;
        Check(!SettlementCheckpoint.Accepts(bad,false),"conflicting appointment");
        bad=BreadRouteChecks.Copy(t);
        bad.Workers[i].Steps=1;
        bad.Workers[i].Cursor=bad.Workers[i].Path.Count;
        Check(!SettlementCheckpoint.Accepts(bad,false),"missing next step");
    }

    static void ReturnWalk()
    {
        var t=Town.RiverMeadow(9,Difficulty.Normal,true);
        Check(t.TakeControl(t.Player),"guide at home");
        var tower=t.SecretAt(Secret.Lookout);
        Walk(t,tower.X,tower.Z+1);
        Check(t.Discover(Secret.Lookout),"survey");
        Walk(t,t.PassEnd().x,t.PassEnd().z);
        Check(t.MarkPass(),"open");
        Walk(t,t.HomeX,t.HomeZ);
        t.SetStock(Good.Plank,8);
        Check(t.PassGuest()==null && !t.BeginPassWalk(null),"no hammer");
        Check(t.Equip(Gear.Hammer),"make hammer");
        var guest=t.PassGuest();
        Check(guest!=null,"invitation "+t.DayTick+" "+string.Join(",",t.Workers.ConvertAll(w=>w.Name+" "+w.Task)));
        var blocked=BreadRouteChecks.Copy(t);
        var barrier=new Site {Kind=Kind.Cottage,X=t.PassEnd().x,Z=t.PassEnd().z,Complete=true};
        blocked.RegisterSite(barrier);
        blocked.MapRevision++;
        Check(blocked.PassGuest()==null,"blocked route");
        var evening=BreadRouteChecks.Copy(t);
        evening.DayTick=Town.NightTick-1;
        Check(evening.PassGuest()==null,"leave time to come home");
        guest.Task=Work.Back;
        Check(!t.BeginPassWalk(guest) && !t.HasTarget,"stale invitation");
        guest.Task=Work.Idle;
        Check(t.BeginPassWalk(guest) && !t.BeginPassWalk(guest) && !t.Eligible(guest),"one companion");
        t.Tick(3);
        Reserved(t,guest);
        Check(!t.SignPass() && guest.X!=t.HomeX,"travelling");
        blocked=BreadRouteChecks.Copy(t);
        blocked.RegisterSite(barrier);
        blocked.MapRevision++;
        blocked.Tick(.05f);
        Check(blocked.PassWalker==null && blocked.PassSigner==null,"lost route");
        var together=BreadRouteChecks.Copy(t);
        for(int i=0;i<1200 && !together.AtMarkerTogether;i++) together.Tick(.05f);
        Check(together.AtMarkerTogether && together.PassSigner==null,"uninterrupted walk");
        foreach(bool overview in new[]{false,true})
        {
            var waiting=BreadRouteChecks.Copy(together);
            if(overview) waiting.ReleaseControl();
            for(int i=0;i<=Town.IdleDelay;i++) waiting.Tick(.05f);
            Check(!waiting.HelpingVillage && waiting.IdleTicks==0 && waiting.PassWalker!=null,
                "waiting at marker "+overview+" "+waiting.Workers[waiting.Player].Task+" "+waiting.IdleTicks);
            Check(waiting.EndPassWalk(),"end wait");
            waiting.Tick(.05f);
            Check(waiting.IdleTicks==(overview ? 1 : 0),"only Village resumes help");
        }
        var cancelled=BreadRouteChecks.Copy(t);
        Check(cancelled.EndPassWalk() && !cancelled.EndPassWalk() && cancelled.HasTarget &&
            cancelled.PassSigner==null,"independent recall");
        var bad=BreadRouteChecks.Copy(t);
        var extra=bad.Workers.Find(w=>w.Task==Work.Idle);
        extra.Task=Work.PassWalk;
        extra.Timer=20;
        extra.SiteIndex=-1;
        Check(!SettlementCheckpoint.Accepts(bad,false),"no second walker");
        bad=BreadRouteChecks.Copy(t);
        bad.PassWalker.Timer=0;
        Check(!SettlementCheckpoint.Accepts(bad,false),"expired walk");
        int face=guest.Face;
        t.ReleaseControl();
        t=BreadRouteChecks.Copy(t);
        Check(SettlementCheckpoint.Accepts(t,true) && t.PassWalker?.Face==face,"handoff");
        Check(t.TakeControl(t.Player),"resume");
        Walk(t,t.PassEnd().x,t.PassEnd().z);
        for(int i=0;i<1200 && !t.AtMarkerTogether;i++) t.Tick(.05f);
        Check(t.AtMarkerTogether && t.PassSigner==null,"meet "+t.DayTick);
        var late=BreadRouteChecks.Copy(t);
        late.PassWalker.Timer=1;
        late.Tick(.05f);
        Check(late.PassWalker==null && late.PassSigner==null && late.AtPass,"timeout");
        var hero=t.Workers[t.Player];
        int hammer=hero.Equipped;
        hero.Equipped=-1;
        Check(!t.SignPass(),"needs hammer at marker");
        hero.Equipped=hammer;
        Check(t.SignPass() && !t.SignPass() && t.HasTarget,"sign once");
        t=BreadRouteChecks.Copy(t);
        Check(SettlementCheckpoint.Accepts(t,false) && t.PassSigner==guest.Name &&
            t.Workers[t.Player].Gear==Gear.Hammer,"names and hammer");
        guest=t.Workers.Find(w=>w.Face==face);
        Reserved(t,guest);
        for(int i=0;i<1500 && (t.HasTarget || guest.Task==Work.PassHome);i++) t.Tick(.05f);
        Check(t.AtHall && guest.X==t.HomeX && guest.Z==t.HomeZ && t.PassGuest()==null,"home");
    }

    public static void Run()
    {
        ReturnWalk();
        for(int seed=0;seed<12;seed++)
        {
            var trial=Town.RiverMeadow(seed,Difficulty.Normal,false);
            var ridge=trial.SecretAt(Secret.Lookout);
            Check(trial.TravelTime(ridge.X,ridge.Z+1,trial.PassEnd().x,trial.PassEnd().z)>0,"trail on seed "+seed);
        }
        Check(SimulationClock.NormalSeconds(Town.SkiffTicks)==18 &&
            SimulationClock.NormalSeconds(Town.SkiffTicks*2-100)==27 &&
            SimulationClock.NormalSeconds(Town.MerchantJourney)==36 &&
            SimulationClock.NormalSeconds(Town.RelayJourney)==18,"normal speed");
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
