using System.Collections.Generic;
using System;
using System.Text.Json;
using Hills;

static class ConstructionBudgetChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }

    static void Cottage()
    {
        var t=Town.NewValley(7,mode:Difficulty.Easy);
        t.TakeCharge();
        t.Trees.Clear();
        t.SetStock(Good.Plank,10);
        t.SetStock(Good.Bread,10);
        t.PackedSupper=false;
        var first=t.CottagePlan();
        Check(first.Margin==-6 && first.Diners==8 && first.Missing==2,"House existing residents first");
        foreach(var (x,z) in new[]{(-5,-5),(0,-5),(5,-5),(-5,0)})
            Check(t.Place(Kind.Cottage,x,z),"Place planned homes");
        t.Suspend(4);
        Check(t.CottagePlan().Queued==6 && t.CottagePlan().Margin==0,"Exclude paused cottage");
        t.Suspend(4);
        var plan=t.CottagePlan();
        Check(plan.Total==10 && plan.Margin==2 && plan.Diners==10 && plan.Missing==4,"Budget tonight plus two nights");
        t.PackedSupper=true;
        Check(t.CottagePlan().Missing==0,"Packed meal covers tonight only");
        t.PackedSupper=false;
        t.DayTick=Town.SupperTick-1;
        t.Tick(.05f);
        Check(t.CottagePlan().Missing==4,"Tonight already served");
        t=BreadRouteChecks.Copy(t);
        Check(t.CottagePlan().Total==10 && t.CottagePlan().Missing==4,"Restore forecast");
        t.DayTick=0;
        for(int i=0;i<2400 && t.Beds<8;i++) t.Tick(.05f);
        Check(t.Beds==8 && t.CottagePlan().Queued==0 && t.CottagePlan().Total==10,"Delivered beds counted once");
        Check(Town.Dimensions(Kind.Cottage)==(2,3) && Town.Dimensions(Kind.FamilyCottage)==(3,4),
            "Actual cottage yards");
        Check(t.CottagePlan(Kind.FamilyCottage).Total==12 && t.Place(Kind.FamilyCottage,-5,5) &&
            t.PlannedBeds()==4,"Four permanent beds in the family order");
        for(int i=0;i<2400 && t.Beds<12;i++) t.Tick(.05f);
        var family=t.Sites[5];
        Check(t.Beds==12 && family.Planks==2 && family.Stones==1 && t.Sites[1].Planks==1 &&
            t.Sites[1].Stones==0 && family.RoomWidth>t.Sites[1].RoomWidth && RoomVisit.Valid(family) &&
            Array.FindAll(family.Floor,x=>x==Furnishing.Bed).Length==4,"Family room and delivered costs");
        var restored=BreadRouteChecks.Copy(t);
        Check(restored.Beds==12 && restored.ValidHomes() && restored.ValidTrades() &&
            RoomVisit.Valid(restored.Sites[5]),"Restore permanent beds and household");
        var full=Town.CrowdedValley().CottagePlan();
        Check(full.Total==34 && full.Diners==32 && full.Margin==0,"No promised arrivals past capacity");
    }

    static void ClearSite()
    {
        foreach(var mode in new[]{Difficulty.Normal,Difficulty.Easy})
        {
            var t=Town.InhabitedVillage(9,mode);
            int i=t.Sites.Count;
            t.SetStock(Good.Plank,10);
            const Kind k=Kind.Cottage;
            var claimed=BreadRouteChecks.Copy(t);
            Check(claimed.TakeControl(claimed.Player) &&
                claimed.Tend(Town.Fine(-9),Town.Fine(-1),PlotKind.Fell)=="" && claimed.HasTarget &&
                !claimed.OrderBuilding(k,-9,-1,0,new List<BrushCell>()),"preserve Runa's existing cut");
            var brush=new List<BrushCell>{new BrushCell(-10,-2)};
            Check(!t.CanPlace(k,-9,-1) && t.CanPlace(k,-9,-1,0,out _,true) &&
                !t.OrderBuilding(k,-9,-1,2,brush) && t.Sites.Count==i && t.Trees.Count==3,
                "rotated preview has no side effects");
            Check(!t.OrderBuilding(k,4,4,0,new List<BrushCell>()) && !t.OrderBuilding(k,0,3,0,brush),
                "protect garden and square");
            Check(t.OrderBuilding(k,-9,-1,0,brush) && t.Sites[i].Brush.Count==2,"reserve brush and fir");
            t.Cancel(i);
            Check(t.Trees.Count==3 && !t.PendingClear(-9,-1) && t.OrderBuilding(k,-9,-1,0,brush),
                "cancel releases timber");
            t.Tick(5.5f);
            var s=t.Sites[i];
            int elapsed=s.ClearingTicks;
            Check(elapsed>0 && s.Brush.Count==2 && s.Planks==0 && s.Progress==0 &&
                SettlementCheckpoint.Accepts(t,true),"no construction before clearing");
            t.Suspend(i);
            t.Tick(4);
            Check(s.ClearingTicks==elapsed && t.Trees.Count==3,"pause preserves work");
            t=BreadRouteChecks.Copy(t);
            s=t.Sites[i];
            Check(s.ClearingTicks==elapsed && SettlementCheckpoint.Accepts(t,true),"restore pending vegetation");
            s.Brush.Add(s.Brush[0]);
            Check(!SettlementCheckpoint.Accepts(t,true),"reject duplicate cut");
            s.Brush.RemoveAt(2);
            t.Suspend(i);
            for(int step=0;step<40 && s.Brush.Count==2;step++) t.Tick(.5f);
            Check(s.Brush.Count==1 && t.Trees.Count==3 && t.Available(Good.Log)==0 && s.Planks==0,
                "no timber from a bush");
            t.Tick(55);
            Check(s.Complete && t.Trees.Count==2 && t.Available(Good.Log)==1 &&
                SettlementCheckpoint.Accepts(t,true),"finish after one timber trip");
        }
    }

    public static void Run()
    {
        ClearSite();
        Cottage();
        var t=Town.NewValley();
        Check(t.Projects().Count==0 && t.FoundHall() && t.Projects().Index==0,"Camp becomes an order only on founding");
        t=new Town();
        Check(t.Projects(Kind.Cottage).Left.Planks==0 && t.Projects(Kind.Woodcutter).Left.Planks==1,
            "Cottage respects both reserves, woodcutter uses one");
        t.Sites.Add(new Site {Kind=Kind.Sawmill,X=-5});
        t.Sites.Add(new Site {Kind=Kind.Sawmill,X=5});
        var both=t.Projects(Kind.Woodcutter);
        Check(both.Timber.Planks==0 && both.ToSend.Planks==6 && both.Left.Planks==-2 &&
            t.Projects(Kind.Cottage).Left.Planks==-3,"Each safeguard covers only one supplier");
        t.Suspend(1);
        Check(t.Projects().Active==1 && t.Projects().Count==2 && t.Projects().Left.Planks==1,"Paused demand excluded");
        t.Suspend(1);
        Check(t.Projects().Left.Planks==-2,"Resumed demand restored");

        // Two orders must not split the only three mill planks between them.
        t.Sites[0]=new Site { Kind=Kind.Hall,Complete=true };
        var stock=new int[8];
        stock[(int)Good.Plank]=2;
        stock[(int)Good.Stone]=1;
        var crew=new List<Worker>{new Worker { SiteIndex=1,Task=Work.Out,Cargo=Good.Plank }};
        t.Sites[1].Planks=1;
        var supply=new HallSupply(stock,t.Sites,crew,new List<Recovery>());
        Check(supply.SparePlanks==0 && supply.SpareStone==0 && supply.CanDispatchPlank(1) &&
            !supply.CanDispatchPlank(2),"Finish the part-paid mill before diverting its last plank");
        crew[0].Task=Work.Idle;
        Check(supply.TimberReserve(false,false).Planks==3,"Only outbound cargo funds the order");
        t.Sites[1].Suspended=true;
        Check(supply.TimberReserve(false,false).Planks==4,"Paused mill grants no credit");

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
        Check(t.ProjectIncoming(1).Stone==1 && t.ProjectIncoming(1).Planks==0,
            "The map distinguishes dispatched stone from staged boards");
        Check(report.SiteDelivered.Planks==1 && report.SiteTravelling.Stone==1 &&
            report.Stock.Stone==2 && report.ToSend.Stone==1 && report.Left.Stone==0,"No double deduction");
        Check(JsonSerializer.Serialize(t,options)==before,"Forecast must not order work");
        var copy=JsonSerializer.Deserialize<Town>(before,options);
        Check(copy.Projects().SiteToSend.Stone==1,"Rebuild from saved cargo");
        copy.Suspend(1);
        Check(copy.ProjectIncoming(1).Stone==0,"Remove diverted stone from the map claim");
        Check(copy.Projects().Travelling.Stone==0 && copy.Projects().Left.Stone==1,"Returning stone still unavailable");
        copy.Cancel(1);
        Check(copy.Projects().Count==0 && copy.Projects().Stock.Planks==4 && copy.Reserved(Good.Plank)==1,
            "Cancellation leaves a recovery, not free stock");
        Wait(()=>mill.Stones==1);
        Check(t.Projects().Delivered.Stone==1 && t.Projects().Left.Stone==0,"Arrival preserves balance");
        Wait(()=>mill.Complete);
        Check(t.Projects().Count==0 && t.Projects().Left.Stone==0,"Completed projects leave no demand");
        Console.WriteLine("Passed construction projections, protected timber, delivery, pause, recovery and completion.");
    }
}
