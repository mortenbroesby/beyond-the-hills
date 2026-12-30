#if VALLEY_PROOF
using System;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        internal void CheckOrchardEdge(int index,bool open)
        {
            var actor=walkers[index];
            var w=actor.Resident;
            var foot=actor.Root.position;
            if(!actor.Outdoor.tree || (foot.x<w.X-.5f)!=open ||
                !open && (Math.Abs(foot.x-w.X)>.5f || Math.Abs(-foot.z-w.Z)>.5f))
                throw new Exception("Orchard stance "+foot);
        }
    }

    public sealed partial class ValleyGame
    {
        ProofAction CheckOutdoorWork(int step)
        {
            void Check(int baskets=0,int trees=0,int fish=0)
            {
                if(world.OutdoorContacts!=(baskets,trees,fish))
                    throw new Exception($"Outdoor step {step}, expected {baskets}/{trees}/{fish}, got {world.OutdoorContacts}");
            }
            void Wait(Func<bool> done)
            {
                for(int i=0;i<800 && !done();i++) Advance(.05f);
                if(!done()) throw new Exception($"Outdoor step {step} {town.Sites[1].Status}");
            }
            Worker Staff() => town.HutWorker(town.Sites[1]);
            void View(int x,int z,string name)
            {
                FrameWorkshop(x,z,1.8f);
                world.Refresh(0,reduced);
                toast="";
                Shot(name);
            }
            void Start(bool workshop=false)
            {
                chosenValley=Valley.Meadow;
                difficulty=Difficulty.Easy;
                if(workshop) BeginWorkshopProof(); else BeginVillageProof();
                nature=true;
                reduced=false;
                paused=false;
                speed=1;
                Deselect();
            }
            switch(step)
            {
                case 1:
                    Start(true);
                    if(!town.Place(Kind.Forager,3,0)) throw new Exception("Forager");
                    Advance(50);
                    var hut=town.Sites[1];
                    if(hut.Patches.Count!=3 || Staff()==null) throw new Exception("Missing bushes");
                    var patch=hut.Patches[0];
                    patch.Age=BerryPatch.Ripen;
                    Wait(()=>Staff().PickupX==patch.X && Staff().PickupZ==patch.Z && Staff().Timer==10);
                    world.RotateMap(180);
                    View(patch.X,patch.Z,"Picking");
                    Check();
                    break;
                case 2:
                    Wait(()=>Staff().Basket);
                    Check(1);
                    world.VerifyTrades();
                    if(!Save()) throw new Exception("Save loaded basket");
                    Shot("Basket");
                    break;
                case 3:
                    StartValley(saved);
                    paused=false;
                    Wait(()=>town.WaitingBaskets(town.Sites[1])==1);
                    Check();
                    View(3,0,"Counter");
                    break;
                case 4:
                    Wait(()=>town.Berries>0);
                    Check();
                    break;
                case 5:
                    Start();
                    SeedStudy(Study.Sawing);
                    SeedStudy(Study.Nursery);
                    town.FirSeeds=0;
                    if(!town.Place(Kind.Forester,-5,0)) throw new Exception("Lodge");
                    Advance(30);
                    if(town.Sites[1].GroveSet || !town.MarkWood(1,WoodOrder.Apple,new[]{(-6,-4)}) ||
                        !town.AssignHut(1,3)) throw new Exception("Apple order");
                    Advance(.25f);
                    if(town.GroveCount(town.Sites[1])!=0 || town.Workers[3].Task==Work.Replant)
                        throw new Exception("Planted without seed");
                    Check();
                    View(-6,-4,"NoSeed");
                    break;
                case 6:
                    town.FirSeeds=1;
                    Wait(()=>town.Workers[3].Task==Work.Replant && town.Workers[3].Timer==10);
                    View(-6,-4,"Planting");
                    Check();
                    break;
                case >=7 and <=14:
                    paused=true;
                    world.RotateMap(45);
                    Advance(.05f);
                    View(-6,-4,"Turn"+step);
                    Check();
                    break;
                case 15:
                    paused=false;
                    Wait(()=>town.GroveCount(town.Sites[1])==1);
                    if(town.FirSeeds!=0) throw new Exception("Unspent seed");
                    Check(0,1);
                    Shot("Sapling");
                    break;
                case 16:
                    var apple=town.Trees.Find(t=>t.Cultivated && t.Species==WoodOrder.Apple);
                    apple.Age=apple.Species.GrowthTicks()-1;
                    reduced=true;
                    Wait(()=>town.Workers[3].Task==Work.Replant && town.Workers[3].Timer==10);
                    world.CheckOrchardEdge(3,true);
                    // Repaint the same frozen job beside an occupied cell.
                    town.Poles.Add(new Pole(-7,-4));
                    world.Refresh(.3f,true,0);
                    world.CheckOrchardEdge(3,false);
                    town.Poles.RemoveAt(town.Poles.Count-1);
                    world.Refresh(.3f,true,0);
                    world.CheckOrchardEdge(3,true);
                    View(-6,-4,"Orchard");
                    Check(0,1);
                    break;
                case 17:
                    Wait(()=>town.Workers[3].WoodBasket==WoodLoad.Apples);
                    Check(1,1);
                    Advance(.6f);
                    if(town.Workers[3].WoodBasket!=WoodLoad.Apples) throw new Exception("Lost apples");
                    world.VerifyTrades();
                    View(-5,-4,"Apples");
                    break;
                case 18:
                    Wait(()=>town.Berries>0);
                    Check(1,1);
                    break;
                case 19:
                    Start();
                    SeedStudy(Study.Practice);
                    if(!town.Place(Kind.Fishery,5,4)) throw new Exception("Fishery");
                    Wait(()=>Staff()?.Task==Work.Fishing);
                    var fisher=Staff();
                    Wait(()=>fisher.Timer==8);
                    View(fisher.PickupX,fisher.PickupZ,"Cast");
                    world.VerifyTrades();
                    if(!Save()) throw new Exception("Cast checkpoint");
                    Check();
                    break;
                case 20:
                    town.Suspend(1);
                    Advance(.2f);
                    Advance(.3f);
                    Check();
                    if(town.Workers.Exists(w=>w.Catch)) throw new Exception("Interrupted trout");
                    break;
                case 21:
                    StartValley(saved);
                    paused=false;
                    var angler=Staff();
                    FrameWorkshop(angler.X,angler.Z,1.8f);
                    Wait(()=>angler.Catch);
                    Check(0,0,1);
                    world.VerifyTrades();
                    Shot("Trout");
                    break;
                case 22:
                    Wait(()=>town.Fish>0);
                    Check(0,0,1);
                    break;
                case 23:
                    StartValley(saved);
                    paused=false;
                    nature=false;
                    Wait(()=>Staff().Catch);
                    nature=true;
                    Advance(.05f);
                    Check();
                    break;
                case 24: return ProofAction.Finish;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
