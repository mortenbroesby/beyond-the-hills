using System;
using Hills;

static class NeighbourWalkChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }

    static Town Village(int adults=2)
    {
        var t=CommunityChecks.Arrived(-4);
        Check(t.FoundVillage(false),"Confirm the village");
        t.Tick(18);
        for(int face=3;t.Adults<adults;face++)
        {
            t.Workers.Insert(t.Adults,new Worker { Face=face,Name=t.ResidentName(face),X=t.HomeX,Z=t.HomeZ });
            t.Player++;
            t.Controlled++;
        }
        t.RegisterSite(new Site { Kind=Kind.Cottage,X=-9,Z=0,Complete=true });
        t.FillHomes();
        t.DayTick=(10-3)*(Town.DaySeconds*20/24)-1;
        return t;
    }

    static void Founders()
    {
        var t=Village();
        var m=t.Workers[0];
        var e=t.Workers[1];
        t.Tick(.05f);
        Check(m.Task==Work.Idle && e.Task==Work.Idle && t.Interest(m)!=t.Interest(e) &&
            t.VisitHour(m)==t.Hour && t.VisitHour(e)==15,"Two founders keep working unless invited");
        int tick=t.DayTick,bread=t.Available(Good.Bread);
        var offer=t.WalkOffer(m);
        Check(offer.Friend==e && offer.Place==t.Sites[1] && offer.Issue==null && t.DayTick==tick &&
            m.Task==Work.Idle && e.Task==Work.Idle && !t.InviteWalk(t.Workers[t.Player]),
            "Preview both names and the destination without committing");
        Check(t.InviteWalk(m) && !t.InviteWalk(e) && m.Task==Work.Visit && e.Task==Work.Visit &&
            m.SiteIndex==1 && e.SiteIndex==1 && t.Meetings(m,e)==0,"Agree to one visit together");
        t.Tick(.1f);
        Check(t.BuildRoad(t.HomeX,t.HomeZ,-9,1),"Pave the route after departure");
        t.Tick(4);
        Check(m.X==-9 && m.Z==1 && e.X==m.X && e.Z==m.Z && m.Timer>0 && e.Timer==m.Timer &&
            t.Meetings(m,e)==0,"A route change keeps both guests at the same gate");
        Check(t.Companion(m)==e && t.Companion(e)==m,"Name the companion during a visit");
        var cleared=BreadRouteChecks.Copy(t);
        Check(cleared.Demolish(1) && cleared.Friendships.Count==0 && cleared.ValidFriendships(),
            "Clear unfinished introductions when the site goes away");
        var copy=BreadRouteChecks.Copy(t);
        copy.Tick(12);
        Check(copy.Meetings(copy.Workers[0],copy.Workers[1])==1 && copy.ValidFriendships() &&
            copy.Workers.TrueForAll(w=>w.Adventurer || w.Task==Work.Idle && w.X==copy.HomeX && w.Z==copy.HomeZ) &&
            copy.DayTick<Town.SupperTick && copy.Available(Good.Bread)==bread,
            "Resume a shared pause and stroll back to the relocated hall before supper");
    }

    static void ProtectWork()
    {
        var t=Village();
        var m=t.Workers[0];
        var e=t.Workers[1];
        e.Cargo=Good.Log;
        Check(!t.InviteWalk(m) && e.Cargo==Good.Log && m.Task==Work.Idle,"Never take a delivery");
        e.Cargo=Good.None;
        e.BuilderSlot=1;
        Check(!t.InviteWalk(e) && !t.InviteWalk(m),"Keep the appointed builder");
        e.BuilderSlot=0;
        e.HaulSlot=1;
        Check(!t.InviteWalk(m),"Keep the named hauler");
        e.HaulSlot=0;
        t.Controlled=1;
        Check(!t.InviteWalk(m),"Leave the controlled worker alone");
        t.Controlled=t.Player;
        t.Sites[1].Suspended=true;
        Check(!t.InviteWalk(e),"No open gate");
        t.Sites[1].Suspended=false;
        t.Sites[1].X=t.RiverX(0)+2;
        Check(t.Sites[1].X-t.HallX<=14 && t.TravelTime(t.HomeX,t.HomeZ,t.Sites[1].GateX,1)<0 &&
            !t.InviteWalk(m),"No route across an unbridged river");
        t.Sites[1].X=-9;
        t.Day=22;
        t.DayTick=Town.SupperTick-190;
        Check(!t.MoonUp && !t.InviteWalk(m) && m.Task==Work.Idle && e.Task==Work.Idle,
            "Budget both directions and the shortest pause");
        t.DayTick=Town.SupperTick-220;
        Check(t.WalkOffer(e).Issue==null,"A short break fits with a little more time");
        t.Day=1;
        t.DayTick=0;
        Check(!t.InviteWalk(e),"Wait for daylight");
        t.DayTick=1400;
        t.RegisterSite(new Site { Kind=Kind.Woodcutter,X=-4,Z=5,Complete=true });
        t.RegisterSite(new Site { Kind=Kind.Sawmill,X=-4,Z=-5,Complete=true });
        Check(!t.InviteWalk(m),"Leave an automatic hauler available for the timber chain");
    }

    static void GrowingVillage()
    {
        var t=Village(4);
        var m=t.Workers[0];
        var e=t.Workers[1];
        var third=t.Workers[2];
        t.Tick(.05f);
        Check(m.Task==Work.Visit && e.Task==Work.Visit && m.SiteIndex==e.SiteIndex &&
            third.Task==Work.Idle && t.Workers[3].Task==Work.Idle && t.Workers[t.Player].Task==Work.Manual,
            "Two share the preferred hour and two stay available");
        Check(!t.InviteWalk(third),"Do not schedule a second pair");
        t.Tick(6);
        t.Tick((m.Timer+1)*.05f);
        Check(m.Task==Work.StrollHome && !t.InviteWalk(third),"Wait for both return trips");
        t.Tick(5);
        t.RegisterSite(new Site { Kind=Kind.Forester,X=-4,Z=5,Complete=true });
        Check(t.WalkOffer(m).Place==t.HomeOf(e),"Prefer a familiar neighbour's cottage");
        Check(t.WalkOffer(t.Workers[3]).Place.Kind==Kind.Forester,"Visit a place that fits the newcomer's interest");
        t=Village(4);
        t.Workers[3].BuilderSlot=1;
        t.Tick(.05f);
        Check(t.Workers.TrueForAll(w=>w.Task!=Work.Visit),"A named builder cannot count toward the reserve");
        t=Village(3);
        t.Tick(.05f);
        Check(t.Workers.TrueForAll(w=>w.Task!=Work.Visit),"Three available workers cannot spare a pair");
    }

    internal static void Run()
    {
        Founders();
        ProtectWork();
        GrowingVillage();
        var t=Town.NewValley(17,Valley.Meadow);
        Check(t.Interest(t.Workers[0])=="" && !t.InviteWalk(t.Workers[0]),"Preserve ordinary visits");
        Console.WriteLine("Passed paired walks, gate choice, reserve, recovery and return before supper.");
    }
}
