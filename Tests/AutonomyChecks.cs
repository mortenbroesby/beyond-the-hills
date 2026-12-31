using System;
using Hills;

static class AutonomyChecks
{
    static void Check(bool ok,string detail)
    {
        if(!ok) throw new Exception("Autonomy: "+detail);
    }

    static Town Founders(bool mayor,bool hero)
    {
        var t=Town.NewVillage(17,Difficulty.Normal,appointMayor:mayor);
        if(hero) Check(t.TakeControl(t.Player),"play Runa");
        t.Workers[0].Task=Work.Standby;
        t.Workers[1].Task=Work.Idle;
        return t;
    }

    static void Saw(bool mayor,bool hero,bool named)
    {
        var t=Founders(mayor,hero);
        t.RegisterSite(new Site {Kind=Kind.Sawmill,Complete=true,X=-6});
        t.Sites[1].Stores[(int)Good.Log]=1;
        t.RegisterSite(new Site {Kind=Kind.Woodcutter,Complete=true,Z=-6});
        if(named) Check(t.AssignHauler(1,1),"appoint hauler");
        t.Tick(.05f,busy:true);
        Check((t.Workers[1].SiteIndex==1)==!named,$"saw relief mayor={mayor} hero={hero} named={named} task={t.Workers[1].Task} status={t.Sites[1].Status}");
        Check(t.GuidingHero==hero && t.Planning==mayor && !t.HelpingVillage,"protect authority and Runa");
    }

    static Town Food(bool mayor,bool hero)
    {
        var t=Founders(mayor,hero);
        t.SetStock(Good.Bread,0);
        t.SetStock(Good.Grain,1);
        t.RegisterSite(new Site {Kind=Kind.Quarry,Complete=true,X=-5});
        t.RegisterSite(new Site {Kind=Kind.Windmill,Complete=true,Z=4});
        t.RegisterSite(new Site {Kind=Kind.Bakery,Complete=true,X=5});
        return t;
    }

    static void SuppliedMill(bool blocked)
    {
        var t=Food(false,true);
        var second=new Site {Kind=Kind.Windmill,Complete=true,X=blocked ? 15 : -5,Z=blocked ? 4 : -5};
        t.RegisterSite(second);
        second.Stores[(int)Good.Grain]=1;
        Check((t.TravelTime(t.HomeX,t.HomeZ,second.GateX,second.GateZ)<0)==blocked,"mill access");
        t.Tick(.05f,busy:true);
        Check(t.Workers[1].SiteIndex==(blocked ? 2 : 4) && t.Available(Good.Grain)==(blocked ? 0 : 1),
            "prefer staged grain only at a reachable mill");
    }

    static void InactiveExtraction()
    {
        foreach(var kind in new[]{Kind.Quarry,Kind.Woodcutter})
        foreach(bool paused in new[]{true,false})
        {
            var t=BreadRouteChecks.Chain(false);
            t.SetStock(Good.Grain,1);
            t.SetStock(Good.Stone,1);
            t.Trees.Clear();
            t.Sites.Insert(1,new Site {Kind=kind,X=-5,Complete=true,Suspended=paused,
                StockTarget=kind==Kind.Quarry && !paused ? 1 : 0});
            for(int i=1;i<t.Workers.Count;i++) t.Workers[i].Task=Work.Standby;
            t.Tick(.05f);
            Check(t.Workers[0].SiteIndex==2 && t.Workers[0].Task==Work.Harvest,
                $"inactive {kind} paused={paused} moved milling ahead of harvest: {t.Workers[0].Task} at {t.Workers[0].SiteIndex}");
        }
    }

    static void CheckOrders()
    {
        foreach(string rule in new[]{"quarry first","oven closed","mill closed","no grain","enough food","flour arriving"})
        {
            var t=Food(false,true);
            switch(rule)
            {
                case "quarry first": t.Prioritize(1); break;
                case "oven closed": t.Suspend(3); break;
                case "mill closed": t.Suspend(2); break;
                case "no grain": t.SetStock(Good.Grain,0); break;
                case "enough food": t.SetStock(Good.Bread,4); break;
                case "flour arriving":
                    t.Workers[0].Task=Work.Back;
                    t.Workers[0].Cargo=Good.Flour;
                    t.Workers[0].X=-4;
                    break;
            }
            t.Tick(.05f,busy:true);
            Check(t.Workers[1].SiteIndex==1,"respect "+rule);
        }
    }

    static void FollowGrain(bool hero)
    {
        var t=Food(false,hero);
        Check(t.SetFreeTime(true,3) && t.SetFreeTime(false,2),"personal recreation choice");
        t.Tick(.05f,busy:true);
        t=BreadRouteChecks.Copy(t);
        t.Tick(55,busy:true);
        Check(t.Available(Good.Bread)>0 && t.Available(Good.Grain)==0,
            $"grain reached supper after restore, bread={t.Available(Good.Bread)}, job={t.Workers[1].Status}, oven={t.Sites[3].Status}");
        Check(!t.Planning && t.Sites.Count==4 && t.FunTime==2 && t.SocialTime==3 && (!hero || !t.HelpingVillage) &&
            t.GuidingHero==hero,$"plan={t.Planning} sites={t.Sites.Count} fun={t.FunTime} social={t.SocialTime} helping={t.HelpingVillage} hero={t.GuidingHero}");
    }

    static void SupperDeadline()
    {
        var t=Food(false,true);
        t.DayTick=Town.SupperTick-1100;
        var ordered=BreadRouteChecks.Copy(t);
        ordered.Prioritize(1);
        t.Tick(55,busy:true);
        ordered.Tick(55,busy:true);
        Console.WriteLine($"Supper with one available worker: automatic {t.LastSupper}, quarry first {ordered.LastSupper}.");
        Check(t.LastSupper==2 && t.Sites[3].MadeToday>0 && ordered.LastSupper==0 &&
            ordered.Sites[1].MadeToday>0,"feed both founders unless the player selects quarry work");
    }

    static Town Materials(bool mayor,bool hero,bool stone=false)
    {
        var t=Founders(mayor,hero);
        t.Workers[0].Task=Work.Idle;
        t.Workers[1].Task=Work.Standby;
        t.SetStock(Good.Log,0);
        t.SetStock(Good.Plank,0);
        t.SetStock(Good.Stone,0);
        t.SetStock(Good.Bread,4);
        t.RegisterSite(new Site {Kind=stone ? Kind.Woodcutter : Kind.Quarry,X=-5,Complete=true});
        t.RegisterSite(new Site {Kind=stone ? Kind.Quarry : Kind.Woodcutter,Z=-6,Complete=true});
        return t;
    }

    static Town ColdVillage()
    {
        var t=Materials(false,true);
        t.Day=3*t.SeasonLength;
        t.HeatingTrial=true;
        t.RegisterSite(new Site {Kind=Kind.Cottage,X=5,Complete=true});
        t.FillHomes();
        return t;
    }

    static void MaterialLimits()
    {
        foreach(string rule in new[]{"off","covered","rack","crew","priority","paused","inbound"})
        {
            var t=ColdVillage();
            switch(rule)
            {
                case "off": t.HeatingTrial=false; break;
                case "covered": t.SetStock(Good.Log,t.HeatTarget); break;
                case "rack": t.Sites[2].Stores[(int)Good.Log]=1; break;
                case "crew": t.SetHaulers(0); break;
                case "priority": t.Prioritize(1); break;
                case "paused": t.Suspend(2); break;
                case "inbound":
                    t.SetStock(Good.Log,t.HeatTarget-1);
                    t.Workers[1].Task=Work.Back;
                    t.Workers[1].Cargo=Good.Log;
                    t.Workers[1].X=-4;
                    break;
            }
            t.Tick(.05f,busy:true);
            Check(t.Workers[0].SiteIndex==1,"no extra cutting for "+rule);
        }
        foreach(string rule in new[]{"paid","suspended","travelling","higher order","saw closed","priority"})
        {
            var t=Materials(false,false);
            t.SetStock(Good.Log,1);
            t.RegisterSite(new Site {Kind=Kind.Sawmill,X=5,Complete=true});
            t.RegisterSite(new Site {Kind=Kind.Cottage,Z=5});
            switch(rule)
            {
                case "paid": t.Sites[4].Planks=1; break;
                case "suspended": t.Suspend(4); break;
                case "travelling":
                    t.Workers[1].Task=Work.Out;
                    t.Workers[1].SiteIndex=4;
                    t.Workers[1].Cargo=Good.Plank;
                    break;
                case "higher order":
                    t.RegisterSite(new Site {Kind=Kind.Bakery,X=-5,Z=5,Planks=1,BuildPriority=1});
                    break;
                case "saw closed": t.Suspend(3); break;
                case "priority": t.Prioritize(1); break;
            }
            t.Tick(.05f,busy:true);
            Check(t.Workers[0].SiteIndex==1 && t.Available(Good.Log)==1,"no extra sawing for "+rule);
        }
        var mixed=Materials(false,false);
        mixed.SetStock(Good.Log,1);
        mixed.RegisterSite(new Site {Kind=Kind.Sawmill,X=5,Complete=true,Motor=true,Feeder=true});
        mixed.RegisterSite(new Site {Kind=Kind.Sawmill,Z=5,Complete=true});
        mixed.RegisterSite(new Site {Kind=Kind.Cottage,Z=5,X=-5});
        mixed.Tick(.05f,busy:true);
        Check(mixed.Workers[0].SiteIndex==4 && mixed.Workers[0].Cargo==Good.Log,
            "an empty feeder cannot hide a staffed mill able to collect a hall log");

        var winter=ColdVillage();
        winter.Workers[1].Task=Work.Idle;
        winter.Tick(.05f,busy:true);
        Check(winter.Available(Good.Log)==0 && winter.Workers[0].Task==Work.Chop,"no instant firewood");
        winter=BreadRouteChecks.Copy(winter);
        for(int i=0;i<90 && winter.Available(Good.Log)==0;i++) winter.Tick(1,busy:true);
        Check(winter.Available(Good.Log)>0,"deliver a real log after restore");
    }

    static void MaterialChoice(bool mayor,bool hero)
    {
        foreach(string need in new[]{"heat","cut","saw","stone"})
        {
            var t=Materials(mayor,hero,need=="stone");
            if(need=="heat")
            {
                t.Day=3*t.SeasonLength;
                t.HeatingTrial=true;
                t.RegisterSite(new Site {Kind=Kind.Cottage,X=5,Complete=true});
                t.FillHomes();
                Check(t.HeatTarget>0 && t.Haulers>0,"autumn reserve");
            }
            else
            {
                t.RegisterSite(new Site {Kind=Kind.Sawmill,X=5,Complete=true});
                if(need=="saw") t.SetStock(Good.Log,1);
                t.RegisterSite(new Site {Kind=Kind.Bakery,Z=5,Planks=need=="stone" ? 1 : 0});
            }
            t.Tick(.05f,busy:true);
            int expected=need=="saw" ? 3 : 2;
            var w=t.Workers[0];
            Check(w.Purpose==(need=="heat" ? WorkPurpose.Heat : WorkPurpose.Build),"explain "+need);
            Check(w.SiteIndex==expected && t.GuidingHero==hero && t.Planning==mayor,
                $"prepare {need} mayor={mayor} hero={hero} actual={w.SiteIndex} {w.Task} {t.Sites[expected].Status}");
        }
    }

    static Town WinterFood(bool mayor=false,bool hero=true)
    {
        var t=Food(mayor,hero);
        t.SetStock(Good.Bread,2);
        t.Day=3*t.SeasonLength;
        return t;
    }

    static void SeasonalWork()
    {
        foreach(bool quick in new[]{false,true})
        foreach(bool mayor in new[]{false,true})
        foreach(bool hero in new[]{false,true})
        foreach(bool autumn in new[]{true,false})
        foreach(bool after in new[]{false,true})
        {
            var t=WinterFood(mayor,hero);
            t.Day=1; // Select the calendar while still in its first year.
            t.ShortFirstYear=quick;
            t.Day=(autumn ? 3 : 4)*t.SeasonLength-2;
            t.DayTick=Town.SupperTick+(after ? 1 : -2);
            var view=t.WinterOutlook(true);
            bool boost=autumn ? after : !after;
            Check(t.LoavesShortForTwo()==0 && (view.Nights>0 && view.LoavesMissing>0)==boost,$"readiness boundary {t.Day} quick={quick} autumn={autumn} after={after}");
            t.Tick(.05f,busy:true);
            Check(t.Workers[1].Purpose==(boost ? WorkPurpose.Winter : WorkPurpose.None),"explain winter");
            Check(t.Workers[1].SiteIndex==(boost ? 2 : 1) && t.GuidingHero==hero && t.Planning==mayor,
                $"winter reserve quick={quick} mayor={mayor} hero={hero} autumn={autumn} after={after} job={t.Workers[1].SiteIndex}");
        }
    }

    static void WinterReserve()
    {
        foreach(string rule in new[]{"packed","mixed","priority","heating","spring","blocked cutter"})
        {
            var t=WinterFood();
            int expected=1;
            switch(rule)
            {
                case "packed": t.PackedSupper=true; break;
                case "mixed": t.Fish=1; t.Berries=1; break;
                case "priority": t.Prioritize(1); break;
                case "spring":
                    t.Day=4*t.SeasonLength;
                    t.SetStock(Good.Bread,1);
                    expected=2;
                    break;
                case "heating":
                case "blocked cutter":
                    t.Workers[0].Task=Work.Idle;
                    t.Workers[1].Task=Work.Standby;
                    t.RegisterSite(new Site {Kind=Kind.Cottage,X=-5,Z=5,Complete=true});
                    t.RegisterSite(new Site {Kind=Kind.Woodcutter,X=-5,Z=-5,Complete=true});
                    t.FillHomes();
                    t.HeatingTrial=true;
                    if(rule=="blocked cutter") t.Suspend(5);
                    expected=rule=="heating" ? 5 : 2;
                    break;
            }
            t.Tick(.05f,busy:true);
            int worker=t.HeatingTrial ? 0 : 1;
            Check(t.Workers[worker].SiteIndex==expected,$"seasonal limit {rule} actual {t.Workers[worker].SiteIndex}");
        }
        var village=WinterFood();
        village.Tick(1,busy:true);
        Check(village.Available(Good.Bread)==2 && village.Workers[1].SiteIndex==2,"third meal still needs work");
        village=BreadRouteChecks.Copy(village);
        for(int i=0;i<90 && village.Available(Good.Bread)==2;i++) village.Tick(1,busy:true);
        Check(village.Available(Good.Bread)>2 && village.WinterOutlook(true).LoavesMissing==0,
            "deliver winter bread after restore");
    }

    static Town BusyVillage(Kind workshop,bool mayor=false,bool hero=false)
    {
        var t=Town.NewValley(17,mode:Difficulty.Easy);
        if(!hero) t.ReleaseControl();
        t.SetPlanning(mayor);
        t.PackedSupper=false;
        foreach(var good in new[]{Good.Log,Good.Bread,Good.Plank,Good.Flour,Good.Grain}) t.SetStock(good,0);
        t.RegisterSite(new Site {Kind=Kind.Sawmill,Complete=true,X=-6});
        t.RegisterSite(new Site {Kind=Kind.Woodcutter,Complete=true,Z=-6});
        t.RegisterSite(new Site {Kind=Kind.Bakery,Complete=true,X=5});
        t.RegisterSite(new Site {Kind=Kind.Windmill,Complete=true,Z=5});
        t.RegisterSite(new Site {Kind=Kind.Cottage,X=-5,Z=5});
        var site=t.Sites.Find(s=>s.Kind==workshop);
        site.Stores[(int)ProductionCatalog.Batch(site.Output).Input]=1;
        var porter=t.HaulerAt(1);
        for(int i=0;i<t.Adults;i++)
            t.Workers[i].Task=t.Workers[i]==porter ? Work.Idle : Work.Standby;
        return t;
    }

    static void SpareHandLimits()
    {
        foreach(string rule in new[]{"named","appointment","suspended","no project","no shortage","empty","target","trip","staffed","full pantry"})
        {
            var t=BusyVillage(rule is "full pantry" or "target" ? Kind.Bakery : Kind.Sawmill);
            var porter=t.HaulerAt(1);
            int index=t.Workers.IndexOf(porter);
            switch(rule)
            {
                case "named": Check(t.AssignHauler(1,index),"name carrier"); break;
                case "appointment": Check(t.AssignHut(3,index),"name baker"); break;
                case "suspended": t.Suspend(1); break;
                case "no project": t.Suspend(5); break;
                case "no shortage": t.SetStock(Good.Plank,1); break;
                case "empty": t.Sites[1].Stores[(int)Good.Log]=0; t.SetStock(Good.Log,1); break;
                case "target": t.SetStock(Good.Bread,1); t.Sites[3].StockTarget=1; break;
                case "trip": t.Sites[2].Stores[(int)Good.Log]=5; break;
                case "staffed": t.Workers[0].Task=Work.Idle; break;
                case "full pantry": t.SetStock(Good.Bread,10); break;
            }
            t.Tick(.05f,busy:true);
            if(rule=="trip") Check(porter.Task==Work.FetchLog && porter.HaulTrip==1,"haul before relief");
            else if(rule=="suspended") Check(porter.SiteIndex!=1 && t.Sites[1].Logs==1,
                "closing the only mill releases hauling reserve but leaves its log alone");
            else Check(porter.Task==Work.Idle,"no temporary batch for "+rule+" actual="+porter.Task);
            if(rule=="staffed") Check(t.Workers[0].SiteIndex==1,"ordinary labour first");
        }

        foreach(var kind in new[]{Kind.Bakery,Kind.Windmill,Kind.Sawmill})
        foreach(bool ready in new[]{false,true})
        {
            var t=BusyVillage(kind);
            var active=new Site {Kind=kind,X=5,Z=5,Complete=true};
            t.RegisterSite(active);
            if(ready)
            {
                active.Ready=active.Output;
                active.ReadyCount=1;
            }
            else
            {
                var operatorAtWork=t.Workers[0];
                operatorAtWork.SiteIndex=t.Sites.Count-1;
                operatorAtWork.Task=Work.Processing;
                operatorAtWork.Timer=40;
                operatorAtWork.Product=active.Output;
                active.Stores[(int)ProductionCatalog.Batch(active.Output).Input]=1;
            }
            var porter=t.HaulerAt(1);
            t.Tick(.05f,busy:true);
            Check(porter.Task!=Work.Out,$"no duplicate batch {kind} ready={ready}");
        }

        var village=BusyVillage(Kind.Sawmill);
        village.Tick(1,busy:true);
        village=BreadRouteChecks.Copy(village);
        var helper=village.HaulerAt(1);
        Check(helper.Purpose==WorkPurpose.Help,"restore temporary work purpose");
        // Five logs allow a top-up even while the second board awaits pickup.
        village.Sites[2].Stores[(int)Good.Log]=5;
        for(int i=0;i<1200 && helper.HaulTrip==0;i++) village.Tick(.05f,busy:true);
        Check(village.Today.Goods[(int)Good.Plank].Made==2 && village.Available(Good.Plank)==1 &&
            village.Sites[1].Ready==Good.Plank && village.Sites[1].ReadyCount==1 &&
            helper.Purpose==WorkPurpose.None && helper.HaulTrip==1 && helper.Task==Work.FetchLog && helper.HaulSlot==0 && village.Haulers==1,
            $"one restored batch then haul again, {helper.Task} {helper.HaulTrip} planks={village.Available(Good.Plank)}");
    }

    static void SpareHands()
    {
        foreach(bool mayor in new[]{false,true})
        foreach(bool hero in new[]{false,true})
        foreach(var kind in new[]{Kind.Sawmill,Kind.Bakery,Kind.Windmill})
        {
            var t=BusyVillage(kind,mayor,hero);
            var porter=t.HaulerAt(1);
            t.Tick(.05f,busy:true);
            Check(porter.Purpose==WorkPurpose.Help,"explain temporary workshop relief");
            Check(porter.Task==Work.Out && porter.SiteIndex==t.Sites.FindIndex(s=>s.Kind==kind) &&
                porter.HaulTrip==0 && porter.Cargo==Good.None && t.Planning==mayor && t.GuidingHero==hero,
                $"free carrier helps {kind} mayor={mayor} hero={hero} actual={porter.Task} site={porter.SiteIndex}");
        }
    }

    static void ReserveChoices(bool mayor,bool hero)
    {
        foreach(string input in new[]{"grain","flour","at oven"})
        {
            var t=Food(mayor,hero);
            t.SetStock(Good.Bread,1);
            if(input=="flour") t.SetStock(Good.Flour,1);
            if(input=="at oven") t.Sites[3].Stores[(int)Good.Flour]=1;
            t.Tick(.05f,busy:true);
            var worker=t.Workers[1];
            var cargo=input=="grain" ? Good.Grain : input=="flour" ? Good.Flour : Good.None;
            Check(worker.SiteIndex==(input=="grain" ? 2 : 3) && worker.Cargo==cargo &&
                t.LoavesShortForTwo()==1 && t.GuidingHero==hero && t.Planning==mayor,
                $"advance only the missing step, input={input} mayor={mayor} hero={hero}");
        }
    }

    static void ReserveLimits()
    {
        foreach(string rule in new[]{"packed","mixed","target","closed","named","arriving","in oven"})
        {
            var t=Food(false,true);
            t.SetStock(Good.Bread,1);
            t.SetStock(Good.Flour,1);
            switch(rule)
            {
                case "packed": t.PackedSupper=true; break;
                case "mixed": t.Fish=1; t.Berries=1; break;
                case "target": t.Sites[3].StockTarget=1; break;
                case "closed": t.Suspend(3); break;
                case "named": Check(t.AssignHut(3,0),"appoint baker"); break;
                case "arriving":
                    t.Workers[0].Task=Work.Back;
                    t.Workers[0].Cargo=Good.Bread;
                    t.Workers[0].X=-4;
                    break;
                case "in oven":
                    t.Sites[3].Stores[(int)Good.Flour]=1;
                    t.RegisterSite(new Site {Kind=Kind.Bakery,X=-5,Z=-5,Complete=true});
                    t.Workers[0].Task=Work.Processing;
                    t.Workers[0].SiteIndex=4;
                    t.Workers[0].Product=Good.Bread;
                    t.Workers[0].Timer=40;
                    break;
            }
            Check(t.LoavesShortForTwo()==(rule is "packed" or "mixed" ? 0 : 1),"forecast "+rule);
            t.Tick(.05f,busy:true);
            Check(t.Workers[1].SiteIndex==1 && t.Available(Good.Flour)==1,"no extra boost for "+rule);
        }
    }

    static void FollowingSupper()
    {
        var t=Food(false,true);
        t.DayTick=Town.SupperTick-1100;
        t.SetStock(Good.Bread,1);
        Check(t.FullSuppers()==1 && t.LoavesShortForTwo()==1,"only tonight is covered");
        var ordered=BreadRouteChecks.Copy(t);
        ordered.Prioritize(1);
        t.Tick(1,busy:true);
        t=BreadRouteChecks.Copy(t);
        ordered.Tick(1,busy:true);
        foreach(var play in new[]{t,ordered})
        {
            play.Tick(54,busy:true);
            Check(play.LastSupper==2,"tonight stays covered");
            play.Suspend(3); // The oven is unavailable for the following day.
            play.Tick(Town.DaySeconds,busy:true);
        }
        Console.WriteLine($"Following supper after bakery closure: automatic {t.LastSupper}, quarry first {ordered.LastSupper}.");
        Check(t.LastSupper==2 && ordered.LastSupper<2,"use the earlier shift to protect the next day");
    }

    static void Grove(bool mayor)
    {
        var t=Founders(mayor,true);
        t.Trees.Clear();
        t.FirSeeds=1;
        t.RegisterSite(new Site {Kind=Kind.Quarry,Complete=true,X=-5});
        var lodge=new Site {Kind=Kind.Forester,Complete=true,X=5};
        t.RegisterSite(lodge);
        lodge.Grove.Add(new Woodland(5,4,WoodOrder.Fir));
        t.Tick(.05f,busy:true);
        Check(t.Workers[1].Task==Work.Replant,"renew marked grove, "+lodge.Status);
    }

    static void BerryGoal(bool mayor,bool welcome)
    {
        var t=Town.InhabitedVillage(9,Difficulty.Normal,mayor);
        Check(t.SetBedGoal(welcome ? 12 : 0),"choose admission goal");
        t.Berries=t.Villagers;
        var picker=t.Workers[1];
        var hut=new Site {Kind=Kind.Forager,X=-5,Z=-1,Complete=true,HutFace=picker.Face};
        hut.Patches.Add(new BerryPatch {X=-6,Z=1,Age=BerryPatch.Ripen});
        t.RegisterSite(hut);
        picker.SiteIndex=t.Sites.Count-1;
        picker.Task=Work.Forage;
        picker.X=picker.PickupX=hut.GateX;
        picker.Z=picker.PickupZ=hut.GateZ;
        picker.Timer=1;
        t.Tick(.05f,busy:true);
        Check((picker.PickupX==-6 && picker.PickupZ==1)==welcome && t.Berries==t.Villagers,
            "collect for expected neighbours without granting unpicked berries");
    }

    public static void Run()
    {
        SupperDeadline();
        FollowingSupper();
        ReserveLimits();
        SpareHands();
        SpareHandLimits();
        SeasonalWork();
        WinterReserve();
        MaterialLimits();
        SuppliedMill(false);
        SuppliedMill(true);
        InactiveExtraction();
        CheckOrders();
        FollowGrain(false);
        FollowGrain(true);
        Grove(true);
        Grove(false);
        foreach(bool mayor in new[]{true,false})
        {
            BerryGoal(mayor,true);
            BerryGoal(mayor,false);
        }
        foreach(bool mayor in new[]{true,false})
        foreach(bool hero in new[]{false,true})
        {
            MaterialChoice(mayor,hero);
            ReserveChoices(mayor,hero);
            Saw(mayor,hero,false);
            Saw(mayor,hero,true);
            var t=Food(mayor,hero);
            t.Tick(.05f,busy:true);
            Check(t.Workers[1].SiteIndex==2 && t.Workers[1].Cargo==Good.Grain,
                $"mill before routine quarry mayor={mayor} hero={hero} job={t.Workers[1].SiteIndex} oven={t.Sites[3].Status}");
        }
        Console.WriteLine("Passed independent founder relief, supper, grove renewal and admission reserves.");
    }
}
