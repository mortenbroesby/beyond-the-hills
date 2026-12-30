#if VALLEY_PROOF
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        ProofAction CheckEmberTurnips(int step)
        {
            hints=false;
            if(step<=14) return CheckMeadow(step);
            if(step>=16 && step<=25) return CheckRedDoor(step-14);
            if(step==26 || step==27) return CheckRedDoor(step-8);
            switch(step)
            {
                case 15:
                    StartValley(saved);
                    town.SetPlanning(false);
                    Advance(18);
                    if(!town.HallReady || !town.GuidingHero) throw new Exception("Found and guide");
                    if(town.Workers[town.Player].Task==Work.Fishing) town.StopFishing();
                    if(!town.CanGuideRunaToLandmark || !Save()) throw new Exception("Leave for the mine "+town.Workers[town.Player].Status);
                    StartValley(saved);
                    town.Coins=4;
                    GuestAction("Map");
                    if(panel!=Panel.MeadowMap) throw new Exception("Map opened "+panel);
                    GuestAction("Walk to gem mine");
                    FinishDungeonWalk();
                    GuestAction("Map");
                    GuestAction("Enter gem mine");
                    var d=town.Cave.Floor.Deposits[0];
                    MinePosition(d.x+1,d.z);
                    GuestAction("Mine quartz");
                    Advance(4);
                    MinePosition(0,town.Cave.Floor.UpZ-1);
                    break;
                case 28:
                    GuestAction("Return home");
                    if(!town.RootStart(Crop.Turnip) || town.FarmTurnips) throw new Exception("Seeds without lesson");
                    GuestAction("Actions");
                    GuestAction("Tools");
                    GuestAction("Sow");
                    GardenPress("Crops");
                    Shot("Varieties");
                    break;
                case 29:
                    GardenPress("★ Turnip "+GrowSeconds(Crop.Turnip)+"s");
                    if(!gardenCell.HasValue || town.HasTarget || town.FarmTurnips) throw new Exception("Preview");
                    Shot("Demonstrate");
                    break;
                case 30:
                    int stock=town.MixedSeeds;
                    GardenPress("Plant");
                    for(int i=0;i<500 && town.HasTarget;i++) Advance(.05f);
                    if(!town.FarmTurnips || town.MixedSeeds!=stock-1 || !Save()) throw new Exception("Teach on sow");
                    StartValley(saved);
                    ExecuteMap(MapCommand.Role,0);
                    if(Personal || !town.FarmTurnips) throw new Exception("Remember across roles");
                    town.SetStock(Good.Plank,8);
                    if(!town.Place(Kind.Farm,3,0)) throw new Exception("Plan farm");
                    for(int i=0;i<1200 && !town.Sites[1].Complete;i++) town.Tick(.05f);
                    if(!town.Sites[1].Complete) throw new Exception("Build farm");
                    world.Refresh(0,true);
                    SelectSite(1,true);
                    PressOrder(MapCommand.Fields);
                    PressOrder(MapCommand.Planting);
                    toast="";
                    Shot("Fields");
                    break;
                case 31:
                    PressOrder(MapCommand.Turnip);
                    Paint(new Vector2Int(4,-4),false);
                    if(fieldIssue!=null || painted.Count!=1 || town.Sites[1].Extended)
                        throw new Exception("Turnip preview "+fieldIssue);
                    Shot("Plan");
                    break;
                case 32:
                    ConfirmTool();
                    var farm=town.Sites[1];
                    if(farm.Field[0].Crop!=Crop.Turnip || farm.Policy!=Planting.Once) throw new Exception("Turnip order");
                    int mixed=town.MixedSeeds;
                    for(int i=0;i<1500 && !farm.Sown;i++) town.Tick(.05f);
                    if(town.MixedSeeds!=mixed-1 || farm.Beds[0]!=1) throw new Exception("One seed and normal growth");
                    world.Focus(4,-4);
                    world.Size=zoom=narrow ? 2.4f : 1.65f;
                    for(int i=0;i<1200 && farm.Beds[0]<farm.RipeAt(0);i++) town.Tick(.05f);
                    for(int i=0;i<600 && !town.Workers.Exists(w=>w.Task==Work.Harvest && w.Timer==10);i++) Advance(.05f);
                    world.CheckRootLift(town.Workers.Find(w=>w.Task==Work.Harvest),Crop.Turnip,0);
                    toast="";
                    Shot("Ripe");
                    break;
                case 33:
                    for(int i=0;i<20 && !town.Workers.Exists(w=>w.Task==Work.CarrySheaf);i++) Advance(.05f);
                    var carrier=town.Workers.Find(w=>w.Task==Work.CarrySheaf);
                    if(carrier==null || carrier.Produce!=Crop.Turnip || town.Roots!=0 || !Save())
                        throw new Exception("Save turnip in transit");
                    world.CheckRootLift(carrier,Crop.Turnip,2);
                    toast="";
                    Shot("Basket");
                    break;
                case >=34 and <=41:
                    world.RotateMap(45);
                    world.Refresh(0,reduced);
                    world.CheckRootLift(town.Workers.Find(w=>w.Task==Work.CarrySheaf),Crop.Turnip,2);
                    Shot("View"+(step-34));
                    break;
                case 42:
                    StartValley(saved);
                    int remaining=town.MixedSeeds;
                    for(int i=0;i<800 && town.Roots==0;i++) town.Tick(.05f);
                    if(town.Roots!=1 || town.MixedSeeds!=remaining+1 || !town.FarmTurnips ||
                        !town.Sites[1].Field[0].Spent) throw new Exception("One gate delivery");
                    SelectSite(1,true);
                    PressOrder(MapCommand.Fields);
                    Shot("Taught");
                    break;
            }
            return ProofAction.Hold;
        }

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
                    GuestAction("Open red door");
                    if(redDoor==null || town.Cave.FoundCount!=0 || town.CanBuyRootSeeds(0))
                        throw new Exception("Browse before discovery without unlocking seeds");
                    GuestAction("Ember turnips");
                    GuestAction("Back");
                    GuestAction("Leave");
                    GuestAction("Leave shop");
                    if(redDoor!=null || !town.Cave.AtShop || town.Coins!=4)
                        throw new Exception("First visit changed the expedition");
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
