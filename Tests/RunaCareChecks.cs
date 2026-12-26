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
            t.Tick(15);
            Check(t.MoonUp && !t.RunaSheltered && !t.OutdoorDanger && t.CareWarning=="" &&
                t.Health==100 && t.RiskTicks==0,"Staying awake outdoors is safe");
            t.Energy=2;
            t.Tick(11);
            Check(!t.OutdoorDanger && t.Health==100,"Low energy is safe at night");
            t.Energy=0;
            t.Tick(0);
            Check(t.OutdoorDanger==(mode==Difficulty.Normal) && t.Health==100 && t.CareWarning!="","Warn before harm");
            Check(t.CareWarning.Contains("Health at risk")==t.OutdoorDanger,"Explain exhaustion risk");
            t.Tick(5);
            Check(t.Health==100,"Allow time to respond");
            t=Restore(t);
            t.Tick(5);
            Check(t.Health==(mode==Difficulty.Normal ? 98 : 100),"Ten seconds at zero energy");
            if(mode==Difficulty.Easy)
            {
                Check(t.Health==100 && t.SlowWork && t.PitchCamp(0,0),"Easy permits tired work");
                t.Tick(5);
                Check(!t.HasStop && t.BuildingStop,"Exhaustion slows work");
                t.Tick(6);
                Check(t.HasStop && t.Health==100,"Easy never injures Runa");
                continue;
            }
            Check(t.Health<100 && !t.CanExert && !t.PitchCamp(0,0) && t.ChopNearestFir()!="",
                "Normal limits strenuous work");
            t.Snacks=0;
            t.Workers[t.Player].Spend(Good.Log,1);
            Check(t.RestRuna() && t.CanExert && t.MoveTo(t.InnX,t.InnZ+1)=="","Recover without money or fuel");
            t.Tick(16);
            int before=t.Health;
            Check(!t.OutdoorDanger && t.RunaSheltered && t.TreatRuna() && t.Health>before && t.Purse==0,"Free treatment at the inn");
            Check(t.SleepAtInn() && t.Energy==100 && t.Snacks==0,"Sleep restores energy without creating food");
        }
        var a=Town.NewJourney();
        foreach(var (points,label) in new[]{(0,"Low"),(34,"Low"),(35,"Medium"),(69,"Medium"),(70,"High"),(100,"High")})
        {
            a.Energy=points;
            Check(a.EnergyLevel==label,"Energy level "+points);
        }
        a.Energy=50;
        Check(a.EatSnack() && a.Snacks==1 && a.Energy==70,"Snack effect");
        a.GrilledFish=1;
        Check(a.EatFish() && a.Energy==100 && !a.EatFish(),"A hot meal restores more");
        var b=Town.NewJourney();
        Check(a.LightFire(0,0) && b.MoveTo(-7,1)=="","Compare building with walking");
        a.Energy=100;
        a.Tick(2);
        b.Tick(2);
        Check(a.Energy<b.Energy && b.Energy<100,"Work costs more than walking");
        b.Energy=101;
        Check(!b.ValidOpening(),"Reject invalid needs");

        var v=CommunityChecks.Arrived();
        Check(v.FoundVillage(false) && v.MoveTo(-3,1)=="","Leave home");
        v.Tick(15);
        v.Energy=10;
        v.GrilledFish=1;
        int meals=v.MealsEaten;
        v.ReleaseControl();
        v.Tick(.05f);
        v=Restore(v);
        Check(v.GrilledFish==0 && v.Energy==50 && v.MealsEaten==meals+1 && v.CareNotice!="","Eat once in village view");
        v.Tick(0);
        Check(v.CareTicks==40 && v.TakeControl(v.Player) && v.MealsEaten==meals+1,"Return mid-meal");
        v.Energy=10;
        v.Snacks=0;
        v.ReleaseControl();
        v.Tick(1);
        v=Restore(v);
        var runa=v.Workers[v.Player];
        float x=runa.X;
        Check(x<-3 && x>v.HomeX && v.TakeControl(v.Player) && runa.X==x,"Reclaim control while seeking shelter");
        int stock=v.Available(Good.Bread), coins=v.Coins;
        v.ReleaseControl();
        v.Tick(12);
        Check(v.RunaSheltered && v.Energy>=35 && v.CareNotice!="" &&
            v.Available(Good.Bread)==stock && v.Coins==coins && v.Purse==0,"No spending, no village food and no teleporting");
        Check(runa.Steps==0 && v.TakeControl(v.Player) && v.CanArrangePack,"Finish the current stride before resting");
        v.CareTicks=1;
        Check(!v.ValidOpening(),"Reject an autonomous action while under player control");
        v.CareTicks=0;
        v.ReleaseControl();
        v.Energy=5;
        v.Fish=v.Villagers+1;
        Check(!v.ToggleFishShare(),"Only Runa can set sharing");
        v.Tick(1);
        Check(v.Fish==v.Villagers+1 && v.TakeControl(v.Player) && v.ToggleFishShare(),"Private by default");
        v.Energy=5;
        v.ReleaseControl();
        v=Restore(v);
        int used=v.Today.Fresh.Used;
        v.Tick(9);
        Check(v.Fish==v.Villagers && v.Today.Fresh.Used==used+1 && v.Energy>=35,"One surplus fish at the hall");
        v.Energy=5;
        v.Tick(3);
        Check(v.Fish==v.Villagers && v.TakeControl(v.Player) && v.ToggleFishShare(),"Protect residents’ supper");
        v.Energy=5;
        v.Fish++;
        v.ReleaseControl();
        v.Tick(4);
        Check(v.Fish==v.Villagers+1,"Honour revocation");
        var ordinary=Town.NewValley();
        ordinary.Tick(60);
        Check(ordinary.Energy==100 && !ordinary.RestRuna(),"Existing village rules");
        Console.WriteLine("Passed Easy and Normal needs, meals, effort, shelter, recovery and handoffs.");
    }
}
