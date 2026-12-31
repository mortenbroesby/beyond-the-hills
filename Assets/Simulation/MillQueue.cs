#if VALLEY_PROOF || !UNITY_5_3_OR_NEWER
using System;

namespace Hills
{
    public partial class Town
    {
        public void PrepareMillQueue()
        {
            Suspend(Sites.FindIndex(s=>!s.Complete && s.Kind==Kind.Cottage));
            Trees.Clear();
            Plots.Clear();
            Reveal(0,0,26);
            SetStock(Good.Plank,9);
            var rack=FinishedSite(Kind.Woodcutter,-12,8);
            FinishedSite(Kind.Sawmill,-3,8);
            Trees.Add(Fir(-14,11,true));
            rack.Stores[(int)Good.Log]=6;
            SetStock(Good.Plank,0);
            SetStock(Good.Copper,1);
            Knowledge[(int)Study.Practice]=true;
            if(!SetHaulers(1) || !AssignHauler(1,2) || !AssignHut(Sites.IndexOf(rack),0))
                throw new Exception("Mill crew");
            Today=new EconomyDay();
            OpenDay();
        }

        public void FillMillStore()
        {
            SetStock(Good.Grain,Available(Good.Grain)+SpaceFor(Good.Grain));
            OpenDay();
            if(SpaceFor(Good.Plank)!=0) throw new Exception("Free plank slot");
        }
    }

    // Observe the regular scheduler, including trips still underway at the cutoff.
    public sealed class MillShift
    {
        public const int Window=1800;
        public int Elapsed,Pickup,Arrival,FirstBoard,Load,Pickups,Trips,LogsDelivered,Boards,Cutting,Sawing,Full;

        public int Waiting,CutterWalk;
        public int LoadedWalk => Arrival-Pickup;

        public void Advance(Town t,int until)
        {
            var mill=t.Sites[t.Sites.Count-1];
            var rack=t.Sites[t.Sites.Count-2];
            var porter=t.Workers[2];
            var cutter=t.Workers[0];
            int cut=rack.Shift.Ticks(SiteActivity.Cutting),saw=mill.Shift.Ticks(SiteActivity.Sawing);
            int blocked=mill.Shift.Ticks(SiteActivity.Full);
            while(Elapsed<until)
            {
                var before=porter.Task;
                int cargo=porter.LoadCount,racked=rack.Logs,stored=mill.Logs;
                if(cutter.Task==Work.Chop && (cutter.Steps!=0 || cutter.X!=cutter.PickupX || cutter.Z!=cutter.PickupZ))
                    CutterWalk++;
                t.Tick(.05f,busy:true);
                Elapsed++;
                if(porter.Task==Work.HaulLog && before!=porter.Task)
                {
                    if(before!=Work.FetchLog || porter.PickupX!=rack.X || porter.PickupZ!=rack.Z ||
                        porter.Cargo!=Good.Log || porter.CartLog!=(porter.LoadCount==2) ||
                        racked-rack.Logs!=porter.LoadCount) throw new Exception("Log pickup");
                    if(Pickup==0) { Pickup=Elapsed; Load=porter.LoadCount; }
                    Pickups++;
                }
                if(before==Work.HaulLog && porter.Task!=Work.HaulLog)
                {
                    if(mill.Logs-stored!=cargo || cargo<=0) throw new Exception("Mill receipt");
                    Trips++;
                    if(Arrival==0) Arrival=Elapsed;
                    LogsDelivered+=cargo;
                }
                Boards=t.Available(Good.Plank);
                if(FirstBoard==0 && Boards>0) FirstBoard=Elapsed;
                var logs=t.Flow(0,Good.Log);
                var boards=t.Flow(0,Good.Plank);
                if(logs.Other!=0 || boards.Other!=0 || logs.Used*2!=boards.Made ||
                    LogsDelivered!=mill.Logs+logs.Used)
                    throw new Exception($"Timber custody at {Elapsed}, day {t.Day} tick {t.DayTick}, untracked {logs.Other} {boards.Other}, logs {logs.Used} boards {boards.Made}, delivered {LogsDelivered} mill {mill.Logs} task {porter.Task}");
            }
            Waiting=rack.Logs;
            Cutting+=rack.Shift.Ticks(SiteActivity.Cutting)-cut;
            Sawing+=mill.Shift.Ticks(SiteActivity.Sawing)-saw;
            Full+=mill.Shift.Ticks(SiteActivity.Full)-blocked;
        }

        public bool SameRoute(MillShift other) => Pickup==other.Pickup && Arrival==other.Arrival &&
            FirstBoard==other.FirstBoard && Load==other.Load && Trips==other.Trips &&
            LogsDelivered==other.LogsDelivered && Boards==other.Boards && Cutting==other.Cutting &&
            Waiting==other.Waiting && CutterWalk==other.CutterWalk && Pickups==other.Pickups &&
            Sawing==other.Sawing && Full==other.Full;

        public override string ToString() =>
            $"pickup {Pickup}, walk {LoadedWalk}, load {Load}, trips {Trips}/{Pickups}, waiting {Waiting}, cutter walk {CutterWalk}, logs {LogsDelivered}, first {FirstBoard}, boards {Boards}, cutting {Cutting}, sawing {Sawing}, full {Full}";
    }
}
#endif
