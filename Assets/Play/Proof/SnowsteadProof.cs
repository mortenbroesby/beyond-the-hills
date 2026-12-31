#if VALLEY_PROOF
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        string snowFork;

        ProofAction CheckSnowstead(int step,bool solo)
        {
            hints=false;
            if(step<=4)
            {
                if(!solo) return CheckVillageStart(step,true);
                return step<=2 ? CheckMeadow(step,true) : ProofAction.Hold;
            }
            void Check(bool ok,string detail)
            {
                if(!ok) throw new Exception($"Snow {step} {detail} day {town.Day}, {town.Workers[town.Player].Task}");
            }
            void Leave()
            {
                Map();
                Check(town.MoveTo(solo ? 0 : town.HomeX,solo ? 1 : town.HomeZ)=="","leave");
                ArriveAtRumour();
                Check(!town.AtSecret(Secret.Snowstead),"left village");
            }
            void Return()
            {
                FollowRumourCard(Secret.Snowstead);
                GuestAction("Walk there");
                ArriveAtRumour();
                Check(town.AtSecret(Secret.Snowstead),"return");
            }
            var clue=town.SecretAt(Secret.Snowstead);
            if(step>=15 && step<23)
            {
                int angle=(step-15)*45;
                world.Size=zoom=narrow ? 9f : 4.65f;
                world.Focus(clue.X,clue.Z);
                world.RotateMap(angle-world.Yaw);
                world.Refresh(0,true);
                Shot("Snow"+angle);
                return ProofAction.Hold;
            }
            switch(step)
            {
                case 5:
                    FollowRumourCard(Secret.Snowstead);
                    Shot("Clue");
                    break;
                case 6:
                    GuestAction(town.Known(clue.X,clue.Z) ? "Walk there" : "Follow the rumour");
                    ArriveAtRumour();
                    Check(town.AtSecret(clue.Kind) && town.SnowDay==0,"arrival only");
                    Shot("Door");
                    break;
                case 7:
                    GuestAction("Meet the growers");
                    Shot("Choice");
                    break;
                case 8:
                    GuestAction("Leave for later");
                    Leave();
                    Check(town.SnowGift==SnowOffer.None && town.SnowDay==0,"no gift");
                    Return();
                    foreach(int edge in new[]{-3,3})
                    {
                        Check(town.MoveTo(clue.X+edge,clue.Z+1)=="","cottage");
                        ArriveAtRumour();
                        GuestAction("Meet the growers");
                        GuestAction("Leave for later");
                        Map();
                    }
                    Check(town.MoveTo(clue.X,clue.Z+1)=="","tavern");
                    ArriveAtRumour();
                    Check(Save(),"fork");
                    snowFork=JsonUtility.ToJson(saved);
                    break;
                case 9:
                case 12:
                    StartValley(ValleySave.Parse(snowFork));
                    GuestAction("Meet the growers");
                    var runa=town.Workers[town.Player];
                    int before=runa.Count(Good.Log);
                    GuestAction(step==9 ? "Take 2 logs" : "Learn to cover beds");
                    Check(town.SnowDay==town.Day && town.SnowGift==(step==9 ? SnowOffer.Logs : SnowOffer.Straw)
                        && runa.Count(Good.Log)==before+(step==9 ? 2 : 0) && town.WinterRate==(step==9 ? 50 : 60),"choice");
                    Check(Save(),"gift save");
                    StartValley(saved);
                    GuestAction("Meet the growers");
                    Shot(step==9 ? "Logs" : "Straw");
                    break;
                case 10:
                case 13:
                    GuestAction("Close");
                    Leave();
                    for(int i=0;i<3 && town.CurrentSeason!=Season.Winter;i++)
                        town.Tick(town.DaysToChange*Town.DaySeconds,busy:true);
                    Check(town.CurrentSeason==Season.Winter && Save(),"winter checkpoint");
                    StartValley(saved);
                    int seconds=GrowSeconds(Crop.Turnip,1);
                    Check(seconds==(step==10 ? 105 : 88),$"turnip estimate {seconds}s after {town.SnowGift}");
                    Debug.Log($"SNOWSTEAD {town.SnowGift} winter turnip {seconds}s");
                    FollowRumourCard(Secret.Snowstead);
                    Shot(step==10 ? "LogsTrail" : "StrawTrail");
                    break;
                case 11:
                case 14:
                    GuestAction("Walk there");
                    ArriveAtRumour();
                    Check(town.AtSecret(clue.Kind) && town.SnowSeason==Season.Spring &&
                        !town.VisitSnowstead(SnowOffer.Logs) && !town.VisitSnowstead(SnowOffer.Straw) &&
                        town.SnowGift==(step==11 ? SnowOffer.Logs : SnowOffer.Straw) &&
                        town.WinterRate==(step==14 ? 60 : 50),"winter memory");
                    Shot(step==11 ? "LogsWinter" : "StrawWinter");
                    if(step==14) snowFork=null;
                    break;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
