#if UNITY_STANDALONE_OSX && !VALLEY_PROFILE
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        ProofAction CheckTradeAndContracts()
        {
            switch(frame)
            {
                case 460:
                    ShowPost();
                    town.SetStock(Good.Log,3);
                    town.SetStock(Good.Stone,0);
                    Exchange(Good.Log,false);
                    Exchange(Good.Log,false);
                    Exchange(Good.Log,false);
                    Exchange(Good.Stone,true);
                    if(Purse!="1 coin" || town.Available(Good.Stone)!=1) throw new Exception("Timber trade");
                    Shot("PostPrices");
                    return ProofAction.Hold;
                case 461:
                    GuideRuna();
                    if(!Personal || town.Adventurer<0 || town.Controlled!=town.Adventurer) throw new Exception("Runa");
                    StartValley(saved);
                    if(town.Coins!=1 || town.Adventurer<0 || town.Controlled!=town.Adventurer ||
                        !HasPortrait(Worker.HeroFace) || town.Workers.Count!=9 || town.MoveTo(0,1)!="") throw new Exception("Guest restore");
                    Advance(28);
                    if(!town.AtHall) throw new Exception("Guest walk");
                    toast="";
                    Shot("Runa");
                    return ProofAction.Hold;
                case 462:
                    Magnify(.01f);
                    if(!WalkingMode || !town.GuidingHero || zoom!=24) throw new Exception("Wide hero control");
                    RequestVillage();
                    if(Personal || town.GuidingHero) throw new Exception("Explicit hero handoff");
                    Debug.Log("VALLEY wide steering, tap, restore and explicit role switches passed");
                    OpenAtlas();
                    if(candidateFace!=Worker.HeroFace || town.Workers[town.Adventurer].Task!=Work.Standby || !Save())
                        throw new Exception("Guest release");
                    Shot("HeroOrders");
                    return ProofAction.Hold;
                case 463:
                    Debug.Log("VALLEY trading post, coins, hero and lodging passed");
                    follow=town.Adventurer;
                    PlayAs();
                    if(town.MoveTo(0,5)!="") throw new Exception("Hero walk");
                    Advance(6);
                    for(int settle=0;settle<8;settle++) Advance(.05f);
                    toast="";
                    break;
                case 464: case 465: case 466: case 467:
                    world.Turn(1);
                    var heroFeet=world.Feet(town.Workers[town.Adventurer]);
                    var heroAxis=world.View.transform.forward;
                    world.Focus(heroFeet.x+heroAxis.x*.48f,heroFeet.y-heroAxis.z*.48f);
                    world.Size=zoom=narrow ? 1.48f : 1.03f;
                    Shot("RunaTurn"+(frame-464));
                    return ProofAction.Hold;
                case 468:
                    ReadBoard();
                    Back();
                    if(town.Contract!=ContractState.Open) throw new Exception("Reading signs a parcel");
                    VisitPost();
                    Advance(28);
                    if(!town.AtPost || !town.GuidingHero) throw new Exception("Hero at post");
                    ReadBoard();
                    Shot("MerchantNotice");
                    return ProofAction.Hold;
                case 469:
                    SignParcel();
                    if(town.Contract!=ContractState.Carrying || town.Coins!=1 || !Save())
                        throw new Exception("Signing");
                    RequestVillage();
                    if(!Save()) throw new Exception("Village parcel save");
                    StartValley(saved);
                    GuideRuna();
                    if(!town.GuidingHero || town.Contract!=ContractState.Carrying) throw new Exception("Lost parcel");
                    WalkParcel();
                    Advance(28);
                    if(!town.AtHall || town.Coins!=1 || town.HeroReputation!=0) throw new Exception("Premature delivery");
                    toast="";
                    Shot("HeroDelivery");
                    return ProofAction.Hold;
                case 470:
                    HandInParcel();
                    if(town.Coins!=3 || town.HeroReputation!=1 || town.Contract!=ContractState.Paid)
                        throw new Exception("Contract reward");
                    Shot("HeroStanding");
                    return ProofAction.Hold;
                case 471:
                    StartValley(saved);
                    if(town.Coins!=3 || town.HeroReputation!=1 || town.DeliverParcel() ||
                        town.Contract!=ContractState.Paid) throw new Exception("Repeat reward");
                    Debug.Log("VALLEY sealed contract, handoff and single payment passed");
                    break;
                case 472: case 473:
                    VisitPost();
                    Advance(28);
                    // Include supper and overnight work in the checkpoint.
                    Advance((Town.DaySeconds-town.DayTick/20f+.05f)/speed);
                    ReadBoard();
                    SignParcel();
                    WalkParcel();
                    Advance(28);
                    HandInParcel();
                    if(town.HeroReputation!=frame-470) throw new Exception("Earn trusted standing");
                    break;
                case 474:
                    VisitPost();
                    Advance(28);
                    ReadTrail();
                    Back();
                    if(town.Survey!=SurveyState.Unheard || !town.AtPost) throw new Exception("Defer search");
                    ReadTrail();
                    toast="";
                    Shot("SurveyOffer");
                    return ProofAction.Hold;
                case 475:
                    AcceptTrail();
                    Back();
                    RequestVillage();
                    if(!Save()) throw new Exception("Search checkpoint");
                    StartValley(saved);
                    GuideRuna();
                    if(town.Survey!=SurveyState.Searching) throw new Exception("Search restore");
                    return ProofAction.Hold;
                case 476:
                    var trail=hitLayer.Q<ScreenAction>("Surveyor trail") ?? throw new Exception("Missing trail shortcut");
                    var tap=hudOrigin+trail.key.Item1.center*scale;
                    if(!OverInterface(new Vector2(tap.x,Screen.height-tap.y)))
                        throw new Exception("Trail shortcut must block terrain taps");
                    ReadTrail();
                    FollowSurveyor();
                    Advance(45);
                    if(!town.AtSecret(Secret.Cabin) || town.Survey!=SurveyState.Searching)
                        throw new Exception("Resume search");
                    OpenRoom(town.EnterRuin());
                    if(!world.SurveyorVisible) throw new Exception("Missing visitor");
                    Shot("SurveyShelter");
                    return ProofAction.Hold;
                case 477:
                    if(!OverInterface(new Vector2(Screen.width/2f,136*scale)))
                        throw new Exception("Cabin action must block floor taps");
                    HelpSurveyor();
                    world.RoomFrame(visit,-1,false,.05f,reduced);
                    if(world.SurveyorVisible) throw new Exception("Surveyor stayed behind");
                    if(town.Survey!=SurveyState.Charted || town.CabinSearched || town.Coins!=7)
                        throw new Exception("Rescue without touching chest");
                    Shot("SurveyRescue");
                    return ProofAction.Hold;
                case 478:
                    Back();
                    StartValley(saved);
                    var shelter=town.SecretAt(Secret.Cabin);
                    if(town.Survey!=SurveyState.Charted || town.HelpSurveyor(town.EnterRuin()) ||
                        !town.Known(shelter.X+Math.Sign(shelter.X)*18,shelter.Z))
                        throw new Exception("Chart recovery");
                    ReadTrail();
                    Shot("SurveyChart");
                    return ProofAction.Hold;
                case 479:
                    Debug.Log("VALLEY Trusted courier search and chart recovery passed");
                    Back();
                    ScoutSecret(Secret.Ruins);
                    return ProofAction.Hold;
                case 480:
                    town.Tick(.05f,0,1);
                    if(!town.AtSecret(Secret.Ruins)) throw new Exception("Free steering at arch");
                    ReadRumour(3);
                    investigating=true;
                    Back();
                    if(town.Ruin!=RuinOutcome.Open || !Save()) throw new Exception("Leave ruins");
                    StartValley(saved);
                    ReadRumour(3);
                    if(investigating || !town.AtSecret(Secret.Ruins)) throw new Exception("Return to arch");
                    investigating=true;
                    Shot("RuinChoice");
                    return ProofAction.Hold;
                case 481:
                    ResolveRuins(true);
                    if(!town.HasCompass || town.ExploreRuins(false)) throw new Exception("Compass wager");
                    Shot("RuinCompass");
                    return ProofAction.Hold;
                case 482:
                    StartValley(saved);
                    if(!town.HasCompass || town.ScoutRange(town.Workers[town.Controlled])!=12 ||
                        town.ExploreRuins(true)) throw new Exception("Restored compass");
                    Open(Panel.Pack);
                    Shot("CompassPack");
                    return ProofAction.Hold;
                case 483:
                    Debug.Log("VALLEY four ruin bearings, choice and compass recovery passed");
                    return ProofAction.Hold;
            }
            return ProofAction.Advance;
        }
    }
}
#endif
