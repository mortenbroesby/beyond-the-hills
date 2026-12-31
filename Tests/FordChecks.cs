using System;
using Hills;

static class FordChecks
{
    const int Row=Town.FordRow;
    static void Check(bool ok,string detail)
    {
        if(!ok) throw new Exception("Alder Ford: "+detail);
    }

    static void Arrive(Town t,int x,int z)
    {
        string issue=t.MoveTo(x,z);
        Check(issue=="","route "+issue);
        for(int i=0;i<3200 && t.HasTarget;i++) t.Tick(.05f);
        Check(!t.HasTarget && Town.Parent(Town.Fine(t.Workers[t.Player].X))==x,"arrival");
    }

    static void Margin(Town t)
    {
        int reach=t.DeckReach(Row),centre=t.RiverX(Row);
        foreach(var kind in Enum.GetValues<Kind>())
        for(int turn=0;turn<4;turn++)
        for(int x=centre-reach-6;x<=centre+reach+6;x++)
        for(int z=Row-6;z<=Row+6;z++)
        {
            var area=Town.Yard(x,z,kind,turn);
            int across=Math.Max(centre-reach-Town.Parent(area.MaxGX),Town.Parent(area.GX)-centre-reach)-1;
            int along=Math.Max(Row-Town.Parent(area.MaxGZ),Town.Parent(area.GZ)-Row)-1;
            Check(t.NearBridge(x,z,kind,turn)==(Math.Max(across,along)<2),"margin");
        }
    }

    public static void Run()
    {
        foreach(bool village in new[]{false,true})
        {
            var t=Town.RiverMeadow(9,Difficulty.Normal,village);
            if(village) Check(t.TakeControl(t.Player),"guide");
            var stone=t.SecretAt(Secret.Ford);
            int bank=stone.X,far=t.RiverX(Row)+t.DeckReach(Row);
            Check(!t.Known(bank,stone.Z) && !t.DecideFord(FordChoice.Salvage),"remote");
            Margin(t);
            var unseen=BreadRouteChecks.Copy(t);
            unseen.Ford=FordChoice.Salvage;
            unseen.FordDay=t.Day;
            Check(!SettlementCheckpoint.Accepts(unseen,false),"unseen");
            Arrive(t,bank,Row);
            Check(t.AtSecret(Secret.Ford) && t.BridgeChannel(Row) && t.TravelTime(bank,Row,far,Row)<0 &&
                t.BridgeSiteIssue(Row)!=null && !t.BuildBridge(Row) && !t.DecideFord(FordChoice.Repair) &&
                !t.DecideFord((FordChoice)99) && t.FordDay==0,"gap and no plank");
            var bad=BreadRouteChecks.Copy(t);
            Array.Fill(bad.Workers[bad.Player].Slots,new PackSlot {Good=Good.Log,Count=1});
            Check(!bad.DecideFord(FordChoice.Salvage) && bad.FordBroken,"full pack");
            Check(!t.PoleGround(bank,Row) && !t.FishingSpot(t.LandingX(Row),Row),"ramp clear");
            bad.Ford=(FordChoice)99;
            bad.FordDay=t.Day;
            Check(!bad.ValidBridges(),"invalid outcome");
            bad=BreadRouteChecks.Copy(t);
            bad.Bridges.Add(Row);
            Check(!bad.ValidBridges(),"unauthorised deck");
            Check(t.Workers[t.Player].Add(Good.Plank),"provision");
            bad=BreadRouteChecks.Copy(t);
            bad.Poles.Add(new Pole {X=bank,Z=Row});
            Check(!bad.DecideFord(FordChoice.Repair) && bad.FordBroken,"blocked deck");
            bad.Poles.Clear();
            bad.Sites.Add(new Site {Kind=Kind.Cottage,X=bank-1,Z=Row});
            Check(!bad.ValidBridges() && !bad.DecideFord(FordChoice.Repair) &&
                bad.Workers[bad.Player].Count(Good.Plank)==1,"yard first");
            if(!village)
            {
                // Isolate the bridge clearance check from terrain slope. A tent is stored
                // as a suspended hall until the settlers are invited.
                var camp=BreadRouteChecks.Copy(t);
                int x=bank-2,z=Row+4;
                camp.Sites.Add(new Site {Kind=Kind.Hall,X=x,Z=z,Suspended=true});
                Check(!camp.NearBridge(x,z) && camp.NearBridge(x,z,Kind.Hall) && camp.ValidBridges(),"tent edge");
                Check(camp.DecideFord(FordChoice.Repair) && camp.ValidBridges(),"repair beside tent");
                camp.Sites[0].Z--;
                Check(!camp.ValidBridges(),"tent intrusion");
            }
            foreach(var decision in new[]{FordChoice.Salvage,FordChoice.Repair})
            {
                var branch=BreadRouteChecks.Copy(t);
                int revision=branch.MapRevision,stock=branch.Available(Good.Plank);
                bool repair=decision==FordChoice.Repair;
                Check(branch.DecideFord(decision) && branch.FordDay==t.Day &&
                    branch.Workers[branch.Player].Count(Good.Plank)==(repair ? 0 : 2) &&
                    branch.Available(Good.Plank)==stock && branch.MapRevision==revision+(repair ? 1 : 0),"cost");
                branch=BreadRouteChecks.Copy(branch);
                Check(SettlementCheckpoint.Accepts(branch,false) && !branch.DecideFord(FordChoice.Salvage) &&
                    !branch.DecideFord(FordChoice.Repair),"once");
                if(repair)
                {
                    Margin(branch);
                    Check(branch.Known(far,Row) && branch.TravelTime(bank,Row,far,Row)>0,"open route");
                    Arrive(branch,far,Row);
                    Arrive(branch,bank,Row);
                    var broken=BreadRouteChecks.Copy(branch);
                    broken.Bridges.Clear();
                    Check(!SettlementCheckpoint.Accepts(broken,false),"missing deck");
                    branch.Bridges.Add(Row);
                    Check(!SettlementCheckpoint.Accepts(branch,false),"duplicate deck");
                    branch.Bridges.RemoveAt(branch.Bridges.Count-1);
                }
                else Check(!branch.NearBridge(bank-1,Row) && branch.TravelTime(bank,Row,far,Row)<0,"open water");
                if(!village)
                {
                    Arrive(branch,0,1);
                    Check(branch.OrderVillage(-5,0,0) && SettlementCheckpoint.Accepts(branch,false),"found");
                    branch.Tick(5);
                    for(int i=0;i<2400 && !branch.HallReady;i++) branch.Tick(.05f);
                    Check(branch.HallReady && SettlementCheckpoint.Accepts(branch,false),"founded");
                }
                if(!repair)
                {
                    Check(branch.BridgeSiteIssue(Row)==null,"release reach");
                    branch.SetStock(Good.Plank,12);
                    for(int i=0;i<2400 && !branch.BuildBridge(Row);i++) branch.Tick(.05f);
                    Check(branch.BridgeBuilder!=null,"order replacement "+branch.BridgeIssue(Row));
                    for(int i=0;i<2400 && !branch.Bridges.Contains(Row);i++) branch.Tick(.05f);
                    Check(branch.Bridges.Contains(Row) && branch.ValidBridges(),"rebuild");
                }
                branch.Day+=branch.DaysToChange;
                Check(branch.Ford==decision && branch.FordSeason==Season.Spring && branch.CurrentSeason==Season.Summer,"memory");
                branch.FordDay=0;
                Check(!SettlementCheckpoint.Accepts(branch,false),"missing date");
                branch.FordDay=branch.Day+1;
                Check(!SettlementCheckpoint.Accepts(branch,false),"future date");
            }
        }
        Console.WriteLine("Passed Alder Ford margin, pack costs, crossing, ordinary rebuilding and recovery.");
    }
}
