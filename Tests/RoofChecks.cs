using System;
using System.Collections.Generic;
using System.Linq;
using Hills;

static class RoofChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception("Shingles: "+reason);
    }

    static Town Restore(Town t)
    {
        var copy=BreadRouteChecks.Copy(t);
        Check(SettlementCheckpoint.Accepts(copy,true),"reload "+copy.DayTick);
        return copy;
    }

    static void Wait(Town t,Func<bool> ready)
    {
        for(int i=0;i<3200;i++)
        {
            if(ready()) return;
            t.Tick(.05f);
        }
        throw new Exception("Job stalled "+t.Sites[^1].Status+" "+string.Join(", ",t.Workers.Select(w=>w.Status)));
    }

    static void Finish(Town t,int crew)
    {
        int index=t.Sites.Count;
        for(int r=1;r<=16 && t.Sites.Count==index;r++)
        for(int z=-r;z<=r && t.Sites.Count==index;z++)
        for(int x=-r;x<=r && t.Sites.Count==index;x++)
            if(Math.Max(Math.Abs(x),Math.Abs(z))==r && t.CanPlace(Kind.Bakery,x,z))
                t.Place(Kind.Bakery,x,z);
        Check(t.SetCrew(index,crew),"bakery");
        Wait(t,()=>t.Sites[index].Complete);
    }

    static void Attribution()
    {
        Worker Builder(int face,int teacher=0) => new Worker {
            Face=face,SiteIndex=1,Task=Work.Processing,ShingleTeacher=teacher
        };
        foreach(bool reverse in new[]{true,false})
        {
            var a=Builder(2,7);
            var b=Builder(1,8);
            var carrier=Builder(0,7);
            carrier.Task=Work.Out;
            var workers=new List<Worker>{a,b,carrier};
            if(reverse) workers.Reverse();
            var site=new Site{Kind=Kind.Bakery,Complete=true};
            ConstructionWork.Release(workers,1,day:1,meadowSite:site);
            Check(site.RoofBuilder==2 && site.RoofTeacher==8,"stable active graduate");
        }
        var mentor=Builder(1);
        mentor.Practice[(int)Gear.Hammer]=Worker.Trained;
        var local=Builder(0);
        var crew=new List<Worker>{mentor,local};
        ConstructionWork.Release(crew,1,day:1,meadowSite:new Site{Kind=Kind.Bakery,Complete=true});
        Check(local.BuildingTeacher==2 && local.ShingleTeacher==0,"ordinary mentor");
        var carpenter=Builder(2);
        carpenter.Carpenter=true;
        carpenter.Practice[(int)Gear.Hammer]=Worker.Trained;
        local.Task=Work.Processing;
        local.SiteIndex=1;
        ConstructionWork.Release(new List<Worker>{carpenter,local},1,day:1,meadowSite:new Site{Kind=Kind.Cottage,Complete=true});
        Check(local.BuildingTeacher==2 && local.ShingleTeacher==3,"keep first mentor");
    }

    public static void Run(Town t)
    {
        Attribution();
        var original=Town.InhabitedVillage(9,Difficulty.Normal);
        var pretender=original.Workers[0];
        pretender.Practice[(int)Gear.Hammer]=Worker.Trained;
        pretender.Carpenter=true;
        Check(!SettlementCheckpoint.Accepts(original,true),"no carpenter before a welcome");
        pretender.Carpenter=false;
        pretender.BuildingTeacher=pretender.ShingleTeacher=original.Workers[1].Face+1;
        Check(!SettlementCheckpoint.Accepts(original,true),"no shingles before a welcome");
        int teacher=t.TrailLead,learner=t.TrailJunior;
        Worker Apprentice() => t.Workers.Single(w=>w.Face==learner);
        t.SetHaulers(0);
        t.SetStock(Good.Plank,8);
        t.SetStock(Good.Stone,8);
        t.SetStock(Good.Bread,20);
        Wait(t,()=>t.Workers.All(w=>w.Adventurer || w.Task==Work.Idle));
        Check(t.AssignBuilder(1,t.Workers.FindIndex(w=>w.Face==learner)) &&
            t.AssignBuilder(2,t.Workers.FindIndex(w=>w.Face==teacher)),"appoint cousins");
        Finish(t,2);
        Check(!t.Sites[^1].GreenShingles && Apprentice().ShingleTeacher==teacher+1 &&
            Apprentice().BuildingTeacher==teacher+1,"lesson after ordinary roof");
        t=Restore(t);
        Check(t.AssignBuilder(2,-1),"release teacher");
        var early=Restore(t);
        var novice=early.Workers.Single(w=>w.Face==learner);
        novice.Practice[(int)Gear.Hammer]=2;
        novice.BuildingTeacher=early.Workers[0].Face+1;
        Check(!SettlementCheckpoint.Accepts(early,true),"two mentors require three points");
        string mentor=t.Workers.Single(w=>w.Face==teacher).Name,graduate=Apprentice().Name;
        Wait(t,()=>t.Workers.Single(w=>w.Face==teacher).Task==Work.Idle);
        t.ReviewRoofDeparture(teacher);
        Check(!t.Workers.Any(w=>w.Face==teacher),"teacher departure");
        t=Restore(t);
        Wait(t,()=>Apprentice().Task==Work.Idle);
        Finish(t,1);
        t=Restore(t);
        var bakery=t.Sites[^1];
        Check(bakery.GreenShingles && bakery.RoofBuilder==learner+1 && bakery.RoofTeacher==teacher+1 &&
            t.RoofCredit(bakery)==graduate+" learnt from "+mentor,
            "later roof credits both");
        Console.WriteLine("Green shingles · "+t.RoofCredit(bakery));
        var bad=Restore(t);
        bad.Sites[^1].RoofTeacher=learner+1;
        Check(!SettlementCheckpoint.Accepts(bad,true),"self credit");
        bad=Restore(t);
        bad.Sites[0].RoofBuilder=learner+1;
        bad.Sites[0].RoofTeacher=teacher+1;
        Check(!SettlementCheckpoint.Accepts(bad,true),"wrong building");
        bad=Restore(t);
        bad.Workers.Single(w=>w.Face==learner).ShingleTeacher=Town.FaceSlots+1;
        Check(!SettlementCheckpoint.Accepts(bad,true),"unknown teacher");
        Check(t.AssignBuilder(1,-1),"release learner");
        Wait(t,()=>Apprentice().Task==Work.Idle);
        t.ReviewRoofDeparture(learner);
        t=Restore(t);
        Check(!t.Workers.Any(w=>w.Face==learner) && t.RoofCredit(t.Sites[^1])==graduate+" learnt from "+mentor,
            "credit survives both departures");
    }
}

namespace Hills
{
    public partial class Town
    {
        internal void ReviewRoofDeparture(int face)
        {
            var departing=Workers.Single(w=>w.Face==face);
            departing.Warnings=WarningLimit;
            departing.MissedMeals=1;
            ReviewHomes();
        }
    }
}
