#if VALLEY_PROOF
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        ProofAction CheckTrailFamily(int step)
        {
            hints=false;
            if(step<=4) return CheckVillageStart(step,true);
            if(step>=11 && step<=19)
            {
                var action=CheckTravellingFamily(step-7);
                if(step<=16 ? town.Cousins!=CartVisit.AtSquare || town.WaitingFace!=town.TrailLead ||
                    town.ApprenticeFace!=town.TrailJunior :
                    town.Cousins!=CartVisit.Settled || town.Workers[6].Face!=town.TrailLead ||
                    town.Workers[7].Face!=town.TrailJunior) throw new Exception("Lost the orchard cousins at "+step);
                return action;
            }
            void Orchard()
            {
                GuestAction("Journal");
                GuestAction("River lamp");
                GuestAction("Explore rumours");
                for(int i=0;i<town.LeadCount && CurrentClue.Kind!=Secret.Orchard;i++) GuestAction("›");
                if(CurrentClue.Kind!=Secret.Orchard) throw new Exception("Find orchard");
            }
            switch(step)
            {
                case 5:
                    Orchard();
                    GuestAction("Follow the rumour");
                    for(int i=0;i<2400 && town.HasTarget;i++) Advance(.05f);
                    if(!town.AtSecret(Secret.Orchard) || town.AppleSeedling || town.Cousins!=CartVisit.Unmet)
                        throw new Exception("Walk without repairing");
                    world.Focus(CurrentClue.X,CurrentClue.Z);
                    world.Size=zoom=narrow ? 4.7f : 3.2f;
                    world.Refresh(0,true);
                    toast="";
                    Shot("Orchard");
                    break;
                case 6:
                    Pick(world.SecretPixel(CurrentClue));
                    GuestAction("Take apple seedling");
                    if(!town.AppleSeedling || town.Workers[town.Player].Count(Good.Log)!=1) throw new Exception("Seedling only");
                    Shot("BrokenCart");
                    break;
                case 7:
                    GuestAction("Leave for later");
                    if(town.Cousins!=CartVisit.Unmet || town.Workers[town.Player].Count(Good.Log)!=1)
                        throw new Exception("Leave for later");
                    Pick(world.SecretPixel(CurrentClue));
                    var pair=town.OrchardPair;
                    GuestAction("Give 1 log from pack");
                    if(town.Cousins!=CartVisit.OnRoad || town.OrchardPair!=pair || town.RepairCart() ||
                        town.Workers[town.Player].Count(Good.Log)!=0 || saved.Town.Cousins!=CartVisit.OnRoad)
                        throw new Exception("One repair");
                    Shot("Road");
                    break;
                case 8:
                    StartValley(saved);
                    if(town.Cousins!=CartVisit.OnRoad || town.VisitorWaiting || town.Villagers!=6)
                        throw new Exception("Restore before arrival");
                    ExecuteMap(MapCommand.Role,0);
                    if(Personal || !Save()) throw new Exception("Pass to the planner");
                    break;
                case 9:
                    StartValley(saved);
                    if(Personal || town.Cousins!=CartVisit.OnRoad || town.Day!=1) throw new Exception("Restore as planner");
                    break;
                case 10:
                    world.RotateMap(-world.Yaw);
                    break;
                case 20:
                    ExecuteMap(MapCommand.Role,0);
                    Orchard();
                    if(town.Cousins!=CartVisit.Settled || town.RepairCart() || town.Villagers!=8)
                        throw new Exception("Remember the welcome");
                    Shot("Remembered");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckMarket(int step)
        {
            bool solo=step<=5;
            string suffix=solo ? "Road" : "Square";
            switch((step-1)%5)
            {
                case 0:
                    var start=solo ? Town.NewJourney(9) : Town.InhabitedVillage(9,Difficulty.Normal,true);
                    start.Tick(2*Town.DaySeconds-start.DayTick*.05f+39);
                    if(!solo && !start.TakeControl(start.Player)) throw new Exception("Market guide");
                    start.Workers[start.Player].Add(Good.Log,4);
                    StartValley(null,start);
                    Advance(1.1f);
                    if(!town.MarketOpen || heardMarket!=3) throw new Exception("Arrival");
                    Shot("Arrival"+suffix);
                    break;
                case 1:
                    // On market morning Runa can still be carrying a shore catch to the hall.
                    for(int i=0;i<800 && town.Workers[town.Player].Catch;i++) Advance(.05f);
                    if(!town.CanArrangePack) throw new Exception("Market walk still busy");
                    if(solo) GuestAction("Journal");
                    else ShowInnPage(InnPage.Journal);
                    GuestAction("Cart in town");
                    Shot("Stock"+suffix);
                    break;
                case 2:
                    if(town.AtMarket) Map();
                    else GuestAction("Walk to the cart");
                    for(int i=0;i<1200 && town.HasTarget;i++) Advance(.05f);
                    if(!town.AtMarket) throw new Exception("Find cart "+suffix);
                    Advance(5);
                    FrameWorkshop(town.MarketX,town.MarketZ+.5f,narrow ? 4.7f : 3.2f);
                    toast="";
                    Shot("Cart"+suffix);
                    break;
                case 3:
                    Pick(world.MarketPixel);
                    GuestAction("2 boards · 1 log");
                    if(!town.Sold(0) || !Save()) throw new Exception("Barter");
                    Shot("Sale"+suffix);
                    break;
                case 4:
                    StartValley(saved);
                    if(!town.Sold(0) || town.Barter(3,0)) throw new Exception("Restock too soon");
                    Advance(121);
                    if(town.MarketOpen) throw new Exception("Depart");
                    Shot("Gone"+suffix);
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckSevenPlaces(int step)
        {
            if(step==1) StartValley(null,Town.NewJourney(9));
            if(step<=14)
            {
                var place=town.Lead((step-1)/2);
                if(step%2==1)
                {
                    if(panel==Panel.Room) GuestAction("Close");
                    ReadRumour((step-1)/2);
                    FollowLead();
                    for(int i=0;i<2400 && town.HasTarget;i++) Advance(.05f);
                    if(!town.AtSecret(place.Kind)) throw new Exception("Reach "+place.Kind);
                    world.Focus(place.X,place.Z);
                    world.Size=zoom=narrow ? 4.7f : 3.2f;
                    world.Refresh(0,true);
                    toast="";
                    Shot("Visit"+place.Kind);
                }
                else
                {
                    Pick(world.SecretPixel(place));
                    if(panel!=Panel.Rumour || CurrentClue.Kind!=place.Kind) throw new Exception("Inspect "+place.Kind);
                    switch(place.Kind)
                    {
                        case Secret.Cabin:
                            GuestAction("Visit cabin");
                            GuestAction("Talk to Liv");
                            Shot("Liv");
                            break;
                        case Secret.Chest:
                            FinishFind(Secret.Chest);
                            ReadRumour((step-1)/2);
                            GuestAction("Salvage hammer");
                            Shot("Hammer");
                            break;
                        case Secret.Falls: GuestAction("Take silver fly"); Shot("Fly"); break;
                        case Secret.Orchard: GuestAction("Take apple seedling"); Shot("Seedling"); break;
                        case Secret.Lookout: GuestAction("Survey the valley"); Shot("Lookout"); break;
                        case Secret.Rune: GuestAction("Reveal land beyond"); break;
                        default: Back(); break;
                    }
                }
            }
            else if(step==15)
            {
                if(!town.ToolSalvaged || !town.AppleSeedling || !town.SilverFly || !town.LookoutSurveyed || !Save())
                    throw new Exception("Keep trail rewards");
                StartValley(saved);
                CheckDock();
                Shot("TrailReturn");
            }
            else
            {
                var village=Town.InhabitedVillage(9,Difficulty.Normal,true);
                if(!village.TakeControl(village.Player)) throw new Exception("Guide Runa");
                StartValley(null,village);
                ScoutSecret(Secret.Orchard);
            }
            return ProofAction.Hold;
        }

        ProofAction CheckSoloTrails(int step)
        {
            if(step<=2) return CheckMeadow(step);
            switch(step)
            {
                case 3:
                    GuestAction("Journal");
                    Shot("Trails");
                    break;
                case 4:
                    GuestAction("River lamp"); GuestAction("Explore rumours");
                    for(int i=0;i<town.LeadCount && CurrentClue.Kind!=Secret.Ruins;i++) GuestAction("›");
                    if(CurrentClue.Kind!=Secret.Ruins) throw new Exception("Find arch");
                    Shot("BrokenArch");
                    break;
                case 5:
                    GuestAction("Follow the rumour");
                    for(int i=0;i<2400 && town.HasTarget;i++) Advance(.05f);
                    if(!town.AtSecret(Secret.Ruins) || town.Cave.Active) throw new Exception("Approach without fighting");
                    world.Focus(CurrentClue.X,CurrentClue.Z);
                    world.Size=zoom=narrow ? 4.7f : 3.2f;
                    world.Refresh(0,true);
                    Shot("AtArch");
                    break;
                case 6:
                    Pick(world.SecretPixel(CurrentClue));
                    if(panel!=Panel.Rumour) throw new Exception("Inspect known arch");
                    Shot("Invitation");
                    break;
                case 7:
                    GuestAction("Enter gem mine");
                    if(!town.Cave.Active || !Save()) throw new Exception("Save solo cave");
                    Shot("Descent");
                    break;
                case 8:
                    StartValley(saved);
                    if(panel!=Panel.Cave || !paused || !town.Cave.Active) throw new Exception("Resume in safety");
                    Shot("Restored");
                    break;
                case 9:
                    GuestAction("Resume");
                    Advance(24);
                    GuestAction("Return home");
                    if(town.Cave.Active || !town.SeekingHome || town.Timber!=1 || !Save()) throw new Exception("Return with pack");
                    Shot("MeadowReturn");
                    break;
                case 10:
                    StartValley(saved);
                    CheckDock();
                    GuestAction("Journal");
                    GuestAction("River lamp"); GuestAction("Explore rumours");
                    for(int i=0;i<town.LeadCount && CurrentClue.Kind!=Secret.Cabin;i++) GuestAction("›");
                    GuestAction(town.Known(CurrentClue.X,CurrentClue.Z) ? "Walk there" : "Follow the rumour");
                    for(int i=0;i<2400 && town.HasTarget;i++) Advance(.05f);
                    if(!town.AtSecret(Secret.Cabin)) throw new Exception("Walk to cabin");
                    break;
                case 11:
                    GuestAction("Journal");
                    GuestAction("River lamp"); GuestAction("Explore rumours");
                    for(int i=0;i<town.LeadCount && CurrentClue.Kind!=Secret.Cabin;i++) GuestAction("›");
                    GuestAction("Visit cabin");
                    if(panel!=Panel.Room || visit.Ruin!=town) throw new Exception("Visit the hunter");
                    Shot("LostCabin");
                    break;
                case 12:
                    GuestAction("Close");
                    CheckDock();
                    break;
            }
            return ProofAction.Hold;
        }

        void StartWalkingProof()
        {
            var meadow=Town.RiverMeadow(9,Difficulty.Easy,true,false);
            if(!meadow.TakeControl(meadow.Player)) throw new Exception("Guide Runa in the meadow");
            StartValley(null,meadow);
            if(!MeadowControls) throw new Exception("Expected field kit");
        }

        Vector2 doorStick;
        Rect doorArea;
        ProofAction CheckChestScale(int step)
        {
            if(step<=9) return CheckCabinLife(step);
            switch(step)
            {
                case 10:
                    GuestAction("Private chest");
                    if(selectedFurniture!=79 || world.View.enabled) throw new Exception("Select cabin chest at the gate");
                    Shot("CabinChest");
                    break;
                case 11:
                    GuestAction("Open chest");
                    var w=town.Workers[town.Player];
                    int log=Array.FindIndex(w.Slots,s=>s.Good==Good.Log);
                    if(panel!=Panel.Chest || visit.Shared || visit.ChestSlots.Length!=Town.PackSize ||
                        !town.TransferChest(true,log,false,visit) || !town.TransferChest(false,0,false,visit))
                        throw new Exception("Cabin chest exchange");
                    Shot("PrivateExchange");
                    break;
                case 12:
                    Back();
                    Back();
                    chosenValley=Valley.Meadow;
                    difficulty=Difficulty.Easy;
                    StartGuidedProof();
                    ScoutSecret(Secret.Chest);
                    break;
                case 13:
                    var prize=town.SecretAt(Secret.Chest);
                    world.Focus(prize.X,prize.Z);
                    world.Size=zoom=Mathf.Max(1.7f,1.02f/Aspect);
                    world.Refresh(0,true);
                    Shot("Cache");
                    break;
                case 14:
                    FinishFind(Secret.Chest);
                    if(!town.TreasureTaken) throw new Exception("Open cache");
                    Shot("EmptyCache");
                    break;
                case 15:
                    StartValley(null,Town.InhabitedVillage(9,Difficulty.Normal,true));
                    WalkIntoCave();
                    var cave=town.Cave;
                    var vein=cave.Floor.Deposits[0];
                    MinePosition(vein.x+1,vein.z);
                    Shot("QuartzSeam");
                    break;
                case 16:
                    GuestAction("Mine quartz");
                    Advance(4);
                    if(!town.Cave.Found(0)) throw new Exception("First quartz");
                    Shot("QuartzFound");
                    break;
                case 17:
                    StartSettlementProof();
                    EnterRoom(town.Sites[0]);
                    RoomTap(world.ChestLidPixel(visit.House.StoreCell));
                    if(selectedFurniture!=visit.House.StoreCell) throw new Exception("Select public lid");
                    Shot("SharedChest");
                    break;
                case 18: case 19:
                    steering=step==18;
                    if(steering) Steer(Vector2.right*60);
                    else stickInput=Vector2.zero;
                    RefreshScreen();
                    if(!WalkingHud || steering && thumb.x!=36) throw new Exception("Anchor room joystick");
                    Shot(steering ? "RoomDrag" : "RoomRelease");
                    break;
                case 20:
                    Back();
                    if(!world.View.enabled || visit!=null) throw new Exception("Leave hall after steering");
                    BeginVillageProof();
                    SelectSite(0,true);
                    ExecuteMap(MapCommand.Inside,0);
                    if(panel!=Panel.Room || !villageRoom || visit.House!=town.Sites[0])
                        throw new Exception("Visit the village hall from its inspector");
                    Shot("Council");
                    break;
                case 21: case 22: case 23: case 24:
                    world.TurnRoom(1);
                    AdvanceRoom(0);
                    for(int cell=0;cell<visit.Cells;cell++)
                    {
                        if(visit.ItemAt(cell)!=Furnishing.Store) continue;
                        for(int edge=-1;edge<=1;edge++)
                            if(world.FurnitureCell(visit,world.ChestLidPixel(cell,edge*.34f))!=cell)
                                throw new Exception($"Hall chest {cell} lost lid edge {edge} at turn {step-20}");
                    }
                    Shot("Council"+(step-20));
                    break;
                case 25:
                    world.RotateRoom(32);
                    AdvanceRoom(0);
                    Shot("Oblique");
                    break;
                case 26:
                    Back();
                    if(!world.View.enabled || visit!=null) throw new Exception("Restore village after room rotation");
                    Shot("Outside");
                    break;
                case 27:
                    StartSettlementProof();
                    var walker=town.Workers[town.Controlled];
                    Advance(.05f);
                    stickInput=Vector2.right;
                    Advance(.05f);
                    if(panel!=Panel.Map) throw new Exception("Passing the hall opened it");
                    walker.X=town.HomeX;
                    walker.Z=town.HomeZ+1;
                    walker.OffsetX=walker.OffsetZ=0;
                    stickOrigin=StickCentre;
                    steering=true;
                    for(int i=0;i<80 && panel==Panel.Map;i++)
                    {
                        stickInput=Vector2.down;
                        Advance(.05f);
                    }
                    if(panel!=Panel.Map) throw new Exception("Movement entered the hall");
                    steering=false;
                    GuestAction("Enter Village hall");
                    if(!WalkingHud || visit.Feet!=visit.Door) throw new Exception("Explicit hall entry");
                    Shot("WalkIn");
                    break;
                case 28:
                    stickInput=Vector2.up;
                    Advance(.2f);
                    if(visit.Feet==visit.Door) throw new Exception("Continue into hall");
                    AdvanceRoom(1);
                    world.RotateRoom(180);
                    AdvanceRoom(0);
                    steering=true;
                    stickInput=Vector2.down;
                    Advance(.2f);
                    AdvanceRoom(1);
                    stickInput=Vector2.down;
                    Advance(.05f);
                    if(!WalkingHud || visit.Feet!=visit.Door) throw new Exception("Movement left the hall");
                    steering=false;
                    RoomTap(world.RoomPixel(visit.Door));
                    if(!WalkingHud) throw new Exception("Floor tap left the hall");
                    GuestAction("Exit");
                    if(panel!=Panel.Map || visit!=null || !world.View.enabled) throw new Exception("Explicit hall exit");
                    Shot("WalkOut");
                    break;
                case 29:
                    StartSettlementProof();
                    town.Take(Good.Log,town.Available(Good.Log));
                    EnterRoom(town.Sites[0]);
                    GuestAction("Logs");
                    if(!usingRack || town.CanTransfer(Good.Log,true,visit)) throw new Exception("Empty hall rack");
                    AdvanceRoom(0);
                    world.CheckHallLogs(0);
                    Shot("EmptyRacks");
                    break;
                case 30:
                    var firstPack=town.Workers[town.Controlled];
                    if(!firstPack.Add(Good.Log)) throw new Exception("First log in pack");
                    GuestAction("Store log");
                    AdvanceRoom(0);
                    world.CheckHallLogs(1);
                    Shot("FirstLog");
                    break;
                case 31:
                    GuestAction("Done");
                    Back();
                    var pack=town.Workers[town.Controlled];
                    for(int i=1;i<16;i++)
                        if(!pack.Add(Good.Log) || !town.Transfer(Good.Log,false))
                            throw new Exception("Supply hall from outside");
                    EnterRoom(town.Sites[0]);
                    RoomTap(world.HallRackPixel(0));
                    AdvanceRoom(0);
                    world.CheckHallLogs(16);
                    if(!usingRack || town.Available(Good.Log)!=16) throw new Exception("Inspect left log rack");
                    GuestAction("Take log");
                    if(town.Available(Good.Log)!=15 || pack.Count(Good.Log)!=1) throw new Exception("Take shared log");
                    AdvanceRoom(0);
                    world.CheckHallLogs(15);
                    Shot("HallLogs");
                    break;
                case 32:
                    GuestAction("Done");
                    RoomTap(world.HallRackPixel(1));
                    if(!usingRack) throw new Exception("Inspect right log rack");
                    GuestAction("Store log");
                    if(town.Available(Good.Log)!=16) throw new Exception("Return shared log");
                    world.TurnRoom(1);
                    AdvanceRoom(0);
                    world.CheckHallLogs(16);
                    Shot("StockedHall");
                    break;
                case 33:
                    GuestAction("Done");
                    Back();
                    StartSettlementProof();
                    world.Size=zoom=PersonalZoom;
                    Advance(.1f);
                    Shot("ThresholdOutside");
                    break;
                case 34:
                    EnterRoom(town.Sites[0]);
                    if(Vector2.Distance(world.RoomPixel(visit.Door),world.VisitorPixel)>2 ||
                       Mathf.Abs(world.RoomViewSize-PersonalZoom)>.001f)
                        throw new Exception("Arrive inside at walking zoom");
                    Shot("ThresholdInside");
                    break;
                case 35:
                    Magnify(.5f);
                    Advance(.2f,1);
                    if(Mathf.Abs(world.RoomViewSize-2*PersonalZoom)>.001f)
                        throw new Exception("Zoom out in hall");
                    Shot("ThresholdWide");
                    break;
                case 36:
                    stickInput=Vector2.down;
                    Advance(.05f);
                    if(!WalkingHud) throw new Exception("Wide threshold left by movement");
                    GuestAction("Exit");
                    if(panel!=Panel.Map || Mathf.Abs(world.Size-2*PersonalZoom)>.001f)
                        throw new Exception("Keep indoor zoom on exit");
                    Shot("ThresholdExit");
                    break;
                case 37:
                    StartWalkingProof();
                    var hero=town.Workers[town.Controlled];
                    hero.X=town.Sites[0].GateX;
                    hero.Z=town.Sites[0].GateZ;
                    hero.OffsetX=hero.OffsetZ=0;
                    world.Focus(hero.X,hero.Z);
                    world.Size=zoom=PersonalZoom;
                    Advance(.05f);
                    RefreshScreen();
                    doorStick=StickCentre;
                    Shot("Lane");
                    break;
                case 38:
                    steering=true;
                    stickOrigin=StickCentre;
                    thumb=Vector2.up*32;
                    stickInput=Vector2.down;
                    Advance(.05f);
                    RefreshScreen();
                    if(panel!=Panel.Map || StickCentre!=doorStick) throw new Exception("Held stick crossed threshold");
                    steering=false;
                    thumb=Vector2.zero;
                    doorArea=hitLayer.Q<ScreenAction>("Enter Village hall").key.Item1;
                    sampleDoor=true;
                    GuestAction("Enter Village hall");
                    if(panel!=Panel.Map || doorShade==null) throw new Exception("Changed room before black");
                    Shot("Entering");
                    break;
                case >=39 and <=44:
                    StepDoor(.065f);
                    if(step<41 && panel!=Panel.Map || step==41 && (doorOpacity!=1 || !WalkingHud))
                        throw new Exception("Enter must switch at black");
                    RefreshScreen();
                    if(step==44 && (doorShade!=null || hitLayer.Q<ScreenAction>("Exit").key.Item1!=doorArea ||
                        !world.LiveValleyVisible || StickCentre!=doorStick))
                        throw new Exception("Door action moved on entry");
                    Shot("Reveal"+(step-38));
                    break;
                case 45:
                    if(!world.DoorwayScreened || world.HallCornerError>2)
                        throw new Exception($"Open hall, clear the doorway and align the sill ({world.HallCornerError}px)");
                    steering=false;
                    GuestAction("Pack");
                    if(panel!=Panel.Pack) throw new Exception("Open pack indoors");
                    Back();
                    if(!WalkingHud || world.View.enabled) throw new Exception("Return from pack");
                    Shot("Resting");
                    break;
                case 46:
                    GuestAction("Logs");
                    if(!usingRack) throw new Exception("Indoor storage");
                    AdvanceRoom(0);
                    Shot("Storage");
                    break;
                case 47:
                    GuestAction("Done");
                    AdvanceRoom(0);
                    if(Mathf.Abs(world.RoomViewSize-zoom)>.001f) throw new Exception("Restore walking zoom");
                    GuestAction("Exit");
                    RefreshScreen();
                    if(!WalkingHud || doorShade==null) throw new Exception("Exited before black");
                    Shot("Leaving");
                    break;
                case >=48 and <=53:
                    StepDoor(.065f);
                    if(step<50 && !WalkingHud || step==50 && (doorOpacity!=1 || panel!=Panel.Map))
                        throw new Exception("Exit must switch at black");
                    Shot("Restore"+(step-47));
                    break;
                case 54:
                    if(doorShade!=null || panel!=Panel.Map || visit!=null || !world.View.enabled ||
                        world.LiveValleyVisible || world.DoorwayScreened || StickCentre!=doorStick)
                        throw new Exception("Restore shell and controls");
                    bool motion=reduced;
                    reduced=true;
                    EnterRoom(town.Sites[0]);
                    if(doorShade!=null || !WalkingHud) throw new Exception("Reduced motion opens instantly");
                    Back();
                    if(doorShade!=null || panel!=Panel.Map) throw new Exception("Reduced motion closes instantly");
                    reduced=motion;
                    sampleDoor=false;
                    EnterRoom(town.Sites[0]);
                    GuestAction("Journal");
                    if(panel!=Panel.Lantern) throw new Exception("Indoor journal");
                    town.Mill=MillStage.Repaired;
                    town.ReadLetter(Letter.Nils);
                    var roomBeforeJournal=visit;
                    GuestAction("Archive");
                    GuestAction("Close journal");
                    if(!WalkingHud || visit!=roomBeforeJournal || !journalVisible) throw new Exception("Return from journal");
                    GuestAction("Map");
                    Back();
                    if(!WalkingHud) throw new Exception("Return from map");
                    GuestAction("Choose work");
                    Advance(.05f);
                    if(!choosingWork) throw new Exception("Indoor work choices vanished");
                    Back();
                    if(choosingWork || !WalkingHud) throw new Exception("Dismiss work indoors");
                    GuestAction("Choose work");
                    Advance(.05f);
                    GuestAction("Garden");
                    if(panel!=Panel.Map || visit!=null || !town.Independent || town.Focus!=ResidentFocus.Garden)
                        throw new Exception("Start garden work outside");
                    EnterRoom(town.Sites[0]);
                    GuestAction("Gather");
                    if(trailPage!=TrailPage.Gather) throw new Exception("Indoor gathering menu");
                    GuestAction("Back");
                    GuestAction("Back");
                    if(!WalkingHud || ActionMenu) throw new Exception("Dismiss actions indoors");
                    GuestAction("Actions");
                    GuestAction("People");
                    GuestAction("Close");
                    if(!WalkingHud || ActionMenu) throw new Exception("Leave people indoors");
                    GuestAction("Sky clock");
                    GuestAction("Free time");
                    GuestAction("Done");
                    if(!WalkingHud) throw new Exception("Leave schedule indoors");
                    GuestAction("Actions");
                    GuestAction("Build");
                    if(placing!=Furnishing.Store) throw new Exception("Plan a chest");
                    GuestAction("Cancel");
                    GuestAction("Village view");
                    if(Personal || visit!=null || panel!=Panel.Map || !world.View.enabled)
                        throw new Exception("Leave for village view");
                    Shot("VillageReturn");
                    break;
                case 55:
                    StartWalkingProof();
                    var hall=town.Sites[0];
                    var neighbour=town.Workers[town.Controlled];
                    neighbour.X=hall.X+2;
                    neighbour.Z=hall.Z;
                    neighbour.OffsetX=neighbour.OffsetZ=0;
                    world.Focus(neighbour.X,neighbour.Z);
                    world.Size=zoom=PersonalZoom;
                    Advance(.05f);
                    EnterRoom(hall);
                    world.TurnRoom(1);
                    AdvanceRoom(0);
                    if(world.HallCornerError>2 || Vector2.Distance(world.VisitorPixel,world.RoomPixel(visit.Door))>2)
                        throw new Exception("Side visit moved the hall or missed the door");
                    Shot("SideVisit");
                    break;
                case 56:
                    StartWalkingProof();
                    var visitor=town.Workers[town.Controlled];
                    visitor.X=town.Sites[0].GateX;
                    visitor.Z=town.Sites[0].GateZ;
                    visitor.OffsetX=visitor.OffsetZ=0;
                    world.Focus(visitor.X,visitor.Z);
                    world.Size=zoom=PersonalZoom;
                    Advance(.05f);
                    EnterRoom(town.Sites[0]);
                    if(!visit.Step(visit.Door-visit.Width)) throw new Exception("Step onto hall floor");
                    runningBoot=true;
                    var start=world.IndoorFeet;
                    // Sample before the first short step reaches its cell centre.
                    Advance(.05f*SimulationClock.ClockRate,.05f);
                    world.CheckIndoorStep(start,.05f);
                    if(Mathf.Abs(world.HallFootHeight-.24f)>.001f)
                        throw new Exception($"Stay on boards at {world.HallFootHeight}");
                    Shot("Inside");
                    break;
                case 57:
                    AdvanceRoom(1);
                    if(!world.AtRoomCell(visit.Feet) || Mathf.Abs(world.HallFootHeight-.24f)>.001f)
                        throw new Exception("Meet the raised boards");
                    Shot("Landing");
                    break;
                case 58:
                    if(!visit.Step(visit.Door)) throw new Exception("Return to indoor threshold");
                    AdvanceRoom(1);
                    if(!world.AtRoomCell(visit.Door) || Mathf.Abs(world.HallFootHeight-.24f)>.001f)
                        throw new Exception("Remain inside at the door");
                    // Walk the aisle at 60 Hz with the outdoor boot still set to run.
                    int beside=visit.House.StoreCell+visit.Width*5+1;
                    roomGoal=beside;
                    int frames=0;
                    while((visit.Feet!=beside || !world.AtRoomCell(beside)) && frames++<180)
                        AdvanceFrame(1f/60);
                    if(frames>=180 || frames<90) throw new Exception("Hall aisle walk "+frames);
                    Debug.Log("VALLEY hall aisle frames "+frames);
                    AdvanceRoom(.2f);
                    if(world.FurnitureCell(visit,world.ChestLidPixel(beside-visit.Width-1))!=beside-visit.Width-1)
                        throw new Exception("Reach the raised chest");
                    Shot("BesideChest");
                    break;
                case 59:
                    world.RotateRoom(180);
                    AdvanceRoom(0);
                    Shot("InnerDoor");
                    break;
                case 60:
                    world.RotateRoom(180);
                    roomGoal=visit.Width*8+13;
                    for(int i=0;i<240 && roomGoal>=0;i++) AdvanceRoom(1f/60);
                    if(visit.Feet!=visit.Width*8+13) throw new Exception("Reach the hearth");
                    world.Size=zoom=1.6f;
                    AdvanceRoom(0);
                    Shot("Hearth");
                    break;
                case >=61 and <=84:
                    var priorFire=world.HearthTime;
                    AdvanceFrame(.05f);
                    if(world.HearthTime<=priorFire) throw new Exception("Fire did not advance");
                    world.CheckHearthFrame(true);
                    Shot("Fire"+(step-61).ToString("00"));
                    break;
                case 85:
                    world.RotateRoom(32);
                    AdvanceRoom(0);
                    world.CheckHearthFrame(true);
                    Shot("HearthSide");
                    break;
                case 86:
                    world.RotateRoom(-64);
                    AdvanceRoom(0);
                    world.CheckHearthFrame(true);
                    Shot("HearthFront");
                    break;
                case 87:
                    world.RotateRoom(180);
                    AdvanceRoom(0);
                    world.CheckHearthFrame(false);
                    break;
                case 88:
                    world.RotateRoom(-148);
                    var heldTime=world.HearthTime;
                    world.Refresh(.1f,true);
                    AdvanceRoom(0);
                    world.CheckHearthFrame(true);
                    if(world.HearthTime!=heldTime) throw new Exception("Reduced motion advanced the fire");
                    break;
                case 89:
                    GuestAction("Exit");
                    var outside=town.Workers[town.Controlled];
                    if(outside.FootX!=town.Sites[0].GateX || outside.FootZ!=town.Sites[0].GateZ)
                        throw new Exception("Return from hearth to gate");
                    if(!runningBoot || panel!=Panel.Map) throw new Exception("Restore outdoor pace");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckDiscoveries()
        {
            switch(frame)
            {
                case 450:
                    int seen=town.DiscoveryRevision;
                    FinishFind(Secret.Rune,RuneGift.Sight);
                    if(town.DiscoveryRevision==seen || saved?.Town.Rune!=RuneGift.Sight)
                        throw new Exception("Rune discovery");
                    StartValley(saved);
                    ScoutSecret(Secret.Chest);
                    return ProofAction.Hold;
                case 451:
                    ReadRumour(rumour);
                    var prize=CurrentClue;
                    int inPack=town.Workers[town.Controlled].Count(prize.Loot);
                    FinishFind(Secret.Chest);
                    if(town.Workers[town.Controlled].Count(prize.Loot)!=inPack+prize.Amount || !saved.Town.TreasureTaken)
                        throw new Exception("Outdoor chest");
                    Pick(world.SecretPixel(prize));
                    if(panel!=Panel.Rumour || !town.ClaimedSecret(CurrentClue.Kind)) throw new Exception("Revisit coffer");
                    Back();
                    Shot("EmptyCoffer");
                    return ProofAction.Hold;
                case 452:
                    ScoutSecret(Secret.Cabin);
                    frame=457;
                    return ProofAction.Hold;
                case 458:
                    OpenRoom(town.EnterRuin());
                    if(visit?.Ruin!=town || town.CabinSearched) throw new Exception("Cabin entry");
                    frame=452;
                    Shot("LostCabin");
                    return ProofAction.Hold;
                case 453:
                    FinishFind(Secret.Cabin);
                    Advance(.05f);
                    Shot("CabinFind");
                    return ProofAction.Hold;
                case 454:
                    Back();
                    StartValley(saved);
                    if(!town.CabinSearched || !town.TreasureTaken || town.Rune!=RuneGift.Sight ||
                        !town.AtSecret(Secret.Cabin) || town.SearchSecret(Secret.Cabin,town.EnterRuin()))
                        throw new Exception("Discovery restore");
                    Debug.Log("VALLEY three discoveries, four bearings and single rewards passed");
                    OpenRoom(town.EnterRuin());
                    RecoverLantern();
                    if(town.LanternCount()!=1) throw new Exception("Cabin lantern");
                    Shot("LanternFound");
                    frame=458;
                    return ProofAction.Hold;
                case 459:
                    Back();
                    var finder=town.Workers[town.Controlled];
                    if(!town.SelectSlot(finder.Selected) || town.ScoutRange(finder)!=10 || !Save())
                        throw new Exception("Equip lantern");
                    StartValley(saved);
                    var scout=town.Workers[town.Controlled];
                    if(town.ScoutRange(scout)!=10 || town.TakeLantern(town.EnterRuin()))
                        throw new Exception("Lantern recovery");
                    Open(Panel.Pack);
                    Shot("LanternPack");
                    frame=454;
                    Debug.Log("VALLEY lantern equip and recovery passed");
                    return ProofAction.Hold;
                case 455: return ProofAction.Hold;
                case 456:
                    StartSettlementProof(Valley.Meadow);
                    ScoutSecret(Secret.Cabin);
                    return ProofAction.Hold;
                case 457:
                    difficulty=Difficulty.Easy;
                    BeginRunaProof(false);
                    if(!Save()) throw new Exception("Hero checkpoint");
                    var invalidRole=ValleySave.Parse(JsonUtility.ToJson(saved));
                    invalidRole.Town.Controlled=0;
                    if(ValleySave.Parse(JsonUtility.ToJson(invalidRole))!=null)
                        throw new Exception("Accepted villager control");
                    invalidRole.Town.Controlled=invalidRole.Town.Adventurer;
                    invalidRole.Town.Player=0;
                    if(ValleySave.Parse(JsonUtility.ToJson(invalidRole))!=null)
                        throw new Exception("Accepted villager ownership");
                    StartValley(saved);
                    if(!town.GuidingHero || town.Player!=town.Adventurer || town.Workers.Count!=9)
                        throw new Exception("Hero opening restore");
                    RequestVillage();
                    ShowPost();
                    VisitPost();
                    Advance(28);
                    if(!town.AtPost) throw new Exception("Post walk");
                    FrameWorkshop(town.PostX,Town.PostZ+.12f,2.7f);
                    for(int turnPost=0;turnPost<4;turnPost++)
                    {
                        world.Turn(1);
                        Pick(world.PostPixel);
                        if(panel!=Panel.Post) throw new Exception("Post pick "+turnPost);
                        Back();
                    }
                    toast="";
                    Shot("TradingPost");
                    frame=459;
                    return ProofAction.Hold;
            }
            return ProofAction.Advance;
        }
    }
}
#endif
