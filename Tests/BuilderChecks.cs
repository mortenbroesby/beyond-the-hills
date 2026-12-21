using System;
using System.Text.Json;
using Hills;

static class BuilderChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }

    public static void Run()
    {
        var t=Town.NewValley();
        t.SetPlanning(false);
        Check(!t.AssignBuilder(1,t.Player) && t.AssignBuilder(1,3) && !t.AssignBuilder(2,3),"One builder job per neighbour");
        Check(t.SetBuilderLimit(1) && t.FoundHall() && t.SetCrew(0,3),"One village builder at camp");
        t.Tick(.05f);
        Check(t.Crew(0)==1 && t.Workers[3].SiteIndex==0,"First appointment gets the hammer");
        Check(t.AssignBuilder(1,2) && t.Workers[3].Cargo==Good.Plank,"Replacement leaves material in hand");
        t.Tick(2);
        Check(t.Crew(0)==1 && t.Workers[3].BorrowedHammer,"No double booking");
        var options=new JsonSerializerOptions { IncludeFields=true,IgnoreReadOnlyProperties=true };
        t=JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,options),options);
        Check(t.ValidBuilders() && t.Builder(1)==t.Workers[2] && t.BuilderLimit==1,"Recover the appointment");
        t.Tick(20);
        Check(t.HallReady && t.Available(Good.Plank)==2 && t.FreeHammers==2,"Found once and return tools");

        t=new Town();
        t.SetStock(Good.Plank,8);
        t.SetStock(Good.Stone,0);
        t.Sites.Add(new Site {Kind=Kind.Windmill,X=-5,Planks=1,BuildPriority=2});
        t.Sites.Add(new Site {Kind=Kind.Woodcutter,X=5,BuildPriority=-1});
        t.Sites.Add(new Site {Kind=Kind.Farm,Z=5,BuildPriority=1});
        Check(t.SetBuilderLimit(1) && t.AssignBuilder(1,2),"Small construction team");
        t.Tick(.05f);
        Check(t.Sites[1].Status=="Needs Stone" && t.Workers[2].SiteIndex==3 && t.Crew(2)==0,"Skip blocked urgent site");
        t.Cancel(3);
        t.Suspend(2);
        t.Tick(4);
        Check(t.Available(Good.Plank)==8 && t.FreeHammers==2,"Cancelled load and hammer returned");
        t.Suspend(2);
        t.SetStock(Good.Stone,2);
        t.Tick(.05f);
        Check(t.Crew(1)==1 && t.Crew(2)==0,"Resume urgent work when supplied");
        t.SetBuilderLimit(3);
        Check(t.AssignBuilder(3,4) && !t.CanStaffHut(4),"Builder cannot hold a second appointment");
        t.SetBuilderLimit(1);
        Check(t.Workers[4].BuilderSlot==0 && t.ValidBuilders(),"Shrinking releases appointments");
        t.Workers[4].BuilderSlot=1;
        Check(!t.ValidBuilders(),"Reject duplicate position");
        t.Workers[4].BuilderSlot=0;
        t.Sites[1].BuildPriority=3;
        Check(!t.ValidBuilders(),"Reject invalid construction rank");
        t=new Town();
        t.SetStock(Good.Plank,8);
        t.Sites.Add(new Site {Kind=Kind.Cottage,X=15,Z=4,BuildPriority=2});
        t.Sites.Add(new Site {Kind=Kind.Cottage,X=-5,BuildPriority=-1});
        t.SetBuilderLimit(1);
        t.Tick(.05f);
        Check(t.Sites[1].Status=="No path to gate" && t.Crew(2)==1 && t.Available(Good.Plank)==7,"Skip unreachable site before pickup");

        t=new Town();
        t.Sites.Add(new Site {Kind=Kind.Cottage,X=-5,Planks=1,CrewLimit=3});
        t.Sites.Add(new Site {Kind=Kind.Cottage,Z=5,Planks=1,CrewLimit=3});
        t.SetBuilderLimit(2);
        t.Tick(.05f);
        Check(t.Crew(1)==2 && t.Crew(2)==0 && t.FreeHammers==0,"Equal rank favours the first project within both limits");
        t.Sites[2].BuildPriority=2;
        t.SetBuilderLimit(1);
        t.Tick(.05f);
        Check(t.Crew(1)==2 && t.Crew(2)==0,"Priority and limit changes leave booked workers alone");
        t.SetBuilderLimit(3);
        t.Tick(.05f);
        Check(t.Crew(1)==2 && t.Crew(2)==1,"New capacity honours changed priority");

        t=new Town();
        Check(t.SetHaulers(1) && t.AssignBuilder(1,t.Villagers-1) && t.HaulerAt(1)!=t.Builder(1),"Auto hauling skips builders");
        Check(!t.AssignHauler(1,t.Villagers-1) && t.AssignHauler(1,1) && !t.AssignBuilder(2,1),"Separate appointments");
        t.Workers[1].BuilderSlot=2;
        Check(!t.ValidBuilders(),"Reject conflicting builder and hauling appointments");
        Console.WriteLine("Passed camp and village builders, priorities, automatic relief, tools and recovery.");
    }
}
