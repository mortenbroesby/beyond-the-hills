using Hills;
using System;

static class InnEveningChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }
    static Town Restore(Town t)
    {
        var copy=BreadRouteChecks.Copy(t);
        Check(copy.ValidOpening() && copy.ValidSiteNumbers(),"Remember the evening");
        return copy;
    }

    internal static void Run()
    {
        var t=Town.NewJourney(13);
        Check(t.UnreadLetters==2 && !t.ReadLetter(Letter.Marta) && t.ReadLetter(Letter.Edda) &&
            t.UnreadLetters==1 && t.InvitedDay==0,"Reading an invitation makes no commitment");
        t=Restore(t);
        Check(!t.Unread(Letter.Edda) && t.AcceptEvening() && !t.AcceptEvening() &&
            !t.WaitForInn() && !t.JoinEvening() && !t.SleepAtInn(),"Keep distance and consent");
        Check(t.MoveTo(t.InnX,t.InnZ+1)=="","Walk to Edda");
        t.Tick(18);
        Check(t.AtInn && !t.JoinEvening() && t.WaitForInn() && t.Hour==18 &&
            t.Visits==0 && !t.PlayStones(1) && t.JoinEvening() && !t.JoinEvening(),"Choose to sit");
        Check(!t.ShareTale(Tale.Mill) && t.ShareTale(Tale.Road) && !t.ShareTale(Tale.Road),"One true story");
        Check(!t.PlayStones(4) && !t.PlayStones(0) && t.PlayStones(1),"Take a legal turn");
        var loss=Restore(t);
        Check(loss.PlayStones(3) && loss.Games==1 && loss.Wins==0 && loss.EddaTook==3 &&
            !Restore(loss).PlayStones(1),"Edda can win and keep the result");
        int left=t.StonesLeft;
        t=Restore(t);
        Check(t.StonesLeft==left && t.Visits==1 && t.LastTale==Tale.Road,"Resume");
        while(t.StonesLeft>0) Check(t.PlayStones(Math.Min(3,t.StonesLeft)),"Finish");
        Check(t.Games==1 && !t.PlayStones(1) && t.SleepAtInn() && t.Day==2 && t.SeekingHome &&
            !t.HasStop && t.Workers.Count==1 && t.CarriedGrain==3 && t.Timber==1,"No automatic home or fee");
        t=Restore(t);
        Check(t.Unread(Letter.Edda) && !t.JoinEvening() && t.SleepAtInn() && t.Day==3 && t.Visits==1,
            "Skip a day without penalty");
        Check(t.AcceptEvening() && t.WaitForInn() && t.JoinEvening() && t.PlayStones(2) &&
            t.Visits==2 && t.Games==1,"A fresh round");
        t.Tick(40);
        Check(!t.InnEvening && !t.PlayStones(1) && !t.ShareTale(Tale.Road),"Closed at 22");
        var bad=Restore(t);
        bad.VisitDay=bad.Day+1;
        Check(!bad.ValidOpening(),"Future attendance");
        bad=Restore(t);
        bad.StoneMoves=4;
        Check(!bad.ValidOpening(),"Impossible move");
        t=CommunityChecks.Arrived();
        Check(t.FoundVillage(false) && t.MoveTo(t.InnX,t.InnZ+1)=="","Go while the hall rises");
        t.Tick(10);
        Check(t.AtInn && t.AcceptEvening() && t.WaitForInn() && t.HallReady &&
            t.JoinEvening() && t.ShareTale(Tale.Home) && t.GuidingHero && t.Workers.Count==3,"Work continues");
        Check(Restore(t).LastTale==Tale.Home,"Keep village story");
        Check(t.ReadLetter(Letter.Signe) && !t.SupperPromised && !t.HasLetter(Letter.Nils),
            "Reading the supper request makes no promise");
        t.SupperPromised=t.SupperShared=true;
        Check(t.KnowsTale(Tale.Supper) && !t.KnowsTale(Tale.Mill),"Supper unlocks one new story");
        t.Mill=MillStage.Repaired;
        Check(t.Unread(Letter.Nils) && t.ReadLetter(Letter.Nils) && !t.MillGift &&
            !Restore(t).Unread(Letter.Nils) && t.KnowsTale(Tale.Mill),"News never collects a gift");
        t=Town.NewJourney();
        Check(t.PitchCamp(0,0),"Choose a site");
        t.Tick(6);
        Check(t.ReadLetter(Letter.Marta) && t.PackCamp() && Restore(t).HasLetter(Letter.Marta) &&
            !t.InviteSettlers(),"Keep the letter when moving, never invite from a vacant site");
        var ordinary=Town.NewValley(17,Valley.Meadow);
        Check(!ordinary.AcceptEvening() && ordinary.UnreadLetters==0 && ordinary.ValidOpening(),"Ordinary valley");
        Console.WriteLine("Passed independent lodging, mail, visits, stories, stone games and village time.");
    }
}
