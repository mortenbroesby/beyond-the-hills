#if VALLEY_PROOF
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        void SubmitButton(Button button)
        {
            if(button==null) throw new Exception("Missing bound button");
            using var submit=NavigationSubmitEvent.GetPooled();
            submit.target=button;
            proof=false;
            try { button.SendEvent(submit); }
            finally { proof=true; }
        }

        void CheckPlannerChoice()
        {
            Back();
            RefreshScreen();
            if(panel!=Panel.Planner || town.Steward!=-1 || saved?.ChoosingMayor!=true ||
                hitLayer.Q<ScreenAction>(town.VillageStart ? "Explore as Runa" : "Appoint mayor")==null || hitLayer.Q<ScreenAction>("I’ll build")==null)
                throw new Exception("Expected two unanswered planning choices over the village");
        }

        ProofAction CheckScenarios(int step)
        {
            void Press(string title) => SubmitButton(dialogRoot.Q<Button>(title) ?? throw new Exception("Missing "+title));
            if(step==1)
            {
                StartValley(null,Town.NewVillage(17,Difficulty.Normal,appointMayor:true));
                ReturnToTitle();
                if(saved==null) throw new Exception("Missing protected save");
                Settings();
            }
            if(step==2)
            {
                var checkpoint=saved;
                CheckOrdinarySettings();
                Press("Back");
                SyncDialog();
                if(panel!=Panel.Title || saved!=checkpoint || dialogRoot.childCount!=0)
                    throw new Exception("Settings must return to title");
                Settings();
                SyncDialog();
                Shot("Settings");
            }
            if(step<3) return ProofAction.Hold;
            string name=new[]{"Electric city","Building rush","Established village","Steam village"}[(step-3)/14];
            bool steam=name=="Steam village";
            switch((step-3)%14)
            {
                case 0:
                    CheckOrdinarySettings();
                    Press("Back");
                    break;
                case 1:
                    if(panel!=Panel.Title) throw new Exception("Settings must return to title");
                    break;
                case 2:
                    var (village,x,z,size)=name switch {
                        "Electric city"=>(Town.ElectricVillage(),-10,-6,16),
                        "Building rush"=>(Town.BuildingRush(),-4,-5,12),
                        "Established village"=>(Town.EstablishedVillage(),1,7,6),
                        _=>(Town.SteamVillage(),-10,-8,7)
                    };
                    temporary=true;
                    saved=null;
                    StartValley(null,village);
                    if(steam)
                    {
                        town.AcknowledgeMail();
                        world.RotateMap(-29-world.Yaw);
                    }
                    world.Focus(x,z);
                    world.Size=zoom=Mathf.Max(size,size*.66f/Aspect);
                    if(name=="Established village") Open(Panel.Planner);
                    if(!Save()) throw new Exception("Missing trial checkpoint");
                    if(!temporary || !overview || saved==null || town.StressTest || ValleySave.StressSlot)
                        throw new Exception("Trial checkpoint "+name);
                    if(steam && (!town.Machines.Exists(m=>m.Kind==Machine.Dynamo && town.SteamRunning(m)) ||
                        !town.Sites.Exists(s=>s.Kind==Kind.Quarry && town.AdapterRunning(s)) ||
                        !town.Sites.Exists(s=>s.Kind==Kind.Sawmill && town.AdapterRunning(s))))
                        throw new Exception("Missing active steam loads");
                    if(name=="Established village")
                    {
                        CheckPlannerChoice();
                        Shot("EstablishedChoice");
                    }
                    break;
                case 3:
                    if(name=="Established village")
                    {
                        StartValley(saved);
                        CheckPlannerChoice();
                        GuestAction("I’ll build");
                        if(town.Planning || saved.ChoosingMayor) throw new Exception("Manual scenario");
                    }
                    Shot(name.Replace(" ",""));
                    break;
                case 4:
                    GuestAction("Play as Runa");
                    break;
                case 5:
                    CheckDock();
                    Shot(name.Replace(" ","")+"Runa");
                    break;
                case 6:
                    GuestAction("Village view");
                    break;
                case 7:
                    Advance(3);
                    Settings();
                    break;
                case 8:
                    Press("Checkpoint");
                    if(saved==null || saved.Seconds<3) throw new Exception("Trial save "+name);
                    break;
                case 9:
                    Press("Retry");
                    if(panel!=Panel.Map || (name=="Established village" && town.Planning)) throw new Exception("Retry changed planner");
                    if(!temporary || !overview || age<3 || !steam && town.Villagers!=(name=="Building rush" ? 32 : name=="Electric city" ? 12 : 4))
                        throw new Exception("Trial retry "+name);
                    if(!town.OpenMeadow || !town.FoundedVillage) throw new Exception("Lost Meadow after Retry");
                    if(name=="Electric city" || steam) break;
                    bool small=town.Villagers==4;
                    toast="";
                    world.Focus(small ? 1 : -9,small ? 8 : 9);
                    zoom=world.Size=Mathf.Max(4,4.6f/Aspect);
                    break;
                case 10:
                    RefreshScreen();
                    if(hitLayer.Q<ScreenAction>("Journal")==null || hitLayer.Q<ScreenAction>("Play as Runa")==null)
                        throw new Exception("Missing Meadow controls after Retry");
                    if(name!="Electric city" && !steam) Shot(name.Replace(" ","")+"Fields");
                    break;
                case 11:
                    if(name=="Electric city" || steam)
                    {
                        Advance(30);
                        if(town.PowerGrid().Groups!=1 || !town.ValidPower() || !Save())
                            throw new Exception("Grid after restore");
                        Settings();
                        break;
                    }
                    Advance(75);
                    if(town.Berries<1 || !town.Sites.Exists(s=>s.Kind==Kind.Farm && s.MadeToday>0) ||
                        !town.ValidFields() || !town.ValidForaging() || !Save())
                        throw new Exception($"Harvest after restore {name} fruit {town.Berries}");
                    Settings();
                    break;
                case 12: Press("Exit trial"); break;
                case 13:
                    if(playing || temporary || ValleySave.StressSlot || saved==null || saved.Town.Villagers!=2 ||
                        saved.Town.Sites.Count!=1 || saved.Seconds!=0) throw new Exception("Ordinary save after "+name);
                    if(step<58) Settings();
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckCrowd(int step)
        {
            switch(step)
            {
                case 1:
                    StartValley(null,Town.NewValley(7));
                    ReturnToTitle();
                    if(saved==null || playing) throw new Exception("Missing ordinary save");
                    Settings();
                    break;
                case 2: Shot("CrowdSettings"); break;
                case 3:
                    if(dialogRoot.Q<Button>("Load 32-resident test")!=null) throw new Exception("Public stress test");
                    LoadCrowd(false);
                    if(saved==null || town.Villagers!=32 || !town.ValidHomes()) throw new Exception("Missing test save");
                    break;
                case 5: Shot("CrowdMorning"); break;
                case 6:
                    float previousSize=world.Size;
                    world.Size=2;
                    world.Refresh(0);
                    if(world.PoseRequests>=town.Workers.Count)
                        throw new Exception("Close view still poses the entire village");
                    world.Size=previousSize;
                    world.Refresh(0);
                    break;
                case 45: Open(Panel.People); break;
                case 47: Shot("CrowdPeople"); break;
                case 48:
                    peopleOffset=listLimit;
                    RefreshScreen();
                    var last=town.Workers.FindLast(w=>!w.Adventurer);
                    var expected=StoryArt(last.Name,last.Face);
                    if(!artLayer.Query<Medallion>().ToList().Exists(m=>
                        m.Q<Image>().image==expected.sheet && m.Q<Image>().uv==expected.uv))
                        throw new Exception("Missing last arrival portrait "+last.Name);
                    Shot("CrowdArrivals");
                    break;
                case 49: Map(); break;
                case 60:
                    proof=false;
                    try { Advance(60); }
                    finally { proof=true; }
                    if(saved.Sequence!=2 || saved.Seconds<60) throw new Exception("Test autosave");
                    break;
                case 110:
                    var clock=System.Diagnostics.Stopwatch.StartNew();
                    town.Tick(Town.DaySeconds-60);
                    Debug.Log($"VALLEY 32 residents simulated 180 seconds in {clock.ElapsedMilliseconds} ms");

                    if(town.LastSupper!=32 || !Save()) throw new Exception("Test supper checkpoint");
                    Settings();
                    break;
                case 112:
                    SubmitButton(dialogRoot.Q<Button>("Restart 32-resident test"));
                    SyncDialog();
                    SubmitButton(dialogRoot.Q<Button>("Go back"));
                    SyncDialog();
                    if(panel!=Panel.Settings || town.Day!=2 || saved==null)
                        throw new Exception("Restart cancellation must return to settings");
                    Shot("CrowdCheckpoint");
                    break;
                case 114:
                    ReturnToTitle();
                    if(playing || saved?.Town.LayoutSeed!=7 || saved.Sequence!=1) throw new Exception("Main save changed");
                    string key=ValleySave.Prefix+"crowd.";
                    PlayerPrefs.SetString(key+PlayerPrefs.GetInt(key+"head"),"broken");
                    LoadCrowd(false);
                    if(saved?.Sequence!=3 || town.Day!=2 || town.Villagers!=32 || !HasPortrait(Town.FaceSlots-1))
                        throw new Exception("Test reload");
                    break;
                case 116: Shot("CrowdReload"); break;
                case 120:
                    LoadCrowd(true);
                    if(town.Day!=1 || town.Villagers!=32 || saved==null) throw new Exception("Test restart");
                    ReturnToTitle();
                    if(saved?.Town.LayoutSeed!=7) throw new Exception("Missing original settlement");
                    EnterValley();
                    if(town.StressTest || town.Villagers!=8) throw new Exception("Continue opened wrong valley");
                    return ProofAction.Finish;
            }
            return ProofAction.Advance;
        }

        void CheckInspectorCommand()
        {
            RefreshScreen();
            var remove=siteLayer.Q<Button>("Remove");
            SubmitButton(remove);
            RefreshScreen();
            if(panel!=Panel.Map || siteLayer.Q<Button>("Remove")!=remove)
                throw new Exception("Inspector command ran during presentation");
            int selected=site;
            site=0;
            ConsumeMapCommand();
            if(panel!=Panel.Map) throw new Exception("Stale inspector target");
            site=selected;
            SubmitButton(remove);
            ConsumeMapCommand();
            if(panel!=Panel.Remove) throw new Exception("Missing inspector confirmation");
            Back();
            if(panel!=Panel.Map || site!=selected) throw new Exception("Changed inspected building");
            Debug.Log("VALLEY stale inspector command and cancellation passed");
        }

        void CheckRoleZoom()
        {
            void SwitchRole()
            {
                RefreshScreen();
                SubmitButton(screen.Q<Button>("Role"));
                ConsumeMapCommand();
                UpdatePresentation(0,1,false);
            }

            foreach(float size in new[]{.75f,5f,24f})
            {
                world.Size=zoom=size;
                var centre=world.Centre;
                SwitchRole();
                if(Personal || zoom!=size || world.Size!=size || world.Centre!=centre)
                    throw new Exception("Village changed the camera at "+size);
                if(size==.75f)
                {
                    Magnify(.95f);
                    if(zoom<=size || zoom>.8f) throw new Exception("Close Village zoom jumped");
                }
                world.Size=zoom;
                float retained=zoom;
                world.Focus(6,5);
                SwitchRole();
                var goal=world.Feet(town.Workers[town.Player])+Headroom;
                if(!town.GuidingHero || zoom!=retained || world.Size!=retained || Vector2.Distance(world.Centre,goal)>.01f)
                    throw new Exception("Return to Runa lost zoom or focus at "+retained);
            }
            Debug.Log("VALLEY role zoom and Runa focus passed");
        }

        ProofAction CheckTargets(int step)
        {
            if(step<=2) return CheckMeadow(step);
            if(step>=9 && step<=21) return CheckMeadow(step-5);
            void Tap(int x,int z)
            {
                world.Focus(x,z);
                Pick(world.View.WorldToScreenPoint(world.Ground(x,z)));
                RefreshScreen();
            }
            void CheckEmptyGround()
            {
                var feet=world.Feet(town.Workers[town.Controlled]);
                Tap(Mathf.RoundToInt(feet.x)+1,Mathf.RoundToInt(feet.y));
                if(town.HasTarget) throw new Exception("Ground tap sent Runa walking");
                ClearWorldChoice();
            }
            void CrowdQuickSlots()
            {
                var slots=town.Workers[town.Controlled].Slots;
                slots[2]=slots[3]=new PackSlot {Good=Good.Stone,Count=1};
                RefreshScreen();
                if(StickCentre.y!=H-70) throw new Exception("Inventory must not move steering");
            }
            void CheckHiddenBar(bool fishing=false)
            {
                if(StickCentre.y!=H-70 || (hitLayer.Q<ScreenAction>("Pack")==null)!=fishing)
                    throw new Exception("Keep steering fixed through selection and cast");
            }
            void Tree()
            {
                foreach(var t in town.Trees)
                {
                    if(!t.Ripe || town.SpotIssue(t.GX,t.GZ,PlotKind.Fell)!=null) continue;
                    Tap(Town.Parent(t.GX),Town.Parent(t.GZ));
                    if(resourceCell.HasValue && selectedTree==t && !town.HasTarget) return;
                    throw new Exception("Map tap missed the fir");
                }
                throw new Exception("No available tree");
            }
            void Shore()
            {
                var w=town.Workers[town.Controlled];
                for(int r=0;r<=14;r++)
                for(int dz=-r;dz<=r;dz++)
                for(int dx=-r;dx<=r;dx++)
                {
                    int x=Town.Parent(Town.Fine(w.X))+dx,z=Town.Parent(Town.Fine(w.Z))+dz;
                    if(!town.FishingSpot(x,z) || Math.Abs(z-town.MillZ)<4 && Math.Abs(x-town.MillX)<5 || town.Sites.Exists(site=>
                        Math.Abs(site.X-x)<=3 && Math.Abs(site.Z-z)<=3)) continue;
                    Tap(x,z);
                    if(!resourceCell.HasValue || selectedTree!=null || town.HasTarget)
                        throw new Exception("Selecting a shore must not start fishing");
                    return;
                }
                throw new Exception("No visible bank");
            }
            switch(step)
            {
                case 3:
                    CheckEmptyGround();
                    CrowdQuickSlots();
                    Tree();
                    CheckHiddenBar();
                    Shot("Timber");
                    break;
                case 4:
                    GuestAction("Cancel");
                    if(town.HasTarget || town.Timber!=1 || resourceCell.HasValue) throw new Exception("Cancel tree");
                    Tree();
                    GuestAction("Walk here");
                    if(!town.HasTarget || town.Tool!=PlotKind.Walk) throw new Exception("Walk safely");
                    StartValley(saved);
                    break;
                case 5: CrowdQuickSlots(); Shore(); CheckHiddenBar(); Shot("Shore"); break;
                case 6:
                    var bank=resourceCell.Value;
                    GuestAction("Fish");
                    var angler=town.Workers[town.Controlled];
                    if(angler.PickupX!=bank.x || angler.PickupZ!=bank.y) throw new Exception("Wrong bank");
                    if(town.Workers[town.Controlled].Task!=Work.Fishing) throw new Exception("Explicit fish");
                    CheckHiddenBar(true);
                    StartValley(saved);
                    break;
                case 7:
                    Tree();
                    var tree=selectedTree;
                    GuestAction("Cut "+tree.Species.ToString().ToLowerInvariant());
                    if(!town.HasTarget || town.Tool!=PlotKind.Fell || town.TargetGX!=tree.GX ||
                        town.TargetGZ!=tree.GZ || !town.PackHarvest) throw new Exception("Cut selected tree");
                    break;
                case 8:
                    CheckMeadow(3);
                    Tap(town.StopX,town.StopZ);
                    if(trailPage!=TrailPage.Camp || town.InvitationSent) throw new Exception("Inspect camp");
                    Back(); Back();
                    break;
                case 22:
                    CheckEmptyGround();
                    // The founding replay exhausts the original grove. Seed a mature managed fir.
                    for(int z=-8;z<=8;z++)
                    {
                        int gx=Town.Fine(town.HallX-2),gz=Town.Fine(z);
                        if(town.SpotIssue(gx,gz,PlotKind.Sapling)!=null) continue;
                        town.Trees.Add(new Plot {GX=gx,GZ=gz,Kind=PlotKind.Sapling,Ripe=true,Growth=1});
                        break;
                    }
                    StartValley(null,town);
                    zoom=world.Size=UnityEngine.Mathf.Max(7,5/Aspect);
                    Tree(); break;
                case 23: Shot("FoundedTree"); break;
                case 24:
                    Back();
                    if(town.HasTarget || resourceCell.HasValue) throw new Exception("Close tree");
                    Shore(); Shot("FoundedShore"); break;
                case 25:
                    GuestAction("Walk here");
                    if(!town.HasTarget || town.Tool!=PlotKind.Walk) throw new Exception("Walk to shore");
                    break;
                case 26:
                    StartSettlementProof();
                    StartTutorial(Lesson.Harvest);
                    break;
                case 27:
                    if(town.Walked || town.Tutorial!=Lesson.Harvest) throw new Exception("First walk hint");
                    Shot("FirstWalk");
                    break;
            }
            return ProofAction.Hold;
        }

        bool StoryShown(VisualElement root,string speaker)
        {
            var art=StoryArt(speaker);
            return art.sheet && root.Query<Medallion>().ToList().Exists(m=>
                m.Q<Image>().image==art.sheet && m.Q<Image>().uv==art.uv);
        }

        ProofAction CheckMail(int step)
        {
            if(step<=2) return CheckMeadow(step,leaveMail:true);
            bool Offered() => hitLayer.Q<ScreenAction>("Later")!=null;
            switch(step)
            {
                case 3:
                    Notice("Valley saved");
                    RefreshScreen();
                    if(Offered()) throw new Exception("Mail covered a notice");
                    toast="";
                    GuestAction("Sky clock");
                    if(Offered()) throw new Exception("Mail covered clock controls");
                    GuestAction("Sky clock");
                    if(Offered() || town.UnreadLetters!=2) throw new Exception("Expected quiet journal");
                    Shot("Arrival");
                    break;
                case 4:
                    if(Offered() || panel!=Panel.Map || town.UnreadLetters!=2 || !Save())
                        throw new Exception("Unexpected arrival interruption");
                    StartValley(saved);
                    toast="";
                    RefreshScreen();
                    if(Offered() || town.UnreadLetters!=2) throw new Exception("Journal interrupted restore");
                    Shot("Restored");
                    break;
                case 5: GuestAction("Journal"); break;
                case 6:
                    if(viewport.panel.Pick(viewport.worldBound.center)!=viewport) throw new Exception("Letter touch blocked");
                    var start=listArea.position+new Vector2(70,40);
                    LetterInput(new ListGesture { type=GestureType.MouseDown,mousePosition=start });
                    LetterInput(new ListGesture { type=GestureType.MouseUp,mousePosition=start+Vector2.right*20 });
                    if(town.UnreadLetters!=2) throw new Exception("Swipe opened a letter");
                    foreach(string sender in new[]{"Signe","Edda"})
                    {
                        if(!StoryShown(viewport,sender))
                            throw new Exception("Missing letter illustration "+sender);
                    }
                    Shot("Journal");
                    break;
                case 7:
                    GuestAction("Unread · 2");
                    if(town.UnreadLetters!=2) throw new Exception("Browsing marked letters read");
                    Shot("Inbox");
                    break;
                case 8:
                    GuestAction("Signe · A place at supper");
                    if(town.UnreadLetters!=1 || town.SupperPromised || town.HasTarget) throw new Exception("Read only");
                    Shot("Letter");
                    break;
                case 9:
                    GuestAction("Back"); GuestAction("Back"); GuestAction("Archive");
                    Shot("Archive");
                    break;
                case 10:
                    GuestAction("Close journal");
                    if(panel!=Panel.Map || town.UnreadLetters!=1 || !Personal) throw new Exception("Leave archive");
                    town.Day++;
                    RefreshScreen();
                    Shot("NewDay");
                    break;
                case 11:
                    if(Offered()) throw new Exception("Repeat invitation");
                    GuestAction("Journal"); GuestAction("Edda · Tonight at the Lantern");
                    if(innPage!=InnPage.Read || reading!=Letter.Edda || town.UnreadLetters!=0 ||
                        town.InvitedDay!=0 || town.HasTarget) throw new Exception("Daily delivery or unasked reply");
                    Shot("Invitation");
                    break;
                case 12:
                    GuestAction("Close journal");
                    if(panel!=Panel.Map || town.InvitedDay!=0 || !Personal) throw new Exception("Leave invitation");
                    StartValley(null,Town.NewJourney(13));
                    toast="";
                    GuestAction("Today"); GuestAction(MailLabel);
                    if(innPage!=InnPage.Inbox || town.UnreadLetters!=2) throw new Exception("Open a batch safely");
                    GuestAction("Back"); GuestAction("Back");
                    if(Offered() || town.UnreadLetters!=2) throw new Exception("Batch repeated");
                    break;
                case 13:
                    var village=Town.NewVillage(13,Difficulty.Normal,appointMayor:true);
                    village.Mill=MillStage.Repaired;
                    village.ReadLetter(Letter.Signe);
                    village.ReadLetter(Letter.Nils);
                    StartValley(null,village);
                    GuestAction("Journal");
                    break;
                case 14:
                    if(letterCount!=5 || town.UnreadLetters!=3 || journalRows[0]!=Letter.Edda || journalRows[3]!=Letter.Signe)
                        throw new Exception("Unread letters first");
                    Shot("FiveLetters");
                    break;
                case 15:
                    if(listLimit>0)
                    {
                        var point=listArea.center;
                        LetterInput(new ListGesture { type=GestureType.MouseDown,mousePosition=point });
                        LetterInput(new ListGesture { type=GestureType.MouseDrag,mousePosition=point-Vector2.up*130 });
                        LetterInput(new ListGesture { type=GestureType.MouseUp,mousePosition=point-Vector2.up*130 });
                        if(journalOffset<=0 || innPage!=InnPage.Journal || town.UnreadLetters!=3)
                            throw new Exception("Drag opened a letter or failed to scroll");
                        RefreshScreen();
                    }
                    Shot("Scrolled");
                    break;
                case 16: GuestAction("Fish log"); Shot("FishTab"); break;
                case 17: GuestAction("Market days"); Shot("MarketTab"); break;
                case 18: GuestAction("River lamp"); GuestAction("Play as Runa"); GuestAction("River lamp"); Shot("RequestsTab"); break;
                case 19: GuestAction("Last Stone"); Shot("StoneTab"); break;
                case 20:
                    GuestAction("Today");
                    if(town.UnreadLetters!=3 || town.InvitedDay!=0 || town.HasTarget || journalOffset!=0)
                        throw new Exception("Tabs changed the journey");
                    var tap=listArea.position+new Vector2(70,LetterHeight*1.5f);
                    LetterInput(new ListGesture { type=GestureType.MouseDown,mousePosition=tap });
                    LetterInput(new ListGesture { type=GestureType.MouseUp,mousePosition=tap });
                    if(reading!=Letter.Marta || town.UnreadLetters!=2) throw new Exception("Select one sender");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckActionMenus(int step)
        {
            if(step<=2) return CheckMeadow(step);
            void Press(string title)
            {
                RefreshScreen();
                SubmitButton(hitLayer.Q<ScreenAction>(title) ?? throw new Exception("Missing menu action "+title));
                RefreshScreen();
            }
            switch(step)
            {
                case 3:
                    if(hitLayer.Q<ScreenAction>("Village view")!=null) throw new Exception("No switch before founding");
                    world.Focus(60,60);
                    Press(FieldBook);
                    Press("Find Runa");
                    if(!framingResident || town.HasTarget || town.InvitationSent) throw new Exception("Recenter only");
                    var feet=world.Feet(town.Workers[town.Controlled]);
                    world.Focus(feet.x,feet.y);
                    Press(FieldBook);
                    if(hitLayer.Q<ScreenAction>("Find Runa")!=null) throw new Exception("Hide recenter in view");
                    break;
                case 4: Shot("Actions"); break;
                case 5: Press("People"); Shot("Contacts"); break;
                case 6: Press("Back"); Press("Build"); Shot("Camp"); break;
                case 7: Press("Back"); Press("Gather"); break;
                case 8: Shot("Gather"); break;
                case 9: Press("Back"); Press("Back"); Press("Journal"); break;
                case 10: Shot("Journal"); break;
                case 11:
                    Press("Archive");
                    if(town.UnreadLetters!=2 || hitLayer.Q<ScreenAction>("Edda · Tonight at the Lantern")!=null)
                        throw new Exception("Archive must start empty");
                    Press("Back");
                    Press("River lamp"); Press(LampLabel); Press("Back"); Press("River lamp"); Press(SupperLabel); break;
                case 12: Shot("Request"); break;
                case 13:
                    Press("Back");
                    Press("Last Stone");
                    if(!town.Unread(Letter.Edda)) throw new Exception("A tab cannot read the invitation");
                    Press("Read tonight’s invitation");
                    Press("Back"); Press("Back");
                    if(town.InvitedDay==town.Day || innPage!=InnPage.Journal || town.Beacon!=BeaconJob.None || town.HasTarget ||
                        town.SupperPromised || town.Timber!=1) throw new Exception("Browse optional requests");
                    Press("Unread · 0");
                    if(hitLayer.Q<ScreenAction>("Signe · A place at supper")!=null ||
                        hitLayer.Q<ScreenAction>("Edda · Tonight at the Lantern")!=null)
                        throw new Exception("Opened mail still in Unread");
                    Shot("CaughtUp");
                    break;
                case 14:
                    Press("Back");
                    Press("Archive");
                    Shot("Archive");
                    break;
                case 15:
                    Press("Signe · A place at supper");
                    Press("Back");
                    if(innPage!=InnPage.Archive || town.SupperPromised || town.UnreadLetters!=0)
                        throw new Exception("Reopening is separate from replying");
                    Press("Back");
                    Press("Back");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckEnergy(int step)
        {
            if(step<=2) return CheckMeadow(step);
            void Press(string title)
            {
                RefreshScreen();
                SubmitButton(hitLayer.Q<ScreenAction>(title));
                RefreshScreen();
            }
            switch(step)
            {
                case 3:
                    town.DayTick=Town.NightTick;
                    Advance(15);
                    if(town.Health!=100 || town.CareWarning!="")
                        throw new Exception("Staying up should be safe");
                    CheckDock();
                    Shot("Night");
                    break;
                case 4: Press("Journal"); break;
                case 5: Shot("Journal"); break;
                case 6: Press("River lamp"); Press("Runa’s day"); break;
                case 7: Shot("Care"); break;
                case 8:
                    Press("Eat oatcake · 2");
                    if(town.Snacks!=1 || !Save()) throw new Exception("Optional snack");
                    StartValley(saved);
                    if(town.Snacks!=1 || town.Health!=100) throw new Exception("Restore snack");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckDrawers(int step)
        {
            if(step<=16) return CheckMeadow(step);
            switch(step)
            {
                case 17: GuestAction(FieldBook); Shot("FoundedActions"); break;
                case 18:
                    GuestAction("Tools");
                    if(!orders || drawer!=Drawer.Root) throw new Exception("Open Tools");
                    Shot("Tools");
                    break;
                case 19: GuestAction("Land and trees"); Shot("Land"); break;
                case 20:
                    GuestAction("Back");
                    GuestAction("Village life");
                    Shot("Life");
                    break;
                case 21:
                    Back();
                    Back();
                    if(orders || !Personal || town.HasTarget || town.Independent || gardenTool!=PlotKind.Walk)
                        throw new Exception("Browsing assigned work");
                    GuestAction(FieldBook); GuestAction("Tools");
                    GuestAction("View and help");
                    Shot("View");
                    break;
                case 22:
                    GuestAction("Tutorials");
                    if(panel!=Panel.Tutorials || !Personal) throw new Exception("Resident help");
                    Map();
                    Village();
                    ExecuteMap(MapCommand.More,0);
                    Shot("More");
                    break;
                case 23: GuestAction("Explore and trade"); Shot("Explore"); break;
                case 24:
                    GuestAction("Back");
                    GuestAction("Village life");
                    Shot("Services");
                    break;
                case 25:
                    Back();
                    GuestAction("View and help");
                    if(drawer!=Drawer.View || !orders || Personal) throw new Exception("View group");
                    break;
                case 26:
                    GuestAction("Tutorials");
                    if(panel!=Panel.Tutorials || Personal) throw new Exception("Village help");
                    Map();
                    ExecuteMap(MapCommand.More,0);
                    GuestAction("Research");
                    if(panel!=Panel.Knowledge) throw new Exception("Research from More");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckPlanning(int step)
        {
            if(step<=5) return CheckToolbar(step);
            switch(step)
            {
                case 6: PressPower("Homes"); break;
                case 7: Shot("Homes"); break;
                case 8:
                    PressPower("Power");
                    break;
                case 9: Shot("Electricity"); break;
                case 10:
                    Back();
                    OpenKnowledge();
                    break;
                case 11: Shot("Research"); break;
                case 12:
                    PressPower("Hospitality");
                    if(inspected!=Study.Hospitality || town.Scholar>=0) throw new Exception("Browsing research");
                    break;
                case 13:
                    if(town.MissingWorkshop(inspected)!=Kind.Carpenter) throw new Exception("Tavern requirement");
                    Shot("TavernRequirement");
                    break;
                case 14:
                    PressPower("View Joinery");
                    if(inspected!=Study.Joinery || town.Scholar>=0) throw new Exception("Carpenter preview");
                    Shot("Joinery");
                    break;
                case 15:
                    PressPower("Hospitality");
                    if(inspected!=Study.Hospitality || town.KnowledgePoints!=0) throw new Exception("Inspect only");
                    break;
                case 16:
                    StudyInput(new ListGesture {type=GestureType.ScrollWheel,mousePosition=listArea.center,delta=Vector2.up*100});
                    PressPower("Batch baking");
                    if(inspected!=Study.BatchBaking || town.StudyCost(inspected)!=80) throw new Exception("Baking");
                    Shot("Baking");
                    break;
                case 17:
                    PressPower("Timber framing");
                    if(inspected!=Study.TimberFraming || town.StudyCost(inspected)!=40 ||
                        town.Scholar>=0) throw new Exception("Framing");
                    Shot("Framing");
                    break;
                case 18:
                    Map();
                    town.SetStock(Good.Plank,12);
                    town.Wire=6;
                    town.Gears=1;
                    if(!town.ChangePole(-4,0,false) || !town.ChangeTurbine(-6,-3,false))
                        throw new Exception("Planning network");
                    for(int i=5;i<=10 && town.Poles.Count==1;i++)
                        for(int j=-5;j<=5 && town.Poles.Count==1;j++) town.ChangePole(i,j,false);
                    if(town.PowerGrid().Groups!=2) throw new Exception("Second network");
                    OpenPower();
                    PressPower("Manage grid");
                    PressPower("Networks");
                    Shot("Grid");
                    break;
                case 19:
                    PressPower("Next network");
                    if(gridIndex!=1 || town.PowerAt(town.Poles[1].X,town.Poles[1].Z).Generation!=0)
                        throw new Exception("Disconnected grid");
                    Shot("SecondGrid");
                    break;
                case 20: PressPower("Machines"); Shot("Machines"); break;
                case 21:
                    PressPower("Hall workbench");
                    if(site!=0 || !editingOrders || town.Poles.Count!=2) throw new Exception("Component route");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckToolbar(int step)
        {
            void Choose(string name)
            {
                RefreshScreen();
                SubmitButton(screen.Q<Button>(name));
                ConsumeMapCommand();
                RefreshScreen();
            }
            void StartRoad()
            {
                SubmitButton(hitLayer.Q<ScreenAction>("Road"));
                RefreshScreen();
                if(panel!=Panel.Map || tool!=Tool.Road || roadStart.HasValue)
                    throw new Exception("Enter road planning without laying a road");
            }
            switch(step)
            {
                case 1:
                    difficulty=Difficulty.Easy;
                    chosenValley=Valley.Meadow;
                    BeginVillageProof();
                    toast="";
                    break;
                case 3:
                    CheckVillageMap();
                    foreach(var (name,tile) in new[]{("Build",0),("People",2),("Overview",3),("More",13)})
                    {
                        var key=screen.Q<Button>(name);
                        var icon=key.Q<Image>();
                        if(icon==null || icon.image!=tools) throw new Exception("Missing Toolbar art on "+name);
                        // Unity round-trips the pixel crop through normalized UV coordinates.
                        var crop=icon.sourceRect;
                        var expected=EmblemRegion(tile);
                        if((crop.center-expected.center).magnitude>.1f || (crop.size-expected.size).magnitude>.1f)
                            throw new Exception($"Wrong emblem on {name}: {crop} instead of {expected}");
                        var style=key.resolvedStyle;
                        if(style.borderLeftWidth+style.borderRightWidth+style.borderTopWidth+style.borderBottomWidth!=0)
                            throw new Exception("Unexpected outline on "+name);
                    }
                    Shot("Village");
                    break;
                case 4:
                    Choose("Build");
                    if(panel!=Panel.Construct || hitLayer.Q<ScreenAction>("Power")==null)
                        throw new Exception("Build and grid access");
                    break;
                case 5:
                    var tray=BuildTray;
                    if(tray.yMax>H || tray.xMax>W || (narrow ? tray.y<Mathf.Min(140,H-478) : tray.x<100) ||
                        hitLayer.Q<ScreenAction>("Road")==null)
                        throw new Exception("Retain a visible map beside construction");
                    Shot("Build");
                    break;
                case 6:
                    BrowseBuildMenu();
                    RefreshScreen();
                    SubmitButton(hitLayer.Q<ScreenAction>("Power"));
                    RefreshScreen();
                    if(!PowerBook || panel!=Panel.Construct) throw new Exception("Open Power tab from Build");
                    Map();
                    Choose("Build");
                    SubmitButton(hitLayer.Q<ScreenAction>("×"));
                    RefreshScreen();
                    if(panel!=Panel.Map) throw new Exception("Close Build");
                    Choose("Build");
                    StartRoad();
                    break;
                case 7: Shot("Road"); break;
                case 8:
                    Back();
                    ExecuteMap(MapCommand.Road,0);
                    if(tool!=Tool.Road) throw new Exception("Road shortcut");
                    Back();
                    break;
                case 9:
                    Advance(5);
                    Choose("People");
                    if(panel!=Panel.People) throw new Exception("People destination");
                    break;
                case 10:
                    if(hitLayer.Q<ScreenAction>("Ledger")==null || hitLayer.Q<ScreenAction>("Next")!=null || listOwner!=Panel.People || listLimit<=0)
                        throw new Exception("Expected a scrolling roster");
                    Shot("People");
                    break;
                case 11:
                {
                    int visualCount=viewport.childCount;
                    var lastVisual=viewport[visualCount-1];
                    void CheckReuse()
                    {
                        RefreshScreen();
                        if(viewport.childCount!=visualCount || viewport[visualCount-1]!=lastVisual)
                            throw new Exception("Rebuilt Register visuals during scroll");
                    }
                    var point=listArea.center;
                    void InputRow(GestureType type,Vector2 at) =>
                        PeopleInput(new ListGesture {type=type,mousePosition=at});
                    InputRow(GestureType.MouseDown,point);
                    InputRow(GestureType.MouseDrag,point-Vector2.up*100);
                    InputRow(GestureType.MouseUp,point-Vector2.up*100);
                    if(peopleOffset<=0 || panel!=Panel.People) throw new Exception("Roster drag selected a person");
                    CheckReuse();
                    float offset=peopleOffset;
                    GuestAction("Free time");
                    GuestAction("Done");
                    if(panel!=Panel.People || peopleOffset!=offset) throw new Exception("Roster lost position");
                    // Returning from Free time starts a new visit to the viewport.
                    visualCount=viewport.childCount;
                    lastVisual=viewport[visualCount-1];
                    PeopleInput(new ListGesture {type=GestureType.ScrollWheel,mousePosition=point,delta=Vector2.down*100});
                    var thumb=new Vector2(listArea.xMax-10,listArea.y+ThumbHeight(listArea,listLimit)/2);
                    InputRow(GestureType.MouseDown,thumb);
                    InputRow(GestureType.MouseDrag,thumb+Vector2.up*listArea.height);
                    InputRow(GestureType.MouseUp,thumb+Vector2.up*listArea.height);
                    if(peopleOffset!=listLimit || profile>=0) throw new Exception("Drag thumb to last person");
                    CheckReuse();
                    var last=town.Workers.Count-1;
                    point=listArea.position+PersonRow(last).center;
                    if(!listArea.Contains(point)) throw new Exception("Last resident unreachable");
                    InputRow(GestureType.MouseDown,point);
                    InputRow(GestureType.MouseUp,point);
                    if(profile!=last) throw new Exception("Last profile");
                    GuestAction("Back");
                    if(profile>=0 || peopleOffset!=listLimit) throw new Exception("Profile lost position");
                    InputRow(GestureType.MouseDown,point);
                    InputRow(GestureType.MouseUp,point);
                    GuestAction("Find "+town.Workers[last].Name);
                    if(panel!=Panel.Map || follow!=last) throw new Exception("Wrong resident after scrolling");
                    Back();
                    Choose("Overview");
                    if(panel!=Panel.Ledger) throw new Exception("Overview destination");
                    break;
                }
                case 12: Shot("Overview"); break;
                case 13:
                    Back();
                    Choose("More");
                    if(!orders) throw new Exception("More destination");
                    break;
                case 14: Shot("Services"); break;
                case 15:
                    Back();
                    if(orders || panel!=Panel.Map) throw new Exception("Return from services");
                    difficulty=Difficulty.Normal;
                    BeginVillageProof();
                    break;
                case 16:
                case 18:
                {
                    var build=hudLayer.Q<Button>("Build");
                    var point=build.Q<Image>().worldBound.center;
                    if(screen.panel.Pick(point)!=build) throw new Exception("Raised hammer misses Build");
                    var mouse=new Event { type=step==16 ? EventType.MouseDown : EventType.MouseUp, button=0, mousePosition=point };
                    using EventBase press=step==16 ? PointerDownEvent.GetPooled(mouse) : PointerUpEvent.GetPooled(mouse);
                    press.target=build;
                    proof=false;
                    try { build.SendEvent(press); }
                    finally { proof=true; }
                    if(step==16) break;
                    ConsumeMapCommand();
                    RefreshScreen();
                    if(panel!=Panel.Construct || town.HallReady || hitLayer.Q<ScreenAction>("Power")!=null)
                        throw new Exception("Keep the grid gated during founding");
                    break;
                }
                case 17:
                    var face=hudLayer.Q<Button>("Build").Q<GamePlate>();
                    if(face.resolvedStyle.backgroundImage.texture.name!="SatinHoney")
                        throw new Exception("Missing honey feedback");
                    Shot("VillagePress");
                    break;
                case 19: StartRoad(); break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckGoods(int step)
        {
            void Press(string title)
            {
                RefreshScreen();
                SubmitButton(hitLayer.Q<ScreenAction>(title) ?? throw new Exception("Unavailable "+title));
                RefreshScreen();
            }
            switch(step)
            {
                case 1:
                    difficulty=Difficulty.Easy;
                    chosenValley=Valley.Meadow;
                    BeginVillageProof();
                    town.PackedSupper=false;
                    town.SetStock(Good.Bread,0);
                    town.SetStock(Good.Copper,4);
                    town.Wire=7;
                    town.Gears=3;
                    toast="";
                    break;
                case 3:
                    CheckVillageMap();
                    Shot("Village");
                    break;
                case 4:
                    RefreshScreen();
                    SubmitButton(screen.Q<Button>("Overview"));
                    ConsumeMapCommand();
                    GuestAction("Food");
                    if(panel!=Panel.Overview) throw new Exception("Overview unavailable");
                    break;
                case 5: Shot("Overview"); break;
                case 6:
                    Press("Goods");
                    if(panel!=Panel.Goods || goodsGroup!=0) throw new Exception("Goods unavailable");
                    break;
                case 17:
                    Press("Bread report");
                    if(panel!=Panel.Bread) throw new Exception("Bread unavailable");
                    Back();
                    if(panel!=Panel.Goods) throw new Exception("Return to Goods");
                    break;
            }
            if(step>=7 && step<=16)
            {
                int index=(step-7)/2;
                if(step%2==1) Press(GoodsTabs[index]);
                else
                {
                    if(goodsGroup!=index) throw new Exception("Missed "+GoodsTabs[index]);
                    Shot(GoodsTabs[index]);
                }
            }
            return ProofAction.Hold;
        }

        void CheckVillageMap()
        {
            RefreshScreen();
            var build=screen.Q<Button>("Build");
            if(build==null || screen.Q<Button>("Road")!=null || screen.Q<Button>("Overview")==null || screen.Q("Stocks")!=null ||
                screen.Q<Button>("Planks")!=null || screen.Q<Button>("Beds")!=null)
                throw new Exception("Expected four Village actions without Road or a stock strip");
            RefreshScreen();
            if(screen.Q<Button>("Build")!=build) throw new Exception("Rebuilt unchanged toolbar");
            bool wasPaused=paused;
            SubmitButton(screen.Q<Button>("Pause"));
            RefreshScreen();
            if(paused!=wasPaused) throw new Exception("Premature pause");
            ConsumeMapCommand();
            ConsumeMapCommand();
            if(paused==wasPaused) throw new Exception("Pause did not run exactly once");
            ExecuteMap(MapCommand.Pause,0);
            Debug.Log("VALLEY quiet village toolbar and single pause passed");
        }

        Vector2 hiddenPlayPoint;

        void PressThroughOpening(Vector2 point)
        {
            var target=screen.panel.Pick(point);
            if(target==null || target is ScreenAction) throw new Exception("Missing title background target");
            var mouse=new Event { type=EventType.MouseDown, button=0, mousePosition=point };
            using var down=PointerDownEvent.GetPooled(mouse);
            down.target=target;
            target.SendEvent(down);
            RefreshScreen();
            if(panel!=Panel.Title || titleArt.style.opacity.value!=1 || hitLayer.Q<ScreenAction>("Play")==null)
                throw new Exception("Press must reveal the menu immediately");
            mouse.type=EventType.MouseUp;
            using var up=PointerUpEvent.GetPooled(mouse);
            var release=hitLayer.Q<ScreenAction>("Play");
            up.target=release;
            proof=false;
            try { release.SendEvent(up); }
            finally { proof=true; }
            RefreshScreen();
            if(panel!=Panel.Title || playing) throw new Exception("Reveal selected Play");
        }

        ProofAction CheckInterfaceMotion(int step)
        {
            // Check the rendered alpha channel. Toolkit can retain a nearly identical tint.
            byte LogoAlpha()
            {
                var mark=artLayer.Query<UnityEngine.UIElements.Image>().ToList()
                    .FindLast(image=>image.image==lanternTitle);
                if(mark==null) throw new Exception("Missing lantern illustration");
                return ((Color32)mark.tintColor).a;
            }
            bool record=step<=3 && Environment.GetEnvironmentVariable("VALLEY_MENU_FRAMES")=="1";
            if(record)
                Shot($"Fade{Mathf.RoundToInt(daylight*1000):D4}");
            switch(step)
            {
                case 1:
                    reduced=false;
                    saved=null;
                    Application.targetFrameRate=60;
                    RefreshScreen();
                    if(hitLayer.Q<ScreenAction>("Play")!=null) throw new Exception("Hidden Play target");
                    if(!artLayer.Query<UnityEngine.UIElements.Label>().ToList().Exists(label=>label.text.Contains(VersionLabel)))
                        throw new Exception("Missing version before menu reveal");
                    if(LogoAlpha()!=0) throw new Exception("Premature lantern title");
                    Shot("Daylight");
                    break;
                case 2:
                    RefreshScreen();
                    if(daylight<=3)
                    {
                        if(hitLayer.Q<ScreenAction>("Play")!=null) throw new Exception("Early menu action");
                        byte alpha=LogoAlpha();
                        if(daylight<=1 && alpha!=0 || daylight>=1.8f && alpha!=255 ||
                            daylight>1.3f && daylight<1.5f && (alpha<75 || alpha>180))
                            throw new Exception($"Daylight title at {daylight}s had alpha {alpha}");
                    }
                    if(daylight<3.3f) { frame--; break; }
                    if(titleArt.style.opacity.value<=0 || titleArt.style.opacity.value>=1)
                        throw new Exception("Missing menu fade");
                    Shot("Fading");
                    break;
                case 3:
                    if(daylight<(record ? 6 : 3.6f)) { frame--; break; }
                    if(LanternLight(1,true)!=LanternLight(2,true) || LanternLight(1,false)==LanternLight(2,false))
                        throw new Exception("Lantern motion preference");
                    if(Screen.height>Screen.width && hitLayer.Q<ScreenAction>("Play").key.Item1.yMin<H-190)
                        throw new Exception("Portrait actions must sit below the bridge");
                    Shot("Menu");
                    break;
                case 4:
                    if(titleArt.style.opacity.value!=1) throw new Exception("Incomplete menu");
                    hiddenPlayPoint=hitLayer.Q<ScreenAction>("Play").worldBound.center;
                    daylight=.25f;
                    break;
                case 5:
                    PressThroughOpening(hiddenPlayPoint);
                    if(LogoAlpha()!=255) throw new Exception("Skipped menu needs its title");
                    daylight=0;
                    reduced=true;
                    RefreshScreen();
                    if(LogoAlpha()!=255 || titleArt.style.opacity.value!=1 || hitLayer.Q<ScreenAction>("Play")==null)
                        throw new Exception("Reduced menu");
                    reduced=false;
                    daylight=3.25f;
                    GuestAction("Play");
                    GuestAction("Back");
                    if(LogoAlpha()!=255 || titleArt.style.opacity.value!=1) throw new Exception("Replayed daylight");
                    GuestAction("Play");
                    if(panel!=Panel.Landscapes) throw new Exception("Rapid Play and Back");
                    break;
                case 6: Shot("JourneyOpening"); break;
                case 20:
                    Shot("Journey");
                    break;
                case 21:
                    GuestAction("Grassy Highlands");
                    GuestAction("Start as Runa");
                    if(InFilm) SkipOpening();
                    RefreshScreen();
                    if(!playing || panel!=Panel.Map) throw new Exception("Immediate solo entry");
                    break;
                case 22:
                    if(JournalInset(true,.045f)!=1 || JournalInset(false,.045f)!=0)
                        throw new Exception("Icon pressure");
                    reduced=true;
                    if(JournalInset(true,.09f)!=0) throw new Exception("Reduced icon");
                    reduced=false;
                    break;
                case 23:
                    GuestAction("Journal");
                    GuestAction("Back");
                    if(panel!=Panel.Map || panelArt.childCount!=0) throw new Exception("Dismiss journal");
                    GuestAction("Journal");
                    if(panel!=Panel.Lantern || innPage!=InnPage.Journal)
                        throw new Exception("Reopen journal");
                    break;
                case 25:
                    if(panelArt.resolvedStyle.opacity<.999f) throw new Exception("Journal fading over scenery");
                    Shot("JournalOpening");
                    break;
                case 44: Shot("Journal"); break;
                case 45:
                    GuestAction("Back");
                    reduced=true;
                    GuestAction("Journal");
                    if(!panelArt.ClassListContains("instant")) throw new Exception("Reduced journal");
                    Shot("StillJournal");
                    break;
                case 46:
                    GuestAction("Back");
                    reduced=false;
                    StartSettlementProof();
                    EnterRoom(town.Sites[0]);
                    break;
                case 47:
                    RoomTap(world.ChestLidPixel(visit.House.StoreCell));
                    UseFurniture();
                    if(panel!=Panel.Chest || !visit.Shared) throw new Exception("Public chest");
                    break;
                case 49: Shot("ChestOpening"); break;
                case 72:
                    if(world.LidProgress<.99f) throw new Exception("Chest did not open");
                    Shot("Chest");
                    break;
                case 73: Back(); break;
                case 76:
                    if(panel!=Panel.Room || world.LidProgress>=1) throw new Exception("Chest did not close");
                    Shot("Closing");
                    break;
                case 77:
                    reduced=true;
                    UseFurniture();
                    break;
                case 78:
                    if(world.LidProgress!=1) throw new Exception("Reduced chest open");
                    Back();
                    break;
                case 79:
                    if(world.LidProgress!=0) throw new Exception("Reduced chest close");
                    reduced=false;
                    break;
                case 80:
                    int cell=visit.House.StoreCell+2*visit.Width;
                    RoomTap(world.ChestLidPixel(cell));
                    if(!visit.Toggle(cell)) throw new Exception("Switch to private chest");
                    world.RoomFrame(visit,-1,false,0,reduced);
                    UseFurniture();
                    if(panel!=Panel.Chest || visit.Shared) throw new Exception("Private chest");
                    break;
                case 81:
                    if(world.LidProgress<=0 || world.LidProgress>=1) throw new Exception("Private lid");
                    Back();
                    break;
                case 110:
                    if(world.LidProgress!=0 || panel!=Panel.Room) throw new Exception("Interrupted lid");
                    Shot("Room");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckAdventureUi(int step)
        {
            void PressDialog(string name)
            {
                SyncDialog();
                SubmitButton(dialogRoot.Q<Button>(name) ?? throw new Exception("Missing "+name));
                SyncDialog();
            }
            switch(step)
            {
                case 1:
                    BeginRunaProof(true);
                    Open(Panel.Tutorials);
                    Shot("OnFoot");
                    break;
                case 2:
                    GuestAction("Iron tools");
                    if(town.Tutorial!=Lesson.Iron) throw new Exception("Iron lesson");
                    Open(Panel.Tutorials);
                    GuestAction("End tutorial");
                    if(town.Tutorial!=Lesson.Off || panel!=Panel.Map) throw new Exception("End lesson");
                    neighbour=town.Controlled;
                    Open(Panel.Trades);
                    Shot("Mastery");
                    break;
                case 3:
                    GuestAction("Back to pack");
                    if(panel!=Panel.Pack) throw new Exception("Mastery exit");
                    Map();
                    Village();
                    Open(Panel.Tutorials);
                    Shot("VillageHelp");
                    break;
                case 4:
                    GuestAction("Back to free play");
                    if(panel!=Panel.Map || !Save()) throw new Exception("Save after help");
                    Settings();
                    break;
                case 5:
                    if(!saveStatus.text.Contains(SavedValleyLabel)) throw new Exception("Checkpoint context "+saveStatus.text);
                    Shot("Checkpoint");
                    break;
                case 6:
                    PressDialog("Lighting");
                    break;
                case 7: Shot("Lighting"); break;
                case 8:
                    PressDialog("Close");
                    PressDialog("Restore save");
                    if(panel!=Panel.Map || !overview) throw new Exception("Expected village restore");
                    site=0;
                    Open(Panel.Remove);
                    break;
                case 9:
                    if(dialogRoot.Q<Button>("Confirm").enabledSelf) throw new Exception("Protected hall");
                    Shot("Protected");
                    break;
                case 10:
                    PressDialog("Go back");
                    if(panel!=Panel.Map) throw new Exception("Keep hall");
                    ConfirmFrom(Panel.StartOver);
                    break;
                case 11: Shot("Replace"); break;
                case 12:
                    var checkpoint=saved;
                    PressDialog("Go back");
                    if(panel!=Panel.Map || saved!=checkpoint) throw new Exception("Keep checkpoint");
                    break;
            }
            return ProofAction.Hold;
        }

        void CheckConfirmationCancel()
        {
            SyncDialog();
            if(dialogRoot.Q<UnityEngine.UIElements.Button>("Confirm")?.enabledSelf!=true)
                throw new Exception("Missing confirmation");
            Back();
            SyncDialog();
            if(panel!=Panel.Title || dialogRoot.childCount!=0) throw new Exception("Confirmation cancel");
        }

        ProofAction CheckSatinMenu(int step)
        {
            switch(step)
            {
                case 1: saved=null; Shot("Fresh"); break;
                case 2: trial=Trial.Space; Shot("Trial"); break;
                case 3:
                    GuestAction("Regular game");
                    GuestAction("Settings");
                    if(panel!=Panel.Settings) throw new Exception("Title settings");
                    dialogRoot.Q<Button>("Back").Focus();
                    Shot("Settings");
                    break;
                case 4:
                    Back();
                    GuestAction("Play");
                    if(panel!=Panel.Landscapes || hitLayer.Q<ScreenAction>("Start as Runa")!=null)
                        throw new Exception("Map first");
                    GuestAction("River Meadow");
                    if(panel!=Panel.Journey || highlands) throw new Exception("Start a fresh journey");
                    var upper=hitLayer.Q<ScreenAction>("Start as Runa").key.Item1;
                    var lower=hitLayer.Q<ScreenAction>("Start with a village").key.Item1;
                    if(upper.x!=lower.x || upper.width!=lower.width || !Mathf.Approximately(upper.yMax,lower.y))
                        throw new Exception("Journey rows must meet at the divider");
                    Shot("Journey");
                    break;
                case 5:
                    GuestAction("Back");
                    if(panel!=Panel.Landscapes || highlands || playing) throw new Exception("Back to maps");
                    GuestAction("Back");
                    if(panel!=Panel.Title || playing) throw new Exception("Leave journey setup");
                    GuestAction("Play");
                    GuestAction("Grassy Highlands");
                    GuestAction("Start as Runa");
                    if(!playing || !Save()) throw new Exception("Save menu journey");
                    ClearScene();
                    Open(Panel.Title);
                    Shot("Saved");
                    break;
                case 6:
                    GuestAction("New valley");
                    if(panel!=Panel.StartOver) throw new Exception("New valley needs confirmation");
                    CheckConfirmationCancel();
                    break;
                case 7:
                    GuestAction("Continue");
                    if(!playing || !town.SeekingHome) throw new Exception("Continue Runa");
                    ClearScene();
                    Open(Panel.Title);
                    saved=null;
                    GuestAction("Play");
                    GuestAction("River Meadow");
                    GuestAction("Easy");
                    GuestAction("Start with a village");
                    if(!playing || panel!=Panel.Planner || town.Mode!=Difficulty.Easy)
                        throw new Exception("Start an Easy village");
                    break;
            }
            return ProofAction.Hold;
        }

        void CheckSettingsGap(string lastSwitch,string action)
        {
            var above=dialogRoot.Q<Button>(lastSwitch);
            var below=dialogRoot.Q<Button>(action);
            if(above==null || below==null) throw new Exception("Missing Settings rows for "+action);
            float gap=below.worldBound.yMin-above.worldBound.yMax;
            if(float.IsNaN(gap) || Mathf.Abs(gap-8)*dialogSettings.scale>1.1f)
                throw new Exception($"Settings gap above {action} was {gap}, expected 8");
        }

        void CheckOrdinarySettings()
        {
            if(panel!=Panel.Settings || playing || dialogRoot.Q<Button>("Scenarios")!=null ||
                dialogRoot.Q<Button>("About & roadmap")==null || dialogRoot.Q<Button>("Back")==null)
                throw new Exception("Expected ordinary title settings without developer trials");
        }

        void CheckRetainedTitle()
        {
            var play=hitLayer.Q<ScreenAction>("Play");
            if(play==null) throw new Exception("Missing Toolkit Play button");
            var painting=artLayer[0];
            int count=artLayer.childCount;
            RefreshScreen();
            if(hitLayer.Q<ScreenAction>("Play")!=play || artLayer[0]!=painting || artLayer.childCount!=count)
                throw new Exception("Unstable title elements");
            var settings=hitLayer.Q<ScreenAction>("Settings");
            if(hitLayer.Q<ScreenAction>("About & roadmap")!=null || settings==null ||
                settings.key.Item1.yMin-play.key.Item1.yMax>12)
                throw new Exception("Settings must follow Play directly");
            SubmitButton(settings);
            RefreshScreen();
            if(panel!=Panel.Settings) throw new Exception("Title settings");
            var row=dialogRoot.Q<Button>("Village hints");
            var track=row.Q(className:"track");
            bool before=hints;
            SubmitButton(row);
            if(hints==before || track.ClassListContains("on")!=hints)
                throw new Exception("Settings switch did not follow its value");
            SubmitButton(row);
            if(hints!=before || track.ClassListContains("on")!=before)
                throw new Exception("Settings switch did not restore its value");
            CheckOrdinarySettings();
            var guide=dialogRoot.Q<Button>("About & roadmap");
            SubmitButton(guide);
            RefreshScreen();
            if(panel!=Panel.Roadmap || guide.panel!=null || pending!=null)
                throw new Exception("Toolkit guide navigation or stale action");
            Debug.Log("VALLEY retained title reuse, submit and teardown passed");
        }

        ProofAction CheckLanternDay(int step)
        {
            if(step<=14) return CheckMeadow(step);
            void Press(string caption)
            {
                RefreshScreen();
                SubmitButton(hitLayer.Q<ScreenAction>(caption) ?? throw new Exception($"Missing {caption} at {step} on {panel} {innPage}"));
                RefreshScreen();
            }
            void Door()
            {
                Press("Journal");
                Press("River lamp"); Press("Runa’s day");
                Press("Lantern Inn");
            }
            void Evening()
            {
                Door();
                Press("Read tonight’s invitation");
                Press("Accept tonight");
                Press("Lantern Inn");
                Press("Wait until 18:00 · Time passes");
                Press("Join the table");
                Press("Who’s here? Any news or rumours?"); Press("Company");
                Press("Next neighbour");
                Press("Invite Erik");
                Press("Wait for company · Time passes");
                Press("Sit with Erik");
            }
            switch(step)
            {
                case 15:
                    StartValley(saved);
                    town.SetPlanning(false);
                    Advance(20);
                    if(!town.HallReady || town.MoveTo(town.InnX,town.InnZ+1)!="") throw new Exception("Leave for the inn");
                    for(int i=0;i<25 && town.HasTarget;i++) Advance(1);
                    town.SleepAtInn();
                    world.Focus(town.InnX,town.InnZ);
                    zoom=world.Size=Mathf.Max(3.2f,2.1f/Aspect);
                    toast="";
                    Shot("Needs");
                    break;
                case 16:
                    Door();
                    Press("Could we talk for a while?"); Press("Food & work");
                    Press("Cook · 6s for 3 coins");
                    Advance(2);
                    if(town.KitchenTicks<=0 || !Save()) throw new Exception("Save at work");
                    StartValley(saved);
                    Advance(5);
                    Door();
                    Press("Could we talk for a while?"); Press("Food & work");
                    Press("Stew · 2 coins");
                    if(town.Purse!=1) throw new Exception("Stew from personal earnings");
                    Shot("Kitchen");
                    break;
                case 17:
                    Press("Back");
                    Press("Back");
                    Evening();
                    if(town.SeatedGuest?.InnTalks!=1 || !Save()) throw new Exception("First conversation");
                    Shot("Boat");
                    break;
                case 18:
                    Press("Back to table");
                    Press("Edda");
                    Press("Ask about the river");
                    Press("Back");
                    Press("Who’s here? Any news or rumours?"); Press("Rumours");
                    Press("Accept the merchant’s lamp");
                    Press("Walk to Signe");
                    Advance(20);
                    Press("Journal");
                    Press("River lamp"); Press(LampLabel);
                    Press("Hang the lamp");
                    if(town.Beacon!=BeaconJob.Lit || !Save()) throw new Exception("Beacon placed");
                    world.Focus(town.PostX,Town.PostZ);
                    Shot("Beacon");
                    break;
                case 19:
                    Press("Return to Edda");
                    Advance(20);
                    Press("Journal");
                    Press("River lamp"); Press(LampLabel);
                    Press("Collect 5 coins");
                    if(town.Purse!=6 || !town.SleepAtInn() || !Save()) throw new Exception("Reward");
                    StartValley(saved);
                    world.Focus(town.InnX,town.InnZ);
                    Evening();
                    if(town.SeatedGuest?.InnTalks!=2) throw new Exception("Recognise Erik");
                    Shot("Return");
                    break;
                case 20:
                    Press("Back to table");
                    Press("Edda");
                    Press("Ask about the river");
                    Press("Listen to Edda’s plans");
                    Shot("Advice");
                    break;
                case 21:
                    Press("Stew costs 1 coin instead of 2");
                    if(town.StewPrice!=1 || !Save()) throw new Exception("Agree a new price");
                    Shot("Friend");
                    break;
                case 22:
                    CloseTrail();
                    Press("Journal");
                    Press("River lamp"); Press("Runa’s day");
                    Shot("Care");
                    break;
                case 23:
                    Press("Back");
                    Press("Back");
                    int snacks=town.Snacks;
                    ExecuteMap(MapCommand.Role,0);
                    Advance(.2f);
                    if(town.GuidingHero || town.Snacks!=snacks || !Save()) throw new Exception("No automatic snack");
                    StartValley(saved);
                    ExecuteMap(MapCommand.Role,0);
                    if(!town.GuidingHero || town.Snacks!=snacks) throw new Exception("Reclaim without upkeep");
                    break;
            }
            return ProofAction.Advance;
        }

        void CheckDock()
        {
            RefreshScreen();
            var journal=hitLayer.Q<ScreenAction>("Journal") ?? throw new Exception("Missing journal");
            var book=journal.key.Item1;
            if(book.xMax!=W-64 || book.center.y!=36 || hitLayer.Q<ScreenAction>("Sky clock")==null ||
                hitLayer.Q<ScreenAction>("Settings")==null ||
                town.Workers[town.Controlled].Task!=Work.Fishing &&
                (hitLayer.Q<ScreenAction>(FieldBook)==null || hitLayer.Q<ScreenAction>("Pack")==null ||
                    PhoneField && hitLayer.Q<ScreenAction>("Build")==null))
                throw new Exception("Keep the clock, journal, settings and dock across founding");
            if(hitLayer.Q<ScreenAction>("Runa’s day")!=null)
                throw new Exception("Keep care in the journal and the map clear");
        }

        ProofAction CheckRoleTab(int step)
        {
            void Gesture(float dx,float dy)
            {
                var tab=roleKey ?? throw new Exception("Missing destination tab");
                var point=tab.worldBound.center;
                if(tab.key.Item1.y!=66 || W-tab.key.Item1.xMax>8 || screen.panel.Pick(point)!=tab) throw new Exception("Tab is covered");
                var mouse=new Event { type=EventType.MouseDown, button=0, mousePosition=point };
                using var down=PointerDownEvent.GetPooled(mouse);
                down.target=tab;
                mouse.type=EventType.MouseUp;
                mouse.mousePosition+=new Vector2(dx,dy);
                using var up=PointerUpEvent.GetPooled(mouse);
                up.target=tab;
                proof=false;
                try { tab.SendEvent(down); tab.SendEvent(up); }
                finally { proof=true; }
                RefreshScreen();
            }

            switch(step)
            {
                case 1:
                    highlands=true;
                    StartMeadow(true);
                    GuestAction("I’ll build");
                    toast="";
                    break;
                case 2:
                case 5:
                    roleKey.Focus();
                    break;
                case 3:
                    if(Personal || !showVillage || roleKey==null) throw new Exception("Missing founded toolbar");
                    if(roleKey.panel.focusController.focusedElement!=roleKey || roleKey.resolvedStyle.borderTopWidth!=0)
                        throw new Exception("Highlight the curved Runa face, not the rectangular gesture area");
                    Shot("Village");
                    break;
                case 4:
                    Gesture(0,40);
                    if(Personal) throw new Exception("Vertical movement switched views");
                    Gesture(0,0);
                    if(!Personal || !framingResident) throw new Exception("Tap to guide Runa");
                    UpdatePresentation(0,1,false);
                    break;
                case 6:
                    CheckNavigationRow();
                    Shot("Runa");
                    break;
                case 7:
                    float size=world.Size;
                    Gesture(-120,3);
                    if(Personal || !framingHall || town.Planning || town.HasTarget)
                        throw new Exception("Swipe to village");
                    UpdatePresentation(0,1,false);
                    if(world.Size!=size || Vector2.Distance(world.Centre,new Vector2(town.HallX,town.HallZ))>.05f)
                        throw new Exception("Frame hall without zoom");
                    break;
                case 9:
                    if(!RoleShortcut()) throw new Exception("Role shortcut unavailable");
                    RefreshScreen();
                    if(!Personal || town.HasTarget) throw new Exception("Shortcut did not switch");
                    break;
                case 10:
                    hitLayer.Q<ScreenAction>("Sky clock").Focus();
                    break;
                case 11:
                    if(roleKey.panel.focusController.focusedElement!=hitLayer.Q<ScreenAction>("Sky clock"))
                        throw new Exception("Focus did not move to clock");
                    Shot("ClockFocus");
                    break;
                case 12:
                    Gesture(100,-3);
                    if(Personal) throw new Exception("Return swipe");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckNearby(int step)
        {
            if(step<=2) return CheckMeadow(step,leaveMail:true);
            if(step==6)
            {
                if(!PhoneField) GuestAction(FieldBook);
                GuestAction("Build");
                Shot("CampChoices");
                return ProofAction.Hold;
            }
            if(step==7)
            {
                GuestAction("Shelter");
                if(town.HasStop || town.Timber!=1) throw new Exception("Preview spent the log");
                Shot("ShelterPreview");
                return ProofAction.Hold;
            }
            if(step==8) GuestAction("Cancel");
            if(step==9)
            {
                GuestAction(FieldBook);
                GuestAction("Build");
                GuestAction("Sleep");
                Shot("SleepPreview");
                return ProofAction.Hold;
            }
            if(step==10) GuestAction("Back");
            if(step>=10) step-=3;
            else if(step==8) step=6;
            if(step==20 || step==21)
            {
                RefreshScreen();
                if(step==20)
                {
                    GuestAction("Sky clock");
                    GuestAction("Daily report");
                    if(panel!=Panel.Daily || !Personal) throw new Exception("Daily report from Runa’s clock");
                    Back();
                    GuestAction(FieldBook);
                    GuestAction("People");
                    if(!Personal || panel!=Panel.People) throw new Exception("Roster as Runa");
                    GuestAction("Free time");
                    if(!Personal || panel!=Panel.FreeTime) throw new Exception("Runa can see the schedule");
                    GuestAction("Done");
                    Back();
                    GuestAction(FieldBook);
                    GuestAction(PhoneField ? "Reports" : "Overview");
                    if(!Personal || panel!=Panel.Ledger) throw new Exception("Overview as Runa");
                    Back();
                    RefreshScreen();
                    var village=hitLayer.Q<ScreenAction>("Village view");
                    if(village==null || village.key.Item1!=RoleBounds || hitLayer.Q<ScreenAction>("Runa")!=null)
                        throw new Exception("Only the destination under navigation");
                    GuestAction("Village view");
                }
                else
                {
                    GuestAction("Journal");
                    if(panel!=Panel.Lantern || innPage!=InnPage.Journal || Personal) throw new Exception("Journal as Village");
                    string letter="Edda · Tonight at the Lantern";
                    int invited=town.InvitedDay;
                    GuestAction(town.Unread(Letter.Edda) ? MailLabel : "Archive");
                    GuestAction(letter);
                    if(innPage!=InnPage.Read || town.Unread(Letter.Edda) || town.InvitedDay!=invited ||
                        hitLayer.Q<ScreenAction>("Accept tonight")!=null) throw new Exception("Read without accepting");
                    Back();
                    Back();
                    GuestAction("Archive");
                    GuestAction(letter);
                    if(innPage!=InnPage.Read || Personal) throw new Exception("Archive in Village");
                    Back();
                    Back();
                    Back();
                    if(panel!=Panel.Map || Personal) throw new Exception("Return from journal as Village");
                    GuestAction("Sky clock");
                    bool previous=paused;
                    GuestAction(paused ? "Play" : "Pause");
                    if(paused==previous) throw new Exception("Pause in Village");
                    GuestAction(paused ? "Play" : "Pause");
                    int before=speed;
                    for(int i=0;i<3;i++) GuestAction($"Speed · {speed}×");
                    if(speed!=before) throw new Exception("Speed cycle in Village");
                    GuestAction("Daily report");
                    if(panel!=Panel.Daily || Personal) throw new Exception("Report as Village");
                    Back();
                    GuestAction("Play as Runa");
                    GuestAction("Village view");
                    GuestAction("Journal");
                    GuestAction("River lamp");
                    GuestAction("Play as Runa");
                    if(!Personal || panel!=Panel.Lantern || innPage!=InnPage.Journal)
                        throw new Exception("Play as Runa to use personal activities");
                    GuestAction("River lamp"); GuestAction("Runa’s day");
                    Back();
                    Back();
                }
                RefreshScreen();
                if(town.HasTarget || town.Planning || world.Size!=zoom) throw new Exception("Switch changed orders or scale");
                if(step==20)
                {
                    if(Personal || hitLayer.Q<ScreenAction>("Journal")?.key.Item1!=new Rect(W-114,12,50,48) ||
                        hitLayer.Q<ScreenAction>("Settings")?.key.Item1!=new Rect(W-58,12,48,48) ||
                        hitLayer.Q<ScreenAction>("Sky clock")?.key.Item1!=new Rect(10,6,156,60) ||
                        hitLayer.Q<ScreenAction>("Map")?.key.Item1!=new Rect(W-166,14,44,44) ||
                        hitLayer.Q<ScreenAction>("Play as Runa")?.key.Item1!=RoleBounds)
                        throw new Exception("Village must keep the Meadow header");
                    Shot("VillageRole");
                }
                else
                {
                    CheckDock();
                    Shot("Returned");
                }
                return ProofAction.Hold;
            }
            if(step>21) step-=2;
            if(step is >=3 and <=5 or >=20 and <=22)
            {
                int phase=step<6 ? step-3 : step-20;
                steering=phase==1;
                if(steering)
                {
                    if(BootTouch(Vector2.right*60,true,false,Time.unscaledTime) || introducePace)
                        throw new Exception("First drag must dismiss the hint without swallowing movement");
                    SteerStick(Vector2.right*60,1f/60);
                }
                else stickInput=Vector2.zero;
                RefreshScreen();
                CheckDock();
                if(step<6 && (hitLayer.Q<ScreenAction>("Later")!=null ||
                    hitLayer.Q<ScreenAction>("Journal")==null || town.UnreadLetters!=2))
                    throw new Exception("Steering interrupted the quiet journal");
                if(StickCentre!=new Vector2(70,H-70) || steering && thumb.x!=36)
                    throw new Exception("Anchor the base beside the dock");
                if((artLayer.Q<PaceDial>()!=null)!=ShowProofStick)
                    throw new Exception("Show steering only on touch layouts");
                if(ShowProofStick && W<=452 && (artLayer.Q<KitSurface>()!=null ||
                    (hitLayer.Q<ScreenAction>("Choose work")!=null)==town.SoloJourney))
                    throw new Exception("Keep the dial separate across founding. Only villagers have Work.");
                Shot((step<6 ? "Solo" : "Founded")+(phase==0 ? "Rest" : steering ? "Drag" : "Release"));
                return ProofAction.Hold;
            }
            if(step<=19) return CheckMeadow(step-3);
            step-=6;
            RefreshScreen();
            if(step==17)
            {
                // Hauling schedules vary with mill stock. Wait for a real greeting at the hall.
                for(int second=0;second<120 && !town.Workers.Exists(town.CanGreet);second++)
                    Advance(1);
                RefreshScreen();
                int letters=town.UnreadLetters,rate=speed;
                bool stopped=paused;
                GuestAction("Journal");
                if(panel!=Panel.Lantern || innPage!=InnPage.Journal || town.UnreadLetters!=letters ||
                    paused!=stopped || speed!=rate || !town.GuidingHero) throw new Exception("Open journal only");
                Back();
                CheckDock();
                var door=hitLayer.Q<ScreenAction>("Enter Village hall");
                var person=hitLayer.Q<ScreenAction>("Neighbours") ??
                    hitLayer.Q<ScreenAction>("Meet "+town.Workers.Find(town.CanGreet)?.Name);
                if(door==null || person==null || door.key.Item1.Overlaps(person.key.Item1) ||
                    hitLayer.Q<ScreenAction>("Next nearby")!=null) throw new Exception("Separate door and conversation");
                var owner=town.Workers[town.Controlled];
                if(!town.MoveSlot(0,4)) throw new Exception("Move tool to fifth slot");
                RefreshScreen();
                CheckDock();
                QuickSelect(4);
                if(owner.Selected!=4 || owner.Equipped!=4 || hitLayer.Q<ScreenAction>("Slot 1")!=null)
                    throw new Exception("Keep keyboard shortcuts without an equipment row");
                Shot("Meet");
            }
            if(step==18)
            {
                var owner=town.Workers[town.Controlled];
                for(int i=0;i<QuickCount;i++)
                    if(owner.Slots[i].Empty) owner.Slots[i]=new PackSlot {Good=Good.Log,Count=1};
                RefreshScreen();
                var first=hitLayer.Q<ScreenAction>("Pack").key.Item1;
                if(first.Overlaps(new Rect(StickCentre.x-61,StickCentre.y-61,122,122)))
                    throw new Exception("Full bar obscures movement");
                Shot("FullBar");
            }
            if(step==19)
            {
                SubmitButton(hitLayer.Q<ScreenAction>("Enter Village hall"));
                RefreshScreen();
                if(panel!=Panel.Room) throw new Exception("Door failed");
            }
            return ProofAction.Hold;
        }

        ProofAction CheckWish(int step)
        {
            switch(step)
            {
                case 1:
                    var village=Town.NewVillage(9,Difficulty.Easy);
                    village.Trees.Clear();
                    village.SetHaulers(0);
                    village.SetStock(Good.Plank,8);
                    village.SetStock(Good.Bread,8);
                    village.Berries=village.Fish=4;
                    if(!village.Place(Kind.Woodcutter,-4,5)) throw new Exception("Place woodland destination");
                    StartValley(null,village);
                    ExecuteMap(MapCommand.Role,0);
                    Advance(28);
                    break;
                case 2:
                    if(!town.Sites[1].Complete || !town.AtHall) throw new Exception("Wait for a free afternoon");
                    OpenNeighbour(0);
                    if(town.Workers[0].WishDay!=0 || outing.Place!=town.Sites[1])
                        throw new Exception("Show the wish before setting out");
                    Shot("Wish");
                    break;
                case 3:
                    Back();
                    if(panel!=Panel.Map || town.Workers[0].Talks!=0) throw new Exception("Leave without speaking");
                    OpenNeighbour(0);
                    GuestAction("Say hello");
                    GuestAction("Suggest a walk");
                    Advance(1);
                    if(town.Workers[0].WishDay!=0) throw new Exception("Starting is not completing");
                    Shot("SetOut");
                    break;
                case 4:
                    Advance(20);
                    if(town.Workers[0].WishDay!=1 || !town.AssignBuilder(1,0) || !Save())
                        throw new Exception("Remember the walk before changing jobs");
                    break;
                case 5:
                    StartValley(saved);
                    Advance(Town.DaySeconds);
                    if(town.Profession(town.Workers[0])!="Builder") throw new Exception("Restore the new job");
                    OpenNeighbour(0);
                    Shot("Fulfilled");
                    break;
                case 6:
                    GuestAction("Say hello");
                    GuestAction("Close");
                    Advance(Town.DaySeconds);
                    OpenNeighbour(0);
                    GuestAction("Say hello");
                    var reply=town.ConversationWith(town.Workers[0]);
                    if(!reply.Contains("Erik") || !reply.Contains("day 1")) throw new Exception("Lost the first walk");
                    Shot("Recalled");
                    break;
                case 7:
                    GuestAction("Close");
                    if(!town.GuidingHero || panel!=Panel.Map) throw new Exception("Return to Runa");
                    return ProofAction.Finish;
            }
            return ProofAction.Hold;
        }

        void CheckLeadChoice(string name)
        {
            RefreshScreen();
            var choice=hitLayer.Q<ScreenAction>(name) ?? throw new Exception("Missing lead "+name);
            var plates=artLayer.Query<GamePlate>(className:"honey").ToList();
            plates.AddRange(panelArt.Query<GamePlate>(className:"honey").ToList());
            if(plates.Count!=1 || plates[0].style.top.value.value!=choice.key.Item1.y ||
                plates[0].style.left.value.value!=choice.key.Item1.x)
                throw new Exception($"Expected one lead choice for {name}, found {plates.Count}");
        }

        ProofAction CheckFriends(int step)
        {
            if(step<=16) return CheckMeadow(step);
            void Press(string caption)
            {
                SubmitButton(hitLayer.Q<ScreenAction>(caption) ?? throw new Exception("Missing friends action: "+caption));
                RefreshScreen();
            }
            void Book()
            {
                RefreshScreen();
                Press("Journal");
                Press(MailLabel);
                Press("Village · Meet your neighbours");
                Press("Neighbour book");
            }
            if(step==17)
            {
                world.Refresh(0,true);
                Pick(world.WorkerPoint(1));
                RefreshScreen();
                if(pickedNeighbour!=town.Workers[1] || town.HasTarget) throw new Exception("Select Erik in the world");
                Shot("Picked");
                return ProofAction.Hold;
            }
            switch(step-1)
            {
                case 17:
                    var erik=town.Workers[1];
                    var pixel=world.WorkerPoint(1);
                    GuestAction("Cancel");
                    if(pickedNeighbour!=null || town.HasTarget) throw new Exception("Dismiss a portrait");
                    Pick(pixel);
                    GuestAction("View "+erik.Name);
                    if(panel!=Panel.Friends || bookIndex!=1 || erik.Talks!=0 || town.HasTarget)
                        throw new Exception("Inspect without greeting or walking");
                    GuestAction("Close");
                    town.Suspend(1);
                    town.Suspend(2);
                    town.SetHaulers(0);
                    if(!town.Place(Kind.Cottage,-4,5)) throw new Exception("Plan a cottage beside the lane");
                    Advance(Town.DaySeconds-town.DayTick/20f+70);
                    if(!town.Sites[3].Complete) throw new Exception("Finish the cottage");
                    RefreshScreen();
                    if(hitLayer.Q<ScreenAction>("Neighbours")!=null) Press("Neighbours");
                    Press("Meet "+town.Workers[0].Name);
                    if(panel!=Panel.Friends || bookIndex!=0) throw new Exception("Choose a neighbour");
                    if(town.Workers[0].Talks!=0) throw new Exception("No automatic greeting");
                    Press("Say hello");
                    if(town.Workers[0].Talks!=1) throw new Exception("Speak in person");
                    if(town.Housemate(town.Workers[0])!="Erik" ||
                        !town.ConversationWith(town.Workers[0]).Contains("stones"))
                        throw new Exception("Marta remembers her own path and household");
                    Shot("Marta");
                    break;
                case 18:
                    Press("Next");
                    CheckLeadChoice("Say hello");
                    Shot("Erik");
                    break;
                case 19:
                    Press("Suggest a walk");
                    if(town.Workers[0].Task!=Work.Visit || town.Workers[1].Task!=Work.Visit ||
                        town.Workers[0].SiteIndex!=3 || !town.GuidingHero) throw new Exception("Paired visit");
                    Advance(2);
                    toast="";
                    Shot("Walk");
                    break;
                case 20:
                    for(int i=0;i<80 && town.Workers[0].Timer==0;i++) Advance(.05f);
                    Advance(.6f);
                    if(town.Workers[0].Timer<=0 || !Save()) throw new Exception("Resume at the door");
                    Shot("Cottage");
                    break;
                case 21:
                    StartValley(saved);
                    Advance(14);
                    if(town.Meetings(town.Workers[0],town.Workers[1])<1 || !town.AtHall)
                        throw new Exception("Remember the visit");
                    Advance(Town.DaySeconds);
                    Book();
                    Press("Say hello");
                    if(town.Meetings(town.Workers[0],town.Workers[1])<2 || town.Workers[0].Talks!=2 || !Save())
                        throw new Exception("Friendship over two days");
                    if(!town.ConversationWith(town.Workers[0]).Contains("pine cone"))
                        throw new Exception("Return to the stone towers after reload");
                    Shot("Friends");
                    break;
                case 22:
                    Press("Follow Marta");
                    Press("Neighbour book");
                    if(panel!=Panel.Friends || bookIndex!=0) throw new Exception("Inspector to profile");
                    Press("Close");
                    break;
            }
            return ProofAction.Advance;
        }

        ProofAction CheckInn(int step)
        {
            if(step<=2) return CheckMeadow(step);
            void Press(string caption)
            {
                SubmitButton(hitLayer.Q<ScreenAction>(caption) ?? throw new Exception("Missing inn action: "+caption));
                RefreshScreen();
            }
            void FrameInn()
            {
                framingResident=false;
                world.Focus(town.InnX,town.InnZ);
                zoom=world.Size=Mathf.Max(3.2f,2.1f/Aspect);
                toast="";
            }
            switch(step)
            {
                case 3:
                    RefreshScreen();
                    Press("Journal");
                    Press("Unread · 2");
                    Press("Edda · Tonight at the Lantern");
                    Press("Back");
                    Press("Back");
                    Press("Back");
                    if(town.InvitedDay!=0 || !Save()) throw new Exception("Just read the invitation");
                    StartValley(saved);
                    RefreshScreen();
                    Press("Journal");
                    Press("Unread · 1");
                    if(hitLayer.Q<ScreenAction>("Edda · Tonight at the Lantern")!=null ||
                        hitLayer.Q<ScreenAction>("Signe · A place at supper")==null)
                        throw new Exception("Restore must preserve unread mail");
                    Press("Back");
                    Press("Archive");
                    Press("Edda · Tonight at the Lantern");
                    Press("Accept tonight");
                    Press("Walk to inn");
                    for(int i=0;i<25 && town.HasTarget;i++) Advance(1);
                    if(!town.AtInn || town.Visits!=0) throw new Exception("Arrive without joining");
                    RefreshScreen();
                    var sky=world.FieldClock();
                    if(!sky || !artLayer.Query<Image>().ToList().Exists(i=>i.image==sky))
                        throw new Exception("Show the live sky on the trail");
                    FrameInn();
                    Shot("LanternDay");
                    break;
                case 4:
                    RefreshScreen();
                    Press("Lantern Inn");
                    RefreshScreen();
                    if(!InPaintedInn || !artLayer.Query<Image>().ToList().Exists(i=>i.image && (i.image==innTall || i.image==innWide)))
                        throw new Exception("Meet Edda in the painted inn");
                    Press("Stairs");
                    if(innPage!=InnPage.Bed) throw new Exception("Inspect the bed");
                    Press("Back");
                    Press("Hearth");
                    if(innPage!=InnPage.Kitchen) throw new Exception("Inspect the kitchen");
                    Press("Back");
                    Press("Leave inn");
                    if(panel!=Panel.Map || !town.AtInn) throw new Exception("Back outside");
                    Press("Lantern Inn");
                    Press("Wait until 18:00 · Time passes");
                    if(!world.transform.Find("Lantern Inn/Evening gathering").gameObject.activeSelf)
                        throw new Exception("Light the lanterns while the invitation is open");
                    Press("Join the table");
                    Press("Back");
                    Advance(1);
                    FrameInn();
                    if(town.Visits!=1 || !world.transform.Find("Lantern Inn/Evening gathering").gameObject.activeSelf)
                        throw new Exception("Open the inn");
                    Shot("LanternNight");
                    break;
                case 5:
                    RefreshScreen();
                    Press("Lantern Inn");
                    Press("Return to table");
                    Press("Play Last Stone");
                    Press("Pick 2"); Press("Take 2"); replyUntil=Time.unscaledTime; RefreshScreen();
                    if(town.StonesLeft!=5 || !Save()) throw new Exception("Remember the board");
                    Shot("LastStone");
                    break;
                case 6:
                    StartValley(saved);
                    RefreshScreen();
                    Press("Lantern Inn");
                    Press("Return to table");
                    Press("Play Last Stone");
                    Press("Pick 1"); Press("Take 1"); replyUntil=Time.unscaledTime; RefreshScreen();
                    Press("Pick 3"); Press("Take 3"); replyUntil=Time.unscaledTime; RefreshScreen();
                    if(town.Wins!=1 || town.Games!=1) throw new Exception("Last stone wins");
                    Press("Back");
                    Press("Tell a story");
                    Press("My first morning on the road");
                    Press("Back");
                    Press("Back");
                    Press("Lantern Inn");
                    Press("Explore"); Press("Stairs");
                    Press($"Sleep until {town.WakeHour:00}:00");
                    if(town.Day!=2 || !town.SeekingHome || town.LastTale!=Tale.Road)
                        throw new Exception("Overnight stay before founding");
                    if(town.MoveTo(-4,1)!="") throw new Exception("Walk home");
                    Advance(16);
                    RefreshScreen();
                    Press(FieldBook);
                    Press("Build");
                    Press("Shelter");
                    Press("Build shelter");
                    Advance(6);
                    RefreshScreen();
                    Press("Journal");
                    Press(MailLabel);
                    Shot("Letters");
                    break;
                case 7:
                    Press("Marta · The cart is ready");
                    Press("Found village");
                    if(town.InvitationSent) throw new Exception("Reading mail called the cart");
                    Press("Confirm site");
                    Press("Call the cart");
                    Advance(4);
                    GuestAction("I’ll build");
                    Advance(20);
                    if(!town.HallReady || !Save()) throw new Exception("Village after the inn");
                    StartValley(saved);
                    if(town.GuidingHero && town.VillageJob) throw new Exception("Automatic job after founding");
                    for(int i=0;i<300 && !town.CanArrangePack;i++) Advance(.05f);
                    if(!town.CanArrangePack) throw new Exception("Runa still busy after founding: "+town.Workers[town.Player].Task);
                    RefreshScreen();
                    Press("Journal");
                    Press(MailLabel);
                    Press("Edda · Tonight at the Lantern");
                    Press("Accept tonight");
                    Press("Walk to inn");
                    for(int i=0;i<25 && town.HasTarget;i++) Advance(1);
                    FrameInn();
                    orders=true;
                    RefreshScreen();
                    Press("Village life");
                    Press("Lantern Inn");
                    Shot("ReturnToEdda");
                    break;
                case 8:
                    Press("Wait until 18:00 · Time passes");
                    Press("Join the table");
                    Press("Tell a story");
                    Press("The day we raised a village");
                    if(town.Visits!=2 || town.Wins!=1 || town.LastTale!=Tale.Home || !Save())
                        throw new Exception("Remember the traveller after founding");
                    Shot("VillageTale");
                    break;
                case 9:
                    Press("Back");
                    Press("Back");
                    Advance(20);
                    FrameInn();
                    break;
                case 10:
                case 11:
                case 12:
                case 13:
                    world.Turn(1,true);
                    FrameInn();
                    world.Refresh(0);
                    Shot("Fjord"+(step-9));
                    break;
                case 14:
                    zoom=world.Size=9;
                    world.Refresh(0);
                    Shot("FjordWide");
                    break;
            }
            return ProofAction.Advance;
        }

        // Fixed framing and 12 simulation seconds per image, including both endpoints.
        ProofAction CaptureVillage(int step)
        {
            if(step==1)
            {
                StartValley(null,Town.NewVillage(9,Difficulty.Normal,appointMayor:true));
                Centre();
                zoom=world.Size=Mathf.Max(11,10/Aspect);
            }
            else if(step<=302)
            {
                if(step>2) Advance(12);
                if(!overview || !town.Planning || age!=(step-2)*12)
                    throw new Exception($"Growth clock or role changed at {age}");
                if(step is 2 or 27 or 77 or 152 or 302)
                    Debug.Log($"VALLEY milestone {age}s {town.Villagers} residents {town.Beds} beds {town.Sites.Count} sites");
                Shot($"Growth{step-2:D3}");
            }
            else Debug.Log($"VALLEY growth {age}s {town.Villagers} residents {town.Beds} beds {town.Sites.Count} sites");
            return ProofAction.Hold;
        }

        ProofAction CheckVillageHelp(int step)
        {
            switch(step)
            {
                case 1:
                    StartValley(null,Town.NewVillage(9,Difficulty.Normal,appointMayor:true));
                    break;
                case 2:
                    Advance(Town.IdleDelay/20f);
                    if(!overview || !town.HelpingVillage || !Save()) throw new Exception("Save village help");
                    break;
                case 3:
                    StartValley(saved);
                    if(!town.HelpingVillage) throw new Exception("Restore village help");
                    ExecuteMap(MapCommand.Role,0);
                    if(!Personal || town.VillageJob || town.Workers[town.Player].Task!=Work.Manual)
                        throw new Exception("Interrupt before the cast");
                    Advance(18);
                    if(town.VillageJob || town.IdleTicks!=0 || !town.Planning) throw new Exception("Wait for player input");
                    CheckDock();
                    GuestAction("Village view");
                    for(int i=0;i<800 && town.ReelTicks==0;i++) Advance(.05f);
                    if(!town.HelpingVillage || town.ReelTicks==0) throw new Exception("Leave fishing to Village");
                    GuestAction("Play as Runa");
                    if(!Personal || town.HelpingVillage || !town.Reeling) throw new Exception("Join at the bank");
                    for(int i=0;i<500 && !town.ReelReady;i++) Advance(.05f);
                    if(!town.ReelReady || !Save()) throw new Exception("Reach the automatic reel window");
                    break;
                case 4:
                    StartValley(saved);
                    if(!Personal || town.HelpingVillage || !town.Reeling) throw new Exception("Restore personal reel");
                    FocusResident(true);
                    toast="";
                    break;
                case 5:
                    CheckDock();
                    if(hitLayer.Q<ScreenAction>("Stop")==null || hitLayer.Q<ScreenAction>("Take over")!=null)
                        throw new Exception("The player already owns the cast");
                    Shot("Joined");
                    break;
                case 6:
                    GuestAction("Reel");
                    if(town.HelpingVillage || town.ReelAttempt!=1 || !Save()) throw new Exception("Pull a joined line");
                    StartValley(saved);
                    GuestAction("Village view");
                    if(Personal || town.Reeling || hitLayer.Q<ScreenAction>("Reel")!=null || !Save())
                        throw new Exception("Village must not expose the reel");
                    StartValley(saved);
                    GuestAction("Play as Runa");
                    if(!town.Reeling || town.ReelAttempt!=1 || town.Reel()) throw new Exception("Duplicate pull after restore");
                    GuestAction("Stop");
                    if(town.VillageJob || !town.GuidingHero || town.ReelTicks!=0) throw new Exception("Yield to player");
                    Advance(18);
                    if(!Personal || town.HelpingVillage || town.IdleTicks!=0) throw new Exception("Retain player control");
                    CheckDock();
                    // In Village view Runa can help the timber crew between fishing trips.
                    StartValley(null,Town.NewVillage(0,Difficulty.Normal,appointMayor:true));
                    for(int i=0;i<240 && town.Workers[town.Player].Task!=Work.Chop;i++) Advance(.5f);
                    if(!town.HelpingVillage || town.Workers[town.Player].Task!=Work.Chop || !Save())
                        throw new Exception($"Missing timber work {town.Workers[town.Player].Task}");
                    break;
                case 7:
                    StartValley(saved);
                    if(!overview || !town.HelpingVillage) throw new Exception("Restore Village timber work");
                    world.Focus(town.Workers[town.Player].X,town.Workers[town.Player].Z);
                    toast="";
                    break;
                case 8:
                    Shot("Timber");
                    break;
                case 9:
                    for(int i=0;i<160 && town.Workers[town.Player].Cargo==Good.None;i++) Advance(.05f);
                    if(town.Workers[town.Player].Cargo!=Good.Log || !Save()) throw new Exception("Save loaded log");
                    break;
                case 10:
                    StartValley(saved);
                    ExecuteMap(MapCommand.Role,0);
                    var carrier=town.Workers[town.Player];
                    if(!Personal || carrier.Cargo!=Good.Log) throw new Exception("Keep the log on selection");
                    var rack=town.Sites[carrier.SiteIndex];
                    int logs=rack.Logs;
                    for(int i=0;i<800 && carrier.Cargo==Good.Log;i++)
                    {
                        logs=rack.Logs;
                        Advance(.05f);
                    }
                    if(carrier.Cargo!=Good.None || rack.Logs!=logs+1 || carrier.Task!=Work.Manual)
                        throw new Exception("Return control at the rack");
                    var gate=(carrier.X,carrier.Z);
                    Advance(18);
                    if((carrier.X,carrier.Z)!=gate || carrier.Task!=Work.Manual || town.VillageJob)
                        throw new Exception("Unrequested walk home");
                    CheckDock();
                    Shot("Rack");
                    break;
                case 11:
                    Village();
                    Advance(240*16);
                    if(!overview || town.Villagers<=12 || !Save()) throw new Exception($"Growth {town.Villagers}");
                    break;
                case 12:
                    StartValley(saved);
                    Centre();
                    zoom=world.Size=Mathf.Max(9,7/Aspect);
                    toast="";
                    break;
                case 13:
                    if(town.Villagers<=12 || !town.Planning) throw new Exception("Restore growth");
                    Shot("Growth");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckFishCarry(int step)
        {
            if(step==1)
            {
                CheckTravellingGear();
                StartValley(null,Town.NewVillage(9,Difficulty.Normal));
                for(int i=0;i<800 && town.ReelTicks==0;i++) Advance(.05f);
                if(!overview || !town.HelpingVillage || town.ReelTicks==0) throw new Exception("Start fishing in Village");
                ExecuteMap(MapCommand.Role,0);
                if(!town.Reeling || town.HelpingVillage) throw new Exception("Control the joined line");
            }
            if(step==2)
            {
                for(int i=0;i<800 && !town.Workers[town.Player].Catch;i++) Advance(.05f);
                if(!town.Workers[town.Player].Catch) throw new Exception("Missing joined catch");
                RefreshScreen();
                if(hitLayer.Q<ScreenAction>("Later")!=null) GuestAction("Later");
                framingResident=false;
            }
            if(step>=3 && step<=6)
            {
                var runa=town.Workers[town.Player];
                if(!runa.Catch) throw new Exception("Expected trout on walk home");
                if(step>3) world.Turn(1,true);
                Advance(.12f);
                if(step==4) world.VerifySmile(runa,true);
                world.Focus(runa.X,runa.Z);
                world.Size=zoom=1.05f;
                if(step==6)
                    for(int i=0;i<QuickCount;i++)
                        if(runa.Slots[i].Empty) runa.Slots[i]=new PackSlot {Good=Good.Log,Count=1};
                RefreshScreen();
                var bar=zones.Find(r=>Mathf.Abs(r.yMax-(H-7))<.01f && r.x==(MeadowControls ? DockLeft : QuickStart()-5));
                if(bar.height<104 || bar.Overlaps(new Rect(StickCentre.x-61,StickCentre.y-61,122,122)))
                    throw new Exception("Activity must share the quick bar and clear the stick "+bar);
                Shot("Trout"+step);
            }
            if(step==7)
            {
                // Other residents may already have brought a catch to the hall.
                var carrier=town.Workers[town.Player];
                int before=town.Fish;
                for(int i=0;i<500 && carrier.Catch;i++)
                {
                    before=town.Fish;
                    Advance(.05f);
                }
                if(carrier.Catch || town.Fish<=before)
                    throw new Exception($"Missing delivery · carrying {carrier.Catch} · hall {before} → {town.Fish}");
                Advance(.6f);
                world.VerifySmile(carrier,false);
            }
            return ProofAction.Hold;
        }

        ProofAction CheckGathering(int step)
        {
            void CheckBuild()
            {
                if(!Save()) throw new Exception("Save at gathering "+step);
                var other=ValleySave.Parse(JsonUtility.ToJson(saved));
                if(other==null) throw new Exception("Current checkpoint");
                other.Build="foreign";
                if(ValleySave.Parse(JsonUtility.ToJson(other))!=null) throw new Exception("Foreign checkpoint");
                StartValley(saved);
            }
            if(step<=6)
            {
                int plan=(step-1)%3;
                var mode=step<=3 ? Difficulty.Normal : Difficulty.Easy;
                var start=plan==0 ? Town.NewJourney(9,mode) : Town.InhabitedVillage(9,mode,plan==2);
                StartValley(null,start);
                CheckBuild();
                if(town.Mode!=mode || town.SoloJourney!=(plan==0) || town.Planning!=(plan==2))
                    throw new Exception("Opening recovery "+step);
                return ProofAction.Hold;
            }
            switch(step)
            {
                case 7:
                    var t=Town.InhabitedVillage(9,Difficulty.Normal,true);
                    for(int i=0;i<3000 && !t.Gathering;i++) t.Tick(1);
                    if(!t.Gathering) throw new Exception("Reach ten");
                    StartValley(null,t);
                    ExecuteMap(MapCommand.More,0);
                    GuestAction("Mayor");
                    Shot("GatheringMenu");
                    break;
                case 8:
                    GuestAction("Gathering");
                    Shot("Directions");
                    break;
                case 9:
                    GuestAction("Watch the gathering");
                    for(int i=0;i<160 && town.Workers.FindAll(town.Dances).Count<2;i++) Advance(.05f);
                    if(town.Workers.FindAll(town.Dances).Count!=2) throw new Exception("Dancers");
                    Advance(.5f);
                    UpdateMusic(.5f,true,true);
                    if(!tableSong || !tableSong.clip) throw new Exception("Dance music");
                    Shot("Dance");
                    break;
                case 10:
                    Advance(.8f);
                    Shot("Turn");
                    break;
                case 11:
                    ExecuteMap(MapCommand.Role,0);
                    if(!Personal) throw new Exception("Guide to celebration");
                    Open(Panel.Mayor);
                    GuestAction("Gathering");
                    GuestAction("Walk to the square");
                    for(int i=0;i<800 && town.HasTarget;i++) Advance(.05f);
                    if(!town.AtSquare) throw new Exception("Join celebration");
                    world.VerifySmile(town.Workers[town.Player],true);
                    Shot("Attend");
                    break;
                case 12:
                    CheckBuild();
                    if(!town.Gathering || town.Direction!=Pathway.None) throw new Exception("Wait on choice");
                    Advance(Town.DaySeconds);
                    if(town.Gathering) throw new Exception("Clear gathering");
                    world.VerifySmile(town.Workers[town.Player],false);
                    Shot("After");
                    break;
                case 13:
                    Open(Panel.Mayor);
                    GuestAction("Gathering");
                    GuestAction("Trade · 3 village coins");
                    Shot("Chosen");
                    break;
                case 14:
                    CheckBuild();
                    if(town.Direction!=Pathway.Trade || town.ChooseDirection(Pathway.Craft))
                        throw new Exception("Keep village direction");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckRequests(int step)
        {
            bool roof=step<=5;
            string suffix=roof ? "Roof" : "Fall";
            switch((step-1)%5)
            {
                case 0:
                    var t=Town.InhabitedVillage(9,Difficulty.Normal,roof);
                    t.Tick((roof ? 3 : 8)*Town.DaySeconds-t.DayTick*.05f-1);
                    StartValley(null,t);
                    Advance(1.1f);
                    if(t.Request!=(roof ? Favour.Roof : Favour.Traveller)) throw new Exception("Request day");
                    t.Remedies=1;
                    t.FirSeeds=1;
                    Shot("Arrival"+suffix);
                    break;
                case 1:
                    ExecuteMap(MapCommand.More,0);
                    if(!roof) town.OldWorks=Restoration.None;
                    GuestAction("Mayor");
                    var request=hitLayer.Q<ScreenAction>("Requests");
                    var appoint=hitLayer.Q<ScreenAction>(roof ? "Pause planning" : "Appoint mayor");
                    var repairs=hitLayer.Q<ScreenAction>("Restorations");
                    if(request==null || appoint==null || (repairs!=null)!=roof)
                        throw new Exception("Unexpected mayor actions for "+suffix);
                    var row=appoint.key.Item1;
                    var right=request.key.Item1;
                    var left=repairs?.key.Item1 ?? right;
                    if(!Mathf.Approximately(left.xMin,row.xMin) || !Mathf.Approximately(right.xMax,row.xMax) ||
                        left.width!=right.width || left.y!=right.y || (roof && left.xMax>=right.xMin))
                        throw new Exception("Share the requests row only when restorations are available");
                    Shot("Mayor"+suffix);
                    break;
                case 2:
                    GuestAction("Requests");
                    if(!StoryShown(artLayer,roof ? "Nils" : "Signe"))
                        throw new Exception("Missing request portrait "+suffix);
                    Shot("Choice"+suffix);
                    break;
                case 3:
                    GuestAction(roof ? "Give 1 fir seed · 1 stored" : "Give 1 remedy · 1 stored");
                    if(town.Reply==Answer.Waiting || !Save()) throw new Exception("Help");
                    Shot("Reply"+suffix);
                    break;
                case 4:
                    StartValley(saved);
                    if(town.Reply==Answer.Waiting || town.Respond(town.Request,Answer.Declined))
                        throw new Exception("Request recovery");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckAfterWork(int step)
        {
            if(step==1)
            {
                var village=Town.InhabitedVillage(9,Difficulty.Normal,true);
                village.Tick(171-village.DayTick*.05f);
                StartValley(null,village);
                FrameWorkshop(town.SquareX,town.SquareZ,narrow ? 4.8f : 3.2f);
                world.Refresh(0,true);
                Shot("Supper");
            }
            else if(step==2)
            {
                Advance(25);
                if(!town.Workers.Exists(w=>w.Task is Work.Rest or Work.Sleeping))
                    throw new Exception("Nobody walking home");
                toast="";
                Shot("Home");
            }
            else
            {
                bool solo=step<8;
                string suffix=solo ? "Road" : "Village";
                switch((step-3)%5)
                {
                    case 0:
                        var t=solo ? Town.NewJourney(9) : Town.InhabitedVillage(9,Difficulty.Easy,true);
                        if(!solo && !t.TakeControl(t.Player)) throw new Exception("Guide to inn");
                        if(!t.AcceptEvening() || t.MoveTo(t.InnX,t.InnZ+1)!="") throw new Exception("Evening invite");
                        for(int i=0;i<500 && t.HasTarget;i++) t.Tick(.05f);
                        if(!t.StartKitchen()) throw new Exception("A shift at the inn");
                        t.Tick(7);
                        if(!t.WaitForInn()) throw new Exception("Supper time");
                        StartValley(null,t);
                        FrameWorkshop(t.InnX,t.InnZ+.8f,narrow ? 4.6f : 3.2f);
                        Shot("Table"+suffix);
                        break;
                    case 1:
                        ShowInnPage(InnPage.Door);
                        GuestAction("Join the table");
                        UpdateMusic(.3f,true,true);
                        if(!tableSong || !tableSong.clip) throw new Exception("Missing table music");
                        Shot("Join"+suffix);
                        break;
                    case 2:
                        GuestAction("Who’s here? Any news or rumours?"); GuestAction("Tonight’s news & supper");
                        Shot("News"+suffix);
                        break;
                    case 3:
                        GuestAction("Stew · 2 coins · Have 3");
                        if(town.Purse!=1 || town.StewLeft!=1 || !Save()) throw new Exception("One bowl");
                        UpdateMusic(1,true,false);
                        if(tableSong.isPlaying || tableBlend!=0) throw new Exception("Quiet table");
                        Shot("Meal"+suffix);
                        break;
                    case 4:
                        GuestAction("Back");
                        GuestAction("Back");
                        if(town.MoveTo(0,1)!="") throw new Exception("Leave inn");
                        Advance(3);
                        UpdateMusic(2,true,true);
                        if(town.AtTable || tableSong.isPlaying) throw new Exception("Leave song behind");
                        Shot("Leave"+suffix);
                        break;
                }
            }
            return ProofAction.Hold;
        }

        ProofAction CheckLongCast(int step)
        {
            if(step<=2) return CheckMeadow(step);
            switch(step)
            {
                case 3:
                    GuestAction(FieldBook);
                    GuestAction("Gather");
                    GuestAction("Fish");
                    for(int i=0;i<600 && !town.ReelReady;i++) Advance(.05f);
                    Shot("Cast");
                    break;
                case 4:
                    var forecast=town.CastPreview;
                    GuestAction("Long cast");
                    if(town.Hook!=forecast) throw new Exception("Long cast preview");
                    Advance(.3f);
                    if(!town.FightingFish || !Save()) throw new Exception("Fish on");
                    Shot("Fight");
                    break;
                case 5:
                    StartValley(saved);
                    if(!town.FightingFish) throw new Exception("Restore fish");
                    RefreshScreen();
                    if(riverLane.height<H*.6f || liftButton.height*scale<44 || WalkingMode)
                        throw new Exception("Fish challenge size or input");
                    GuestAction("Pause");
                    int ticks=town.LineTicks;
                    Advance(1);
                    if(town.LineTicks!=ticks) throw new Exception("Paused fish moved");
                    GuestAction("Resume");
                    int falling=town.ZoneSpeed;
                    LiftInput(5,liftButton.center,true,false);
                    Advance(.25f);
                    if(!town.Pulling || town.ZoneSpeed<=falling) throw new Exception("Lift must brake a falling net");
                    Advance(.25f);
                    if(!town.Pulling || town.ZoneSpeed<=0) throw new Exception("Hold to lift");
                    LiftInput(5,Vector2.zero,false,true);
                    if(town.Pulling) throw new Exception("Release outside lift button");
                    toast="";
                    Shot("Run");
                    break;
                case 6:
                    for(int i=0;i<Town.FightLimit && town.FightingFish;i++)
                    {
                        if(i%4==0)
                        {
                            bool lift=town.ZoneHeight+6*town.ZoneSpeed<town.FishHeight;
                            LiftInput(1,riverLane.center,lift,!lift);
                        }
                        Advance(.05f);
                    }
                    if(town.LastLength==0 || !Save()) throw new Exception("Land the fish");
                    Shot("Landed");
                    break;
                case 7:
                    StartValley(saved);
                    GuestAction("Journal");
                    Shot("Journal");
                    break;
                case 8:
                    GuestAction("Fish log");
                    Shot("Records");
                    break;
                case 9:
                    GuestAction("Back");
                    GuestAction("Back");
                    CheckDock();
                    break;
                case 10:
                    var village=Town.InhabitedVillage(9,Difficulty.Easy,false);
                    if(!village.TakeControl(village.Player)) throw new Exception("Fish as Runa");
                    StartValley(null,village);
                    if(!town.FishFromShore()) throw new Exception("Find village shore");
                    for(int i=0;i<600 && !town.ReelReady;i++) Advance(.05f);
                    GuestAction("Long cast");
                    Advance(.6f);
                    Shot("VillageLine");
                    break;
                case 11:
                    Advance(10);
                    if(town.FightingFish || town.LastLength!=0 || town.Workers[town.Player].Catch)
                        throw new Exception("No reward for a broken line");
                    Shot("Lost");
                    break;
                case 12: case 13: case 14:
                    // Use the same bank at dusk and dawn to inspect the other three species.
                    town.StopFishing();
                    town.DayTick=(step==12 ? 18-3 : 6-3)*200;
                    town.SilverFly=step==14;
                    if(!town.FishFromShore()) throw new Exception("Return to the fishing bank");
                    for(int i=0;i<600 && !town.ReelReady;i++) Advance(.05f);
                    GuestAction("Long cast");
                    var species=step==12 ? FishKind.Pike : step==13 ? FishKind.Trout : FishKind.SilverTrout;
                    if(town.Hook!=species || !riverFish || !riverWater) throw new Exception("Fishing art for "+species);
                    Shot(species.ToString());
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckReeling(int step)
        {
            if(step<=2) return CheckMeadow(step);
            void WaitFor(Func<bool> ready)
            {
                for(int i=0;i<500 && !ready();i++) Advance(.05f);
                if(!ready()) throw new Exception("Missed fishing state");
            }
            void CheckButtons()
            {
                RefreshScreen();
                Rect Hit(string name) => hitLayer.Q<ScreenAction>(name)?.key.Item1 ??
                    throw new Exception("Missing "+name);
                var reel=Hit("Reel");
                var stop=Hit("Stop");
                var stick=new Rect(StickCentre.x-61,StickCentre.y-61,122,122);
                if(reel.Overlaps(stop) || stop.Overlaps(stick) || reel.Overlaps(stick) ||
                    reel.yMax>H-(town.SoloJourney ? 8 : 86) || reel.xMax>W ||
                    Mathf.Min(reel.height,stop.height,stop.width,reel.width)*scale<44)
                    throw new Exception("Keep the reel clear of the stick and pack");
            }
            switch(step)
            {
                case 3:
                    GuestAction(FieldBook);
                    GuestAction("Gather");
                    GuestAction("Fish");
                    WaitFor(()=>town.Reeling);
                    CheckButtons();
                    world.Refresh(0);
                    var wake=world.transform.Find("Cast");
                    var angler=town.Workers[town.Controlled];
                    if(!wake || town.SeaDistance(angler.PickupX,angler.PickupZ)>3 && wake.position.y>-.15f)
                        throw new Exception("Fishing wake above channel");
                    Shot("Wait");
                    break;
                case 4:
                    GuestAction("Reel");
                    if(town.ReelAttempt!=-1) throw new Exception("Early tap");
                    Shot("Miss");
                    break;
                case 5:
                    WaitFor(()=>town.ReelReady && Math.Abs(town.FloatPosition-town.ReelTarget)<=1);
                    CheckButtons();
                    Shot("Pull");
                    break;
                case 6:
                    int before=town.Workers[town.Player].Timer;
                    GuestAction("Sky clock");
                    GuestAction("Pause");
                    Advance(1);
                    RefreshScreen();
                    if(town.Workers[town.Player].Timer!=before || hitLayer.Q<ScreenAction>("Reel")!=null)
                        throw new Exception("Fishing advanced while paused");
                    GuestAction("Play");
                    GuestAction("Sky clock");
                    GuestAction("Reel");
                    if(town.Workers[town.Player].Timer!=before-20 || !Save()) throw new Exception("Successful reel");
                    Shot("Faster");
                    break;
                case 7:
                    StartValley(saved);
                    if(town.ReelAttempt!=1 || town.Reel()) throw new Exception("Double reel");
                    Advance(10);
                    if(town.PersonalFish!=1 || town.Reeling) throw new Exception("One catch");
                    world.VerifySmile(town.Workers[town.Player],true);
                    CheckDock();
                    Shot("BackToTrail");
                    break;
                case 8:
                    StartValley(null,Town.NewVillage(9,Difficulty.Normal,appointMayor:true));
                    ExecuteMap(MapCommand.Role,0);
                    FocusResident(true);
                    if(!town.FishFromShore()) throw new Exception("Village fishing");
                    WaitFor(()=>town.ReelReady && Math.Abs(town.FloatPosition-town.ReelTarget)<=1);
                    CheckButtons();
                    Shot("VillagePull");
                    break;
                case 9:
                    GuestAction("Reel");
                    if(town.ReelAttempt!=1) throw new Exception("Village pull");
                    GuestAction("Stop");
                    if(town.Reeling || town.Fish!=0) throw new Exception("Stop without catch");
                    CheckDock();
                    break;
                case 10:
                    if(!town.FishFromShore()) throw new Exception("New cast");
                    Advance(30);
                    if(town.Fish!=1 || !Save()) throw new Exception("Passive village delivery");
                    break;
                case 11:
                    StartValley(null,Town.NewVillage(9,Difficulty.Normal));
                    ExecuteMap(MapCommand.Role,0);
                    GuestAction("Choose work");
                    GuestAction("Fish");
                    WaitFor(()=>town.ReelReady);
                    CheckButtons();
                    GuestAction("Reel");
                    if(!town.Independent || town.ReelAttempt!=1) throw new Exception("Keep the repeated fishing job");
                    Shot("RepeatPull");
                    break;
                case 12:
                    WaitFor(()=>town.Fish==1);
                    WaitFor(()=>town.Reeling);
                    if(!town.Independent || town.ReelAttempt!=0) throw new Exception("Missing next cast");
                    GuestAction("Stop");
                    if(town.Independent || town.Reeling) throw new Exception("Stop repeating fishing");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckBoulders(int step)
        {
            if(step<=2) return CheckMeadow(step);
            void Frame()
            {
                framingResident=false;
                world.Focus(town.ChopTicks>0 ? -3.2f : -3,town.ChopTicks>0 ? 1.8f : 2);
                world.Size=zoom=town.ChopTicks>0 ? Mathf.Max(1.05f,.75f/Aspect) : Mathf.Max(2,1.15f/Aspect);
                world.Refresh(0,town.ChopTicks==0);
            }
            void Tap()
            {
                Pick(world.View.WorldToScreenPoint(world.Ground(-3,2)+Vector3.up*.29f));
                if(town.HasTarget || resourceCell!=new Vector2Int(-3,2)) throw new Exception("Inspect boulder");
            }
            if(step>=6 && step<=41)
            {
                Advance(1f/60);
                Frame();
                Shot($"Swing{step-6:00}");
                return ProofAction.Hold;
            }
            if(step>41) step-=36;
            switch(step)
            {
                case 3:
                    GuestAction(FieldBook);
                    GuestAction("Gather");
                    Shot("Gather");
                    break;
                case 4:
                    GuestAction("Back");
                    GuestAction("Back");
                    Frame();
                    Tap();
                    RefreshScreen();
                    Shot("Inspect");
                    break;
                case 5:
                    GuestAction("Cancel");
                    if(town.HasTarget || !town.BoulderAt(-3,2)) throw new Exception("Cancel boulder");
                    Tap();
                    GuestAction("Break boulder");
                    for(int i=0;i<500 && town.ChopTicks<12;i++) Advance(.05f);
                    if(town.ChopTicks!=12 || !Save()) throw new Exception("Save flint work");
                    Frame();
                    world.Refresh(0,true);
                    Shot("Steady");
                    break;
                case 6:
                    StartValley(saved);
                    if(town.ChopTicks!=12) throw new Exception("Lost strikes");
                    Advance(1.25f);
                    if(town.BoulderAt(-3,2) || town.Workers[0].Count(Good.Stone)!=2)
                        throw new Exception("Expected two stone");
                    Frame();
                    Shot("Packed");
                    break;
                case 7:
                    if(!Save()) throw new Exception("Spent rock checkpoint");
                    StartValley(saved);
                    if(town.BoulderAt(-3,2) || town.Workers[0].Count(Good.Stone)!=2)
                        throw new Exception("Rock returned");
                    GuestAction(FieldBook);
                    GuestAction("Gather");
                    GuestAction("Break boulder");
                    break;
                case 8:
                    Advance(20);
                    if(town.Workers[0].Count(Good.Stone)!=4) throw new Exception("Find further stone");
                    break;
                case 9:
                    chosenValley=Valley.Meadow;
                    BeginRunaProof(false);
                    Frame();
                    Tap();
                    RefreshScreen();
                    Shot("VillageRock");
                    break;
                case 10:
                    GuestAction("Break boulder");
                    Advance(10);
                    if(town.Workers[town.Player].Count(Good.Stone)!=2 || !Save())
                        throw new Exception("Village stone");
                    world.CheckEquipment(folder);
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckBuildingTaps(int step)
        {
            if(step<=2) return CheckMeadow(step);
            void Frame(int x,int z)
            {
                framingResident=false;
                world.Focus(x,z);
                world.Size=zoom=Mathf.Max(3,2/Aspect);
                world.Refresh(0,true);
            }
            Vector2 Pixel(int x,int z,float h) =>
                world.View.WorldToScreenPoint(world.Ground(x,z)+new Vector3(0,h,.45f));
            void Expect(bool ok,string name)
            {
                if(!ok || town.HasTarget) throw new Exception($"Building tap {name}, bearing {world.Bearing}, {panel}, {trailPage}, site {site}");
            }
            switch(step)
            {
                case 3:
                    Frame(town.MillX,town.MillZ);
                    Shot("Cottage");
                    break;
                case 4:
                    for(int i=0;i<4;i++)
                    {
                        world.Turn(1,true);
                        Frame(town.InnX,town.InnZ);
                        Pick(world.InnPixel);
                        Expect(panel==Panel.Lantern && innPage==InnPage.Door,"Inn");
                        Back();
                        Frame(town.PostX,Town.PostZ);
                        Pick(world.PostPixel);
                        Expect(panel==Panel.Landmark && selectedPlace==ValleyWorld.MapPlace.Post,"Post");
                        Back();
                        Frame(town.MillX,town.MillZ);
                        Pick(Pixel(town.MillX,town.MillZ,1.35f));
                        Expect(trailPage==TrailPage.Mill && town.Mill==MillStage.Quiet,"Mill");
                        if(i<3) Back();
                    }
                    CheckLeadChoice("Walk to Signe");
                    Shot("InspectMill");
                    break;
                case 5:
                    GuestAction("Walk to the mill");
                    Advance(18);
                    Expect(town.AtMill && town.Timber==1,"Visit without spending");
                    Frame(town.PostX,Town.PostZ);
                    Pick(world.PostPixel);
                    Shot("InspectPost");
                    break;
                case 6:
                    GuestAction("Walk to Signe");
                    Advance(26);
                    Frame(town.PostX,Town.PostZ);
                    Pick(world.PostPixel);
                    Expect(town.AtPost && trailPage==TrailPage.Neighbour,"Signe");
                    Back();
                    break;
                case 7:
                    Array.Fill(town.Discovered,-1);
                    town.DiscoveryRevision++;
                    foreach(var kind in new[]{Secret.Cabin,Secret.Ruins})
                    {
                        var clue=town.SecretAt(kind);
                        Frame(clue.X,clue.Z);
                        var pixel=Pixel(clue.X,clue.Z,kind==Secret.Ruins ? 1.75f : 1);
                        Expect(world.BuildingAt(pixel).place==ValleyWorld.MapPlace.Discovery,kind+" surface");
                        Pick(pixel);
                        Expect(panel==Panel.Rumour && CurrentClue.Kind==kind,kind.ToString());
                        Back();
                    }
                    break;
                case 8:
                    chosenValley=Valley.Meadow;
                    difficulty=Difficulty.Easy;
                    BeginRunaProof(false);
                    town.Trees.Clear();
                    foreach(Kind kind in Enum.GetValues(typeof(Kind)))
                    {
                        if(kind==Kind.Hall) continue;
                        int index=town.Sites.Count;
                        town.RegisterSite(new Site { Kind=kind,Complete=true,X=-7-(index%5)*7,Z=index/5*7 });
                    }
                    Array.Fill(town.Discovered,-1);
                    town.DiscoveryRevision++;
                    world.Refresh(0,true);
                    break;
                case 9:
                case 10:
                    if(step==10) RequestVillage();
                    for(int turn=0;turn<4;turn++)
                    {
                        world.Turn(1,true);
                        for(int i=0;i<town.Sites.Count;i++)
                        {
                            var home=town.Sites[i];
                            world.Focus(home.X,home.Z);
                            // Aim at solid timber on the open saw frame and quarry hoist.
                            Vector3 target=home.Kind switch
                            {
                                Kind.Sawmill=>new Vector3(0,1.557f,.04f),
                                Kind.Quarry=>new Vector3(.79f,.97f,BuildingModel.PitZ-.259f),
                                _=>new Vector3(0,1.15f,.45f)
                            };
                            Vector2 pixel=world.View.WorldToScreenPoint(world.Ground(home.X,home.Z)+target);
                            Expect(world.BuildingAt(pixel)==(ValleyWorld.MapPlace.Site,i),home.Kind+" surface");
                            Pick(pixel);
                            Expect(site==i,home.Kind+" inspector");
                            Deselect();
                        }
                    }
                    var work=new Site { Kind=Kind.Cottage,X=-10,Z=-8 };
                    town.RegisterSite(work);
                    Frame(work.X,work.Z);
                    Pick(world.View.WorldToScreenPoint(world.Ground(work.X,work.Z)));
                    Expect(site==town.Sites.Count-1,"Stakes");
                    Deselect();
                    town.Sites.Remove(work);
                    town.Dismantling.Add(new DismantleSite { Kind=work.Kind,X=work.X,Z=work.Z });
                    Frame(work.X,work.Z);
                    Pick(Pixel(work.X,work.Z,.95f));
                    Expect(panel==Panel.Landmark && selectedPlace==ValleyWorld.MapPlace.Clearance,"Clearance");
                    Back();
                    town.Dismantling.Clear();
                    world.Refresh(0,true);
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckMillStory(int step)
        {
            if(scenario=="mill-rounds") hints=false;
            if(step<18) return CheckMeadow(step);
            void Press(string caption)
            {
                SubmitButton(hitLayer.Q<ScreenAction>(caption) ?? throw new Exception("Missing mill button: "+caption));
                RefreshScreen();
            }
            void Grind() => Press($"Grind 1 grain · {Town.BatchTicks*SimulationClock.TickSeconds:0.#}s");
            void Walk(string caption)
            {
                Press(caption);
                for(int i=0;i<140 && town.HasTarget;i++) Advance(.25f);
                if(town.HasTarget) throw new Exception("Did not arrive: "+caption);
            }
            void Journal()
            {
                RefreshScreen();
                Press("Journal");
                Press("River lamp"); Press("Mill story");
            }
            void Frame(int x,int z)
            {
                framingResident=false;
                world.Focus(x,z);
                world.Size=zoom=Mathf.Max(3.3f,2.4f/Aspect);
                toast="";
            }
            void Bench(string name,bool gift=false,bool grinding=false,bool ready=false)
            {
                framingResident=false;
                FrameWorkshop(town.MillX+.7f,town.MillZ+.55f,narrow ? 2.85f : 2.45f);
                world.Refresh(0,reduced);
                world.CheckMillBench(gift,grinding,ready);
                toast="";
                Shot(name);
            }
            void Run(int steps)
            {
                for(int n=0;n<steps;n++) Advance(.05f);
            }
            switch(step)
            {
                case 18:
                    Press("Back");
                    if(scenario=="mill-yard" && !town.Transfer(Good.Log,false,true))
                        throw new Exception("Deposit reclaimed shelter timber at the hall");
                    Journal();
                    Walk("Walk to Signe");
                    Journal();
                    Shot("LetterForNils");
                    break;
                case 19:
                    Press("Back");
                    if(town.Mill!=MillStage.Quiet) throw new Exception("Reading the letter took it");
                    Journal();
                    Press("Take the letter");
                    Walk("Walk to the mill");
                    if(!town.AtMill || !Save()) throw new Exception("Reach the mill");
                    Frame(town.MillX+1,town.MillZ);
                    world.CheckMillBench(false,false,false);
                    Shot("BrokenMill");
                    break;
                case 20:
                    StartValley(saved);
                    Journal();
                    Press("Give Nils the letter");
                    if(!StoryShown(artLayer,"Nils"))
                        throw new Exception("Missing miller portrait");
                    Walk("Follow the river");
                    if(!town.AtHub) throw new Exception("Follow the bank");
                    Frame(town.PartX,town.PartZ);
                    Shot("Hub");
                    break;
                case 21:
                    // The yard route needs stock even if the sawmill has emptied the rack.
                    var yard=town.Sites.Find(s=>s.Kind==Kind.Woodcutter && s.Complete);
                    if(scenario=="mill-yard")
                    {
                        if(yard==null) throw new Exception("Missing woodcutter");
                        yard.Stores[(int)Good.Log]=Site.LogCapacity;
                    }
                    Journal();
                    Press("Lift the hub");
                    if(scenario=="mill-yard")
                    {
                        Walk("Walk to woodcutter");
                        Journal();
                        int logs=yard.Logs;
                        Press("Take 1 yard log");
                        if(town.Workers[town.Player].Count(Good.Log)!=1 || yard.Logs!=logs-1)
                            throw new Exception("Take exactly one repair log");
                    }
                    int timber=town.Workers[town.Player].Count(Good.Log);
                    if(timber<1) throw new Exception("Missing repair timber");
                    Walk("Walk to the mill");
                    if(!town.AtMill) throw new Exception("Return the hub to the mill");
                    Journal();
                    Press("Fit the wheel · 1 log");
                    if(town.Workers[town.Player].Count(Good.Log)!=timber-1)
                        throw new Exception("Spend exactly one repair log");
                    Press("Back");
                    Bench("Thanks",gift:true);
                    break;
                case 22:
                    Journal();
                    Press("Take the first sack");
                    Press("Agree to mill grain");
                    Press("Back");
                    Frame(town.MillX+1,town.MillZ);
                    Shot("RunningMill");
                    break;
                case 23:
                    world.CheckMillBench(false,false,false);
                    var wheel=world.transform.Find("Nils's mill/Waterwheel");
                    if(!town.MillRepaired || !wheel.gameObject.activeSelf ||
                        world.transform.Find("Lost wheel hub").gameObject.activeSelf) throw new Exception("Show the repair");
                    Pick(world.View.WorldToScreenPoint(wheel.position));
                    if(panel!=Panel.PersonalMeals || trailPage!=TrailPage.Mill) throw new Exception("Select the repaired wheel");
                    GuestAction("Back");
                    Journal();
                    Walk("Walk to hall");
                    Journal();
                    var deposit=hitLayer.Q<ScreenAction>("Store 1 flour").key.Item1;
                    Press("Store 1 flour");
                    if(deposit.Overlaps(hitLayer.Q<ScreenAction>("Pack 1 grain").key.Item1))
                        throw new Exception("A second tap would take grain");
                    Press("Pack 1 grain");
                    Walk("Walk to the mill");
                    Journal();
                    nature=true;
                    reduced=false;
                    Grind();
                    Frame(town.MillX,town.MillZ);
                    Run(20);
                    if(town.GrindingTicks<=1 || !Save() || world.MillSounds==0)
                        throw new Exception("Working mill "+town.GrindingTicks+" "+world.MillSounds);
                    Bench("Grinding",grinding:true);
                    break;
                case 24:
                    StartValley(saved);
                    Frame(town.MillX,town.MillZ);
                    if(world.MillSounds!=0) throw new Exception("Grinding on recovery");
                    reduced=true;
                    nature=false;
                    var held=world.MillTurn;
                    Run(20);
                    if(world.MillTurn!=held || world.MillSounds!=0) throw new Exception("Steady mill");
                    Bench("Steady",grinding:true);
                    break;
                case 25:
                    reduced=false;
                    nature=true;
                    world.Focus(town.HallX,town.HallZ);
                    Run(20);
                    if(world.MillSounds!=0) throw new Exception("Grinding at hall");
                    Frame(town.MillX,town.MillZ);
                    var start=world.MillTurn;
                    Run(18);
                    if(world.MillSounds==0 || world.MillTurn==start) throw new Exception("Runner not working");
                    paused=true;
                    break;
                case >=26 and <=33:
                    int sounds=world.MillSounds;
                    world.RotateMap(45);
                    Advance(.05f);
                    if(world.MillSounds!=sounds) throw new Exception("Paused mill");
                    Bench("Turn"+step,grinding:true);
                    break;
                case 34:
                    paused=false;
                    int before=world.MillSounds;
                    Advance(5);
                    if(world.MillSounds!=before || !town.FlourReady || !Save())
                        throw new Exception("Waiting flour");
                    Bench("Ready",ready:true);
                    break;
                case 35:
                    StartValley(saved);
                    var pack=town.Workers[town.Player];
                    if(!pack.Add(Good.Stone,pack.Room(Good.Stone)) || pack.Room(Good.Flour)!=0 ||
                        town.CollectFlour() || !town.FlourReady)
                        throw new Exception("Full pack lost the order");
                    Bench("Full",ready:true);
                    break;
                case 36:
                    StartValley(saved);
                    Frame(town.MillX+1,town.MillZ);
                    Journal();
                    Shot("MilledGrain");
                    break;
                case 37:
                    Press("Collect flour");
                    Press("Back");
                    if(town.GrindingTicks!=0 || town.Workers[town.Player].Count(Good.Flour)!=1 ||
                        town.Available(Good.Flour)!=1 || town.CollectFlour()) throw new Exception("Personal collection");
                    Bench("Taken");
                    break;
                case 38:
                    Journal();
                    Walk("Walk to Signe");
                    Journal();
                    Press("Tell Signe");
                    if(!town.MillNews) throw new Exception("Return to Signe");
                    Walk("Walk to hall");
                    Journal();
                    Press("Store 1 flour");
                    Press("Back");
                    if(town.Available(Good.Flour)!=2 || !Save()) throw new Exception("Two real deliveries");
                    StartValley(saved);
                    if(town.Available(Good.Flour)!=2 || !town.MillGift || town.GrindingTicks!=0)
                        throw new Exception("Restored delivery");
                    break;
                case 39:
                    if(scenario!="mill-rounds") break;
                    if(!town.AtHall || town.MillRounds) throw new Exception("Begin separately at the hall");
                    Journal();
                    Shot("Offer");
                    break;
                case 40:
                    Press("Plan mill rounds in journal");
                    if(!town.MillRounds || town.HasTarget || !Save()) throw new Exception("Route choice");
                    Press("Back");
                    StartValley(saved);
                    if(!town.MillRounds) throw new Exception("Lost route");
                    // Control only the grain supply to reproduce an empty then replenished hall.
                    town.SetStock(Good.Grain,0);
                    GuestAction("Journal");
                    Shot("Shortage");
                    break;
                case 41:
                    Press("Mill rounds");
                    if(town.ExchangeMillLoad() || town.Transfer(Good.Grain,true)) throw new Exception("Free grain");
                    town.SetStock(Good.Grain,2);
                    RefreshScreen();
                    Press("Pack 1 grain");
                    Press("Stop mill rounds");
                    if(town.MillRounds || town.Workers[town.Player].Count(Good.Grain)!=1)
                        throw new Exception("Cancelled outward load");
                    Press("Plan mill rounds in journal");
                    Press("Back");
                    ExecuteMap(MapCommand.Role,0);
                    if(Personal || !town.MillRounds || town.ExchangeMillLoad()) throw new Exception("Leave Runa");
                    ExecuteMap(MapCommand.Role,0);
                    if(!Personal || !town.MillRounds || town.Workers[town.Player].Count(Good.Grain)!=1)
                        throw new Exception("Runa keeps the grain");
                    GuestAction("Journal");
                    Press("Mill rounds");
                    Walk("Walk to the mill");
                    if(!town.AtMill || town.GrindingTicks!=0) throw new Exception("Mill arrival");
                    GuestAction("Journal");
                    Press("Mill rounds");
                    Shot("Order");
                    break;
                case 42:
                case 45:
                    Grind();
                    if(!Save()) throw new Exception("Save recurring batch");
                    StartValley(saved);
                    if(!town.MillRounds || town.GrindingTicks<=1) throw new Exception("Missing batch");
                    town.Tick(9,busy:true);
                    world.Refresh(0);
                    GuestAction("Journal");
                    Shot(step==42 ? "ReadyAgain" : "NextSack");
                    break;
                case 43:
                case 46:
                    Press("Mill rounds");
                    Press("Collect flour");
                    if(town.CollectFlour()) throw new Exception("Duplicate sack");
                    Walk("Walk to hall");
                    if(!town.AtHall || town.Workers[town.Player].Count(Good.Flour)!=1)
                        throw new Exception("Missing return load");
                    GuestAction("Journal");
                    Press("Mill rounds");
                    Shot(step==43 ? "Exchange" : "LastLoad");
                    break;
                case 44:
                    Press("Store 1 flour and pack 1 grain");
                    if(town.ExchangeMillLoad() || town.Available(Good.Grain)!=0 ||
                        town.Workers[town.Player].Count(Good.Grain)!=1 || town.Workers[town.Player].Count(Good.Flour)!=0)
                        throw new Exception("Exchange once");
                    Walk("Walk to the mill");
                    GuestAction("Journal");
                    Press("Mill rounds");
                    break;
                case 47:
                    Press("Stop mill rounds");
                    if(town.MillRounds || town.Workers[town.Player].Count(Good.Flour)!=1)
                        throw new Exception("Cancelled return");
                    int previous=town.Available(Good.Flour);
                    Press("Store 1 flour");
                    if(town.Available(Good.Flour)!=previous+1 || !Save()) throw new Exception("Last deposit");
                    Press("Back");
                    StartValley(saved);
                    if(town.MillRounds || !town.MillGift || town.Mill!=MillStage.Partner || town.GrindingTicks!=0)
                        throw new Exception("Lost partnership");
                    break;
                case 48:
                    Journal();
                    Shot("Stopped");
                    break;
            }
            return ProofAction.Advance;
        }

        Worker returningFisher;
        int previousFish;
        ProofAction CheckTrout(int step)
        {
            if(step==1)
            {
                chosenValley=Valley.Meadow;
                difficulty=Difficulty.Easy;
                BeginVillageProof();
                SeedStudy(Study.Practice);
                if(!town.Place(Kind.Fishery,5,4)) throw new Exception("Fishing yard");
                for(int n=0;n<2000;n++)
                {
                    town.Tick(.05f);
                    returningFisher=town.HutWorker(town.Sites[1]);
                    if(returningFisher!=null && returningFisher.Catch) break;
                }
                if(returningFisher==null || !returningFisher.Catch) throw new Exception("No catch");
                previousFish=town.Fish;
            }
            AdvanceFrame(1f/24);
            if(!returningFisher.Catch)
            {
                if(town.Fish!=previousFish+1) throw new Exception("Missing delivered trout");
                world.VerifyTrades();
                world.Focus(-1.5f,-.32f);
                world.Size=1.05f;
                Shot("Delivered");
                return ProofAction.Finish;
            }
            if(step==399) throw new Exception("Trout never arrived");
            if(step%24==0) world.Turn(1,true);
            world.Focus(returningFisher.FootX,returningFisher.FootZ);
            world.Size=1.15f;
            if(step%6==0) Shot($"Work{step:000}");
            return ProofAction.Hold;
        }

        int workFinish,verifiedSwings;
        bool sawLoad,sawStrike,checkedSaw,wasSeated,heldContact,sawFlecks;
        static void CheckBootContact()
        {
            foreach(var name in new[]{"Marta","Erik"})
            {
                var rig=new ResidentRig(0,name);
                float worst=0;
                foreach(var load in new[]{Good.None,Good.Plank})
                foreach(int side in new[]{0,1})
                foreach(float ticks in new[]{9f,15f})
                {
                    float start=side*.5f+.125f;
                    rig.Pose(start,1,load,0);
                    float ankle=rig.AnkleZ(side);
                    for(int i=1;i<=8;i++)
                    {
                        float distance=i*.022f;
                        float cycle=ValleyWorld.VillagerCycle(distance,distance*ticks/20,rig.Stature);
                        rig.Pose(start+cycle,1,load,0);
                        worst=Mathf.Max(worst,Mathf.Abs(distance+rig.AnkleZ(side)-ankle));
                    }
                }
                UnityEngine.Object.Destroy(rig.Skin);
                Debug.Log($"VALLEY {name} stance drift {worst:F4} tile");
                if(worst>.02f || ValleyWorld.VillagerCycle(0,.05f,rig.Stature)!=0 ||
                    ValleyWorld.VillagerCycle(.2f,0,rig.Stature)!=0 ||
                    ValleyWorld.VillagerCycle(1,.05f,rig.Stature)>.136f)
                    throw new Exception("Villager foot contact or cadence");
            }
        }

        ProofAction CheckWorkerMotion(int step)
        {
            if(step==1)
            {
                CheckBootContact();
                StartValley(null,Town.NewVillage(9,Difficulty.Normal,appointMayor:true));
                if(!town.Place(Kind.Woodcutter,-5,0)) throw new Exception("Work site");
            }
            AdvanceFrame(1f/24);
            var site=town.Sites[1];
            float x=-5,z=1;
            foreach(var w in town.Workers)
                if(w.SiteIndex==1 && !site.Complete)
                {
                    if(w.Cargo==Good.Plank && w.HammerPickup==0) sawLoad=true;
                    if(w.BuildTicks>0 && w.HasHammer) sawStrike=true;
                    x=w.FootX; z=w.FootZ;
                    bool seated=w.BuildTicks>0 && w.HasHammer && site.Progress>.15f && world.CheckBenchContact(w,ref sawFlecks);
                    heldContact|=seated && wasSeated;
                    wasSeated=seated;
                    if(w.BuildTicks>0 && w.HasHammer && site.Progress>.15f && (step%30==0 || site.Stage==2 && !checkedSaw))
                    {
                        if(narrow) world.RotateMap(45);
                        else if(Screen.width!=640) world.Turn(1);
                        if(world.VerifyStrike(w))
                        {
                            if(site.Stage==2) checkedSaw=true;
                            verifiedSwings++;
                        }
                    }
                    break;
                }
            if(site.Complete && workFinish==0) workFinish=step;
            if(step==719 || workFinish>0 && step>workFinish+12)
            {
                if(!heldContact) throw new Exception("Hammer never settles on the peg");
                if(!sawFlecks) throw new Exception("Missing sawdust during the cut");
                if(!site.Complete || !sawLoad || !sawStrike || !checkedSaw || verifiedSwings<4) throw new Exception("Incomplete work replay");
                return ProofAction.Finish;
            }
            bool movie=Environment.GetEnvironmentVariable("VALLEY_WORK_FRAMES")=="1";
            if(movie && Screen.width==640)
            {
                // Face the working hand and leave room for the raised hammer.
                if(step==1) world.RotateMap(-125);
                var axis=world.View.transform.forward;
                world.Focus(x+axis.x*.75f,z-axis.z*.75f);
            }
            else world.Focus(x,z);
            world.Size=movie ? 1.38f : Screen.height>Screen.width ? 3.9f : 2.5f;
            if(movie || step%15==0) Shot($"Work{step:000}");
            return ProofAction.Hold;
        }

        ProofAction CheckCampFlames(int step)
        {
            if(step<=3) return CheckMeadow(step);
            if(step==4)
            {
                zoom=world.Size=1.35f;
                world.Focus(town.StopX,town.StopZ);
            }
            if(step==5)
            {
                town.DayTick=Town.NightTick;
                world.UpdateAtmosphere(2,false,true);
            }
            if(step>=45 && step<=47) world.Turn(1,true);
            world.Refresh(step is 48 or 49 ? 0 : .05f,step>=50);
            Shot(step==4 ? "Day" : step<45 ? $"Fire{step-5:00}" : $"Still{step}");
            return ProofAction.Hold;
        }

        ProofAction CheckRunaStride(int step)
        {
            if(step<=2) return CheckMeadow(step);
            if(step==10) runningBoot=true;
            zoom=world.Size=1.65f;
            int.TryParse(Environment.GetEnvironmentVariable("VALLEY_STRIDE_VIEW"),out int bearing);
            if(step>3 && bearing!=0) world.RotateMap(-bearing);
            for(int i=0;i<3;i++)
            {
                steering=step<29;
                if(steering) SteerStick(Vector2.left*(step<10 ? 36 : 60),1f/60);
                AdvanceFrame(1f/60);
            }
            if(bearing!=0) world.RotateMap(bearing);
            Shot($"Stride{step-3:00}");
            return ProofAction.Hold;
        }

        ProofAction CheckRunaPace(int step)
        {
            if(step<=2) return CheckMeadow(step);
            var runa=town.Workers[town.Player];
            var here=new Vector2(runa.X,runa.Z);
            void CheckDistance(int ticks,float expected)
            {
                int start=town.DayTick;
                // Stay just inside the tick boundary even on runtimes that widen float products.
                Advance(ticks/20f+.001f);
                if(town.DayTick-start!=ticks) throw new Exception($"Travel {step} advanced {town.DayTick-start} ticks");
                float travelled=Vector2.Distance(here,new Vector2(runa.X,runa.Z));
                if(Mathf.Abs(travelled-expected)>.002f) throw new Exception($"Travel {step} covered {travelled}");
            }
            void Tap(float at)
            {
                BootTouch(Vector2.zero,true,false,at);
                BootTouch(Vector2.zero,false,true,at+.05f);
            }
            void CheckHint(string expected=null)
            {
                RefreshScreen();
                var hint=artLayer.Query<UnityEngine.UIElements.Label>().ToList()
                    .Find(l=>l.text?.StartsWith("Double-tap to ")==true);
                if(hint?.text!=(ShowProofStick ? expected : null)) throw new Exception($"Unexpected pace hint at {step}");
            }
            void Pull(float radius,int frames)
            {
                steering=true;
                for(int frame=0;frame<frames;frame++)
                {
                    SteerStick(Vector2.right*radius,1f/60);
                    AdvanceFrame(1f/60);
                }
            }
            switch(step)
            {
                case 3:
                    zoom=world.Size=2.4f;
                    nature=true;
                    CheckHint("Double-tap to run");
                    BootTouch(Vector2.zero,true,false,0);
                    CheckHint();
                    BootTouch(Vector2.zero,false,true,.05f);
                    CheckHint();
                    BootTouch(Vector2.zero,true,false,.2f);
                    CheckHint();
                    BootTouch(Vector2.zero,false,true,.25f);
                    if(!runningBoot) throw new Exception("Introduction consumed the first tap");
                    Tap(.5f);
                    Tap(.7f);
                    CheckHint();
                    // Head inland. The river blocks the longer restored stride to the right.
                    Pull(-60,40);
                    if(stickPace!=Town.WalkInput) throw new Exception("Walking must remain the default");
                    Tap(1);
                    Tap(1.5f);
                    if(runningBoot) throw new Exception("Slow taps toggled pace");
                    BootTouch(Vector2.zero,true,false,1.6f);
                    if(BootTouch(Vector2.right*12,false,false,1.65f)) throw new Exception("Drag treated as tap");
                    BootTouch(Vector2.zero,false,true,1.7f);
                    Tap(1.75f);
                    if(runningBoot) throw new Exception("Drag armed a tap");
                    CancelBoot();
                    Tap(1.9f);
                    if(runningBoot) throw new Exception("Cancelled tap retained");
                    Tap(2.1f);
                    if(!runningBoot) throw new Exception("Double tap did not toggle");
                    Pull(-60,18);
                    if(world.BootContacts<1) throw new Exception("No boot contact during travel");
                    if(stickPace!=1) throw new Exception("Run at full throw");
                    here=new Vector2(runa.X,runa.Z);
                    SteerStick(Vector2.left*60,1f/60);
                    CheckDistance(1,.22f*SimulationClock.TickSeconds/.06f);
                    Shot("Run");
                    return ProofAction.Hold;
                case 4:
                    // Release between ticks, then compare visible feet and camera.
                    steering=false;
                    Advance(.001f);
                    if(stickPace!=0) throw new Exception("Release retained pace");
                    var stopped=world.Feet(runa);
                    int contacts=world.BootContacts;
                    for(int frame=0;frame<32;frame++) Advance(1f/60);
                    if(contacts!=world.BootContacts || Vector2.Distance(stopped,world.Feet(runa))>.001f ||
                        Vector2.Distance(world.Centre,stopped+Headroom)>.01f)
                        throw new Exception("Stop and keep Runa framed");
                    dragging=true;
                    world.Focus(2,1);
                    Advance(.05f);
                    dragging=false;
                    Advance(.05f);
                    if(world.Centre!=new Vector2(2,1)) throw new Exception("Follow fought a pan");
                    KeyboardStep(Vector2.right,false);
                    CheckDistance(1,.22f*SimulationClock.TickSeconds/.06f);
                    break;
                case 5:
                    KeyboardStep(Vector2.right,true);
                    CheckDistance(1,SimulationClock.TickSeconds/.54f);
                    break;
                case 6:
                    CheckDistance(5,0);
                    if(town.Timber!=1 || town.HasStop || !Save()) throw new Exception("Stop without spending");
                    Shot("Rest");
                    break;
                case 7:
                    if(!runningBoot) throw new Exception("Release forgot pace");
                    Tap(4);
                    Tap(4.2f);
                    if(runningBoot) throw new Exception("Return to walking");
                    nature=false;
                    int silent=world.BootContacts;
                    Pull(-60,45);
                    if(silent!=world.BootContacts) throw new Exception("Muted boot contact");
                    if(stickPace!=Town.WalkInput) throw new Exception("Ordinary drag broke into a run");
                    Shot("Walk");
                    return ProofAction.Hold;
                case 8:
                    Tap(5);
                    Tap(5.2f);
                    Pull(-65,24);
                    Pull(-34,9);
                    if(stickPace!=Town.WalkInput) throw new Exception("Ease back to a walk");
                    Pull(-60,15);
                    Pull(60,1);
                    if(stickPace<=0 || stickPace>=Town.WalkInput) throw new Exception("Reverse from rest");
                    SteerStick(Vector2.zero,1f/60);
                    if(stickPace!=0 || stickInput!=Vector2.zero) throw new Exception("Centre the stick");
                    steering=false;
                    Shot("Released");
                    break;
                case 9:
                    var meadow=Town.NewJourney(9);
                    meadow.Trees.Clear();
                    meadow.Trees.Add(new Plot {GX=Town.Fine(-1),GZ=Town.Fine(1),Kind=PlotKind.Sapling,Ripe=true,Growth=1});
                    StartValley(null,meadow);
                    runa=town.Workers[town.Player];
                    zoom=world.Size=2.5f;
                    for(int i=0;i<78;i++)
                    {
                        stickInput=Vector2.left*Town.WalkInput;
                        AdvanceFrame(1f/60);
                        if(world.RunWeight(runa)>0) throw new Exception($"Walk became run at tree {runa.X}");
                    }
                    if(runa.X>=-1.6f) throw new Exception("Did not walk past tree");
                    Shot("Tree");
                    return ProofAction.Hold;
                case 10:
                    for(int i=0;i<540;i++)
                    {
                        stickInput=Vector2.right*Town.WalkInput;
                        AdvanceFrame(1f/60);
                        if(world.RunWeight(runa)>0) throw new Exception("Walk became run returning to river");
                    }
                    if(world.StrideWeight(runa)>0) throw new Exception($"Still walking against bank at {runa.X}");
                    Shot("Bank");
                    return ProofAction.Hold;
                case 11:
                    float bank=runa.X;
                    for(int i=0;i<25;i++)
                    {
                        stickInput=new Vector2(1,1).normalized*Town.WalkInput;
                        AdvanceFrame(1f/60);
                        if(world.RunWeight(runa)>0) throw new Exception("Walking slide used running pose");
                    }
                    if(runa.Z<=1) throw new Exception("No slide along bank");
                    for(int i=0;i<35;i++)
                    {
                        stickInput=Vector2.left*Town.WalkInput;
                        AdvanceFrame(1f/60);
                        if(world.RunWeight(runa)>0) throw new Exception("Walk away used running pose");
                    }
                    if(runa.X>=bank || world.StrideWeight(runa)<=0) throw new Exception("Walk away failed");
                    Shot("Clear");
                    break;
                case 12:
                    CheckHint();
                    Tap(Time.unscaledTime-.05f);
                    CheckHint("Double-tap to run");
                    Shot("HintRun");
                    return ProofAction.Hold;
                case 13:
                    CancelBoot();
                    Tap(Time.unscaledTime-.25f);
                    Tap(Time.unscaledTime-.05f);
                    CheckHint();
                    if(!runningBoot) throw new Exception("Did not select run");
                    Shot("RunIdle");
                    return ProofAction.Hold;
                case 14:
                    Tap(Time.unscaledTime-.05f);
                    CheckHint("Double-tap to walk");
                    Shot("HintWalk");
                    return ProofAction.Hold;
                case 15:
                    CancelBoot();
                    CheckHint();
                    Tap(Time.unscaledTime-1.6f);
                    CheckHint();
                    Tap(Time.unscaledTime-.05f);
                    CheckHint("Double-tap to walk");
                    BootTouch(Vector2.zero,true,false,Time.unscaledTime);
                    BootTouch(Vector2.right*15,false,false,Time.unscaledTime);
                    CheckHint();
                    break;
            }
            return ProofAction.Advance;
        }

        ProofAction CheckFieldKit(int step)
        {
            int tier=(step-1)/5, pose=(step-1)%5;
            void Outfit(Town start)
            {
                start.PackTier=start.RodTier=start.CoatTier=tier;
                StartValley(null,start);
            }
            void CloseView()
            {
                var w=town.Workers[town.Player];
                world.Size=zoom=Mathf.Max(1.75f,.95f/Aspect);
                world.Focus(w.X,w.Z);
                world.Refresh(0,true);
            }
            switch(pose)
            {
                case 0:
                    Outfit(Town.NewJourney(9));
                    var runa=town.Workers[town.Player];
                    runa.Slots[0].Iron=tier>0;
                    runa.Slots[0].Fit=tier==2 ? Fitting.Brass : Fitting.None;
                    if(!Save()) throw new Exception("Save field kit");
                    StartValley(saved);
                    CloseView();
                    Shot("Front"+tier);
                    break;
                case 1:
                    world.Turn(1,true);
                    world.Turn(1,true);
                    CloseView();
                    world.CheckPack(folder,tier);
                    Shot("Back"+tier);
                    break;
                case 2:
                    town.ChopNearestFir();
                    for(int i=0;i<500 && town.ChopTicks<4;i++) Advance(.05f);
                    if(town.ChopTicks<4) throw new Exception("Axe strike");
                    world.Turn(1,true);
                    CloseView();
                    Shot("Axe"+tier);
                    break;
                case 3:
                    Outfit(Town.NewJourney(9));
                    GuestAction(FieldBook);
                    GuestAction("Gather");
                    GuestAction("Fish");
                    for(int i=0;i<500 && !town.Reeling;i++) Advance(.05f);
                    if(!town.Reeling) throw new Exception("Cast in field kit");
                    CloseView();
                    Shot("Rod"+tier);
                    break;
                case 4:
                    Outfit(Town.InhabitedVillage(9,Difficulty.Normal,true));
                    WalkIntoCave();
                    if(!town.Cave.Active) throw new Exception("Mine expedition");
                    Advance(.25f);
                    Shot("MineKit"+tier);
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckSmithLesson(int step)
        {
            hints=false;
            if(step<=3) return CheckMeadow(step);
            if(step>=6 && step<=11) return CheckMeadow(step-2);
            if(step>=14 && step<=18) return CheckMeadow(step-4);
            void Visit()
            {
                GuestAction("Pack");
                GuestAction("Smith");
                GuestAction("Talk to Sindre");
            }
            void Leave()
            {
                GuestAction("Back to orders");
                GuestAction("Back to pack");
                GuestAction("Done");
            }
            switch(step)
            {
                case 4:
                    Visit();
                    Back();
                    if(town.SmithMet!=0 || smithVisit || smithChoice==Kit.None) throw new Exception("Free inspection");
                    GuestAction("Talk to Sindre");
                    Shot("Introduction");
                    break;
                case 5:
                    GuestAction("Ask about his first winter");
                    if(town.SmithMet!=town.Day || town.TalkToSmith() || !Save()) throw new Exception("Meet once");
                    Leave();
                    StartValley(saved);
                    break;
                case 12:
                    Visit();
                    if(!town.CanTalkToSmith) throw new Exception("A later day");
                    Shot("Return");
                    break;
                case 13:
                    GuestAction("Learn to bank coals");
                    if(!town.SmithFriend || town.ForgePupil!=null) throw new Exception("Friends before founding");
                    Leave();
                    break;
                case 19:
                    StartValley(saved);
                    town.SetPlanning(false);
                    Advance(20);
                    if(!town.HallReady || !town.SmithFriend) throw new Exception("Friendship after founding");
                    if(!town.AtHall)
                    {
                        if(town.MoveTo(town.HomeX,town.HomeZ)!="") throw new Exception("Find hall");
                        for(int i=0;i<500 && town.HasTarget;i++) Advance(.05f);
                    }
                    for(int i=0;i<500 && town.ForgePupil==null;i++) town.Tick(.05f,busy:true);
                    if(town.ForgePupil==null) throw new Exception($"No pupil at hall {town.AtHall} {town.AtSmith}");
                    Visit();
                    Shot("Lesson");
                    break;
                case 20:
                    var pupil=town.ForgePupil;
                    GuestAction("Teach "+pupil.Name);
                    if(town.SmithApprentice!=pupil || town.Learned(Study.Metalworking) ||
                        town.TeachForge(pupil) || !Save()) throw new Exception("Teach exactly once");
                    Shot("Learner");
                    break;
                case 21:
                    Leave();
                    StartValley(saved);
                    ExecuteMap(MapCommand.Role,0);
                    if(Personal || town.SmithApprentice==null) throw new Exception("Village handoff");
                    // Supply the study and raw materials separately so the lesson cannot buy them.
                    town.KnowledgeTicks=town.StudyCost(Study.Metalworking)*Town.TicksPerPoint;
                    town.SetStock(Good.Plank,8);
                    if(!town.BuyKnowledge(Study.Metalworking) || !town.Place(Kind.Blacksmith,3,0))
                        throw new Exception("Plan a legal forge");
                    for(int i=0;i<1000 && (!town.Sites[1].Complete || town.SmithApprentice.Task!=Work.Idle);i++)
                        town.Tick(.05f);
                    if(!town.Sites[1].Complete) throw new Exception("Finish the forge");
                    town.Ore=2;
                    town.Charcoal=1;
                    world.Refresh(0,true);
                    SelectSite(1,true);
                    PressOrder(MapCommand.Batch);
                    for(int i=0;i<500 && !town.Firing(town.Sites[1]);i++) town.Tick(.05f);
                    if(town.FurnaceOperator(town.Sites[1])!=town.SmithApprentice ||
                        town.SmithApprentice.Timer>=108 || !Save()) throw new Exception("Apprentice at work");
                    break;
                case 22:
                    StartValley(saved);
                    if(town.FurnaceOperator(town.Sites[1])!=town.SmithApprentice) throw new Exception("Restore charge");
                    SelectSite(1,true);
                    FrameWorkshop(3,0,3.8f);
                    Advance(1);
                    toast="";
                    Shot("Forge");
                    break;
                case 23:
                    for(int i=0;i<600 && town.Iron==0;i++) town.Tick(.05f);
                    if(town.Iron!=1 || town.Ore!=0 || town.Charcoal!=0 || !town.SmithFriend)
                        throw new Exception("One iron after teaching");
                    Debug.Log($"Sindre · {town.SmithApprentice.Name} sent one iron to the hall");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckSmithOrder(int step)
        {
            if(step<=3) return CheckMeadow(step);
            switch(step)
            {
                case 4:
                    var w=town.Workers[town.Player];
                    if(!w.Add(Good.Log,3) || !w.Add(Good.Stone,3)) throw new Exception("Smith materials");
                    GuestAction("Pack");
                    Shot("Pack");
                    break;
                case 5:
                    GuestAction("Smith");
                    GuestAction("Simple rod");
                    Shot("Rod");
                    break;
                case 6:
                    GuestAction("Worn axe");
                    Shot("CompareAxe");
                    break;
                case 7:
                    GuestAction("Pay 1 log + 1 stone");
                    if(town.SmithJob!=Kit.Axe || !Save()) throw new Exception("Submit axe");
                    Shot("Waiting");
                    break;
                case 8:
                    StartValley(saved);
                    if(!town.SleepByFire()) throw new Exception("Wait overnight");
                    GuestAction("Pack");
                    GuestAction("Collect");
                    Shot("Ready");
                    break;
                case 9:
                    GuestAction("Collect order");
                    if(!town.Workers[town.Player].IronTool) throw new Exception("Return iron axe");
                    GuestAction("Smith");
                    Shot("Iron");
                    break;
                case 10:
                    GuestAction("Pay 2 logs + 2 stone");
                    GuestAction("Back to pack");
                    GuestAction("Done");
                    if(!town.SleepByFire()) throw new Exception("Second night");
                    GuestAction("Pack");
                    GuestAction("Collect");
                    GuestAction("Collect order");
                    if(town.KitTier(Kit.Axe)!=2 || !Save()) throw new Exception("Forged axe");
                    break;
                case 11:
                    StartValley(saved);
                    GuestAction("Pack");
                    GuestAction("Smith");
                    Shot("Forged");
                    break;
                case 12:
                    GuestAction("Back to pack");
                    GuestAction("Done");
                    CheckDock();
                    Shot("Road");
                    break;
                case 13:
                    var village=Town.InhabitedVillage(9,Difficulty.Normal,appointMayor:narrow);
                    if(!village.TakeControl(village.Player)) throw new Exception("Guide village Runa");
                    var runa=village.Workers[village.Player];
                    runa.X=village.HomeX;
                    runa.Z=village.HomeZ;
                    runa.Add(Good.Log);
                    runa.Add(Good.Stone);
                    StartValley(null,village);
                    Open(Panel.Pack);
                    Shot("VillagePack");
                    break;
                case 14:
                    GuestAction("Smith");
                    GuestAction("Small pack");
                    Shot("VillageOrder");
                    break;
                case 15:
                    GuestAction("Pay 1 log + 1 stone");
                    if(town.SmithJob!=Kit.Pack || !Save()) throw new Exception("Village order");
                    GuestAction("Back to pack");
                    GuestAction("Done");
                    Advance(Town.DaySeconds);
                    Open(Panel.Pack);
                    GuestAction("Collect");
                    GuestAction("Collect order");
                    if(town.SnackLimit!=4) throw new Exception("Village collection");
                    Shot("VillageReturn");
                    break;
                case 16:
                    GuestAction("Done");
                    Shot("VillageRoad");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckHomestead(int step)
        {
            if(step<=11) return CheckCabinLife(step);
            switch(step)
            {
                case 12:
                    if(!town.Workers[town.Player].Add(Good.Log)) throw new Exception("Garden supplies");
                    GuestAction("Board · 1 log");
                    GuestAction("Garden");
                    Shot("Offer");
                    break;
                case 13:
                    GuestAction("Build · 2 boards");
                    if(!town.Sites[0].Homestead || town.Workers[town.Player].Count(Good.Plank)!=0)
                        throw new Exception("Start garden");
                    Shot("Growing");
                    break;
                case 14:
                    GuestAction("Back");
                    GuestAction("Walk");
                    GuestAction("Exit");
                    Advance(.25f);
                    Shot("Garden");
                    break;
                case 15:
                    GuestAction("Visit cabin");
                    GuestAction("Room");
                    if(!town.SleepUntilMorning(visit,18) || !town.EatSnack() || !Save()) throw new Exception("Morning");
                    GuestAction("Walk");
                    GuestAction("Exit");
                    StartValley(saved);
                    Advance(.25f);
                    Shot("Harvest");
                    break;
                case 16:
                    GuestAction("Visit cabin");
                    GuestAction("Room");
                    GuestAction("Garden");
                    Shot("Breakfast");
                    break;
                case 17:
                    GuestAction("Bake oatcake");
                    if(town.Snacks!=2 || town.BakeFromGarden(town.Sites[0])) throw new Exception("Bake once");
                    GuestAction("Back");
                    GuestAction("Walk");
                    GuestAction("Exit");
                    Advance(.25f);
                    Shot("Collected");
                    break;
                case 18:
                    if(!town.OrderVillage(-5,0,0)) throw new Exception("Order by garden");
                    Advance(6);
                    if(!Save() || !town.FoundedVillage || !town.Sites[1].Homestead) throw new Exception("Keep the homestead");
                    StartValley(saved);
                    Shot("VillageGarden");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckCabinLife(int step)
        {
            if(step<=6) return CheckPortableHome(step);
            switch(step)
            {
                case 7:
                    if(!town.Workers[town.Player].Add(Good.Log,6)) throw new Exception("Cabin timber");
                    GuestAction("Cabin");
                    Shot("Decision");
                    break;
                case 8:
                    int timber=town.Timber;
                    GuestAction("Keep tent");
                    if(!town.AtTent || town.Timber!=timber || trailPage!=TrailPage.Camp)
                        throw new Exception("Keeping the tent must leave camp and logs intact");
                    GuestAction("Cabin");
                    GuestAction("Build cabin · 4 logs");
                    Advance(.3f);
                    if(!town.SoloCabin || town.Timber!=3) throw new Exception("Cabin walls");
                    Shot("Timber");
                    break;
                case 9:
                    GuestAction(FieldBook);
                    GuestAction("Build");
                    GuestAction("Visit cabin");
                    GuestAction("Room");
                    Advance(.5f);
                    if(panel!=Panel.Room) throw new Exception("Cabin door");
                    Shot("Hearth");
                    break;
                case 10:
                    GuestAction("Porridge");
                    GuestAction("Furnish · 2 logs");
                    GuestAction("Fjord weave");
                    GuestAction("Board · 1 log");
                    Advance(.3f);
                    if(town.Timber!=0 || town.Porridge==0 || !Save()) throw new Exception("Cabin work");
                    Shot("Furnished");
                    break;
                case 11:
                    GuestAction("Walk");
                    GuestAction("Exit");
                    StartValley(saved);
                    if(town.Sites[0].Cabin!=CabinStyle.Fjord || town.Workers[town.Player].Count(Good.Plank)!=1)
                        throw new Exception("Cabin recovery");
                    GuestAction("Visit cabin");
                    GuestAction("Room");
                    if(panel!=Panel.Room) throw new Exception("Enter from the doorstep");
                    Advance(.5f);
                    Shot("Returned");
                    break;
                case 12:
                    GuestAction("Walk");
                    GuestAction("Exit");
                    Advance(.3f);
                    CheckDock();
                    Shot("Home");
                    break;
                case 13:
                    if(!town.OrderVillage(-5,0,0)) throw new Exception("Found beside cabin");
                    Advance(6);
                    if(!town.FoundedVillage || !town.Sites[1].PersonalHome || !Save()) throw new Exception("Preserve cabin");
                    StartValley(saved);
                    var home=town.Sites[1];
                    // Put a regular turf cottage in the same frame to exercise both mesh caches.
                    town.RegisterSite(new Site {Kind=Kind.Cottage,Complete=true,Progress=1,X=home.X+3,Z=home.Z});
                    world.Refresh(0,true);
                    world.Size=zoom=narrow ? 5.6f : 4;
                    world.Focus(home.X+1,home.Z);
                    break;
                case 14: case 15: case 16: case 17:
                    if(step>14) world.Turn(1,true);
                    Shot("Neighbours"+(step-14));
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckPortableHome(int step)
        {
            if(step<=3) return CheckMeadow(step);
            switch(step)
            {
                case 4:
                    if(!town.Workers[town.Player].Add(Good.Log,2)) throw new Exception("Test timber");
                    GuestAction(FieldBook);
                    GuestAction("Build");
                    Shot("PitchTent");
                    break;
                case 5:
                    GuestAction("Pitch a tent");
                    Advance(6);
                    if(!town.AtTent || town.Timber!=1 || !Save()) throw new Exception("Tent not pitched");
                    break;
                case 6:
                    StartValley(saved);
                    GuestAction(FieldBook);
                    GuestAction("Build");
                    Shot("Tent");
                    break;
                case 7:
                    GuestAction("My chest");
                    var slot=Array.FindIndex(town.Workers[town.Player].Slots,s=>s.Good==Good.Log);
                    if(panel!=Panel.Chest || !town.TransferChest(true,slot,true) || !Save()) throw new Exception("Store at tent");
                    Shot("TentChest");
                    break;
                case 8:
                    StartValley(saved);
                    if(!town.TransferChest(false,0,true) || town.Timber!=1) throw new Exception("Recover at tent");
                    GuestAction(FieldBook);
                    GuestAction("Build");
                    GuestAction("Pack up");
                    Advance(.1f);
                    break;
                case 9:
                    if(town.HasStop || town.Timber!=2 || town.CarriedGrain!=3) throw new Exception("Tent packing");
                    CheckDock();
                    Shot("Road");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckTravellingFamily(int step,bool personal=false)
        {
            if(step<=2) return CheckVillageStart(step,true);
            void FrameCottage(Site house)
            {
                world.RotateMap(15-world.Yaw);
                world.Size=zoom=narrow ? 3.9f : 2.6f;
                world.Focus(house.X,house.Z+.35f);
                world.Refresh(0,true);
            }
            void Visit()
            {
                world.Size=zoom=3.5f;
                world.Focus(town.SquareX,town.SquareZ);
                Pick(world.View.WorldToScreenPoint(world.Ground(town.SquareX,town.SquareZ)));
                if(panel!=Panel.Square) throw new Exception("Visit the square");
            }
            switch(step)
            {
                case 3:
                    GuestAction(narrow ? "I’ll build" : "Explore as Runa");
                    if(!narrow) ExecuteMap(MapCommand.Role,0);
                    var frame=town.Sites.Find(s=>s.IsHome && !s.Complete);
                    if(frame==null) throw new Exception("Expected cottage frame");
                    FrameCottage(frame);
                    Shot("CottageFrame");
                    break;
                case 4:
                    Advance(Town.DaySeconds-town.DayTick/20+65);
                    if(!town.VisitingPair || town.Villagers!=6 || !Save()) throw new Exception("Family arrival");
                    var empty=town.SharedHome;
                    if(empty==null || empty.Occupants!=0 || world.CottageDetail(town.Sites.IndexOf(empty)))
                        throw new Exception("Expected finished empty cottage");
                    FrameCottage(empty);
                    Shot("EmptyCottage");
                    break;
                case 5:
                    world.RotateMap(-world.Yaw);
                    world.Size=zoom=3.5f;
                    world.Focus(town.SquareX,town.SquareZ);
                    break;
                case 6: Shot("FamilyCart"); break;
                case 7: Visit(); Shot("FamilyOffer"); break;
                case 8:
                    GuestAction("Shelter for two more nights");
                    if(!town.Lodging || town.Villagers!=6) throw new Exception("Guest beds");
                    Shot("FamilyShelter");
                    break;
                case 9:
                    StartValley(saved);
                    if(!town.Lodging || !town.VisitingPair) throw new Exception("Lost family");
                    break;
                case 10:
                    if(personal)
                    {
                        GuideRuna();
                        if(town.MoveTo(town.SquareX,town.SquareZ)!="") throw new Exception("Walk to the cart");
                        for(int i=0;i<800 && town.HasTarget;i++) Advance(.05f);
                        if(!town.AtSquare || !town.VisitingPair)
                            throw new Exception($"Walk to square before accepting {town.AtSquare} {town.VisitingPair} {town.Workers[town.Player].Task} {town.HasTarget}");
                    }
                    Visit();
                    var offer=town.SharedHome;
                    GuestAction("Offer a home together");
                    if(town.VisitorWaiting || town.Villagers!=8 || !town.ValidHomes() ||
                        town.HomeOf(town.Workers[6])!=offer || town.HomeOf(town.Workers[7])!=offer ||
                        !saved.Town.Workers[6].Carpenter) throw new Exception("Shared home");
                    if(personal)
                    {
                        if(!Personal || !town.GuidingHero || follow==6) throw new Exception("Keep control of Runa");
                        Shot("PersonalWelcome");
                        break;
                    }
                    if(follow!=6 || town.Companion(town.Workers[6])!=town.Workers[7] ||
                        !CompanyLine(town.Workers[6],town.Workers[7]).Contains(SiteName(offer)))
                        throw new Exception("Follow the carpenter to the promised home");
                    Advance(4);
                    UpdatePresentation(0,1,false);
                    Shot("NewNeighbours");
                    break;
                case 11:
                    Back();
                    if(follow!=-1 || town.Workers[6].Task!=Work.Visit) throw new Exception("Leave them walking");
                    Advance(6);
                    var lead=town.Workers[6];
                    var junior=town.Workers[7];
                    var home=town.HomeOf(lead);
                    if(lead.X!=home.GateX || lead.Z!=home.GateZ || town.Meetings(lead,junior)!=1 ||
                        (world.Feet(lead)-new Vector2(home.GateX,home.GateZ)).sqrMagnitude>1 ||
                        (world.Feet(junior)-new Vector2(home.GateX,home.GateZ)).sqrMagnitude>1 ||
                        !world.CottageDetail(town.Sites.IndexOf(home))) throw new Exception("Meet at the dressed cottage");
                    FrameCottage(home);
                    Shot("Settled");
                    // Separate sample possessions, never a reward for admission.
                    if(!lead.Add(Good.Stone,2) || !junior.Add(Good.Plank) || !Save()) throw new Exception("Save packs");
                    break;
                case 12:
                    StartValley(saved);
                    var first=town.Workers[6];
                    var second=town.Workers[7];
                    var cottage=town.HomeOf(first);
                    if(!first.Carpenter || cottage!=town.HomeOf(second) || town.Meetings(first,second)!=1 ||
                        first.Count(Good.Stone)!=2 || second.Count(Good.Plank)!=1 ||
                        !world.CottageDetail(town.Sites.IndexOf(cottage))) throw new Exception("Lost family details");
                    FrameCottage(cottage);
                    Shot("SettledAgain");
                    break;
                case 13:
                    var resident=town.Workers[6];
                    var cousin=town.Workers[7];
                    if(town.Closest(resident)!=cousin || BondLabel(resident,cousin,1)!="Housemates" ||
                        BondLabel(resident,town.Workers[0],1)!="Acquaintances" || BondLabel(resident,cousin,2)!="Friends")
                        throw new Exception("Show the actual household on the first shared visit");
                    SelectWorker(6);
                    UpdatePresentation(0,1,false);
                    GuestAction("Neighbour book");
                    Shot("Cousins");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckRestorationOrders(int step)
        {
            if(step<=2) return CheckVillageStart(step,true);
            void VisitMayor()
            {
                ExecuteMap(MapCommand.More,0);
                GuestAction("Mayor");
                if(panel!=Panel.Mayor) throw new Exception("Missing mayor route");
            }
            switch(step)
            {
                case 3:
                    GuestAction(narrow ? "I’ll build" : "Explore as Runa");
                    if(!narrow) ExecuteMap(MapCommand.Role,0);
                    VisitMayor();
                    Shot("Mayor");
                    break;
                case 4: GuestAction("Restorations"); Shot("Restorations"); break;
                case 5:
                    Back();
                    if(panel!=Panel.Mayor || town.OldWorks!=Restoration.All || town.Available(Good.Stone)!=3)
                        throw new Exception("Closing spent stock");
                    GuestAction("Restorations");
                    GuestAction("Repair bridge · 1 stone");
                    break;
                case 6:
                    StartValley(saved);
                    if(town.BridgeBuilder==null || town.Available(Good.Stone)!=2) throw new Exception("Missing old crossing");
                    VisitMayor();
                    GuestAction("Restorations");
                    Shot("AfterBridge");
                    break;
                case 7:
                    GuestAction("Restore mill · 2 planks, 1 stone");
                    VisitMayor();
                    GuestAction("Restorations");
                    GuestAction("Reclaim field · 1 stone");
                    break;
                case 8:
                    StartValley(saved);
                    if(town.OldWorks!=Restoration.None || town.Available(Good.Stone)!=0 ||
                        town.Available(Good.Plank)!=2) throw new Exception("Lost restoration costs");
                    Advance(100);
                    world.Size=zoom=9;
                    world.Focus(1,0);
                    break;
                case 10:
                    if(!town.Sites.Exists(s=>s.Complete && s.Kind==Kind.Farm && s.Extended) ||
                        !town.Sites.Exists(s=>s.Complete && s.Kind==Kind.Sawmill) ||
                        town.Bridges.Count==0 || !Save()) throw new Exception("Unfinished restoration");
                    Shot("Restored");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckVillageStart(int step,bool quick)
        {
            void Press(string caption)
            {
                RefreshScreen();
                SubmitButton(hitLayer.Q<ScreenAction>(caption) ?? throw new Exception("Missing "+caption));
                RefreshScreen();
            }
            if(step==1) return CheckMeadow(1);
            if(quick)
            {
                switch(step)
                {
                    case 2:
                        Press("Start with a village");
                        if(town.Villagers!=6 || !town.ValidHomes() || !town.Plots.Exists(p=>p.Crop==Crop.Turnip && p.Ripe))
                            throw new Exception("Missing inhabited start");
                        CheckPlannerChoice();
                        Shot("VillageChoice");
                        break;
                    case 3:
                        StartValley(saved);
                        CheckPlannerChoice();
                        Press("I’ll build");
                        if(town.UnreadLetters!=0 || hitLayer.Q<ScreenAction>("Later")!=null ||
                            hitLayer.Q<ScreenAction>("Plan woodcutter")==null) throw new Exception("Quiet village project");
                        if(panel!=Panel.Map || saved.ChoosingMayor || saved.Town.Steward!=-1) throw new Exception("Save mayor answer");
                        if(!overview || town.Planning || !town.HallReady || town.Hour!=9 ||
                            town.Available(Good.Plank)!=4 || !Save()) throw new Exception($"Immediate Village {overview} {town.Planning} {town.HallReady} {town.Hour} {town.Available(Good.Plank)}");
                        Shot("VillageStart");
                        break;
                    case 4:
                        StartValley(saved);
                        if(panel!=Panel.Map || town.Steward!=-1 || !overview || !town.HallReady || !town.CanPlace(Kind.Woodcutter,-5,0))
                            throw new Exception("Build on restored start");
                        ExecuteMap(MapCommand.Role,0);
                        if(!Personal || !town.GuidingHero) throw new Exception("Switch to Runa");
                        toast="";
                        break;
                    case 5: Shot("QuickRuna"); break;
                    case 6:
                        StartValley(saved);
                        if(!town.Sites.Exists(s=>s.Kind==Kind.Cottage && s.Stage==2))
                            throw new Exception("Missing cottage frame");
                        world.Size=zoom=8;
                        world.Focus(0,-1);
                        foreach(Transform plant in world.transform)
                        {
                            if(!plant.gameObject.activeInHierarchy || plant.name!="Meadow shrub") continue;
                            var pos=plant.position;
                            int x=Mathf.RoundToInt(pos.x)-town.HallX,z=Mathf.RoundToInt(-pos.z)-town.HallZ;
                            if(x*x+z*z<=81) throw new Exception("Shrub in the village clearing");
                        }
                        Shot("Morning0");
                        break;
                    case 7: case 8: case 9:
                        world.Turn(1,true);
                        Shot("Morning"+(step-6));
                        break;
                    case 10:
                        world.Turn(1,true);
                        Advance(90);
                        world.Size=zoom=narrow ? 4.4f : 3.2f;
                        world.Focus(town.BonfireX,town.BonfireZ);
                        break;
                    case 11:
                        if(town.Beds<8 || !world.transform.Find("Bonfire/Common hearth/Campfire").gameObject.activeInHierarchy)
                            throw new Exception("No finished home or evening fire");
                        Shot("EveningBonfire");
                        break;
                    case 12:
                        StartValley(saved);
                        PlaceMode(Kind.Woodcutter);
                        if(target is not Vector2Int at || !town.CanPlace(blueprint,at.x,at.y))
                            throw new Exception("Missing first site");
                        Shot("FirstSite");
                        break;
                    case 13:
                        int count=town.Sites.Count, timber=town.Available(Good.Plank);
                        Map();
                        if(town.Sites.Count!=count || town.Available(Good.Plank)!=timber || target.HasValue)
                            throw new Exception("Cancel first project");
                        PlaceMode(Kind.Cottage);
                        Pick(world.View.WorldToScreenPoint(world.Ground(-4,-3)));
                        if(target!=new Vector2Int(-4,-3)) throw new Exception("Move first project");
                        ConfirmTool();
                        if(town.Sites.Count!=count+1) throw new Exception("First project");
                        break;
                    case 14:
                        StartValley(null,Town.InhabitedVillage(9,Difficulty.Normal));
                        Advance(88);
                        world.Focus(town.BonfireX,town.BonfireZ);
                        world.Size=zoom=narrow ? 4.5f : 3.2f;
                        break;
                    case 15:
                        if(town.Workers.FindAll(w=>w.Task==Work.Bonfire && w.Steps==0).Count!=2 ||
                            !Save()) throw new Exception("Two storytellers");
                        Shot("Stories");
                        break;
                    case 16:
                        StartValley(saved);
                        Advance(20);
                        if(!town.Friendships.Exists(p=>p.ByFire)) throw new Exception("Remember the evening");
                        break;
                }
                return ProofAction.Hold;
            }
            if(step==2) return CheckMeadow(2);
            switch(step)
            {
                case 3: Press(FieldBook); Shot("Actions"); break;
                case 4:
                    Press("Found village");
                    PreviewHall(new Vector2Int(town.RiverX(0),0));
                    RefreshScreen();
                    if(siteNotes=="" || town.HasStop) throw new Exception("Water preview");
                    Press("Cancel");
                    Press(FieldBook);
                    Press("Found village");
                    Pick(world.View.WorldToScreenPoint(world.Ground(-4,0)));
                    Press("Rotate");
                    if(target!=new Vector2Int(-4,0) || planFacing!=1 || siteNotes!="") throw new Exception("Moved hall "+siteNotes);
                    Shot("PlaceHall");
                    break;
                case 5:
                    Press("Confirm site");
                    Press("Back");
                    if(town.HasStop || !placingHall) throw new Exception("Reconsider hall");
                    Press("Confirm site");
                    Shot("CallCart");
                    break;
                case 6:
                    Press("Call the cart");
                    Advance(1);
                    if(!town.SettlersComing || !Save()) throw new Exception("Save incoming cart");
                    Shot("Cart");
                    break;
                case 7:
                    StartValley(saved);
                    Advance(2.3f);
                    toast="";
                    if(!town.UnloadingCart) throw new Exception("Unload");
                    Shot("Unloading");
                    break;
                case 8:
                    Advance(1);
                    CheckPlannerChoice();
                    Press("I’ll build");
                    if(saved.ChoosingMayor || !Personal || !town.GuidingHero || town.Planning || town.HallX!=-4 || town.Sites[0].Facing!=1 ||
                        !town.FoundedVillage || !Save()) throw new Exception("Handoff at chosen hall");
                    Shot("Work");
                    break;
                case 9:
                    StartValley(saved);
                    Advance(20);
                    var hall=world.transform.Find("Hall");
                    if(!town.HallReady || !hall || Quaternion.Angle(hall.localRotation,Quaternion.Euler(0,90,0))>.01f ||
                        !Save()) throw new Exception("Rotated hall");
                    toast="";
                    Shot("Ready");
                    break;
                case 10:
                    CheckDock();
                    if(!PhoneField) GuestAction(FieldBook);
                    GuestAction("Build");
                    if(panel!=Panel.Construct || !Personal) throw new Exception("Build without leaving Runa");
                    GuestAction("Materials");
                    ChoosePlan(0);
                    Pick(world.View.WorldToScreenPoint(world.Ground(-5,0)));
                    if(!Personal || tool!=Tool.Place || blueprint!=Kind.Woodcutter || !target.HasValue ||
                        WalkingMode || town.HasTarget || town.Sites.Count!=1) throw new Exception("Preview without walking");
                    GuestAction("Cancel");
                    CheckDock();
                    break;
                case 11:
                    toast="";
                    GuestAction(FieldBook);
                    Shot("RunaAfter");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckFjordClock(int step)
        {
            if(step==1)
            {
                highlands=true;
                StartMeadow(true);
                Map();
                RefreshScreen();
                var sky=world.FieldClock();
                uint revision=sky.updateCount;
                paused=true;
                Advance(1);
                if(world.FieldClock()!=sky || sky.updateCount!=revision) throw new Exception("Paused sky changed");
                paused=false;
                int mark=town.ClockMark;
                town.DayTick++;
                if(town.ClockMark!=mark || world.FieldClock().updateCount==revision)
                    throw new Exception("Sky should move between caption updates");
                return ProofAction.Hold;
            }
            int second=step-2;
            if(second==Town.DaySeconds) town.Day++;
            town.DayTick=(second%Town.DaySeconds)*20;
            world.Refresh(0,reduced);
            RefreshScreen();
            if(second%30==0 || Environment.GetEnvironmentVariable("VALLEY_CLOCK_FRAMES")=="1")
                Shot($"Clock{second:D3}");
            return ProofAction.Hold;
        }

        void CheckNavigationRow()
        {
            RefreshScreen();
            if(hitLayer.Q<ScreenAction>("Runa")!=null ||
                hitLayer.Q<ScreenAction>("Map")?.key.Item1!=new Rect(W-166,14,44,44) ||
                hitLayer.Q<ScreenAction>("Journal")?.key.Item1!=new Rect(W-114,12,50,48) ||
                hitLayer.Q<ScreenAction>("Settings")?.key.Item1!=new Rect(W-58,12,48,48))
                throw new Exception("Expected the shared Map, Journal and Settings row");
        }

        ProofAction CheckMeadowMap(int step)
        {
            if(step<=2) return CheckMeadow(step);
            switch(step)
            {
                case 3:
                    CheckNavigationRow();
                    Shot("RunaHeader"); break;
                case 4: GuestAction("Map"); Shot("SoloMap"); break;
                case 5:
                    Back();
                    if(!Personal || town.HasTarget || panel!=Panel.Map) throw new Exception("Map changed Runa");
                    GuestAction("Map");
                    GuestAction("Walk to inn");
                    for(int i=0;i<1200 && !town.AtInn;i++) town.Tick(.05f);
                    if(!town.AtInn) throw new Exception("Walk from map");
                    break;
                case 6:
                    StartValley(null,Town.InhabitedVillage(9,Difficulty.Normal,true));
                    CheckNavigationRow();
                    Shot("VillageHeader");
                    break;
                case 7:
                    GuestAction("Sky clock");
                    GuestAction("Free time");
                    if(artLayer.Q<TimeSlider>()!=null || town.SetFreeTime(true,0)) throw new Exception("Mayor owns policy");
                    Shot("MayorTime");
                    break;
                case 8:
                    GuestAction("Done");
                    town.SetPlanning(false);
                    GuestAction("Sky clock");
                    GuestAction("Free time");
                    artLayer.Q<TimeSlider>("Social time").value=3;
                    artLayer.Q<TimeSlider>("Fun").value=0;
                    RefreshScreen();
                    if(town.SocialTime!=3 || town.FunTime!=0 || !Save()) throw new Exception("Free time sliders");
                    Shot("FreeTime");
                    break;
                case 9:
                    foreach(string track in new[]{"Social time","Fun"})
                    {
                        var slider=artLayer.Q<TimeSlider>(track);
                        var picked=slider.panel.Pick(slider.worldBound.center);
                        if(picked!=slider && (picked==null || !slider.Contains(picked))) throw new Exception("Cannot drag "+track);
                    }
                    GuestAction("Done");
                    StartValley(saved);
                    if(town.SocialTime!=3 || town.FunTime!=0) throw new Exception("Free time restore");
                    GuestAction("Map"); Shot("VillageMap"); break;
                case 10:
                    GuestAction("View inn");
                    if(Personal || panel!=Panel.Map) throw new Exception("View inn");
                    GuestAction("Map");
                    GuestAction("Adventure map");
                    if(!atlas) throw new Exception("Adventure map");
                    if(!zones.Contains(AdventureBounds)) throw new Exception("Adventure map passes input to the world");
                    Shot("AdventureFromVillage");
                    break;
                case 11:
                    Deselect();
                    ExecuteMap(MapCommand.Role,0);
                    GuestAction("Map");
                    if(!Personal || panel!=Panel.MeadowMap) throw new Exception("Founded Runa map");
                    Back();
                    GuestAction("Sky clock");
                    GuestAction("Daily report");
                    Shot("DailyTime");
                    break;
                case 12:
                    GuestAction("Free time");
                    if(panel!=Panel.FreeTime) throw new Exception("Daily report hours");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckMeadow(int step,bool leaveMail=false)
        {
            void Press(string caption)
            {
                SubmitButton(hitLayer.Q<ScreenAction>(caption) ?? throw new Exception("Missing button: "+caption));
                RefreshScreen();
            }
            switch(step)
            {
                case 1:
                    saved=null;
                    RefreshScreen();
                    Press("Play");
                    Press("River Meadow");
                    if(hitLayer.Q<ScreenAction>("Start as Runa")==null || hitLayer.Q<ScreenAction>("Hard")!=null ||
                        hitLayer.Q<ScreenAction>("Start with a village")==null) throw new Exception("Two starts");
                    Press("Easy");
                    Press("Normal");
                    Shot("MeadowChoice");
                    break;
                case 2:
                    Press("Start as Runa");
                    if(InFilm) SkipOpening();
                    if(!Personal || !town.SeekingHome || town.Workers.Count!=1 || saved==null)
                        throw new Exception("Expected a saveable, unclaimed meadow");
                    string current=saved.Build;
                    saved.Build="foreign";
                    if(ValleySave.Parse(JsonUtility.ToJson(saved))!=null) throw new Exception("Foreign journey accepted");
                    saved.Build=current;
                    RefreshScreen();
                    if(TouchControls && (hitLayer.Q<ScreenAction>("Build")==null ||
                        hitLayer.Q<ScreenAction>("Pack")==null || hitLayer.Q<ScreenAction>("Actions")!=null ||
                        hitLayer.Q<ScreenAction>("Gather")!=null))
                        throw new Exception("Expected three direct phone shortcuts without idle work");
                    if(hitLayer.Q<ScreenAction>(TouchControls ? "Overview" : "Actions")==null || hitLayer.Q<ScreenAction>("Journal")==null || hitLayer.Q<ScreenAction>("Pause")!=null ||
                        hitLayer.Q<ScreenAction>("Fish")!=null || suggestion?.IsFish==true || hitLayer.Q<ScreenAction>("Runa")!=null)
                        throw new Exception("Expected a quiet trail header and folded actions");
                    if(hitLayer.Q<ScreenAction>("Shelter")!=null)
                        throw new Exception("Settlement belongs in Camp");
                    if(leaveMail) break;
                    Press("Journal");
                    Press("River lamp"); Press("Runa’s day");
                    if(panel!=Panel.Lantern || innPage!=InnPage.Care) throw new Exception("Care through the journal");
                    Press("Back");
                    Press("Back");
                    TurnFromSettings("Rotate left");
                    TurnFromSettings("Rotate right");
                    Press("Sky clock");
                    Press("Pause");
                    if(!paused) throw new Exception("Pause from sky clock");
                    Press("Play");
                    if(paused) throw new Exception("Resume from sky clock");
                    Press("Sky clock");
                    Press(FieldBook);
                    if(hitLayer.Q<ScreenAction>("Find Runa")!=null || hitLayer.Q<ScreenAction>("Shelter")!=null ||
                        hitLayer.Q<ScreenAction>("Signe")!=null || hitLayer.Q<ScreenAction>("Mill story")!=null)
                        throw new Exception("World actions only");
                    Press("Build");
                    Back();
                    RefreshScreen();
                    Press("Gather");
                    Press("Back");
                    Press("Back");
                    int unread=town.UnreadLetters;
                    Press("Journal");
                    if(hitLayer.Q<ScreenAction>("Camp")!=null || hitLayer.Q<ScreenAction>("Fish")!=null)
                        throw new Exception("Journal must not start work");
                    Press("Back");
                    Press("Pack");
                    if(panel!=Panel.Pack || hitLayer.Q<ScreenAction>("Hall stores")!=null) throw new Exception("Solo pack");
                    Press("Done");
                    Press(FieldBook);
                    Press("People");
                    Press("Back");
                    Press(PhoneField ? "My day" : "Overview");
                    if(innPage!=InnPage.Care || panel!=Panel.Lantern) throw new Exception("Personal overview");
                    Press("Back"); Press("Back");
                    if(town.HasTarget || town.Timber!=1 || town.UnreadLetters!=unread || town.InvitationSent)
                        throw new Exception("Browsing changed journey");
                    CheckDock();
                    Shot("MeadowArrival");
                    break;
                case 3:
                    StartValley(saved);
                    if(!Personal || !town.SeekingHome || toast!="") throw new Exception("Resume Runa quietly");
                    RefreshScreen();
                    Press(FieldBook);
                    Press("Build");
                    Press("Shelter");
                    Press("Cancel");
                    if(!town.SeekingHome || town.Timber!=1) throw new Exception("Preview must leave the meadow unclaimed");
                    Press(FieldBook);
                    Press("Build");
                    Press("Campfire");
                    if(!target.HasValue || town.CampIssue(target.Value.x,target.Value.y)!="" ||
                        town.HasTarget || town.HasStop || town.Timber!=1) throw new Exception("Dry camp preview");
                    Shot("DryCamp");
                    Press("Light fire");
                    Advance(4);
                    if(!town.TemporaryFire || town.Timber!=0) throw new Exception("Temporary fire");
                    toast="";
                    Shot("CookingStop");
                    break;
                case 4:
                    RefreshScreen();
                    Press(FieldBook);
                    Press("Gather");
                    Press("Fish");
                    CheckDock();
                    Advance(20);
                    if(town.PersonalFish!=1) throw new Exception("Fish for supper");
                    RefreshScreen();
                    if(!town.AtFire)
                    {
                        Press("Walk to camp");
                        Advance(12);
                    }
                    break;
                case 5:
                    RefreshScreen();
                    Press("Cook");
                    Press("Grill fish");
                    Press("Make porridge");
                    Press("Eat porridge");
                    if(town.GrilledFish!=1 || town.MealsEaten!=1 || !Save()) throw new Exception("Cook by the fire");
                    Shot("FireMenu");
                    break;
                case 6:
                    StartValley(saved);
                    RefreshScreen();
                    Press(FieldBook);
                    Press("Build");
                    Press("Sleep");
                    Press("Sleep until morning");
                    Press(FieldBook);
                    Press("Build");
                    Press("Pack up");
                    if(town.HasStop || town.Day!=2 || town.Timber!=0) throw new Exception("Breakfast departure");
                    Press(FieldBook); Press("Gather");
                    Press("Cut fir");
                    Advance(14);
                    if(town.Timber!=1) throw new Exception("Timber in pack");
                    break;
                case 7:
                    RefreshScreen();
                    Press("Journal");
                    Press("River lamp"); Press(SupperLabel);
                    if(town.HasTarget || town.SupperPromised) throw new Exception("Reading started travel or work");
                    Press("Walk to Signe");
                    Advance(30);
                    RefreshScreen();
                    Press("Talk to Signe");
                    Press("I’ll help");
                    Press("Talk to Signe");
                    Press("Share grilled fish");
                    Press("Back");
                    if(!town.SupperShared || !Save()) throw new Exception("A favour for Signe");
                    break;
                case 8:
                    StartValley(saved);
                    if(!town.SupperShared || town.MoveTo(-4,1)!="") throw new Exception("Return from Signe");
                    for(int i=0;i<400 && town.HasTarget;i++) Advance(.05f);
                    var runa=town.Workers[town.Player];
                    if(town.Timber<1 || town.CampIssue(-4,0)!="")
                        throw new Exception($"Shelter approach {runa.X},{runa.Z} timber {town.Timber} {town.CampIssue(-4,0)}");
                    RefreshScreen();
                    Press(FieldBook);
                    Press("Build");
                    Press("Shelter");
                    Press("Build shelter");
                    Advance(2);
                    if(!town.BuildingHome || !Save()) throw new Exception("Save hand construction");
                    break;
                case 9:
                    StartValley(saved);
                    Advance(5);
                    if(!town.AtFire || town.SeekingHome || town.InvitationSent || town.Sites[0].X!=-4)
                        throw new Exception("A home without workers");
                    toast="";
                    Shot("MeadowHome");
                    break;
                case 10:
                    RefreshScreen();
                    Press(FieldBook);
                    Press("Found village");
                    Press("Confirm site");
                    Shot("HallChoice");
                    break;
                case 11:
                    Press("Back");
                    if(town.InvitationSent || !town.AtFire) throw new Exception("Preview committed camp");
                    Press("Confirm site");
                    Press("Call the cart");
                    Advance(1);
                    if(!town.InvitationSent || !Save()) throw new Exception("Resume arrival");
                    Shot("ComingHome");
                    break;
                case 12:
                    StartValley(saved);
                    Advance(2.4f);
                    if(!town.UnloadingCart || town.CampGrain!=2 || !Save()) throw new Exception("Unload exactly once");
                    toast="";
                    Shot("Unloading");
                    break;
                case 13:
                    StartValley(saved);
                    Advance(.7f);
                    if(!town.FoundedVillage || town.Available(Good.Grain)!=4 || !Save()) throw new Exception("Automatic founding");
                    toast="";
                    CheckPlannerChoice();
                    Shot("Together");
                    break;
                case 14:
                    GuestAction("Appoint mayor");
                    Advance(1);
                    if(!town.FoundedVillage || town.HallX!=-4 || town.Steward!=0 || !town.GuidingHero ||
                        town.Workers.Count!=3 || town.HallReady || !Save()) throw new Exception("Crew and hall work");
                    toast="";
                    Shot("HallWork");
                    break;
                case 15:
                    StartValley(saved);
                    if(!town.SetPlanning(false)) throw new Exception("Reclaim planning");
                    Advance(20);
                    if(!town.HallReady || town.Available(Good.Plank)!=4 || town.Available(Good.Stone)!=3 || !town.GuidingHero)
                        throw new Exception("Hall completion");
                    if(!town.Place(Kind.Woodcutter,-9,0) || !town.Place(Kind.Sawmill,4,0))
                        throw new Exception("Order timber workshops");
                    Advance(230);
                    if(town.Available(Good.Plank)<1 || !Save()) throw new Exception("Timber delivery");
                    break;
                case 16:
                    StartValley(saved);
                    if(!town.HallReady || !town.SupperShared || town.Available(Good.Plank)<1 ||
                        town.HallX!=-4 || !town.GuidingHero) throw new Exception("Remember village");
                    world.Focus(town.HallX,town.HallZ);
                    zoom=world.Size=UnityEngine.Mathf.Max(7,5/Aspect);
                    toast="";
                    CheckDock();
                    if(hitLayer.Q<ScreenAction>("Enter Village hall")==null) throw new Exception("Door action");
                    Shot("NewVillage");
                    break;
                case 17:
                    orders=true;
                    RefreshScreen();
                    Press("Village life");
                    Press("My supper");
                    if(panel!=Panel.PersonalMeals) throw new Exception("Remember personal meals");
                    Shot("VillageSupper");
                    break;
                case 18:
                    Press("Back");
                    ReturnToTitle();
                    RefreshScreen();
                    Press("New valley");
                    break;
                case 19:
                    SubmitButton(dialogRoot.Q<Button>("Confirm"));
                    RefreshScreen();
                    if(panel!=Panel.Landscapes || saved==null || !saved.Town.HallReady)
                        throw new Exception("Keep village until a new journey starts");
                    Press("River Meadow");
                    Press("Easy");
                    Press("Start as Runa");
                    if(InFilm) SkipOpening();
                    if(!Personal || !town.SeekingHome || town.Mode!=Difficulty.Easy || !saved.Town.SoloJourney)
                        throw new Exception("Replacement must start alone as Runa");
                    break;
            }
            return ProofAction.Advance;
        }

        ProofAction CheckMayor(int step)
        {
            void Press(string caption)
            {
                SubmitButton(hitLayer.Q<ScreenAction>(caption) ?? throw new Exception("Missing button: "+caption));
                RefreshScreen();
            }
            switch(step)
            {
                case 1:
                    saved=null;
                    Settings();
                    break;
                case 2: Shot("TitleSettings"); break;
                case 3:
                    Back();
                    RefreshScreen();
                    chosenValley=Valley.Meadow;
                    Open(Panel.Setup);
                    RefreshScreen();
                    Shot("ValleySetup");
                    break;
                case 4:
                    if(hitLayer.Q<ScreenAction>("Appoint mayor")!=null) throw new Exception("Premature mayor choice");
                    Press("Start in Village");
                    CheckPlannerChoice();
                    Shot("MayorChoice");
                    break;
                case 5:
                    Press("Appoint mayor");
                    CheckVillageOpening(true);
                    Shot("VillageMorning");
                    break;
                case 6:
                    SubmitButton(screen.Q<Button>("Role"));
                    ConsumeMapCommand();
                    if(!town.GuidingHero || !Personal || town.Steward!=1 || !town.Planning) throw new Exception("Mayor handoff");
                    orders=true;
                    RefreshScreen();
                    Press("Village life");
                    Press("Mayor");
                    if(panel!=Panel.Mayor || orders) throw new Exception("Open the mayor from Village life");
                    Shot("MayorProfile");
                    break;
                case 7:
                    Press("Free time");
                    if(panel!=Panel.FreeTime || artLayer.Q<TimeSlider>()!=null) throw new Exception("Mayor schedule");
                    Press("Done");
                    Press("Dismiss mayor");
                    Advance(45);
                    if(!Personal || town.Steward!=-1 || !town.Sites[0].Suspended) throw new Exception("Manual camp");
                    Shot("MayorVacancy");
                    break;
                case 8:
                    Press("Appoint mayor");
                    if(!town.Planning || !Personal || !Save()) throw new Exception("Mayor appointment");
                    ClearScene();
                    Open(Panel.Setup);
                    break;
                case 9:
                    Press("Start in Village");
                    CheckPlannerChoice();
                    Press("I’ll build");
                    CheckVillageOpening(false);
                    if(!Save()) throw new Exception("Manual opening");
                    ClearScene();
                    EnterValley();
                    CheckVillageOpening(false);
                    if(toast!="") throw new Exception("Resume Village quietly");
                    Settings();
                    break;
                case 10:
                    var close=dialogRoot.Q<Button>("Close");
                    if(close==null) throw new Exception("Missing Settings close target");
                    // Scaled panel edges can snap to adjacent device pixels.
                    var size=close.layout.size;
                    if(Mathf.Min(size.x,size.y)<44 || Mathf.Abs(size.x-size.y)*dialogSettings.scale>1.01f ||
                        close.resolvedStyle.borderTopLeftRadius<22)
                        throw new Exception($"Round Settings close target {size} at {dialogSettings.scale}");
                    Shot("MayorSettings");
                    break;
                case 11:
                    chosenValley=Valley.Meadow;
                    difficulty=Difficulty.Easy;
                    BeginRunaProof(true);
                    town.Tick(10);
                    Open(Panel.Mayor);
                    RefreshScreen();
                    Press("Pause planning");
                    Advance(40);
                    if(!Personal || town.PlanningTicks!=200 || town.Sites.Count!=1 || !town.Temporary || !Save())
                        throw new Exception("Planning pause must retain Runa and the review clock");
                    Shot("PlanningPause");
                    break;
                case 12:
                    StartValley(saved);
                    Open(Panel.Mayor);
                    RefreshScreen();
                    Press("Resume planning");
                    Advance(27);
                    if(!Personal || town.Steward!=1 || town.PlanningRound!=1 || town.Sites.Count!=2)
                        throw new Exception("Resume at the saved review");
                    toast="";
                    Shot("PlanningResumed");
                    break;
                case 13: case 15:
                    if(step==13)
                    {
                        Press("Pause planning");
                        Press("Free time");
                        if(panel!=Panel.FreeTime || artLayer.Q<TimeSlider>()!=null || town.SetFreeTime(false,0))
                            throw new Exception("Paused mayor still sets hours");
                        Press("Done");
                        Press("Dismiss mayor");
                        if(town.Steward!=-1 || town.Temporary || !Personal) throw new Exception("End appointment from pause");
                    }
                    BeginRunaProof(true,workshop:true);
                    town.Trees.Clear();
                    town.PackedSupper=false;
                    town.SetStock(Good.Bread,2);
                    town.Today.Opening[(int)Good.Bread]=2;
                    town.SetStock(Good.Grain,0);
                    town.SetStock(Good.Flour,0);
                    town.DayTick=Town.SupperTick-390;
                    if(!town.Place(Kind.Windmill,-7,4) || !town.Place(Kind.Bakery,-11,4) || !town.Place(Kind.Bakery,3,0))
                        throw new Exception("Late supper workplaces");
                    for(int i=1;i<=3;i++) town.Sites[i].Complete=true;
                    town.Sites[1].Ready=Good.Flour;
                    town.Sites[1].ReadyCount=1;
                    if(step==13) town.HaulPriority=2; // Keep the slower route as an explicit control.
                    if(step==15)
                    {
                        RequestVillage();
                        SelectSite(3,true);
                        RefreshScreen();
                        SubmitButton(siteLayer.Q<Button>("Orders"));
                        ConsumeMapCommand();
                        RefreshScreen();
                        SubmitButton(siteLayer.Q<Button>("HaulFirst"));
                        ConsumeMapCommand();
                        if(town.HaulPriority!=3) throw new Exception("Prefer the bakery near home");
                    }
                    Advance(19.5f);
                    if(town.Today.Fed!=(step==15 ? 8 : 4) || town.Today.Baked!=2)
                        throw new Exception("Dinner deadline");
                    break;
                case 14: case 16:
                    Advance(70);
                    if(!Save() || saved.Town.Yesterday.Diners!=8 || saved.Town.Yesterday.Fed!=(step==16 ? 8 : 4))
                        throw new Exception("Yesterday’s dinner");
                    StartValley(saved);
                    OpenBread();
                    RefreshScreen();
                    Press("Yesterday");
                    if(page!=1) throw new Exception("Yesterday report");
                    toast="";
                    Shot(step==16 ? "SupperRouted" : "SupperLate");
                    break;
                case 17:
                    StartValley(null,Town.InhabitedVillage(9,Difficulty.Normal,true));
                    Centre();
                    zoom=world.Size=Mathf.Max(11,10/Aspect);
                    Shot("MayorStart");
                    break;
                case 18:
                    int existing=town.Sites.Count;
                    for(int i=0;i<60;i++) Advance(12);
                    int directions=0;
                    for(int i=existing;i<town.Sites.Count;i++) directions|=1<<town.Sites[i].Facing;
                    if((directions&(directions-1))==0 || !Save()) throw new Exception("Mayor needs varied entrances");
                    StartValley(saved);
                    Centre();
                    zoom=world.Size=Mathf.Max(11,10/Aspect);
                    Shot("MayorStreets");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckOpeningAndRecovery()
        {
            switch(frame)
            {
                case 1:
                    CheckTravellingGear();
                    CheckCast();
                    return ProofAction.Hold;
                case 2:
                    if(music && (!tune || !tune.isPlaying || tune.clip.name!="FjordLights" || !tune.loop))
                        throw new Exception("Title music");
                    if(!music && tune && tune.isPlaying) throw new Exception("Muted title");
                    CheckRetainedTitle();
                    break;
                case 3: Shot("Roadmap"); break;
                case 4: JumpToChapter(1); Shot("Today"); break;
                case 5: JumpToChapter(chapters.Count-3); Shot("Ideas"); break;
                case 6: JumpToChapter(chapters.Count-1); Shot("Vision"); break;
                case 7:
                    if(readOffset!=chapters[chapters.Count-1].top || readOffset<=0)
                        throw new Exception("Last chapter did not reach the top");
                    Back();
                    if(panel!=Panel.Settings) throw new Exception("Roadmap must return to Settings");
                    Back();
                    if(panel!=Panel.Title) throw new Exception("Settings must return to title");
                    break;
                case 8:
                    string release=Environment.GetEnvironmentVariable("VALLEY_RELEASE");
                    if(!string.IsNullOrEmpty(release) && VersionLabel!="v1.0."+release)
                        throw new Exception("Release label "+VersionLabel);
                    Debug.Log("VALLEY version "+VersionLabel);
                    Shot("Title"); break;
                case 9: Settings(); Shot("TitleSettings"); break;
                case 10:
                    CheckOrdinarySettings();
                    OpenRoadmap(); contents=true; Shot("RoadmapContents"); break;
                case 11:
                    if(readOffset!=0) throw new Exception("Roadmap did not restart");
                    Back();
                    if(panel!=Panel.Settings) throw new Exception("Lost settings");
                    SyncDialog();
                    SubmitButton(dialogRoot.Q<Button>("Close"));
                    if(panel!=Panel.Title) throw new Exception("Lost title");
                    ConfirmFrom(Panel.Quit);
                    CheckConfirmationCancel();
                    break;
                case 12:
                    BeginRunaProof(true);
                    if(!Personal || !town.GuidingHero || town.Player!=town.Adventurer || !HasPortrait(Worker.HeroFace) ||
                       !town.AtHall) throw new Exception("Hero opening");
                    int previousSite=site;
                    site=0;
                    var chest=new RoomChest();
                    chest.Slots[0]=new PackSlot { Good=Good.Log, Count=1 };
                    town.Sites[site].Chests.Add(chest);
                    Open(Panel.Remove);
                    SyncDialog();
                    if(dialogRoot.Q<UnityEngine.UIElements.Button>("Confirm").enabledSelf)
                        throw new Exception("Demolition enabled with belongings");
                    Back();
                    SyncDialog();
                    town.Sites[0].Chests.Remove(chest);
                    site=previousSite;
                    Shot("HeroOpening");
                    break;
                case 13:
                    CheckRoleZoom();
                    RequestVillage();
                    SelectWorker(0);
                    if(Personal || town.TakeControl(0) || town.Controlled!=-1 || town.Workers[town.Player].Task!=Work.Standby)
                        throw new Exception("Villager takeover");
                    follow=town.Player;
                    PlayAs();
                    if(!town.GuidingHero) throw new Exception("Return to Runa");
                    Debug.Log("VALLEY hero-only control passed");
                    StartSettlementProof();
                    world.VerifyTerrainWindow();
                    if(DayLabel(1,"Morning")!="Day 1 · Morning" ||
                       DayLabel(1,"Midday")!="Day 1 · Midday" || DayLabel(1,"")!="Day 1" ||
                       DayLabel(2,"")!="Day 2" || DayLabel(2,"Morning")!="Day 2 · Morning")
                        throw new Exception("Stale day or phase");
                    if(SlotNumber(1)!="1" || SlotNumber(50)!="50" || SlotNumber(51)!="51")
                        throw new Exception("Stale slot count");
                    if(!Personal || town.Player!=0 || town.Controlled!=0 || town.Steward!=1) throw new Exception("personal opening");
                    break;
                case 14: Shot("Arrival"); break;
                case 15: TakeCharge(false); Centre(); world.Size=zoom; toast=""; break;
                case 18:
                    orders=false;
                    foreach(float span in new[]{2.4f,7.5f,16f,24f})
                    {
                        world.Size=span;
                        var origin=world.Ground(0,0);
                        var a=world.View.WorldToScreenPoint(origin);
                        var u=world.View.WorldToScreenPoint(origin+Vector3.right)-a;
                        var v=world.View.WorldToScreenPoint(origin-Vector3.forward)-a;
                        float angle=Mathf.Atan2(u.y,u.x)*Mathf.Rad2Deg;
                        var slope=world.Ground(5,-3);
                        var pick=world.GroundAt(world.View.WorldToScreenPoint(slope));
                        if(Mathf.Abs(angle-30)>.01f || Mathf.Abs(u.y+v.y)>.01f || Mathf.Abs(u.x-v.x)>.01f ||
                            Vector2.Distance(pick,new Vector2(5,-3))>.01f) throw new Exception("Projection");
                        Debug.Log($"VALLEY projection {span} {angle} {pick}");
                    }
                    world.Size=zoom;
                    Shot("Opening"); break;
                case 16: CheckVillageMap(); VerifyMix(); break;
                case 17: orders=true; Shot("Commands"); break;
                case 19:
                    Open(Panel.Construct);
                    BrowseBuildMenu();
                    Shot("Build");
                    break;
                case 20:
                    PlaceMode(Kind.Woodcutter);
                    Pick(world.View.WorldToScreenPoint(world.Ground(-3,3)));
                    if(target!=new Vector2Int(-3,3)) throw new Exception("preview anchor");
                    PreviewPlan(target.Value);
                    Shot("Preview"); break;
                case 22:
                    void Build(Kind kind,int x,int z)
                    {
                        int index=town.Sites.Count;
                        PlaceMode(kind);
                        Pick(world.View.WorldToScreenPoint(world.Ground(x,z)));
                        ConfirmTool();
                        if(town.Sites.Count!=index+1) throw new Exception("Order "+kind);
                        var order=town.Sites[index];
                        if(order.Kind!=kind || order.X!=x || order.Z!=z || site!=(order.Clearing ? -1 : index))
                            throw new Exception("Pick "+kind);
                        if(kind==Kind.Farm) order.MayorField=true;
                    }
                    Build(Kind.Woodcutter,-7,4); Build(Kind.Sawmill,4,10);
                    Build(Kind.Quarry,-9,-5); Build(Kind.Farm,0,-6);
                    Build(Kind.Bakery,-4,-1); Build(Kind.Windmill,5,-4);
                    Advance(.5f);
                    if(town.Carried(Good.Plank)==0 || !Save() || saved==null) throw new Exception("save");
                    StartValley(saved);
                    if(town.Carried(Good.Plank)==0) throw new Exception("cargo");
                    break;
                case 23: case 24: case 25:
                    world.Size=zoom=frame==23 ? 2.4f : frame==24 ? 7.5f : 16;
                    world.VerifyTimber(Good.Plank);
                    Shot("TimberPlank"+frame);
                    break;
                case 26:
                    world.Size=zoom=saved.Size;
                    toast="";
                    if(ReferenceEquals(saved.Town,town) || saved.Seconds>=age) throw new Exception("shared checkpoint");
                    int active=PlayerPrefs.GetInt(ValleySave.Prefix+"head");
                    string key=ValleySave.Prefix+active;
                    string current=PlayerPrefs.GetString(key);
                    var badMap=ValleySave.Load();
                    badMap.Town.Map=(Valley)ValleyDefinition.Count;
                    PlayerPrefs.SetString(key,CheckpointStore.Encode(badMap));
                    if(ValleySave.Load()!=null) throw new Exception("Accepted unknown valley");
                    var foreign=ValleySave.Parse(JsonUtility.ToJson(saved));
                    foreign.Build="other-build";
                    PlayerPrefs.SetString(key,CheckpointStore.Encode(foreign));
                    if(ValleySave.Load()!=null) throw new Exception("Accepted a different build's save");
                    PlayerPrefs.SetString(key,current);
                    Debug.Log("VALLEY rejected foreign build and restored current save");
                    float previous=saved.Seconds;
                    if(!Save()) throw new Exception("second checkpoint");
                    if(saved.Seconds!=age || ReferenceEquals(saved.Town.Workers[0],town.Workers[0]))
                        throw new Exception("Checkpoint did not detach from live workers");
                    int latest=PlayerPrefs.GetInt(ValleySave.Prefix+"head");
                    PlayerPrefs.SetString(ValleySave.Prefix+latest,"{}");
                    var recovered=ValleySave.Load();
                    if(recovered==null || recovered.Seconds!=previous) throw new Exception("backup checkpoint");
                    if(badMap.Write()!=null || ValleySave.Load()?.Seconds!=previous)
                        throw new Exception("Rejected replacement lost the valid backup");
                    break;
            }
            return ProofAction.Advance;
        }
    }
}
#endif
