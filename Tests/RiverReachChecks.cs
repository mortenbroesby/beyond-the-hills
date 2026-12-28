using System;
using Hills;

static class RiverReachChecks
{
    static void Check(bool ok,string detail)
    {
        if(!ok) throw new Exception("River reach: "+detail);
    }

    public static void Run()
    {
        var flow=new StreamFlow(Town.NewJourney(9));
        Check(flow.Speed(0)>flow.Speed(6),"velocity drops in the wider pool");
        float first=flow.Depth(flow.End-1);
        for(int tick=0;tick<1200;tick++)
        {
            double before=flow.Stored;
            var flux=flow.Step(tick<600 ? .54f : 0);
            Check(Math.Abs(flow.Stored-before-flux.supplied+flux.drained)<.0001,"conserved channel volume");
            if(tick==0) Check(flow.Depth(flow.End)>StreamFlow.RestDepth && flow.Depth(flow.End-1)==first,
                "a pulse cannot skip storage");
            if(tick==500) Check(flow.Depth(flow.End-4)>StreamFlow.RestDepth,"downstream arrival");
            for(int z=flow.Start;z<=flow.End;z++)
                Check(flow.Depth(z)>=0 && flow.Depth(z)<StreamFlow.Bed,"water within banks");
        }
        Check(flow.Depth(flow.End-4)<first,"drawdown after supply stops");
        var local=new StreamFlow(Town.NewJourney(9));
        for(int i=0;i<200;i++)
        {
            double before=local.Stored;
            var flux=local.Step(.31f,.15f);
            Check(Math.Abs(local.Stored-before-flux.supplied+flux.drained)<.0001,"groundwater balance");
        }
        Check(local.Depth(10)>local.Depth(13) && local.Depth(13)==StreamFlow.RestDepth,"local flow goes downstream");
        const int row=6;
        foreach(var mode in new[]{Difficulty.Easy,Difficulty.Normal})
        {
            var runa=Town.NewJourney(9,mode);
            var t=Town.NewVillage(9,mode);
            int centre=t.RiverX(row),width=t.HalfWidth(row);
            int left=centre-width-1,right=centre+width+1;
            Check(t.RiverX(0)==8 && t.HalfWidth(0)==0 && centre>=11 && width>=2 &&
                runa.RiverX(row)==centre && runa.HalfWidth(row)==width,"Both openings bend beyond the old crossing");
            for(int z=-16;z<=15;z++)
                Check(Math.Abs(t.RiverX(z)-t.RiverX(z+1))<=t.HalfWidth(z)+t.HalfWidth(z+1),
                    "The channel stays connected around the bends");
            Check(t.FishingSpot(left,row) && !t.FishingSpot(right,row) && !t.FishingSpot(left+1,row),
                "Fish from the accessible dry bank only");
            t.SetStock(Good.Plank,8);
            Check(!t.BuildBridge(3) && t.Available(Good.Plank)==8,"Reject a sharp bend before charging");
            t.Poles.Add(new Pole(left-1,row));
            Check(!t.BuildBridge(row) && t.Available(Good.Plank)==8,"Check the outermost plank before dispatch");
            t.Poles.Clear();
            int destination=t.RiverDestination;
            int walk=t.DiscoveryWalk(row,destination);
            Check(walk>0 && t.TravelTime(left,row,right,row)<0 && t.BuildBridge(row) && t.Available(Good.Plank)==7,
                "Preview the whole span without opening it");
            Check(t.BridgeBuilder.PickupX==left && t.ValidBridges() && !t.FishingSpot(left,row) &&
                !t.PoleGround(left-1,row),"Reserve the near landing during the build");
            t.BridgeBuilder.PickupX++;
            Check(!t.ValidBridges(),"Reject a builder in the current");
            t.BridgeBuilder.PickupX--;
            t=BreadRouteChecks.Copy(t);
            Check(SettlementCheckpoint.Accepts(t,true),"Accept a crossing in progress");
            for(int i=0;i<1800 && t.Bridges.Count==0;i++) t.Tick(.05f);
            Check(SettlementCheckpoint.Accepts(t,true) && t.Bridges.Contains(row) && t.TravelTime(left,row,right,row)>0 &&
                !t.PoleGround(right+1,row),"Recover and reach the far landing");
            var lead=Town.Places[destination];
            float actual=t.TravelTime(t.HomeX,t.HomeZ,lead.X,lead.Z)+t.TravelTime(lead.X,lead.Z,t.HomeX,t.HomeZ);
            Check(Math.Abs(actual*20-walk)<.01f,"Projected walk matches both legs of the completed route");
            for(int x=left+1;x<right;x++)
                Check(t.Water(x,row) && t.Inside(x,row) && !t.Inside(x,row-1) && !t.Inside(x,row+1),
                    "Only the completed deck opens the wet cells");
        }
    }
}
