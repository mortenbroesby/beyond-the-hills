using System;
using System.Collections.Generic;
using Hills;

static class SettlementPolicyChecks
{
    static void Check(bool ok,string rule)
    {
        if(!ok) throw new Exception(rule);
    }

    public static void Run()
    {
        var grain=new PackSlot {Good=Good.Grain,Count=2,Fresh=2};
        var slots=new PackSlot[2];
        slots[1]=new PackSlot {Good=Good.Grain,Count=grain.Limit-1};
        Check(SlotInventory.AddStack(slots,grain) && slots[1].Fresh==1 && slots[0].Fresh==1,
            "Fill partial stacks first and retain seeds");
        grain.Count=grain.Limit;
        Check(!SlotInventory.AddStack(slots,grain) && slots[0].Count==1,"Reject overflow without changes");

        var supper=SupperPlan.Serve(7,1,2,1,0,1,false);
        Check(supper.Served==6 && supper.Loaves==1 && supper.Fruit==1,"One loaf feeds two");
        supper=SupperPlan.Serve(7,1,2,1,4,1,false);
        Check(supper.Served==7 && supper.Roots==3 && supper.Loaves==0,"Use only needed roots after fruit");
        supper=SupperPlan.Serve(3,3,3,3,3,3,true);
        Check(supper.Served==3 && supper.Fish+supper.Smoked+supper.Fruit+supper.Roots+supper.Loaves==0,
            "Packed supper spends no stores");

        var progress=new int[StudyRules.Count];
        var studies=new StudyRules(progress);
        Check(!studies.CanStudy(Study.Milling) && studies.Follows(Study.Practice,Study.Milling)
            && !studies.Follows(Study.Practice,(Study)(-1)), "Only queue a reachable topic");
        progress[(int)Study.Practice]=StudyRules.Cost(Study.Practice);
        progress[(int)Study.Sawing]=StudyRules.Cost(Study.Sawing);
        Check(!studies.Follows(Study.Practice,Study.Sawing),"Skip learned topics");

        var site=new Site { Kind=Kind.Sawmill, Planks=1, Stones=10 };
        var worker=new Worker { BuildTicks=2, Timer=2, BuilderSlot=1 };
        Check(ConstructionWork.Staged(site) && !ConstructionWork.Advance(site,worker)
            && worker.Timer==1 && site.Progress==.5f,"Partial construction");
        int score=WorkerScheduler.Score(site,worker);
        worker.BuilderSlot=0;
        Check(score==WorkerScheduler.Score(site,worker)+20,"Reserved builder preference");
        Check(ConstructionWork.Advance(site,worker) && !ConstructionWork.Staged(site),"Complete once");
        site.Stores[(int)Good.Log]=1;
        int gifts=1;
        ProductionWork.Finish(site,Good.Plank,studies,new EconomyDay(),ref gifts,Fitting.None);
        Check(site.ReadyCount==4 && gifts==0 && site.Stores[(int)Good.Log]==0,"Sawing and mill gift stack");

        var mill=new Site { Kind=Kind.Windmill, Complete=true };
        Check(FoodDelivery.Accepts(mill,Good.Grain) && !FoodDelivery.Accepts(mill,Good.Flour),
            "Only grain goes to the mill");
        worker.SiteIndex=1;
        worker.Task=Work.DeliverFood;
        Check(FoodDelivery.Reserved(new List<Worker>{worker},1),"An incoming delivery owns its receiver");
    }
}
