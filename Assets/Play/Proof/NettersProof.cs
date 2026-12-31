#if VALLEY_PROOF
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        string netFork;

        ProofAction CheckNetters(int step,bool solo)
        {
            hints=false;
            if(step<=4)
            {
                if(!solo) return CheckVillageStart(step,true);
                return step<=2 ? CheckMeadow(step,true) : ProofAction.Hold;
            }
            void Check(bool ok,string detail)
            {
                if(!ok) throw new Exception($"Reedbank {step} {detail} day {town.Day}, {town.Workers[town.Player].Task}");
            }
            void Leave()
            {
                Map();
                Check(town.MoveTo(solo ? 0 : town.HomeX,solo ? 1 : town.HomeZ)=="","leave");
                ArriveAtRumour();
                Check(!town.AtSecret(Secret.Netters),"left hut");
            }
            void Return()
            {
                FollowRumourCard(Secret.Netters);
                GuestAction("Walk there");
                ArriveAtRumour();
                Check(town.AtSecret(Secret.Netters),"return");
            }
            var clue=town.SecretAt(Secret.Netters);
            if(step>=15 && step<23)
            {
                int angle=(step-15)*45;
                world.Focus(clue.X,clue.Z);
                world.RotateMap(angle-world.Yaw);
                world.Refresh(0,true);
                Shot("Reedbank"+angle);
                return ProofAction.Hold;
            }
            switch(step)
            {
                case 5:
                    FollowRumourCard(Secret.Netters);
                    Shot("Clue");
                    break;
                case 6:
                    GuestAction(town.Known(clue.X,clue.Z) ? "Walk there" : "Follow the rumour");
                    ArriveAtRumour();
                    Check(town.AtSecret(clue.Kind) && town.NetDay==0,"arrival only");
                    Shot("Hut");
                    break;
                case 7:
                    GuestAction("Meet the Netters");
                    Shot("Choice");
                    break;
                case 8:
                    GuestAction("Leave for later");
                    Leave();
                    Check(town.NetGift==NetOffer.None && town.NetDay==0,"no gift");
                    Return();
                    Check(Save(),"fork");
                    netFork=JsonUtility.ToJson(saved);
                    break;
                case 9:
                case 12:
                    StartValley(ValleySave.Parse(netFork));
                    GuestAction("Meet the Netters");
                    int before=town.PersonalFish;
                    GuestAction(step==9 ? solo ? "Take 1 fish" : "Carry 1 fish home" : "Learn the knot");
                    Check(town.NetDay==town.Day && town.NetGift==(step==9 ? NetOffer.Fish : NetOffer.Knot),"choice");
                    if(step==9)
                    {
                        Check(solo ? town.PersonalFish==before+1 : town.Workers[town.Player].Catch,"custody");
                        Check(Save(),"carry save");
                        StartValley(saved);
                        if(!solo)
                        {
                            Check(town.Workers[town.Player].Catch,"carry restore");
                            var carrier=town.Workers[town.Player];
                            for(int i=0;i<200 && carrier.Z>clue.Z-4;i++) Advance(.05f);
                            Check(carrier.Catch && carrier.Z<=clue.Z-4,"on the road");
                            world.Size=zoom=2.5f;
                            world.RotateMap(225-world.Yaw);
                            world.Focus(carrier.X,carrier.Z);
                            world.Refresh(0,true);
                        }
                        Shot("Fish");
                    }
                    else
                    {
                        GuestAction("Meet the Netters");
                        Shot("Knot");
                    }
                    break;
                case 10:
                case 13:
                    if(step==13) GuestAction("Close");
                    if(step==10 && !solo)
                    {
                        var runa=town.Workers[town.Player];
                        int made=town.Today.Fresh.Made;
                        for(int i=0;i<2400 && runa.Catch;i++) Advance(.05f);
                        Check(!runa.Catch && town.Today.Fresh.Made>made,"deliver");
                    }
                    else Leave();
                    town.Tick(town.DaysToChange*Town.DaySeconds,busy:true);
                    Check(town.CurrentSeason==Season.Summer && Save(),"summer checkpoint");
                    StartValley(saved);
                    FollowRumourCard(Secret.Netters);
                    Shot(step==10 ? "FishTrail" : "KnotTrail");
                    break;
                case 11:
                case 14:
                    GuestAction("Walk there");
                    ArriveAtRumour();
                    Check(town.AtSecret(clue.Kind) && town.NetSeason==Season.Spring &&
                        !town.VisitNetters(NetOffer.Fish) && !town.VisitNetters(NetOffer.Knot) &&
                        town.NetGift==(step==11 ? NetOffer.Fish : NetOffer.Knot),"summer memory");
                    Shot(step==11 ? "FishSummer" : "KnotSummer");
                    if(step==14) netFork=null;
                    break;
                case 23:
                    var fisher=town.Workers[town.Player];
                    Check(town.FishFromShore(town.LandingX(clue.Z),clue.Z) &&
                        fisher.Timer==140-20*fisher.FishingSkill,"faster shore cast");
                    for(int i=0;i<400 && town.ReelTicks<5;i++) Advance(.05f);
                    Check(town.ReelTicks>=5,"casting");
                    world.Focus(fisher.X+.45f,fisher.Z+1.45f);
                    world.Refresh(0,true);
                    Shot("Cast");
                    break;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
