using System;
using Hills;

// Owner-review experiment only. No new Study IDs, player rules or checkpoint fields.
static void Check(bool ok,string message)
{
    if(!ok) throw new Exception(message);
}

Check(Enum.GetValues<Study>().Length==10,"Revisit the trial against the new live study list");
var baking=new Trial(Study.Milling);
var framing=new Trial(Study.Joinery);

static void Learn(Trial trial)
{
    var t=trial.Town;
    var school=new Site {Kind=Kind.School,Complete=true,X=-5};
    t.Sites.Add(school);
    var scholar=t.Workers.Find(w=>!w.Adventurer && w.Task==Work.Idle);
    void Staff()
    {
        scholar.Task=Work.Studying;
        scholar.SiteIndex=t.SchoolIndex;
        scholar.X=school.GateX;
        scholar.Z=school.GateZ;
    }
    Staff();
    Check(t.ScholarPresent && !trial.Tick(),"Missing prerequisite must block learning");
    scholar.Task=Work.Idle;
    scholar.SiteIndex=-1;
    int work=t.RemainingStudy(trial.Required);
    int steps=0;
    while(t.PlanStudy(trial.Required).Next is Study next)
    {
        Check(++steps<=StudyRules.Count,"Repeated prerequisite");
        Check(t.StartStudy(next),"Could not assign "+next);
        for(int i=0;i<3200 && !t.Learned(next);i++) t.Tick(.05f);
        Check(t.Learned(next),"Stalled on "+next);
    }

    // Only the experimental topic runs on a separate clock. Exclude the walk to school.
    Check(!trial.Tick(),"No scholar");
    Staff();
    school.Suspended=true;
    Check(!trial.Tick(),"Suspended school");
    school.Suspended=false;
    for(int i=1;i<Trial.Cost;i++) Check(trial.Tick() && !trial.Learned,"Premature reward");
    Check(trial.Tick() && trial.Learned && !trial.Tick(),"Study completion");
    scholar.GoHome();
    Console.WriteLine($"After {trial.Required} +{Trial.Cost} ticks ({SimulationClock.NormalSeconds(Trial.Cost)}s), {SimulationClock.NormalSeconds(work+Trial.Cost)}s from scratch");
}

static (int Loaves,bool Valid) Bake(Trial trial)
{
    var town=trial.Town;
    var oven=new Site {Kind=Kind.Bakery,Complete=true,X=5};
    town.Sites.Add(oven);
    town.Today=new EconomyDay();
    var batch=ProductionCatalog.Batch(Good.Bread);
    oven.Stores[(int)Good.Flour]=batch.Amount;
    ProductionWork.Finish(oven,Good.Bread,new StudyRules(town.StudyProgress),town.Today,ref town.MillGifts,Fitting.None);
    if(trial.Learned)
    {
        oven.ReadyCount++;
        oven.MadeToday++;
        town.Today.Baked++;
        town.Today.Produce(Good.Bread);
    }
    Check(oven.Stores[(int)Good.Flour]==0 && town.Today.Goods[(int)Good.Flour].Used==batch.Amount,"Flour accounting");
    Check(oven.ReadyCount==town.Today.Baked && oven.MadeToday==oven.ReadyCount &&
        town.Today.Goods[(int)Good.Bread].Made==oven.ReadyCount,"Bread accounting");
    bool valid=town.ValidBreadRoutes();
    town.Sites.Remove(oven);
    return (oven.ReadyCount,valid);
}

static (int Duration,int Elapsed) Build(Trial trial,bool hammer)
{
    var site=new Site {Kind=Kind.Longhouse};
    var cost=new BuildingCost(site.Kind);
    site.Planks=cost.Planks;
    site.Stones=cost.Stone-1;
    var worker=new Worker {Cargo=Good.Stone,BorrowedHammer=hammer};
    Check(!ConstructionWork.Staged(site) && ConstructionWork.Deliver(site,worker),"Last stone required");
    int ticks=ConstructionWork.Duration(site,worker);
    if(trial.Learned) ticks=(ticks*4+4)/5;
    ConstructionWork.Start(site,worker,ticks);
    int elapsed=0;
    while(elapsed<ticks+2 && !site.Complete)
    {
        ConstructionWork.Advance(site,worker);
        elapsed++;
    }
    Check(site.Complete && site.Planks==cost.Planks && site.Stones==cost.Stone && worker.Cargo==Good.None,"Construction accounting");
    return (ticks,elapsed);
}

var bread=Bake(baking);
var byHand=Build(framing,false);
var borrowed=Build(framing,true);
Learn(baking);
Learn(framing);
var extra=Bake(baking);
Check(extra.Loaves==bread.Loaves+1 && bread.Valid,"Bread control");
Console.WriteLine($"Loaves per batch {bread.Loaves} -> {extra.Loaves}. Live bread route validation {bread.Valid} -> {extra.Valid}");
foreach(bool hammer in new[]{false,true})
{
    var before=hammer ? borrowed : byHand;
    var after=Build(framing,hammer);
    Check(after.Duration==(int)Math.Ceiling(before.Duration*.8) && after.Elapsed<before.Elapsed,"Construction duration");
    double builds=Math.Ceiling((double)Trial.Cost/(before.Elapsed-after.Elapsed));
    Console.WriteLine($"Longhouse ({(hammer?"borrowed hammer":"by hand")}) {before.Duration} -> {after.Duration} ticks, "+
        $"observed {before.Elapsed} -> {after.Elapsed}. {builds} builds to save {Trial.Cost} labour ticks");
}

sealed class Trial(Study required)
{
    public const int Cost=800;
    public Study Required => required;
    int progress;
    public bool Learned => progress==Cost;
    public readonly Town Town=new();
    public bool Tick()
    {
        if(Learned || !Town.ScholarPresent || !Town.Learned(required)) return false;
        progress++;
        return true;
    }
}
