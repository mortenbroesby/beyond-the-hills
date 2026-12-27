#if VALLEY_PROOF
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        ProofAction CheckKnowledge(int step)
        {
            float FisheryOffset() => Mathf.Min(BuildLimit,Array.IndexOf(Projects,(Kind?)Kind.Fishery)/BuildColumns*(CardHeight+CardGap));
            switch(step)
            {
                case 1:
                    BeginRiverSchool();
                    OpenKnowledge();
                    RefreshScreen();
                    var final=Topics[Topics.Length-1];
                    var target=hitLayer.Q<ScreenAction>(StudyName(final)) ?? throw new Exception("Last study missing from keyboard order");
                    target.Focus();
                    RefreshScreen();
                    if(studyOffset!=listLimit || inspected!=Study.Practice || town.KnowledgePoints!=0 ||
                        target.panel.focusController.focusedElement!=target) throw new Exception("Keyboard scroll lost focus or changed study");
                    SubmitButton(target);
                    RefreshScreen();
                    if(inspected!=final) throw new Exception("Keyboard study submit");
                    target.Blur();
                    StudyInput(new ListGesture {type=GestureType.ScrollWheel,mousePosition=listArea.center,delta=Vector2.down*100});
                    GuestAction("Hospitality");
                    if(listOwner!=Panel.Knowledge || listLimit<=0) throw new Exception("Book needs a scrollable study list");
                    void Swipe(GestureType type,Vector2 point) =>
                        StudyInput(new ListGesture {type=type,mousePosition=point});
                    var start=listArea.center+Vector2.up*70;
                    Swipe(GestureType.MouseDown,start);
                    Swipe(GestureType.MouseDrag,start-Vector2.up*140);
                    Swipe(GestureType.MouseUp,start-Vector2.up*140);
                    if(studyOffset!=listLimit || inspected!=Study.Hospitality || town.KnowledgePoints!=0)
                        throw new Exception("Study drag changed selection or balance");
                    RefreshScreen();
                    var last=listArea.position+StudyCard(Topics.Length-1,listArea.width).center;
                    Swipe(GestureType.MouseDown,last);
                    Swipe(GestureType.MouseUp,last);
                    if(inspected!=Topics[Topics.Length-1]) throw new Exception("Last study unreachable");
                    GuestAction("Hospitality");
                    Shot("Requirements");
                    break;
                case 2:
                    GuestAction("+ Scholar");
                    GuestAction("+ Scholar");
                    GuestAction("+ Scholar");
                    if(town.Scholars!=3 || town.KnowledgePoints!=0) throw new Exception("Assign three");
                    Advance(24);
                    if(town.Attending!=3 || town.KnowledgePoints<80) throw new Exception("Earn together");
                    GuestAction("Efficient sawing");
                    Shot("ThreeScholars");
                    break;
                case 3:
                    int bank=town.KnowledgePoints;
                    GuestAction("Unlock · 80 points");
                    if(!town.Unlocked(Kind.Warehouse) || town.KnowledgePoints!=bank-80 ||
                        town.Sites.Exists(s=>s.Kind==Kind.Warehouse)) throw new Exception("Pay without placing");
                    Shot("Unlocked");
                    break;
                case 4:
                    Map();
                    SelectSite(town.SchoolIndex,true);
                    PressOrder(MapCommand.Inside);
                    Advance(.1f);
                    if(world.RoomActivity!="3 scholars at work") throw new Exception("Three scholars inside");
                    Shot("SchoolThree");
                    break;
                case 5:
                    Back();
                    OpenKnowledge();
                    GuestAction("− Release");
                    if(town.Scholars!=2 || !Save()) throw new Exception("Keep two");
                    StartValley(saved);
                    if(town.Scholars!=2 || !town.Learned(Study.Sawing)) throw new Exception("Restore scholars");
                    Map();
                    SelectSite(town.SchoolIndex,true);
                    Shot("School");
                    break;
                case 6:
                    PressOrder(MapCommand.Inside);
                    Advance(.1f);
                    if(world.RoomActivity!="2 scholars at work") throw new Exception("Two scholars inside");
                    Shot("SchoolTwo");
                    break;
                case 7:
                    Back();
                    SelectSite(town.SchoolIndex,true);
                    PressOrder(MapCommand.Knowledge);
                    GuestAction("River crafts");
                    Shot("Discovery");
                    break;
                case 8:
                    GuestAction("Fish smoking");
                    Shot("Recipe");
                    break;
                case 9:
                    Back();
                    if(panel!=Panel.Map) throw new Exception("Leave Book");
                    Open(Panel.Construct);
                    GuestAction("All projects");
                    buildOffset=FisheryOffset();
                    RefreshScreen();
                    Shot("BuildPlans");
                    break;
                case 10:
                    var area=listArea;
                    var point=area.position+BuildCard(Array.IndexOf(Projects,(Kind?)Kind.Fishery),area.width).center;
                    void InspectFishery()
                    {
                        BuildInput(area,new ListGesture {type=GestureType.MouseDown,mousePosition=point});
                        BuildInput(area,new ListGesture {type=GestureType.MouseUp,mousePosition=point});
                    }
                    int before=town.KnowledgePoints;
                    InspectFishery();
                    if(unlockProject!=Kind.Fishery || panel!=Panel.Construct) throw new Exception("Review in Build");
                    GuestAction("Back");
                    if(unlockProject!=null || buildOffset!=FisheryOffset() || town.KnowledgePoints!=before)
                        throw new Exception("Cancel Build purchase");
                    InspectFishery();
                    Shot("BuildReview");
                    break;
                case 11:
                    int points=town.KnowledgePoints;
                    GuestAction("Unlock · 40 points");
                    if(!town.Unlocked(Kind.Fishery) || town.KnowledgePoints!=points-40 || tool==Tool.Place ||
                        panel!=Panel.Construct || unlockProject!=null || buildOffset!=FisheryOffset() ||
                        town.Sites.Exists(site=>site.Kind==Kind.Fishery) || town.BuyKnowledge(Study.Practice))
                        throw new Exception("Build purchase must spend once without placing");
                    Shot("BuildLearned");
                    break;
                case 12:
                    StartValley(saved);
                    if(!town.Unlocked(Kind.Fishery)) throw new Exception("Restore Build purchase");
                    return ProofAction.Finish;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckResearchRewards(int step)
        {
            switch(step)
            {
                case 1:
                    StartValley(null,Town.NewVillage(9,Difficulty.Normal));
                    town.SetPlanning(false);
                    town.Trees.Clear();
                    SeedStudy(Study.Milling);
                    SeedStudy(Study.BatchBaking);
                    town.SetStock(Good.Bread,0);
                    if(!town.Place(Kind.Bakery,-5,0)) throw new Exception("Bakery yard");
                    var oven=town.Sites[1];
                    oven.Complete=true;
                    oven.Progress=1;
                    town.SetStock(Good.Flour,2);
                    for(int i=0;i<1800 && town.Available(Good.Bread)<2;i++) town.Tick(.05f);
                    if(!oven.NextBreadBonus || town.Available(Good.Bread)!=2) throw new Exception("First ordinary batch");
                    break;
                case 2:
                    world.Refresh(0,true);
                    SelectSite(1,true);
                    FrameWorkshop(-5,0,3);
                    if(!Save() || !saved.Town.Sites[1].NextBreadBonus) throw new Exception("Pending bakery bonus");
                    Shot("NextBatch");
                    break;
                case 3:
                    StartValley(saved);
                    var full=town.Sites[1];
                    for(int i=0;i<1800 && !town.Baking(full);i++) town.Tick(.05f);
                    if(!town.Baking(full)) throw new Exception("Start bonus batch");
                    // Fill the hall during baking so that the carrier must leave all three loaves.
                    town.SetStock(Good.Bread,2+town.SpaceFor(Good.Bread));
                    for(int i=0;i<1800 && full.ReadyCount==0;i++) town.Tick(.05f);
                    if(full.ReadyCount!=3 || !Save()) throw new Exception("Save full bakery");
                    StartValley(saved);
                    if(town.Sites[1].ReadyCount!=3 || town.Sites[1].NextBreadBonus)
                        throw new Exception("Recover three loaves");
                    SelectSite(1,true);
                    FrameWorkshop(-5,0,3);
                    world.Refresh(0,true);
                    Shot("FullRack");
                    break;
                case 4:
                    PressOrder(MapCommand.Inside);
                    world.CheckRoomStock(Good.Bread,Good.Bread,Good.Bread);
                    Shot("ThreeLoaves");
                    break;
                case 5:
                    Back();
                    town.SetStock(Good.Bread,0);
                    for(int i=0;i<800 && town.Carried(Good.Bread)==0;i++) town.Tick(.05f);
                    if(town.Carried(Good.Bread)==0 || !Save()) throw new Exception("Save bread carrier");
                    StartValley(saved);
                    break;
                case 6:
                    for(int i=0;i<1200 && town.Available(Good.Bread)<3;i++) town.Tick(.05f);
                    if(town.Available(Good.Bread)!=3 || town.Sites[1].ReadyCount!=0 || town.Carried(Good.Bread)!=0)
                        throw new Exception("Deliver all three loaves once");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckStudiesAndProduction()
        {
            switch(frame)
            {
                case 484:
                    difficulty=Difficulty.Easy;
                    BeginVillageProof();
                    OpenKnowledge();
                    Shot("LockedStudies");
                    return ProofAction.Hold;
                case 485:
                    if(town.AssignScholar() || !town.Place(Kind.School,-5,0) ||
                        town.AssignScholar()) throw new Exception("School required");
                    Map();
                    Advance(25);
                    if(!town.AssignScholar()) throw new Exception("Assign scholar");
                    Advance(.1f);
                    if(town.ScholarPresent || town.KnowledgeTicks!=0)
                        throw new Exception("Study in transit");
                    for(int i=0;i<300 && !town.ScholarPresent;i++) Advance(.05f);
                    if(!town.ScholarPresent) throw new Exception("Scholar arrival");
                    Advance(.2f);
                    if(!world.transform.Find("School/Study lantern").gameObject.activeSelf)
                        throw new Exception("Unlit occupied school");
                    world.Turn(-1,true);
                    SelectSite(town.SchoolIndex,true);
                    FrameWorkshop(-5,0,3.3f);
                    toast="";
                    Shot("LearningHouse");
                    return ProofAction.Hold;
                case 486: case 487: case 488: case 489:
                    Deselect();
                    world.Turn(1);
                    FrameWorkshop(-5,0,2.7f);
                    Shot("SchoolTurn"+(frame-486));
                    return ProofAction.Hold;
                case 490:
                    Advance(27);
                    if(!town.BuyKnowledge(Study.Practice) || !town.Unlocked(Kind.Fishery))
                        throw new Exception("Workshop practice");
                    Advance(16);
                    if(!town.ScholarPresent || !Save() || saved==null || saved.Town.Scholar!=town.Scholar ||
                        saved.Town.KnowledgeTicks!=town.KnowledgeTicks)
                        throw new Exception("Scholar checkpoint");
                    OpenKnowledge();
                    Shot("VillageKnowledge");
                    return ProofAction.Hold;
                case 491:
                    inspected=Study.Sawing;
                    if(!Save() || saved.Town.KnowledgeTicks!=town.KnowledgeTicks)
                        throw new Exception("Knowledge balance checkpoint");
                    Shot("BankedKnowledge");
                    return ProofAction.Hold;
                case 492:
                    inspected=Study.Milling;
                    Advance(40);
                    town.PauseStudy();
                    Advance(.1f);
                    if(!town.BuyKnowledge(Study.Milling) || town.Scholar!=-1 || !town.Unlocked(Kind.Fishery)
                        || town.Unlocked(Kind.Warehouse)) throw new Exception("Milling study");
                    if(world.transform.Find("School/Study lantern").gameObject.activeSelf)
                        throw new Exception("Lit empty school");
                    Shot("MillingLearned");
                    return ProofAction.Hold;
                case 493:
                    Open(Panel.Construct);
                    buildGroup=AllProjects;
                    buildOffset=BuildLimit;
                    if(world.BuildChoice(Kind.Fishery)!=world.BuildPortrait(Kind.Fishery) ||
                        world.BuildChoice(Kind.Warehouse)==world.BuildPortrait(Kind.Warehouse))
                        throw new Exception("Only learned projects return to colour");
                    Shot("StudyUnlock");
                    return ProofAction.Hold;
                case 494:
                    if(!town.AssignScholar()) throw new Exception("Research after milling");
                    if(!town.Place(Kind.Bakery,3,0)) throw new Exception("Bakery yard");
                    town.Sites[town.Sites.Count-1].Complete=true;
                    town.SetStock(Good.Flour,2);
                    Advance(43);
                    if(town.Today.Baked==0 || !Save() || saved.Town.Today.Baked!=town.Today.Baked)
                        throw new Exception("Bread balance checkpoint");
                    Open(Panel.Goods);
                    Shot("DailyGoods");
                    return ProofAction.Hold;
                case 495:
                    OpenBread();
                    Shot("BreadReport");
                    return ProofAction.Hold;
                case 496:
                    Back();
                    if(panel!=Panel.Goods) throw new Exception("Back to goods");
                    Debug.Log("VALLEY bread report and daily stock passed");
                    Map();
                    Advance(8);
                    if(!town.BuyKnowledge(Study.Sawing) || !town.AssignScholar())
                        throw new Exception("Research the practical branches");
                    OpenKnowledge();
                    Shot("PracticalStudies");
                    return ProofAction.Hold;
                case 497:
                    Advance(105);
                    if(!town.BuyKnowledge(Study.Smoking) || !town.BuyKnowledge(Study.Nursery)) throw new Exception("Practical purchases");
                    town.PauseStudy();
                    town.Fish=2;
                    town.SetStock(Good.Log,1);
                    if(!town.Learned(Study.Nursery) || !town.CanSmoke) throw new Exception("Missing practical skill");
                    Open(Panel.Daily);
                    Shot("MealsAfterStudy");
                    return ProofAction.Hold;
                case 498:
                    OpenKnowledge();
                    inspected=Study.Smoking;
                    OpenSmoking();
                    if(panel!=Panel.Smoking || town.Fish!=2 || town.Available(Good.Log)!=1)
                        throw new Exception("View recipe without spending");
                    Shot("SmokeFish");
                    return ProofAction.Hold;
                case 499:
                    Back();
                    if(panel!=Panel.Knowledge || inspected!=Study.Smoking) throw new Exception("Return from recipe");
                    Map();
                    if(!town.Place(Kind.Fishery,5,4)) throw new Exception("Fisher hut site");
                    town.Sites[town.Sites.Count-1].Complete=true;
                    SelectSite(town.Sites.Count-1,true);
                    OpenSmoking();
                    if(panel!=Panel.Smoking || !town.SmokeFish() || !Save() || saved.Town.SmokedFish!=3)
                        throw new Exception("Smoked supper restore");
                    Back();
                    if(panel!=Panel.Map || site<0) throw new Exception("Return to fisher hut");
                    BeginVillageProof();
                    town.Trees.Clear();
                    SeedStudy(Study.Handcarts);
                    if(!town.Place(Kind.Woodcutter,-7,4) || !town.Place(Kind.Sawmill,-7,-1))
                        throw new Exception("Cart placement");
                    town.Sites[1].Complete=town.Sites[2].Complete=true;
                    town.Sites[1].Forester=false;
                    town.Sites[1].Stores[(int)Good.Log]=4;
                    for(int i=0;i<600 && !town.Workers.Exists(w=>w.CartLog);i++) town.Tick(.05f);
                    town.Tick(.8f);
                    if(!town.Workers.Exists(w=>w.CartLog) || !Save() || !saved.Town.Workers.Exists(w=>w.CartLog))
                        throw new Exception("Cart restore");
                    StartValley(saved);
                    Advance(.15f);
                    toast="";
                    return ProofAction.Hold;
                case 500: case 501: case 502: case 503:
                    if(frame>500) world.Turn(1,true);
                    var porter=town.Workers.Find(w=>w.CartLog);
                    world.Focus(porter.X,porter.Z);
                    world.Size=zoom=narrow ? 2.4f : 1.65f;
                    world.VerifyTimber(Good.Log,town.Workers.IndexOf(porter));
                    Shot("Handcart"+(frame-500));
                    return ProofAction.Hold;
            }
            return ProofAction.Advance;
        }
    }
}
#endif
