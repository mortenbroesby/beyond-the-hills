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
            if(saved==null) Open(Panel.Maps);
            else StartValley(saved);
        }

        Difficulty difficulty=Difficulty.Normal;
        bool? appointMayor;
        bool shortFirstYear;

        void BeginValley(bool mayor)
        {
            bool replace=saved!=null;
            var valley=Town.NewValley(proof ? 0 : UnityEngine.Random.Range(0,int.MaxValue),chosenValley,difficulty);
            // Start at 09:00 without simulating work before the player arrives.
            valley.ShortFirstYear=shortFirstYear;
            valley.DayTick=Town.DaySeconds*20/4;
            valley.SetPlanning(mayor);
            valley.ReleaseControl();
            StartValley(null,valley);
            if(replace) Save();
        }

        void ValleySetup()
        {
            bool meadow=chosenValley==Valley.Meadow && difficulty==Difficulty.Normal;
            float width=narrow ? 326 : 452, height=meadow ? 512 : 456;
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
            Label(x,y+191,width,32,"Who plans new buildings?",20,true,Gold);
            float half=(width-32)/2;
            if(Button(x+12,y+230,half,"I’ll build",appointMayor==false,size:17)) appointMayor=false;
            if(Button(x+20+half,y+230,half,"Appoint mayor",appointMayor==true,size:17)) appointMayor=true;
            Label(x+6,y+275,width-12,31,appointMayor switch
            {
                true => "Liv orders homes and workshops.",
                false => "You choose what to build and when.",
                _ => "You can change this under Mayor."
            },15);
            Label(x,y+307,width,30,"First year · days per season",17,true,Gold);
            if(Button(x+12,y+340,half,"14 · Standard",!shortFirstYear,size:16)) shortFirstYear=false;
            if(Button(x+20+half,y+340,half,"7 · Short trial",shortFirstYear,size:16)) shortFirstYear=true;
            if(Button(x+12,y+396,90,"Maps",size:16)) Back();
            if(Button(x+110,y+396,width-122,"Start in Village",true,appointMayor.HasValue))
            {
                BeginValley(appointMayor.Value);
                return;
            }
            if(meadow && Button(x+12,y+452,width-24,"Explore as Runa · Alpha"))
            {
                var journey=Town.NewJourney(proof ? 0 : UnityEngine.Random.Range(0,int.MaxValue));
                journey.ShortFirstYear=shortFirstYear;
                StartValley(null,journey);
                if(saved!=null) Save();
            }
        }

        void JourneyHud()
        {
            float left=(W-370)/2;
            HudPanel(left,6,370,60);
            Portrait(town.Controlled,left+7,12,48);
            Label(left+58,11,122,22,"Runa · Day "+town.Day,16,true,Gold);
            Label(left+58,33,122,24,$"{town.Hour:00}:{town.Minute:00}",17,true,Cream);
            if(Button(left+184,14,80,paused ? "Play" : "Pause",size:16)) paused=!paused;
            if(Button(left+270,14,92,"Settings",size:16)) Settings();
            if(WalkingMode) WalkControls();
            TurnKey(W-128,H-169,-1);
            TurnKey(W-70,H-169,1);

            float y=H-104;
            HudPanel(left,y,370,96);
            if(target is Vector2Int spot)
            {
                string issue=town.CampIssue(spot.x,spot.y);
                bool valid=issue=="";
                Label(left+6,y+2,358,37,valid ? "Tap nearby ground to adjust the site" : issue,15,true,valid ? Cream : Gold);
                if(Button(left+9,y+42,171,"Cancel")) Map();
                else if(Button(left+190,y+42,171,"Pitch camp",true,valid) && town.PitchCamp(spot.x,spot.y))
                {
                    Map();
                    Notice("Camp pitched · Walk back here to pack up");
                }
            }
            else
            {
                bool seeking=town.SeekingHome;
                Label(left+6,y+2,358,37,seeking ? "Walk to a clearing to make it home" :
                    town.CanPackCamp ? "Your camp · Pack up to move on" : "Your camp stays here while you explore",16,true,Cream);
                if(Button(left+9,y+42,143,"Find Runa",size:16)) FocusResident();
                if(seeking)
                {
                    if(Button(left+160,y+42,201,"Choose a site",true,town.CanArrangePack))
                    {
                        var runa=town.Workers[town.Controlled];
                        var home=new Vector2Int(RoundToInt(runa.X),RoundToInt(runa.Z)-1);
                        framingResident=false;
                        world.Focus(home.x,home.y);
                        PreviewCamp(home);
                    }
                }
                else if(town.CanPackCamp)
                {
                    if(Button(left+160,y+42,201,"Pack up") && town.PackCamp()) Notice("Camp packed");
                }
                else if(Button(left+160,y+42,201,"Walk home",true,!town.HasTarget))
                    Notice(town.MoveTo(town.Sites[0].GateX,town.Sites[0].GateZ));
            }
        }

        void PreviewCamp(Vector2Int spot)
        {
            steering=false;
            stickInput=Vector2.zero;
            target=spot;
            world.GroveGuide(spot.x,spot.y,town.CampIssue(spot.x,spot.y)=="");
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
            if(!ShowingNotice && town.Tutorial==Lesson.Resident) RoleLesson();
            if(!paused && !ShowingNotice && town.Tutorial is Lesson.Harvest or Lesson.Iron) ValleyLesson();
            if(CanTurnMap)
            {
                float row=tending ? H-(choosingCrop && SeedBar ? 280 : SeedBar ? 227 : 175) : WalkingRow-1;
                float left=W-(tending ? 142 : 184);
                TurnKey(left,row,-1);
                TurnKey(left+58,row,1);
            }
            if(tending) { GardenBar(); return; }
            WalkControls();
            HarvestShortcuts();
            if(Personal) QuickBar();
        }
    }
}
