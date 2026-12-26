using System;
using Hills;

static class CommunityChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }

    internal static Town Arrived(int x=-12,int z=0,int seed=17)
    {
        var t=Town.NewJourney(seed);
        Check(!t.FoundVillage(false) && t.PitchCamp(0,0),"Start with a shelter, not a village");
        t.Tick(6);
        Check(!t.FoundVillage(false) && t.PackCamp() && t.MoveTo(x,z+1)=="","Relocate before inviting");
        t.Tick(Math.Abs(x)+Math.Abs(z)+8);
        Check(t.PitchCamp(x,z),$"Pitch at {x},{z}: {t.CampIssue(x,z)}");
        t.Tick(6);
        Check(t.InviteSettlers() && !t.FoundVillage(false),"A letter alone never starts construction");
        t.Tick(14);
        Check(!t.FoundVillage(true),"Wait for unloading");
        t.Tick(3);
        Check(t.CanFoundVillage && t.Sites[0].Suspended && t.Workers.Count==1,"Wait for explicit consent");
        return t;
    }

    static Town Restore(Town valley)
    {
        var t=BreadRouteChecks.Copy(valley);
        Check(t.ValidOpening() && t.ValidSiteNumbers() && t.ValidSquare() && t.ValidEconomy() &&
            t.ValidHomes() && t.ValidInvitation() && t.ValidBuilders() && !t.FoundVillage(false),
            "Reload without repeating the invitation or material grant");
        return t;
    }

    internal static void Run()
    {
        var camp=Arrived();
        camp.Tick(Town.DaySeconds*3);
        camp=BreadRouteChecks.Copy(camp);
        Check(camp.SoloJourney && camp.ValidOpening() && camp.ValidInvitation() && camp.CanFoundVillage &&
            camp.Workers.Count==1 && camp.Available(Good.Plank)==0,"Camp remains personal across days and reload");

        var t=Arrived();
        Check(t.MoveTo(t.PostX,Town.PostZ+1)=="","Visit Signe");
        t.Tick(12);
        Check(t.AcceptFavour() && t.MoveTo(-12,1)=="","Promise a meal");
        t.Tick(12);
        t.PersonalFish=1;
        Check(t.FoundVillage(false) && !t.GrillHallFish() && t.MoveTo(t.PostX,Town.PostZ+1)=="",
            "No meal before the hearth is ready");
        t.Tick(18);
        Check(t.HallReady && !t.GrillHallFish() && !t.ShareSupper() && t.Fish==1 &&
            t.MoveTo(t.HomeX,t.HomeZ)=="","No remote withdrawal or automatic sharing");
        t.Tick(12);
        Check(t.GrillHallFish() && t.Fish==0 && !t.GrillHallFish() && t.GrilledFish==1 &&
            t.MoveTo(t.PostX,Town.PostZ+1)=="","One shared fish makes one serving");
        t.Tick(12);
        Check(t.ShareSupper() && !t.ShareSupper() && t.GrilledFish==0 && Restore(t).SupperShared,
            "Remember the promised supper after founding");

        t=Arrived();
        Check(t.CookPorridge() && t.CookPorridge() && t.EatPorridge() && t.MoveTo(0,1)=="",
            "Prepare food and explore before deciding");
        t.Tick(10);
        Check(!t.FoundVillage(false) && t.Available(Good.Plank)==0,"Confirm at home only");
        for(int i=0;i<3;i++)
        {
            Check(t.FishFromShore(),"Fish before founding");
            t.Tick(20);
        }
        Check(t.MoveTo(-12,1)=="","Walk home after fishing");
        t.Tick(20);
        Check(t.CookFish() && t.CookFish() && t.MoveTo(t.PostX,Town.PostZ+1)=="","Cook for Signe");
        t.Tick(10);
        Check(t.AcceptFavour() && t.ShareSupper() && t.MoveTo(-12,1)=="","Donate exactly one meal");
        t.Tick(10);
        Check(t.SleepByFire() && t.SleepByFire(),"Wait until day three");
        var runa=t.Workers[t.Player];
        int day=t.Day, tick=t.DayTick, grain=t.CampGrain, number=t.Sites[0].Number;
        Check(t.FoundVillage(false),"Raise the hall explicitly");
        Check(!t.SoloJourney && t.FoundedVillage && t.OpenMeadow && !t.Planning &&
            t.Day==day && t.DayTick==tick && t.Workers.Count==3 && t.GuidingHero &&
            t.Workers[t.Player]==runa && runa.Gear==Gear.Axe && t.Sites[0].Number==number &&
            t.Sites[0].X==-12 && !t.Sites[0].Suspended && !t.HallReady,"Keep the valley and Runa");
        Check(t.Workers[0].Name=="Marta" && t.Workers[1].Name=="Erik" &&
            t.Workers[0].X==-12 && t.Workers[1].X==-12 && t.Workers[1].Z==1,"Meet the two builders at home");
        Check(t.Available(Good.Plank)==3 && t.Available(Good.Stone)==2 && t.Available(Good.Bread)==2 &&
            t.Available(Good.Grain)==grain && t.CampGrain==0 && t.Fish==1 && t.PersonalFish==0 &&
            t.MealsEaten==1 && t.Wakes==2 && t.SupperShared && !t.PackedSupper &&
            !t.FoundVillage(true),"Receive supplies once");
        t.Tick(.5f);
        t=Restore(t);
        Check(!t.HallReady && t.Available(Good.Plank)==2 && t.EatPorridge() && t.EatFish() &&
            !t.EatFish() && t.MealsEaten==3,"Resume the real order and keep personal servings");
        t.Tick(16);
        Check(t.HallReady && t.Available(Good.Plank)==2 && t.Place(Kind.Woodcutter,-17,0) &&
            t.Place(Kind.Sawmill,-7,0),"Build both timber workshops near home");
        t.Tick(180);
        Check(t.Sites[1].Complete && t.Sites[2].Complete && t.Available(Good.Plank)>0,
            "Bring a new plank back to the chosen hall");
        Check(t.BuildRoad(-12,1,-17,1),"Connect the new gate to the timber yard");
        t=Restore(t);
        Check(t.Road(-12,1) && t.HallReady && t.Available(Good.Plank)>0 && t.SupperShared &&
            t.LastDiners==2 && t.LastSupper==2,"Keep roads, stores and first supper");
        t.CampGrain=1;
        Check(!t.ValidOpening(),"Reject grain left in a camp after transfer");
        t.CampGrain=0;
        t.InvitationTick--;
        Check(!t.ValidOpening(),"Reject an active village with an unfinished delivery");
        t=Arrived(-8,0,49);
        Check(t.FoundVillage(true) && t.Steward==0 && t.GuidingHero && t.MoveTo(-2,1)=="","Entrust Marta");
        t.Tick(15);
        Check(t.HallReady && t.SetPlanning(false) && !t.Planning && t.GuidingHero,"Reclaim planning after a walk");
        Console.WriteLine("Passed relocated village, real workers, meal and stock handoff, delegation and recovery.");
    }
}
