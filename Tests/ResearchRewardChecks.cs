using System;
using System.Linq;
using Hills;

static class ResearchRewardChecks
{
    static void Check(bool ok,string detail)
    {
        if(!ok) throw new Exception("Research rewards: "+detail);
    }

    static void Learn(Town town,Study study)
    {
        for(Study? s=study;s.HasValue;s=StudyRules.Prerequisite(s.Value))
            town.StudyProgress[(int)s.Value]=town.StudyCost(s.Value);
    }

    static void Cadence()
    {
        var t=new Town();
        var a=new Site { Kind=Kind.Bakery, Complete=true };
        var b=new Site { Kind=Kind.Bakery, Complete=true };
        var batch=ProductionCatalog.Batch(Good.Bread);
        void Bake(Site bakery,int extra)
        {
            bakery.Stores[(int)Good.Flour]=batch.Amount;
            ProductionWork.Finish(bakery,Good.Bread,new StudyRules(t.StudyProgress),t.Today,ref t.MillGifts,default);
            Check(bakery.ReadyCount==batch.Yield+extra && bakery.Stores[(int)Good.Flour]==0,"bakery yield and input");
            bakery.Ready=Good.None;
            bakery.ReadyCount=0;
        }
        Bake(a,0);
        Check(!a.NextBreadBonus && t.FoodRackCapacity(a)==batch.Yield,"untrained bakery");
        Learn(t,Study.BatchBaking);
        Bake(a,0);
        Bake(b,0);
        Bake(a,1);
        Bake(a,0);
        Bake(a,1);
        Bake(b,1);
        Check(t.Today.Baked==7*batch.Yield+3 && t.Flow(0,Good.Bread).Made==t.Today.Baked &&
            t.Flow(0,Good.Flour).Used==7*batch.Amount,"independent ovens and daily accounting");
    }

    static Town Project(Kind kind)
    {
        var t=Town.NewVillage(9,Difficulty.Easy);
        t.SetPlanning(false);
        t.Trees.RemoveAll(p=>Town.Parent(p.GX)>=-17 && Town.Parent(p.GX)<=6 && Math.Abs(Town.Parent(p.GZ))<=16);
        Check(t.Place(kind,5,5),"place "+kind);
        return t;
    }

    static Town Restore(Town t)
    {
        var copy=BreadRouteChecks.Copy(t);
        Check(SettlementCheckpoint.Accepts(copy,true),"restore "+copy.Sites[1].Kind+" at tick "+copy.DayTick);
        return copy;
    }

    static void Until(Town t,Func<bool> done,string reason)
    {
        for(int i=0;i<1800 && !done();i++) t.Tick(.05f);
        Check(done(),reason+" at "+t.Sites[1].Status);
    }

    static void Lessons()
    {
        foreach(var (prior,goal,cost) in new[]{(Study.Milling,Study.BatchBaking,800),(Study.Joinery,Study.TimberFraming,400)})
        {
            var t=Project(Kind.School);
            t.Sites[1].Complete=true;
            t.Sites[1].Furnish();
            Learn(t,StudyRules.Prerequisite(prior).Value);
            Check(t.StudyCost(goal)==cost && !t.StartStudy(goal) && t.StartStudy(prior) &&
                t.QueueStudy(goal),"queue after "+prior);
            t=Restore(t);
            Until(t,()=>t.Topic==goal,"begin "+goal);
            t.Tick((cost-1)/20f);
            Check(!t.Learned(goal) && t.StudyTicks(goal)==cost-1,"staffed work for "+goal);
            t.Tick(.05f);
            Check(t.Learned(goal) && t.Scholar<0 && Restore(t).Learned(goal),"complete and retain "+goal);
        }
    }

    static void Delivery()
    {
        var t=Project(Kind.Bakery);
        t.Sites[1].Complete=true;
        t.Sites[1].Furnish();
        t.SetStock(Good.Bread,0);
        t.SetStock(Good.Flour,4);
        t=Restore(t);
        int normal=ProductionCatalog.Batch(Good.Bread).Yield;
        var bad=BreadRouteChecks.Copy(t);
        bad.Sites[1].NextBreadBonus=true;
        Check(!SettlementCheckpoint.Accepts(bad,true),"bonus before learning");
        bad.Sites[1].NextBreadBonus=false;
        bad.Sites[1].Ready=Good.Bread;
        bad.Sites[1].ReadyCount=normal+1;
        Check(!SettlementCheckpoint.Accepts(bad,true),"extra bread before learning");

        Learn(t,Study.BatchBaking);
        Until(t,()=>t.Available(Good.Bread)==normal,"deliver first batch");
        t=Restore(t);
        Check(t.Sites[1].NextBreadBonus,"keep next bonus after unloading");
        var overnight=BreadRouteChecks.Copy(t);
        overnight.Suspend(1);
        overnight.DayTick=Town.DaySeconds*20-1;
        overnight.Tick(.05f);
        Check(overnight.Sites[1].NextBreadBonus && overnight.Sites[1].MadeToday==0,
            "suspension and dawn do not reset the bakery cadence");
        Until(t,()=>t.Baking(t.Sites[1]),"start bonus batch");
        t.SetStock(Good.Bread,normal+t.SpaceFor(Good.Bread));
        Until(t,()=>t.Sites[1].ReadyCount==normal+1,"full hall leaves all output on rack");
        t=Restore(t);
        Check(!t.Sites[1].NextBreadBonus && t.FoodRackCapacity(t.Sites[1])==normal+1,"restore bonus rack");
        bad=BreadRouteChecks.Copy(t);
        bad.Sites[1].ReadyCount++;
        Check(!SettlementCheckpoint.Accepts(bad,true),"reject excessive bakery stock");
        bad.Sites[1].ReadyCount--;
        bad.Sites[1].NextBreadBonus=true;
        Check(!SettlementCheckpoint.Accepts(bad,true),"ordinary batch cannot leave a bonus rack");
        t.SetStock(Good.Bread,normal);
        Until(t,()=>t.Carried(Good.Bread)>0,"collect bonus batch");
        t.Suspend(1);
        t=Restore(t);
        Until(t,()=>t.Carried(Good.Bread)==0,"finish interrupted delivery");
        Check(t.Available(Good.Bread)+t.Sites[1].ReadyCount==normal*2+1,"one owner per loaf");
        t.Suspend(1);
        Until(t,()=>t.Available(Good.Bread)==normal*4+2,"deliver four batches");
        Check(t.Today.Baked==normal*4+2 && t.Sites[1].MadeToday==t.Today.Baked &&
            t.Available(Good.Flour)==0 && t.Carried(Good.Bread)==0 && t.Sites[1].ReadyCount==0,
            "all loaves counted once");
    }

    static void Framing()
    {
        var builder=new Worker();
        ConstructionWork.Start(new Site(),builder,99,true);
        Check(builder.BuildTicks==80,"round labour up");
        ConstructionWork.Start(new Site(),builder,1,true);
        Check(builder.BuildTicks==1,"one tick minimum");
        var project=Project(Kind.FamilyCottage);
        project.SetStock(Good.Plank,8); // Leave four planks reserved for the timber chain.
        Check(project.SetBuilderLimit(1),"one builder");
        int planks=project.Available(Good.Plank), stone=project.Available(Good.Stone);
        var cost=new BuildingCost(Kind.FamilyCottage);
        int ordinary=0;
        foreach(bool trained in new[]{false,true})
        {
            var t=Restore(project);
            if(trained) Learn(t,Study.TimberFraming);
            Until(t,()=>t.Workers.Any(w=>w.BuildTicks>0),"begin construction");
            var worker=t.Workers.Single(w=>w.BuildTicks>0);
            int work=worker.BuildTicks;
            if(!trained) ordinary=work;
            else Check(work==(ordinary*4+4)/5,"discount adjusted labour");
            Check(t.Sites[1].Planks==cost.Planks && t.Sites[1].Stones==cost.Stone,"deliveries before labour");
            if(!trained) Learn(t,Study.TimberFraming);
            t=Restore(t);
            Check(t.Workers.Single(w=>w.BuildTicks>0).BuildTicks==work,"freeze assigned duration");
            t.Tick((work-1)/20f);
            Check(!t.Sites[1].Complete,"keep current assignment");
            t.Tick(.05f);
            Check(t.Sites[1].Complete && t.Available(Good.Plank)==planks-cost.Planks &&
                t.Available(Good.Stone)==stone-cost.Stone,"finish on time with original cost");
        }
    }

    public static void Run()
    {
        Lessons();
        Cadence();
        Delivery();
        Framing();
        Console.WriteLine("Passed batch baking and timber framing rewards, hauling and recovery.");
    }
}
