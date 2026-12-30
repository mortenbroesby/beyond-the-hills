using System;
using System.Text.Json;
using Hills;

static class BridgeWalkChecks
{
    static void Check(bool ok,string issue)
    {
        if(!ok) throw new Exception(issue);
    }

    static Town Start()
    {
        var t=Town.NewValley(7,Valley.Meadow,Difficulty.Easy);
        t.SetPlanning(false);
        t.ReleaseControl();
        t.Trees.Clear();
        Array.Fill(t.Discovered,-1);
        t.SetStock(Good.Plank,8);
        t.SetStock(Good.Stone,0);
        t.Bridges.Clear();
        t.Mode=Difficulty.Normal;
        return t;
    }

    static int Delivered(Town t)
    {
        t.Workers.RemoveRange(1,t.Workers.Count-1);
        t.Tick(60);
        return t.Available(Good.Stone);
    }

    static void Discovery(Valley map)
    {
        var t=Town.NewValley(7,map,Difficulty.Easy);
        t.SetPlanning(false);
        t.ReleaseControl();
        t.Bridges.Clear();
        t.Mode=Difficulty.Normal;
        Array.Fill(t.Discovered,-1);
        t.SetStock(Good.Plank,8);
        t.SetStock(Good.Bread,12);
        int target=t.RiverDestination;
        int near=0,far=0,best=int.MaxValue,worst=0;
        for(int z=-12;z<=12;z++)
        {
            if(t.BridgeIssue(z)!=null) continue;
            int ticks=t.DiscoveryWalk(z,target);
            Check(ticks>0,"Legal discovery walk "+map);
            if(ticks<best) { best=ticks; near=z; }
            if(ticks>worst) { worst=ticks; far=z; }
        }
        Check(best<worst && t.Bridges.Count==0 && !t.SendHero(t.Adventurer,target) &&
            t.Available(Good.Plank)==8 && t.Available(Good.Bread)==12,"Compare without ordering "+map);
        var waiting=BreadRouteChecks.Copy(t);
        waiting.SetStock(Good.Plank,0);
        Check(waiting.DiscoveryWalk(near,target)==best && !waiting.BuildBridge(near) &&
            waiting.DiscoveryWalk(waiting.MapMaxCoord,target)<0,"Compare while saving for a plank");
        foreach(int row in new[]{near,far})
        {
            var run=BreadRouteChecks.Copy(t);
            Check(run.BuildBridge(row) && run.Available(Good.Plank)==7 && run.Destination<0,"Only order deck");
            for(int i=0;i<1800 && run.Bridges.Count==0;i++) run.Tick(.05f);
            var scout=run.Workers[run.Adventurer];
            scout.X=0;
            scout.Z=1;
            Check(run.SendHero(run.Adventurer,target) && run.RiverSource<0,"Explicit trip after building");
            int elapsed=0;
            while(run.Destination>=0 && elapsed<2400) { run.Tick(.05f); elapsed++; }
            int expected=row==near ? best : worst;
            Console.WriteLine($"{map} row {row} lead {target} walk {expected} actual {elapsed}");
            Check(run.RiverSource==target && elapsed==expected,"Walk differs from proposed deck "+map);
        }
    }

    static void LoadedShortcut()
    {
        const int row=6;
        var t=Start();
        t.Bridges.Add(-9);
        t.RegisterSite(new Site {Kind=Kind.Quarry,X=14,Z=8,Facing=1,Complete=true});
        Site Quarry() => t.Sites[1];
        void Until(Func<bool> done,string reason)
        {
            for(int i=0;i<2400 && !done();i++) t.Tick(.05f);
            Check(done(),reason);
        }
        Check(t.PreviewDelivery(row).Forecast==0,"A gate is not a measured delivery");
        Until(()=>Quarry().LastDelivery.Ticks>0,"No first stone receipt");
        string Snapshot() => JsonSerializer.Serialize(t,new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true});
        var initial=Snapshot();
        var plan=t.PreviewDelivery(row);
        Check(plan.Before.Units==2 && plan.Before.Product==Good.Stone && plan.Before.To==t.Sites[0].Number &&
            plan.Forecast>0 && plan.Forecast<plan.Before.Ticks && t.PreviewDelivery(-12).Forecast==0 &&
            Snapshot()==initial,"Preview needs a real load and cannot spend");
        Check(t.BuildBridge(row) && t.Available(Good.Plank)==7,"Commit once");
        t=BreadRouteChecks.Copy(t);
        Until(()=>t.Bridges.Contains(row),"Deck not built");
        Check(t.Shortcut.Actual==0,"No result at completion");
        Until(()=>t.Workers.Exists(w=>w.CarryingTrip.From==Quarry().Number &&
            w.CarryingTrip.Revision==t.MapRevision && w.Cursor>1),"No new loaded trip");
        var mid=BreadRouteChecks.Copy(t);
        t.Shortcut.Before.Units=1;
        Until(()=>Quarry().LastDelivery.Revision==t.MapRevision,"No new receipt");
        Check(t.Shortcut.Actual==0,"Different load counted");
        t=BreadRouteChecks.Copy(mid);
        t.MapRevision++;
        t.Tick(25);
        Check(t.Shortcut.Actual==0,"Changed map counted");
        t=mid;
        Until(()=>t.Shortcut.Actual>0,"Restored receipt missed");
        Check(t.Shortcut.Crossed && t.Shortcut.Actual==plan.Forecast,"Measured leg must use the new deck");
        int result=t.Shortcut.Actual;
        t.Tick(40);
        Check(t.Shortcut.Actual==result,"Later trip replaced comparison");
        Console.WriteLine($"Loaded stone {plan.Before.Ticks} to {result} ticks, forecast {plan.Forecast}");
    }

    public static void Run()
    {
        LoadedShortcut();
        foreach(var map in Enum.GetValues<Valley>()) Discovery(map);
        var t=Start();
        const int row=6;
        Check(t.BridgeIssue(row)==null && t.BridgeGain(row).Site==null &&
            !t.Inside(t.RiverX(row),row) && t.Available(Good.Plank)==8,"First plan cannot open the river");
        t.Bridges.Add(-9);
        Check(t.ValidBridges() && t.BridgeGain(row).Site==null,"No sites yet");
        Check(t.CanPlace(Kind.Quarry,14,8,1),"Far bank quarry");
        var q=new Site{Kind=Kind.Quarry,X=14,Z=8,Facing=1,Complete=true};
        t.Sites.Add(q);
        var options=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
        string before=JsonSerializer.Serialize(t,options);
        var plan=t.BridgeGain(row);
        Check(plan.Site==q && plan.After<plan.Before && t.BridgeGain(-12).Site==null,"Compare two spans");
        Check(JsonSerializer.Serialize(t,options)==before,"The map, stock and orders must remain unchanged");
        float Walk() => t.TravelTime(0,1,13,8)+t.TravelTime(13,8,0,1);
        Check(Math.Abs(plan.Before-Walk())<.001f && t.BuildBridge(row),"Compare the existing route");
        t=JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,options),options);
        Check(t.ValidBridges() && Math.Abs(plan.Before-Walk())<.001f,"No shortcut while building");
        for(int tick=0;tick<600 && t.BridgeBuilder!=null;tick++) t.Tick(.05f);
        Check(t.Bridges.Contains(row) && Math.Abs(plan.After-Walk())<.001f,"Match the completed route");
        var a=JsonSerializer.Deserialize<Town>(before,options);
        var b=JsonSerializer.Deserialize<Town>(before,options);
        b.Bridges.Add(row);
        int old=Delivered(a),fresh=Delivered(b);
        Console.WriteLine($"Meadow round trip {plan.Before} to {plan.After}, delivered {old} to {fresh}");
        Check(fresh>old,"Shorter walk should improve delivered stone");
        Console.WriteLine("Passed bridge forecasts, restoration, and actual deliveries.");
    }
}
