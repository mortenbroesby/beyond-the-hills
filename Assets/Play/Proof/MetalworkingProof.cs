#if VALLEY_PROOF
using System;
using System.IO;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        internal bool ForgeSparks(int site) => forges[houses[site]].Sparks[0].gameObject.activeSelf;

        // Compare the dispatched walker's actual fitted pose and tools with Runa.
        internal void ReviewSmith(string folder,int index)
        {
            var forge=forges[houses[index]];
            var actor=walkers.Find(a=>a.Resident==forge.Operator);
            var root=new GameObject("Smith scale");
            var camera=root.AddComponent<Camera>();
            var target=new RenderTexture(1180,600,24) { antiAliasing=4 };
            var pixels=new Texture2D(1180,600,TextureFormat.RGB24,false);
            var active=RenderTexture.active;
            var baked=new Mesh();
            var runa=new ResidentRig(Worker.HeroFace,"Runa");
            try
            {
                camera.enabled=false;
                camera.orthographic=true;
                camera.orthographicSize=.71f;
                camera.targetTexture=target;
                camera.cullingMask=1<<30;
                camera.clearFlags=CameraClearFlags.SolidColor;
                camera.backgroundColor=new Color(.91f,.875f,.78f);
                ((SkinnedMeshRenderer)actor.Body).BakeMesh(baked);
                var smith=Draw("Smith",baked,figureKnit,root.transform).transform;
                smith.localPosition=new Vector3(.3f,-.53f,3);
                var apron=FitApron(smith,actor.Apron.transform.localScale).transform;
                PoseApron(apron,forge);
                var tongs=ForgeDraw(ForgePart.Tongs,smith).transform;
                tongs.localPosition=actor.Body.transform.InverseTransformPoint(forge.Tongs.position);
                tongs.localRotation=Quaternion.Inverse(actor.Body.transform.rotation)*forge.Tongs.rotation;
                runa.Pose(0,0,Good.None,0);
                var reference=Draw("Runa",runa.Skin,figureKnit,root.transform).transform;
                reference.localPosition=new Vector3(-1.04f,-.53f,3);
                reference.localRotation=Quaternion.Euler(0,180,0);
                foreach(var part in new[]{smith,apron,apron.GetChild(0),tongs,reference}) part.gameObject.layer=30;
                foreach(int yaw in new[]{0,90,135,180,270})
                {
                    smith.localRotation=Quaternion.Euler(0,yaw,0);
                    camera.Render();
                    RenderTexture.active=target;
                    pixels.ReadPixels(new Rect(0,0,1180,600),0,0);
                    File.WriteAllBytes(Path.Combine(folder,$"Smith{yaw}.png"),pixels.EncodeToPNG());
                }
            }
            finally
            {
                RenderTexture.active=active;
                camera.targetTexture=null;
                Destroy(target); Destroy(pixels); Destroy(root); Destroy(baked); Destroy(runa.Skin);
            }
        }
    }

    public sealed partial class ValleyGame
    {
        ProofAction RecordForge(int step)
        {
            // Fixed playback time keeps missed display frames out of the recording.
            int sample=(step-1)%48;
            int mode=(step-1)/48;
            if(mode==3) return ProofAction.Finish;
            if(sample==0) CheckForge(mode==0 ? 1 : mode==1 ? 10 : 15,false);
            else Advance(1f/24);
            var smithy=town.Sites[1];
            FrameWorkshop(smithy.X,smithy.Z,1.31f);
            Shot($"Stroke{step:D3}");
            return ProofAction.Hold;
        }

        ProofAction CheckFurnaceContacts(int step)
        {
            if(step==0) return ProofAction.Hold;
            void Check(int fires,int blows)
            {
                if(world.FurnaceContacts!=(fires,blows))
                    throw new Exception($"Furnace step {step}, expected {fires}/{blows}, got {world.FurnaceContacts}");
            }
            void Wait(Func<bool> done)
            {
                for(int i=0;i<800 && !done();i++) Advance(.05f);
                if(!done()) throw new Exception($"Furnace step {step} {town.Sites[1].Status}");
            }
            void Hold(int fires,int blows)
            {
                paused=true;
                Advance(.5f);
                world.Refresh(0);
                Check(fires,blows);
                paused=false;
            }
            if(step>=8 && step<=23)
            {
                int drive=(step-8)/4;
                bool fast=drive>=2;
                switch((step-8)%4)
                {
                    case 0:
                        nature=true;
                        CheckForge(new[]{1,10,15,28}[drive],false);
                        FrameWorkshop(town.Sites[1].X,town.Sites[1].Z,2.1f);
                        Advance(fast ? .8f : 1.2f);
                        world.CheckForgePose(1,true,false);
                        Check(0,0);
                        break;
                    case 1:
                        Advance(fast ? .25f : .375f);
                        world.CheckForgePose(1,true,true);
                        Hold(0,1);
                        Shot("Impact"+drive);
                        break;
                    case 2:
                        bool sparks=true;
                        int hits=1;
                        for(int i=0;i<200 && !town.Sites[1].ForgeOutput;i++)
                        {
                            Advance(.05f);
                            bool lit=world.ForgeSparks(1);
                            if(!sparks && lit) hits++;
                            sparks=lit;
                            Check(0,hits);
                        }
                        if(!town.Sites[1].ForgeOutput || hits<2) throw new Exception("Incomplete hammer cycle");
                        Shot("Output"+drive);
                        break;
                    case 3:
                        var before=world.FurnaceContacts;
                        Wait(()=>town.Iron==1);
                        if(world.FurnaceContacts!=before || town.Ore!=0 || town.Charcoal!=0)
                            throw new Exception("Unexpected forge collection");
                        Shot("Delivered"+drive);
                        break;
                }
                return ProofAction.Hold;
            }
            switch(step)
            {
                case 1:
                    var valley=new Town {DayTick=1200};
                    valley.Trees.Clear();
                    valley.RegisterSite(new Site {Kind=Kind.Kiln,X=-5,Complete=true});
                    valley.SetStock(Good.Log,1);
                    StartValley(null,valley);
                    SeedStudy(Study.Metalworking);
                    Deselect();
                    paused=false;
                    speed=1;
                    nature=true;
                    reduced=false;
                    FrameWorkshop(-5,0,2.4f);
                    Advance(.05f);
                    Check(0,0);
                    Shot("Empty");
                    break;
                case 2:
                    if(!town.OrderBatch(1)) throw new Exception("Kiln order");
                    Wait(()=>town.Carried(Good.Log)==1);
                    Check(0,0);
                    Wait(()=>town.Firing(town.Sites[1]));
                    Hold(1,0);
                    if(!Save()) throw new Exception("Save during burn");
                    Shot("Ignition");
                    break;
                case 3:
                    StartValley(saved);
                    paused=false;
                    Advance(.1f);
                    Check(0,0);
                    town.Suspend(1);
                    Wait(()=>town.Available(Good.Log)==1);
                    if(town.Charcoal!=0) throw new Exception("Interrupted burn yielded charcoal");
                    Check(0,0);
                    Shot("Interrupted");
                    break;
                case 4:
                    reduced=true;
                    town.Suspend(1);
                    if(!town.OrderBatch(1)) throw new Exception("Kiln restart");
                    Wait(()=>town.Firing(town.Sites[1]));
                    Check(1,0);
                    break;
                case 5:
                    Wait(()=>town.Workers.Exists(w=>w.Metal==MetalLoad.Charcoal));
                    Check(1,0);
                    Shot("Charcoal");
                    break;
                case 6:
                    Wait(()=>town.Charcoal==2);
                    Check(1,0);
                    break;
                case 7:
                    reduced=false;
                    nature=false;
                    town.SetStock(Good.Log,1);
                    if(!town.OrderBatch(1)) throw new Exception("Muted kiln order");
                    Wait(()=>town.Firing(town.Sites[1]));
                    nature=true;
                    Advance(.05f);
                    Check(1,0);
                    break;
                case 24: case 25: case 26: case 27:
                    CheckForge(1,false);
                    nature=step!=24;
                    if(step==25) world.Focus(12,10);
                    reduced=step==26;
                    if(step==27) Advance(1.6f);
                    else { Advance(1.2f); Advance(.375f); }
                    Check(0,0);
                    nature=true;
                    reduced=false;
                    FrameWorkshop(-4,0,2.1f);
                    Advance(.05f);
                    Check(0,0);
                    break;
                case 28:
                    town.Suspend(1);
                    Wait(()=>town.Charcoal==1 && town.Ore==2);
                    Check(0,0);
                    break;
                case 29: return ProofAction.Finish;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckForge(int step,bool capture=true)
        {
            if(step==1 || step==10 || step==15 || step==28)
            {
                bool water=step==10,electric=step==15,steam=step==28;
                var valley=new Town { DayTick=1200, Ore=2, Charcoal=1 };
                valley.Trees.Clear();
                int z=water ? -3 : 0;
                int x=water ? valley.RiverX(z)-valley.HalfWidth(z)-2 : -4;
                var smithy=new Site { Kind=Kind.Blacksmith,X=x,Z=z,Facing=water ? 2 : 0,Complete=true };
                valley.RegisterSite(smithy);
                if(steam)
                {
                    valley.Gears=1;
                    valley.Machines.Add(new YardMachine {Kind=Machine.Boiler,X=-12,Z=0,Logs=2});
                    valley.Machines.Add(new YardMachine {Kind=Machine.Engine,X=-8,Z=0});
                    if(!valley.ChangeAdapter(smithy,false)) throw new Exception("Install steam hammer");
                }
                if(electric)
                {
                    valley.Gears=valley.Wire=1;
                    valley.Poles.Add(new Pole(-4,-2));
                    valley.Turbines.Add(new Pole(-3,-4));
                    if(!valley.ChangeMotor(smithy,false)) throw new Exception("Install forge drive");
                }
                StartValley(null,valley);
                SeedStudy(Study.Metalworking);
                Deselect();
                paused=false;
                speed=1;
                reduced=false;
                world.RotateMap(smithy.Facing*90-world.Yaw);
                FrameWorkshop(x,z,2.4f);
                if(!town.OrderBatch(1)) throw new Exception("Order forge proof batch");
                for(int i=0;i<1200 && !town.Firing(smithy);i++) town.Tick(.05f);
                if(!town.Firing(smithy) || town.MotorRunning(smithy)!=electric || town.ForgeWheel(smithy)!=water)
                    throw new Exception("Forge proof dispatch or drive");
                world.Refresh(0);
                if(steam)
                {
                    if(!town.AdapterRunning(smithy)) throw new Exception("Steam hammer disconnected");
                    world.CheckSteamExhaust(true);
                    FrameWorkshop(-7.5f,0,4.4f);
                }
                if(capture) Shot("Forge"+step+"Start");
                return ProofAction.Hold;
            }
            var s=town.Sites[1];
            switch(step)
            {
                case 2: case 11: case 16: case 29:
                    Advance(step is 16 or 29 ? .8f : 1.2f);
                    FrameWorkshop(s.X,s.Z,1.42f);
                    world.CheckForgePose(1,true,false);
                    Shot("Forge"+step+"Lift");
                    break;
                case 3: case 12: case 17: case 30:
                    Advance(step is 17 or 30 ? .25f : .375f);
                    world.CheckForgePose(1,true,true);
                    if(step==3) world.ReviewSmith(folder,1);
                    Shot("Forge"+step+"Impact");
                    break;
                case 4: case 13:
                    world.RotateMap(90);
                    FrameWorkshop(s.X,s.Z,1.26f);
                    Shot("Forge"+step+"Profile");
                    break;
                case 5: case 6:
                    world.RotateMap(90);
                    FrameWorkshop(s.X,s.Z,1.55f);
                    Shot("Forge"+step+"Turn");
                    break;
                case 7:
                    reduced=true;
                    world.Refresh(0,true);
                    world.CheckForgePose(1,true,false);
                    if(!s.Outdoor || s.Enterable) throw new Exception("Forge must remain outdoors");
                    Shot("ForgeSteady");
                    break;
                case 8: case 14: case 18: case 31:
                    Advance(24);
                    if(town.Iron!=1 || town.Ore!=0 || town.Charcoal!=0) throw new Exception("Forge return");
                    world.CheckForgePose(1,false,false);
                    Shot("Forge"+step+"Idle");
                    break;
                case 9: case 19:
                    SelectSite(1,true);
                    RefreshScreen();
                    for(int i=0;i<siteLayer.childCount;i++)
                        if(siteLayer[i] is SiteAction key && key.Command is MapCommand.Inside or MapCommand.Enter)
                            throw new Exception("Room action at open forge");
                    ExecuteMap(MapCommand.Inside,0);
                    if(visit!=null) throw new Exception("Stale Inside opened the forge");
                    Shot("Forge"+step+"Controls");
                    break;
                case 20:
                    PressOrder(MapCommand.Motor);
                    if(!motorPage) throw new Exception("Inspect forge drive");
                    Shot("ForgeDrivePanel");
                    break;
                case 21:
                    PressPower("Recover motor");
                    if(s.Motor || town.Gears!=1 || town.Wire!=1) throw new Exception("Recover forge motor");
                    PressPower("Install motor");
                    if(!s.Motor || town.Gears!=0 || town.Wire!=0) throw new Exception("Refit forge motor");
                    break;
                case 22:
                    var supply=new Town { DayTick=1200, Ore=4, Charcoal=3 };
                    supply.Trees.Clear();
                    var yard=new Site { Kind=Kind.Blacksmith,X=-4,Z=0,Complete=true };
                    supply.RegisterSite(yard);
                    supply.Player=supply.Workers.Count;
                    var hero=new Worker { Name="Runa",Face=Worker.HeroFace,X=yard.GateX,Z=yard.GateZ };
                    supply.Workers.Add(hero);
                    StartValley(null,supply);
                    SeedStudy(Study.Metalworking);
                    paused=false;
                    reduced=false;
                    if(!town.TakeControl(town.Adventurer) || !hero.AddOre(2)) throw new Exception("Stage ore");
                    overview=false;
                    SelectSite(1,true);
                    EnterRoom(yard);
                    if(!Personal || visit!=null || town.AtDoor(yard)) throw new Exception("Outdoor access");
                    world.Refresh(0);
                    Shot("ForgeInput");
                    break;
                case 23:
                    PressOrder(MapCommand.LoadOre,"Add 2 ore");
                    if(s.ForgeOre!=2 || town.Workers[town.Player].Ore!=0) throw new Exception("Shared input");
                    PressOrder(MapCommand.Workplace);
                    Shot("ForgeQueue");
                    break;
                case 24:
                    PressOrder(MapCommand.QueueIron,"Queue 3");
                    for(int i=0;i<1200 && s.ForgeOre<6;i++) town.Tick(.05f);
                    if(s.ForgeOre!=6 || town.Ore!=0) throw new Exception("Stocked input");
                    world.Refresh(0);
                    Deselect();
                    FrameWorkshop(s.X,s.Z,2.1f);
                    Shot("ForgeStocked");
                    break;
                case 25:
                    for(int i=0;i<1200 && !s.ForgeOutput;i++) town.Tick(.05f);
                    if(!s.ForgeOutput) throw new Exception("Output missing");
                    world.Refresh(0);
                    Shot("ForgeBoth");
                    break;
                case 26:
                    SelectSite(1,true);
                    Shot("ForgeOutput");
                    break;
                case 27:
                    PressOrder(MapCommand.TakeIron,"Take iron");
                    if(town.Workers[town.Player].Bars!=1 || s.ForgeOutput) throw new Exception("Take iron");
                    for(int i=0;i<2400 && town.Iron!=2;i++) town.Tick(.05f);
                    if(town.Iron!=2 || town.Charcoal!=0 || s.ForgeOre!=0 || s.ForgeOutput)
                        throw new Exception("Return remaining iron");
                    world.Refresh(0);
                    Shot("ForgeCollected");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckMetalworking()
        {
            switch(frame)
            {
                case 504:
                    Debug.Log("VALLEY practical studies, cooking and cart restore passed");
                    BeginWorkshopProof();
                    town.Trees.Clear();
                    SeedStudy(Study.Metalworking);
                    OpenKnowledge();
                    inspected=Study.Metalworking;
                    Shot("MetalStudy");
                    return ProofAction.Hold;
                case 505:
                    Open(Panel.Construct);
                    buildGroup=AllProjects;
                    buildOffset=PlanOffset(Array.IndexOf(Projects,(Kind?)Kind.Kiln));
                    Shot("MetalBuild");
                    return ProofAction.Hold;
                case 506:
                    Map();
                    Deselect();
                    town.SetStock(Good.Plank,6); // Four protected for timber, two for the workshops.
                    if(!town.Place(Kind.Kiln,-5,0) || !town.Place(Kind.Blacksmith,3,0))
                        throw new Exception("Workshop placement");
                    Advance(60);
                    town.SetStock(Good.Log,1);
                    town.Ore=4;
                    if(!town.OrderBatch(1)) throw new Exception("Kiln order");
                    FrameFiring(1);
                    Shot("CharcoalKiln");
                    return ProofAction.Hold;
                case 507:
                    Advance(22);
                    if(town.Charcoal!=2 || !town.OrderBatch(2)) throw new Exception("Blacksmith order");
                    FrameFiring(2);
                    if(!Save() || !saved.Town.Workers.Exists(w=>w.Metal==MetalLoad.Charge))
                        throw new Exception("Smelting checkpoint");
                    Shot("Blacksmith");
                    return ProofAction.Hold;
                case 508:
                    StartValley(saved);
                    Advance(22);
                    if(town.Charcoal!=1 || town.Iron!=1) throw new Exception("Iron delivery");
                    SelectSite(2,true);
                    toast="";
                    Shot("IronOrder");
                    return ProofAction.Hold;
                case 509:
                    if(!town.OrderBatch(2)) throw new Exception("Second smelt");
                    Advance(22);
                    if(town.Charcoal!=0 || town.Iron!=2 || town.Ore!=0) throw new Exception("Fuel economy");
                    Debug.Log("VALLEY paired metalworking and mid-smelt recovery passed");
                    BeginWorkshopProof();
                    town.Trees.Clear();
                    foreach(var lesson in new[]{Study.Sawing,Study.Nursery,Study.Joinery,Study.Hospitality,Study.Handcarts})
                        SeedStudy(lesson);
                    OpenKnowledge();
                    inspected=Study.Joinery;
                    Shot("VillageTrades");
                    return ProofAction.Hold;
            }
            return ProofAction.Advance;
        }
    }
}
#endif
