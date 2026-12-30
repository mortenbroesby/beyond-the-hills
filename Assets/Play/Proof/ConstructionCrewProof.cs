#if VALLEY_PROOF
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        ProofAction CheckTeacher(int step)
        {
            bool paired=step>=4;
            switch(step)
            {
                case 1: case 4:
                    var village=Town.NewVillage(9,Difficulty.Easy);
                    village.TakeCharge();
                    village.Trees.Clear();
                    village.SetHaulers(0);
                    village.SetStock(Good.Plank,8);
                    village.SetStock(Good.Bread,8);
                    village.Berries=village.Fish=4;
                    village.Workers[1].Practice[(int)Gear.Hammer]=Worker.Trained;
                    if(!village.Place(Kind.Cottage,-4,5)) throw new Exception("Missing training cottage");
                    StartValley(null,village);
                    SelectSite(1,true);
                    break;
                case 2: case 5:
                    if(paired) PressOrder(MapCommand.Crew);
                    PressOrder(MapCommand.Builders);
                    PressOrder(MapCommand.NextWorker);
                    PressOrder(MapCommand.Assign,"Assign Marta");
                    if(paired)
                    {
                        PressOrder(MapCommand.BuilderSlot,"Auto 2");
                        PressOrder(MapCommand.NextWorker);
                        PressOrder(MapCommand.Assign,"Assign Erik");
                    }
                    if(town.Builder(1)!=town.Workers[0] || paired && town.Builder(2)!=town.Workers[1])
                        throw new Exception("Missing named builder");
                    toast="";
                    Shot(paired ? "Pair" : "Solo");
                    break;
                case 3: case 6:
                    PressOrder(MapCommand.DoneBuilder);
                    Deselect();
                    for(int i=0;i<100 && !town.Sites[1].Complete;i++) Advance(.5f);
                    var learner=town.Workers[0];
                    if(!town.Sites[1].Complete || learner.Practice[(int)Gear.Hammer]!=(paired ? 2 : 1) ||
                        learner.BuildingTeacher!=(paired ? town.Workers[1].Face+1 : 0))
                        throw new Exception("Wrong lesson for "+learner.Name+" at "+town.Sites[1].Status);
                    SelectWorker(0);
                    PressOrder(MapCommand.WorkDetails);
                    toast="";
                    Shot(paired ? "Taught" : "Alone");
                    break;
                case 7:
                    SelectSite(0,false);
                    PressOrder(MapCommand.Builders);
                    PressOrder(MapCommand.AutoBuilder);
                    PressOrder(MapCommand.BuilderSlot,"Erik");
                    PressOrder(MapCommand.AutoBuilder);
                    PressOrder(MapCommand.DoneBuilder);
                    Deselect();
                    ExecuteMap(MapCommand.Role,0);
                    Advance(15);
                    if(!town.AtHall || !Save()) throw new Exception("Save at the hall");
                    break;
                case 8:
                    StartValley(saved);
                    if(!town.GuidingHero || town.Workers[0].BuildingTeacher!=town.Workers[1].Face+1)
                        throw new Exception("Lost teacher after restore");
                    OpenNeighbour(0);
                    GuestAction("Say hello");
                    break;
                case 9: case 10:
                    GuestAction("Close");
                    Advance(Town.DaySeconds);
                    OpenNeighbour(0);
                    GuestAction("Say hello");
                    if(town.Workers[0].Talks!=step-7) throw new Exception("Missed daily greeting");
                    if(step==10)
                    {
                        if(!town.ConversationWith(town.Workers[0]).Contains("Erik") || outing.Friend!=town.Workers[1])
                            throw new Exception("Missing lesson or walking companion");
                        Shot("Lesson");
                    }
                    break;
                case 11:
                    GuestAction("Suggest a walk");
                    Advance(2);
                    if(town.Workers[0].Task!=Work.Visit || town.Workers[1].Task!=Work.Visit ||
                        town.Workers[0].SiteIndex!=1 || town.Workers[1].SiteIndex!=1)
                        throw new Exception("Expected a shared walk to the new cottage");
                    Shot("TeacherWalk");
                    break;
            }
            return ProofAction.Hold;
        }

        void OrderWarehouse()
        {
            Advance(4);
            town.SetStock(Good.Plank,8);
            town.SetStock(Good.Stone,3);
            SeedStudy(Study.Sawing);
            if(!town.HallReady || town.FreeHammers!=2 || !town.Place(Kind.Warehouse,-5,0))
                throw new Exception("Return loans and order warehouse");
        }

        Vector2 previousPlane;
        bool pushedPlane,returnedPlane;

        void SampleAssembly(int percent)
        {
            var site=town.Sites[1];
            for(int i=0;i<120 && !site.Complete && site.Progress<percent*.01f;i++) Advance(.05f);
            if(!site.Complete && site.Progress<percent*.01f) throw new Exception("Stalled warehouse "+percent);
            FrameWorkshop(-5.4f,0,3.35f);
            world.Refresh(0);
            world.VerifyAssembly(1);
            if(Environment.GetEnvironmentVariable("VALLEY_WORK_FRAMES")=="1") Shot($"Assembly{percent:000}");
        }

        ProofAction CheckConstructionCrew()
        {
            switch(frame)
            {
                case 390:
                    difficulty=Difficulty.Normal;
                    BeginVillageProof();
                    if(!town.AssignBuilder(1,0) || !town.SetBuilderLimit(3)) throw new Exception("Preferred builder");
                    if(!town.FoundHall() || !town.SetCrew(0,3)) throw new Exception("Crew order");
                    Advance(.25f);
                    FrameWorkshop(0,1.8f,1.95f);
                    if(!town.Workers.Exists(w=>w.HammerPickup>0)) throw new Exception("Pickup");
                    toast="";
                    Shot("ToolPickup");
                    return ProofAction.Hold;
                case 391:
                    Advance(1.35f);
                    if(town.FreeHammers!=0 || town.Crew(0)!=3 || !Save()) throw new Exception("Hall crew");
                    StartValley(saved);
                    if(town.Sites[0].CrewLimit!=3 || town.FreeHammers!=0 || town.Builder(1)!=town.Workers[0] || town.BuilderLimit!=3) throw new Exception("Restore loans");
                    paused=true;
                    float heldFrame=town.Sites[0].Progress;
                    Advance(3);
                    if(town.Sites[0].Progress!=heldFrame || town.FreeHammers!=0) throw new Exception("Paused crew");
                    paused=false;
                    FrameWorkshop(0,1,1.8f);
                    toast="";
                    if(scenario=="crew")
                    {
                        SelectSite(0,false);
                        OpenBuilders();
                        Shot("VillageBuilders");
                    }
                    else Shot("HammerLift");
                    return ProofAction.Hold;
                case 392:
                    Advance(.3f);
                    if(scenario=="crew")
                    {
                        OrderWarehouse();
                        SelectSite(1,true);
                        town.Sites[1].BuildPriority=2;
                        if(!Save() || saved.Town.Sites[1].BuildPriority!=2) throw new Exception("Priority restore");
                        Shot("BuildOrder");
                    }
                    else Shot("HammerStrike");
                    return ProofAction.Hold;
                case 393:
                    if(scenario!="crew") OrderWarehouse();
                    Deselect();
                    for(int i=0;i<120 && town.Sites[1].Progress==0;i++) Advance(.5f);
                    if(!town.Workers.Exists(w=>w.SiteIndex==1 && w.BuildTicks>360) || !Save())
                        throw new Exception("Save warehouse construction");
                    StartValley(saved);
                    if(town.Sites[1].Planks!=4 || town.Sites[1].Stones!=2 || town.Sites[1].Progress<=0)
                        throw new Exception("Restore warehouse deliveries and labour");
                    paused=false;
                    if(scenario!="crew") goto case 545;
                    if(!town.SetCrew(1,3)) throw new Exception("Warehouse crew order");
                    return ProofAction.Hold;
                case >=394 and <=439:
                    SampleAssembly(frame-393);
                    return ProofAction.Hold;
                case 440:
                    // Sample the same framing progress with three, two and one builder.
                    for(int i=0;i<1200 && town.Sites[1].Progress<.462f;i++) Advance(.05f);
                    FrameWorkshop(-5.4f,1,2.4f);
                    world.Refresh(0);
                    world.VerifyCrewWork(1,3);
                    world.Refresh(0,true);
                    world.VerifyCrewWork(1,3);
                    if(!Save() || !town.SetCrew(1,2)) throw new Exception("Release third builder");
                    world.Refresh(0);
                    world.VerifyCrewWork(1,2);
                    if(!town.SetCrew(1,1)) throw new Exception("Release second builder");
                    world.Refresh(0);
                    world.VerifyFrameLift(1);
                    StartValley(saved);
                    paused=false;
                    FrameWorkshop(-5.4f,1,2.4f);
                    world.Refresh(0);
                    previousPlane=world.VerifyCrewWork(1,3);
                    pushedPlane=returnedPlane=false;
                    Shot("CrewRestored");
                    return ProofAction.Hold;
                case >=441 and <=490:
                    if(narrow && frame==441) world.RotateMap(-45);
                    Advance(.05f);
                    if(narrow) FrameWorkshop(-3.9f,.72f,1.08f);
                    else FrameWorkshop(-5.4f,1,2.4f);
                    var plane=world.VerifyCrewWork(1,3);
                    pushedPlane|=plane.x>previousPlane.x+.005f && plane.y<.422f;
                    returnedPlane|=plane.x<previousPlane.x-.005f && plane.y>.43f;
                    previousPlane=plane;
                    if(frame==490 && !(pushedPlane && returnedPlane))
                        throw new Exception("Missing forward cut or raised return");
                    if(Environment.GetEnvironmentVariable("VALLEY_WORK_FRAMES")=="1") Shot($"Crew{frame}");
                    else if(frame==467) Shot("CrewAtWork");
                    else if(frame==490)
                    {
                        SelectSite(1,true);
                        if(town.Crew(1)!=3) throw new Exception("Missing active builders");
                        Shot("ActiveBuild");
                    }
                    return ProofAction.Hold;
                case >=491 and <=544:
                    // The close-up advanced through several wall sections. Resume
                    // the progress samples from the same saved framing point.
                    if(frame==491)
                    {
                        StartValley(saved);
                        paused=false;
                    }
                    SampleAssembly(frame-444);
                    return ProofAction.Hold;
                case 545:
                    Advance(90);
                    if(town.PublicSlots!=288) throw new Exception("Warehouse capacity");
                    FrameWorkshop(-5,0,2.4f);
                    toast="";
                    Shot("Warehouse");
                    return ProofAction.Hold;
            }
            return ProofAction.Advance;
        }
    }
}
#endif
