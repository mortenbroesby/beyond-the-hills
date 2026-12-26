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
        var t=Town.NewJourney(9);
        Check(!t.InviteSettlers() && t.PitchCamp(0,0) && !t.InviteSettlers(),"Wait for a finished shelter");
        t.Tick(Town.DaySeconds*2);
        t=BreadRouteChecks.Copy(t);
        Check(t.ValidOpening() && !t.InvitationSent && t.PackCamp(),"Wait indefinitely or move");
        Check(t.MoveTo(-4,1)=="","Walk to the second site");
        t.Tick(8);
        Check(t.PitchCamp(-4,0),"Build again after moving");
        t.Tick(6);
        Check(t.InviteSettlers() && t.RemainingApproach!=0,"Invite at the new shelter");
        int packed=t.CampGrain;
        Check(!t.PackCamp() && !t.InviteSettlers() && t.MoveTo(-8,1)=="","Fix the destination but let Runa travel");
        t.Tick(6);
        t=BreadRouteChecks.Copy(t);
        Check(t.ValidOpening() && t.InvitationSent && !t.PartyArrived && t.CampGrain==packed,"Resume on the road");
        t.Tick(9);
        Check(!t.PartyArrived && t.CampGrain==packed,"Unload before crediting supplies");
        t.Tick(2);
        t=BreadRouteChecks.Copy(t);
        Check(t.ValidOpening() && !t.InviteSettlers() && t.PartyArrived && t.CampGrain==packed+Town.PartyGrain,"Only one delivery");
        t.Tick(Town.DaySeconds);
        Check(t.Sites.Count==1 && t.Sites[0].X==-4 && t.CampGrain==packed+Town.PartyGrain &&
            t.Workers.Count==1 && !t.HallReady && !t.FoundHall(),"One camp and no automatic hall or second delivery");
        var ordinary=Town.NewValley();
        Check(!ordinary.InviteSettlers() && ordinary.ValidInvitation(),"Village starts do not invite this party");
        Console.WriteLine("Passed deferred invitation, committed site, travel, unload and recovery");
    }
}
