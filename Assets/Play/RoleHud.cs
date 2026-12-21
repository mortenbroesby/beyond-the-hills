using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        void EnterValley()
        {
            if(saved==null) Open(Panel.Maps);
            else StartValley(saved);
        }

        Difficulty difficulty=Difficulty.Normal;
        bool? appointMayor;

        void BeginValley(bool mayor)
        {
            bool replace=saved!=null;
            var valley=Town.NewValley(proof ? 0 : UnityEngine.Random.Range(0,int.MaxValue),chosenValley,difficulty);
            valley.SetPlanning(mayor);
            StartValley(null,valley);
            if(replace) Save();
        }

        void ValleySetup()
        {
            float width=narrow ? 326 : 452, height=424;
            float x=(W-width)/2,y=(H-height)/2;
            PanelSurface(new Rect(x,y,width,height));
            Label(x,y+5,width,40,ValleyName(chosenValley),25,true,Gold);
            Label(x,y+42,width,30,"Starting conditions",16);
            float segment=(width-22)/3;
            for(int i=0;i<3;i++)
            {
                var choice=(Difficulty)i;
                if(Button(x+6+i*(segment+5),y+77,segment,choice.ToString(),difficulty==choice,size:17))
                    difficulty=choice;
            }
            string supplies=difficulty switch
            {
                Difficulty.Easy => "Village hall and bridge built.\nFirst supper packed.",
                Difficulty.Normal => "No buildings or bridges.\nFirst supper packed.",
                _ => "No buildings or bridges.\nFind food for the first supper."
            };
            Label(x+4,y+123,width-8,53,supplies,16,true,Cream);
            Rule(x+12,y+180,width-24);
            Label(x,y+187,width,32,"Who plans new buildings?",20,true,Gold);
            float half=(width-32)/2;
            if(Button(x+12,y+226,half,"I’ll build",appointMayor==false,size:17)) appointMayor=false;
            if(Button(x+20+half,y+226,half,"Appoint mayor",appointMayor==true,size:17)) appointMayor=true;
            Label(x+12,y+274,width-24,50,appointMayor switch
            {
                true => "Liv will order homes and workshops to help the village grow.",
                false => "You decide what to build and when.",
                _ => "Plan construction yourself or let a mayor grow the village."
            },16);
            Label(x+6,y+324,width-12,28,"Change anytime in Village council.",15,true,Cream);
            if(Button(x+12,y+364,90,"Maps",size:16)) Back();
            if(Button(x+110,y+364,width-122,"Start as Runa",true,appointMayor.HasValue))
                BeginValley(appointMayor.Value);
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

        void RoleHeader()
        {
            float x=8, end=W-8;
            if(narrow) HudPanel(x,8,W-16,58);
            else
            {
                HudPanel(x,8,198,58);
                HudPanel(end-240,8,240,58);
            }
            bool resident=Personal;
            float switchX=end-232;
            float dayRight=narrow ? switchX-2 : x+186;
            float labelLeft=x+(resident ? 48 : 6), labelWidth=dayRight-labelLeft;
            if(resident) Portrait(town.Controlled,x+6,13,44);
            Label(labelLeft,12,labelWidth,24,resident ? town.Workers[town.Controlled].Name : "Village",18,true,Gold);
            Label(labelLeft,33,labelWidth,21,DayLabel(town.Day,narrow ? "" : town.Phase),14);
            Box(new Rect(labelLeft+6,55,labelWidth-12,3),Ink,1);
            Box(new Rect(labelLeft+6,55,(labelWidth-12)*town.DayTick/(Town.DaySeconds*20f),3),Gold,1);
            if(ActionAt(new Rect(x+4,13,dayRight-x-5,46))) Open(Panel.Daily);
            int focus=town.Controlled>=0 ? town.Controlled : town.Player;
            if(Button(switchX,15,92,resident ? "Village  ›" : town.Workers[focus].Name+"  ›",size:15))
            {
                if(resident) RequestVillage();
                else { follow=focus; PlayAs(); }
                return;
            }
            if(paused) Label(end-139,15,44,44,"Play",15,true,Gold);
            else for(int i=0;i<2;i++) Box(new Rect(end-124+i*9,26,5,21),Cream,1);
            if(ActionAt(new Rect(end-139,15,44,44))) paused=!paused;
            if(Tab(end-95,15,44,speed==1 ? "1x" : speed==3 ? "3x" : "6x")) speed=speed==1 ? 3 : speed==3 ? 6 : 1;
            Emblem(end-45,20,33,14);
            if(ActionAt(new Rect(end-51,15,44,44))) Settings();
        }

        void ResidentHud()
        {
            bool tending=gardenTool!=PlotKind.Walk;
            if(!ShowingNotice && town.Tutorial==Lesson.Resident) RoleLesson();
            if(!paused && !ShowingNotice && town.Tutorial is Lesson.Harvest or Lesson.Iron) ValleyLesson();
            if(CanTurnMap)
            {
                float row=H-(SeedBar ? 227 : tending ? 175 : narrow ? 268 : 71);
                TurnKey(!tending && narrow ? 18 : W-(tending ? 142 : 244),row,-1);
                TurnKey(!tending && narrow ? 76 : W-(tending ? 84 : 188),row,1);
            }
            if(tending) { GardenBar(); return; }
            WalkControls();
            HarvestShortcuts();
            if(Personal) QuickBar();
        }
    }
}
