using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        void EnterValley()
        {
            if(trial!=Trial.None)
            {
                temporary=true;
                saved=null;
                var (valley,report)=trial switch {
                    Trial.Guest=>(Town.GuestValley(),Panel.Growth),
                    Trial.Space=>(Town.SpaceValley(),Panel.Growth),
                    Trial.River or Trial.Coast=>(Town.FishingValley(),Panel.Map),
                    Trial.Joinery=>(Town.JoineryValley(),Panel.Map),
                    Trial.BreadA or Trial.BreadB=>(Town.BreadValley(trial==Trial.BreadA),Panel.Overview),
                    Trial.Crossing=>(Town.CrossingValley(),Panel.Map),
                    Trial.Hall=>(Town.OpeningValley(),Panel.StaveHall),
                    Trial.Winter=>(Town.WinterValley(),Panel.Overview),
                    _=>(Town.HouseholdValley(),Panel.Families)
                };
                StartValley(null,valley);
                Save();
                projectPlan=null;
                projectPage=0;
                if(trial==Trial.Crossing) OpenRiverMap();
                else if(trial is Trial.River or Trial.Coast)
                {
                    var river=new Vector2Int(1,-3);
                    var coast=new Vector2Int(12,-13);
                    world.Turn(1,true);
                    world.Size=zoom=narrow ? 7 : 5;
                    PlaceMode(Kind.Fishery);
                    pinnedBank=(trial==Trial.River ? coast : river,0);
                    ShowBank(trial==Trial.River ? river : coast,0);
                }
                else if(trial==Trial.Joinery) SelectSite(town.Sites.FindIndex(s=>s.Kind==Kind.Carpenter),true);
                else Open(report);
                return;
            }
            if(saved==null) Open(Panel.Journey);
            else StartValley(saved);
        }

        Difficulty difficulty=Difficulty.Normal;
        bool shortFirstYear;

        (bool village,Difficulty mode)? pendingOpening;

        void StartChosenValley()
        {
            if(pendingOpening is not { } choice)
            {
                Open(Panel.Journey);
                return;
            }
            pendingOpening=null;
            difficulty=choice.mode;
            StartMeadow(choice.village);
        }

        void StartMeadow(bool village)
        {
            if(village)
            {
                StartValley(null,Town.InhabitedVillage(UnityEngine.Random.Range(0,int.MaxValue),difficulty));
                Open(Panel.Planner);
                Save();
            }
            else
            {
                StartValley(null,Town.NewJourney(UnityEngine.Random.Range(0,int.MaxValue),difficulty));
                if(saved!=null) Save();
            }
        }

        void JourneySetup()
        {
            float width=narrow ? 350 : 440;
            float x=(W-width)/2,y=(H-370)/2,half=(width-32)/2;
            PanelSurface(new Rect(x,y,width,370));
            Label(x,y+7,width,40,ValleyName(Valley.Meadow),25,true,Gold);
            if(Button(x+12,y+54,half,"Easy",difficulty==Difficulty.Easy,size:17)) difficulty=Difficulty.Easy;
            if(Button(x+20+half,y+54,half,"Normal",difficulty==Difficulty.Normal,size:17)) difficulty=Difficulty.Normal;
            Label(x+6,y+100,width-12,44,difficulty==Difficulty.Easy
                ? "Winter crops grow at 75% speed."
                : "Winter crops grow at half speed.",16,true,Cream);
            if(Button(x+12,y+146,width-24,"Start with a village",true,h:50))
                StartMeadow(true);
            Label(x+6,y+196,width-12,32,"Six villagers, two cottages and a hall",16,true,Cream);
            if(Button(x+12,y+233,width-24,"Start as Runa",h:50))
                StartMeadow(false);
            Label(x+6,y+283,width-12,32,"Explore alone · Place your own hall later",16,true,Cream);
            if(Button(x+12,y+316,width-24,"Back",size:16)) Back();
        }

        // Other maps and legacy setups are fixtures for the Mac player proofs.
        void BeginValley(bool? mayor)
        {
            bool replace=saved!=null;
            var valley=Town.NewValley(proof ? 0 : UnityEngine.Random.Range(0,int.MaxValue),chosenValley,difficulty);
            // Start at 09:00 without simulating work before the player arrives.
            valley.ShortFirstYear=shortFirstYear;
            valley.DayTick=Town.DaySeconds*20/4;
            valley.SetPlanning(mayor==true);
            valley.ReleaseControl();
            StartValley(null,valley);
            if(!mayor.HasValue) Open(Panel.Planner);
            if(replace || !mayor.HasValue) Save();
        }

        void ValleySetup()
        {
            float width=narrow ? 326 : 452, height=344;
            float x=(W-width)/2,y=(H-height)/2;
            PanelSurface(new Rect(x,y,width,height));
            Label(x,y+5,width,40,ValleyName(chosenValley),25,true,Gold);
            Label(x,y+42,width,30,"Starting conditions",16);
            float segment=(width-22)/3;
            for(int i=0;i<3;i++)
            {
                var choice=(Difficulty)i;
                if(Button(x+6+i*(segment+5),y+88,segment,choice.ToString(),difficulty==choice,size:17))
                    difficulty=choice;
            }
            string supplies=difficulty switch
            {
                Difficulty.Easy => "Village hall and bridge built.\nFirst supper packed.",
                Difficulty.Normal => "No buildings or bridges.\nFirst supper packed.",
                _ => "No buildings or bridges.\nFind food for the first supper."
            };
            Label(x+4,y+133,width-8,47,supplies,16,true,Cream);
            Rule(x+12,y+182,width-24);
            float half=(width-32)/2;
            Label(x,y+191,width,30,"First year · days per season",17,true,Gold);
            if(Button(x+12,y+224,half,"14 · Standard",!shortFirstYear,size:16)) shortFirstYear=false;
            if(Button(x+20+half,y+224,half,"7 · Short",shortFirstYear,size:16)) shortFirstYear=true;
            if(Button(x+12,y+282,90,"Maps",size:16)) Back();
            if(Button(x+110,y+282,width-122,"Start in Village",true)) BeginValley(null);
        }

        void PlannerChoice()
        {
            TrailClock();
            float width=Min(W-24,474),x=(W-width)/2,y=H-218;
            HudPanel(x,y,width,206);
            int candidate=town.FoundedVillage ? 0 : 1;
            Portrait(candidate,x+14,y+13,60);
            Label(x+76,y+10,width-86,32,"Who plans the village?",21,true,Gold);
            Label(x+76,y+41,width-86,37,town.OldWorks!=Restoration.None ? "Restorations in More → Mayor" : "You can switch at any time.",15);
            Rule(x+12,y+83,width-24);
            float half=(width-32)/2;
            Label(x+12,y+88,half,52,"You choose what\nto build and when.",16,true);
            Label(x+20+half,y+88,half,52,town.Workers[candidate].Name+" plans homes\nand workshops.",16,true);
            bool manual=Button(x+12,y+145,half,"I’ll build",size:17,h:49);
            bool appoint=Button(x+20+half,y+145,half,"Appoint mayor",size:17,h:49);
            if(manual || (appoint && town.Appoint(candidate)))
            {
                Map();
                Save();
            }
        }

        int shownDay;
        string shownPhase, dayLabel;
        string DayLabel(int day,string phase)
        {
            if(day!=shownDay || phase!=shownPhase)
            {
                shownDay=day;
                shownPhase=phase;
                dayLabel=phase=="" ? $"Day {day}" : $"Day {day} · {phase}";
            }
            return dayLabel;
        }

        float WalkingRow => H-142;

        void ResidentHud()
        {
            bool tending=gardenTool!=PlotKind.Walk;
            if(!skyMenu && !ShowingNotice && town.Tutorial==Lesson.Resident) RoleLesson();
            if(!skyMenu && !paused && !ShowingNotice && town.Tutorial is Lesson.Harvest or Lesson.Iron) ValleyLesson();
            if(tending) { GardenBar(); return; }
            if(town.OpenMeadow && town.GuidingHero)
            {
                string hint=skyMenu ? "" : CareHint;
                if(!string.IsNullOrEmpty(hint))
                {
                    HudPanel(8,72,244,43);
                    Label(11,72,238,42,hint,14,true,Gold);
                }
            }
            string activity=null;
            if(town.PersonalCast || town.HelpingVillage) FishingCard();
            else if(!NeighbourChoice() && !ResourceActions()) HarvestShortcuts(out activity);
            if(Personal) QuickBar(activity);
            WalkControls();
        }
    }
}
