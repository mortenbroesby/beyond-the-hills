using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        bool passDirections, hillCloseup;
        int previousBearing;
        Vector2 previousCentre;
        float previousSize;

        void OpenPass(bool directions=false)
        {
            passDirections=directions;
            Open(Panel.HillPass);
            if(directions || !town.AtBaker && !town.AtHill) return;
            previousBearing=world.Bearing;
            previousCentre=world.Centre;
            previousSize=world.Size;
            hillCloseup=true;
            world.Focus(town.AtBaker ? Town.BakerX : Town.HillX,town.AtBaker ? Town.BakerZ : Town.HillZ);
            if(previousBearing!=0) world.Turn(-previousBearing,true);
            FramePass();
        }

        // Keep the baker and Runa together in the unobscured part of the world.
        void FramePass()
        {
            bool baker=town.AtBaker;
            float size=narrow ? Mathf.Max(3.2f,2.1f/Aspect) : 2.45f;
            world.Size=size;
            var view=world.View.transform;
            var point=world.Ground(baker ? Town.BakerX : Town.HillX,baker ? Town.BakerZ : Town.HillZ)+Vector3.up*.83f;
            var offset=narrow ? -view.up*(size*354/H) : view.right*(size*376/H);
            view.position=point+offset-view.forward*105;
        }

        void LeavePass()
        {
            if(!hillCloseup) return;
            hillCloseup=false;
            world.Size=previousSize;
            world.Focus(previousCentre.x,previousCentre.y);
            if(previousBearing!=0) world.Turn(previousBearing,true);
        }

        void HillCard()
        {
            bool baker=!passDirections && town.AtBaker, site=!passDirections && town.AtHill && town.SoloJourney && !town.HasStop;
            bool available=!paused && town.CanWalkToPass;
            float x=hillCloseup && !narrow ? W-374 : (W-360)/2;
            float y=hillCloseup && narrow ? H-352 : (H-340)/2;
            PanelSurface(new Rect(x,y,360,340));
            Label(x+12,y+10,336,38,baker ? "The hill baker" : site ? "The turf house" : "Hill pass",23,true,Gold);
            string story=baker ? town.BakerDay==town.Day ?
                "“That’s the last of today’s dough.\nCome back tomorrow, Runa.”" :
                "“A log for the fire or a stone for the oven?\nSit down. Supper’s on me.”" :
                site ? "Cut into the bank above the falls.\nThe roof will grow back into the hill." :
                "Smoke rises above the falls. A troll\nis baking rye bread under the hill.";
            Label(x+10,y+47,340,66,story,16,true,Cream);
            if(Button(x+12,y+282,336,"Back",size:16)) { Back(); return; }
            if(baker)
            {
                var runa=town.Workers[town.Player];
                int logs=runa.Count(Good.Log);
                string wood=logs==1 ? "1 log" : $"{logs} logs";
                Label(x+10,y+110,340,36,$"Pack · {wood} · {runa.Count(Good.Stone)} stone",16,true,Gold);
                if(town.BakerDay==town.Day)
                {
                    Label(x+12,y+146,336,48,$"You ate with the baker.\nBread in your pack · {runa.Count(Good.Bread)}",16);
                    if(Button(x+12,y+213,336,"Walk to the falls",true,available)) WalkPass(false);
                    return;
                }
                bool Offer(Good good,float top,string caption)
                {
                    string issue=town.BakerIssue(good);
                    if(!Button(x+12,top,336,issue=="" ? caption : caption+" · "+issue,true,
                        available && issue=="",15)) return false;
                    if(!town.TradeWithBaker(good)) return false;
                    world.Refresh(0,reduced);
                    Save();
                    return true;
                }
                if(Offer(Good.Log,y+149,"1 log for 1 loaf")) return;
                if(Offer(Good.Stone,y+200,"1 stone for 2 loaves")) return;
                Label(x+10,y+246,340,29,paused ? "Resume to trade" : "Choose one trade today.",15);
                return;
            }
            if(site)
            {
                string issue=town.HillIssue();
                int seconds=SimulationClock.NormalSeconds(town.Mode==Difficulty.Easy && town.SlowWork ? 200 : 100);
                Label(x+12,y+110,336,56,$"Meadow · 5 logs with shelter · {seconds}s\nHill · 3 logs · {seconds*3}s · gain 2 stone",17,true,Gold);
                Label(x+10,y+173,340,43,paused ? "Resume to build" : issue!="" ? issue :
                    "Permanent cabin · Cancel before it’s built",15);
                if(Button(x+12,y+223,336,"Dig and build · 3 logs",true,available && issue=="",17) &&
                    town.Excavate())
                {
                    CloseTrail();
                    framingResident=false;
                    world.Focus(Town.HillX,Town.HillZ);
                    zoom=narrow ? 4.8f : 3.6f;
                }
                return;
            }
            Label(x+10,y+110,340,42,paused ? "Resume to walk" : !available ? "Wait until Runa is free" :
                town.SoloJourney && !town.HasStop ? "A cabin site lies below the bakery." :
                "Bring a log or stone in Runa’s pack.",16,true,Gold);
            if(Button(x+12,y+161,336,town.AtBaker ? "Talk to baker" : "Walk to baker",true,available))
            {
                if(town.AtBaker) OpenPass();
                else WalkPass(true);
            }
            else if(Button(x+12,y+216,336,town.SoloJourney && !town.HasStop ?
                "Walk to cabin site" : "Walk to the falls",false,available)) WalkPass(false);
        }

        void WalkPass(bool baker)
        {
            if(!town.CanWalkToPass || !town.TakeControl(town.Adventurer)) return;
            CloseTrail();
            Deselect();
            FocusResident();
            Notice(town.MoveTo(baker ? Town.BakerX : Town.HillX,baker ? Town.BakerZ+1 : Town.HillZ+1));
        }
    }
}
