#if VALLEY_PROOF
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        string exchangeFork;
        int localGrain,localFlour;

        ProofAction CheckExchange(int step)
        {
            hints=false;
            if(step<=4) return CheckVillageStart(step,true);
            void Check(bool ok,string detail)
            {
                if(!ok) throw new Exception($"Exchange {step} {detail} day {town.Day}, {panel}, {town.SnowTradeIssue()}");
            }
            void Account()
            {
                Check(!Personal && panel==Panel.Map,"village");
                ExecuteMap(MapCommand.More,0);
                GuestAction("Explore and trade");
                GuestAction("Snowstead trade");
                Check(panel==Panel.SnowTrade,"account");
            }
            void Meet()
            {
                GuestAction("Meet the growers");
                GuestAction("Snowstead trade");
                Check(Personal && panel==Panel.SnowTrade,"visit");
            }
            void Capture(string name)
            {
                toast="";
                RefreshScreen();
                Shot(name);
            }
            if(step==5)
            {
                var t=Town.RiverMeadow(9,Difficulty.Normal,true);
                t.SetPlanning(false);
                t.SetStock(Good.Plank,9);
                t.SetStock(Good.Stone,7);
                t.SetStock(Good.Bread,20);
                StartValley(null,t);
                if(!Personal) ExecuteMap(MapCommand.Role,0);
                FollowRumourCard(Secret.Snowstead);
                GuestAction(town.Known(CurrentClue.X,CurrentClue.Z) ? "Walk there" : "Follow the rumour");
                ArriveAtRumour();
                Check(town.AtSecret(Secret.Snowstead),"arrival");
                GuestAction("Meet the growers");
                GuestAction("Learn to cover beds");
                Check(Save(),"gift");
                exchangeFork=JsonUtility.ToJson(saved);
                localGrain=town.Available(Good.Grain);
                localFlour=town.Available(Good.Flour);
                Capture("Arrival");
                return ProofAction.Hold;
            }
            bool grain=step<17;
            Good goods=grain ? Good.Grain : Good.Flour;
            string terms=grain ? "2 planks for 3 grain" : "2 stone for 2 flour";
            string prefix=goods.ToString();
            void Propose()
            {
                GuestAction(terms);
                Check(town.SnowTrade.Offer==goods && !town.SnowTrade.Dispatched,"personal proposal");
                GuestAction("Back");
                GuestAction("Close");
                ExecuteMap(MapCommand.Role,0);
                Account();
            }
            switch((step-6)%11)
            {
                case 0:
                    StartValley(ValleySave.Parse(exchangeFork));
                    Meet();
                    Capture(prefix+"Offers");
                    break;
                case 1:
                    Propose();
                    GuestAction("Close");
                    Account();
                    Check(town.SnowTrade.Offer==goods && town.Available(Good.Plank)==9 && town.Available(Good.Stone)==7,"no spend");
                    Capture(prefix+"Review");
                    break;
                case 2:
                    GuestAction("Send shipment");
                    Check(town.SnowTrade.Dispatched,"dispatch");
                    GuestAction("Cancel shipment");
                    Check(town.SnowTrade.Offer==Good.None && town.Available(Good.Plank)==9 && town.Available(Good.Stone)==7,"cancel");
                    GuestAction("Close");
                    ExecuteMap(MapCommand.Role,0);
                    Meet();
                    Propose();
                    GuestAction("Send shipment");
                    GuestAction("Close");
                    town.Tick(5);
                    Check(town.SnowTrade.Ticks==728 && Save(),"mid-trip");
                    StartValley(saved);
                    Account();
                    Capture(prefix+"Journey");
                    break;
                case 3:
                    GuestAction("Close");
                    town.Tick((town.SnowTrade.Ticks-1)*.05f);
                    town.SetStock(town.SnowTrade.Payment,1);
                    town.Tick(.05f);
                    Check(town.SnowTrade.Dispatched && town.SnowTrade.Ticks==0 && Save(),"delay");
                    StartValley(saved);
                    Account();
                    Capture(prefix+"Delay");
                    break;
                case 4:
                    GuestAction("Close");
                    town.SetStock(town.SnowTrade.Payment,grain ? 9 : 7);
                    town.Tick(1);
                    Check(town.SnowTrade.Last==goods && town.SnowTrade.Specialty==goods &&
                        town.Available(Good.Plank)==(grain ? 7 : 9) && town.Available(Good.Stone)==(grain ? 7 : 5) &&
                        town.Available(Good.Grain)==localGrain+(grain ? 3 : 0) &&
                        town.Available(Good.Flour)==localFlour+(grain ? 0 : 2),"settle");
                    Account();
                    Capture(prefix+"Delivered");
                    break;
                case 5:
                    GuestAction("Close");
                    ExecuteMap(MapCommand.Role,0);
                    Check(town.MoveTo(town.HomeX,town.HomeZ)=="","leave");
                    ArriveAtRumour();
                    Check(town.AtHall,"walk home");
                    ExecuteMap(MapCommand.Role,0);
                    for(int i=0;i<2;i++)
                    {
                        town.SetStock(Good.Bread,20);
                        town.Tick(Town.DaySeconds-town.DayTick*.05f);
                    }
                    Check(town.GrowerWaiting && Save(),"arrival");
                    StartValley(saved);
                    Account();
                    Capture(prefix+"Guest");
                    break;
                case 6:
                    GuestAction("Visit square");
                    Capture(prefix+"Invite");
                    break;
                case 7:
                    GuestAction("Welcome "+town.GrowerName);
                    Check(town.Workers.Exists(town.IsSnowGrower) && Save(),"welcome");
                    StartValley(saved);
                    Account();
                    Capture(prefix+"Grower");
                    break;
                case 8:
                    GuestAction("Close");
                    ExecuteMap(MapCommand.Role,0);
                    FollowRumourCard(Secret.Snowstead);
                    GuestAction("Walk there");
                    ArriveAtRumour();
                    Check(town.AtSecret(Secret.Snowstead),"return");
                    Capture(prefix+"Return");
                    break;
                case 9:
                    Meet();
                    var s=town.SnowTrade;
                    Check(s.Planks==(grain ? 2 : 0) && s.Stone==(grain ? 0 : 2) &&
                        s.Grain==(grain ? 6 : 5) && s.Flour==4 &&
                        town.Workers.Exists(town.IsSnowGrower),"reconcile");
                    Capture(prefix+"Stores");
                    break;
                case 10:
                    GuestAction("Back");
                    GuestAction("Close");
                    Check(panel==Panel.Map && !town.HasTarget && town.SnowTrade.Offer==Good.None,"safe exit");
                    if(!grain) exchangeFork=null;
                    break;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
