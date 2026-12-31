using System;
using Hills;

static class NetterChecks
{
    static void Check(bool ok,string detail)
    {
        if(!ok) throw new Exception("Reedbank: "+detail);
    }

    static void Arrive(Town t,int x,int z)
    {
        Check(t.MoveTo(x,z)=="","route");
        for(int i=0;i<2400 && t.HasTarget;i++) t.Tick(.05f);
        Check(!t.HasTarget,"arrival");
    }

    static void Clearance(Town t,Clue hut)
    {
        Array.Fill(t.Discovered,-1);
        for(int dz=-4;dz<=4;dz++)
        {
            int row=hut.Z+dz;
            bool clear=Math.Abs(dz)==4;
            Check(t.BridgeChannel(row),"straight bank");
            Check((clear ? null : "Leave 2 tiles beside buildings")==t.BridgeSiteIssue(row),"placement "+row);
            t.Bridges.Add(row);
            Check(t.ValidBridges()==clear,"restore "+row);
            t.Bridges.Remove(row);
        }
        // Keep only the hut hidden.
        int cell=hut.X+Town.Width/2+(hut.Z+Town.Width/2)*Town.Width;
        t.Discovered[cell>>5]&=~(1<<(cell&31));
        Check(!t.Known(hut.X,hut.Z) && t.BridgeSiteIssue(hut.Z)=="Leave 2 tiles beside buildings","fog");
    }

    static void Finish(Town t,int stock)
    {
        var w=t.Workers[t.Player];
        // A neighbour can already be fishing while Runa is away. Count each handoff.
        var returning=new bool[t.Workers.Count];
        bool carried=false;
        for(int i=0;i<2400;i++)
        {
            if(w.Catch)
            {
                carried=true;
                Check(t.Loads().Fish>=1,"physical catch");
            }
            if(!w.Catch && w.Task!=Work.Fishing) break;
            for(int j=0;j<returning.Length;j++) returning[j]=t.Workers[j].Catch;
            t.Tick(.05f);
            for(int j=0;j<returning.Length;j++)
                if(returning[j] && !t.Workers[j].Catch) stock++;
            if(!t.SoloJourney) Check(t.Fish==stock,"one fish per handoff");
        }
        Check(t.SoloJourney ? t.PersonalFish==stock+1 : carried && !w.Catch,"delivered");
    }

    public static void Run()
    {
        foreach(bool village in new[]{false,true})
        {
            var t=Town.RiverMeadow(9,Difficulty.Normal,village);
            if(village) Check(t.TakeControl(t.Player),"guide");
            var hut=t.SecretAt(Secret.Netters);
            if(village) Clearance(BreadRouteChecks.Copy(t),hut);
            Check(!t.VisitNetters(NetOffer.Fish),"remote");
            var hidden=BreadRouteChecks.Copy(t);
            Check(!hidden.Known(hut.X,hut.Z) && SettlementCheckpoint.Accepts(hidden,false),"undiscovered");
            hidden.NetGift=NetOffer.Knot;
            hidden.NetDay=hidden.Day;
            Check(!SettlementCheckpoint.Accepts(hidden,false),"unseen claim");
            Arrive(t,hut.X,hut.Z+1);
            Check(t.AtSecret(hut.Kind) && !t.Discover(hut.Kind) && !t.VisitNetters((NetOffer)99),"inspect");
            foreach(var offer in new[]{NetOffer.Fish,NetOffer.Knot})
            {
                var branch=BreadRouteChecks.Copy(t);
                int stock=village ? t.Fish : t.PersonalFish;
                Check(branch.VisitNetters(offer) && branch.NetDay==t.Day,"accept");
                branch=BreadRouteChecks.Copy(branch);
                Check(SettlementCheckpoint.Accepts(branch,false),"save choice");
                if(offer==NetOffer.Fish)
                {
                    Finish(branch,stock);
                    Arrive(branch,hut.X,hut.Z+1);
                }
                else Check(branch.Fish==t.Fish && branch.PersonalFish==t.PersonalFish,"lesson only");
                Check(branch.AtSecret(hut.Kind) && !branch.VisitNetters(NetOffer.Fish) && !branch.VisitNetters(NetOffer.Knot),"once");
                for(int skill=0;skill<=Worker.Trained;skill++)
                {
                    var cast=BreadRouteChecks.Copy(branch);
                    var w=cast.Workers[cast.Player];
                    w.FishingSkill=skill;
                    Check(cast.FishFromShore(cast.LandingX(hut.Z),hut.Z),"fish beside hut");
                    Check(w.Timer==160-20*skill-(offer==NetOffer.Knot ? 20 : 0),"duration");
                    Check(SettlementCheckpoint.Accepts(cast,false),"casting save");
                    Finish(cast,village ? cast.Fish : cast.PersonalFish);
                    Check(w.FishingSkill==Math.Min(skill+1,Worker.Trained),"practice");
                }
                if(!village)
                {
                    Arrive(branch,0,1);
                    Check(branch.OrderVillage(-5,0,0),"found");
                    branch.Tick(5);
                    for(int i=0;i<2400 && !branch.HallReady;i++) branch.Tick(.05f);
                    Check(branch.FoundedVillage && branch.HallReady,"finish hall");
                }
                branch.Day+=branch.DaysToChange;
                Check(branch.NetSeason==Season.Spring && branch.CurrentSeason==Season.Summer && branch.NetGift==offer,"remember");
                branch.NetDay=0;
                Check(!SettlementCheckpoint.Accepts(branch,false),"missing day");
                branch.NetDay=branch.Day+1;
                Check(!SettlementCheckpoint.Accepts(branch,false),"future day");
            }
            t.NetDay=t.Day;
            t.NetGift=(NetOffer)88;
            Check(!SettlementCheckpoint.Accepts(t,false),"invalid offer");
        }
        Console.WriteLine("Passed Reedbank fishing, two openings, delivery and bridge clearance.");
    }
}
