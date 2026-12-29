using System;
using Hills;

namespace Hills
{
    // Observe the task immediately after progress, before the scheduler can reassign it.
    public partial class Town
    {
        internal void StepOnce(Worker worker)
        {
            TickChanges changes=default;
            Step(worker,0,0,ref changes);
        }
    }
}

static class WorkerProgressChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception("Worker progress: "+reason);
    }

    static void CheckDrive()
    {
        int hand=ProductionCatalog.Batch(Good.Plank).Ticks;
        var worker=new Worker();
        for(int boost=0;boost<=2;boost++)
        for(int pattern=0;pattern<256;pattern++)
        {
            worker.Timer=hand*(2+boost)/4;
            worker.SawRemainder=1;
            ProductionWork.SetDrive(worker);
            Check(worker.SawBoost==boost && worker.SawRemainder==0,"freeze drive and reset fraction");
            worker.Timer=8;
            int halves=16;
            for(int i=0;i<8;i++)
            {
                bool motor=(pattern & (1<<i))!=0;
                halves-=2+(motor ? boost : 0);
                bool done=ProductionWork.Advance(worker,motor,false);
                Check(done==(halves<=0) && worker.Timer*2-worker.SawRemainder==halves &&
                    worker.SawRemainder is 0 or 1,"retain half ticks across motor interruptions");
                if(done) break;
            }
        }
        worker.Timer=2;
        Check(ProductionWork.Advance(worker,false,true) && worker.Timer==0,"district drive");
    }

    public static void Run()
    {
        CheckDrive();
        var t=new Town();
        var w=t.Workers[1];
        var home=new Site { Kind=Kind.Cottage,X=-4 };
        t.RegisterSite(home);
        w.SiteIndex=1;
        w.Task=Work.Out;
        w.Cargo=Good.Plank;
        w.X=home.GateX;
        w.Z=home.GateZ;
        w.HammerPickup=1;
        t.StepOnce(w);
        Check(w.Cargo==Good.Plank && home.Planks==0 && w.HammerPickup==0,"pickup ends before delivery");
        t.StepOnce(w);
        Check(w.Cargo==Good.None && home.Planks==1 && w.Task==Work.Processing &&
            w.Timer==w.BuildTicks && w.Timer>1 && home.Progress==0,"start without spending labour");
        t.StepOnce(w);
        Check(w.Timer==w.BuildTicks-1 && home.Progress>0 && home.Planks==1,"first work tick");
        w.Timer=1;
        t.StepOnce(w);
        Check(home.Complete && w.Task==Work.Back && w.SiteIndex==-1 && w.X==home.GateX,"release at gate");

        var mill=new Site { Kind=Kind.Sawmill,Complete=true,X=8 };
        t.RegisterSite(mill);
        w.X=mill.GateX;
        w.Z=mill.GateZ;
        w.SiteIndex=2;
        w.Task=Work.Out;
        w.Product=Good.Plank;
        w.Cargo=Good.Log;
        t.StepOnce(w);
        int saw=t.SawTicks(mill.X,mill.Z);
        Check(w.Task==Work.Processing && w.Timer==saw-saw*t.WorkSaving(w)/100 &&
            w.Cargo==Good.None && mill.Logs==1,"stage one mill input");
        int duration=w.Timer;
        t.StepOnce(w);
        Check(mill.Logs==1 && w.Timer==duration-1,"retain log until completion");
        w.Timer=1;
        t.StepOnce(w);
        Check(mill.Logs==0 && w.Task==Work.Back && w.Cargo==Good.Plank && w.X==mill.GateX,
            "collect once, defer travel");
        w.X=t.HomeX;
        w.Z=t.HomeZ;
        w.HaulTrip=1;
        int full=t.Available(Good.Plank)+t.SpaceFor(Good.Plank);
        t.SetStock(Good.Plank,full);
        t.StepOnce(w);
        Check(w.HaulTrip==1 && w.Task==Work.Back && w.Cargo==Good.Plank &&
            t.Available(Good.Plank)==full,"wait with feeder load");
        t.SetStock(Good.Plank,full-1);
        t.StepOnce(w);
        t.StepOnce(w);
        Check(w.HaulTrip==0 && w.Task==Work.Idle && w.Cargo==Good.None &&
            t.Available(Good.Plank)==full,"fill last slot once");

        t.SetStock(Good.Plank,5);
        int grain=t.GrainSeeds,fir=t.FirSeeds;
        foreach(var good in new[]{Good.Grain,Good.Log})
        foreach(bool fresh in new[]{false,true})
        {
            int before=t.Available(good);
            w.Cargo=good;
            w.CarriesSeed=fresh;
            w.GoHome();
            t.StepOnce(w);
            t.StepOnce(w);
            if(fresh && good==Good.Grain) grain++;
            if(fresh && good==Good.Log) fir++;
            Check(t.Available(good)==before+1 && !w.CarriesSeed &&
                t.GrainSeeds==grain && t.FirSeeds==fir,"only fresh returns replenish seed");
        }
        Console.WriteLine("Passed single-step construction, mill, delivery, storage and seed transitions.");
    }
}
