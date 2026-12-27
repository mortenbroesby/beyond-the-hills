#if VALLEY_PROOF
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        void TurnFromSettings(string name)
        {
            var origin=panel;
            RefreshScreen();
            if(panel==Panel.Room || MeadowControls)
            {
                var cog=hitLayer.Q<ScreenAction>("Settings");
                if(cog==null || cog.key.Item1.width!=cog.key.Item1.height || cog.key.Item1.width<44)
                    throw new Exception("Expected a square Settings target");
                SubmitButton(cog);
            }
            else
            {
                SubmitButton(screen.Q<Button>("Settings"));
                ConsumeMapCommand();
            }
            RefreshScreen();
            SubmitButton(dialogRoot.Q<Button>(name));
            RefreshScreen();
            if(panel!=origin) throw new Exception("Turn must return to the same view");
        }

        ProofAction CheckWorkMenu(int step)
        {
            void Press(string title)
            {
                RefreshScreen();
                SubmitButton(hitLayer.Q<ScreenAction>(title) ?? throw new Exception("Missing work action "+title));
                RefreshScreen();
            }
            void CheckTurns()
            {
                if(hitLayer.Q<ScreenAction>("TurnKey")!=null) throw new Exception("Floating camera arrows");
                var start=world.View.transform.rotation;
                bool open=choosingWork;
                TurnFromSettings("Rotate left");
                if(Quaternion.Angle(start,world.View.transform.rotation)<89) throw new Exception("Left turn");
                TurnFromSettings("Rotate right");
                if(start!=world.View.transform.rotation || open!=choosingWork) throw new Exception("Right turn or work toggle");
            }
            void Folded()
            {
                RefreshScreen();
                if(choosingWork || hitLayer.Q<ScreenAction>("Choose work")==null ||
                   hitLayer.Q<ScreenAction>("Find seeds")!=null || hitLayer.Q<ScreenAction>("Seeds")!=null ||
                   hitLayer.Q<ScreenAction>("Fish")!=null) throw new Exception("Work shortcuts visible while walking");
            }
            switch(step)
            {
                case 1:
                    chosenValley=Valley.Meadow;
                    difficulty=Difficulty.Normal;
                    BeginRunaProof(false);
                    town.Plots.Add(new Plot {GX=Town.Fine(-3),GZ=Town.Fine(1),Kind=PlotKind.Plant,Crop=Crop.Turnip,Ripe=true,Growth=1});
                    Folded();
                    if(hitLayer.Q<ScreenAction>("Harvest")!=null || town.HasTarget) throw new Exception("Unrequested harvest");
                    CheckTurns();
                    Shot("FreeResident");
                    break;
                case 2:
                    Press("Choose work");
                    if(!choosingWork || town.Independent || town.HasTarget ||
                       hitLayer.Q<ScreenAction>("Find seeds")!=null || hitLayer.Q<ScreenAction>("Seeds")!=null ||
                       hitLayer.Q<ScreenAction>("Sow")!=null || hitLayer.Q<ScreenAction>("Keep fishing")!=null)
                        throw new Exception("Expected only four jobs");
                    CheckTurns();
                    Shot("RunaWork");
                    break;
                case 3:
                    Press("Choose work");
                    Folded();
                    foreach(var focus in new[]{ResidentFocus.Garden,ResidentFocus.Harvest,ResidentFocus.Gather,ResidentFocus.Fish})
                    {
                        Press("Choose work");
                        Press(focus==ResidentFocus.Harvest ? "Auto harvest" : focus.ToString());
                        if(choosingWork || !town.Independent || town.Focus!=focus) throw new Exception("Work focus "+focus);
                        town.Hold();
                        Folded();
                    }
                    break;
                case 4:
                    Press("Choose work");
                    RequestVillage();
                    ExecuteMap(MapCommand.Role,0);
                    Folded();
                    orders=true;
                    Press("Gather");
                    if(gardenTool!=PlotKind.Gather || !gardenCell.HasValue || town.HasTarget)
                        throw new Exception("Wild seed preview");
                    break;
                case 5:
                    Choose(PlotKind.Walk);
                    orders=true;
                    Press("Sow");
                    if(gardenTool!=PlotKind.Plant || town.HasTarget) throw new Exception("Sow preview");
                    Press("Crops");
                    if(!choosingCrop) throw new Exception("Seed picker");
                    break;
                case 6:
                    Choose(PlotKind.Walk);
                    orders=true;
                    Press("Harvest");
                    if(gardenTool!=PlotKind.Harvest || town.HasTarget) throw new Exception("Manual harvest");
                    break;
                case 7:
                    Choose(PlotKind.Walk);
                    orders=true;
                    Press("Fish once  ·  Skill 0/3");
                    if(town.Independent || town.Workers[town.Player].Task!=Work.Fishing)
                        throw new Exception("One cast");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckExplorationAndLessons()
        {
            switch(frame)
            {
                case 356:
                    ClearScene();
                    mapPage=1;
                    Open(Panel.Maps);
                    Shot("MoreValleys");
                    return ProofAction.Hold;
                case 357:
                    chosenValley=Valley.Inlet;
                    Open(Panel.Setup);
                    Back();
                    if(panel!=Panel.Maps || mapPage!=1) throw new Exception("Lost map page");
                    return ProofAction.Hold;
                case 359:
                    mapPage=0;
                    ClearScene();
                    Open(Panel.Maps);
                    Shot("ChooseValley");
                    return ProofAction.Hold;
                case 358: case 360: case 361: case 362:
                    chosenValley=frame==358 ? Valley.Inlet : (Valley)(frame-360);
                    StartGuidedProof();
                    if(!Personal || town.Map!=chosenValley) throw new Exception("Resident map");
                    BeginVillageProof(true);
                    if(Personal || town.Map!=chosenValley || !Save()) throw new Exception("Village map");
                    ClearScene();
                    EnterValley();
                    if(town.Map!=chosenValley || Personal) throw new Exception("Map restore");
                    world.Size=zoom=narrow ? 14 : 9;
                    for(int mapTurn=0;mapTurn<4;mapTurn++)
                    {
                        TurnView(1);
                        foreach(var xy in new[]{new Vector2(4.3f,1.1f),new Vector2(-4.3f,-5.2f),new Vector2(8,0)})
                        {
                            var pixel=world.View.WorldToScreenPoint(world.Ground(xy.x,xy.y));
                            if(Vector2.Distance(world.GroundAt(pixel),xy)>.01f) throw new Exception("Terrain projection "+chosenValley);
                        }
                    }
                    toast="";
                    Shot("Terrain"+chosenValley);
                    return ProofAction.Hold;
                case 363:
                    PlaceMode(Kind.Farm);
                    target=new Vector2Int(5,0);
                    if(town.CanPlace(Kind.Farm,5,0)) throw new Exception("Slope accepted");
                    Shot("SlopePreview");
                    return ProofAction.Hold;
                case 364:
                    RoadMode();
                    RoadPoint(new Vector2Int(6,1));
                    RoadPoint(new Vector2Int(1,1));
                    if(roadPlan.Issue!=null || roadPlan.TripSeconds<=2.25f) throw new Exception("Climb omitted");
                    Shot("UphillRoad");
                    Debug.Log("VALLEY terrain, restore, projection and climbing passed");
                    return ProofAction.Hold;
                case 365:
                    StartSettlementProof();
                    if(!town.FishFromShore()) throw new Exception("Fishing order");
                    Advance(5);
                    var fisher=town.Workers[town.Controlled];
                    if(fisher.Task!=Work.Fishing || fisher.X!=fisher.PickupX || !Save()) throw new Exception("Shore save");
                    world.Size=zoom=narrow ? 3.8f : 2;
                    world.Focus(fisher.X+.4f,fisher.Z);
                    toast="";
                    Shot("Fishing");
                    return ProofAction.Hold;
                case 366:
                    StartValley(saved);
                    Advance(17);
                    if(town.Fish!=1 || !Personal) throw new Exception("Lost catch");
                    TakeCharge(false);
                    SeedStudy(Study.Practice);
                    if(!town.Place(Kind.Fishery,5,4)) throw new Exception("Fisher hut placement");
                    for(int i=0;i<800 && town.Fish<2;i++) Advance(.05f);
                    if(town.Fish<2 || !world.transform.Find("Fishery/Structure")) throw new Exception("Missing fisherman");
                    FrameWorkshop(5,3.5f,3.25f);
                    toast="";
                    Shot("Fisherman");
                    return ProofAction.Hold;
                case 367:
                    StartSettlementProof(Valley.Crown);
                    if(town.MoveTo(-116,83)!="") throw new Exception("Far journey");
                    town.Tick(150);
                    if(!town.Known(-116,83) || !town.BuildRoad(-116,83,-115,83)) throw new Exception("Distant paving");
                    world.Focus(-116,83);
                    world.Refresh(0);
                    if(!Save()) throw new Exception("Distant save");
                    StartValley(saved);
                    world.Refresh(0);
                    var centre=world.GroundAt(new Vector2(Screen.width,Screen.height)*.5f);
                    if(!town.Road(-116,83) || Vector2.Distance(centre,new Vector2(-116,83))>.01f)
                        throw new Exception("Distant centre "+centre);
                    world.VerifyDiscovery();
                    Debug.Log("VALLEY distant restore, fishing and hut passed");
                    toast="";
                    Shot("DistantRidge");
                    return ProofAction.Hold;
                case 368:
                    StartSettlementProof(mode:Difficulty.Normal);
                    if(world.transform.Find("Hall/Personal chest")) throw new Exception("Outdoor camp chest");
                    town.FoundHall();
                    Advance(9);
                    // Isolate bridge work with a spare plank after founding.
                    town.SetStock(Good.Plank,town.Available(Good.Plank)+1);
                    TakeCharge(false);
                    toast="";
                    if(town.Inside(8,0) || world.transform.Find("Bridge")) throw new Exception("Unexpected bridge");
                    Open(Panel.Construct);
                    buildGroup=AllProjects;
                    buildOffset=BuildLimit;
                    Shot("BridgeMenu");
                    return ProofAction.Hold;
                case 369:
                    var catalog=new Rect(0,0,narrow?320:602,BuildHeight);
                    var crossingCard=BuildCard(Array.IndexOf(Projects,(Kind?)null),catalog.width).center;
                    int planksBefore=town.Available(Good.Plank);
                    foreach(var gesture in new[]{GestureType.MouseDown,GestureType.MouseUp})
                        BuildInput(catalog,new ListGesture {type=gesture,mousePosition=crossingCard});
                    if(tool!=Tool.Bridge || town.Available(Good.Plank)!=planksBefore) throw new Exception("Bridge preview");
                    Debug.Log("VALLEY uniform Build cards, drag, scroll, reopen and previews passed");
                    Shot("BridgePlan");
                    return ProofAction.Hold;
                case 370:
                    ConfirmTool();
                    if(town.BridgeBuilder==null) throw new Exception("Bridge not ordered");
                    for(int i=0;i<300 && town.BridgeBuilder.Timer>41;i++) Advance(.05f);
                    if(town.Inside(8,0) || town.BridgeBuilder.Timer>41 || !Save()) throw new Exception("Unattended bridge");
                    toast="";
                    Shot("BridgeWork");
                    return ProofAction.Hold;
                case 371:
                    StartValley(saved);
                    Advance(3);
                    if(!toast.StartsWith("Bridge ready")) throw new Exception("Missing bridge notice after restore");
                    if(!town.Inside(8,0) || !world.transform.Find("Bridge/Timber crossing"))
                        throw new Exception("Missing crossing after restore");
                    Shot("BridgeDone");
                    return ProofAction.Hold;
                case 372:
                    StartSettlementProof(Valley.Crown);
                    if(town.MoveTo(-12,-28)!="") throw new Exception("Beach walk");
                    Advance(28);
                    if(!town.Known(-12,-29) || !town.FishFromShore()) throw new Exception("Sea fishing");
                    Advance(2);
                    world.Focus(-12,-28);
                    zoom=world.Size=narrow ? 6.2f : 4.8f;
                    toast="";
                    Shot("Coast");
                    return ProofAction.Hold;
                case 373:
                    chosenValley=Valley.Meadow;
                    difficulty=Difficulty.Normal;
                    BeginVillageProof();
                    Advance(40);
                    if(town.HallReady || !town.Sites[0].Suspended || town.Bridges.Count!=0 || !Save())
                        throw new Exception("Manual settlement must wait");
                    if(!town.SetPlanning(true) || !town.Sites[0].Suspended)
                        throw new Exception("Resuming should leave time for manual founding");
                    toast="";
                    Shot("NormalCamp");
                    return ProofAction.Hold;
                case 374:
                    CheckVillageMapInput();
                    StartValley(saved);
                    if(town.Mode!=Difficulty.Normal || !town.FoundHall()) throw new Exception("Camp restore");
                    Advance(3);
                    if(town.Sites[0].Stage!=2 || !Save()) throw new Exception("Hall frame");
                    toast="";
                    Shot("RaisingHall");
                    return ProofAction.Hold;
                case 375:
                    StartValley(saved);
                    Advance(5);
                    if(!toast.StartsWith("Hall ready")) throw new Exception("Missing hall notice after restore");
                    if(!town.HallReady || town.Bridges.Count!=0 || town.Available(Good.Plank)!=4)
                        throw new Exception("Founding recovery");
                    difficulty=Difficulty.Hard;
                    StartGuidedProof();
                    if(town.PackedSupper || town.HallReady || !town.FishFromShore()) throw new Exception("Hard start");
                    int castStart=town.DayTick;
                    for(int i=0;i<110;i++) AdvanceFrame(.06f);
                    if(Vector2.Distance(world.Centre,world.Feet(town.Workers[town.Controlled]))>1.5f)
                        throw new Exception("Camera left the fisherman");
                    paused=true;
                    speed=3;
                    for(int turn=0;turn<4;turn++)
                    {
                        Magnify(.2f);
                        if(!Personal || !town.Planning || town.Workers[town.Player].Task!=Work.Fishing) throw new Exception("Fishing pullback");
                        TurnView(1);
                        Magnify(zoom/PersonalZoom);
                        if(!Personal || !paused || speed!=3) throw new Exception("Zoom changed clock or focus");
                    }
                    paused=false;
                    speed=1;
                    if(!town.Sites[0].Suspended || town.Available(Good.Plank)!=5 || System.Math.Abs(town.DayTick+town.Fraction-castStart-110)>.001f)
                        throw new Exception("Opening cast should precede founding at the slower pace");
                    toast="";
                    Shot("HardFishing");
                    return ProofAction.Hold;
                case 376:
                    AdvanceFrame(36);
                    if(town.Sites[0].Suspended || town.HallReady) throw new Exception("Delayed hall order");
                    AdvanceFrame(48);
                    if(!town.HallReady || town.Sites.Count<2 || town.Fish!=1 || !Personal || !Save() || saved.Town.Mode!=Difficulty.Hard)
                        throw new Exception("Hard steward opening");
                    difficulty=Difficulty.Easy;
                    BeginVillageProof(true);
                    if(!town.HallReady || town.Bridges.Count!=1 || !town.PackedSupper || !Save())
                        throw new Exception("Easy settlement");
                    toast="";
                    Shot("EasyStart");
                    Debug.Log("VALLEY starting difficulty, fishing camera and founding passed");
                    return ProofAction.Hold;
                case 377:
                    ClearScene();
                    difficulty=Difficulty.Normal;
                    Open(Panel.Setup);
                    Shot("FreeChoice");
                    return ProofAction.Hold;
                case 378:
                    StartGuidedProof();
                    if(town.Tutorial!=Lesson.Off || town.HallReady) throw new Exception("Free play default");
                    toast="";
                    Shot("FreeResident");
                    return ProofAction.Hold;
                case 379:
                    if(!town.FishFromShore()) throw new Exception("Day one free fishing");
                    Advance(1);
                    site=0;
                    Open(Panel.Tutorials);
                    StartTutorial(Lesson.Resident);
                    if(site>=0 || follow>=0 || panel!=Panel.Map) throw new Exception("Inspector hid lesson");
                    TurnLesson(1);
                    if(town.Workers[town.Player].Task!=Work.Fishing || !town.Sites[0].Suspended || !Save())
                        throw new Exception("Fishing should start before delegated founding");
                    StartValley(saved);
                    if(town.LessonPage!=1 || town.Tutorial!=Lesson.Resident) throw new Exception("Tutorial page restore");
                    toast="";
                    Shot("ResidentLesson");
                    return ProofAction.Hold;
                case 380:
                    StartTutorial(Lesson.Off);
                    if(town.Workers[town.Player].Task!=Work.Fishing || !Save()) throw new Exception("Dismissal interrupted cast");
                    StartValley(saved);
                    Advance(21);
                    if(town.Tutorial!=Lesson.Off || town.Fish!=1 || town.MoveTo(-7,1)!="") throw new Exception("Free exploration");
                    Advance(7);
                    Open(Panel.Tutorials);
                    Shot("Tutorials");
                    return ProofAction.Hold;
                case 381:
                    BeginVillageProof();
                    StartTutorial(Lesson.Village);
                    if(town.Tutorial!=Lesson.Village || !town.Sites[0].Suspended) throw new Exception("Village tutorial start");
                    Shot("VillageLesson");
                    return ProofAction.Hold;
                case 382:
                    TurnLesson(1);
                    TurnLesson(-1);
                    if(town.LessonPage!=0) throw new Exception("Previous page");
                    for(int i=0;i<Town.RolePages;i++) TurnLesson(1);
                    Advance(40);
                    if(town.Tutorial!=Lesson.Off || town.HallReady || !town.Sites[0].Suspended ||
                        town.Available(Good.Plank)!=5) throw new Exception("Lesson ordered work");
                    StartGuidedProof();
                    StartTutorial(Lesson.Resident);
                    if(town.Tutorial!=Lesson.Resident) throw new Exception("Resident opt-in");
                    Shot("ResidentWalk");
                    return ProofAction.Hold;
                case 383:
                    Debug.Log("VALLEY role tutorials, free exploration, fishing, skip and restore passed");
                    frame=389;
                    return ProofAction.Hold;
            }
            return ProofAction.Advance;
        }
    }
}
#endif
