using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        Vector2 priorView;
        float priorSize,priorYaw,calledAt;
        int callers,litCount;
        bool missedLight;
        Vector2 SaveCentre=>InFilm ? landing : panel==Panel.LanternNight ? priorView : world.Centre;

        void BeginLanternNight()
        {
            if(!town.AtTable && !town.JoinEvening()) return;
            priorView=world.Centre;
            priorSize=world.Size;
            priorYaw=world.Yaw;
            world.RotateMap(-priorYaw-32);
            world.Focus(town.InnX,town.InnZ+.9f);
            world.Size=Max(2.6f,2.4f/Aspect);
            callers=litCount=0;
            missedLight=false;
            Open(Panel.LanternNight);
            world.Refresh(0,true);
            world.Courtyard(0,0,0,true);
        }

        void EndLanternNight()
        {
            world.LeaveCourtyard();
            world.RotateMap(priorYaw-world.Yaw);
            world.Focus(priorView.x,priorView.y);
            world.Size=priorSize;
            world.Refresh(0,true);
            ShowInnPage(InnPage.Table);
        }

        static readonly string[] Wicks={"Ember","Honey","River"};
        int Wick(int step)=>(town.Day+step*2)%3;

        void LanternNight()
        {
            int lights=0;
            for(int i=0;i<litCount;i++) lights|=1<<Wick(i);
            float arrival=(Time.unscaledTime-calledAt)/1.45f;
            world.Courtyard(callers,lights,arrival,reduced);
            float x=(W-366)/2,y=H-168;
            HudPanel(x,y,366,160);
            bool done=litCount==3;
            string speaker=callers==0 || done ? "Edda" : callers==1 || litCount==0 ? "Signe" : litCount==1 ? "Nils" : "Edda";
            StoryFace(x+10,y+12,57,speaker);
            string cue=!done ? Wick(litCount) switch {
                0=>"Red as a coal in the hearth.",
                1=>"Gold as the honey on our bread.",
                _=>"Blue as the river at dusk."
            } : "";
            string words=callers==0 ? "Runa, call Signe over!\nShe knows the first verse." :
                callers==1 ? "Nils is just down the road.\nWe need his verse too." :
                done ? "There you are, all of you.\nNow it feels like home." :
                missedLight ? "Try the "+Wicks[Wick(litCount)]+" lantern.\n"+cue : cue+"\nWhich lantern shall we light?";
            Label(x+69,y+5,291,70,words,16,true,Cream);
            if(callers<2)
            {
                if(Button(x+10,y+78,346,callers==0 ? "Call Signe" : "Call Nils",true,reduced || callers==0 || arrival>=1))
                { callers++; calledAt=Time.unscaledTime; }
            }
            else if(!done)
            {
                for(int i=0;i<3;i++)
                    if(Button(x+10+117*i,y+78,112,Wicks[i],(lights&(1<<i))!=0,
                        (lights&(1<<i))==0 && (reduced || arrival>=1),16))
                    {
                        missedLight=i!=Wick(litCount);
                        if(!missedLight)
                        {
                            litCount++;
                            PlayOpeningBell();
                            if(litCount==3 && town.FinishLanternNight())
                            {
                                world.Courtyard(2,7,1,true);
                                Save();
                            }
                        }
                        return;
                    }
            }
            else if(Button(x+10,y+78,346,"Take a seat with Edda",true)) { EndLanternNight(); return; }
            Label(x,y+124,366,32,done ? "Lantern Night" : $"Lantern Night   ·   {litCount} of 3 lit",15,true,Gold);
            if(!done && MailButton(W-124,12,112,"Leave")) EndLanternNight();
        }
    }
}
