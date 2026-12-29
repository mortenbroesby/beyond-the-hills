using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        enum TrailGame { None, Chop, Fire, Grill, Split, Stones, Forage }
        static readonly string[] GameNames={"Trail games","Fell a fir","A first spark","Grill a trout","Split a log","Skip stones","Berry hunt"};
        static readonly MarkArt[] GameIcons={MarkArt.Fish,MarkArt.Axe,MarkArt.Logs,MarkArt.Cook,MarkArt.Logs,MarkArt.Bridge,MarkArt.Seed};
        TrailGame gameChoice;
        int roundStep,points,picked,patch;
        float roundStart,power;
        string feedback;

        void BeginRound(TrailGame choice)
        {
            gameChoice=choice;
            roundStep=points=picked=0;
            patch=(patch+5)%12;
            roundStart=Time.unscaledTime;
            feedback="";
        }

        void Pastimes()
        {
            float x=(W-366)/2,y=(H-520)/2;
            TrailBook(x,y,GameNames[(int)gameChoice],gameChoice==TrailGame.None ?
                "Practice for free or cast a line for real" : "Practice · No supplies used");
            if(gameChoice==TrailGame.None)
            {
                for(int i=1;i<=6;i++)
                {
                    float left=x+21+164*((i-1)%2),top=y+97+91*((i-1)/2);
                    var tile=new Rect(left,top,160,86);
                    Outline(tile,tile.Contains(pointer) ? Moss : Pine,Brass,14);
                    ActionIcon(left+54,top+3,52,GameIcons[i]);
                    Label(left,top+53,160,28,GameNames[i],16,true,Cream);
                    if(ActionAt(tile,GameNames[i])) { BeginRound((TrailGame)i); return; }
                }
                if(MailButton(x+22,y+380,322,"Go fishing",true))
                {
                    CloseTrail();
                    if(!town.FishFromShore()) Notice("Walk closer to a riverbank");
                    return;
                }
                if(MailButton(x+15,y+458,336,"Back to missions")) Back();
                return;
            }

            float elapsed=Time.unscaledTime-roundStart;
            bool stones=gameChoice==TrailGame.Stones;
            bool hunt=gameChoice==TrailGame.Forage;
            bool split=gameChoice==TrailGame.Split;
            int goal=stones || gameChoice==TrailGame.Grill ? 2 : 3;
            bool finished=roundStep>=goal;
            string tip=gameChoice switch {
                TrailGame.Chop=>"Strike the golden notch three times.\nThe cut shifts with each swing.",
                TrailGame.Fire=>"Strike flint, catch the spark, then blow.\nStay in the glowing band.",
                TrailGame.Grill=>"Turn each side when golden.\nWait too long and it chars.",
                TrailGame.Split=>"Choose the crack in each log.\nFollow the dark line in the grain.",
                TrailGame.Stones=>roundStep==0 ? "Set the strength of your throw.\nAim for the gold." : "Release low over the river.\nAim for the gold.",
                _=>"Pick the three ripe red clusters.\nLeave the green berries to ripen."
            };
            Label(x+14,y+95,338,62,finished ? "Round complete" : tip,17,true,Pen);
            if(finished)
            {
                ActionIcon(x+134,y+157,98,GameIcons[(int)gameChoice]);
                Label(x,y+265,366,40,stones ? points+" skips" : $"{points} / {goal} · "+(points==goal ? "Perfect!" : "Good practice"),23,true,Pen,titleFont);
                // A practice result never spends anything. A second, named action
                // can start the actual job using the ordinary availability checks.
                string job=gameChoice switch {
                    TrailGame.Chop=>"Cut fir",
                    TrailGame.Fire when !town.HasStop && town.Timber>0=>"Preview fire",
                    TrailGame.Grill when town.AtFire && town.PersonalFish>0=>"Grill fish",
                    _=>null
                };
                if(MailButton(x+36,y+363,job==null ? 294 : 140,"Play again",job==null))
                { BeginRound(gameChoice); return; }
                if(job!=null && MailButton(x+182,y+363,148,job,true))
                {
                    CloseTrail();
                    if(gameChoice==TrailGame.Chop) Notice(town.ChopNearestFir());
                    else if(gameChoice==TrailGame.Fire) ChooseStop(false);
                    else if(town.CookFish()) trailPage=TrailPage.Cook;
                    return;
                }
            }
            else if(hunt) BerryPatch(x,y);
            else if(split) SplitLog(x,y);
            else TimingRound(x,y,elapsed,stones);
            Label(x+18,y+307,330,43,feedback,16,true,Sepia);
            if(MailButton(x+16,y+458,146,"Games")) gameChoice=TrailGame.None;
            else if(MailButton(x+170,y+458,180,"Return to Runa")) Map();
        }

        void BerryPatch(float x,float y)
        {
            for(int i=0;i<12;i++)
            {
                float left=x+39+i%4*74,top=y+157+i/4*50;
                if((picked&(1<<i))!=0) continue;
                bool ripe=(i+patch)%12 is 0 or 5 or 7;
                var cell=new Rect(left,top,66,47);
                Outline(cell,Moss,Brass,16);
                for(int j=0;j<3;j++)
                    Outline(new Rect(left+17+j*10,top+9+(j==1 ? 12 : 0),15,15),
                        ripe ? new Color32(205,57,51,255) : new Color32(110,155,79,255),ripe ? Gold : Pine,8);
                if(ripe) Box(new Rect(left+29,top+4,8,4),Cream,2);
                if(ActionAt(cell,"Cluster "+(i+1)))
                {
                    picked|=1<<i;
                    if(ripe) { points++; roundStep++; feedback=roundStep+" ripe clusters"; if(roundStep==3) points=Max(0,points); }
                    else { points--; feedback="Still green · Keep looking"; }
                    return;
                }
            }
        }

        void SplitLog(float x,float y)
        {
            int seam=(patch+roundStep*2)%3;
            for(int i=0;i<3;i++)
            {
                float left=x+28+i*106;
                for(int j=0;j<4;j++)
                    Outline(new Rect(left+8*j,y+180+8*j,98-16*j,98-16*j),j==0 ? Pen : Gold,Sepia,50);
                if(i==seam)
                    for(int j=0;j<9;j++) Box(new Rect(left+44+3*Sin(j),y+188+5*j,5,6),Pen,2);
                if(ActionAt(new Rect(left,y+180,98,98),"Log "+(i+1)))
                {
                    if(i==seam) { points++; feedback="Clean split"; }
                    else feedback="The axe bounced";
                    roundStep++;
                    return;
                }
            }
        }

        void TimingRound(float x,float y,float elapsed,bool stones)
        {
            bool grill=gameChoice==TrailGame.Grill;
            float target=gameChoice switch {
                TrailGame.Chop=>.25f+roundStep*.24f, TrailGame.Fire=>.69f-.16f*roundStep,
                TrailGame.Stones=>roundStep==0 ? .8f : .23f, _=>.68f
            };
            float width=town.Mode==Difficulty.Easy ? .18f : .12f;
            float rate=reduced ? .32f : .62f+.11f*roundStep;
            float cursor=grill ? Clamp01(elapsed*.28f) : PingPong(elapsed*rate,1);
            ActionIcon(x+136,y+152,94,GameIcons[(int)gameChoice]);
            Outline(new Rect(x+33,y+259,300,32),Binding,Brass,12);
            Box(new Rect(x+43+280*(target-width),y+264,560*width,22),JournalBrass,9);
            Outline(new Rect(x+39+280*cursor,y+254,8,42),Cream,Pen,4);
            string action=gameChoice switch {
                TrailGame.Fire=>roundStep==0 ? "Strike" : roundStep==1 ? "Catch spark" : "Blow",
                TrailGame.Grill=>roundStep==0 ? "Turn fish" : "Lift fish",
                TrailGame.Stones=>roundStep==0 ? "Set strength" : "Release",
                _=>"Swing"
            };
            if(!MailButton(x+36,y+363,294,action,true)) return;
            float distance=Abs(cursor-target);
            if(stones)
            {
                float quality=Clamp01(1-distance*2);
                if(roundStep==0) { power=quality; feedback="Now choose the angle"; }
                else { points=RoundToInt(9*power*quality); feedback=points==0 ? "Splash!" : "Across the water"; }
            }
            else if(distance<=width) { points++; feedback=grill ? "Golden brown" : "Right on the mark"; }
            else feedback=cursor<target ? "Too early" : grill ? "Charred" : "Too late";
            roundStep++;
            roundStart=Time.unscaledTime;
        }
    }
}
