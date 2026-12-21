#if UNITY_STANDALONE_OSX && !VALLEY_PROFILE
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        ProofAction CheckVillageTrades()
        {
            switch(frame)
            {
                case 510:
                    Open(Panel.Construct);
                    buildOffset=Mathf.Min(BuildLimit,Array.IndexOf(Projects,(Kind?)Kind.Carpenter)/BuildColumns*(CardHeight+CardGap));
                    Shot("TradeBuild");
                    return ProofAction.Hold;
                case 511:
                    Map();
                    town.SetStock(Good.Plank,8);
                    town.SetStock(Good.Stone,3);
                    if(!town.Place(Kind.Carpenter,-5,0) || !town.Place(Kind.Tavern,5,0) ||
                        !town.Place(Kind.HaulingPost,0,-5) || !town.Place(Kind.Forester,-5,5))
                        throw new Exception("Trade sites");
                    Advance(60);
                    SelectSite(1,true);
                    FrameWorkshop(-5,0,3.2f);
                    toast="";
                    Shot("Carpenter");
                    return ProofAction.Hold;
                case 512:
                    if(!town.OrderFurniture(1,2)) throw new Exception("Tavern furniture");
                    for(int i=0;i<600 && !town.Workers.Exists(w=>w.Task==Work.DeliverFurniture);i++) town.Tick(.05f);
                    Advance(.4f);
                    if(!Save() || !saved.Town.Workers.Exists(w=>w.Task==Work.DeliverFurniture))
                        throw new Exception("Furniture checkpoint");
                    StartValley(saved);
                    Advance(24);
                    town.SetStock(Good.Bread,town.SupperCost+1);
                    if(!town.Invite(2)) throw new Exception("Guests");
                    for(int i=0;i<600 && town.Sites[2].Gatherings==0;i++) town.Tick(.05f);
                    Advance(.2f);
                    if(town.Sites[2].Gatherings!=1 || town.Available(Good.Bread)!=town.SupperCost)
                        throw new Exception("Tavern reserve");
                    Deselect();
                    FrameWorkshop(5,0,2.7f);
                    toast="";
                    Shot("Tavern");
                    return ProofAction.Hold;
                case 513:
                    SelectSite(2,true);
                    FrameWorkshop(5,0,3.2f);
                    Shot("TavernGuests");
                    return ProofAction.Hold;
                case 514:
                    Advance(15);
                    town.Sites[3].SupplyHall=true;
                    SelectSite(3,true);
                    FrameWorkshop(0,-5,3.2f);
                    Shot("HaulingPost");
                    return ProofAction.Hold;
                case 515:
                    BeginVillageProof();
                    town.Trees.Clear();
                    SeedStudy(Study.Sawing);
                    SeedStudy(Study.Nursery);
                    town.FirSeeds=6;
                    if(!town.Place(Kind.Forester,-5,0)) throw new Exception("Lodge");
                    Advance(30);
                    SelectSite(1,true);
                    plantBirch=true;
                    tool=Tool.Grove;
                    target=new Vector2Int(-5,-4);
                    world.GroveGuide(-5,-4,GroveAllowed());
                    world.Focus(-5,-2);
                    world.Size=zoom=narrow?8:6;
                    toast="";
                    Shot("GrovePlan");
                    return ProofAction.Hold;
                case 516:
                    ConfirmTool();
                    Advance(70);
                    if(!town.Trees.Exists(t=>t.Birch && t.Ripe) || !Save() || !saved.Town.Sites[1].GroveSet)
                        throw new Exception("Managed grove recovery");
                    SelectSite(1,true);
                    FrameWorkshop(-5,0,3.4f);
                    toast="";
                    Shot("Forester");
                    return ProofAction.Hold;
                case 517:
                    Deselect();
                    FrameWorkshop(-5,-3,4);
                    Shot("Birches");
                    return ProofAction.Hold;
                case 518:
                    chosenValley=Valley.Meadow;
                    difficulty=Difficulty.Easy;
                    autoBuild=false;
                    Debug.Log("VALLEY trades, hosted meal and birch recovery passed");
                    BeginVillageProof();
                    town.Trees.Clear();
                    if(!town.Place(Kind.Forager,5,0)) throw new Exception("Forager hut");
                    Advance(50);
                    var hut=town.Sites[1];
                    if(town.Forager(hut)==null || hut.Patches.Count!=3) throw new Exception("Forager staffing "+hut.Status);
                    SelectSite(1,true);
                    FrameWorkshop(5,0,4);
                    toast="";
                    Shot("Forager");
                    return ProofAction.Hold;
                case 519:
                    int replacement=town.Workers.FindIndex(w=>town.CanForage(town.Workers.IndexOf(w)));
                    if(!town.AssignForager(1,replacement)) throw new Exception("Assign forager");
                    for(int n=0;n<3000 && !town.Workers[replacement].Basket;n++) town.Tick(.05f);
                    follow=replacement;
                    PlayAs();
                    if(town.Independent || !town.Workers[replacement].Basket || !Save() || !saved.Town.ValidForaging())
                        throw new Exception("Forager recovery");
                    StartValley(saved);
                    Advance(.1f);
                    FrameWorkshop(5,0,5);
                    Shot("BerryPatch");
                    return ProofAction.Hold;
                case 520:
                    var counter=town.Sites[1];
                    for(int n=0;n<300 && town.WaitingBaskets(counter)==0;n++) town.Tick(.05f);
                    if(town.Controlled<0 || town.Workers[town.Controlled].Task!=Work.Manual ||
                        town.Forager(counter)!=town.Workers[town.Controlled] || !Save()) throw new Exception("Retain forager");
                    RequestVillage();
                    if(town.WaitingBaskets(counter)!=1 || town.Berries!=0) throw new Exception("Hut counter");
                    Advance(.05f);
                    SelectSite(1,true);
                    FrameWorkshop(5,0,4);
                    toast="";
                    Shot("HutPickup");
                    return ProofAction.Hold;
                case 521:
                    Advance(20);
                    if(town.Berries<1) throw new Exception("Berry delivery");
                    follow=town.Controlled;
                    PlayAs();
                    Advance(.1f);
                    Shot("ResumeJob");
                    return ProofAction.Hold;
                case 522:
                    int picker=town.Controlled;
                    ResumeJob();
                    Advance(15);
                    if(!overview || town.Controlled>=0 || town.Forager(town.Sites[1])!=town.Workers[picker] ||
                        town.Workers[picker].Task!=Work.Forage) throw new Exception("Resume hut work");
                    Debug.Log("VALLEY forager and berry delivery passed");
                    return ProofAction.Finish;
            }
            return ProofAction.Advance;
        }
    }
}
#endif
