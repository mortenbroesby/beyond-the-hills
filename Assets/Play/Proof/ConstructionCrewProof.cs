#if VALLEY_PROOF
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        ProofAction CheckYardStops(int step)
        {
            void View(WorkshopStop state,string name)
            {
                FrameWorkshop(-4.5f,5.25f,narrow ? 2.85f : 2.35f);
                world.Refresh(0,reduced);
                world.CheckStand(1,state);
                toast="";
                Shot(name);
            }
            void Toggle(string label)
            {
                SelectSite(1,true);
                PressOrder(MapCommand.Suspend,label);
                Deselect();
                Map();
            }
            void Wait(Func<bool> done)
            {
                for(int n=0;n<1000 && !done();n++) Advance(.05f);
                if(!done()) throw new Exception($"Yard {step} {town.Sites[1].Status}");
            }
            switch(step)
            {
                case 1:
                    var village=Town.NewVillage(9,Difficulty.Easy);
                    village.TakeCharge();
                    village.AcknowledgeMail();
                    village.Trees.Clear();
                    village.SetHaulers(0);
                    village.SetStock(Good.Plank,8);
                    if(!village.Place(Kind.Cottage,-4,5)) throw new Exception("Cottage yard");
                    StartValley(null,village);
                    paused=true;
                    View(WorkshopStop.None,"Ready");
                    break;
                case 2:
                    town.SetStock(Good.Plank,1);
                    View(WorkshopStop.Blocked,"Protected");
                    break;
                case 3:
                    Toggle("Suspend");
                    if(!Save()) throw new Exception("Closed yard checkpoint");
                    View(WorkshopStop.Suspended,"Closed");
                    break;
                case 4:
                    StartValley(saved);
                    paused=true;
                    if(town.Available(Good.Plank)!=1) throw new Exception("Lost reserve");
                    View(WorkshopStop.Suspended,"Restored");
                    break;
                case >=5 and <=12:
                    world.RotateMap(45);
                    View(WorkshopStop.Suspended,"Turn"+step);
                    break;
                case 13:
                    Toggle("Resume");
                    View(WorkshopStop.Blocked,"Short");
                    break;
                case 14:
                    town.SetStock(Good.Plank,5);
                    paused=false;
                    Wait(()=>town.Workers.Exists(w=>w.SiteIndex==1 && w.Cargo==Good.Plank));
                    if(town.Sites[1].Planks!=0) throw new Exception("Premature delivery");
                    View(WorkshopStop.None,"Dispatched");
                    break;
                case 15:
                    Wait(()=>town.Sites[1].Progress>.05f);
                    paused=true;
                    Toggle("Suspend");
                    View(WorkshopStop.Suspended,"Footing");
                    break;
                case 16:
                    Toggle("Resume");
                    View(WorkshopStop.None,"Open");
                    break;
                case 17:
                    paused=false;
                    Wait(()=>town.Sites[1].Complete);
                    View(WorkshopStop.None,"Built");
                    break;
                case 18:
                    var yard=new Town();
                    yard.Trees.Clear();
                    yard.RegisterSite(new Site {Kind=Kind.Cottage,X=-4,Z=5,Suspended=true});
                    StartValley(null,yard);
                    paused=true;
                    world.Refresh(0);
                    world.CheckStand(1,WorkshopStop.Suspended);
                    town.Cancel(1);
                    world.Refresh(0);
                    town.RegisterSite(new Site {Kind=Kind.Cottage,X=-4,Z=5});
                    View(WorkshopStop.None,"Replaced");
                    break;
                case 19:
                    var brush=town.Sites[1];
                    brush.Facing=1;
                    brush.Brush.Add(new BrushCell(-4,5));
                    town.SetStock(Good.Plank,0);
                    world.Refresh(0);
                    world.CheckStand(1,WorkshopStop.None);
                    town.Suspend(1);
                    View(WorkshopStop.Suspended,"Clearing");
                    break;
                case 40: return ProofAction.Finish;
                default:
                    // Exercise the real stage-zero models on a controlled plot.
                    var kind=(Kind)(step-19);
                    for(int facing=0;facing<4;facing++)
                    {
                        town.Sites[1]=new Site {Kind=kind,X=-4,Z=5,Facing=facing,Suspended=true};
                        world.Refresh(0);
                        world.CheckStand(1,WorkshopStop.Suspended);
                        town.Suspend(1);
                        world.Refresh(0);
                        world.CheckStand(1,WorkshopStop.Blocked);
                    }
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckTrestle(int step)
        {
            void Wait(Func<bool> done)
            {
                for(int n=0;n<1200 && !done();n++) Advance(.05f);
                if(!done()) throw new Exception($"Trestle {step} {town.Sites.Count} {world.BenchSounds} {town.Workers[0].Status}");
            }
            void FrameYard() => FrameWorkshop(-4.5f,5.25f,narrow ? 2.85f : 2.35f);
            void View(string name)
            {
                FrameYard();
                world.Refresh(0,reduced);
                toast="";
                Shot(name);
            }
            void Quiet(int ticks)
            {
                var before=world.BenchSounds;
                for(int i=0;i<ticks;i++) Advance(.05f);
                if(world.BenchSounds!=before) throw new Exception($"Unexpected tool at {step}: {before} to {world.BenchSounds}");
            }
            switch(step)
            {
                case 1:
                    var village=Town.NewVillage(9,Difficulty.Easy);
                    village.TakeCharge();
                    village.AcknowledgeMail();
                    village.Trees.Clear();
                    village.SetHaulers(0);
                    village.SetStock(Good.Plank,8);
                    village.SetStock(Good.Bread,8);
                    village.Berries=village.Fish=4;
                    if(!village.Place(Kind.Cottage,-4,5)) throw new Exception("Missing work site");
                    village.SetStock(Good.Plank,0);
                    StartValley(null,village);
                    nature=true;
                    reduced=paused=false;
                    FrameYard();
                    Quiet(120);
                    if(town.Sites[1].Progress!=0) throw new Exception("Unfunded frame");
                    View("Waiting");
                    break;
                case 2:
                    town.SetStock(Good.Plank,8);
                    Wait(()=>town.Workers.Exists(w=>w.BuildTicks>0));
                    if(world.BenchSounds!=default) throw new Exception("Tool on delivery");
                    Wait(()=>world.BenchSounds.hammer==1);
                    bool dust=false;
                    if(!world.CheckBenchContact(town.Workers.Find(w=>w.BuildTicks>0),ref dust))
                        throw new Exception("Hammer sounded off the peg");
                    if(town.Sites[1].Stage!=1 || !Save()) throw new Exception("Foundation checkpoint");
                    View("Peg");
                    break;
                case 3:
                    Quiet(2);
                    paused=true;
                    Quiet(6);
                    paused=false;
                    town.Suspend(1);
                    float progress=town.Sites[1].Progress;
                    Quiet(50);
                    if(town.Sites[1].Progress!=progress) throw new Exception("Suspended progress");
                    View("Stopped");
                    break;
                case 4:
                    StartValley(saved);
                    FrameYard();
                    Quiet(1);
                    if(world.BenchSounds!=default) throw new Exception("Strike on restore");
                    nature=false;
                    Quiet(28);
                    nature=true;
                    reduced=true;
                    Quiet(30);
                    reduced=false;
                    world.Focus(12,12);
                    Quiet(30);
                    FrameYard();
                    Advance(.6f);
                    if(world.BenchSounds!=default) throw new Exception("Catch-up");
                    Wait(()=>world.BenchSounds.saw>0);
                    if(town.Sites[1].Stage!=2) throw new Exception("Saw outside frame");
                    bool flecks=false;
                    world.CheckBenchContact(town.Workers.Find(w=>w.BuildTicks>0),ref flecks);
                    View("Kerf");
                    break;
                case 5:
                    var builder=town.Workers.Find(w=>w.BuildTicks>0);
                    Wait(()=>world.FittingBoard(builder));
                    // The single board lifts midway through the frame stage.
                    Quiet(builder.BuildTicks*14/100);
                    bool dustWhileFitting=false;
                    if(!world.FittingBoard(builder) || world.CheckBenchContact(builder,ref dustWhileFitting))
                        throw new Exception("Struck during fitting");
                    View("Fitting");
                    break;
                case 6:
                    Wait(()=>town.Sites[1].Complete);
                    if(world.BenchSounds.hammer==0) throw new Exception("Missing roof hammer");
                    Quiet(50);
                    View("Roof");
                    break;
                case 7:
                    if(!town.Demolish(1)) throw new Exception("Remove cottage");
                    var blows=world.BenchSounds.hammer;
                    Wait(()=>town.Dismantling[0].Remaining<DismantleSite.Duration);
                    if(world.BenchSounds.hammer!=blows) throw new Exception("Strike on walk");
                    Wait(()=>world.BenchSounds.hammer>blows);
                    View("Shell");
                    break;
                case 8:
                    Wait(()=>town.Dismantling.Count==0);
                    Quiet(50);
                    View("Cleared");
                    break;
                case 9:
                    // The opening party supplies only two builders. Use the full roster
                    // here so a third worker has to plane by hand.
                    var crew=new Town();
                    crew.DayTick=1200;
                    crew.Trees.Clear();
                    crew.SetHaulers(0);
                    crew.AcknowledgeMail();
                    if(!crew.Place(Kind.Cottage,-4,5)) throw new Exception("Crew cottage");
                    StartValley(null,crew);
                    FrameYard();
                    if(!town.SetCrew(1,3)) throw new Exception("Three builders");
                    Wait(()=>world.BenchSounds.plane>0);
                    if(town.FreeHammers!=0 || !town.Workers.Exists(w=>w.BuildTicks>0 && !w.HasHammer))
                        throw new Exception("Missing hand builder");
                    View("Hand");
                    break;
                case 10:
                    Wait(()=>town.Sites[1].Complete);
                    Wait(()=>town.FreeHammers==2);
                    Quiet(40);
                    break;
                case 11: return ProofAction.Finish;
            }
            return ProofAction.Hold;
        }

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
            Advance(11);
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
