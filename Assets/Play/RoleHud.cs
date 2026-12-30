using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        void EnterValley()
        {
#if VALLEY_PROOF
            if(trial!=Trial.None)
            {
                temporary=true;
                saved=null;
                var (valley,report)=trial switch {
                    Trial.Guest=>(Town.GuestValley(),Panel.Growth),
                    Trial.Space=>(Town.SpaceValley(),Panel.Growth),
                    Trial.River=>(Town.FishingValley(),Panel.Map),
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
                else if(trial is Trial.River)
                {
                    var river=new Vector2Int(3,0);
                    var upstream=new Vector2Int(3,-5);
                    world.Turn(1,true);
                    world.Size=zoom=narrow ? 7 : 5;
                    PlaceMode(Kind.Fishery);
                    pinnedBank=(upstream,0);
                    ShowBank(river,0);
                }
                else if(trial==Trial.Joinery) SelectSite(town.Sites.FindIndex(s=>s.Kind==Kind.Carpenter),true);
                else Open(report);
                return;
            }
#endif

            if(saved==null) Open(Panel.Landscapes);
            else StartValley(saved);
        }

        Difficulty difficulty=Difficulty.Normal;
        bool shortFirstYear;
        bool highlands=true;
        Texture2D villageStart;

        void StartMeadow(bool village)
        {
            StartValley(null,Town.RiverMeadow(UnityEngine.Random.Range(0,int.MaxValue),difficulty,village,highlands));
            if(village) Open(Panel.Planner);
            Save();
        }

        void JourneySetup()
        {
            // Keep the bridge and traveller visible beside the panel on wide screens.
            float x=narrow ? (W-352)/2 : Max(20,W*.21f-176), y=(H-456)/2;
            var frame=new Rect(x,y,352,456);
            Box(new Rect(x-1,y+3,354,456),Ink,18);
            Satin(frame,new Rect(0,396,352,456));
            void Heading(float top,string title,float gap)
            {
                Rule(x+22,top+14,154-gap);
                Rule(x+176+gap,top+14,154-gap);
                Label(x,top,352,28,title,16,true,Gold);
            }
            bool Choice(float left,float row,string text,bool selected,int size)
            {
                var hit=new Rect(left,row,152,48);
                float top=SatinPlate(hit,selected?176:0,324);
                // The selected plate has a painted tick in its left margin.
                int inset=selected ? 24 : 0;
                Label(left+inset,top,152-inset,48,text,size,true,selected ? new Color32(62,45,23,255) : Cream);
                return ActionAt(hit,text);
            }
            Label(x,y+9,352,44,highlands ? HighlandsName : ValleyName(Valley.Meadow),27,true,Cream);
            Heading(y+57,"Difficulty",49);
            if(Choice(x+18,y+88,"Easy",difficulty==Difficulty.Easy,19)) difficulty=Difficulty.Easy;
            if(Choice(x+182,y+88,"Normal",difficulty==Difficulty.Normal,19)) difficulty=Difficulty.Normal;
            Label(x,y+139,352,26,difficulty==Difficulty.Easy ?
                "Wider fishing band · Winter growth 75%" : "Standard fishing band · Winter growth 50%",15,false,Cream);
            Heading(y+161,"Choose your start",78);
            bool PathButton(float top,bool village,string title,string description)
            {
                // Both halves of the inset remain tappable right up to the divider.
                var hit=new Rect(x+12,top,328,86);
                bool hot=hit.Contains(pointer);
                bool pressed=hot && Input.GetMouseButton(0);
                if(hot) Box(hit,new Color(1,.9f,.65f,pressed ? .16f : .07f),12);
                top+=(village ? 6 : 0)+(pressed ? 2 : 0);
                if(village)
                {
                    if(!villageStart) villageStart=Resources.Load<Texture2D>("VillageStart");
                    FramedFace(x+25,top+13,54,(villageStart,new Rect(0,0,1,1)),Brass);
                }
                else StoryFace(x+25,top+13,54,"Runa");
                var prior=alignment;
                alignment=TextAnchor.MiddleLeft;
                Label(x+90,top+5,226,30,title,21,true,hot ? Gold : Cream);
                Label(x+90,top+34,226,40,description,15,false,new Color32(213,223,235,255));
                alignment=prior;
                return ActionAt(hit,title);
            }
            if(PathButton(y+194,false,"Start as Runa","Explore alone. Make a fire\nor try the river."))
            {
                StartMeadow(false);
                BeginRiver();
                return;
            }
            if(PathButton(y+280,true,"Start with a village","Build with six neighbours\nor explore as Runa."))
            {
                StartMeadow(true);
                return;
            }
            if(LandingButton(new Rect(x+68,y+391,216,48),"Back",false)) Back();
        }

        // Legacy setups are fixtures for the Mac player proofs.
        void BeginValley(bool? mayor) =>
            BeginValley(mayor,Town.NewValley(proof ? 0 : UnityEngine.Random.Range(0,int.MaxValue),chosenValley,difficulty));

        void BeginValley(bool? mayor,Town valley)
        {
            bool replace=saved!=null;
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

        enum JourneyScene { Frame, River, Plans, Marta, Cart, Tent, Night, Fire }
        Texture2D firstPaths;

        void JourneyArt(Rect bounds,JourneyScene scene)
        {
            firstPaths??=Illustration("FirstPaths",t=>firstPaths=t);
            float w=firstPaths.width/2f,h=firstPaths.height/4f;
            // Keep each scene in its own atlas cell and crop around its subject.
            float aspect=bounds.width/bounds.height;
            float width=Min(w-6,(h-6)*aspect),height=width/aspect;
            float x=((int)scene%2)*w+(w-width)*(scene==JourneyScene.River ? .7f : .5f);
            float y=((int)scene/2)*h+(h-height)/2;
            Sprite(bounds,firstPaths,new Rect(x,y,width,height));
        }

        void PlannerChoice()
        {
            TrailClock();
            float width=Min(W-24,474),x=(W-width)/2;
            float half=(width-32)/2, art=H<640 ? 64 : Min(108,half*.57f);
            float y=H-12-176-art;
            HudPanel(x,y,width,176+art);
            int candidate=town.FoundedVillage ? 0 : 1;
            bool arrival=town.VillageStart;
            string name=town.Workers[candidate].Name;
            Label(x,y+5,width,35,arrival ? "Your village" : "Who will plan the village?",21,true,Gold,titleFont);
            if(arrival)
            {
                Rule(x+18,y+22,half-76);
                Rule(x+width/2+74,y+22,half-76);
            }
            JourneyArt(new Rect(x+12,y+42,half,art),arrival ? JourneyScene.Frame : JourneyScene.Plans);
            var right=new Rect(x+20+half,y+42,half,art);
            if(arrival || name=="Marta") JourneyArt(right,arrival ? JourneyScene.River : JourneyScene.Marta);
            else Portrait(candidate,right.center.x-art/2,right.y,art);
            float row=y+42+art;
            Label(x+12,row,half,44,"You choose what\nto build and where.",15,true,Cream);
            Label(right.x,row,half,44,name+" plans homes\nand workshops.",15,true,Cream);
            bool manual=Button(x+12,row+47,half,"I’ll build",size:17,h:49);
            bool appoint=Button(right.x,row+47,half,arrival ? "Explore as Runa" : "Appoint mayor",size:17,h:49);
            Label(x,row+98,width,27,arrival ? "Change later in More → Mayor" : "Change later in Mayor",14,true,Gold);
            if(manual || (appoint && town.Appoint(candidate)))
            {
                if(appoint && arrival)
                {
                    follow=town.Adventurer;
                    PlayAs(initial:true);
                }
                else Map();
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
                    float y=BelowRole(252);
                    HudPanel(8,y,244,43);
                    Label(11,y,238,42,hint,14,true,Gold);
                }
            }
            string activity=null;
            if(town.PersonalCast || town.HelpingVillage) FishingCard();
            else if(!NeighbourChoice() && !ResourceActions() && !choosingTarget) HarvestShortcuts(out activity);
            if(Personal && !(MeadowControls && resourceCell.HasValue && !town.BoulderAt(resourceCell.Value.x,resourceCell.Value.y))) QuickBar(activity);
            WalkControls();
        }
    }
}
