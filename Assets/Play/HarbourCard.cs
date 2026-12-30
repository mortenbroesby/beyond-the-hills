using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        void OpenHarbour()
        {
            trailPage=TrailPage.Harbour;
            int row=town.AtLanding(Town.LowerWharf) ? Town.LowerWharf : Town.UpperWharf;
            if(!town.AtLanding(row)) return;
            // Put the berth in the part of the world left clear by the card.
            var view=world.View.transform;
            var centre=world.Ground(town.LandingX(row)+.9f,row);
            if(W>=740) centre+=view.right*(world.Size*380/H);
            else
            {
                var forward=view.forward;
                forward.y=0;
                centre-=forward.normalized*(world.Size*325/H/view.up.y*1.35f);
            }
            framingResident=false;
            world.Focus(centre.x,-centre.z);
        }

        void HarbourCard(float x)
        {
            const int low=Town.LowerWharf,high=Town.UpperWharf;
            string Name(int row) => row==low ? "Willows" : "Bend";
            bool Known(int row) => town.Known(town.LandingX(row),row);
            string Status(int row) => town.LandingRepaired(row) ? "Repaired" : !Known(row) ? "Unseen" :
                town.LandingVisible(row) ? "Needs a log" : "Blocked";
            int here=town.AtLanding(low) ? low : town.AtLanding(high) ? high : 0;
            int from=town.SkiffFrom,to=from==low ? high : low;
            bool loaded=!town.SkiffLoad.Empty, sailing=town.SailingTicks>0;
            bool beside=town.HarbourOpen && here==from && !sailing;
            var runa=town.Workers[town.Player];
            int logs=runa.Count(Good.Log);
            float y=H-397;
            HudPanel(x,y,370,389,62);
            Label(x,y+5,370,30,"River harbour",22,true,Gold);
            Label(x,y+33,370,25,(here==0 ? "West bank" : Name(here))+" · Logs in pack "+logs,16,true,Cream);
            bool Walk(int row,float left)
            {
                Label(left,y+69,171,24,Name(row)+" · "+Status(row),15,true,Gold);
                if(!Button(left,y+96,171,"Walk to "+Name(row),false,
                    !paused && town.CanArrangePack && here!=row && !town.BuildingStop &&
                    (!Known(row) || town.LandingVisible(row)),16,48)) return false;
                CloseTrail();
                Choose(PlotKind.Walk);
                Notice(town.MoveTo(town.LandingX(row),row));
                return true;
            }
            if(Walk(low,x+10) || Walk(high,x+189)) return;
            int lot=town.BoardLot();
            bool offer=lot>=0 && !town.Sold(lot);
            bool caught=town.Voyage==RiverRun.Catch, boards=town.Voyage==RiverRun.Boards;
            string cargo=town.Voyage switch {
                RiverRun.Net => "Fishing",
                RiverRun.Market => "1 trade log",
                RiverRun.Catch => "1 fish",
                RiverRun.Boards => "2 planks",
                _ => loaded ? "1 log" : "Empty"
            };
            int roundTrip=SimulationClock.NormalSeconds(2*Town.SkiffTicks);
            string detail=caught ? (town.SoloJourney ? "Take the fish for your camp." : "Carry the fish to the hall.") :
                boards ? "Collect both planks together." :
                !loaded ? $"The net brings back 1 fish in {roundTrip} s." :
                offer ? $"Trade the log for the cart’s 2 planks. Back in {roundTrip} s." :
                lot>=0 ? "Cart planks sold." : "Trade when the cart offers planks.";
            bool outbound=town.Voyage is RiverRun.Net or RiverRun.Market;
            int seconds=SimulationClock.NormalSeconds(town.SailingTicks+(outbound ? Town.SkiffTicks : 0));
            string note=paused ? "Resume to use the harbour." :
                town.BuildingStop ? "Finish your shelter first." :
                !town.CanArrangePack ? "Wait for Runa to finish moving." :
                !Known(low) || !Known(high) ? "Explore both banks first. Each repair costs one log from Runa’s pack." :
                !town.HarbourOpen ? !town.ClearHarbour() ? "A bridge or sauna blocks this route." :
                    here==0 || town.LandingRepaired(here) ? "Walk to the damaged landing to repair it." :
                    "Repairs keep both landings and the channel clear of bridges and sauna decks." :
                sailing && town.Voyage!=RiverRun.None ? $"{cargo} · Back at {Name(outbound ? from : to)} in {seconds} s" :
                sailing ? $"{cargo} · Sailing to {Name(to)} · {seconds} s" :
                $"{cargo} · Skiff at {Name(from)}. "+(beside ? detail : "Walk there to use it.");
            Label(x+14,y+152,342,58,note,16);
            bool Press(int line,string caption,bool enabled=true) =>
                Button(x+10,y+216+line*55,350,caption,true,enabled && !paused,17,48);
            bool changed=false;
            if(!town.HarbourOpen && here!=0 && !town.LandingRepaired(here) && town.ClearHarbour())
            {
                if(Press(0,logs>0 ? "Repair with 1 pack log" : "Bring 1 log in your pack",logs>0))
                    changed=town.RepairLanding(here);
            }
            else if(beside && (caught || boards))
            {
                bool room=caught || runa.Room(Good.Plank)>=2;
                if(Press(0,caught ? (town.SoloJourney ? "Take 1 fish" : "Carry fish home") :
                    room ? "Take 2 planks" : "Make room for 2 planks",room))
                {
                    changed=town.CollectRun();
                    if(changed && caught) CloseTrail();
                }
            }
            else if(beside)
            {
                bool room=runa.Room(Good.Log)>0;
                if(loaded && Press(0,room ? "Take log into pack" : "Make space in your pack",room))
                    changed=town.UnloadSkiff();
                else if(!loaded && Press(0,logs>0 ? "Load 1 pack log" : "Bring 1 log to load",logs>0))
                    changed=town.LoadSkiff();
                else if(Button(x+10,y+271,190,(loaded ? "Send log to " : "Send empty to ")+Name(to),
                    true,!paused,15,48))
                    changed=town.LaunchSkiff();
                else if(Button(x+208,y+271,152,loaded ? "Trade for planks" : "Send fishing",
                    true,!paused && (!loaded || offer),15,48))
                    changed=loaded ? town.TradeRun() : town.NetRun();
                if(changed && town.SailingTicks>0) CloseTrail();
            }
            if(changed)
            {
                world.Refresh(0,true);
                if(!Save()) Notice("Could not save harbour progress");
                return;
            }
            if(Button(x+10,y+329,350,"Back to shore",size:16,h:48)) CloseTrail();
        }
    }
}
