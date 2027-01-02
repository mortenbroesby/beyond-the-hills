using System;
using System.Linq;
using System.Text.Json;
using Hills;

if(args.Contains("--growth")) { GrowthChecks.Run(true,verbose:true); GrowthChecks.Run(false,verbose:true); return; }
if(args.Contains("--hall-spacing")) { GrowthChecks.Spacing(); return; }
if(args.Contains("--mayor-housing")) { SettlementChecks.CheckNeighbourhoods(); GrowthChecks.Inhabited(); return; }
if(args.Contains("--runa-pace")) { RunaPaceChecks.Run(); return; }
if(args.Contains("--calendar")) { CalendarChecks.Run(); return; }
if(args.Contains("--market-day")) { MarketDayChecks.Run(); return; }
if(args.Contains("--exchange")) { ExchangeChecks.Run(); return; }
if(args.Contains("--district")) { DistrictChecks.Run(); return; }
if(args.Contains("--sawyer")) { SawyerChecks.Run(); return; }
if(args.Contains("--mill-queue")) { MillQueueChecks.Run(); return; }
if(args.Contains("--timber-plan")) { TimberPlanChecks.Run(); return; }
if(args.Contains("--snowstead")) { SnowChecks.Run(); return; }
if(args.Contains("--abbey")) { AbbeyChecks.Run(); return; }
if(args.Contains("--alder-ford")) { FordChecks.Run(); return; }
if(args.Contains("--netters")) { NetterChecks.Run(); return; }
if(args.Contains("--herb-wood")) { HerbWoodChecks.Run(); return; }
if(args.Contains("--stone-circle")) { StoneCircleChecks.Run(); return; }
if(args.Contains("--rowan-pass")) { PassChecks.Run(); return; }
if(args.Contains("--harbour")) { HarbourChecks.Run(); return; }
static int[] Snapshot(Town t) => Enum.GetValues<Good>().Select(t.Available).ToArray();
if(args.Contains("--household")) { FamilyChecks.Run(); return; }
if(args.Contains("--trail-family")) { TrailFamilyChecks.Run(); return; }
if(args.Contains("--smith-lesson")) { SmithLessonChecks.Run(); return; }
if(args.Contains("--mill-rounds")) { MillStoryChecks.Run(); return; }
if(args.Contains("--steam")) { VillageScenarioChecks.CheckSteam(); return; }
if(args.Contains("--quarry")) { StonePlotChecks.Run(); return; }
if(args.Contains("--reach")) { RiverReachChecks.Run(); return; }
if(args.Contains("--provision")) { ProvisionChecks.Run(); return; }
if(args.Contains("--forest")) { ForestChecks.Run(); return; }
if(args.Contains("--feeder")) { FeederChecks.Run(); YardChecks.Run(); FlowChecks.Run(); return; }
if(args.Contains("--gem-mine")) { GemMineChecks.Run(); return; }
if(args.Contains("--root-crops"))
{
    CropChecks.Run();
    FieldOrderChecks.Run();
    ForagerChecks.Run();
    SeasonChecks.Run();
    SoilChecks.Run();
    return;
}
if(args.Contains("--site-work"))
{
    WorkerProgressChecks.Run();
    SiteWorkChecks.Run();
    RoomOrderChecks.Run();
    DismantleChecks.Run();
    BuilderChecks.Run();
    return;
}
if(args.Contains("--space-trial")) { WinterChecks.SpaceTrial(); return; }
if(args.Contains("--shelter-growth")) { WinterChecks.ShelterGrowth(); return; }
if(args.Contains("--full-winter")) { WinterChecks.FullVillage(); return; }
if(args.Contains("--angling")) { JourneyChecks.Angling(); FishingBankChecks.Run(); return; }
if(args.Contains("--banks")) { FishingBankChecks.Run(); return; }
if(args.Contains("--carpenter-return")) { MealChecks.Investment(); return; }
if (args.Contains("--settlement-trace")) { SettlementChecks.Trace(); return; }
if(args.Contains("--supper")) { BreadRouteChecks.Supper(); return; }
if(args.Contains("--building-rules"))
{
    BuildingRuleChecks.Run();
    OrientationChecks.Run();
    ConstructionBudgetChecks.Run();
    return;
}
if(args.Contains("--living-village")) { LivingVillage.Run(); return; }
if(args.Contains("--haulers")) { TimberChecks.Haulers(); return; }
if(args.Contains("--busy-roster")) { SettlementChecks.BusyRoster(); return; }
if(args.Contains("--autonomy")) { AutonomyChecks.Run(); return; }
if(args.Contains("--pickup")) { BreadRouteChecks.GatePickup(); BreadRouteChecks.WaitingPickup(); return; }
if(args.Contains("--village-replay")) { VillageReplayChecks.Run(); return; }
if(args.Contains("--mayor-recovery")) { PlanningChecks.Recovery(); return; }
if(args.Contains("--planning-trace")) { PlanningChecks.Run(); return; }
if(args.Contains("--forecast-budget")) { ForecastBudgetChecks.Run(); return; }
if(args.Contains("--forecast-profile")) { ForecastProfile.Run(); return; }
if(args.Contains("--forecast")) { ForecastChecks.Run(); return; }
if(args.Contains("--claims")) { DeliveryClaimChecks.Run(); ConstructionBudgetChecks.Run(); return; }
if(args.Contains("--decisions")) { DecisionChecks.Run(); return; }
if(args.Contains("--crowd-profile")) { CrowdProfile.Run(); return; }
HillsideChecks.Run();
if(args.Contains("--hillside")) return;
DailyCycleChecks.Run();
CheckpointChecks.Run();
if(args.Contains("--checkpoint-rules")) return;
ResearchChecks.Run();
ResearchRewardChecks.Run();
if(args.Contains("--research")) return;
FurnishingChecks.Run();
RoomOrderChecks.Run();
if(args.Contains("--room-orders")) return;
RiverReachChecks.Run();
HarbourChecks.Run();
CalendarChecks.Run();
MarketDayChecks.Run();
ExchangeChecks.Run();
DistrictChecks.Run();
SawyerChecks.Run();
MillQueueChecks.Run();
TimberPlanChecks.Run();
SnowChecks.Run();
AbbeyChecks.Run();
FordChecks.Run();
NetterChecks.Run();
HerbWoodChecks.Run();
StoneCircleChecks.Run();
PassChecks.Run();
ProvisionChecks.Run();
VillageScenarioChecks.Run();
if(args.Contains("--scenarios")) return;
VillageHelpChecks.Run();
AutonomyChecks.Run();
if(args.Contains("--village-help")) return;
BoulderChecks.Run();
if(args.Contains("--boulders")) return;
FeederChecks.Run();
YardChecks.Run();
if(args.Contains("--yards")) return;
EnergyChecks.Run();
if(args.Contains("--energy")) return;
WindChecks.Run();
if(args.Contains("--wind")) return;
RunaPaceChecks.Run();
PoleChecks.Run();
if(args.Contains("--poles")) return;
CopperSupplyChecks.Run();
if(args.Contains("--village-copper")) return;
{
    var t=new Town();
    SeedResearch(t,Study.Sawing);
    for(int facing=0;facing<4;facing++)
    {
        var warehouseGround=Town.Yard(-8,0,Kind.Warehouse,facing);
        var body=Town.Body(-8,0,facing,Kind.Warehouse);
        var step=Town.StepArea(Town.GateX(-8,facing,Kind.Warehouse),Town.GateZ(0,facing,Kind.Warehouse));
        Check(warehouseGround.Width==8 && warehouseGround.Height==8 && body.Width*body.Height==48 &&
            warehouseGround.Overlaps(step) && !body.Overlaps(step) && t.CanPlace(Kind.Warehouse,-8,0,facing),
            "Each turn leaves four cells open at the warehouse entrance");
    }
    Check(t.LevelYard(-21,0) && !t.LevelYard(-21,0,Kind.Warehouse) &&
        t.LevelYard(-21,0,Kind.Warehouse,2),"Slope on the extra edge turns with the yard");
    var walker=t.Workers[0];
    var start=(walker.X,walker.Z);
    (walker.X,walker.Z)=(-10,-2);
    Check(!t.CanPlace(Kind.Warehouse,-8,0) && t.CanPlace(Kind.Warehouse,-8,0,2),
        "Keep a worker on the outer corner safe");
    (walker.X,walker.Z)=start;
    Check(t.BuildRoad(-10,-2,-10,-1),"Prepare road along west boundary");
    Check(!t.CanPlace(Kind.Warehouse,-8,0,0) && t.CanPlace(Kind.Warehouse,-8,0,2),
        "Rotating the four-cell yard clears the western road");
    Check(t.Place(Kind.Warehouse,-8,0,2) && !t.CanRoad(-6,2) && t.CanRoad(-6,-1),
        "Warehouse blocks far corner but keeps the entire frontage open");
    Check(!t.CanPlace(Kind.Cottage,-8,3),"Keep neighbouring yards out of warehouse");
}
{
    var t=new Town();
    var millBill=t.Projects(Kind.Sawmill);
    Check(millBill.Proposal.Planks==3 && millBill.Proposal.Stone==1 &&
        millBill.Timber.Planks==1,"Price the whole sawmill and protect its woodcutter");
    for(int facing=0;facing<4;facing++)
    {
        int edge=(facing&1)==0 ? 8 : 7;
        Check(!t.CanPlace(Kind.Sawmill,1-edge,0,facing) && t.CanPlace(Kind.Sawmill,-edge,0,facing),
            "Leave three full tiles between the hall and rotated mill " + facing);
    }
    Check(t.Place(Kind.Sawmill,-8,0),"Plan a sawmill before its supplier");
    Until(t,()=>t.Sites[1].Planks==1 && t.Carried(Good.Plank)==1);
    Check(t.SparePlanks==1 && t.Projects().SiteToSend.Planks==1,
        "Partial deliveries release only the timber already committed");
    Until(t,()=>t.Sites[1].Complete);
    Check(t.Sites[1].Planks==3 && t.Sites[1].Stones==1 && t.SparePlanks==1,
        "Finish from three delivered planks and one stone");
}
JourneyChecks.Run();
FoundingWorkChecks.Run();
InvitationChecks.Run();
CommunityChecks.Run();
MeadowEconomyChecks.Run();
MillStoryChecks.Run();
TrailFamilyChecks.Run();
SmithLessonChecks.Run();
MillGroundChecks.Run();
InnEveningChecks.Run();
LanternDayChecks.Run();
RunaCareChecks.Run();
InnGuestChecks.Run();
InnGroundChecks.Run();
FriendshipChecks.Run();
NeighbourWalkChecks.Run();
if(args.Contains("--solo-journey")) return;
SiteNumberChecks.Run();
if(args.Contains("--site-numbers")) return;
BreadShiftChecks.Delays();
if(args.Contains("--delays")) return;
FirstSupperChecks.Run();
if(args.Contains("--first-supper")) return;
if(args.Contains("--hall-growth")) { RiverCraftChecks.Expand(); return; }
RiverCraftChecks.Run();
if(args.Contains("--river-crafts")) return;
BridgeWalkChecks.Run();
if(args.Contains("--bridge-walk")) return;
QuarryTripChecks.Run();
if(args.Contains("--quarry-trips")) return;
StonePlotChecks.Run();
if(args.Contains("--stoneplots")) return;
SoilChecks.Run();
if(args.Contains("--foodsoil")) return;
TimberChecks.Run();
if(args.Contains("--timber")) return;
HearthChecks.Run();
if(args.Contains("--hearth")) return;
MealChecks.Run();
FishingBankChecks.Run();
if(args.Contains("--meals")) return;
WinterChecks.Run();
if(args.Contains("--winter-growth")) { WinterChecks.Growth(); return; }
if(args.Contains("--pacing")) { WinterChecks.Pacing(); return; }
if(args.Contains("--winter-year")) { WinterChecks.Year(); return; }
if(args.Contains("--winter")) return;
MilestoneChecks.Costs();
if(args.Contains("--milestones")) { MilestoneChecks.Run(); return; }
GrowthChecks.Rules();
GrowthChecks.Inhabited();
GrowthChecks.Run(true);
GrowthChecks.Run(false);
if(args.Contains("--family-growth")) { FamilyChecks.CompareGrowth(); return; }
HomeAllocationChecks.Run();
FamilyChecks.Run();
if(args.Contains("--families")) return;
SupplyShiftChecks.Run();
BreadShiftChecks.Run();
if(args.Contains("--shifts")) return;
BuildingRuleChecks.Run();
ConstructionBudgetChecks.Run();
if(args.Contains("--projects")) return;
FlowChecks.Run();
if(args.Contains("--flows")) return;
{
    var crowded=Town.CrowdedValley();
    Check(crowded.Villagers==32 && crowded.Workers.Count==33 && crowded.Beds==32 &&
        crowded.ValidHomes() && crowded.ValidSquare() && crowded.Workers.Select(w=>w.Name).Distinct().Count()==33 &&
        crowded.Workers[crowded.Steward].Name=="Liv" && crowded.Workers[crowded.Player].Name=="Runa","Crowded households");
    crowded.StressTest=false;
    Check(crowded.ValidSquare() && !crowded.InRoster(Town.FaceSlots),"Shared roster bounds");
    crowded.StressTest=true;
    crowded.Tick(Town.DaySeconds);
    Check(crowded.LastDiners==32 && crowded.LastSupper==32 && crowded.ValidHomes() && crowded.ValidSquare() &&
        !crowded.VisitorWaiting,"A full day and supper for 32");
    Console.WriteLine("Passed 32 residents, beds and supper.");
}
{
    var founders=new System.Collections.Generic.HashSet<string>();
    var slots=Enumerable.Range(0,19).Where(Town.ResidentFace).ToArray();
    Check(slots.Length==Town.BaseResidents,"Stable home and trade slots");
    for(int seed=0;seed<256;seed++)
    {
        var t=Town.NewValley(seed);
        Check(t.Workers[t.Steward].Name=="Liv" && t.Workers[t.Player].Name=="Runa","Stable mayor and hero");
        foreach(var w in t.Workers.Where(w=>!w.Adventurer)) founders.Add(w.Name);
        var names=slots.Select(t.ResidentName).ToArray();
        Check(names.Distinct().Count()==16 && names.Select(n=>Town.Appearance(n).template).Distinct().Count()==16,
            "No duplicate neighbour or template across founders and invitations");
    }
    Check(founders.Count==64,"All 64 neighbours can be founders");
    var poolTown=Town.NewValley(123,mode:Difficulty.Easy);
    Check(poolTown.Appoint(2) && poolTown.Steward==2 && poolTown.SetPlanning(false) &&
        poolTown.SetPlanning(true) && poolTown.Workers[poolTown.Steward].Name=="Liv","Choose a mayor or delegate again");
    Check(poolTown.BuildSquare(0,3),"Place the square before saving a visitor");
    poolTown.WaitingFace=Worker.AstridFace;
    var poolOptions=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
    var restored=JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(poolTown,poolOptions),poolOptions);
    Check(restored.ValidSquare() && restored.VisitorName==poolTown.VisitorName &&
        restored.Workers.Select(w=>w.Name).SequenceEqual(poolTown.Workers.Select(w=>w.Name)),"Same cast after restore");
    restored.Workers[0].Name="Liv";
    Check(!restored.ValidSquare(),"Reject a changed identity");
    Console.WriteLine("Passed 64 resident identities, mayor choice, unique visitors and restore.");
}
{
    var t=Town.NewValley(mode:Difficulty.Easy);
    t.SetPlanning(false);
    var runa=t.Workers[t.Player];
    t.SetStock(Good.Plank,4);
    Check(!t.BuildSquare(0,3) && t.Available(Good.Plank)==4,"Keep timber for first production");
    t.SetStock(Good.Plank,5);
    Check(!t.BuildSquare(1,1) && !t.BuildSquare(10000,0) && t.Available(Good.Plank)==5,"Keep hall yard and map boundary clear");
    Check(t.BuildSquare(0,3) && !t.BuildSquare(0,6) && t.Available(Good.Plank)==4,"Pay for one square");
    Check(t.ValidSquare() && t.InSquare(1,2) && !t.InSquare(2,2) &&
        t.TravelTime(t.HomeX,t.HomeZ,0,3)>=0 && !t.CanPlace(Kind.Cottage,3,3) &&
        !t.CanRoad(0,3) && !t.GardenGround(0,3) && !t.PoleGround(0,3),"Reserve the walkable 3×3 square");
    var busy=new Town();
    Check(busy.BuildSquare(0,3),"Square without Runa");
    busy.Workers.RemoveRange(3,5);
    busy.DayTick=24*20-1;
    busy.Tick(.05f);
    Check(!busy.Workers.Any(w=>w.Task==Work.Square),"Do not take two of three free workers");
    t.DayTick=24*20-1;
    t.Tick(.05f);
    Check(t.Workers.Count(w=>w.Task==Work.Square)==2,"Neighbours gather");
    t.Tick(.5f);
    var enRoute=BreadRouteChecks.Copy(t);
    Check(enRoute.ValidSquare() && enRoute.Workers.Count(w=>w.Task==Work.Square && w.Steps>0)==2,
        "Resume both walks to the square");
    var visitorA=enRoute.Workers.First(w=>w.Task==Work.Square);
    Check(enRoute.GreetingPartner(visitorA)==null,"No greeting on the walk");
    enRoute.Tick(2.5f);
    Check(enRoute.Workers.Count(w=>w.Task==Work.Square && w.X==0 && w.Z==3)==2,"Restored visitors arrive");
    var companion=enRoute.GreetingPartner(visitorA);
    Check(companion!=null && enRoute.GreetingPartner(companion)==visitorA,"Meet in the square");
    enRoute.GatheringDay=enRoute.Day;
    Check(enRoute.Dances(visitorA) && enRoute.GreetingPartner(visitorA)==null,"Keep the gathering dance");
    enRoute.GatheringDay=0;
    t.Tick(2.5f);
    Check(t.Workers.Count(w=>w.Task==Work.Square && w.X==0 && w.Z==3)==2,"Walk to the selected square");
    t.Tick(9);
    Check(!t.Workers.Any(w=>w.Task==Work.Square),"Neighbours return to work");
    t.Trees.Clear();
    t.SetStock(Good.Plank,10);
    foreach(var (x,z) in new[]{(-5,-5),(0,-6),(5,-5),(-5,0),(-5,5)})
        Check(t.Place(Kind.Cottage,x,z),"Place cottages on the near bank");
    Check(t.PlannedBeds()==10 && t.Household(true).BedMargin==-9,"Plans grant no beds early");
    t.Suspend(1);
    Check(t.PlannedBeds()==8,"Paused beds outside active construction");
    t.Suspend(1);
    t.Tick(120);
    Check(t.PlannedBeds()==0 && t.Household(true).BedMargin==1,"Finish beds before promising them");
    Check(t.Beds==10 && t.ValidHomes(),"Five cottages with two spare beds");
    t.Tick(84);
    Check(!t.VisitorWaiting,"No arrival without food");
    t.SetStock(Good.Bread,4);
    t.DayTick=Town.DaySeconds*20-1;
    t.Tick(.05f);
    Check(!t.VisitorWaiting && !t.WelcomeVisitor(false),"Eight portions cannot attract a ninth diner");
    t.SetStock(Good.Bread,5);
    t.DayTick=Town.DaySeconds*20-1;
    t.Tick(.05f);
    Check(t.VisitorWaiting && t.Villagers==8,"Visitor waits for consent");
    t.Tick(26);
    Check(t.Workers.Count(w=>w.Task==Work.Square)==2 && t.ValidSquare(),"Meet Astrid before the morning house visits");
    t.SetStock(Good.Bread,4);
    var guest=t.Household(true);
    Check(guest.People==9 && guest.Workers==9 && guest.BedMargin==1 && guest.Covered==8 &&
        guest.Loaves==5 && guest.Suppers==0 && t.Household(false).Suppers==1,"One more diner needs a fifth loaf");
    t.PackedSupper=true;
    Check(t.Household(true).Covered==9 && t.Household(true).Suppers==1 &&
        t.WelcomeIssue!="" && !t.WelcomeVisitor(false),"Packed food cannot satisfy the stored meal check");
    t.PackedSupper=false;
    t.Fish=1;
    Check(t.Household(true).Loaves==4 && t.Household(true).Suppers==1 && t.WelcomeIssue=="" &&
        t.Fish==1 && t.Available(Good.Bread)==4,"Odd portion forecast leaves stores unchanged");
    t.Fish=0;
    Check(!t.WelcomeVisitor(false),"Recheck supper");
    t.SetStock(Good.Bread,5);
    var spare=t.Sites.Single(s=>s.Kind==Kind.Cottage && s.ResidentFaces==0);
    t.Sites.Remove(spare);
    Check(!t.WelcomeVisitor(false),"Recheck spare bed");
    t.Sites.Add(spare);
    runa.X=10;
    Check(!t.WelcomeVisitor(true) && !t.WelcomedNeighbour,"A refused welcome keeps hints available");
    var optionsSquare=new JsonSerializerOptions{IncludeFields=true};
    Town RestoreSquare(Town state)=>JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(state,optionsSquare),optionsSquare);
    var planner=RestoreSquare(t);
    var expected=planner.Household(true);
    Check(planner.ValidSquare() && planner.WelcomeVisitor(false) && planner.WelcomedNeighbour,"Planner can welcome from afar");
    var actual=planner.Household(false);
    Check(expected.Equals(actual) && actual.People==9 && actual.Suppers==1,"Forecast matches a restored welcome");
    Check(planner.SquareX==0 && planner.SquareZ==3 && planner.Workers[8].X==0 && planner.Workers[8].Z==3,"Newcomer joins at the chosen square");
    planner.SquareZ=0;
    Check(!planner.ValidSquare(),"Reject a restored square on the hall");
    runa.X=t.SquareX; runa.Z=t.SquareZ;
    Check(t.AtSquare && t.WelcomeVisitor(true) && !t.WelcomeVisitor(false) && t.Villagers==9,"One welcome at the square");
    Check(t.Workers[t.Controlled]==runa && t.Workers[t.Player]==runa && t.GuidingHero &&
        t.HomeOf(t.Workers[8])==spare && t.ValidHomes(),"Keep Runa and fill the new bed");
    t=RestoreSquare(t);
    Check(t.WelcomedNeighbour && t.ValidSquare() && t.GuidingHero && t.Workers[8].Name=="Astrid","Restore newcomer");
    t.Tick(144);
    Check(t.LastSupper==9 && t.Available(Good.Bread)==0 && t.ValidEconomy(),"Nine share supper");
    t.Tick(Town.DaySeconds);
    Check(!t.VisitorWaiting && !t.WelcomeVisitor(false) && t.Villagers==9,"No repeat dawn invitation");
    t.SetStock(Good.Bread,5);
    t.DayTick=Town.DaySeconds*20-1;
    t.Tick(.05f);
    Check(t.VisitorName=="Tor","Another neighbour at dawn");
    t=RestoreSquare(t);
    t.SetStock(Good.Bread,4);
    t.DayTick=Town.DaySeconds*20-1;
    t.Tick(.05f);
    Check(t.VisitorName=="Tor" && !t.WelcomeVisitor(false),"Same guest waits through a shortage");
    t.SetStock(Good.Bread,5);
    Check(t.WelcomeVisitor(false) && t.Villagers==10,"A second resident can join");
    t.WaitingFace=Worker.AstridFace;
    Check(!t.ValidSquare() && !t.WelcomeVisitor(false),"Reject duplicate invitation");
    t.WaitingFace=Worker.HeroFace;
    Check(!t.ValidSquare(),"Runa cannot be a visitor");
    t.WaitingFace=-1;
    t.SetStock(Good.Plank,10);
    for(int z=-10;z<=10 && t.Sites.Count<9;z+=5)
        for(int x=-10;x<=5 && t.Sites.Count<9;x+=5)
            t.Place(Kind.Cottage,x,z);
    t.Tick(140);
    Check(t.Beds==16,"Eight completed cottages");
    for(int target=11;target<=16;target++)
    {
        t.SetStock(Good.Bread,20);
        t.Tick(Town.DaySeconds);
        var name=t.VisitorName;
        Check(name!="" && t.WelcomeVisitor(false) && !t.WelcomeVisitor(false),"One visitor per day");
        t=RestoreSquare(t);
        Check(t.Villagers==target && t.GuidingHero && t.ValidHomes() && t.ValidSquare() &&
            t.Workers[target-1].Name==name && t.Workers.Select(w=>w.Face).Distinct().Count()==target+1,"Restore growing roster");
    }
    t.Tick(Town.DaySeconds);
    Check(!t.VisitorWaiting && t.LastSupper==16 && t.ValidEconomy(),"Full square and sixteen dinners");
    t.SetStock(Good.Bread,8);
    var leaving=t.Workers[10];
    leaving.Task=Work.Idle;
    leaving.Warnings=Town.WarningLimit;
    leaving.MissedMeals=1;
    t.DayTick=Town.DaySeconds*20-1;
    t.Tick(.05f);
    Check(t.Villagers==15 && t.VisitorName==leaving.Name && t.WelcomeVisitor(false) &&
        t.ValidSquare() && t.ValidHomes() && t.GuidingHero,"A vacant bed can be filled again");
    Console.WriteLine("Passed square, spare labour, invitation, acceptance, recovery and nine diners.");
}
{
    var t=new Town();
    foreach(var (tick,hour,phase) in new[]{(0,3,"Morning"),(60*20,9,"Morning"),
        (80*20,11,"Midday"),(90*20,12,"Midday"),
        (Town.SupperTick,20,"Evening"),(Town.NightTick,22,"Night"),(210*20,0,"Night")})
    {
        t.DayTick=tick;
        Check(t.Hour==hour && t.Minute==0 && t.Phase==phase,"Clock and schedule agree");
    }
    t.DayTick=Town.DaySeconds*20-1;
    Check(t.Hour==2 && t.Minute==50,"Last clock mark");
    t.Tick(.05f);
    Check(t.Day==2 && t.Hour==3 && t.Minute==0,"Clock rollover");
    Console.WriteLine("Passed sky clock, supper, night, midnight and rollover.");
}
SeasonChecks.Run();
if(args.Contains("--seasons")) return;
RackChecks.Run();
if(args.Contains("--racks")) return;
CropChecks.Run();
if(args.Contains("--crops")) return;
OrientationChecks.Run();
SettlementPolicyChecks.Run();
{
    var t=Town.NewValley(mode:Difficulty.Easy);
    var w=t.Workers[t.Controlled];
    w.X=t.PostX;
    w.Z=Town.PostZ+1;
    t.Coins=8;
    Check(t.Trade(Good.Copper,true) && t.Trade(Good.Copper,true) && !t.Trade(Good.Copper,true) &&
        t.Coins==0 && t.Available(Good.Copper)==2,"Paid copper");
    w.X=0;
    w.Z=1;
    t.SetStock(Good.Log,2);
    Check(!t.Refine(Ingot.Copper,2) && !t.Refine(Ingot.Copper,-1) && t.Available(Good.Log)==2,"Reject invalid batches");
    t.SetStock(Good.Copper,4);
    Check(t.Refine(Ingot.Copper,2) && t.CopperIngots==2 && t.Available(Good.Log)==0 && t.Available(Good.Copper)==0,"Exact batch");
    w.Slots[0]=new PackSlot {Tool=Gear.Pickaxe,Count=1};
    w.Equipped=0;
    Check(t.UpgradeCopper() && !t.UpgradeCopper() && t.MiningDuration==45,"Copper grade");
    int other=2;
    var miner=t.Workers[other];
    miner.Task=Work.Idle;
    miner.X=0;
    miner.Z=1;
    Check(t.ExchangeTool(other) && miner.CopperTool && miner.PickTicks(80)==60,"Share quarry bonus");
    t.SetPlanning(false);
    t.Trees.Clear();
    t.Sites.Add(new Site {Kind=Kind.Quarry,Complete=true,X=5,Z=0});
    Until(t,()=>miner.Task==Work.Processing);
    Check(miner.Product==Good.Stone && miner.Timer==60,"Copper worker cuts a stone batch in 60 ticks");
    t.Sites[1].Suspended=true;
    Until(t,()=>t.CanExchangeTool(other));
    Check(t.ExchangeTool(other),"Take copper pick back at hall");
    t.Iron=1;
    Check(t.Upgrade() && w.IronTool && !w.CopperTool && t.CopperIngots==2 && w.PickTicks(80)==40,"Recover copper once");
    Check(t.Recycle() && t.CopperIngots==2 && t.Iron==1,"Recover iron");
    Check(t.Equip(Gear.Pickaxe) && t.UpgradeCopper() && t.Recycle() && t.CopperIngots==2,"Recycle copper");
    Check(!new PackSlot {Tool=Gear.Axe,Count=1,Copper=true}.Valid(),"Reject invalid grade");
}
{
    var t=Town.NewValley(mode:Difficulty.Easy);
    var w=t.Workers[t.Controlled];
    w.X=t.PostX;
    w.Z=Town.PostZ+1;
    t.Coins=21;
    Check(!new PackSlot {Tool=Gear.Axe,Count=1,Fit=Fitting.Gold}.Valid() &&
        !new PackSlot {Good=Good.Zinc,Count=1,Fit=Fitting.Brass}.Valid(),"Reject invalid fittings");
    Check(t.Trade(Good.Zinc,true) && t.Trade(Good.Gold,true) && t.Trade(Good.Gold,true) && t.Coins==0,"Paid metals");
    w.X=0;
    w.Z=1;
    t.SetStock(Good.Log,2);
    Check(!t.Refine(Ingot.Brass) && t.Available(Good.Zinc)==1,"No free alloy");
    t.CopperIngots=1;
    Check(!t.Refine(Ingot.Brass,2) && t.Refine(Ingot.Brass) && t.Refine(Ingot.Gold) &&
        t.CopperIngots==0 && t.Available(Good.Log)==0 && t.Available(Good.Zinc)==0 && t.Available(Good.Gold)==0,"Exact costs");
    Check(t.Flow(0,Good.Zinc).Trade==1 && t.Flow(0,Good.Zinc).Used==1 &&
        t.Flow(0,Good.Gold).Trade==2 && t.Flow(0,Good.Gold).Used==2,"Metal purchases and refining");
    w.Slots[0]=new PackSlot{Tool=Gear.Axe,Count=1};
    w.Equipped=0;
    Check(!t.FitTool(Fitting.Gold) && t.FitTool(Fitting.Brass) && w.WorkTicks(Gear.Axe,40)==32 &&
        w.WorkTicks(Gear.Hammer,40)==40 && t.Recycle() && t.BrassIngots==1,"Grip work and recycle");
    Check(t.Equip(Gear.Pickaxe) && t.FitTool(Fitting.Gold) && !t.FitTool(Fitting.Brass),"One fitting");
    t.Iron=1;
    Check(t.Upgrade() && w.Fitted==Fitting.Gold,"Reforge with inlay");
    t.SetPlanning(false);
    t.Trees.Clear();
    var quarry=new Site{Kind=Kind.Quarry,Complete=true,X=5,Z=0};
    t.Sites.Add(quarry);
    Check(t.Recycle() && t.GoldIngots==1 && t.Iron==1,"Recycle inlay and iron");
    Check(t.Equip(Gear.Pickaxe) && t.FitTool(Fitting.Brass) && t.MiningDuration==48 &&
        w.QuarryTicks(80)==64 && t.Recycle(),"Brass works for both kinds of mining");
    Check(t.Equip(Gear.Pickaxe) && t.FitTool(Fitting.Gold) && t.ExchangeTool(2),"Transfer inlay");
    Until(t,()=>quarry.MadeToday>0);
    Check(quarry.MadeToday==2 && quarry.ReadyCount==1 && t.Workers[2].Cargo==Good.Stone,"Second stone awaits pickup");
    Check(t.Flow(0,Good.Stone).Made==2 && t.Flow(0,Good.Stone).Other==0,"Gold bonus belongs to the quarry batch");
    Until(t,()=>quarry.ReadyCount==0);
    Check(quarry.MadeToday==2 && t.Flow(0,Good.Stone).Made==2,"Pickup cannot duplicate the bonus");
}
GemMineChecks.Run();
WorkerProgressChecks.Run();
SiteWorkChecks.Run();
SalvageChecks.Run();
DismantleChecks.Run();
foreach(var land in Enum.GetValues<Valley>())
foreach(var mode in Enum.GetValues<Difficulty>())
foreach(bool planning in new[]{false,true})
{
    var t=Town.NewValley(17,land,mode);
    t.SetPlanning(planning);
    Check(t.GuidingHero && t.Player==t.Adventurer && t.Villagers==8 && t.Workers.Count==9 &&
        t.Workers[t.Player].Name=="Runa" && t.AtHall && t.Steward==(planning ? 1 : -1) && t.Planning==planning,
        "A mayor is appointed only when chosen");
    Check(t.SetPlanning(false) && t.Steward==-1 && !t.Temporary && t.GuidingHero,
        "Taking charge frees the mayor without releasing Runa");
    Check(t.SetPlanning(true) && t.Planning && t.GuidingHero && t.Appoint(2) &&
        t.SetPlanning(false) && t.Steward==-1 && t.SetPlanning(true),
        "The player can repeatedly appoint, replace and dismiss a mayor");
    t.SetPlanning(planning);
    var runa=t.Workers[t.Player];
    Check(t.Coins==0 && t.HomeOf(runa)==null && !t.Appoint(t.Player) && !t.IsHauler(runa),
        "Independent hero lodging and work");
    Check(t.SetFocus(ResidentFocus.Gather),"Runa can gather seeds");
    for(int i=0;i<t.Villagers;i++)
        Check(!t.TakeControl(i) && t.GuidingHero && t.Independent && t.Player==t.Adventurer,
            "Inspection cannot interrupt Runa or take over a worker");
    t.ReleaseControl();
    Check(runa.Task==Work.Standby && !t.Independent && !t.TakeControl(0) && t.Controlled==-1 &&
        t.TakeControl(t.Player) && t.GuidingHero,"Only the hero can return from Village");
}
Console.WriteLine("Passed hero starts and handoffs on every map, difficulty and planning setting.");
BuilderChecks.Run();
{
    var t=new Town();
    t.Sites.Add(new Site {Kind=Kind.Windmill,X=-5,Complete=true});
    t.Sites.Add(new Site {Kind=Kind.Bakery,X=5,Complete=true});
    t.SetStock(Good.Grain,1);
    t.SetStock(Good.Flour,0);
    t.SetStock(Good.Bread,0);
    Check(t.AssignHut(1,2) && !t.AssignHut(2,2) && t.AssignHut(2,3),"Appoint a miller and a separate baker");
    Check(t.Profession(t.Workers[2])=="Miller" && t.Profession(t.Workers[3])=="Baker","Bread trades");
    t.Tick(.05f);
    Check(t.InsideAtWork(t.Sites[1])==null && t.InsideAtWork(t.Sites[2])==null,"No workers during travel or shortage");
    Check(t.Workers[2].Cargo==Good.Grain && t.Sites[2].Status=="Needs Flour","Wait for actual flour");
    for(int n=0;n<600 && t.Workers[3].Task!=Work.Processing;n++) t.Tick(.05f);
    Check(t.Workers[3].Task==Work.Processing && t.AssignHut(2,4),"Replace baker mid-batch");
    var breadOptions=new JsonSerializerOptions { IncludeFields=true,IgnoreReadOnlyProperties=true };
    t=JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,breadOptions),breadOptions);
    var bakery=t.Sites[2];
    Check(t.InsideAtWork(bakery)==t.Workers[3],"Restore actual baker during handoff");
    bakery.Suspended=true;
    Check(t.InsideAtWork(bakery)==null,"No active oven during suspension");
    bakery.Suspended=false;
    Check(t.ValidForaging() && t.HutWorker(t.Sites[2])==t.Workers[4],"Restore next baker");
    t.Tick(.05f);
    Check(t.Workers[3].Task==Work.Processing && t.Workers[4].SiteIndex!=2,"Let the current baker finish");
    t.Tick(22);
    Check(t.InsideAtWork(bakery)==null,"Stop showing baker after delivery");
    Check(t.Available(Good.Bread)==2 && t.Available(Good.Flour)==0 && t.Available(Good.Grain)==0,"One sheaf yields exactly two loaves");
    t.DayTick=Town.NightTick;
    t.Tick(2);
    t.SetStock(Good.Flour,1);
    t.Tick(.05f);
    Check(t.Available(Good.Flour)==1 && t.Sites[2].Status=="Resting","Respect a sleeping baker");
    t.DayTick=Town.DaySeconds*20-1;
    for(int n=0;n<100 && t.Workers[4].Cargo!=Good.Flour;n++) t.Tick(.05f);
    Check(t.Workers[4].Cargo==Good.Flour,"Resume at dawn");
    Check(t.AutomaticWorkshop(2),"Release during delivery");
    t.Tick(.05f);
    Check(t.Available(Good.Flour)==0 && t.Carried(Good.Flour)==1,"Keep the in-flight delivery");
    t.SetStock(Good.Grain,1);
    t.Tick(36);
    Check(t.Available(Good.Bread)==6 && t.Available(Good.Grain)==0 && t.Available(Good.Flour)==0,"Automatic baker continues production");
    t.Suspend(1);
    Check(t.HutWorker(t.Sites[1])==null && !t.AssignHut(1,2),"Suspension clears the miller");
    t.Suspend(1);
    Check(t.AssignHut(1,2) && t.AssignHut(2,3),"Name both workshops again");
    t.Sites[1].HutFace=t.Workers[3].Face;
    Check(!t.ValidForaging(),"Reject duplicate workplace appointments");
    t.Sites[1].HutFace=t.Workers[2].Face;
    t.Workers[2].Warnings=Town.WarningLimit;
    t.DayTick=Town.DaySeconds*20-1;
    t.Tick(.05f);
    Check(t.Villagers==7 && t.Sites[1].HutFace==-1 && t.HutWorker(t.Sites[2])?.Face==3 && t.ValidForaging(),"Departure clears only the right job");
    Console.WriteLine("Passed miller and baker staffing, handoff, load custody and recovery.");
}
TradeChecks.Run();
LargeRoomChecks.Run();
ForestChecks.Run();
ForagerChecks.Run();
ProductionChecks.Verify();
if (args.Contains("--production")) return;
DecisionChecks.Run();
DeliveryClaimChecks.Run();
ForecastChecks.Run();
ForecastBudgetChecks.Run();
PlanningChecks.Run();
BreadRouteChecks.Run();
BreadRouteChecks.Supper();
VillageReplayChecks.Run();
FieldOrderChecks.Run();
DispatchChecks.Verify();
if (args.Contains("--dispatch")) { DispatchChecks.Measure(); return; }
SettlementChecks.Verify();
RouteChecks.Verify();
if (args.Contains("--routes")) { RouteChecks.Measure(); return; }

{
    var t=EasyStart();
    var worker=t.Workers[0];
    var axe=t.Quote(Gear.Axe);
    var hammer=t.Quote(Gear.Hammer);
    Check(axe.Ready && axe.HallPlanks==1 && axe.HallStone==1 && hammer.MissingPlanks==1 &&
        hammer.Reserved && !t.Craft(hammer),"Recipe excludes protected planks");
    Check(t.Transfer(Good.Plank,true) && !t.Craft(axe) && worker.Count(Good.Plank)==1 &&
        t.Available(Good.Stone)==3,"Requote a changed source without spending");
    var mixed=t.Quote(Gear.Axe);
    t.SetStock(Good.Stone,t.Available(Good.Stone)+1);
    Check(!t.Craft(mixed) && worker.Count(Good.Plank)==1,"Changed stock requires fresh approval");
    mixed=t.Quote(Gear.Axe);
    Check(mixed.PackPlanks==1 && mixed.HallStone==1 && t.Craft(mixed) && !t.Craft(mixed) &&
        t.Available(Good.Stone)==3 && worker.Gear==Gear.Axe && worker.Packed==1,"Pay once and equip");
    var camp=Town.NewValley();
    Check(!camp.Quote(Gear.Pickaxe).Ready && camp.Quote(Gear.Pickaxe).Reserved,"Reserve camp timber");
    Check(t.MoveTo(1,1)=="" && !t.Quote(Gear.Axe).AtStation && !t.Craft(t.Quote(Gear.Axe)),
        "An order blocks crafting without being interrupted");
    Console.WriteLine("Passed recipe previews, timber protection, mixed payment and stale quotes.");
}

static void Check(bool success, string message)
{
    if (!success) throw new Exception(message);
}
static void Until(Town t, Func<bool> test)
{
    for (int i = 0; i < 12000; i++)
    {
        if (test()) return;
        t.Tick(.05f);
        Check(t.Loose.All(g => g >= 0), "Negative stock");
    }
    throw new Exception("Stalled: " + string.Join(", ", t.Sites.Select(s => s.Status)));
}

static void Explore(Town valley, int x, int z)
{
    Check(valley.Controlled>=0, "Choose a scout");
    Until(valley,()=>valley.Workers[valley.Controlled].Task==Work.Manual);
    Check(valley.MoveTo(x,z)=="","Walk into mist");
    Until(valley,()=>!valley.HasTarget);
    Check(valley.Known(x,z),"Arrival discovers the destination");
}

static void SeedResearch(Town t, Study branch)
{
    t.Knowledge[(int)Study.Practice]=true;
    t.Knowledge[(int)branch]=true;
}

static Town EasyStart(int seed=0,Valley map=Valley.Meadow) => Town.NewSettlement(seed,map,Difficulty.Easy);

{
    var t=Town.NewValley(mode:Difficulty.Easy);
    t.SetPlanning(false);
    t.ReleaseControl();
    t.Trees.Clear();
    t.Sites.Add(new Site {Kind=Kind.Woodcutter,Complete=true,X=-7,Z=4});
    t.Sites.Add(new Site {Kind=Kind.Sawmill,Complete=true,X=-4,Z=-1});
    t.Sites.Add(new Site {Kind=Kind.HaulingPost,Complete=true,Z=-5});
    t.Sites.Add(new Site {Kind=Kind.Farm,Complete=true,X=5});
    t.GrainSeeds=0;
    t.Sites[1].Stores[(int)Good.Log]=3;
    Check(t.HaulerAt(1)==t.Workers[7] && t.SetHaulers(2) && t.AssignHauler(2,7) &&
        t.HaulerAt(1)==t.Workers[6] && t.Workers.Count(t.IsHauler)==2,"Automatic cover skips a named position");
    Check(t.PostCrew(t.Sites[3])==CrewState.Ready,"An automatic position is available");
    Check(t.AssignHut(1,1) && t.AssignHut(4,2,true) && !t.AssignHauler(1,1) &&
        !t.AssignHauler(1,2) && !t.AssignHauler(1,t.Adventurer) && !t.AssignHauler(1,7) &&
        t.AssignHauler(1,3) && !t.AssignHut(4,3) && t.ValidHauling(),"Exclusive hauling appointments");
    Check(t.SetHaulers(1) && t.Workers[7].HaulSlot==0 && t.HaulerAt(1)==t.Workers[3],"Remove only last position");
    var opts=new JsonSerializerOptions { IncludeFields=true,IgnoreReadOnlyProperties=true };
    Town CopyCrew() => JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,opts),opts);
    var bad=CopyCrew();
    bad.Workers[5].HaulSlot=1;
    Check(!bad.ValidHauling(),"Duplicate position");
    var rest=CopyCrew();
    rest.DayTick=Town.NightTick;
    rest.Tick(2);
    Check(rest.HaulerAt(1)==rest.Workers[3] && !rest.Workers.Any(w=>w.Task==Work.FetchLog),"No substitute during rest");
    Check(rest.PostCrew(rest.Sites[3])==CrewState.Unavailable,"A sleeping appointment cannot leave");
    rest.DayTick=Town.DaySeconds*20-1;
    Until(rest,()=>rest.Workers[3].Task==Work.FetchLog);
    var leave=CopyCrew();
    leave.Workers[3].Warnings=Town.WarningLimit;
    leave.DayTick=Town.DaySeconds*20-1;
    leave.Tick(.05f);
    Check(leave.Villagers==7 && leave.HaulerAt(1).HaulSlot==0 && leave.ValidHauling(),"Departure reopens the position");
    t.Tick(.05f);
    Check(t.Workers[3].Task==Work.FetchLog && t.AssignHauler(1,4),"Change before pickup");
    t.Sites[3].SupplyHall=true;
    t.Tick(.05f);
    Check(!t.Workers.Any(w=>w.Task==Work.FetchHall) && t.Sites[1].Logs==3,"One crew position, one pickup");
    Until(t,()=>t.Workers[3].Task==Work.HaulLog);
    t=CopyCrew();
    Check(t.HaulerAt(1)==t.Workers[4] && t.TripCarrier(1)==t.Workers[3] && t.ValidHauling(),"Restore carrier and successor");
    Check(t.PostCrew(t.Sites[3])==CrewState.Away,"Replacement waits for the previous trip");
    var spare=CopyCrew();
    Check(spare.SetHaulers(2) && spare.AssignHauler(2,5) && spare.PostCrew(spare.Sites[3])==CrewState.Ready,
        "An extra idle position keeps the post available");
    spare.Suspend(3);
    Check(spare.PostCrew(spare.Sites[3])==CrewState.Suspended && spare.TripCarrier(1)==spare.Workers[3],
        "Closing the post leaves the mill run intact");
    bad=CopyCrew();
    bad.Workers[5].Task=Work.FetchHall;
    bad.Workers[5].HaulTrip=1;
    Check(!bad.ValidHauling(),"Reject duplicate trips");
    var paused=CopyCrew();
    paused.Suspend(2);
    Check(paused.ValidHauling() && paused.TripCarrier(1)==paused.Workers[3],"Diverted cargo retains its carrier");
    Until(paused,()=>paused.Available(Good.Log)==1);
    Check(paused.Sites[2].Logs==0 && paused.Sites[1].Logs==2 && paused.ValidHauling(),"Divert exactly one load");
    Until(t,()=>t.Sites[2].Logs==1);
    Check(t.Workers[4].Task==Work.FetchHall && t.Sites[1].Logs==2,"Successor starts after delivery");
    SeedResearch(t,Study.Handcarts);
    Until(t,()=>t.Workers[4].CartLog);
    Check(t.AssignHauler(1,5) && t.SetHaulers(0) && !t.Workers.Any(t.IsHauler),"Stop crew during loaded return");
    Check(t.PostCrew(t.Sites[3])==CrewState.Away,"Loaded return still in progress");
    t=CopyCrew();
    Until(t,()=>t.Available(Good.Log)==2);
    Check(t.Sites[1].Logs==0 && t.TripCarrier(1)==null && t.ValidHauling(),"Two logs arrive once at the hall");
    Check(t.PostCrew(t.Sites[3])==CrewState.Unavailable,"No porter after final delivery");
    Check(t.SetHaulers(1) && t.AssignHauler(1,5) && t.AutomaticHauler(1) && t.HaulerAt(1)==t.Workers[7],"Dismiss to automatic");
    Console.WriteLine("Passed named haulers, automatic coverage, rest and physical custody through reassignment.");
}

var scout = new Town();
Check(Town.Width==770 && scout.Inside(-385,-385) && scout.Inside(384,384) && !scout.Inside(385,0) && !scout.Inside(0,-386), "Expanded bounds");
Check(scout.Known(0,0) && !scout.Known(-30,20) && !scout.CanPlace(Kind.Farm,-30,20) &&
    !scout.BuildRoad(-5,0,-30,0) && !scout.Road(-5,0) &&
    !scout.Decorate(Town.Fine(-30),Town.Fine(20),PlotKind.Flowers), "Unknown ground rejects development");
scout.TakeControl(0);
Check(scout.Tend(Town.Fine(19),Town.Fine(13),PlotKind.Gather)=="Explore this ground first" &&
    !scout.CanPlace(Kind.Cottage,-12,0), "No remote gathering or partly unseen yard");
Check(scout.MoveTo(-30,20)=="" && !scout.Known(-30,20),"Orders do not reveal their destination");
Until(scout,()=>!scout.HasTarget);
Check(scout.Known(-30,20) && !scout.Known(30,-20),"Reveal only travelled land");
Explore(scout,0,1);
Check(scout.CanPlace(Kind.Farm,-30,20) && scout.BuildRoad(-30,20,-34,20), "Discovered land stays usable");
var courier = new Town();
Check(courier.Place(Kind.Farm,-11,0) && !courier.Known(-17,1), "Known worksite beside mist");
Until(courier,()=>courier.Known(-17,1));
Check(courier.Controlled<0 && !courier.Known(17,1),"An autonomous worker uncovers only its route");
Console.WriteLine("Passed exploration, remote construction restrictions and outer roads.");

{
    var t=new Town();
    // Grow the rack from real cuts with timber still standing at capacity.
    for(int x=-5;x<=-2;x++)
    for(int z=6;z<=10;z++)
        if(t.GardenGround(x,z) && t.CanRoad(x,z))
            t.Trees.Add(new Plot {Kind=PlotKind.Sapling,GX=Town.Fine(x),GZ=Town.Fine(z),Growth=1,Ripe=true});
    Check(t.Place(Kind.Woodcutter,-7,4) && t.Haulers==1,"Default timber crew");
    var rack=t.Sites[1];
    Until(t,()=>t.Carried(Good.Log)==1);
    Check(rack.Logs==0 && t.Available(Good.Log)==0,"Nothing on the rack before arrival");
    int seeds=t.FirSeeds;
    Until(t,()=>rack.Logs==1);
    Check(t.FirSeeds==seeds+1 && t.Carried(Good.Log)==0,"Seed and first log arrive together");
    Until(t,()=>rack.Logs==2);
    Until(t,()=>rack.Logs==Site.LogCapacity);
    t.Tick(40);
    Check(t.Available(Good.Log)==0 && rack.Logs==18 && !t.Workers.Any(w=>w.Task==Work.Chop),"No overflow or automatic hall deliveries");
    t.Haulers=0;
    Check(t.Place(Kind.Sawmill,-8,-1),"Order mill");
    Until(t,()=>t.Sites[2].Complete);
    var mill=t.Sites[2];
    t.Tick(20);
    Check(rack.Logs==18 && mill.Logs==0,"No unstaffed delivery");
    t.Haulers=1;
    Until(t,()=>t.Workers.Any(w=>w.Task==Work.FetchLog));
    Check(rack.Logs==18 && t.Workers.Count(t.IsHauler)==1 && t.IsHauler(t.Workers.First(w=>w.Task==Work.FetchLog)),
        "Named hauler reserves the log without removing it");
    Until(t,()=>t.Workers.Any(w=>w.Task==Work.HaulLog));
    var hauler=t.Workers.First(w=>w.Task==Work.HaulLog);
    Check(hauler.X==rack.X && hauler.Z==rack.Z+1 && rack.Logs==17 && hauler.Cargo==Good.Log,"Pickup at rack");
    t.Haulers=0;
    Until(t,()=>mill.Logs==1);
    Check(hauler.X==mill.X && hauler.Z==mill.Z+1 && t.Available(Good.Log)==0,"Finish current delivery at mill");
    Until(t,()=>t.Available(Good.Plank)>=3);
    Check(mill.Logs==0,"Mill consumes one log");
}
{
    var t=new Town { Haulers=0 };
    Check(t.TakeControl(0) && t.Place(Kind.Woodcutter,-7,4) && t.Place(Kind.Sawmill,-8,-1),"Resident timber sites");
    var w=t.Workers[0];
    var rack=t.Sites[1];
    var mill=t.Sites[2];
    rack.Complete=mill.Complete=true;
    t.Trees.Clear();
    Check(w.Add(Good.Log,2,true) && !t.DeliverLog(rack),"No remote stacking");
    int seeds=t.FirSeeds;
    t.MoveTo(rack.X,rack.Z+1);
    Until(t,()=>t.AtGate(rack));
    w.X+=1.75f;
    Check(t.DeliverLog(rack) && t.TakeLog(rack) && !t.TakeLog(rack) && rack.Logs==0 && t.FirSeeds==seeds+1,"Stack and take once");
    t.MoveTo(mill.X,mill.Z+1);
    Until(t,()=>t.AtGate(mill));
    w.X-=1.75f;
    Check(t.DeliverLog(mill) && t.CanDeliverLog(mill) && w.Count(Good.Log)==1 && t.FirSeeds==seeds+2,"One mill input with spare slots");
    SeedResearch(t,Study.Sawing);
    Check(t.Place(Kind.Warehouse,5,0),"Warehouse site");
    var warehouse=t.Sites[3];
    warehouse.Complete=true;
    t.MoveTo(5,1);
    Until(t,()=>t.AtGate(warehouse));
    Check(t.DeliverLog(warehouse) && t.Available(Good.Log)==1 && t.FirSeeds==seeds+2,"Warehouse shares stock without seed duplication");
    rack.Stores[(int)Good.Log]=3;
    Check(t.Demolish(1) && t.Recoveries.Count(r=>r.Good==Good.Log)==3,"Rack demolition salvages each log");
}
{
    var t=new Town { Haulers=2 };
    Check(t.Place(Kind.Woodcutter,-7,4) && t.Place(Kind.Sawmill,-8,-1) && t.Place(Kind.Sawmill,4,-10),"Two mills");
    foreach(var s in t.Sites) s.Complete=true;
    t.Trees.Clear();
    var rack=t.Sites[1];
    rack.Stores[(int)Good.Log]=1;
    t.Tick(.05f);
    Check(t.Workers.Count(w=>w.Task==Work.FetchLog)==1,"No double booking of the last log");
    rack.Stores[(int)Good.Log]++;
    t.Tick(.05f);
    Check(t.Workers.Count(w=>w.Task==Work.FetchLog)==2,"Two haulers can supply two mills");
    t.Suspend(1);
    t.Tick(.05f);
    Check(rack.Logs==2 && !t.Workers.Any(w=>w.Task==Work.FetchLog),"Interrupted collections leave both logs in place");
    t.Suspend(1);
    Until(t,()=>t.Workers.Any(w=>w.Task==Work.HaulLog));
    var logCarrier=t.Workers.First(w=>w.Task==Work.HaulLog);
    t.Suspend(logCarrier.SiteIndex);
    Check(logCarrier.Task==Work.Back && logCarrier.Cargo==Good.Log,"Interrupted cargo remains in custody");
}
Console.WriteLine("Passed visible timber custody, direct mill hauling, rack capacity and resident transfers.");

var town = new Town();
Check(town.Available(Good.Plank) == 5 && town.Available(Good.Stone) == 3, "Starting supplies");
Check(!town.Place(Kind.Farm, 1, 1) && !town.Place(Kind.Quarry, 7, 0), "Invalid parcels");
Check(town.Place(Kind.Bakery, 5, 4), "Order bakery");
Until(town, () => town.Carried(Good.Plank) == 1);
town.Suspend(1);
Check(town.Carried(Good.Plank) == 1, "Teleport on suspension");
Until(town, () => town.Available(Good.Plank) == 5);
town.Suspend(1);
Until(town, () => town.Sites[1].Complete);
Check(town.Place(Kind.Farm, 0, -6), "Farm");
town.Sites[2].MayorField=true;
town.Tick(60);
Check(!town.Sites[2].Complete && town.Available(Good.Plank) == 4, "Protect timber startup");
Check(town.Place(Kind.Woodcutter, -7, 4) && town.Place(Kind.Sawmill, -8, -1), "Timber works");
Check(town.Place(Kind.Windmill, 5, -4) && town.Place(Kind.Quarry, -9, -5), "Stone and grain");
town.Prioritize(5);
Until(town, () => town.Carried(Good.Log) > 0);

var options = new JsonSerializerOptions { IncludeFields = true, IgnoreReadOnlyProperties = true };
{
    var t=new Town();
    Check(!t.Place(Kind.Kiln,-5,0) && !t.Place(Kind.Blacksmith,5,0),"Metalwork pair starts locked");
    t.Sites.Add(new Site {Kind=Kind.School,Complete=true,Z=-6});
    Check(!t.BuyKnowledge(Study.Metalworking) && t.AssignScholar(),"Earn for metalworking");
    Until(t,()=>t.InsideAtWork(t.Sites[1])?.Task==Work.Studying);
    Until(t,()=>t.BuyKnowledge(Study.Metalworking));
    t.PauseStudy();
    Check(t.ValidStudy() && t.Demolish(1),"Retain both plans after school demolition");
    t.SetStock(Good.Plank,t.Available(Good.Plank)+1); // Four starter planks stay protected for the timber chain.
    Check(t.Place(Kind.Kiln,-5,0) && t.Place(Kind.Blacksmith,5,0),"Place both workshops");
    Until(t,()=>t.Sites[1].Complete && t.Sites[2].Complete);
    Check(!t.OrderBatch(1) && !t.OrderBatch(2),"Missing inputs block orders");
    Check(t.Sites[1].Shift.Last==SiteActivity.Order && t.Sites[2].Shift.Last==SiteActivity.Order,"Unrequested batches");
    t.Ore=4;
    t.SetStock(Good.Log,1);
    Check(t.OrderBatch(1) && !t.OrderBatch(1),"Only one firing");
    Until(t,()=>t.Workers.Exists(w=>w.Task==Work.Fire));
    Check(t.InsideAtWork(t.Sites[1])==null,"No kiln fire while carrying fuel");
    Check(t.Carried(Good.Log)==1 && t.Charcoal==0 && t.ValidIndustry(),"Real log leaves hall");
    t.Suspend(1);
    Until(t,()=>t.Available(Good.Log)==1);
    Check(t.Charcoal==0,"Interrupted kiln returns log");
    t.Suspend(1);
    Check(t.OrderBatch(1),"Restart kiln");
    Until(t,()=>t.Workers.Exists(w=>w.Metal==MetalLoad.Charcoal));
    Check(t.Charcoal==0 && !t.OrderBatch(2),"No spending charcoal in transit");
    t=JsonSerializer.Deserialize<Town>(Save(t),options);
    Check(t.ValidIndustry(),"Save mid-delivery");
    Check(t.Sites[1].Shift.Made==2 && t.Sites[1].Shift.Ticks(SiteActivity.Burning)>0 &&
        t.Sites[1].Shift.Ticks(SiteActivity.Delivery)>0,"Kiln completed two before hall delivery");
    Until(t,()=>t.Charcoal==2);
    Check(t.OrderBatch(2),"Order iron");
    Until(t,()=>t.InsideAtWork(t.Sites[2])?.Task==Work.Fire);
    Until(t,()=>t.Workers.Exists(w=>w.Metal==MetalLoad.Charge));
    t.TakeControl(t.Workers.FindIndex(w=>w.Metal==MetalLoad.Charge));
    Until(t,()=>t.Ore==4);
    Check(t.Charcoal==2 && t.Iron==0,"Takeover returns raw materials");
    t.ReleaseControl();
    for(int i=1;i<=2;i++)
    {
        Check(t.OrderBatch(2),"One smelt");
        Until(t,()=>t.Workers.Exists(w=>w.Metal==MetalLoad.Iron));
        Check(t.Sites[2].Shift.Made==i && t.Sites[2].Shift.Ticks(SiteActivity.Smelting)>0,"Iron production recorded once");
        if(i==2) Check(t.Demolish(2),"Clear smithy during return");
        Until(t,()=>t.Iron==i);
    }
    Check(t.Charcoal==0 && t.Ore==0 && t.Available(Good.Log)==0 && t.ValidIndustry(),"One log and four ore give two iron");
    var hall=EasyStart();
    hall.Ore=4;
    hall.SetStock(Good.Log,2);
    Check(hall.Refine() && hall.Refine() && hall.Iron==t.Iron && hall.Available(Good.Log)==0,"Original forge takes two logs");
}
{
    var t=new Town();
    SeedResearch(t,Study.Metalworking);
    foreach(int x in new[]{-5,5}) t.Sites.Add(new Site {Kind=Kind.Kiln,Complete=true,X=x});
    t.SetStock(Good.Log,1);
    foreach(var w in t.Workers) w.Task=Work.Standby;
    Check(t.OrderBatch(1) && t.OrderBatch(2),"Competing requests");
    t.Tick(2);
    Check(t.Sites[1].Shift.Last==SiteActivity.Labour,"Ordered kiln needs labour");
    Check(t.Available(Good.Log)==1 && t.Charcoal==0,"No unstaffed firing");
    t.Workers[0].Task=t.Workers[1].Task=Work.Idle;
    t.Tick(.05f);
    Check(t.Carried(Good.Log)==1 && t.Sites[2].BatchOrdered && t.ValidIndustry(),"One exclusive load");
    Check(t.Sites[2].Shift.Last==SiteActivity.Logs,"Second order lacks hall fuel");
    t.CancelBatch(2);
    Check(!t.Sites[2].BatchOrdered && t.Demolish(1),"Cancel pending and recover dispatched");
    Until(t,()=>t.Available(Good.Log)==1);
    t.Charcoal=-1;
    Check(!t.ValidIndustry(),"Reject negative charcoal");
}
Console.WriteLine("Passed paired kiln and smithy, half fuel, batch custody and interruptions.");
{
    var t=new Town();
    t.Sites.Add(new Site {Kind=Kind.School,Complete=true,X=-5});
    Check(t.AssignScholar(),"Start earning");
    Until(t,()=>t.BuyKnowledge(Study.Smoking));
    t.PauseStudy();
    t.Fish=2;
    Check(!t.SmokeFish() && t.Fish==2,"No free fuel");
    t.SetStock(Good.Log,1);
    Check(t.SmokeFish() && !t.SmokeFish() && t.Fish==0 && t.Available(Good.Log)==0 && t.SmokedFish==3,"Smoke exactly one batch");
    t.PackedSupper=true;
    t.DayTick=Town.SupperTick-1;
    t.Tick(.05f);
    Check(t.SmokedFish==3,"Packed supper saves smoked fish");
    t.Fish=7;
    t.DayTick=Town.SupperTick-1;
    t.Tick(.05f);
    Check(t.SmokedFish==2 && t.Fish==0 && t.LastSupper==8,"Use fresh fish then keep surplus smoked portions");
    t.Knowledge[(int)Study.Smoking]=false;
    Check(!t.ValidStudy(),"Reject smoked portions without purchase");
}
{
    var t=new Town();
    SeedResearch(t,Study.Sawing);
    Check(t.Place(Kind.Woodcutter,-7,4),"Nursery shed");
    var shed=t.Sites[1];
    shed.Complete=true;
    SeedResearch(t,Study.Nursery);
    t.Trees.Clear();
    t.FirSeeds=6;
    t.Tick(6);
    Check(t.Trees.Count==0 && t.FirSeeds==6,"Learning forestry never makes a cutter plant");
}
{
    var t=new Town {Haulers=2};
    SeedResearch(t,Study.Handcarts);
    Check(t.Place(Kind.Woodcutter,-7,4) && t.Place(Kind.Sawmill,-8,-1) && t.Place(Kind.Sawmill,4,-10),"Shared rack");
    foreach(var s in t.Sites) s.Complete=true;
    t.Trees.Clear();
    t.Sites[1].Stores[(int)Good.Log]=2;
    t.Tick(.05f);
    Check(t.Workers.Count(w=>w.Task==Work.FetchLog)==2,"Two mills booked a pickup");
    Until(t,()=>t.Carried(Good.Log)>0);
    Check(!t.Workers.Any(w=>w.CartLog),"Do not take the other hauler's log");
    Until(t,()=>t.Sites[2].Logs==1 && t.Sites[3].Logs==1);
    Check(t.Sites[1].Logs==0,"One log per mill when both are reserved");
}
foreach(bool interrupt in new[]{false,true})
{
    var t=new Town {Haulers=2};
    SeedResearch(t,Study.Handcarts);
    Check(t.Place(Kind.Woodcutter,-7,4) && t.Place(Kind.Sawmill,-8,-1) && t.Place(Kind.Sawmill,4,-10),"Cart fixture");
    foreach(var s in t.Sites) s.Complete=true;
    t.Trees.Clear();
    t.Sites[1].Stores[(int)Good.Log]=3;
    Until(t,()=>t.Workers.Any(w=>w.CartLog));
    t=JsonSerializer.Deserialize<Town>(Save(t),options);
    var cart=t.Workers.First(w=>w.CartLog);
    int mill=cart.SiteIndex;
    Check(t.Carried(Good.Log)+t.Sites[1].Logs==3 && t.ValidStudy(),"Loaded cart survives save");
    if(interrupt)
    {
        t.Suspend(mill);
        t.Suspend(mill==2 ? 3 : 2);
        Until(t,()=>t.Available(Good.Log)>=2);
        Check(t.Balance(Good.Log)==3 && !cart.CartLog,"Interrupted carts return both logs");
    }
    else
    {
        Until(t,()=>t.Sites[mill].Logs==2);
        Check(t.Balance(Good.Log)==3 && !cart.CartLog,"Double delivery preserves timber");
    }
}
Console.WriteLine("Passed practical research, smoked supper, nursery and two-log cart custody.");
{
    var t=new Town();
    var oven=new Site { Kind=Kind.Bakery, Complete=true, X=-5 };
    t.Sites.Add(oven);
    t.Tick(.05f);
    Check(t.Today.Ticks(SiteActivity.Flour)==1,"No flour at the hall");
    t.SetStock(Good.Flour,1);
    foreach(var person in t.Workers) person.Task=Work.Standby;
    t.Tick(.05f);
    Check(t.Today.Ticks(SiteActivity.Labour)==1,"Flour available without a worker");
    t.Workers[0].Task=Work.Idle;
    t.Tick(.05f);
    Check(t.Today.Ticks(SiteActivity.Delivery)==1 && t.Balance(Good.Flour)==1 && t.Carried(Good.Flour)==1,"Assigned flour still belongs to village");
    Until(t,()=>t.Today.Baked==2);
    Check(t.Today.Ticks(SiteActivity.Baking)>0 && t.Balance(Good.Bread)==2 && t.Balance(Good.Flour)==0,"One batch includes held and carried bread");
    Until(t,()=>t.Available(Good.Bread)==2);
    t.DayTick=Town.SupperTick-1;
    t.Tick(.05f);
    Check(t.Today.Supper==2 && t.Balance(Good.Bread)==0,"Bread leaves at supper");
    t.DayTick=Town.DaySeconds*20-1;
    t.Tick(.05f);
    t=JsonSerializer.Deserialize<Town>(Save(t),options);
    Check(t.ValidEconomy() && t.Yesterday.Baked==2 && t.Yesterday.Supper==2 && t.Today.Baked==0 &&
        t.Balance(Good.Bread,true)==0 && t.Balance(Good.Bread)==0,"Daily figures survive dawn and restore");
    t.Today.Time=null;
    Check(!t.ValidEconomy(),"Reject broken economy report");
    foreach(Valley valley in Enum.GetValues<Valley>())
        Check(Town.NewValley(1,valley).Balance(Good.Stone)==0,"Map bonus belongs in opening stock");
}
{
    var t=EasyStart();
    Check(t.Transfer(Good.Stone,true) && t.Balance(Good.Stone)==-1 && t.Flow(0,Good.Stone).Personal==-1 &&
        t.Transfer(Good.Stone,false) && t.Flow(0,Good.Stone).Personal==0 && t.Balance(Good.Stone)==0,"Personal boundary changes village stock once");
    t=new Town();
    var oven=new Site { Kind=Kind.Bakery, Complete=true, X=-5 };
    t.Sites.Add(oven);
    t.SetStock(Good.Bread,t.SpaceFor(Good.Bread));
    t.Tick(.05f);
    oven.Suspended=true;
    t.Tick(.05f);
    Check(t.Today.Ticks(SiteActivity.Full)==1 && t.Today.Ticks(SiteActivity.Paused)==1,"Distinct full and suspended oven time");
    t.SetStock(Good.Bread,0);
    t.SetStock(Good.Flour,1);
    oven.Suspended=false;
    Until(t,()=>t.Today.Baked==2);
    Check(t.Balance(Good.Bread)==2 && t.Balance(Good.Flour)==0 &&
        t.Today.Time.Sum()==t.DayTick,"Two loaves per flour and one state per oven tick");
}
{
    var t=new Town();
    t.Sites.Add(new Site { Kind=Kind.School, Complete=true, X=-5 });
    Check(t.AssignScholar(),"Staff first slot");
    Until(t,()=>t.Attending==1);
    int before=t.KnowledgeTicks;
    t.Tick(.05f);
    Check(t.KnowledgeTicks==before+1 && t.AssignScholar() && t.AssignScholar() &&
        !t.AssignScholar() && t.Scholars==3 && t.Attending==1,"Three slots, independent travel");
    Until(t,()=>t.Attending==3);
    t=JsonSerializer.Deserialize<Town>(Save(t),options);
    before=t.KnowledgeTicks;
    t.Tick(.05f);
    Check(t.ValidStudy() && t.KnowledgeTicks==before+3,"All three work after restore");
    t.PauseStudy();
    t.Tick(.05f);
    Check(t.Attending==2 && t.KnowledgeTicks==before+5,"Release one scholar");
    t.Suspend(1);
    Check(t.Scholars==0 && t.ValidStudy(),"Suspension releases the whole team");
}
Console.WriteLine("Passed bread deliveries, daily balances and three scholar positions.");
{
    var t=new Town();
    Check(!Town.NewValley().AssignScholar() && !t.AssignScholar(),"Staffing requires hall and school");
    Check(!t.AssignScholar() && t.SchoolIndex<0 && !t.ScholarPresent &&
        !t.Place(Kind.Fishery,5,4) && !t.Place(Kind.Warehouse,-5,0),"School missing and projects locked");
    t.Sites.Add(new Site {Kind=Kind.Warehouse});
    Check(!t.ValidStudy(),"Reject checkpoint with unlearned building");
    t.Sites.RemoveAt(1);
    Check(t.Place(Kind.School,0,-6) && t.SchoolIndex==1 && !t.Place(Kind.School,5,0) &&
        !t.AssignScholar(),"Only one school and no study during construction");
    Until(t,()=>t.Sites[1].Complete);
    Check(t.Available(Good.Plank)==4 && t.Available(Good.Stone)==3,"School costs one plank");
    foreach(var person in t.Workers) person.Task=Work.Back;
    Check(!t.AssignScholar(),"Busy workers cannot study");
    t.Workers[2].Task=Work.Idle;
    Check(t.AssignScholar() && t.Scholar==2,"Reserve the available scholar");
    t.Tick(.05f);
    Check(!t.ScholarPresent && t.KnowledgeTicks==0 && t.ValidStudy(),"No study en route");
    t=JsonSerializer.Deserialize<Town>(Save(t),options);
    Until(t,()=>t.ScholarPresent);
    Until(t,()=>t.KnowledgeTicks>0);
    t.Suspend(1);
    Check(t.Scholar<0 && !t.AssignScholar() && t.ValidStudy(),"Suspension releases the scholar");
    t.Suspend(1);
    Check(t.AssignScholar(),"Restaff reopened school");
    Check(t.KnowledgeTicks==1,"Preserve fractional point");
    t.PauseStudy();
    t=JsonSerializer.Deserialize<Town>(Save(t),options);
    t.Tick(.05f);
    Check(t.ValidStudy() && t.Scholar<0 && t.KnowledgeTicks==1,"Restore paused study");
    Check(t.AssignScholar(),"Resume study");
    t=JsonSerializer.Deserialize<Town>(Save(t),options);
    Check(t.ValidStudy() && t.Scholar>=0,"Restore staffed study");
    Until(t,()=>t.BuyKnowledge(Study.Practice));
    Check(!t.BuyKnowledge(Study.Practice) && t.Scholar>=0,"No double purchase");
    Check(t.CanPlace(Kind.Fishery,5,4) && !t.CanPlace(Kind.Warehouse,-5,0),"Practice opens only the fisher hut");
    int scholar=t.Scholar;
    Until(t,()=>t.KnowledgeTicks>0);
    Check(t.TakeControl(scholar) && t.Scholar<0,"Direct control releases scholar");
    t.ReleaseControl();
    Check(t.AssignScholar(),"Resume sawing");
    Until(t,()=>t.BuyKnowledge(Study.Sawing));
    Check(t.CanPlace(Kind.Warehouse,-5,0),"Timber branch opens warehouse");
    Until(t,()=>t.KnowledgeTicks>0);
    Until(t,()=>t.ScholarPresent);
    Check(t.Demolish(1) && t.Scholar<0 && t.SchoolIndex<0 && t.ValidStudy() &&
        !t.AssignScholar() && t.KnowledgeTicks>0,"Demolition releases scholar and retains work");
    Until(t,()=>t.Available(Good.Plank)==5);
    Check(t.Place(Kind.School,0,-6),"Rebuild school");
    Until(t,()=>t.Sites[1].Complete);
    Check(t.AssignScholar(),"Resume at new school");
    Until(t,()=>t.BuyKnowledge(Study.Milling));
    t.PauseStudy();

    var saw=new Site { Kind=Kind.Sawmill,Complete=true,X=5,Z=2 };
    var mill=new Site { Kind=Kind.Windmill,Complete=true,X=-5,Z=2 };
    t.Sites.Add(saw);
    t.Sites.Add(mill);
    saw.Stores[(int)Good.Log]=1;
    mill.Stores[(int)Good.Grain]=1;
    t.MillGifts=1;
    Until(t,()=>t.Available(Good.Plank)==8 && t.Available(Good.Flour)==2);
    Check(t.MillGifts==0 && t.ValidStudy() && t.Scholar<0,"Workshop bonuses stack with the mill gift");
    t.Workers[0].Task=Work.Studying;
    Check(!t.ValidStudy(),"Reject scholar at the wrong site");
    Console.WriteLine("Passed banked knowledge, handoff, recovery and workshop bonuses.");
}
{
    var t=EasyStart();
    t.SetPlanning(false);
    t.Finds.Clear();
    Check(t.Tend(Town.Fine(4),Town.Fine(4),PlotKind.Plant)=="","Plant by hand");
    t.Tick(10);
    t.CarryOn();
    t.Tick(40);
    Check(t.Plots.Count==1 && t.Plots[0].Ripe && !t.DeliveredGrain && t.GrainSeeds==3,"Leave hand planting and starting seeds alone");
    Check(t.GuidePlant(Town.Fine(5),Town.Fine(4))=="","Guide a second planting");
    t.Tick(50);
    Check(t.DeliveredGrain && t.Plots[0].Ripe && !t.Plots[0].Tended,"Only harvest the guided bed");
    t.Hold();
    t.Tick(30);
    Check(!t.HasTarget && !t.Independent,"Hold stops the routine");
}
foreach (Valley map in Enum.GetValues<Valley>())
foreach (Difficulty mode in Enum.GetValues<Difficulty>())
{
    var t=Town.NewValley(3,map,mode);
    t.CarryOn();
    var patch=t.Finds[0];
    t.Tick(12);
    Check(!t.Finds.Contains(patch) && t.Plots.Any(p=>p.Tended) && t.GrainSeeds==3+patch.GrainSeeds,"Gather then spend a real seed");
    t=JsonSerializer.Deserialize<Town>(Save(t),options);
    t.Tick(Town.DaySeconds-12);
    Check(t.DeliveredGrain && t.Sites.Count>1 && t.Independent && t.Day==2,$"Garden and construction progress together on {map} {mode}");
    // A ripe bed at dawn can already have put a load in the resident's hands.
    Until(t,()=>t.Workers[t.Controlled].Task==Work.Manual);
    t.Tick(.2f,1,0);
    t.Tick(5);
    Check(!t.Independent && !t.HasTarget,$"Direct steering holds on {map} {mode}");
    t.SetPlanning(false);
    Check(!t.TakeControl(1) && t.Steward==-1 && !t.Planning && t.GuidingHero,"Inspect without appointing a mayor");
    t=JsonSerializer.Deserialize<Town>(Save(t),options);
    Check(!t.Planning && !t.Independent && t.SetPlanning(true),"Restore both choices");
}

Console.WriteLine("Passed independent gardening, hand planting, steering and planning across all starts.");
{
    var t=Town.NewValley(mode:Difficulty.Easy);
    t.SetPlanning(false);
    Check(t.SetFocus(ResidentFocus.Gather),"Choose seed gathering");
    t.Tick(45);
    Check(t.FoundSeeds && t.Plots.Count==0 && t.GrainSeeds>4,"Gather focus keeps seed and does not sow");
    t.Hold();
    Check(t.Tend(Town.Fine(4),Town.Fine(4),PlotKind.Plant)=="","Plant for harvest focus");
    t.Tick(42);
    int seeds=t.GrainSeeds;
    Check(t.Plots.Single().Ripe,"Ripe focus fixture");
    Check(t.SetFocus(ResidentFocus.Harvest),"Choose harvest");
    Until(t,()=>t.Carried(Good.Grain)==1);
    Check(t.GrainSeeds==seeds && t.Available(Good.Grain)==0,"No remote credit");
    t.Hold();
    Until(t,()=>t.Available(Good.Grain)==1);
    Check(!t.Independent && t.GrainSeeds==seeds+1,"Hold keeps delivery");
    Check(t.SetFocus(ResidentFocus.Fish),"Choose fishing");
    Until(t,()=>t.Fish==1);
    t=JsonSerializer.Deserialize<Town>(Save(t),options);
    Until(t,()=>t.Fish==2);
    Until(t,()=>t.Workers[t.Controlled].Task==Work.Fishing);
    t.Hold();
    t.Tick(15);
    Check(!t.Independent && t.Fish==2 && t.Workers[t.Controlled].Task==Work.Manual,"Hold cancels next cast");
}
Console.WriteLine("Passed gather, harvest, recurring fishing, hold and restore.");

{
    var t=EasyStart();
    t.SetPlanning(false);
    var hallRoom=new RoomVisit(t.Sites[0]);
    var doorVisitor=t.Workers[t.Controlled];
    doorVisitor.X=t.Sites[0].X+2;
    doorVisitor.Z=t.Sites[0].Z;
    Check(t.CrossDoor(t.Sites[0]) && doorVisitor.FootX==t.Sites[0].GateX &&
        doorVisitor.FootZ==t.Sites[0].GateZ,"Side approach returns to the outside of the hall");
    var porter=t.Workers[t.Controlled];
    int seeds=t.FirSeeds, logs=t.Available(Good.Log);
    Check(porter.Add(Good.Log,1,true) && t.Transfer(Good.Log,false) &&
        t.Transfer(Good.Log,true,hall:hallRoom) && t.Transfer(Good.Log,false,hall:hallRoom) &&
        t.Transfer(Good.Log,true) && t.Available(Good.Log)==logs && t.FirSeeds==seeds+1,
        "One shared log exchange on either side of the door");
    porter.X+=8;
    Check(!t.Transfer(Good.Log,false,hall:hallRoom),"A stale hall visit cannot transfer remotely");
}

{
    var t=EasyStart();
    t.SetPlanning(false);
    var hallRoom=new RoomVisit(t.Sites[0]);
    hallRoom.SelectChest(hallRoom.House.StoreCell);
    Check(t.CanOpenChest(hallRoom) && t.TransferChest(false,0,false,hallRoom),"Open public slots and take a plank");
    hallRoom.SelectChest(hallRoom.House.SecondStore);
    Check(t.TransferChest(true,0,true,hallRoom) && t.Available(Good.Plank)==5,"Store in a different chest");
    Check(hallRoom.ChestSlots[0].Count==1 && t.PublicSlots==144 && RoomVisit.Valid(hallRoom.House),"Six public hall crates");
    hallRoom.SelectChest(hallRoom.House.StoreCell);
    Check(hallRoom.ChestSlots[0].Count==4 && t.TransferChest(false,0,true,hallRoom) &&
        !t.TransferChest(false,0,true,hallRoom),"Only spare timber leaves the village");
    Check(t.TransferChest(true,0,true,hallRoom) && !hallRoom.Toggle(hallRoom.House.StoreCell),"Permanent hall chest");
    Check(!t.BuildChest(hallRoom,hallRoom.House.StoreCell) && t.BuildChest(hallRoom,70) && t.PublicSlots==168 &&
        t.Available(Good.Plank)==4 && !t.BuildChest(hallRoom,63),"Build only with spare timber");
    Check(hallRoom.Toggle(71) && t.PublicSlots==144 && hallRoom.Toggle(70),"Empty chest may change access");
    hallRoom.Remove(70);
    t.SetStock(Good.Plank,8);
    t.SetStock(Good.Stone,3);
    SeedResearch(t,Study.Sawing);
    Check(t.Place(Kind.Warehouse,-5,0),"Order warehouse");
    Until(t,()=>t.Sites[1].Complete);
    var depot=new RoomVisit(t.Sites[1]);
    depot.SelectChest(depot.House.StoreCell+1);
    Check(!t.CanOpenChest(depot),"No remote warehouse");
    Explore(t,-5,1);
    var storeKeeper=t.Workers[t.Controlled];
    int seeds=t.FirSeeds;
    Check(t.CanOpenChest(depot) && !t.CanOpenChest(hallRoom) && storeKeeper.Add(Good.Log,2,true) &&
        t.TransferChest(true,0,true,depot) && t.Available(Good.Log)==2 && t.FirSeeds==seeds+2 &&
        t.TransferChest(false,0,true,depot) && t.Available(Good.Log)==0 &&
        t.TransferChest(true,0,true,depot) && t.FirSeeds==seeds+2 && !t.Sites[1].HasBelongings,
        "Warehouse uses trade stock once, never private slots");
    t=JsonSerializer.Deserialize<Town>(Save(t),options);
    depot=new RoomVisit(t.Sites[1]);
    depot.SelectChest(depot.House.StoreCell);
    Check(depot.ChestSlots[0].Count==2 && t.Take(Good.Log,1) && depot.ChestSlots[0].Count==1 &&
        t.Take(Good.Log,1) && depot.ChestSlots[0].Empty && t.Demolish(1) && !t.CanOpenChest(depot),"Village consumes restored stacks in place");
    var badHall=new Site { Kind=Kind.Hall, Complete=true };
    Check(!RoomVisit.Valid(badHall),"Reject a missing shared chest");
    badHall.Floor[hallRoom.House.StoreCell]=Furnishing.Store;
    Check(!RoomVisit.Valid(badHall),"Reject a missing second permanent chest");
    var founding=Town.NewValley();
    Check(founding.Sites[0].Floor.All(f=>f==Furnishing.None) && founding.FoundHall(),"Camp starts bare");
    Until(founding,()=>founding.HallReady);
    Check(founding.Sites[0].Floor.SequenceEqual(hallRoom.House.Floor),"Same furnished hall after building");
    foreach(var kind in new[]{Kind.Cottage,Kind.Woodcutter,Kind.Sawmill})
    {
        var testVillage=new Town();
        Check(testVillage.Place(kind,-8,0),"Furnishing fixture");
        Until(testVillage,()=>testVillage.Sites[1].Complete);
        if(kind is Kind.Woodcutter or Kind.Sawmill)
        {
            var mill=JsonSerializer.Deserialize<Town>(Save(testVillage),options).Sites[1];
            Check(!mill.Enterable && mill.HasStore && RoomVisit.Valid(mill) && mill.Chests.Count==1,"Outdoor timber site retains public storage");
            continue;
        }
        var room=new RoomVisit(testVillage.Sites[1]);
        int chest=Array.IndexOf(room.House.Floor,Furnishing.Store);
        Check(chest>=0 && RoomVisit.Valid(room.House) && room.Count==(kind==Kind.Cottage?3:1),"Furnished on completion");
        room.Remove(chest);
        testVillage=JsonSerializer.Deserialize<Town>(Save(testVillage),options);
        testVillage.Tick(1);
        Check(!testVillage.Sites[1].Floor.Contains(Furnishing.Store),"Custom layout survives reload");
    }
}
{
    var t=EasyStart();
    var room=new RoomVisit(t.Sites[0]);
    int middle=room.House.StoreCell+2*room.Width;
    room.SelectChest(middle+1);
    var w=t.Workers[t.Controlled];
    Check(w.AddOre(3) && t.TransferChest(true,0,true,room) && t.Ore==3 && !room.Toggle(middle),
        "Public ore and occupied chest protection");
    t.SetStock(Good.Log,1);
    Check(t.Refine() && room.ChestSlots[0].Count==1 && t.Ore==1,"Forge draws ore from the selected chest");
    Check(t.TransferChest(false,0,false,room) && room.Toggle(middle) && t.TransferChest(true,0,true,room)
        && t.Ore==0 && !room.CanEdit(middle),"Private ore stays separate");
    room.SelectChest(middle+2*room.Width);
    int seeds=t.GrainSeeds;
    Check(w.Add(Good.Grain,50,true) && t.TransferChest(true,0,true,room) && t.GrainSeeds==seeds+50,
        "Release fresh grain once");
    room.ChestSlots[0].Fresh=1;
    Check(!RoomVisit.Valid(room.House),"Public stacks cannot return a seed twice");
    room.House.Chests[0].Slots=null;
    Check(!RoomVisit.Valid(room.House),"Reject missing public slots");
}
Console.WriteLine("Passed furnished halls, warehouse exchange, private contents and persistent edits.");

var rooms = new Town();
Check(rooms.Place(Kind.Cottage,-5,0),"Cottage order");
var houseSite=rooms.Sites[1];
rooms.TakeControl(0);
Check(!rooms.AtDoor(houseSite),"No entry during construction");
houseSite.Complete=true;
Check(!rooms.AtDoor(houseSite),"No entry from hall");
Explore(rooms,-5,1);
Check(rooms.AtDoor(houseSite) && rooms.Beds==2,"Walk to the door");
var visit=new RoomVisit(houseSite);
Check(visit.Cells==81 && !visit.Step(0) && !visit.Place(75,Furnishing.Chest) &&
    !visit.Place(-1,Furnishing.Chest) && visit.Step(67) && !visit.Place(66,Furnishing.Chest),"Reserve door and feet");
Check(visit.Place(18,Furnishing.Bed) && !visit.Open(37) && !visit.Place(36,Furnishing.Chest) &&
    visit.Place(6,Furnishing.Bed) && !visit.Place(3,Furnishing.Bed) && visit.Place(79,Furnishing.Chest),"Bed footprints and limits");
Check(visit.Place(72,Furnishing.Chest) && visit.Anchor(73)==72,"Pick a second chest");
visit.Remove(73);
Check(visit.Open(72) && visit.Anchor(80)==79,"Remove only the selected piece");
var roomGuest=rooms.Workers[0];
visit.SelectChest(79);
Check(roomGuest.Add(Good.Log,2,true) && !rooms.TransferChest(true,0,true) &&
    rooms.TransferChest(true,0,true,visit) && visit.ChestSlots[0].Fresh==2 && roomGuest.Chest[0].Empty,"Private room storage at gate only");
roomGuest.Slots[1]=new PackSlot {Tool=Gear.Axe,Count=1,Iron=true};
roomGuest.Equipped=1;
Check(!rooms.Unequip() && !rooms.TransferChest(true,1,true,visit) && rooms.Unequip(visit) &&
    roomGuest.Slots[1].Iron && rooms.TransferChest(true,1,true,visit) && visit.ChestSlots[1].Iron,
    "Unequip at a placed chest, then store the upgraded tool explicitly");
visit.Remove(79);
Check(!visit.Open(79) && !visit.Toggle(79) && !rooms.Demolish(1),"Protect occupied private storage");
Check(visit.Place(72,Furnishing.Chest),"Another private chest");
visit.SelectChest(72);
Check(!rooms.TransferChest(false,0,true,visit),"Private contents stay in the selected chest");
visit.SelectChest(79);
Check(rooms.TransferChest(false,0,true,visit) && roomGuest.Count(Good.Log)==2,"Retrieve stored goods");
rooms.Tick(1);
Check(rooms.DayTick>=20 && rooms.AtDoor(houseSite),"Time passes during a visit");
var restoredHouse=JsonSerializer.Deserialize<Site>(JsonSerializer.Serialize(houseSite,options),options);
var restoredRoom=new RoomVisit(restoredHouse);
restoredRoom.SelectChest(79);
Check(restoredRoom.ChestSlots[1].Iron,"Private tool stays in its own chest");
Check(restoredHouse.Floor[18]==Furnishing.Bed && restoredHouse.Floor[79]==Furnishing.Chest &&
    RoomVisit.Valid(restoredHouse) && new Site().Floor[18]==Furnishing.None,"Layout belongs to this cottage");
restoredRoom.ChestSlots[1].Count=2;
Check(!RoomVisit.Valid(restoredHouse),"Reject an invalid private tool stack");
restoredRoom.ChestSlots[1].Count=1;
restoredHouse.Chests[0].Cell=restoredHouse.Chests[1].Cell;
Check(!RoomVisit.Valid(restoredHouse),"Reject duplicate private inventories");
rooms.DayTick=90*20;
Check(rooms.Place(Kind.Woodcutter,5,0) && !rooms.SleepUntilMorning(visit,79) && rooms.SleepUntilMorning(visit,18) &&
    rooms.Day==2 && rooms.Hour==7 && rooms.Minute==0 && rooms.Sites[2].Complete && rooms.AtDoor(houseSite),"Working village at dawn");
visit.Remove(18);
Check(visit.Open(37) && rooms.Beds==2,"Removing furniture preserves housing");
foreach(var type in Enum.GetValues<Kind>())
{
    var building=new Site { Kind=type,Complete=true };
    if(type==Kind.Hall) building.Furnish();
    var room=new RoomVisit(building);
    rooms.Sites.Add(building);
    var doorVisitor=rooms.Workers[rooms.Controlled];
    for(int facing=0;facing<4;facing++)
    {
        building.Facing=facing;
        if(building.Outdoor)
        {
            doorVisitor.X=building.GateX;
            doorVisitor.Z=building.GateZ;
            Check(rooms.AtGate(building) && !rooms.AtDoor(building) && rooms.NearbyBuilding()!=building,"Outdoor access "+type+" "+facing);
            continue;
        }
        if(type==Kind.Longhouse)
        {
            var end=Town.HouseEntrance(building,1);
            doorVisitor.X=end.X+2.5f*building.GateX;
            doorVisitor.Z=end.Z+2.5f*building.GateZ;
            Check(rooms.AtDoor(building),"End entrance "+facing);
            doorVisitor.X+=.01f*building.GateX;
            doorVisitor.Z+=.01f*building.GateZ;
            Check(!rooms.AtDoor(building),"Beyond veranda "+facing);
            continue;
        }
        doorVisitor.X=1.5f;
        doorVisitor.Z=-2;
        Check(rooms.AtDoor(building),"Side entrance "+type);
        doorVisitor.X=1.51f;
        Check(!rooms.AtDoor(building),"Outside radius "+type);
    }
    rooms.Sites.Remove(building);
    if(building.Outdoor) { Check(!room.Place(2,Furnishing.Chest),"No furniture outdoors"); continue; }
    Check(room.Place(2,Furnishing.Chest) && !room.Place(3,Furnishing.Chest) &&
        room.Place(0,Furnishing.Bed)==(Site.CapacityOf(type)>0),"Room access and furniture by building type");
}
{
    var t=Town.NewValley(mode:Difficulty.Easy);
    var shopVisitor=t.Workers[t.Controlled];
    var shop=new Site { Kind=Kind.Carpenter, Complete=true, X=4 };
    t.Sites.Add(shop);
    shop.Furnish();
    shopVisitor.X=2.2f;
    shopVisitor.Z=0;
    Check(t.AtDoor(t.Sites[0]) && t.NearbyBuilding()==shop && !shop.HasStore,"Nearest building without free storage");
    var workshop=new RoomVisit(shop);
    Check(workshop.Place(2,Furnishing.Chest) && !workshop.Place(6,Furnishing.Bed),"Workshop furnishings");
    workshop.SelectChest(2);
    Check(t.CanOpenChest(workshop) && RoomVisit.Valid(shop),"Off-axis chest access");
    t.HasTarget=true;
    Check(t.NearbyBuilding()==null && !t.AtDoor(shop) && !t.CanOpenChest(workshop),"No interaction while travelling");
    t.HasTarget=false;
    t.Sites.Remove(shop);
    Check(!t.AtDoor(shop),"Removed site cannot be entered");
}
{
    var sizes=new System.Collections.Generic.Dictionary<Kind,int>();
    foreach(var kind in Enum.GetValues<Kind>())
    {
        var siteRoom=new Site { Kind=kind,Complete=true };
        siteRoom.Furnish();
        if(siteRoom.Outdoor) continue;
        var inside=new RoomVisit(siteRoom);
        sizes[kind]=inside.Cells;
        Check(inside.Feet==inside.Door && inside.Open(inside.Door) && RoomVisit.Valid(siteRoom),"Accessible start "+kind);
        Check(Enumerable.Range(0,inside.Cells).Count(inside.WorkArea)==(Site.CapacityOf(kind)>0?0:6),"Permanent station "+kind);
        for(int cell=0;cell<inside.Cells;cell++)
        {
            if(inside.WorkArea(cell))
            {
                Check(!inside.Open(cell) && !inside.Place(cell,Furnishing.Chest) && !inside.CanEdit(cell),"Fixed equipment");
                continue;
            }
            if(!inside.Open(cell)) continue;
            for(int hops=0;inside.Feet!=cell;hops++)
                Check(hops<inside.Cells && inside.Step(inside.NextStep(cell)),"Route around equipment "+kind);
        }
        Check(!inside.Open(inside.Cells) && !inside.Place(inside.Width-1,Furnishing.Chest),"Floor boundary");
        if(inside.HasStation)
        {
            int before=inside.Width+inside.Width/2-2;
            Check(!inside.Place(before,Furnishing.Chest),"Second square hits workstation");
            siteRoom.Floor[before]=Furnishing.Chest;
            siteRoom.Chests.Add(new RoomChest {Cell=before});
            Check(!RoomVisit.Valid(siteRoom),"Reject saved overlap "+kind);
        }
    }
    Check(sizes[Kind.Forager]<81 && sizes[Kind.Cottage]==81 && sizes[Kind.Hall]==17*16 && sizes[Kind.Hall]>sizes[Kind.Longhouse] &&
        sizes[Kind.Farm]>81 && sizes[Kind.Longhouse]>sizes[Kind.Farm] && sizes[Kind.LoftHouse]==99,"Building scale");
    var hut=new Site { Kind=Kind.Fishery,Complete=true };
    hut.Floor[80]=Furnishing.Store;
    hut.Chests.Add(new RoomChest {Cell=80});
    Check(!RoomVisit.Valid(hut),"Reject off-floor anchors");
    Console.WriteLine("Passed all room footprints, permanent equipment, aisles and save bounds.");
}
var layout=new RoomVisit(new Site {Complete=true,Kind=Kind.Cottage});
Check(layout.Place(0,Furnishing.Bed,preview:true) && layout.Count==0 && layout.Open(10) &&
    layout.House.Floor.All(item=>item==Furnishing.None),"Preview leaves no occupancy or saved furniture");
Check(layout.Place(1,Furnishing.Chest) && !layout.Place(9,Furnishing.Chest),"Keep the corner connected");
layout.Remove(1);
Check(!layout.Place(8,Furnishing.Chest) && !layout.Place(72,Furnishing.Bed),"No wrapping or spilling");
foreach(int anchor in new[]{0,2,4,6,36,38,40,42,79})
    Check(layout.Place(anchor,Furnishing.Chest),"Allow nine reachable pieces");
Check(!layout.Place(72,Furnishing.Chest) && layout.Anchor(80)==79,"Nine pieces maximum");
for(int target=0;target<81;target++)
{
    if(!layout.Open(target)) { Check(layout.NextStep(target)==-1,"No route through furniture"); continue; }
    for(int hops=0;hops<81 && layout.Feet!=target;hops++)
        Check(layout.Step(layout.NextStep(target)),"Every step follows open floor");
    Check(layout.Feet==target && layout.NextStep(target)==-1,"Every open tile reachable");
}
var savedLayout=JsonSerializer.Deserialize<Site>(JsonSerializer.Serialize(layout.House,options),options);
Check(RoomVisit.Valid(savedLayout) && new RoomVisit(savedLayout).Count==9,"Nine chests restored");
savedLayout.Floor[1]=Furnishing.Chest;
Check(!RoomVisit.Valid(savedLayout),"Reject overlapping saved pieces");
Check(layout.NextStep(81)==-1 && !RoomVisit.Valid(new Site {Floor=new Furnishing[9]}),"Reject out-of-range and wrong dimensions");
Console.WriteLine("Passed five building interiors, walking, chest and sleep.");
string Save(Town t) => JsonSerializer.Serialize(t, options);

foreach(var land in Enum.GetValues<Valley>())
{
    var locations=new System.Collections.Generic.HashSet<(int,int)>();
    var firstLeads=new System.Collections.Generic.HashSet<Secret>();
    var loot=new System.Collections.Generic.HashSet<Good>();
    foreach(int seed in new[]{0,1,7,9,25,91,486,int.MaxValue})
    {
        var trail=Town.NewValley(seed,land,Difficulty.Hard);
        firstLeads.Add(trail.Lead(0).Kind);
        var order=new System.Collections.Generic.HashSet<Secret>();
        for(int i=0;i<3;i++)
        {
            var clue=trail.Lead(i);
            Check(order.Add(clue.Kind) && !trail.Known(clue.X,clue.Z) && !trail.AcrossRiver(clue.X,clue.Z)
                && trail.TravelTime(0,1,clue.X,clue.Z+1)>=0,"Three unique reachable secrets");
            if(clue.Kind!=Secret.Rune) loot.Add(clue.Loot);
        }
        int x=trail.RuneX,z=trail.RuneZ;
        locations.Add((x,z));
        Check(!trail.Known(x,z) && !trail.AcrossRiver(x,z) && !trail.Bank(x,z) &&
            !trail.ChooseRune(RuneGift.Cache) && !trail.ChooseRune(RuneGift.Sight),"Hidden on the home bank");
        Check(trail.MoveTo(x,z+1)=="" && !trail.Known(x,z),"Orders do not scout or collect");
        Until(trail,()=>trail.AtRune);
        Check(trail.Known(x,z) && trail.Rune==RuneGift.None && !trail.CanRoad(x,z) &&
            !trail.GardenGround(x,z) && !trail.CanPlace(Kind.Cottage,x,z),"Discover by walking and protect the carving");
        if(seed!=0) continue;
        var scoutCopy=JsonSerializer.Deserialize<Town>(Save(trail),options);
        int revision=scoutCopy.DiscoveryRevision;
        Check(scoutCopy.ChooseRune(RuneGift.Sight) && scoutCopy.DiscoveryRevision>revision &&
            scoutCopy.Workers[scoutCopy.Controlled].Count(Good.Stone)==0 && !scoutCopy.ChooseRune(RuneGift.Cache),"Sight only");
        var walker=trail.Workers[trail.Controlled];
        int stones=trail.Available(Good.Stone);
        Array.Fill(walker.Slots,new PackSlot {Good=Good.Log,Count=1});
        Check(!trail.ChooseRune(RuneGift.Cache) && trail.Rune==RuneGift.None,"Full pack leaves the discovery intact");
        walker.Slots[0]=default;
        Check(trail.ChooseRune(RuneGift.Cache) && walker.Count(Good.Stone)==1 &&
            trail.Available(Good.Stone)==stones && !trail.ChooseRune(RuneGift.Sight),"One stone, no free sight");
        var revisit=JsonSerializer.Deserialize<Town>(Save(trail),options);
        Check(revisit.Rune==RuneGift.Cache && revisit.AtRune && !revisit.ChooseRune(RuneGift.Cache),"No repeat after restore");
        foreach(var kind in new[]{Secret.Cabin,Secret.Chest})
        {
            var secret=revisit.SecretAt(kind);
            Check(!revisit.SearchSecret(kind,null),"No remote treasure");
            Explore(revisit,secret.X,secret.Z+1);
            var roomSearch=kind==Secret.Cabin ? revisit.EnterRuin() : null;
            if(kind==Secret.Cabin) Check(roomSearch!=null && !revisit.SearchSecret(kind,null) &&
                !roomSearch.Place(0,Furnishing.Bed),"Enter a ruin without claiming it");
            if(roomSearch!=null)
            {
                int cache=Array.IndexOf(roomSearch.House.Floor,Furnishing.Chest);
                roomSearch.Remove(cache);
                Check(cache>=0 && !roomSearch.Open(cache+1) && !revisit.CanOpenChest(roomSearch),
                    "The cabin cache reserves its whole footprint and stays separate from personal chests");
            }
            var seeker=revisit.Workers[revisit.Controlled];
            Array.Fill(seeker.Slots,new PackSlot {Good=Good.Log,Count=1});
            Check(!revisit.SearchSecret(kind,roomSearch) && !revisit.ClaimedSecret(kind),"No loss when full");
            seeker.Slots[0]=default;
            Check(revisit.SearchSecret(kind,roomSearch) && seeker.Count(secret.Loot)==secret.Amount &&
                !revisit.SearchSecret(kind,roomSearch),"One parcel per landmark");
            revisit=JsonSerializer.Deserialize<Town>(Save(revisit),options);
            Check(revisit.SecretAt(kind).Equals(secret) && revisit.ClaimedSecret(kind),"Same cache after restore");
        }
        Check(!revisit.TakeControl(1) && revisit.GuidingHero,"Runa retains the trail");
        Explore(revisit,x,z+1);
        Check(revisit.AtRune && !revisit.ChooseRune(RuneGift.Sight),"Outcome belongs to the valley");
    }
    Check(locations.Count>=3 && firstLeads.Count>1 && loot.Count>1,"Layout seed changes the trail");
}
Console.WriteLine("Passed three seeded discoveries, choices, pack capacity and recovery.");
{
    var camp=Town.NewValley(7,Valley.Meadow,Difficulty.Hard);
    var cabin=camp.SecretAt(Secret.Cabin);
    Explore(camp,cabin.X,cabin.Z+1);
    camp.Workers[camp.Controlled].X+=1.75f;
    var ruin=camp.EnterRuin();
    var finder=camp.Workers[camp.Controlled];
    Check(!camp.TakeLantern(ruin) && camp.SearchSecret(Secret.Cabin,ruin),"First uncover the lantern");
    Array.Fill(finder.Slots,new PackSlot {Good=Good.Log,Count=1});
    Check(!camp.TakeLantern(ruin),"Keep the lantern when full");
    finder.Slots[3]=default;
    int equipped=finder.Equipped;
    Check(!camp.TakeLantern(null) && camp.TakeLantern(ruin) && finder.Equipped==equipped &&
        !camp.TakeLantern(ruin) && camp.SelectSlot(3) && finder.Gear==Gear.Lantern,"One optional lantern");
    var lit=JsonSerializer.Deserialize<Town>(Save(camp),options);
    Check(lit.LanternCount()==1 && lit.Workers[lit.Controlled].Gear==Gear.Lantern &&
        !lit.TakeLantern(lit.EnterRuin()),"Restore unique light");
    int dir=Math.Sign(cabin.X), dest=cabin.X+dir*4;
    Check(camp.PutAwayLantern(),"Put away outdoors");
    foreach(var run in new[]{camp,lit})
    {
        Explore(run,dest,cabin.Z+1);
        Check(run.Known(dest+dir*10,cabin.Z+1)==(run==lit),"Route sight follows equipment");
        // Two tiles at the guided running pace. Keep the sample beyond unlit sight.
        for(int tick=0;tick<3;tick++) run.Tick(.05f,dir,0);
        Check(run.Known(dest+dir*11,cabin.Z+1)==(run==lit),"Stick sight follows equipment");
    }
    var hall=Town.NewValley();
    var lampOwner=hall.Workers[hall.Controlled];
    lampOwner.Slots[0]=new PackSlot {Tool=Gear.Lantern,Count=1};
    hall.Iron=1;
    Check(hall.SelectSlot(0) && !hall.Upgrade() && !hall.Recycle() && !hall.Equip(Gear.Lantern) &&
        hall.Iron==1 && hall.Unequip() && hall.TransferChest(true,0,true) && hall.LanternCount()==1 &&
        hall.TransferChest(false,0,true) && hall.SelectSlot(0),"Store without melting down the lantern");
    var friend=hall.Workers[3];
    friend.Task=Work.Idle;
    friend.X=0; friend.Z=1;
    Check(hall.ExchangeTool(3) && friend.Gear==Gear.Lantern && lampOwner.Gear!=Gear.Lantern &&
        hall.ScoutRange(friend)==7 && hall.ScoutRange(lampOwner)==7,"A neighbour cannot scout remotely");
}
Console.WriteLine("Passed cabin lantern, scouting, storage and handoff.");
foreach(var land in Enum.GetValues<Valley>())
{
    var t=Town.NewValley(17,land,Difficulty.Hard);
    Check(!t.AcrossRiver(t.PostX,Town.PostZ) && !t.AtPost &&
        !t.Trade(Good.Log,false),"Visit before dealing");
    Explore(t,t.PostX,Town.PostZ+1);
    var postGuest=t.Workers[t.Controlled];
    postGuest.X=t.PostX+2.6f;
    postGuest.Z=Town.PostZ;
    Check(!t.AtPost && t.EnterPost()==null && !t.Trade(Good.Log,false) && !t.AcceptParcel(t.Day),"Outside the post");
    postGuest.X=t.PostX+2.25f;
    var merchant=t.EnterPost();
    Check(t.AtPost && merchant!=null && merchant.Merchant && !merchant.Place(0,Furnishing.Store) &&
        !merchant.Open(merchant.HostCell),"Visit without editing the merchant room");
    Check(t.AtPost && t.Coins==0 && !t.Trade(Good.Stone,true),"Arrive without free money");
    t.SetStock(Good.Log,2);
    int seeds=t.FirSeeds;
    t.SetStock(Good.Stone,0);
    Check(t.Trade(Good.Log,false) && t.Trade(Good.Log,false) && !t.Trade(Good.Log,false) &&
        t.Coins==2 && t.Trade(Good.Stone,true) && t.Coins==0 && t.Available(Good.Stone)==1 &&
        t.Flow(0,Good.Log).Trade==-2 && t.Flow(0,Good.Stone).Trade==1 && t.FirSeeds==seeds,"Logging village buys stone without mining");
    postGuest.X=t.PostX;
    postGuest.Z=Town.PostZ+1;
    t.Sites[0].Complete=true;
    t.Sites[0].Furnish();
    t.SetStock(Good.Plank,5);
    Check(t.Trade(Good.Plank,false) && !t.Trade(Good.Plank,false) && t.Coins==2,"Protect founding planks");
    var tradeRoom=new RoomVisit(t.Sites[0]);
    Check(tradeRoom.Toggle(tradeRoom.House.StoreCell+2*tradeRoom.Width),"Reserve a private chest");
    t.SetStock(Good.Stone,t.Available(Good.Stone)+t.SpaceFor(Good.Stone));
    Check(!t.Trade(Good.Stone,true) && !t.Trade((Good)99,false) && t.Coins==2,"Refuse overflowing bins");
    Check(t.TradeIssue(Good.Stone,true)=="Stores full" &&
        tradeRoom.Toggle(tradeRoom.House.StoreCell+2*tradeRoom.Width) && t.TradeIssue(Good.Stone,true)=="","Trade uses the updated crate count");
    Check(!t.CanPlace(Kind.Cottage,t.PostX,Town.PostZ),"Keep the public entrance clear");
    foreach(var item in Enum.GetValues<Good>())
    {
        if(item==Good.None) continue;
        Check(Town.Price(item,true)>Town.Price(item,false) && Town.Price(item,false)>0,
            "Every offer has a spread");
    }
    int people=t.Villagers, supper=t.SupperCost, original=0;
    Check(t.GuidingHero && t.Workers.Count==people+1 && t.Villagers==people &&
        t.SupperCost==supper && t.Coins==2 && !t.Appoint(t.Adventurer),"One free guest with separate board");
    Check(t.TakeControl(t.Adventurer) && t.AtPost,"Take the hero directly");
    t.Workers[t.Controlled].Add(Good.Bread);
    t=JsonSerializer.Deserialize<Town>(Save(t),options);
    Check(t.Coins==2 && t.Controlled==t.Adventurer &&
        t.Workers[original].Count(Good.Bread)==0 && t.Workers[t.Controlled].Count(Good.Bread)==1,"Restore distinct hero");
    Explore(t,0,1);
    t.ReleaseControl();
    var guest=t.Workers[t.Adventurer];
    t.Tick(1);
    Check(guest.Task==Work.Standby && !t.IsHauler(guest) && t.HomeOf(guest)==null,"Wait outside workforce");
    if(t.AcrossRiver(Town.Places[0].X,Town.Places[0].Z)) t.Bridges.Add(t.CrossingZ);
    Check(t.SendHero(t.Adventurer,0) && t.ValidJourney(),"Delegate a trip to the hero");
    Until(t,()=>t.Hero==null);
    Check(guest.Task==Work.Standby && t.Slate==2,"Return from adventure");
    Check(t.TakeControl(t.Adventurer) && !t.AtPost && !t.Trade(Good.Stone,false) &&
        t.Coins==2 && !t.TakeControl(original),"Scout cannot trade remotely after a journey");
    t.ReleaseControl();
    t.Tick(Town.DaySeconds);
    Check(t.LastDiners==people && guest.MissedMeals==0 && guest.Task==Work.Standby,"Independent supper");
}
{
    var logging=new Town();
    logging.SetStock(Good.Stone,1);
    Check(logging.TakeControl(0) && logging.Place(Kind.Woodcutter,-7,4) &&
        logging.Place(Kind.Sawmill,-8,-1),"Start an independent timber economy");
    Explore(logging,logging.PostX,Town.PostZ+1);
    Until(logging,()=>logging.SparePlanks>=3 && logging.FirSeeds>0 && logging.Sites[2].Complete);
    Check(logging.Trade(Good.Plank,false) && logging.Trade(Good.Plank,false) &&
        logging.Trade(Good.Stone,true) && logging.Trade(Good.Stone,true) &&
        logging.Place(Kind.Windmill,5,0),"Pay for a windmill with village timber");
    Until(logging,()=>logging.Sites[3].Complete);
    Check(logging.Coins==0 && !logging.Sites.Exists(s=>s.Kind==Kind.Quarry),"Complete without mining");
}
Console.WriteLine("Passed independent post, logging trade, starting hero, travel and lodging.");
foreach(var land in Enum.GetValues<Valley>())
{
    var t=Town.NewValley(17,land,Difficulty.Easy);
    t.SetPlanning(false);
    int resident=0;
    t.ReleaseControl();
    Check(!t.TakeControl(resident),"No villager courier");
    Check(!t.AcceptParcel(t.Day),
        "Only Runa signs for the parcel");
    Check(t.TakeControl(t.Adventurer),"Guide Runa");
    Explore(t,t.PostX,Town.PostZ+1);
    var runa=t.Workers[t.Adventurer];
    Array.Fill(runa.Slots,new PackSlot {Good=Good.Log,Count=1});
    t.Sites[0].Complete=false;
    Check(!t.AcceptParcel(t.Day),"Wait until the hall is built");
    t.Sites[0].Complete=true;
    int posted=t.Day;
    var notice=t.ParcelTitle;
    var before=Snapshot(t);
    Check(!t.AcceptParcel(posted-1) && t.AcceptParcel(posted) && !t.AcceptParcel(posted) &&
        t.Contract==ContractState.Carrying && !t.DeliverParcel() && t.Coins==0 &&
        Snapshot(t).SequenceEqual(before) && runa.Count(Good.Log)==Town.PackSize,"One free sealed parcel outside the pack");
    var overdue=JsonSerializer.Deserialize<Town>(Save(t),options);
    overdue.DayTick=Town.DaySeconds*20-1;
    overdue.Tick(.05f);
    Check(overdue.Contract==ContractState.Open && overdue.ParcelTitle!=notice &&
        overdue.HeroReputation==0 && overdue.Coins==0 && !overdue.AcceptParcel(posted) &&
        overdue.AcceptParcel(overdue.Day),"Dawn expires an unpaid seal without accepting stale terms");
    Explore(t,0,1);
    Check(t.AtHall && t.Coins==0,"No automatic delivery");
    t.ReleaseControl();
    Check(!t.TakeControl(resident) && !t.DeliverParcel(),"No automatic or substitute delivery");
    t=JsonSerializer.Deserialize<Town>(Save(t),options);
    Check(t.ValidContract() && t.Contract==ContractState.Carrying && t.TakeControl(t.Adventurer) &&
        t.AtHall,"Only the original courier resumes at the hall");
    t.Coins=int.MaxValue-1;
    Check(!t.DeliverParcel() && t.Contract==ContractState.Carrying,"Keep the parcel if payment would overflow");
    t.Coins=0;
    Check(t.DeliverParcel() && !t.DeliverParcel() && t.Coins==2 && t.HeroReputation==1 &&
        t.Contract==ContractState.Paid,"Explicit delivery pays once");
    t=JsonSerializer.Deserialize<Town>(Save(t),options);
    Check(t.ValidContract() && !t.DeliverParcel() && t.Coins==2 && t.HeroReputation==1,"Paid remains paid");
    Explore(t,t.PostX,Town.PostZ+1);
    Check(!t.AcceptParcel(posted),"Cannot repeat a paid posting");
    t.DayTick=Town.DaySeconds*20-1;
    t.Tick(.05f);
    Check(t.AcceptParcel(t.Day) && t.HeroReputation==1 && t.ValidContract(),"New day keeps reputation");
    Check(t.HeroStanding=="Courier","First delivery grants the courier title");
    for(int count=2;count<=3;count++)
    {
        Explore(t,0,1);
        Check(t.DeliverParcel() && t.HeroReputation==count && t.Coins==count*2,"Pay once per posting");
        if(count==3) break;
        Explore(t,t.PostX,Town.PostZ+1);
        t.DayTick=Town.DaySeconds*20-1;
        t.Tick(.05f);
        Check(!t.StartSearch() && t.AcceptParcel(t.Day),"Third posting before search unlock");
    }
    t=JsonSerializer.Deserialize<Town>(Save(t),options);
    Check(t.HeroStanding=="Trusted courier" && t.ValidContract(),"Restore third-delivery title");
    Check(!t.StartSearch(),"Must hear the lead at the post");
    Explore(t,t.PostX,Town.PostZ+1);
    t.ReleaseControl();
    Check(!t.TakeControl(resident) && !t.StartSearch() && t.TakeControl(t.Adventurer),"Only Runa accepts");
    t.DayTick=Town.DaySeconds*20-1;
    t.Tick(.05f);
    Check(t.AcceptParcel(t.Day) && t.StartSearch() && !t.StartSearch(),"Daily route and search coexist");
    t.ReleaseControl();
    t.DayTick=Town.DaySeconds*20-1;
    t.Tick(.05f);
    t=JsonSerializer.Deserialize<Town>(Save(t),options);
    Check(t.ValidContract() && t.Survey==SurveyState.Searching && t.Contract==ContractState.Open &&
        t.TakeControl(t.Adventurer),"Dawn and handoff preserve only the search");
    var shelter=t.SecretAt(Secret.Cabin);
    Explore(t,shelter.X,shelter.Z+1);
    int frontier=shelter.X+Math.Sign(shelter.X)*18;
    var ruin=t.EnterRuin();
    t.CabinSearched=true;
    Check(ruin!=null && !t.HelpSurveyor(null) && !t.HelpSurveyor(new RoomVisit(t.Sites[0])) &&
        !t.Known(frontier,shelter.Z),"Arrival or wrong room gives no reward");
    Check(ruin.SurveyorPresent && ruin.NextStep(RoomVisit.SurveyorCell)<0,"Surveyor occupies a floor tile");
    foreach(int destination in new[]{RoomVisit.SurveyorCell+ruin.Width,RoomVisit.SurveyorCell-ruin.Width,ruin.Door})
        for(int roomSteps=0;ruin.Feet!=destination;roomSteps++)
            Check(roomSteps<ruin.Cells && ruin.Step(ruin.NextStep(destination)) &&
                ruin.Feet!=RoomVisit.SurveyorCell,"Walk around the surveyor and reach the door");
    Check(t.HelpSurveyor(ruin) && !ruin.SurveyorPresent && ruin.Open(RoomVisit.SurveyorCell) && !t.HelpSurveyor(ruin) && t.Coins==6 && t.HeroReputation==3 &&
        t.CabinSearched && t.LanternCount()==0 && t.Workers[t.Adventurer].Count(Good.Log)==Town.PackSize,
        "One chart even with a full pack and empty chest");
    t=JsonSerializer.Deserialize<Town>(Save(t),options);
    Check(t.ValidContract() && t.Survey==SurveyState.Charted && t.Known(frontier,shelter.Z) &&
        !t.HelpSurveyor(t.EnterRuin()),"Keep chart after restore");
    t.Survey=(SurveyState)99;
    Check(!t.ValidContract(),"Reject undefined survey state");
    t.Survey=SurveyState.Searching;
    t.HeroReputation=0;
    Check(!t.ValidContract(),"Reject unearned search");
    t.HeroReputation=t.Day+1;
    Check(!t.ValidContract(),"Reject impossible reputation");
}
Console.WriteLine("Passed daily hero notices, handoff, payment, expiration and reputation.");
foreach(var region in Enum.GetValues<Valley>())
{
    var rolls=new System.Collections.Generic.HashSet<RuinOutcome>();
    var sitesFound=new System.Collections.Generic.HashSet<(int,int)>();
    for(int ruinSeed=0;ruinSeed<8;ruinSeed++)
    {
        var expedition=Town.NewValley(ruinSeed,region,Difficulty.Easy);
        var arch=expedition.SecretAt(Secret.Ruins);
        sitesFound.Add((arch.X,arch.Z));
        Check(!expedition.Known(arch.X,arch.Z) && !expedition.AcrossRiver(arch.X,arch.Z) &&
            expedition.TravelTime(0,1,arch.X,arch.Z+1)>=0,"Hidden reachable arch");
        if(rolls.Count==2) continue;
        int local=0;
        Explore(expedition,expedition.PostX,Town.PostZ+1);
        Check(expedition.GuidingHero &&
            !expedition.ExploreRuins(true),"No remote claim");
        Explore(expedition,arch.X,arch.Z+1);
        Check(expedition.AtSecret(Secret.Ruins) && !expedition.GardenGround(arch.X,arch.Z) &&
            !expedition.CanRoad(arch.X,arch.Z) && !expedition.CanPlace(Kind.Cottage,arch.X,arch.Z),"Protect the ruin");
        var checkpoint=Save(expedition);
        Town RevisitArch()=>JsonSerializer.Deserialize<Town>(checkpoint,options);
        var steered=RevisitArch();
        steered.Tick(.05f,0,.33f);
        steered.Tick(.05f);
        Check(steered.Workers[steered.Adventurer].Z>arch.Z+1 && steered.AtSecret(Secret.Ruins),
            "Free steering can stop off centre at the arch");
        for(int stride=0;stride<30 && steered.AtSecret(Secret.Ruins);stride++) steered.Tick(.05f,0,.33f);
        Check(Town.Parent(Town.Fine(steered.Workers[steered.Adventurer].Z))==arch.Z+2 &&
            !steered.ExploreRuins(true),"Adjacent terrain cannot claim the ruin");
        var ordinary=RevisitArch();
        ordinary.ReleaseControl();
        Check(!ordinary.TakeControl(local) && !ordinary.ExploreRuins(true) && !ordinary.ExploreRuins(false),
            "Only Runa can open the vault");
        var safe=RevisitArch();
        safe.Tick(.05f,0,.33f);
        var heroPack=safe.Workers[safe.Adventurer];
        Array.Fill(heroPack.Slots,new PackSlot {Good=Good.Log,Count=1});
        Check(!safe.ExploreRuins(false) && safe.Ruin==RuinOutcome.Open,"Full pack keeps the offer");
        heroPack.Slots[0]=default;
        Check(safe.ExploreRuins(false) && heroPack.Count(Good.Bread)==2 && !safe.ExploreRuins(true) &&
            safe.Ruin==RuinOutcome.Bread && safe.ValidRuin(),"Take supplies once");
        var again=RevisitArch();
        Check(again.SecretAt(Secret.Ruins).Equals(arch) && again.ExploreRuins(true) &&
            expedition.ExploreRuins(true) && expedition.Ruin==again.Ruin &&
            !expedition.ExploreRuins(false),"No reroll or double claim");
        expedition=JsonSerializer.Deserialize<Town>(Save(expedition),options);
        var ruinScout=expedition.Workers[expedition.Adventurer];
        rolls.Add(expedition.Ruin);
        Check(expedition.ValidRuin() && !expedition.ExploreRuins(true) && ruinScout.Count(Good.Bread)==0 &&
            expedition.ScoutRange(ruinScout)==(expedition.Ruin==RuinOutcome.Compass ? 12 : 7),"Bound compass or empty vault");
        ruinScout.Slots[0]=new PackSlot {Tool=Gear.Lantern,Count=1};
        ruinScout.Equipped=0;
        Check(expedition.ScoutRange(ruinScout)==(expedition.HasCompass ? 12 : 10),"No stacked scouting");
        expedition.ReleaseControl();
        Check(!expedition.TakeControl(local) && expedition.ScoutRange(ruinScout)==7 &&
            expedition.ScoutRange(expedition.Workers[local])==7,"No shared sight");
        expedition.Ruin=expedition.Ruin==RuinOutcome.Compass ? RuinOutcome.Empty : RuinOutcome.Compass;
        Check(!expedition.ValidRuin(),"Reject altered gamble");
    }
    Check(rolls.Count==2 && sitesFound.Count>1,"Both outcomes and varied locations");
}
Console.WriteLine("Passed seeded ruins, exclusive loot, compass sight and recovery.");
ValleyTests.Run();
foreach(var mode in Enum.GetValues<Difficulty>())
foreach(var land in Enum.GetValues<Valley>())
{
    var growing=Town.NewValley(3,land,mode);
    if(mode!=Difficulty.Easy)
    {
        growing.Tick((growing.PlanningInterval-1)/20f);
        Check(growing.Sites[0].Suspended && growing.Available(Good.Plank)==5 &&
            growing.Workers.All(w=>w.SiteIndex!=0),"Leave the supply camp and all five planks alone");
        growing.Tick(.05f);
    }
    growing.Tick(5);
    Check(!growing.Sites[0].Suspended && (mode==Difficulty.Easy ||
        growing.Available(Good.Plank)==4 && growing.Workers.Any(w=>w.SiteIndex==0)),
        $"Steward commissions a staffed hall at the first review on {land} {mode}");
    growing.Tick((growing.PlanningInterval-growing.PlanningTicks-1)/20f);
    Check(growing.HallReady && growing.Sites.Count==1,"Finish hall before the first workshop");
    var managed=JsonSerializer.Deserialize<Town>(Save(growing),options);
    managed.TakeCharge(true);
    managed.Tick(40);
    Check(managed.Sites.Count==1 && !managed.NextOrder().Ready,"Manual planning freezes orders");
    managed=JsonSerializer.Deserialize<Town>(Save(managed),options);
    Check(managed.TakeControl(managed.Player) && !managed.NextOrder().Ready && managed.SetPlanning(true) && managed.NextOrder().Ready,"Resume the steward");
    managed.Tick((managed.PlanningInterval-managed.PlanningTicks)/20f);
    Check(managed.Sites.Count==2,"Temporary handoff preserves the planning clock");
    growing.Tick((growing.PlanningInterval-growing.PlanningTicks)/20f);
    Check(growing.Sites.Count==2 && growing.Sites[1].CrewLimit==3,"Request help on the first workshop");
    growing.Tick(15);
    Check(growing.Sites[1].Complete,"First workshop finishes within fifteen seconds");
    growing.Tick(4*Town.DaySeconds);
    Check(growing.Villagers==8 && growing.GuidingHero && growing.Beds==8 && growing.Sites.Any(s=>s.Kind==Kind.Bakery && s.Complete) && growing.LastSupper==8 &&
        growing.Controlled==growing.Player && growing.Steward==1,$"Keep growing while away on {land} {mode}");
}
var appointed=Town.NewValley();
appointed.TakeCharge();
appointed.Tick(45);
Check(appointed.Sites[0].Suspended && appointed.Appoint(2) && appointed.NextOrder().Ready,
    "A new steward can take over a manual camp");
appointed.Tick(appointed.PlanningInterval/20f);
Check(!appointed.Sites[0].Suspended && appointed.Steward==2, "Commission the hall after a full planning interval");
appointed.Tick((appointed.PlanningInterval-1)/20f);
appointed.TakeCharge(true);
Check(appointed.Appoint(2),"Mayor resumes the same steward");
appointed.Tick((appointed.PlanningInterval-appointed.PlanningTicks)/20f);
Check(appointed.Sites.Count==2,"Mayor resume also keeps elapsed planning time");
Console.WriteLine("Passed delegated founding, handoff and growth across maps and difficulties.");

foreach(var land in Enum.GetValues<Valley>())
{
    var easy=EasyStart(2,land);
    Check(easy.HallReady && easy.Bridges.Single()==easy.CrossingZ && easy.ValidBridges() &&
        easy.Inside(easy.CrossingX,easy.CrossingZ) && !easy.FoundHall(),"Easy comes equipped");
    var normal=Town.NewValley(2,land);
    normal.TakeCharge(true);
    normal.Tick(40);
    Check(normal.Mode==Difficulty.Normal && normal.PackedSupper && normal.Sites.All(s=>!s.Complete) &&
        normal.Bridges.Count==0 && !normal.BuildBridge(normal.CrossingZ) && normal.SparePlanks==0 &&
        !normal.CanPlace(Kind.Farm,5,0),"Manual opening waits and protects materials");
    Check(normal.FoundHall() && !normal.FoundHall(),"Commission once");
    Until(normal,()=>normal.Sites[0].Progress>.1f);
    int builderId=normal.Workers.FindIndex(w=>w.SiteIndex==0);
    Check(builderId>=0 && !normal.TakeControl(builderId) && normal.Workers[builderId].SiteIndex==0,"Protect active builder");
    normal=JsonSerializer.Deserialize<Town>(Save(normal),options);
    Until(normal,()=>normal.HallReady);
    Check(normal.Available(Good.Plank)==4 && normal.Bridges.Count==0 && !normal.FoundHall(),"Original builder and one plank");
    // A village player can feed the first night without controlling a resident.
    var hardVillage=Town.NewValley(2,land,Difficulty.Hard);
    hardVillage.TakeCharge(true);
    Check(hardVillage.FoundHall() && hardVillage.SetCrew(0,3),"Begin Hard settlement");
    Until(hardVillage,()=>hardVillage.HallReady);
    var supperYards=new[]{(0,-6),(4,-9),(-4,0),(4,-3),(3,3)};
    int supperSite=0;
    foreach(var kind in new[]{Kind.Woodcutter,Kind.Sawmill,Kind.School,Kind.Fishery,Kind.Fishery})
    {
        if(kind==Kind.Fishery && !hardVillage.Learned(Study.Practice))
        {
            Until(hardVillage,()=>hardVillage.AssignScholar());
            Until(hardVillage,()=>hardVillage.Learned(Study.Practice) || hardVillage.BuyKnowledge(Study.Practice));
            hardVillage.PauseStudy();
        }
        var (x,z)=supperYards[supperSite++];
        const int facing=0;
        // A passing villager can briefly occupy the next yard. Wait for clear
        // ground, still requiring all eight meals by the original deadline.
        Until(hardVillage,()=>hardVillage.CanPlace(kind,x,z,facing));
        Check(hardVillage.Place(kind,x,z,facing),"Hard village opening · "+land+" "+kind);
        Check(hardVillage.SetCrew(supperSite,3),"Use available builders for the first supper");
        if(supperSite==5) hardVillage.Prioritize(supperSite); // Feed the village before refilling the timber rack.
    }
    Check(hardVillage.Day==1 && hardVillage.DayTick<Town.SupperTick,"Before first supper");
    Until(hardVillage,()=>hardVillage.DayTick==Town.SupperTick);
    Check(hardVillage.LastSupper==8 && hardVillage.Bridges.Count==0,"Hard fishing supper on "+land);

    var hard=Town.NewValley(2,land,Difficulty.Hard);
    Check(!hard.PackedSupper && !hard.HallReady && hard.Bridges.Count==0 && hard.FishFromShore(),"Hard must find food");
    Until(hard,()=>hard.HallReady && hard.Fish==1);
    hard.DayTick=Town.SupperTick-1;
    normal.DayTick=Town.SupperTick-1;
    hard.Tick(.05f);
    normal.Tick(.05f);
    Check(hard.LastSupper==1 && normal.LastSupper==normal.Villagers,"Hard serves earned meals only");
}
Console.WriteLine("Passed all difficulty starts, founding, interruption and first suppers.");
{
    var t=new Town();
    t.TakeControl(0);
    Check(t.FishFromShore() && !t.FishFromShore(),"One explicit cast");
    Until(t,()=>t.Workers[0].Timer<100);
    Check(t.StopFishing() && t.Workers[0].FishingSkill==0 && t.Fish==0,"Cancel before catch");
    Check(t.FishFromShore(),"Try again");
    Until(t,()=>t.Workers[0].Catch);
    Check(t.Fish==0 && t.Workers[0].FishingSkill==1,"Catch in hand");
    t=JsonSerializer.Deserialize<Town>(Save(t),options);
    Until(t,()=>t.Workers[0].Task==Work.Manual);
    Check(t.Fish==1 && !t.Workers[0].Catch,"Deliver once and retain control");
    t.ReleaseControl();
    SeedResearch(t,Study.Practice);
    Check(!t.Place(Kind.Fishery,-7,4) && t.Place(Kind.Fishery,5,4),"Build beside the bank");
    Until(t,()=>t.Workers.Any(w=>w.Task==Work.Fishing));
    t.Suspend(1);
    t.Tick(18);
    Check(t.Fish==1,"Suspending cancels cast");
    t.Suspend(1);
    t.Tick(.05f);
    Check(t.Workers[0].Task==Work.Fishing,"Practice earns the job when free");
    Until(t,()=>t.Fish==t.Workers.Count);
    Check(!t.Workers.Any(w=>w.Task==Work.Fishing),"Stop at enough for supper");
    t.Fish=2;
    t.SetStock(Good.Bread,4);
    t.DayTick=Town.SupperTick-1;
    t.Tick(.05f);
    Check(t.LastSupper==t.Workers.Count && t.Fish==0 && t.Available(Good.Bread)==4-(t.Workers.Count-1)/2,"Mixed supper saves bread");
    Check(t.Today.Fed==t.LastSupper && t.Today.Diners==t.LastDiners && t.Today.Supper==3,
        "Report fish and bread diners separately from loaves spent");
    Console.WriteLine("Passed bank fishing, practice, interruption, recovery and mixed supper.");
}
{
    var t=new Town();
    t.SetStock(Good.Bread,1);
    foreach(var v in t.Workers) v.Task=Work.Rest;
    var runa=new Worker { Face=Worker.HeroFace,Name="Runa",Task=Work.Standby };
    t.Workers.Add(runa);
    Check(!t.BuildBridge(0) && t.Available(Good.Plank)==5 && t.Eligible(runa),
        "Bridge waits for a villager when only the hero is available");
    foreach(var v in t.Workers) if(!v.Adventurer) v.Task=Work.Idle;
    Check(!t.Inside(8,0) && !t.SendHero(0,1) && t.Available(Good.Bread)==1 && !t.BuildRoad(6,0,10,0),"No free crossing");
    Check(!t.BuildBridge(30) && t.BuildBridge(0) && t.BridgeBuilder.Cargo==Good.Plank && t.Available(Good.Plank)==4,"Load at hall");
    Check(!t.BuildBridge(0) && !t.Inside(8,0),"No duplicate or early crossing");
    Until(t,()=>t.BridgeBuilder.Timer<Town.BridgeTicks);
    Check(t.BridgeBuilder.X==7 && !t.Inside(8,0),"Builder reaches the dry bank first");
    t=JsonSerializer.Deserialize<Town>(Save(t),options);
    Check(t.ValidBridges(),"Restore work");
    Until(t,()=>t.Inside(8,0));
    Check(!t.BuildBridge(5),"Reserve timber chain");
    t.SetStock(Good.Plank,t.Available(Good.Plank)+1);
    float detour=t.TravelTime(7,5,9,5);
    Check(t.BuildBridge(5),"Order second crossing");
    Until(t,()=>t.Bridges.Count==2);
    t=JsonSerializer.Deserialize<Town>(Save(t),options);
    Check(t.ValidBridges() && t.TravelTime(7,5,9,5)<detour && t.Inside(8,0),"Choose closest deck");
    Check(t.MillBank(5,5)==0 && t.MillBank(5,6)==0,"Wheel avoids the deck");
    t.Bridges.Add(5);
    Check(!t.ValidBridges(),"Reject duplicate spans");
    Console.WriteLine("Passed bridge delivery, restore, reserve, alternate routes and duplicate rejection.");
}
{
    var t=new Town();
    Check(t.Place(Kind.Sawmill,4,-10) && !t.BuildBridge(-10) && !t.BuildBridge(-11),"Leave working wheels clear");
    Check(t.BuildBridge(0),"Order near hall");
    Until(t,()=>t.BridgeBuilder.Timer<40);
    Check(t.TakeControl(t.Workers.IndexOf(t.BridgeBuilder)),"Interrupt a builder");
    Until(t,()=>t.Workers[t.Controlled].Task==Work.Manual);
    Check(t.Bridges.Count==0 && t.Available(Good.Plank)+t.Sites[1].Planks+t.Carried(Good.Plank)==5,
        "Interrupted bridge worker returns the plank while the mill takes deliveries");
    Console.WriteLine("Passed working mill clearance and builder interruption.");
}
foreach(var land in Enum.GetValues<Valley>())
{
    var t=EasyStart(3,land);
    Check(t.Map==land && t.LevelYard(0,0) && t.Rise(t.CrossingX,t.CrossingZ)==0,"Stable hall and crossing");
    Check(t.Available(Good.Log)==t.Definition.Logs &&
        t.Available(Good.Stone)==3+t.Definition.Stone,"Opening trade-off");
    var spent=EasyStart(3,land);
    spent.SetStock(Good.Stone,spent.Available(Good.Stone)-1);
    var continued=JsonSerializer.Deserialize<Town>(Save(spent),options);
    Check(continued.Map==land && Snapshot(continued).SequenceEqual(Snapshot(spent)),"No bonus on restore");
    Check(Save(t).Length<300000,"Leave room for a second save");
    Check(t.Finds.All(f=>t.GardenGround(f.X,f.Z)), "Reachable patches");
    SeedResearch(t,Study.Practice);
    Check(Enumerable.Range(-12,25).Any(x=>Enumerable.Range(-12,25).Any(z=>t.CanPlace(Kind.Fishery,x,z))),"A starting fishery fits "+land);
    Check(t.FishFromShore(),"Opening cast "+land);
    Until(t,()=>t.Fish==1);
    Check(t.Workers[t.Controlled].Task==Work.Manual,"Fishing returns control");
    t=new Town {Map=land};
    for(int row=-t.MapRadius;row<t.MapMaxCoord;row++)
    {
        int x=t.RiverX(row);
        Check(t.Water(x,row) && !t.Inside(x,row),"No initial bridge");
        Check(Math.Abs(x-t.RiverX(row+1))<=t.HalfWidth(row)+t.HalfWidth(row+1),"Connected channel");
    }
    Check(t.BuildBridge(t.CrossingZ),"First bridge on "+land);
    Until(t,()=>t.Bridges.Count==1);
    Check(t.TravelTime(-t.MapRadius,t.Definition.Coast.HasValue ? -15 : -t.MapRadius,t.MapMaxCoord,t.MapMaxCoord)>200,"No overflow on a distant journey");
    var far=new Town {Map=land};
    far.Bridges.Add(far.CrossingZ);
    far.TakeControl(0);
    Check(far.MoveTo(-116,83)=="","Distant walk");
    far.Tick(8);
    far=JsonSerializer.Deserialize<Town>(Save(far),options);
    Until(far,()=>!far.HasTarget);
    Check(far.Known(-116,83) && far.Workers[0].X==-116 && far.BuildRoad(-116,83,-115,83),"Remote discovery and paving");
    Check(JsonSerializer.Deserialize<Town>(Save(far),options).Road(-116,83),"Remote restore");
    t.TakeCharge();
    foreach(var p in Town.Places) Check(t.TravelTime(0,1,p.X,p.Z)>0,"Reach every landmark");
    var resumedMap=JsonSerializer.Deserialize<Town>(Save(t),options);
    Check(resumedMap.Map==land && Snapshot(resumedMap).SequenceEqual(Snapshot(t)),"Resume chosen map");
    Check(!t.CanPlace(Kind.Farm,3,0) && t.CanPlace(Kind.Farm,3,4) && t.CanPlace(Kind.Farm,0,-6),"Open meadow floor");
    foreach(int seed in new[]{0,3,7})
    {
        var governed=Town.NewValley(seed,land);
        governed.Tick(600);
        Check(governed.Sites.Any(s=>s.Kind==Kind.Bakery && s.Complete) && governed.Beds>=2 && governed.Sites.All(s=>governed.LevelYard(s.X,s.Z,s.Kind,s.Facing)),
            $"Steward bread and level yards on {land} seed {seed} · {governed.NextOrder()}");
    }
    Console.WriteLine("Passed terrain opening, routes and independent bread on "+land);
}

{
    var t=new Town();
    Check(!t.Known(-17,5) && t.SendHero(0,0) && !t.Known(-17,5),"Scout before building");
    Check(!t.SendHero(1,0) && !t.Appoint(0) && t.Place(Kind.Woodcutter,-7,4),"One hero away");
    Until(t,()=>t.FindInTransit);
    Check(t.Known(-17,5) && !t.CanPlace(Kind.Farm,-17,5) && t.Available(Good.Stone)==3 &&
        t.Sites[1].Progress>0,"Labour continues and stone must come home");
    t=JsonSerializer.Deserialize<Town>(Save(t),options);
    Check(t.ValidJourney() && !t.RecallHero(),"Cannot cancel a find");
    Until(t,()=>t.Hero==null);
    Check(t.Available(Good.Stone)==4,"Stone delivered once");
    for(int n=0;n<2;n++){
        Check(t.SendHero(t.Workers.FindIndex(w=>w.Task==Work.Idle),0),"Scout again");
        Until(t,()=>t.Hero==null);
    }
    Check(t.Available(Good.Stone)==6 && !t.SendHero(0,0),"Ridge depleted");
}
{
    var t=new Town();
    t.Appoint(1);
    t.Bridges.Add(0);
    Check(!t.SendHero(0,1) && !t.SendHero(0,2),"Missing food");
    t.TakeCharge();
    t.SetStock(Good.Bread,1);
    Check(t.SendHero(0,1) && t.Available(Good.Bread)==0,"Pack loaf");
    t.Tick(2);
    t=JsonSerializer.Deserialize<Town>(Save(t),options);
    t.Hero.Cargo=Good.Grain;
    Check(!t.ValidJourney(),"Reject a swapped provision");
    t.Hero.Cargo=Good.Bread;
    Check(t.ValidJourney() && t.RecallHero() && !t.RecallHero() && t.Available(Good.Bread)==0,"Keep pack on recall");
    Until(t,()=>t.Hero==null);
    Check(t.Available(Good.Bread)==1 && t.SendHero(0,1),"Recover and retry");
    Until(t,()=>t.FindInTransit);
    Check(t.MillGifts==0 && t.TakeControl(0),"Blessing pending");
    Until(t,()=>t.Hero==null);
    Check(t.MillGifts==3 && t.Workers[0].Task==Work.Manual && t.Available(Good.Bread)==0,"Safe takeover");
    t.ReleaseControl();
    t.SetStock(Good.Bread,1);
    Check(!t.SendHero(2,1) && t.Available(Good.Bread)==1,"No stacked magic");
    Check(t.Place(Kind.Sawmill,-8,-1),"Test mill");
    t.SetStock(Good.Log,4);
    Until(t,()=>t.Available(Good.Plank)==13);
    Check(t.MillGifts==0 && t.Available(Good.Log)==0,"3 enchanted loads plus one ordinary load");
    t.SetStock(Good.Bread,0);
    Check(Town.Places[2].Price==Good.Bread && t.BlockedJourney(2)=="Bake bread first","Iron tor needs one loaf");
    t.SetStock(Good.Bread,1);
    Check(t.SendHero(t.Workers.FindIndex(w=>w.Task==Work.Idle),2) && t.Hero.Cargo==Good.Bread &&
        t.Available(Good.Bread)==0 && t.RecallHero(),"Recall the provisioned scout");
    Until(t,()=>t.Hero==null);
    Check(t.Available(Good.Bread)==1,"Return the provision once");
    Check(t.SendHero(t.Workers.FindIndex(w=>w.Task==Work.Idle),2),"Bread opens the tor");
    Until(t,()=>t.FindInTransit);
    Check(t.Ore==0 && t.Available(Good.Bread)==0,"Ore in transit");
    Until(t,()=>t.Hero==null);
    Check(t.Ore==2 && t.ValidJourney(),"Ore pair delivered");
}

var placement=new Town();
var sideStep=placement.Workers[0];
sideStep.X=-4;
sideStep.Z=0;
sideStep.OffsetX=sideStep.OffsetZ=0;
Check(placement.CanPlace(Kind.Cottage,-5,0),"Clear beside the route");
sideStep.OffsetX=-.45f;
Check(!placement.CanPlace(Kind.Cottage,-5,0),"Do not build over a passing villager");

int FoundWith(int crew)
{
    var t=Town.NewValley();
    Check(t.SpaceFor(Good.Bread)==4 && t.FoundHall() && t.SetCrew(0,crew) && !t.SetCrew(0,4),"Order a bounded camp crew");
    Until(t,()=>t.Workers.Count(w=>w.Task==Work.Processing)==crew);
    Check(t.FreeHammers==Math.Max(0,2-crew),"Loan pool respects crew");
    if(crew==3) Check(t.Workers.Count(w=>w.BuildTicks==360)==1,"Third helper works by hand");
    t=JsonSerializer.Deserialize<Town>(Save(t),options);
    int ticks=0;
    while(!t.HallReady && ++ticks<400) t.Tick(.05f);
    Until(t,()=>t.FreeHammers==2);
    Check(t.PublicSlots==144 && t.Available(Good.Plank)==4 && !t.SetCrew(0,2),"One hall bill and all tools returned");
    return ticks;
}
int solo=FoundWith(1), pair=FoundWith(2), trio=FoundWith(3);
Check(solo>pair && pair>trio,"Helpers add labour");
var waiting=new Town { Steward=0 };
SeedResearch(waiting,Study.Sawing);
Check(waiting.Place(Kind.Warehouse,-5,0),"Liv sees manual warehouse");
Until(waiting,()=>waiting.Sites[1].Planks==1);
Check(waiting.NextOrder().Project==Kind.Woodcutter && waiting.NextOrder().Ready,
    "Liv protects timber when a partly delivered warehouse runs out of spare planks");
var team=new Town();
SeedResearch(team,Study.Sawing);
var bill=team.Projects(Kind.Warehouse).Proposal;
Check(bill.Planks==4 && bill.Stone==2,"Warehouse requires four planks and two stone");
team.SetStock(Good.Plank,8);
team.SetStock(Good.Stone,2);
Check(team.Place(Kind.Warehouse,-5,0) && team.SetCrew(1,3),"Order warehouse");
Until(team,()=>team.Sites[1].Stones==1);
Check(team.Sites[1].Planks==4 && team.Sites[1].Progress==0 && team.FreeHammers==2 &&
    team.Projects().SiteToSend.Stone==1 && !ConstructionWork.Staged(team.Sites[1]),"Wait for final stone");
team.SetStock(Good.Stone,2);
Until(team,()=>team.Workers.Count(w=>w.Task==Work.Processing)==3);
Check(team.Workers.Any(w=>w.BorrowedHammer && w.BuildTicks==960) &&
    team.Available(Good.Plank)==4 && team.Available(Good.Stone)==1,"Warehouse labour and exact payment");
Check(team.SetCrew(1,1) && team.Workers.Count(w=>w.SiteIndex==1)==1,"Release helpers");
team.Suspend(1);
Until(team,()=>team.FreeHammers==2);
team.Suspend(1);
Until(team,()=>team.PublicSlots==288);
team.SetStock(Good.Log,17);
Check(team.Overflow==0 && team.Demolish(1) && team.Overflow==0 && team.Take(Good.Log,17),"Outdoor stock remains available");
var recallCrew=new Town();
recallCrew.Workers[0].Slots[0]=new PackSlot {Tool=Gear.Hammer,Count=1};
recallCrew.Workers[0].Equipped=0;
recallCrew.Workers[1].Slots[4]=new PackSlot {Tool=Gear.Axe,Count=1,Iron=true};
recallCrew.Workers[1].Equipped=4;
Check(recallCrew.Place(Kind.Cottage,-5,0) && recallCrew.SetCrew(1,3),"Recall fixture");
Until(recallCrew,()=>recallCrew.Workers.Count(w=>w.BuildTicks>0)==3);
Check(recallCrew.Workers[0].BuildTicks==320 && recallCrew.FreeHammers==0,"Personal hammer frees two loans for helpers");
int borrower=recallCrew.Workers.FindIndex(w=>w.BorrowedHammer);
Check(recallCrew.TakeControl(borrower) && recallCrew.Workers[borrower].Task==Work.Back,"Bring loan back before takeover");
Check(!recallCrew.Unequip() && !recallCrew.TransferChest(true,4,true) &&
    recallCrew.Workers[borrower].Chest.All(s=>s.Empty),"Cannot open storage while returning a shared hammer");
recallCrew.Cancel(1);
Until(recallCrew,()=>recallCrew.Workers[borrower].Task==Work.Manual && recallCrew.FreeHammers==2 && recallCrew.Available(Good.Plank)==5);
Check(borrower==1 && recallCrew.Workers[1].Equipped==4 && recallCrew.Workers[1].Gear==Gear.Axe &&
    recallCrew.Workers[1].IronTool,"A loan never displaces a personal iron axe");
var bins=new Town();
bins.SetStock(Good.Plank,9);
bins.SetStock(Good.Stone,bins.Available(Good.Stone)+bins.SpaceFor(Good.Stone));
Check(bins.Place(Kind.Quarry,5,0),"Order quarry");
Until(bins,()=>bins.Sites[1].Status=="Store full");
SeedResearch(bins,Study.Sawing);
Check(bins.Place(Kind.Warehouse,-5,0),"Expand full bins");
Until(bins,()=>bins.PublicSlots==288 && bins.Sites[1].Status!="Store full");
Check(bins.PublicSlots==288 && bins.Sites[1].Status=="Well stocked","Spare room does not demand endless work");
bins.Prioritize(1);
int stoneBefore=bins.Available(Good.Stone);
Until(bins,()=>bins.Available(Good.Stone)>stoneBefore);
Console.WriteLine("Passed construction crews, tool returns, capacity and overflow.");

var project=new Town();
Check(project.Place(Kind.Cottage,-5,0),"Order cottage");
Until(project,()=>project.Carried(Good.Plank)==1);
var carrier=project.Workers.Single(w=>w.Cargo==Good.Plank);
Check(carrier.X==0 && carrier.Z==1 && project.Available(Good.Plank)==4,"Load at hall");
Until(project,()=>carrier.Task==Work.Processing);
var plot=project.Sites[1];
Check(plot.Planks==1 && plot.Progress==0,"Delivery alone cannot raise a house");
project.Tick(10);
Check(plot.Stage==2 && plot.Progress>0.33f && plot.Progress<0.66f,"Frame after on-site work");
float fitted=plot.Progress;
carrier.X++;
project.Tick(.05f);
Check(plot.Progress==fitted,"An absent builder makes no progress");
project.Suspend(1);
project.Tick(8);
project=JsonSerializer.Deserialize<Town>(Save(project),options);
plot=project.Sites[1];
Check(plot.Progress==fitted && plot.Planks==1,"Suspension and restore retain fitted work");
var replacement=project.Workers[5];
replacement.Slots[0]=new PackSlot {Tool=Gear.Hammer,Count=1};
replacement.Equipped=0;
project.Suspend(1);
Until(project,()=>replacement.Task==Work.Processing);
Check(plot.Progress==fitted,"Returning to site preserves frame");
project.Tick(5.2f);
Check(plot.Stage==3 && plot.Progress>0.66f && !plot.Complete,"Roof before completion");
project.Tick(6);
Check(plot.Complete && project.Available(Good.Plank)==4,"Finish remaining work without another plank");

var masonry=new Town();
masonry.SetStock(Good.Stone,2);
Check(masonry.Place(Kind.Bakery,5,4),"Order a bakery with insufficient stone");
Until(masonry,()=>masonry.Sites[1].Stones==1);
masonry.Tick(10);
Check(masonry.Sites[1].Stage==0 && masonry.Sites[1].Planks==1,"Missing stone holds the plot");
masonry.SetStock(Good.Stone,masonry.Available(Good.Stone)+1);
Until(masonry,()=>masonry.Carried(Good.Stone)==1);
Check(masonry.Sites[1].Stage==0 && masonry.Sites[1].Stones==1,"Stone in transit cannot count");
Until(masonry,()=>masonry.Sites[1].Stage==1);
Check(masonry.Sites[1].Stones==2 && masonry.Workers.Any(w=>w.Task==Work.Processing &&
    w.SiteIndex==1 && w.X==5 && w.Z==5),"Last delivery starts foundation work at the gate");
Console.WriteLine("Passed hall dispatch, material shortages, three stages, interruption and builder handoff.");

var stick=EasyStart();

var pilot=stick.Workers[0];
stick.MoveTo(6,1);
stick.Tick(.1f);
stick.Tick(.05f,-1,0);
Check(!stick.HasTarget && pilot.Steps==0 && pilot.X>0 && pilot.X<.15f,"Stick takes over a tap route mid-step");
float stopped=pilot.X;
stick.Tick(.5f);
Check(pilot.X==stopped && stick.AtHall,"Release brakes without snapping or losing hall access");
stick.Tick(.5f,0,.4f);
Check(pilot.Z>1.3f && pilot.Z<1.6f,"Partial tilt walks more slowly");
stick.Tick(.5f,0,-1);
Check(pilot.Z>=.69f && pilot.FootZ>=.69f && pilot.Z<1,"Stop against the hall");
stick.Tick(1,1,-1);
Check(pilot.X>1.5f,"Slide along a blocked wall");
stick=JsonSerializer.Deserialize<Town>(Save(stick),options);
pilot=stick.Workers[0];
var parked=(pilot.X,pilot.Z);
stick.Tick(.25f);
Check((pilot.X,pilot.Z)==parked && stick.Controlled==0,"Restore between cells without replaying input");
Check(stick.MoveTo(7,3)=="","Resume routing from a free position");
Until(stick,()=>!stick.HasTarget);
stick.Tick(2,1,0);
Check(pilot.X<7.5f && pilot.Z==3,"No steering through water");
stick.MoveTo(7,0);
Until(stick,()=>!stick.HasTarget);
stick.Tick(2,1,0);
Check(pilot.X>10 && !stick.Road(8,0) && stick.Known(17,0),"Walk over the bridge, reveal mist without paving");
stick.ReleaseControl();
Until(stick,()=>pilot.Task!=Work.Back);
Check(stick.Controlled<0,"Dismiss off-grid and return to work");
Console.WriteLine("Passed analog turns, braking, obstacles, bridge, recovery and handoff.");

{
    var t=new Town();
    t.Appoint(1);
    t.SetStock(Good.Bread,1);
    foreach(var w in t.Workers) w.Task=Work.Rest;
    t.Bridges.Add(0);
    Check(!t.SendHero(0,1) && t.Available(Good.Bread)==1,"No free hero");
    foreach(var w in t.Workers) w.Task=Work.Idle;
    t.CabinSearched=true;
    t.Workers[1].Chest[0]=new PackSlot {Tool=Gear.Lantern,Count=1};
    int beforeLight=t.Available(Good.Plank);
    t.Workers[1].Warnings=Town.WarningLimit;
    t.DayTick=Town.DaySeconds*20-1;
    Check(!t.SendHero(1,1) && t.SendHero(0,1),"Leave the steward at home");
    t.Tick(.05f);
    Check(t.LanternCount()==0 && t.Available(Good.Plank)==beforeLight,"Departing carrier leaves no salvage");
    Check(t.Workers.Count==7 && t.ValidJourney() && t.Hero.Face==0,"Steward succession keeps the traveller away");
    Check(t.TakeControl(0) && t.Hero.Task==Work.Homeward,"Taking over recalls the hero");
    Until(t,()=>t.Hero==null);
    Check(t.Available(Good.Bread)==1 && t.MillGifts==0,"Return the entire provision");
}
Console.WriteLine("Passed hero scouting, departure, custody, takeover, depletion and enchanted milling.");

var moodTown=new Town();
Check(moodTown.Mood(moodTown.Workers[2])!="Happy","A floor is not a bed");
moodTown.Tick(3*Town.DaySeconds);
Check(moodTown.Workers.Count==8,"Three full dawns to intervene");
Check(moodTown.Workers[2].Warnings==3 && moodTown.Happiness(moodTown.Workers[2])==0,"Warn after each cold, hungry night");
var rescued=JsonSerializer.Deserialize<Town>(Save(moodTown),options);
rescued.SetStock(Good.Bread,4);
foreach(int x in new[]{-10,-5,5,11}) rescued.Sites.Add(new Site {Kind=Kind.Cottage,X=x,Complete=true});
rescued.FillHomes();
rescued.Tick(Town.DaySeconds);
Check(rescued.Workers.Count==8 && rescued.Workers.All(w=>w.Warnings==0 && rescued.Happiness(w)==100),"Supper and housing avert departure");
moodTown.TakeControl(7);
var traveller=moodTown.Workers[7];
foreach(var w in moodTown.Workers)
{
    w.Slots[0]=new PackSlot {Tool=Gear.Axe,Count=1,Iron=true};
    w.Slots[1]=new PackSlot {Tool=Gear.Hammer,Count=1};
    w.Chest[0]=new PackSlot {Tool=Gear.Pickaxe,Count=1,Iron=true};
    w.Chest[1]=new PackSlot {IsOre=true,Count=2};
    w.Chest[2]=new PackSlot {Good=Good.Grain,Count=2,Fresh=1};
    w.Equipped=0;
    w.AddOre(1);
    w.Add(Good.Grain,1,true);
}
var replayLoss=JsonSerializer.Deserialize<Town>(Save(moodTown),options);
moodTown.Tick(Town.DaySeconds);
replayLoss.Tick(Town.DaySeconds);
Check(Save(moodTown)==Save(replayLoss) && moodTown.Workers[moodTown.Controlled]==traveller &&
    moodTown.Workers[moodTown.Player].Name=="Marta","Departure preserves identity and replays");
Check(moodTown.Available(Good.Plank)==9 && moodTown.Available(Good.Stone)==5 &&
    moodTown.Iron==2 && moodTown.Ore==3 && moodTown.Available(Good.Grain)==3 && moodTown.GrainSeeds==6,
    "Return tool parts, ore, grain and seed exactly once");
Check(moodTown.Workers.Count==7,"Persistent hardship leads to a departure");
var plans=new System.Collections.Generic.HashSet<string>();
var offGrid=false;
var yards=new System.Collections.Generic.HashSet<(int,int)>();
for(int seed=0;seed<8;seed++)
{
    var seeded=EasyStart(seed);
    var preview=seeded.NextOrder();
    int plannedFacing=seeded.StewardFacing(preview.Project,preview.X,preview.Z);
    yards.Add((preview.X,preview.Z));
    seeded.Tick(17);
    var resume=JsonSerializer.Deserialize<Town>(Save(seeded),options);
    Check(resume.LayoutSeed==seed && resume.NextOrder()==seeded.NextOrder(),"Restore the proposed yard");
    seeded.Tick((seeded.PlanningInterval-seeded.PlanningTicks)/20f);
    Check(seeded.Sites[1].Kind==preview.Project && seeded.Sites[1].X==preview.X && seeded.Sites[1].Z==preview.Z &&
        seeded.Sites[1].Facing==plannedFacing,
        "Follow the seeded plan");
    seeded.Tick((60*20-seeded.DayTick)/20f);
    Check(seeded.Sites.Count==2,"Only one automatic order in the first minute");
    seeded.Tick(350);
    offGrid |= seeded.Sites.Any(s=>s.X%5!=0 && s.Z%5!=0);
    Check(seeded.PlanningRound==seeded.Sites.Count-1,"Only committed orders reroll the plan");
    var built=seeded.Sites.Skip(1).Where(s=>s.Kind!=Kind.Sawmill).ToList();
    Check(built.Select(s=>s.Facing).Distinct().Count()>=2 &&
        built.All(s=>seeded.TravelTime(seeded.HomeX,seeded.HomeZ,s.GateX,s.GateZ)>=0),
        $"Mayor varies entrances beyond the sawmill and keeps them reachable in valley {seed}");
    plans.Add(string.Join(",",seeded.Sites.Select(s=>s.Kind)));
    Check(seeded.MealsServed==16 && seeded.Sites.Any(s=>s.Kind==Kind.Bakery && s.Complete) && seeded.Beds>=2,$"Houses and local bread across layouts {seed} {seeded.DayTick} meals {seeded.MealsServed} beds {seeded.Beds}");
}
Check(offGrid && plans.Count>1 && yards.Count>1,"Valleys vary both construction order and locations");
var blocked=EasyStart(3);
blocked.SetStock(Good.Plank,0);
var windows=new System.Collections.Generic.HashSet<int>();
for(int review=0;review<4;review++)
{
    int window=blocked.PlanningInterval;
    windows.Add(window);
    Check(window>=Town.MinReviewTicks && window<=Town.MaxReviewTicks,"Bound automatic reviews");
    blocked.Tick((window-1)/20f);
    blocked=JsonSerializer.Deserialize<Town>(Save(blocked),options);
    Check(blocked.PlanningInterval==window && blocked.PlanningReview==review,"Restore the pending review");
    blocked.Tick(.05f);
    Check(blocked.PlanningReview==review+1 && blocked.PlanningRound==0,"Blocked reviews leave project choices alone");
}
Check(windows.Count>1,"Vary the daylight windows");
blocked.DayTick=Town.NightTick;
blocked.Tick(10);
Check(blocked.PlanningTicks==0 && blocked.PlanningReview==4,"No night reviews");
var packed=EasyStart();
packed.TakeCharge();
packed.Tick(410);
Check(packed.MealsServed==8 && packed.LastSupper==0 && !packed.PackedSupper,
    "The packed supper cannot feed a second night");
Check(packed.Yesterday.Fed==8 && packed.Yesterday.Supper==0 && packed.Today.Fed==0 && packed.Today.Diners==8,
    "A packed meal and a missed supper both spend zero loaves but feed different numbers");
var stalled=EasyStart();
Check(stalled.Place(Kind.Farm,0,-6) && stalled.Place(Kind.Windmill,-5,0),"Plan two manual projects");
stalled.Sites[1].MayorField=true;
stalled.Tick(410);
Check(stalled.Sites[2].Complete && stalled.Sites.Any(s=>s.Kind==Kind.Bakery && s.Complete),"Plan missing suppliers for a stalled player project");
Console.WriteLine("Passed seeded construction planning, autonomous reviews, packed supper and manual dependencies.");

var agenda=EasyStart();
var unchanged=Save(agenda);
var forecast=agenda.NextOrder();
Check(forecast.Ready && forecast.Project==Kind.Woodcutter && Save(agenda)==unchanged, "Planner query is read-only");
agenda.Tick((agenda.PlanningInterval-1)/20f);
Check(agenda.Sites.Count==1,"Wait for the sampled interval");
agenda.Tick(.05f);
Check(agenda.Sites[1].X==forecast.X && agenda.Sites[1].Z==forecast.Z,"Build where the planner chose");
agenda.Suspend(1);
Check(agenda.NextOrder().Site==1 && !agenda.NextOrder().Ready && agenda.NextOrder().Detail.Contains("paused"),"Show paused job");
agenda.Suspend(1);
Until(agenda,()=>agenda.Sites[1].Complete);
Check(agenda.NextOrder().Project==Kind.Sawmill,"Resume next project");
agenda.SetStock(Good.Plank,0);
Check(!agenda.NextOrder().Ready && agenda.NextOrder().Detail.Contains("plank"),"Explain missing timber");
agenda.DayTick=Town.NightTick;
Check(!agenda.NextOrder().Ready && agenda.NextOrder().Detail.Contains("morning"), "No night construction orders");
agenda.TakeCharge(true);
Check(!agenda.NextOrder().Ready && agenda.NextOrder().Detail.Contains("paused"), "Pause mayor");
agenda.TakeCharge();
Check(!agenda.NextOrder().Ready && agenda.NextOrder().Detail.Contains("You decide"), "Explain manual rule");
var week = EasyStart();
Check(week.Day==1 && week.Tutorial==Lesson.Off && week.Beds==0 && week.Phase=="Morning", "Open in free play at dawn");
week.Tick(0);
Check(week.DayTick==0, "Pause freezes daily routines");
week.Tick(Town.SupperTick/20f-.05f);
Check(week.MealsServed==0 && week.PackedSupper && week.Beds==2, "Shelter and a packed supper before baking");
week = JsonSerializer.Deserialize<Town>(Save(week),options);
week.Tick(.05f);
Check(week.MealsServed==8 && !week.PackedSupper && week.Workers.All(w=>w.MissedMeals==0), "All eight share supper");
week.Tick(40);
Check(week.Phase=="Night" && week.Workers.Any(w=>w.Task==Work.Sleeping), "Idle villagers retire while others finish deliveries");
Until(week, () => week.Workers.Any(w=>w.Task==Work.Sleeping && w.SiteIndex>0));
Check(week.Day==1, "A resident reaches the cottage before dawn");
week.SetLesson(Lesson.Village);
week.LessonPage=2;
var resumedWeek=JsonSerializer.Deserialize<Town>(Save(week),options);
week.Tick(7*Town.DaySeconds-week.DayTick/20f);
resumedWeek.Tick(7*Town.DaySeconds-resumedWeek.DayTick/20f);
Check(Save(week)==Save(resumedWeek) && resumedWeek.Tutorial==Lesson.Village && resumedWeek.LessonPage==2, "Save and restore nightly routines and guidance");
Check(week.Day==8 && week.MealsServed==56 && week.Beds==8 && week.Controlled==week.Player &&
    week.Workers.All(w=>week.HomeOf(w)!=null && week.Mood(w)=="Happy"), "A week with Liv, everyone housed and fed");
Check(!week.NextOrder().Ready && week.NextOrder().Detail.Contains("housed"),"Mayor recognises full housing");
int house=week.Sites.FindIndex(s=>s.Kind==Kind.Cottage);
var intact=week.Workers.Where(w=>week.HomeOf(w)!=week.Sites[house]).Select(w=>(w,home:week.HomeOf(w))).ToArray();
Check(week.Demolish(house) && week.Beds==6 && week.Workers.Count(w=>week.HomeOf(w)==null)==2, "Loss of housing is visible");
Check(intact.All(pair=>week.HomeOf(pair.w)==pair.home),"Unaffected households must keep their homes");
var hungry = new Town();
hungry.SetStock(Good.Bread,2);
hungry.Tick(Town.SupperTick/20f);
Check(hungry.Available(Good.Bread)==0 && hungry.MealsServed==4 && hungry.Workers.Count(w=>w.MissedMeals==1)==4, "A partial meal feeds only four");
hungry.SetStock(Good.Bread,4);
hungry.Tick(Town.DaySeconds);
Check(hungry.Workers.All(w=>w.MissedMeals==0) && hungry.MealsServed==12, "Recover at the next supper");
var cottage = new Town();
Check(cottage.Place(Kind.Cottage,5,4), "Manual cottage order");
Until(cottage, () => cottage.Beds==2);
Check(cottage.Available(Good.Plank)==4 && cottage.Sites[1].Planks==1, "Cottage uses delivered timber");
var lesson = EasyStart();
for(int i=0;i<4;i++)
{
    Check(lesson.Tend(5+i,5,PlotKind.Plant)=="", "Sow starting seeds");
    Until(lesson, () => !lesson.HasTarget);
}
Until(lesson, () => lesson.FarmNeedsSeed);
Check(!lesson.DeliveredGrain && lesson.GrainSeeds==0, "Village can identify a player-caused shortage");
lesson.Tend(5,5,PlotKind.Harvest,true);
Until(lesson, () => lesson.Workers[0].FreshGrain==1);
Check(!lesson.DeliveredGrain && lesson.FarmNeedsSeed, "Packed harvest has not supplied the farm");
lesson.MoveTo(0,1);
Until(lesson, () => lesson.AtHall);
Check(lesson.Transfer(Good.Grain,false) && lesson.DeliveredGrain && !lesson.FarmNeedsSeed, "Donate grain to resolve the shortage");
Until(lesson, () => lesson.Available(Good.Bread)>=4);
Check(lesson.Beds>=2, "Housing while the farm waits for seeds");
Console.WriteLine("Passed seven days, supper shortages, housing, night routines and replay.");

var home = EasyStart();
Check(home.Player==0 && home.Controlled==home.Player && home.Steward==1, "Start as Marta with Liv in charge");
home.TakeCharge(true);
home = JsonSerializer.Deserialize<Town>(Save(home), options);
home.Tick(20);
Check(home.Sites.Count==1 && home.Temporary && home.Steward==1 && home.Controlled==-1, "Temporary city control persists");
home.TakeControl(home.Player);
Check(home.Temporary && home.SetPlanning(true),"Manual planning survives resident focus");
Until(home, () => home.Sites.Count>1);
Check(!home.Temporary && home.Steward==1, "Resume planning by choice");
home.TakeCharge();
home.TakeControl(home.Player);
home.Tick(60);
Check(home.Sites.Count==2 && home.Steward==-1, "Permanent city control survives the return");
var bagTown=EasyStart();
var owner=bagTown.Workers[0];
Check(owner.Slots.Length==24 && owner.ValidPack() && owner.Packed==0,"Start with a personal 24-slot backpack");
bagTown.SetStock(Good.Log,21);
Check(bagTown.Transfer(Good.Log,true,true) && owner.Slots[0].Count==10 &&
    bagTown.Transfer(Good.Log,true,true) && bagTown.Transfer(Good.Log,true,true) &&
    owner.Slots[2].Count==1 && owner.Packed==3,"Take stacks and leave the remainder");
Check(bagTown.MoveSlot(0,5,true) && owner.Slots[5].Count==5 && owner.Slots[0].Count==5 &&
    bagTown.MoveSlot(5,2) && owner.Slots[2].Count==6 && bagTown.MoveSlot(2,0) &&
    owner.Slots[0].Count==10 && owner.Slots[2].Count==1 && owner.Count(Good.Log)==21,"Split, merge, cap and conserve");
Check(!bagTown.MoveSlot(-1,4) && !bagTown.MoveSlot(24,0) && !bagTown.SelectSlot(24) &&
    !bagTown.MoveSlot(2,3,true) && !bagTown.MoveSlot(0,1),"Invalid moves refuse without mutation");
Check(owner.Add(Good.Grain,5,true) && bagTown.MoveSlot(3,10,true) && bagTown.GiveSlot(10,true)
    && bagTown.GrainSeeds==6 && owner.Count(Good.Grain)==3,"Split fresh grain keeps seed custody");
bagTown.SetStock(Good.Plank,9);
bagTown.Iron=1;
Check(bagTown.Equip(Gear.Axe) && bagTown.Upgrade() && bagTown.Equip(Gear.Pickaxe) &&
    bagTown.Equip(Gear.Hammer) && !owner.IronTool,"Keep and switch three tools");
Check(bagTown.MoveSlot(4,0) && owner.Slots[4].Good==Good.Log && bagTown.SelectSlot(0) &&
    owner.Gear==Gear.Axe && owner.IronTool && bagTown.MoveSlot(0,5) && owner.Equipped==5 && owner.Selected==5,"Equipped tool follows a swap and a move");
Check(bagTown.SelectSlot(1) && owner.Gear==Gear.Axe && owner.Selected==1,"Inspect goods without unequipping");
bagTown.TakeCharge();
bagTown.TakeControl(2);
Check(bagTown.Workers[2].Packed==0 && bagTown.SelectSlot(3),"Other villager owns quick slots");
bagTown=JsonSerializer.Deserialize<Town>(Save(bagTown),options);
bagTown.TakeControl(0);
owner=bagTown.Workers[0];
Check(owner.ValidPack() && owner.Equipped==5 && owner.Selected==1 && owner.IronTool &&
    bagTown.Workers[2].Selected==3 && owner.Slots[5].Tool==Gear.Axe,"Village handoff and save retain each layout");
Check(owner.AddOre(23) && bagTown.DepositAll() && !bagTown.DepositAll() && owner.Packed==3 &&
    bagTown.Ore==23 && bagTown.GrainSeeds==9 && bagTown.Available(Good.Log)==21,"Bulk deposit preserves tools and seed returns");
Check(bagTown.Recycle() && owner.Packed==2 && owner.Gear==Gear.None && bagTown.Iron==1 &&
    bagTown.SelectSlot(6) && owner.Gear==Gear.Hammer,"Recycle active tool only");
bagTown.Tend(-6,6,PlotKind.Fell);
Check(!bagTown.SelectSlot(5) && !bagTown.MoveSlot(6,5) && !bagTown.DepositAll(),"No switching during a job");
var brokenBag=new Worker();
brokenBag.Slots[2]=new PackSlot{Good=Good.Log,Count=11};
Check(!brokenBag.ValidPack(),"Reject overflow");
brokenBag.Slots[2]=new PackSlot{Good=Good.Log,Count=1,Tool=Gear.Axe};
Check(!brokenBag.ValidPack(),"Reject mixed items");
brokenBag.Slots[2]=new PackSlot{Good=Good.Stone,Count=1,Fresh=1};
Check(!brokenBag.ValidPack(),"No seed-bearing stone");
brokenBag.Slots[2]=default;
brokenBag.Equipped=2;
Check(!brokenBag.ValidPack(),"Reject phantom tool");
brokenBag.Equipped=-1;
brokenBag.Selected=24;
Check(!brokenBag.ValidPack(),"Reject corrupt selection");
var fullTown=EasyStart();
var fullBag=fullTown.Workers[0];
Check(fullBag.Add(Good.Log,230) && fullBag.Add(Good.Bread,9) && fullBag.Packed==24 &&
    fullBag.Room(Good.Bread)==1 && !fullBag.Add(Good.Bread,2) && fullBag.Count(Good.Bread)==9,
    "Full grid accepts existing stacks without partial overflow");
fullTown.SetStock(Good.Bread,4);
var donor=fullTown.Workers[2];
donor.Slots[0]=new PackSlot {Tool=Gear.Axe,Count=1};
donor.Equipped=0;
Check(fullTown.Transfer(Good.Bread,true,true) && fullTown.Available(Good.Bread)==3 &&
    !fullTown.ExchangeTool(2) && donor.Gear==Gear.Axe && !fullTown.Equip(Gear.Axe) &&
    fullTown.Available(Good.Stone)==3,"No room for transferring or crafting a tool");
Check(fullTown.GiveSlot(23,true) && fullTown.Transfer(Good.Plank,true,true) &&
    fullBag.Count(Good.Plank)==1 && fullTown.Available(Good.Plank)==4 && fullTown.Equip(Gear.Axe) &&
    fullBag.Gear==Gear.Axe && fullBag.Packed==24,"Stack withdrawal respects reserve and payment can free the last slot");
var freshTown=EasyStart();
var grainCarrier=freshTown.Workers[0];
Check(grainCarrier.Add(Good.Grain,50) && grainCarrier.Add(Good.Grain,1,true) && freshTown.Transfer(Good.Grain,false) &&
    grainCarrier.FreshGrain==0 && grainCarrier.Count(Good.Grain)==50 && freshTown.GrainSeeds==5 &&
    freshTown.DepositAll() && freshTown.GrainSeeds==5,"Fresh harvest shortcut bypasses older stored grain");
Console.WriteLine("Passed 24-slot stacks, moves, quick selection, multiple tools, ownership and deposits.");

var locker=Town.NewValley();
var keeper=locker.Workers[locker.Player];
keeper.Slots[0]=new PackSlot {Tool=Gear.Pickaxe,Iron=true,Count=1};
keeper.Equipped=0;
Check(!locker.HallReady && !locker.TransferChest(true,0,true) && locker.Unequip() &&
    locker.TransferChest(true,0,true) && keeper.Chest[0].Iron && keeper.Gear==Gear.None,
    "Remove an equipped tool before storing at camp");
Check(keeper.Add(Good.Grain,4,true) && locker.TransferChest(true,0,false) &&
    locker.TransferChest(true,0,true) && keeper.Chest[1].Fresh==4 && locker.GrainSeeds==4 &&
    locker.Available(Good.Grain)==0,"Storing harvests never donates them");
locker.TakeCharge();
Check(!locker.TransferChest(false,0,false) && !locker.TakeControl(2) &&
    locker.Workers[2].Chest.All(s=>s.Empty) && !locker.TransferChest(false,0,false),"Private storage follows its owner");
locker.Sites[0].Complete=true;
locker=JsonSerializer.Deserialize<Town>(Save(locker),options);
locker.TakeControl(locker.Player);
keeper=locker.Workers[locker.Player];
Check(keeper.ValidPack() && locker.TransferChest(false,0,false) && keeper.Slots[0].Iron &&
    keeper.Slots[0].Tool==Gear.Pickaxe && keeper.Equipped==-1,"Retrieve upgraded tool after hall completion and restore");
Check(keeper.Add(Good.Log,220) && keeper.Add(Good.Grain,48) && locker.ChestAmount(false,1,true)==2 &&
    locker.TransferChest(false,1,true) && keeper.FreshGrain==2 && keeper.Chest[1].Fresh==2 &&
    !locker.TransferChest(false,1,true),"Only the displayed quantity fits in the final stack");
Check(locker.DepositAll() && locker.TransferChest(false,1,true) && locker.DepositAll() && locker.GrainSeeds==8,
    "Every stored seed returns once on donation");
keeper.AddOre(3);
keeper.X=4;
Check(!locker.TransferChest(true,1,true) && keeper.Ore==3,"No remote storage");
keeper.X=0;
Array.Fill(keeper.Chest,new PackSlot {Good=Good.Log,Count=10});
keeper.Chest[8]=new PackSlot {IsOre=true,Count=19};
Check(locker.ChestAmount(true,1,true)==1 && locker.TransferChest(true,1,true) && keeper.Ore==2 &&
    !locker.TransferChest(true,1,true),"Partial ore transfer fills the last chest space");
keeper.Chest[8].Count++;
Check(!keeper.ValidPack(),"Reject invalid stored stacks");
keeper.Chest=new PackSlot[23];
Check(!keeper.ValidPack(),"Reject invalid chest dimensions");
Console.WriteLine("Passed personal chests, private transfers, partial stacks, custody and recovery.");

var kit = EasyStart();
var hero = kit.Workers[0];
Check(!kit.Transfer(Good.None,true) && !kit.Transfer(Good.Log,true), "No imaginary goods");
Check(kit.Transfer(Good.Plank,true) && hero.Count(Good.Plank)==1 && kit.Available(Good.Plank)==4, "Pack removes hall stock");
Check(!kit.Transfer(Good.Plank,true) && !kit.Equip(Gear.Hammer), "Protect startup timber and reject partial payments");
Check(hero.Count(Good.Plank)==1 && kit.Equip(Gear.Axe) && !kit.Equip(Gear.Axe), "Craft axe from pack and hall exactly once");
Check(kit.Available(Good.Stone)==2 && hero.Count(Good.Plank)==0 && hero.Gear==Gear.Axe, "Tool has a cost");
kit.Transfer(Good.Stone,true);
kit.TakeControl(2);
Check(kit.Workers[2].Gear==Gear.None && !kit.Transfer(Good.Stone,false), "Packs do not follow the camera");
kit.TakeControl(0);
kit = JsonSerializer.Deserialize<Town>(Save(kit),options);
Check(kit.Transfer(Good.Stone,false) && kit.Workers[0].Gear==Gear.Axe, "Restore and donate");
kit.MoveTo(3,3);
kit.Tick(4);
Check(!kit.Transfer(Good.Stone,true) && !kit.Recycle(), "No transfers away from hall");
kit.MoveTo(0,1);
kit.Tick(4);
int remaining = kit.Available(Good.Plank); // Liv may have started construction.
Check(kit.Recycle() && !kit.Recycle() && kit.Available(Good.Plank)==remaining+1 && kit.Available(Good.Stone)==3, "Return gear materials exactly once");
kit = EasyStart();
kit.SetStock(Good.Plank,6);
Check(kit.Equip(Gear.Hammer), "Craft hammer");
kit.TakeCharge();
kit.Tick(1);
Check(kit.Place(Kind.Woodcutter,0,-6),"Clear workshop site");
Until(kit, () => kit.Workers[0].Task==Work.Processing);
Check(kit.Workers[0].Timer==160, "Hammer speeds up city construction");
var lumber = EasyStart();
lumber.Equip(Gear.Axe);
lumber.Tend(-6,6,PlotKind.Fell);
Until(lumber, () => lumber.ChopTicks==1);
lumber.Tick(23*.05f);
Check(lumber.Carried(Good.Log)==1, "Axe fells a fir in two strikes");
Console.WriteLine("Passed personal opening, steward handoff, packs and gear.");

var outing = Town.NewValley(mode:Difficulty.Easy);
Check(outing.Tend(-6,6,PlotKind.Fell,true)=="", "Pack a fresh log");
Until(outing, () => outing.Workers[outing.Player].Packed==1);
Check(outing.FirSeeds==3 && outing.Available(Good.Log)==0 && outing.Workers[outing.Player].Task==Work.Manual, "Keep log and seed outside the hall");
outing = JsonSerializer.Deserialize<Town>(Save(outing),options);
outing.MoveTo(0,1);
Until(outing, () => outing.AtHall);
Check(outing.Transfer(Good.Log,false) && outing.FirSeeds==4 && outing.Available(Good.Log)==1, "Donate fresh log and seed once");
Check(outing.Transfer(Good.Log,true) && outing.Transfer(Good.Log,false) && outing.FirSeeds==4, "No seed from exchanging a stored log");
outing.SetStock(Good.Bread,Town.PackSize*10+1);
for (int i=0; i<Town.PackSize; i++) Check(outing.Transfer(Good.Bread,true,true), "Fill pack");
Check(!outing.Transfer(Good.Bread,true) && outing.Tend(-10,6,PlotKind.Fell,true)!="" && outing.Available(Good.Bread)==1, "Full pack prevents collection");

var pit = EasyStart();
Check(!pit.HeadToMine(), "Need a pickaxe and quarry");
Check(pit.Equip(Gear.Pickaxe) && !pit.HeadToMine(), "No entry without a quarry");
pit.SetStock(Good.Log,3);
pit.Transfer(Good.Log,true);
pit.Transfer(Good.Log,true);
Until(pit, () => pit.Sites.Any(s => s.Complete && s.Kind==Kind.Quarry));
Check(pit.HeadToMine() && pit.Depth==0 && !pit.MineOre(), "Walk to the quarry");
Until(pit, () => pit.Depth==1);
Check(!pit.AtHall && !pit.Refine() && !pit.Transfer(Good.Log,false), "No remote forge or donation");
{
    var settings=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
    var mine=JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(pit,settings),settings);
    Check(!mine.StartMining(Good.Zinc) && !mine.StartMining(Good.Gold),"Deep deposits only");
    Check(mine.StartMining(Good.Copper) && !mine.MineOre(),"Choose one quarry metal");
    Until(mine,()=>mine.MiningTicks==0);
    Check(mine.Veins[0]==5 && mine.Workers[0].Count(Good.Copper)==1 && mine.MiningOre==Good.None,"Shared seam");
    var miner=mine.Workers[0];
    miner.Slots[miner.Equipped].Fit=Fitting.Gold;
    Check(mine.Descend() && mine.StartMining(Good.Zinc),"Middle zinc");
    Until(mine,()=>mine.MiningTicks==0);
    Check(miner.Count(Good.Zinc)==3 && mine.Veins[1]==10 && mine.Descend() && mine.StartMining(Good.Gold),"Gold at depth three");
    Until(mine,()=>mine.MiningTicks==0);
    Check(miner.Count(Good.Gold)==4 && mine.Veins[2]==15,"One bonus per full swing");
    mine.Veins[2]=1;
    Check(mine.MineYield(Good.Gold)==1 && mine.StartMining(Good.Gold),"Fragments give no bonus");
    Until(mine,()=>mine.MiningTicks==0);
    Check(miner.Count(Good.Gold)==5 && mine.Veins[2]==0,"Do not overdraw the seam");
}
Check(pit.Descend() && pit.Depth==2 && pit.Workers[0].Count(Good.Log)==1, "Use a log as a brace");
Check(pit.MineOre() && !pit.Descend() && !pit.MineOre(), "One active mining action");
pit.Tick(1);
Check(pit.Workers[0].Ore==0, "No instant ore");
pit = JsonSerializer.Deserialize<Town>(Save(pit), options);
pit.Tick(2);
Check(pit.Workers[0].Ore==2 && pit.Veins[1]==10, "Restore mid-swing without duplicating ore");
Check(pit.Descend() && pit.Depth==3 && !pit.Descend(), "Reach lowest seam");
Check(pit.MineOre(), "Mine deep");
pit.Tick(3);
Check(pit.Workers[0].Ore==5 && pit.Veins[2]==15, "Deep haul");
var chip=JsonSerializer.Deserialize<Town>(Save(pit),options);
var almostFull=chip.Workers[0];
Check(almostFull.AddOre(14) && almostFull.Add(Good.Stone,22*20) && almostFull.OreRoom==1 && !chip.MineOre(),
    "Only take a full haul that fits");
Check(!chip.SelectSlot(1) && !chip.MoveSlot(0,1),"Keep pickaxe in hand underground");
Check(chip.ChipOre() && !chip.ChipOre(), "One careful swing when almost full");
chip.Tick(1);
var abandoned=JsonSerializer.Deserialize<Town>(Save(chip),options);
abandoned.Surface();
Check(abandoned.Veins[2]==15 && abandoned.Workers[0].Ore==19 && abandoned.Workers[0].Practice[(int)Gear.Pickaxe]==2,"Interrupted strike leaves seam untouched");
chip=JsonSerializer.Deserialize<Town>(Save(chip),options);
chip.Tick(2);
Check(chip.Workers[0].Ore==20 && chip.Veins[2]==14 && !chip.CanChip && chip.MiningDuration==54,"One ore fits after restore");
chip.Workers[0].Slots[Array.FindIndex(chip.Workers[0].Slots,s=>s.IsOre)]=default;
chip.Veins[2]=2;
for(int n=0;n<2;n++)
{
    Check(chip.ChipOre() && !chip.CanMine, "Recover a fragment");
    chip.Tick(3);
}
Check(!chip.CanChip && chip.Veins[2]==0 && chip.Workers[0].Ore==2,"Finite seam exhausted exactly");
pit.Surface();
pit.MoveTo(0,1);
Until(pit, () => pit.AtHall);
Check(pit.UnloadOre() && !pit.UnloadOre() && pit.Ore==5, "Give the hall ore once");
pit.SetStock(Good.Log,0);
Check(!pit.Refine() && pit.Ore==5, "No free fuel");
pit.SetStock(Good.Log,2);
Check(pit.Refine() && pit.Ore==3 && pit.Iron==1 && pit.Available(Good.Log)==1, "Refine ore and fuel");
Check(pit.Upgrade() && !pit.Upgrade() && pit.Iron==0 && pit.Workers[0].IronTool, "Upgrade once");
Check(pit.HeadToMine(), "Revisit");
Until(pit, () => pit.Depth==1);
Check(!pit.Descend() && pit.MineOre(), "A brace needs a packed log");
pit.Tick(1.5f);
Check(pit.Workers[0].Ore==1, "Iron pickaxe halves mining time");
Check(pit.MineOre(), "Start a second swing");
pit.Surface();
pit.Tick(4);
Check(pit.Workers[0].Ore==1, "Exit cancels unfinished work");
Check(pit.HeadToMine(), "Re-enter without resetting deposits");
Until(pit, () => pit.Depth==1);
for (int i=0; i<5; i++)
{
    Check(pit.MineOre(), "Extract remaining surface ore");
    pit.Tick(1.5f);
}
pit.Surface();
pit.MoveTo(0,1);
Until(pit, () => pit.AtHall);
Check(pit.UnloadOre() && pit.HeadToMine(), "Return with empty pack");
Until(pit, () => pit.Depth==1);
Check(pit.Veins[0]==0 && !pit.MineOre(), "Exhaustion persists on return with space");
pit.Surface();
pit.MoveTo(0,1);
Until(pit, () => pit.AtHall);
Check(pit.Recycle() && pit.Iron==1 && !pit.Workers[0].IronTool, "Recover iron from old pickaxe");
Check(pit.Equip(Gear.Hammer) && pit.Upgrade(), "Use recovered iron on hammer");
var neighbours=EasyStart();
neighbours.Iron=1;
Check(neighbours.Equip(Gear.Axe) && neighbours.Upgrade(), "Prepare iron axe for a neighbour");
var neighbour=neighbours.Workers[3];
var giving=neighbours.Workers[0];
int[] beforeGift=Snapshot(neighbours);
Check(!neighbours.ExchangeTool(0) && !neighbours.ExchangeTool(99), "Reject self and unknown neighbour");
Check(neighbours.ExchangeTool(3) && neighbour.Gear==Gear.Axe && neighbour.IronTool &&
    giving.Gear==Gear.None && !giving.IronTool && beforeGift.SequenceEqual(Snapshot(neighbours)), "Give a complete tool without creating materials");
Check(neighbours.ExchangeTool(3) && giving.IronTool && neighbour.Gear==Gear.None, "Take back the same tool");
neighbour.Slots[0]=new PackSlot {Tool=Gear.Hammer,Count=1};
neighbour.Equipped=0;
neighbour.Add(Good.Grain);
giving.Add(Good.Stone);
neighbour.Practice[(int)Gear.Axe]=Worker.Trained;
Check(neighbours.ExchangeTool(3) && giving.Gear==Gear.Hammer && !giving.IronTool &&
    neighbour.Gear==Gear.Axe && neighbour.IronTool && neighbour.Count(Good.Grain)==1 &&
    giving.Count(Good.Stone)==1 && giving.Practice[(int)Gear.Axe]==0 &&
    neighbour.Practice[(int)Gear.Axe]==Worker.Trained && Snapshot(neighbours).SequenceEqual(beforeGift),
    "Swapping two tools keeps practice and packed goods with their owners");
neighbour.Task=Work.Back;
Check(!neighbours.ExchangeTool(3),"Wait for a returning neighbour to finish");
neighbour.Task=Work.Idle;
neighbours.MoveTo(4,1);
Check(!neighbours.ExchangeTool(3),"No handoffs on the road");
Until(neighbours,()=>!neighbours.HasTarget);
Check(!neighbours.ExchangeTool(3),"No remote equipment changes");
var trained=new Town();
var apprentice=trained.Workers[5];
apprentice.Slots[0]=new PackSlot {Tool=Gear.Hammer,Count=1};
apprentice.Equipped=0;
Check(trained.Place(Kind.Cottage,-5,0),"First apprentice project");
Until(trained,()=>apprentice.Task==Work.Processing);
Check(!trained.CanExchangeTool(5) && apprentice.Timer==320, "Available hammer holder automatically builds");
trained.Suspend(1);
Check(apprentice.Practice[(int)Gear.Hammer]==0,"Interrupted work grants no practice");
Until(trained,()=>apprentice.Task==Work.Idle);
trained.Suspend(1);
Until(trained,()=>trained.Sites[1].Complete);
Check(apprentice.Practice[(int)Gear.Hammer]==1,"One credit for one finished building");
trained.SetStock(Good.Plank,9);
foreach(int x in new[]{-10,-15})
{
    Until(trained,()=>apprentice.Task==Work.Idle);
    Check(trained.Place(Kind.Cottage,x,0),"Practice project");
    Until(trained,()=>trained.Sites.Last().Complete);
}
Check(trained.TakeControl(5) && trained.TakeControl(1),"Change jobs and control");
trained=JsonSerializer.Deserialize<Town>(Save(trained),options);
apprentice=trained.Workers[5];
Until(trained,()=>apprentice.Task==Work.Idle);
Check(trained.Place(Kind.Cottage,-20,0),"Trained project");
Until(trained,()=>apprentice.Task==Work.Processing);
Check(apprentice.WorkTicks(Gear.Hammer,80)==72 && apprentice.Timer==245 && apprentice.Practice[(int)Gear.Axe]==0, "Happy builders gain a bonus on top of trade practice across saves");
Console.WriteLine("Passed neighbour tools and persistent training.");
var builder = EasyStart();
builder.SetStock(Good.Plank,6);
builder.Iron=1;
Check(builder.Equip(Gear.Hammer) && builder.Upgrade(), "Equip iron hammer before first job");
builder.TakeCharge();
builder.Tick(1);
Check(builder.Place(Kind.Woodcutter,0,-6), "Build with iron hammer");
Until(builder, () => builder.Workers[0].Task==Work.Processing);
Check(!builder.Sites[1].Complete && builder.Workers[0].Timer==120, "Iron hammer builds a woodcutter in 120 ticks");
var sharp = EasyStart();
sharp.Iron=1;
Check(sharp.Equip(Gear.Axe) && sharp.Upgrade(), "Upgrade axe");
sharp.Tend(-6,6,PlotKind.Fell);
Until(sharp, () => sharp.ChopTicks==1);
sharp.Tick(11*.05f);
Check(sharp.Carried(Good.Log)==1 && sharp.Workers[0].Practice[(int)Gear.Axe]==1, "Iron axe fells in one strike and earns practice");
Console.WriteLine("Passed mine access, depletion, depth, refining and all iron tools.");

var trek = new Town { GrainSeeds = 0, FirSeeds = 0 };
trek.TakeControl(0);
Check(trek.Tend(6,6,PlotKind.Plant)!="" && trek.Tend(6,6,PlotKind.Sapling)!="", "Planting requires stock");
var wild = trek.Finds[0];
int fx = Town.Fine(wild.X), fz = Town.Fine(wild.Z);
Check(!trek.CanRoad(wild.X,wild.Z) && trek.Tend(fx,fz,PlotKind.Gather)=="", "Gather a wild patch");
trek.Tick(.1f);
Check(trek.GrainSeeds==0 && trek.FirSeeds==0, "No reward from a distance");
Until(trek, () => !trek.HasTarget);
Check(trek.GrainSeeds==wild.GrainSeeds && trek.FirSeeds==wild.FirSeeds, "Wild seeds enter shared stock");
trek = JsonSerializer.Deserialize<Town>(Save(trek), options);
Check(trek.Tend(fx,fz,PlotKind.Gather)!="" && trek.CanRoad(wild.X,wild.Z), "Spent patch stays empty");
trek.Tend(6,6,PlotKind.Plant);
trek.MoveTo(1,2);
trek.Tick(5);
Check(trek.GrainSeeds==wild.GrainSeeds && trek.Plots.Count==0, "Cancelled planting spends nothing");
trek.Tend(6,6,PlotKind.Plant);
trek.GrainSeeds=0;
trek.Tick(5);
Check(trek.Plots.Count==0 && trek.GrainSeeds==0, "Recheck seeds on arrival");
trek.GrainSeeds=1;
trek.Tend(6,6,PlotKind.Plant);
Until(trek, () => trek.Plots.Count==1);
Check(trek.GrainSeeds==0, "A plot costs one seed");
Until(trek, () => trek.Plots[0].Ripe);
trek.Tend(6,6,PlotKind.Harvest);
Until(trek, () => trek.Carried(Good.Grain)==1);
Check(trek.GrainSeeds==0, "Seeds travel with grain");
Until(trek, () => trek.GrainSeeds==1);
Check(trek.Available(Good.Grain)==1, "Harvest replenishes seed at hall");


var villageFarm=new Town();
Check(villageFarm.Place(Kind.Farm,5,0),"Place village farm");
Until(villageFarm,()=>villageFarm.Sites[1].Complete);
villageFarm.PlanGrain(1);
Until(villageFarm,()=>villageFarm.GrainSeeds==3);
var farmSite=villageFarm.Sites[1];
Check(farmSite.Beds.Count(b=>b>0)==1,"One seed per bed");
villageFarm.Suspend(1);
villageFarm.Tick(30);
Check(farmSite.Beds.Max()==Site.NeedsCare,"Untended grain stops growing");
var cleared=JsonSerializer.Deserialize<Town>(Save(villageFarm),options);
Check(cleared.Demolish(1) && cleared.GrainSeeds==4 && !cleared.Demolish(1),"Salvage seed once");
villageFarm.Suspend(1);
Until(villageFarm,()=>villageFarm.Workers.Any(w=>w.Task==Work.TendField));
Until(villageFarm,()=>villageFarm.Workers.Any(w=>w.Task==Work.Harvest));
Until(villageFarm,()=>villageFarm.Carried(Good.Grain)>0);
Check(villageFarm.Available(Good.Grain)==0,"Grain must reach the hall first");
Until(villageFarm,()=>villageFarm.Available(Good.Grain)==1);
var farmCheckpoint=Save(villageFarm);
Check(!farmCheckpoint.Contains("KeeperAwake") && !farmCheckpoint.Contains("OfferingDay") &&
    !farmCheckpoint.Contains("LastGiftSun") && !farmCheckpoint.Contains("Sunlight"),"No keeper state in farm checkpoint");
var restoredFarm=JsonSerializer.Deserialize<Town>(farmCheckpoint,options);
Check(restoredFarm.Available(Good.Grain)==1 && !restoredFarm.Known(0,-24),"Harvest restores without revealing distant land");
var choice=new Town();
choice.Sites.Add(new Site {Kind=Kind.Farm,Complete=true,X=5,Field=FieldOrderChecks.Prepared(3,3),Beds=new[]{Site.Ripe,0}});
var seedFirst=JsonSerializer.Deserialize<Town>(Save(choice),options);
seedFirst.Sites[1].SowFirst=true;
choice.Tick(.05f); seedFirst.Tick(.05f);
Check(choice.Workers.Any(w=>w.Task==Work.Harvest) && seedFirst.Workers.Any(w=>w.Task==Work.Sow),"Crop priority changes the trip");
var normalCrop=new Town();
normalCrop.SetStock(Good.Bread,2);
normalCrop.Sites.Add(new Site {Kind=Kind.Farm,Complete=true,X=5,Field=FieldOrderChecks.Prepared(3,3),Beds=new[]{Site.NeedsCare,0}});
Until(normalCrop,()=>normalCrop.Sites[1].Beds[0]!=Site.NeedsCare);
Check(normalCrop.Sites[1].Beds[0]==Site.NeedsCare+1 && normalCrop.Available(Good.Grain)==0,
    "Tending resumes normal growth before harvest");
Until(normalCrop,()=>normalCrop.Available(Good.Grain)>0);
Check(normalCrop.Available(Good.Bread)==2 && !normalCrop.Known(0,-24),"No bread spent or land revealed by a farm");
Check(new Town().CanPlace(Kind.Farm,0,-11),"Former keeper land follows ordinary placement rules");
Console.WriteLine("Passed field care, harvest order, seed custody and normal growth.");

var fields = new Town { GrainSeeds = 0 };
Check(fields.Place(Kind.Farm,5,0), "Farm in empty valley");
fields.Tick(45);
Check(fields.Sites[1].Complete && fields.Available(Good.Grain)==0, "A farm cannot sow without seeds");
fields.PlanGrain(1);
fields.GrainSeeds=1;
Until(fields, () => fields.GrainSeeds==0);
fields.Suspend(1);
fields.Tick(15);
Check(fields.Available(Good.Grain)==0 && fields.GrainSeeds==0, "Suspended farm keeps its sown seed");
fields.Suspend(1);
Until(fields, () => fields.Carried(Good.Grain)==1);
fields.Suspend(1);
Until(fields, () => fields.Available(Good.Grain)==1);
Check(fields.GrainSeeds==1, "Farm harvest returns the sown seed");

var wilds = new Town();
wilds.Bridges.Add(0);
wilds.TakeControl(0);
while (wilds.Finds.Count>0)
{
    var patch = wilds.Finds.First();
    if(!wilds.Known(patch.X,patch.Z)) Explore(wilds,patch.X,patch.Z);
    int grain = wilds.GrainSeeds, cones = wilds.FirSeeds;
    Check(wilds.Tend(Town.Fine(patch.X),Town.Fine(patch.Z),PlotKind.Gather)=="", "Reach seed patch");
    Until(wilds, () => !wilds.HasTarget);
    Check(wilds.GrainSeeds==grain+patch.GrainSeeds && wilds.FirSeeds==cones+patch.FirSeeds, "One reward per patch");
    Check(patch.FirSeeds==wild.FirSeeds, "Equal yields on either bank");
    wilds = JsonSerializer.Deserialize<Town>(Save(wilds),options);
    Check(wilds.FindAt(patch.X,patch.Z)==null, "Patch depletion survives a checkpoint");
}
wilds.GrainSeeds=wilds.FirSeeds=0;
wilds.DayTick=Town.DaySeconds*20-2;
wilds.Tick(.05f);
var dawn=JsonSerializer.Deserialize<Town>(Save(wilds),options);
Check(dawn.Finds.Count==0,"A picked valley stays empty until dawn");
wilds.Tick(.05f);
dawn.Tick(.05f);
var fresh=wilds.Finds.Single();
Check(Save(wilds)==Save(dawn) && wilds.GrainSeeds==0 && wilds.FirSeeds==0 &&
    wilds.TravelTime(0,1,fresh.X,fresh.Z)>0,"Dawn offers one reachable patch, no free seeds");
Explore(dawn,fresh.X,fresh.Z);
dawn.Finds.Clear();
dawn.Day--;
dawn.DayTick=Town.DaySeconds*20-1;
Check(new[]{(1,0),(-1,0),(0,1),(0,-1)}.Any(d =>
    dawn.BuildRoad(fresh.X,fresh.Z,fresh.X+d.Item1,fresh.Z+d.Item2)),"Road through previous clearing");
dawn.Tick(.05f);
Check(dawn.Finds.Count==1 && dawn.FindAt(fresh.X,fresh.Z)==null,"Dawn skips a new road");
wilds.Tick(Town.DaySeconds);
Explore(wilds,fresh.X,fresh.Z);
Check(wilds.Finds.Single()==fresh && wilds.Tend(Town.Fine(fresh.X),Town.Fine(fresh.Z),PlotKind.Gather)=="","Unpicked find stays put");
Until(wilds,()=>!wilds.HasTarget);
Check(wilds.GrainSeeds==fresh.GrainSeeds && wilds.FirSeeds==fresh.FirSeeds && wilds.Finds.Count==0,"One reward after renewal");
Console.WriteLine("Passed seed costs, farm suspension, wild discoveries and renewal.");

var woods = new Town();
woods.TakeControl(0);
var fir = woods.Trees.First();
Check(woods.Tend(fir.GX, fir.GZ, PlotKind.Fell) == "", "Choose mature fir");
woods.Tick(.1f);
Check(woods.Trees.Contains(fir) && woods.Carried(Good.Log)==0, "No remote chopping");
Until(woods, () => woods.ChopTicks>0);
woods.MoveTo(0,1);
Check(woods.ChopTicks==0 && woods.Trees.Contains(fir), "Interrupted swing leaves fir intact");
woods.Tend(fir.GX, fir.GZ, PlotKind.Fell);
Until(woods, () => woods.ChopTicks>0);
woods = JsonSerializer.Deserialize<Town>(Save(woods), options);
fir = woods.Trees.First();
var blockedByFir=woods.PlanRoad(-4,3,-2,3);
Check(blockedByFir.Issue!=null && blockedByFir.IsCurrent(woods), "Fir blocks the selected route");
Until(woods, () => woods.Carried(Good.Log)==1);
Check(!blockedByFir.IsCurrent(woods) && woods.PlanRoad(-4,3,-2,3).Issue==null, "Felling invalidates a blocked road preview");
Check(woods.FirSeeds==3, "Fir seeds travel home");
Check(!woods.Trees.Contains(fir) && woods.Available(Good.Log)==0, "One tree becomes one carried log");
woods = JsonSerializer.Deserialize<Town>(Save(woods), options);
Until(woods, () => woods.Available(Good.Log)==1);
Check(woods.FirSeeds==4, "One seed delivered with log");
var clearAfterCut=woods.PlanRoad(-4,3,-2,3);
Check(clearAfterCut.Issue==null && clearAfterCut.IsCurrent(woods), "Cleared route can be confirmed");
Check(woods.Tend(fir.GX, fir.GZ, PlotKind.Sapling) == "", "Replant");
Until(woods, () => woods.Trees.Count==3);
Check(!clearAfterCut.IsCurrent(woods) && woods.PlanRoad(-4,3,-2,3).Issue!=null, "Replanting invalidates a clear road preview");
Check(woods.FirSeeds==3, "Seed consumed at planting");
Check(woods.Tend(fir.GX, fir.GZ, PlotKind.Fell) != "" && !woods.CanRoad(Town.Parent(fir.GX), Town.Parent(fir.GZ)), "Protect young tree");
woods = JsonSerializer.Deserialize<Town>(Save(woods), options);
Until(woods, () => woods.Trees.All(t => t.Ripe));
Check(woods.Available(Good.Log)==1, "Growing trees never credits logs");
var grove = new Town();
grove.Trees.Clear();
Check(grove.Place(Kind.Woodcutter, -7, 4), "Woodcutter without trees");
grove.Tick(90);
Check(grove.Sites[1].Complete && grove.Available(Good.Log)==0 && grove.Trees.Count==0, "No infinite timber");
grove.FirSeeds=0;
grove.Knowledge[(int)Study.Nursery]=true;
grove.Sites.Add(new Site {Kind=Kind.Forester,Complete=true,X=5});
Check(grove.MarkWood(2,WoodOrder.Birch,new[]{(5,-4)}),"Mark a birch grove");
grove.Tick(60);
Check(grove.Trees.Count==0 && grove.Available(Good.Log)==0, "Forester needs seeds too");
grove.FirSeeds=1;
Until(grove, () => grove.Trees.Count>0);
Check(!grove.Trees[0].Ripe && grove.Available(Good.Log)==0, "Forester plants first");
Until(grove, () => grove.Sites[1].Logs>=4);
Console.WriteLine("Passed manual felling, custody, regrowth and autonomous forestry.");

var settlement = new Town();
settlement.Tick(30);
Check(settlement.Sites.Count == 1 && settlement.TakeControl(0), "Manual opening");
Check(!settlement.Appoint(0) && settlement.Appoint(1), "Choose a separate steward");
settlement.Tick(0);
Check(settlement.Sites.Count == 1, "Paused steward");
Until(settlement, () => settlement.Sites.Count == 2);
Check(settlement.Sites[1].Kind == Kind.Woodcutter && !settlement.Sites[1].Complete, "Order physical construction");
var takeover = JsonSerializer.Deserialize<Town>(Save(settlement), options);
takeover.TakeCharge();
takeover.Tick(100);
Check(takeover.Sites.Count == 2 && takeover.Sites[1].Complete, "Keep ordered work after takeover");
Check(takeover.Appoint(1) && takeover.TakeControl(1) && takeover.Steward == 1, "Playing the steward preserves delegation");
var veto = JsonSerializer.Deserialize<Town>(Save(settlement), options);
veto.Cancel(1);
veto.Tick(100);
Check(veto.Planning && veto.Steward==1 && !veto.Sites.Exists(s=>s.Kind==Kind.Woodcutter), "Respect cancellation without dismissing steward");
var delegated = JsonSerializer.Deserialize<Town>(Save(settlement), options);
Until(delegated, () => delegated.Available(Good.Bread)>=4);
Check(delegated.Controlled == 0 && delegated.Steward == 1 && delegated.Sites.Count >= 8 &&
    new[]{Kind.Woodcutter,Kind.Sawmill,Kind.Quarry,Kind.Farm,Kind.Windmill,Kind.Bakery}
        .All(k=>delegated.Sites.Any(s=>s.Kind==k && s.Complete)), "Grow to bread during personal play");

var gardener = new Town();
gardener.TakeControl(0);
gardener.Appoint(1);
gardener.Tick((gardener.PlanningInterval-1)/20f);
Check(gardener.Tend(-10, -10, PlotKind.Plant) == "", "Send gardener to first candidate yard");
gardener.Tick(10);
Check(gardener.Plots.Count == 1 && gardener.Sites.Count >= 2, "Steward leaves the gardener's destination free");
gardener.Suspend(1);
int pausedCount = gardener.Sites.Count;
gardener.Tick(60);
Check(gardener.Sites.Count == pausedCount, "Respect suspension");
gardener.Suspend(1);
Until(gardener, () => gardener.Available(Good.Bread)>=4);
Check(gardener.Plots.Single().Ripe, "Garden and workshops grow together");
Console.WriteLine("Passed steward growth, takeover, cancellation, personal gardening and recovery.");

var copy = JsonSerializer.Deserialize<Town>(Save(town), options);
town.Tick(15);
for (int i = 0; i < 300; i++) copy.Tick(.05f);
Check(Save(town) == Save(copy), "Mid-route save diverged");
Until(town, () => town.Available(Good.Bread) >= 4);
Check(town.Sites.All(s => s.Complete), "All workshops constructed");
var fork = new Town();
Check(fork.BuildRoad(0,1,3,3),"First elbow");
string oneWay=Save(fork);
Check(fork.PlanRoad(0,1,3,3,true).Issue=="Already connected by road" &&
    !fork.BuildRoad(0,1,3,3,true) && !fork.BuildRoad(3,3,0,1) && Save(fork)==oneWay,
    "A different elbow still connects the same points");
var gates=new Town();
Check(gates.Place(Kind.Woodcutter,5,0) && gates.BuildRoad(0,1,5,1) &&
    gates.BuildRoad(0,1,0,3) && gates.BuildRoad(5,1,5,3),"Gates and two outward branches");
string openBranches=Save(gates);
Check(!gates.BuildRoad(0,3,5,3) && !gates.BuildRoad(-1,3,6,3) && Save(gates)==openBranches,
    "No staged second gate route even when both crossings are internal");
var corrupt=new Town();
Check(corrupt.BuildRoad(0,3,5,3),"Independent stretch");
for(int i=0;i<corrupt.Roads.Length;i++) corrupt.Roads[i]|=gates.Roads[i];
Check(!corrupt.ValidRoads(),"Reject a reciprocal loop on restore");
var road = new Town();
string beforeRoad=Save(road);
var proposal=road.PlanRoad(0,1,6,1);
Check(proposal.Issue==null && proposal.Cells.Count==7 && proposal.TripSeconds==2.7f &&
    Save(road)==beforeRoad,"Preview compares the same trip without marking land");
Check(road.BuildRoad(0,1,6,1) && road.Road(4,1) && road.TravelTime(0,1,6,1)==proposal.TripSeconds &&
    road.TravelTime(6,1,0,1)==proposal.TripSeconds,"Road cost in both directions");
string afterRoad=Save(road);
Check(!road.BuildRoad(6,1,0,1), "Reverse duplicate paving");
Check(!road.BuildRoad(0,1,6,1) && !road.BuildRoad(4,2,4,2) && !road.BuildRoad(-2,1,2,1) &&
    !road.BuildRoad(1,0,-1,0) && Save(road)==afterRoad,"Duplicate, point, partial and blocked roads roll back entirely");
Check(road.BuildRoad(2,2,6,2) && road.TravelTime(4,1,4,2)==.45f && road.TravelTime(4,1,5,2)==.65f,
    "Parallel lanes give no pavement bonus across an unbuilt gap or diagonal");
Check(road.BuildRoad(3,0,3,2) && road.RoadEdges(3,1)==15 && road.RoadEdges(3,2)==11 &&
    road.BuildRoad(0,1,-1,1),"Crossings, T junctions and extensions");
var painted=road.RoadChanges(null).ToDictionary(cell=>(cell.x,cell.z),cell=>cell.edges);
var priorRoads=road.Roads;
Check(painted.Count==14 && painted[(3,1)]==15 && !road.RoadChanges(priorRoads).Any(),
    "Initial road mask includes every branch and ignores an unchanged map");
Check(road.BuildRoad(-1,1,-2,1) && road.RoadChanges(priorRoads).Count()==2 &&
    road.RoadChanges(priorRoads).All(c=>c.edges==road.RoadEdges(c.x,c.z)) &&
    new Town().RoadChanges(road.Roads).Count(c=>c.edges==0)==15,
    "Road mask updates both ends of an extension and clears removed links");
var restoredRoad=JsonSerializer.Deserialize<Town>(Save(road),options);
Check(restoredRoad.ValidRoads() && restoredRoad.RoadEdges(3,1)==15 && !restoredRoad.BuildRoad(3,2,3,1),
    "Restored connections still protect against paving twice");
restoredRoad.Roads[Array.FindIndex(restoredRoad.Roads,v=>v!=0)]=0;
Check(!restoredRoad.ValidRoads(),"Reject a one-sided road in a checkpoint");
var elbow=new Town();
var blockedBend=elbow.PlanRoad(-3,0,3,2);
var clearBend=elbow.PlanRoad(-3,0,3,2,true);
Check(blockedBend.Issue!=null && blockedBend.Cells.Count==9 && blockedBend.Cells[6]==(3,0) &&
    clearBend.Issue==null && clearBend.Cells[2]==(-3,2) && elbow.BuildRoad(-3,0,3,2,true) &&
    elbow.TravelTime(-3,0,3,2)==clearBend.TripSeconds,"Alternate bend avoids the hall");
var staleRoad=new Town();
Check(staleRoad.PlanRoad(2,2,5,2).Issue==null && staleRoad.Place(Kind.Farm,4,2) &&
    !staleRoad.BuildRoad(2,2,5,2) && !staleRoad.Road(2,2),"Recheck occupancy at commit");
foreach (int target in new[] { 1, 2 })
{
    var t = new Town();
    t.Place(Kind.Farm, -5, 0);
    t.Place(Kind.Quarry, 5, 0);
    t.Prioritize(target);
    Until(t, () => t.Sites[target].Complete);
    Check(t.Sites[3 - target].Planks == 0, "Priority must change the recipient of the unprotected plank");
}

int Arrival(bool shortcut)
{
    var t = new Town();
    Check(t.Place(Kind.Woodcutter, 5, 0), "Yard beside road");
    t.Tick(.5f);
    if (shortcut) Check(t.BuildRoad(0, 1, 6, 1), "Mid-haul road");
    for (int tick = 0; tick < 200; tick++)
    {
        t.Tick(.05f);
        Check(t.Available(Good.Plank) + t.Carried(Good.Plank) + t.Sites[1].Planks == 5, "Plank on the road");
        if (t.Sites[1].Planks == 1)
        {
            Check(t.Road(5,1)==shortcut, "Delivery preserves the chosen surface");
            return tick;
        }
    }
    throw new Exception("Plank did not arrive");
}
int pavedTicks=Arrival(true)+1, meadowTicks=Arrival(false)+1;
Check(pavedTicks == meadowTicks, "Paving preserves delivery time");
Console.WriteLine($"Passed road planning and plank arrival after the choice ({meadowTicks} ticks over grass, {pavedTicks} paved).");

{
    var t=new Town();
    Check(t.Place(Kind.Bakery,-8,-4),"Bakery balance fixture");
    Until(t,()=>t.Sites[1].Stones==1);
    Check(t.Reserved(Good.Plank)==1 && t.Reserved(Good.Stone)==1 &&
        t.Balance(Good.Plank)==0 && t.Balance(Good.Stone)==0,"Staged supplies remain held");
    t.Suspend(1);
    t.DayTick=Town.DaySeconds*20-1;
    t.Tick(.05f);
    t.Cancel(1);
    foreach(var good in new[] {Good.Plank,Good.Stone})
        Check(t.Balance(good,true)==0 && t.Balance(good)==0,"Cancellation across dawn keeps both days balanced");
    t=new Town();
    Check(t.Place(Kind.Bakery,-8,-4),"Completed bakery fixture");
    Until(t,()=>t.Sites[1].Complete);
    Check(t.Balance(Good.Plank)==-1 && t.Balance(Good.Stone)==-2,"Construction spends staged materials at completion");
}

var salvaged = new Town();
salvaged.Place(Kind.Bakery, -8, -4);
Until(salvaged, () => salvaged.Sites[1].Stones == 1);
salvaged.Cancel(1);
Check(salvaged.Available(Good.Plank) == 4 && salvaged.Reserved(Good.Plank) == 1, "Staged goods wait at cancelled gate");
for (int i = 0; i < 1000; i++)
{
    salvaged.Tick(.05f);
    foreach (Good g in new[] { Good.Stone, Good.Plank })
        Check(salvaged.Available(g) + salvaged.Reserved(g) + salvaged.Carried(g) == (g == Good.Plank ? 5 : 3), "Custody on cancellation");
}
Check(salvaged.Available(Good.Plank) == 5 && salvaged.Available(Good.Stone) == 3, "Salvage arrived");

Console.WriteLine("Passed settlement production, shortage, suspension, roads and save replay.");

var reach = new Town();
reach.Bridges.Add(0);
reach.TakeControl(0);
Explore(reach,20,-14);
Explore(reach,-33,33);
reach.ReleaseControl();
Check(reach.Place(Kind.Woodcutter, 20, -14), "Build a logging camp across the river");
Check(!reach.Place(Kind.Farm, 8, 2) && !reach.Place(Kind.Farm, -reach.MapRadius, 33), "Leave river and border clear");
Check(!reach.BuildRoad(5, 3, 11, 3) && !reach.Road(5, 3), "No roads through water");
Check(reach.BuildRoad(5, 0, 11, 0), "Road across bridge");
Until(reach, () => reach.Workers.Any(w => w.X==8 && w.Z==0 && w.Cargo==Good.Plank));
Until(reach, () => reach.Sites[1].Logs>0);
Check(reach.Place(Kind.Farm,-33,33), "Far corner");
reach.Sites[2].MayorField=true;
Until(reach, () => reach.Available(Good.Grain)>0);
Console.WriteLine("Passed distant construction, bridge crossing and deliveries.");

for (int c = -150; c <= 150; c++)
    Check(Town.Fine(Town.FineCentre(c)) == c && Town.Parent(c) == (int)Math.Floor(c / 2d), "Two garden squares per walking step");
Check(Town.FineCentre(1)-Town.FineCentre(0)==.5f, "Garden scale");
var meadow = new Town();
Check(!meadow.TakeControl(-1) && meadow.TakeControl(0), "Select existing worker");
var farmer = meadow.Workers[0];
meadow.MoveTo(-4, 1);
meadow.Tick(.25f);
Check(farmer.X < 0 && farmer.X > -4, "Walk to destination");
meadow.Tend(-5, -1, PlotKind.Plant);
Check(meadow.Plots.Count == 0, "No planting at a distance");
Until(meadow, () => meadow.Plots.Count == 1);
Check(farmer.X == -3 && farmer.Z == -1, "Negative fine coordinates use floor");
meadow.Tend(-5, -1, PlotKind.Harvest);
meadow.Tick(1);
Check(meadow.Plots.Count == 1 && meadow.Carried(Good.Grain) == 0, "No unripe harvest");
var loaded = JsonSerializer.Deserialize<Town>(Save(meadow), options);
meadow.Tick(31);
loaded.Tick(31);
Check(Save(meadow) == Save(loaded) && loaded.Plots[0].Ripe, "Resume growth");
meadow.Tend(-5, -1, PlotKind.Harvest);
Until(meadow, () => farmer.Cargo == Good.Grain);
Check(meadow.Available(Good.Grain) == 0 && meadow.Plots.Count == 0, "Grain is carried");
meadow.ReleaseControl();
Until(meadow, () => meadow.Available(Good.Grain) == 1);
Check(meadow.Controlled == -1 && farmer.Task == Work.Idle, "Rejoin workforce");
meadow.TakeControl(1);
for (int i = 0; i < 36; i++)
{
    int count = i + 1;
    meadow.Tend(8 + i % 6, i / 6, i % 2 == 0 ? PlotKind.Flowers : PlotKind.Fence);
    Until(meadow, () => meadow.Plots.Count == count);
}
Check(!meadow.BuildRoad(3, 0, 5, 0) && !meadow.Place(Kind.Farm, 4, 0), "Protect occupied cells");
meadow.Tend(8, 0, PlotKind.Clear);
Until(meadow, () => meadow.Plots.Count == 35);
Check(meadow.BuildRoad(2, 1, 3, 1), "Garden path");
meadow.Tend(6, 2, PlotKind.Fence);
meadow.Tick(5);
meadow.Tend(-2, 3, PlotKind.Plant);
meadow.Tick(5);
Check(meadow.Plots.Count == 35, "No decorations on road or hall");

var control = new Town();
Check(control.Place(Kind.Farm, 5, 0), "Farm clear of bank");
control.Tick(1);
Check(control.Workers[0].Cargo == Good.Plank && control.TakeControl(0), "Take over loaded porter");
control.MoveTo(-3, 0);
control.Suspend(1);
Until(control, () => control.Workers[0].X == -3);
Check(control.Available(Good.Plank) == 5 && !control.Demolish(1), "Return cargo before going elsewhere");
control.ReleaseControl();
control.Suspend(1);
Until(control, () => control.Sites[1].Complete);
control.Sites[1].Stores[(int)Good.Flour] = 1;
control.Sites[1].Ready = Good.Grain;
control.Sites[1].ReadyCount = 1;
Check(!control.Demolish(0) && control.Demolish(1), "Remove only workshop");
Check(control.Available(Good.Plank) == 4, "No instant refund");
Until(control, () => control.Available(Good.Plank) == 5 && control.Available(Good.Flour) == 1 && control.Available(Good.Grain) == 1);
Console.WriteLine("Passed control, grain custody, 36-cell decoration, recovery and demolition.");

var grid = new Town();
var yard = Town.Yard(-4, 3);
Check(yard.GX == -10 && yard.GZ == 4 && yard.Width == 6 && yard.Height == 6, "Yard is 36 fine cells");
Check(yard.CentreX == -4 && yard.CentreZ == 3 && yard.MaxGX == -5 && yard.MaxGZ == 9, "Signed bounds");
Check(!yard.Overlaps(Town.Yard(-1, 3)) && yard.Overlaps(Town.Yard(-2, 3)), "Touch vs overlap");
Check(!grid.BuildRoad(-3, -1, 1, -1) && !grid.Road(-3, -1), "Hall body blocks road atomically");
Check(grid.BuildRoad(-4, 1, 3, 1), "Front strip provides access");
Check(!grid.Place(Kind.Woodcutter, -5, 1) && grid.Place(Kind.Woodcutter, -5, 0), "Road can only overlap frontage");
Check(grid.TravelTime(0, 1, -5, -1) < 0 && !grid.CanRoad(-4, 0), "Building body blocks walking and roads");
Check(grid.Occupied(Town.StepArea(-6, 1)) && !grid.Occupied(Town.StepArea(-7, 1)), "Yard occupancy");
Check(grid.Occupied(new GridFootprint(-14, 0, 3, 1)), "Partial tree collision");
Check(!grid.GardenGround(7, -2) && !grid.GardenGround(9, 3), "Reserve both banks");
grid.Bridges.Add(0);
Check(grid.BuildRoad(6, 0, 10, 0), "Bridge remains connected");
Check(grid.TakeControl(0) && grid.MoveTo(-5, -1) != "" && grid.MoveTo(-5, 1) == "", "Manual access follows building masks");
Until(grid, () => !grid.HasTarget);
Check(grid.Workers[0].X == -5 && grid.Workers[0].Z == 1, "Enter through gate");
Console.WriteLine("Passed footprint boundaries, road frontage, bridges and manual access.");


var blocking = new Town();
Check(!blocking.Place(Kind.Woodcutter, 6, 0), "Yard cannot cover bridge approach");
blocking.TakeControl(0);
blocking.MoveTo(6, 1);
blocking.Tick(.95f);
Check(!blocking.CanPlace(Kind.Woodcutter, 3, 1) && !blocking.CanPlace(Kind.Woodcutter, 4, 1), "Keep current and next step open");
Check(blocking.Place(Kind.Woodcutter, 5, 1), "Construction may invalidate a distant target");
blocking.Tick(4);
Check(!blocking.HasTarget && blocking.Workers[0].Cursor <= blocking.Workers[0].Path.Count, "Blocked path is safe to save");
blocking.ReleaseControl();
Until(blocking, () => blocking.Sites[1].Complete);

var decor = new Town();
Check(decor.Place(Kind.Farm, -7, -4) && decor.BuildRoad(4, 1, 5, 1), "Prepare decoration boundaries");
decor.Tick(1);
string beforeDecor = Save(decor);
foreach (var cell in new[] { (0,0), (-13,-6), (9,2), (16,0), (15,4), (-691,0) })
    Check(decor.DecorationIssue(cell.Item1, cell.Item2, PlotKind.Flowers) != null &&
          !decor.Decorate(cell.Item1, cell.Item2, PlotKind.Flowers), "Reject buildings, yards, roads, bridge, banks and off-map cells");
foreach (PlotKind invalid in new[] { PlotKind.Plant, PlotKind.Harvest, PlotKind.Walk, PlotKind.Clear, (PlotKind)99 })
    Check(!decor.Decorate(6, 6, invalid), "Only place decorations on empty land");
foreach (var group in new[] {
    new[] { PlotKind.Flowers, PlotKind.Fence, PlotKind.Stone },
    new[] { PlotKind.Scarecrow, PlotKind.Haystack, PlotKind.FlowerTub },
    new[] { PlotKind.Hedge, PlotKind.StoneWall, PlotKind.Lantern } })
{
    for (int i = 0; i < group.Length; i++)
    {
        Check(decor.DecorationIssue(6+i, 6, group[i]) == null && decor.Decorate(6+i, 6, group[i]), "Place " + group[i]);
        Check(!decor.Decorate(6+i, 6, PlotKind.Stone), "No overwrite");
    }
    Check(!decor.Place(Kind.Farm, 3, 3) && !decor.BuildRoad(3, 3, 6, 3), "Occupied ground stays protected");
    var restoredDecor = JsonSerializer.Deserialize<Town>(Save(decor), options);
    Check(Save(restoredDecor) == Save(decor), "Preserve decorations");
    for (int i = 0; i < group.Length; i++) Check(restoredDecor.Decorate(6+i, 6, PlotKind.Clear), "Remove decoration");
    Check(Save(restoredDecor) == beforeDecor, "Decorating never changes workers, clock, cargo or stock");
    decor = restoredDecor;
}
Check(decor.BuildRoad(3, 3, 6, 3), "Cleared ground is available");

var garden = new Town();
garden.TakeControl(0);
garden.Tend(6, 6, PlotKind.Stone);
Check(garden.Plots.Count == 0, "Personal stone placement still requires travel");
Until(garden, () => garden.Plots.Count == 1);
Check(garden.Plots[0].Kind == PlotKind.Stone, "Personal stone placed");
garden.Tend(7, 6, PlotKind.Plant);
Until(garden, () => garden.Plots.Count == 2);
garden.ReleaseControl();
foreach (int delay in new[] { 0, 31 })
{
    garden.Tick(delay);
    string original = Save(garden);
    foreach (PlotKind tool in Enum.GetValues<PlotKind>())
        Check(garden.DecorationIssue(7, 6, tool) != null && !garden.Decorate(7, 6, tool), "Protect crops from management");
    Check(Save(garden) == original, "No direct harvest or clearing of grain");
}
Console.WriteLine("Passed direct decoration, crop protection, personal stone placement and save replay.");

float FootGap(Worker a, Worker b)
{
    float dx = a.FootX - b.FootX, dz = a.FootZ - b.FootZ;
    return MathF.Sqrt(dx * dx + dz * dz);
}

{
    var t=new Town();
    var resident=t.Workers[0];
    var start=(resident.FootX,resident.FootZ);
    t.TakeControl(0);
    t.Tick(.5f);
    Check((resident.FootX,resident.FootZ)==start,"Taking control preserves the hall standing place");
    resident.X=2;
    resident.OffsetX=resident.OffsetZ=0;
    var bystander=t.Workers[1];
    bystander.X=4;
    bystander.OffsetX=bystander.OffsetZ=0;
    Check(t.BuildRoad(2,1,6,1),"Paved passing test");
    for(int tick=0;tick<36;tick++)
    {
        t.Tick(.05f,1,0);
        Check(bystander.FootX==4 && bystander.FootZ==1,"Passing resident cannot push a bystander");
        Check(FootGap(resident,bystander)>.48f,"Steer clear of stationary feet");
    }
    Check(Math.Abs(resident.X-6)<.001f,"Stick and routing share road pace");
}

var crowd = new Town();
for (int i = 0; i < crowd.Workers.Count; i++)
    for (int j = 0; j < i; j++)
        Check(FootGap(crowd.Workers[i], crowd.Workers[j]) > .6f, "Distinct places outside village hall");

// Marta approaches a worker returning a salvaged plank in the opposite direction.
foreach (bool roadBuilt in new[] { false, true })
{
    var passing = new Town();
    if (roadBuilt) Check(passing.BuildRoad(0, 1, 6, 1), "Passing lane");
    var a = passing.Workers[0];
    var b = passing.Workers[1];
    a.X = 2;
    b.X = 6;
    a.OffsetX = a.OffsetZ = b.OffsetX = b.OffsetZ = 0;
    b.Cargo = Good.Plank;
    b.Task = Work.Back;
    passing.SetStock(Good.Plank,passing.Available(Good.Plank)-1);
    passing.TakeControl(0);
    passing.MoveTo(6, 1);
    const int ticks = 9;
    Town resumed = null;
    for (int i = 0; i < 4 * ticks; i++)
    {
        passing.Tick(.05f);
        resumed?.Tick(.05f);
        Check(FootGap(a, b) > .48f, "No overlap while passing");
        Check(b.Cargo == Good.Plank && passing.Available(Good.Plank) == 4, "Custody during pass");
        if (i == 2 * ticks - 1)
        {
            Check(a.X == 4 && b.X == 4 && (a.FootZ-1)*(b.FootZ-1)<0, "Split across the path");
            resumed = JsonSerializer.Deserialize<Town>(Save(passing), options);
        }
    }
    Check(Save(resumed) == Save(passing), "Save during pass matches uninterrupted travel");
    Check(a.X == 6 && b.X == 2 && !passing.HasTarget, "No travel delay");
    passing.Tick(2*ticks*.05f);
    Check(passing.Available(Good.Plank)==5 && b.Cargo==Good.None, "Gate handoff on schedule");
}

var parallel = new Town();
parallel.Place(Kind.Woodcutter, -7, 0);
parallel.Place(Kind.Cottage, -11, 0);
parallel.Tick(.05f);
Check(parallel.FreeHammers==0 && parallel.Workers[0].HammerPickup==Worker.PickupDuration,"Loans at pickup");
parallel=JsonSerializer.Deserialize<Town>(Save(parallel),options);
parallel.Tick(Worker.PickupDuration*.05f);
Check(parallel.Workers[0].HammerPickup==0 && parallel.Workers[0].X==0 && parallel.Workers[1].X==0,
    "Finish pickup at camp before the usual 63 travel ticks");
for (int i = 0; i < 63; i++)
{
    parallel.Tick(.05f);
    if (i >= 18) Check(FootGap(parallel.Workers[0], parallel.Workers[1]) > .48f, "Separate co-travellers");
}
Check(parallel.Sites[1].Planks == 1, "Delivery on schedule in crowd");
Until(parallel, () => parallel.Available(Good.Plank) >= 3);
Console.WriteLine("Passed gate spacing, controlled passing, road timing and shared deliveries.");

foreach(bool paved in new[]{false,true})
{
    var outingTown=new Town();
    Check(outingTown.Place(Kind.Cottage,5,0),"Place a nearby cottage");
    if(paved) Check(outingTown.BuildRoad(0,1,5,1),"Pave the walk to the cottage");
    Until(outingTown,()=>outingTown.Workers.Any(w=>w.Task==Work.Visit && w.Steps>0));
    int guest=outingTown.Workers.FindIndex(w=>w.Task==Work.Visit);
    var walker=outingTown.Workers[guest];
    Check(walker.Steps>=10, "Social walks should start at a stroll even on roads");
    Until(outingTown,()=>walker.Timer>0);
    Check(walker.Timer>=120,"Linger at the door");
    Until(outingTown,()=>walker.Steps>0);
    Check(walker.Steps>=10,"Stroll home too");
    var returningGuest=JsonSerializer.Deserialize<Town>(Save(outingTown),options);
    outingTown.Tick(5);
    returningGuest.Tick(5);
    Check(walker.Task==Work.Idle && Save(returningGuest)==Save(outingTown),"Stroll home and resume automatic work");
}
// With the wider bridge margin this seed first has a full midday visit window on day six.
var stroll = EasyStart(10);
// Surplus production should leave spare hands for social visits.
stroll.Tick(5*Town.DaySeconds+50);
int visits=0, movingTicks=0;
Town replayWalk=null;
for(int tick=0; tick<90*20; tick++)
{
    stroll.Tick(.05f);
    replayWalk?.Tick(.05f);
    var visiting=stroll.Workers.Where(w=>w.Task==Work.Visit).ToArray();
    if(visiting.Length==0) continue;
    if(replayWalk==null) replayWalk=JsonSerializer.Deserialize<Town>(Save(stroll),options);
    Check(stroll.Workers.Count(w=>w.Task==Work.Visit || w.Task==Work.StrollHome)<=2 && visiting.All(w=>w.Cargo==Good.None && w!=stroll.Workers[stroll.Controlled]), "Only spare hands visit");
    if(visiting.Any(w=>w.Steps>0)) movingTicks++;
    if(visiting.Any(w=>w.Timer>0)) visits++;
}
Check(movingTicks>100 && visits>0 && Save(stroll)==Save(replayWalk), "Midday visits, pauses and deterministic replay");
Until(stroll, () => stroll.Workers.Any(w=>w.Task==Work.Visit && w.Steps>0));
int visitor=stroll.Workers.FindIndex(w=>w.Task==Work.Visit && w.Steps>0);
var demolition=JsonSerializer.Deserialize<Town>(Save(stroll), options);
var displaced=demolition.Workers[visitor];
Check(demolition.Demolish(displaced.SiteIndex) && displaced.Task==Work.Back && displaced.SiteIndex==-1,
    "A visitor leaves when the destination is removed");
Check(stroll.TakeControl(visitor) && stroll.MoveTo(0,1)=="", "Take over during a visit");
Until(stroll, () => stroll.AtHall);
// Spare hands can make their next visit on a different day as delivery times change.
Until(stroll,()=>stroll.DayTick==Town.SupperTick);
Check(stroll.Workers.All(w=>w.Task!=Work.Visit), "Back before night");

var steps = EasyStart();
float peakStep=0;
for(int tick=0; tick<7*20*Town.DaySeconds; tick++)
{
    var feet=steps.Workers.Select(w=>(w.FootX,w.FootZ,w.Task)).ToArray();
    steps.Tick(.05f);
    for(int i=0;i<feet.Length;i++)
    {
        var w=steps.Workers[i];
        if(w.Task==Work.Sleeping || feet[i].Task==Work.Sleeping) continue;
        float dx=w.FootX-feet[i].FootX,dz=w.FootZ-feet[i].FootZ;
        peakStep=Math.Max(peakStep,MathF.Sqrt(dx*dx+dz*dz));
        for(int j=0; j<i; j++)
            if(steps.Workers[j].Task!=Work.Sleeping)
                Check(FootGap(w,steps.Workers[j])>=.3f, "Keep space between walkers in the first week");
        Check(!steps.Sites.Any(s=>{
            var wall=Town.Body(s.X,s.Z,s.Facing,s.Kind);
            return Math.Abs(w.FootX-wall.CentreX)<wall.ClearX-.01f && Math.Abs(w.FootZ-wall.CentreZ)<wall.ClearZ-.01f;
        }), "Keep a boot width clear of walls");
    }
}
Check(peakStep<=.28f, "No gate jumps");
Console.WriteLine("Passed staggered visits, takeover, replay and foot placement.");

var walk = new Town();
walk.TakeControl(0);
walk.MoveTo(4, 1);
Until(walk, () => !walk.HasTarget);
Check(!walk.Road(4,1) && !walk.Occupied(Town.StepArea(4, 1)), "Walking must not clear scenery");
foreach (int dx in new[]{-1,1})
foreach (int dz in new[]{-1,1})
{
    var diagonalWalker=walk.Workers[0];
    walk.MoveTo(4+dx,1+dz);
    walk.Tick(.05f);
    Check(diagonalWalker.X!=4 && diagonalWalker.Z!=1 && diagonalWalker.Path.Count==1, "Straight screen movement");
    walk.Tick(.6f);
    Check(!walk.HasTarget && diagonalWalker.X==4+dx && diagonalWalker.Z==1+dz, "Diagonal travel duration");
    walk.MoveTo(4,1);
    Until(walk,()=>!walk.HasTarget);
}
Check(Array.TrueForAll(walk.Roads, bits=>bits==0),"Diagonal walks never draw roads");
walk.Bridges.Add(0);
Check(walk.TravelTime(7,1,8,0)>.65f && walk.TravelTime(2,1,3,0)>.65f,"No corner cuts at bridge or hall");
var hauling=new Town();
Check(hauling.Place(Kind.Woodcutter,4,4),"Order a diagonal delivery");
Until(hauling,()=>hauling.Workers.Any(w=>w.X%1!=0 && w.Z%1!=0));
Until(hauling,()=>hauling.Sites[1].Complete);
Console.WriteLine("Passed eight-way travel, clear ground, corner clearance and automatic diagonal deliveries.");
var crossing=new Town();
crossing.TakeControl(0);
crossing.MoveTo(3,4);
Until(crossing,()=>!crossing.HasTarget);
crossing.MoveTo(4,5);
crossing.Tick(.05f);
Check(!crossing.CanPlace(Kind.Farm,5,4),"Protect the inside corner of an in-progress diagonal");

// Both openings can turn an expedition into faster construction without granting supplies.
foreach(var mode in new[]{Difficulty.Easy,Difficulty.Normal,Difficulty.Hard})
foreach(var map in Enum.GetValues<Valley>())
{
    var freely=Town.NewValley(3,map,mode);
    Check(freely.Tutorial==Lesson.Off && freely.FishFromShore(),"Free fishing from arrival");
    freely.SetLesson(Lesson.Resident);
    freely.LessonPage=1;
    freely.Tick(1);
    freely.SetLesson(Lesson.Off);
    freely=JsonSerializer.Deserialize<Town>(Save(freely),options);
    Check(freely.LessonPage==0 && freely.Tutorial==Lesson.Off && freely.Workers[freely.Controlled].Task==Work.Fishing,"Dismiss without losing cast");
    Until(freely,()=>freely.Fish==1 && freely.Workers[freely.Controlled].Task==Work.Manual);
    Check(freely.MoveTo(-4,1)=="" && !freely.FoundSeeds && freely.Day==1,"Explore without a harvest");
}
Console.WriteLine("Passed optional lessons, immediate fishing and exploration across all valley and difficulty combinations.");

foreach(bool villageFirst in new[]{false,true})
foreach(bool tips in new[]{false,true})
{
    // Collect free logs between sawmill deliveries without taking a reserved log.
    var valley=EasyStart(5);
    valley.SetLesson(tips ? Lesson.Harvest : Lesson.Off);
    if(villageFirst)
    {
        valley.TakeCharge(true);
        Check(valley.Place(Kind.Woodcutter,-5,-5),"Manual first order");
        valley.Tick(1);
        Check(valley.TakeControl(valley.Player) && valley.SetPlanning(true),"Return to the founding villager and resume planning");
        Until(valley,()=>valley.AtHall);
    }
    Check(valley.Equip(Gear.Pickaxe),"Craft from real startup supplies");
    Until(valley,()=>valley.Entrance!=null && valley.Sites.Any(s=>s.Kind==Kind.Woodcutter && s.Complete));
    var shed=valley.Sites.First(s=>s.Kind==Kind.Woodcutter && s.Complete);
    Check(valley.MoveTo(shed.GateX,shed.GateZ)=="","Reach the rack");
    Until(valley,()=>valley.AtGate(shed));
    for(int i=0;i<3;i++) Until(valley,()=>valley.TakeLog(shed));
    Check(valley.HeadToMine(),"Two braces and fuel");
    Until(valley,()=>valley.Depth==1);
    Check(valley.Descend() && valley.Descend() && valley.MineOre(),"Reach deep ore");
    valley.Tick(3);
    valley.Surface();
    Check(valley.MoveTo(0,1)=="","Head home");
    Until(valley,()=>valley.AtHall && valley.SparePlanks>=1);
    Check(valley.Transfer(Good.Log,false),"Donate fuel");
    Check(valley.UnloadOre() && valley.Refine() && valley.Recycle() && valley.Equip(Gear.Hammer) &&
        valley.Upgrade() && valley.Ore==1 && valley.Iron==0,"Deep trip funds an iron hammer");
    // Anchor the handoff to the same working hours regardless of the HUD phase label.
    bool HandoffWindow() => valley.Hour>=9 && valley.Hour<15;
    bool FreeBuilder(Worker w) => w.Task==Work.Idle && !valley.IsHauler(w);
    Until(valley,()=>valley.Sites.Exists(s=>s.Kind==Kind.Forester && s.Complete && s.GroveSet));
    Until(valley,()=>valley.Beds==8);
    Until(valley,()=>HandoffWindow() && valley.Workers.Exists(FreeBuilder));
    int recipient=valley.Workers.FindIndex(FreeBuilder);
    Check(valley.ExchangeTool(recipient),"Pass hammer to a neighbour");
    valley=JsonSerializer.Deserialize<Town>(Save(valley),options);
    Check(valley.Controlled==valley.Player && valley.Tutorial==(tips ? Lesson.Harvest : Lesson.Off) && valley.MealsServed>=24 &&
        valley.Workers[recipient].IronTool,"A fed village keeps its resident, equipment and tip preference");
    Explore(valley,-15,16);
    // Exploration takes time. Let the hammer owner finish any job taken while we walked.
    Until(valley,()=>FreeBuilder(valley.Workers[recipient]) && HandoffWindow());
    Check(valley.Place(Kind.Cottage,-15,15),"Build after the expedition");
    valley.Prioritize(valley.Sites.Count-1);
    var equipped=valley.Workers[recipient];
    Until(valley,()=>equipped.Task==Work.Processing && equipped.SiteIndex==valley.Sites.Count-1);
    Check(equipped.IronTool && equipped.Timer<=240,"The neighbour uses the forged tool");
    Until(valley,()=>valley.Sites.Last().Complete);
}
Console.WriteLine("Passed personal and settlement openings through deep mining, gear sharing and construction, with tips on and off.");
PlannerTests.Run();
