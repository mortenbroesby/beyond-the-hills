#if VALLEY_PROOF
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        // Probe the last repaint in screen coordinates. The toolbar still owns
        // taps, but the centre of the former planning row belongs to the map.
        void CheckVillageMapInput()
        {
            Vector2 Point(float aboveBottom) =>
                new Vector2(hudOrigin.x+W*.5f*scale,Screen.height-hudOrigin.y-(H-aboveBottom)*scale);
            if(!OverInterface(Point(46)) || OverInterface(Point(129)))
                throw new Exception("Village toolbar or map input blocked at frame "+frame);
        }

        ProofAction CheckShortcut(int step)
        {
            if(step<=19) return CheckSupplyTrace(step);
            void Book()
            {
                ExecuteMap(MapCommand.Build,0);
                PressPower("Transport");
                ChoosePlan(0);
                if(tool!=Tool.Bridge || panel!=Panel.Map) throw new Exception("Open bridge tool");
            }
            void Point(int row)
            {
                int x=town.RiverX(row);
                world.Focus(x,row);
                Pick(world.View.WorldToScreenPoint(world.Ground(x,row)));
                world.Refresh(0);
                RefreshScreen();
                if(target?.y!=row || town.BridgeIssue(row)!=null) throw new Exception("Bridge point "+town.BridgeIssue(row));
            }
            void Wait(Func<bool> done)
            {
                paused=false;
                for(int i=0;i<2000 && !done();i++) town.Tick(.05f);
                if(!done()) throw new Exception($"Missing delivery stage {step} {town.Shortcut.Actual}");
                paused=true;
                world.Refresh(0);
            }
            switch(step)
            {
                case 20:
                    Back();
                    int wood=town.Available(Good.Plank),steward=town.Steward,pace=speed;
                    Book();
                    GuestAction("Cancel");
                    if(!Personal || speed!=pace || town.HasTarget || town.Steward!=steward || !town.Planning ||
                        (world.Centre-world.Feet(town.Workers[town.Controlled])-Headroom).sqrMagnitude>.001f ||
                        town.Available(Good.Plank)!=wood || tool!=Tool.Inspect)
                        throw new Exception("Cancel as Runa");
                    world.Refresh(0);
                    RefreshScreen();
                    Shot("StillRuna");
                    break;
                case 21:
                    ExecuteMap(MapCommand.Role,0);
                    if(Personal || !town.Planning) throw new Exception("Keep the mayor");
                    Book();
                    Back();
                    if(tool!=Tool.Inspect || town.BridgeBuilder!=null) throw new Exception("Back from bridge");
                    break;
                case 22:
                    // Same two banks and quarry as BridgeWalkChecks, with ordinary demand.
                    var valley=Town.NewValley(7,Valley.Meadow,Difficulty.Easy);
                    valley.DayTick=Town.DaySeconds*20/4;
                    valley.SetPlanning(false);
                    valley.ReleaseControl();
                    Array.Fill(valley.Discovered,-1);
                    valley.SetStock(Good.Plank,8);
                    valley.SetStock(Good.Stone,0);
                    valley.Bridges.Clear();
                    valley.Mode=Difficulty.Normal;
                    valley.Bridges.Add(-9);
                    valley.RegisterSite(new Site {Kind=Kind.Quarry,X=14,Z=8,Facing=1,Complete=true});
                    StartValley(null,valley);
                    Wait(()=>town.Sites[1].LastDelivery.Ticks>0);
                    Book();
                    Point(6);
                    if(proposedTrip.Forecast<=0 || proposedTrip.Before.Units!=2) throw new Exception("Missing forecast");
                    toast="";
                    Shot("Proposed");
                    break;
                case 23:
                    Point(-12);
                    if(proposedTrip.Forecast!=0) throw new Exception("Stale forecast");
                    GuestAction("Cancel");
                    if(town.Available(Good.Plank)!=8 || town.Shortcut.Forecast!=0 || town.Bridges.Count!=1 ||
                        town.BridgeBuilder!=null || tool!=Tool.Inspect) throw new Exception("Spent on cancel");
                    break;
                case 24:
                    Book();
                    Point(6);
                    GuestAction("Build bridge");
                    if(town.Available(Good.Plank)!=7 || town.Bridges.Count!=1 || !Save()) throw new Exception("Bridge order");
                    StartValley(saved);
                    Wait(()=>town.Bridges.Count==2);
                    if(town.Shortcut.Actual!=0) throw new Exception("Early result");
                    Book();
                    Shot("Waiting");
                    break;
                case 25:
                    GuestAction("Cancel");
                    Wait(()=>town.Workers.Exists(w=>w.CarryingTrip.From==town.Sites[1].Number &&
                        w.CarryingTrip.Revision==town.MapRevision && w.Cursor>1));
                    if(!Save()) throw new Exception("Save loaded return");
                    StartValley(saved);
                    Wait(()=>town.Shortcut.Actual>0);
                    var trial=town.Shortcut;
                    if(!trial.Crossed || trial.Actual!=trial.Forecast || trial.Actual>=trial.Before.Ticks)
                        throw new Exception("Mismatched trip "+TripResult(trial));
                    Debug.Log($"Shortcut {LoadName(trial.Before)} {trial.Before.Ticks} → {trial.Actual} ticks");
                    Book();
                    world.Focus(town.RiverX(6),6);
                    world.Refresh(0);
                    toast="";
                    Shot("Measured");
                    break;
                case 26:
                    GuestAction("Cancel");
                    if(town.Available(Good.Plank)!=7 || town.Shortcut.Actual==0 || tool!=Tool.Inspect)
                        throw new Exception("Lost result");
                    return ProofAction.Finish;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckRiver(int step)
        {
            void Aim(int x,int z,float size)
            {
                world.Focus(x,z);
                world.Size=zoom=size;
                world.Refresh(.1f);
                RefreshScreen();
            }
            switch(step)
            {
                case 1:
                    StartValley(null,Town.InhabitedVillage(9,Difficulty.Normal,false));
                    town.SetStock(Good.Plank,8);
                    Aim(4,1,narrow ? 14 : 11);
                    Shot("Reach"); break;
                case 2:
                    BridgeMode();
                    if(target?.y!=6) throw new Exception("New river span "+target);
                    Shot("BridgeSite"); break;
                case 3:
                    GuestAction("Build bridge");
                    for(int i=0;i<1800 && !town.Bridges.Contains(6);i++) town.Tick(.05f);
                    if(!town.Bridges.Contains(6)) throw new Exception("Bridge not built");
                    Aim(12,6,narrow ? 9 : 5);
                    var river=world.transform.Find("Meadow and stream").GetComponent<MeshFilter>().sharedMesh;
                    if(!Array.Exists(river.vertices,p=>p.x==11 && p.z==-6 && p.y<-.65f))
                        throw new Exception("River must sit below the landings");
                    var deck=world.transform.Find("Bridge/Timber crossing");
                    if(!deck || deck.GetComponent<MeshRenderer>().bounds.min.y>-.28f)
                        throw new Exception("Bridge piers miss the water");
                    world.VerifyMillStyles();
                    Shot("Crossing"); break;
                case 4:
                    if(!Save()) throw new Exception("Save river crossing");
                    StartValley(saved);
                    if(!town.Bridges.Contains(6)) throw new Exception("Lost crossing");
                    Aim(9,1,narrow ? 9 : 6); Shot("Bend"); break;
                case 5:
                    StartValley(null,Town.NewJourney(9));
                    Aim(1,0,9); Shot("Runa"); break;
                case 6:
                    // Expose the course only for the survey, after the natural opening.
                    Array.Fill(town.Discovered,-1);
                    town.DiscoveryRevision++;
                    world.CheckSplines();
                    Aim(17,9,20); Shot("Course"); break;
                case 7:
                    Aim(12,10,8); Shot("Pool"); break;
                case 8:
                    world.Turn(1,true);
                    Aim(28,13,12); Shot("Narrows"); break;
                case 9:
                    int edge=town.MapMaxCoord;
                    int inlet=0;
                    while(inlet<edge && !town.Water(edge,inlet)) inlet++;
                    if(inlet==edge) throw new Exception("Missing eastern river");
                    Aim(edge-4,inlet,10); world.CheckSplines(); Shot("East"); break;
                case 10:
                    Aim(town.RiverX(town.MapMaxCoord),town.MapMaxCoord-4,10); world.CheckSplines(); Shot("North"); break;
                case 11:
                    Aim(town.RiverX(-town.MapRadius),4-town.MapRadius,10); world.CheckSplines(); Shot("Outlet"); break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckSplines(int step)
        {
            if(step==1) return ProofAction.Hold; // Let the player settle on its requested resolution.
            if(step==6) return ProofAction.Finish;
            if(step==5)
            {
                world.Size=zoom=8;
                world.Focus(town.RiverX(21),21);
                world.Refresh(0);
                world.CheckSplines();
                Shot("RiverBend");
                return ProofAction.Hold;
            }
            bool openWater=step==2;
            difficulty=openWater ? Difficulty.Normal : Difficulty.Easy;
            chosenValley=Valley.Meadow;
            BeginVillageProof();
            int z=town.CrossingZ,x=town.RiverX(z);
            Array.Fill(town.Discovered,-1);
            town.DiscoveryRevision++;
            if(town.BuildRoad(x-3,z,x+3,z)==openWater) throw new Exception("Crossing road access");
            if(step==4 && (!town.BuildRoad(0,1,3,3) || !town.BuildRoad(1,1,1,4)))
                throw new Exception("Road bend and branch");
            world.Size=zoom=4;
            if(step==4) world.Focus(1,2);
            else world.Focus(x,z);
            world.Refresh(0);
            world.CheckSplines();
            Shot(openWater ? "OpenWater" : step==3 ? "BridgeRoad" : "Footpaths");
            return ProofAction.Hold;
        }

        ProofAction CheckVillageAndRoads()
        {
            switch(frame)
            {
                case 334:
                    ClearScene();
                    saved=null;
                    EnterValley();
                    if(panel!=Panel.Landscapes || playing) throw new Exception("Fresh journey");
                    GuestAction("River Meadow");
                    if(difficulty!=Difficulty.Normal) throw new Exception("Default difficulty");
                    Shot("ValleySetup");
                    return ProofAction.Hold;
                case 335:
                    Back();
                    if(panel!=Panel.Landscapes || playing) throw new Exception("Setup back");
                    Back();
                    if(panel!=Panel.Title || playing) throw new Exception("Landscapes back");
                    difficulty=Difficulty.Easy;
                    BeginVillageProof();
                    Advance(40);
                    if(Personal || town.Steward!=-1 || town.Sites.Count!=1 || town.Planning) throw new Exception("Manual opening");
                    Shot("VillagePlan");
                    return ProofAction.Hold;
                case 336:
                    CheckVillageMapInput();
                    if(!Save()) throw new Exception("Village checkpoint");
                    ClearScene();
                    EnterValley();
                    if(Personal || town.Steward!=-1 || panel!=Panel.Map) throw new Exception("Restore village");
                    if(!town.Place(Kind.Cottage,-5,0)) throw new Exception("Show construction");
                    town.Suspend(1);
                    Advance(.1f);
                    Shot("VillagePaused");
                    return ProofAction.Hold;
                case 337:
                    CheckVillageMapInput();
                    SelectSite(1,true);
                    if(site!=1 || !town.Sites[1].Suspended) throw new Exception("Inspection changed work");
                    Deselect();
                    follow=town.Player;
                    PlayAs();
                    if(!Personal || town.Steward!=-1 || site!=-1 || follow!=-1)
                        throw new Exception("Focus changed the planner");
                    if(!town.SetPlanning(true) || town.Steward!=1 || !Personal || !town.Sites[1].Suspended || !Save())
                        throw new Exception("Appoint mayor during personal play");
                    StartValley(saved);
                    if(!town.Planning || !town.SetPlanning(false) || town.Steward!=-1 || !Personal || !town.Sites[1].Suspended)
                        throw new Exception("Take charge after restore");
                    StartGuidedProof();
                    if(!Personal || !town.GuidingHero || town.Steward!=1) throw new Exception("Resident opening");
                    Shot("ResidentGuide");
                    return ProofAction.Hold;
                case 338:
                    SuggestPlot();
                    var retained=gardenCell;
                    Magnify(.1f);
                    if(!Personal || !retained.HasValue || gardenCell!=retained) throw new Exception("Lost the preview");
                    Choose(PlotKind.Walk);
                    FocusResident();
                    if(!town.SetFocus(ResidentFocus.Gather)) throw new Exception("Runa gathering");
                    Advance(1);
                    Shot("ResidentWork");
                    return ProofAction.Hold;
                case 339:
                    Magnify(.1f);
                    if(!Personal || !town.Planning || !town.Independent || !town.HasTarget) throw new Exception("Lost gathering");
                    town.CarryOn();
                    Advance(60);
                    if(!town.DeliveredGrain || town.Sites.Count<2) throw new Exception("Garden while building");
                    SelectWorker(town.Steward);
                    if(!Personal || !town.Planning || town.TakeControl(town.Steward) || !town.GuidingHero || !Save())
                        throw new Exception("Inspect steward");
                    RequestVillage();
                    Debug.Log("VALLEY village opening, manual planning, inspection, restore and garden passed");
                    return ProofAction.Hold;
                case 340:
                    BeginVillageProof(true);
                    town.SetStock(Good.Stone,0);
                    PlaceMode(Kind.Windmill);
                    target=new Vector2Int(-5,0);
                    Shot("VillageCost");
                    return ProofAction.Hold;
                case 341:
                    Back();
                    if(tool!=Tool.Inspect || target.HasValue || town.Sites.Count!=1 || town.Available(Good.Stone)!=0)
                        throw new Exception("Preview committed a site or changed stock");
                    Debug.Log("VALLEY material preview cancellation passed");
                    return ProofAction.Hold;
                case 342:
                    OpenAtlas();
                    if(town.Destination!=-1 || town.Known(-17,5)) throw new Exception("Preview revealed ridge");
                    Shot("AdventureMap");
                    return ProofAction.Hold;
                case 343:
                    if(!town.SendHero(town.Workers.FindIndex(town.Eligible),0)) throw new Exception("Free scouting");
                    paused=true;
                    for(int turn=0;turn<4;turn++) TurnView(1);
                    Advance(60);
                    if(town.Known(-17,5)) throw new Exception("Paused exploration");
                    paused=false;
                    for(int i=0;i<500 && !town.FindInTransit;i++) Advance(.05f);
                    if(!town.FindInTransit || town.Available(Good.Stone)!=0) throw new Exception("Stone custody");
                    toast="";
                    Shot("SlateRidge");
                    return ProofAction.Hold;
                case 344:
                    Advance(30);
                    if(town.Available(Good.Stone)!=1 || town.Hero!=null) throw new Exception("Stone delivery");
                    Deselect();
                    follow=town.Player;
                    PlayAs();
                    if(!Personal) throw new Exception("Return from adventure");
                    Debug.Log("VALLEY hero-first opening, pause and delivery passed");
                    return ProofAction.Hold;
                case 345:
                    BeginWorkshopProof(true);
                    if(!town.Place(Kind.Woodcutter,3,0)) throw new Exception("Road test workshop");
                    world.Size=zoom=5.5f;
                    world.Focus(2.5f,1);
                    RoadMode();
                    RoadPoint(new Vector2Int(0,1));
                    RoadPoint(new Vector2Int(3,0));
                    if(target!=new Vector2Int(3,1) || roadPlan.Issue!=null || roadPlan.Cells.Count!=4 ||
                       Mathf.Abs(roadPlan.TripSeconds-1.35f)>.001f || town.Road(2,1)) throw new Exception("Workplace route preview");
                    Advance(.1f);
                    Shot("GateRoad");
                    return ProofAction.Hold;
                case 346:
                    Back();
                    if(roadPlan!=null || roadStart.HasValue || town.Road(2,1)) throw new Exception("Cancelled paving");
                    RoadMode();
                    RoadPoint(new Vector2Int(0,0));
                    RoadPoint(new Vector2Int(3,0));
                    var estimate=roadPlan.TripSeconds;
                    LayRoad();
                    if(roadPlan!=null || town.TravelTime(0,1,3,1)!=estimate || !Save()) throw new Exception("Paved trip");
                    Advance(.2f);
                    Shot("PavedTrip");
                    return ProofAction.Hold;
                case 347:
                    StartValley(saved);
                    RoadMode();
                    RoadPoint(new Vector2Int(3,1));
                    RoadPoint(new Vector2Int(0,1));
                    if(roadPlan.Issue==null || town.RoadEdges(2,1)!=3) throw new Exception("Restored paving overlap");
                    int revision=town.MapRevision;
                    LayRoad();
                    if(revision!=town.MapRevision) throw new Exception("Repeated paving");
                    Shot("RoadOverlap");
                    return ProofAction.Hold;
                case 348:
                    RoadMode();
                    RoadPoint(new Vector2Int(0,1));
                    RoadPoint(new Vector2Int(3,3));
                    if(roadPlan.Issue==null) throw new Exception("Partial overlap accepted");
                    alternateBend=true;
                    RefreshRoad();
                    if(roadPlan.Issue!=null || roadPlan.Cells[1]!=(0,2)) throw new Exception("Other elbow");
                    Shot("RoadBend");
                    return ProofAction.Hold;
                case 349:
                    LayRoad();
                    if(town.RoadEdges(0,1)!=5 || !town.Road(3,3)) throw new Exception("Missing junction");
                    Advance(3);
                    Shot("RoadJunction");
                    Debug.Log("VALLEY gate road, cancellation, restore, overlap and alternate bend passed");
                    return ProofAction.Hold;
            }
            return ProofAction.Advance;
        }
    }
}
#endif
