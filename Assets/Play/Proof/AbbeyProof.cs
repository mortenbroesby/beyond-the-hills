#if VALLEY_PROOF
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        string abbeyFork;

        ProofAction CheckAbbey(int step,bool solo)
        {
            hints=false;
            if(step<=4)
            {
                if(!solo) return CheckVillageStart(step,true);
                return step<=2 ? CheckMeadow(step,true) : ProofAction.Hold;
            }
            void Check(bool ok,string detail)
            {
                if(!ok) throw new Exception($"Abbey {step} {detail} day {town.Day}, {town.Workers[town.Player].Task}");
            }
            void Leave()
            {
                Map();
                Check(town.MoveTo(solo ? 0 : town.HomeX,solo ? 1 : town.HomeZ)=="","leave");
                ArriveAtRumour();
                Check(!town.AtSecret(Secret.Abbey),"left abbey");
            }
            void Return()
            {
                FollowRumourCard(Secret.Abbey);
                GuestAction("Walk there");
                ArriveAtRumour();
                Check(town.AtSecret(Secret.Abbey),"return");
            }
            var clue=town.SecretAt(Secret.Abbey);
            if(step>=15 && step<23)
            {
                int angle=(step-15)*45;
                world.Size=zoom=narrow ? 6.4f : 3.65f;
                world.Focus(clue.X,clue.Z);
                world.RotateMap(angle-world.Yaw);
                world.Refresh(0,true);
                Shot("Abbey"+angle);
                return ProofAction.Hold;
            }
            switch(step)
            {
                case 5:
                    FollowRumourCard(Secret.Abbey);
                    Shot("Clue");
                    break;
                case 6:
                    GuestAction(town.Known(clue.X,clue.Z) ? "Walk there" : "Follow the rumour");
                    ArriveAtRumour();
                    Check(town.AtSecret(clue.Kind) && town.AbbeyDay==0,"arrival only");
                    Shot("Door");
                    break;
                case 7:
                    GuestAction("Meet the scribe");
                    Shot("Choice");
                    break;
                case 8:
                    GuestAction("Leave for later");
                    Leave();
                    Check(town.AbbeyGift==AbbeyOffer.None && town.AbbeyDay==0,"no gift");
                    Return();
                    Check(Save(),"fork");
                    abbeyFork=JsonUtility.ToJson(saved);
                    break;
                case 9:
                case 12:
                    StartValley(ValleySave.Parse(abbeyFork));
                    GuestAction("Meet the scribe");
                    var runa=town.Workers[town.Player];
                    int before=runa.Count(Good.Bread);
                    GuestAction(step==9 ? "Take 2 loaves" : "Copy the manuscript");
                    Check(town.AbbeyDay==town.Day && town.AbbeyGift==(step==9 ? AbbeyOffer.Bread : AbbeyOffer.Manuscript)
                        && runa.Count(Good.Bread)==before+(step==9 ? 2 : 0) && town.KnowledgeTicks==0,"choice");
                    Check(Save(),"gift save");
                    StartValley(saved);
                    GuestAction("Meet the scribe");
                    Shot(step==9 ? "Bread" : "Copy");
                    break;
                case 10:
                case 13:
                    GuestAction("Close");
                    Leave();
                    if(step==13 && !solo)
                    {
                        foreach(var kind in new[]{Kind.Woodcutter,Kind.Sawmill,Kind.School})
                        {
                            bool ordered=false;
                            for(int r=1;r<=16 && !ordered;r++)
                            for(int z=-r;z<=r && !ordered;z++)
                            for(int x=-r;x<=r && !ordered;x++)
                                if(Math.Max(Math.Abs(x),Math.Abs(z))==r) ordered=town.Place(kind,x,z);
                            Check(ordered,"order "+kind);
                        }
                        for(int i=0;i<9600 && !town.AssignScholar();i++) Advance(.05f);
                        Check(town.Scholars==1 && !town.ManuscriptRead,"scholar");
                        for(int i=0;i<1200 && !town.ManuscriptRead;i++) Advance(.05f);
                        Check(town.ManuscriptRead && town.KnowledgeTicks==201,"reading");
                    }
                    town.Tick(town.DaysToChange*Town.DaySeconds,busy:true);
                    Check(town.CurrentSeason==Season.Summer && Save(),"summer checkpoint");
                    StartValley(saved);
                    FollowRumourCard(Secret.Abbey);
                    Shot(step==10 ? "BreadTrail" : "CopyTrail");
                    break;
                case 11:
                case 14:
                    GuestAction("Walk there");
                    ArriveAtRumour();
                    Check(town.AtSecret(clue.Kind) && town.AbbeySeason==Season.Spring &&
                        !town.VisitAbbey(AbbeyOffer.Bread) && !town.VisitAbbey(AbbeyOffer.Manuscript) &&
                        town.AbbeyGift==(step==11 ? AbbeyOffer.Bread : AbbeyOffer.Manuscript) &&
                        town.ManuscriptRead==(step==14 && !solo),"summer memory");
                    Shot(step==11 ? "BreadSummer" : "CopySummer");
                    if(step==14) abbeyFork=null;
                    break;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
