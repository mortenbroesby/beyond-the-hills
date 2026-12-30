#if VALLEY_PROOF
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        YardMachine TrialPad(Machine k) => town.Machines.Find(m=>m.Kind==k);

        void AimPad(YardMachine m)
        {
            float shift=(Town.MachineSize(m.Kind)-1)*.5f;
            FrameWorkshop(m.X+shift,m.Z+shift,narrow ? 3.2f : 4.1f);
        }

        void InspectPad(Machine k)
        {
            Map();
            var m=TrialPad(k);
            AimPad(m);
            world.Refresh(0);
            float offset=(Town.MachineSize(k)-1)*.5f;
            Pick(world.View.WorldToScreenPoint(world.Ground(m.X+offset,m.Z+offset)+Vector3.up*.90f));
            RefreshScreen();
            if(tool!=Tool.Machinery || planning!=k) throw new Exception($"Inspect {k} at {m.X},{m.Z} got {tool} {planning}");
        }

        void PlacePad(Machine k)
        {
            OpenPower();
            ChoosePlan(2+Array.IndexOf(GridMachines,k));
            var pole=town.Poles[0];
            for(int r=1;r<=6;r++)
            for(int x=pole.X-r;x<=pole.X+r;x++)
            for(int z=pole.Z-r;z<=pole.Z+r;z++)
            {
                if(Math.Max(Math.Abs(x-pole.X),Math.Abs(z-pole.Z))!=r ||
                    !town.PowerGrid().Nearest(x,z).HasValue || !town.MachineGround(k,x,z)) continue;
                AimPad(new YardMachine{X=x,Z=z,Kind=k});
                Pick(world.PoleScreen(x,z,0));
                RefreshScreen();
                if(world.VisibleMachines!=town.Machines.Count+1) throw new Exception("No preview "+k+" "+town.MachineIssue(k,x,z,false));
                PressPower("Build");
                if(town.MachineAt(x,z)?.Kind!=k) throw new Exception("Cannot install "+k+" "+town.MachineIssue(k,x,z,false));
                return;
            }
            throw new Exception("No room for "+k);
        }

        void UntilYard(Machine k,Func<YardMachine,bool> test)
        {
            var pad=TrialPad(k);
            for(int i=0;i<2200 && !test(pad);i++) Advance(.05f);
            if(!test(pad)) throw new Exception(k+" stalled: "+town.MachineStatus(pad)+" logs "+town.Available(Good.Log)+" haulers "+town.Haulers);
        }

        ProofAction CheckDistrict(int step)
        {
            void Capture(string name)
            {
                world.Refresh(0,true);
                RefreshScreen();
                world.VerifyDistrict();
                Shot(name);
            }
            void Menu()
            {
                OpenPower();
                PressPower("Manage grid");
                PressPower("District");
            }
            void Look(Site s,string name)
            {
                FrameWorkshop(s.X,s.Z,3.8f);
                Capture(name);
            }
            switch(step)
            {
                case 1:
                    temporary=true;
                    StartValley(null,Town.ElectricVillage());
                    Advance(.25f);
                    if(!town.HydroRunning || !town.ColdRunning || town.LightsOn!=0) throw new Exception("Day service");
                    Look(town.HydroSite,"River");
                    break;
                case 2:
                    Menu();
                    PressPower("Stop wheel");
                    if(town.HydroRunning) throw new Exception("River control");
                    PressPower("Start wheel");
                    PressPower("Cold store");
                    Capture("Cold");
                    break;
                case 3:
                case 4:
                    var site=step==3 ? town.GrainDrive : town.OvenDrive;
                    for(int i=0;i<1400 && !town.DriveRunning(site);i++) Advance(.05f);
                    if(!town.DriveRunning(site)) throw new Exception("Idle "+site.Kind);
                    Look(site,site.Kind.ToString());
                    break;
                case 5:
                    Advance((Town.NightTick-town.DayTick)/20f+6);
                    if(!town.MoonUp || town.LightsOn==0 || !Save() || ValleySave.Parse(JsonUtility.ToJson(saved))!=null)
                        throw new Exception("Night checkpoint isolation");
                    FrameWorkshop(-6,0,6);
                    Capture("Lit");
                    break;
                case 6:
                    Menu();
                    Shot("District");
                    break;
                case 7:
                    PressPower("Test blackout");
                    Map();
                    Advance(5);
                    if(town.LightsOn!=0 || town.ColdRunning || town.ChillTicks>=Town.ChillLimit)
                        throw new Exception("Breaker");
                    Capture("Dark");
                    break;
                case 8:
                    Menu();
                    Shot("Warming");
                    break;
                case 9:
                    PressPower("Restore power");
                    Map();
                    Advance(2);
                    if(!town.ColdRunning || town.LightsOn==0) throw new Exception("Recovery");
                    Capture("Recovery");
                    break;
                case 10:
                    Menu();
                    int fish=town.Fish;
                    PressPower("Send fish to village");
                    if(town.Fish!=fish+4 || town.ColdRunning || town.ReleaseCatch() || !Save())
                        throw new Exception("Release once");
                    Shot("Catch");
                    break;
            }
            return ProofAction.Hold;
        }

        int yardPlanks;
        ProofAction CheckElectricWorks(int step)
        {
            if(step==1) StartValley(null,Town.ElectricVillage());
            var saw=town.Sites.Find(s=>s.Feeder);
            var bank=TrialPad(Machine.Battery);
            if(step>=2 && step<=5)
            {
                if(step>2) world.Turn(1,true);
                FrameWorkshop(saw.X,saw.Z,3.6f);
                Advance(.32f);
                world.Refresh(0);
                world.VerifyTrades();
                world.VerifyBanks();
                Shot("Mill"+step);
            }
            if(step>=6 && step<=9)
            {
                world.Turn(1,true);
                FrameWorkshop(bank.X+.5f,bank.Z-.5f,3.1f);
                Advance(.2f);
                world.Refresh(0);
                world.VerifyBanks();
                Shot("Block"+step);
            }
            if(step==10)
            {
                Pick(world.PoleScreen(bank.X,bank.Z,1));
                RefreshScreen();
                if(tool!=Tool.Machinery || planning!=Machine.Battery) throw new Exception("Select battery");
                Shot("Charge");
            }
            if(step==11)
            {
                PressPower("Add cell");
                Advance(.05f);
                world.Refresh(0);
                if(bank.Cells!=3) throw new Exception("Third cell");
                world.VerifyBanks();
                Shot("Tower");
            }
            if(step==12)
            {
                PressPower("Done");
                SelectSite(town.Sites.IndexOf(saw),true);
                PressOrder(MapCommand.Motor);
                if(!motorPage) throw new Exception("Open automatic drive");
                Shot("Drive");
            }
            if(step==13)
            {
                PressPower("Back");
                if(motorPage) throw new Exception("Leave automatic drive");
            }
            return ProofAction.Hold;
        }

        Vector3 savedMillGrip;
        // Compare the same two foundations across all three operating loads.
        ProofAction RecordSteam(int step)
        {
            int frame=(step-1)%48,mode=(step-1)/48;
            if(mode==3) return ProofAction.Finish;
            if(frame==0)
            {
                bool grid=mode==0;
                var valley=new Town {DayTick=1200};
                var boiler=new YardMachine {Kind=Machine.Boiler,X=-8,Z=-8,Logs=2,Twin=grid};
                var drive=new YardMachine {Kind=grid ? Machine.Dynamo : Machine.Engine,X=-4,Z=-8};
                valley.Machines.Add(boiler);
                valley.Machines.Add(drive);
                var site=new Site {Kind=mode==2 ? Kind.Quarry : Kind.Sawmill,Complete=true,X=1,Z=-8,
                    Motor=grid,Feeder=grid,Adapter=!grid,StockTarget=20};
                if(site.Kind==Kind.Sawmill) site.Stores[(int)Good.Log]=1;
                if(grid) valley.Poles.Add(new Pole(-2,-6));
                valley.RegisterSite(site);
                valley.Priority=1;
                for(int i=0;i<1200 && !valley.SteamRunning(drive);i++) valley.Tick(.05f);
                if(!valley.SteamRunning(drive)) throw new Exception("No steam for "+mode+" "+site.Status);
                StartValley(null,valley);
                Deselect();
                paused=reduced=false;
                speed=1;
                world.RotateMap(-45-world.Yaw);
                FrameWorkshop(grid ? -5.5f : -1.35f,-7.5f,grid ? 2.85f : 3.8f);
                world.Refresh(0);
            }
            else Advance(1f/24);
            Shot($"Steam{step:D3}");
            return ProofAction.Hold;
        }

        ProofAction CheckSteam(int step)
        {
            void Plan(Machine k)
            {
                OpenPower();
                ChoosePlan(2+Array.IndexOf(GridMachines,k));
                if(tool!=Tool.Machinery || planning!=k) throw new Exception("Open "+k);
            }
            void Aim(Machine k,int x,int z)
            {
                AimPad(new YardMachine {Kind=k,X=x,Z=z});
                Pick(world.PoleScreen(x,z,0));
                RefreshScreen();
                if(target!=new Vector2Int(x,z) || world.VisibleMachines!=town.Machines.Count+1)
                    throw new Exception($"Missing {k} preview at {target} · "+town.MachineIssue(k,x,z,false));
            }
            void Build(Machine k,int x,int z)
            {
                PressPower("Build");
                if(town.MachineAt(x,z)?.Kind!=k) throw new Exception(k+" "+town.MachineIssue(k,x,z,false));
            }
            void Fit(Kind kind,int x,int z)
            {
                if(!town.CanPlace(kind,x,z)) throw new Exception("No room for "+kind);
                town.RegisterSite(new Site {Kind=kind,X=x,Z=z,Complete=true});
                FrameWorkshop(x,z,4);
                SelectSite(town.Sites.Count-1,false);
                PressOrder(MapCommand.Motor);
                if(kind is Kind.Sawmill or Kind.Blacksmith) PressPower("Steam adapter");
                PressPower("Fit adapter");
                if(!SelectedSite.Adapter) throw new Exception("Fit "+kind);
            }
            void View(float x,float z,float width,string name)
            {
                Map();
                Deselect();
                world.RotateMap(-45-world.Yaw);
                FrameWorkshop(x,z,width);
                world.Refresh(0);
                RefreshScreen();
                Shot(name);
            }
            switch(step)
            {
                case 1:
                    difficulty=Difficulty.Easy;
                    chosenValley=Valley.Meadow;
                    BeginVillageProof();
                    town.SetStock(Good.Plank,19);
                    town.SetStock(Good.Log,12);
                    town.CopperIngots=1;
                    town.Wire=6;
                    town.Gears=8;
                    OpenPower();
                    int plan=2+Array.IndexOf(GridMachines,Machine.Boiler);
                    buildOffset=PlanOffset(plan);
                    TapPlan(plan);
                    Shot("SteamPlans");
                    break;
                case 2:
                    TapPlan(expandedPlan,true);
                    Aim(Machine.Boiler,-8,-8);
                    Shot("BoilerPreview");
                    break;
                case 3:
                    PressPower("Cancel");
                    if(town.Machines.Count!=0 || town.Gears!=8) throw new Exception("Cancel steam placement");
                    Plan(Machine.Boiler);
                    Aim(Machine.Boiler,-8,-8);
                    Build(Machine.Boiler,-8,-8);
                    PressPower("Deliver 2 logs");
                    UntilYard(Machine.Boiler,m=>m.Logs==2);
                    Shot("BoilerDelivery");
                    break;
                case 4:
                    PressPower("Done");
                    Plan(Machine.Engine);
                    Aim(Machine.Engine,-4,-8);
                    Shot("EnginePreview");
                    break;
                case 5:
                    Build(Machine.Engine,-4,-8);
                    PressPower("View linked boiler");
                    if(target!=new Vector2Int(-8,-8)) throw new Exception("Find boiler");
                    PressPower("Done");
                    View(-5.5f,-7.5f,narrow ? 5.2f : 2.95f,"SteamPair");
                    break;
                case 6:
                    world.RotateMap(45);
                    FrameWorkshop(-5.5f,-7.5f,narrow ? 4.65f : 4.1f);
                    world.Refresh(0);
                    Shot("SteamAngle");
                    break;
                case 7:
                    if(!town.ChangePole(-6,-4,false)) throw new Exception("Steam pole");
                    Plan(Machine.Dynamo);
                    Aim(Machine.Dynamo,-8,-4);
                    Build(Machine.Dynamo,-8,-4);
                    Shot("SteamGrid");
                    break;
                case 8:
                    PressPower("Done");
                    world.RotateMap(-28-world.Yaw);
                    FrameWorkshop(-7.5f,-3.5f,narrow ? 2.65f : 2.25f);
                    world.Refresh(0);
                    Shot("GeneratorFront");
                    break;
                case 9:
                    world.RotateMap(-world.Yaw);
                    Plan(Machine.Workshop);
                    Aim(Machine.Workshop,-8,-1);
                    Build(Machine.Workshop,-8,-1);
                    PressPower("Draw 4 wire");
                    UntilYard(Machine.Dynamo,m=>town.SteamRunning(m));
                    if(!Save()) throw new Exception("Dynamo checkpoint");
                    Map();
                    FrameWorkshop(-7.5f,-4.5f,4.0f);
                    world.Refresh(0);
                    world.CheckSteamExhaust(true);
                    Shot("SteamElectric");
                    break;
                case 10:
                    StartValley(saved);
                    UntilYard(Machine.Workshop,m=>m.Batch==HandBatch.None);
                    if(town.CopperIngots!=0 || town.Wire!=7) throw new Exception("Powered wire");
                    Fit(Kind.Sawmill,1,-8);
                    world.Refresh(0);
                    Shot("SteamAdapter");
                    break;
                case 11:
                    PressPower("View converter");
                    if(target!=new Vector2Int(-4,-8)) throw new Exception("Find converter");
                    PressPower("Done");
                    View(-1,-7.5f,narrow ? 5.7f : 3.65f,"SteamMill");
                    break;
                case 12:
                    Fit(Kind.Quarry,-4,-5);
                    PressPower("Recover adapter");
                    if(SelectedSite.Adapter) throw new Exception("Adapter recovery");
                    PressPower("Fit adapter");
                    if(!SelectedSite.Adapter || !Save()) throw new Exception("Adapter checkpoint");
                    world.Refresh(0);
                    Shot("SteamHoist");
                    break;
                case 13:
                    StartValley(saved);
                    if(town.Sites.FindAll(s=>s.Adapter).Count!=2) throw new Exception("Restore drives");
                    UntilYard(Machine.Engine,m=>town.SteamRunning(m));
                    View(-3,-6,narrow ? 5.8f : 5.25f,"SteamFront");
                    break;
                case 14:
                    world.RotateMap(90);
                    FrameWorkshop(-4,-6,4.8f);
                    world.Refresh(0);
                    Shot("SteamSide");
                    break;
                case 15:
                    world.RotateMap(-45);
                    FrameWorkshop(-3,-6.5f,narrow ? 5.65f : 6.8f);
                    world.Refresh(0);
                    Shot("SteamOverview");
                    break;
                case 16:
                    InspectPad(Machine.Boiler);
                    PressPower("Suspend");
                    if(town.SteamRunning(TrialPad(Machine.Engine))) throw new Exception("Still supplied");
                    world.Refresh(0);
                    world.CheckSteamExhaust(false);
                    PressPower("Resume");
                    PressPower("Twin · 2 planks + 1 gear");
                    if(!TrialPad(Machine.Boiler).Twin || !Save()) throw new Exception("Twin upgrade");
                    StartValley(saved);
                    if(!TrialPad(Machine.Boiler).Twin) throw new Exception("Twin restore");
                    View(-5.5f,-7.5f,narrow ? 5.2f : 2.95f,"TwinBoiler");
                    break;
                case 17:
                    world.Refresh(0,true);
                    world.CheckSteamExhaust(false);
                    Shot("TwinReduced");
                    break;
                case 18: case 19: case 20:
                    var kind=new[]{Kind.Blacksmith,Kind.Bakery,Kind.Carpenter}[step-18];
                    var demo=Town.NewVillage(9,Difficulty.Easy,appointMayor:true);
                    demo.PausePlanning();
                    demo.Gears=1;
                    foreach(var study in new[]{Study.Practice,Study.Handcarts,Study.Sawing,Study.Milling,Study.Joinery,Study.Metalworking})
                        demo.Knowledge[(int)study]=true;
                    demo.Machines.Add(new YardMachine {Kind=Machine.Boiler,X=-8,Z=-8,Logs=2});
                    demo.Machines.Add(new YardMachine {Kind=Machine.Engine,X=-4,Z=-8});
                    StartValley(null,demo);
                    town.AcknowledgeMail();
                    Fit(kind,1,-8);
                    if(town.EngineFor(SelectedSite)==null) throw new Exception("Workshop disconnected");
                    PressPower("Recover adapter");
                    if(SelectedSite.Adapter || town.Gears!=1) throw new Exception("Adapter refund");
                    PressPower("Fit adapter");
                    View(-1,-7.5f,narrow ? 5.7f : 3.65f,"Drive"+kind);
                    if(step<20) break;
                    return ProofAction.Finish;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckFuelRack(int step)
        {
            if(step<=2) return CheckUtilityYards(step);
            bool boiler=scenario=="boiler-rack";
            var kind=boiler ? Machine.Boiler : Machine.Generator;
            var pad=TrialPad(kind);
            void View(string name,WorkshopStop stop=WorkshopStop.None)
            {
                Map();
                toast="";
                FrameWorkshop(pad.X+.5f,pad.Z+.5f,narrow ? 2.45f : 2);
                world.Refresh(0,reduced);
                world.CheckFuelRack(pad,stop);
                Shot(name);
            }
            void Order(string label)
            {
                InspectPad(kind);
                PressPower(label);
                PressPower("Done");
            }
            void Restore()
            {
                StartValley(saved);
                pad=TrialPad(kind);
                AimPad(pad);
                world.RotateMap(300-world.Yaw);
                if(world.FuelSounds!=0) throw new Exception("Rack noise on recovery");
            }
            void Carry()
            {
                UntilYard(kind,m=>town.Workers.Exists(w=>w.Task==Work.DeliverFuel));
                int carrier=town.Workers.FindIndex(w=>w.Task==Work.DeliverFuel);
                world.VerifyTimber(Good.Log,carrier);
                if(pad.Logs!=0 || town.Available(Good.Log)!=1 || pad.Ordered!=2 || world.FuelSounds!=0)
                    throw new Exception("Single load custody");
            }
            switch(step)
            {
                case 3:
                    PlacePad(kind);
                    pad=TrialPad(kind);
                    nature=true;
                    reduced=false;
                    town.SetStock(Good.Log,2);
                    world.RotateMap(300-world.Yaw);
                    View("Idle");
                    break;
                case 4:
                    town.SetHaulers(0);
                    Order("Deliver 2 logs");
                    Advance(.25f);
                    if(pad.Ordered!=2 || town.Available(Good.Log)!=2) throw new Exception("Unstaffed rack");
                    View("NoCrew",WorkshopStop.Blocked);
                    break;
                case 5:
                    Order("Suspend");
                    View("Closed",WorkshopStop.Suspended);
                    break;
                case 6:
                    Order("Resume");
                    town.SetHaulers(1);
                    town.SetStock(Good.Log,0);
                    world.Refresh(0);
                    world.CheckFuelRack(pad,WorkshopStop.Blocked);
                    InspectPad(kind);
                    if(town.MachineStatus(pad)!="Waiting for a spare log") throw new Exception("Explain shortage");
                    Shot("Shortage");
                    break;
                case 7:
                    PressPower("Done");
                    town.SetStock(Good.Log,2);
                    UntilYard(kind,m=>town.Workers.Exists(w=>w.Task==Work.FetchFuel));
                    if(town.Available(Good.Log)!=2 || pad.Logs!=0) throw new Exception("Reserved fuel spent");
                    Order("Cancel order");
                    if(pad.Ordered!=0 || town.Available(Good.Log)!=2) throw new Exception("Release claim");
                    Order("Deliver 2 logs");
                    Carry();
                    if(!Save()) throw new Exception("Carry checkpoint");
                    var w=town.Workers.Find(a=>a.Task==Work.DeliverFuel);
                    FrameWorkshop(w.FootX,w.FootZ,2);
                    world.Refresh(0);
                    Shot("Carry");
                    break;
                case 8:
                    Restore();
                    Carry();
                    Order("Cancel order");
                    UntilYard(kind,m=>town.Available(Good.Log)==2);
                    if(pad.Logs!=0 || pad.Ordered!=0 || world.FuelSounds!=0) throw new Exception("Recall");
                    View("Returned");
                    break;
                case 9:
                    Restore();
                    nature=false;
                    UntilYard(kind,m=>m.Logs==1);
                    nature=true;
                    world.Focus(pad.X+13,pad.Z+13);
                    UntilYard(kind,m=>m.Logs==2);
                    if(world.FuelSounds!=0) throw new Exception("Muted or distant delivery");
                    break;
                case 10:
                    Restore();
                    Advance(18);
                    if(world.FuelSounds!=0 || pad.Logs!=2) throw new Exception("Jump "+pad.Logs);
                    break;
                case 11:
                    Restore();
                    reduced=true;
                    nature=true;
                    UntilYard(kind,m=>m.Logs==1);
                    if(world.FuelSounds!=1 || pad.Ordered!=1) throw new Exception("First handoff "+world.FuelSounds);
                    View("One");
                    break;
                case 12:
                    reduced=false;
                    UntilYard(kind,m=>m.Logs==2);
                    if(world.FuelSounds!=2 || pad.Ordered!=0 || town.Available(Good.Log)!=0 || pad.Fuel!=0)
                        throw new Exception("Second handoff "+world.FuelSounds);
                    View("Stocked");
                    break;
                case 13:
                    if(boiler)
                    {
                        Order("Twin · 2 planks + 1 gear");
                        if(!pad.Twin) throw new Exception("Twin");
                        Order("Deliver 2 logs");
                        world.Refresh(0);
                        world.CheckFuelRack(pad,WorkshopStop.Blocked);
                        town.SetStock(Good.Log,2);
                        UntilYard(kind,m=>m.Logs==4);
                        if(world.FuelSounds!=4) throw new Exception("Twin count");
                    }
                    Order("Suspend");
                    if(!Save()) throw new Exception("Loaded checkpoint");
                    View("FullStop",WorkshopStop.Suspended);
                    break;
                case 14:
                    Restore();
                    paused=true;
                    View("Restored",WorkshopStop.Suspended);
                    break;
                case >=15 and <=22:
                    world.RotateMap(315+(step-14)*45-world.Yaw);
                    Advance(.05f);
                    if(world.FuelSounds!=0) throw new Exception("Paused rack");
                    View("Turn"+(step-1),WorkshopStop.Suspended);
                    break;
                case 23:
                    paused=false;
                    Order("Resume");
                    InspectPad(kind);
                    PressPower("Recover");
                    PressPower("Recover equipment");
                    if(TrialPad(kind)!=null || town.Available(Good.Log)!=(boiler ? 4 : 2))
                        throw new Exception("Recover whole logs");
                    PlacePad(kind);
                    pad=TrialPad(kind);
                    if(world.FuelSounds!=0) throw new Exception("Replacement");
                    View("Replaced");
                    break;
                case 24:
                    if(!town.ChangeTurbine(-6,-3,true)) throw new Exception("Remove wind");
                    if(boiler)
                    {
                        PlacePad(Machine.Dynamo);
                        if(town.BoilerFor(TrialPad(Machine.Dynamo))!=pad) throw new Exception("Dynamo link");
                    }
                    PlacePad(Machine.Workshop);
                    Map();
                    Order("Deliver 2 logs");
                    UntilYard(kind,m=>town.Workers.Exists(a=>a.Task==Work.DeliverFuel));
                    if(!town.OrderMachine(TrialPad(Machine.Workshop),HandBatch.Wire)) throw new Exception("Demand");
                    AimPad(pad);
                    // Render up to the last step of travel. Present the handoff and
                    // the next power draw together, as on a two-tick frame.
                    for(int i=0;i<600 && pad.Logs==0;i++)
                    {
                        town.Tick(.05f);
                        if(pad.Logs==0) world.Refresh(.05f);
                    }
                    if(pad.Logs!=1 || world.FuelSounds!=0 || !town.NeedsPower(TrialPad(Machine.Workshop)))
                        throw new Exception("Arrival before demand "+pad.Logs+" "+TrialPad(Machine.Workshop).Ticks);
                    Advance(.05f);
                    if(world.FuelSounds!=1 || pad.Logs!=0 || pad.Fuel!=Town.LogEnergy-10)
                        throw new Exception("Cold start "+world.FuelSounds+" "+pad.Logs+" "+pad.Fuel);
                    View("Burning");
                    break;
                case 25:
                    UntilYard(kind,m=>m.Ordered==0 && TrialPad(Machine.Workshop).Ticks==0);
                    if(world.FuelSounds!=2 || pad.Logs!=1 || pad.Fuel>=Town.LogEnergy || !Save())
                        throw new Exception("Demand settled");
                    int balance=pad.Fuel;
                    Restore();
                    if(pad.Fuel!=balance || pad.Logs!=1) throw new Exception("Stored energy");
                    View("Reserve");
                    break;
                case 26:
                    return ProofAction.Finish;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckWinding(int step)
        {
            const Machine kind=Machine.Workshop;
            if(step<=2) return CheckUtilityYards(step);
            var pad=TrialPad(kind);
            void View(string name,WorkshopStop stop=WorkshopStop.None)
            {
                Map();
                toast="";
                // From the diagonal a fir at the edge of this plot masks the supply rail.
                if(step<=10) world.RotateMap(315-world.Yaw);
                FrameWorkshop(pad.X+.5f,pad.Z+.5f,narrow ? 2.45f : 2);
                world.Refresh(0,reduced);
                world.CheckSpindles(pad,stop);
                Shot(name);
            }
            void Order(string label)
            {
                InspectPad(kind);
                PressPower(label);
                PressPower("Done");
            }
            void Run(int ticks)
            {
                for(int i=0;i<ticks;i++) Advance(.05f);
            }
            switch(step)
            {
                case 3:
                    PlacePad(kind);
                    pad=TrialPad(kind);
                    nature=true;
                    reduced=false;
                    View("Idle");
                    break;
                case 4:
                    town.CopperIngots=0;
                    Order("Draw 4 wire");
                    Run(3);
                    if(pad.Ticks!=0) throw new Exception("Free wire");
                    View("Missing",WorkshopStop.Blocked);
                    break;
                case 5:
                    Order("Cancel order");
                    town.CopperIngots=1;
                    View("Cancelled");
                    break;
                case 6:
                    Order("Draw 4 wire");
                    if(pad.Ticks!=0 || pad.Batch!=HandBatch.Wire || town.CopperIngots!=1)
                        throw new Exception("Unstaffed order");
                    View("Waiting");
                    break;
                case 7:
                    var waiting=world.Spindle(pad);
                    UntilYard(kind,m=>m.Ticks>0);
                    if(pad.Ticks!=40 || town.CopperIngots!=0) throw new Exception("Wire charge");
                    world.Refresh(0);
                    world.CheckSpindles(pad,WorkshopStop.None);
                    UntilYard(kind,m=>town.NeedsPower(m));
                    if(world.Spindle(pad)!=waiting || world.WindingSounds!=(0,0,0))
                        throw new Exception("Reel worked during travel");
                    if(!town.MachineRunning(pad)) throw new Exception("Wind unavailable");
                    var start=world.Spindle(pad);
                    Run(5);
                    if(pad.Ticks!=30 || start==world.Spindle(pad) || world.WindingSounds!=(1,0,0))
                        throw new Exception("Reel "+pad.Ticks+" "+world.WindingSounds);
                    View("Winding");
                    break;
                case 8:
                    Order("Suspend");
                    Run(4);
                    if(pad.Ticks!=30 || !Save()) throw new Exception("Suspension");
                    View("Closed",WorkshopStop.Suspended);
                    break;
                case 9:
                    StartValley(saved);
                    pad=TrialPad(kind);
                    View("Restored",WorkshopStop.Suspended);
                    if(world.WindingSounds!=(0,0,0)) throw new Exception("Restore chatter");
                    break;
                case 10:
                    Order("Resume");
                    UntilYard(kind,m=>town.NeedsPower(m));
                    if(pad.Ticks!=30 || town.CopperIngots!=0) throw new Exception("Double payment");
                    reduced=true;
                    nature=false;
                    var held=world.Spindle(pad);
                    Run(5);
                    if(held!=world.Spindle(pad) || world.WindingSounds!=(0,0,0)) throw new Exception("Steady reel");
                    View("Quiet");
                    break;
                case 11:
                    reduced=false;
                    nature=true;
                    world.Focus(pad.X+12,pad.Z+12);
                    Run(5);
                    if(pad.Ticks!=10 || world.WindingSounds!=(0,0,0)) throw new Exception("Distant reel");
                    View("FinalTurn");
                    break;
                case 12:
                    int wire=town.Wire;
                    Run(5);
                    if(town.Wire!=wire+4 || pad.Ticks!=0 || world.WindingSounds!=(0,0,1))
                        throw new Exception("Release "+town.Wire+" "+world.WindingSounds);
                    View("Credited");
                    break;
                case 13:
                    if(!town.ChangeTurbine(-6,-3,true)) throw new Exception("Disconnect wind");
                    int planks=town.Available(Good.Plank);
                    town.SetStock(Good.Plank,0);
                    Order("Carve 1 gear");
                    world.Refresh(0);
                    world.CheckSpindles(pad,WorkshopStop.Blocked);
                    town.SetStock(Good.Plank,planks);
                    UntilYard(kind,m=>town.NeedsPower(m));
                    if(town.MachineRunning(pad) || pad.Ticks!=40 || town.Available(Good.Plank)!=planks-1)
                        throw new Exception("Unpowered charge");
                    var gear=world.Spindle(pad);
                    Run(10);
                    if(gear==world.Spindle(pad) || pad.Ticks!=30 || world.WindingSounds!=(0,1,1))
                        throw new Exception("Gear "+pad.Ticks+" "+world.WindingSounds);
                    paused=true;
                    View("Carving");
                    break;
                case >=14 and <=21:
                    world.RotateMap(45);
                    Advance(.05f);
                    if(pad.Ticks!=30 || world.WindingSounds!=(0,1,1)) throw new Exception("Paused gear");
                    View("Turn"+step);
                    break;
                case 22:
                    paused=false;
                    int gears=town.Gears;
                    if(!Save()) throw new Exception("Save hand order");
                    Advance(2);
                    if(town.Gears!=gears+1 || world.WindingSounds!=(0,1,1)) throw new Exception("Jump");
                    StartValley(saved);
                    pad=TrialPad(kind);
                    AimPad(pad);
                    Run(30);
                    if(town.Gears!=gears+1 || pad.Batch!=HandBatch.None || world.WindingSounds!=(0,2,1))
                        throw new Exception("Gear release "+town.Gears+" "+world.WindingSounds);
                    View("GearStock");
                    break;
                case 23:
                    InspectPad(kind);
                    PressPower("Recover");
                    PressPower("Recover equipment");
                    if(TrialPad(kind)!=null) throw new Exception("Recovery");
                    PlacePad(kind);
                    pad=TrialPad(kind);
                    View("Replaced");
                    if(world.WindingSounds!=(0,2,1)) throw new Exception("Replacement chatter");
                    break;
                case 24:
                    return ProofAction.Finish;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckPowerSignals(int frame)
        {
            if(frame==0) return ProofAction.Hold;
            if(frame==49) return ProofAction.Finish;
            int step=(frame-1)%16;
            var kind=frame<=16 ? Machine.Engine : frame<=32 ? Machine.Dynamo : Machine.Battery;
            bool bank=kind==Machine.Battery;
            if(step==0)
            {
                temporary=true;
                saved=null;
                StartValley(null,bank ? Town.ElectricVillage() : Town.SteamVillage());
                town.AcknowledgeMail();
                nature=true;
                reduced=false;
            }
            if(step==13) StartValley(saved);
            var machine=TrialPad(kind);
            var source=bank ? machine : town.BoilerFor(machine);
            void Focus()
            {
                float offset=bank ? 0 : .5f;
                FrameWorkshop(machine.X+offset,machine.Z+offset,bank ? 2.45f : 2.68f);
            }
            void Supply(bool on)
            {
                if(bank) town.SetBlackout(!on);
                else if(on==source.Suspended) town.SuspendMachine(source);
            }
            void View(string label,WorkshopStop stop,bool active=false)
            {
                Focus();
                var energy=(source.Fuel,source.Logs,source.Charge);
                world.SetWorkSounds(true);
                int prior=world.DriveSounds;
                world.Refresh(.05f);
                var angle=world.CheckDrive(machine,stop,active);
                world.Refresh(.05f);
                var next=world.CheckDrive(machine,stop,active);
                if((angle!=next)!=active || energy!=(source.Fuel,source.Logs,source.Charge) ||
                    world.DriveSounds!=prior+(step==12 && !bank ? 1 : 0))
                    throw new Exception($"Drive {kind} {label} {angle}/{next} {prior}/{world.DriveSounds}");
                toast="";
                Shot(kind+label);
            }

            switch(step)
            {
                case 0:
                    if(world.DriveSounds!=0) throw new Exception("Initial sound");
                    View("Running",WorkshopStop.None,!bank);
                    break;
                case 1:
                    Supply(false);
                    View("Supply",WorkshopStop.Blocked);
                    break;
                case 2:
                    if(!town.SuspendMachine(machine)) throw new Exception("Suspend "+kind);
                    View("Closed",WorkshopStop.Suspended);
                    break;
                case >=3 and <=10:
                    world.RotateMap(45);
                    View("Turn"+step,WorkshopStop.Suspended);
                    break;
                case 11:
                    town.SuspendMachine(machine);
                    View("Waiting",WorkshopStop.Blocked);
                    break;
                case 12:
                    Supply(true);
                    int heat=source.Fuel+source.Logs*Town.LogEnergy;
                    town.Tick(.05f);
                    if(!bank && source.Fuel+source.Logs*Town.LogEnergy>=heat)
                        throw new Exception("No heat used by "+kind);
                    View("Restart",WorkshopStop.None,!bank);
                    if(!Save()) throw new Exception("Power save "+kind);
                    break;
                case 13:
                    View("Recovered",WorkshopStop.None,!bank);
                    if(world.DriveSounds!=0) throw new Exception("Drive replay "+kind);
                    break;
                case 14:
                    if(bank)
                    {
                        machine.Charge=machine.Capacity;
                        View("Full",WorkshopStop.None);
                        break;
                    }
                    for(int trial=0;trial<5;trial++)
                    {
                        town.SuspendMachine(machine);
                        world.Refresh(0);
                        town.SuspendMachine(machine);
                        world.SetWorkSounds(trial!=0);
                        if(trial==1) world.Focus(15,15);
                        world.Refresh(.05f,trial==2,trial switch {3=>0f,4=>1f,_=>.05f});
                        Focus();
                        world.SetWorkSounds(true);
                        world.Refresh(.05f);
                        if(world.DriveSounds!=0) throw new Exception("Quiet drive "+kind+" "+trial);
                    }
                    source.Logs=source.Fuel=0;
                    View("Empty",WorkshopStop.Blocked);
                    break;
                case 15:
                    if(bank) machine.Charge=0;
                    else
                    {
                        for(int i=1;i<town.Sites.Count;i++)
                        {
                            var s=town.Sites[i];
                            if(!s.Suspended && (s.Adapter || s.Feeder)) town.Suspend(i);
                        }
                        source.Logs=1;
                    }
                    View(bank ? "Empty" : "Idle",WorkshopStop.None);
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckUtilityYards(int step)
        {
            switch(step)
            {
                case 1:
                    difficulty=Difficulty.Easy;
                    chosenValley=Valley.Meadow;
                    BeginVillageProof();
                    // Isolate machinery with public materials. wind-power proves the hand supply route.
                    town.SetStock(Good.Plank,19);
                    town.SetStock(Good.Log,8);
                    town.SetStock(Good.Zinc,2);
                    town.BrassIngots=1;
                    town.CopperIngots=1;
                    town.Wire=8;
                    town.Gears=6;
                    if(!town.ChangePole(-4,0,false) || !town.ChangeTurbine(-6,-3,false))
                        throw new Exception("Supply fixture "+town.TurbineIssue(-6,-3,false));
                    OpenPower();
                    Shot("Machines");
                    break;
                case 2:
                    var windPreview=world.ConnectionPicture(true);
                    var post=world.ConnectionPicture(false);
                    PressPower("Manage grid");
                    PressPower("Build");
                    if(!windPreview.IsCreated() || !post.IsCreated() || windPreview==post ||
                        windPreview!=world.ConnectionPicture(true) || post!=world.ConnectionPicture(false) ||
                        town.Turbines.Count!=1 || town.Poles.Count!=1)
                        throw new Exception("Connection portraits must be distinct, cached and leave the grid alone");
                    PressPower("Manage grid");
                    PressPower("Machines");
                    Shot("Drives");
                    break;
                case 3:
                    PlacePad(Machine.Workshop);
                    PressPower("Draw 4 wire");
                    UntilYard(Machine.Workshop,m=>town.MachineRunning(m));
                    if(!Save()) throw new Exception("Engineer checkpoint");
                    Shot("Engineer");
                    break;
                case 4:
                    StartValley(saved);
                    UntilYard(Machine.Workshop,m=>m.Batch==HandBatch.None);
                    if(town.Wire!=8 || town.CopperIngots!=0) throw new Exception("Workshop payment "+town.Wire);
                    PlacePad(Machine.Battery);
                    Advance(3);
                    if(TrialPad(Machine.Battery).Charge==0) throw new Exception("No charging");
                    Shot("Bank");
                    break;
                case 5:
                    PlacePad(Machine.Generator);
                    PressPower("Deliver 2 logs");
                    UntilYard(Machine.Generator,m=>town.Workers.Exists(w=>w.Task==Work.DeliverFuel));
                    if(!Save()) throw new Exception("Haul checkpoint");
                    break;
                case 6:
                    StartValley(saved);
                    UntilYard(Machine.Generator,m=>m.Logs==2);
                    InspectPad(Machine.Generator);
                    Shot("Rack");
                    break;
                case 7:
                    InspectPad(Machine.Battery);
                    PressPower("Add cell");
                    PressPower("Reserve 25% for feeders · Off");
                    if(TrialPad(Machine.Battery).Cells!=2 || !TrialPad(Machine.Battery).Protected)
                        throw new Exception("Stack and protect");
                    PressPower("Suspend");
                    var wind=town.Turbines[0];
                    if(!town.ChangeTurbine(wind.X,wind.Z,true)) throw new Exception("Unplug");
                    yardPlanks=town.Available(Good.Plank);
                    Map();
                    bool placed=false;
                    for(int i=-10;i<=2 && !placed;i++)
                    for(int j=-6;j<=6 && !placed;j++)
                        if(town.PowerGrid().Nearest(i,j).HasValue && town.CanPlace(Kind.Sawmill,i,j))
                        {
                            town.RegisterSite(new Site {Kind=Kind.Sawmill,Complete=true,X=i,Z=j});
                            placed=true;
                        }
                    if(!placed) throw new Exception("No room for a mill");
                    var mill=town.Sites[town.Sites.Count-1];
                    FrameWorkshop(mill.X,mill.Z,3.8f);
                    SelectSite(town.Sites.Count-1,false);
                    PressOrder(MapCommand.Motor);
                    PressPower("Install motor");
                    PressPower("Install feeder");
                    if(!mill.Feeder) throw new Exception("Missing upgrade");
                    yardPlanks=town.Available(Good.Plank);
                    for(int i=0;i<1200 && mill.FeedTicks<7;i++) Advance(.05f);
                    if(mill.FeedTicks==0 || !Save() || TrialPad(Machine.Generator).Fuel<=0)
                        throw new Exception("Fuel checkpoint "+mill.Status);
                    savedMillGrip=world.CheckMillGrip(mill);
                    Shot("AutomaticCut");
                    break;
                case 8:
                    StartValley(saved);
                    if(!TrialPad(Machine.Battery).Protected || TrialPad(Machine.Battery).Cells!=2)
                        throw new Exception("Lost cell or protection");
                    var restored=town.Sites.Find(s=>s.Feeder);
                    if(world.CheckMillGrip(restored)!=savedMillGrip) throw new Exception("Feed jumped on restore");
                    nature=true;
                    FrameWorkshop(restored.X,restored.Z,3.8f);
                    if(world.TradeContacts.saw!=0) throw new Exception("Feed noise on restore");
                    for(int i=0;i<1600 && town.Available(Good.Plank)<yardPlanks+2;i++) Advance(.05f);
                    if(world.TradeContacts.saw<3) throw new Exception("Silent automatic feed");
                    InspectPad(Machine.Generator);
                    if(town.Available(Good.Plank)<yardPlanks+2 || TrialPad(Machine.Generator).Logs!=1 ||
                        TrialPad(Machine.Generator).Fuel!=Town.LogEnergy-10*(Town.FeedDuration*restored.MadeToday/2+restored.FeedTicks))
                        throw new Exception("Fuel accounting "+TrialPad(Machine.Generator).Fuel);
                    Shot("Backup");
                    break;
                case 9:
                    InspectPad(Machine.Workshop);
                    PressPower("Recover");
                    PressPower("Recover equipment");
                    if(TrialPad(Machine.Workshop)!=null) throw new Exception("Recover workshop");
                    PlacePad(Machine.Workshop);
                    PressPower("Done");
                    break;
                case 10:
                case 11:
                case 12:
                case 13:
                    world.Turn(1,true);
                    FrameWorkshop(-3,0,5);
                    world.Refresh(0);
                    if(world.VisibleMachines!=3) throw new Exception("Missing equipment");
                    Shot("Yards"+(step-9));
                    break;
                case 14:
                    InspectPad(Machine.Battery);
                    PressPower("Resume");
                    Shot("Reserve");
                    break;
                case 15:
                    return ProofAction.Finish;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
