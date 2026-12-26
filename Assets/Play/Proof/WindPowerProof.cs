#if UNITY_STANDALONE_OSX && !VALLEY_PROFILE
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        void PressPower(string title)
        {
            RefreshScreen();
            SubmitButton(hitLayer.Q<ScreenAction>(title) ?? throw new Exception("Unavailable: "+title));
            RefreshScreen();
        }

        void OpenPower()
        {
            ExecuteMap(MapCommand.Build,0);
            PressPower("Power grid");
        }

        ProofAction CheckWindPower(int step)
        {
            if(step<=5) return CheckVillageCopper(step);
            var mill=town.Sites[2];
            switch(step)
            {
                case 6:
                    PressOrder(MapCommand.HandOrder,"Carve 1 gear");
                    PressOrder(MapCommand.DoneOrders);
                    for(int i=0;i<12000 && (town.Gears!=2 || town.SparePlanks<4);i++) Advance(.05f);
                    if(town.Gears!=2 || town.SparePlanks<4) throw new Exception($"Circuit supplies {town.Gears} {town.SparePlanks}");
                    ChoosePolePair(mill);
                    OpenPower();
                    Shot("PowerGrid");
                    break;
                case 7:
                    PressPower("Power poles");
                    FrameWorkshop((mill.X+farPost.X)*.5f,(mill.Z+farPost.Z)*.5f,narrow ? 6.1f : 5.2f);
                    Pick(world.PoleScreen(nearPost.X,nearPost.Z,0));
                    PressPower("Place pole");
                    PressPower("Done");
                    OpenPower();
                    PressPower("Wind turbine");
                    Pick(world.PoleScreen(farPost.X,farPost.Z,0));
                    RefreshScreen();
                    if(town.Wire!=3 || town.Turbines.Count!=0 || world.VisibleTurbines!=1) throw new Exception("Wind preview");
                    Shot("WindPreview");
                    break;
                case 8:
                    PressPower("Build turbine");
                    PressPower("Done");
                    SelectSite(2,false);
                    PressOrder(MapCommand.Motor);
                    PressPower("Install motor");
                    if(!mill.Motor || town.Gears!=0 || town.Wire!=0) throw new Exception("Circuit paid");
                    for(int i=0;i<18000 && !town.MotorRunning(mill);i++) Advance(.05f);
                    if(!town.MotorRunning(mill) || town.PowerAt(mill.X,mill.Z).Used!=10)
                        throw new Exception("No powered cut "+mill.Status);
                    world.Refresh(0);
                    if(world.VisibleMotors!=1 || world.VisiblePoleSpans!=2 || !Save()) throw new Exception("Wind equipment");
                    Shot("PoweredCut");
                    break;
                case 9:
                    StartValley(saved);
                    if(!town.MotorRunning(town.Sites[2]) || town.Turbines.Count!=1 || world.VisibleMotors!=1)
                        throw new Exception("Restore powered cut");
                    toast="";
                    FrameWorkshop(farPost.X,farPost.Z,3.8f);
                    Shot("Turbine");
                    break;
                case 10:
                case 11:
                case 12:
                case 13:
                    world.Turn(1,true);
                    FrameWorkshop(mill.X,mill.Z,2.85f);
                    Advance(.1f);
                    if(world.VisibleTurbines!=1 || world.VisibleMotors!=1 || world.VisiblePoleSpans!=2)
                        throw new Exception("Lost drive");
                    Shot("Motor"+(step-9));
                    break;
                case 14:
                    OpenPower();
                    PressPower("Wind turbine");
                    FrameWorkshop(farPost.X,farPost.Z,4);
                    Pick(world.PoleScreen(farPost.X,farPost.Z,1.5f));
                    PressPower("Remove turbine");
                    if(town.Turbines.Count!=0 || town.Wire!=2 || town.Gears!=1 || town.MotorRunning(mill))
                        throw new Exception("Automatic fallback");
                    PressPower("Done");
                    SelectSite(2,false);
                    PressOrder(MapCommand.Motor);
                    Shot("Fallback");
                    break;
                case 15:
                    for(int i=0;i<500 && town.MotorIssue(mill,true)!=null;i++) Advance(.05f);
                    PressPower("Recover motor");
                    if(mill.Motor || town.Gears!=2 || town.Wire!=3) throw new Exception("Recover motor");
                    break;
                case 16:
                    return ProofAction.Finish;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
