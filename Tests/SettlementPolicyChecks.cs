using System;
using System.Collections.Generic;
using Hills;

static class SettlementPolicyChecks
{
    static void Check(bool ok,string rule)
    {
        if(!ok) throw new Exception(rule);
    }

    static void Construction()
    {
        var site=new Site { Kind=Kind.FamilyCottage,Planks=1,Progress=.5f };
        var first=new Worker { Task=Work.Out,SiteIndex=1,Cargo=Good.Plank };
        Check(!ConstructionWork.Deliver(site,first) && first.Task==Work.Back &&
            first.Cargo==Good.None && site.Planks==2,"Unload before requesting the final stone");
        var builder=new Worker { Task=Work.Out,SiteIndex=1,Cargo=Good.Stone };
        Check(ConstructionWork.Deliver(site,builder) && site.Stones==1 && builder.Cargo==Good.None,"Stage stone");
        Check(ConstructionWork.Duration(site,builder)==1800,"Build by hand");
        builder.BorrowedHammer=true;
        Check(ConstructionWork.Duration(site,builder)==600,"Borrowed hammer");
        builder.BorrowedHammer=false;
        builder.Slots[0]=new PackSlot { Tool=Gear.Hammer,Count=1 };
        builder.Equipped=0;
        Check(ConstructionWork.Duration(site,builder)==400,"Own hammer");
        builder.Slots[0].Iron=true;
        Check(ConstructionWork.Duration(site,builder)==300,"Iron hammer");
        builder.Practice[(int)Gear.Hammer]=Worker.Trained;
        Check(ConstructionWork.Duration(site,builder)==270,"Practice before settlement savings");
        ConstructionWork.Start(site,builder,99);
        Check(builder.BuildTicks==99 && builder.Timer==50 && builder.Task==Work.Processing,"Resume half");
        site.Progress=.999f;
        ConstructionWork.Start(site,builder,99);
        Check(builder.Timer==1,"Minimum one tick");
        var partner=new Worker { Task=Work.Processing,SiteIndex=1 };
        var carrier=new Worker { Task=Work.Out,SiteIndex=1,Cargo=Good.Stone };
        var other=new Worker { Task=Work.Processing,SiteIndex=2 };
        ConstructionWork.Release(new List<Worker>{builder,partner,carrier,other},1);
        Check(partner.Practice[(int)Gear.Hammer]==1 && partner.Task==Work.Back &&
            builder.Task==Work.Back && carrier.Task==Work.Back && carrier.Cargo==Good.Stone &&
            carrier.Practice[(int)Gear.Hammer]==0 && other.Task==Work.Processing,"Release only this crew");
    }

    public static void Run()
    {
        Construction();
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

        var site=new Site { Kind=Kind.Sawmill, Planks=3, Stones=1 };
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
