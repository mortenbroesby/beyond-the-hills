#if VALLEY_PROOF
using System;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        ProofAction CheckServices(int step)
        {
            void Wait(Func<bool> done)
            {
                for(int n=0;n<800 && !done();n++) Advance(.05f);
                if(!done()) throw new Exception($"Service step {step}, {town.Sites[1].Status}, {world.ServiceContacts}");
            }
            void View(int index,string name,float size=2.3f)
            {
                var s=town.Sites[index];
                FrameWorkshop(s.X,s.Z,size);
                world.Refresh(0,reduced);
                if(index>1)
                {
                    world.View.transform.position+=UnityEngine.Vector3.up*.89f;
                    world.UpdateAtmosphere(0,reduced,nature);
                }
                toast="";
                Shot(name);
            }
            void Inside(int index,string label,string name)
            {
                SelectSite(index,true);
                ExecuteMap(MapCommand.Inside,0);
                Advance(.05f);
                if(visit?.House!=town.Sites[index] || BuildingActivity()?.Contains(label)!=true)
                    throw new Exception($"Room {index} expected {label}, saw {BuildingActivity()}");
                Shot(name);
            }
            switch(step)
            {
                case 1:
                    chosenValley=Valley.Meadow;
                    difficulty=Difficulty.Easy;
                    BeginWorkshopProof();
                    SeedStudy(Study.Sawing);
                    SeedStudy(Study.Joinery);
                    SeedStudy(Study.Hospitality);
                    nature=true;
                    reduced=false;
                    town.RegisterSite(new Site {Kind=Kind.Carpenter,Complete=true,X=-5});
                    town.RegisterSite(new Site {Kind=Kind.Tavern,Complete=true,X=3});
                    town.RegisterSite(new Site {Kind=Kind.School,Complete=true,Z=-5});
                    town.SetStock(Good.Plank,0);
                    if(town.OrderFurniture(1,2) || town.Invite(2)) throw new Exception("Unfunded service");
                    View(1,"Waiting");
                    break;
                case 2:
                    town.SetStock(Good.Plank,5);
                    if(!town.OrderFurniture(1,2)) throw new Exception(town.FurnitureIssue(1));
                    Wait(()=>town.InsideAtWork(town.Sites[1])!=null);
                    if(world.ServiceContacts!=default) throw new Exception("Sound on approach");
                    Wait(()=>world.ServiceContacts.plane==1);
                    world.CheckPlane(1,true);
                    if(!Save()) throw new Exception("Joinery checkpoint");
                    View(1,"Stroke",1.65f);
                    break;
                case >=3 and <=10:
                    paused=true;
                    world.RotateMap(45);
                    Advance(.1f);
                    world.CheckPlane(1,true);
                    if(world.ServiceContacts.plane!=1) throw new Exception("Repeated cut");
                    View(1,"Turn"+step,1.8f);
                    break;
                case 11:
                    paused=false;
                    town.Suspend(1);
                    Wait(()=>town.Available(Good.Plank)==5);
                    world.CheckPlane(1,false);
                    world.CheckStand(1,WorkshopStop.Suspended);
                    if(town.Sites[2].Furnished || world.ServiceContacts.plane!=1) throw new Exception("Cancelled order");
                    View(1,"Closed");
                    break;
                case 12:
                    StartValley(saved);
                    paused=false;
                    reduced=true;
                    Advance(.2f);
                    world.CheckPlane(1,true);
                    if(world.ServiceContacts!=default) throw new Exception("Cut during restore");
                    View(1,"Steady");
                    break;
                case 13:
                    reduced=false;
                    Advance(.05f);
                    if(world.ServiceContacts!=default) throw new Exception("Repeated cut after reduced motion");
                    Inside(1,"Making","Joinery");
                    break;
                case 14:
                    Back();
                    Deselect();
                    Wait(()=>town.Workers.Exists(w=>w.Task==Work.DeliverFurniture));
                    world.CheckPlane(1,false);
                    world.VerifyTrades();
                    Advance(.45f);
                    world.VerifyTrades();
                    View(1,"Bundle");
                    break;
                case 15:
                    Wait(()=>town.Sites[2].Furnished);
                    town.SetStock(Good.Bread,town.SupperCost);
                    if(town.Invite(2) || town.Available(Good.Plank)!=4) throw new Exception("Reserve");
                    View(2,"Tables",3);
                    break;
                case 16:
                    town.SetStock(Good.Bread,town.SupperCost+1);
                    if(!town.Invite(2)) throw new Exception(town.GatheringIssue(2));
                    Wait(()=>town.Sites[2].Gatherings==1);
                    if(world.ServiceContacts.table!=1 || town.Available(Good.Bread)!=town.SupperCost)
                        throw new Exception("Table contact or bread");
                    View(2,"Guests",3);
                    break;
                case 17:
                    Inside(2,"Sharing","Meal");
                    break;
                case 18:
                    Back();
                    Deselect();
                    Wait(()=>!town.Workers.Exists(w=>w.Task==Work.Gather));
                    if(world.ServiceContacts.table!=1) throw new Exception("Repeated meal");
                    View(3,"Unstaffed",3);
                    break;
                case 19:
                    if(!town.AssignScholar()) throw new Exception("No scholar");
                    Wait(()=>town.ScholarPresent);
                    world.CheckStudy(true);
                    if(world.ServiceContacts.page!=1) throw new Exception("School arrival");
                    View(3,"Studying",3);
                    break;
                case 20:
                    int points=town.KnowledgePoints;
                    Wait(()=>town.KnowledgePoints>points);
                    Inside(3,"Studying","Study");
                    break;
                case 21:
                    Back();
                    Deselect();
                    town.PauseStudy();
                    Advance(.05f);
                    world.CheckStudy(false);
                    if(world.ServiceContacts.page!=1) throw new Exception("Dismissal");
                    View(3,"Dismissed",3);
                    break;
                case 22:
                    nature=false;
                    if(!town.AssignScholar()) throw new Exception("Reassign");
                    Wait(()=>town.ScholarPresent);
                    nature=true;
                    Advance(.1f);
                    if(world.ServiceContacts.page!=1) throw new Exception("Muted study");
                    break;
                case 23:
                    town.Suspend(2);
                    town.Suspend(3);
                    Advance(.05f);
                    world.CheckStand(2,WorkshopStop.Suspended);
                    world.CheckStand(3,WorkshopStop.Suspended);
                    world.CheckStudy(false);
                    return ProofAction.Finish;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
