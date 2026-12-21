#if UNITY_STANDALONE_OSX && !VALLEY_PROFILE
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        ProofAction CheckRoomsAndStorage()
        {
            switch(frame)
            {
                case 394:
                    StartValley();
                    EnterRoom(town.Sites[0]);
                    if(panel!=Panel.Room || !visit.House.HasStore) throw new Exception("Hall starter stores");
                    Shot("VillageChest");
                    return ProofAction.Hold;
                case 395:
                    RoomTap(world.ChestLidPixel(RoomVisit.StoreCell));
                    if(selectedFurniture!=RoomVisit.StoreCell) throw new Exception("Blue chest lid");
                    UseFurniture();
                    if(panel!=Panel.Stores) throw new Exception("Village exchange");
                    Shot("VillageStores");
                    return ProofAction.Hold;
                case 396:
                    Back();
                    RoomTap(world.ChestLidPixel(28));
                    if(selectedFurniture!=28 || !visit.Toggle(28) || town.BinLimit!=10) throw new Exception("Mark private");
                    Advance(.05f);
                    Shot("PrivateAccess");
                    return ProofAction.Hold;
                case 397:
                    if(!visit.Toggle(28) || town.BinLimit!=12) throw new Exception("Restore public");
                    selectedFurniture=-1;
                    placing=Furnishing.Store;
                    RoomTap(world.RoomPixel(40));
                    ConfirmPiece();
                    if(visit.Count!=7 || town.BinLimit!=14) throw new Exception("Build a public chest");
                    Back();
                    StartValley();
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
                    if(panel!=Panel.Room || world.View.enabled) throw new Exception("Room entry");
                    if(visit.Count!=3) throw new Exception("Cottage furnishings");
                    Shot("CottageFurnished");
                    frame=419;
                    return ProofAction.Hold;
            }
            return ProofAction.Advance;
        }
    }
}
#endif
