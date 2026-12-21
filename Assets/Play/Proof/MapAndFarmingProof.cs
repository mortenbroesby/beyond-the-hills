#if UNITY_STANDALONE_OSX && !VALLEY_PROFILE
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        ProofAction CheckMapAndFarming()
        {
            switch(frame)
            {
                case 74: Shot("Road"); break;
                case 76:
                    if(!town.Bridges.Contains(0)) { town.Bridges.Add(0); town.MapRevision++; }
                    if(town.Known(18,-6) || town.CanPlace(Kind.Farm,18,-6)) throw new Exception("Unexplored farm");
                    town.TakeControl(0);
                    Advance(25);
                    if(town.MoveTo(18,-6)!="") throw new Exception("Scout east");
                    int steps=0;
                    while(town.Workers[0].X<7.9f && steps++<500) Advance(.05f);
                    if(steps>=500) throw new Exception("Missing crossing");
                    world.Focus(8,0); world.Size=zoom=narrow?3.7f:2.4f;
                    toast="";
                    Shot("BridgeWalk");
                    break;
                case 77:
                    Advance(25);
                    if(!town.Known(18,-6) || !Save() || !saved.Town.Known(18,-6) || saved.Town.Known(-17,10))
                        throw new Exception("Discovery checkpoint");
                    world.VerifyDiscovery();
                    town.MoveTo(-17,11);
                    Advance(38);
                    town.ReleaseControl();
                    if(!town.Place(Kind.Farm,18,-6) || !town.Place(Kind.Woodcutter,-17,10)) throw new Exception("expansion");
                    Advance(160);
                    zoom=21; world.Focus(0,0); toast="";
                    break;
                case 88: Shot("Valley"); break;
                case 89:
                    world.Focus(8,0); world.Size=zoom=narrow?4.1f:2.6f;
                    Shot("Crossing"); break;
                case 90:
                    if(!town.Sites[7].Complete || !town.Sites[8].Complete) throw new Exception("distant delivery");
                    StartSettlementProof(); Village(); Open(Panel.People);
                    Shot("People"); break;
                case 91:
                    Map(); zoom=narrow?5.8f:2.55f; world.Size=zoom; world.Focus(-.6f,1.55f);
                    break;
                case 92:
                    world.VerifyGrove();
                    world.Focus(-.41f,.30f);
                    world.Size=zoom=3.55f;
                    Shot("HallGrove");
                    break;
                case 93:
                    world.Focus(-.6f,1.55f);
                    world.Size=zoom=narrow?5.8f:2.55f;
                    Shot("Folk"); break;
                case 94:
                    StartSettlementProof();
                    TakeCharge(false);
                    world.Focus(2,3);
                    var beforeSelection=world.Centre;
                    speed=6;
                    SelectWorker(0);
                    PlayAs();
                    if(town.Controlled!=0 || world.Centre!=beforeSelection || speed!=1)
                        throw new Exception("Resident takeover jumped or retained fast forward");
                    Advance(0,.016f);
                    var goal=world.Feet(town.Workers[0])+Headroom;
                    if(Vector2.Distance(world.Centre,goal)>=Vector2.Distance(beforeSelection,goal) ||
                        (!reduced && world.Centre==goal)) throw new Exception("Resident camera easing");
                    gardenTool=PlotKind.Walk;
                    Pick(world.View.WorldToScreenPoint(world.Ground(2,3)));
                    Magnify(.1f);
                    if(!WalkingMode || !town.HasTarget || town.Controlled!=0) throw new Exception("Zoom cancelled walking");
                    world.Size=zoom;
                    Advance(6);
                    if(town.Workers[0].X!=2 || town.Workers[0].Z!=3) throw new Exception("walk");
                    break;
                case 95:
                    var pilot=town.Workers[town.Controlled];
                    Pick(world.View.WorldToScreenPoint(world.Ground(6,1)));
                    if(!town.HasTarget || !WalkingMode || world.Size!=24) throw new Exception("Wide tap to walk");
                    Steer(Vector2.right*36);
                    Advance(.5f);
                    if(town.HasTarget || pilot.X<=2.6f || pilot.Z<=3.6f) throw new Exception("stick right");
                    Steer(Vector2.left*36);
                    Advance(.5f);
                    if(Mathf.Abs(pilot.X-2)+Mathf.Abs(pilot.Z-3)>.001f) throw new Exception("stick left");
                    break;
                case 96:
                    // The touch stick uses GUI coordinates, positive down.
                    var walker=town.Workers[town.Controlled];
                    var known=(int[])town.Discovered.Clone();
                    var orbitCentre=world.Centre;
                    var originalView=world.View.transform.rotation;
                    float initialSize=world.Size;
                    for(int turn=0;turn<4;turn++)
                    {
                        world.Turn(1);
                        if(!System.Linq.Enumerable.SequenceEqual(known,town.Discovered) || town.HasTarget ||
                            walker.Task!=Work.Manual) throw new Exception("Turn changed exploration or work");
                        var camera=world.View;
                        var forward=camera.transform.forward;
                        var target=orbitCentre+new Vector2(.42f,-.21f);
                        var projected=camera.WorldToScreenPoint(world.Ground(target.x,target.y));
                        Steer(new Vector2(0,-36));
                        if(Vector2.Distance(world.GroundAt(projected),target)>.002f ||
                            world.Centre!=orbitCentre || world.Size!=initialSize || walker!=town.Workers[town.Controlled] ||
                            Mathf.Abs(forward.y+1/Mathf.Sqrt(3))>.0001f || Mathf.Abs(camera.transform.right.y)>.0001f ||
                            Mathf.Abs(Mathf.Abs(forward.x)-Mathf.Abs(forward.z))>.0001f ||
                            Vector2.Dot(stickInput,new Vector2(forward.x,-forward.z).normalized)<.999f)
                            throw new Exception("Camera or steering at turn "+turn);
                    }
                    if(world.View.transform.rotation!=originalView) throw new Exception("Orbit did not close");
                    Steer(new Vector2(0,-36));
                    Advance(.5f);
                    if(walker.X<=2.6f || walker.Z>=2.4f) throw new Exception("stick up");
                    Steer(new Vector2(0,36));
                    Advance(.5f);
                    float stopped=walker.X;
                    Advance(.25f);
                    if(walker.X!=stopped || Mathf.Abs(walker.X-2)+Mathf.Abs(walker.Z-3)>.001f)
                        throw new Exception("stick down or release");
                    break;
                case 97:
                    Magnify(.01f);
                    if(zoom!=24 || !WalkingMode || town.Controlled!=0) throw new Exception("Zoom out lost control");
                    world.Size=zoom;
                    toast="";
                    if(!Save()) throw new Exception("Wide checkpoint");
                    Shot("PersonalWide");
                    return ProofAction.Hold;
                case 98:
                    StartValley(saved);
                    if(!WalkingMode || zoom!=24 || town.Controlled!=0) throw new Exception("Wide role restore");
                    RequestVillage();
                    world.Focus(town.Workers[0].X,town.Workers[0].Z);
                    Magnify(100);
                    if(Personal || WalkingMode || zoom!=.75f) throw new Exception("Village close zoom changed role");
                    follow=0;
                    PlayAs();
                    if(!WalkingMode) throw new Exception("Explicit character return");
                    Magnify(100);
                    Magnify(4);
                    if(zoom!=.75f || town.Controlled!=0) throw new Exception("Zoom in lost control");
                    zoom=world.Size=PersonalZoom;
                    Back();
                    if(panel!=Panel.Settings || !Personal) throw new Exception("Back released resident");
                    Back();
                    break;
                case 99: toast=""; Shot("Walk"); break;
                case 100: orders=true; Shot("Tools"); break;
                case 101:
                    orders=false;
                    // This footprint stress test needs more than the four starting seeds.
                    town.GrainSeeds=18;
                    for(int k=0;k<36;k++)
                    {
                        gardenTool=k<18 ? PlotKind.Plant : k<30 ? PlotKind.Flowers : PlotKind.Fence;
                        var pos=world.Ground(Town.FineCentre(4+k%6),Town.FineCentre(4+k/6));
                        Pick(world.View.WorldToScreenPoint(pos));
                        ConfirmSpot();
                        Advance(3);
                        if(!town.Plots.Exists(p=>p.GX==4+k%6 && p.GZ==4+k/6))
                            throw new Exception("fine pick "+k);
                    }
                    Advance(32);
                    if(!Save() || saved.Town.Plots.Count!=36) throw new Exception("garden save");
                    StartValley(saved);
                    if(town.Controlled!=0 || !town.Plots[0].Ripe) throw new Exception("garden restore");
                    gardenTool=PlotKind.Harvest;
                    world.Focus(3.35f,2.65f);
                    zoom=narrow ? 5.2f : 2.8f;
                    SelectSpot(new Vector2Int(4,4));
                    toast="";
                    break;
                case 108:
                    Shot("Planting"); break;
                case 110:
                    world.HideGarden();
                    gardenCell=null;
                    zoom=3.98f;
                    world.Focus(1.6f,1.3f);
                    break;
                case 118: Shot("Scale"); break;
                case 120:
                    Pick(world.View.WorldToScreenPoint(world.Ground(Town.FineCentre(4),Town.FineCentre(4))));
                    ConfirmSpot();
                    Advance(10);
                    if(town.Plots.Count!=35 || town.Available(Good.Grain)!=1) throw new Exception("harvest");
                    var selectedTool=gardenTool;
                    Magnify(.1f);
                    if(!Personal || gardenTool!=selectedTool || town.Controlled!=0) throw new Exception("Pullback after harvest");
                    RequestVillage(RoadMode);
                    if(Personal || tool!=Tool.Road || town.Controlled!=0) throw new Exception("Direct road access");
                    Map();
                    break;
                case 122: Shot("PullBack"); break;
                case 123:
                    Debug.Log("VALLEY zoom, 36 plots, save, harvest and direct planning passed");
                    StartSettlementProof();
                    TakeCharge(false);
                    DecorateMode();
                    world.Focus(1.7f,1.3f);
                    break;
            }
            return ProofAction.Advance;
        }
    }
}
#endif
