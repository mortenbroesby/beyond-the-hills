#if VALLEY_PROOF
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        ProofAction CheckCopper(int step)
        {
            void Press(string caption)
            {
                RefreshScreen();
                var action=hitLayer.Q<ScreenAction>(caption);
                if(action==null) throw new Exception("Missing "+caption);
                SubmitButton(action);
                RefreshScreen();
            }
            switch(step)
            {
                case 1:
                    chosenValley=Valley.Meadow;
                    difficulty=Difficulty.Easy;
                    BeginVillageProof(true);
                    var hero=town.Workers[town.Adventurer];
                    hero.Slots[0]=new PackSlot{Tool=Gear.Pickaxe,Count=1};
                    hero.Equipped=0;
                    WalkIntoCave();
                    float goalX=town.Cave.GoalX,goalZ=town.Cave.GoalZ;
                    CaveTap(world.CavePixel(-3,13));
                    if(town.Cave.GoalX!=goalX || town.Cave.GoalZ!=goalZ) throw new Exception("Cave floor moved Runa");
                    town.CaveMove(-3,13);
                    Advance(3);
                    break;
                case 2:
                    Shot("CopperVein");
                    Press("Mine copper");
                    Advance(.6f);
                    if(town.Cave.ExtractionTicks<=0 || !Save()) throw new Exception("Save swing");
                    break;
                case 3:
                    StartValley(saved);
                    if(!paused || town.Cave.ExtractionTicks<=0) throw new Exception("Restore swing");
                    paused=false;
                    Advance(4);
                    break;
                case 4:
                    if(town.Cave.MinedMask!=1) throw new Exception("Mine once");
                    Back();
                    if(town.MoveTo(town.HomeX,town.HomeZ)!="") throw new Exception("Walk home");
                    FinishDungeonWalk();
                    if(!town.AtHall) throw new Exception("Return to hall");
                    FocusResident();
                    town.SetStock(Good.Log,2);
                    Open(Panel.Forge);
                    RefreshScreen();
                    Shot("CopperBook");
                    break;
                case 5:
                    Press("Copper ingot");
                    Press("Unload 2 copper ore");
                    Shot("CopperSmelt");
                    break;
                case 6:
                    Press("Smelt 1");
                    if(narrow) Press("All recipes");
                    Press("Copper pick");
                    Shot("CopperUpgrade");
                    break;
                case 7:
                    Press("Upgrade to copper");
                    if(!Save()) throw new Exception("Save pick");
                    break;
                case 8:
                    StartValley(saved);
                    if(!town.Workers[town.Adventurer].CopperTool || town.CopperIngots!=0 ||
                        town.Available(Good.Copper)!=0) throw new Exception("Recover pick");
                    ShowPost();
                    Press("Ores");
                    Shot("CopperTrade");
                    break;
                case 9:
                    town.SetStock(Good.Log,2);
                    town.SetStock(Good.Zinc,1);
                    town.SetStock(Good.Gold,2);
                    town.CopperIngots=1;
                    Open(Panel.Forge);
                    Press("Brass ingot");
                    Shot("BrassRecipe");
                    break;
                case 10:
                    Press("Smelt 1");
                    if(narrow) Press("All recipes");
                    Press("Brass grip");
                    Press("Fit brass grip");
                    if(!Save()) throw new Exception("Save grip");
                    break;
                case 11:
                    StartValley(saved);
                    if(town.Workers[town.Adventurer].Fitted!=Fitting.Brass || town.BrassIngots!=0 ||
                        town.CopperIngots!=0) throw new Exception("Restore brass");
                    Open(Panel.Forge);
                    Press("Recycle tool");
                    Press("Recycle equipped");
                    if(town.BrassIngots!=1 || !town.Equip(Gear.Pickaxe)) throw new Exception("Reclaim brass");
                    if(narrow) Press("All recipes");
                    Press("Gold ingot");
                    Shot("GoldRecipe");
                    break;
                case 12:
                    Press("Smelt 1");
                    if(narrow) Press("All recipes");
                    Press("Gold inlay");
                    Shot("GoldInlay");
                    break;
                case 13:
                    Press("Fit gold inlay");
                    if(!Save()) throw new Exception("Save inlay");
                    break;
                case 14:
                    StartValley(saved);
                    if(town.Workers[town.Adventurer].Fitted!=Fitting.Gold || town.GoldIngots!=0 ||
                        town.Available(Good.Log)!=0) throw new Exception("Restore gold");
                    paused=false;
                    town.SetPlanning(false);
                    town.Trees.Clear();
                    if(!town.Place(Kind.Quarry,-5,0)) throw new Exception("Quarry plot");
                    town.Sites[town.Sites.Count-1].Complete=true;
                    if(!Save()) throw new Exception("Save quarry");
                    town.SetStock(Good.Log,2);
                    if(!town.Transfer(Good.Log,true,true)) throw new Exception("Pack two braces");
                    if(!town.HeadToMine()) throw new Exception("Gold pick to quarry");
                    Advance(24);
                    break;
                case 15:
                    if(panel!=Panel.Mine || !Save()) throw new Exception("Enter quarry");
                    Press("Descend · 1 log");
                    Press("Zinc ×3");
                    Advance(4);
                    break;
                case 16:
                    if(town.Workers[town.Adventurer].Count(Good.Zinc)!=3 || !Save()) throw new Exception("Zinc yield");
                    Press("Descend · 1 log");
                    Shot("GoldQuarry");
                    break;
                case 17:
                    Press("Gold ×4");
                    Advance(.5f);
                    if(!Save()) throw new Exception("Save gold swing");
                    StartValley(saved);
                    if(town.MiningOre!=Good.Gold) throw new Exception("Restore gold swing");
                    paused=false;
                    Advance(4);
                    break;
                case 18:
                    if(town.Workers[town.Adventurer].Count(Good.Gold)!=4 || town.Veins[2]!=15)
                        throw new Exception("Gold yield");
                    break;
            }
            return ProofAction.Hold;
        }

        void FinishDungeonWalk()
        {
            for(int i=0;i<2000 && town.HasTarget;i++) town.Tick(.05f);
            if(town.HasTarget) throw new Exception("Walk did not finish");
        }

        void WalkIntoCave()
        {
            if(town.WalkToDungeon()!="") throw new Exception("Walk to arch");
            FinishDungeonWalk();
            FocusResident();
            BeginExpedition();
            if(!town.Cave.Active) throw new Exception("Enter at arch");
        }

        ProofAction CheckMapDungeon(int step)
        {
            switch(step)
            {
                case 1:
                    StartValley(null,Town.NewJourney(9));
                    GuestAction("Map");
                    Shot("FirstMap");
                    break;
                case 2:
                    var arch=town.SecretAt(Secret.Ruins);
                    if(town.Known(arch.X,arch.Z)) throw new Exception("Map revealed ruins");
                    GuestAction("Dungeon");
                    if(!town.HasTarget || town.Cave.Active || !Personal || !Save()) throw new Exception("Start walking");
                    StartValley(saved);
                    if(!town.HasTarget || town.Cave.Active) throw new Exception("Restore walk");
                    FinishDungeonWalk();
                    if(!town.AtSecret(Secret.Ruins) || town.Cave.Active) throw new Exception("Wait at arch");
                    GuestAction("Map");
                    Shot("AtArch");
                    break;
                case 3:
                    GuestAction("Enter dungeon");
                    if(panel!=Panel.Cave || !Personal || !saved.Town.Cave.Active) throw new Exception("Enter after walking");
                    StartValley(saved);
                    if(!paused || panel!=Panel.Cave) throw new Exception("Restore paused");
                    Back();
                    if(!Personal || !town.AtSecret(Secret.Ruins) || !world.View.enabled) throw new Exception("Retreat at arch");
                    Shot("Retreat");
                    break;
                case 4:
                    chosenValley=Valley.Meadow;
                    difficulty=Difficulty.Normal;
                    BeginVillageProof(true);
                    ExecuteMap(MapCommand.More,0);
                    GuestAction("Explore and trade");
                    GuestAction("Adventure map");
                    if(!atlas) throw new Exception("Open Adventure map from More");
                    for(int turn=0;turn<4;turn++)
                    {
                        world.Turn(1,true);
                        RefreshScreen();
                        var chartBounds=new Rect(0,0,328,192);
                        foreach(var place in Town.Places)
                        {
                            var hit=ScoutTarget(chartBounds,place);
                            if(!hit.Contains(ChartPoint(chartBounds,place.X,place.Z)))
                                throw new Exception($"Missed {place.Name} at bearing {world.Bearing}");
                        }
                    }
                    Shot("DungeonMap");
                    break;
                case 5:
                    GuestAction("Walk to dungeon");
                    if(!Personal || !town.HasTarget || town.Cave.Active) throw new Exception("Guide Runa from Village");
                    FinishDungeonWalk();
                    if(!town.AtSecret(Secret.Ruins) || town.Cave.Active) throw new Exception("Find arch");
                    BeginExpedition();
                    if(panel!=Panel.Cave || saved.Overview) throw new Exception("Enter from arch");
                    Shot("DungeonArrival");
                    break;
                case 6:
                    Back();
                    BeginVillageProof(true);
                    if(!town.SendHero(town.Adventurer,0)) throw new Exception("Start scouting trip");
                    OpenAtlas();
                    RefreshScreen();
                    if(hitLayer.Q<ScreenAction>("Dungeon")!=null || town.CanWalkToDungeon)
                        throw new Exception("Scout unavailable");
                    Shot("DungeonAway");
                    break;
            }
            return ProofAction.Hold;
        }

        void CheckSpiders(int expected)
        {
            Mesh shared=null;
            var count=0;
            foreach(var filter in world.GetComponentsInChildren<MeshFilter>())
            {
                if(filter.name!="Giant spider") continue;
                if(!filter.sharedMesh || (shared && shared!=filter.sharedMesh) ||
                    !filter.sharedMesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.Color))
                    throw new Exception("Expected a shared vertex-coloured spider mesh");
                shared=filter.sharedMesh;
                count++;
            }
            if(count!=expected) throw new Exception($"Expected {expected} stylised cave spiders, saw {count}");
        }

        void CheckCall(string clip)
        {
            foreach(var source in world.GetComponentsInChildren<AudioSource>())
                if(source.clip && source.clip.name==clip && source.clip.samples>0 && source.isPlaying) return;
            throw new Exception("Missing cave sound "+clip);
        }

        void CheckQuietCave()
        {
            foreach(var source in world.GetComponentsInChildren<AudioSource>())
                if(source.transform.name=="Beneath the ruins" && source.isPlaying)
                    throw new Exception("Cave sound during mute or restore");
        }

        Quaternion quakePose;
        int vaultFrame;
        readonly System.Collections.Generic.HashSet<AudioClip> capturedCalls=new();

        SkinnedMeshRenderer ActiveWarden() =>
            Array.Find(world.GetComponentsInChildren<SkinnedMeshRenderer>(),skin=>skin.name=="Vault warden");

        Quaternion BossArm()
        {
            var skin=ActiveWarden();
            if(!skin || skin.bones.Length<10 || !skin.sharedMaterial.mainTexture)
                throw new Exception("Missing textured warden rig");
            return skin.transform.Find("Hips/Spine/Free arm").localRotation;
        }

        ProofAction CheckTrollCave()
        {
            void Press(string caption)
            {
                RefreshScreen();
                SubmitButton(hitLayer.Q<ScreenAction>(caption));
                RefreshScreen();
            }
            void Walk(int x,int z)
            {
                if(x==CaveTrail.ChestX && z==CaveTrail.ChestZ+1) CaveTap(world.CavePixel(x,z));
                else town.CaveMove(x,z);
                for(int n=0;n<600 && (Mathf.Abs(town.Cave.X-x)>.05f || Mathf.Abs(town.Cave.Z-z)>.05f);n++)
                    town.Tick(.05f);
                Advance(.1f);
                if(Mathf.Abs(town.Cave.X-x)>.06f || Mathf.Abs(town.Cave.Z-z)>.06f)
                    throw new Exception($"Cave route {x},{z} targeted {town.Cave.GoalX},{town.Cave.GoalZ} and reached {town.Cave.X},{town.Cave.Z}");
            }
            void Meet(int x,int z)
            {
                town.CaveMove(x,z);
                for(int n=0;n<300 && !(town.Cave.Enemy?.Windup>0);n++) town.Tick(.05f);
                Advance(.35f);
                if(!(town.Cave.Enemy?.Windup>0) || town.Cave.Enemy.Health!=3)
                    throw new Exception("Missing troll warning");
            }
            void Fight()
            {
                int before=town.Cave.Health;
                if(!town.CaveGuard()) throw new Exception("Guard");
                world.CaveFrame(town.Cave,.01f,false);
                world.CheckSpearGrip();
                Advance(.45f);
                UseSpearOrCollect();
                if(town.Cave.Enemy.Health!=1) throw new Exception("Counter");
                for(int tick=0;tick<10;tick++)
                {
                    Advance(.05f);
                    world.CheckSpearGrip();
                }
                UseSpearOrCollect();
                Advance(.5f);
                if(town.Cave.Health!=before || town.Cave.Ore==null) throw new Exception("Troll battle");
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
                    Steer(Vector2.right*36);
                    Advance(.05f);
                    var pixel=world.CavePixel(0,CaveTrail.StartZ);
                    Advance(.025f);
                    if(world.CavePixel(0,CaveTrail.StartZ).x>=pixel.x) throw new Exception("Intermediate walk frame");
                    world.CheckSpearGrip();
                    music=true;
                    UpdateMusic(FadeSeconds,true,true);
                    if(!playingDanger || !dangerTheme.isPlaying || dangerTheme.volume<=0 || tune.volume>0)
                        throw new Exception("Missing entrance score");
                    if(StickCentre!=new Vector2(70,H-70)) throw new Exception("Cave stick anchor");
                    Shot("CaveEntrance");
                    break;
                case 566 when scenario=="warden-pass":
                    Walk(21,15);
                    Walk(21,-18);
                    Walk(14,-18);
                    Walk(14,-24);
                    Shot("WardenPass");
                    break;
                case 567 when scenario=="warden-pass":
                    Walk(14,-33);
                    BossArm();
                    if(town.Cave.Enemy!=null || town.Cave.Health!=100 || town.Cave.Cleared!=0)
                        throw new Exception("Unsafe warden bypass");
                    Shot("WardenHall");
                    break;
                case 568 when scenario=="warden-pass":
                    Walk(CaveTrail.ChestX,CaveTrail.ChestZ+1);
                    if(!town.Cave.CanChallenge) throw new Exception("Warden requires kills");
                    Press("Challenge");
                    Press("Risk 6");
                    Advance(.05f);
                    CheckCall("WardenBellow");
                    if(!Save()) throw new Exception("Bypass checkpoint");
                    break;
                case 569 when scenario=="warden-pass":
                    StartValley(saved);
                    if(!paused || town.Cave.Trial!=TrollCave.Challenge.Fighting || town.Cave.Cleared!=0)
                        throw new Exception("Bypass restore");
                    break;
                case 566:
                    nature=true;
                    Meet(0,2);
                    CheckCall("TrollGrowl");
                    UpdateMusic(FadeSeconds,true,true);
                    if(!playingDanger || !dangerTheme.loop || !dangerTheme.isPlaying ||
                        dangerTheme.volume<=0 || tune.volume>0) throw new Exception("Troll music");
                    UpdateMusic(1,true,false);
                    if(dangerTheme.isPlaying) throw new Exception("Mute combat");
                    UpdateMusic(FadeSeconds,true,true);
                    if(!dangerTheme.isPlaying) throw new Exception("Resume combat");
                    UpdateMusic(.01f,false,true);
                    if(dangerTheme.isPlaying || !tune.loop) throw new Exception("Stop combat on title");
                    UpdateMusic(FadeSeconds,true,true);
                    if(!Save() || !saved.Town.Cave.Active) throw new Exception("Cave checkpoint");
                    Shot("TrollGuard");
                    break;
                case 567:
                    StartValley(saved);
                    int dayTick=town.DayTick,windup=town.Cave.Enemy.Windup;
                    Advance(2);
                    if(!paused || panel!=Panel.Cave || town.DayTick!=dayTick || town.Cave.Enemy.Windup!=windup)
                        throw new Exception("Combat paused on return");
                    paused=false;
                    Fight();
                    if(dayTick==town.DayTick) throw new Exception("Village froze");
                    UpdateMusic(.5f,true,true);
                    if(tune.volume>0 || !dangerTheme.isPlaying || dangerTheme.volume<=0) throw new Exception("Lost expedition score");
                    Shot("TrollOre");
                    break;
                case 568:
                    if(!town.TakeCaveOre()) throw new Exception("Collect ore");
                    Back();
                    UpdateMusic(.01f,true,true);
                    if(dangerTheme.isPlaying || tune.volume<=0) throw new Exception("Stop combat on retreat");
                    if(!world.View.enabled || town.Workers[town.Adventurer].Ore!=2)
                        throw new Exception("Keep troll ore on retreat");
                    if(scenario=="troll-cave") world.Turn(2,true);
                    BeginExpedition();
                    Walk(-2,2);
                    Shot("CaveFork");
                    break;
                case 569:
                    Walk(-12,-6);
                    town.Cave.Health=75;
                    UseSpearOrCollect();
                    if(!town.Cave.NearSpring || town.Cave.Health!=100) throw new Exception("Spring route");
                    Shot("CaveSpring");
                    break;
                case 570:
                    Walk(0,-9);
                    var spider=town.Cave.Guards[3];
                    for(int i=0;i<50 && spider.Windup<10;i++) town.Tick(.05f);
                    Advance(.05f);
                    if(spider.Windup==0) throw new Exception("Venom warning");
                    CheckCall("SpiderHiss");
                    if(scenario=="troll-cave")
                    {
                        world.CaveFrame(town.Cave,.01f,reduced,false);
                        CheckQuietCave();
                    }
                    CheckSpiders(2);
                    if(scenario=="vault")
                    {
                        Advance(spider.Windup*.05f+.001f);
                        if(town.Cave.VenomPool!=spider) throw new Exception("Missing venom pool");
                        Shot("VenomPool");
                    }
                    else
                    {
                        if(scenario=="troll-cave")
                        {
                            Advance(Mathf.Max(0,spider.Windup-9)*.05f);
                            if(Screen.width>Screen.height) world.CaveFrame(town.Cave,0,true);
                        }
                        Shot("CaveSpider");
                    }
                    break;
                case 571:
                    int purse=town.Coins;
                    UseSpearOrCollect();
                    Advance(.45f);
                    UseSpearOrCollect();
                    if(town.Coins!=purse+3) throw new Exception("Spider bounty");
                    Advance(2);
                    CheckSpiders(1);
                    Meet(10,-10);
                    Shot("MossTroll");
                    break;
                case 572:
                    Fight();
                    if(!town.TakeCaveOre()) throw new Exception("Collect vault ore");
                    Walk(CaveTrail.ChestX,CaveTrail.ChestZ+1);
                    Shot("CaveChest");
                    break;
                case 573 when scenario=="vault":
                    if(!town.Cave.CanChallenge) throw new Exception("Missing wager");
                    Press("Challenge");
                    if(!offeringWager || town.Cave.Trial!=TrollCave.Challenge.Available)
                        throw new Exception("Wager must wait for confirmation");
                    Press("Cancel");
                    if(offeringWager || !town.Cave.CanChallenge) throw new Exception("Cancel wager");
                    Press("Challenge");
                    Shot("VaultOffer");
                    break;
                case 574 when scenario=="vault":
                    if(vaultFrame==0) Press("Risk 6");
                    if(Environment.GetEnvironmentVariable("VALLEY_VAULT_FRAMES")=="1")
                    {
                        if(vaultFrame==100) return ProofAction.Finish;
                        var target=town.Cave.Guards[TrollCave.Warden];
                        if(!target.Quake && target.Recovery==9) town.CaveAction();
                        Advance(.05f);
                        foreach(var source in world.GetComponentsInChildren<AudioSource>())
                            if(source.transform.name=="Beneath the ruins" && source.isPlaying && capturedCalls.Add(source.clip))
                                Debug.Log($"Vault audio {vaultFrame} {source.clip.name} {source.volume}");
                        Shot($"Warden{vaultFrame++:D3}");
                        frame--;
                        break;
                    }
                    Advance(.05f);
                    CheckCall("WardenBellow");
                    Advance(1.70f);
                    if(!town.Cave.Enemy.Quake || town.Cave.Enemy.Windup==0 || town.CanCaveGuard)
                        throw new Exception("Quake warning");
                    Advance(Mathf.Max(0,town.Cave.Enemy.Windup-8)*.05f);
                    quakePose=BossArm();
                    if(!Save()) throw new Exception("Warden checkpoint");
                    CheckCall("VaultRoar");
                    Shot("VaultQuake");
                    break;
                case 575 when scenario=="vault":
                    StartValley(saved);
                    if(!paused || town.Cave.Trial!=TrollCave.Challenge.Fighting) throw new Exception("Restore warden");
                    if(Quaternion.Angle(BossArm(),quakePose)>1) throw new Exception("Lost quake on restore");
                    world.CaveFrame(town.Cave,0,true);
                    CheckQuietCave();
                    var stillQuake=BossArm();
                    paused=false;
                    var boss=town.Cave.Guards[TrollCave.Warden];
                    Advance(.05f);
                    CheckCall("VaultRoar");
                    Advance(boss.Windup*.05f);
                    CheckCall("QuakeCrash");
                    world.CaveFrame(town.Cave,.01f,reduced,false);
                    CheckQuietCave();
                    for(int i=0;i<100 && (boss.Quake || boss.Windup==0);i++) town.Tick(.05f);
                    Advance(.35f);
                    CheckCall("WardenSnarl");
                    if(Quaternion.Angle(BossArm(),quakePose)<35) throw new Exception("Indistinct threats");
                    world.CaveFrame(town.Cave,0,true);
                    if(Quaternion.Angle(BossArm(),stillQuake)<35) throw new Exception("Reduced motion threats");
                    world.CaveFrame(town.Cave,0,reduced);
                    Shot("VaultClub");
                    break;
                case 576 when scenario=="vault":
                    Advance(town.Cave.Enemy.Windup*.05f);
                    CheckCall("ClubThud");
                    Shot("VaultImpact");
                    break;
                case 577 when scenario=="vault":
                    if(!town.CaveAction()) throw new Exception("Hit exposed boss");
                    Advance(.05f);
                    CheckCall("WardenGrunt");
                    Advance(15);
                    if(ActiveWarden()) throw new Exception("Warden outside cave");
                    var runa=town.Workers[town.Adventurer];
                    if(panel!=Panel.Map || !saved.Town.ValidCave() || !saved.Town.Cave.Defeated ||
                        saved.Town.Cave.Prize!=6 || runa.Ore!=4 || runa.FootX!=town.Sites[0].GateX || runa.FootZ!=town.Sites[0].GateZ)
                        throw new Exception($"Defeat panel={panel} saved={saved.Town.Cave.Defeated} prize={saved.Town.Cave.Prize} ore={runa.Ore} at {runa.FootX},{runa.FootZ}");
                    Shot("CaveReturn");
                    break;
                case 573:
                    int coins=town.Coins;
                    Press("Take 12");
                    if(town.Coins!=coins+12 || !saved.Town.Cave.ChestOpen) throw new Exception("Cave coins");
                    Shot("CaveReward");
                    break;
                case 574:
                    StartValley(saved);
                    if(town.CaveAction() || town.Workers[town.Adventurer].Ore!=4)
                        throw new Exception("Repeat loot");
                    Back();
                    if(!town.AtSecret(Secret.Ruins) || !town.ExploreRuins(false)) throw new Exception("Vault still available");
                    ReadRumour(3);
                    Shot("CaveClear");
                    break;
                case 575:
                    BeginExpedition();
                    Walk(0,2);
                    if(!town.Cave.Active || town.Cave.Enemy!=null || town.Cave.Ore!=null)
                        throw new Exception("Cleared cave");
                    Back();
                    Debug.Log("VALLEY trolls, spear, retreat, ore, chest and checkpoint passed");
                    break;
                default: return ProofAction.Finish;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
