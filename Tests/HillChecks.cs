using System;
using Hills;

static class HillChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception("Hill pass: "+reason);
    }

    static void Walk(Town t,int x,int z)
    {
        string issue=t.MoveTo(x,z);
        Check(issue=="","path "+issue);
        for(int i=0;i<1800 && t.HasTarget;i++) t.Tick(.05f,busy:true);
        Check(!t.HasTarget && t.CanArrangePack,"arrive");
    }

    internal static void Run()
    {
        foreach(var mode in new[]{Difficulty.Normal,Difficulty.Easy})
        {
            var t=Town.NewJourney(9,mode);
            Check(t.TravelTime(-10,-8,-10,-9)>0 && t.TravelTime(-10,-8,-10,-9)<t.TravelTime(-11,-8,-11,-9),"trail saves time");
            Check(t.OnCliff(-8,-14) && t.TravelTime(-10,-10,-8,-14)<0,"impassable ledge");
            t.BakerDay=t.Day+1;
            Check(!SettlementCheckpoint.Accepts(t,false),"future batch");
            t.BakerDay=0;
            t.DiggingHill=true;
            Check(!SettlementCheckpoint.Accepts(t,false),"missing work");
            t.DiggingHill=false;
            Check(!t.TradeWithBaker(Good.Log) && !t.Excavate(),"no remote action");
            Walk(t,Town.HillX,Town.HillZ+1);
            Check(t.AtHill && !t.Excavate(),"insufficient logs");
            var runa=t.Workers[t.Player];
            Check(runa.Add(Good.Log,2) && t.Excavate(),"excavation "+t.HillIssue());
            t.Tick(8);
            Check(t.Rise(Town.HillX,Town.HillZ-2)==4,"actual bank cut");
            Check(t.DiggingHill && SettlementCheckpoint.Accepts(t,false),"in progress");
            t=BreadRouteChecks.Copy(t);
            t.CancelBuilding();
            Check(t.Rise(Town.HillX,Town.HillZ-2)==7,"restore the bank");
            Check(t.Timber==3 && !t.HasStop && t.Workers[t.Player].Count(Good.Stone)==0 && t.Excavate(),"full cancellation");
            t.Tick(32);
            runa=t.Workers[t.Player];
            Check(t.SoloCabin && t.Sites[0].Hillside && t.AtCabin(t.Sites[0]) && t.Timber==0 &&
                runa.Count(Good.Stone)==2 && !t.Excavate() && SettlementCheckpoint.Accepts(t,false),"one usable cabin");
            Walk(t,Town.BakerX,Town.BakerZ+1);
            Check(t.TradeWithBaker(Good.Stone) && runa.Count(Good.Stone)==1 && runa.Count(Good.Bread)==2,"oven stone trade");
            t=BreadRouteChecks.Copy(t);
            Check(!t.TradeWithBaker(Good.Stone) && SettlementCheckpoint.Accepts(t,false),"one batch per day");
            var tomorrow=BreadRouteChecks.Copy(t);
            tomorrow.Tick(Town.DaySeconds,busy:true);
            Check(tomorrow.Day==t.Day+1 && tomorrow.TradeWithBaker(Good.Stone) &&
                !tomorrow.TradeWithBaker(Good.Stone),"new batch after sunrise");
            Check(t.OrderVillage(-5,0,0),"found separately");
            t.Tick(6);
            Check(t.FoundedVillage && t.Sites[1].Hillside && SettlementCheckpoint.Accepts(t,false),"retain hill home");
            foreach(bool planner in new[]{true,false})
            {
                t=Town.InhabitedVillage(9,mode,planner);
                Check(t.TakeControl(t.Player) && t.Workers[t.Player].Add(Good.Log),"village to Runa");
                Walk(t,Town.BakerX,Town.BakerZ+1);
                t.Tick(12);
                Check(t.AtBaker && !t.HelpingVillage,"stay at the oven");
                var full=BreadRouteChecks.Copy(t);
                var pack=full.Workers[full.Player];
                Check(pack.Add(Good.Stone,pack.Room(Good.Stone)) && !full.TradeWithBaker(Good.Log) &&
                    pack.Count(Good.Log)==t.Workers[t.Player].Count(Good.Log) && full.BakerDay==0,"full pack retains offer");
                Check(t.TradeWithBaker(Good.Log) && t.Workers[t.Player].Count(Good.Bread)==1 && SettlementCheckpoint.Accepts(t,false),"firewood trade");
            }
        }
        Console.WriteLine("Passed hill cabin, routes, recovery and both bakery trades.");
    }
}
