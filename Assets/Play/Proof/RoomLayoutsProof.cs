#if VALLEY_PROOF
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        internal void CheckBerryCounter(Site hut)
        {
            var rack=racks.Find(r=>r.Site==hut);
            if(rack==null || rack.Pieces.FindAll(p=>p.gameObject.activeSelf).Count!=town.WaitingBaskets(hut))
                throw new Exception("Berry stock mismatch");
            foreach(var p in rack.Pieces)
                if(p.GetComponent<MeshFilter>().sharedMesh!=willow) throw new Exception("Willow counter basket");
        }
    }

    public sealed partial class ValleyGame
    {
        ProofAction CheckBerryGarden(int step)
        {
            if(step==0 || step>=7) return ProofAction.Hold;
            bool crowded=step>3;
            if(step==1 || step==4)
            {
                chosenValley=Valley.Meadow;
                difficulty=Difficulty.Easy;
                BeginVillageProof();
                town.Trees.Clear();
                town.Finds.Clear();
                Array.Fill(town.Discovered,-1);
                if(!town.Place(Kind.Forager,-5,-5)) throw new Exception("Garden hut");
                var hut=town.Sites[1];
                hut.Complete=hut.MayorField=true;
                if(!town.BuildRoad(-5,-4,-5,0)) throw new Exception("Approach");
                if(crowded)
                {
                    if(!town.Place(Kind.Cottage,-9,-5)) throw new Exception("Neighbour");
                    town.Sites[2].Complete=true;
                }
                for(int n=0;n<2400 && (hut.Patches.Count<9 || hut.Patches.Exists(p=>p.Pending));n++)
                    town.Tick(.05f);
                if(hut.Patches.Count<6 || hut.Patches.Exists(p=>p.Pending) || !town.ValidForaging())
                    throw new Exception("Automatic planting "+hut.Patches.Count);
                // Only ripeness is staged. All locations come from the planting jobs.
                foreach(var p in hut.Patches) p.Age=BerryPatch.Ripen;
                toast="";
            }
            if(step%3!=1) world.RotateMap(45);
            FrameWorkshop(-5,-5,narrow ? 7.3f : 5.85f);
            world.Refresh(0,true);
            Shot("Clusters"+step);
            return ProofAction.Hold;
        }

        ProofAction CheckBerryStall(int step)
        {
            if(step==0 || step>=16) return ProofAction.Hold;
            if(step==1)
            {
                chosenValley=Valley.Meadow;
                difficulty=Difficulty.Easy;
                BeginVillageProof();
                town.Trees.Clear();
                town.Finds.Clear();
                Array.Fill(town.Discovered,-1);
                if(!town.Place(Kind.Forager,-5,-5)) throw new Exception("Berry stand");
                var hut=town.Sites[1];
                hut.Complete=true;
                for(int n=0;n<4;n++)
                    hut.Patches.Add(new BerryPatch {X=-7+n,Z=-3,Painted=true,Picked=n==3,Age=n==3 ? 0 : n*BerryPatch.Ripen/2});
                toast="";
            }
            var stall=town.Sites[1];
            stall.Baskets=Math.Min(3,step-1);
            if(step>=5 && step<=12) world.RotateMap(45);
            world.Refresh(0,true);
            world.CheckBerryCounter(stall);
            if(step==14)
            {
                world.Focus(-5.5f,-3);
                world.Size=zoom=narrow ? 3.65f : 1.55f;
            }
            else FrameWorkshop(-5,-5,step>=13 ? 3.75f : 1.64f);
            Shot("Hut"+step);
            return ProofAction.Hold;
        }

        ProofAction CheckOrnaments(int step)
        {
            if(step<3) return CheckWorkingPlots(step);
            if(step>=18) return ProofAction.Hold;
            if(step==3 || step==15)
            {
                DecorateMode();
                void Put(int x,int z,PlotKind kind)
                {
                    Choose(kind);
                    SelectSpot(new Vector2Int(x,z));
                    int count=town.Plots.Count;
                    ConfirmSpot();
                    if(town.Plots.Count!=count+1) throw new Exception($"Decoration {kind} {x},{z} {town.DecorationIssue(x,z,kind)}");
                }
                if(step==15)
                {
                    foreach(var plot in town.Plots.ToArray())
                        if(!town.Decorate(plot.GX,plot.GZ,PlotKind.Clear)) throw new Exception("Reset display");
                    Put(-17,-10,PlotKind.Scarecrow);
                    Put(-13,-17,PlotKind.Haystack);
                    Put(-6,-17,PlotKind.Haystack);
                    Put(-11,0,PlotKind.FlowerTub);
                    Put(-17,-9,PlotKind.Lantern);
                    Put(-9,0,PlotKind.Lantern);
                    for(int i=0;i<5;i++)
                    {
                        Put(-16+i,0,PlotKind.Hedge);
                        Put(-17,-6+i,PlotKind.StoneWall);
                    }
                    Choose(PlotKind.Walk);
                    Map();
                }
                else
                {
                    var items=new[]{PlotKind.Scarecrow,PlotKind.Haystack,PlotKind.FlowerTub,
                        PlotKind.Hedge,PlotKind.StoneWall,PlotKind.Lantern};
                    for(int i=0;i<items.Length;i++) Put(-17+i,0,items[i]);
                    Put(-13,1,PlotKind.StoneWall);
                    Put(-13,2,PlotKind.StoneWall);
                    Put(-14,1,PlotKind.Hedge);
                    Put(-14,2,PlotKind.Hedge);
                    Put(-14,3,PlotKind.Hedge);
                    Put(-12,2,PlotKind.StoneWall);
                    if(town.Decorate(-16,-16,PlotKind.Scarecrow) || town.Decorate(-10,-8,PlotKind.Scarecrow))
                        throw new Exception("Keep fields and roads");
                }
            }
            if(step==4) { Choose(PlotKind.StoneWall); SelectSpot(new Vector2Int(-11,2)); }
            if(step==5) { Choose(PlotKind.FlowerTub); SelectSpot(new Vector2Int(-16,2)); }
            if(step==6) { Choose(PlotKind.Walk); Map(); }
            if(step>6 && step<=14) world.RotateMap(45);
            if(step==14 && !town.Decorate(-13,2,PlotKind.Clear)) throw new Exception("Clear corner");
            world.Refresh(0,true);
            if(step>=15) FrameWorkshop(-5,-5,step==15 ? 5.25f : 3.58f);
            else if(step<6) FrameWorkshop(-7.3f,1.66f,2.45f);
            else FrameWorkshop(-7.25f,0,1.83f);
            Shot("Dressing"+step);
            return ProofAction.Hold;
        }

        ProofAction CheckFieldWind(int step)
        {
            if(step<3) return CheckWorkingPlots(step);
            if(step>=86) return ProofAction.Hold;
            FrameWorkshop(-6.52f,-5.24f,3.04f);
            reduced=step>=75;
            world.Refresh(.0625f,reduced);
            Shot("Wind"+step.ToString("D2"));
            return ProofAction.Hold;
        }

        ProofAction CheckWorkingPlots(int step)
        {
            if(step==0 || step>=14) return ProofAction.Hold;
            if(step==1)
            {
                chosenValley=Valley.Meadow;
                difficulty=Difficulty.Easy;
                BeginVillageProof();
                town.Trees.Clear();
                town.Finds.Clear();
                Array.Fill(town.Discovered,-1);
                if(!town.Place(Kind.Farm,-5,-5)) throw new Exception("Garden farm");
                town.Sites[1].Complete=true;
                toast="";
            }
            var farm=town.Sites[1];
            if(step==13)
            {
                if(!town.Demolish(1)) throw new Exception("Remove garden farm");
                world.Refresh(0,true);
                world.CheckFarmPaths(farm,false);
                return ProofAction.Hold;
            }
            if(step==2)
            {
                if(!town.BuildRoad(-9,-4,-1,-4) || !town.BuildRoad(-5,-4,-5,-1) ||
                    !town.BuildRoad(-5,-6,-5,-9)) throw new Exception("Garden roads");
                for(int q=0;q<4;q++)
                {
                    var crop=new[]{Crop.Wheat,Crop.Carrot,Crop.Barley,Crop.Potato}[q];
                    int first=farm.Field.Length;
                    for(int j=0;j<3;j++)
                    for(int i=0;i<3;i++)
                    {
                        // Leave the inner corners clear for the granary tread.
                        if(q<2 && j==2 && (q==0 ? i==2 : i==0)) continue;
                        town.MarkField(1,new CropSquare((q%2==0 ? -8 : -4)+i,(q<2 ? -8 : -3)+j,crop));
                    }
                    if(farm.Field.Length-first<4) throw new Exception("Missing plot "+q);
                    for(int i=first;i<farm.Field.Length;i++)
                    {
                        farm.Field[i].Tilled=true;
                        farm.Beds[i]=crop==Crop.Barley ? Site.Ripe-1 : farm.RipeAt(i);
                    }
                }
            }
            if(step>=3 && step<=10) world.RotateMap(45);
            if(step==10)
                for(int i=0;i<farm.Beds.Length;i++)
                {
                    if(farm.Field[i].Crop!=Crop.Barley) continue;
                    bool cut=farm.Field[i].Z==-1;
                    farm.Beds[i]=cut ? 0 : farm.RipeAt(i);
                    farm.Field[i].Stubble=cut;
                }
            if(step==11)
                for(int i=0;i<farm.Beds.Length;i++)
                {
                    farm.Field[i].Stubble=false;
                    farm.Beds[i]=i%3==0 ? 1 : farm.RipeAt(i)/2;
                }
            world.Refresh(0,true);
            if(step>1) world.CheckFurrows(1);
            FrameWorkshop(farm.X,farm.Z,step==12 ? 2.45f : narrow ? 7.24f : 5.25f);
            Shot(step==1 ? "Tread" : step==11 ? "Growing" : "Plot"+step);
            if(step==1 || step==12) world.CheckFarmPaths(farm,true);
            return ProofAction.Hold;
        }

        ProofAction CheckGranary(int step)
        {
            if(step==1)
            {
                chosenValley=Valley.Meadow;
                difficulty=Difficulty.Easy;
                BeginVillageProof();
                town.Trees.Clear();
                Array.Fill(town.Discovered,-1);
                if(!town.Place(Kind.Farm,-5,-5)) throw new Exception("Granary yard");
                toast="";
            }
            if(step<2 || step>14) return ProofAction.Hold;
            var farm=town.Sites[1];
            farm.Progress=step>=6 ? 1 : (step-2)*.32f;
            farm.Complete=step>=6;
            farm.ReadyCount=step>=6 && step<14 ? 1 : 0;
            farm.Ready=farm.ReadyCount>0 ? Good.Grain : Good.None;
            if(step>=7) world.RotateMap(45);
            if(step==14)
            {
                // Show the empty landing beside real field meshes at village zoom.
                for(int row=0;row<2;row++)
                for(int cell=0;cell<3;cell++)
                    town.MarkField(1,new CropSquare(-7+cell,-7+row,row==0 ? Crop.Wheat : Crop.Barley));
                if(farm.Field.Length==0) throw new Exception("Missing granary field");
                for(int i=0;i<farm.Field.Length;i++)
                {
                    farm.Field[i].Tilled=true;
                    farm.Beds[i]=i%3==0 ? Site.NeedsCare : farm.RipeAt(i);
                }
            }
            world.Refresh(0,true);
            world.VerifyStage(1);
            world.VerifyFoundations();
            if(farm.Complete) world.VerifyBreadShift(true);
            FrameWorkshop(farm.X,farm.Z,step==14 ? 4.1f : 1.94f);
            Shot(step<6 ? "Stage"+farm.Stage : step==14 ? "Village" : "Granary"+(step-6));
            return ProofAction.Hold;
        }

        ProofAction CheckWorkplaces(int step)
        {
            if(step==1)
            {
                chosenValley=Valley.Meadow;
                difficulty=Difficulty.Easy;
                BeginVillageProof();
                town.Trees.Clear();
                Array.Fill(town.Discovered,-1);
                foreach(var (kind,x,z) in new[]{(Kind.Bakery,-5,0),(Kind.School,0,-5),
                    (Kind.Farm,-5,-5),(Kind.Windmill,0,5)})
                    town.RegisterSite(new Site {Kind=kind,X=x,Z=z,Complete=true});
                if(!town.MarkField(3,new CropSquare(-7,-5),new CropSquare(-7,-6),new CropSquare(-6,-6),new CropSquare(-5,-6),new CropSquare(-4,-6))) throw new Exception("Farm study field");
                Advance(.5f);
                toast="";
            }
            if(step>=2 && step<22)
            {
                int index=(step-2)/4, bearing=(step-2)%4;
                world.Turn(bearing-world.Bearing,true);
                var site=town.Sites[index];
                if(index==0)
                {
                    zoom=world.Size=Mathf.Max(10,7/Aspect);
                    world.Focus(-2,0);
                }
                else
                {
                    zoom=world.Size=site.Kind==Kind.Farm ? Mathf.Max(3.4f,2.95f/Aspect) : Mathf.Max(site.Kind==Kind.School ? 3.1f : 2.7f,2.25f/Aspect);
                    world.Focus(site.X,site.Z-.35f);
                    world.View.transform.position+=Vector3.up*(site.Kind==Kind.School ? 1.87f : 1.33f);
                }
                world.Refresh(0,true);
                world.VerifyTrades();
                Shot((index==0 ? "Village" : site.Kind.ToString())+bearing);
            }
            return ProofAction.Hold;
        }

        ProofAction CheckArchitecture(int step)
        {
            if(step==1)
            {
                chosenValley=Valley.Meadow;
                difficulty=Difficulty.Easy;
                BeginVillageProof();
                town.Trees.Clear();
                Array.Fill(town.Discovered,-1);
                foreach(var study in new[]{Study.Practice,Study.Sawing})
                    town.Knowledge[(int)study]=true;
                town.SetStock(Good.Plank,28);
                town.SetStock(Good.Stone,16);
                town.DayTick=0;
                foreach(var (kind,x,z) in new[]{(Kind.Sawmill,4,-7),(Kind.Warehouse,-5,0),
                    (Kind.Longhouse,-5,-5),(Kind.LoftHouse,0,-5),(Kind.FamilyCottage,-5,5),(Kind.Cottage,-2,5)})
                    if(!town.Place(kind,x,z)) throw new Exception("Place "+kind);
                // Wait for actual deliveries, with a four-minute limit on the six builds.
                for(int seconds=0;seconds<240 && !town.Sites.TrueForAll(s=>s.Complete);seconds+=5)
                    Advance(5);
                if(town.Beds!=18 || !town.Sites.TrueForAll(s=>s.Complete) || !Save())
                    throw new Exception("Complete the six projects and save");
                StartValley(saved);
                if(!town.ValidHomes() || town.Sites.Count!=7 || town.Beds!=18)
                    throw new Exception("Restore village");
                world.VerifyMillStyles();
                toast="";
            }
            if(step==2)
            {
                var store=town.Sites[2];
                CheckWarehouseStock(store);
                var bin=store.Chests[0];
                bin.Slots[0]=new PackSlot {Good=Good.Log,Count=3};
                bin.Slots[1]=new PackSlot {Good=Good.Plank,Count=4};
                bin.Slots[2]=new PackSlot {Good=Good.Stone,Count=2};
                town.SetStock(Good.Log,4);
                var saw=town.Sites[1];
                for(int n=0;n<1000 && !town.Workers.Exists(w=>w.SiteIndex==1 && w.Task==Work.Processing);n++)
                    Advance(.05f);
                if(saw.Logs==0) throw new Exception("Feed the saw");
                world.VerifyTrades();
            }
            if(step>=3 && step<15)
            {
                int shot=step-3, group=shot/4;
                world.Turn(shot%4-world.Bearing,true);
                zoom=world.Size=group==0 ? Mathf.Max(11,10/Aspect) :
                    group==1 ? Mathf.Max(3.75f,3.55f/Aspect) : Mathf.Max(4.1f,3.1f/Aspect);
                if(group==0) world.Focus(-1,0);
                else
                {
                    var subject=town.Sites[group];
                    world.Focus(subject.X,subject.Z-.5f);
                }
                world.View.transform.position+=Vector3.up*(group==2 ? 1.53f : 1);
                world.Refresh(0,true);
                Shot((group==0 ? "Village" : group==1 ? "Mill" : "Store")+shot%4);
            }
            if(step==15)
            {
                var saw=town.Sites[1];
                for(int n=0;n<300 && saw.ReadyCount==0;n++) Advance(.05f);
                if(saw.ReadyCount==0 || saw.Ready!=Good.Plank) throw new Exception("Receive sawn boards");
                world.VerifyTrades();
                FrameWorkshop(saw.X,saw.Z,Mathf.Max(4.1f,3.55f/Aspect));
                Shot("Planks");
            }
            if(step==16 || step==19)
            {
                if(step==16)
                {
                    ExecuteMap(MapCommand.Role,0);
                    SelectSite(1,true);
                    PressOrder(MapCommand.Walk,"Walk to sawmill");
                }
                else Deselect();
                var site=town.Sites[step==16 ? 1 : 2];
                if(step==19 && town.MoveTo(site.GateX,site.GateZ)!="") throw new Exception("Approach "+site.Kind);
                for(int n=0;n<800 && town.HasTarget;n++) town.Tick(.05f);
                EnterRoom(site);
                if(step==16)
                {
                    if(!Personal || panel!=Panel.Map || !town.AtGate(site) || town.AtDoor(site) || town.NearbyBuilding()==site)
                        throw new Exception("Outdoor loading");
                    world.Refresh(0,true);
                }
                else if(panel!=Panel.Room || !RoomVisit.Valid(site)) throw new Exception("Enter "+site.Kind);
            }
            if(step==18 || step==21) Shot(step==18 ? "LoadingArea" : "Stores");
            if(step==22) Back();
            return ProofAction.Hold;
        }

        ProofAction CheckPublicStores(int step)
        {
            if(step==0) return ProofAction.Hold;
            if(step==1)
            {
                CheckBreadShift(1);
                town.Suspend(1);
                town.Suspend(2);
                town.DayTick=1800;
                SeedStudy(Study.Sawing);
                if(!town.Place(Kind.Warehouse,-9,-2)) throw new Exception("Warehouse yard");
                var building=town.Sites[5];
                var furnished=RoomVisit.PreviewRoom(town,(int)Kind.Warehouse).House;
                building.Floor=furnished.Floor;
                building.Chests=furnished.Chests;
                building.Complete=true;
                building.Progress=1;
                nature=true;
                reduced=false;
                paused=true;
                world.Turn(-world.Bearing,true);
                world.Refresh(0);
            }
            var hall=town.Sites[0];
            var store=town.Sites[5];
            var porter=town.Workers[6];
            var bin=store.Chests[0];
            void View(int index,string name,bool full)
            {
                var site=town.Sites[index];
                FrameWorkshop(site.X,site.Z+.6f,2.38f);
                world.Refresh(0,reduced);
                world.CheckStand(index,full ? WorkshopStop.Blocked : WorkshopStop.None);
                world.VerifyBreadShift(reduced);
                toast="";
                Shot(name);
            }
            void Platforms(int bread)
            {
                var expected=new Good[24];
                Array.Fill(expected,Good.Stone);
                Array.Fill(expected,Good.Bread,0,bread);
                world.VerifyWarehouse(store,expected);
                if(town.Available(Good.Bread)!=bread || bin.Slots[0].Count!=bread ||
                    bin.Slots[0].Good!=Good.Bread) throw new Exception("Bread balance "+step);
            }
            void Until(Func<bool> done)
            {
                for(int n=0;n<600 && !done();n++) Advance(.05f);
                if(!done()) throw new Exception("Hall run "+step+" "+porter.Status+" "+town.Sites[3].Status);
            }
            switch(step)
            {
                case 1:
                    View(5,"Empty",false);
                    world.VerifyWarehouse(store);
                    break;
                case 2:
                    View(0,"EmptyTray",false);
                    break;
                case 3:
                    foreach(var site in new[]{hall,store})
                        foreach(var chest in site.Chests)
                            Array.Fill(chest.Slots,new PackSlot {Good=Good.Stone,Count=ProductionCatalog.Item(Good.Stone).Stack});
                    Array.Clear(bin.Slots,0,bin.Slots.Length);
                    View(5,"Crowded",false);
                    break;
                case 4:
                    if(!new RoomVisit(store).Toggle(bin.Cell)) throw new Exception("Make private");
                    bin.Slots[0]=new PackSlot {Good=Good.Log,Count=1};
                    View(5,"Private",true);
                    var stones=new Good[24];
                    Array.Fill(stones,Good.Stone);
                    world.VerifyWarehouse(store,stones);
                    if(town.SpaceFor(Good.Bread)!=0) throw new Exception("Private capacity");
                    break;
                case 5:
                    bin.Slots[0]=default;
                    if(!new RoomVisit(store).Toggle(bin.Cell)) throw new Exception("Reopen");
                    Array.Fill(bin.Slots,store.Chests[1].Slots[0]);
                    bin.Slots[0]=default;
                    town.SetStock(Good.Bread,9);
                    if(town.SpaceFor(Good.Bread)!=1) throw new Exception("Last bread space");
                    View(5,"OneLeft",false);
                    Platforms(9);
                    break;
                case 6:
                    town.Sites[3].Ready=Good.Bread;
                    town.Sites[3].ReadyCount=1;
                    View(0,"StockedTray",true);
                    break;
                case 7:
                    paused=false;
                    Until(()=>porter.Cargo==Good.Bread && porter.Steps>0 && town.ApproachingFoodGate(porter) &&
                        porter.Path.Count-porter.Cursor==1);
                    world.InspectCart(porter,true);
                    View(0,"Receiving",true);
                    Platforms(9);
                    break;
                case 8:
                    int contacts=world.CartContacts;
                    Until(()=>porter.Cargo==Good.None);
                    if(world.CartContacts!=contacts+1 || town.SpaceFor(Good.Bread)!=0)
                        throw new Exception("Expected one unload "+contacts+" to "+world.CartContacts);
                    paused=true;
                    View(5,"Full",true);
                    Platforms(10);
                    if(!Save()) throw new Exception("Full stores save");
                    break;
                case 9:
                    StartValley(saved);
                    paused=true;
                    world.Turn(-world.Bearing,true);
                    break;
                case >=10 and <=25:
                    world.RotateMap(45);
                    Advance(.05f);
                    View(step<18 ? 5 : 0,"Turn"+step,true);
                    Platforms(10);
                    if(world.CartContacts!=0) throw new Exception("Repeated delivery");
                    break;
                case 26:
                    town.SetStock(Good.Bread,3);
                    View(5,"Withdrawn",false);
                    Platforms(3);
                    break;
                case 27:
                    View(0,"ThreeLoaves",true);
                    town.SetStock(Good.Stone,town.Available(Good.Stone)-1);
                    break;
                case 28:
                    View(0,"Open",false);
                    if(world.CartContacts!=0) throw new Exception("Withdrawal noise");
                    break;
                case 29:
                    return ProofAction.Finish;
            }
            return ProofAction.Hold;
        }

        void CheckWarehouseStock(Site warehouse)
        {
            void Check(params Good[] expected)
            {
                world.Refresh(0,true);
                world.VerifyWarehouse(warehouse,expected);
            }
            var bin=warehouse.Chests[0];
            Check();
            bin.Slots[0]=new PackSlot {Good=Good.Log,Count=2};
            bin.Slots[1]=new PackSlot {Good=Good.Plank,Count=1};
            Check(Good.Log,Good.Log,Good.Plank);
            bin.Slots[0]=new PackSlot {Good=Good.Stone,Count=2};
            Check(Good.Stone,Good.Stone,Good.Plank);
            bin.Slots[0]=bin.Slots[1]=default;
            var room=new RoomVisit(warehouse);
            if(!room.Toggle(bin.Cell)) throw new Exception("Private warehouse bin");
            bin.Slots[0]=new PackSlot {Good=Good.Stone,Count=1};
            Check();
            bin.Slots[0]=default;
            if(!room.Toggle(bin.Cell)) throw new Exception("Shared warehouse bin");
            Check();
        }

        ProofAction CheckLargerHomes(int step)
        {
            if(step==1)
            {
                difficulty=Difficulty.Easy;
                chosenValley=Valley.Meadow;
                BeginVillageProof();
                town.Trees.Clear();
                Array.Fill(town.Discovered,-1);
                town.SetStock(Good.Plank,12);
                town.SetStock(Good.Stone,6);
                town.DayTick=0;
                if(!town.Place(Kind.Longhouse,-10,0) || !town.Place(Kind.LoftHouse,-5,0))
                    throw new Exception("Place six-person homes");
                Advance(100);
                if(town.Beds!=12 || !town.ValidHomes() || !Save()) throw new Exception("Complete large homes");
                StartValley(saved);
                if(town.Beds!=12 || !town.ValidHomes()) throw new Exception("Restore large homes");
                toast="";
            }
            if(step>=2 && step<=13)
            {
                int shot=step-2, turn=shot%4, group=shot/4;
                world.Turn(turn-world.Bearing,true);
                zoom=world.Size=group==0 ? Mathf.Max(7.5f,4.4f/Aspect) :
                    group==1 ? Mathf.Max(3.4f,2.95f/Aspect) : Mathf.Max(3.9f,2.2f/Aspect);
                world.Focus(group==0 ? -7.9f : group==1 ? -10 : -5,-.5f);
                world.View.transform.position+=Vector3.up*(group==2 ? 1.95f : 1.1f);
                world.Refresh(0,true);
                Shot((group==0 ? "Pair" : group==1 ? "Longhouse" : "Loft")+turn);
            }
            if(step>=14 && step<=23 && (step-14)%3==0)
            {
                if(step==14 && !town.TakeControl(town.Player)) throw new Exception("Guide Runa");
                if(step!=14) Back();
                int index=step==23 ? 0 : (step-14)/3-1;
                var house=town.Sites[step==23 ? 2 : 1];
                var door=Town.HouseEntrance(house,index);
                if(town.MoveTo(door.X,door.Z)!="") throw new Exception("Walk to "+house.Kind);
                for(int n=0;n<800 && town.HasTarget;n++) town.Tick(.05f);
                EnterRoom(house);
                if(panel!=Panel.Room || visit.Feet!=visit.Door+index*RoomVisit.DoorSpacing ||
                    visit.Count!=(house.Kind==Kind.Longhouse ? 7 : 3) || !RoomVisit.Valid(house))
                    throw new Exception("Wrong landing "+house.Kind+" "+index);
            }
            if(step==19) Shot("VerandaRoom");
            if(step==26 || step==29) SwitchRoomLevel((step-23)/3);
            if(step==25 || step==28 || step==31)
            {
                if(visit.Level!=(step-25)/3 || visit.Beds!=2) throw new Exception("Loft floor");
                Shot("Level"+visit.Level);
            }
            if(step==32) Back();
            return ProofAction.Hold;
        }

        ProofAction CheckCottages(int step)
        {
            if(step==1)
            {
                difficulty=Difficulty.Easy;
                chosenValley=Valley.Meadow;
                BeginVillageProof();
                town.Trees.Clear();
                Array.Fill(town.Discovered,-1);
                town.SetStock(Good.Plank,9);
                town.DayTick=0;
                if(!town.Place(Kind.Cottage,-9,0) || !town.Place(Kind.FamilyCottage,-5,0))
                    throw new Exception("Place both cottages");
                Advance(100);
                if(town.Beds!=6 || !town.ValidHomes() || !Save()) throw new Exception("Complete the two homes");
                StartValley(saved);
                if(town.Beds!=6 || town.Sites[1].HomeBeds!=2 || town.Sites[2].HomeBeds!=4)
                    throw new Exception("Restore both homes");
                toast="";
            }
            if(step>=2 && step<=13)
            {
                int shot=step-2, turn=shot%4, group=shot/4;
                world.Turn(turn-world.Bearing,true);
                zoom=world.Size=group==0 ? 7.5f : Mathf.Max(group==2 ? 3.25f : 2.6f,2.05f/Aspect);
                world.Focus(group==0 ? -7.25f : group==1 ? -9.5f : -5,-.5f);
                world.View.transform.position+=Vector3.up*(group==2 ? 1.26f : .91f);
                world.Refresh(0,true);
                Shot((group==0 ? "Village" : group==1 ? "Turf" : "Family")+turn);
            }
            if(step==14 || step==17)
            {
                if(step==14 && !town.TakeControl(town.Player)) throw new Exception("Control Runa");
                if(step==17) Back();
                var house=town.Sites[step==14 ? 1 : 2];
                if(town.MoveTo(house.GateX,house.GateZ)!="") throw new Exception("Walk to the cottage");
                for(int n=0;n<600 && !town.AtDoor(house);n++) town.Tick(.05f);
                EnterRoom(house);
                if(panel!=Panel.Room || visit.Count!=house.HomeBeds+1 || !RoomVisit.Valid(house))
                    throw new Exception("Furnished home and usable entrance");
            }
            if(step==16 || step==19) Shot(step==16 ? "TurfRoom" : "FamilyRoom");
            if(step==20) Back();
            if(step==21 || step==22)
            {
                BeginVillageProof();
                var kind=step==21 ? Kind.Cottage : Kind.FamilyCottage;
                town.SetStock(Good.Plank,9);
                if(!town.Place(kind,-5,0)) throw new Exception("Place "+kind);
                FrameWorkshop(-5,-.5f,3.25f);
                for(int stage=1;stage<=4;stage++)
                {
                    for(int tick=0;tick<600 && town.Sites[1].Stage<stage;tick++) Advance(.05f);
                    if(town.Sites[1].Stage!=stage) throw new Exception("Missing "+kind+" stage "+stage);
                    world.VerifyStage(1);
                    if(stage==2)
                    {
                        var home=town.Sites[1];
                        world.VerifyBoardStack(1,home.Planks);
                        for(int tick=0;tick<600 && home.Progress<.60f;tick++) Advance(.05f);
                        if(home.Stage!=2) throw new Exception("Missed frame work");
                        world.VerifyBoardStack(1,1);
                    }
                }
            }
            return ProofAction.Hold;
        }

        float inspectionZoom;
        int orderedCell,initialPlanks;

        void CheckFreeCamera()
        {
            var centre=world.Centre;
            float size=world.Size,tilt=world.View.transform.forward.y,startZoom=zoom;
            for(int i=0;i<165;i++) RotateView(KeyTurn(false,true,1f/60));
            RotateView(KeyTurn(false,true,1.5f));
            RotateView(KeyTurn(false,false,1));
            if(Mathf.Abs(world.Yaw-22.5f)>.01f || world.Centre!=centre || world.Size!=size ||
               Mathf.Abs(tilt-world.View.transform.forward.y)>.0001f ||
               Vector2.Distance(world.GroundAt(world.View.pixelRect.center),centre)>.01f)
                throw new Exception("Free rotation changed focus, tilt or projection");

            var a=new Touch { fingerId=7,position=Vector2.zero,phase=TouchPhase.Moved };
            var b=new Touch { fingerId=9,position=new Vector2(100,0),phase=TouchPhase.Moved };
            steering=dragging=true;
            if(!CaptureGesture(2) || steering || dragging) throw new Exception("Gesture takeover");
            CameraPair(a,b,false);
            b.position=new Vector2(102,1);
            CameraPair(a,b,false);
            b.position=new Vector2(100+8*scale,8*scale);
            CameraPair(a,b,false);
            if(world.Yaw!=22.5f || zoom!=startZoom) throw new Exception("Jitter or ambiguous movement");
            b.position=new Vector2(140,3);
            CameraPair(b,a,false);
            b.position=new Vector2(100,100);
            CameraPair(a,b,false);
            CameraPair(a,b,false);
            if(world.Yaw!=22.5f || Mathf.Abs(zoom-startZoom/Mathf.Sqrt(2))>.001f)
                throw new Exception("Pinch changed angle or lost scale");
            b.position=new Vector2(110,0);
            CameraPair(a,b,false);
            if(world.Yaw!=22.5f || Mathf.Abs(zoom-startZoom/1.1f)>.001f)
                throw new Exception("Reversed pinch");
            b.fingerId=11;
            b.position=new Vector2(100,0);
            CameraPair(a,b,false);
            float heldZoom=zoom;
            b.position=new Vector2(100,30);
            CameraPair(a,b,false);
            b.position=new Vector2(160,160);
            CameraPair(a,b,false);
            b.phase=TouchPhase.Canceled;
            CameraPair(a,b,false);
            if(Mathf.Abs(world.Yaw-67.5f)>.01f || zoom!=heldZoom || previousPair!=Vector2.zero)
                throw new Exception("Twist changed zoom or contact replacement jumped");
            if(!CaptureGesture(1) || !pinching || !CaptureGesture(0) || pinching || CaptureGesture(1))
                throw new Exception("Gesture release leaked or blocked a fresh tap");
            zoom=startZoom;
            RotateView(KeyTurn(true,false,.5f));
            world.Refresh(0,true);
        }

        ProofAction CheckVillageRooms(int step)
        {
            switch(step)
            {
                case 1:
                    difficulty=Difficulty.Easy;
                    chosenValley=Valley.Meadow;
                    BeginVillageProof();
                    town.Trees.Clear();
                    Array.Fill(town.Discovered,-1);
                    town.SetStock(Good.Plank,12);
                    town.SetStock(Good.Stone,6);
                    town.DayTick=0;
                    if(!town.Place(Kind.LoftHouse,-5,0)) throw new Exception("Place loft");
                    Advance(100);
                    SelectSite(1,true);
                    initialPlanks=town.Available(Good.Plank);
                    inspectionZoom=zoom;
                    CheckFreeCamera();
                    Shot("Inspect");
                    break;
                case 2:
                    PressOrder(MapCommand.Inside);
                    GuestAction("Stairs");
                    var a=new Touch { fingerId=1,phase=TouchPhase.Moved };
                    var b=new Touch { fingerId=2,phase=TouchPhase.Moved,position=Vector2.right*100 };
                    CaptureGesture(2);
                    CameraPair(a,b,true);
                    var initialRotation=world.InteriorCamera(false).transform.rotation;
                    b.position=new Vector2(140,4);
                    CameraPair(a,b,true);
                    if(world.InteriorCamera(false).transform.rotation!=initialRotation)
                        throw new Exception("Room pinch rotated");
                    CaptureGesture(0);
                    CaptureGesture(2);
                    b.position=Vector2.right*100;
                    CameraPair(a,b,true);
                    b.position=new Vector2(100,100*Mathf.Tan(22.5f*Mathf.Deg2Rad));
                    CameraPair(a,b,true);
                    CaptureGesture(0);
                    if(Mathf.Abs(world.InteriorCamera(false).transform.forward.z)>.001f ||
                       zoom!=inspectionZoom) throw new Exception("Room twist");
                    AdvanceRoom(0);
                    Shot("Axis");
                    if(Personal || !villageRoom || town.Controlled>=0 || visit.Level!=1 ||
                        hitLayer.Q<ScreenAction>("Sleep")!=null) throw new Exception("Village inspection");
                    break;
                case 3:
                    GuestAction("Plan chest");
                    world.RotateRoom(-63);
                    if(Mathf.Abs(world.Yaw-22.5f)>.01f) throw new Exception("Outdoor angle changed");
                    orderedCell=visit.Cells-visit.Width*3+1;
                    RoomTap(world.RoomPixel(orderedCell));
                    if(!canPlacePiece || previewCell!=orderedCell) throw new Exception("Preview chest");
                    AdvanceRoom(0);
                    Shot("Preview");
                    break;
                case 4:
                    GuestAction("Order · 1 plank");
                    for(int i=0;i<200 && town.RoomBuilder(visit.House)==null;i++) Advance(.05f);
                    if(town.RoomBuilder(visit.House)?.Cargo!=Good.Plank || !Save()) throw new Exception("Save delivery");
                    Shot("Delivery");
                    break;
                case 5:
                    StartValley(saved);
                    SelectSite(1,true);
                    PressOrder(MapCommand.Inside);
                    GuestAction("Stairs");
                    for(int i=0;i<400 && town.RoomBuilder(visit.House)?.Timer>50;i++) Advance(.05f);
                    if(town.RoomBuilder(visit.House)==null || visit.ItemAt(orderedCell)!=Furnishing.None)
                        throw new Exception("Restored delivery");
                    Shot("Build");
                    break;
                case 6:
                    Advance(5);
                    if(visit.ItemAt(orderedCell)!=Furnishing.Store || town.Available(Good.Plank)!=initialPlanks-1)
                        throw new Exception("Completed public chest");
                    Shot("Built");
                    break;
                case 7:
                    RoomTap(world.RoomPixel(1));
                    GuestAction("Remove bed");
                    GuestAction("Plan bed");
                    RoomTap(world.RoomPixel(1));
                    GuestAction("Order bed");
                    Advance(25);
                    if(visit.ItemAt(1)!=Furnishing.Bed || town.Beds!=6 || town.Available(Good.Plank)!=initialPlanks-1)
                        throw new Exception("Replacement bed");
                    GuestAction("Outside");
                    if(panel!=Panel.Map || Personal || zoom!=inspectionZoom || town.Controlled>=0)
                        throw new Exception("Return to Village");
                    break;
                case 8:
                    SelectSite(0,true);
                    PressOrder(MapCommand.Inside);
                    Back();
                    if(visit!=null || panel!=Panel.Map) throw new Exception("Leave hall");
                    foreach(Kind kind in Enum.GetValues(typeof(Kind)))
                    {
                        var site=new Site { Kind=kind,Complete=true };
                        if(!site.Outdoor) continue;
                        town.RegisterSite(site);
                        SelectSite(town.Sites.Count-1,false);
                        RefreshScreen();
                        for(int i=0;i<siteLayer.childCount;i++)
                            if(siteLayer[i] is SiteAction key && key.Command==MapCommand.Inside)
                                throw new Exception("Inside outdoor site "+kind);
                    }
                    return ProofAction.Finish;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckRackTransfers(int step)
        {
            void Press(string caption)
            {
                RefreshScreen();
                SubmitButton(hitLayer.Q<ScreenAction>(caption) ?? throw new Exception("Missing rack control "+caption));
                RefreshScreen();
            }
            void Arrive()
            {
                for(int n=0;n<200 && (roomGoal>=0 || !world.AtRoomCell(visit.Feet));n++) AdvanceRoom(.05f);
                if(!usingRack || !visit.AtRack || roomGoal>=0) throw new Exception("Rack approach");
            }
            void VisitSupplySite(Kind kind,Good ready=Good.None)
            {
                var site=new Site { Kind=kind,Complete=true,X=-4,
                    Z=kind==Kind.Windmill ? (ready==Good.None ? -5 : 4) : town.Sites.Count*3,
                    Ready=ready,ReadyCount=ready==Good.None ? 0 : 1 };
                town.RegisterSite(site);
                var hero=town.Workers[town.Controlled];
                hero.X=site.GateX;
                hero.Z=site.GateZ;
                if(kind==Kind.Windmill)
                {
                    world.Focus(hero.X,hero.Z);
                    world.Refresh(0,true);
                }
                EnterRoom(site);
                Press("Supplies");
                Arrive();
            }
            switch(step)
            {
                case 1:
                    chosenValley=Valley.Meadow;
                    difficulty=Difficulty.Easy;
                    BeginRunaProof(false);
                    town.Trees.Clear();
                    if(!town.Place(Kind.Woodcutter,-7,4)) throw new Exception("Place rack");
                    var shed=town.Sites[1];
                    shed.Complete=true;
                    var runa=town.Workers[town.Controlled];
                    runa.X=shed.GateX;
                    runa.Z=shed.GateZ;
                    if(!runa.Add(Good.Log,2,true)) throw new Exception("Pack logs");
                    EnterRoom(shed);
                    if(panel!=Panel.Map || town.NearbyBuilding()==shed) throw new Exception("Outdoor rack");
                    world.Refresh(0,true);
                    SelectSite(1,true);
                    Shot("RackApproach");
                    break;
                case 2:
                    PressOrder(MapCommand.DeliverLog,"Stack log");
                    if(town.Sites[1].Logs!=1 || !Save() || saved==null) throw new Exception("Save rack transfer");
                    Shot("RackGiven");
                    break;
                case 3:
                    StartValley(saved);
                    SelectSite(1,true);
                    if(SelectedSite.Logs!=1) throw new Exception("Restored rack");
                    Shot("RackRestored");
                    break;
                case 4:
                case 5:
                case 6:
                case 7:
                    var kind=new[]{Kind.Quarry,Kind.Forester,Kind.HaulingPost,Kind.Fishery}[step-4];
                    var yard=new Site { Kind=kind,Complete=true,X=step%2==0 ? 5 : -5,Z=step<6 ? -6 : 8 };
                    town.RegisterSite(yard);
                    world.Refresh(0,true);
                    SelectSite(town.Sites.IndexOf(yard),true);
                    EnterRoom(yard);
                    RefreshScreen();
                    if(panel!=Panel.Map || siteLayer.Q<SiteAction>("Enter")!=null) throw new Exception("Outdoor "+kind);
                    PressOrder(MapCommand.Workplace);
                    if(!workplacePage || !Personal) throw new Exception("Workplace "+kind);
                    RefreshScreen();
                    CloseInspector();
                    Shot(kind+"Outside");
                    break;
                case 8:
                    SelectSite(1,true);
                    PressOrder(MapCommand.TakeLog,"Take log");
                    if(SelectedSite.Logs!=0 || town.Workers[town.Controlled].Count(Good.Log)!=2) throw new Exception("Recovered pack");
                    Deselect();
                    VisitSupplySite(Kind.Farm,Good.Grain);
                    Press("Take grain");
                    world.CheckRoomStock();
                    if(town.Workers[town.Controlled].FreshGrain!=1) throw new Exception("Seed pickup");
                    Shot("RackHarvest");
                    break;
                case 9:
                    Press("Done");
                    Press("Outside");
                    VisitSupplySite(Kind.Windmill);
                    int seeds=town.GrainSeeds;
                    Press("Give grain");
                    world.CheckRoomStock(Good.Grain);
                    if(town.GrainSeeds!=seeds+1) throw new Exception("Seed return");
                    Shot("RackGrain");
                    break;
                case 10:
                    Press("Done");
                    Press("Outside");
                    VisitSupplySite(Kind.Windmill,Good.Flour);
                    Press("Take flour");
                    Press("Done");
                    Press("Outside");
                    VisitSupplySite(Kind.Bakery);
                    Shot("RackBake");
                    break;
                case 11:
                    Press("Give flour");
                    world.CheckRoomStock(Good.Flour);
                    Press("Done");
                    Press("Outside");
                    StartSettlementProof();
                    var mill=new Site { Kind=Kind.Windmill,Complete=true,X=-6,Z=4,Facing=1 };
                    town.RegisterSite(mill);
                    var walker=town.Workers[town.Controlled];
                    walker.X=mill.GateX;
                    walker.Z=mill.GateZ;
                    walker.OffsetX=walker.OffsetZ=0;
                    world.Size=zoom=PersonalZoom;
                    world.Focus(walker.X,walker.Z);
                    world.Refresh(0,true);
                    stickInput=Vector2.up;
                    Advance(.05f);
                    if(panel!=Panel.Map) throw new Exception("Crossing mill entrance");
                    Shot("MillApproach");
                    break;
                case 12:
                    steering=true;
                    stickInput=Vector2.right;
                    Advance(.05f);
                    if(panel!=Panel.Room || visit.House.Kind!=Kind.Windmill ||
                       Mathf.Abs(world.RoomViewSize-PersonalZoom)>.001f)
                        throw new Exception("Mill walk-in scale");
                    Shot("MillEntry");
                    break;
                case >=13 and <=19:
                    world.RotateRoom(45);
                    AdvanceRoom(0);
                    Shot("MillTurn"+(step-12));
                    break;
                case 20:
                    stickInput=Vector2.down;
                    Advance(.05f);
                    if(panel!=Panel.Map || Mathf.Abs(world.Size-PersonalZoom)>.001f)
                        throw new Exception("Mill walk-out scale");
                    Shot("MillDeparture");
                    Debug.Log("VALLEY rack transfers passed");
                    return ProofAction.Finish;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckRoomSupplies(int step)
        {
            if(step<=2)
            {
                CheckInteriorWork(step);
                world.CheckRoomStock(step==1 ? Array.Empty<Good>() : new[]{Good.Flour});
                Shot(step==1 ? "EmptyBakery" : "FlourAtWork");
            }
            else if(step==3)
            {
                for(int n=0;n<400 && visit.House.ReadyCount==0;n++) town.Tick(.05f);
                AdvanceRoom(0);
                world.CheckRoomStock(Good.Bread);
                Shot("CoolingLoaf");
            }
            else if(step==4)
            {
                for(int n=0;n<600 && visit.House.ReadyCount>0;n++) town.Tick(.05f);
                AdvanceRoom(0);
                world.CheckRoomStock();
                Back();
                var shed=new Site { Kind=Kind.Woodcutter,Complete=true,X=-7,Z=4 };
                town.RegisterSite(shed);
                var runa=town.Workers[town.Controlled];
                runa.X=shed.GateX;
                runa.Z=shed.GateZ;
                world.Refresh(0,true);
                SelectSite(town.Sites.IndexOf(shed),true);
                Shot("EmptyRack");
            }
            else if(step<=8)
            {
                var shed=SelectedSite;
                if(step==5)
                {
                    for(int i=1;i<=Site.LogCapacity;i++)
                        if(!town.Workers[town.Controlled].Add(Good.Log) || !town.DeliverLog(shed))
                            throw new Exception("Shed delivery "+i);
                }
                else world.Turn(1,true);
                world.Refresh(0,true);
                if(shed.Logs!=Site.LogCapacity) throw new Exception("Rack rotated");
                Shot("FullRack"+(step-5));
            }
            else if(step==9)
            {
                for(int i=0;i<Site.LogCapacity;i++)
                    if(!town.TakeLog(SelectedSite)) throw new Exception("Shed pickup");
                Deselect();
                var mill=new Site { Kind=Kind.Sawmill,Complete=true,X=5,Z=-4 };
                town.RegisterSite(mill);
                var runa=town.Workers[town.Controlled];
                runa.X=mill.GateX;
                runa.Z=mill.GateZ;
                town.SetStock(Good.Plank,0);
                SeedStudy(Study.Sawing);
                world.Refresh(0,true);
                SelectSite(town.Sites.IndexOf(mill),true);
                PressOrder(MapCommand.DeliverLog);
                if(mill.Logs!=1 || panel!=Panel.Map) throw new Exception("Outdoor log delivery");
                Shot("MillLog");
            }
            else if(step==10)
            {
                var mill=SelectedSite;
                for(int n=0;n<600 && mill.ReadyCount==0;n++) town.Tick(.05f);
                if(mill.ReadyCount!=2) throw new Exception("Expected two planks");
                PressOrder(MapCommand.TakePlank);
                if(mill.ReadyCount!=1 || panel!=Panel.Map) throw new Exception("Outdoor plank collection");
                Shot("MillBoards");
            }
            else if(step==11)
            {
                Deselect();
                var oven=new Site { Kind=Kind.Bakery,Complete=true,Suspended=true };
                oven.Stores[(int)Good.Flour]=1;
                OpenRoom(new RoomVisit(oven));
                world.CheckRoomStock(Good.Flour);
                Shot("BakeryFlour");
            }
            else
            {
                Back();
                var mill=new Site { Kind=Kind.Windmill,Complete=true,Ready=Good.Flour,ReadyCount=2 };
                OpenRoom(new RoomVisit(mill));
                world.CheckRoomStock(Good.Flour,Good.Flour);
                Shot("MilledFlour");
                Back();
                OpenRoom(new RoomVisit(new Site { Kind=Kind.Farm,Complete=true,Ready=Good.Grain,ReadyCount=1 }));
                world.CheckRoomStock(Good.Grain);
                Back();
                OpenRoom(new RoomVisit(new Site { Kind=Kind.Bakery,Complete=true,Ready=Good.Bread,ReadyCount=1 }));
                world.CheckRoomStock(Good.Bread);
                Back();
                Debug.Log("VALLEY room supplies passed");
                return ProofAction.Finish;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckInteriorWork(int step)
        {
            if(step==1)
            {
                chosenValley=Valley.Meadow;
                difficulty=Difficulty.Easy;
                BeginRunaProof(false);
                town.Trees.Clear();
                var oven=new Site { Kind=Kind.Bakery,Complete=true,X=-4,Z=-1 };
                town.RegisterSite(oven);
                town.SetStock(Good.Flour,1);
                var runa=town.Workers[town.Controlled];
                runa.X=oven.GateX;
                runa.Z=oven.GateZ;
                EnterRoom(oven);
                if(visit==null || world.BenchProof.hot || world.BenchProof.staffed)
                    throw new Exception("Idle oven");
                toast="";
                Shot("IdleBakery");
            }
            else if(step==2)
            {
                var oven=visit.House;
                for(int n=0;n<600 && town.InsideAtWork(oven)==null;n++) town.Tick(.05f);
                reduced=false;
                Advance(.05f);
                var baker=town.InsideAtWork(oven);
                var active=world.BenchProof;
                if(baker==null || !active.hot || !active.staffed || !world.RoomActivity.Contains(baker.Name))
                    throw new Exception("Baker missing "+oven.Status);
                paused=true;
                Advance(.1f);
                paused=false;
                if(active!=world.BenchProof) throw new Exception("Paused oven moved");
                reduced=true;
                Advance(.1f);
                reduced=false;
                if(active!=world.BenchProof) throw new Exception("Reduced oven moved");
                Advance(.13f);
                if(active.pin==world.BenchProof.pin || active.flame==world.BenchProof.flame)
                    throw new Exception("Static oven");
                Shot("BakerAtWork0");
            }
            else if(step<=5)
            {
                world.TurnRoom(1);
                Advance(.1f);
                Shot("BakerAtWork"+(step-2));
            }
            else if(step==6)
            {
                for(int n=0;n<400 && town.InsideAtWork(visit.House)!=null;n++) town.Tick(.05f);
                Advance(.05f);
                if(world.BenchProof.hot || world.BenchProof.staffed || world.RoomActivity!=null)
                    throw new Exception("Oven still occupied");
                Back();
                SeedStudy(Study.Metalworking);
                town.SetStock(Good.Log,1);
                var kiln=new Site { Kind=Kind.Kiln,Complete=true,X=-7,Z=4 };
                town.RegisterSite(kiln);
                if(!town.OrderBatch(town.Sites.IndexOf(kiln))) throw new Exception("Order kiln batch");
                var runa=town.Workers[town.Controlled];
                runa.X=kiln.GateX;
                runa.Z=kiln.GateZ;
                EnterRoom(kiln);
                if(visit==null || world.BenchProof.hot) throw new Exception("Cold kiln");
                for(int n=0;n<600 && town.InsideAtWork(kiln)==null;n++) town.Tick(.05f);
                Advance(.05f);
                if(!world.BenchProof.hot || !world.BenchProof.staffed) throw new Exception("Kiln "+kiln.Status);
                Shot("KilnAtWork");
            }
            else if(step==7)
            {
                town.Suspend(town.Sites.IndexOf(visit.House));
                Advance(.05f);
                if(world.BenchProof.hot || world.BenchProof.staffed) throw new Exception("Suspended kiln");
                Back();
                var mill=new Site { Kind=Kind.Sawmill,Complete=true,X=5,Z=-4 };
                town.RegisterSite(mill);
                mill.Stores[(int)Good.Log]=1;
                town.SetStock(Good.Plank,0);
                var runa=town.Workers[town.Controlled];
                runa.X=mill.GateX;
                runa.Z=mill.GateZ;
                for(int n=0;n<600 && town.InsideAtWork(mill)==null;n++) town.Tick(.05f);
                EnterRoom(mill);
                if(panel!=Panel.Map || town.InsideAtWork(mill)==null) throw new Exception("Working outdoor sawmill");
                world.Refresh(0,true);
                SelectSite(town.Sites.IndexOf(mill),true);
                Shot("SawAtWork");
            }
            else
            {
                Deselect();
                Debug.Log("VALLEY live bakery, kiln and sawmill passed");
                return ProofAction.Finish;
            }
            return ProofAction.Hold;
        }

        // Independent camera and picking sweep. Gameplay entry and saved storage
        // are exercised through the actual inspectors in CheckNearbyDoors.
        ProofAction CheckInterior(int step)
        {
            if(step==1)
            {
                chosenValley=Valley.Meadow;
                difficulty=Difficulty.Easy;
                BeginRunaProof(false);
                toast="";
                return ProofAction.Hold;
            }
            int index=(step-2)/4, turn=(step-2)%4;
            int kinds=Enum.GetValues(typeof(Kind)).Length;
            if(index<kinds && new Site { Kind=(Kind)index }.Outdoor) return ProofAction.Hold;
            if(index>=kinds+2)
            {
                Back();
                Debug.Log("VALLEY all interiors at four bearings passed");
                return ProofAction.Finish;
            }
            if(turn==0)
            {
                if(visit!=null) { CancelPlacement(); Back(); }
                OpenRoom(RoomVisit.PreviewRoom(town,index));
            }
            else world.TurnRoom(1);
            for(int cell=0;cell<visit.Cells;cell++)
            {
                Vector2 pixel=world.RoomPixel(cell);
                if(pixel.x<0 || pixel.x>=Screen.width || pixel.y<0 || pixel.y>=Screen.height ||
                    world.FloorCell(pixel)!=cell) throw new Exception($"Interior projection {index} {turn} {cell}");
            }
            if(visit.House.IsHome && visit.Ruin==null && !visit.Merchant)
            {
                int start=visit.Feet;
                int next=start-visit.Width;
                if(!visit.CanStep(next)) throw new Exception("Blocked cottage entry");
                RoomTap(world.RoomPixel(next));
                if(roomGoal>=0 || visit.Feet!=start) throw new Exception("Floor tap moved Runa");
                var pixels=world.RoomPixel(next)-world.RoomPixel(start);
                Steer(new Vector2(pixels.x,-pixels.y).normalized*36);
                Advance(.05f);
                if(visit.Feet!=next || world.AtRoomCell(next)) throw new Exception("Steer from door");
                Advance(.2f);
                if(visit.Feet!=next || !world.AtRoomCell(next)) throw new Exception("Release room steering");
                RoomTap(world.RoomPixel(start));
                Advance(.2f);
                Advance(.05f);
                if(visit.Feet!=start || panel!=Panel.Room) throw new Exception("Tap back to door");
            }
            if(index==(int)Kind.Hall && turn==3)
            {
                placing=Furnishing.Store;
                RoomTap(world.RoomPixel(visit.Width+visit.Width/2));
                if(canPlacePiece || roomHint!="Keep the work area clear") throw new Exception("Fixed table");
                Advance(.05f);
            }
            string name=visit.Merchant ? "Post" : visit.Ruin!=null ? "Cabin" : visit.House.Kind.ToString();
            Shot($"Room{name}{turn}");
            return ProofAction.Hold;
        }

        ProofAction CheckRoomLayouts()
        {
            switch(frame)
            {
                case 420:
                    for(int cell=0;cell<visit.Cells;cell++) visit.Remove(cell);
                    if(!visit.Place(40,Furnishing.Chest) || !visit.Place(32,Furnishing.Chest))
                        throw new Exception("Adjacent chest layout");
                    bool overlappingPick=false;
                    for(int turn=0;turn<4;turn++)
                    {
                        var lid=world.ChestLidPixel(40);
                        if(visit.Anchor(world.FloorCell(lid))==32) overlappingPick=true;
                        RoomTap(lid);
                        if(selectedFurniture!=40) throw new Exception("Adjacent lid selected the wrong chest");
                        world.TurnRoom(1);
                    }
                    visit.Remove(selectedFurniture);
                    if(!overlappingPick || visit.Anchor(32)!=32 || !visit.Open(40))
                        throw new Exception("Adjacent chest removal");
                    visit.Remove(32);
                    selectedFurniture=-1;
                    RoomTap(world.RoomPixel(67));
                    Advance(.4f);
                    Advance(.05f);
                    placing=Furnishing.Bed;
                    RoomTap(Vector2.zero);
                    RoomTap(world.RoomPixel(visit.Door));
                    if(placing!=Furnishing.Bed || !visit.Open(visit.Door) || visit.Feet!=67 || canPlacePiece) throw new Exception("Room bounds");
                    Advance(.05f);
                    RoomTap(world.RoomPixel(18));
                    if(!canPlacePiece || visit.Count!=0) throw new Exception("Preview changed floor");
                    Advance(.05f);
                    Shot("CottageGrid");
                    return ProofAction.Hold;
                case 421:
                    ConfirmPiece();
                    placing=Furnishing.Bed;
                    RoomTap(world.RoomPixel(6));
                    ConfirmPiece();
                    placing=Furnishing.Chest;
                    RoomTap(world.RoomPixel(79));
                    ConfirmPiece();
                    placing=Furnishing.Chest;
                    RoomTap(world.RoomPixel(72));
                    ConfirmPiece();
                    if(visit.Count!=4) throw new Exception("Multiple chests");
                    int enteredAt=town.DayTick;
                    RoomTap(world.RoomPixel(0));
                    for(int tick=0;tick<32;tick++) Advance(.1f);
                    if(placing!=Furnishing.None || visit.House.Floor[18]!=Furnishing.Bed || visit.Feet!=0 || !world.AtRoomCell(0) ||
                       enteredAt==town.DayTick || !town.AtDoor(visit.House) || !Save())
                        throw new Exception("Room furnishing, clock and walking");
                    Shot("CottageFloor");
                    return ProofAction.Hold;
                case 422: case 423: case 424: case 425:
                    world.TurnRoom(1);
                    for(int tile=0;tile<visit.Cells;tile++)
                        if(world.FloorCell(world.RoomPixel(tile))!=tile) throw new Exception("Room projection");
                    RoomTap(world.ChestLidPixel(79));
                    if(selectedFurniture!=79) throw new Exception("Chest lid picking");
                    selectedFurniture=-1;
                    Shot("CottageTurn"+(frame-421));
                    return ProofAction.Hold;
                case 426:
                    StartValley(saved);
                    EnterRoom(town.Sites[1]);
                    if(panel!=Panel.Room || visit.House.Floor[18]!=Furnishing.Bed || visit.House.Floor[79]!=Furnishing.Chest)
                        throw new Exception("Room restore");
                    town.DayTick=Town.NightTick;
                    RoomTap(world.RoomPixel(37));
                    UseFurniture();
                    Back();
                    if(confirmSleep || town.Day!=1 || panel!=Panel.Room) throw new Exception("Cancel sleep");
                    UseFurniture();
                    Shot("SleepPrompt");
                    frame=439;
                    return ProofAction.Hold;
                case 440:
                    ConfirmSleep();
                    if(town.Day!=2 || town.Hour!=7 || town.Minute!=0 || !town.AtDoor(visit.House)) throw new Exception("Wake at 07:00");
                    RoomTap(world.RoomPixel(80));
                    UseFurniture();
                    var visitor=town.Workers[town.Controlled];
                    if(panel!=Panel.Chest || !visitor.Add(Good.Log) ||
                        !town.TransferChest(true,0,true,visit) || visit.ChestSlots[0].Good!=Good.Log) throw new Exception("Bedside chest");
                    Shot("RoomChest");
                    return ProofAction.Hold;
                case 441:
                    Back();
                    if(panel!=Panel.Room || !town.TransferChest(false,0,true,visit)) throw new Exception("Return from chest");
                    visit.Remove(37);
                    var outsideRotation=world.View.transform.rotation;
                    TurnFromSettings("Rotate right");
                    RoomTap(world.RoomPixel(visit.Door));
                    if(world.View.transform.rotation!=outsideRotation) throw new Exception("Exterior bearing changed");
                    if(panel!=Panel.Map || !world.View.enabled || !town.AtDoor(town.Sites[1]) || town.Sites[1].Floor[18]!=Furnishing.None)
                        throw new Exception("Room exit");
                    Debug.Log("VALLEY cottage visit passed");
                    frame=426;
                    break;
                case 427:
                    StartSettlementProof();
                    TakeCharge(false);
                    // Grow the rack from real cuts with timber still standing at capacity.
                    for(int x=-5;x<=-2;x++)
                    for(int z=6;z<=10;z++)
                        if(town.GardenGround(x,z) && town.CanRoad(x,z))
                            town.Trees.Add(new Plot {Kind=PlotKind.Sapling,GX=Town.Fine(x),GZ=Town.Fine(z),Growth=1,Ripe=true});
                    if(!town.Place(Kind.Woodcutter,-7,4)) throw new Exception("Lodge placement");
                    for(int tick=0;tick<2000 && town.Carried(Good.Log)==0;tick++) town.Tick(.05f);
                    world.Refresh(0);
                    if(town.Carried(Good.Log)!=1 || !Save() || saved==null) throw new Exception("Save incoming log");
                    CheckRack(0,"RackEmpty");
                    return ProofAction.Hold;
                case 428:
                    StartValley(saved);
                    for(int tick=0;tick<600 && town.Sites[1].Logs==0;tick++) town.Tick(.05f);
                    world.Refresh(.15f);
                    CheckRack(1,"RackLanding");
                    return ProofAction.Hold;
                case 429:
                    world.Refresh(.5f);
                    CheckRack(1,"RackOne");
                    return ProofAction.Hold;
                case 430:
                    for(int tick=0;tick<1800 && town.Sites[1].Logs<2;tick++) town.Tick(.05f);
                    world.Refresh(.5f);
                    CheckRack(2,"RackTwo");
                    return ProofAction.Hold;
                case 431:
                    for(int tick=0;tick<24000 && town.Sites[1].Logs<Site.LogCapacity;tick++) town.Tick(.05f);
                    world.Refresh(0,true);
                    if(!Save() || saved==null) throw new Exception("Full rack save");
                    StartValley(saved);
                    CheckRack(Site.LogCapacity,"RackFull");
                    return ProofAction.Hold;
                case 432:
                    if(!town.Place(Kind.Sawmill,-7,-1)) throw new Exception("Rack mill placement");
                    for(int tick=0;tick<2000 && !town.Workers.Exists(w=>w.Task==Work.FetchLog);tick++) town.Tick(.05f);
                    world.Refresh(0);
                    for(int tick=0;tick<1000 && town.Sites[1].Logs==Site.LogCapacity;tick++) Advance(.025f);
                    var porter=town.Workers.Find(w=>w.Task==Work.HaulLog && w.Cargo==Good.Log);
                    if(porter==null || !Save() || saved==null) throw new Exception("Sawmill pickup");
                    world.CheckLift(porter);
                    CheckRack(Site.LogCapacity-1,"RackPickup");
                    Debug.Log("VALLEY timber rack passed");
                    return ProofAction.Hold;
                case 433:
                    if(!town.AssignHut(1,2) || !Save() || saved.Town.Sites[1].HutFace!=town.Workers[2].Face)
                        throw new Exception("Woodcutter appointment");
                    SelectSite(1,true);
                    Shot("VillageRack");
                    return ProofAction.Hold;
                case 434:
                    if(tool!=Tool.Field)
                    {
                        PressOrder(MapCommand.Cutting);
                        var tree=town.Trees.Find(p=>p.Ripe);
                        world.Focus(Town.Parent(tree.GX),Town.Parent(tree.GZ));
                        world.Size=zoom=narrow?6:5;
                        Paint(new Vector2Int(Town.Parent(tree.GX),Town.Parent(tree.GZ)),true);
                        if(painted.Count!=1 || town.LimitCutting) throw new Exception("Cut preview");
                        Shot("CutArea");
                        frame--;
                        return ProofAction.Hold;
                    }
                    Map();
                    if(town.LimitCutting) throw new Exception("Cancel cut preview");
                    Deselect();
                    SelectWorker(0);
                    PlayAs();
                    town.Hold();
                    Advance(14);
                    FrameRack(town.Sites[1]);
                    Pick(world.View.WorldToScreenPoint(world.Ground(-7,4)+world.View.transform.up*1.15f));
                    if(site!=1 || !Personal) throw new Exception("Resident rack picking");
                    town.MoveTo(-7,5);
                    Advance(20);
                    if(!town.AtGate(town.Sites[1]) || !town.TakeLog(town.Sites[1])) throw new Exception("Resident rack pickup");
                    world.Refresh(0);
                    Shot("ResidentRack");
                    return ProofAction.Hold;
                case 435:
                    EnterRoom(town.Sites[1]);
                    if(panel!=Panel.Map || town.AtDoor(town.Sites[1])) throw new Exception("Shed stays outside");
                    Shot("OutsideWoodcutter");
                    return ProofAction.Hold;
                case 436:
                    Deselect();
                    SeedStudy(Study.Sawing);
                    town.SetStock(Good.Plank,8);
                    town.SetStock(Good.Stone,3);
                    if(!town.Place(Kind.Warehouse,4,4)) throw new Exception("Room warehouse site");
                    Advance(120);
                    foreach(var door in new[]{town.Sites[0],town.Sites[3]})
                    {
                        FrameWorkshop(door.X,door.Z,3.25f);
                        Pick(world.View.WorldToScreenPoint(world.Ground(door.X,door.Z)+world.View.transform.up*1.15f));
                        if(site!=town.Sites.IndexOf(door)) throw new Exception("Pick "+door.Kind);
                        town.MoveTo(door.X,door.Z+1);
                        Advance(25);
                        EnterRoom(door);
                        if(panel!=Panel.Room || !visit.Place(3,Furnishing.Chest) || visit.Place(0,Furnishing.Bed))
                            throw new Exception("Visit "+door.Kind);
                        if(door.Kind==Kind.Hall || door.Kind==Kind.Warehouse)
                        {
                            RoomTap(world.ChestLidPixel(visit.House.StoreCell));
                            if(selectedFurniture!=visit.House.StoreCell) throw new Exception("Store selection");
                            UseFurniture();
                            if(panel!=Panel.Chest || !visit.Shared) throw new Exception("Store access");
                            Back();
                        }
                        Back();
                    }
                    Debug.Log("VALLEY five buildings, private chest, sleep and exit passed");
                    break;
                case 437:
                    chosenValley=Valley.Meadow;
                    difficulty=Difficulty.Easy;
                    StartGuidedProof();
                    ReadRumour();
                    if(town.Known(CurrentClue.X,CurrentClue.Z)) throw new Exception("Early reveal");
                    Shot("Rumour");
                    return ProofAction.Hold;
                case 438:
                    ScoutSecret(Secret.Rune);
                    if(town.Independent || !town.Planning) throw new Exception("Rumour should override gardening only");
                    return ProofAction.Hold;
                case 439:
                    ReadRumour(rumour);
                    Shot("RuneChoice");
                    frame=449;
                    return ProofAction.Hold;
            }
            return ProofAction.Advance;
        }
    }
}
#endif
