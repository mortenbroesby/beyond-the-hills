#if VALLEY_PROOF
using System;
using UnityEngine;
using static Hills.MarketDayTrial;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        string marketMorning;
        int landingTick,cartTick;
        MarketDayTrial observedDay;

        ProofAction CheckMarketDay(int step)
        {
            hints=false;
            if(step<=3) return CheckVillageStart(step,true);
            if(step==4)
            {
                StartValley(null,Morning());
                Require(Save(),"save morning");
                marketMorning=JsonUtility.ToJson(saved);
                return ProofAction.Hold;
            }
            bool active=step<31;
            string branch=active ? "Act" : "Watch";
            int phase=(step-5)%26;
            if(step==57)
            {
                marketMorning=null;
                observedDay=null;
                return ProofAction.Hold;
            }
            if(phase==0)
            {
                StartValley(ValleySave.Parse(marketMorning));
                observedDay=new MarketDayTrial(town);
            }
            var day=observedDay;
            var farm=Farm(town);
            var runa=town.Workers[town.Player];
            void Frame(float x,float z,float size=3.5f)
            {
                framingResident=framingHall=false;
                world.Size=zoom=narrow ? size*1.35f : size;
                world.Focus(x,z);
                world.Refresh(.3f,false,0);
            }
            void Until(int tick,bool stopOnArrival=false)
            {
                while(town.Day==3 && town.DayTick<tick && (!stopOnArrival || town.HasTarget))
                {
                    Advance(.05f);
                    day.Observe();
                }
                Require(town.Day==3 && (!stopOnArrival || !town.HasTarget),"walk deadline "+phase);
            }
            void Capture(string name)
            {
                toast="";
                RefreshScreen();
                Shot(branch+name);
                Debug.Log($"MARKET {branch} {town.DayTick} {name} "+string.Join(", ",
                    Array.ConvertAll(town.Workers.GetRange(0,8).ToArray(),w=>w.Name+" "+w.Task)));
            }
            void Follow(Worker resident)
            {
                SelectWorker(town.Workers.IndexOf(resident));
                world.Size=zoom=narrow ? 3.8f : 3.1f;
                UpdatePresentation(0,1,false);
                UpdatePresentation(0,1,false);
                Capture(resident.Name);
            }
            void Role()
            {
                RefreshScreen();
                SubmitButton(roleKey ?? throw new Exception("Missing role tab "+phase));
                RefreshScreen();
            }
            void Harbour()
            {
                GuestAction("Actions");
                GuestAction("Harbour");
            }
            if(follow>=0) Deselect();
            switch(phase)
            {
                case 0:
                    Frame(farm.X,farm.Z,6);
                    Capture("Dawn");
                    break;
                case 1:
                    Until(675);
                    Require(day.Harvester!=null,"harvest");
                    Frame(day.Harvester.FootX,day.Harvester.FootZ,2.4f);
                    Capture("Harvest");
                    break;
                case 2: Follow(day.Harvester); break;
                case 3:
                    Until(100+Dawn);
                    Require(day.Sheaf,"bound sheaf");
                    Frame(day.Harvester.FootX,day.Harvester.FootZ,2.4f);
                    Capture("Sheaf");
                    break;
                case 4:
                    Until(Leave);
                    day.CheckHarvest();
                    Frame(town.HomeX,town.HomeZ,5);
                    Capture("Stores");
                    break;
                case 5:
                    if(active)
                    {
                        Role();
                        if(town.HelpingVillage) GuestAction("Take over");
                        Harbour();
                        GuestAction("Walk to Willows");
                        Until(1250,true);
                        landingTick=town.DayTick;
                        Require(town.AtLanding(Town.LowerWharf),"landing");
                        Harbour();
                        GuestAction("Repair with 1 pack log");
                        Require(town.LowerRepaired && runa.Count(Good.Log)==1,"one log");
                    }
                    else Until(landingTick);
                    Frame(town.LandingX(Town.LowerWharf),Town.LowerWharf);
                    Capture("Landing");
                    break;
                case 6:
                    if(active)
                    {
                        GuestAction("Back to shore");
                        GuestAction("Journal");
                        GuestAction("Cart in town");
                        GuestAction("Walk to the cart");
                        Until(Invite,true);
                        cartTick=town.DayTick;
                        Require(town.AtMarket,"cart");
                    }
                    else Until(cartTick);
                    Frame(town.SquareX,town.SquareZ,4);
                    Capture("Market");
                    break;
                case 7:
                    if(active)
                    {
                        Pick(world.MarketPixel);
                        GuestAction("2 boards · 1 log");
                        Require(town.Sold(0) && runa.Count(Good.Plank)==2,"sale");
                        Capture("Trade");
                    }
                    break;
                case 8:
                    if(active)
                    {
                        Back();
                        if(panel==Panel.Lantern) Back();
                        Role();
                        ExecuteMap(MapCommand.Road,0);
                        RoadPoint(new Vector2Int(farm.GateX,farm.GateZ));
                        RoadPoint(new Vector2Int(RoadEnd,farm.GateZ));
                        Require(roadPlan?.Cells.Count==5 && roadPlan.Issue==null && !town.Road(RoadEnd,farm.GateZ),"preview");
                        Frame(4,farm.GateZ,5);
                        Capture("Plan");
                    }
                    break;
                case 9:
                    if(active) GuestAction("Lay road");
                    Require(town.Road(RoadEnd,farm.GateZ)==active,"confirmed track");
                    Frame(4,farm.GateZ,5);
                    Capture("Road");
                    break;
                case 10:
                    Until(Invite);
                    if(active)
                    {
                        SelectSite(0,true);
                        PressOrder(MapCommand.ReviewGuest);
                        GuestAction("Welcome "+town.VisitorName);
                        Deselect();
                    }
                    Frame(town.SquareX,town.SquareZ,4);
                    Capture("Square");
                    break;
                case 11: Follow(day.Residents[2]); break;
                case 12: Follow(day.Residents[3]); break;
                case 13:
                    Until(1840);
                    if(active) Require(day.MovedIn,"home visit");
                    var home=town.Sites[^1];
                    if(active) Require(home==town.HomeOf(day.Guest),"matched home");
                    Frame(home.X,home.Z,4);
                    Capture("Home");
                    break;
                case 14: if(active) Follow(day.Guest); break;
                case 15: Until(2400); Follow(day.Residents[1]); break;
                case 16:
                    Until(Evening);
                    Frame(town.BonfireX,town.BonfireZ,4);
                    Capture("Break");
                    break;
                case 17:
                    Until(2880);
                    Require(day.Together,"shared break");
                    Frame(town.BonfireX,town.BonfireZ,3);
                    Capture("Fire");
                    break;
                case 18: Follow(day.Residents[4]); break;
                case 19: Follow(day.Residents[5]); break;
                case 20: Until(3000); Follow(day.Residents[7]); break;
                case 21:
                    Until(Town.SupperTick+10);
                    Frame(town.HomeX,town.HomeZ,5);
                    Capture("Supper");
                    break;
                case 22: Follow(day.Residents[6]); break;
                case 23:
                    Until(Night);
                    day.CheckNight(active);
                    Frame(town.HomeX,town.HomeZ,9);
                    Capture("Night");
                    break;
                case 24:
                    Require(Save(),"night save");
                    StartValley(saved);
                    day.CheckRecovery(town);
                    SelectSite(0,true);
                    PressOrder(MapCommand.Daily);
                    Capture("Meals");
                    break;
                case 25:
                    GuestAction("Suppers");
                    Capture("Diners");
                    break;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
