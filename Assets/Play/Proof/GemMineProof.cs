#if VALLEY_PROOF
using System;
using System.IO;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        internal Mesh StoneStudy(int shape)
        {
            if(shape==1) return ShaftCover();
            var tone=Color.Lerp(Dye(Strata[0]),Dye(0x747582),.45f);
            if(shape==0) Fin(Vector3.zero,Quaternion.identity,1.45f,tone,true);
            else Shelf(Vector3.zero,Quaternion.identity,1.22f,tone,true);
            return Join(shape==0 ? "Fin" : "Shelf");
        }
    }

    public sealed partial class ValleyWorld
    {
        internal void CheckStones(string folder)
        {
            var root=new GameObject("Mine stone comparison");
            var camera=root.AddComponent<Camera>();
            var target=new RenderTexture(1280,720,24) {antiAliasing=4};
            var pixels=new Texture2D(1280,720,TextureFormat.RGB24,false);
            var active=RenderTexture.active;
            var study=new Material(caveStone);
            try
            {
                camera.enabled=false;
                camera.orthographic=true;
                camera.orthographicSize=1.04f;
                camera.targetTexture=target;
                camera.cullingMask=1<<30;
                camera.clearFlags=CameraClearFlags.SolidColor;
                camera.backgroundColor=new Color(.91f,.875f,.78f);
                study.SetVector("_Resident",new Vector4(2.8f,0,1.5f,1));
                study.SetFloat("_Adaptation",0);
                study.SetVectorArray("_Lamps",new[]{new Vector4(-2,2,2,1),new Vector4(2,2,2,1),
                    Vector4.one*50,Vector4.one*50,Vector4.one*50,Vector4.one*50,Vector4.one*50,Vector4.one*50});
                var centre=Vector3.up*600;
                foreach(int shape in new[]{0,1,2})
                {
                    var mesh=new BuildingModel().StoneStudy(shape);
                    var sample=Draw("Stone",mesh,study);
                    sample.gameObject.layer=30;
                    sample.transform.position=centre;
                    foreach(bool side in new[]{false,true})
                    {
                        camera.transform.position=centre+Vector3.up*.71f+(side ? Vector3.left : Vector3.forward)*6;
                        camera.transform.LookAt(centre+Vector3.up*.59f);
                        camera.Render();
                        RenderTexture.active=target;
                        pixels.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
                        File.WriteAllBytes(Path.Combine(folder,"Stone"+shape+(side ? "Side" : "Front")+".png"),pixels.EncodeToPNG());
                    }
                    sample.enabled=false;
                    Destroy(sample.gameObject);
                    Destroy(mesh);
                }
            }
            finally
            {
                RenderTexture.active=active;
                camera.targetTexture=null;
                Destroy(target); Destroy(pixels); Destroy(root); Destroy(study);
            }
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
            if(!c.Floor.Open(x,z)) throw new Exception($"Blocked proof position {x},{z}");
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

        ProofAction CheckGemMine(int step)
        {
            if(step==1)
            {
                StartValley(null,Town.NewJourney(9));
                WalkIntoCave();
                Advance(.2f);
                if(W>H) world.CheckStones(folder);
                Shot("Entrance");
                return ProofAction.Hold;
            }
            var c=town.Cave;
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
                        Shot("Seam"+level);
                        break;
                    case 1:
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
                        Shot(c.Floor.HasDown ? "Ladder"+level : "CrystalChamber");
                        break;
                    case 3:
                        ClearShaft();
                        if(c.Floor.HasDown)
                        {
                            GuestAction("Climb down");
                            if(c.Level!=level+1) throw new Exception("No descent");
                            if(level==1)
                            {
                                GuestAction("Climb up");
                                if(c.Covered || c.Level!=level) throw new Exception("Lost cleared ladder");
                                GuestAction("Climb down");
                            }
                            // Sample each inherited outdoor bearing and one intermediate angle.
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
                    GuestAction("Leave");
                    if(c.Active || !town.AtSecret(Secret.Ruins)) throw new Exception("Surface");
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
