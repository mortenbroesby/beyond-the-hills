#if VALLEY_PROOF
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        void GardenPress(string name)
        {
            RefreshScreen();
            SubmitButton(hitLayer.Q<ScreenAction>(name) ?? throw new Exception("Missing garden button "+name));
            RefreshScreen();
        }

        ProofAction CheckResidentsAndCrops()
        {
            switch(frame)
            {
                case 300:
                    StartSettlementProof();
                    Village();
                    Deselect();
                    toast="";
                    return ProofAction.Hold;
                case 301: case 302: case 303: case 304:
                case 305: case 306: case 307: case 308:
                    bool crossing=frame>=305;
                    world.Focus(crossing ? 8 : 0,0);
                    zoom=world.Size=crossing ? 3 : 3.9f;
                    world.Turn(1);
                    foreach(var resident in town.Workers)
                    {
                        var skin=PosedMesh(world.transform.Find(resident.Name).Find("Walk"));
                        if(skin.name!=resident.Name || skin.bounds.size.z<.2f || skin.vertexCount>12000)
                            throw new Exception($"Invalid {resident.Name} mesh {skin.name} vertices {skin.vertexCount}, depth {skin.bounds.size.z}");
                    }
                    Shot((crossing ? "BridgeTurn" : "VillageTurn")+(frame%4));
                    return ProofAction.Hold;
                case 309:
                    StartSettlementProof();
                    world.Turn(2);
                    Shot("ReverseGate");
                    return ProofAction.Hold;
                case 310:
                    Debug.Log("VALLEY solid hall depth, Marta eight directions and rotating timber passed");
                    return ProofAction.Hold;
                case 311: case 312: case 313: case 314:
                    StartSettlementProof();
                    world.Turn(frame-311);
                    var patch=town.Finds[0];
                    world.Focus(patch.X,patch.Z);
                    Pick(world.View.WorldToScreenPoint(world.Ground(patch.X,patch.Z)));
                    if(gardenTool!=PlotKind.Gather || !gardenCell.HasValue || town.HasTarget || orders)
                        throw new Exception("Selecting seeds must preview without walking or gathering");
                    ConfirmSpot();
                    Advance(8);
                    if(!town.FoundSeeds || !WalkingMode) throw new Exception("Direct gather");
                    int supply=town.GrainSeeds;
                    SuggestPlot();
                    ConfirmSpot();
                    Steer(Vector2.right*36);
                    Advance(.1f);
                    if(town.HasTarget || town.GrainSeeds!=supply || town.Plots.Count!=0 ||
                        fieldResult.Length!=0 || world.HarvestReach!=0)
                        throw new Exception("Steering should cancel planting without spending");
                    SuggestPlot();
                    ConfirmSpot();
                    Advance(33);
                    var grain=town.Plots.Find(p=>p.Kind==PlotKind.Plant && p.Ripe);
                    if(grain==null || town.GrainSeeds!=supply-1) throw new Exception("Direct sow");
                    Pick(world.View.WorldToScreenPoint(world.Ground(Town.FineCentre(grain.GX),Town.FineCentre(grain.GZ))));
                    if(gardenTool!=PlotKind.Harvest || town.HasTarget) throw new Exception("Select ripe grain");
                    ConfirmSpot();
                    Advance(12);
                    if(!town.DeliveredGrain || orders || town.Tutorial!=Lesson.Off) throw new Exception("Direct delivery");
                    Debug.Log("VALLEY direct selection, interruption and harvest passed at bearing "+(frame-311));
                    return ProofAction.Hold;
                case 315:
                    StartSettlementProof();
                    world.Focus(0,0);
                    zoom=world.Size=2.8f;
                    Shot("PersonalGate0");
                    return ProofAction.Hold;
                case 316: case 317: case 318: case 319:
                    world.Turn(1);
                    if(town.Controlled!=0 || town.HasTarget || world.Centre!=Vector2.zero)
                        throw new Exception("Gate turn changed personal state");
                    Shot("PersonalGate"+(frame-315));
                    return ProofAction.Hold;
                case 699:
                    StartValley(null,Town.NewValley(0,Valley.Meadow,Difficulty.Easy));
                    if(!town.GuidingHero) throw new Exception("Runa garden");
                    Choose(PlotKind.Plant);
                    choosingCrop=true;
                    world.Focus(3,3);
                    zoom=world.Size=narrow ? 3.2f : 2.4f;
                    return ProofAction.Hold;
                case 700:
                    Shot("SeedChoices");
                    return ProofAction.Hold;
                case 701:
                    foreach(var root in new[]{Crop.Carrot,Crop.Potato})
                    {
                        GardenPress(root+" "+GrowSeconds(root)+"s");
                        if(seed!=root) throw new Exception("Garden root selection "+root);
                        Choose(PlotKind.Plant);
                        choosingCrop=true;
                    }
                    GardenPress("Turnip "+GrowSeconds(Crop.Turnip)+"s");
                    GardenPress("Hoe row");
                    Pick(world.View.WorldToScreenPoint(world.Ground(Town.FineCentre(6),Town.FineCentre(6))));
                    if(gardenCell!=new Vector2Int(6,6) || town.HasTarget) throw new Exception("Hoe preview");
                    GardenPress("Hoe 3 squares");
                    Advance(10);
                    if(town.Plots.Count!=3 || town.MixedSeeds!=3 || gardenTool!=PlotKind.Plant ||
                        gardenCell!=new Vector2Int(6,6)) throw new Exception("Prepared soil");
                    world.Focus(3,3);
                    zoom=world.Size=narrow ? 3.2f : 2.4f;
                    Shot("PreparedRow");
                    return ProofAction.Hold;
                case 702:
                    GardenPress("Sow 3");
                    for(int i=0;i<200 && town.MixedSeeds==3;i++) town.Tick(.05f);
                    if(!town.HasTarget || town.MixedSeeds!=2 || !Save()) throw new Exception("Save short row");
                    StartValley(saved);
                    Advance(22);
                    if(town.MixedSeeds!=0 || !town.Plots.TrueForAll(p=>p.Crop==Crop.Turnip && p.Ripe))
                        throw new Exception("Resume short row");
                    Choose(PlotKind.Walk);
                    RefreshScreen();
                    if(hitLayer.Q<ScreenAction>("Harvest")!=null || hitLayer.Q<ScreenAction>("View crop")!=null ||
                        town.HasTarget || town.Independent) throw new Exception("Ripe beds should be quiet");
                    PreviewCrop(town.Plots[0]);
                    zoom=world.Size=narrow ? 2.4f : 1.8f;
                    toast="";
                    Shot("TurnipRow");
                    return ProofAction.Hold;
                case 703:
                    ConfirmSpot();
                    for(int i=0;i<200 && town.HasTarget;i++) town.Tick(.05f);
                    if(town.Roots!=0 || town.Workers[town.Controlled].Produce!=Crop.Turnip || !Save())
                        throw new Exception("Save produce");
                    StartValley(saved);
                    Advance(12);
                    if(town.Roots!=1 || town.MixedSeeds!=1) throw new Exception("Return produce");
                    Choose(PlotKind.Walk);
                    GuestAction("Choose work");
                    GuestAction("Auto harvest");
                    if(!town.Independent || town.Focus!=ResidentFocus.Harvest) throw new Exception("Harvest focus");
                    return ProofAction.Hold;
                case 704:
                    Advance(55);
                    if(town.Roots!=3 || town.MixedSeeds!=3 || town.Plots.Count!=0)
                        throw new Exception("Finish row by focus");
                    town.Hold();
                    ChooseCrop(Crop.Wheat);
                    GardenPress("Plant");
                    if(!WalkingMode || gardenCell.HasValue || !town.HasTarget) throw new Exception("Single plant command");
                    Advance(10);
                    if(town.Plots.Count!=1 || town.GrainSeeds!=3) throw new Exception("Single plant arrival");
                    Debug.Log("VALLEY crop buttons, short row, restore, hand and focus deliveries passed");
                    return ProofAction.Hold;
                case 705:
                    return ProofAction.Finish;
                case 320:
                    StartSettlementProof();
                    SuggestPlot();
                    SeedChoice(PlotKind.Sapling);
                    if(!gardenCell.HasValue || town.HasTarget || town.FirSeeds!=3 || town.GrainSeeds!=4)
                        throw new Exception("Seed switch spent supplies");
                    SeedChoice(PlotKind.Plant);
                    var planted=gardenCell.Value;
                    ConfirmSpot(next:true);
                    Advance(6);
                    if(town.Plots.Count!=1 || town.GrainSeeds!=3) throw new Exception("First bed");
                    if(!gardenCell.HasValue) throw new Exception("Requested next bed was not previewed");
                    var nextBed=gardenCell.Value;
                    if(Mathf.Abs(nextBed.x-planted.x)+Mathf.Abs(nextBed.y-planted.y)!=1 ||
                       town.HasTarget || town.GrainSeeds!=3 || spotIssue!=null)
                        throw new Exception("Expected a free adjacent preview after planting "+planted+" got "+nextBed);
                    return ProofAction.Hold;
                case 321:
                    zoom=world.Size=1.6f;
                    Shot("FieldNext");
                    return ProofAction.Hold;
                case 322:
                    ConfirmSpot();
                    Advance(4);
                    if(town.Plots.Count!=2 || town.GrainSeeds!=2) throw new Exception("Two crops");
                    var shoot=world.transform.Find("Plant/Wheat").GetComponent<MeshFilter>();
                    if(shoot.sharedMesh.name!="Wheat shoots") throw new Exception("Missing shoot");
                    world.CelebrateHarvest();
                    world.Refresh(.22f);
                    if(world.HarvestReach<.8f) throw new Exception("Missing work gesture");
                    Shot("FieldShoot");
                    return ProofAction.Hold;
                case 323:
                    world.Refresh(0,true);
                    if(world.HarvestReach!=0) throw new Exception("Reduced motion at bed");
                    Advance(8);
                    PreviewCrop(town.Plots[0]);
                    ConfirmSpot();
                    if(town.HasTarget || spotIssue==null ||
                       world.transform.Find("Plant/Wheat").GetComponent<MeshFilter>().sharedMesh.name!="Wheat stems")
                        throw new Exception("Immature grain must be visible and protected");
                    Shot("FieldGrowth");
                    return ProofAction.Hold;
                case 324:
                    Advance(24);
                    var ripeMesh=world.transform.Find("Plant/Wheat").GetComponent<MeshFilter>().sharedMesh;
                    if(spotIssue!=null || ripeMesh.name!="Golden wheat" || ripeMesh.bounds.size.z<.1f)
                        throw new Exception("Missing golden ears");
                    Shot("FieldRipe");
                    return ProofAction.Hold;
                case 325: case 326: case 327: case 328:
                    var heldCell=gardenCell;
                    var heldZoom=world.Size;
                    var wheat=world.transform.Find("Plant/Wheat");
                    var fieldRotation=wheat.rotation;
                    if(!CanTurnMap) throw new Exception("No turn keys during crop inspection");
                    TurnView(1);
                    if(wheat.rotation!=fieldRotation || gardenCell!=heldCell || !gardenCell.HasValue ||
                       world.Size!=heldZoom || town.HasTarget)
                        throw new Exception("Camera moved wheat, lost target or ordered work");
                    Choose(PlotKind.Walk);
                    var hallSurface=world.transform.Find("Hall/Timber hall").GetComponent<MeshRenderer>().sharedMaterial;
                    if(hallSurface.GetVector("_FieldSpot").w!=0) throw new Exception("Stale field cutaway");
                    var ears=wheat.GetComponent<MeshRenderer>().bounds;
                    Pick(world.View.WorldToScreenPoint(ears.center+Vector3.up*ears.extents.y*.9f));
                    if(hallSurface.GetVector("_FieldSpot").w!=1 || gardenCell!=heldCell ||
                        gardenTool!=PlotKind.Harvest || town.HasTarget)
                        throw new Exception("Ear pick missed at bearing "+(frame-325));
                    Shot("FieldTurn"+(frame-325));
                    return ProofAction.Hold;
                case 329:
                    var farmer=town.Workers[town.Controlled];
                    int packBefore=farmer.FreshGrain;
                    PreviewCrop(town.Plots[0]);
                    ConfirmSpot(true);
                    Advance(6);
                    if(farmer.FreshGrain!=packBefore+1 || town.Plots.Count!=1 || town.GrainSeeds!=2)
                        throw new Exception("Harvest to pack");
                    choosingWork=true;
                    Shot("WorkFocus");
                    return ProofAction.Hold;
                case 330:
                    choosingWork=false;
                    var picker=town.Workers[town.Controlled];
                    var previousSlots=(PackSlot[])picker.Slots.Clone();
                    if(!picker.Add(Good.Grain,picker.Room(Good.Grain))) throw new Exception("Fill backpack");
                    PreviewCrop(town.Plots[0]);
                    ConfirmSpot(true);
                    if(town.HasTarget || town.Plots.Count!=1) throw new Exception("Full pack accepted");
                    picker.Slots=previousSlots;
                    PreviewCrop(town.Plots[0]);
                    ConfirmSpot();
                    for(int tick=0;tick<150 && town.HasTarget;tick++) Advance(.05f);
                    if(!picker.PersonalGrain) throw new Exception("No sheaf on the journey");
                    world.VerifyTimber(Good.Grain,town.Controlled);
                    Shot("FieldLoad");
                    return ProofAction.Hold;
                case 331:
                    Advance(8);
                    if(!town.DeliveredGrain || town.GrainSeeds!=3 || town.Plots.Count!=0 || orders)
                        throw new Exception("Delivery seed");
                    GiveGrain();
                    if(town.GrainSeeds!=4 || town.Workers[town.Controlled].FreshGrain!=0)
                        throw new Exception("Fresh grain handoff");
                    GiveGrain();
                    if(town.GrainSeeds!=4) throw new Exception("Duplicate credit");
                    town.GrainSeeds=0;
                    SuggestPlot();
                    ConfirmSpot();
                    if(town.HasTarget || town.GrainSeeds!=0) throw new Exception("Sowing without seeds");
                    Debug.Log("VALLEY paired crops, stages, reduced motion, pack and delivery passed");
                    return ProofAction.Hold;
                case 332:
                    StartSettlementProof();
                    var returner=town.Workers[town.Controlled];
                    if(!returner.Add(Good.Grain,1,true)) throw new Exception("Pack a sheaf");
                    town.MoveTo(2,3);
                    Advance(6);
                    GiveGrain();
                    if(returner.FreshGrain!=1 || town.AtHall) throw new Exception("Remote gift");
                    BringGrainHome();
                    Advance(6);
                    if(!town.AtHall || town.GrainSeeds!=4 || returner.FreshGrain!=1)
                        throw new Exception("Walking must never give away grain");
                    Shot("FieldOffer");
                    return ProofAction.Hold;
                case 333:
                    GiveGrain();
                    if(town.GrainSeeds!=5 || fieldResult!=GrainReceipt || !town.DeliveredGrain) throw new Exception("No seed returned");
                    Shot("FieldReward");
                    return ProofAction.Hold;
            }
            return ProofAction.Advance;
        }
    }
}
#endif
