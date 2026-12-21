#if UNITY_STANDALONE_OSX && !VALLEY_PROFILE
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        // Independent camera and picking sweep. Gameplay entry and saved storage
        // are exercised through the actual inspectors in CheckNearbyDoors.
        ProofAction CheckInterior(int step)
        {
            if(step==1)
            {
                chosenValley=Valley.Meadow;
                difficulty=Difficulty.Easy;
                BeginValley(false);
                toast="";
                return ProofAction.Hold;
            }
            int index=(step-2)/4, turn=(step-2)%4;
            int kinds=Enum.GetValues(typeof(Kind)).Length;
            if(index>=kinds+2)
            {
                Back();
                Debug.Log("VALLEY all interiors at four bearings passed");
                return ProofAction.Finish;
            }
            if(turn==0)
            {
                if(visit!=null) { CancelPlacement(); Back(); }
                OpenRoom(RoomVisit.PreviewRoom(town,index));
            }
            else world.TurnRoom(1);
            for(int cell=0;cell<visit.Cells;cell++)
            {
                Vector2 pixel=world.RoomPixel(cell);
                if(pixel.x<0 || pixel.x>=Screen.width || pixel.y<0 || pixel.y>=Screen.height ||
                    world.FloorCell(pixel)!=cell) throw new Exception($"Interior projection {index} {turn} {cell}");
            }
            if(index==(int)Kind.Hall && turn==3)
            {
                placing=Furnishing.Store;
                RoomTap(world.RoomPixel(visit.Width+visit.Width/2));
                if(canPlacePiece || roomHint!="Keep the work area clear") throw new Exception("Fixed table");
                Advance(.05f);
            }
            string name=visit.Merchant ? "Post" : visit.Ruin!=null ? "Cabin" : visit.House.Kind.ToString();
            Shot($"Room{name}{turn}");
            return ProofAction.Hold;
        }

        ProofAction CheckRoomLayouts()
        {
            switch(frame)
            {
                case 420:
                    for(int cell=0;cell<visit.Cells;cell++) visit.Remove(cell);
                    if(!visit.Place(40,Furnishing.Chest) || !visit.Place(32,Furnishing.Chest))
                        throw new Exception("Adjacent chest layout");
                    bool overlappingPick=false;
                    for(int turn=0;turn<4;turn++)
                    {
                        var lid=world.ChestLidPixel(40);
                        if(visit.Anchor(world.FloorCell(lid))==32) overlappingPick=true;
                        RoomTap(lid);
                        if(selectedFurniture!=40) throw new Exception("Adjacent lid selected the wrong chest");
                        world.TurnRoom(1);
                    }
                    visit.Remove(selectedFurniture);
                    if(!overlappingPick || visit.Anchor(32)!=32 || !visit.Open(40))
                        throw new Exception("Adjacent chest removal");
                    visit.Remove(32);
                    selectedFurniture=-1;
                    RoomTap(world.RoomPixel(67));
                    Advance(.4f);
                    Advance(.05f);
                    placing=Furnishing.Bed;
                    RoomTap(Vector2.zero);
                    RoomTap(world.RoomPixel(visit.Door));
                    if(placing!=Furnishing.Bed || !visit.Open(visit.Door) || visit.Feet!=67 || canPlacePiece) throw new Exception("Room bounds");
                    Advance(.05f);
                    RoomTap(world.RoomPixel(18));
                    if(!canPlacePiece || visit.Count!=0) throw new Exception("Preview changed floor");
                    Advance(.05f);
                    Shot("CottageGrid");
                    return ProofAction.Hold;
                case 421:
                    ConfirmPiece();
                    placing=Furnishing.Bed;
                    RoomTap(world.RoomPixel(6));
                    ConfirmPiece();
                    placing=Furnishing.Chest;
                    RoomTap(world.RoomPixel(79));
                    ConfirmPiece();
                    placing=Furnishing.Chest;
                    RoomTap(world.RoomPixel(72));
                    ConfirmPiece();
                    if(visit.Count!=4) throw new Exception("Multiple chests");
                    int enteredAt=town.DayTick;
                    RoomTap(world.RoomPixel(0));
                    for(int tick=0;tick<32;tick++) Advance(.1f);
                    if(placing!=Furnishing.None || visit.House.Floor[18]!=Furnishing.Bed || visit.Feet!=0 || !world.AtRoomCell(0) ||
                       enteredAt==town.DayTick || !town.AtDoor(visit.House) || !Save())
                        throw new Exception("Room furnishing, clock and walking");
                    Shot("CottageFloor");
                    return ProofAction.Hold;
                case 422: case 423: case 424: case 425:
                    world.TurnRoom(1);
                    for(int tile=0;tile<visit.Cells;tile++)
                        if(world.FloorCell(world.RoomPixel(tile))!=tile) throw new Exception("Room projection");
                    RoomTap(world.ChestLidPixel(79));
                    if(selectedFurniture!=79) throw new Exception("Chest lid picking");
                    selectedFurniture=-1;
                    Shot("CottageTurn"+(frame-421));
                    return ProofAction.Hold;
                case 426:
                    StartValley(saved);
                    EnterRoom(town.Sites[1]);
                    if(panel!=Panel.Room || visit.House.Floor[18]!=Furnishing.Bed || visit.House.Floor[79]!=Furnishing.Chest)
                        throw new Exception("Room restore");
                    RoomTap(world.RoomPixel(37));
                    UseFurniture();
                    Back();
                    if(confirmSleep || town.Day!=1 || panel!=Panel.Room) throw new Exception("Cancel sleep");
                    UseFurniture();
                    Shot("SleepPrompt");
                    frame=439;
                    return ProofAction.Hold;
                case 440:
                    WakeAtDawn();
                    if(town.Day!=2 || town.DayTick!=0 || !town.AtDoor(visit.House)) throw new Exception("Sleep to dawn");
                    RoomTap(world.RoomPixel(80));
                    UseFurniture();
                    var visitor=town.Workers[town.Controlled];
                    if(panel!=Panel.Chest || !visitor.Add(Good.Log) ||
                        !town.TransferChest(true,0,true,visit) || visit.ChestSlots[0].Good!=Good.Log) throw new Exception("Bedside chest");
                    Shot("RoomChest");
                    return ProofAction.Hold;
                case 441:
                    Back();
                    if(panel!=Panel.Room || !town.TransferChest(false,0,true,visit)) throw new Exception("Return from chest");
                    visit.Remove(37);
                    var outsideRotation=world.View.transform.rotation;
                    world.TurnRoom(1);
                    RoomTap(world.RoomPixel(visit.Door));
                    if(world.View.transform.rotation!=outsideRotation) throw new Exception("Exterior bearing changed");
                    if(panel!=Panel.Map || !world.View.enabled || !town.AtDoor(town.Sites[1]) || town.Sites[1].Floor[18]!=Furnishing.None)
                        throw new Exception("Room exit");
                    Debug.Log("VALLEY cottage visit passed");
                    frame=426;
                    break;
                case 427:
                    StartSettlementProof();
                    TakeCharge(false);
                    if(!town.Place(Kind.Woodcutter,-7,4)) throw new Exception("Lodge placement");
                    for(int tick=0;tick<2000 && town.Carried(Good.Log)==0;tick++) town.Tick(.05f);
                    world.Refresh(0);
                    if(town.Carried(Good.Log)!=1 || !Save() || saved==null) throw new Exception("Save incoming log");
                    CheckRack(0,"RackEmpty");
                    return ProofAction.Hold;
                case 428:
                    StartValley(saved);
                    for(int tick=0;tick<600 && town.Sites[1].Logs==0;tick++) town.Tick(.05f);
                    world.Refresh(.15f);
                    CheckRack(1,"RackLanding");
                    return ProofAction.Hold;
                case 429:
                    world.Refresh(.5f);
                    CheckRack(1,"RackOne");
                    return ProofAction.Hold;
                case 430:
                    for(int tick=0;tick<1800 && town.Sites[1].Logs<2;tick++) town.Tick(.05f);
                    world.Refresh(.5f);
                    CheckRack(2,"RackTwo");
                    return ProofAction.Hold;
                case 431:
                    for(int tick=0;tick<24000 && town.Sites[1].Logs<Site.LogCapacity;tick++) town.Tick(.05f);
                    world.Refresh(0,true);
                    if(!Save() || saved==null) throw new Exception("Full rack save");
                    StartValley(saved);
                    CheckRack(Site.LogCapacity,"RackFull");
                    return ProofAction.Hold;
                case 432:
                    if(!town.Place(Kind.Sawmill,-4,-1)) throw new Exception("Rack mill placement");
                    for(int tick=0;tick<2000 && town.Sites[1].Logs==Site.LogCapacity;tick++) town.Tick(.05f);
                    world.Refresh(0);
                    if(!town.Workers.Exists(w=>w.Task==Work.HaulLog && w.Cargo==Good.Log) || !Save() || saved==null)
                        throw new Exception("Sawmill pickup");
                    CheckRack(Site.LogCapacity-1,"RackPickup");
                    Debug.Log("VALLEY timber rack passed");
                    return ProofAction.Hold;
                case 433:
                    if(!town.AssignHut(1,2) || !Save() || saved.Town.Sites[1].HutFace!=town.Workers[2].Face)
                        throw new Exception("Woodcutter appointment");
                    SelectSite(1,true);
                    Shot("VillageRack");
                    return ProofAction.Hold;
                case 434:
                    Deselect();
                    SelectWorker(0);
                    PlayAs();
                    town.Hold();
                    Advance(14);
                    FrameRack(town.Sites[1]);
                    Pick(world.View.WorldToScreenPoint(world.Ground(-7,4)+world.View.transform.up*1.15f));
                    if(site!=1 || !Personal) throw new Exception("Resident rack picking");
                    town.MoveTo(-7,5);
                    Advance(20);
                    if(!town.AtGate(town.Sites[1]) || !town.TakeLog(town.Sites[1])) throw new Exception("Resident rack pickup");
                    world.Refresh(0);
                    Shot("ResidentRack");
                    return ProofAction.Hold;
                case 435:
                    EnterRoom(town.Sites[1]);
                    if(panel!=Panel.Room || visit.House.Kind!=Kind.Woodcutter) throw new Exception("Shed visit");
                    placing=Furnishing.Chest;
                    RoomTap(world.RoomPixel(1));
                    ConfirmPiece();
                    Advance(.05f);
                    Shot("InsideWoodcutter");
                    return ProofAction.Hold;
                case 436:
                    Back();
                    SeedStudy(Study.Sawing);
                    if(!town.Place(Kind.Warehouse,3,0)) throw new Exception("Room warehouse site");
                    Advance(40);
                    foreach(var door in new[]{town.Sites[0],town.Sites[2],town.Sites[3]})
                    {
                        FrameWorkshop(door.X,door.Z,3.25f);
                        Pick(world.View.WorldToScreenPoint(world.Ground(door.X,door.Z)+world.View.transform.up*1.15f));
                        if(site!=town.Sites.IndexOf(door)) throw new Exception("Pick "+door.Kind);
                        town.MoveTo(door.X,door.Z+1);
                        Advance(25);
                        EnterRoom(door);
                        if(panel!=Panel.Room || !visit.Place(3,Furnishing.Chest) || visit.Place(0,Furnishing.Bed))
                            throw new Exception("Visit "+door.Kind);
                        if(door.Kind==Kind.Hall || door.Kind==Kind.Warehouse)
                        {
                            RoomTap(world.ChestLidPixel(visit.House.StoreCell));
                            if(selectedFurniture!=visit.House.StoreCell) throw new Exception("Store selection");
                            UseFurniture();
                            if(panel!=Panel.Chest || !visit.Shared) throw new Exception("Store access");
                            Back();
                        }
                        Back();
                    }
                    Debug.Log("VALLEY five buildings, private chest, sleep and exit passed");
                    break;
                case 437:
                    chosenValley=Valley.Meadow;
                    difficulty=Difficulty.Easy;
                    StartGuidedProof();
                    ReadRumour();
                    if(town.Known(CurrentClue.X,CurrentClue.Z)) throw new Exception("Early reveal");
                    Shot("Rumour");
                    return ProofAction.Hold;
                case 438:
                    ScoutSecret(Secret.Rune);
                    if(town.Independent || !town.Planning) throw new Exception("Rumour should override gardening only");
                    return ProofAction.Hold;
                case 439:
                    ReadRumour(rumour);
                    Shot("RuneChoice");
                    frame=449;
                    return ProofAction.Hold;
            }
            return ProofAction.Advance;
        }
    }
}
#endif
