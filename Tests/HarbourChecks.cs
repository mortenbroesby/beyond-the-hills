using System;
using Hills;

static class HarbourChecks
{
    static void Check(bool ok,string detail)
    {
        if(!ok) throw new Exception("Harbour: "+detail);
    }

    static void Walk(Town t,int z)
    {
        Check(t.MoveTo(t.LandingX(z),z)=="","start walk "+z);
        for(int i=0;i<1800 && t.HasTarget;i++) t.Tick(.05f);
        Check(t.AtLanding(z),"reach bank "+z);
    }

    static void Navigate(Town t)
    {
        for(int tick=0;tick<=Town.SkiffTicks;tick++)
        {
            var p=t.SkiffPoint(tick);
            var a=t.SkiffPoint(tick-1);
            var b=t.SkiffPoint(tick+1);
            float dx=b.x-a.x,dz=b.z-a.z;
            float length=MathF.Sqrt(dx*dx+dz*dz);
            dx/=length;
            dz/=length;
            // Sample the pointed clinker hull, including its bow, stern and widest beam.
            for(int i=-10;i<=10;i++)
            for(int side=-1;side<=1;side+=2)
            {
                float along=i*.12f,across=side*(.49f-.0043f*i*i);
                float x=p.x+along*dx+across*dz,z=p.z+along*dz-across*dx;
                Check(t.Rivers.At(x,z,true).Bank<0,"grounded hull "+tick+" "+x+" "+z);
            }
        }
    }

    static void Conflicts(Town t)
    {
        // This bend has no legal deck today. Exercise both kinds of span independently of the terrain filter.
        var copy=BreadRouteChecks.Copy(t);
        foreach(int z in new[]{14,22,33})
        {
            copy.Bridges.Add(z);
            if(z==14 || z==33) Check(!copy.LandingVisible(z==14 ? Town.LowerWharf : Town.UpperWharf),"hide beside deck");
            Check(!copy.RepairLanding(Town.LowerWharf),"existing span "+z);
            copy.Bridges.Remove(z);
            var builder=copy.Workers[0];
            builder.Task=Work.Bridge;
            builder.PickupZ=z;
            Check(!copy.RepairLanding(Town.LowerWharf),"pending span "+z);
            builder.Task=Work.Idle;
        }
        copy.RegisterSite(new Site {Kind=Kind.Sauna,Complete=true,X=6,Z=16,Facing=3});
        Check(!copy.LandingVisible(Town.LowerWharf) && copy.LandingVisible(Town.UpperWharf),"hide only occupied dock");
        Check(!copy.RepairLanding(Town.LowerWharf) && copy.Workers[copy.Player].Count(Good.Log)==1,"occupied landing");
    }

    static void Traffic(Town t,bool village,int start,int finish)
    {
        Check(t.NetRun() && !t.NetRun() && !t.LaunchSkiff(),"one net");
        if(village) t.ReleaseControl();
        t.Tick(5,busy:true);
        t.Tick(0);
        t=BreadRouteChecks.Copy(t);
        Check(t.Voyage==RiverRun.Net && t.SailingTicks==100 && SettlementCheckpoint.Accepts(t,village),"net out");
        t.Tick(5,busy:true);
        Check(t.SkiffFrom==finish && t.SailingTicks==200 && t.Voyage==RiverRun.Catch && !t.CollectRun(),"net turn");
        t.Tick(10,busy:true);
        if(village) Check(t.TakeControl(t.Player),"regain control");
        for(int i=0;i<800 && !t.CanArrangePack;i++) t.Tick(.05f,busy:true);
        Walk(t,start);
        t=BreadRouteChecks.Copy(t);
        var w=t.Workers[t.Player];
        int fish=t.Fish,personal=t.PersonalFish;
        Check(SettlementCheckpoint.Accepts(t,false) && !t.LaunchSkiff() && !t.LoadSkiff() &&
            t.CollectRun() && !t.CollectRun() && t.Fish==fish,"collect one catch");
        if(village)
        {
            Check(w.Catch && w.Task==Work.Back && SettlementCheckpoint.Accepts(t,false),"carry home");
            int made=t.Today.Fresh.Made;
            for(int i=0;i<800 && w.Catch;i++) t.Tick(.05f,busy:true);
            Check(!w.Catch && t.Today.Fresh.Made>made,"delivered supper");
        }
        else Check(t.PersonalFish==personal+1,"solo food");

        t.Tick(2*Town.DaySeconds-t.DayTick*.05f+40,busy:true);
        for(int i=0;i<800 && !t.CanArrangePack;i++) t.Tick(.05f,busy:true);
        Walk(t,start);
        Check(t.MarketOpen && !t.TradeRun() && w.Add(Good.Log,1,true) && t.LoadSkiff() &&
            !t.NetRun(),"only loaded trade");
        var closed=BreadRouteChecks.Copy(t);
        closed.Tick(155-closed.DayTick*.05f,busy:true);
        var late=BreadRouteChecks.Copy(closed);
        Check(late.TradeRun(),"last call");
        late.Tick(20,busy:true);
        Check(!late.MarketOpen && late.CollectRun() && late.Sold(0),"honour after closing");
        closed.Tick(6,busy:true);
        Check(!closed.MarketOpen && !closed.TradeRun() && closed.SkiffLoad.Fresh==1,"closed market");
        int boards=w.Count(Good.Plank);
        Check(t.TradeRun() && t.Sold(0) && !t.TradeRun() && !t.UnloadSkiff(),"one sale");
        t.Tick(5,busy:true);
        t=BreadRouteChecks.Copy(t);
        Check(t.Voyage==RiverRun.Market && t.SkiffLoad.Fresh==1 && SettlementCheckpoint.Accepts(t,false),"trade out");
        var bad=BreadRouteChecks.Copy(t);
        bad.MarketSold=0;
        Check(!bad.ValidHarbour(),"unsold order");
        bad.MarketSold=t.MarketSold;
        bad.SkiffSaleDay=0;
        bad.Voyage=RiverRun.Net;
        Check(!bad.ValidHarbour(),"log in net");
        bad.SkiffSaleDay=3;
        bad.Voyage=RiverRun.Market;
        bad.SailingTicks=0;
        Check(!bad.ValidHarbour(),"stalled barter");
        t.Tick(10,busy:true);
        t=BreadRouteChecks.Copy(t);
        Check(t.Voyage==RiverRun.Boards && t.SkiffFrom==finish && t.SkiffLoad.Empty &&
            !t.CollectRun() && SettlementCheckpoint.Accepts(t,false),"boards back");
        t.Tick(5,busy:true);
        var full=BreadRouteChecks.Copy(t);
        while(full.Workers[full.Player].Add(Good.Stone)) {}
        Check(!full.CollectRun() && full.Voyage==RiverRun.Boards,"hold full pack");
        w=t.Workers[t.Player];
        Check(t.CollectRun() && !t.CollectRun() && w.Count(Good.Plank)==boards+2 &&
            w.Add(Good.Log) && t.LoadSkiff() && !t.TradeRun() && t.UnloadSkiff(),"no second sale");
        Check(t.MoveTo(t.MarketX,t.MarketZ+1)=="","visit cart");
        for(int i=0;i<800 && t.HasTarget;i++) t.Tick(.05f,busy:true);
        Check(t.AtMarket && !t.Barter(3,0) && t.BarterIssue(0)=="Sold","cart shares stock");
    }

    public static void Run()
    {
        const int low=Town.LowerWharf,high=Town.UpperWharf;
        foreach(bool highlands in new[]{false,true})
        foreach(bool village in new[]{false,true})
        {
            var t=Town.RiverMeadow(9,Difficulty.Normal,village,highlands);
            if(village) Check(t.TakeControl(t.Player),"guide Runa");
            Check(!t.RepairLanding(low) && !t.RepairLanding(0),"no remote repair");
            Walk(t,low);
            Check(!t.Known(t.LandingX(high),high) && !t.RepairLanding(low),"survey both banks first");
            Walk(t,high);
            Check(t.Workers[t.Player].Count(Good.Log)==1 && t.ValidHarbour(),"walking spends nothing");
            if(village)
            {
                Walk(t,low);
                Conflicts(t);
            }
            int start=village ? low : high,finish=village ? high : low;
            int crossing=0;
            if(village)
            {
                var before=BreadRouteChecks.Copy(t);
                Array.Fill(before.Discovered,-1);
                crossing=before.SuggestBridge();
                Check(before.BridgeSiteIssue(crossing)==null,"legal starting crossing "+crossing);
            }
            int stock=t.Available(Good.Log);
            Check(t.RepairLanding(start) && !t.RepairLanding(start) && t.SkiffFrom==start &&
                !t.LoadSkiff() && !t.LaunchSkiff() && t.Workers[t.Player].Count(Good.Log)==0 &&
                stock==t.Available(Good.Log),"first repair");
            t=BreadRouteChecks.Copy(t);
            Check(SettlementCheckpoint.Accepts(t,false) && !t.SaunaShore(6,16,3) &&
                !t.SaunaShore(15,31,3) && t.FishingSpot(t.LandingX(low),low),"reserve both ends and keep fishing");
            if(village)
            {
                var occupied=BreadRouteChecks.Copy(t);
                occupied.Bridges.Add(14);
                Check(!occupied.ValidHarbour(),"restore inside bridge margin");
                occupied.Bridges.Clear();
                Array.Fill(occupied.Discovered,-1);
                Check(occupied.BridgeSiteIssue(crossing)==null,"starting crossing remains open "+crossing);
                occupied.RegisterSite(new Site {Kind=Kind.Sauna,Complete=true,X=15,Z=31,Facing=3});
                Check(!occupied.ValidHarbour(),"restore inside sauna");
            }
            Walk(t,finish);
            Check(!t.RepairLanding(finish),"no free timber");
            Check(t.Workers[t.Player].Add(Good.Log) && t.RepairLanding(finish) && !t.LoadSkiff() &&
                !t.LaunchSkiff() && t.HarbourOpen,"other repair and no remote freight");
            Walk(t,start);
            Navigate(t);
            Traffic(BreadRouteChecks.Copy(t),village,start,finish);
            var runa=t.Workers[t.Player];
            Check(!t.LoadSkiff() && runa.Add(Good.Log,1,true) && t.LoadSkiff() && !t.LoadSkiff() &&
                t.SkiffLoad.Fresh==1 && t.UnloadSkiff() && !t.UnloadSkiff() && t.LoadSkiff(),"stage and cancel");
            Check(t.LaunchSkiff() && !t.LaunchSkiff() && !t.UnloadSkiff() && runa.Count(Good.Log)==0,"under way");
            if(village) t.ReleaseControl();
            t.Tick(5);
            t.Tick(0);
            t=BreadRouteChecks.Copy(t);
            Check(t.SailingTicks==100 && t.SkiffLoad.Fresh==1 && SettlementCheckpoint.Accepts(t,village),"midstream recovery");
            var bad=BreadRouteChecks.Copy(t);
            bad.SailingTicks=Town.SkiffTicks+1;
            Check(!SettlementCheckpoint.Accepts(bad,village),"bad time");
            bad.SailingTicks=1;
            bad.SkiffLoad.Count=2;
            Check(!SettlementCheckpoint.Accepts(bad,village),"overload");
            bad.SkiffLoad.Count=1;
            bad.UpperRepaired=false;
            Check(!SettlementCheckpoint.Accepts(bad,village),"missing repair");
            t.Tick(5);
            Check(t.SailingTicks==0 && t.SkiffFrom==finish && !t.UnloadSkiff(),"moored away");
            if(village) Check(t.TakeControl(t.Player),"return to Runa");
            Walk(t,finish);
            var full=BreadRouteChecks.Copy(t);
            while(full.Workers[full.Player].Add(Good.Stone)) {}
            Check(!full.UnloadSkiff() && full.SkiffLoad.Fresh==1,"full pack");
            Check(t.UnloadSkiff() && !t.UnloadSkiff() && t.Workers[t.Player].Count(Good.Log)==1 &&
                Array.Exists(t.Workers[t.Player].Slots,s=>s.Good==Good.Log && s.Fresh==1),"one fresh receipt");
            Check(t.LaunchSkiff(),"empty return");
            t.Tick(10);
            Check(t.SkiffFrom==start && t.SkiffLoad.Empty && SettlementCheckpoint.Accepts(t,false),"return");
        }
        Console.WriteLine("Passed two landings, both directions, timber, net, shared market sale and recovery.");
    }
}
