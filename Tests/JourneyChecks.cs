using System;
using Hills;

static class JourneyChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }

    static Town Restore(Town valley)
    {
        var t=BreadRouteChecks.Copy(valley);
        Check(t.ValidOpening() && t.ValidSiteNumbers() && t.ValidEconomy() && t.ValidHauling() &&
            t.ValidHomes() && t.ValidSquare() && t.ValidGardenWork() && t.ValidJourney(),"Restore the solo opening");
        return t;
    }

    internal static void Run()
    {
        var t=Town.NewJourney(13);
        Check(t.SeekingHome && t.Hour==9 && t.Map==Valley.Meadow && t.Mode==Difficulty.Normal &&
            t.Workers.Count==1 && t.GuidingHero && t.Villagers==0 && t.Sites.Count==0 && !t.AtHall &&
            !t.HallReady && !t.FoundHall() && !t.SetPlanning(true),"An unclaimed meadow with Runa alone");
        t.Tick(Town.DaySeconds*3);
        Check(t.Day==4 && t.LastDiners==0 && !t.Planning && t.Sites.Count==0,"Waiting never starts a village");
        t=Restore(t);
        Check(t.CampIssue(0,0)=="" && !t.PitchCamp(0,1) && !t.PitchCamp(t.RiverX(0),0) &&
            !t.PitchCamp(-100,0) && !t.PitchCamp(int.MaxValue,0) && t.SeekingHome,"Preview, obstruction and reach");
        Check(t.MoveTo(-4,1)=="" && !t.PitchCamp(0,0),"Walking cannot settle");
        t=Restore(t);
        t.Tick(8);
        Check(t.SeekingHome && t.CampIssue(-4,0)=="","Reach another clearing");
        var obstacle=new Plot {Kind=PlotKind.Stone,GX=Town.Fine(-4),GZ=Town.Fine(0)};
        t.Plots.Add(obstacle);
        Check(!t.PitchCamp(-4,0) && t.Sites.Count==0,"Revalidate a preview before confirming");
        t.Plots.Remove(obstacle);
        Check(t.PitchCamp(-4,0) && t.AtHall && !t.PitchCamp(-4,0) && !t.FoundHall(),"Pitch once at the chosen site");
        t=Restore(t);
        Check(t.MoveTo(0,1)=="","Leave camp");
        t.Tick(Town.DaySeconds);
        Check(t.Sites.Count==1 && t.Sites[0].X==-4 && !t.AtHall && !t.PackCamp() && !t.HallReady &&
            !t.NextOrder().Ready,"Home stays put without activating the old gate or hall");
        Check(t.MoveTo(-4,1)=="","Return to camp");
        t.Tick(8);
        Check(t.PackCamp() && !t.PackCamp() && t.SeekingHome && !t.AtHall,"Pack in person");
        t=Restore(t);
        Check(t.PitchCamp(-3,0) && t.ValidOpening() && t.Sites.Count==1,"Choose a new home");
        t=Restore(t);
        t.Sites[0].Suspended=false;
        Check(!t.ValidOpening(),"Reject an active hall order in a solo checkpoint");
        var ordinary=Town.NewValley();
        Check(ordinary.ValidOpening() && !ordinary.PitchCamp(1,0) && !ordinary.PackCamp(),"Ordinary opening");
        ordinary.Sites.Clear();
        Check(!ordinary.ValidOpening(),"An ordinary village still requires a hall site");
        Console.WriteLine("Passed solo travel, placement, relocation and recovery");
    }
}
