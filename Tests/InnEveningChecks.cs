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
        foreach(var mode in new[]{Difficulty.Normal,Difficulty.Easy})
        foreach(bool hills in new[]{false,true})
        {
            var village=Town.RiverMeadow(9,mode,true,hills);
            Check(village.UnreadLetters==0,"A village has no inherited mail");
            village=Restore(village);
            foreach(Letter letter in Enum.GetValues(typeof(Letter)))
                Check(!village.HasLetter(letter) && !village.ReadLetter(letter),"No hidden opening letters");
            var visit=Restore(village);
            Check(visit.TakeControl(visit.Adventurer) && visit.MoveTo(visit.InnX,visit.InnZ+1)=="","Explore from the village");
            visit.Tick(25);
            Check(visit.AtInn && !visit.HasLetter(Letter.Edda) && visit.ReadLetter(Letter.Edda) &&
                visit.InvitedDay==0 && Restore(visit).HasLetter(Letter.Edda),"Early invitation only on request");
            var supper=Restore(village);
            Check(supper.TakeControl(supper.Adventurer) && supper.MoveTo(supper.PostX,Town.PostZ+1)=="","Find Signe from the village");
            supper.Tick(30);
            Check(supper.AtPost && !supper.HasLetter(Letter.Signe) && supper.AcceptFavour() &&
                Restore(supper).HasLetter(Letter.Signe) && !supper.Unread(Letter.Signe),"Remember a direct promise without new mail");
            village.DayTick=Town.SupperTick;
            Check(village.Unread(Letter.Edda) && village.Unread(Letter.Village),"Evening invitations");
            village.Day++;
            village.DayTick=0;
            Check(village.NewLetter(Letter.Signe) && !village.HasLetter(Letter.Marta),"Supper without a cart");
            var solo=Restore(Town.RiverMeadow(9,mode,false,hills));
            var runa=solo.Workers[solo.Player];
            int x=(int)runa.X,z=(int)runa.Z;
            Check(!solo.Water(x,z) && solo.Water(x+1,z) && solo.Rivers.At(x,z,true).Bank>0 &&
                !solo.HasTarget && solo.MoveTo(x-1,z)=="","Playable western shore");
            Check(solo.UnreadLetters==2 && solo.Unread(Letter.Signe) && !solo.NewLetter(Letter.Signe)
                && !solo.SupperPromised,"Quiet landing keeps both invitations");
        }
        var t=Town.NewJourney(13);
        Check(!t.FinishLanternNight(),"No party without an invitation");

        Check(t.NewLetter(Letter.Edda) && t.NewLetter(Letter.Signe) && !t.NewLetter(Letter.Marta),"Initial delivery");
        t.AcknowledgeMail();
        t=Restore(t);
        Check(!t.NewLetter(Letter.Edda) && !t.NewLetter(Letter.Signe) && t.UnreadLetters==2 &&
            t.InvitedDay==0 && !t.SupperPromised && !t.HasTarget,"Later persists without a reply");
        var invalid=Restore(t);
        invalid.MailNoticed=1<<(int)Letter.Marta;
        Check(!invalid.ValidOpening(),"No notice from a locked sender");
        invalid=Restore(t);
        invalid.EddaNoticedDay=t.Day+1;
        Check(!invalid.ValidOpening(),"No future notice");
        Check(t.UnreadLetters==2 && !t.ReadLetter(Letter.Marta) && t.ReadLetter(Letter.Edda) &&
            t.UnreadLetters==1 && t.InvitedDay==0,"Reading an invitation makes no commitment");
        t=Restore(t);
        Check(!t.Unread(Letter.Edda) && t.AcceptEvening() && !t.AcceptEvening() &&
            !t.WaitForInn() && !t.JoinEvening() && !t.SleepAtInn(),"Keep distance and consent");
        Check(t.MoveTo(t.InnX,t.InnZ+1)=="","Walk to Edda");
        Check(!t.RunningPace(t.Workers[t.Controlled]),"Approach Edda at walking pace");
        var interrupted=Restore(t);
        interrupted.Tick(.15f);
        Check(interrupted.HasTarget && !interrupted.RunningPace(interrupted.Workers[interrupted.Controlled]),"Resume the walk");
        interrupted.Tick(.1f,1,0);
        Check(!interrupted.HasTarget && interrupted.RunningPace(interrupted.Workers[interrupted.Controlled]),"Run on takeover");
        t.Tick(18);
        Check(t.AtInn && !t.JoinEvening() && t.WaitForInn() && t.Hour==18 &&
            t.Visits==0 && !t.PlayStones(1) && t.JoinEvening() && !t.JoinEvening(),"Choose to sit");
        Check(t.FinishLanternNight() && !t.FinishLanternNight() && Restore(t).CourtyardLit && t.Visits==1,"Light the inn once");
        invalid=Restore(t);
        invalid.LanternNightDay++;
        Check(!invalid.ValidOpening(),"Reject tomorrow’s lanterns");
        foreach(var gift in new[]{InnOffering.Porridge,InnOffering.Pebble,InnOffering.Cake})
        {
            var visit=Restore(t);
            Check(!visit.LeaveOffering(InnOffering.None) && visit.LeaveOffering(gift) &&
                !visit.LeaveOffering(gift) && !visit.CheckStairs(),"One offering, no immediate discovery");
            visit=Restore(visit);
            Check(visit.Offering==gift && visit.SleepAtInn() && visit.CheckStairs() &&
                !visit.CheckStairs(),"A key the next day");
            visit=Restore(visit);
            Check(visit.SleepAtInn() && visit.CheckStairs() && Restore(visit).MusicBoxOpen &&
                !visit.CheckStairs() && visit.Purse==t.Purse,"One music box, no charge");
            visit.LoftKeyDay=visit.StairsGiftDay;
            Check(!visit.ValidOpening(),"Reject an impossible key");
        }
        var dawn=Restore(t);
        Check(dawn.SleepAtInn() && !Restore(dawn).CourtyardLit,"Lights out");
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
        Check(t.NewLetter(Letter.Edda) && !t.NewLetter(Letter.Signe) && t.Unread(Letter.Signe) && !t.JoinEvening() && t.SleepAtInn() && t.Day==3 && t.Visits==1,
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
        Check(t.SettleHere(false) && t.MoveTo(t.InnX,t.InnZ+1)=="","Go while the hall rises");
        for(int i=0;i<500 && t.HasTarget;i++) t.Tick(.05f);
        Check(t.AtInn && t.AcceptEvening() && t.WaitForInn() && t.HallReady &&
            t.JoinEvening() && t.ShareTale(Tale.Home) && t.GuidingHero && t.Workers.Count==3,"Work continues");
        Check(Restore(t).LastTale==Tale.Home,"Keep village story");
        Check(t.ReadLetter(Letter.Signe) && !t.SupperPromised && !t.HasLetter(Letter.Nils),
            "Reading the supper request makes no promise");
        t.SupperPromised=t.SupperShared=true;
        Check(t.KnowsTale(Tale.Supper) && !t.KnowsTale(Tale.Mill),"Supper unlocks one new story");
        t.Mill=MillStage.Repaired;
        Check(t.NewLetter(Letter.Nils) && t.ReadLetter(Letter.Nils) && !t.MillGift &&
            !Restore(t).Unread(Letter.Nils) && t.KnowsTale(Tale.Mill),"News never collects a gift");
        t=Town.NewJourney();
        t.AcknowledgeMail();
        Check(t.PitchCamp(0,0),"Choose a site");
        t.Tick(6);
        Check(t.NewLetter(Letter.Marta) && !t.NewLetter(Letter.Signe) && t.Unread(Letter.Signe),
            "A new sender can announce without resurfacing a deferred letter");
        Check(t.ReadLetter(Letter.Marta) && t.PackCamp() && Restore(t).HasLetter(Letter.Marta) &&
            !t.InvitationSent,"Keep the letter when moving, never invite from a vacant site");
        var ordinary=Town.NewValley(17,Valley.Meadow);
        Check(!ordinary.AcceptEvening() && ordinary.UnreadLetters==0 && ordinary.ValidOpening(),"Ordinary valley");
        Console.WriteLine("Passed independent lodging, mail, visits, stories, stone games and village time.");
    }
}
