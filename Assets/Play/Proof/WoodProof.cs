#if VALLEY_PROOF
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        string woodFork;

        ProofAction CheckWood(int step,bool solo)
        {
            hints=false;
            if(step<=4)
            {
                if(!solo) return CheckVillageStart(step,true);
                return step<=2 ? CheckMeadow(step,true) : ProofAction.Hold;
            }
            void Check(bool ok,string detail)
            {
                if(!ok) throw new Exception($"Wood {step} {detail} day {town.Day}, {town.Workers[town.Player].Task}");
            }
            void Leave()
            {
                Map();
                Check(town.MoveTo(solo ? 0 : town.HomeX,solo ? 1 : town.HomeZ)=="","leave");
                ArriveAtRumour();
                Check(!town.AtSecret(Secret.HerbWood),"left clearing");
            }
            void Return()
            {
                FollowRumourCard(Secret.HerbWood);
                GuestAction("Walk there");
                ArriveAtRumour();
                Check(town.AtSecret(Secret.HerbWood),"return");
            }
            var clue=town.SecretAt(Secret.HerbWood);
            if(step>=15 && step<23)
            {
                int angle=(step-15)*45;
                world.Focus(clue.X,clue.Z);
                world.RotateMap(angle-world.Yaw);
                world.Refresh(0,true);
                Shot("Wood"+angle);
                return ProofAction.Hold;
            }
            switch(step)
            {
                case 5:
                    FollowRumourCard(Secret.HerbWood);
                    Shot("Clue");
                    break;
                case 6:
                    GuestAction(town.Known(clue.X,clue.Z) ? "Walk there" : "Follow the rumour");
                    ArriveAtRumour();
                    Check(town.AtSecret(clue.Kind) && town.HerbDay==0,"arrival only");
                    Shot("Clearing");
                    break;
                case 7:
                    GuestAction("Inspect herbs");
                    Shot("Choice");
                    break;
                case 8:
                    GuestAction("Leave for later");
                    Leave();
                    Check(town.HerbLesson==HerbChoice.None && town.HerbDay==0,"no gift");
                    Return();
                    Check(Save(),"fork");
                    woodFork=JsonUtility.ToJson(saved);
                    break;
                case 9:
                case 12:
                    StartValley(ValleySave.Parse(woodFork));
                    GuestAction("Inspect herbs");
                    int before=town.MixedSeeds;
                    GuestAction(step==9 ? "Take 3 mixed seeds" : "Study the flowers");
                    Check(town.HerbDay==town.Day && town.MixedSeeds==before+(step==9 ? 3 : 0) &&
                        town.CropUse(Crop.Herbs)==(step==9 ? "1 remedy" : "2 remedies"),"exclusive reward");
                    GuestAction("Inspect herbs");
                    Shot(step==9 ? "Seeds" : "Study");
                    break;
                case 10:
                case 13:
                    GuestAction("Close");
                    Leave();
                    town.Tick(town.DaysToChange*Town.DaySeconds,busy:true);
                    Check(town.CurrentSeason==Season.Summer && Save(),"summer checkpoint");
                    StartValley(saved);
                    FollowRumourCard(Secret.HerbWood);
                    Shot(step==10 ? "SeedsTrail" : "StudyTrail");
                    break;
                case 11:
                case 14:
                    GuestAction("Walk there");
                    ArriveAtRumour();
                    Check(town.AtSecret(clue.Kind) && town.HerbSeason==Season.Spring &&
                        !town.ChooseHerbs(HerbChoice.Seeds) && !town.ChooseHerbs(HerbChoice.Study) &&
                        town.HerbLesson==(step==11 ? HerbChoice.Seeds : HerbChoice.Study),"summer memory");
                    Shot(step==11 ? "SeedsSummer" : "StudySummer");
                    if(step==14) woodFork=null;
                    break;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
