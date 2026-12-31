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
        var partner=new Worker { Face=1,Task=Work.Processing,SiteIndex=1 };
        var carrier=new Worker { Task=Work.Out,SiteIndex=1,Cargo=Good.Stone };
        var other=new Worker { Task=Work.Processing,SiteIndex=2 };
        ConstructionWork.Release(new List<Worker>{builder,partner,carrier,other},1,day:1);
        Check(partner.Practice[(int)Gear.Hammer]==2 && partner.Task==Work.Back &&
            builder.Task==Work.Back && carrier.Task==Work.Back && carrier.Cargo==Good.Stone &&
            carrier.Practice[(int)Gear.Hammer]==0 && other.Task==Work.Processing,"Release only this crew");
    }

    static void Lessons()
    {
        const int hammer=(int)Gear.Hammer;
        Worker Builder(int face,int skill)
        {
            var w=new Worker { Face=face,Task=Work.Processing,SiteIndex=1 };
            w.Practice[hammer]=skill;
            return w;
        }
        foreach(bool reverse in new[]{false,true})
        {
            var novice=Builder(0,0);
            var crew=new List<Worker>{Builder(3,3),novice,Builder(2,3)};
            if(reverse) crew.Reverse();
            ConstructionWork.Release(crew,1,day:1);
            Check(novice.BuildingTeacher==3 && novice.Practice[hammer]==2,"Stable first lesson");
            novice.Task=Work.Processing;
            novice.SiteIndex=1;
            ConstructionWork.Release(new List<Worker>{novice,Builder(1,3)},1,day:1);
            Check(novice.BuildingTeacher==3 && novice.Practice[hammer]==Worker.Trained &&
                novice.WorkTicks(Gear.Hammer,100)==90,"Keep first teacher and apply ordinary skill cap");
        }
        var elsewhere=Builder(2,3);
        elsewhere.SiteIndex=2;
        var walking=Builder(3,3);
        walking.Task=Work.Out;
        var learner=Builder(0,0);
        ConstructionWork.Release(new List<Worker>{elsewhere,walking,Builder(1,2),learner},1,day:1);
        Check(learner.Practice[hammer]==1 && learner.BuildingTeacher==0,"No remote or cascading lesson");
    }

    static void PublicStorage()
    {
        Site Store() => new Site { Complete=true, Floor=new[]{Furnishing.Chest,Furnishing.Store},
            Chests=new List<RoomChest>{new RoomChest(),new RoomChest{Cell=1}} };
        var first=Store();
        var last=Store();
        var sites=new List<Site>{first,last};
        var loose=new int[ProductionCatalog.GoodSlots];
        var supply=new HallSupply(loose,sites,new List<Worker>(),new List<Recovery>());
        var hidden=first.Chests[0].Slots;
        var early=first.Chests[1].Slots;
        var late=last.Chests[1].Slots;
        var grain=new PackSlot {Good=Good.Grain,Count=1};
        hidden[0]=grain;
        late[0]=grain;
        supply.Deposit(Good.Grain,grain.Limit);
        Check(supply.PublicSlots==2*Town.PackSize && late[0].Count==grain.Limit &&
            early[0].Count==1 && hidden[0].Count==1,"Fill later partial before earlier empty public slots");
        loose[(int)Good.Grain]=2;
        supply.Withdraw(Good.Grain,3);
        Check(loose[(int)Good.Grain]==0 && early[0].Empty && supply.Available(Good.Grain)==grain.Limit,
            "Withdraw overflow before public stock in site order");
        sites.RemoveAt(1);
        Check(supply.Available(Good.Grain)==0 && supply.SpaceFor(Good.Grain)==Town.PackSize*grain.Limit,
            "Live capacity excludes private and removed chests");

        var town=Town.NewValley();
        var hero=town.Workers[town.Player];
        hero.Slots[0]=new PackSlot {Good=Good.Grain,Count=2,Fresh=2};
        hero.Equipped=-1;
        Check(town.ChestAmount(true,0,true)==2,"Preview available room");
        int seeds=town.GrainSeeds;
        Array.Fill(hero.Chest,new PackSlot {Good=Good.Log,Count=10});
        Check(!town.TransferChest(true,0,true) && hero.Slots[0].Fresh==2 && hero.Slots[0].Count==2 &&
            hero.Chest[0].Good==Good.Log && town.GrainSeeds==seeds,"Recheck capacity at commit");
    }

    public static void Run()
    {
        PublicStorage();
        Construction();
        Lessons();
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

        var progress=new bool[StudyRules.Count];
        var studies=new StudyRules(progress);
        Check(!studies.Learned(Study.Milling) && !studies.Learned((Study)(-1)),"Locked by default");
        progress[(int)Study.Practice]=true;
        progress[(int)Study.Sawing]=true;
        Check(studies.Learned(Study.Sawing),"Permanent purchase");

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
        Check(new DeliveryClaims(new List<Worker>{worker}).FoodReceiverBusy(1),"An incoming delivery owns its receiver");
    }
}
