using System;
using Hills;

static class SmithLessonChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }

    static int Fire(Town t,bool trained)
    {
        t.ReleaseControl();
        t.SetHaulers(0);
        t.Ore=2;
        t.Charcoal=1;
        Check(!t.OrderBatch(1),"Teach without unlocking metalworking");
        t.Knowledge[(int)Study.Metalworking]=true;
        Check(t.OrderBatch(1),"Order a real charge");
        for(int i=0;i<500 && !t.Workers.Exists(w=>w.Task==Work.Fire);i++) t.Tick(.05f);
        int start=t.Workers.Find(w=>w.Task==Work.Fire).Timer;
        for(int i=0;i<500 && !t.Firing(t.Sites[1]);i++) t.Tick(.05f);
        var smith=t.FurnaceOperator(t.Sites[1]);
        Check(smith!=null && smith.ForgeLesson==trained && t.Ore==0 && t.Charcoal==0,"Dispatch and inputs");
        int total=smith.Timer;
        t=BreadRouteChecks.Copy(t);
        Check(t.ValidSmith() && t.ValidIndustry() && t.FurnaceOperator(t.Sites[1]).Timer==total,"Restore charge");
        int ticks=0;
        while(ticks<200 && !t.Sites[1].ForgeOutput) { t.Tick(.05f); ticks++; }
        Check(ticks==total && ticks+1==start && t.Sites[1].Shift.Made==1 && t.Iron==0,"Time the unpowered smelt");
        t.Tick(12);
        Check(t.Iron==1 && t.Ore==0 && t.Charcoal==0,"One output only");
        return start;
    }

    public static void Run()
    {
        var t=Town.NewJourney(9);
        Check(!t.TalkToSmith() && t.PitchCamp(0,0),"No meeting from the trail");
        t.Tick(6);
        var w=t.Workers[t.Player];
        Check(w.Add(Good.Log) && w.Add(Good.Stone) && t.Commission(Kit.Axe) &&
            t.SmithMet==0 && t.TalkToSmith() && !t.TalkToSmith() && !t.SmithFriend,"One conversation per day");
        t=BreadRouteChecks.Copy(t);
        Check(t.ValidSmith() && t.SleepByFire() && t.TalkToSmith() && t.SmithFriend &&
            !t.TalkToSmith() && t.CollectKit() && !t.CollectKit() && t.Workers[t.Player].IronTool,
            "The smith remembers, gear remains independent");
        Check(!t.TeachForge(w) && t.ForgePupil==null,"No apprentice before founding");

        t=Town.NewVillage(9,Difficulty.Normal);
        t.SetHaulers(0);
        t.Day=2;
        t.SmithMet=1;
        Check(t.TakeControl(t.Player),"Return to the hall");
        w=t.Workers[t.Player];
        w.X=t.HomeX; w.Z=t.HomeZ;
        Check(t.ForgePupil==null && t.TalkToSmith(),"Return before teaching");
        t.RegisterSite(new Site { Kind=Kind.Blacksmith,X=-5,Z=0,Complete=true,Progress=1 });
        var pupil=t.ForgePupil;
        Check(pupil!=null && !t.TeachForge(w),"Select a local");
        pupil.Task=Work.Back;
        Check(!t.TeachForge(pupil),"Reject a stale offer");
        pupil.Task=Work.Idle;
        var before=BreadRouteChecks.Copy(t);
        Check(t.TeachForge(pupil) && !t.TeachForge(pupil) && t.SmithApprentice==pupil && t.ValidSmith(),
            "One lesson");
        var bad=BreadRouteChecks.Copy(t);
        bad.SmithMet=0;
        Check(!bad.ValidSmith(),"No unearned lesson");
        bad=BreadRouteChecks.Copy(t);
        bad.SmithMet=t.Day;
        Check(!bad.ValidSmith(),"No same-day friendship");
        bad=BreadRouteChecks.Copy(t);
        bad.Workers[bad.Player].ForgeLesson=true;
        Check(!bad.ValidSmith(),"No hero as apprentice");
        bad=BreadRouteChecks.Copy(t);
        bad.Workers.Find(a=>!a.Adventurer && !a.ForgeLesson).ForgeLesson=true;
        Check(!bad.ValidSmith(),"No duplicate apprentices");
        var kiln=BreadRouteChecks.Copy(t);
        kiln.Sites[1].Kind=Kind.Kiln;
        kiln.Knowledge[(int)Study.Metalworking]=true;
        kiln.SetStock(Good.Log,1);
        kiln.Workers.Reverse(0,kiln.Adults);
        kiln.ReleaseControl();
        Check(kiln.OrderBatch(1),"Order a kiln firing");
        kiln.Tick(.05f);
        Check(kiln.SmithApprentice.Task==Work.Fire && kiln.SmithApprentice.Timer==120,"No shorter kiln burn");
        int solo=Fire(before,false),lesson=Fire(BreadRouteChecks.Copy(t),true);
        Check(solo==120 && lesson==108,$"Firing ticks {solo} and {lesson}");
        Console.WriteLine($"Passed Sindre and {pupil.Name}, {solo} to {lesson} forge ticks.");
    }
}
