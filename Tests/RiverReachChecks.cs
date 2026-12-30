using System;
using Hills;

static class RiverReachChecks
{
    static void Check(bool ok,string detail)
    {
        if(!ok) throw new Exception("River reach: "+detail);
    }

    static void CheckLakes()
    {
        foreach(bool highlands in new[]{false,true})
        foreach(bool village in new[]{false,true})
        {
            var t=Town.RiverMeadow(9,Difficulty.Normal,village,highlands);
            var restored=BreadRouteChecks.Copy(t);
            Check(SettlementCheckpoint.Accepts(restored,village),"lake landscape recovery");
            Array.Fill(t.Discovered,-1);
            Check(t.Water(-62,25) && t.Water(-52,25) && t.TravelTime(0,1,-57,25)>0,
                "walk onto the wooded point between the coves");
            foreach(var (cx,cz) in new[]{(-54,29),(-49,-52)})
            {
                Check(!t.Inside(cx,cz) && !t.CanPlace(Kind.Cottage,cx,cz) && !t.CanRoad(cx,cz),"lake blocks land use");
                int shore=cx;
                while(shore<=t.MapMaxCoord && t.Water(shore,cz)) shore++;
                Check(t.FishingSpot(shore,cz) && t.TravelTime(0,1,shore,cz)>0,"accessible lake bank");
                for(int z=cz-22;z<=cz+22;z++)
                for(int x=cx-22;x<=cx+22;x++)
                {
                    bool wet=t.Water(x,z);
                    var sample=t.Rivers.At(x,z);
                    Check(wet==(sample.Lake && sample.Bank<=0) && wet==restored.Water(x,z),"shared lake mask");
                    if(wet) Check(t.Rise(x,z)==0 && !t.Inside(x,z),"level water bed");
                }
            }
        }
        var challenge=ValleyDefinition.For(Valley.Meadow).Terrain;
        Check(!challenge.Water(-54,29) && !challenge.Water(-49,-52),"scripted terrain unchanged");
    }

    public static void Run()
    {
        CheckLakes();
        var valley=Town.NewJourney(9);
        for(int z=-20;z<=20;z++)
        {
            int x=valley.RiverX(z),width=1;
            for(int i=x-1;valley.Water(i,z);i--) width++;
            for(int i=x+1;valley.Water(i,z);i++) width++;
            Check(width>=4,"no narrow choke point near the village at "+z);
        }
        int channels=0;
        for(int x=1;x<65;x++) if(valley.Water(x,14) && !valley.Water(x-1,14)) channels++;
        Check(channels>=3,"a returning river should cross one row twice beside the main river");
        var network=valley.Rivers;
        // Measure the bed normal to the channel. Tile rows exaggerate diagonal widths.
        float run=-2*network.At(43,9).Bank,pool=-2*network.At(29,19).Bank;
        Check(run>=2.45f && pool<=3.55f && pool-run>.6f,"narrow eastern run and wider pool");
        Check(!valley.Water(43,11) && valley.Water(43,10),"dry bank above the eastern run");
        var flow=new RiverCurrent(network);
        for(int z=-valley.MapRadius;z<=valley.MapMaxCoord;z++)
        for(int x=network.West;x<=valley.MapMaxCoord;x++)
            Check(valley.Water(x,z)==(network.At(x,z).Bank<=0),"wet raster matches channel at "+x+","+z);
        int limit=valley.MapMaxCoord;
        Check(network[0].Tip.Z< -valley.MapRadius && network[network.Head].Tip.Z>limit &&
            network[network.Count-1].Tip.X>limit,"both sources and the drain are beyond the map");
        bool east=false;
        for(int z=-valley.MapRadius;z<=limit;z++) east|=valley.Water(limit,z);
        Check(valley.Water(valley.RiverX(limit),limit) && valley.Water(valley.RiverX(-limit-1),-limit-1) &&
            east,
            "water reaches all three map edges");
        int mouth=network.Junction,source=network.Count-1;
        Check(network[network.Head+1].Drain==mouth && network[mouth+1].Drain==mouth,"join has two inputs");
        for(int tick=0;tick<48500;tick++)
        {
            double before=flow.Stored;
            double inflow=tick<48000 ? .19 : 0;
            double outflow=flow.Step(.31,inflow);
            Check(Math.Abs(flow.Stored-before-(.31+inflow)*RiverCurrent.Interval+outflow)<1e-7,"conserved volume");
            if(tick==0) Check(flow.Depth(source)>RiverCurrent.Rest && flow.Depth(source-1)==RiverCurrent.Rest,
                "a pulse cannot skip storage");
            if(tick==47999) Check(flow.Depth(mouth-1)>RiverCurrent.Rest && flow.Depth(mouth+1)==RiverCurrent.Rest,
                "spring pulse travels past the junction without going uphill");
            if(tick%100!=0) continue;
            for(int i=0;i<network.Count;i++)
                Check(flow.Depth(i)>=0 && flow.Depth(i)<RiverCurrent.Bed,"water within banks");
        }
        Check(flow.Depth(source)<RiverCurrent.Rest,"spring drains when supply stops");
        const int row=6;
        foreach(var mode in new[]{Difficulty.Easy,Difficulty.Normal})
        {
            var runa=Town.NewJourney(9,mode);
            var t=Town.NewVillage(9,mode);
            int centre=t.RiverX(row),width=t.HalfWidth(row);
            int left=centre-width-1,right=centre+width+1;
            Check(t.Water(11,0) && t.HalfWidth(0)>=1 && centre>=11 && width>=2 &&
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
            // The ramps extend one tile past the first dry cells on both banks.
            Check(t.NearBridge(left-4,row) && !t.NearBridge(left-5,row) &&
                t.NearBridge(right+4,row) && !t.NearBridge(right+5,row),"Wide crossing reserves both ramp margins");
            t.BridgeBuilder.PickupX++;
            Check(!t.ValidBridges(),"Reject a builder in the current");
            t.BridgeBuilder.PickupX--;
            t=BreadRouteChecks.Copy(t);
            Check(SettlementCheckpoint.Accepts(t,true),"Accept a crossing in progress");
            for(int i=0;i<1800 && t.Bridges.Count==0;i++) t.Tick(.05f);
            Check(SettlementCheckpoint.Accepts(t,true) && t.Bridges.Contains(row) && t.TravelTime(left,row,right,row)>0 &&
                !t.PoleGround(right+1,row),"Recover and reach the far landing");
            var crowded=BreadRouteChecks.Copy(t);
            crowded.RegisterSite(new Site {Kind=Kind.Cottage,X=left-3,Z=row,Complete=true});
            Check(!crowded.ValidBridges() && !SettlementCheckpoint.Accepts(crowded,true),"Reject a home one tile from the ramp");
            Check(t.Known(13,11) && runa.Known(13,11),"both openings see the fork");
            Array.Fill(t.Discovered,-1);
            Check(t.TravelTime(21,8,21,21)<0 && t.AcrossRiver(21,21),"no walk around an off-map source");
            foreach(var place in Town.Places)
                Check(t.TravelTime(t.HomeX,t.HomeZ,place.X,place.Z)>0,"landmark reachable "+place.X);
            int banks=0;
            for(int x=16;x<=42;x++)
            for(int z=6;z<28;z++)
            {
                if(t.Water(x,z))
                    Check(!t.Inside(x,z) && !t.PoleGround(x,z),"the deck does not open a second channel");
                if(!t.FishingSpot(x,z)) continue;
                var dir=t.CastDirection(x,z);
                Check(t.Water(x+dir.x,z+dir.z),"cast faces a wet tile");
                if(dir.z!=0) banks++;
            }
            Check(banks>0,"fish across a transverse reach");
            var lead=Town.Places[destination];
            float actual=t.TravelTime(t.HomeX,t.HomeZ,lead.X,lead.Z)+t.TravelTime(lead.X,lead.Z,t.HomeX,t.HomeZ);
            Check(Math.Abs(actual*20-walk)<.01f,"Projected walk matches both legs of the completed route");
            for(int x=left+1;x<right;x++)
                Check(t.Water(x,row) && t.Inside(x,row) && !t.Inside(x,row-1) && !t.Inside(x,row+1),
                    "Only the completed deck opens the wet cells");
            int upper=12;
            while(upper<70 && t.BridgeSiteIssue(upper)!=null) upper++;
            Check(upper<70,"there is an upstream approach to the land between rivers");
            t.Bridges.Add(upper);
            Check(t.ValidBridges() && !t.AcrossRiver(21,21) && t.TravelTime(21,8,21,21)>0,
                "two decks connect both banks by way of the village");
        }
    }
}
