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

        void ResidentHud()
        {
            bool tending=gardenTool!=PlotKind.Walk;
            if(!ShowingNotice && town.Tutorial==Lesson.Resident) RoleLesson();
            if(!paused && !ShowingNotice && town.Tutorial is Lesson.Harvest or Lesson.Iron) ValleyLesson();
            if(CanTurnMap)
            {
                float row=H-(choosingCrop && SeedBar ? 280 : SeedBar ? 227 : tending ? 175 : narrow ? 268 : 71);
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
