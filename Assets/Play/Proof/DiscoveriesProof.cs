#if VALLEY_PROOF
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        ProofAction CheckSoloTrails(int step)
        {
            if(step<=2) return CheckMeadow(step);
            switch(step)
            {
                case 3:
                    GuestAction("Journal");
                    Shot("Trails");
                    break;
                case 4:
                    GuestAction("Explore rumours");
                    for(int i=0;i<Town.LeadCount && CurrentClue.Kind!=Secret.Ruins;i++) GuestAction("›");
                    if(CurrentClue.Kind!=Secret.Ruins) throw new Exception("Find arch");
                    Shot("BrokenArch");
                    break;
                case 5:
                    GuestAction("Follow the rumour");
                    for(int i=0;i<2400 && town.HasTarget;i++) Advance(.05f);
                    if(!town.AtSecret(Secret.Ruins) || town.Cave.Active) throw new Exception("Approach without fighting");
                    world.Focus(CurrentClue.X,CurrentClue.Z);
                    world.Size=zoom=narrow ? 4.7f : 3.2f;
                    world.Refresh(0,true);
                    Shot("AtArch");
                    break;
                case 6:
                    Pick(world.SecretPixel(CurrentClue));
                    if(panel!=Panel.Rumour) throw new Exception("Inspect known arch");
                    Shot("Invitation");
                    break;
                case 7:
                    GuestAction("Enter troll cave");
                    if(!town.Cave.Active || !Save()) throw new Exception("Save solo cave");
                    Shot("Descent");
                    break;
                case 8:
                    StartValley(saved);
                    if(panel!=Panel.Cave || !paused || !town.Cave.Active) throw new Exception("Resume in safety");
                    Shot("Restored");
                    break;
                case 9:
                    GuestAction("Resume");
                    if(!town.CaveMove(0,2)) throw new Exception("Cross the threshold");
                    for(int i=0;i<480 && town.Cave.Active;i++) Advance(.05f);
                    if(!town.Cave.Defeated || !town.SeekingHome || town.Timber!=1 || !Save()) throw new Exception("Return with pack");
                    Shot("MeadowReturn");
                    break;
                case 10:
                    StartValley(saved);
                    CheckDock();
                    GuestAction("Journal");
                    GuestAction("Explore rumours");
                    for(int i=0;i<Town.LeadCount && CurrentClue.Kind!=Secret.Cabin;i++) GuestAction("›");
                    GuestAction(town.Known(CurrentClue.X,CurrentClue.Z) ? "Walk there" : "Follow the rumour");
                    for(int i=0;i<2400 && town.HasTarget;i++) Advance(.05f);
                    if(!town.AtSecret(Secret.Cabin)) throw new Exception("Walk to cabin");
                    break;
                case 11:
                    GuestAction("Journal");
                    GuestAction("Explore rumours");
                    for(int i=0;i<Town.LeadCount && CurrentClue.Kind!=Secret.Cabin;i++) GuestAction("›");
                    GuestAction("Enter cabin");
                    if(panel!=Panel.Room || visit.Ruin!=town) throw new Exception("Visit the hunter");
                    Shot("LostCabin");
                    break;
                case 12:
                    GuestAction("Outside");
                    CheckDock();
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckChestScale(int step)
        {
            if(step<=9) return CheckCabinLife(step);
            switch(step)
            {
                case 10:
                    RoomTap(world.ChestLidPixel(79));
                    if(selectedFurniture!=79) throw new Exception("Select small chest by its lid");
                    Shot("CabinChest");
                    break;
                case 11:
                    GuestAction("Open chest");
                    var w=town.Workers[town.Player];
                    int log=Array.FindIndex(w.Slots,s=>s.Good==Good.Log);
                    if(panel!=Panel.Chest || visit.Shared || visit.ChestSlots.Length!=Town.PackSize ||
                        !town.TransferChest(true,log,false,visit) || !town.TransferChest(false,0,false,visit))
                        throw new Exception("Cabin chest exchange");
                    Shot("PrivateExchange");
                    break;
                case 12:
                    Back();
                    Back();
                    chosenValley=Valley.Meadow;
                    difficulty=Difficulty.Easy;
                    StartGuidedProof();
                    ScoutSecret(Secret.Chest);
                    break;
                case 13:
                    var prize=town.SecretAt(Secret.Chest);
                    world.Focus(prize.X,prize.Z);
                    world.Size=zoom=Mathf.Max(1.7f,1.02f/Aspect);
                    world.Refresh(0,true);
                    Shot("Cache");
                    break;
                case 14:
                    FinishFind(Secret.Chest);
                    if(!town.TreasureTaken) throw new Exception("Open cache");
                    Shot("EmptyCache");
                    break;
                case 15:
                    StartValley(null,Town.InhabitedVillage(9,Difficulty.Normal,true));
                    BeginExpedition(true);
                    var cave=town.Cave;
                    cave.PreviousX=cave.X=CaveTrail.ChestX;
                    cave.PreviousZ=cave.Z=CaveTrail.ChestZ+1;
                    Advance(.1f);
                    if(!cave.Active || !cave.AtVault) throw new Exception("Vault visit");
                    Shot("Vault");
                    break;
                case 16:
                    if(!town.CaveAction() || !town.Cave.ChestOpen) throw new Exception("Open vault");
                    Advance(.1f);
                    Shot("OpenVault");
                    break;
                case 17:
                    StartSettlementProof();
                    EnterRoom(town.Sites[0]);
                    RoomTap(world.ChestLidPixel(visit.House.StoreCell));
                    if(selectedFurniture!=visit.House.StoreCell) throw new Exception("Select public lid");
                    Shot("SharedChest");
                    break;
                case 18: case 19:
                    steering=step==18;
                    if(steering) Steer(Vector2.right*36);
                    else stickInput=Vector2.zero;
                    RefreshScreen();
                    var expected=W/2-182>=136 ? new Vector2(70,H-70) : new Vector2(76,H-167);
                    if(StickCentre!=expected || steering && thumb.x!=36) throw new Exception("Anchor room joystick");
                    Shot(steering ? "RoomDrag" : "RoomRelease");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckDiscoveries()
        {
            switch(frame)
            {
                case 450:
                    int seen=town.DiscoveryRevision;
                    FinishFind(Secret.Rune,RuneGift.Sight);
                    if(town.DiscoveryRevision==seen || saved?.Town.Rune!=RuneGift.Sight)
                        throw new Exception("Rune discovery");
                    StartValley(saved);
                    ScoutSecret(Secret.Chest);
                    return ProofAction.Hold;
                case 451:
                    ReadRumour(rumour);
                    var prize=CurrentClue;
                    int inPack=town.Workers[town.Controlled].Count(prize.Loot);
                    FinishFind(Secret.Chest);
                    if(town.Workers[town.Controlled].Count(prize.Loot)!=inPack+prize.Amount || !saved.Town.TreasureTaken)
                        throw new Exception("Outdoor chest");
                    Pick(world.SecretPixel(prize));
                    if(panel!=Panel.Rumour || !town.ClaimedSecret(CurrentClue.Kind)) throw new Exception("Revisit coffer");
                    Back();
                    Shot("EmptyCoffer");
                    return ProofAction.Hold;
                case 452:
                    ScoutSecret(Secret.Cabin);
                    frame=457;
                    return ProofAction.Hold;
                case 458:
                    OpenRoom(town.EnterRuin());
                    if(visit?.Ruin!=town || town.CabinSearched) throw new Exception("Cabin entry");
                    frame=452;
                    Shot("LostCabin");
                    return ProofAction.Hold;
                case 453:
                    FinishFind(Secret.Cabin);
                    Advance(.05f);
                    Shot("CabinFind");
                    return ProofAction.Hold;
                case 454:
                    Back();
                    StartValley(saved);
                    if(!town.CabinSearched || !town.TreasureTaken || town.Rune!=RuneGift.Sight ||
                        !town.AtSecret(Secret.Cabin) || town.SearchSecret(Secret.Cabin,town.EnterRuin()))
                        throw new Exception("Discovery restore");
                    Debug.Log("VALLEY three discoveries, four bearings and single rewards passed");
                    OpenRoom(town.EnterRuin());
                    RecoverLantern();
                    if(town.LanternCount()!=1) throw new Exception("Cabin lantern");
                    Shot("LanternFound");
                    frame=458;
                    return ProofAction.Hold;
                case 459:
                    Back();
                    var finder=town.Workers[town.Controlled];
                    if(!town.SelectSlot(finder.Selected) || town.ScoutRange(finder)!=10 || !Save())
                        throw new Exception("Equip lantern");
                    StartValley(saved);
                    var scout=town.Workers[town.Controlled];
                    if(town.ScoutRange(scout)!=10 || town.TakeLantern(town.EnterRuin()))
                        throw new Exception("Lantern recovery");
                    Open(Panel.Pack);
                    Shot("LanternPack");
                    frame=454;
                    Debug.Log("VALLEY lantern equip and recovery passed");
                    return ProofAction.Hold;
                case 455: case 456:
                    StartSettlementProof(frame==455 ? Valley.Pine : Valley.Crown);
                    ScoutSecret(Secret.Cabin);
                    return ProofAction.Hold;
                case 457:
                    difficulty=Difficulty.Easy;
                    BeginRunaProof(false);
                    if(!Save()) throw new Exception("Hero checkpoint");
                    var invalidRole=ValleySave.Parse(JsonUtility.ToJson(saved));
                    invalidRole.Town.Controlled=0;
                    if(ValleySave.Parse(JsonUtility.ToJson(invalidRole))!=null)
                        throw new Exception("Accepted villager control");
                    invalidRole.Town.Controlled=invalidRole.Town.Adventurer;
                    invalidRole.Town.Player=0;
                    if(ValleySave.Parse(JsonUtility.ToJson(invalidRole))!=null)
                        throw new Exception("Accepted villager ownership");
                    StartValley(saved);
                    if(!town.GuidingHero || town.Player!=town.Adventurer || town.Workers.Count!=9)
                        throw new Exception("Hero opening restore");
                    RequestVillage();
                    ShowPost();
                    VisitPost();
                    Advance(28);
                    if(!town.AtPost) throw new Exception("Post walk");
                    FrameWorkshop(town.PostX,Town.PostZ+.12f,2.7f);
                    for(int turnPost=0;turnPost<4;turnPost++)
                    {
                        world.Turn(1);
                        Pick(world.PostPixel);
                        if(panel!=Panel.Post) throw new Exception("Post pick "+turnPost);
                        Back();
                    }
                    toast="";
                    Shot("TradingPost");
                    frame=459;
                    return ProofAction.Hold;
            }
            return ProofAction.Advance;
        }
    }
}
#endif
