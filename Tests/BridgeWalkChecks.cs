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

    public static void Run()
    {
        var t=Start();
        const int row=6;
        Check(t.BridgeIssue(row)==null && t.BridgeGain(row).Site==null &&
            !t.Inside(t.RiverX(row),row) && t.Available(Good.Plank)==8,"First plan cannot open the river");
        t.Bridges.Add(-9);
        Check(t.ValidBridges() && t.BridgeGain(row).Site==null,"No sites yet");
        Check(t.CanPlace(Kind.Quarry,13,8,1),"Far bank quarry");
        var q=new Site{Kind=Kind.Quarry,X=13,Z=8,Facing=1,Complete=true};
        t.Sites.Add(q);
        var options=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
        string before=JsonSerializer.Serialize(t,options);
        var plan=t.BridgeGain(row);
        Check(plan.Site==q && plan.After<plan.Before && t.BridgeGain(-12).Site==null,"Compare two spans");
        Check(JsonSerializer.Serialize(t,options)==before,"The map, stock and orders must remain unchanged");
        float Walk() => t.TravelTime(0,1,12,8)+t.TravelTime(12,8,0,1);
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
