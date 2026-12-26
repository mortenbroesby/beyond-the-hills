using System;
using System.Linq;
using System.Text.Json;
using Hills;

static class WinterChecks
{
    static (Town town,int full,int missed) Expand(int seed,Valley map,bool mayor,bool interrupt)
    {
        var t=Town.NewValley(seed,map,Difficulty.Normal);
        t.DayTick=Town.DaySeconds*20/4;
        t.SetPlanning(mayor);
        t.ReleaseControl();
        if(!mayor) Check(t.FoundHall(),"Found hall");
        int full=0,missed=0;
        bool reviewed=false;
        while(t.Day<42)
        {
            if(t.HallReady)
            {
                if(!t.SquareOpen && GrowthChecks.PlaceSquare(t)) Check(t.SetBedGoal(32),"Target 32");
                t.HeatingTrial=true;
                if(t.DayTick<Town.SupperTick) t.WelcomeVisitor(false);
                if(!mayor) GrowthChecks.Build(t);
            }
            if(!reviewed && mayor && t.Beds>=8 && t.NextOrder() is {Ready:true,Project:Kind.Cottage} order)
            {
                var restored=Copy(t);
                Check(restored.NextOrder()==order && t.NextOrder()==order,"Reproducible expansion site");
                reviewed=true;
            }
            if(full==0 && t.Villagers==32) full=t.Day;
            if(interrupt && t.CurrentSeason==Season.Autumn && t.Villagers==32 && t.Haulers>0)
                Check(t.SetHaulers(0),"Stop deliveries");
            t.Tick(10);
            if(t.DayTick==Town.SupperTick) missed+=t.LastDiners-t.LastSupper;
        }
        Check(!mayor || reviewed,"Reviewed a real expansion order");
        return (t,full,missed);
    }

    public static void SpaceTrial()
    {
        var t=Town.SpaceValley();
        var hidden=Copy(t);
        Array.Clear(hidden.Discovered);
        Check(hidden.GrowthSpace()==HousingSpace.Explore,"No crossing on unexplored water");
        Check(t.ValidHomes() && t.ValidSquare() && t.ValidEconomy() && t.GrowthSpace()==HousingSpace.Bridge,"Stalled trial");
        Check(t.BuildBridge(t.SuggestBridge()),"Confirm crossing");
        t=Copy(t);
        int elapsed=0;
        while(elapsed<240 && t.Beds==20) { t.Tick(1); elapsed++; }
        Console.WriteLine($"Space trial reached {t.Beds} beds after {elapsed} simulation seconds");
        Check(t.Bridges.Count==1 && t.Beds>20 && t.Villagers==20,"Real expansion without automatic invitations");
        t.SetStock(Good.Bread,20);
        var oven=t.Sites.Single(s=>s.Kind==Kind.Bakery);
        int i=t.Sites.IndexOf(oven);
        Check(t.VisitorLoafGap==1 && t.VisitorBakery() is { } one && one.Site==i && one.Target==20 && one.Needed==21 && one.Flour==1 && one.Low && oven.StockTarget==0,"Auto target");
        foreach(int target in new[]{0,32})
        {
            var a=Town.GuestValley();
            Check(a.ValidHomes() && a.ValidSquare() && a.ValidEconomy() && a.Beds==30 && a.Villagers==28,"Guest trial");
            var bakery=a.Sites.Single(s=>s.Kind==Kind.Bakery);
            Check(a.VisitorBakery() is { } order && order.Low && order.Needed==29 && order.Flour==5,"Five batches for nine loaves");
            bakery.StockTarget=target;
            Check(a.VisitorBakery()?.Low==(target==0) && a.VisitorLoafGap==9,"Order alone feeds nobody");
            var replay=Copy(a);
            for(int second=0;second<Town.DaySeconds && a.Day==20;second++) { a.Tick(1); replay.Tick(1); }
            Check(a.Day==21 && a.LastSupper==28 && a.VisitorWaiting==(target==32) && a.Villagers==28,"Compare before inviting");
            Console.WriteLine($"Target {target} baked {a.Yesterday.Baked}, fed {a.LastSupper}, bread {a.Available(Good.Bread)}, waiting {a.VisitorWaiting}");

            Check(JsonSerializer.Serialize(a,Fields)==JsonSerializer.Serialize(replay,Fields),"Trial dawn replay");
        }
        t.Priority=i;
        Check(t.VisitorBakery() is { Low:false, Target:null },"Unlimited oven");
        oven.StockTarget=16;
        Check(t.VisitorBakery()?.Target==16,"Explicit limit overrides priority");
        oven.Suspended=true;
        Check(t.VisitorBakery()==null,"Suspended oven");
        oven.Suspended=false;
        t.Sites.Add(new Site {Kind=Kind.Bakery,Complete=true,StockTarget=32});
        Check(t.VisitorBakery() is { } secondOven && !secondOven.Low && secondOven.Site==t.Sites.Count-1,"Another oven covers the target");
    }

    static void WelcomeAfterBridge(Town checkpoint)
    {
        foreach(int target in new[]{0,32})
        {
            var t=Copy(checkpoint);
            var oven=t.Sites.Single(s=>s.Kind==Kind.Bakery);
            Check(t.VisitorBakery()?.Site==t.Sites.IndexOf(oven),"Find limiting oven");
            if(target>0) oven.StockTarget=target;
            Check(t.VisitorBakery()?.Low==(target==0),"Review only low targets");
            var replay=Copy(t);
            int missed=0,full=0;
            while(t.Day<85)
            {
                if(t.Day==70)
                {
                    if(replay.DayTick<Town.SupperTick) replay.WelcomeVisitor(false);
                    replay.Tick(1);
                }
                if(t.DayTick<Town.SupperTick) t.WelcomeVisitor(false);
                if(full==0 && t.Villagers==32) full=t.Day;
                t.Tick(1);
                if(t.Day==71 && t.DayTick==0)
                    Check(JsonSerializer.Serialize(t,Fields)==JsonSerializer.Serialize(replay,Fields) &&
                        t.VisitorWaiting==(target>0),"Dawn replay and invitation");
                if(t.DayTick==Town.SupperTick) missed+=t.LastDiners-t.LastSupper;
            }
            Check(missed==0 && (target==0 ? t.Villagers==checkpoint.Villagers : full>0 && full<=75),"Growth with secure meals");
            Console.WriteLine($"Seed {t.LayoutSeed} target {target} residents {t.Villagers} full {full} missed {missed}");
        }
    }

    public static void CottageSpace(bool welcome=false)
    {
        foreach(int seed in new[]{7,17})
        {
            var (t,_,_)=Expand(seed,Valley.Crown,true,false);
            Console.WriteLine($"{seed} day {t.Day} {t.Villagers}/{t.Beds} {t.NextOrder().Detail}");
            for(int f=0;f<4;f++)
            {
                int clear=0;
                for(int z=-33;z<=33;z++)
                    for(int x=-33;x<=33;x++)
                        if(t.CanPlace(Kind.Cottage,x,z,f)) clear++;
                Check(clear==0,"No quick rotation on day 42");
            }
            Check(t.GrowthSpace()==HousingSpace.Bridge,"Preview even when waiting for a worker");
            if(t.BridgeIssue(t.CrossingZ)!=null) Check(!t.BuildBridge(t.CrossingZ),"Respect unavailable crew");
            for(int i=0;i<120 && t.BridgeIssue(t.CrossingZ)!=null;i++) t.Tick(1);
            var state=JsonSerializer.Serialize(t,Fields);
            Check(t.GrowthSpace()==HousingSpace.Bridge && t.SuggestBridge()==t.CrossingZ &&
                JsonSerializer.Serialize(t,Fields)==state,"Preview only");
            var changed=Copy(t);
            changed.SetBedGoal(0);
            Check(changed.GrowthSpace()==HousingSpace.None,"Clear goal");
            changed.SetBedGoal(32);
            changed.SetStock(Good.Bread,0);
            Check(changed.GrowthSpace()==HousingSpace.None,"Food takes priority");
            changed=Copy(t);
            changed.SetPlanning(false);
            Check(changed.GrowthSpace()==HousingSpace.None,"Manual placement");
            foreach(string route in new[]{"wait","bridge","scout"})
            {
                if(welcome && route!="bridge") continue;
                var a=Copy(t);
                if(route!="wait")
                {
                    int stock=a.Available(Good.Plank);
                    Check(a.BuildBridge(a.SuggestBridge()) && a.Available(Good.Plank)==stock-1 &&
                        a.GrowthSpace()!=HousingSpace.Bridge,"Order one crossing");
                    for(int i=0;i<100 && a.Bridges.Count==0;i++) a.Tick(1);
                    Check(a.Bridges.Count==1 && a.GrowthSpace()!=HousingSpace.Bridge,"Finish crossing");
                }
                if(route=="scout")
                {
                    Check(a.TakeControl(a.Adventurer),"Guide Runa");
                    foreach(var (x,z) in new[]{(13,11),(13,-5)})
                    {
                        Check(a.MoveTo(x,z)=="","Walk to far bank");
                        for(int i=0;i<100 && a.HasTarget;i++) a.Tick(1);
                        var w=a.Workers[a.Adventurer];
                        Check(w.X==x && w.Z==z,"Reach far bank");
                    }
                    a.ReleaseControl();
                }
                Check(a.Day==42 && a.DayTick<Town.SupperTick,"Start before supper");
                int missed=0;
                while(a.Day<70)
                {
                    if(a.DayTick<Town.SupperTick) a.WelcomeVisitor(false);
                    a.Tick(1);
                    if(a.DayTick==Town.SupperTick) missed+=a.LastDiners-a.LastSupper;
                }
                var hall=a.Sites[0];
                Check(a.Sites.Skip(1).All(s=>a.TravelTime(hall.GateX,hall.GateZ,s.GateX,s.GateZ)>=0),"Keep doors open");
                Check(missed==0 && a.ValidSquare() && a.ValidHomes(),"Sustainable expansion");
                Check(route=="wait" ? a.Beds==20 : a.Beds==32 && a.Villagers>20,"Crossing unlocks more homes");
                if(welcome) WelcomeAfterBridge(a);
                Console.WriteLine($"Route {route} {a.Villagers}/{a.Beds} missed {missed} {a.NextOrder().Detail}");
            }
        }
    }

    public static void ShelterGrowth()
    {
        foreach(var map in Enum.GetValues<Valley>())
        foreach(int seed in new[]{7,17})
        {
            var (t,full,missed)=Expand(seed,map,true,false);
            var hall=t.Sites[0];
            int blocked=t.Sites.Skip(1).Count(s=>t.TravelTime(hall.GateX,hall.GateZ,s.GateX,s.GateZ)<0);
            int sheltered=t.Sites.Count(s=>s.HomeBeds>0 && s.Occupants>0 && t.Sheltered(s.X,s.Z));
            Console.WriteLine($"{map} {seed} people {t.Villagers}/{t.Beds} full {full} sheltered {sheltered} logs {t.HeatDemand} missed {missed} blocked {blocked}");
            if(full==0) Console.WriteLine($"Day {t.Day} {t.NextOrder().Detail} planks {t.Available(Good.Plank)} bread {t.Available(Good.Bread)}");
            int baseline=map==Valley.Crown ? (seed==7 ? 18 : 20) : 32;
            Check(t.Beds>=baseline && t.Villagers>=baseline && missed==0,"Preserve beds and fed population");
            Check(blocked==0 && t.ValidHomes() && t.ValidSquare() && !t.StressTest,"Ordinary growth and access");
        }
    }

    public static void FullVillage()
    {
        foreach(bool mayor in new[]{false,true})
        {
            var (t,_,_)=Expand(7,Valley.Meadow,mayor,true);
            int sheltered=t.Sites.Count(s=>s.HomeBeds>0 && s.Occupants>0 && t.Sheltered(s.X,s.Z));
            Console.WriteLine($"Mayor {mayor} sheltered {sheltered} furnished {t.FurnishedHomes} day {t.Day} {t.Villagers}/{t.Beds} logs {t.Available(Good.Log)}/{t.HeatTarget} {t.FirewoodStatus}");
            Check(sheltered>=8,"Shelter at least half the homes in the Meadow example");
            Check(t.Villagers==32 && t.ValidHomes() && t.ValidSquare() && !t.StressTest,"Full autumn settlement");
            Check(t.Haulers==0 && t.FirewoodStatus==(mayor ? Firewood.PlanCrew : Firewood.Crew),"Autumn staffing option");
            foreach(bool repair in new[]{false,true})
            {
                var village=Copy(t);
                if(repair) Check(village.RestoreFirewoodCrew(),"Resume delivery");
                var replay=Copy(village);
                int nights=0,demand=0,used=0,cold=0,meals=0;
                while(village.Year==1)
                {
                    village.Tick(10);
                    replay.Tick(10);
                    if(village.CurrentSeason!=Season.Winter || village.DayTick!=Town.SupperTick) continue;
                    Check(village.LastDiners==32 && village.LastHeatNeed>0,"Full winter demand");
                    nights++;
                    demand+=village.LastHeatNeed;
                    used+=village.LastHeatUsed;
                    meals+=village.LastSupper;
                    if(village.ColdWork) cold++;
                }
                Console.WriteLine($"Repair {repair} fires {used}/{demand} cold {cold} meals {meals}/{32*nights} people {village.Villagers}");
                Check(JsonSerializer.Serialize(village,Fields)==JsonSerializer.Serialize(replay,Fields),"Winter replay");
                Check(village.CurrentSeason==Season.Spring && nights==Town.SeasonDays && demand>0 && village.Villagers==32 && (repair ? used==demand && cold==0 && meals==32*nights : cold>0),"Sustain through thaw");
            }
        }
    }

    public static void Growth()
    {
        foreach(bool trial in new[]{true,false})
        {
            var t=Town.NewValley(7,Valley.Meadow,Difficulty.Normal);
            t.ShortFirstYear=trial;
            t.DayTick=Town.DaySeconds*20/4;
            t.SetPlanning(false);
            t.ReleaseControl();
            if(!t.HallReady) t.FoundHall();
            while(t.CurrentSeason!=Season.Autumn)
            {
                if(t.HallReady)
                {
                    if(!t.SquareOpen) GrowthChecks.PlaceSquare(t);
                    t.HeatingTrial=true;
                    t.WelcomeVisitor(false);
                    GrowthChecks.Build(t,16);
                }
                t.Tick(10);
            }
            Check(t.Villagers==16 && t.SetHaulers(0),"Autumn settlement");
            while(t.DaysToChange>1) t.Tick(10);
            Console.WriteLine($"Day {t.Day}, {t.Villagers} people, heat {t.Available(Good.Log)}/{t.HeatTarget}, {t.FirewoodStatus}");
            foreach(bool repair in new[]{false,true})
            {
                var village=Copy(t);
                int demand=0,used=0,cold=0,missed=0;
                if(repair) Check(village.RestoreFirewoodCrew(),"Resume delivery");
                while(village.Year==1)
                {
                    village.Tick(10);
                    if(village.CurrentSeason!=Season.Winter || village.DayTick!=Town.SupperTick) continue;
                    demand+=village.LastHeatNeed;
                    used+=village.LastHeatUsed;
                    missed+=village.LastDiners-village.LastSupper;
                    if(village.ColdWork) cold++;
                }
                Console.WriteLine($"Repair {repair} fires {used}/{demand} cold {cold} missed {missed} people {village.Villagers}");
                Check(demand>0 && missed==0 && village.Villagers==16 && (repair ? used==demand && cold==0 : cold>0),"Intervention changes winter");
            }
        }
    }

    static void Deliveries()
    {
        foreach(bool trial in new[]{true,false})
        {
            var t=Autumn(Difficulty.Normal);
            t.ShortFirstYear=trial;
            t.Day=trial ? 21 : 42;
            t.HeatingTrial=true;
            Check(t.WinterOutlook(true).Nights==2 && t.WinterOutlook().Nights==t.SeasonLength,"First two fires");
            t.DayTick=Town.SupperTick;
            Check(t.WinterOutlook(true).Nights==3,"Exclude autumn supper");
            t.DayTick=1200;
            t.SetHaulers(0);
            var full=Copy(t);
            full.SetStock(Good.Bread,full.Available(Good.Bread)+full.SpaceFor(Good.Bread));
            Check(full.FirewoodStatus==Firewood.Space && !full.RestoreFirewoodCrew(),"Full stores");
            t.Sites[5].Suspended=true;
            Check(t.FirewoodStatus==Firewood.Source && !t.RestoreFirewoodCrew(),"No active rack");
            var prepared=Copy(t);
            prepared.SetStock(Good.Log,prepared.HeatTarget);
            Check(!prepared.RestoreFirewoodCrew(),"Do not promise a suspended rack");
            prepared.Sites[5].Suspended=false;
            Check(prepared.RestoreFirewoodCrew() && prepared.Available(Good.Log)==6 &&
                prepared.Haulers==1 && !prepared.RestoreFirewoodCrew(),"Staff before first fire");
            prepared.SetHaulers(0);
            prepared.Day=trial ? 26 : 54;
            Check(!prepared.RestoreFirewoodCrew(),"Three fires left and covered");
            prepared.SetStock(Good.Log,4);
            prepared.DayTick=Town.SupperTick;
            Check(!prepared.RestoreFirewoodCrew(),"Already served tonight");
            prepared.HeatingTrial=false;
            Check(!prepared.RestoreFirewoodCrew(),"Heating off");
            t.Sites[5].Suspended=false;
            Check(t.FirewoodStatus==Firewood.Crew && t.RestoreFirewoodCrew() && !t.RestoreFirewoodCrew() &&
                t.Haulers==1 && t.Available(Good.Log)==0,"Explicit crew change only");
            t.SetStock(Good.Log,5);
            t.Tick(1);
            Check(t.FirewoodStatus==Firewood.Inbound && t.Available(Good.Log)==5,"Claim is not stored");
            t.Tick(90);
            Check(t.FirewoodStatus==Firewood.Covered && t.Available(Good.Log)==6,"Delivered reserve");
        }
    }

    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }
    static readonly JsonSerializerOptions Fields=new(){IncludeFields=true,IgnoreReadOnlyProperties=true};
    static Town Copy(Town t) => JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,Fields),Fields);
    static Town Autumn(Difficulty mode)
    {
        var t=Town.NewValley(mode:mode);
        t.SetPlanning(false);
        t.ReleaseControl();
        t.Trees.Clear();
        t.Sites[0].Complete=true;
        t.Sites[0].Suspended=false;
        t.Sites[0].Furnish();
        Check(GrowthChecks.PlaceSquare(t),"Finished hall");
        foreach(var (x,z) in new[]{(-5,-5),(0,-5),(5,-5),(-5,0)})
            t.Sites.Add(new Site{Kind=Kind.Cottage,X=x,Z=z,Complete=true});
        t.FillHomes();
        t.Day=42;
        t.DayTick=1200;
        t.SetStock(Good.Log,0);
        t.SetStock(Good.Bread,16);
        t.SetHaulers(1);
        var rack=new Site{Kind=Kind.Woodcutter,X=5,Z=0,Complete=true,Forester=false};
        rack.Stores[(int)Good.Log]=8;
        t.Sites.Add(rack);
        return t;
    }
    static void Supper(Town t,int day)
    {
        t.Day=day;
        t.DayTick=Town.SupperTick-1;
        t.Tick(.05f);
    }
    static void Calendar()
    {
        foreach(bool trial in new[]{false,true})
        {
            var t=Town.NewValley(7,mode:Difficulty.Easy);
            t.ShortFirstYear=trial;
            t.SetStock(Good.Bread,0);
            t.HeatingTrial=true;
            int first=trial ? 7 : 14;
            var near=t.WinterOutlook(true);
            Check(near.Suppers==3 && near.Fed==1 && near.LoavesMissing==8 && near.Nights==0,
                "Show three suppers with the packed meal");
            Check(t.WinterOutlook().Suppers==4*first,"Year outlook");
            for(int year=1;year<=2;year++)
            {
                int length=year==1 ? first : 14;
                foreach(var season in Enum.GetValues<Season>())
                {
                    for(int i=1;i<=length;i++)
                    {
                        Check(t.Year==year && t.CurrentSeason==season && t.SeasonLength==length &&
                            t.SeasonDay==i && t.DaysToChange==length-i+1,"Season boundary");
                        int nights=season==Season.Winter ? length-i+1 : length;
                        Check(t.WinterOutlook().Nights==nights,"Nights through spring");
                        if(season==Season.Winter)
                            Check(t.CropSeconds(30)==40,"Short winter growth");
                        if(i==length && season==Season.Autumn)
                        {
                            t.DayTick=Town.SupperTick;
                            Check(t.WinterOutlook().Suppers==length,"Last autumn supper served");
                            t=Copy(t);
                            t.DayTick=0;
                        }
                        var weather=t.WeatherTomorrow;
                        int sunrise=t.TomorrowSunriseHour;
                        t.Day++;
                        Check(t.WeatherToday==weather && t.SunriseHour==sunrise,"Forecast through thaw");
                    }
                }
            }
            Check(t.Year==3 && t.CurrentSeason==Season.Spring && t.SeasonLength==14,"Third year");
        }
    }

    public static void Pacing()
    {
        foreach(var map in new[]{Valley.Meadow,Valley.Pine})
        foreach(var mode in Enum.GetValues<Difficulty>())
        foreach(bool trial in new[]{false,true})
        {
            var t=Town.NewValley(7,map,mode);
            t.ShortFirstYear=trial;
            t.DayTick=Town.DaySeconds*20/4;
            t.SetPlanning(true);
            t.ReleaseControl();
            int missed=0, early=0, winter=0, cold=0, used=0, need=0, hall=0;
            while(t.Year==1)
            {
                if(t.HallReady && !t.HeatingTrial)
                {
                    hall=t.Day;
                    t.HeatingTrial=true;
                }
                t.Tick(10);
                if(t.DayTick!=Town.SupperTick) continue;
                int gap=t.LastDiners-t.LastSupper;
                missed+=gap;
                if(t.Day<=7) early+=gap;
                if(t.CurrentSeason!=Season.Winter) continue;
                winter+=gap;
                if(t.LastHeatUsed<t.LastHeatNeed) cold++;
                used+=t.LastHeatUsed;
                need+=t.LastHeatNeed;
            }
            Console.WriteLine($"{map} {mode} {(trial?7:14)} hall {hall} missed {missed} first7 {early} winter {winter} heat {used}/{need} cold {cold} thaw {t.Day} people {t.Villagers} beds {t.Beds} bread {t.Available(Good.Bread)}");
            Check(t.Day==(trial?29:57) && t.CurrentSeason==Season.Spring && !t.ColdWork,"Pacing trial reached thaw");
        }
    }

    static void Outlook()
    {
        var t=Autumn(Difficulty.Normal);
        t.Day=29;
        t.HeatingTrial=true;
        t.PackedSupper=true;
        t.SetStock(Good.Log,5);
        t.SetStock(Good.Bread,60);
        t.Sites.Add(new Site{Kind=Kind.Farm,Complete=true,Field=FieldOrderChecks.Prepared(3,3),Beds=new[]{1,Site.Ripe}});
        var before=JsonSerializer.Serialize(t,Fields);
        var plan=t.WinterOutlook();
        Check(plan.Suppers==28 && plan.Fed==16 && t.FullSuppers()==14 &&
            plan.Nights==14 && plan.Warm==2 && plan.LoavesMissing==48 && plan.LogsMissing==23 && plan.GrainEstimate==2 &&
            JsonSerializer.Serialize(t,Fields)==before,"Autumn horizon and unclaimed harvest");
        t.DayTick=Town.SupperTick;
        Check(t.WinterOutlook().Suppers==27 && t.WinterOutlook().Nights==14,"Autumn supper complete");
        t.Day=56;
        t.DayTick=Town.SupperTick-1;
        t.PackedSupper=false;
        t.SetStock(Good.Bread,3);
        t.SetStock(Good.Log,1);
        t.Fish=1;
        plan=t.WinterOutlook();
        Check(plan.Suppers==1 && plan.Fed==0 && plan.Nights==1 && plan.Warm==0 && plan.LoavesMissing==1 && plan.LogsMissing==1,
            "One missing portion and one missing log");
        t.Fish++;
        t.SetStock(Good.Log,2);
        Check(t.WinterOutlook().Fed==1 && t.WinterOutlook().Warm==1,"Same serving order as supper");
        t.Tick(.05f);
        plan=t.WinterOutlook();
        Check(plan.Suppers==0 && plan.Fed==0 && plan.Nights==0 && plan.Warm==0 && plan.LoavesMissing==0 && plan.LogsMissing==0 &&
            t.LastHeatUsed==2 && t.LastSupper==8,"No phantom supper at thaw");
        t.Day=57;
        t.DayTick=0;
        t.HeatingTrial=false;
        plan=t.WinterOutlook();
        Check(plan.Suppers==56 && plan.Nights==14 && plan.LogsMissing==0,"Next year and trial off");
    }

    public static void Run()
    {
        SpaceTrial();
        Calendar();
        Deliveries();
        var prepared=Town.WinterValley();
        Check(prepared.ValidBridges(),"Winter yard clears the crossing");
        var gap=prepared.WinterOutlook(true);
        Check(gap.Fed==3 && gap.LogsMissing==2*prepared.HeatDemand && gap.LogsMissing>0 &&
            prepared.FirewoodStatus==Firewood.Crew,"Autumn warning");
        var warm=Copy(prepared);
        Check(warm.RestoreFirewoodCrew(),"Restore shared hauler");
        warm.Tick(90);
        Check(warm.WinterOutlook(true).LogsMissing==0,"Warning clears after delivery");
        foreach(var play in new[]{prepared,warm})
        {
            while(play.Day==42 || play.DayTick<Town.SupperTick) play.Tick(.05f);
            Check(play.Day==43 && play.ColdWork==(play==prepared) && play.LastSupper==8,"First winter supper");
        }
        Outlook();
        var mill=Autumn(Difficulty.Normal);
        mill.SetStock(Good.Plank,0);
        mill.Sites.Add(new Site{Kind=Kind.Sawmill,X=5,Z=5,Complete=true});
        mill.Sites[5].Stores[(int)Good.Log]=3;
        var reserve=Copy(mill);
        reserve.HeatingTrial=true;
        mill.Tick(90);
        reserve.Tick(90);
        Check(mill.Available(Good.Plank)==6 && reserve.Available(Good.Plank)==0 &&
            reserve.Available(Good.Log)==3,"Heating takes priority over milling");
        reserve.HeatingTrial=false;
        reserve.Tick(18);
        Check(reserve.Available(Good.Plank)>0,"Releasing the reserve restarts milling");
        var a=Autumn(Difficulty.Normal);
        a.SetStock(Good.Log,6);
        Supper(a,43);
        Check(a.Available(Good.Log)==6 && !a.ColdWork && a.LastHeatNeed==0,"Winter trial off");
        a.HeatingTrial=true;
        Check(a.HeatDemand==2 && a.HeatTarget==6 && !a.HasFuel(Kind.Kiln),"Protect heating");
        a.Sites[^1].Stores[(int)Good.Log]=0; // No spare rack fuel. Only protected hall logs remain.
        a.SetStock(Good.Copper,2);
        Check(a.OrderBench(HandBatch.Ingot),"Order winter smelt");
        a.Tick(6);
        Check(a.CancelBench() && a.Available(Good.Log)==6 && a.Available(Good.Copper)==2,"Bench protects heating");
        a.Sites[^1].Stores[(int)Good.Log]=8;
        foreach(var s in a.Sites.Where(s=>s.HomeBeds>0)) s.Furnished=true;
        Check(a.HeatDemand==1 && a.HeatTarget==3 && a.HasFuel(Kind.Kiln),"Insulation frees surplus");
        Supper(a,44);
        Check(a.Available(Good.Log)==5 && a.LastHeatUsed==1 && a.Flow(0,Good.Log).Used==1 && !a.ColdWork,"Charge once");
        foreach(var mode in Enum.GetValues<Difficulty>())
        {
            var t=Autumn(mode);
            t.HeatingTrial=true;
            var cold=Copy(t);
            cold.SetHaulers(0);
            t.Tick(1);
            Check(t.Workers.Any(w=>w.Task==Work.FetchHall) && t.ValidTrades() && t.ValidHauling(),"Fetch without a post");
            var replay=Copy(t);
            t.Tick(90);
            replay.Tick(90);
            cold.Tick(91);
            Check(t.Available(Good.Log)==6 && t.Sites[5].Logs==2 && cold.Available(Good.Log)==0 &&
                JsonSerializer.Serialize(t,Fields)==JsonSerializer.Serialize(replay,Fields),"Reserve and replay");
            Supper(t,43);
            Supper(cold,43);
            Check(!t.ColdWork && t.LastHeatUsed==2 && t.Available(Good.Log)==4 &&
                cold.LastHeatNeed==2 && cold.LastHeatUsed==0 && cold.ColdWork==(mode!=Difficulty.Easy),"Cold comparison");
            cold=Copy(cold);
            Check(cold.LastHeatNeed==2 && cold.HeatingTrial,"Restored shortage");
            cold.SetStock(Good.Log,2);
            Supper(cold,44);
            Check(!cold.ColdWork && cold.Available(Good.Log)==0 && cold.LastHeatUsed==2,"Reheat");
            cold.Day=56;
            cold.DayTick=0;
            Check(cold.HeatTarget==2,"Last night only");
            Supper(cold,56);
            Check(cold.HeatTarget==0,"Release for spring");
            cold.DayTick=Town.DaySeconds*20-1;
            cold.Tick(.05f);
            Check(!cold.ColdWork && cold.LastHeatNeed==0,"Spring thaw");
        }
        Console.WriteLine("Passed winter reserve, replay, insulation and recovery on three difficulties.");
    }

    public static void Year()
    {
        foreach(var map in new[]{Valley.Meadow,Valley.Pine})
        {
            var t=Town.NewValley(7,map,Difficulty.Normal);
            t.DayTick=Town.DaySeconds*20/4;
            t.SetPlanning(true);
            t.ReleaseControl();
            while(t.Day<29) t.Tick(10);
            foreach(bool heat in new[]{false,true})
            {
                var village=Copy(t);
                village.HeatingTrial=heat;
                int demand=0,used=0,cold=0,fed=0;
                while(village.Day<=56)
                {
                    village.Tick(10);
                    if(village.CurrentSeason!=Season.Winter || village.DayTick!=Town.SupperTick) continue;
                    demand+=village.LastHeatNeed;
                    used+=village.LastHeatUsed;
                    fed+=village.LastSupper;
                    if(village.ColdWork) cold++;
                }
                Console.WriteLine($"{map} heat {heat} supplied {used}/{demand} cold {cold} fed {fed} people {village.Villagers} planks {village.Available(Good.Plank)}");
                Check(village.CurrentSeason==Season.Spring && !village.ColdWork && (heat ? used>0 : demand==0),"Through winter");
            }
        }
    }
}
