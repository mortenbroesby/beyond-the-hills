using System;
using Hills;

static class NeighbourWalkChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }

    static Town Village(int adults=2,int hallX=-4)
    {
        var t=CommunityChecks.Arrived(hallX);
        Check(t.SettleHere(false),"Confirm the village");
        t.Berries=t.Fish=4; // Keep the walk candidates available instead of stocking the kitchen.
        t.Tick(18,busy:true);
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
        Check(t.GreetingPartner(m)==e && t.GreetingPartner(e)==m,"Share a greeting at the cottage gate");
        var restored=BreadRouteChecks.Copy(t);
        var a=restored.Workers[0];
        var b=restored.Workers[1];
        Check(restored.GreetingPartner(a)==b && restored.GreetingPartner(b)==a,
            "Resume the same conversation after loading");
        b.X++;
        Check(restored.GreetingPartner(a)==null,"Wait for both arrivals");
        b.X--;
        b.Cargo=Good.Log;
        Check(restored.GreetingPartner(a)==null,"Keep the delivery pose");
        b.Cargo=Good.None;
        b.Task=Work.Standby;
        Check(restored.GreetingPartner(a)==null,"Stop immediately on reassignment");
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
        // A wider river needs a nearer hall to keep the opposite home
        // inside the social walk radius and isolate the missing route.
        var banks=Village(hallX:2);
        var house=banks.Sites[1];
        house.X=banks.RiverX(0)+banks.HalfWidth(0)+3;
        Check(house.X-banks.HallX<=14 && banks.Inside(house.GateX,house.GateZ) &&
            banks.TravelTime(banks.HomeX,banks.HomeZ,house.GateX,house.GateZ)<0 &&
            !banks.InviteWalk(banks.Workers[0]),"No route across an unbridged river");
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

    static void NamedRoutines()
    {
        var t=Village(4);
        var interests=new System.Collections.Generic.HashSet<string>();
        var visitor=t.Workers[3];
        var introductions=new System.Collections.Generic.HashSet<string>();
        var endings=new System.Collections.Generic.HashSet<string>();
        for(int slot=0;slot<Town.FaceSlots;slot++)
        {
            if(!Town.ResidentFace(slot)) continue;
            foreach(string name in Town.Neighbours(slot))
            {
                visitor.Name=name;
                Check(t.Wish(visitor).StartsWith("Wish · ") && visitor.WishDay==0,"Wish for "+name);
                visitor.Talks=1;
                string first=t.ConversationWith(visitor);
                visitor.Talks=2;
                string later=t.ConversationWith(visitor);
                Check(first!=later && introductions.Add(first) && endings.Add(later),"Personal story for "+name);
                Check(interests.Add(t.Interest(visitor)),"Repeated interest for "+name);
                Check(t.VisitHour(visitor)>=8 && t.VisitHour(visitor)<=17,"Daylight hour for "+name);
            }
        }
        Check(interests.Count==64,"Every resident name has a profile");
    }

    static void LifeAtHome()
    {
        var t=Village(4);
        var m=t.Workers[0];
        var e=t.Workers[1];
        var mate=t.Workers[3];
        var home=t.Sites[1];
        home.Kind=Kind.FamilyCottage;
        home.ResidentFaces=(1L<<m.Face)|(1L<<mate.Face);
        Check(t.Housemate(m)==mate.Name && t.WalkOffer(m).Friend==mate,
            "An equally familiar housemate comes first");
        t.RegisterSite(new Site {Kind=Kind.Forester,X=-4,Z=5,Complete=true});
        Check(t.WalkOffer(m).Place.Kind==Kind.Forester,"Marta enjoys the forest");
        var child=new Child {Face=8,Born=t.Day};
        t.Children.Add(child);
        home.ResidentFaces|=1L<<child.Face;
        Check(t.Housemate(m)==t.ChildName(child) && t.WalkOffer(m).Place==home &&
            m.Talks==0 && t.Meetings(m,mate)==0,"A child at home changes the route, without free credit");
        home.ResidentFaces&=~(1L<<child.Face);
        Check(t.Housemate(m)==mate.Name && t.WalkOffer(m).Place.Kind==Kind.Forester,"Move out");
        t.Friendships.Add(new Friendship {First=m.Face,Second=e.Face,Times=1,LastDay=t.Day});
        Check(t.WalkOffer(m).Friend==e,"A closer friend still matters");
        home.ResidentFaces=0;
        Check(t.Housemate(m)==null,"No stale household");
    }

    static void RotateWalks()
    {
        for(int day=1;day<=2;day++)
        {
            var t=Village(4);
            var first=t.Workers[0];
            var second=t.Workers[3];
            second.Name="Elin";
            t.Workers[2].Name="Saga";
            t.Day=day;
            t.Sites[1].ResidentFaces=(1L<<first.Face)|(1L<<t.Workers[1].Face);
            t.RegisterSite(new Site {Kind=Kind.Cottage,X=-4,Z=5,Complete=true,
                ResidentFaces=(1L<<second.Face)|(1L<<t.Workers[2].Face)});
            t.Tick(.05f);
            Check((day==1 ? first : second).Task==Work.Visit &&
                (day==1 ? second : first).Task==Work.Idle,"Rotate turns at ten");
        }
    }

    static void WoodlandWish()
    {
        var t=Town.NewVillage(9,Difficulty.Easy);
        t.Trees.Clear();
        t.SetHaulers(0);
        t.Berries=t.Fish=4;
        t.RegisterSite(new Site {Kind=Kind.Woodcutter,X=-4,Z=5,Complete=true});
        var m=t.Workers[0];
        Check(t.InviteWalk(m) && m.SiteIndex==1,"Choose a woodland outing");
        for(int i=0;i<200 && m.Timer==0;i++) t.Tick(.05f);
        Check(m.Timer>0 && m.WishDay==0,"Reaching the gate alone gives no credit");
        var interrupted=BreadRouteChecks.Copy(t);
        interrupted.Suspend(1);
        interrupted.Tick(18);
        Check(interrupted.Workers[0].WishDay==0 && interrupted.ValidFriendships(),"No credit for a cancelled chat");
        t.Tick(18);
        Check(t.Meetings(m,t.Workers[1])==1 && t.AssignBuilder(1,0),"Finish the woodland conversation and change jobs");
        t=BreadRouteChecks.Copy(t);
        m=t.Workers[0];
        Check(m.WishDay==1 && t.Profession(m)=="Builder" && t.ValidFriendships(),"Keep the memory after a job change");
        t.Day=2;
        Check(t.AssignBuilder(1,-1),"Release the builder");
        Check(t.InviteWalk(m),"Take another break after changing job · "+t.WalkOffer(m).Issue);
        t.Tick(18);
        Check(t.Meetings(m,t.Workers[1])==2 && m.WishDay==1,"Later visits keep the first memory");
        t.Day=3;
        m.Talks=m.TalkDay=3;
        Check(t.ConversationWith(m).Contains("Erik") && t.ConversationWith(m).Contains("day 1"),
            "Recall the first woodland walk after restore");
        m.WishDay=4;
        Check(!t.ValidFriendships(),"Reject future walk");
        m.WishDay=1;
        m.WishCompanion=m.Face+1;
        Check(!t.ValidFriendships(),"Reject a walk with oneself");
        m.WishCompanion=0;
        Check(!t.ValidFriendships(),"A shared wish needs a companion");
    }

    static void PersonalWishes()
    {
        var t=Village();
        var visitor=t.Workers[0];
        var wishes=new System.Collections.Generic.HashSet<string>();
        foreach(var name in new[]{"Marta","Liv","Erik","Signe","Nils","Ida","Oskar","Freja"})
        {
            visitor.Name=name;
            Check(wishes.Add(t.Wish(visitor)) && t.Wish(visitor).StartsWith("Wish") && visitor.Talks==0,
                "Distinct, read-only wish for "+name);
        }
        Check(t.InviteWalk(visitor) && visitor.SiteIndex==1,"Freja invites a housemate");
        t.Tick(18);
        Check(visitor.WishDay==1 && visitor.WishCompanion==t.Workers[1].Face+1,"Meet at the shared home");

        foreach(var (name,kind) in new[]{("Signe",Kind.Farm),("Ida",Kind.Forager)})
        {
            t=Village();
            visitor=t.Workers[0];
            visitor.Name=name;
            t.RegisterSite(new Site {Kind=kind,X=-4,Z=5,Complete=true});
            Check(t.InviteWalk(visitor) && visitor.SiteIndex==2,"Visit the favourite place of "+name);
            t.Tick(18);
            Check(visitor.WishDay==1 && t.ValidFriendships(),"Finish the visit with "+name);
        }

        foreach(var (name,kind,product) in new[]{("Liv",Kind.Bakery,Good.Bread),("Nils",Kind.Windmill,Good.Flour),
            ("Erik",Kind.Sawmill,Good.Plank),("Erik",Kind.Windmill,Good.Flour)})
        {
            t=Village();
            var maker=t.Workers[0];
            maker.Name=name;
            var shop=new Site { Kind=kind,X=-4,Z=5,Complete=true };
            t.RegisterSite(shop);
            var batch=ProductionCatalog.Batch(product);
            shop.Stores[(int)batch.Input]=batch.Amount;
            maker.SiteIndex=2;
            maker.Task=Work.Processing;
            maker.Product=product;
            maker.Timer=2;
            maker.X=shop.GateX;
            maker.Z=shop.GateZ;
            t.Tick(.05f);
            Check(maker.WishDay==0,"No credit for starting "+product);
            t.Tick(.05f);
            Check(maker.WishDay==(name=="Erik" && product==Good.Flour ? 0 : 1) &&
                t.Workers[1].WishDay==0,"Only the right producer remembers "+product);
            maker.WishCompanion=3;
            Check(!t.ValidFriendships(),"Reject an invented trade companion");
        }

        t=Village();
        var builder=t.Workers[0];
        builder.Name="Oskar";
        var project=new Site { Kind=Kind.Cottage,X=-4,Z=5,Planks=1 };
        t.RegisterSite(project);
        builder.SiteIndex=2;
        builder.X=project.GateX;
        builder.Z=project.GateZ;
        ConstructionWork.Start(project,builder,2);
        t.Tick(.05f);
        Check(builder.WishDay==0,"Framing is not a finished home");
        t.Tick(.05f);
        Check(project.Complete && builder.WishDay==1,"Finish a roof");
    }

    static void TeacherWalk()
    {
        var t=Village(4);
        var learner=t.Workers[3];
        var teacher=t.Workers[1];
        Check(t.WalkOffer(learner).Friend!=teacher,"Before learning, choose by face");
        learner.BuildingTeacher=teacher.Face+1;
        learner.Practice[(int)Gear.Hammer]=2;
        teacher.Practice[(int)Gear.Hammer]=Worker.Trained;
        t=BreadRouteChecks.Copy(t);
        learner=t.Workers[3];
        teacher=t.Workers[1];
        learner.Talks=3;
        Check(t.ConversationWith(learner).Contains(teacher.Name) && t.WalkOffer(learner).Friend==teacher &&
            t.Meetings(learner,teacher)==0,"Remember the teacher without inventing a meeting");
        t.Friendships.Add(new Friendship { First=t.Workers[0].Face,Second=learner.Face,Times=1,LastDay=t.Day });
        Check(t.WalkOffer(learner).Friend==t.Workers[0],"More meetings still win");
    }

    internal static void Run()
    {
        WoodlandWish();
        PersonalWishes();
        TeacherWalk();
        NamedRoutines();
        LifeAtHome();
        RotateWalks();
        Founders();
        ProtectWork();
        GrowingVillage();
        var t=Town.NewValley(17,Valley.Meadow);
        Check(t.Interest(t.Workers[0])=="" && !t.InviteWalk(t.Workers[0]),"Preserve ordinary visits");
        Console.WriteLine("Passed paired walks, gate choice, reserve, recovery and return before supper.");
    }
}
