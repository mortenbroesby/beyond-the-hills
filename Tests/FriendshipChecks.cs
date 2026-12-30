using System;
using Hills;

namespace Hills
{
    public partial class Town
    {
        internal void CheckMeetingStep() => MeetNeighbours();
    }
}

static class FriendshipChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }

    static Town Restore(Town t)
    {
        var copy=BreadRouteChecks.Copy(t);
        Check(copy.ValidFriendships() && copy.ValidOpening(),"Keep contact history");
        return copy;
    }

    static void TavernMeeting(Town t)
    {
        var tavern=new Site { Kind=Kind.Tavern,Complete=true,Furnished=true,X=5 };
        t.RegisterSite(tavern);
        foreach(var w in new[]{t.Workers[0],t.Workers[1]})
        {
            w.Task=Work.Recreation;
            w.Steps=0;
            w.Cargo=Good.None;
            w.X=w.PickupX=tavern.GateX;
            w.Z=w.PickupZ=tavern.GateZ;
        }
        t.CheckMeetingStep(); // Allocate the new memory once.
        var pair=t.Memory(t.Workers[0],t.Workers[1]);
        Check(pair!=null && pair.GateNumber==tavern.Number,"Start talking at the right tavern");
        long start=GC.GetAllocatedBytesForCurrentThread();
        for(int i=1;i<40;i++) t.CheckMeetingStep();
        long bytes=GC.GetAllocatedBytesForCurrentThread()-start;
        Check(pair.Times==1 && pair.Place==Kind.Tavern,"Finish one tavern conversation");
        Check(bytes==0,"Continuing a conversation allocated "+bytes+" bytes");
    }

    internal static void Run()
    {
        var t=CommunityChecks.Arrived();
        Check(!t.HasLetter(Letter.Village) && t.SettleHere(false) && !t.HasLetter(Letter.Village),"Build the hall first");
        t.Berries=t.Fish=4; // Keep both neighbours near the hall for a greeting.
        t.Tick(18);
        TavernMeeting(Restore(t));
        var village=Restore(t);
        village.ReleaseControl();
        int invited=village.InvitedDay;
        Check(village.ReadLetter(Letter.Edda) && !village.AcceptEvening() && village.InvitedDay==invited &&
            !Restore(village).Unread(Letter.Edda) && !village.GuidingHero,"Read village mail without accepting");
        var m=t.Workers[0];
        var e=t.Workers[1];
        Check(t.Unread(Letter.Village) && t.ReadLetter(Letter.Village) && m.Talks==0,"Reading is not a greeting");
        Check(t.Greet(m) && !t.Greet(m) && m.Talks==1 && t.Meetings(m,e)==0,"One hello here today");
        Check(t.MoveTo(0,1)=="","Walk away");
        t.Tick(12);
        Check(!t.Greet(e),"Conversation needs Runa nearby");
        t.DayTick=Town.SupperTick-1;
        t.Tick(1);
        Check(t.Meetings(m,e)==0 && t.Friendships.Count==1,"Not enough time yet");
        var interrupted=Restore(t);
        interrupted.Workers[0].Task=Work.Standby;
        interrupted.Tick(1.1f);
        Check(interrupted.Meetings(interrupted.Workers[0],interrupted.Workers[1])==0,"A job interrupts the break");
        t=Restore(t);
        t.Tick(1.1f);
        m=t.Workers[0];
        e=t.Workers[1];
        Check(t.Meetings(m,e)==1 && t.Meetings(e,m)==1 && t.Closest(m)==e && m.Talks==1 &&
            m.Task==Work.Idle && e.Task==Work.Idle && !t.Unread(Letter.Village),"Shared memory survives a partial restore");
        t.Tick(9);
        Check(t.Meetings(m,e)==1,"No repeat gain");
        t.Tick(Town.DaySeconds);
        Check(t.Meetings(m,e)==2 && t.Closest(e)==m,"Friends on a later day");
        var bad=Restore(t);
        bad.Friendships[0].Second=Worker.HeroFace;
        Check(!bad.ValidFriendships(),"No missing friend");
        bad=Restore(t);
        bad.Friendships.Add(bad.Friendships[0]);
        Check(!bad.ValidFriendships(),"Reject duplicate pair");
        bad=Restore(t);
        bad.Workers[0].TalkDay=bad.Day+1;
        Check(!bad.ValidFriendships(),"Future greeting");
        t.Workers.Insert(0,new Worker { Face=1,Name="Liv",X=t.HomeX,Z=t.HomeZ });
        t.Player++;
        t.Controlled++;
        Check(t.Closest(e)==m,"Reordering preserves friendships");
        m.Warnings=Town.WarningLimit;
        t.DayTick=Town.DaySeconds*20-1;
        t.Tick(.05f);
        Check(!t.Workers.Contains(m) && t.Closest(e)==null && t.Friendships.Count==0,"No inherited friendship after departure");
        var ordinary=Town.NewValley(17,Valley.Meadow);
        ordinary.Tick(190);
        Check(!ordinary.HasLetter(Letter.Village) && ordinary.Friendships.Count==0 && ordinary.ValidFriendships(),"Ordinary starts");
        Console.WriteLine("Passed greetings, interruption, two-way memory, recovery, roster changes and departure.");
    }
}
