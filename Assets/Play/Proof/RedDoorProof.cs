#if VALLEY_PROOF
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        ProofAction CheckRedDoor(int step)
        {
            switch(step)
            {
                case 1:
                    var wide=DoorVisit.Painting(new Rect(0,0,3840,1080));
                    if(wide!=new Rect(960,0,1920,1080)) throw new Exception("Ultrawide painting cropped");
                    StartValley(null,Town.NewJourney(9));
                    town.Coins=4;
                    world.RotateMap(135);
                    WalkIntoCave();
                    if(world.Yaw!=135) throw new Exception("Changed outdoor bearing");
                    MinePosition(2,18);
                    MineAction();
                    if(redDoor!=null) throw new Exception("Entered before discovery");
                    var d=town.Cave.Floor.Deposits[0];
                    MinePosition(d.x+1,d.z);
                    GuestAction("Mine quartz");
                    Advance(4);
                    MinePosition(0,town.Cave.Floor.UpZ-1);
                    MineAction();
                    if(redDoor!=null) throw new Exception("Remote entry");
                    Shot("Cave");
                    break;
                case 2:
                    steering=true;
                    for(int i=0;i<30;i++)
                    {
                        Steer(new Vector2(-9,-36));
                        Advance(.05f);
                    }
                    if(!town.Cave.CanVisitShop || redDoor!=null) throw new Exception("Door approach");
                    Shot("Threshold");
                    break;
                case 3:
                    paused=true;
                    MineAction();
                    if(redDoor!=null) throw new Exception("Entered while paused");
                    paused=false;
                    GuestAction("Open red door");
                    if(steering) throw new Exception("Held stick in shop");
                    Shot("Visit");
                    break;
                case 4: GuestAction("Songbird flax"); Shot("Locked"); break;
                case 5: GuestAction("Back"); GuestAction("More seeds  ›"); Shot("Later"); break;
                case 6: GuestAction("‹  First seeds"); break;
                case 7: GuestAction("Ember turnips"); Shot("Offer"); break;
                case 8:
                    GuestAction("Cancel");
                    if(town.Coins!=4 || town.Cave.Learned(0)) throw new Exception("Charged on cancel");
                    break;
                case 9: GuestAction("Ember turnips"); break;
                case 10:
                    int seeds=town.MixedSeeds;
                    GuestAction("Pay 3 coins");
                    if(!town.Cave.Learned(0) || town.MixedSeeds!=seeds+3 || town.Coins!=1 ||
                        town.Cave.Gems[0]!=1 || redDoor.saveFailed) throw new Exception("Purchase or checkpoint");
                    Shot("Receipt");
                    break;
                case 11: GuestAction("Back"); Shot("Shop"); break;
                case 12: GuestAction("Ember turnips"); break;
                case 13:
                    GuestAction("Pay 1 coin");
                    if(town.Coins!=0 || town.Cave.Gems[0]!=1 || redDoor.saveFailed) throw new Exception("Restock");
                    break;
                case 14: GuestAction("Back"); GuestAction("Ember turnips"); Shot("Empty"); break;
                case 15: GuestAction("Cancel"); break;
                case 16: GuestAction(W>=H*16/9 ? "Painted door" : "Leave"); Shot("Exit"); break;
                case 17: GuestAction("Stay"); break;
                case 18: GuestAction("Leave"); break;
                case 19: GuestAction("Leave shop"); break;
                case 20:
                    if(redDoor!=null || panel!=Panel.Cave || !town.Cave.Active) throw new Exception("Lost expedition");
                    MinePosition(CaveTrail.DoorX-1.18f,CaveTrail.DoorZ-1.6f);
                    var mine=town.Cave;
                    float x=mine.X,z=mine.Z;
                    int tick=town.DayTick;
                    town.Coins=1;
                    InputInterior(true,Vector2.up);
                    AdvanceFrame(.2f);
                    if(redDoor==null || stickInput!=Vector2.zero || mine.X!=x || mine.Z!=z ||
                        town.DayTick!=tick || !town.CanBuyRootSeeds(0))
                        throw new Exception("F plus held walk moved through the threshold");
                    Shot("Revisit");
                    break;
                case 21: GuestAction("Leave"); GuestAction("Leave shop"); break;
                case 22:
                    if(!town.Cave.AtShop || steering) throw new Exception("Lost threshold");
                    Shot("Outside");
                    break;
                case 23: GuestAction("Return home"); break;
                case 24:
                    if(!town.RootStart(Crop.Turnip) || town.Cave.Active || world.Yaw!=135) throw new Exception("Lost seeds");
                    Shot("Return");
                    break;
                case 25:
                    StartValley(null,Town.NewValley());
                    town.Workers[town.Controlled].X=town.PostX;
                    town.Workers[town.Controlled].Z=Town.PostZ+1;
                    town.SetStock(Good.Bread,3);
                    town.SetStock(Good.Copper,2);
                    ShowPost();
                    Shot("Demand");
                    break;
                case 26:
                    GuestAction("Sell 5");
                    GuestAction("Sell 5");
                    if(town.Coins!=10 || postReceipt!="Sold bread  ·  +5 coins") throw new Exception("Premium receipt");
                    Shot("Filled");
                    break;
                case 27:
                    GuestAction("Sell 3");
                    GuestAction("Ores");
                    Shot("OreOrder");
                    break;
                case 28:
                    GuestAction("Sell 2");
                    if(town.Coins!=15 || town.SalesLeft!=0) throw new Exception("Ore sale");
                    Shot("Closed");
                    break;
                case 29:
                    GuestAction("Stores");
                    GuestAction("Buy 5");
                    if(town.Coins!=10 || town.SalesLeft!=0) throw new Exception("Buy after limit");
                    break;
                case 30: Back(); break;
                case 31:
                    if(panel==Panel.Post) throw new Exception("Post exit");
                    break;
                case >=32 and <=37:
                    if(step==32)
                    {
                        StartValley(null,Town.NewJourney(9));
                        WalkIntoCave();
                    }
                    else
                    {
                        MinePosition(town.Cave.Floor.DownX,town.Cave.Floor.DownZ+1);
                        ClearShaft();
                        if(!town.DescendMine()) throw new Exception("Door gallery");
                    }
                    MinePosition(2,18);
                    if(!town.Cave.AtShop || town.Cave.Outcrop>=0) throw new Exception("Threshold blocked");
                    world.CaveFrame(town.Cave,.05f,true);
                    Shot("Stone"+town.Cave.Level);
                    break;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
