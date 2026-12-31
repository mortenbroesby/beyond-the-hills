#if VALLEY_PROOF
using System;
using UnityEngine;
using static Hills.SawyerTrial;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        int sawyerFace,remainingCut;
        string driveStart;

        ProofAction CheckSawyer(int step)
        {
            hints=false;
            if(step<=3) return CheckVillageStart(step,true);

            Site Saw() => SawyerTrial.Mill(town);
            Site Cottage() => SawyerTrial.Frame(town);
            int Person() => town.Workers.FindIndex(w=>w.Face==sawyerFace);
            void Reload()
            {
                RequireSaw(Save(),"checkpoint "+step);
                StartValley(saved);
                SawyerTrial.Count(town);
            }
            void Drive()
            {
                SelectSite(town.Sites.IndexOf(Saw()),true);
                PressOrder(MapCommand.Motor);
                RequireSaw(motorPage,"drive");
            }
            void Wind(bool remove)
            {
                Map();
                Deselect();
                OpenPower();
                ChoosePlan(0);
                FrameWorkshop(TowerX,TowerZ,4);
                Pick(world.PoleScreen(TowerX,TowerZ,remove ? 1.5f : 0));
                PressPower(remove ? "Remove turbine" : "Build turbine");
                PressPower("Done");
                RequireSaw(town.Turbines.Count==(remove ? 0 : 1),"tower");
                SawyerTrial.Count(town);
            }
            void Capture(string name)
            {
                world.Refresh(0,true);
                RefreshScreen();
                Shot(name);
            }
            switch(step)
            {
                case 4:
                    StartValley(null,SawyerTrial.Start());
                    RequireSaw(Save(),"shared grid");
                    driveStart=JsonUtility.ToJson(saved);
                    StartValley(ValleySave.Parse(driveStart));
                    Drive();
                    PressPower("Install motor");
                    SawyerTrial.Wait(town,()=>town.MotorRunning(Saw()),"motor");
                    var w=Operator(town);
                    sawyerFace=w.Face;
                    int timer=w.Timer;
                    town.Tick(.5f);
                    RequireSaw(w.Timer==timer-20 && town.SawOperator(Saw())==w,"powered work");
                    Capture("Motor");
                    break;
                case 5:
                    remainingCut=Operator(town).Timer;
                    Wind(true);
                    RequireSaw(Operator(town).Timer==remainingCut,"disconnect");
                    Reload();
                    RequireSaw(Operator(town)?.Face==sawyerFace && Operator(town).Timer==remainingCut && !town.MotorRunning(Saw()),"fallback");
                    Drive();
                    Capture("Fallback");
                    break;
                case 6:
                    int start=town.DayTick;
                    SawyerTrial.Wait(town,()=>Saw().MadeToday==2,"staffed cut");
                    RequireSaw(town.DayTick-start==remainingCut,"hand speed");
                    SawyerTrial.Wait(town,()=>town.Available(Good.Plank)==12,"staffed delivery");
                    SelectSite(town.Sites.IndexOf(Saw()),true);
                    PressOrder(MapCommand.TraceWork);
                    Capture("Staffed");
                    break;
                case 7:
                    StartValley(ValleySave.Parse(driveStart));
                    Drive();
                    PressPower("Install motor");
                    PressPower("Install feeder");
                    RequireSaw(Saw().Feeder,"feeder");
                    SelectSite(town.Sites.IndexOf(Cottage()),true);
                    PressOrder(MapCommand.Builders);
                    for(int i=0;i<town.Workers.Count && hutCandidate!=town.Workers[Person()];i++)
                        PressOrder(MapCommand.NextWorker);
                    PressOrder(MapCommand.Assign,"Assign "+town.Workers[Person()].Name);
                    RequireSaw(town.Builder(1)?.Face==sawyerFace,"same resident");
                    Capture("Builders");
                    break;
                case 8:
                    PressOrder(MapCommand.DoneBuilder);
                    PressOrder(MapCommand.Suspend,"Resume");
                    SawyerTrial.Wait(town,()=>Saw().FeedTicks==10,"feeder cut");
                    Drive();
                    Capture("Feeding");
                    break;
                case 9:
                    Wind(true);
                    Reload();
                    Drive();
                    RequireSaw(Saw().FeedTicks==10 && !town.MotorRunning(Saw()),"paused");
                    Capture("Held");
                    break;
                case 10:
                    var builder=town.Workers[Person()];
                    SawyerTrial.Wait(town,()=>builder.SiteIndex==town.Sites.IndexOf(Cottage()) &&
                        builder.Task==Work.Processing,"construction");
                    Map();
                    Deselect();
                    FrameWorkshop(Cottage().X,Cottage().Z,3.8f);
                    SelectWorker(Person());
                    Capture("Building");
                    break;
                case 11:
                    SawyerTrial.Wait(town,()=>Cottage().Complete,"cottage");
                    RequireSaw(Saw().FeedTicks==10 && Saw().Logs==2 && town.Builder(1)?.Face==sawyerFace,"held log");
                    SelectSite(town.Sites.IndexOf(Cottage()),true);
                    Capture("Home");
                    break;
                case 12:
                    Wind(false);
                    int connected=town.DayTick;
                    SawyerTrial.Wait(town,()=>Saw().ReadyCount==2,"reconnected");
                    RequireSaw(town.DayTick-connected==30,"finish remaining work");
                    Wind(true);
                    Drive();
                    Capture("Collect");
                    break;
                case 13:
                    SawyerTrial.Wait(town,()=>town.Carried(Good.Plank)>0,"outbound boards");
                    Reload();
                    var porter=town.Workers.Find(a=>a.Cargo==Good.Plank);
                    RequireSaw(porter.HaulTrip>0,"carrier");
                    FrameWorkshop(porter.FootX,porter.FootZ,2.7f);
                    Capture("Hauling");
                    break;
                case 14:
                    SawyerTrial.Wait(town,()=>town.Available(Good.Plank)==10,"hall pickup");
                    Drive();
                    PressPower("Recover feeder");
                    PressPower("Recover motor");
                    RequireSaw(!Saw().Feeder && !Saw().Motor,"recover idle equipment");
                    SawyerTrial.Wait(town,()=>Operator(town)!=null,"manual work");
                    Capture("Manual");
                    break;
                case 15:
                    SawyerTrial.Wait(town,()=>town.Available(Good.Plank)==12,"last board");
                    Reload();
                    RequireSaw(Saw().MadeToday==4 && Saw().Logs==0 && Cottage().Complete,"finished");
                    SelectSite(town.Sites.IndexOf(Saw()),true);
                    PressOrder(MapCommand.TraceWork);
                    Capture("Delivered");
                    driveStart=null;
                    break;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
