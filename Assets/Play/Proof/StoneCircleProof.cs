#if VALLEY_PROOF
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        string circleFork;

        ProofAction CheckCircle(int step,bool solo)
        {
            hints=false;
            if(step<=4)
            {
                if(!solo) return CheckVillageStart(step,true);
                return step<=2 ? CheckMeadow(step,true) : ProofAction.Hold;
            }
            void Check(bool ok,string detail)
            {
                if(!ok) throw new Exception($"Circle {step} {detail} day {town.Day}, {town.Workers[town.Player].Task}");
            }
            void Journal()
            {
                GuestAction("Journal");
                GuestAction("River lamp");
                GuestAction("Explore rumours");
                for(int i=0;i<town.LeadCount && CurrentClue.Kind!=Secret.Rune;i++) GuestAction("›");
                Check(CurrentClue.Kind==Secret.Rune,"clue");
            }
            void Arrive()
            {
                for(int i=0;i<2400 && town.HasTarget;i++) Advance(.05f);
                Check(!town.HasTarget,"arrival");
                world.Size=zoom=narrow ? 4.7f : 3.2f;
                world.Focus(town.Workers[town.Player].X,town.Workers[town.Player].Z);
                world.Refresh(0,true);
                toast="";
            }
            void Leave()
            {
                Map();
                Check(town.MoveTo(solo ? 0 : town.HomeX,solo ? 1 : town.HomeZ)=="","leave");
                Arrive();
                Check(!town.AtRune && town.CircleReading()==null,"reading stays here");
            }
            void Return()
            {
                Journal();
                GuestAction("Walk there");
                Arrive();
                Check(town.AtRune && town.CircleReading()!=null,"return");
            }
            int Stones() => town.Workers[town.Player].Count(Good.Stone);
            switch(step)
            {
                case 5:
                    Journal();
                    Shot("Clue");
                    break;
                case 6:
                    GuestAction(town.Known(town.RuneX,town.RuneZ) ? "Walk there" : "Follow the rumour");
                    Arrive();
                    Check(town.AtRune && town.RuneDay==0,"arrival only");
                    Shot("Ring");
                    break;
                case 7:
                    GuestAction("Read carving");
                    Shot("Choice");
                    break;
                case 8:
                    GuestAction("Leave for later");
                    Leave();
                    Check(town.Rune==RuneGift.None && town.RuneDay==0 && Stones()==0,"no gift");
                    Return();
                    Check(town.CanReadHorizon && Save(),"both choices");
                    circleFork=JsonUtility.ToJson(saved);
                    break;
                case 9:
                case 12:
                    StartValley(ValleySave.Parse(circleFork));
                    GuestAction("Read carving");
                    int before=town.DiscoveryRevision;
                    GuestAction(step==9 ? "Take 1 stone" : "Reveal land beyond");
                    Check(town.RuneDay==town.Day && (step==9 ?
                        town.Rune==RuneGift.Cache && Stones()==1 && town.DiscoveryRevision==before :
                        town.Rune==RuneGift.Sight && Stones()==0 && town.DiscoveryRevision>before),"exclusive gift");
                    GuestAction("Read carving");
                    Shot(step==9 ? "Stone" : "Mist");
                    break;
                case 10:
                case 13:
                    GuestAction("Close");
                    Leave();
                    town.Tick(town.DaysToChange*Town.DaySeconds,busy:true);
                    Check(town.CurrentSeason==Season.Summer && Save(),"summer checkpoint");
                    StartValley(saved);
                    Journal();
                    Shot(step==10 ? "StoneTrail" : "MistTrail");
                    break;
                case 11:
                case 14:
                    GuestAction("Walk there");
                    Arrive();
                    GuestAction("Read carving");
                    Check(town.RuneSeason==Season.Spring && town.CircleReading()!=null &&
                        !town.ChooseRune(RuneGift.Cache) && !town.ChooseRune(RuneGift.Sight) &&
                        (step==11 ? town.Rune==RuneGift.Cache && Stones()==1 : town.Rune==RuneGift.Sight && Stones()==0),
                        "summer memory");
                    Shot(step==11 ? "StoneSummer" : "MistSummer");
                    if(step==14) circleFork=null;
                    break;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
