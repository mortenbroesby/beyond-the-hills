#if UNITY_STANDALONE_OSX && !VALLEY_PROFILE
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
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
                    autoBuild=false;
                    BeginValley();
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
