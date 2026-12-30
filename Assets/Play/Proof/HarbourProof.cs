#if VALLEY_PROOF
using UnityEngine;
using System;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        ProofAction CheckHarbour(int step,bool solo)
        {
            hints=false;
            if(step<=4)
            {
                if(!solo) return CheckVillageStart(step,true);
                return step<=2 ? CheckMeadow(step,true) : ProofAction.Hold;
            }
            const int low=Town.LowerWharf,high=Town.UpperWharf;
            void Check(bool ok,string detail)
            {
                if(!ok) throw new Exception($"Harbour {step} {detail}");
            }
            void Frame(float x,float z,int angle=0)
            {
                world.RotateMap(angle-world.Yaw);
                world.Size=zoom=narrow ? 4.7f : 3.1f;
                world.Focus(x,z);
                world.Refresh(0,true);
                toast="";
            }
            void Walk(int row)
            {
                GuestAction(row==low ? "Walk to Willows" : "Walk to Bend");
                for(int i=0;i<1800 && town.HasTarget;i++) Advance(.05f);
                Check(town.AtLanding(row),"reach "+row);
                Frame(town.LandingX(row)+.8f,row);
            }
            void Bank(int row)
            {
                Pick(world.View.WorldToScreenPoint(world.Ground(town.LandingX(row),row)));
                Check(resourceCell.HasValue && !town.PersonalCast,"safe selection");
            }
            void Orders()
            {
                GuestAction("Actions");
                GuestAction("Harbour");
            }
            var runa=town.Workers[town.Player];
            switch(step)
            {
                case 5:
                    GuestAction("Actions");
                    Shot("Actions");
                    break;
                case 6:
                    GuestAction("Harbour");
                    Shot("Survey");
                    break;
                case 7:
                    Walk(low);
                    Bank(low);
                    Shot("Bank");
                    break;
                case 8:
                    GuestAction("Cancel");
                    Bank(low);
                    GuestAction("Harbour");
                    Check(runa.Count(Good.Log)==1 && !town.LowerRepaired,"no automatic payment");
                    Walk(high);
                    Bank(high);
                    GuestAction("Harbour");
                    Shot("Repair");
                    break;
                case 9:
                    GuestAction("Repair with 1 pack log");
                    Check(town.UpperRepaired && !town.LowerRepaired && runa.Count(Good.Log)==0,"personal cost");
                    Walk(low);
                    Orders();
                    Shot("Short");
                    break;
                case 10:
                    Check(runa.Add(Good.Log,2),"supply second repair and freight");
                    GuestAction("Repair with 1 pack log");
                    Check(town.HarbourOpen && town.SkiffFrom==high,"both banks");
                    Walk(high);
                    Orders();
                    GuestAction("Load 1 pack log");
                    GuestAction("Take log into pack");
                    Check(runa.Count(Good.Log)==1 && town.SkiffLoad.Empty,"cancel");
                    GuestAction("Load 1 pack log");
                    Check(runa.Count(Good.Log)==0 && saved.Town.SkiffLoad.Count==1,"stage");
                    world.VerifyFreight(high,true);
                    Shot("Loaded");
                    break;
                case 11:
                    GuestAction("Send log to Willows");
                    Check(town.SailingTicks==Town.SkiffTicks,"launch");
                    Advance(5);
                    Check(town.SailingTicks==100 && Save(),"save underway");
                    StartValley(saved);
                    Check(town.SailingTicks==100 && town.SkiffLoad.Count==1,"restore");
                    break;
                case >=12 and <=19:
                    var p=town.SkiffPoint(100);
                    Frame(p.x,p.z,(step-12)*45);
                    world.VerifyFreight((low+high)*.5f,true);
                    Shot("Bend"+(step-12)*45);
                    break;
                case 20:
                    Advance(5);
                    Check(town.SkiffFrom==low && town.SailingTicks==0,"arrival");
                    if(town.HelpingVillage) GuestAction("Take over");
                    Check(town.CanArrangePack,"after arrival "+runa.Task+" "+town.HasTarget+" "+town.HelpingVillage);
                    Orders();
                    Walk(low);
                    world.VerifyFreight(low,true);
                    Shot("Arrived");
                    break;
                case 21:
                    Bank(low);
                    GuestAction("Harbour");
                    Shot("Receipt");
                    break;
                case 22:
                    GuestAction("Take log into pack");
                    Check(runa.Count(Good.Log)==1 && saved.Town.SkiffLoad.Empty,"one receipt");
                    GuestAction("Send empty to Bend");
                    Advance(5);
                    var mid=town.SkiffPoint(100);
                    Frame(mid.x,mid.z);
                    world.VerifyFreight((low+high)*.5f,false);
                    Shot("Empty");
                    break;
                case 23:
                    Advance(5);
                    if(town.HelpingVillage) GuestAction("Take over");
                    Check(town.SkiffFrom==high && town.SailingTicks==0 && Save(),"back");
                    if(!solo) ExecuteMap(MapCommand.Role,0);
                    Frame(town.LandingX(high)+.8f,high);
                    world.VerifyFreight(high,false);
                    Shot("Return");
                    break;
                case 24:
                    if(!solo) ExecuteMap(MapCommand.Role,0);
                    Check(Personal && town.GuidingHero && Save(),"return to Runa");
                    StartValley(saved);
                    Check(town.HarbourOpen && town.SkiffLoad.Empty && town.Workers[town.Player].Count(Good.Log)==1,
                        "restored delivery");
                    break;
                case 25:
                    Frame(town.LandingX(low),low);
                    Bank(low);
                    GuestAction("Fish");
                    Check(town.PersonalCast,"keep fishing");
                    break;
            }
            return ProofAction.Hold;
        }
    }

    public sealed partial class ValleyWorld
    {
        internal void VerifyFreight(float row,bool loaded)
        {
            if(!freight || !freight.gameObject.activeInHierarchy ||
                Mathf.Abs(freight.position.z+row)>.01f || freightLog.gameObject.activeInHierarchy!=loaded ||
                town.Rivers.At(freight.position.x,row,true).Bank>-.6f)
                throw new Exception($"Skiff or load disagrees with landing at {row}");
        }
    }
}
#endif
