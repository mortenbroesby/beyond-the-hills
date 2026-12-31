#if VALLEY_PROOF
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        string fordFork;

        ProofAction CheckFord(int step,bool solo)
        {
            hints=false;
            if(step<=4)
            {
                if(!solo) return CheckVillageStart(step,true);
                return step<=2 ? CheckMeadow(step,true) : ProofAction.Hold;
            }
            const int row=Town.FordRow;
            var stone=town.SecretAt(Secret.Ford);
            int centre=town.RiverX(row),far=centre+town.DeckReach(row);
            Worker Runa() => town.Workers[town.Player];
            int Boards() => Runa().Count(Good.Plank);
            void Check(bool ok,string detail)
            {
                if(!ok) throw new Exception($"Ford {step} {detail} day {town.Day}, {Runa().Task} at {Runa().X},{Runa().Z}");
            }
            void ViewSpan(string name,int angle=315)
            {
                world.RotateMap(angle-world.Yaw);
                world.Size=zoom=narrow ? 10.8f : 4.65f;
                world.Focus(centre,row);
                world.Refresh(0,true);
                toast="";
                Shot(name);
            }
            void Visit()
            {
                FollowRumourCard(Secret.Ford);
                GuestAction("Walk there");
                ArriveAtRumour();
                Check(town.AtSecret(Secret.Ford),"return");
            }
            if(step>=20 && step<28)
            {
                int angle=(step-20)*45;
                ViewSpan("Span"+angle,angle);
                return ProofAction.Hold;
            }
            switch(step)
            {
                case 5:
                    FollowRumourCard(Secret.Ford);
                    Shot("Clue");
                    break;
                case 6:
                    GuestAction(town.Known(stone.X,stone.Z) ? "Walk there" : "Follow the rumour");
                    ArriveAtRumour();
                    Check(town.AtSecret(Secret.Ford) && town.FordBroken && Boards()==0 &&
                        town.TravelTime(stone.X,row,far,row)<0,"open water");
                    ViewSpan("Broken");
                    break;
                case 7:
                    GuestAction("Inspect span");
                    Check(town.FordRepairIssue()=="Need 1 plank in your pack","shortage");
                    Shot("Shortage");
                    break;
                case 8:
                    GuestAction("Leave for later");
                    Map();
                    town.Tick(2*Town.DaySeconds-town.DayTick*.05f+42,busy:true);
                    Check(town.MarketOpen && town.FordBroken && Runa().Count(Good.Log)==1,$"market {town.Hour} logs {Runa().Count(Good.Log)}");
                    GuestAction("Journal");
                    GuestAction("Cart in town");
                    GuestAction("Walk to the cart");
                    ArriveAtRumour();
                    Check(town.AtMarket,"arrive at cart");
                    GuestAction("Journal");
                    GuestAction("Cart in town");
                    GuestAction("2 boards · 1 log");
                    Check(Boards()==2 && town.Sold(0),"buy planks");
                    Shot("Market");
                    break;
                case 9:
                    Map();
                    Visit();
                    Check(Save(),"fork");
                    fordFork=JsonUtility.ToJson(saved);
                    GuestAction("Inspect span");
                    Shot("Choice");
                    break;
                case 10:
                case 14:
                    StartValley(ValleySave.Parse(fordFork));
                    GuestAction("Inspect span");
                    bool repair=step==14;
                    GuestAction(repair ? "Repair · 1 pack plank" : "Salvage 1 plank");
                    Check(Boards()==(repair ? 1 : 3) && town.FordDay==town.Day &&
                        town.Bridges.Contains(row)==repair && town.NearBridge(stone.X-1,row)==repair,"settle");
                    ViewSpan(repair ? "Repaired" : "Salvaged");
                    break;
                case 11:
                case 17:
                    Check(town.MoveTo(0,1)=="","leave");
                    ArriveAtRumour();
                    town.Tick(town.DaysToChange*Town.DaySeconds,busy:true);
                    Check(town.CurrentSeason==Season.Summer && Save(),"summer save");
                    StartValley(saved);
                    FollowRumourCard(Secret.Ford);
                    Shot(step==11 ? "SalvageTrail" : "RepairTrail");
                    break;
                case 12:
                case 18:
                    GuestAction("Walk there");
                    ArriveAtRumour();
                    Check(town.AtSecret(Secret.Ford) && town.FordSeason==Season.Spring &&
                        town.Ford==(step==12 ? FordChoice.Salvage : FordChoice.Repair) &&
                        !town.DecideFord(FordChoice.Repair) && !town.DecideFord(FordChoice.Salvage),"summer memory");
                    GuestAction("Inspect span");
                    Shot(step==12 ? "SalvageSummer" : "RepairSummer");
                    break;
                case 13:
                case 19:
                    GuestAction("Close");
                    ViewSpan(step==13 ? "Water" : "Deck");
                    if(step==19) fordFork=null;
                    break;
                case 15:
                    Check(town.MoveTo(far,row)=="","cross");
                    for(int i=0;i<400 && town.HasTarget && Runa().X<centre;i++) Advance(.05f);
                    Check(town.HasTarget && Math.Abs(Runa().X-centre)<1 && Save(),"midstream");
                    StartValley(saved);
                    ViewSpan("Crossing");
                    break;
                case 16:
                    ArriveAtRumour();
                    Check(Runa().X>=far-.5f && Boards()==1,"far bank");
                    ViewSpan("Across");
                    break;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
