using Hills;
using System;

static class RunaCareChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }

    static Town Restore(Town valley)
    {
        var t=BreadRouteChecks.Copy(valley);
        Check(t.ValidOpening() && t.ValidRunaCare(),"Restore Runa's needs and care");
        return t;
    }

    internal static void Run()
    {
        foreach(var mode in new[]{Difficulty.Easy,Difficulty.Normal})
        {
            var t=Town.NewJourney(9,mode);
            Check(t.Mode==mode && t.Timber==1 && t.Bridges.Count==0 && t.SeekingHome,"Keep the chosen difficulty");
            t.DayTick=Town.NightTick;
            for(int i=0;i<300;i++)
            {
                t.Tick(.25f,-1,0);
                t.Tick(.25f,1,0);
            }
            t=Restore(t);
            Check(t.Health==100 && !t.SlowWork && t.CareWarning=="" && t.Snacks==2,"A long run has no upkeep");
            Check(t.PitchCamp(0,0),"Build after a long run");
            t.Tick(6);
            Check(t.HasStop && t.Health==100,"No fatigue delay");
            Check(t.EatSnack() && t.Snacks==1,"Optional snack");
            t.GrilledFish=1;
            Check(t.EatFish() && !t.EatFish(),"One voluntary meal");
            Check(t.MoveTo(t.InnX,t.InnZ+1)=="","Reach the inn");
            for(int i=0;i<500 && t.HasTarget;i++) t.Tick(.05f);
            if(mode==Difficulty.Normal)
            {
                t.Health=60;
                Check(t.TreatRuna() && t.Health==85,"Treatment remains available");
            }
            Check(t.SleepAtInn() && t.Snacks==1,"Sleep without spending food");
            Check(t.StartKitchen(),"Start a shift");
            t.Tick(6);
            Check(t.Purse==3 && !t.StartKitchen(),"One wage per day");
        }
        var v=CommunityChecks.Arrived();
        Check(v.SettleHere(false) && v.MoveTo(-3,1)=="","Leave home");
        v.Tick(15);
        v.GrilledFish=1;
        int meals=v.MealsEaten, snacks=v.Snacks;
        v.Fish=v.Villagers+1;
        v.ReleaseControl();
        v.Tick(1);
        v=Restore(v);
        Check(v.GrilledFish==1 && v.Snacks==snacks && v.MealsEaten==meals &&
            v.Fish==v.Villagers+1 && v.TakeControl(v.Player),"No upkeep during delegation or reload");
        v.CareTicks=1;
        Check(!v.ValidOpening(),"Reject an autonomous action while under player control");
        Console.WriteLine("Passed travel without upkeep, meals, health, shifts and delegation.");
    }
}
