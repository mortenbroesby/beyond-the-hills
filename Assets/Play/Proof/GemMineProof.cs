#if VALLEY_PROOF
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        internal void CheckApproach(GemMine mine)
        {
            foreach(var part in new[]{mineProps,mineRails,mineDetails,spiders[0],lanterns[0],mineShaft,mineCover,seams[0],galleries[0]})
            {
                var mesh=part.GetComponent<MeshFilter>().sharedMesh;
                if(!mesh || mesh.vertexCount>=65535 || mesh.vertexCount==0) throw new Exception("Invalid mine mesh "+part.name);
                Debug.Log($"Mine mesh {part.name}: {mesh.vertexCount} vertices, {mesh.GetIndexCount(0)/3} triangles");
            }
            float before=caveTime;
            CaveFrame(mine,.2f,true);
            if(caveTime!=before || spiders[0].gameObject.activeSelf) throw new Exception("Reduced motion in mine");
            CaveFrame(mine,.19f,false);
            var first=spiders[0].localPosition;
            CaveFrame(mine,.48f,false);
            if(first==spiders[0].localPosition || spiders.Length<3) throw new Exception("No climbing");
            foreach(var spider in spiders)
            {
                if(!spider.gameObject.activeSelf || spider.localScale.x>.25f || spider.up.y>=.9999f)
                    throw new Exception("Spider fit");
            }
        }

        internal void FrameClimbers()
        {
            var point=cavern.position+spiderPaths[1].rim+spiderPaths[1].uphill*.34f;
            caveCamera.transform.position=point-caveCamera.transform.forward*15;
            caveCamera.orthographicSize=.58f;
        }

        internal void ApproachRock()
        {
            Scurry(spiderPaths[1].rim,.2f,false);
            if(retreat[1]<=0) throw new Exception("No retreat");
            Scurry(spiderPaths[1].rim,1,false);
        }

        internal void CheckSpring(GemMine mine)
        {
            var spot=mine.Floor.Deposits[0];
            var bank=new Vector3(spot.x,0,spot.z+1.42f);
            if(SpringProximity(bank)<=SpringProximity(bank+Vector3.right*6) ||
                SpringProximity(bank+Vector3.right*6)<=0) throw new Exception("Spring falloff");
            CaveFrame(mine,.2f,true,false);
            if((trickle && trickle.isPlaying) || caveStone.GetFloat("_RingAge")<3)
                throw new Exception("Quiet spring");
            CaveFrame(mine,3.5f,false,true);
            if(!trickle || !trickle.isPlaying || trickle.volume<.5f || stillness<.99f)
                throw new Exception("Resting by the spring "+stillness);
            CaveFrame(mine,.86f,false,true);
        }

        internal void CheckRetreat()
        {
            foreach(var spider in spiders)
                if(spider.gameObject.activeSelf) throw new Exception("Retreat did not finish");
        }

        internal void FrameMineLight(bool close)
        {
            var point=close ? lanterns[^1].position : caveHero.position+Vector3.up*1.1f;
            caveCamera.transform.position=point-caveCamera.transform.forward*15;
            caveCamera.orthographicSize=close ? .83f : 2.65f;
        }
    }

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
                    MinePosition(-3,13);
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
                    if(!town.Cave.Mined(2)) throw new Exception("Mine once");
                    Back();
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
                    GuestAction("Gem mine");
                    if(!town.HasTarget || town.Cave.Active || !Personal || !Save()) throw new Exception("Start walking");
                    StartValley(saved);
                    if(!town.HasTarget || town.Cave.Active) throw new Exception("Restore walk");
                    FinishDungeonWalk();
                    if(!town.AtSecret(Secret.Ruins) || town.Cave.Active) throw new Exception("Wait at arch");
                    GuestAction("Map");
                    Shot("AtArch");
                    break;
                case 3:
                    GuestAction("Enter gem mine");
                    if(panel!=Panel.Cave || !Personal || !saved.Town.Cave.Active) throw new Exception("Enter after walking");
                    StartValley(saved);
                    if(!paused || panel!=Panel.Cave) throw new Exception("Restore paused");
                    Back();
                    if(!Personal || town.Workers[0].X!=0 || town.Workers[0].Z!=1 || !world.View.enabled) throw new Exception("Return before camp");
                    if((world.Centre-Headroom-new Vector2(0,1)).sqrMagnitude>1)
                        throw new Exception("Stale camera after exit");
                    Shot("ReturnHome");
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
                    Shot("MineMap");
                    break;
                case 5:
                    GuestAction("Walk to gem mine");
                    if(!Personal || !town.HasTarget || town.Cave.Active) throw new Exception("Guide Runa from Village");
                    FinishDungeonWalk();
                    if(!town.AtSecret(Secret.Ruins) || town.Cave.Active) throw new Exception("Find arch");
                    BeginExpedition();
                    if(panel!=Panel.Cave || saved.Overview) throw new Exception("Enter from arch");
                    Shot("MineArrival");
                    break;
                case 6:
                    Back();
                    BeginVillageProof(true);
                    if(!town.SendHero(town.Adventurer,0)) throw new Exception("Start scouting trip");
                    OpenAtlas();
                    RefreshScreen();
                    if(hitLayer.Q<ScreenAction>("Gem mine")!=null || town.CanGuideRunaToLandmark)
                        throw new Exception("Scout unavailable");
                    Shot("MineAway");
                    break;
            }
            return ProofAction.Hold;
        }

        void MinePosition(float x,float z)
        {
            var c=town.Cave;
            if(!c.Open(x,z)) throw new Exception($"Blocked proof position {x},{z}");
            c.PreviousX=c.X=x;
            c.PreviousZ=c.Z=z;
            Advance(.05f);
        }

        void ClearShaft()
        {
            if(!town.Cave.Covered) return;
            GuestAction("Break rock");
            Advance(4);
            if(town.Cave.Covered) throw new Exception("Cover remained");
        }

        ProofAction CheckMineHeader(int step)
        {
            switch(step)
            {
                case 1:
                    StartValley(null,Town.NewJourney(9));
                    WalkIntoCave();
                    CheckNavigationRow();
                    GuestAction("Pack");
                    if(minePage!=MinePage.Runa) throw new Exception("Mine pack");
                    GuestAction("Back");
                    GuestAction("Chart");
                    if(minePage!=MinePage.Chart) throw new Exception("Mine chart");
                    GuestAction("Back");
                    GuestAction("Actions"); GuestAction("Gemstones"); GuestAction("Runa’s pack");
                    GuestAction("Back"); GuestAction("Back");
                    if(panel!=Panel.CaveBook || minePage!=MinePage.Actions) throw new Exception("Lost mine actions");
                    Shot("Actions"); break;
                case 2:
                    GuestAction("Back");
                    if(panel!=Panel.Cave || !town.Cave.AtArrival || !town.Cave.Ready) throw new Exception("Dock moved Runa");
                    foreach(string command in new[]{"Return home","Pause"})
                    {
                        var key=hitLayer.Q<ScreenAction>(command) ?? throw new Exception("Missing "+command);
                        var bounds=key.key.Item1;
                        float top=W>=850 ? 6 : 71;
                        if(bounds.y+1!=top+8 || bounds.yMax-4!=top+50)
                            throw new Exception("Align mine controls inside the header");
                    }
                    int slot=0;
                    float pitch=(DockWidth-8)/3;
                    foreach(string name in new[]{"Pack","Actions","Chart"})
                    {
                        var shortcut=hitLayer.Q<ScreenAction>(name);
                        if(shortcut==null || shortcut.key.Item1!=new Rect(DockLeft+5+pitch*slot++,H-75,pitch-2,62))
                            throw new Exception("Mine needs field shortcut "+name);
                    }
                    Shot("Arrival"); break;
                case 3:
                    GuestAction("Map"); Shot("Chart"); break;
                case 4:
                    GuestAction("Back"); GuestAction("Journal"); Shot("Journal"); break;
                case 5:
                    GuestAction("Runa’s pack");
                    if(panel!=Panel.CaveBook || minePage!=MinePage.Runa) throw new Exception("Pack from gemstones");
                    Shot("Runa"); break;
                case 6:
                    GuestAction("Back");
                    if(panel!=Panel.CaveBook || minePage!=MinePage.Gems) throw new Exception("Back to gemstones");
                    GuestAction("Back"); GuestAction("Settings");
                    if(panel!=Panel.Settings) throw new Exception("Mine settings");
                    Shot("Settings"); break;
                case 7:
                    Back(); GuestAction("Sky clock"); Shot("Clock"); break;
                case 8:
                    GuestAction("Pause");
                    if(panel!=Panel.Cave || !paused || !town.Cave.AtArrival || !town.Cave.Ready)
                        throw new Exception("Header changed expedition");
                    Shot("Paused"); break;
                case 9:
                    GuestAction("Resume");
                    MinePosition(2,18);
                    if(ShowProofStick) { steering=true; Steer(Vector2.right*36); }
                    Shot("Threshold"); break;
                case 10:
                    steering=false; stickInput=Vector2.zero;
                    GuestAction("Return home");
                    if(town.Cave.Active || panel!=Panel.Map) throw new Exception("Return from expedition");
                    Shot("Returned"); break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckGemMine(int step)
        {
            if(step==1)
            {
                StartValley(null,Town.NewJourney(9));
                WalkIntoCave();
                Advance(.2f);
                Shot("Entrance");
                return ProofAction.Hold;
            }
            var c=town.Cave;
            if(step==2)
            {
                UpdateMusic(FadeSeconds,true,true);
                if(!mineSong || !mineSong.loop || !mineSong.isPlaying || mineBlend<.99f || mineSong.volume<=0)
                    throw new Exception("Missing mine music");
                MinePosition(0,c.Floor.UpZ-2.52f);
                world.CheckApproach(c);
                world.InteriorCamera(true).orthographicSize=2.3f;
                Shot("DryTrack");
                return ProofAction.Hold;
            }
            if(step==3)
            {
                world.FrameClimbers();
                Shot("Climbers");
                return ProofAction.Hold;
            }
            if(step>3) step--;
            if(step==3)
            {
                UpdateMusic(1,true,false);
                if(mineSong.isPlaying || mineBlend!=0) throw new Exception("Mine mute");
                UpdateMusic(FadeSeconds,true,true);
                world.CaveFrame(c,1,false);
                world.ApproachRock();
                world.CheckRetreat();
                world.InteriorCamera(true).orthographicSize=2.3f;
                Shot("AfterRetreat");
                return ProofAction.Hold;
            }
            if(step==4 || step==5)
            {
                var a=c.Floor.RoutePoints[0];
                var b=c.Floor.RoutePoints[1];
                if(step==4) MinePosition(Mathf.Lerp(a.x,b.x,.72f),Mathf.Lerp(a.z,b.z,.72f));
                else MinePosition(c.Floor.DownX,c.Floor.DownZ+1);
                world.FrameMineLight(step==5);
                Shot(step==5 ? "Lantern" : "TimberSet");
                return ProofAction.Hold;
            }
            // Stay in the fifth bay for one frame after working the seam.
            if(step==24)
            {
                Advance(4);
                world.CheckSpring(c);
                world.InteriorCamera(true).orthographicSize=3.15f;
                Shot("Spring");
                return ProofAction.Hold;
            }
            step-=step>24 ? 5 : 4;
            if(step<=25)
            {
                int level=(step-2)/4;
                if(c.Level!=level || !c.Active) throw new Exception("Wrong floor "+c.Level);
                switch((step-2)%4)
                {
                    case 0:
                        var d=c.Floor.Deposits[0];
                        MinePosition(d.x+1,d.z);
                        if(c.VeinGem!=level) throw new Exception("Missed gem");
                        if(level==0)
                        {
                            GuestAction("Pause");
                            if(!paused || hitLayer.Q<ScreenAction>("Mine quartz")!=null) throw new Exception("Pause in cave");
                            GuestAction("Pack"); GuestAction("Back");
                            if(!paused || !c.Ready || c.VeinGem!=level) throw new Exception("Pack changed paused seam");
                            GuestAction("Resume");
                            if(paused) throw new Exception("Resume in cave");
                            var mine=hitLayer.Q<ScreenAction>("Mine quartz");
                            if(mine==null || mine.key.Item1!=FieldRow(DockLeft,H-150,DockWidth) ||
                                artLayer.Q<GamePlate>(className:"field-command")==null)
                                throw new Exception("Use the outdoor action row for mining");
                        }
                        if(ShowProofStick)
                        {
                            steering=level==1;
                            if(steering)
                            {
                                Steer(Vector2.right*36);
                                Advance(.05f);
                            }
                            if(StickCentre!=new Vector2(70,H-70) || StickCentre.x+61>DockLeft)
                                throw new Exception("Cave stick overlaps the action");
                        }
                        Shot("Seam"+level);
                        break;
                    case 1:
                        steering=false;
                        GuestAction("Mine "+GemMine.GemNames[level].ToLowerInvariant());
                        Advance(.5f);
                        if(c.ExtractionTicks==0) throw new Exception("No pick stroke");
                        world.InteriorCamera(true).orthographicSize=2.35f;
                        Shot("Pick"+level);
                        break;
                    case 2:
                        Advance(4);
                        if(c.FoundCount!=level+1 || c.Gems[level]!=1) throw new Exception("Gem record");
                        MinePosition(c.Floor.DownX,c.Floor.DownZ+1);
                        if(level==3 && c.Covered)
                        {
                            world.InteriorCamera(true).orthographicSize=2.65f;
                            Shot("LooseRock");
                            break;
                        }
                        ClearShaft();
                        if(level==0) world.InteriorCamera(true).orthographicSize=1.96f;
                        Shot(c.Floor.HasDown ? "Ladder"+level : "CrystalChamber");
                        break;
                    case 3:
                        ClearShaft();
                        if(c.Floor.HasDown)
                        {
                            GuestAction("Climb down");
                            if(c.Level!=level+1) throw new Exception("No descent");
                            // Vary the outdoor bearing without turning the gallery away from the door.
                            if(c.Level>=2)
                            {
                                world.RotateMap(c.Level==5 ? 135 : 90);
                                world.ShowCave(town.Workers[town.Adventurer]);
                            }
                            MinePosition(c.Floor.TrolleyX*.54f,c.Floor.UpZ-1.6f);
                            if(c.Level==2) world.InteriorCamera(true).orthographicSize=2.85f;
                            Shot("Arrival"+c.Level);
                        }
                        else
                        {
                            if(!Save()) throw new Exception("Mine save");
                            StartValley(saved);
                            if(!paused || town.Cave.FoundCount!=GemMine.Levels) throw new Exception("Collection restore");
                            Shot("Restored");
                        }
                        break;
                }
                return ProofAction.Hold;
            }
            switch(step)
            {
                case 26:
                    GuestAction("Return home");
                    UpdateMusic(FadeSeconds,true,true);
                    if(mineBlend!=0 || mineSong.isPlaying) throw new Exception("Music after home");
                    if(c.Active || town.Workers[0].X!=0 || town.Workers[0].Z!=1) throw new Exception("Surface");
                    GuestAction("Journal");
                    GuestAction("Gemstones");
                    Shot("Collection");
                    break;
                case 27:
                    GuestAction("Gem trading");
                    GuestAction("Visit post");
                    FinishDungeonWalk();
                    if(!town.AtPost) throw new Exception("Missed post");
                    GuestAction("Journal");
                    GuestAction("Gemstones");
                    GuestAction("Gem trading");
                    Shot("Sales");
                    break;
                case 28:
                    int coins=town.Coins;
                    GuestAction("Sell · 1 coin");
                    if(town.Coins!=coins+1 || c.Gems[0]!=0 || !c.Found(0) || town.CanSellGem(0))
                        throw new Exception("Last sale");
                    Shot("Sold");
                    break;
                case 29:
                    StartValley(saved);
                    if(town.Cave.Gems[0]!=0 || town.Cave.FoundCount!=GemMine.Levels)
                        throw new Exception("Lost discovery after sale");
                    ShowInnPage(InnPage.Gems);
                    Shot("Remembered");
                    break;
                case 30: return ProofAction.Finish;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
