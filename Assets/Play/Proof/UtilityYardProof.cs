#if UNITY_STANDALONE_OSX && !VALLEY_PROFILE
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
            Pick(world.PoleScreen(m.X,m.Z,0));
            RefreshScreen();
            if(tool!=Tool.Machinery || planning!=k) throw new Exception("Inspect "+k);
        }

        void PlacePad(Machine k)
        {
            OpenPower();
            if(k is Machine.Workshop or Machine.Factory) PressPower("Machines");
            PressPower(MachineName(k));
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

        int yardPlanks;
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
                    town.SetStock(Good.Zinc,1);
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
                    PlacePad(Machine.Factory);
                    Shot("Factory");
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
                    if(town.Wire!=7 || town.CopperIngots!=0) throw new Exception("Workshop payment "+town.Wire);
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
                    PressPower("Suspend");
                    var wind=town.Turbines[0];
                    if(!town.ChangeTurbine(wind.X,wind.Z,true)) throw new Exception("Unplug");
                    yardPlanks=town.Available(Good.Plank);
                    InspectPad(Machine.Factory);
                    PressPower("Cut 1 log");
                    UntilYard(Machine.Factory,m=>m.Ticks>0 && m.Ticks<38);
                    if(!Save() || TrialPad(Machine.Generator).Fuel<=0) throw new Exception("Fuel checkpoint");
                    Shot("FactoryCut");
                    break;
                case 8:
                    StartValley(saved);
                    UntilYard(Machine.Factory,m=>town.Available(Good.Plank)==yardPlanks+ProductionCatalog.Batch(Good.Plank).Yield);
                    InspectPad(Machine.Generator);
                    if(TrialPad(Machine.Generator).Logs!=1 || TrialPad(Machine.Generator).Fuel!=Town.LogEnergy-400)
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
                    if(world.VisibleMachines!=4) throw new Exception("Missing equipment");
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
