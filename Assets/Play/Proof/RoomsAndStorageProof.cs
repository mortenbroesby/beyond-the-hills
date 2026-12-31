#if VALLEY_PROOF
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        ProofAction CheckNearbyDoors()
        {
            switch(frame)
            {
                case 557:
                    chosenValley=Valley.Meadow;
                    difficulty=Difficulty.Easy;
                    BeginVillageProof();
                    town.Trees.Clear();
                    SeedStudy(Study.Sawing);
                    SeedStudy(Study.Joinery);
                    town.SetStock(Good.Plank,8);
                    town.SetStock(Good.Stone,3);
                    if(!town.Place(Kind.Carpenter,-5,0)) throw new Exception("Carpenter site");
                    Advance(50);
                    GuideRuna();
                    if(town.AtDoor(town.Sites[1])) throw new Exception("Remote entry");
                    town.MoveTo(-3,1);
                    Advance(10);
                    if(town.NearbyBuilding()!=town.Sites[1]) throw new Exception("Nearby carpenter");
                    toast="";
                    Shot("NearbyDoor");
                    return ProofAction.Hold;
                case 558:
                    var shop=town.Sites[1];
                    Pick(world.View.WorldToScreenPoint(world.Ground(shop.X,shop.Z)+world.View.transform.up*1.15f));
                    if(site!=1) throw new Exception("Pick workshop");
                    RefreshScreen();
                    SubmitButton(siteLayer.Q<Button>("Workplace"));
                    ConsumeMapCommand();
                    RefreshScreen();
                    if(!town.GuidingHero || siteLayer.Q<Button>("Suspend")==null) throw new Exception("Workplace orders");
                    Back();
                    RefreshScreen();
                    var enter=siteLayer.Q<Button>("Enter");
                    if(enter==null || enter.text!="Manage Carpenter") throw new Exception("Nearby inspector");
                    SubmitButton(enter);
                    ConsumeMapCommand();
                    if(panel!=Panel.Room || !world.View.enabled || visit.Count!=0 || !town.BuildChest(visit,visit.House.StoreCell)) throw new Exception("Workshop chest");
                    Advance(.05f);
                    Shot("WorkshopServices");
                    return ProofAction.Hold;
                case 559:
                    Back();
                    var hero=town.Workers[town.Controlled];
                    if(hero.X!=-3 || hero.Z!=1 || !Save()) throw new Exception("Exit at original position");
                    StartValley(saved);
                    if(!town.Sites[1].HasStore) throw new Exception("Workshop restore");
                    VisitPost();
                    Advance(35);
                    if(!town.AtPost) throw new Exception("Walk to post");
                    town.Workers[town.Controlled].X+=1.75f;
                    ShowPost();
                    if(!town.AtPost) throw new Exception("Merchant reach");
                    Shot("NearbyExchange");
                    return ProofAction.Hold;
                case 560:
                    GuestAction("Read board");
                    if(panel!=Panel.Post || noticeDay==0 || !world.View.enabled) throw new Exception("Board at post");
                    Shot("MerchantBoard");
                    return ProofAction.Hold;
                case 561:
                    if(visit!=null || !town.AtPost || !world.View.enabled) throw new Exception("Trading post access");
                    Debug.Log("VALLEY nearby workshop, chest restore, merchant and exit passed");
                    return ProofAction.Hold;
                default: return ProofAction.Hold;
            }
        }

        ProofAction CheckRoomsAndStorage()
        {
            switch(frame)
            {
                case 394:
                    StartSettlementProof();
                    EnterRoom(town.Sites[0]);
                    if(panel!=Panel.Room || !visit.House.HasStore) throw new Exception("Hall starter stores");
                    Shot("VillageChest");
                    return ProofAction.Hold;
                case 395:
                    RoomTap(world.ChestLidPixel(visit.House.StoreCell));
                    if(selectedFurniture!=visit.House.StoreCell) throw new Exception("Blue chest lid");
                    UseFurniture();
                    if(panel!=Panel.Chest || !visit.Shared) throw new Exception("Village exchange");
                    if(visit.ChestSlots[0].Good!=Good.Plank || visit.ChestSlots[0].Count!=Town.PartyPlanks ||
                        !town.TransferChest(false,0,false,visit) || town.TransferChest(false,0,false,visit) ||
                        !town.TransferChest(true,0,true,visit) || visit.ChestSlots[0].Count!=Town.PartyPlanks)
                        throw new Exception("Public chest slot exchange");
                    Shot("VillageStores");
                    return ProofAction.Hold;
                case 396:
                    Back();
                    RoomTap(world.ChestLidPixel(visit.House.StoreCell+2*visit.Width));
                    if(selectedFurniture!=visit.House.StoreCell+2*visit.Width || !visit.Toggle(visit.House.StoreCell+2*visit.Width) || town.PublicSlots!=120) throw new Exception("Mark private");
                    Advance(.05f);
                    Shot("PrivateAccess");
                    return ProofAction.Hold;
                case 397:
                    if(!visit.Toggle(visit.House.StoreCell+2*visit.Width) || town.PublicSlots!=144) throw new Exception("Restore public");
                    selectedFurniture=-1;
                    placing=Furnishing.Store;
                    RoomTap(world.RoomPixel(visit.Cells/2));
                    ConfirmPiece();
                    if(visit.Count!=7 || town.PublicSlots!=168) throw new Exception("Build a public chest");
                    Back();
                    StartSettlementProof();
                    TakeCharge(false);
                    if(!town.Place(Kind.Cottage,-5,0)) throw new Exception("Room site");
                    Advance(30);
                    if(!town.Sites[1].Complete || !town.TakeControl(0)) throw new Exception("Room construction");
                    FrameWorkshop(-5,0,3.25f);
                    Pick(world.View.WorldToScreenPoint(world.Ground(-5,0)+world.View.transform.up*1.15f));
                    if(site!=1 || panel!=Panel.Map) throw new Exception("Cottage selection");
                    town.MoveTo(-5,1);
                    Advance(15);
                    EnterRoom(town.Sites[1]);
                    if(panel!=Panel.Room || world.View.enabled || !WalkingHud) throw new Exception("Missing cottage cutaway");
                    if(visit.Count!=3) throw new Exception("Cottage furnishings");
                    world.StepSill(.3f,false);
                    AdvanceRoom(0);
                    Shot("CottageFurnished");
                    frame=419;
                    return ProofAction.Hold;
            }
            return ProofAction.Advance;
        }
    }
}
#endif
