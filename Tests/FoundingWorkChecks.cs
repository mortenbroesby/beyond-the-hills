using System;
using Hills;

static class FoundingWorkChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }
    public static void Run()
    {
        var t=Town.NewJourney();
        Check(t.Workers.Count==1 && t.Timber==1 && !t.InviteSettlers(),"Alone with one log");
        Check(t.LightFire(0,0) && !t.HasStop && !t.PitchCamp(0,0),"Construction is deliberate and takes time");
        t.Tick(.5f);
        t.CancelBuilding();
        Check(t.Timber==1 && !t.HasStop && t.LightFire(0,0),"Cancel before spending");
        t.Tick(6);
        Check(t.TemporaryFire && !t.InviteSettlers() && t.PackCamp() && t.Timber==0,"A fire spends fuel without founding");
        Check(!t.PitchCamp(0,0) && t.ChopNearestFir()=="","Cut for replacement timber");
        t.Tick(20);
        Check(t.Timber==1 && !t.HasStop && t.ValidOpening(),"Keep the felled log");
        Check(t.MoveTo(0,1)=="","Return to the clearing");
        t.Tick(10);
        Check(t.PitchCamp(0,0),"Build with the harvested log");
        t.Tick(.5f);
        t=BreadRouteChecks.Copy(t);
        Check(t.ValidOpening() && t.BuildingHome && t.Timber==1 && !t.InviteSettlers(),"Recover a partial shelter");
        t.Tick(8);
        Check(!t.SeekingHome && !t.InvitationSent && t.Timber==0 && t.PackCamp() && t.Timber==1,"No automatic invitation");
        Check(t.MoveTo(t.PostX,Town.PostZ+1)=="","Find Signe");
        t.Tick(30);
        Check(t.AtPost && !t.ShareSupper() && t.AcceptFavour() && !t.ShareSupper(),"No automatic gift");
        t.GrilledFish=1;
        Check(t.ShareSupper() && !t.ShareSupper() && t.GrilledFish==0 && BreadRouteChecks.Copy(t).SupperShared,"Signe remembers one supper");
        Console.WriteLine("Passed manual camp construction, fuel, chopping, recovery and Signe's supper.");
    }
}
