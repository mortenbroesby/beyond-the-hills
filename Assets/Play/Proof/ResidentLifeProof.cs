#if VALLEY_PROOF
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        void GuestAction(string title)
        {
            RefreshScreen();
            SubmitButton(hitLayer.Q<ScreenAction>(title) ?? throw new Exception("Missing "+title));
            RefreshScreen();
        }

        ProofAction CheckPopulation(int step)
        {
            if(step==1)
            {
                CheckTravellingGear();
                CheckCast();
                chosenValley=Valley.Meadow;
                difficulty=Difficulty.Easy;
                BeginVillageProof();
                town.DayTick=0;
                town.Trees.Clear();
                town.SetStock(Good.Plank,14);
                SelectSite(0,true);
                PlaceSquareProof();
                Deselect();
                for(int z=-10;z<=5 && town.Sites.Count<9;z+=5)
                    for(int x=-10;x<=5 && town.Sites.Count<9;x+=5)
                        town.Place(Kind.Cottage,x,z);
                town.SetStock(Good.Bread,20);
                Advance(241);
                if(town.Beds!=16) throw new Exception("Eight homes "+town.Beds);
            }
            if(step==2) world.CheckFittedWalkers(folder);
            if(step<=8)
            {
                if(step>1)
                {
                    town.SetStock(Good.Bread,20);
                    Advance(Town.DaySeconds);
                }
                int face=town.WaitingFace;
                if(!town.VisitorWaiting || !Save()) throw new Exception("Missing visitor "+step);
                if(step==2) StartValley(saved);
                SelectSite(0,true);
                PressOrder(MapCommand.ReviewGuest);
                GuestAction("Welcome "+town.VisitorName);
                if(town.Villagers!=8+step || !HasPortrait(face) || !town.ValidHomes())
                    throw new Exception("Welcome "+step);
                Deselect();
            }
            if(step==9)
            {
                Advance(170);
                if(town.LastSupper!=16 || !Save()) throw new Exception("Supper for sixteen");
                StartValley(saved);
                if(town.Villagers!=16 || town.Workers[town.Player].Name!="Runa") throw new Exception("Lost roster");
                Open(Panel.Daily);
                toast="";
            }
            if(step==11) Shot("Founders");
            if(step==12) page=2;
            if(step==14) Shot("Neighbours");
            if(step==15)
            {
                Map();
                GuideRuna();
                neighbour=town.Controlled;
                Open(Panel.Trades);
                page=1;
                toast="";
            }
            if(step==17) Shot("Tools");
            if(step==18)
            {
                Village();
                Centre();
                world.Focus(0,1);
                world.Size=zoom=narrow ? 6 : 4;
                toast="";
            }
            if(step==21) Shot("Gathering");
            return ProofAction.Hold;
        }

        void FourCottages(bool family=false,bool easy=false)
        {
            difficulty=Difficulty.Easy;
            chosenValley=Valley.Meadow;
            if(easy) BeginVillageProof(); else BeginWorkshopProof();
            town.DayTick=0;
            town.Trees.Clear();
            town.SetStock(Good.Plank,10);
            SelectSite(0,true);
            PlaceSquareProof();
            Deselect();
            foreach(var (x,z) in new[]{(-5,-5),(0,-6),(5,-5),(-5,0)})
                if(!town.Place(family && town.Sites.Count==1 ? Kind.FamilyCottage : Kind.Cottage,x,z)) throw new Exception("Family cottage");
            Advance(140);
            if(town.Beds!=(family ? 10 : 8)) throw new Exception("Expected four homes");
            if(family)
            {
                foreach(var house in town.Sites) house.ResidentFaces=0;
                for(int i=0;i<8;i++) town.Sites[1+i/2].ResidentFaces|=1L<<town.Workers[i].Face;
            }
        }

        ProofAction CheckVillageChoices(int step)
        {
            switch(step)
            {
                case 1: return CheckPacing(1);
                case 2:
                    GuestAction("Start in Village");
                    GuestAction("I’ll build");
                    if(town.SeasonLength!=7 || temporary || !Save()) throw new Exception("Short first year");
                    Open(Panel.Daily);
                    GuestAction("Families");
                    Shot("BeforeSquare");
                    break;
                case 3:
                    FourCottages(true);
                    town.SetStock(Good.Bread,20);
                    Open(Panel.Daily);
                    GuestAction("Families");
                    if(town.FamilyTrial) throw new Exception("Unexpected automatic births");
                    Shot("BirthsOff");
                    break;
                case 4:
                    GuestAction("Allow births");
                    if(!town.FamilyTrial) throw new Exception("Births not enabled");
                    Shot("BirthsOn");
                    break;
                case 5:
                    GuestAction("Pause births");
                    if(town.FamilyTrial) throw new Exception("Births not paused");
                    GuestAction("Back");
                    GuestAction("Seasons");
                    GuestAction("Readiness");
                    Shot("Readiness");
                    break;
                case 6:
                    GuestAction("Winter fires");
                    if(town.HeatingTrial) throw new Exception("Unexpected automatic heating");
                    Shot("HeatingOff");
                    break;
                case 7:
                    GuestAction("Start heating");
                    if(!town.HeatingTrial) throw new Exception("Heating not enabled");
                    Shot("HeatingOn");
                    break;
                case 8:
                    GuestAction("Stop heating");
                    if(town.HeatingTrial) throw new Exception("Heating not stopped");
                    Map();
                    OpenRoadmap();
                    RefreshScreen();
                    JumpToChapter(chapters.FindIndex(c=>c.title=="Choosing a home"));
                    Shot("Guide");
                    break;
                case 9:
                case 10:
                case 11:
                    string title=step==9 ? "Choosing a home for your neighbours" :
                        step==10 ? "Growing families" : "Keeping warm";
                    int line=paragraphs.FindIndex(p=>p.text==title);
                    if(line<0) throw new Exception("Missing guide section "+title);
                    readOffset=paragraphs[line].rect.y;
                    Shot(step==9 ? "HomesGuide" : step==10 ? "FamilyGuide" : "HeatingGuide");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckPacing(int step)
        {
            switch(step)
            {
                case 1:
                    difficulty=Difficulty.Easy;
                    chosenValley=Valley.Meadow;
                    Open(Panel.Setup);
                    GuestAction("7 · Short");
                    Shot("ShortYear");
                    break;
                case 2:
                    GuestAction("Start in Village");
                    GuestAction("I’ll build");
                    CheckVillageOpening(false);
                    if(!town.ShortFirstYear || town.SeasonLength!=7) throw new Exception("Short opening");
                    Open(Panel.Daily);
                    GuestAction("Seasons");
                    Shot("SevenDays");
                    break;
                case 3:
                    GuestAction("Readiness");
                    if(!nextThree || town.WinterOutlook(true).LoavesMissing!=8) throw new Exception("Opening meals");
                    Shot("ThreeMeals");
                    break;
                case 4:
                    GuestAction("Until spring");
                    GuestAction("Bread report");
                    Back();
                    if(nextThree || page!=ReadinessPage || town.WinterOutlook().Suppers!=28)
                        throw new Exception("Keep the full horizon");
                    Shot("FullYear");
                    break;
                case 5:
                    GuestAction("Next 3 suppers");
                    Map();
                    Advance(111); // Serve the packed first supper before staging late autumn.
                    town.Day=21;
                    town.DayTick=Town.DaySeconds*20-1;
                    if(!Save()) throw new Exception("Save short autumn");
                    StartValley(saved);
                    Advance(.1f);
                    if(town.CurrentSeason!=Season.Winter || town.SeasonLength!=7 || town.Day!=22)
                        throw new Exception("Short winter restore");
                    Open(Panel.Daily);
                    GuestAction("Seasons");
                    GuestAction("Readiness");
                    Shot("ShortWinter");
                    break;
                case 6:
                    Map();
                    town.Day=28;
                    town.DayTick=Town.DaySeconds*20-1;
                    Advance(.1f);
                    if(town.Year!=2 || town.SeasonLength!=14 || town.SeasonDay!=1 || !Save())
                        throw new Exception("Full seasons after trial");
                    StartValley(saved);
                    Open(Panel.Daily);
                    GuestAction("Seasons");
                    Shot("SecondYear");
                    break;
                case 7:
                    ClearScene();
                    Open(Panel.Setup);
                    if(shortFirstYear) throw new Exception("Reset trial");
                    Shot("StandardYear");
                    break;
                case 8:
                    GuestAction("Start in Village");
                    GuestAction("Appoint mayor");
                    if(!town.Planning || town.ShortFirstYear || town.SeasonLength!=14) throw new Exception("Standard opening");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckHearth(int step)
        {
            switch(step)
            {
                case 1:
                    FourCottages();
                    town.PackedSupper=false;
                    town.DayTick=0;
                    town.SetStock(Good.Plank,8);
                    town.SetStock(Good.Stone,4);
                    town.SetStock(Good.Bread,5);
                    SeedStudy(Study.Sawing);
                    SeedStudy(Study.Joinery);
                    SeedStudy(Study.Hospitality);
                    if(!town.Place(Kind.Tavern,5,0)) throw new Exception("Place festival tavern");
                    var inn=town.Sites[5];
                    Advance(60);
                    if(!inn.Complete) throw new Exception("Finish tavern");
                    inn.Furnished=true;
                    foreach(var s in town.Sites) if(s.HomeBeds>0) s.Furnished=true;
                    SelectSite(5,true);
                    Shot("Village");
                    break;
                case 2:
                    Deselect();
                    ExecuteMap(MapCommand.Role,0);
                    var tavern=town.Sites[5];
                    town.MoveTo(tavern.GateX,tavern.GateZ);
                    Advance(15);
                    SelectSite(5,true);
                    PressOrder(MapCommand.Enter);
                    if(!town.GuidingHero || panel!=Panel.Room) throw new Exception("Enter as Runa");
                    AdvanceRoom(0);
                    GuestAction("Room");
                    Shot("Host");
                    break;
                case 3:
                    GuestAction("Invite two · 1 loaf");
                    for(int i=0;i<600 && town.Sites[5].Gatherings==0;i++) town.Tick(.05f);
                    if(town.Sites[5].Gatherings!=1 || town.Available(Good.Bread)!=4)
                        throw new Exception("Protect village supper");
                    break;
                case 4:
                    Advance(.05f);
                    var guests=BuildingActivity();
                    if(guests==null || !guests.Contains(" & ") || !guests.Contains("Sharing a loaf"))
                        throw new Exception("Show both guests");
                    Shot("Guests");
                    break;
                case 5:
                    GuestAction("Lead a toast");
                    if(town.Workers.FindAll(w=>w.Toasted && town.WorkSaving(w)==25).Count!=2 ||
                        town.FestivalDay!=town.Day || !Save()) throw new Exception("Toast and checkpoint");
                    Shot("Toast");
                    break;
                case 6:
                    Back();
                    GuestAction("Exit");
                    StartValley(saved);
                    if(town.Workers.FindAll(w=>w.Toasted).Count!=2) throw new Exception("Remember festival");
                    Open(Panel.Daily);
                    GuestAction("Suppers");
                    GuestAction("Comfort");
                    Shot("Comfort");
                    break;
                case 7:
                    GuestAction("Meals");
                    Back();
                    if(panel!=Panel.Daily || !Personal) throw new Exception("Personal clock");
                    Map();
                    Village();
                    Open(Panel.Daily);
                    GuestAction("Suppers");
                    GuestAction("Comfort");
                    GuestAction("Next");
                    Shot("Homes");
                    break;
                case 8:
                    Map();
                    town.DayTick=Town.SupperTick-1;
                    Advance(.1f);
                    if(town.LastSupper!=8 || town.Workers.Exists(w=>town.SharingBonus(w)))
                        throw new Exception("Festival end");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckMeals(int step)
        {
            void Supper(int bread)
            {
                town.SetStock(Good.Bread,bread);
                town.DayTick=Town.SupperTick-1;
                Advance(.1f);
                if(town.LastSupper!=8) throw new Exception("Feed eight");
            }
            switch(step)
            {
                case 1:
                    FourCottages();
                    town.PackedSupper=false;
                    Supper(4);
                    Open(Panel.Daily);
                    Shot("Daily");
                    break;
                case 2:
                    GuestAction("Suppers");
                    if(town.WorkSaving(town.Workers[0])!=15) throw new Exception("Staple meal");
                    GuestAction("Work · "+town.Workers[0].Name);
                    GuestAction("Explore Joinery  ›");
                    if(panel!=Panel.Knowledge || inspected!=Study.Joinery || town.Learned(Study.Joinery))
                        throw new Exception("View only Joinery");
                    Open(Panel.Daily);
                    GuestAction("Suppers");
                    Shot("Staple");
                    break;
                case 3:
                    Map();
                    town.Day++;
                    town.Fish=1;
                    town.SmokedFish=2;
                    town.Berries=town.Roots=1;
                    Supper(2);
                    if(!Save()) throw new Exception("Save dishes");
                    StartValley(saved);
                    if(town.Workers.FindAll(w=>town.WorkSaving(w)==25).Count!=2)
                        throw new Exception("Preserved supper");
                    Open(Panel.Daily);
                    GuestAction("Suppers");
                    Shot("Variety");
                    break;
                case 4:
                    GuestAction("Next");
                    GuestAction("Comfort");
                    GuestAction("Work · "+town.Workers[4].Name);
                    if(benefitWorker!=town.Workers[4]) throw new Exception("Wrong diner");
                    GuestAction("Back to comfort");
                    if(page!=1 || !showComfort || benefitWorker!=null) throw new Exception("Comfort return");
                    GuestAction("Meals");
                    Shot("Neighbours");
                    break;
                case 5:
                    GuestAction("Previous");
                    GuestAction("Daily life");
                    if(panel!=Panel.Daily || page!=0) throw new Exception("Return from meals");
                    Map();
                    ExecuteMap(MapCommand.Role,0);
                    Open(Panel.Daily);
                    GuestAction("Suppers");
                    if(!town.GuidingHero || !Personal) throw new Exception("Runa supper report");
                    Shot("Personal");
                    break;
                case 6:
                    GuestAction("Work · "+town.Workers[0].Name);
                    if(benefitWorker==null || hitLayer.Q<ScreenAction>("Explore Joinery  ›")!=null)
                        throw new Exception("Personal work details");
                    GuestAction("Back to meals");
                    Map();
                    Village();
                    var diner=town.Workers.Find(w=>town.WorkSaving(w)==25);
                    Open(Panel.Daily);
                    GuestAction("Suppers");
                    if(town.Workers.IndexOf(diner)>=4) GuestAction("Next");
                    GuestAction("Work · "+diner.Name);
                    Shot("WorkTime");
                    break;
                case 7:
                    var home=town.HomeOf(benefitWorker);
                    home.Furnished=true;
                    RefreshScreen();
                    GuestAction("Explore fish smoking  ›");
                    if(panel!=Panel.Knowledge || inspected!=Study.Smoking) throw new Exception("Smoking route");
                    home.Furnished=false;
                    Map();
                    town.Day++;
                    Supper(4);
                    town.Day++;
                    Supper(4);
                    if(town.Workers.Exists(w=>town.WorkSaving(w)>15)) throw new Exception("Return to bread");
                    break;
                case 8:
                    SeedStudy(Study.Sawing);
                    SeedStudy(Study.Joinery);
                    town.RegisterSite(new Site {Kind=Kind.Carpenter,X=5,Z=0,Complete=true});
                    var shop=town.Sites[town.Sites.Count-1];
                    var neighbour=town.Workers[0];
                    int boards=town.Available(Good.Plank);
                    Open(Panel.Daily);
                    GuestAction("Suppers");
                    GuestAction("Work · "+neighbour.Name);
                    GuestAction("View "+SiteName(shop)+"  ›");
                    if(panel!=Panel.Map || town.Sites[site]!=shop ||
                        town.Sites.FindAll(town.NeedsFurniture)[furnitureTarget]!=town.HomeOf(neighbour) ||
                        town.Available(Good.Plank)!=boards) throw new Exception("View home without ordering");
                    Shot("Carpenter");
                    break;
                case 9:
                    difficulty=Difficulty.Normal;
                    BeginVillageProof();
                    int stock=town.Available(Good.Plank);
                    Open(Panel.Daily);
                    GuestAction("Suppers");
                    GuestAction("Work · "+town.Workers[0].Name);
                    GuestAction("View village hall  ›");
                    if(panel!=Panel.Construct || town.HallReady || !town.Sites[0].Suspended ||
                        town.Available(Good.Plank)!=stock) throw new Exception("Camp preview");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckFrost(int step)
        {
            switch(step)
            {
                case 1:
                    BeginVillageProof();
                    ReturnToTitle();
                    regularCheckpoint=JsonUtility.ToJson(saved);
                    trial=Trial.Winter;
                    GuestAction("Try winter");
                    if(!temporary || saved==null || panel!=Panel.Overview || town.Haulers!=0)
                        throw new Exception("Winter preview");
                    Shot("Warning");
                    break;
                case 2:
                    GuestAction("Readiness");
                    if(!nextThree || page!=ReadinessPage || town.Haulers!=0) throw new Exception("Horizon");
                    Shot("Horizon");
                    break;
                case 3:
                    GuestAction("Winter fires");
                    GuestAction("Assign 1 shared hauler");
                    if(town.Haulers!=1 || town.Available(Good.Log)!=0) throw new Exception("Dispatch");
                    Map();
                    Advance(90);
                    Open(Panel.Overview);
                    RefreshScreen();
                    if(town.WinterOutlook(true).LogsMissing!=0 || hitLayer.Q<ScreenAction>("Readiness")!=null)
                        throw new Exception("Reserve still short");
                    Shot("Recovered");
                    break;
                case 4:
                    StartValley(saved);
                    town.SetStock(Good.Bread,4);
                    Open(Panel.Overview);
                    GuestAction("Readiness");
                    if(town.WinterOutlook(true).LoavesMissing!=8 || town.Haulers!=0) throw new Exception("Both gaps");
                    Shot("Both");
                    break;
                case 5:
                    town.SetStock(Good.Bread,0);
                    Open(Panel.Overview);
                    GuestAction("Food options");
                    if(panel!=Panel.Food) throw new Exception("Immediate rescue");
                    ReturnToTitle();
                    if(temporary || JsonUtility.ToJson(saved)!=regularCheckpoint) throw new Exception("Trial isolation");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckFirewood(int step)
        {
            switch(step)
            {
                case 1:
                    FourCottages();
                    town.Day=42;
                    town.DayTick=1200;
                    town.HeatingTrial=true;
                    town.SetHaulers(0);
                    town.SetStock(Good.Log,0);
                    town.SetStock(Good.Bread,12);
                    var shed=new Site {Kind=Kind.Woodcutter,Complete=true,X=5,Z=0};
                    shed.Stores[(int)Good.Log]=8;
                    town.RegisterSite(shed);
                    Open(Panel.Daily);
                    GuestAction("Seasons");
                    GuestAction("Readiness");
                    if(nextThree) throw new Exception("Full autumn horizon");
                    Shot("UntilSpring");
                    break;
                case 2:
                    GuestAction("Next 3 suppers");
                    GuestAction("Bread report");
                    Back();
                    if(!nextThree || town.WinterOutlook(true).Nights!=2) throw new Exception("Compare first fires");
                    Shot("Three");
                    break;
                case 3:
                    GuestAction("Winter fires");
                    if(town.Haulers!=0) throw new Exception("Review only");
                    Shot("Crew");
                    break;
                case 4:
                    GuideRuna();
                    Open(Panel.Daily);
                    GuestAction("Seasons");
                    GuestAction("Winter fires");
                    RefreshScreen();
                    if(!Personal || hitLayer.Q<ScreenAction>("Assign 1 shared hauler")!=null)
                        throw new Exception("Personal reserve");
                    Shot("Personal");
                    break;
                case 5:
                    Village();
                    Open(Panel.Daily);
                    GuestAction("Seasons");
                    GuestAction("Winter fires");
                    GuestAction("Assign 1 shared hauler");
                    if(town.Haulers!=1 || town.Available(Good.Log)!=0) throw new Exception("Dispatch only");
                    Map();
                    Advance(90);
                    if(town.Available(Good.Log)!=6) throw new Exception("Reserve delivery");
                    Open(Panel.Daily);
                    GuestAction("Seasons");
                    GuestAction("Winter fires");
                    Shot("Covered");
                    break;
                case 6:
                    town.SetHaulers(0);
                    RefreshScreen();
                    if(town.FirewoodStatus!=Firewood.PlanCrew) throw new Exception("Later fires");
                    Shot("LaterFires");
                    break;
                case 7:
                    GuideRuna();
                    Open(Panel.Daily);
                    GuestAction("Seasons");
                    GuestAction("Winter fires");
                    RefreshScreen();
                    if(!Personal || hitLayer.Q<ScreenAction>("Plan 1 shared hauler")!=null)
                        throw new Exception("Personal future fires");
                    Shot("LaterPersonal");
                    break;
                case 8:
                    Village();
                    Open(Panel.Daily);
                    GuestAction("Seasons");
                    GuestAction("Winter fires");
                    GuestAction("Plan 1 shared hauler");
                    if(town.Haulers!=1 || town.Available(Good.Log)!=6) throw new Exception("Advance staffing");
                    Shot("LaterStaffed");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckWinter(int step)
        {
            switch(step)
            {
                case 1:
                    FourCottages(easy:true);
                    town.Day=42;
                    town.SetStock(Good.Log,0);
                    SelectSite(0,true);
                    PressOrder(MapCommand.Daily);
                    GuestAction("Seasons");
                    Shot("Autumn");
                    break;
                case 2:
                    GuestAction("Readiness");
                    GuestAction("Bread report");
                    GuestAction("Trace bread chain");
                    Back();
                    Back();
                    if(panel!=Panel.Daily || page!=ReadinessPage) throw new Exception("Back to readiness");
                    GuestAction("Winter fires");
                    GuestAction("Start heating");
                    if(!town.HeatingTrial || town.HeatTarget!=6) throw new Exception("Reserve");
                    Shot("Reserve");
                    break;
                case 3:
                    Map();
                    town.Day=43;
                    town.DayTick=Town.SupperTick-1;
                    Advance(.1f);
                    if(!Save()) throw new Exception("Save heating");
                    StartValley(saved);
                    Village();
                    if(town.Mode!=Difficulty.Easy || !town.Bridges.Contains(town.CrossingZ) ||
                        !town.HeatingTrial || town.LastHeatNeed!=2 || town.LastHeatUsed!=0 || town.ColdWork)
                        throw new Exception("Easy cold night");
                    Open(Panel.Daily);
                    GuestAction("Seasons");
                    GuestAction("Winter fires");
                    Shot("Cold");
                    break;
                case 4:
                    GuestAction("Stop heating");
                    GuestAction("Seasons");
                    Back();
                    if(town.HeatingTrial || panel!=Panel.Daily || page!=0) throw new Exception("Stop reserve");
                    Shot("Daily");
                    break;
                case 5:
                    town.HeatingTrial=true;
                    town.Day=42;
                    town.DayTick=1200;
                    town.SetStock(Good.Bread,20);
                    town.SetStock(Good.Log,6);
                    GuestAction("Seasons");
                    GuestAction("Readiness");
                    Shot("Readiness");
                    break;
                case 6:
                    int planks=town.Available(Good.Plank);
                    GuestAction("Build cottage");
                    if(tool!=Tool.Place || blueprint!=Kind.Cottage || town.Available(Good.Plank)!=planks)
                        throw new Exception("Plan a winter cottage");
                    Map();
                    ExecuteMap(MapCommand.Role,0);
                    town.Day=56;
                    town.SetStock(Good.Bread,3);
                    town.SetStock(Good.Log,1);
                    var runa=town.Workers[town.Controlled];
                    if(!town.GuidingHero || !runa.Add(Good.Log) || !runa.Add(Good.Bread)) throw new Exception("Gifts");
                    town.MoveTo(0,-3);
                    Advance(15);
                    Open(Panel.Daily);
                    GuestAction("Seasons");
                    GuestAction("Readiness");
                    Shot("WalkHome");
                    break;
                case 7:
                    GuestAction("Walk to the hall");
                    Advance(15);
                    if(!town.AtHall || town.Available(Good.Bread)!=3 || town.Available(Good.Log)!=1)
                        throw new Exception("Walking should not give gifts");
                    Open(Panel.Daily);
                    GuestAction("Seasons");
                    GuestAction("Readiness");
                    Shot("Gifts");
                    break;
                case 8:
                    GuestAction("Give 1 loaf");
                    if(town.WinterOutlook().Fed!=1 || town.WinterOutlook().Warm!=0) throw new Exception("Give a loaf");
                    GuestAction("Give 1 log");
                    if(!town.GuidingHero || town.WinterOutlook().Warm!=1 || town.Available(Good.Log)!=2 ||
                        town.Available(Good.Bread)!=4 || !Save()) throw new Exception("Warm supper");
                    Shot("Ready");
                    break;
                case 9:
                    StartValley(saved);
                    town.DayTick=Town.SupperTick-1;
                    Advance(.1f);
                    if(town.LastHeatUsed!=2 || town.LastSupper!=8 || town.WinterOutlook().Suppers!=0)
                        throw new Exception("Delivered supper");
                    Open(Panel.Daily);
                    GuestAction("Seasons");
                    GuestAction("Readiness");
                    Shot("Thaw");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckWinterHomes(int step)
        {
            if(step==1)
            {
                var valley=Town.NewValley(17,Valley.Meadow,Difficulty.Normal);
                valley.DayTick=Town.DaySeconds*20/4;
                valley.SetPlanning(true);
                valley.ReleaseControl();
                StartValley(null,valley);
            }
            if(step==12)
            {
                if(!Save()) throw new Exception("Save during winter expansion");
                StartValley(saved);
            }
            if(step<=41)
            {
                while(town.Day==step)
                {
                    if(town.HallReady)
                    {
                        if(!town.SquareOpen && TrySquareProof()) town.SetBedGoal(32);
                        town.HeatingTrial=true;
                        if(town.DayTick<Town.SupperTick) town.WelcomeVisitor(false);
                    }
                    town.Tick(10);
                }
            }
            if(step==42)
            {
                if(town.Day!=42 || town.Villagers!=32 || town.HeatDemand!=4 || town.FurnishedHomes!=0)
                    throw new Exception($"Winter homes day {town.Day}, {town.Villagers} people, {town.HeatDemand} logs");
                Shot("WinterHomes");
            }
            if(step==43)
            {
                Open(Panel.Daily);
                GuestAction("Seasons");
                GuestAction("Winter fires");
                Shot("ShelteredReserve");
            }
            return ProofAction.Hold;
        }

        ProofAction CheckGuestStores(int step)
        {
            switch(step)
            {
                case 1:
                    var valley=Town.SpaceValley();
                    if(!valley.BuildBridge(valley.SuggestBridge())) throw new Exception("Bridge");
                    for(int i=0;i<240 && valley.Beds==20;i++) valley.Tick(1);
                    valley.SetStock(Good.Bread,20);
                    valley.SetStock(Good.Flour,1); // Supply the ordered batch independently of the mill shift.
                    StartValley(null,valley);
                    SelectSite(0,true);
                    PressOrder(MapCommand.ReviewGuest);
                    if(town.VisitorLoafGap!=1 || town.WelcomeIssue!="") throw new Exception("Dawn gap");
                    Shot("DawnGap");
                    break;
                case 2:
                    GuestAction("Bread report");
                    if(panel!=Panel.Bread) throw new Exception("Food supply");
                    Back();
                    if(panel!=Panel.Square) throw new Exception("Return to square");
                    GuestAction("Back");
                    PressOrder(MapCommand.Daily);
                    GuestAction("Families");
                    GuestAction("Growth");
                    Shot("RaiseTarget");
                    break;
                case 3:
                    GuestAction("View bakery orders\nTarget 20 · Need 21 loaves");
                    if(!editingOrders || town.Sites[site].Kind!=Kind.Bakery || town.Sites[site].StockTarget!=0)
                        throw new Exception("Inspect automatic target");
                    Shot("Orders");
                    break;
                case 4:
                    PressOrder(MapCommand.StockTarget,"+");
                    if(town.Sites[site].StockTarget!=32 || town.VisitorBakery()?.Low!=false || !Save())
                        throw new Exception("Explicit bakery order");
                    StartValley(saved);
                    break;
                case 5:
                    for(int i=0;i<Town.DaySeconds && town.Day==20;i++) town.Tick(1);
                    if(!town.VisitorWaiting || town.Villagers!=20) throw new Exception("Invitation pending");
                    SelectSite(0,true);
                    PressOrder(MapCommand.ReviewGuest);
                    Shot("Waiting");
                    break;
                case 6:
                    GuestAction("Welcome "+town.VisitorName);
                    if(town.Villagers!=21) throw new Exception("Explicit welcome");
                    break;
                case 7:
                    ReturnToTitle();
                    regularCheckpoint=JsonUtility.ToJson(saved);
                    trial=Trial.Guest;
                    GuestAction("Try a guest");
                    if(!temporary || panel!=Panel.Growth || town.VisitorLoafGap!=9 || Personal)
                        throw new Exception("Start guest trial");
                    Shot("GuestStock");
                    break;
                case 8:
                    GuestAction("View bakery orders\nTarget 20 · Need 29 loaves");
                    PressOrder(MapCommand.StockTarget,"+");
                    if(town.Sites[site].StockTarget!=32 || !Save()) throw new Exception("Raise trial target");
                    StartValley(saved);
                    SelectSite(0,true);
                    PressOrder(MapCommand.Daily);
                    GuestAction("Families");
                    GuestAction("Growth");
                    Shot("TraceGuest");
                    break;
                case 9:
                    var bakery=town.Sites.Find(s=>s.Kind==Kind.Bakery);
                    GuestAction("Trace "+SiteName(bakery)+"\nLast · "+ActivityName(bakery.Shift.Last));
                    if(panel!=Panel.Chain || chainSite!=0 || chainKind!=Kind.Bakery) throw new Exception("Selected shift");
                    Back();
                    Back();
                    if(panel!=Panel.Growth) throw new Exception("Return from trace");
                    Map();
                    for(int i=0;i<Town.DaySeconds && town.Day==20;i++) Advance(1);
                    SelectSite(0,true);
                    PressOrder(MapCommand.Daily);
                    GuestAction("Families");
                    GuestAction("Growth");
                    Shot("ReviewGuest");
                    break;
                case 10:
                    GuestAction("Review guest at square");
                    if(panel!=Panel.Square || town.Villagers!=28) throw new Exception("Review with a goal");
                    GuestAction("Back");
                    PressOrder(MapCommand.Daily);
                    GuestAction("Families");
                    GuestAction("Growth");
                    GuestAction("Clear goal");
                    GuestAction("Review guest at square");
                    if(panel!=Panel.Square || !town.VisitorWaiting || town.Villagers!=28) throw new Exception("Review only");
                    Shot("Arrival");
                    break;
                case 11:
                    GuestAction("Welcome "+town.VisitorName);
                    if(town.Villagers!=29 || !Save()) throw new Exception("Guest consent");
                    break;
                case 12:
                    ReturnToTitle();
                    if(temporary || JsonUtility.ToJson(saved)!=regularCheckpoint) throw new Exception("Guest isolation");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckSpaceTrial(int step)
        {
            switch(step)
            {
                case 1:
                    BeginVillageProof();
                    ReturnToTitle();
                    regularCheckpoint=JsonUtility.ToJson(saved);
                    trial=Trial.Space;
                    GuestAction("Try expansion");
                    if(!temporary || saved==null || panel!=Panel.Growth || growthSpace!=HousingSpace.Bridge)
                        throw new Exception("Space trial start");
                    Shot("NoYard");
                    break;
                case 2:
                    GuestAction("Preview bridge · 1 plank");
                    Back();
                    if(panel!=Panel.Growth || town.BridgeBuilder!=null) throw new Exception("Leave preview");
                    GuestAction("Preview bridge · 1 plank");
                    Shot("Preview");
                    break;
                case 3:
                    GuestAction("Build bridge");
                    if(town.BridgeBuilder==null) throw new Exception("Bridge not ordered");
                    for(int i=0;i<240 && town.Beds==20;i++) Advance(1);
                    if(town.Beds<=20 || town.Bridges.Count!=1 || !Save()) throw new Exception("More homes");
                    StartValley(saved);
                    Open(Panel.Growth);
                    Shot("Expanded");
                    break;
                case 4:
                    ReturnToTitle();
                    if(temporary || JsonUtility.ToJson(saved)!=regularCheckpoint) throw new Exception("Trial isolation");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckGrowth(int step)
        {
            if(step==1)
            {
                var valley=Town.NewValley(7,mode:Difficulty.Easy);
                valley.DayTick=Town.DaySeconds*20/4;
                valley.SetPlanning(true);
                valley.ReleaseControl();
                StartValley(null,valley);
                SelectSite(0,true);
                PlaceSquareProof();
                PressOrder(MapCommand.Daily);
                GuestAction("Families");
                GuestAction("Growth");
                GuestAction("32");
                if(town.BedGoal!=32 || town.Sites.Count!=1) throw new Exception("Housing goal");
                Shot("Goal");
            }
            if(step==2)
            {
                GuestAction("Bread report");
                GuestAction("Trace bread chain");
                Back();
                Back();
                if(panel!=Panel.Growth || town.BedGoal!=32) throw new Exception("Return from bread chain");
                var skills=new[]{Study.Milling,Study.Joinery,Study.Handcarts,Study.Hospitality};
                for(int i=0;i<skills.Length;i++)
                {
                    GuestAction(bedGoals[i].ToString());
                    GuestAction("Explore\n"+StudyName(skills[i]));
                    if(panel!=Panel.Knowledge || inspected!=skills[i] || town.Learned(inspected))
                        throw new Exception("Study preview "+skills[i]);
                    Open(Panel.Growth);
                }
                Map();
                Deselect();
            }
            if(step>=2 && step<=29)
            {
                if(step==29) StartValley(saved);
                town.Tick(Town.DaySeconds-town.DayTick/20);
                if(town.VisitorWaiting) town.WelcomeVisitor(false);
            }
            if(step==28)
            {
                // Isolate the stalled manual layout's stock level. Restore before continuing.
                if(town.Villagers!=31 || !Save()) throw new Exception("Save before last welcome");
                town.SetStock(Good.Bread,13);
                Open(Panel.Growth);
                if(WelcomeAdvice(town.Beds,town.PlannedBeds())!=(town.VisitorWaiting ?
                    "Bed ready · store food before inviting." : $"Guest at dawn · {Loaves(town.VisitorLoafGap)} short"))
                    throw new Exception("Missing food before a welcome");
                Shot("Stalled");
            }
            if(step==30)
            {
                if(town.Villagers!=32 || !town.AssignBuilder(1,31) || !Save())
                    throw new Exception("Full village "+town.Villagers);
                StartValley(saved);
                if(town.StressTest || town.Builder(1)!=town.Workers[31] || town.Player!=32 || town.BedGoal!=32)
                    throw new Exception("Ordinary save");
                toast="";
                Open(Panel.Daily);
                GuestAction("Next · 9–16");
                GuestAction("Next · 17–24");
                GuestAction("Next · 25–32");
                GuestAction("Suppers");
                GuestAction("Next");
                if(panel!=Panel.Suppers || page!=7) throw new Exception("Thirty-second diner");
                Back();
                if(panel!=Panel.Daily || page!=4) throw new Exception("Keep the last homes");
            }
            if(step==31) Shot("FinalHomes");
            if(step==32)
            {
                GuestAction("First · 1–8");
                GuestAction("Families");
                GuestAction("Growth");
                Shot("Reached");
            }
            if(step==33)
            {
                GuestAction("Clear goal");
                GuestAction("Back");
                if(town.BedGoal!=0 || panel!=Panel.Families) throw new Exception("Clear target");
                Map();
                GuideRuna();
                neighbour=town.Controlled;
                Open(Panel.Trades);
                for(int i=0;i<3;i++) GuestAction("Next");
                GuestAction(town.Workers[31].Name);
                if(neighbour!=31 || !Personal) throw new Exception("Last tool recipient");
                toast="";
            }
            if(step==34) Shot("FinalTools");
            if(step==35)
            {
                GuestAction("First");
                Village();
                Map();
                world.Size=zoom=12;
            }
            if(step==37) Shot("Village");
            if(step>=38 && step<300) MeasureGrowth(step-38);
            if(step==300)
            {
                Open(Panel.Growth);
                GuestAction("16");
                if(town.RemainingStudy(town.GrowthStudy())!=0) throw new Exception("Completed joinery");
            }
            if(step==301) Shot("LearnedGoal");
            return ProofAction.Hold;
        }

        ProofAction CheckCastCrowd(int step)
        {
            // First run the ordinary full village. Then isolate the renderer
            // with every resident walking in the clearing above the workshops.
            if(step<=262) MeasureGrowth(130+step,step>131);
            else
            {
                if(town.Villagers!=Town.PopulationLimit || walked<=0 || closePairs!=0)
                    throw new Exception("Expected a moving, spaced full village");
                int bearing=step-263;
                world.Turn(bearing-world.Bearing);
                Shot("CastBearing"+bearing);
            }
            return ProofAction.Hold;
        }

        void WalkCast(int index)
        {
            float centre=-7+index*.045f;
            for(int i=0;i<town.Workers.Count;i++)
            {
                var w=town.Workers[i];
                w.Task=Work.Idle;
                w.X=centre+(i%6-2.5f)*1.02f;
                w.Z=-12+(i/6-2.5f)*1.02f;
                w.OffsetX=w.OffsetZ=0;
                w.SetPreviousFoot(w.X-.045f,w.Z,index>0);
            }
            world.Focus(centre,-12);
            world.Refresh(.05f);
            if(world.PoseRequests!=town.Workers.Count)
                throw new Exception("Missing walker in the cast comparison");
        }

        // Sample consecutive Update intervals after ten warm-up frames.
        // Keep screenshots and sorting outside the measurement window.
        readonly double[] growthFrames=new double[120];
        readonly Vector2[] growthPositions=new Vector2[Town.PopulationLimit];
        double growthTime;
        float walked;
        int closePairs;

        void MeasureGrowth(int frameIndex,bool lineup=false)
        {
            int index=frameIndex%131;
            if(index==0)
            {
                if(lineup) world.Size=zoom=narrow ? 7.6f : 4.8f;
                else if(frameIndex==0) town.Tick(Town.DaySeconds/4);
                else StartValley(null,Town.CrowdedValley());
                if(!lineup)
                {
                    world.Focus(0,0);
                    world.Size=zoom=12;
                }
                walked=0;
                closePairs=0;
            }
            double now=Time.realtimeSinceStartupAsDouble;
            if(index>10) growthFrames[index-11]=(now-growthTime)*1000;
            growthTime=now;
            if(index==130)
            {
                Array.Sort(growthFrames);
                Debug.Log($"VALLEY growth stress={town.StressTest} median={(growthFrames[59]+growthFrames[60])/2:F2} p95={growthFrames[113]:F2} max={growthFrames[119]:F2} walked={walked:F1} closePairs={closePairs} lineup={lineup}");
                Shot(lineup ? "CastWalk" : town.StressTest ? "StressMorning" : "OrdinaryMorning");
                return;
            }
            if(lineup) WalkCast(index);
            else Advance(.05f);
            for(int i=0;i<Town.PopulationLimit;i++)
            {
                var worker=town.Workers[i];
                var position=new Vector2(worker.FootX,worker.FootZ);
                if(index>=10 && worker.Task!=Work.Sleeping)
                {
                    walked+=Vector2.Distance(position,growthPositions[i]);
                    for(int j=0;j<i;j++)
                        if(town.Workers[j].Task!=Work.Sleeping && (position-growthPositions[j]).sqrMagnitude<.42f*.42f) closePairs++;
                }
                growthPositions[i]=position;
            }
        }

        string regularCheckpoint;
        ProofAction CheckHousehold(int step)
        {
            switch(step)
            {
                case 1:
                    BeginVillageProof();
                    ReturnToTitle();
                    regularCheckpoint=JsonUtility.ToJson(saved);
                    trial=Trial.Family;
                    if(saved==null)
                        throw new Exception("Family entry");
                    Shot("Entry");
                    break;
                case 2:
                    GuestAction("Try families");
                    if(panel!=Panel.Families || !temporary || saved==null || !town.FamilyForecast().Birth)
                        throw new Exception("Household forecast");
                    Shot("Dawn");
                    break;
                case 3:
                    GuestAction("Pause births");
                    Map();
                    Advance(16);
                    if(town.Children.Count!=0 || !town.VisitorWaiting) throw new Exception("Stopped growth");
                    Settings();
                    break;
                case 4: Shot("Checkpoint"); break;
                case 5:
                    SubmitButton(dialogRoot.Q<Button>("Retry"));
                    if(!town.FamilyForecast().Birth || saved.Town==town) throw new Exception("Retry growth");
                    Advance(16);
                    if(town.Children.Count!=1 || !town.VisitorWaiting || town.Adults!=8 || !Save())
                        throw new Exception("Automatic arrival");
                    Open(Panel.Families);
                    Shot("Arrival");
                    break;
                case 6: Settings(); break;
                case 7:
                    SubmitButton(dialogRoot.Q<Button>("Exit trial"));
                    if(playing || temporary || JsonUtility.ToJson(saved)!=regularCheckpoint)
                        throw new Exception("Household changed regular progress");
                    break;
                case 8:
                    GuestAction("Regular game");
                    GuestAction("Continue");
                    if(temporary || town.FamilyTrial || JsonUtility.ToJson(ValleySave.Load())!=regularCheckpoint)
                        throw new Exception("Regular return");
                    break;
            }
            return ProofAction.Hold;
        }

        bool HasPortrait(int slot)
        {
            var w=town.Workers.Find(person=>person.Face==slot);
            return w!=null && FaceArt(w.Name,w.Face).sheet;
        }

        void CheckFaceArt()
        {
            var valley=Town.CrowdedValley();
            var unique=new System.Collections.Generic.HashSet<(Texture2D,Rect)>();
            void Check(string who,int slot=-1)
            {
                var art=FaceArt(who,slot);
                if(!art.sheet || art.uv.xMin<0 || art.uv.xMax>1 || art.uv.yMin<0 || art.uv.yMax>1 ||
                    !unique.Add(art)) throw new Exception("Missing or repeated portrait "+who);
            }
            foreach(var w in valley.Workers) Check(w.Name,w.Face);
            foreach(string host in new[]{"Edda","Signe","Nils","Surveyor","Merchant"}) Check(host);
            if(unique.Count!=Town.PopulationLimit+6) throw new Exception("Expected a full village, Runa and five hosts");
            var paintings=new System.Collections.Generic.HashSet<(Texture2D,Rect)>();
            foreach(var design in ResidentRig.Cast)
            {
                var art=StoryArt(design.asset);
                if(!art.sheet || art.sheet==castFaces || !paintings.Add(art))
                    throw new Exception("Missing or repeated speaker "+design.asset);
            }
            if(!StoryArt("Edda").sheet || !paintings.Add(StoryArt("Edda"))) throw new Exception("Missing innkeeper");
            unique.Clear();
            for(int template=0;template<ResidentRig.Cast.Length;template++)
            {
                if(!Town.ResidentFace(template)) continue;
                foreach(string name in Town.Neighbours(template))
                {
                    Check(name,template);
                    var design=FaceArt(name,template);
                    foreach(int slot in new[]{0,ResidentRig.Cast.Length,Town.FaceSlots-1,Town.FaceSlots+8})
                    {
                        if(FaceArt(name,slot)!=design) throw new Exception("Portrait follows slot "+slot+" for "+name);
                        if(StoryArt(name,slot)!=StoryArt(ResidentRig.Cast[template].asset))
                            throw new Exception("Wrong illustration for "+name);
                    }
                }
            }
            foreach(string host in new[]{"Runa","Edda","Signe","Nils","Surveyor","Merchant"}) Check(host);
        }

        ProofAction CheckHouseholdDay(int step)
        {
            void Follow(int index,string shot)
            {
                SelectWorker(index);
                zoom=world.Size=narrow ? 3.8f : 3.1f;
                // Reproject from the new ground after crossing the map in one frame.
                UpdatePresentation(0,1,false);
                UpdatePresentation(0,1,false);
                toast="";
                Shot(shot);
            }

            if(step==1)
            {
                var village=Town.InhabitedVillage(9,Difficulty.Easy);
                village.SetHaulers(0);
                village.SetFreeTime(true,4);
                village.SetFreeTime(false,0);
                village.SetStock(Good.Bread,20);
                village.SetFamilyTrial(true);
                village.Tick(30);
                // Move two adults into the newly finished cottage to leave room for a child.
                long moved=(1L<<village.Workers[2].Face)|(1L<<village.Workers[3].Face);
                village.Sites[2].ResidentFaces&=~moved;
                village.Sites[3].ResidentFaces|=moved;
                village.Tick(600);
                village.Fish=village.Berries=0;
                StartValley(null,village);
                if(village.Workers[5].Task!=Work.Sleeping) throw new Exception("Start at home before dawn");
                return ProofAction.Hold;
            }

            var fisher=town.Workers[4];
            var mate=town.Workers[5];
            var home=town.HomeOf(fisher);
            var friend=town.Workers[3];
            switch(step)
            {
                case 2:
                    Advance(36);
                    if(town.Day!=4 || town.WeatherToday!=Weather.Rain || mate.Task!=Work.Back ||
                        town.Children.Count!=1 || town.ChildHome(town.Children[0])!=home || town.HomeOf(mate)!=home)
                        throw new Exception("Wake in the family cottage");
                    Follow(5,"Morning");
                    break;
                case 3:
                    Advance(45);
                    if(fisher.Task!=Work.Fishing || fisher.Catch) throw new Exception("Fishing shift");
                    Follow(4,"Fishing");
                    break;
                case 4:
                    Advance(3);
                    if(!fisher.Catch || fisher.Task!=Work.Back) throw new Exception("Carry a real catch");
                    Follow(4,"Catch");
                    break;
                case 5:
                    int stock=town.Fish;
                    Deselect();
                    Advance(47);
                    if(fisher.Catch || town.Fish<=stock || town.Companion(fisher)!=mate ||
                        fisher.SiteIndex!=town.Sites.IndexOf(home) || !world.ChildFigure(town.Children[0].Face))
                        throw new Exception("Family break after delivery");
                    FrameWorkshop(home.GateX,home.GateZ,2.4f);
                    toast="";
                    Shot("Doorstep");
                    break;
                case 6:
                    Advance(32);
                    if(town.Companion(fisher)!=friend || town.Meetings(fisher,friend)<2 ||
                        !CompanyLine(fisher,friend).StartsWith("Walking with ") || !Save())
                        throw new Exception("Follow friends on the way to the Lantern");
                    Follow(4,"ToLantern");
                    break;
                case 7:
                    StartValley(saved);
                    break;
                case 8:
                    Advance(16);
                    if(town.Companion(fisher)!=friend || town.Memory(fisher,friend).PublicPlace!=Friendship.Lantern ||
                        CompanyLine(fisher,friend)!="With "+friend.Name+" · Lantern Inn")
                        throw new Exception("Meet at the Lantern after recovery");
                    Follow(4,"Lantern");
                    break;
                case 9:
                    GuestAction("Neighbour book");
                    Shot("Company");
                    break;
                case 10:
                    Back();
                    Deselect();
                    Advance(22);
                    if(town.LastSupper!=town.Villagers || !town.Children[0].Fed || fisher.MissedMeals!=0)
                        throw new Exception("Serve the whole household");
                    Open(Panel.Daily);
                    GuestAction("Suppers");
                    GuestAction("Next");
                    Shot("HouseholdSupper");
                    break;
                case 11:
                    Map();
                    break;
                case 12:
                    Advance(26);
                    if(!WorkLine(fisher,home).StartsWith("Home · ") || fisher.Task!=Work.Rest || fisher.SiteIndex!=town.Sites.IndexOf(home))
                        throw new Exception("Walk back to the family cottage");
                    Follow(4,"WalkingHome");
                    break;
                case 13:
                    Advance(8);
                    if(!WorkLine(fisher,home).StartsWith("Home · ") || fisher.Task!=Work.Sleeping || mate.Task!=Work.Sleeping || fisher.X!=home.GateX ||
                        fisher.Z!=home.GateZ || world.ChildFigure(town.Children[0].Face))
                        throw new Exception("Finish the shift at home");
                    Follow(4,"Home");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckChildhood(int step)
        {
            if(step<=3) return CheckFamilies(step);
            var child=town.Children[0];
            var home=town.ChildHome(child);
            switch(step)
            {
                case 4:
                    CheckFaceArt();
                    Map();
                    Deselect();
                    town.DayTick=Town.DaySeconds*20/4;
                    world.Refresh(0);
                    var figure=world.ChildFigure(child.Face);
                    if(!figure || !figure.gameObject.activeInHierarchy) throw new Exception("Missing child after restore");
                    var wheel=figure.Find("Pinwheel");
                    var before=wheel.localRotation;
                    world.Refresh(.1f,true);
                    if(wheel.localRotation!=before) throw new Exception("Reduced toy movement");
                    world.Refresh(.1f);
                    if(wheel.localRotation==before) throw new Exception("Toy stuck");
                    world.Focus(home.GateX,home.GateZ);
                    zoom=world.Size=2.1f;
                    toast="";
                    break;
                case 5: Shot("AtPlay"); break;
                case 6:
                    home.ResidentFaces&=~(1L<<child.Face);
                    world.Refresh(0);
                    if(world.ChildFigure(child.Face)) throw new Exception("Child at former home");
                    home.ResidentFaces|=1L<<child.Face;
                    world.Refresh(0);
                    if(!world.ChildFigure(child.Face)) throw new Exception("Missing after rehousing");
                    town.DayTick=Town.NightTick;
                    world.Refresh(0);
                    if(world.ChildFigure(child.Face)) throw new Exception("Outside at night");
                    GuideRuna();
                    OpenRoom(new RoomVisit(home));
                    if(world.View.enabled || !world.ChildFigure(child.Face)) throw new Exception("Child missing at home");
                    break;
                case 7: Shot("ManageHome"); break;
                case 8:
                    Back();
                    OpenRoom(RoomVisit.PreviewRoom(town,Enum.GetValues(typeof(Kind)).Length));
                    if(world.ChildFigure(child.Face)) throw new Exception("Child followed visitor");
                    break;
                case 9: Shot("MerchantRoom"); break;
                case 10:
                    Back();
                    town.Survey=SurveyState.Searching;
                    OpenRoom(RoomVisit.PreviewRoom(town,Enum.GetValues(typeof(Kind)).Length+1));
                    break;
                case 11: Shot("SurveyorRoom"); break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckFamilies(int step)
        {
            switch(step)
            {
                case 1:
                    FourCottages(true);
                    town.SetStock(Good.Bread,20);
                    SelectSite(0,true);
                    PressOrder(MapCommand.Daily);
                    GuestAction("Families");
                    GuestAction("Allow births");
                    if(!town.FamilyTrial || Personal || town.Tutorial!=Lesson.Off) throw new Exception("Start household trial");
                    Shot("FamilyRules");
                    break;
                case 2:
                    Map();
                    Advance(101);
                    if(town.SecureDawns!=1 || !town.VisitorWaiting || town.Children.Count!=0) throw new Exception("First secure dawn");
                    Open(Panel.Daily);
                    GuestAction("Families");
                    if(!town.FamilyForecast().Birth) throw new Exception("Expected child");
                    Shot("SecureDawn");
                    break;
                case 3:
                    Map();
                    Advance(Town.DaySeconds);
                    if(town.Children.Count!=1 || town.Villagers!=9 || town.Adults!=8 || !Save()) throw new Exception("Child at home");
                    StartValley(saved);
                    Village();
                    if(town.Children.Count!=1 || town.VisitorName!="Astrid" || town.ChildHome(town.Children[0])!=town.Sites[1])
                        throw new Exception("Restore family");
                    Open(Panel.Daily);
                    GuestAction("Next · 9");
                    Shot("ChildDay");
                    break;
                case 4:
                    Map();
                    SelectSite(1,true);
                    Shot("FamilyCottage");
                    break;
                case 5:
                    GuideRuna();
                    Open(Panel.Daily);
                    GuestAction("Families");
                    if(!Personal || !town.FamilyTrial || hitLayer.Q<ScreenAction>("Pause births")!=null)
                        throw new Exception("Runa cannot change household rules");
                    Shot("PersonalFamily");
                    break;
                case 6:
                    Map();
                    for(int i=0;i<Town.GrowingNights-1;i++)
                    {
                        town.SetStock(Good.Bread,20);
                        Advance(Town.DaySeconds);
                    }
                    if(town.Children.Count!=1 || town.Children[0].Nights!=3 || !Save()) throw new Exception("Growing at home");
                    Open(Panel.Daily);
                    GuestAction("Next · 9");
                    Shot("GrowingUp");
                    break;
                case 7:
                    Map();
                    Village();
                    Open(Panel.Daily);
                    GuestAction("Families");
                    if(town.FamilyForecast().Adults!=9 || town.FamilyForecast().NextChild!=town.Children[0])
                        throw new Exception("Next worker at dawn");
                    GuestAction("Households");
                    if(!householdMembers.Exists(m=>m.child && m.index==0 && m.home==town.Sites[1]))
                        throw new Exception("Missing child at the family cottage");
                    Back();
                    if(panel!=Panel.Families || page!=0) throw new Exception("Household Back");
                    Shot("NextWorker");
                    break;
                case 8:
                    GuideRuna();
                    Map();
                    int face=town.Children[0].Face;
                    town.SetStock(Good.Bread,20);
                    Advance(Town.DaySeconds);
                    if(world.ChildFigure(face) || !Personal || !town.GuidingHero || town.Workers[8].Face!=face || town.Villagers!=9 ||
                        town.Children.Count!=0 || !town.VisitorWaiting || !HasPortrait(face) || !Save())
                        throw new Exception("One adult at dawn");
                    StartValley(saved);
                    Open(Panel.Daily);
                    GuestAction("Next · 9");
                    Shot("NewAdult");
                    break;
                case 9:
                    FourCottages(true);
                    town.PackedSupper=false;
                    town.SetStock(Good.Bread,10);
                    town.SetFamilyTrial(true);
                    town.SecureDawns=1;
                    Open(Panel.Daily);
                    GuestAction("Families");
                    if(town.FamilyForecast().Missing!=4 || town.FamilyForecast().Birth)
                        throw new Exception("Reserve tonight first");
                    Shot("FamilyShortfall");
                    break;
                case 10:
                    Open(Panel.Ledger);
                    GuestAction("Homes");
                    GuestAction("Households");
                    RefreshScreen();
                    if(listLimit<=0 || page!=1 || householdMembers.FindAll(m=>m.index>=0).Count!=town.Villagers ||
                        householdMembers.Exists(m=>m.index>=0 && m.home!=(m.child ? town.ChildHome(town.Children[m.index]) :
                            town.HomeOf(town.Workers[m.index])))) throw new Exception("Household membership");
                    Shot("Households");
                    break;
                case 11:
                    ScrollInput(listArea,listLimit,ref householdOffset,new ListGesture {
                        type=GestureType.ScrollWheel, mousePosition=listArea.center, delta=Vector2.up*100 });
                    if(householdOffset!=listLimit) throw new Exception("Last home");
                    Shot("LastHome");
                    break;
                case 12:
                    GuestAction("Back to families");
                    if(panel!=Panel.Families || page!=0) throw new Exception("Return to family forecast");
                    Back();
                    if(panel!=Panel.Ledger) throw new Exception("Return to ledger from households");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckClearing(int step)
        {
            void Plan(int x,int z)
            {
                PlaceMode(Kind.Cottage);
                world.Focus(x,z);
                world.Size=zoom=narrow ? 5 : 3.5f;
                Pick(world.View.WorldToScreenPoint(world.Ground(x,z)));
                if(target!=new Vector2Int(x,z)) throw new Exception("Choose clearing");
            }
            Site Last() => town.Sites[town.Sites.Count-1];
            switch(step)
            {
                case 1:
                    StartValley(null,Town.InhabitedVillage(9,Difficulty.Normal));
                    town.SetStock(Good.Plank,10);
                    break;
                case 2:
                    Plan(-9,-1);
                    Shot("Preview");
                    break;
                case 3:
                    Map();
                    if(town.Sites.Count!=4 || town.Trees.Count!=3) throw new Exception("Preview moved trees");
                    Plan(-9,-1);
                    ConfirmTool();
                    if(!Last().Clearing || Last().Planks!=0) throw new Exception("Reserve wooded yard");
                    if(site>=0) throw new Exception("Leave outline visible");
                    world.Refresh(0);
                    Shot("Reserved");
                    break;
                case 4:
                    Pick(world.View.WorldToScreenPoint(world.Ground(-9.5f,-1.5f)));
                    if(site!=town.Sites.Count-1) throw new Exception("Inspect clearing");
                    Shot("Order");
                    break;
                case 5:
                    Deselect();
                    world.Focus(-9,-1);
                    world.Size=zoom=narrow ? 5 : 3.5f;
                    Advance(5.5f);
                    if(Last().ClearingTicks<=0 || Last().Planks!=0 || !Save()) throw new Exception("Clear before delivery");
                    Shot("Outline");
                    break;
                case 6:
                    StartValley(saved);
                    if(!Last().Clearing) throw new Exception("Restore clearing");
                    Advance(3);
                    if(Last().Clearing || town.Trees.Count!=2) throw new Exception("One fir cleared");
                    toast="";
                    Shot("Stakes");
                    break;
                case 7:
                    Advance(28);
                    if(!Last().Complete || town.Available(Good.Log)!=1) throw new Exception("Deliver timber and finish");
                    Shot("Cottage");
                    break;
                case 8:
                    foreach(Transform plant in world.transform)
                    {
                        if(plant.name!="Meadow shrub" || !plant.gameObject.activeInHierarchy) continue;
                        var pos=plant.position;
                        int x=Mathf.RoundToInt(pos.x),z=Mathf.RoundToInt(-pos.z);
                        if(!town.CanPlace(Kind.Cottage,x,z)) continue;
                        Plan(x,z);
                        ConfirmTool();
                        if(!Last().Awaiting(x,z)) throw new Exception("Keep the bush until clearing");
                        Deselect();
                        world.Refresh(0);
                        Shot("Bush");
                        return ProofAction.Hold;
                    }
                    throw new Exception("Find a buildable thicket");
                case 9:
                    Advance(50);
                    if(!Last().Complete || town.Available(Good.Log)!=1) throw new Exception("Clear brush without timber");
                    Shot("AfterBrush");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckSquarePlacement(int step)
        {
            if(step==1)
            {
                StartValley(null,Town.NewVillage(9,Difficulty.Easy,appointMayor:true));
                town.SetStock(Good.Plank,5);
                Open(Panel.Construct);
                buildGroup=Array.FindIndex(BuildFamilies,f=>f.name=="Village");
                Shot("SquareCard");
            }
            if(step==2 || step==3)
            {
                if(step==3)
                {
                    Map();
                    if(town.SquareOpen || town.SparePlanks!=1) throw new Exception("Square cancellation");
                }
                SquareMode();
                world.Focus(0,3);
                world.Size=zoom=narrow ? 4.8f : 3.25f;
                Pick(world.View.WorldToScreenPoint(world.Ground(0,3)));
                if(!town.CanBuildSquare(0,3)) throw new Exception("New village square site");
                if(step==2) Shot("SquarePlan");
                else ConfirmTool();
            }
            if(step==4)
            {
                if(!town.SquareOpen || town.SparePlanks!=0 || !Save()) throw new Exception("Square checkpoint");
                StartValley(saved);
                world.Focus(0,3);
                world.Size=zoom=narrow ? 4 : 2.3f;
                toast="";
                Shot("SquareDay");
            }
            if(step==5)
            {
                Pick(world.View.WorldToScreenPoint(world.Ground(0,3)));
                if(panel!=Panel.Square) throw new Exception("Select restored square");
            }
            if(step==6)
            {
                Map();
                town.SetStock(Good.Plank,5);
                Open(Panel.Construct);
                buildGroup=Array.FindIndex(BuildFamilies,f=>f.name=="Village");
                ChoosePlan(1);
                if(tool!=Tool.Bonfire) throw new Exception("Choose bonfire");
                world.Focus(-5,5);
                Pick(world.View.WorldToScreenPoint(world.Ground(-5,5)));
                Shot("BonfirePlan");
            }
            if(step==7)
            {
                ConfirmTool();
                if(!town.BonfireOpen || town.SparePlanks!=0 || !Save()) throw new Exception("Bonfire checkpoint");
                StartValley(saved);
                world.Focus(-5,5);
                toast="";
            }
            if(step==8)
            {
                if(!town.ValidSquare() || !town.BonfireOpen || world.transform.Find("Square/Common hearth"))
                    throw new Exception("Separate public spaces");
                Shot("BonfireDay");
            }
            return ProofAction.Hold;
        }

        bool TrySquareProof()
        {
            if(town.SparePlanks<1) return false;
            for(int z=-7;z<=7;z++)
                for(int x=-7;x<=7;x++)
                    if(town.BuildSquare(x,z)) return true;
            return false;
        }

        void PlaceSquareProof()
        {
            Open(Panel.Construct);
            buildGroup=Array.FindIndex(BuildFamilies,f=>f.name=="Village");
            ChoosePlan(0);
            if(tool!=Tool.Square) throw new Exception("Choose square");
            int planks=town.Available(Good.Plank);
            Pick(world.View.WorldToScreenPoint(world.Ground(0,0)));
            ConfirmTool();
            if(town.SquareOpen || town.Available(Good.Plank)!=planks) throw new Exception("Blocked square");
            Pick(world.View.WorldToScreenPoint(world.Ground(0,3)));
            ConfirmTool();
            if(!town.InSquare(0,3) || town.Available(Good.Plank)!=planks-1) throw new Exception("Place square");
            SelectSite(0,true);
        }

        ProofAction CheckGreetings(int step)
        {
            if(step==1)
            {
                var village=new Town();
                if(!village.BuildSquare(0,5)) throw new Exception("Place greeting square");
                village.DayTick=24*20-1;
                village.Tick(2.6f);
                var guest=village.Workers.Find(w=>w.Task==Work.Square);
                if(guest==null || guest.Timer<120 || village.GreetingPartner(guest)==null) throw new Exception("Missing square pair");
                village.Tick((guest.Timer-120)/20f);
                StartValley(null,village);
                paused=true;
                reduced=false;
                world.Size=1.6f;
                world.Focus(0,5);
                // Sample real steps so settling cannot hide a lingering walk pose.
                for(int i=0;i<20;i++)
                {
                    town.Tick(.05f);
                    world.Refresh(.05f,reduced);
                }
                var listener=town.GreetingPartner(guest);
                if(listener==null || world.StrideWeight(guest)>0 || world.StrideWeight(listener)>0)
                    throw new Exception("Neighbours still stepping through their greeting");
            }
            if(step==4) Shot("Standing");
            if(step==5)
            {
                var guest=town.Workers.Find(w=>w.Task==Work.Square);
                var friend=town.GreetingPartner(guest);
                var first=world.StandingHead(guest);
                var second=world.StandingHead(friend);
                float movement=0,reply=0;
                for(int i=0;i<60;i++)
                {
                    town.Tick(.05f);
                    world.Refresh(.05f,false);
                    movement=Mathf.Max(movement,Vector3.Distance(first,world.StandingHead(guest)));
                    reply=Mathf.Max(reply,Vector3.Distance(second,world.StandingHead(friend)));
                }
                if(movement<.003f || reply<.003f) throw new Exception("Frozen standing pose");
                var still=world.StandingHead(guest);
                world.Refresh(0,false);
                if(world.StandingHead(guest)!=still) throw new Exception("Idle moved on pause");
            }
            if(step==8) Shot("Shift");
            if(step==11)
            {
                reduced=true;
                world.Refresh(0,true);
                var guest=town.Workers.Find(w=>w.Task==Work.Square);
                var still=world.StandingHead(guest);
                town.Tick(1);
                world.Refresh(1,true);
                if(world.StandingHead(guest)!=still) throw new Exception("Idle moved with reduced motion");
            }
            if(step==13) Shot("Quiet");
            return ProofAction.Hold;
        }

        ProofAction CheckSquare(int step)
        {
            switch(step)
            {
                case 1:
                    chosenValley=Valley.Meadow;
                    difficulty=Difficulty.Easy;
                    BeginVillageProof();
                    town.DayTick=0; // The square fixture needs a full day to prepare five homes.
                    town.Trees.Clear();
                    town.SetStock(Good.Plank,10);
                    SelectSite(0,true);
                    PlaceSquareProof();
                    if(!town.SquareOpen) throw new Exception("Open square");
                    Deselect();
                    for(int z=-5;z<=5 && town.Sites.Count<6;z+=5)
                        for(int x=-5;x<=5 && town.Sites.Count<6;x+=5)
                            town.Place(Kind.Cottage,x,z);
                    SelectSite(0,true);
                    PressOrder(MapCommand.ReviewGuest);
                    if(panel!=Panel.Square || town.VisitorWaiting || town.PlannedBeds()!=10 || town.Beds!=0)
                        throw new Exception("Unavailable planned beds");
                    Shot("PreparingSquare");
                    break;
                case 2:
                    GuestAction("Back");
                    Deselect();
                    Advance(140);
                    if(town.Beds!=10) throw new Exception("Prepare homes "+town.Beds);
                    town.SetStock(Good.Bread,10);
                    Advance(101);
                    if(!town.VisitorWaiting || !Save()) throw new Exception("Invitation at dawn");
                    StartValley(saved);
                    Village();
                    Advance(26);
                    if(town.Workers.FindAll(w=>w.Task==Work.Square).Count!=2) throw new Exception("No neighbours");
                    Centre();
                    world.Focus(town.SquareX,town.SquareZ);
                    world.Size=zoom=narrow ? 5 : 3.8f;
                    toast="";
                    break;
                case 3:
                    SelectSite(0,true);
                    town.SetStock(Good.Bread,4);
                    PressOrder(MapCommand.ReviewGuest);
                    if(panel!=Panel.Square || town.WelcomeIssue=="" || Personal) throw new Exception("Blocked guest");
                    Shot("ShortWelcome");
                    break;
                case 4:
                    GuestAction("Back");
                    if(!town.VisitorWaiting || town.Villagers!=8) throw new Exception("Decline without dismissal");
                    town.SetStock(Good.Bread,5);
                    Deselect();
                    if(!world.transform.Find("Square/Astrid waiting")) throw new Exception("Missing visitor");
                    world.Focus(town.SquareX,town.SquareZ);
                    world.Size=zoom=narrow ? 3.8f : 2.45f;
                    Shot("VillageSquare");
                    break;
                case 5:
                    GuideRuna();
                    if(town.MoveTo(town.SquareX,town.SquareZ)!="") throw new Exception("Walk to square");
                    Advance(7);
                    world.Focus(town.SquareX,town.SquareZ);
                    break;
                case 6: Shot("Welcome"); break;
                case 7:
                    Pick(world.View.WorldToScreenPoint(world.Ground(town.SquareX,town.SquareZ)));
                    if(panel!=Panel.Square || !Personal || town.Household(true).BedMargin!=1)
                        throw new Exception("Meet at the square");
                    Shot("GuestPreview");
                    break;
                case 8:
                    GuestAction("Welcome Astrid");
                    if(!town.GuidingHero || town.Villagers!=9 || !HasPortrait(Worker.AstridFace) || !Save())
                        throw new Exception("Welcome at square");
                    StartValley(saved);
                    if(!town.ValidHomes() || town.VisitorWaiting || town.Workers[8].Name!="Astrid") throw new Exception("Lost household");
                    Advance(144);
                    if(town.LastSupper!=9 || !Save()) throw new Exception("Ninth diner");
                    Open(Panel.Daily);
                    toast="";
                    break;
                case 12: Shot("NineDiners"); break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckRain(int step)
        {
            if(step==1)
            {
                StartValley(null,Town.InhabitedVillage(9,Difficulty.Normal,true));
                paused=true;
                town.Day=2;
                town.DayTick=90*20;
                if(town.WeatherToday!=Weather.Rain) throw new Exception("Expected spring rain");
                reduced=false;
                world.Refresh(0);
                Shot("Rain");
            }
            else if(step==2)
            {
                world.Size=zoom=24;
                world.Focus(11,-10);
                world.Turn(1);
                Shot("WideRain");
            }
            else if(step==3)
            {
                world.CheckRainCoverage();
                reduced=true;
                world.Refresh(0,true);
                world.CheckPrecipitation(false);
                Shot("StillRain");
            }
            else if(step==4)
            {
                reduced=false;
                town.Day=1;
                world.Refresh(0);
                world.CheckPrecipitation(false);
                town.Day=50;
                world.Refresh(0);
                world.CheckPrecipitation(true);
                Shot("Snow");
            }
            else return ProofAction.Finish;
            return ProofAction.Hold;
        }

        ProofAction CheckSeasons(int step)
        {
            void Report()
            {
                RefreshScreen();
                SubmitButton(screen.Q<Button>("Daily"));
                ConsumeMapCommand();
                RefreshScreen();
                SubmitButton(hitLayer.Q<ScreenAction>("Seasons"));
                RefreshScreen();
                if(panel!=Panel.Daily || page!=1) throw new Exception("Season report");
            }
            if(step==1)
            {
                chosenValley=Valley.Meadow;
                difficulty=Difficulty.Easy;
                BeginRunaProof(false);
                town.PackedSupper=false;
                town.Day=42;
                town.DayTick=Town.DaySeconds*20-1;
                if(!Save() || saved==null) throw new Exception("Autumn save");
                StartValley(saved);
                if(town.CurrentSeason!=Season.Autumn || town.SeasonDay!=14) throw new Exception("Restore autumn");
                toast="";
                Shot("LateAutumn");
            }
            else if(step==2)
            {
                Report();
                Shot("WinterOutlook");
            }
            else if(step==3)
            {
                Back();
                Back();
                Advance(.05f);
                if(town.CurrentSeason!=Season.Winter || town.SeasonDay!=1 ||
                    town.WeatherToday!=Weather.Snow) throw new Exception("First snowfall");
                Shot("FirstSnow");
            }
            else if(step<=9)
            {
                if(step==4)
                {
                    Village();
                    Centre();
                    town.Sites[0].Complete=true;
                    town.RegisterSite(new Site {Kind=Kind.Cottage,Complete=true,X=-4,Z=0});
                    town.RegisterSite(new Site {Kind=Kind.Woodcutter,Complete=true,X=0,Z=-4});
                }
                town.Day=step<=7 ? 6+14*(step-4) : step==8 ? 50 : 2;
                town.DayTick=90*20;
                FrameWorkshop(-1,-1,7);
                world.Refresh(0);
                toast="";
                Shot(step<=7 ? "Season"+town.CurrentSeason : "Season"+town.WeatherToday);
            }
            else if(step==10)
            {
                town.Day=50;
                reduced=true;
                world.Refresh(0,true);
                world.CheckPrecipitation(false);
                Shot("StillSnow");
            }
            else if(step==11)
            {
                reduced=false;
                world.Refresh(0);
                world.CheckPrecipitation(true);
                Report();
                Shot("WinterStores");
            }
            else
            {
                Back();
                Back();
                town.Day=56;
                town.DayTick=Town.DaySeconds*20-1;
                Advance(.05f);
                if(town.CurrentSeason!=Season.Spring || town.Year!=2) throw new Exception("Thaw");
                Debug.Log("VALLEY seasons, forecast, snow, recovery and thaw passed");
                return ProofAction.Finish;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckDaylight(int step)
        {
            if(step==1)
            {
                chosenValley=Valley.Meadow;
                difficulty=Difficulty.Easy;
                BeginRunaProof(false);
                int morning=town.DayTick;
                paused=true;
                Advance(1);
                if(town.DayTick!=morning) throw new Exception("Paused clock");
                paused=false;
                speed=3;
                Advance(1);
                if(town.DayTick!=morning+60) throw new Exception("Fast clock "+town.DayTick);
                speed=1;
                if(!Save()) throw new Exception("Clock save");
                StartValley(saved);
                if(!Personal || !town.GuidingHero || town.DayTick!=morning+60) throw new Exception("Clock restore");
                toast="";
                RefreshScreen();
                SubmitButton(screen.Q<Button>("Daily"));
                ConsumeMapCommand();
                if(panel!=Panel.Daily) throw new Exception("Clock report");
                Back();
                Shot("SkyRuna");
                return ProofAction.Hold;
            }
            if(step==2)
            {
                Village();
                Centre();
                town.Sites[0].Complete=true;
                town.RegisterSite(new Site {Kind=Kind.Cottage,Complete=true,X=-4,Z=0});
                town.RegisterSite(new Site {Kind=Kind.Woodcutter,Complete=true,X=0,Z=-4});
            }
            if(step<=7)
            {
                var (seconds,name)=step switch
                {
                    2 => (0,"Dawn"),
                    3 => (90,"Noon"),
                    4 => (168,"Sunset"),
                    5 => (200,"Night"),
                    6 => (222,"Moon"),
                    _ => (239,"FirstLight")
                };
                town.DayTick=seconds*20;
                FrameWorkshop(-1,-1,5);
                world.Refresh(0);
                toast="";
                Shot("Sky"+name);
                return ProofAction.Hold;
            }
            if(step==8)
            {
                int day=town.Day;
                Advance(1);
                if(town.Day!=day+1 || town.Hour!=3) throw new Exception("Dawn rollover");
                BeginRunaProof(false);
                town.DayTick=Town.NightTick;
                OpenRoom(RoomVisit.PreviewRoom(town,(int)Kind.School));
                Shot("SkyRoom");
                return ProofAction.Hold;
            }
            Back();
            Debug.Log("VALLEY daylight, clock, report, save, speed and pause passed");
            return ProofAction.Finish;
        }

        ProofAction CheckResidentLife()
        {
            switch(frame)
            {
                case 162:
                    StartSettlementProof();
                    TakeCharge(false);
                    reduced=false;
                    if(!town.Place(Kind.Woodcutter,-7,4)) throw new Exception("Woodcutter placement");
                    int standing=town.Trees.Count;
                    for(int i=0;i<1200 && town.Trees.Count==standing;i++) Advance(.05f);
                    if(!world.transform.Find("Falling fir")) throw new Exception("Woodcutter fall");
                    world.Refresh(0,true);
                    return ProofAction.Hold;
                case 163:
                    if(world.transform.Find("Falling fir")) throw new Exception("Reduced motion fall");
                    Debug.Log("VALLEY resident and woodcutter falls, pause, reduced motion and four fir stages passed");
                    StartSettlementProof();
                    Open(Panel.Pack);
                    break;
                case 165: Shot("Pack"); break;
                case 166:
                    if(!town.Transfer(Good.Stone,true) || !town.Equip(Gear.Axe) || !town.Transfer(Good.Stone,true)) throw new Exception("equip");
                    if(!Save()) throw new Exception("save equipped");
                    StartValley(saved);
                    if(town.Workers[0].Gear!=Gear.Axe || town.Workers[0].Packed!=2 || !town.Transfer(Good.Stone,false)) throw new Exception("restore equipment");
                    Open(Panel.Mayor);
                    break;
                case 168: Shot("Leadership"); break;
                case 169:
                    TakeCharge(true);
                    Advance(12);
                    if(!Save()) throw new Exception("save takeover");
                    StartValley(saved);
                    if(!town.Temporary || town.Sites.Count!=1 || Personal) throw new Exception("temporary takeover");
                    follow=town.Player;
                    PlayAs();
                    if(town.Planning) throw new Exception("Focus resumed planning");
                    town.SetPlanning(true);
                    Advance(38);
                    if(town.Sites.Count!=2 || town.Temporary) throw new Exception("resume planning");
                    TakeCharge(false);
                    follow=town.Player;
                    PlayAs();
                    Advance(90);
                    if(town.Sites.Count!=2 || town.Steward!=-1) throw new Exception("permanent takeover");
                    Debug.Log("VALLEY pack, gear and both mayor handoffs passed");
                    break;
                case 171:
                    StartSettlementProof();
                    if(!town.Equip(Gear.Pickaxe)) throw new Exception("craft pickaxe");
                    Advance(600);
                    PackMineLogs(1);
                    if(!town.HeadToMine()) throw new Exception("pack brace");
                    Advance(24);
                    if(panel!=Panel.Mine || !town.Descend() || !town.MineOre()) throw new Exception("mine entry");
                    Advance(1);
                    if(!Save()) throw new Exception("mine save");
                    StartValley(saved);
                    if(panel!=Panel.Mine || town.MiningTicks!=40) throw new Exception("mine restore");
                    break;
                case 174: Shot("Mine"); break;
                case 175:
                    Advance(3);
                    Back();
                    town.MoveTo(0,1);
                    Advance(24);
                    if(!town.Transfer(Good.Log,false) || !town.UnloadOre() || !town.Refine() || town.Iron!=1) throw new Exception($"forge at hall={town.AtHall} logs={town.Available(Good.Log)} ore={town.Ore} iron={town.Iron}");
                    Open(Panel.Forge);
                    ChooseMetal(Metal.Iron);
                    break;
                case 177: Shot("Forge"); break;
                case 178:
                    if(!town.Upgrade() || !Save() || !saved.Town.Workers[0].IronTool) throw new Exception("iron tool");
                    Debug.Log("VALLEY pickaxe, mine, restore, forge and upgrade passed");
                    break;
                case 180:
                    StartSettlementProof();
                    town.SetLesson(Lesson.Harvest);
                    Steer(Vector2.right*36);
                    Advance(.5f);
                    if(!town.Walked || !Save()) throw new Exception("Guided walk");
                    StartValley(saved);
                    if(!town.Walked) throw new Exception("Restore guided walk");
                    break;
                case 181: toast=""; Shot("FirstSteps"); break;
                case 182: ShowPatch(); break;
                case 183:
                    toast="";
                    Shot("Lesson");
                    break;
                case 184:
                    var wild=town.Finds[0];
                    Pick(world.View.WorldToScreenPoint(world.Ground(wild.X,wild.Z)));
                    ConfirmSpot();
                    Advance(8);
                    if(!town.FoundSeeds) throw new Exception("guided gather");
                    if(!WalkingMode) throw new Exception("Return from gathering");
                    SuggestPlot();
                    if(!gardenCell.HasValue || spotIssue!=null) throw new Exception("Suggested soil");
                    break;
                case 185:
                    Shot("FirstSoil");
                    break;
                case 186:
                    ConfirmSpot();
                    Advance(32);
                    if(town.Plots.Count!=1 || !town.Plots[0].Ripe) throw new Exception("guided sow");
                    if(!WalkingMode) throw new Exception("Return from sowing");
                    Choose(PlotKind.Harvest);
                    SelectSpot(new Vector2Int(town.Plots[0].GX,town.Plots[0].GZ));
                    ConfirmSpot();
                    Advance(8);
                    if(!town.DeliveredGrain) throw new Exception("guided grain");
                    town.SetLesson(Lesson.Off);
                    Advance(210-age);
                    if(!Save()) throw new Exception("night save");
                    StartValley(saved);
                    if(town.Tutorial!=Lesson.Off || town.Phase!="Night" || town.Beds<2) throw new Exception("restore first night");
                    Village();
                    Centre();
                    zoom=world.Size=10;
                    toast="";
                    break;
                case 187: Shot("Night"); break;
                case 188:
                    Advance(7*Town.DaySeconds-age+1);
                    if(town.Day!=8 || town.MealsServed!=56 || town.Beds!=8)
                        throw new Exception($"Week ended on day {town.Day}, {town.MealsServed} meals and {town.Beds} beds");
                    Open(Panel.Daily);
                    break;
                case 191: Shot("Week"); break;
                case 192:
                    Map();
                    SelectSite(town.Sites.FindIndex(s=>s.Kind==Kind.Cottage),true);
                    toast="";
                    break;
                case 194:
                    if(!world.transform.Find("Bridge/Timber crossing")) throw new Exception("Missing Easy crossing");
                    var cottage=world.transform.Find("Cottage/Structure");
                    if(!cottage || cottage.GetComponent<MeshFilter>().sharedMesh.bounds.size.z<1)
                        throw new Exception("Cottage missing from settlement");
                    break;
                case 195: Shot("Cottage"); break;
                case 196:
                    Debug.Log("VALLEY guided seed delivery, nightly restore, seven suppers and four cottages passed");
                    Map();
                    Deselect();
                    toast="";
                    Advance(20);
                    int guest=-1;
                    for(int tick=0;tick<600 && guest<0;tick++)
                    {
                        Advance(.05f);
                        guest=town.Workers.FindIndex(w=>w.Task==Work.Visit && w.Steps>0);
                    }
                    if(guest<0) throw new Exception("No morning visitor");
                    Advance(.5f);
                    for(int sample=0;sample<30;sample++) Advance(.025f);
                    zoom=world.Size=narrow ? 5 : 3.25f;
                    var feet=world.Feet(town.Workers[guest]);
                    var stop=town.Sites[town.Workers[guest].SiteIndex];
                    world.Focus((feet.x+stop.X)*.5f,(feet.y+stop.Z+1)*.5f);
                    var start=world.WorkerPoint(guest);
                    Advance(.025f);
                    var middle=world.WorkerPoint(guest);
                    Advance(0);
                    if(world.WorkerPoint(guest)!=middle) throw new Exception("Movement without time");
                    Advance(.025f);
                    var end=world.WorkerPoint(guest);
                    // A weighted step accelerates through a bend. Both halves must
                    // progress, with no backwards jump or single-frame teleport.
                    float firstHalf=Vector2.Distance(start,middle), secondHalf=Vector2.Distance(middle,end);
                    if(firstHalf<.005f || secondHalf<.005f || Vector2.Dot(middle-start,end-middle)<=0 ||
                        Mathf.Max(firstHalf,secondHalf)>2*Mathf.Min(firstHalf,secondHalf))
                        throw new Exception($"Uneven step {start} {middle} {end}");
                    var velocity=Vector2.zero;
                    var position=Vector2.zero;
                    var destination=Vector2.zero;
                    for(int sample=0;sample<30;sample++)
                    {
                        destination.x+=.03f;
                        position=ValleyWorld.EaseStride(position,destination,ref velocity,1f/60);
                    }
                    float incoming=velocity.x;
                    destination.x-=.03f;
                    position=ValleyWorld.EaseStride(position,destination,ref velocity,1f/60);
                    if(velocity.x<=0 || velocity.x>=incoming) throw new Exception("Missing braking step");
                    var facingBack=Quaternion.identity;
                    for(int sample=0;sample<20;sample++)
                    {
                        destination.x-=.03f;
                        position=ValleyWorld.EaseStride(position,destination,ref velocity,1f/60);
                        var turned=ValleyWorld.TurnBody(facingBack,Vector3.back,1f/60);
                        if(Quaternion.Angle(facingBack,turned)>10.1f) throw new Exception("Instant turn");
                        facingBack=turned;
                    }
                    if(velocity.x>=0 || Vector3.Dot(facingBack*Vector3.forward,Vector3.back)<.99f)
                        throw new Exception("Unfinished reversal");
                    Debug.Log("VALLEY braking and full reversal passed");
                    // Two planted steps per cycle, even during fast forward.
                    float stroll=ValleyWorld.WalkCycle(1f/15,.05f,true)*40;
                    float road=ValleyWorld.WalkCycle(.25f,.05f,false)*40;
                    if(stroll<1.4f || stroll>1.7f || road<=stroll || road>2 ||
                        ValleyWorld.WalkCycle(0,.05f,false)!=0 || ValleyWorld.WalkCycle(.25f,0,false)!=0)
                        throw new Exception("Walking cadence");
                    var gait=new ResidentRig(0,"Marta");
                    float HeightAt(float cycle,Good cargo=Good.None)
                    {
                        gait.Pose(cycle,1,cargo,0);
                        return gait.Grip.y;
                    }
                    float landing=HeightAt(0), compressed=HeightAt(.09f), passing=HeightAt(.32f);
                    float carrying=HeightAt(.09f,Good.Log);
                    if(compressed>=landing-.005f || passing<=landing || carrying>=compressed)
                        throw new Exception($"Missing weight transfer {landing} {compressed} {passing} {carrying}");
                    Debug.Log($"VALLEY weight transfer {landing} {compressed} {passing} {carrying}");
                    var poses=new System.Collections.Generic.HashSet<Vector2>();
                    for(int sample=0;sample<32;sample++)
                    {
                        float phase=sample/32f;
                        var left=ValleyWorld.WalkingRig.Foot(phase);
                        var right=ValleyWorld.WalkingRig.Foot((phase+.5f)%1);
                        if(left.y<0 || right.y<0 || (left.y>0 && right.y>0))
                            throw new Exception("Walking needs a supporting foot");
                        // A side-on boot must retain depth through the stride.
                        gait.Pose(phase,1,Good.None,0);
                        float minDepth=float.MaxValue,maxDepth=float.MinValue;
                        foreach(var point in gait.Skin.vertices)
                        {
                            if(point.y>.1f) continue;
                            minDepth=Mathf.Min(minDepth,point.z);
                            maxDepth=Mathf.Max(maxDepth,point.z);
                        }
                        if(maxDepth-minDepth<.008f)
                            throw new Exception("Missing boot volume at "+phase);
                        poses.Add(left);
                    }
                    Destroy(gait.Skin);
                    if(poses.Count!=32) throw new Exception("Repeated walking pose");
                    Debug.Log($"VALLEY interpolated visitor and stationary frame passed, steps/s {stroll} strolling, {road} on road");
                    break;
                case 198: Shot("VisitStart"); break;
                case 216: Shot("Visit"); break;
                case 234: Shot("VisitEnd"); break;
            }
            return ProofAction.Advance;
        }
    }
}
#endif
