using System;
using Hills;

static class ForecastBudgetChecks
{
    static void Check(bool ok,string detail)
    {
        if(!ok) throw new Exception(detail);
    }

    static void Compare(Town t)
    {
        int last=t.Sites.Count-1;
        var crew=ForecastProfile.Crew(t);
        const int end=Town.SupperTick;
        var food=t.CompareOvens(1,stackalloc int[]{2,3},crew,end);
        var timber=t.CompareProjects(4,5,stackalloc int[]{6,last},crew,end,BatchDrive.Hand);
        Check(food.Count==2 && timber.Count==2,"Both alternatives returned");
        for(int i=0;i<2;i++)
        {
            Check(food[i].Equals(t.ForecastBread(1,i+2,crew,end)),"Oven mismatch");
            Check(timber[i].Equals(t.ForecastPlank(4,5,i==0 ? 6 : last,crew,end,BatchDrive.Hand)),"Project mismatch");
        }
    }

    internal static void Run()
    {
        var t=ForecastProfile.Offers(32,true);
        var crew=ForecastProfile.Crew(t);
        var four=t.CompareOvens(1,stackalloc int[]{2,3,2,3},crew,Town.SupperTick);
        Check(four.Count==4 && four[3].Equals(four[1]),"Inclusive work limit");
        var overflow=t.CompareProjects(4,5,stackalloc int[]{6,7,8,9,10},crew,Town.SupperTick,BatchDrive.Hand);
        Check(overflow.Count==0 && t.Workers[0].Task==Work.Idle && t.Sites[4].Logs==2,"Discard over-budget query");

        Compare(t);
        t.Sites[2].Suspended=true;
        Compare(t);
        t.Sites[2].Suspended=false;
        t.Sites[3].X=12;
        t.MapRevision++;
        Compare(t);
        t.Bridges.Clear();
        t.MapRevision++;
        Compare(t);
        t.Bridges.Add(4);
        t.MapRevision++;
        Compare(t);
        (t.Workers[1],t.Workers[3])=(t.Workers[3],t.Workers[1]);
        t.Workers[1].Task=Work.Sleeping;
        Compare(t);
        t.Workers[1].Task=Work.Idle;
        FoodDelivery.Begin(t.Workers[4],t.Sites[1],t.Sites,2);
        FoodDelivery.Load(t.Workers[4],t.Sites[1],t.Sites);
        Compare(t);
        FoodDelivery.HandOff(t.Workers[4],t.Sites,ref t.GrainSeeds);
        t.Sites[1].Ready=Good.Flour;
        t.Sites[1].ReadyCount=1;
        Compare(t);
        t.Sites[^1].Planks=1;
        Compare(t);
        t.Sites.RemoveAt(749);
        t.Sites.Add(new Site {Kind=Kind.Cottage,X=-12,Z=-6});
        t.MapRevision++;
        Compare(t);
        var restored=BreadRouteChecks.Copy(t);
        Compare(restored);
        restored.Sites[749].Suspended=true;
        Compare(restored);
        Compare(ForecastProfile.Offers(8,false));
        Compare(t);
        Console.WriteLine("Passed bounded comparisons, changed routes, claims, crew and restored site 749.");
    }
}
