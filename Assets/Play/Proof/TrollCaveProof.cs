#if UNITY_STANDALONE_OSX && !VALLEY_PROFILE
using System;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        ProofAction CheckTrollCave()
        {
            void WalkToArch()
            {
                CaveTap(world.CavePixel(0,town.Cave.DoorZ));
                Advance(2.75f);
                if(!town.Cave.NearDoor) throw new Exception("Cave floor projection");
            }
            void MeetTroll()
            {
                UseSpearOrCollect();
                for(int n=0;n<120 && town.Cave.Windup==0;n++) town.Tick(.05f);
                Advance(.05f);
                if(town.Cave.Windup==0 || town.Cave.TrollHealth!=3)
                    throw new Exception("Missing troll warning");
            }
            void Fight()
            {
                if(!town.CaveGuard()) throw new Exception("Guard");
                Advance(.75f);
                for(int i=0;i<3;i++)
                {
                    UseSpearOrCollect();
                    Advance(.6f);
                }
                if(town.Cave.Health!=100 || !town.Cave.OreWaiting)
                    throw new Exception("Troll battle");
            }
            switch(frame)
            {
                case 563:
                    chosenValley=Valley.Meadow;
                    difficulty=Difficulty.Normal;
                    BeginRunaProof(false);
                    ScoutSecret(Secret.Ruins);
                    break;
                case 564:
                    ReadRumour(3);
                    Shot("CaveArch");
                    break;
                case 565:
                    BeginExpedition();
                    if(panel!=Panel.Cave || world.View.enabled || town.Ruin!=RuinOutcome.Open)
                        throw new Exception("Voluntary cave entry");
                    Shot("CaveEntrance");
                    break;
                case 566:
                    WalkToArch();
                    MeetTroll();
                    if(!Save() || !saved.Town.Cave.Active) throw new Exception("Cave checkpoint");
                    Shot("TrollGuard");
                    break;
                case 567:
                    StartValley(saved);
                    int dayTick=town.DayTick,windup=town.Cave.Windup;
                    Advance(2);
                    if(!paused || panel!=Panel.Cave || town.DayTick!=dayTick || town.Cave.Windup!=windup)
                        throw new Exception("Combat paused on return");
                    paused=false;
                    Fight();
                    if(dayTick==town.DayTick) throw new Exception("Village froze");
                    Shot("TrollOre");
                    break;
                case 568:
                    if(!town.TakeCaveOre()) throw new Exception("Collect ore");
                    Back();
                    if(!world.View.enabled || town.Workers[town.Adventurer].Ore!=2)
                        throw new Exception("Keep troll ore on retreat");
                    BeginExpedition();
                    WalkToArch();
                    UseSpearOrCollect();
                    WalkToArch();
                    UseSpearOrCollect();
                    Advance(.1f);
                    Shot("CaveFork");
                    break;
                case 569:
                    CaveTap(world.CavePixel(-2.5f,0));
                    Advance(2);
                    UseSpearOrCollect();
                    Advance(.1f);
                    if(town.Cave.Room!=TrollCave.Spring) throw new Exception("Spring route");
                    Shot("CaveSpring");
                    break;
                case 570:
                    WalkToArch();
                    UseSpearOrCollect();
                    Advance(.1f);
                    WalkToArch();
                    MeetTroll();
                    Shot("TrollVault");
                    break;
                case 571:
                    Fight();
                    if(!town.TakeCaveOre()) throw new Exception("Collect vault ore");
                    WalkToArch();
                    Shot("CaveChest");
                    break;
                case 572:
                    int coins=town.Coins;
                    UseSpearOrCollect();
                    Advance(.1f);
                    if(town.Coins!=coins+12 || !saved.Town.Cave.ChestOpen)
                        throw new Exception("Cave coins");
                    Shot("CaveReward");
                    break;
                case 573:
                    StartValley(saved);
                    if(town.CaveAction() || town.Workers[town.Adventurer].Ore!=4)
                        throw new Exception("Repeat loot");
                    Back();
                    if(!town.AtSecret(Secret.Ruins) || !town.ExploreRuins(false))
                        throw new Exception("Vault still available");
                    ReadRumour(3);
                    Shot("CaveClear");
                    break;
                case 574:
                    BeginExpedition();
                    Advance(50);
                    if(!town.Cave.Active) throw new Exception("Return after vault choice");
                    WalkToArch();
                    UseSpearOrCollect();
                    Advance(50);
                    if(town.Cave.TrollHealth!=0 || town.Cave.OreWaiting)
                        throw new Exception("Cleared chamber");
                    Back();
                    UnityEngine.Debug.Log("VALLEY trolls, spear, retreat, ore, chest and checkpoint passed");
                    break;
                default: return ProofAction.Finish;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
