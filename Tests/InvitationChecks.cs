using System;
using Hills;

static class InvitationChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }

    public static void Run()
    {
        foreach(var mode in new[]{Difficulty.Normal,Difficulty.Easy})
        {
            var village=Town.NewVillage(9,mode);
            Check(village.ValidOpening() && RoomVisit.Valid(village.Sites[0]) && village.HallReady && village.Hour==9 && village.Controlled<0 &&
                !village.Planning && village.Steward==-1 && village.Workers[0].Name=="Marta" && village.Workers.Count==3 && village.Available(Good.Plank)==4 &&
                village.Available(Good.Grain)==5 && village.Place(Kind.Woodcutter,-5,0),"Build immediately");
        }
        for(int facing=0;facing<4;facing++)
        {
            var t=Town.RiverMeadow(9,Difficulty.Normal,false);
            Check(!t.OrderVillage(t.RiverX(0),0,0) && !t.OrderVillage(0,0,4) &&
                !t.HasStop && !t.InvitationSent,"Invalid ground or rotation");
            bool delegatePlanning=facing%2==1;
            Check(t.OrderVillage(-8,0,facing) && !t.OrderVillage(4,0,0) &&
                t.Workers.Count==1 && t.Available(Good.Plank)==0,"Confirm once without shelter");
            t.Tick(1);
            t=BreadRouteChecks.Copy(t);
            Check(t.ValidOpening() && t.InvitationSent && !t.PartyArrived && !t.PackCamp(),"Recover reserved site");
            t.Tick(1.5f);
            Check(t.RemainingApproach*t.ApproachCells>0 && Math.Abs(t.RemainingApproach)<Math.Abs(t.ApproachCells)/6f,
                "Cart eases through the last half second of its approach");
            t.Tick(.5f);
            Check(t.UnloadingCart && t.RemainingApproach==0 && t.CampGrain==3,"Unload before crediting supplies");
            t.Tick(1);
            Check(t.Hillside && t.Rise(-9,-14)>=11 && t.FoundedVillage && t.Workers.Count==3 && t.Available(Good.Grain)==5 &&
                t.GuidingHero && t.Steward==-1 && t.Sites[0].Facing==facing &&
                !t.OrderVillage(-5,0,0),"Automatic handoff");
            if(delegatePlanning) Check(t.Appoint(0) && t.GuidingHero,"Appoint after arrival");
            t.Tick(10);
            Check(t.Workers.Exists(w=>w.BuildTicks==360) && !t.HallReady && t.Sites[0].Progress>0 && t.Sites[0].Progress<1,"Raise the hall over time");
            t=BreadRouteChecks.Copy(t);
            t.Tick(10);
            Check(t.HallReady && t.ValidOpening() && t.Available(Good.Plank)==4,"Build at rotated gate "+facing);
        }
        var shelter=CommunityChecks.Arrived();
        Check(shelter.Timber==0 && shelter.OrderVillage(-8,0,1) &&
            shelter.Timber==1 && shelter.StopX==-8 && shelter.ValidOpening(),
            "Relocating the hall returns the shelter log exactly once");
        var camp=Town.NewJourney();
        Check(camp.MoveTo(-9,1)=="","Walk to the clearing");
        camp.Tick(12);
        Check(camp.LightFire(-9,0),"Optional fire");
        camp.Tick(6);
        foreach(var stop in new[]{camp,CommunityChecks.Arrived(-9,0)})
        {
            Check(stop.MoveTo(-9,6)=="","Step clear of the future walls");
            stop.Tick(8);
            for(int facing=0;facing<4;facing++)
                Check(stop.HallIssue(-9,0,facing)=="" && stop.HasStop,
                    $"Replace stop at facing {facing}: {stop.HallIssue(-9,0,facing)}");
        }
        Check(camp.Timber==0 && camp.OrderVillage(-5,0,0) && !camp.TemporaryFire && camp.Timber==0,
            "No replacement log needed, no refund for burnt fuel");
        Console.WriteLine("Passed immediate Village, direct hall orders, rotation, cart recovery and automatic handoff.");
    }
}
