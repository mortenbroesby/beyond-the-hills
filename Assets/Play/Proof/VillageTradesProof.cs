#if VALLEY_PROOF
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        void PressOrder(MapCommand command,string label=null)
        {
            RefreshScreen();
            for(int i=0;i<siteLayer.childCount;i++)
                if(siteLayer[i] is SiteAction key && key.Command==command && (label==null || key.text==label))
                {
                    if(!key.enabledSelf) throw new Exception("Inactive order "+command);
                    SubmitButton(key);
                    ConsumeMapCommand();
                    return;
                }
            throw new Exception("Missing order "+command);
        }

        ProofAction CheckVillageCopper(int step)
        {
            void CheckBearings()
            {
                for(int i=0;i<4;i++)
                {
                    world.Turn(1,true);
                    world.VerifyTrades();
                }
            }

            switch(step)
            {
                case 1:
                    chosenValley=Valley.Meadow;
                    difficulty=Difficulty.Easy;
                    BeginWorkshopProof();
                    if(!town.Place(Kind.Woodcutter,-7,4) || !town.Place(Kind.Sawmill,-7,-1) ||
                        !town.Place(Kind.Quarry,3,1)) throw new Exception("Copper workshop plots");
                    for(int i=0;i<2000 && !town.Sites[3].Complete;i++) Advance(.05f);
                    SelectSite(3,true);
                    PressOrder(MapCommand.QuarryMode);
                    Shot("CopperOrder");
                    break;
                case 2:
                    bool Cutting() => town.Workers.Exists(w=>w.Task==Work.Processing && w.Product==Good.Copper);
                    for(int i=0;i<2000 && !Cutting();i++) Advance(.05f);
                    if(!Cutting()) throw new Exception("No copper cut");
                    CheckBearings();
                    for(int i=0;i<2000 && town.Carried(Good.Copper)==0;i++) Advance(.05f);
                    if(town.Carried(Good.Copper)!=1 || town.Available(Good.Copper)!=0) throw new Exception("Copper in transit");
                    var porter=town.Workers.Find(w=>w.Cargo==Good.Copper);
                    var start=new Vector2(porter.FootX,porter.FootZ);
                    Deselect();
                    for(int i=0;i<100 && Vector2.Distance(start,new Vector2(porter.FootX,porter.FootZ))<1.4f;i++)
                        Advance(.05f);
                    if(porter.Cargo!=Good.Copper) throw new Exception("Lost copper on route");
                    world.Focus(porter.FootX,porter.FootZ);
                    zoom=world.Size=narrow ? 1.65f : 1.15f;
                    CheckBearings();
                    Shot("CopperCarry");
                    break;
                case 3:
                    SelectSite(3,true);
                    for(int i=0;i<2000 && town.Available(Good.Copper)<2;i++) Advance(.05f);
                    if(town.Available(Good.Copper)!=2 || town.Veins[0]!=4) throw new Exception("Copper delivery");
                    PressOrder(MapCommand.QuarryMode);
                    SelectSite(0,true);
                    zoom=world.Size=5;
                    Shot("Hall");
                    break;
                case 4:
                    PressOrder(MapCommand.Bench);
                    PressOrder(MapCommand.InspectPart,"Copper ore");
                    if(benchPart!=0 || town.Available(Good.Copper)!=2 || town.Bench!=HandBatch.None)
                        throw new Exception("Inspect quarry stock");
                    PressOrder(MapCommand.InspectPart,"Back to bench");
                    PressOrder(MapCommand.HandOrder,"Smelt 1 ingot");
                    for(int i=0;i<2000 && town.BenchTicks==0;i++) Advance(.05f);
                    if(town.BenchTicks==0 || !Save()) throw new Exception("Save smelting");
                    var foreign=ValleySave.Load();
                    foreign.Build="other";
                    if(ValleySave.Parse(JsonUtility.ToJson(foreign))!=null) throw new Exception("Foreign checkpoint");
                    Shot("Smelting");
                    break;
                case 5:
                    StartValley(saved);
                    Advance(12);
                    if(town.CopperIngots!=1 || town.Available(Good.Copper)!=0) throw new Exception($"Recover smelt {town.CopperIngots} ingots {town.Available(Good.Copper)} ore {town.BenchStatus}");
                    SelectSite(0,true);
                    PressOrder(MapCommand.Bench);
                    PressOrder(MapCommand.HandOrder,"Draw 4 wire");
                    for(int i=0;i<2000 && town.Wire<4;i++) Advance(.05f);
                    PressOrder(MapCommand.HandOrder,"Carve 1 gear");
                    // The founding grant funds construction. Wait for the first renewable plank.
                    for(int i=0;i<5000 && town.Gears==0;i++) Advance(.05f);
                    if(town.Wire!=4 || town.Gears!=1 || Personal)
                        throw new Exception($"Village parts {town.Wire} wire, {town.Gears} gears, {town.BenchStatus}, {town.Sites[2].Status}");
                    Shot("Parts");
                    break;
                case 6:
                case 7:
                case 8:
                case 9:
                    PressOrder(MapCommand.InspectPart,step==6 ? "Inspect parts" : "›");
                    bool dense=292*scale>512;
                    if(benchPart!=step-6 || world.BenchPicture(benchPart,dense).width!=(dense ? 1024 : 512))
                        throw new Exception("Inspect material");
                    Shot(benchPart switch { 0=>"Ore",1=>"Ingot",2=>"Wire",_=>"Gear" });
                    break;
                case 10:
                    PressOrder(MapCommand.InspectPart,"Back to bench");
                    if(benchPart!=-1 || town.Bench!=HandBatch.None || town.Wire!=4 || town.Gears!=1 ||
                        town.CopperIngots!=0 || town.Available(Good.Copper)!=0) throw new Exception("Inspection changed stock");
                    PressOrder(MapCommand.DoneOrders);
                    if(editingOrders) throw new Exception("Close bench");
                    if(!town.TakeControl(town.Adventurer)) throw new Exception("Runa");
                    OpenRoom(new RoomVisit(town.Sites[0]));
                    if(world.SampleVisible(0) || world.SampleVisible(1) ||
                        !world.SampleVisible(2) || !world.SampleVisible(3)) throw new Exception("Shelf contents");
                    town.CopperIngots=1;
                    town.SetStock(Good.Copper,1);
                    world.RoomFrame(visit,-1,false,0,true);
                    for(int i=0;i<4;i++)
                        if(!world.SampleVisible(i) || world.BenchPicture(i).width<512)
                            throw new Exception("Missing material "+i);
                    Shot("Shelf");
                    break;
                case 11:
                    town.SetStock(Good.Copper,0);
                    world.RoomFrame(visit,-1,false,0,true);
                    if(world.SampleVisible(0)) throw new Exception("Empty ore position");
                    return ProofAction.Finish;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckJoinery(int step)
        {
            void StartShop()
            {
                trial=Trial.Joinery;
                GuestAction("Try joinery");
                if(!temporary || saved==null || Personal || SelectedSite?.Kind!=Kind.Carpenter ||
                    town.SparePlanks!=1) throw new Exception("Carpenter start");
            }
            switch(step)
            {
                case 1:
                    BeginVillageProof();
                    ReturnToTitle();
                    regularCheckpoint=JsonUtility.ToJson(saved);
                    StartShop();
                    Shot("Choose");
                    break;
                case 2:
                    PressOrder(MapCommand.NextFurniture);
                    Shot("Review");
                    break;
                case 3:
                    PressOrder(MapCommand.Furnish,"Table · 1 plank");
                    if(town.SparePlanks!=0 || !Save()) throw new Exception("One table order");
                    StartValley(saved);
                    Advance(60);
                    if(town.Beds!=8 || town.FurnishedHomes!=1 || !town.Sites[2].Furnished)
                        throw new Exception("Furniture must preserve capacity");
                    SelectSite(2,true);
                    Shot("Beds");
                    break;
                case 4:
                    ReturnToTitle();
                    StartShop();
                    PressOrder(MapCommand.Furnish,"Table · 1 plank");
                    if(town.SparePlanks!=0 || !Save()) throw new Exception("One table");
                    StartValley(saved);
                    Advance(60);
                    if(!town.Sites[1].Furnished || town.Beds!=8 || town.FurnishedHomes!=1)
                        throw new Exception("Table after restore");
                    var w=town.Workers.Find(person=>town.HomeOf(person)==town.Sites[1]);
                    Open(Panel.Daily);
                    GuestAction("Suppers");
                    if(town.Workers.IndexOf(w)>=4) GuestAction("Next");
                    GuestAction("Work · "+w.Name);
                    Shot("Table");
                    break;
                case 5:
                    ReturnToTitle();
                    StartShop();
                    town.SpareFurniture=1;
                    PressOrder(MapCommand.ReuseSet);
                    if(town.SpareFurniture!=0 || town.SparePlanks!=1) throw new Exception("Reuse set");
                    break;
                case 6:
                    ReturnToTitle();
                    StartShop();
                    town.RegisterSite(new Site {Kind=Kind.Tavern,Complete=true,X=2,Z=5});
                    PressOrder(MapCommand.PrevFurniture);
                    Shot("Tavern");
                    break;
                case 7:
                    PressOrder(MapCommand.NextFurniture);
                    foreach(var person in town.Workers)
                        if(town.HomeOf(person)==town.Sites[1]) person.MissedMeals=1;
                    Shot("Paused");
                    break;
                case 8:
                    ReturnToTitle();
                    StartShop();
                    int carpenter=site;
                    ExecuteMap(MapCommand.Role,0);
                    SelectSite(carpenter,true);
                    PressOrder(MapCommand.Workplace);
                    RefreshScreen();
                    if(!Personal || siteLayer.Q<SiteAction>("Furnish")==null) throw new Exception("Runa workplace");
                    ReturnToTitle();
                    if(temporary || JsonUtility.ToJson(saved)!=regularCheckpoint) throw new Exception("Regular progress");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckOrders(int step)
        {
            switch(step)
            {
                case 1:
                    chosenValley=Valley.Meadow;
                    difficulty=Difficulty.Easy;
                    BeginVillageProof();
                    town.Trees.Clear();
                    if(!town.Place(Kind.Windmill,5,-4) || !town.Place(Kind.Bakery,-4,-1))
                        throw new Exception("Orders placement");
                    town.Sites[1].Complete=town.Sites[2].Complete=true;
                    town.SetStock(Good.Bread,0);
                    town.SetStock(Good.Grain,0);
                    Advance(.25f);
                    SelectSite(1,true);
                    FrameWorkshop(5,-4,3);
                    PressOrder(MapCommand.Orders);
                    Shot("OrdersIdle");
                    break;
                case 2:
                    paused=true;
                    int tick=town.DayTick;
                    PressOrder(MapCommand.StockTarget,"+");
                    if(town.Sites[1].StockTarget!=64) throw new Exception("Raise automatic flour target");
                    PressOrder(MapCommand.StockTarget,"Auto target");
                    PressOrder(MapCommand.StockTarget,"−");
                    if(town.Sites[1].StockTarget!=32) throw new Exception("Lower automatic flour target");
                    PressOrder(MapCommand.Priority);
                    PressOrder(MapCommand.DoneOrders);
                    SelectSite(2,true);
                    FrameWorkshop(-4,-1,3);
                    PressOrder(MapCommand.Orders);
                    PressOrder(MapCommand.HaulFirst);
                    for(int i=0;i<4;i++) PressOrder(MapCommand.StockTarget,"−");
                    Advance(1);
                    if(town.DayTick!=tick || town.Priority!=1 || town.HaulPriority!=2 ||
                        town.Sites[1].StockTarget!=32 || town.Sites[2].StockTarget!=2 || !Save())
                        throw new Exception("Paused orders");
                    Shot("HaulFirst");
                    break;
                case 3:
                    StartValley(saved);
                    if(town.HaulPriority!=2 || town.Priority!=1 || town.Sites[2].StockTarget!=2)
                        throw new Exception("Restore orders");
                    town.SetStock(Good.Grain,1);
                    for(int i=0;i<1200 && !town.Baking(town.Sites[2]);i++) town.Tick(.05f);
                    if(!town.Baking(town.Sites[2])) throw new Exception("No batch");
                    Advance(.1f);
                    SelectSite(2,true);
                    FrameWorkshop(-4,-1,3);
                    PressOrder(MapCommand.Orders);
                    toast="";
                    Shot("OrdersBaking");
                    break;
                case 4:
                    for(int i=0;i<1200 && town.Available(Good.Bread)<2;i++) town.Tick(.05f);
                    Advance(.2f);
                    if(town.Sites[2].MadeToday!=2 || !town.TargetMet(town.Sites[2]) || !Save() ||
                        saved.Town.Sites[2].MadeToday!=2) throw new Exception("Orders output");
                    Shot("OrdersMet");
                    break;
                case 5:
                    PressOrder(MapCommand.HaulFirst);
                    PressOrder(MapCommand.StockTarget,"Auto target");
                    if(town.HaulPriority!=0 || town.Priority!=1 || town.Sites[2].StockTarget!=0)
                        throw new Exception("Reset shipment");
                    SelectSite(1,true);
                    PressOrder(MapCommand.Orders);
                    PressOrder(MapCommand.Priority);
                    if(town.Priority!=0) throw new Exception("Reset labour");
                    break;
                case 6: return ProofAction.Finish;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckWorkshopStops(int step)
        {
            if(step<=3) return CheckVillageStart(step,true);
            void View(WorkshopStop expected,string name)
            {
                FrameWorkshop(-7,-1,2.4f);
                world.Refresh(0,reduced);
                world.CheckStand(1,expected);
                toast="";
                Shot(name);
            }
            void Toggle(string label)
            {
                SelectSite(1,true);
                PressOrder(MapCommand.Suspend,label);
                Deselect();
                Map();
            }
            switch(step)
            {
                case 4:
                    chosenValley=Valley.Meadow;
                    difficulty=Difficulty.Easy;
                    BeginWorkshopProof();
                    town.Trees.Clear();
                    town.SetStock(Good.Stone,0);
                    town.SetStock(Good.Plank,0);
                    town.SetStock(Good.Log,0);
                    if(!town.Place(Kind.Sawmill,-7,-1)) throw new Exception("No room for sawmill");
                    town.Sites[1].Complete=true;
                    nature=true;
                    reduced=false;
                    View(WorkshopStop.None,"Waiting");
                    break;
                case 5:
                    Advance(1);
                    View(WorkshopStop.Blocked,"Blocked");
                    break;
                case 6:
                    paused=true;
                    town.Sites[1].Stores[(int)Good.Log]=1;
                    Toggle("Suspend");
                    if(!Save()) throw new Exception("Stopped saw checkpoint");
                    View(WorkshopStop.Suspended,"Stopped");
                    break;
                case 7:
                    StartValley(saved);
                    if(town.Sites[1].Logs!=1) throw new Exception("Lost log");
                    View(WorkshopStop.Suspended,"Restored");
                    break;
                case >=8 and <=15:
                    world.RotateMap(45);
                    View(WorkshopStop.Suspended,"Turn"+step);
                    break;
                case 16:
                    world.Focus(-4,-1);
                    world.Size=zoom=6;
                    world.Refresh(0,true);
                    world.CheckStand(1,WorkshopStop.Suspended);
                    Shot("VillageStop");
                    break;
                case 17:
                    Toggle("Resume");
                    paused=false;
                    for(int i=0;i<1500 && world.TradeContacts.saw==0;i++) Advance(.05f);
                    if(world.TradeContacts.saw!=1) throw new Exception("Saw did not restart");
                    View(WorkshopStop.None,"Active");
                    break;
                case 18:
                    for(int i=0;i<500 && town.Sites[1].MadeToday==0;i++) Advance(.05f);
                    if(town.Sites[1].MadeToday==0) throw new Exception("Missing boards");
                    world.VerifyTrades();
                    View(WorkshopStop.None,"Finished");
                    break;
                case 19:
                    town.Suspend(1);
                    world.Refresh(0);
                    world.CheckStand(1,WorkshopStop.Suspended);
                    if(!town.Demolish(1)) throw new Exception("Cannot remove saw");
                    world.Refresh(0);
                    town.RegisterSite(new Site {Kind=Kind.Quarry,Complete=true,X=-7,Z=-1});
                    View(WorkshopStop.None,"Replaced");
                    break;
                case 28: return ProofAction.Finish;
                default:
                    var kind=new[]{Kind.Woodcutter,Kind.Sawmill,Kind.Quarry,Kind.Farm,
                        Kind.Windmill,Kind.Bakery,Kind.Kiln,Kind.Blacksmith}[step-20];
                    BeginWorkshopProof();
                    town.Trees.Clear();
                    town.RegisterSite(new Site {Kind=kind,Complete=true,X=-7,Z=-1});
                    town.Suspend(1);
                    View(WorkshopStop.Suspended,kind+"Closed");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckBusyShift(int step)
        {
            if(step==1)
            {
                temporary=true;
                saved=null;
                StartValley(null,Town.BuildingRush());
                town.AcknowledgeMail();
                nature=true;
                paused=reduced=false;
                world.Focus(-4,-5);
                world.Size=zoom=narrow ? 18 : 12;
                world.SetWorkSounds(true);
                world.CheckCrowdedTools();
                paused=true;
                Advance(.05f);
                world.CheckQuietTools(4);
                paused=false;
                nature=false;
                Advance(.05f);
                world.CheckQuietTools(4);
                nature=true;
                Advance(.05f);
                world.CheckQuietTools(4);
            }
            else if(step==10)
            {
                Debug.Log($"Busy shift live hits={world.ToolHits-4}");
                if(world.ToolHits<=4) throw new Exception("No live tools in Building rush");
                return ProofAction.Finish;
            }
            else
            {
                for(int i=0;i<50;i++) Advance(.06f);
                world.RotateMap((step-2)*45-world.Yaw);
                world.Refresh(0,reduced);
                Shot("Shift"+(step-2)*45);
            }
            return ProofAction.Hold;
        }

        ProofAction CheckTradeContacts(int step)
        {
            void Wait(Func<bool> done)
            {
                for(int n=0;n<1500 && !done();n++) Advance(.05f);
                if(!done()) throw new Exception($"Missing contact {step} {world.TradeContacts}");
            }
            void Hold()
            {
                var before=world.TradeContacts;
                int tick=town.DayTick;
                paused=true;
                Advance(.5f);
                world.Refresh(0,true);
                world.Refresh(0,reduced);
                if(before!=world.TradeContacts || town.DayTick!=tick) throw new Exception("Repeated work on pause");
                paused=false;
            }
            void View(string name)
            {
                toast="";
                Shot(name);
            }
            void Start(Kind kind)
            {
                chosenValley=Valley.Meadow;
                difficulty=Difficulty.Easy;
                BeginWorkshopProof();
                town.Trees.Clear();
                town.SetStock(Good.Stone,0);
                town.SetStock(Good.Plank,0);
                if(!town.Place(kind,-7,-1)) throw new Exception("No room for "+kind);
                town.Sites[1].Complete=true;
                FrameWorkshop(-7,-1,2.1f);
                nature=true;
                reduced=false;
            }
            switch(step)
            {
                case 1:
                    chosenValley=Valley.Meadow;
                    difficulty=Difficulty.Easy;
                    nature=true;
                    reduced=false;
                    CheckTradeShift(4);
                    break;
                case 2:
                    var logger=town.Workers.Find(w=>w.Task==Work.Chop);
                    Wait(()=>logger.Timer==2);
                    int blows=world.TradeContacts.axe;
                    Advance(.05f);
                    world.CheckAxeBite(logger);
                    if(world.TradeContacts.axe!=blows+1) throw new Exception("Missing axe contact");
                    Hold();
                    View("Bite");
                    break;
                case 3:
                    Start(Kind.Sawmill);
                    Advance(1);
                    if(world.TradeContacts.saw!=0) throw new Exception("Empty saw");
                    town.Sites[1].Stores[(int)Good.Log]=1;
                    Wait(()=>world.TradeContacts.saw>0);
                    Hold();
                    if(town.Sites[1].ReadyCount!=0 || !Save()) throw new Exception("Mid-cut checkpoint");
                    View("FirstCut");
                    break;
                case 4:
                    StartValley(saved);
                    if(world.TradeContacts.saw!=0) throw new Exception("Restore repeated first cut");
                    Wait(()=>town.Sites[1].MadeToday>0);
                    if(world.TradeContacts.saw!=2) throw new Exception("Remaining passes "+world.TradeContacts);
                    world.VerifyTrades();
                    View("Boards");
                    break;
                case 5:
                    Start(Kind.Sawmill);
                    town.Sites[1].Stores[(int)Good.Log]=1;
                    Wait(()=>world.TradeContacts.saw==1);
                    town.Suspend(1);
                    for(int n=0;n<100;n++) Advance(.05f);
                    if(world.TradeContacts.saw!=1 || town.Sites[1].MadeToday>0)
                        throw new Exception("Suspended saw kept cutting");
                    View("Stopped");
                    break;
                case 7:
                    Wait(()=>town.Workers.Exists(w=>w.Cargo==Good.Stone));
                    if(world.TradeContacts.skip!=1) throw new Exception("Repeated stone pickup");
                    View("Handoff");
                    break;
                case 6:
                case 8:
                case 9:
                case 10:
                    Start(Kind.Quarry);
                    if(step==8) town.SetCopper(town.Sites[1],true);
                    if(step==9) nature=false;
                    if(step==10) world.Focus(18,18);
                    reduced=step==8;
                    Wait(()=>town.Workers.Exists(w=>w.Task==Work.Processing && w.SiteIndex==1));
                    var crew=town.Workers.Find(w=>w.Task==Work.Processing && w.SiteIndex==1);
                    var material=step==8 ? Good.Copper : Good.Stone;
                    if(crew.Product!=material) throw new Exception("Unexpected quarry product");
                    int duration=crew.Timer;
                    Wait(()=>crew.Timer<=duration*.6f);
                    if(world.TradeContacts.skip!=0) throw new Exception("Early skip");
                    Wait(()=>crew.Timer<=duration*.55f);
                    int expected=step<=8 ? 1 : 0;
                    if(world.TradeContacts.skip!=expected) throw new Exception("Skip pickup "+step+" "+world.TradeContacts);
                    if(step==6) world.CheckSkip(1,true,1,0);
                    Hold();
                    if(step==6)
                    {
                        world.RotateMap(90);
                        world.Focus(-7,-1);
                        world.Refresh(0);
                        world.CheckSkip(1,true,1,0);
                        View("LoadedSkip");
                        break;
                    }
                    nature=true;
                    FrameWorkshop(-7,-1,2.1f);
                    Wait(()=>crew.Cargo==material);
                    if(world.TradeContacts.skip!=expected) throw new Exception("Late or repeated skip");
                    break;
            }
            return ProofAction.Hold;
        }

        int shiftShots;
        ProofAction CheckTradeShift(int step)
        {
            void Wait(Func<bool> ready)
            {
                for(int n=0;n<2000 && !ready();n++) town.Tick(.05f);
                if(!ready()) throw new Exception("Trade event "+step+" "+town.Sites[1].Status);
                world.Refresh(.4f);
            }
            void ViewTrade(string name,Worker worker=null)
            {
                world.Refresh(.4f);
                world.VerifyTrades();
                world.Refresh(0,true);
                world.VerifyTrades();
                world.Refresh(0);
                if(worker!=null) FrameWorkshop(worker.X,worker.Z,1.62f);
                toast="";
                Shot(name);
            }
            Worker Job(Work task) => town.Workers.Find(w=>w.Task==task);
            switch(step)
            {
                case 1:
                    chosenValley=Valley.Meadow;
                    difficulty=Difficulty.Easy;
                    BeginVillageProof();
                    SeedStudy(Study.Practice);
                    if(!town.Place(Kind.Fishery,5,4)) throw new Exception("Fishing yard");
                    Wait(()=>Job(Work.Fishing) is Worker f && f.X==f.PickupX && f.Z==f.PickupZ);
                    ViewTrade("CastAtBank",Job(Work.Fishing));
                    break;
                case 2:
                    Wait(()=>town.Workers.Exists(w=>w.Catch && w.Steps>0));
                    if(town.Fish!=0) throw new Exception("Early catch");
                    ViewTrade("CarryTrout",town.Workers.Find(w=>w.Catch));
                    break;
                case 3:
                    Wait(()=>town.Fish==1);
                    FrameWorkshop(-.78f,0,2.4f);
                    ViewTrade("HallCatch");
                    break;
                case 4:
                    BeginVillageProof();
                    SeedStudy(Study.Handcarts);
                    if(!town.Place(Kind.Woodcutter,-7,4) || !town.Place(Kind.Sawmill,-7,-1))
                        throw new Exception("Timber yards");
                    town.Sites[1].Complete=town.Sites[2].Complete=true;
                    Wait(()=>Job(Work.Chop) is Worker c && c.X==c.PickupX && c.Z==c.PickupZ);
                    Wait(()=>Job(Work.Chop) is Worker cutter && cutter.Timer%cutter.WorkTicks(Gear.Axe,Town.StrikeTicks)==0);
                    world.Turn(2,true);
                    ViewTrade("FellingAxe",Job(Work.Chop));
                    break;
                case 5:
                    world.Turn(-2,true);
                    FrameWorkshop(-7,4,2.25f);
                    if(town.Sites[1].Logs!=0) throw new Exception("Expected empty lodge before felling");
                    ViewTrade("EmptyLodge");
                    break;
                case 6:
                    var logger=Job(Work.Chop);
                    if(logger==null) throw new Exception("Missing cutter");
                    for(int i=0;i<2000 && logger.Timer>1;i++) Advance(.025f);
                    world.CheckAxeBite(logger);
                    for(int i=0;i<3 && logger.Task==Work.Chop;i++) Advance(.025f);
                    world.CheckCutLength(logger);
                    for(int i=0;i<80 && !world.HasGroundGrip(logger);i++) Advance(.0125f);
                    if(!world.HasGroundGrip(logger)) throw new Exception("Missing two-hand grip before lift");
                    for(int i=0;i<2000 && town.Sites[1].Logs==0;i++) Advance(.025f);
                    if(town.Sites[1].Logs!=1) throw new Exception("Missing rack deposit");
                    world.CheckRelease(1);
                    ViewTrade("StockedLodge");
                    break;
                case 7:
                    for(int i=0;i<2000 && Job(Work.HaulLog)==null;i++) Advance(.025f);
                    var porter=Job(Work.HaulLog);
                    if(porter==null || town.Sites[1].Logs!=0) throw new Exception("Missing log pickup");
                    world.CheckLift(porter);
                    world.VerifyTrades();
                    Shot("CollectedLodge");
                    break;
                case 8:
                    FrameWorkshop(-7,-1,2.2f);
                    for(int i=0;i<2000 && town.Sites[2].Logs==0;i++) Advance(.025f);
                    if(town.Sites[2].Logs==0) throw new Exception("Missing mill delivery");
                    world.VerifyTrades();
                    world.CheckRelease(2);
                    Shot("SawLog");
                    break;
                case 9:
                    Wait(()=>town.Sites[2].ReadyCount>0);
                    ViewTrade("CutBoards");
                    break;
                case 10:
                    BeginWorkshopProof();
                    town.Trees.Clear();
                    town.SetStock(Good.Stone,0);
                    if(!town.Place(Kind.Quarry,-5,0)) throw new Exception("Quarry yard");
                    town.Sites[1].Complete=true;
                    Wait(()=>Job(Work.Processing)!=null);
                    var operatorAtDrum=Job(Work.Processing);
                    int duration=operatorAtDrum.Timer;
                    float parked=world.CheckSkip(1,false,0,0);
                    Wait(()=>operatorAtDrum.Timer<=duration*3/4);
                    float descending=world.CheckSkip(1,false,0,0);
                    Wait(()=>operatorAtDrum.Timer<=duration*11/20);
                    float bottom=world.CheckSkip(1,true,1,0);
                    Wait(()=>operatorAtDrum.Timer<=duration/2);
                    if(!Mathf.Approximately(world.CheckSkip(1,true,1,0),bottom))
                        throw new Exception("Load only while stopped at the bottom");
                    Wait(()=>operatorAtDrum.Timer<=duration*7/20);
                    float rising=world.CheckSkip(1,true,1,0);
                    if(!(parked>descending && descending>bottom && rising>bottom && rising<parked))
                        throw new Exception("Quarry descent and return");
                    world.Refresh(0,true);
                    if(!Mathf.Approximately(world.CheckSkip(1,false,0,0),parked))
                        throw new Exception("Park the empty skip with reduced motion");
                    FrameWorkshop(-5,0,2.1f);
                    ViewTrade("QuarryWinch");
                    Wait(()=>operatorAtDrum.Timer==1);
                    world.CheckQuarryPickup(1);
                    break;
                case 11:
                    Wait(()=>town.Workers.Exists(w=>w.Cargo==Good.Stone && w.Steps>0));
                    world.CheckSkip(1,false,1,1);
                    world.Refresh(.5f);
                    world.CheckQuarryReturn(1);
                    ViewTrade("CarryStone",town.Workers.Find(w=>w.Cargo==Good.Stone));
                    break;
                case 12:
                    SeedStudy(Study.Milling);
                    town.SetStock(Good.Plank,6);
                    if(!town.Place(Kind.Windmill,3,0)) throw new Exception("Stone yard");
                    Wait(()=>town.Sites[2].Stones==1);
                    FrameWorkshop(3,0,2.2f);
                    ViewTrade("FirstStone");
                    break;
                case 13:
                    Wait(()=>town.Sites[2].Stones==2);
                    ViewTrade("SecondStone");
                    break;
                case 14:
                    BeginWorkshopProof();
                    town.Trees.Clear();
                    SeedStudy(Study.Metalworking);
                    town.SetStock(Good.Plank,6);
                    if(!town.Place(Kind.Kiln,-5,0) || !town.Place(Kind.Blacksmith,3,0))
                        throw new Exception("Metal yards");
                    town.Sites[1].Complete=town.Sites[2].Complete=true;
                    town.SetStock(Good.Log,1);
                    town.Ore=2;
                    if(!town.OrderBatch(1)) throw new Exception("No burn");
                    FrameFiring(1);
                    ViewTrade("KilnLog");
                    break;
                case 15:
                    Wait(()=>town.Charcoal==2);
                    if(!town.OrderBatch(2)) throw new Exception("No smelt");
                    FrameFiring(2);
                    world.Turn(-1,true);
                    FrameWorkshop(3,0,2.1f);
                    ViewTrade("SmithStrike");
                    break;
                case 16:
                    world.Turn(1,true);
                    Wait(()=>town.Workers.Exists(w=>w.Metal==MetalLoad.Iron && w.Steps>0));
                    ViewTrade("CarryIron",town.Workers.Find(w=>w.Metal==MetalLoad.Iron));
                    break;
                case 17:
                    Wait(()=>town.Iron==1);
                    world.VerifyTrades();
                    return ProofAction.Finish;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckSupperPlates(int step)
        {
            void Prepare(bool shortage)
            {
                CheckHouseholdDay(1);
                Advance(36);
                Map();
                Deselect();
                Village();
                nature=!shortage;
                reduced=false;
                while(town.DayTick<Town.SupperTick-1) town.Tick(.05f);
                town.PackedSupper=false;
                town.Fish=1;
                town.Berries=town.Roots=town.SmokedFish=shortage ? 0 : 1;
                town.SetStock(Good.Bread,shortage ? 0 : 2);
                var home=town.ChildHome(town.Children[0]);
                FrameWorkshop(home.GateX,home.GateZ,1.8f);
                world.Refresh(0);
                world.CheckDiners(false);
                var body=world.ChildFigure(town.Children[0].Face);
                world.RotateMap(body.eulerAngles.y-45-world.Yaw);
                var axis=world.View.transform.forward;
                world.Focus(body.position.x+axis.x*.48f,-body.position.z-axis.z*.48f);
                world.Size=zoom=narrow ? 1.55f : 1.02f;
            }
            void View(string name)
            {
                world.Refresh(0,reduced);
                toast="";
                Shot(name);
            }
            void Serve()
            {
                for(int i=0;i<49;i++) Advance(.05f);
                world.CheckDiners(true);
            }
            if(step==0) return ProofAction.Hold;
            if(step==1) { Prepare(false); View("Before"); }
            if(step==2)
            {
                Serve();
                if(town.LastSupper!=town.Villagers || town.Available(Good.Bread)!=0 || town.Today.Supper!=2 ||
                    town.Today.Fresh.Used!=4 || world.servingSounds==0 || !Save())
                    throw new Exception($"Meal {town.LastSupper}/{town.Villagers}, bread {town.Today.Supper}, fresh {town.Today.Fresh.Used}, sounds {world.servingSounds}");
                View("Child");
            }
            if(step==3)
            {
                int taps=world.servingSounds;
                paused=true;
                Advance(2);
                if(world.servingSounds!=taps || town.DayTick!=Town.SupperTick+48) throw new Exception("Repeated supper");
                paused=false;
                StartValley(saved);
                world.Refresh(0);
                world.CheckDiners(true);
                if(world.servingSounds!=0 || town.Today.Supper!=2) throw new Exception("Repeated after recovery");
                FrameWorkshop(town.HomeX,town.HomeZ,1.8f);
                View("Restored");
            }
            if(step==4)
            {
                Advance(4);
                world.CheckDiners(false);
                if(world.ChildFigure(town.Children[0].Face)) throw new Exception("Child out after supper");
                Prepare(true);
                Serve();
                if(town.LastSupper!=1 || !town.Children[0].Fed || world.servingSounds!=0 ||
                    town.Workers.Exists(w=>!w.Adventurer && w.Meals.Latest!=Plate.Missed))
                    throw new Exception("One child first and no adult portions");
                View("LastFish");
            }
            if(step==5)
            {
                world.RotateMap(-world.Yaw);
                var person=town.Workers.Find(w=>!w.Adventurer && w.Task is Work.Idle or Work.Standby or Work.Rest);
                if(person==null) throw new Exception("No empty hands");
                var feet=world.Feet(person);
                world.Focus(feet.x,feet.y);
                world.Size=zoom=narrow ? 2 : 1.35f;
                View("Empty");
            }
            if(step==6)
            {
                FourCottages();
                Map();
                Deselect();
                town.PackedSupper=false;
                town.DayTick=Town.SupperTick-1;
                town.Berries=town.Roots=town.Fish=town.SmokedFish=0;
                town.SetStock(Good.Bread,4);
                FrameWorkshop(town.HomeX,town.HomeZ,1.8f);
                nature=true;
                world.Refresh(0);
                var w=town.Workers.Find(person=>person.Task==Work.Idle && !person.Adventurer);
                if(w==null) throw new Exception("No free hands");
                int first=w.Face%6*5;
                for(int i=0;i<=first;i++) Advance(.05f);
                var feet=world.Feet(w);
                world.Focus(feet.x,feet.y);
                world.Refresh(0);
                float low=world.CheckSupperGrip(w);
                for(int i=0;i<20;i++) Advance(.05f);
                if(world.CheckSupperGrip(w)<low+.15f) throw new Exception("Missing lift");
                View("Lift");
            }
            if(step>=7 && step<=14)
            {
                if(step==7) Advance(1.25f);
                else world.RotateMap(45);
                world.CheckDiners(true);
                View("Table"+(step-6));
            }
            if(step==15)
            {
                reduced=true;
                View("Reduced");
                world.CheckDiners(true);
            }
            if(step==16)
            {
                CheckFoodCart(1);
                var porter=town.Workers[6];
                for(int n=0;n<900 && porter.Cargo!=Good.Flour;n++) Advance(.05f);
                if(porter.Cargo!=Good.Flour) throw new Exception("Missing porter");
                // Reach the open lane at pickup, regardless of the stagger.
                for(int n=0;n<28-porter.Face%6*5;n++) Advance(.05f);
                town.SetStock(Good.Bread,5);
                town.DayTick=Town.SupperTick-1;
                var point=world.Feet(porter);
                world.Focus(point.x,point.y);
                world.Size=zoom=narrow ? 3 : 2;
                for(int n=0;n<=porter.Face%6*5;n++) Advance(.05f);
                if(porter.Cargo!=Good.Flour || !town.UsesFoodCart(porter)) throw new Exception("Supper displaced cargo");
                world.InspectCart(porter,true);
                world.CheckCartGrip(porter);
                world.CheckPorterServing(porter);
                world.RotateMap(-90-world.Yaw);
                point=world.Feet(porter);
                world.Focus(point.x,point.y);
                world.Size=zoom=narrow ? 2 : 1.24f;
                View("Porter");
            }
            if(step>=17 && step<=23)
            {
                world.RotateMap(45);
                world.CheckCartGrip(town.Workers[6]);
                world.CheckPorterServing(town.Workers[6]);
                View("Porter"+(step-16));
            }
            if(step==24)
            {
                FourCottages();
                Map();
                Deselect();
                town.PackedSupper=true;
                town.DayTick=Town.SupperTick-1;
                town.SetStock(Good.Bread,4);
                FrameWorkshop(town.HomeX,town.HomeZ,1.8f);
                Serve();
                var feet=world.Feet(town.Workers.Find(w=>!w.Adventurer));
                world.Focus(feet.x,feet.y);
                if(town.PackedSupper || town.Available(Good.Bread)!=4 ||
                    town.Workers.Exists(w=>!w.Adventurer && w.Meals.Latest!=Plate.Packed))
                    throw new Exception("Expected packed suppers with all loaves left");
                View("Packed");
            }
            return ProofAction.Hold;
        }

        ProofAction CheckBreadWork(int step)
        {
            if(step==0) return ProofAction.Hold;
            if(step==1)
            {
                CheckBreadShift(1);
                SeedStudy(Study.Milling);
                SeedStudy(Study.BatchBaking);
                town.DayTick=1700;
                town.Sites[1].Suspended=true;
                town.Sites[2].Stores[(int)Good.Grain]=1;
                town.Sites[3].NextBreadBonus=true;
                nature=true;
                reduced=false;
                world.Refresh(0);
                return ProofAction.Hold;
            }
            var mill=town.Sites[2];
            var bakery=town.Sites[3];
            void Until(Func<bool> ready)
            {
                for(int n=0;n<800 && !ready();n++) Advance(.05f);
                if(!ready()) throw new Exception($"Missing bread stage {step} {mill.Status} / {bakery.Status}");
            }
            void Frame(Site s,string title)
            {
                if(visit==null)
                {
                    FrameWorkshop(s.X,s.Z,narrow ? 3.2f : 2.3f);
                    world.Refresh(0,reduced);
                }
                world.VerifyBreadShift(reduced);
                toast="";
                Shot(title);
            }
            switch(step)
            {
                case 2:
                    world.RotateMap(-45);
                    Frame(mill,"Waiting");
                    break;
                case 3:
                    Until(()=>town.InsideAtWork(mill)?.Timer<=55);
                    Frame(mill,"Grinding");
                    world.CheckBatch(mill,"Grinding");
                    if(world.BatchContacts<1 || !Save()) throw new Exception("Mill contact or save");
                    break;
                case >=4 and <=11:
                    world.RotateMap(45);
                    Frame(mill,"Mill"+(step-3));
                    world.CheckBatch(mill,"Grinding");
                    break;
                case 12:
                    var running=world.CheckBatch(mill,"Grinding");
                    int heard=world.BatchContacts;
                    paused=true;
                    Advance(.25f);
                    if(running!=world.CheckBatch(mill,"Grinding") || heard!=world.BatchContacts)
                        throw new Exception("Mill on pause");
                    town.Suspend(2);
                    world.Refresh(0);
                    world.CheckBatch(mill,"Waiting");
                    if(mill.Stores[(int)Good.Grain]!=1 || mill.ReadyCount!=0) throw new Exception("Lost mill input");
                    Frame(mill,"Stopped");
                    paused=false;
                    break;
                case 13:
                    StartValley(saved);
                    break;
                case 14:
                    world.RotateMap(-45);
                    Frame(mill,"Restored");
                    world.CheckBatch(mill,"Grinding");
                    if(world.BatchContacts!=0) throw new Exception("Replayed grind");
                    break;
                case 15:
                    SelectSite(2,true);
                    PressOrder(MapCommand.Inside);
                    Advance(.1f);
                    world.CheckBatch(mill,"Grinding");
                    world.RotateRoom(-32);
                    AdvanceRoom(0);
                    Frame(mill,"Stone");
                    break;
                case 16:
                    Back();
                    nature=false;
                    Until(()=>mill.ReadyCount>0);
                    if(mill.Stores[(int)Good.Grain]!=0 || mill.ReadyCount+town.Carried(Good.Flour)!=2 ||
                        town.Flow(0,Good.Flour).Made!=2 || world.BatchContacts!=0) throw new Exception("Flour balance or mute");
                    world.CheckBatch(mill,"Waiting");
                    Frame(mill,"Flour");
                    break;
                case 17:
                    nature=true;
                    world.Focus(18,18);
                    Until(()=>town.InsideAtWork(bakery)?.Timer<=57);
                    if(world.BatchContacts!=0) throw new Exception("Distant dough");
                    world.RotateMap(25);
                    Frame(bakery,"Kneading");
                    world.CheckBatch(bakery,"Kneading");
                    break;
                case >=18 and <=25:
                    world.RotateMap(45);
                    Frame(bakery,"Roll"+(step-17));
                    world.CheckBatch(bakery,"Kneading");
                    break;
                case 26:
                    SelectSite(3,true);
                    PressOrder(MapCommand.Inside);
                    Until(()=>town.InsideAtWork(bakery)?.Timer==47);
                    world.CheckBatch(bakery,"Kneading");
                    if(world.BatchContacts!=1) throw new Exception("Room contact count "+world.BatchContacts);
                    Frame(bakery,"Rolling");
                    break;
                case 27:
                    Back();
                    if(!Save()) throw new Exception("Save dough");
                    town.Suspend(3);
                    world.Refresh(0);
                    world.CheckBatch(bakery,"Waiting");
                    if(bakery.Stores[(int)Good.Flour]!=1 || bakery.ReadyCount!=0) throw new Exception("Lost bakery input");
                    Frame(bakery,"Suspended");
                    break;
                case 28:
                    StartValley(saved);
                    break;
                case 29:
                    world.RotateMap(-20);
                    Until(()=>town.InsideAtWork(bakery)?.Timer==31);
                    Frame(bakery,"LastRoll");
                    world.CheckBatch(bakery,"Kneading");
                    break;
                case 30:
                    Advance(.05f);
                    Frame(bakery,"IntoOven");
                    world.CheckBatch(bakery,"Baking");
                    if(town.Flow(0,Good.Bread).Made!=0 || bakery.ReadyCount!=0) throw new Exception("Premature bread");
                    break;
                case 31:
                    SelectSite(3,true);
                    PressOrder(MapCommand.Inside);
                    world.CheckBatch(bakery,"Baking");
                    if(!world.View.enabled) throw new Exception("Bakery hid village");
                    Frame(bakery,"Oven");
                    break;
                case 32:
                    Back();
                    reduced=true;
                    Advance(.2f);
                    world.CheckBatch(bakery,"Baking");
                    Frame(bakery,"QuietOven");
                    break;
                case 33:
                    reduced=false;
                    Until(()=>bakery.ReadyCount>0);
                    if(town.Flow(0,Good.Bread).Made!=3 || bakery.ReadyCount+town.Carried(Good.Bread)!=3 ||
                        bakery.Stores[(int)Good.Flour]!=0) throw new Exception("Bonus counter balance");
                    world.CheckBatch(bakery,"Waiting");
                    Frame(bakery,"Counter");
                    break;
                case 34:
                    FourCottages();
                    town.SetStock(Good.Flour,1);
                    town.SetStock(Good.Bread,0);
                    var shop=new Site { Kind=Kind.Bakery, Complete=true, X=5,Z=0 };
                    town.RegisterSite(shop);
                    Until(()=>town.InsideAtWork(shop)!=null);
                    var baker=town.InsideAtWork(shop);
                    if(baker.Timer>=ProductionCatalog.Batch(Good.Bread).Ticks || town.WorkSaving(baker)==0)
                        throw new Exception("Expected shorter shift");
                    Until(()=>baker.Timer==31);
                    Frame(shop,"ShortShift");
                    world.CheckBatch(shop,"Kneading");
                    break;
                case 35:
                    var fast=town.Sites[town.Sites.Count-1];
                    Advance(.05f);
                    world.CheckBatch(fast,"Baking");
                    Frame(fast,"ShortBake");
                    break;
            }
            return ProofAction.Hold;
        }


        ProofAction CheckGrainBind(int step)
        {
            if(step==0) return ProofAction.Hold;
            if(step==1 || step==20 || step==24)
            {
                CheckBreadShift(1);
                nature=true;
                reduced=step==20;
                var plot=town.Sites[1];
                plot.Field[0].Crop=step==20 ? Crop.Barley : step==24 ? Crop.Carrot : Crop.Wheat;
                plot.Beds[0]=plot.RipeAt(0);
                if(!reduced) town.DayTick=1800;
                world.RotateMap(90);
                return ProofAction.Hold;
            }
            var farm=town.Sites[1];
            var (x,z)=farm.BedAt(0);
            Worker Farmer() => town.Workers.Find(w=>w.SiteIndex==1 && w.Field==0 &&
                w.Task is Work.Harvest or Work.CarrySheaf);
            void Until(int ticks)
            {
                for(int n=0;n<800;n++)
                {
                    var w=Farmer();
                    if(w!=null && (ticks==0 ? w.Task==Work.CarrySheaf :
                        w.Task==Work.Harvest && w.Timer==ticks && w.Steps==0 && w.X==x && w.Z==z)) return;
                    Advance(.05f);
                }
                throw new Exception("Missing harvest tick "+ticks);
            }
            void Frame(string name,int phase)
            {
                world.Size=zoom=narrow ? 2.4f : 1.65f;
                world.Focus(x,z);
                world.Refresh(0,reduced);
                world.CheckHarvest(Farmer(),phase);
                if(farm.Beds[0]!=(phase==3 ? 0 : Site.Ripe) ||
                    town.Flow(0,Good.Grain).Made!=(phase==3 ? 1 : 0)) throw new Exception("Harvest balance");
                toast="";
                Shot(name);
            }
            switch(step)
            {
                case 2:
                    Until(14);
                    Frame("Cut",0);
                    break;
                case 3:
                    Until(11);
                    Frame("Gather",1);
                    if(world.HarvestContacts!=1) throw new Exception("Missing cut");
                    break;
                case 4:
                    Until(7);
                    Frame("Gathered",1);
                    if(!Save()) throw new Exception("Save during binding");
                    break;
                case 5:
                    var worker=Farmer();
                    paused=true;
                    var grip=world.CheckHarvest(worker,1);
                    Advance(.5f);
                    if(world.HarvestContacts!=1 || world.CheckHarvest(worker,1)!=grip || worker.Timer!=7)
                        throw new Exception("Binding moved during pause");
                    town.Suspend(1);
                    world.Refresh(0);
                    world.CheckHarvest(worker,4);
                    if(farm.Beds[0]!=Site.Ripe || town.Flow(0,Good.Grain).Made!=0) throw new Exception("Cancel harvest");
                    Shot("Cancelled");
                    paused=false;
                    break;
                case 6:
                    StartValley(saved);
                    break;
                case 7:
                    world.RotateMap(90);
                    Frame("Restored",1);
                    if(Farmer().Timer!=7 || world.HarvestContacts!=0) throw new Exception("Restore binding");
                    break;
                case 8:
                    Until(6);
                    Frame("Tie",2);
                    if(world.HarvestContacts!=1) throw new Exception("Missing knot");
                    break;
                case >=9 and <=16:
                    world.RotateMap(45);
                    Frame("Knot"+(step-8),2);
                    if(world.HarvestContacts!=1) throw new Exception("Repeated knot");
                    break;
                case 17:
                    Until(2);
                    Frame("Lift",2);
                    break;
                case 18:
                    Until(0);
                    Frame("Carry",3);
                    break;
                case 19:
                    for(int i=0;i<200 && farm.ReadyCount==0;i++) Advance(.05f);
                    if(farm.Ready!=Good.Grain || farm.ReadyCount!=1) throw new Exception("Farm gate");
                    world.VerifyBreadShift(false);
                    world.RotateMap(-90);
                    FrameWorkshop(farm.X,farm.Z,2.1f);
                    Shot("Gate");
                    break;
                case 21:
                    world.Focus(18,18);
                    Until(10);
                    if(world.HarvestContacts!=0) throw new Exception("Distant cut");
                    Frame("ReducedGather",1);
                    break;
                case 22:
                    nature=false;
                    Until(4);
                    Frame("ReducedTie",2);
                    if(world.HarvestContacts!=0) throw new Exception("Muted knot");
                    break;
                case 23:
                    Until(0);
                    Frame("ReducedCarry",3);
                    break;
                case 25:
                    Until(10);
                    FrameWorkshop(x,z,1.65f);
                    world.CheckCarrot(Farmer(),false);
                    Shot("Hoe");
                    break;
                case 26:
                    Until(0);
                    world.CheckCarrot(Farmer(),true);
                    Shot("Basket");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckHaulingPost(int step)
        {
            if(step==0) return ProofAction.Hold;
            if(step==1)
            {
                CheckFoodCart(1);
                town.DayTick=1800;
                paused=true;
                town.Knowledge[(int)Study.Handcarts]=false;
            }
            var post=town.Sites[4];
            var driver=town.Workers[6];
            void Bay(string name,WorkshopStop stop=WorkshopStop.None,bool ready=false)
            {
                FrameWorkshop(post.X,post.Z+.52f,narrow ? 2.47f : 1.96f);
                world.Refresh(0,reduced);
                world.CheckPost(4,stop,ready);
                if(step<=14 && world.CartContacts!=0) throw new Exception("Parked cart noise");
                toast="";
                Shot(name);
            }
            void Until(Func<bool> done)
            {
                for(int n=0;n<600 && !done();n++) Advance(.05f);
                if(!done()) throw new Exception("Hauling post "+step+" "+driver.Status);
            }
            switch(step)
            {
                case 1:
                    Bay("OnFoot");
                    break;
                case 2:
                    SeedStudy(Study.Handcarts);
                    town.SetHaulers(0);
                    Bay("Unstaffed",WorkshopStop.Blocked);
                    break;
                case 3:
                    town.SetHaulers(1);
                    Bay("Automatic",ready:true);
                    break;
                case 4:
                    if(!town.AssignHauler(1,6)) throw new Exception("Appoint driver");
                    town.Suspend(4);
                    Bay("Suspended",WorkshopStop.Suspended);
                    break;
                case 5:
                    town.Suspend(4);
                    Bay("Ready",ready:true);
                    break;
                case >=6 and <=13:
                    world.RotateMap(45);
                    Advance(.05f);
                    Bay("Turn"+step,ready:true);
                    break;
                case 14:
                    paused=false;
                    Until(()=>driver.Task==Work.FetchFood);
                    world.InspectCart(driver,true);
                    Bay("Departed");
                    break;
                case 15:
                    Until(()=>driver.Cargo==Good.Flour);
                    Advance(.55f);
                    paused=true;
                    if(!town.AssignHauler(1,5) || town.Workers[5].Task!=Work.Idle ||
                        town.TripCarrier(1)!=driver || !Save()) throw new Exception("Relief driver");
                    Bay("Relief");
                    var load=world.Feet(driver);
                    world.Focus(load.x,load.y);
                    world.Size=zoom=narrow ? 2.45f : 1.7f;
                    world.Refresh(0);
                    world.CheckCartGrip(driver);
                    Shot("InTransit");
                    break;
                case 16:
                    StartValley(saved);
                    paused=true;
                    break;
                case 17:
                    if(town.TripCarrier(1)!=driver || town.HaulerAt(1)!=town.Workers[5] ||
                        driver.Cargo!=Good.Flour || world.CartContacts!=0) throw new Exception("Trip recovery");
                    world.InspectCart(driver,true);
                    Bay("Restored");
                    break;
                case 18:
                    if(!town.SetHaulers(2) || !town.AssignHauler(2,4)) throw new Exception("Extra position");
                    Bay("Spare",ready:true);
                    break;
                case 19:
                    town.SetHaulers(1);
                    reduced=true;
                    Bay("Away");
                    if(world.CartContacts!=0) throw new Exception("Crew edit noise");
                    break;
                case 20:
                    reduced=false;
                    paused=false;
                    Until(()=>driver.Cursor==driver.Path.Count-1 && driver.Steps is >0 and <=4);
                    world.RotateMap(-45);
                    var point=world.Feet(driver);
                    world.Focus(point.x,point.y);
                    world.Size=zoom=narrow ? 2.45f : 1.7f;
                    world.Refresh(0);
                    world.InspectCart(driver,true);
                    world.CheckCartGrip(driver);
                    toast="";
                    Shot("Unloading");
                    break;
                case 21:
                    int contacts=world.CartContacts;
                    Until(()=>driver.Cargo==Good.None);
                    if(world.CartContacts!=contacts+1 || town.TripCarrier(1)!=null ||
                        town.Sites[3].Stores[(int)Good.Flour]!=1 || town.Sites[2].ReadyCount!=0)
                        throw new Exception("Flour handoff "+world.CartContacts+" "+driver.Status);
                    paused=true;
                    world.RotateMap(45);
                    Bay("Returned",ready:true);
                    break;
                case 22:
                    return ProofAction.Finish;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckSupplyTrace(int step)
        {
            if(step<=16)
            {
                hints=false;
                return CheckMeadow(step);
            }
            if(step==17)
            {
                town.Suspend(1);
                town.Suspend(2);
                town.SetHaulers(0);
                if(!town.Place(Kind.Cottage,-4,5)) throw new Exception("Trace cottage site");
                for(int n=0;n<800 && !town.Workers.Exists(w=>w.SiteIndex==3 && w.Cargo==Good.Plank);n++)
                    Advance(.05f);
                int carrier=town.Workers.FindIndex(w=>w.SiteIndex==3 && w.Cargo==Good.Plank);
                if(carrier<0) throw new Exception("No plank delivery");
                // Dispatch reserves the plank before the hand is free of the hammer rack.
                if(town.Workers[carrier].HammerPickup>0 && !reduced && world.CargoPoint(carrier)!=null)
                    throw new Exception("Invisible plank hit during hammer pickup");
                Advance(.95f);
                if(!town.SetPlanning(true)) throw new Exception("Delegate while Runa watches");
                var feet=world.Feet(town.Workers[carrier]);
                world.Focus(feet.x,feet.y);
                world.Size=zoom=PersonalZoom;
                world.Refresh(0);
                Pick(world.CargoPoint(carrier) ?? throw new Exception("Invisible plank"));
                RefreshScreen();
                if(pickedNeighbour!=town.Workers[carrier] || town.HasTarget) throw new Exception("Pick plank as Runa");
                Shot("Plank");
            }
            if(step==18)
            {
                var carrier=pickedNeighbour;
                GuestAction("View "+carrier.Name);
                if(panel!=Panel.Friends || DeliveryLines(carrier)?.route!="Stores → "+SiteName(town.Sites[3]) ||
                    town.HasTarget || !town.Planning) throw new Exception("Neighbour delivery");
                Shot("NeighbourTrip");
            }
            if(step==19)
            {
                GuestAction("Close");
                if(!Personal || town.HasTarget || !town.Planning || !town.GuidingHero) throw new Exception("Resume Runa");
                TraceSite(3,"Last load","FinalPlank");
            }
            if(step==20)
            {
                Back();
                if(site>=0 || town.HasTarget || !Personal) throw new Exception("Back from site");
                CheckFoodCart(1);
                TraceSite(3,"Needs 1 flour sack\nReady at Windmill #","IdleOven");
            }
            if(step==21)
            {
                Back();
                for(int n=0;n<800 && town.Workers[6].Task!=Work.DeliverFood;n++) Advance(.05f);
                TraceSite(3,"Windmill #","IncomingFlour");
            }
            if(step==22)
            {
                Back();
                town.Suspend(3);
                TraceSite(3,"Suspended","ClosedOven");
            }
            if(step==23)
            {
                Back();
                CheckYardStops(1);
                town.SetStock(Good.Plank,1);
                TraceSite(1,"Timber reserve\nTo send · 1 plank","ShortYard");
            }
            if(step==24)
            {
                Back();
                town.SetStock(Good.Plank,5);
                paused=false;
                for(int n=0;n<800 && town.ProjectIncoming(1).Planks==0;n++) Advance(.05f);
                Advance(.95f);
                paused=true;
                var worker=town.Workers.FindIndex(w=>w.SiteIndex==1 && w.Cargo==Good.Plank);
                if(worker<0) throw new Exception("Missing construction load");
                var feet=world.Feet(town.Workers[worker]);
                world.Focus(feet.x,feet.y);
                world.Refresh(0);
                Pick(world.CargoPoint(worker) ?? throw new Exception("Missing plank"));
                if(follow!=worker || DeliveryLines(town.Workers[worker])?.route!="Stores → "+SiteName(town.Sites[1]))
                    throw new Exception("Planner cargo selection");
                UpdatePresentation(0,1,false);
                Shot("BuildingLoad");
            }
            if(step==25)
            {
                Back();
                TraceSite(1,"Last load","IncomingPlank");
            }
            if(step==26)
            {
                Back();
                paused=false;
                for(int n=0;n<900 && !town.Sites[1].Complete;n++) Advance(.05f);
                if(!town.Sites[1].Complete || DeliveryStatus(town.Sites[1])!=null) throw new Exception("Stale project");
                CheckFoodCart(1);
                var oven=town.Sites[3];
                oven.Complete=false;
                oven.Planks=1;
                town.SetStock(Good.Stone,6);
                for(int n=0;n<800 && town.ProjectIncoming(3).Stone==0;n++) Advance(.05f);
                TraceSite(3,"1 stone from stores\nTo send · 1 stone","StoneDue");
            }
            if(step==27)
            {
                Back();
                town.Suspend(3);
                if(town.ProjectIncoming(3).Stone!=0) throw new Exception("Cancelled stone still assigned");
                TraceSite(3,"Suspended","StoppedYard");
            }
            return ProofAction.Hold;
        }

        void TraceSite(int index,string expected,string name)
        {
            var s=town.Sites[index];
            world.Focus(s.X,s.Z);
            world.Size=zoom=narrow ? 5 : 3.8f;
            world.Refresh(0);
            var point=world.View.WorldToScreenPoint(world.Ground(s.X,s.Z)+Vector3.up*(s.Complete ? 1 : .15f));
            Pick(point);
            if(site!=index || DeliveryStatus(s)?.Contains(expected)!=true)
                throw new Exception($"Site {name} selected {site} worker {follow} expected {expected} got {(site==index ? DeliveryStatus(s) : s.Status)}");
            toast="";
            RefreshScreen();
            Shot(name);
        }

        ProofAction CheckLoadTrace(int step)
        {
            if(step==1 || step==7)
            {
                hints=false;
                CheckFoodCart(step==1 ? 1 : 26);
                return ProofAction.Hold;
            }
            if(step is 3 or 4 or 5 or 6 or 9)
            {
                Back();
                if(follow>=0 || panel!=Panel.Map) throw new Exception("Trace Back");
            }
            if(step==9) return ProofAction.Finish;
            if(step==5) StartValley(saved);
            var porter=town.Workers[6];
            void Until(Func<bool> done)
            {
                paused=false;
                for(int n=0;n<900 && !done();n++) Advance(.05f);
                if(!done()) throw new Exception($"Load trace {step} {porter.Task}");
            }
            if(step==6)
            {
                Until(()=>porter.Cargo==Good.None);
                if(DeliveryLines(porter)!=null || town.Available(Good.Flour)!=1)
                    throw new Exception("Stale diverted load");
                return ProofAction.Hold;
            }
            if(step==2) Until(()=>porter.Task==Work.FetchFood && porter.Path.Count-porter.Cursor==2);
            if(step==3 || step==8)
            {
                Until(()=>porter.Task==Work.DeliverFood);
                Advance(.55f);
            }
            if(step==4)
            {
                town.Suspend(3);
                if(!Save()) throw new Exception("Save flour diversion");
            }
            paused=true;
            world.RotateMap(-90-world.Yaw);
            var feet=world.Feet(porter);
            world.Focus(feet.x,feet.y);
            world.Size=zoom=narrow ? 2.45f : 1.65f;
            world.Refresh(0);
            var point=world.CargoPoint(6);
            if(point.HasValue!=(step!=2)) throw new Exception("Wrong load visibility");
            var body=world.WorkerPoint(6);
            if(step==3 && Vector2.Distance(body,point.Value)<=Mathf.Max(14*scale,Screen.height*.225f/world.Size))
                throw new Exception("Sack inside old body hit radius");
            var state=(town.DayTick,porter.Task,porter.Cargo,porter.SiteIndex,town.Planning,town.Steward,town.Controlled);
            Pick(point ?? body);
            var expected=step==2 ? "Collecting 1 flour sack" : "Carrying 1 flour sack";
            var end=step==4 || step==5 ? "Hall" : SiteName(town.Sites[3]);
            var lines=DeliveryLines(porter);
            if(follow!=6 || lines?.action!=expected || lines?.route!=SiteName(town.Sites[2])+" → "+end)
                throw new Exception($"Trace {step} {follow} {lines} {porter.Status}");
            UpdatePresentation(0,1,false);
            if(step==3)
            {
                PressOrder(MapCommand.WorkDetails);
                Back();
                if(workerDetails || follow!=6) throw new Exception("Trace details Back");
            }
            toast="";
            RefreshScreen();
            Shot("Trace"+step);
            if(state!=(town.DayTick,porter.Task,porter.Cargo,porter.SiteIndex,town.Planning,town.Steward,town.Controlled))
                throw new Exception("Inspection changed the delivery");
            return ProofAction.Hold;
        }

        ProofAction CheckFoodCart(int step)
        {
            if(step==0) return ProofAction.Hold;
            if(step==1 || step==26 || step==28 || step==32)
            {
                CheckBreadShift(1);
                town.Sites[1].Suspended=step!=32;
                var source=town.Sites[step==32 ? 1 : 2];
                source.Ready=step==32 ? Good.Grain : Good.Flour;
                source.ReadyCount=1;
                town.Knowledge[(int)Study.Handcarts]=step!=26;
                nature=true;
                reduced=false;
                world.Refresh(0);
                return ProofAction.Hold;
            }
            var porter=town.Workers[6];
            void Frame(string name)
            {
                var feet=world.Feet(porter);
                world.Size=zoom=narrow ? 2.5f : 1.65f;
                world.Focus(feet.x,feet.y);
                world.Refresh(0,reduced);
                world.VerifyBreadShift(reduced);
                if(town.UsesFoodCart(porter)) world.CheckCartGrip(porter);
                toast="";
                Shot(name);
            }
            void Until(Func<bool> done)
            {
                for(int i=0;i<600 && !done();i++) Advance(.05f);
                if(!done()) throw new Exception($"Missing cart stage {step} {porter.Task} {porter.Status}");
            }
            switch(step)
            {
                case 2:
                    Until(()=>porter.Task==Work.FetchFood && porter.Path.Count-porter.Cursor==2);
                    world.InspectCart(porter,true);
                    world.RotateMap(-90);
                    Frame("Empty");
                    break;
                case 3:
                    Until(()=>porter.Task==Work.DeliverFood);
                    if(porter.Cargo!=Good.Flour || town.Sites[2].ReadyCount!=0 ||
                        world.InspectCart(porter,true).transfer<=0) throw new Exception("Pickup");
                    Frame("Lift");
                    break;
                case 4:
                    Advance(.15f);
                    Frame("Loading");
                    break;
                case 5:
                    var before=world.InspectCart(porter,true);
                    paused=true;
                    Advance(.35f);
                    if(world.InspectCart(porter,true)!=before) throw new Exception("Cart moved on pause");
                    paused=false;
                    Advance(.35f);
                    if(!world.CartContactPlayed) throw new Exception("Missing cart contact");
                    nature=false;
                    Advance(.05f);
                    if(world.CartContactPlayed) throw new Exception("Muted cart");
                    nature=true;
                    if(world.InspectCart(porter,true).angle==before.angle) throw new Exception("Stationary wheels");
                    Frame("Loaded");
                    break;
                case >=6 and <=13:
                    world.RotateMap(45);
                    Advance(.1f);
                    world.InspectCart(porter,true);
                    Frame("Turn"+(step-5));
                    break;
                case 14:
                    reduced=true;
                    Advance(.1f);
                    Frame("ReducedCart");
                    reduced=false;
                    break;
                case 15:
                    world.Focus(18,18);
                    Until(()=>porter.Cursor==porter.Path.Count-1 && porter.Steps is >0 and <=6);
                    if(world.InspectCart(porter,true).transfer<=0) throw new Exception("Offscreen approach");
                    world.RotateMap(-45);
                    Frame("Unloading");
                    break;
                case 16:
                    Advance(.15f);
                    Frame("Receiver");
                    break;
                case >=17 and <=24:
                    var stopped=world.InspectCart(porter,true);
                    world.RotateMap(45);
                    Frame("Shelf"+(step-16));
                    if(world.InspectCart(porter,true)!=stopped) throw new Exception("View changed the delivery");
                    break;
                case 25:
                    Until(()=>porter.Cargo==Good.None);
                    if(town.Sites[3].Stores[(int)Good.Flour]!=1) throw new Exception("Missing flour");
                    world.InspectCart(porter,false);
                    Frame("Delivered");
                    break;
                case 27:
                    Until(()=>porter.Task==Work.DeliverFood);
                    Advance(.55f);
                    world.InspectCart(porter,false);
                    Frame("HandCarry");
                    break;
                case 29:
                    Until(()=>porter.Task==Work.DeliverFood && porter.Cursor==porter.Path.Count-1 && porter.Steps is >0 and <=4);
                    world.RotateMap(-45);
                    Frame("BeforeClosure");
                    break;
                case 30:
                    paused=true;
                    var unloading=world.InspectCart(porter,true);
                    town.Suspend(3);
                    world.Refresh(0);
                    if(porter.Task!=Work.Back || porter.Cargo!=Good.Flour || unloading.transfer<=0 ||
                        world.InspectCart(porter,true)!=unloading) throw new Exception("Closure moved paused load");
                    Frame("Closed");
                    paused=false;
                    break;
                case 31:
                    var origin=world.Feet(porter);
                    int flour=town.Available(Good.Flour);
                    Advance(.05f);
                    if(Vector2.Distance(origin,world.Feet(porter))>.3f) throw new Exception("Jump to hall");
                    Until(()=>porter.Cargo==Good.None);
                    if(town.Available(Good.Flour)!=flour+1 || town.Sites[3].Stores[(int)Good.Flour]!=0)
                        throw new Exception("Diverted flour balance");
                    world.InspectCart(porter,false);
                    Frame("Returned");
                    break;
                case 33:
                    Until(()=>porter.Task==Work.DeliverFood);
                    if(porter.Cargo!=Good.Grain || town.Sites[1].ReadyCount!=0 ||
                        world.InspectCart(porter,true).transfer<=0) throw new Exception("Sheaf pickup");
                    Frame("Upright");
                    break;
                case 34:
                    Advance(.15f);
                    Frame("Turning");
                    break;
                case 35:
                    Advance(.35f);
                    if(world.InspectCart(porter,true).transfer!=0) throw new Exception("Sheaf still lifting");
                    Frame("LoadedGrain");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckBreadShift(int step)
        {
            if(step==1)
            {
                chosenValley=Valley.Meadow;
                difficulty=Difficulty.Easy;
                BeginVillageProof();
                town.DayTick=0; // Observe a full shift from 03:00 through the next morning.
                town.Trees.Clear();
                SeedStudy(Study.Handcarts);
                if(!town.Place(Kind.Farm,0,-5) || !town.Place(Kind.Windmill,5,-4) ||
                    !town.Place(Kind.Bakery,-4,-1) || !town.Place(Kind.HaulingPost,-7,4))
                    throw new Exception("Bread shift layout");
                foreach(var s in town.Sites) s.Complete=true;
                town.PlanGrain(1);
                town.Sites[1].Field[0].Tilled=true;
                town.Sites[1].Beds[0]=Site.Ripe;
                town.PackedSupper=false;
                town.SetStock(Good.Grain,0);
                town.SetStock(Good.Flour,0);
                town.SetStock(Good.Bread,0);
                if(!town.AssignHauler(1,6)) throw new Exception("Shift staffing");
                world.Refresh(0);
                return ProofAction.Hold;
            }
            if(step==1002)
            {
                if(shiftShots!=511) throw new Exception("Incomplete visible shift "+shiftShots);
                if(town.Day!=2 || town.DayTick!=200) throw new Exception("Bread shift duration");
                // Exercise a low-stock supper as well as a shift with a full hall tray.
                town.SetStock(Good.Bread,2);
                town.DayTick=Town.SupperTick-1;
                town.PackedSupper=false;
                world.Refresh(0,true);
                world.VerifyBreadShift(true);
                Advance(.05f);
                if(town.Today.Supper!=2 || town.Available(Good.Bread)!=0) throw new Exception("Empty hall shelf");
                world.VerifyBreadShift(reduced);
                var counter=town.Sites[3];
                town.Suspend(3);
                counter.Stores[(int)Good.Flour]=1;
                counter.Ready=Good.Bread;
                counter.ReadyCount=1;
                world.Refresh(0);
                world.VerifyBreadShift(false);
                Debug.Log("VALLEY 5000 ticks of menu-free bread production, loads and supper passed");
                return ProofAction.Finish;
            }
            if(panel!=Panel.Map || site>=0 || follow>=0 || Personal) throw new Exception("Shift interrupted");
            Advance(.25f);
            world.VerifyBreadShift(reduced);
            bool captured=false;
            void Observe(int bit,bool present,string name,float x,float z,float size)
            {
                if(captured || !present || (shiftShots&bit)!=0) return;
                shiftShots|=bit;
                captured=true;
                FrameWorkshop(x,z,size);
                toast="";
                Shot(name);
            }
            var farm=town.Sites[1];
            var mill=town.Sites[2];
            var bakery=town.Sites[3];
            Observe(1,farm.ReadyCount==1,"WaitingSheaf",farm.X,farm.Z,2.1f);
            Observe(2,mill.Stores[(int)Good.Grain]>0,"MillInput",mill.X,mill.Z,2.2f);
            Observe(4,mill.ReadyCount>0,"WaitingFlour",mill.X,mill.Z,2.2f);
            bool inOven=town.Baking(bakery) && town.InsideAtWork(bakery)?.Timer<=30;
            if((shiftShots&8)==0 && inOven)
            {
                world.Refresh(0,true);
                world.VerifyBreadShift(true);
                world.VerifyBreadShift(false);
            }
            Observe(8,inOven,"BusyOven",bakery.X,bakery.Z,2.65f);
            Observe(16,bakery.ReadyCount==2,"FreshLoaves",bakery.X,bakery.Z,2.1f);
            Observe(32,town.Available(Good.Bread)>=4,"HallLoaves",0,0,2.4f);
            Observe(64,town.Today.Supper>0,"AfterSupper",0,0,2.4f);
            foreach(var w in town.Workers)
            {
                if(w.Cargo is not (Good.Flour or Good.Bread) || w.Steps==0) continue;
                bool flour=w.Cargo==Good.Flour;
                var origin=flour ? mill : bakery;
                if(Mathf.Abs(w.X-origin.X)+Mathf.Abs(w.Z-origin.Z)<(flour ? 7.1f : 2.6f)) continue;
                Observe(flour ? 128 : 256,true,flour ? "CarrySack" : "CarryLoaf",w.X,w.Z,1.45f);
            }
            return ProofAction.Hold;
        }

        bool fieldPreviewReady;
        int bushPreviewStep;
        int beforeCottagePlanks;

        ProofAction CheckRootLift(int step)
        {
            if(step==0) return ProofAction.Hold;
            var crop=scenario=="carrot-lift" ? Crop.Carrot : Crop.Potato;
            if(step==1)
            {
                chosenValley=Valley.Meadow;
                difficulty=Difficulty.Easy;
                BeginVillageProof();
                town.Trees.Clear();
                if(!town.Place(Kind.Farm,0,-5)) throw new Exception("Root farm");
                town.Sites[1].Complete=true;
                // Keep the lift clear of roofs from all eight bearings.
                if(!town.MarkField(1,new CropSquare(4,-4,crop),new CropSquare(3,-4)))
                    throw new Exception("Root and grain plots");
                town.SetStock(Good.Grain,town.Available(Good.Grain)+town.SpaceFor(Good.Grain));
                town.DayTick=1800;
                town.Roots=town.MixedSeeds=0;
                var plot=town.Sites[1];
                plot.Field[0].Tilled=true;
                plot.Beds[0]=plot.RipeAt(0);
                if(!town.SetPlanting(1,Planting.Once)) throw new Exception("Single root harvest");
                nature=true;
                reduced=false;
                world.RotateMap(90);
                return ProofAction.Hold;
            }
            var farm=town.Sites[1];
            var (x,z)=farm.BedAt(0);
            Worker Farmer() => town.Workers.Find(w=>w.SiteIndex==1 && w.Field==0 &&
                w.Task is Work.Harvest or Work.CarrySheaf);
            void Until(int left)
            {
                for(int n=0;n<800;n++)
                {
                    var w=Farmer();
                    if(left<0 ? farm.MadeToday==1 : w!=null && (left==0 ? w.Produce==crop :
                        w.Timer==left && w.Steps==0 && w.X==x && w.Z==z)) return;
                    Advance(.05f);
                }
                throw new Exception("Missing "+crop+" phase "+left+" "+farm.Status);
            }
            void Stock(bool delivered)
            {
                if(town.SpaceFor(Good.Grain)!=0 || town.Flow(0,Good.Grain).Made!=0 ||
                    town.Roots!=(delivered ? crop.Yield() : 0) || town.MixedSeeds!=(delivered ? 1 : 0) ||
                    farm.MadeToday!=(delivered ? 1 : 0))
                    throw new Exception("Root custody "+town.Roots+" "+town.MixedSeeds+" "+town.SpaceFor(Good.Grain));
            }
            void View(string name,int phase)
            {
                world.Focus(x,z);
                world.Size=zoom=narrow ? 2.4f : 1.65f;
                world.Refresh(0,reduced);
                world.CheckRootLift(Farmer(),crop,phase);
                Stock(false);
                toast="";
                Shot(name);
            }
            void Restore()
            {
                StartValley(saved);
                farm=town.Sites[1];
                world.RotateMap(90-world.Yaw);
                world.Focus(x,z);
                if(world.OutdoorContacts!=(0,0,0)) throw new Exception("Restore noise");
            }
            switch(step)
            {
                case 2:
                    Until(10);
                    View("Hoe",0);
                    if(!Save()) throw new Exception("Save at bed");
                    break;
                case 3:
                    nature=false;
                    Until(7);
                    if(world.OutdoorContacts!=(0,0,0)) throw new Exception("Muted lift");
                    Restore();
                    nature=true;
                    world.Focus(x+14,z+14);
                    Until(-1);
                    if(world.OutdoorContacts!=(0,0,0)) throw new Exception("Distant roots");
                    break;
                case 4:
                    Restore();
                    Advance(5);
                    Stock(true);
                    if(world.OutdoorContacts!=(0,0,0)) throw new Exception("Jump noise");
                    break;
                case 5:
                    Restore();
                    reduced=true;
                    Until(8);
                    var held=world.CheckRootLift(Farmer(),crop,1);
                    Until(3);
                    if(held!=world.CheckRootLift(Farmer(),crop,1)) throw new Exception("Moving steady basket");
                    View("Steady",1);
                    break;
                case 6:
                    reduced=false;
                    Restore();
                    Until(8);
                    View("Low",1);
                    if(world.OutdoorContacts!=(0,1,0)) throw new Exception("Missing hoe "+world.OutdoorContacts);
                    break;
                case 7:
                    Until(5);
                    View("Rising",1);
                    if(!Save()) throw new Exception("Save lifted basket");
                    break;
                case 8:
                    var worker=Farmer();
                    town.Suspend(1);
                    world.Refresh(0);
                    world.CheckRootLift(worker,crop,3);
                    Stock(false);
                    if(farm.Beds[0]!=farm.RipeAt(0)) throw new Exception("Lost bed");
                    Shot("Interrupted");
                    break;
                case 9:
                    Restore();
                    paused=true;
                    View("Recovered",1);
                    break;
                case >=10 and <=17:
                    world.RotateMap(45);
                    Advance(.05f);
                    if(Farmer().Timer!=5 || world.OutdoorContacts!=(0,0,0)) throw new Exception("Paused lift");
                    View("Turn"+step,1);
                    break;
                case 18:
                    paused=false;
                    var low=world.CheckRootLift(Farmer(),crop,1);
                    Until(1);
                    if(world.CheckRootLift(Farmer(),crop,1).y<low.y+.15f) throw new Exception("No lift");
                    View("High",1);
                    break;
                case 19:
                    Until(0);
                    View("Carried",2);
                    if(!Save()) throw new Exception("Save carried basket");
                    break;
                case 20:
                    Restore();
                    View("Returned",2);
                    break;
                case 21:
                    var carrier=Farmer();
                    world.Turn(2-world.Bearing,true);
                    world.Focus(farm.GateX,farm.GateZ);
                    Until(-1);
                    Stock(true);
                    if(world.OutdoorContacts!=(1,0,0) || carrier.Produce!=Crop.None || !farm.Field[0].Spent ||
                        !Save()) throw new Exception("Gate handoff "+world.OutdoorContacts);
                    Shot("Delivered");
                    break;
                case 22:
                    Restore();
                    Advance(.05f);
                    Stock(true);
                    if(world.OutdoorContacts!=(0,0,0) || Farmer()!=null) throw new Exception("Duplicate roots");
                    break;
                case 23:
                    return ProofAction.Finish;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckRootCrops(int step)
        {
            void PreviewRoot(MapCommand command,int x)
            {
                PressOrder(command);
                Paint(new Vector2Int(x,-4),false);
                if(fieldIssue!=null || painted.Count!=1) throw new Exception("Root preview "+fieldIssue);
                // Look back toward the hall so its roof cannot hide either planting.
                world.Turn(2-world.Bearing,true);
                world.Focus(2.5f,-4);
                world.Size=zoom=narrow ? 4 : 3.5f;
                toast="";
            }
            switch(step)
            {
                case 1:
                    chosenValley=Valley.Meadow;
                    difficulty=Difficulty.Easy;
                    BeginVillageProof();
                    town.Trees.Clear();
                    PlaceMode(Kind.Farm);
                    Pick(world.View.WorldToScreenPoint(world.Ground(0,-5)));
                    ConfirmTool();
                    Advance(40);
                    town.MixedSeeds=2;
                    town.GrainSeeds=town.GardenSeeds=0;
                    SelectSite(1,true);
                    PressOrder(MapCommand.Fields);
                    break;
                case 2:
                    Shot("RootOrders");
                    break;
                case 3:
                    PreviewRoot(MapCommand.Carrot,2);
                    break;
                case 4:
                    Shot("CarrotPlan");
                    break;
                case 5:
                    ConfirmTool();
                    if(town.Sites[1].Field[0].Crop!=Crop.Carrot) throw new Exception("Carrot order");
                    SelectSite(1,true);
                    PressOrder(MapCommand.Fields);
                    PreviewRoot(MapCommand.Potato,3);
                    break;
                case 6:
                    Shot("PotatoPlan");
                    break;
                case 7:
                    ConfirmTool();
                    if(town.Sites[1].Field[1].Crop!=Crop.Potato || !town.SetPlanting(1,Planting.Once) ||
                        !town.AssignHut(1,2) || !town.AssignHut(1,3,true)) throw new Exception("Potato order");
                    Deselect();
                    break;
                case 8:
                case 9:
                    Crop expected=step==8 ? Crop.Carrot : Crop.Potato;
                    for(int i=0;i<6000 && !town.Workers.Exists(w=>w.Produce==expected);i++) town.Tick(.05f);
                    var carrier=town.Workers.Find(w=>w.Produce==expected);
                    if(carrier==null || carrier.Task!=Work.CarrySheaf || carrier.Cargo!=Good.None || !Save())
                        throw new Exception("Missing crop delivery "+expected);
                    StartValley(saved);
                    if(!town.Workers.Exists(w=>w.Produce==expected)) throw new Exception("Lost "+expected);
                    world.Turn(2-world.Bearing,true);
                    world.Focus(carrier.X,carrier.Z);
                    zoom=world.Size=2;
                    world.CheckFurrows(1);
                    Shot(expected+"Basket");
                    break;
                case 10:
                    for(int i=0;i<600 && town.Workers.Exists(w=>w.Produce!=Crop.None);i++) town.Tick(.05f);
                    if(town.MixedSeeds!=2 || town.Workers.Exists(w=>w.Produce!=Crop.None))
                        throw new Exception("Missing returned mixed seed");
                    Debug.Log("VALLEY both roots planted, carried, recovered and delivered");
                    // Separate display fixture for a side-by-side look at ripe plants and worked earth.
                    town.Day=1;
                    town.DayTick=Town.DaySeconds*20/4;
                    var farm=town.Sites[1];
                    for(int x=2;x<=5;x++)
                    for(int z=-6;z<=-3;z++)
                        if(z!=-4 || x>3)
                            if(!town.MarkField(1,new CropSquare(x,z,x<4 ? Crop.Carrot : Crop.Potato)))
                                throw new Exception("Root display fixture "+x+","+z);
                    for(int i=0;i<farm.Field.Length;i++)
                    {
                        farm.Field[i].Tilled=true;
                        farm.Field[i].Crop=farm.Field[i].X<4 ? Crop.Carrot : Crop.Potato;
                        farm.Field[i].Spent=false;
                        farm.Beds[i]=farm.Field[i].Z==-3 ? 0 : farm.RipeAt(i);
                    }
                    world.Focus(3.5f,-4.5f);
                    zoom=world.Size=narrow ? 5.5f : 3.7f;
                    world.CheckFurrows(1);
                    toast="";
                    break;
                case 11:
                    Shot("RootBeds");
                    break;
                case 12:
                    return ProofAction.Finish;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckVillageTrades()
        {
            if(scenario=="grove" && frame>=518)
            {
                if(frame==520)
                {
                    SelectSite(1,true);
                    PressOrder(MapCommand.PlantTrees);
                    RefreshScreen();
                    SubmitButton(hitLayer.Q<ScreenAction>("Apple"));
                    RefreshScreen();
                    world.Focus(-5,-5);
                    world.Size=zoom=narrow ? 7 : 5;
                    Shot("Orchard");
                }
                else if(frame==518)
                {
                    // Space specimens in the comparison view after verifying their real planting.
                    town.Trees.Clear();
                    int i=0;
                    foreach(var kind in new[]{WoodOrder.Birch,WoodOrder.Fir,WoodOrder.Pine,WoodOrder.Oak})
                    {
                        int coord=Town.Fine(-9+2*i++);
                        town.Trees.Add(new Plot { GX=coord,GZ=coord,Kind=PlotKind.Sapling,
                            Species=kind,Cultivated=true,Ripe=true,Growth=1 });
                    }
                    world.Refresh(8);
                    FrameWorkshop(-6,-6,narrow ? 7 : 4);
                    Shot("CrownComparison");
                }
                else
                {
                    reduced=false;
                    town.Trees.RemoveAt(2);
                    world.Refresh(1.4f);
                    if(!world.transform.Find("Stump")) throw new Exception("Stump missing after fall");
                    FrameWorkshop(-5,-5,narrow ? 4 : 2);
                    Shot("Stump");
                }
                return ProofAction.Hold;
            }
            switch(frame)
            {
                case 510:
                    Open(Panel.Construct);
                    buildGroup=AllProjects;
                    buildOffset=PlanOffset(Array.IndexOf(Projects,(Kind?)Kind.Carpenter));
                    Shot("TradeBuild");
                    return ProofAction.Hold;
                case 511:
                    Map();
                    town.SetStock(Good.Plank,9); // Four protected, four buildings and one furniture order.
                    town.SetStock(Good.Stone,3);
                    if(!town.Place(Kind.Carpenter,-5,0) || !town.Place(Kind.Tavern,3,0) ||
                        !town.Place(Kind.HaulingPost,0,-5) || !town.Place(Kind.Forester,-5,5))
                        throw new Exception("Trade sites");
                    Advance(60);
                    SelectSite(1,true);
                    FrameWorkshop(-5,0,3.2f);
                    toast="";
                    Shot("Carpenter");
                    return ProofAction.Hold;
                case 512:
                    if(!town.OrderFurniture(1,2)) throw new Exception("Tavern furniture");
                    for(int i=0;i<600 && !town.Workers.Exists(w=>w.Task==Work.DeliverFurniture);i++) town.Tick(.05f);
                    Advance(.4f);
                    if(!Save() || !saved.Town.Workers.Exists(w=>w.Task==Work.DeliverFurniture))
                        throw new Exception("Furniture checkpoint");
                    StartValley(saved);
                    Advance(24);
                    town.SetStock(Good.Bread,town.SupperCost+1);
                    if(!town.Invite(2)) throw new Exception("Guests");
                    for(int i=0;i<600 && town.Sites[2].Gatherings==0;i++) town.Tick(.05f);
                    Advance(.2f);
                    if(town.Sites[2].Gatherings!=1 || town.Available(Good.Bread)!=town.SupperCost)
                        throw new Exception("Tavern reserve");
                    Deselect();
                    FrameWorkshop(3,0,2.7f);
                    toast="";
                    Shot("Tavern");
                    return ProofAction.Hold;
                case 513:
                    SelectSite(2,true);
                    FrameWorkshop(3,0,3.2f);
                    Shot("TavernGuests");
                    return ProofAction.Hold;
                case 514:
                    Advance(15);
                    town.Sites[3].SupplyHall=true;
                    SelectSite(3,true);
                    FrameWorkshop(0,-5,3.2f);
                    Shot("HaulingPost");
                    return ProofAction.Hold;
                case 515:
                    chosenValley=Valley.Meadow;
                    difficulty=Difficulty.Easy;
                    BeginVillageProof();
                    SeedStudy(Study.Sawing);
                    SeedStudy(Study.Nursery);
                    town.FirSeeds=6;
                    if(!town.Place(Kind.Forester,-5,0)) throw new Exception("Lodge");
                    Advance(30);
                    SelectSite(1,true);
                    PressOrder(MapCommand.PlantTrees);
                    RefreshScreen();
                    SubmitButton(hitLayer.Q<ScreenAction>("Apple") ?? throw new Exception("Missing apple"));
                    RefreshScreen();
                    Paint(new Vector2Int(-6,-4),false);
                    if(woodBrush!=WoodOrder.Apple || world.PlannedTrees!=1) throw new Exception("Apple preview");
                    RefreshScreen();
                    SubmitButton(hitLayer.Q<ScreenAction>("Cancel") ?? throw new Exception("Missing cancel"));
                    RefreshScreen();
                    if(world.PlannedTrees!=0 || town.Sites[1].GroveSet || town.FirSeeds!=6) throw new Exception("Cancel grove");
                    SelectSite(1,true);
                    PressOrder(MapCommand.PlantTrees);
                    PaintLine(new Vector2Int(-6,-4),new Vector2Int(-4,-4));
                    PaintLine(new Vector2Int(-6,-3),new Vector2Int(-4,-3));
                    if(painted.Count<5 || world.PlannedTrees!=painted.Count || town.Sites[1].GroveSet) throw new Exception("Grove preview");
                    world.Focus(-5,-2);
                    world.Size=zoom=narrow?8:6;
                    toast="";
                    Shot("GrovePlan");
                    return ProofAction.Hold;
                case 516:
                    ConfirmTool();
                    if(world.PlannedTrees!=0) throw new Exception("Stale tree preview");
                    var cells=town.Sites[1].Grove.ToArray();
                    int slot=0;
                    foreach(var species in new[]{WoodOrder.Fir,WoodOrder.Pine,WoodOrder.Oak,WoodOrder.Apple})
                    {
                        var cell=cells[slot++];
                        if(!town.MarkWood(1,species,new[]{(cell.X,cell.Z)})) throw new Exception("Mixed planting");
                    }
                    if(!town.AssignHut(1,3)) throw new Exception("Appoint forester");
                    Advance(260);
                    foreach(var species in new[]{WoodOrder.Fir,WoodOrder.Pine,WoodOrder.Oak,WoodOrder.Apple})
                        if(!town.Trees.Exists(t=>t.Cultivated && t.Species==species && t.Ripe)) throw new Exception("Missing "+species);
                    if(!town.Trees.Exists(t=>t.Species==WoodOrder.Birch && t.Ripe) || !Save() || !saved.Town.Sites[1].GroveSet || saved.Town.Sites[1].HutFace!=town.Workers[3].Face)
                        throw new Exception("Managed grove recovery");
                    SelectSite(1,true);
                    FrameWorkshop(-5,0,3.4f);
                    toast="";
                    staffingWorkshop=scenario=="grove";
                    Shot(staffingWorkshop?"ForesterStaff":"Forester");
                    return ProofAction.Hold;
                case 517:
                    world.VerifyGrove();
                    Deselect();
                    FrameWorkshop(-5,-3,4);
                    Shot("Birches");
                    return ProofAction.Hold;
                case 518:
                    chosenValley=Valley.Meadow;
                    difficulty=Difficulty.Easy;
                    Debug.Log("VALLEY trades, hosted meal and birch recovery passed");
                    BeginWorkshopProof();
                    if(!town.Place(Kind.Forager,3,0)) throw new Exception("Forager hut");
                    Advance(50);
                    var hut=town.Sites[1];
                    if(town.HutWorker(hut)==null || hut.Patches.Count!=3) throw new Exception("Forager staffing "+hut.Status);
                    SelectSite(1,true);
                    FrameWorkshop(3,0,4);
                    toast="";
                    Shot("Forager");
                    return ProofAction.Hold;
                case 519:
                    int replacement=town.Workers.FindIndex(w=>town.CanStaffHut(town.Workers.IndexOf(w)));
                    if(!town.AssignHut(1,replacement)) throw new Exception("Assign forager");
                    for(int n=0;n<3000 && !town.Workers[replacement].Basket;n++) town.Tick(.05f);
                    SelectWorker(replacement);
                    if(town.TakeControl(replacement) || !town.Workers[replacement].Basket || !Save() || !saved.Town.ValidForaging())
                        throw new Exception("Forager inspection");
                    StartValley(saved);
                    Advance(.1f);
                    FrameWorkshop(3,0,5);
                    Shot("BerryPatch");
                    return ProofAction.Hold;
                case 520:
                    var counter=town.Sites[1];
                    for(int n=0;n<300 && town.WaitingBaskets(counter)==0;n++) town.Tick(.05f);
                    if(town.Controlled!=-1 || town.HutWorker(counter)==null || !Save()) throw new Exception("Retain forager");
                    if(town.WaitingBaskets(counter)!=1 || town.Berries!=0) throw new Exception("Hut counter");
                    Advance(.05f);
                    SelectSite(1,true);
                    FrameWorkshop(3,0,4);
                    toast="";
                    Shot("HutPickup");
                    return ProofAction.Hold;
                case 521:
                    Advance(20);
                    if(town.Berries<1) throw new Exception("Berry delivery");
                    SelectWorker(town.Workers.IndexOf(town.HutWorker(town.Sites[1])));
                    Advance(.1f);
                    Shot("InspectForager");
                    return ProofAction.Hold;
                case 522:
                    if(bushPreviewStep==0)
                    {
                        if(!overview || town.Controlled>=0 || follow<0 || town.HutWorker(town.Sites[1])!=town.Workers[follow] ||
                            town.TakeControl(follow)) throw new Exception("Forager keeps working");
                        SelectSite(1,true);
                        PressOrder(MapCommand.Bushes);
                        var home=town.Sites[1];
                        for(int z=-7;z<=7 && painted.Count==0;z++)
                        {
                            var first=new CropSquare(home.GateX,home.GateZ+z);
                            var last=new CropSquare(first.X+1,first.Z);
                            if(town.BushIssue(1,new[]{first,last})==null)
                                PaintLine(new Vector2Int(first.X,first.Z),new Vector2Int(last.X,last.Z));
                        }
                        if(tool!=Tool.Field || painted.Count!=2 || home.Patches.Count!=3) throw new Exception("Bush preview");
                        bushPreviewStep=1;
                        frame--;
                        return ProofAction.Hold;
                    }
                    if(bushPreviewStep==1)
                    {
                        Shot("BushPlan");
                        bushPreviewStep=2;
                        frame--;
                        return ProofAction.Hold;
                    }
                    bushPreviewStep=0;
                    ConfirmTool();
                    if(town.Sites[1].Patches.FindAll(p=>p.Pending).Count!=2 || !Save()) throw new Exception("Order bushes");
                    StartValley(saved);
                    if(!town.ValidForaging() || town.Sites[1].Patches.Count!=5) throw new Exception("Restore planted area");
                    Debug.Log("VALLEY forager and berry delivery passed");
                    return ProofAction.Advance;
                case 523:
                    chosenValley=Valley.Meadow;
                    difficulty=Difficulty.Easy;
                    BeginVillageProof();
                    SeedStudy(Study.Practice);
                    if(!town.Place(Kind.Fishery,5,4)) throw new Exception("Fisher placement");
                    for(int n=0;n<1000 && town.HutWorker(town.Sites[1])==null;n++) town.Tick(.05f);
                    var job=town.HutWorker(town.Sites[1]);
                    if(job==null || job.Task!=Work.Fishing) throw new Exception("Fisher appointment");
                    int duration=job.Timer;
                    for(int n=0;n<800 && job.Timer>duration-25;n++) town.Tick(.05f);
                    if(job.Task!=Work.Fishing || job.Timer>duration-25 || !Save()) throw new Exception("Mid-cast checkpoint");
                    int remaining=job.Timer;
                    StartValley(saved);
                    SelectWorker(town.Workers.IndexOf(town.HutWorker(town.Sites[1])));
                    if(follow<0 || Personal || town.TakeControl(follow) || town.Workers[follow].Task!=Work.Fishing ||
                        town.Workers[follow].Timer!=remaining) throw new Exception("Fisherman lost the cast");
                    Advance(.1f);
                    if(town.Workers[follow].Timer>=remaining) throw new Exception("Inspection paused fishing");
                    toast="";
                    Shot("InspectFisher");
                    return ProofAction.Hold;
                case 524:
                    int named=follow;
                    for(int n=0;n<800 && town.Fish==0;n++) town.Tick(.05f);
                    if(town.Controlled>=0 || town.Fish!=1 || town.HutWorker(town.Sites[1])!=town.Workers[named] || !Save())
                        throw new Exception("Fisher delivery");
                    SelectSite(1,true);
                    Advance(.1f);
                    FrameWorkshop(5,4,4);
                    toast="";
                    Shot("NamedFisher");
                    return ProofAction.Hold;
                case 525:
                    Debug.Log("VALLEY named fisherman and first catch passed");
                    follow=town.Player;
                    PlayAs();
                    if(!town.GuidingHero || !town.AtHall) throw new Exception("Return from inspection");
                    choosingWork=true;
                    Shot("RunaWork");
                    return ProofAction.Hold;
                case 526:
                    chosenValley=Valley.Meadow;
                    difficulty=Difficulty.Easy;
                    BeginVillageProof();
                    town.GrainSeeds=0;
                    if(!town.Place(Kind.Farm,0,-5)) throw new Exception("Farm placement");
                    Advance(40);
                    town.PlanGrain(1);
                    if(!town.AssignHut(1,2) || !town.AssignHut(1,3,true) || town.TakeControl(2))
                        throw new Exception("Farm crew");
                    town.GrainSeeds=1;
                    for(int n=0;n<800 && town.Workers[2].Task!=Work.TendField;n++) town.Tick(.05f);
                    if(town.Workers[2].Task!=Work.TendField || town.GrainSeeds!=0 || !Save())
                        throw new Exception("Named farmer");
                    StartValley(saved);
                    SelectSite(1,true);
                    staffingFarm=true;
                    ExecuteMap(MapCommand.FarmCrew,0);
                    if(town.Sites[1].FieldCrew!=3) throw new Exception("Change field crew");
                    toast="";
                    Shot("FarmStaff");
                    return ProofAction.Hold;
                case 527:
                    for(int n=0;n<800 && town.Workers[3].Task!=Work.Harvest;n++) town.Tick(.05f);
                    if(town.Workers[3].Task!=Work.Harvest || !town.AssignHut(1,4,true))
                        throw new Exception("Harvest replacement");
                    Advance(.05f);
                    staffHarvest=true;
                    Shot("HarvestStaff");
                    return ProofAction.Hold;
                case 528:
                    for(int n=0;n<800 && !town.Workers[3].CarriesSeed;n++) town.Tick(.05f);
                    if(!town.Workers[3].CarriesSeed || town.Available(Good.Grain)!=0 || !Save())
                        throw new Exception("Physical harvest");
                    StartValley(saved);
                    if(town.HutWorker(town.Sites[1],true)!=town.Workers[4]) throw new Exception("Harvester restore");
                    town.Suspend(1);
                    Advance(15);
                    if(town.Available(Good.Grain)!=1 || town.GrainSeeds!=1 || !town.ValidForaging())
                        throw new Exception("One grain and seed after suspension");
                    town.Suspend(1);
                    SelectSite(1,true);
                    toast="";
                    Shot("FarmControls");
                    Debug.Log("VALLEY farm roles, replacement and loaded recovery passed");
                    return ProofAction.Hold;
                case 529:
                    return ProofAction.Hold;
                case 530:
                    chosenValley=Valley.Meadow;
                    difficulty=Difficulty.Easy;
                    BeginVillageProof();
                    beforeCottagePlanks=town.Available(Good.Plank);
                    if(!town.Place(Kind.Cottage,-5,0)) throw new Exception("Demolition site");
                    Advance(30);
                    SelectSite(1,true);
                    var house=town.Sites[1];
                    if(!house.Complete || town.Available(Good.Plank)!=beforeCottagePlanks-1)
                        throw new Exception("Expected one paid plank");
                    var box=house.Chests[0];
                    house.Floor[box.Cell]=Furnishing.Chest;
                    box.Slots[0]=new PackSlot{Good=Good.Log,Count=3};
                    toast="";
                    Open(Panel.Remove);
                    return ProofAction.Hold;
                case 531:
                    SyncDialog();
                    if(dialogRoot.Q<UnityEngine.UIElements.Button>("Confirm").enabledSelf ||
                        dialogRoot.Q<UnityEngine.UIElements.Button>("Visit chest")==null)
                        throw new Exception("Private chest actions");
                    Shot("PrivateDemolition");
                    return ProofAction.Hold;
                case 532:
                    if(town.Demolish(1)) throw new Exception("Private goods lost");
                    Back();
                    SyncDialog();
                    var cottage=town.Sites[1];
                    cottage.Floor[cottage.Chests[0].Cell]=Furnishing.Store;
                    Open(Panel.Remove);
                    Shot("Demolition");
                    return ProofAction.Hold;
                case 533:
                    if(!town.Demolish(1)) throw new Exception("Public goods blocked");
                    Map();
                    Deselect();
                    for(int i=0;i<800 && town.Dismantling[0].Stage>2;i++) town.Tick(.05f);
                    Advance(.1f);
                    FrameWorkshop(-5,0,2.7f);
                    if(!world.transform.Find("Dismantling") || town.Dismantling[0].Stage!=2 ||
                       !Save() || saved.Town.Dismantling.Count!=1) throw new Exception("Clearance checkpoint");
                    Shot("Dismantle");
                    return ProofAction.Hold;
                case 534:
                    StartValley(saved);
                    for(int i=0;i<500 && town.Dismantling.Count>0;i++) town.Tick(.05f);
                    Advance(.25f);
                    FrameWorkshop(-5,1,2.3f);
                    Pick(world.View.WorldToScreenPoint(world.Ground(-5,1)));
                    if(!world.transform.Find("Salvage") || !salvageGate.HasValue || !Save() ||
                        saved.Town.SalvagePiles.Count!=1) throw new Exception("Gate checkpoint");
                    toast="";
                    Shot("Salvage");
                    return ProofAction.Hold;
                case 535:
                    var stack=town.PickableSalvage(-5,1);
                    WalkToSalvage(stack);
                    Advance(8);
                    if(!Personal || !town.PackSalvage(stack) || town.PackSalvage(stack))
                        throw new Exception("Runa gate recovery");
                    StartValley(saved);
                    Advance(30);
                    if(town.SalvagePiles.Count!=0 || town.Available(Good.Log)!=3 ||
                        town.Available(Good.Plank)!=beforeCottagePlanks)
                        throw new Exception($"Salvage delivery: {town.Available(Good.Log)} logs, {town.Available(Good.Plank)} of {beforeCottagePlanks} planks");
                    Debug.Log($"VALLEY demolition restored {beforeCottagePlanks} planks and returned 3 stored logs");
                    Debug.Log("VALLEY staffed clearance, gate and delivery passed");
                    return ProofAction.Hold;
                case 536:
                    return ProofAction.Hold;
                case 537:
                    chosenValley=Valley.Meadow;
                    difficulty=Difficulty.Easy;
                    BeginVillageProof();
                    town.Trees.Clear();
                    SeedStudy(Study.Handcarts);
                    if(!town.Place(Kind.Woodcutter,-7,4) || !town.Place(Kind.HaulingPost,0,-5))
                        throw new Exception("Hauling sites");
                    town.Sites[1].Complete=town.Sites[2].Complete=true;
                    town.Sites[2].SupplyHall=true;
                    town.Sites[1].Stores[(int)Good.Log]=3;
                    if(!town.AssignHauler(1,2) || town.AssignHauler(1,town.Adventurer))
                        throw new Exception("Hauler appointment");
                    for(int n=0;n<600 && !town.Workers[2].CartLog;n++) town.Tick(.05f);
                    if(!town.Workers[2].CartLog || !town.AssignHauler(1,3) || !Save())
                        throw new Exception("Replace loaded hauler");
                    StartValley(saved);
                    if(town.TripCarrier(1)!=town.Workers[2] || town.HaulerAt(1)!=town.Workers[3])
                        throw new Exception("Hauling restore");
                    SelectSite(1,true);
                    crewSlot=1;
                    toast="";
                    Shot("HaulerChange");
                    return ProofAction.Hold;
                case 538:
                    for(int n=0;n<600 && town.Available(Good.Log)<2;n++) town.Tick(.05f);
                    if(town.Available(Good.Log)!=2 || town.Workers[3].Task!=Work.FetchHall || town.Sites[1].Logs!=1)
                        throw new Exception("Single cart delivery");
                    SelectSite(2,true);
                    FrameWorkshop(0,-5,3.2f);
                    crewSlot=1;
                    Shot("HaulerPost");
                    return ProofAction.Hold;
                case 539:
                    if(!town.AutomaticHauler(1)) throw new Exception("Automatic crew");
                    town.Suspend(2);
                    Advance(15);
                    if(town.Available(Good.Log)!=2 || town.Sites[1].Logs!=1 || town.TripCarrier(1)!=null ||
                        !town.ValidHauling() || town.HaulerAt(1)?.HaulSlot!=0) throw new Exception("Paused post");
                    Debug.Log("VALLEY named hauling, saved handoff and suspension passed");
                    return ProofAction.Hold;
                case 540:
                    return ProofAction.Hold;
                case 541:
                    chosenValley=Valley.Meadow;
                    difficulty=Difficulty.Easy;
                    BeginVillageProof();
                    town.Trees.Clear();
                    if(!town.Place(Kind.Windmill,5,-4) || !town.Place(Kind.Bakery,-4,-1))
                        throw new Exception("Bread workshops");
                    town.Sites[1].Complete=town.Sites[2].Complete=true;
                    town.SetStock(Good.Grain,1);
                    town.SetStock(Good.Flour,0);
                    town.SetStock(Good.Bread,4);
                    if(!town.AssignHut(1,2) || !town.AssignHut(2,3)) throw new Exception("Bread staffing");
                    for(int n=0;n<600 && town.Workers[2].Task!=Work.Processing;n++) town.Tick(.05f);
                    if(town.Workers[2].Task!=Work.Processing) throw new Exception("Miller on shift");
                    SelectSite(1,true);
                    FrameWorkshop(5,-4,3.2f);
                    staffingWorkshop=true;
                    toast="";
                    Shot("MillerStaff");
                    return ProofAction.Hold;
                case 542:
                    for(int n=0;n<600 && town.Workers[3].Task!=Work.Processing;n++) town.Tick(.05f);
                    if(town.Workers[3].Task!=Work.Processing || !town.AssignHut(2,4) || !Save())
                        throw new Exception("Save oven handoff");
                    StartValley(saved);
                    if(town.HutWorker(town.Sites[2])!=town.Workers[4] || town.Workers[3].Product!=Good.Bread)
                        throw new Exception("Restore oven handoff");
                    SelectSite(2,true);
                    FrameWorkshop(-4,-1,3.2f);
                    staffingWorkshop=true;
                    toast="";
                    Shot("BakerStaff");
                    return ProofAction.Hold;
                case 543:
                    Advance(24);
                    if(town.Available(Good.Bread)!=6 || !town.AutomaticWorkshop(2))
                        throw new Exception("One batch delivered");
                    staffingWorkshop=false;
                    Shot("BakeryControls");
                    return ProofAction.Hold;
                case 544:
                    return ProofAction.Hold;
                case 545:
                    chosenValley=Valley.Meadow;
                    difficulty=Difficulty.Easy;
                    BeginVillageProof();
                    town.Trees.Clear();
                    SeedStudy(Study.Handcarts);
                    if(!town.Place(Kind.Farm,0,-5) || !town.Place(Kind.Windmill,5,-4) ||
                        !town.Place(Kind.Bakery,-4,-1) || !town.Place(Kind.HaulingPost,-7,4))
                        throw new Exception("Bread route yards");
                    foreach(var workplace in town.Sites) workplace.Complete=true;
                    town.PlanGrain(1);
                    town.Sites[1].Field[0].Tilled=true;
                    town.Sites[1].Beds[0]=Site.Ripe;
                    town.GrainSeeds=0;
                    town.SetStock(Good.Grain,0);
                    town.SetStock(Good.Flour,0);
                    town.SetStock(Good.Bread,0);
                    if(!town.AssignHauler(1,6)) throw new Exception("Post staffing");
                    for(int n=0;n<600 && town.Workers[6].Task!=Work.FetchFood;n++) town.Tick(.05f);
                    if(town.Workers[6].Task!=Work.FetchFood || !Save()) throw new Exception("Save farmhouse pickup");
                    StartValley(saved);
                    SelectSite(1,true);
                    FrameWorkshop(0,-5,3.2f);
                    toast="";
                    Shot("FarmPickup");
                    return ProofAction.Hold;
                case 546:
                    for(int n=0;n<600 && town.Workers[6].Task!=Work.DeliverFood;n++) town.Tick(.05f);
                    if(town.Workers[6].SiteIndex!=2 || town.Workers[6].Cargo!=Good.Grain || !Save())
                        throw new Exception("Save loaded grain");
                    StartValley(saved);
                    town.Suspend(1);
                    SelectSite(2,true);
                    FrameWorkshop(5,-4,3.2f);
                    toast="";
                    Shot("MillDelivery");
                    return ProofAction.Hold;
                case 547:
                    for(int n=0;n<1000 && town.Sites[3].Stores[(int)Good.Flour]==0;n++) town.Tick(.05f);
                    if(town.Sites[3].Stores[(int)Good.Flour]!=1 || town.GrainSeeds!=1 || !Save())
                        throw new Exception("Bakery flour handoff");
                    StartValley(saved);
                    SelectSite(3,true);
                    FrameWorkshop(-4,-1,3.2f);
                    toast="";
                    Shot("OvenDelivery");
                    return ProofAction.Hold;
                case 548:
                    for(int n=0;n<1000 && town.Available(Good.Bread)<2;n++) town.Tick(.05f);
                    if(town.Available(Good.Bread)!=2 || town.Available(Good.Flour)!=0 || town.Available(Good.Grain)!=0)
                        throw new Exception("Two public loaves");
                    town.DayTick=Town.SupperTick-1;
                    town.Tick(.05f);
                    if(town.PackedSupper || town.Available(Good.Bread)!=2 || town.Today.Supper!=0)
                        throw new Exception("Packed supper must spare both loaves");
                    town.DayTick=Town.DaySeconds*20-1;
                    town.Tick(.05f);
                    town.DayTick=Town.SupperTick-1;
                    town.Tick(.05f);
                    if(town.Today.Supper!=2 || town.Available(Good.Bread)!=0) throw new Exception("Supper delivery");
                    Debug.Log("VALLEY one harvest fed supper");
                    return ProofAction.Hold;
                case 549:
                    return ProofAction.Hold;
                case 550:
                    chosenValley=Valley.Meadow;
                    difficulty=Difficulty.Easy;
                    BeginVillageProof();
                    town.Trees.Clear();
                    town.GrainSeeds=0;
                    PlaceMode(Kind.Farm);
                    Pick(world.View.WorldToScreenPoint(world.Ground(0,-5)));
                    ConfirmTool();
                    Advance(40);
                    if(!town.Sites[1].Complete || town.Sites[1].Extended) throw new Exception("Standalone barn");
                    SelectSite(1,true);
                    ExecuteMap(MapCommand.Fields,0);
                    ExecuteMap(MapCommand.Barley,0);
                    PaintLine(new Vector2Int(-2,-6),new Vector2Int(-2,-2));
                    foreach(var (px,pz) in new[]{(-1,-2),(0,-2),(1,-2),(1,-2),(1,-2)})
                        Pick(world.View.WorldToScreenPoint(world.Ground(px,pz)));
                    if(fieldIssue!=null || painted.Count!=8 || town.Sites[1].Extended)
                        throw new Exception($"Field preview {painted.Count} {fieldIssue}");
                    toast="";
                    fieldPreviewReady=false;
                    return ProofAction.Hold;
                case 551:
                    if(!fieldPreviewReady)
                    {
                        fieldPreviewReady=true;
                        Shot("FieldPlan");
                        frame--;
                        return ProofAction.Hold;
                    }
                    ConfirmTool();
                    if(town.Sites[1].Field[0].Crop!=Crop.Barley || town.Sites[1].Field[0].Tilled || town.Sites[1].Beds.Length!=8 || !town.SetPlanting(1,Planting.Once) ||
                        !town.AssignHut(1,2) || !town.AssignHut(1,3,true)) throw new Exception("Marked field");

                    town.Sites[1].SowFirst=true;
                    town.GrainSeeds=8;
                    editingField=true;
                    return ProofAction.Hold;
                case 552:
                    world.Refresh(0);
                    Shot("FieldOrders");
                    return ProofAction.Hold;
                case 553:
                    editingField=false;
                    for(int n=0;n<1500;n++)
                    {
                        town.Tick(.05f);
                        var farmer=town.Workers[2];
                        if(town.Sites[1].Field[1].Tilled && farmer.Task==Work.Till && farmer.Timer<25) break;
                    }
                    if(town.Workers[2].Task!=Work.Till || !town.Sites[1].Field[1].Tilled || town.Sites[1].Field[7].Tilled || !Save()) throw new Exception("Partial till");
                    StartValley(saved);
                    FrameField(town.Sites[1]);
                    world.CheckFurrows(1);
                    toast="";
                    Shot("Tilling");
                    return ProofAction.Hold;
                case 554:
                    for(int n=0;n<4000 && town.Sites[1].Beds[7]==0;n++) town.Tick(.05f);
                    if(town.Sites[1].Beds[7]==0 || !Save()) throw new Exception("Staggered barley");
                    StartValley(saved);
                    SelectSite(1,false);
                    FrameField(town.Sites[1]);
                    world.CheckFurrows(1);
                    toast="";
                    Shot("VillageBarley");
                    return ProofAction.Hold;
                case 555:
                    for(int n=0;n<2000 && town.Workers[3].Task!=Work.CarrySheaf;n++) town.Tick(.05f);
                    if(town.Workers[3].Task!=Work.CarrySheaf || !Save()) throw new Exception("Carry sheaf");
                    StartValley(saved);
                    if(town.Workers[3].Cargo!=Good.Grain || town.Sites[1].Policy!=Planting.Once)
                        throw new Exception("Restore field delivery");
                    SelectSite(1,false);
                    FrameField(town.Sites[1]);
                    world.CheckFurrows(1);
                    toast="";
                    Shot("FieldHarvest");
                    return ProofAction.Hold;
                case 556:
                    for(int n=0;n<5000 && town.Available(Good.Grain)<8;n++) town.Tick(.05f);
                    world.CheckFurrows(1);
                    if(town.Available(Good.Grain)!=8 || town.GrainSeeds!=8 || !town.ClearField(1))
                        throw new Exception("Finish field round and release");
                    Debug.Log("VALLEY one round delivered eight harvests and returned eight seeds");
                    return ProofAction.Hold;

            }
            return ProofAction.Advance;
        }
    }
}
#endif
