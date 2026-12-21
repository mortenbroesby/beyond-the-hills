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
                    town.Stock[(int)Good.Plank]=8;
                    town.Stock[(int)Good.Stone]=3;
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
                    town.Stock[(int)Good.Bread]=town.SupperCost+1;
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
                    BeginValley();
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
                    Debug.Log("VALLEY trades, hosted meal and birch recovery passed");
                    return ProofAction.Finish;
            }
            return ProofAction.Advance;
        }
    }
}
#endif
