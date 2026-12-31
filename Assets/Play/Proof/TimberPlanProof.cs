#if VALLEY_PROOF
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        string timberFork;

        ProofAction CheckTimberPlan(int step)
        {
            hints=false;
            if(step<=3) return CheckVillageStart(step,true);
            void Check(bool ok,string detail)
            {
                if(!ok) throw new Exception($"Timber {step} {detail}, {panel}, page {page}, day {town.Day}");
            }
            void OpenChoices()
            {
                if(Personal)
                {
                    GuestAction("Sky clock");
                    GuestAction("Daily report");
                }
                else
                {
                    SelectSite(0,true);
                    PressOrder(MapCommand.Daily);
                }
                GuestAction("Seasons");
                GuestAction("Readiness");
                GuestAction("Timber");
            }
            void Restore()
            {
                StartValley(ValleySave.Parse(timberFork));
                Check(town.CurrentSeason==Season.Autumn && town.Available(Good.Log)==3 &&
                    town.Available(Good.Plank)==7 && town.HeatingTrial && town.SalesLeft==4,"common fork");
                OpenChoices();
            }
            void Plan(Kind kind,string label)
            {
                GuestAction(label);
                Check(panel==Panel.Map && tool==Tool.Place && blueprint==kind && town.Available(Good.Plank)==7,"plan only");
                int count=town.Sites.Count;
                for(int r=1;r<=16;r++)
                for(int z=-r;z<=r;z++)
                for(int x=-r;x<=r;x++)
                {
                    if(Math.Max(Math.Abs(x),Math.Abs(z))!=r || !town.CanPlace(kind,x,z)) continue;
                    target=new Vector2Int(x,z);
                    PreviewPlan(target.Value);
                    ConfirmTool();
                    if(town.Sites.Count==count) continue;
                    Check(town.Sites[count].Kind==kind,"wrong order");
                    Deselect();
                    Advance(90);
                    Check(town.Sites[count].Complete,"finish "+kind+" "+town.Sites[count].Status);
                    return;
                }
                Check(false,"no site "+kind);
            }
            switch(step)
            {
                case 4:
                    OpenChoices();
                    Check(town.TimberPlan().CottageLeft.Planks==-1 && !town.HeatingTrial,"original reserve");
                    Shot("Opening");
                    break;
                case 5:
                    GuestAction("Merchant · 1 log for 1 coin");
                    Shot("Empty");
                    break;
                case 6:
                    GuestAction("Readiness");
                    Check(page==ReadinessPage,"back");
                    Shot("Readiness");
                    break;
                case 7:
                    Map();
                    town.Day=36;
                    town.SetStock(Good.Plank,7);
                    town.SetStock(Good.Log,3);
                    town.HeatingTrial=true;
                    Check(town.HeatDemand>0 && Save(),"late autumn");
                    timberFork=JsonUtility.ToJson(saved);
                    Restore();
                    Shot("Home");
                    break;
                case 8:
                    Plan(Kind.Cottage,"Plan cottage");
                    Restore();
                    GuestAction("Sawmill · 3 planks · 1 stone");
                    Shot("Mill");
                    break;
                case 9:
                    Plan(Kind.Sawmill,"Plan sawmill");
                    Restore();
                    GuestAction("Bridge · 1 plank");
                    Shot("Crossing");
                    break;
                case 10:
                    GuestAction("Plan bridge");
                    Check(tool==Tool.Bridge && town.BridgeBuilder==null && town.Available(Good.Plank)==7,"bridge preview");
                    target=new Vector2Int(town.RiverX(6),6);
                    ConfirmTool();
                    Check(town.BridgeBuilder!=null && town.Available(Good.Plank)==6,"paid once");
                    Advance(60);
                    Check(town.Bridges.Contains(6),"finished bridge");
                    Restore();
                    GuestAction("Winter fires · "+Logs(town.HeatDemand)+" per night");
                    Shot("Fires");
                    break;
                case 11:
                    GuestAction("Winter fires");
                    Check(page==HeatPage && town.HeatingTrial,"heating preview");
                    GuestAction("Stop heating");
                    Check(!town.HeatingTrial && town.TimberPlan().WorkLogs==3,"release");
                    Restore();
                    GuestAction("Merchant · 1 log for 2 coins");
                    Shot("Bid");
                    break;
                case 12:
                    GuestAction("Post prices");
                    Check(panel==Panel.Post && !town.AtPost && town.SalesLeft==4,"review only");
                    GuestAction("Visit as "+town.Workers[town.Player].Name);
                    ArriveAtRumour();
                    Check(town.AtPost,"visit");
                    OpenChoices();
                    GuestAction("Merchant · 1 log for 2 coins");
                    Shot("AtPost");
                    break;
                case 13:
                    int coins=town.Coins;
                    int pack=town.Workers[town.Controlled].Count(Good.Log);
                    GuestAction("Post prices");
                    GuestAction("Sell 2");
                    Check(town.Coins==coins+2 && town.Available(Good.Log)==2 && town.SalesLeft==3 &&
                        town.Workers[town.Controlled].Count(Good.Log)==pack,"sell one public log");
                    StartValley(saved);
                    Check(town.Coins==coins+2 && town.SalesLeft==3 && town.Available(Good.Log)==2,"sale reload");
                    OpenChoices();
                    GuestAction("Merchant · 1 log for 2 coins");
                    Shot("Sold");
                    timberFork=null;
                    break;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
