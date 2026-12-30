using System;
using Hills;

static class MeadowEconomyChecks
{
    static void Check(bool ok,string issue)
    {
        if(!ok) throw new Exception(issue);
    }

    // Both coordinates differ from the old gate. The hall is beyond the planner's
    // old 33-cell search radius, but there is room on all sides in the pasture.
    static void FirstPlank(bool delegated)
    {
        var t=CommunityChecks.Arrived(-35,2);
        Check(t.SettleHere(delegated) && t.HallX==-35 && t.HallZ==2 &&
            t.HomeX==-35 && t.HomeZ==3 && t.AtHall,"Start at the chosen gate");
        if(delegated)
        {
            var hall=t.NextOrder();
            Check(hall.Site==0 && hall.X==-35 && hall.Z==2 && t.MoveTo(-20,3)=="",
                "Show the actual hall order and leave Marta in charge");
        }
        t.Tick(15);
        Check(t.HallReady && t.Available(Good.Plank)==4,"Keep the four timber planks");
        Check(t.TooCloseToHall(-29,-4,0) && !t.TooCloseToHall(-28,-4,0) &&
            !t.TooCloseToHall(-29,-5,0),"Three-tile clearance follows the chosen hall at the corners");
        if(delegated)
        {
            var next=t.NextOrder();
            Check(!t.AtHall && next.Ready && next.Project==Kind.Woodcutter &&
                Math.Max(Math.Abs(next.X-t.HallX),Math.Abs(next.Z-t.HallZ))==t.Definition.Spacing+1,
                "Plan the first yard around the new hall while Runa is away");
        }
        else
        {
            Check(t.Place(Kind.Woodcutter,-35,-2) && t.Place(Kind.Sawmill,-28,2),"Place the timber chain");
            var road=t.PlanRoad(t.HomeX,t.HomeZ,-28,3);
            Check(road.Issue==null && road.Cells[0]==(-35,3) && t.BuildRoad(-35,3,-28,3),
                "Connect the actual gate to the sawmill");
        }

        // Watch a newly sawn plank reach the gate. Starting plank deliveries to
        // the two construction sites must not satisfy this assertion.
        for(int tick=0;tick<4*Town.DaySeconds*20;tick++)
        {
            var porter=t.Workers.Find(w=>w.Task==Work.Back && w.Cargo==Good.Plank);
            t.Tick(.05f);
            if(porter==null || porter.Cargo==Good.Plank) continue;
            Check(porter.X==-35 && porter.Z==3 && t.Available(Good.Plank)>0 &&
                t.Sites.Exists(s=>s.Kind==Kind.Woodcutter && s.Complete) &&
                t.Sites.Exists(s=>s.Kind==Kind.Sawmill && s.Complete && !t.TooCloseToHall(s.X,s.Z,s.Facing)),
                "Both personal and delegated plans deliver planks from outside the hall buffer");
            if(delegated) Check(t.SetPlanning(false) && !t.Planning,"Reclaim a working village");
            t=BreadRouteChecks.Copy(t);
            Check(t.ValidOpening() && t.HomeX==-35 && t.HomeZ==3 && !t.Road(0,1) &&
                (delegated || t.Road(-35,3)) && t.Available(Good.Plank)>0,"Restore the working gate");
            return;
        }
        throw new Exception($"No delivery at the meadow hall (delegated={delegated})");
    }

    internal static void Run()
    {
        var unclaimed=Town.NewJourney();
        Check(unclaimed.QuarryWalk(-5,0,0)<0 && unclaimed.FishingTrip(3,0,0).WalkTicks<0,
            "No phantom supply route while travelling");
        var survey=Town.NewValley(17,Valley.Meadow);
        int cabin=survey.SecretAt(Secret.Cabin).X;
        survey.Sites[0].X=cabin-5;
        Check(survey.CabinFromHall=="east of the hall" && survey.SurveyChartOffset==-18,
            "Walk east to the cabin for a chart of land to its west");
        survey.Sites[0].X=cabin;
        Check(survey.CabinFromHall=="in line with the hall","No false east or west bearing");
        survey.Sites[0].X=cabin+5;
        Check(survey.CabinFromHall=="west of the hall" && survey.SurveyChartOffset==-18,
            "A different hall site keeps the same reward");
        FirstPlank(false);
        FirstPlank(true);
        foreach(var map in Enum.GetValues<Valley>())
        {
            var t=Town.NewValley(17,map);
            Check(t.HallX==0 && t.HallZ==0 && t.HomeX==0 && t.HomeZ==1 && t.AtHall &&
                t.Villagers==8 && t.Available(Good.Plank)==5,"Preserve the ordinary opening on "+map);
        }
        Console.WriteLine("Passed distant gate, manual and delegated plank deliveries and ordinary starts.");
    }
}
