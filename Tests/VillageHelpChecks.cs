using System;
using Hills;

static class VillageHelpChecks
{
    static void Check(bool ok,string detail)
    {
        if(!ok) throw new Exception("Village help: "+detail);
    }

    public static void Run()
    {
        Timber();
        var solo=Town.NewJourney(9);
        solo.Tick(30);
        Check(!solo.HelpingVillage && solo.IdleTicks==0 && !solo.Planning,"leave the journey alone");
        Check(solo.OrderVillage(-5,0,0,false),"found personally");
        solo.Tick(90);
        Check(!solo.Planning && solo.Sites.Count==1 && solo.SetPlanning(true),"delegate later");
        solo.Tick(240*5);
        Check(solo.SquareOpen && solo.BedGoal==32,"later mayor grows the same village");
        var t=Town.NewVillage(9,Difficulty.Normal);
        t.Tick(7);
        Check(!t.HelpingVillage && t.IdleTicks==140,"grace period");
        t=BreadRouteChecks.Copy(t);
        t.Tick(1);
        Check(t.HelpingVillage && t.ValidHelp() && !t.GuidingHero,"help from overview");
        var resumed=BreadRouteChecks.Copy(t);
        resumed.Tick(22);
        Check(resumed.Fish==1 && resumed.PersonalFish==0,"deliver once after restore");
        Check(t.TakeControl(t.Player) && !t.HelpingVillage && t.Fish==0,"take over");
        t.Tick(10,busy:true);
        Check(!t.HelpingVillage && t.IdleTicks==0,"respect open actions");
        t.Tick(9);
        Check(t.HelpingVillage && t.GuidingHero && !t.PersonalCast,"help in person");
        t.Tick(.1f,1,0);
        Check(!t.HelpingVillage && t.Fish==0 && t.GuidingHero,"steer without reward");
        t.ReleaseControl();
        t.SetPlanning(false);
        t.Tick(90);
        Check(t.Sites.Count==1 && !t.SquareOpen && t.Fish>0,"pause orders independently of fishing");
        t=Town.NewVillage(9,Difficulty.Normal);
        for(int i=0;i<2400 && !t.Sites.Exists(s=>s.Kind==Kind.Farm);i++) t.Tick(1);
        var planned=t.Sites.Find(s=>s.Kind==Kind.Farm);
        Check(planned!=null && !planned.Complete && planned.Field.Length>=6 && t.ValidFields(),"order farmland with a barn");
        var first=planned.Field[0];
        Check(!t.CanRoad(first.X,first.Z) && !t.CanPlace(Kind.Cottage,first.X,first.Z),"reserve the field immediately");
        t=BreadRouteChecks.Copy(t);
        Check(t.ValidFields(),"recover a field before its barn opens");
        t.Tick(240*14);
        Check(t.Sites.Exists(s=>s.Kind==Kind.Farm && s.Complete && Array.Exists(s.Field,p=>p.Tilled)) &&
            t.Sites.Exists(s=>s.Kind==Kind.Forager && s.Patches.Count>=6) && t.Berries>0,"mayor provides worked fields and fruit");
        Check(t.BedGoal==32 && t.Villagers>12 && t.Beds>=t.Villagers && t.SquareOpen &&
            t.Learned(Study.Practice) && t.Sites.Exists(s=>s.Kind==Kind.Fishery && s.Complete) &&
            t.Sites.Exists(s=>s.Kind==Kind.Longhouse && s.Complete),"sustain a growing settlement");
        int count=t.Villagers, beds=t.Beds;
        Check(t.SetBedGoal(0),"stop welcoming");
        t.Tick(480);
        Check(t.Villagers==count && t.Beds==beds && t.BedGoal==0,"honour manual goal");
        Console.WriteLine("Village help and delegated growth passed");
    }

    static void Timber()
    {
        var t=Town.NewVillage(9,Difficulty.Normal);
        t.Tick(52);
        var w=t.Workers[t.Player];
        Check(w.Task==Work.Chop && t.HelpingVillage && t.ValidHelp(),"low logs before extra fish");
        int shed=w.SiteIndex, trees=t.Trees.Count;
        var ordered=Town.NewVillage(9,Difficulty.Normal);
        ordered.TakeControl(ordered.Player);
        ordered.Tick(51);
        int standing=ordered.Trees.Count;
        Check(ordered.HelpingVillage && ordered.Workers[ordered.Player].Task==Work.Chop &&
            ordered.MoveTo(ordered.HomeX,ordered.HomeZ)=="" && ordered.HasTarget &&
            !ordered.HelpingVillage && ordered.ValidHelp(),"hall shortcut interrupts automatic timber");
        ordered=BreadRouteChecks.Copy(ordered);
        ordered.Tick(5);
        Check(ordered.AtHall && ordered.Trees.Count==standing,"resume walking without cutting");
        var stopped=BreadRouteChecks.Copy(t);
        stopped.Suspend(shed);
        Check(!stopped.HelpingVillage && stopped.ValidHelp() && stopped.Trees.Count==trees,"suspend before cutting");
        var interrupted=BreadRouteChecks.Copy(t);
        Check(interrupted.TakeControl(interrupted.Player) && interrupted.Trees.Count==trees &&
            !interrupted.HelpingVillage && interrupted.Workers[interrupted.Player].Task==Work.Manual,"keep uncut tree");
        t=BreadRouteChecks.Copy(t);
        t.Tick(3);
        Check(t.Workers[t.Player].Cargo==Good.Log && t.Trees.Count==trees-1,"earn one log");
        t=BreadRouteChecks.Copy(t);
        int logs=t.Sites[shed].Logs;
        Check(t.TakeControl(t.Player) && t.Workers[t.Player].Task==Work.Out,"finish delivery first");
        t.Tick(3);
        Check(t.Sites[shed].Logs==logs+1 && t.Workers[t.Player].Cargo==Good.None,"rack receives one log");
    }
}
