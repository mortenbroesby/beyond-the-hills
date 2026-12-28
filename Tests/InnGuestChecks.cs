using System;
using Hills;

static class InnGuestChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }

    static Town Evening()
    {
        var t=CommunityChecks.Arrived(-4);
        Check(t.SettleHere(false) && t.MoveTo(t.InnX,t.InnZ+1)=="","Walk to Edda as the hall rises");
        t.Tick(19);
        Check(t.AcceptEvening() && t.WaitForInn() && t.JoinEvening() && t.InnGuest==null,
            "Joining Edda never creates another resident");
        return t;
    }

    static Town Restore(Town t)
    {
        var copy=BreadRouteChecks.Copy(t);
        Check(copy.ValidInnGuests() && copy.ValidOpening() && copy.ValidFriendships(),"Keep the visitor on restore");
        return copy;
    }

    static Worker Arrive(Town t)
    {
        for(int i=0;i<370 && t.SeatedGuest==null;i++) t.Tick(.05f);
        var guest=t.SeatedGuest;
        Check(guest!=null && guest.X==t.InnX && guest.Z==t.InnZ+1 && guest.Steps==0 &&
            guest.Task==Work.Visit && guest.SiteIndex==-1,"Seat the real guest only at the Lantern");
        return guest;
    }

    static void TwoEvenings()
    {
        var t=Evening();
        var erik=t.Workers[1];
        Check(t.InnInviteIssue(erik)==null && t.InviteToInn(erik) && t.InnGuest==erik &&
            !t.InviteToInn(t.Workers[0]) && !t.TalkToGuest(),"One invitation, no conversation at a distance");
        t.Tick(1);
        Check(erik.Steps>0 && t.SeatedGuest==null && t.Workers.Count==3,"Follow the same worker on foot");
        t=Restore(t);
        erik=Arrive(t);
        Check(erik==t.Workers[1] && t.TalkToGuest() && !t.TalkToGuest() && erik.InnTalks==1 &&
            t.PlayStones(1) && t.ShareTale(Tale.Home),"A single conversation alongside Edda’s games and tales");
        string first=t.GuestReply;
        t=Restore(t);
        erik=t.Workers[1];
        Check(first!="" && first==t.GuestReply && !t.TalkToGuest(),"Remember the reply after loading");
        t.Tick(8);
        Check(t.InnGuest==null && erik.Task==Work.StrollHome && !t.InviteToInn(t.Workers[0]),
            "Release the seat and walk home");
        t=Restore(t);
        erik=t.Workers[1];
        while(erik.Task==Work.StrollHome && t.DayTick<Town.NightTick) t.Tick(.05f);
        Check(erik.Task==Work.Idle && erik.X==t.HomeX && erik.Z==t.HomeZ && t.DayTick<Town.NightTick,
            "Return to the relocated hall before closing");
        Check(t.SleepAtInn() && t.AcceptEvening() && t.WaitForInn() && t.JoinEvening(),"Return tomorrow");
        t.Tick(2);
        Check(t.InnGuest==erik && Arrive(t)==erik && t.TalkToGuest() && erik.InnTalks==2 &&
            t.GuestReply!="" && first!=t.GuestReply && t.Workers[0].InnTalks==0,
            "An automatic visit remembers yesterday’s conversation with Erik");
        var bad=Restore(t);
        bad.SeatedGuest.X=bad.HomeX;
        Check(!bad.ValidInnGuests(),"Reject a guest seated at home");
        bad=Restore(t);
        bad.SeatedGuest.InnTalkDay=t.Day+1;
        Check(!bad.ValidInnGuests(),"Reject future conversations");
        bad=Restore(t);
        bad.Workers[0].Task=Work.Visit;
        Check(!bad.ValidInnGuests(),"Reject duplicate reservations");
        bad=Restore(t);
        bad.Workers[0].InnTalkDay=bad.Day;
        bad.Workers[0].InnTalks=bad.Workers[1].InnTalks=1;
        Check(!bad.ValidInnGuests(),"Only one person could have shared tonight’s seat");
        t.Tick(22);
        t.Workers[1]=new Worker { Name=erik.Name,Face=erik.Face,X=t.HomeX,Z=t.HomeZ };
        Check(t.SleepAtInn() && t.AcceptEvening() && t.WaitForInn() && t.JoinEvening() &&
            !t.InviteToInn(erik) && t.InviteToInn(t.Workers[1]) && Arrive(t).InnTalks==0 &&
            t.TalkToGuest() && t.GuestReply==first,"A new resident cannot inherit a departed visitor’s memory");
    }

    static void MissedEvenings()
    {
        var t=Evening();
        var m=t.Workers[0];
        var e=t.Workers[1];
        e.Cargo=Good.Log;
        m.BuilderSlot=1;
        t.Tick(2);
        Check(t.InnGuest==null && !t.InviteToInn(m) && !t.InviteToInn(e) && e.Cargo==Good.Log,
            "Work and cargo take priority");
        e.Cargo=Good.None;
        m.BuilderSlot=0;
        var block=new Site { Kind=Kind.Farm,X=t.InnX,Z=t.InnZ+1 };
        t.Sites.Add(block);
        Check(!t.InviteToInn(e) && t.PlayStones(1),"A blocked route leaves Edda available");
        t.Sites.Remove(block);
        Check(t.InviteToInn(e),"Try again after the route opens");
        t.Tick(.1f);
        t.Sites.Add(block);
        t.MapRevision++;
        t.Tick(3);
        Check(t.InnGuest==null && e.Task==Work.Idle && e.X==t.HomeX && !t.TalkToGuest() &&
            t.ShareTale(Tale.Road),"Turn back safely after departure when the gate closes");
        t.Sites.Remove(block);
        t.DayTick=Town.NightTick-50;
        Check(!t.InviteToInn(m),"Decline a trip too late for the return");

        t=CommunityChecks.Arrived(-4);
        Check(t.SettleHere(false),"Start a village");
        t.Berries=t.Fish=4; // Skip to evening with three free neighbours.
        t.Tick(18);
        t.Workers.Insert(t.Adults,new Worker { Face=1,Name="Liv",X=t.HomeX,Z=t.HomeZ });
        t.Controlled++;
        t.Player++;
        t.DayTick=15*Town.DaySeconds*20/24-1;
        t.Tick(.05f);
        Check(t.InnGuest!=null && Arrive(t)!=null && !t.TalkToGuest() && t.InvitedDay==0 &&
            t.Visits==0 && t.Workers.FindAll(w=>w.Task==Work.Idle).Count==2,
            "A spare neighbour attends without inviting or moving Runa");
        var ordinary=Town.NewValley(17,Valley.Meadow);
        ordinary.Tick(155);
        Check(ordinary.InnGuest==null && !ordinary.InviteToInn(ordinary.Workers[0]) &&
            ordinary.ValidInnGuests(),"Ordinary valleys retain their own routines");
    }

    static void EveningTurns()
    {
        for(int day=1;day<=3;day++)
        {
            var t=Town.NewVillage(17,Difficulty.Easy,appointMayor:true);
            t.SetPlanning(false); // All three neighbours must be free for rotation.
            t.Workers.Insert(t.Adults,new Worker {Face=1,Name="Liv",X=t.HomeX,Z=t.HomeZ});
            t.Player++;
            t.Day=day;
            t.DayTick=15*Town.DaySeconds*20/24-1;
            t.Tick(.05f);
            Check(t.InnGuest?.Face==day-1,"Rotate the free seat across all three neighbours");
            var visitor=Arrive(t);
            t.Tick((Town.NightTick-1-t.DayTick)/20f);
            Check(visitor.X==t.HomeX && visitor.Z==t.HomeZ && visitor.Steps==0 &&
                visitor.Task!=Work.StrollHome,"Finish the longer walk before closing");
        }
        var village=CommunityChecks.Arrived(-4);
        Check(village.SettleHere(false),"Found the village before meeting Erik");
        village.Tick(18,busy:true);
        var erik=village.Workers[1];
        for(int i=0;i<600 && !village.CanGreet(erik);i++) village.Tick(.05f,busy:true);
        Check(village.Greet(erik) && village.ConversationWith(erik).Contains("offcut") &&
            village.MoveTo(village.InnX,village.InnZ+1)=="","Meet Erik before the inn");
        village.Tick(19,busy:true);
        Check(village.AcceptEvening() && village.WaitForInn() && village.JoinEvening(),"Sit at the table");
        Check(village.InviteToInn(erik) && Arrive(village)==erik && village.TalkToGuest() &&
            village.GuestReply.Contains("floats") && Restore(village).GuestReply==village.GuestReply,
            "Continue Erik’s village story at the Lantern after reload");
    }

    internal static void Run()
    {
        EveningTurns();
        TwoEvenings();
        MissedEvenings();
        Console.WriteLine("Passed Lantern routes, work priorities, two evenings, return and guest recovery.");
    }
}
