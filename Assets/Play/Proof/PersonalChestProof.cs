#if VALLEY_PROOF
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        ProofAction CheckStorageUi(int step)
        {
            switch(step)
            {
                case 1:
                    StartSettlementProof();
                    town.SetLesson(Lesson.Off);
                    var owner=town.Workers[0];
                    town.SetStock(Good.Plank,6);
                    town.SetStock(Good.Log,4);
                    if(!town.Equip(Gear.Axe) || !owner.Add(Good.Grain,4,true) || !owner.Add(Good.Bread,2) ||
                        !owner.Add(Good.Plank,2) || !owner.Add(Good.Stone,4)) throw new Exception("Storage supplies");
                    Open(Panel.Pack);
                    GuestAction("My chest");
                    if(panel!=Panel.Chest || owner.Equipped!=0) throw new Exception("Chest entry");
                    Shot("Equipped");
                    break;
                case 2:
                    GuestAction("Pack slot 2");
                    if(town.Workers[0].Count(Good.Grain)!=4) throw new Exception("Selection moved grain");
                    Shot("Store");
                    break;
                case 3:
                    GuestAction("Store 4");
                    if(narrow) GuestAction("Chest   1 / 24");
                    GuestAction("Chest slot 1");
                    if(town.Workers[0].Chest[0].Fresh!=4) throw new Exception("Private seeds lost");
                    Shot("Retrieve");
                    break;
                case 4:
                    GuestAction("Retrieve one");
                    if(town.Workers[0].Chest[0].Fresh!=3 || town.Workers[0].Count(Good.Grain)!=1)
                        throw new Exception("Chest withdrawal");
                    GuestAction("Back to pack");
                    if(panel!=Panel.Pack) throw new Exception("Chest exit");
                    if(narrow) GuestAction("Hall stores");
                    GuestAction("Hall Log");
                    if(town.Workers[0].Count(Good.Log)!=0) throw new Exception("Browsing took supplies");
                    Shot("Hall");
                    break;
                case 5:
                    GuestAction("Take one");
                    if(town.Workers[0].Count(Good.Log)!=1) throw new Exception("Take one");
                    GuestAction("Take 3");
                    if(town.Workers[0].Count(Good.Log)!=4) throw new Exception("Take stack");
                    GuestAction("Deposit all goods");
                    Shot("Confirm");
                    break;
                case 6:
                    GuestAction("Cancel");
                    if(town.Workers[0].Count(Good.Log)!=4) throw new Exception("Cancel deposit");
                    GuestAction("Deposit all goods");
                    GuestAction("Give all");
                    var w=town.Workers[0];
                    if(w.Packed!=1 || w.Gear!=Gear.Axe || w.Chest[0].Fresh!=3 || town.Available(Good.Log)!=4)
                        throw new Exception("Bulk custody");
                    GuestAction("Done");
                    if(panel!=Panel.Map) throw new Exception("Pack exit");
                    break;
                case 7:
                    StartSettlementProof();
                    reduced=true;
                    EnterRoom(town.Sites[0]);
                    selectedFurniture=visit.House.StoreCell;
                    UseFurniture();
                    if(panel!=Panel.Chest || !visit.Shared) throw new Exception("Room chest entry");
                    Shot("Public");
                    break;
                case 8:
                    GuestAction("Retrieve one");
                    if(town.Workers[0].Count(Good.Plank)!=1 || town.ChestAmount(false,0,false,visit)!=0)
                        throw new Exception("Respect timber reserve");
                    Shot("Reserve");
                    break;
                case 9:
                    GuestAction("Back to room");
                    if(panel!=Panel.Room) throw new Exception("Room exit");
                    break;
                case 10:
                    StartSettlementProof();
                    var packer=town.Workers[0];
                    town.SetStock(Good.Log,4);
                    if(!packer.Add(Good.Log,9) || !packer.Add(Good.Grain,23*50))
                        throw new Exception("Fill all but one log");
                    Open(Panel.Pack);
                    if(narrow) GuestAction("Hall stores");
                    GuestAction("Hall Log");
                    if(packer.Room(Good.Log)!=1) throw new Exception("Last log capacity");
                    Shot("LastSpace");
                    break;
                case 11:
                    GuestAction("Take one");
                    if(town.Workers[0].Room(Good.Log)!=0 || town.Available(Good.Log)!=3)
                        throw new Exception("Full pack");
                    Shot("Full");
                    break;
                case 12:
                    if(narrow) GuestAction("Pack");
                    RefreshScreen();
                    if(town.Workers[0].Packed!=Town.PackSize || hitLayer.Q<ScreenAction>("Done")==null ||
                        TouchControls && hitLayer.Q<ScreenAction>(className:"dismiss")!=null)
                        throw new Exception("Full Pack and touch exit");
                    if(TouchControls && narrow) CheckLeadChoice("Give 10");
                    Shot("FullPack");
                    break;
                case 13:
                    if(narrow)
                    {
                        GuestAction("Hall stores");
                        GuestAction("Pack");
                        if(town.Available(Good.Log)!=3 || town.Workers[0].Count(Good.Log)!=10)
                            throw new Exception("Switching tabs transferred goods");
                    }
                    GuestAction("Done");
                    if(panel!=Panel.Map || town.Workers[0].Packed!=Town.PackSize)
                        throw new Exception("Leave a full Pack without losing goods");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckPersonalChest()
        {
            switch(frame)
            {
                case 410:
                    StartSettlementProof();
                    town.SetLesson(Lesson.Off);
                    var owner=town.Workers[0];
                    town.Iron=1;
                    town.SetStock(Good.Plank,6);
                    if(!town.Equip(Gear.Axe) || !town.Upgrade() || !town.Unequip() ||
                        !owner.Add(Good.Grain,4,true) || !owner.Add(Good.Plank) ||
                        !owner.Add(Good.Log,3) || !town.TransferChest(true,0,true) ||
                        !town.TransferChest(true,1,true) || !Save())
                        throw new Exception("Storing private items");
                    StartValley(saved);
                    if(!town.Workers[0].Chest[0].Iron || town.Workers[0].Chest[1].Fresh!=4)
                        throw new Exception("Chest checkpoint");
                    toast="";
                    world.Focus(0,.35f);
                    world.Size=zoom=narrow ? 3.8f : 2.45f;
                    if(world.transform.Find("Hall/Personal chest")) throw new Exception("Outdoor hall chest");
                    Shot("ChestGate");
                    return ProofAction.Hold;
                case 411: case 412: case 413:
                    world.Turn(1);
                    if(world.transform.Find("Hall/Personal chest") || !town.CanOpenChest(null))
                        throw new Exception("Hall entrance at bearing "+(frame-410));
                    Shot("ChestGate"+(frame-410));
                    return ProofAction.Hold;
                case 414:
                    world.Turn(1);
                    Pick(world.View.WorldToScreenPoint(world.Ground(0,0)+new Vector3(-1.02f,.25f,-.96f)));
                    if(panel==Panel.Chest) throw new Exception("Invisible chest target");
                    StartValley(saved);
                    Open(Panel.Pack);
                    Open(Panel.Chest);
                    if(!town.CanOpenChest(null)) throw new Exception("Private storage at entrance");
                    storing=false;
                    chestIndex=1;
                    Shot("PersonalChest");
                    return ProofAction.Hold;
                case 415:
                    Back();
                    Open(Panel.Forge);
                    Shot("Recipes");
                    return ProofAction.Hold;
                case 416:
                    ChooseRecipe(Gear.Pickaxe);
                    Shot("PickaxeRecipe");
                    return ProofAction.Hold;
                case 417:
                    var price=town.Quote(Gear.Pickaxe);
                    if(price.PackPlanks!=1 || price.HallStone!=1 || !town.Craft(price) ||
                       town.Workers[0].Gear!=Gear.Pickaxe || !town.Workers[0].Chest[0].Iron ||
                       !town.TransferChest(false,0,true) || !Save())
                        throw new Exception("Private storage and crafting");
                    StartValley(saved);
                    if(!town.Workers[0].Slots[1].Iron || town.Workers[0].Chest[1].Fresh!=4)
                        throw new Exception("Retrieved upgrade");
                    Debug.Log("VALLEY personal chest, entrance, recipe payment, recovery passed");
                    frame=355;
                    return ProofAction.Hold;
            }
            return ProofAction.Advance;
        }
    }
}
#endif
