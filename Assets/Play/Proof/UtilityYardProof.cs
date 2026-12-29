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
            return ProofAction.Hold;
        }

        Vector3 savedMillGrip;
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
                    for(int i=0;i<1600 && town.Available(Good.Plank)<yardPlanks+2;i++) Advance(.05f);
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
