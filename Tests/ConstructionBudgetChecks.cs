using System;
using System.Text.Json;
using Hills;

static class ConstructionBudgetChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }

    public static void Run()
    {
        var t=Town.NewValley();
        Check(t.Projects().Count==0 && t.FoundHall() && t.Projects().Index==0,"Camp becomes an order only on founding");
        t=new Town();
        Check(t.Projects(Kind.Cottage).Left.Planks==0 && t.Projects(Kind.Woodcutter).Left.Planks==1,
            "Cottage respects both reserves, woodcutter uses one");
        t.Sites.Add(new Site {Kind=Kind.Sawmill,X=-5});
        t.Sites.Add(new Site {Kind=Kind.Sawmill,X=5});
        var both=t.Projects(Kind.Woodcutter);
        Check(both.Timber.Planks==0 && both.ToSend.Planks==2 && both.Left.Planks==0 &&
            t.Projects(Kind.Cottage).Left.Planks==-1,"Each safeguard covers only one supplier");
        t.Suspend(1);
        Check(t.Projects().Active==1 && t.Projects().Count==2 && t.Projects().Left.Planks==1,"Paused demand excluded");
        t.Suspend(1);
        Check(t.Projects().Left.Planks==0,"Resumed demand restored");

        t=new Town();
        t.Trees.Clear();
        Check(t.Place(Kind.Windmill,5,0),"Place windmill");
        var mill=t.Sites[1];
        var plan=t.Projects(Kind.Bakery);
        Check(plan.Left.Stone==-2 && plan.Left.Planks==-1 && plan.ToSend.Stone==2,"Proposed bakery competes with mill");
        void Wait(Func<bool> done)
        {
            for(int i=0;i<2400 && !done();i++) t.Tick(.05f);
            Check(done(),"Construction did not progress");
        }
        Wait(()=>t.Carried(Good.Plank)==1);
        Check(t.Projects().Travelling.Planks==1 && t.Projects().ToSend.Planks==0,"Plank dispatched once");
        Wait(()=>t.Carried(Good.Stone)==1);
        var options=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
        string before=JsonSerializer.Serialize(t,options);
        var report=t.Projects();
        Check(report.SiteDelivered.Planks==1 && report.SiteTravelling.Stone==1 &&
            report.Stock.Stone==1 && report.ToSend.Stone==1 && report.Left.Stone==0,"No double deduction");
        Check(JsonSerializer.Serialize(t,options)==before,"Forecast must not order work");
        var copy=JsonSerializer.Deserialize<Town>(before,options);
        Check(copy.Projects().SiteToSend.Stone==1,"Rebuild from saved cargo");
        copy.Suspend(1);
        Check(copy.Projects().Travelling.Stone==0 && copy.Projects().Left.Stone==1,"Returning stone still unavailable");
        copy.Cancel(1);
        Check(copy.Projects().Count==0 && copy.Projects().Stock.Planks==2 && copy.Reserved(Good.Plank)==1,
            "Cancellation leaves a recovery, not free stock");
        Wait(()=>mill.Stones==1);
        Check(t.Projects().Delivered.Stone==1 && t.Projects().Left.Stone==0,"Arrival preserves balance");
        Wait(()=>mill.Complete);
        Check(t.Projects().Count==0 && t.Projects().Left.Stone==0,"Completed projects leave no demand");
        Console.WriteLine("Passed construction projections, protected timber, delivery, pause, recovery and completion.");
    }
}
