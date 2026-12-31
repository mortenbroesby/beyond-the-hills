#if VALLEY_PROOF
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        string beforeMarker;

        ProofAction CheckPass(int step,bool solo)
        {
            hints=false;
            if(step<=4)
            {
                if(!solo) return CheckVillageStart(step,true);
                return step<=2 ? CheckMeadow(step,true) : ProofAction.Hold;
            }
            void Check(bool ok,string detail)
            {
                if(!ok) throw new Exception($"Rowan Pass {step}: {detail}");
            }
            void Tower()
            {
                GuestAction("Journal");
                GuestAction("River lamp");
                GuestAction("Explore rumours");
                for(int i=0;i<town.LeadCount && CurrentClue.Kind!=Secret.Lookout;i++) GuestAction("›");
                Check(CurrentClue.Kind==Secret.Lookout,"watchtower");
            }
            void Walk(string label)
            {
                GuestAction(label);
                for(int i=0;i<2400 && town.HasTarget;i++) Advance(.05f);
                world.Size=zoom=narrow ? 4.7f : 3.2f;
                var w=town.Workers[town.Player];
                world.Focus(w.X,w.Z);
                world.Refresh(0,true);
                toast="";
            }
            void Offers()
            {
                ShowPost();
                GuestAction("Offers");
            }
            int Logs() => town.Workers[town.Player].Count(Good.Log);
            switch(step)
            {
                case 5:
                    Tower();
                    Walk("Follow the rumour");
                    Check(town.AtSecret(Secret.Lookout) && !town.LookoutSurveyed,"walk only");
                    Shot("Tower");
                    break;
                case 6:
                    Pick(world.SecretPixel(CurrentClue));
                    GuestAction("Survey the valley");
                    Check(town.LookoutSurveyed && !town.PassOpen && Logs()==1,"survey only");
                    Shot("Survey");
                    break;
                case 7:
                    Walk("Walk to Rowan Pass");
                    Check(town.AtPass && !town.PassOpen && Logs()==1,"trail");
                    Shot("Trail");
                    break;
                case 8:
                    GuestAction("Inspect pass");
                    Shot("Choice");
                    break;
                case 9:
                    GuestAction("Leave for later");
                    Check(!town.PassOpen && Logs()==1 && town.AtPass,"leave");
                    if(!solo)
                    {
                        // Qualify both forks for the same regional offer after the walk.
                        int row=town.SuggestBridge();
                        Check(town.BridgeSiteIssue(row)==null,"bridge");
                        town.Bridges.Add(row);
                        Array.Fill(town.Discovered,-1);
                        town.RiverSource=town.RiverDestination;
                        town.Knowledge[(int)Study.Rivercraft]=true;
                        Check(town.AdoptCraft(RegionalCraft.Millwrights),"craft");
                        town.SetStock(Good.Plank,8);
                        town.SetStock(Good.Stone,4);
                        town.SetStock(Good.Bread,12);
                    }
                    Check(Save(),"fork");
                    beforeMarker=JsonUtility.ToJson(saved);
                    break;
                case 10:
                    if(solo) break;
                    StartValley(ValleySave.Parse(beforeMarker));
                    ExecuteMap(MapCommand.Role,0);
                    Offers();
                    Shot("OldRoad");
                    break;
                case 11:
                    if(solo) break;
                    GuestAction("Offer 2 planks for 1 stone");
                    Check(!town.ViaPass && town.PickupTicks==400,"usual duration");
                    Map();
                    Advance(Town.MerchantJourney/40f); // Half the trip at 20 steps per valley second.
                    Check(town.PickupTicks==200 && town.PickupWaiting,"still travelling");
                    Offers();
                    Shot("OldHalf");
                    break;
                case 12:
                    StartValley(ValleySave.Parse(beforeMarker));
                    beforeMarker=null;
                    GuestAction("Inspect pass");
                    GuestAction("Mark pass · 1 pack log");
                    Check(town.PassOpen && Logs()==0 && saved.Town.PassOpen,"mark once");
                    Shot("Marked");
                    break;
                case 13:
                    GuestAction("Close");
                    Check(Save(),"marked checkpoint");
                    StartValley(saved);
                    GuestAction("Inspect pass");
                    Check(town.PassOpen && Logs()==0,"visit after opening");
                    GuestAction("Close");
                    if(!solo) ExecuteMap(MapCommand.Role,0);
                    Check(Save(),"handoff");
                    StartValley(saved);
                    Check(town.PassOpen && Logs()==0 && Personal==solo,"restore");
                    if(solo) break;
                    Offers();
                    Shot("Relay");
                    break;
                case 14:
                    GuestAction("Offer 2 planks for 1 stone");
                    Check(town.ViaPass && town.PickupTicks==200,"relay duration");
                    Map();
                    Advance(Town.RelayJourney/40f);
                    Check(town.PickupTicks==100 && Save(),"save relay");
                    StartValley(saved);
                    Offers();
                    Shot("RelayHalf");
                    break;
                case 15:
                    Map();
                    Advance(Town.RelayJourney/40f);
                    Check(town.PickupDay==town.Day && town.Today.Goods[(int)Good.Plank].Trade==-2 &&
                        town.Today.Goods[(int)Good.Stone].Trade==1 && Save(),"settle");
                    Offers();
                    Shot("Receipt");
                    break;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
