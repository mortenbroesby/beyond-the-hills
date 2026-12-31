#if VALLEY_PROOF
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        MillShift observedMill,grassMill;
        string millStart;

        ProofAction CheckMillQueue(int step)
        {
            hints=false;
            if(step<=3) return CheckVillageStart(step,true);

            void Check(bool ok,string detail)
            {
                if(!ok) throw new Exception($"Mill queue step {step}, {detail}, {panel}, {observedMill}");
            }
            void Restart()
            {
                StartValley(ValleySave.Parse(millStart));
                observedMill=new MillShift();
            }
            void Watch(string name)
            {
                observedMill.Advance(town,180);
                var w=town.Workers[2];
                Check(w.Task==Work.HaulLog && Save(),"load");
                StartValley(saved);
                w=town.Workers[2];
                Check(w.Task==Work.HaulLog && w.LoadCount==observedMill.Load,"restore cart");
                observedMill.Advance(town,185);
                world.Turn(2-world.Bearing,true);
                FrameWorkshop(w.FootX,w.FootZ,2.1f);
                world.Pan(Vector2.up*(Screen.height*.13f));
                world.Refresh(0,true);
                Shot(name);
            }
            void Finish(string name)
            {
                observedMill.Advance(town,MillShift.Window);
                Debug.Log(name+" "+observedMill);
                world.Refresh(0,true);
                SelectSite(town.Sites.Count-1,true);
                PressOrder(MapCommand.TraceWork);
                Check(panel==Panel.Supplies && chainKind==Kind.Sawmill,"trace planks");
                Shot(name);
            }
            switch(step)
            {
                case 4:
                    var meadow=Town.RiverMeadow(9,Difficulty.Normal,true);
                    meadow.PrepareMillQueue();
                    StartValley(null,meadow);
                    Check(Save(),"common checkpoint");
                    millStart=JsonUtility.ToJson(saved);
                    Restart();
                    Watch("Hand");
                    break;
                case 5:
                    Finish("Foot");
                    grassMill=observedMill;
                    Check(grassMill.Load==1 && grassMill.Boards>0,"baseline");
                    break;
                case 6:
                    Restart();
                    FrameWorkshop(-7.5f,9,6.6f);
                    RoadMode();
                    RoadPoint(new Vector2Int(-12,8));
                    RoadPoint(new Vector2Int(-3,8));
                    Check(roadPlan!=null && roadPlan.Issue==null && roadPlan.Cells.Count==10,"gate preview");
                    Shot("Preview");
                    break;
                case 7:
                    GuestAction("Lay road");
                    Check(town.Road(-7,9),"confirm road");
                    Watch("Track");
                    break;
                case 8:
                    Finish("Marked");
                    Check(grassMill.SameRoute(observedMill),"road changed timing");
                    break;
                case 9:
                    Restart();
                    town.Knowledge[(int)Study.Handcarts]=true;
                    Watch("Cart");
                    break;
                case 10:
                    Finish("CartShift");
                    Check(observedMill.Load==2 && observedMill.LoadedWalk==grassMill.LoadedWalk &&
                        observedMill.LogsDelivered>grassMill.LogsDelivered && observedMill.Boards>grassMill.Boards,"cart output");
                    break;
                case 11:
                    Restart();
                    town.Workers[0].Practice[(int)Gear.Axe]=Worker.Trained;
                    Finish("Trained");
                    Check(observedMill.Cutting>0 && observedMill.Cutting<grassMill.Cutting &&
                        observedMill.CutterWalk>0 && observedMill.CutterWalk==grassMill.CutterWalk,"cutter");
                    GuestAction("Logs");
                    break;
                case 12:
                    Restart();
                    town.FillMillStore();
                    Finish("Full");
                    Check(observedMill.Full==MillShift.Window && observedMill.Waiting>0 && observedMill.Pickups==0 && observedMill.Boards==0,"full");
                    break;
                case 13:
                    Map();
                    ShowPost();
                    GuestAction("Visit as "+town.Workers[town.Player].Name);
                    ArriveAtRumour();
                    Check(town.AtPost && town.SpaceFor(Good.Plank)==0,"still full");
                    ShowPost();
                    GuestAction("Ores");
                    Shot("Copper");
                    break;
                case 14:
                    int coins=town.Coins;
                    GuestAction("Sell 2");
                    Check(town.Coins==coins+2 && town.Available(Good.Copper)==0,"sold copper");
                    StartValley(saved);
                    Check(town.SpaceFor(Good.Plank)==20 && town.Coins==coins+2,"freed slot");
                    ExecuteMap(MapCommand.Role,0);
                    Check(!Personal,"back to village");
                    int backlog=observedMill.Waiting;
                    observedMill=new MillShift();
                    observedMill.Advance(town,900);
                    Check(observedMill.Waiting<backlog && observedMill.Full==0 && observedMill.Boards>0 && observedMill.Sawing>0,"resume");
                    Debug.Log("Released "+observedMill);
                    SelectSite(town.Sites.Count-1,true);
                    PressOrder(MapCommand.TraceWork);
                    Shot("Released");
                    millStart=null;
                    break;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
