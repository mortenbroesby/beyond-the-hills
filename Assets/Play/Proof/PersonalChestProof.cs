#if UNITY_STANDALONE_OSX && !VALLEY_PROFILE
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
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
