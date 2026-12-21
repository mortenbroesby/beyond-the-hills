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
        bool autoBuild=true;

        void BeginValley()
        {
            bool replace=saved!=null;
            var valley=Town.NewValley(proof ? 0 : UnityEngine.Random.Range(0,int.MaxValue),chosenValley,difficulty);
            valley.SetPlanning(autoBuild);
            StartValley(null,valley);
            if(replace) Save();
        }

        void ValleySetup()
        {
            float width=narrow ? 326 : 452, height=364;
            float x=(W-width)/2,y=(H-height)/2;
            StonePanel(new Rect(x,y,width,height));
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
            if(Button(x+12,y+184,width-24,"Automatic building  ·  "+(autoBuild?"On":"Off"),size:17))
                autoBuild=!autoBuild;
            Label(x+12,y+232,width-24,62,autoBuild ?
                "Liv plans new buildings while you play. You can place your own at any time." :
                "Only you order buildings. Change this anytime in Settings.",16);
            if(Button(x+12,y+304,90,"Maps",size:16)) Back();
            if(Button(x+110,y+304,width-122,"Start as Runa",true)) BeginValley();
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
            float switchX=end-232, labelWidth=narrow ? switchX-x-50 : 138;
            if(resident) Portrait(town.Controlled,x+6,13,44);
            else if(Event.current.type==EventType.Repaint)
                Sprite(new Rect(x+10,18,36,36),carved,new Rect(688,202,96,96));
            Label(x+48,12,labelWidth,24,resident ? town.Workers[town.Controlled].Name : "Village",18,true,Gold);
            Label(x+48,33,labelWidth,21,DayLabel(town.Day,narrow ? "" : town.Phase),14);
            Box(new Rect(x+53,55,labelWidth-12,3),Ink,1);
            Box(new Rect(x+53,55,(labelWidth-12)*town.DayTick/(Town.DaySeconds*20f),3),Gold,1);
            if(GUI.Button(new Rect(x+4,13,labelWidth+43,46),GUIContent.none,GUIStyle.none)) Open(Panel.Daily);
            int focus=town.Controlled>=0 ? town.Controlled : town.Player;
            if(Button(switchX,15,92,resident ? "Village  ›" : town.Workers[focus].Name+"  ›",size:15))
            {
                if(resident) RequestVillage();
                else { follow=focus; PlayAs(); }
                return;
            }
            if(paused) Label(end-139,15,44,44,"Play",15,true,Gold);
            else for(int i=0;i<2;i++) Box(new Rect(end-124+i*9,26,5,21),Cream,1);
            if(GUI.Button(new Rect(end-139,15,44,44),GUIContent.none,GUIStyle.none)) paused=!paused;
            if(Tab(end-95,15,44,speed==1 ? "1x" : speed==3 ? "3x" : "6x")) speed=speed==1 ? 3 : speed==3 ? 6 : 1;
            Emblem(end-45,20,33,14);
            if(GUI.Button(new Rect(end-51,15,44,44),GUIContent.none,GUIStyle.none)) Settings();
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
