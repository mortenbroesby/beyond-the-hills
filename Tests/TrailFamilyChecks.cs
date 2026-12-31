using System;
using System.Linq;
using Hills;

static class TrailFamilyChecks
{
    static void Check(bool ok,string detail)
    {
        if(!ok) throw new Exception("Orchard road: "+detail);
    }

    static void Walk(Town t,int x,int z)
    {
        Check(t.MoveTo(x,z)=="","start walk");
        for(int i=0;i<2400 && t.HasTarget;i++) t.Tick(.05f);
        Check(!t.HasTarget,"finish walk");
    }

    static void Help(Town t)
    {
        var orchard=t.SecretAt(Secret.Orchard);
        var runa=t.Workers[t.Player];
        Check(!t.RepairCart() && runa.Count(Good.Log)==1,"no remote help");
        Walk(t,orchard.X,orchard.Z+1);
        Check(!t.RepairCart() && t.Discover(Secret.Orchard) && t.Cousins==CartVisit.Unmet,"seedling alone");
        var remote=BreadRouteChecks.Copy(t);
        Walk(remote,0,1);
        Check(!remote.RepairCart() && remote.Workers[remote.Player].Count(Good.Log)==1,"leave the orchard");
        var poor=BreadRouteChecks.Copy(t);
        poor.Workers[poor.Player].Spend(Good.Log,1);
        if(poor.HallReady) poor.SetStock(Good.Log,2);
        Check(!poor.RepairCart() && poor.Cousins==CartVisit.Unmet && (!poor.HallReady || poor.Available(Good.Log)==2),
            "no borrowing from the hall");
        int logs=t.Available(Good.Log);
        Check(t.RepairCart() && !t.RepairCart() && t.Cousins==CartVisit.OnRoad && runa.Count(Good.Log)==0 &&
            t.Available(Good.Log)==logs && t.TrailLead!=t.TrailJunior && t.ValidSquare(),"one repair");
        var bad=BreadRouteChecks.Copy(t);
        bad.TrailLead=bad.TrailJunior;
        Check(!bad.ValidSquare(),"duplicate reservations");
        bad=BreadRouteChecks.Copy(t);
        bad.AppleSeedling=false;
        Check(!bad.ValidSquare(),"no orchard visit");
    }

    public static void Run()
    {
        for(int seed=0;seed<12;seed++)
        {
            var pair=Town.NewJourney(seed).OrchardPair;
            Check(Town.Appearance(pair.carpenter).template is not (3 or 4) &&
                Town.Appearance(pair.apprentice).template is not (3 or 4),"keep Signe and Nils distinct");
        }
        var solo=Town.NewJourney(9);
        Help(solo);
        var names=solo.OrchardPair;
        Walk(solo,0,1);
        Check(solo.OrderVillage(-5,0,0),"found after repair");
        solo.Tick(5);
        solo=BreadRouteChecks.Copy(solo);
        Check(solo.FoundedVillage && solo.ValidSquare() && solo.OrchardPair==names,"stable through founding");

        var t=Town.InhabitedVillage(9,Difficulty.Normal);
        for(int day=1;day<=8;day++)
        {
            t.Day=day;
            int wait=t.DaysToFamilyVisit;
            Check(wait>=1 && wait<=4 && (day+wait)%4==2,"next visit date");
        }
        t.Day=1;
        Check(t.TakeControl(t.Player),"guide Runa");
        Help(t);
        t.ReleaseControl();
        t=BreadRouteChecks.Copy(t);
        int lead=t.TrailLead,junior=t.TrailJunior;
        Check(t.Villagers==6 && !t.VisitorWaiting && SettlementCheckpoint.Accepts(t,true),"no early arrivals");
        var occupied=BreadRouteChecks.Copy(t);
        occupied.WaitingFace=lead;
        Check(!occupied.ValidSquare(),"reserved visitor");
        occupied.WaitingFace=15;
        Check(occupied.ValidSquare(),"ordinary visitor");
        occupied.Tick(Town.DaySeconds-occupied.DayTick/20+5);
        Check(occupied.WaitingFace==15 && !occupied.VisitingPair && occupied.Cousins==CartVisit.OnRoad,"do not displace a visitor");
        t.Tick(Town.DaySeconds-t.DayTick/20+5);
        Check(t.Cousins==CartVisit.AtSquare && t.WaitingFace==lead && t.ApprenticeFace==junior &&
            t.ValidSquare() && !t.SettlePair(true),"same cousins, no remote personal welcome");
        var gone=BreadRouteChecks.Copy(t);
        Check(gone.Farewell(false) && gone.Cousins==CartVisit.Gone && gone.ValidSquare(),"farewell");
        gone=BreadRouteChecks.Copy(t);
        gone.Tick(Town.DaySeconds);
        Check(gone.Cousins==CartVisit.Gone && gone.Villagers==6 && gone.ValidSquare(),"timeout");
        var scarce=BreadRouteChecks.Copy(t);
        scarce.SetStock(Good.Bread,0);
        scarce.Roots=scarce.Fish=scarce.Berries=scarce.SmokedFish=0;
        Check(!scarce.SettlePair(false),"food still required");
        var full=BreadRouteChecks.Copy(t);
        full.SharedHome.Suspended=true;
        Check(!full.SettlePair(false),"shared beds still required");
        Check(t.OfferLodging(false) && !t.OfferLodging(false) && !t.Workers.Any(w=>w.Carpenter),"shelter once");
        t=BreadRouteChecks.Copy(t);
        Check(t.SettlePair(false) && !t.SettlePair(false),"explicit admission");
        t=BreadRouteChecks.Copy(t);
        var a=t.Workers.Single(w=>w.Face==lead);
        var b=t.Workers.Single(w=>w.Face==junior);
        Check(t.Cousins==CartVisit.Settled && t.HomeOf(a)!=null && t.HomeOf(a)==t.HomeOf(b) && a.Carpenter &&
            b.Practice[(int)Gear.Hammer]==1 && SettlementCheckpoint.Accepts(t,true),"same trained pair at home");
        RoofChecks.Run(t);
        Console.WriteLine($"Passed orchard help, {t.OrchardPair.carpenter} and {t.OrchardPair.apprentice} at home, shelter and farewell.");
    }
}
