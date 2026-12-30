using System;
using System.Linq;
using System.Text.Json;
using Hills;

static class FieldOrderChecks
{
    static void Check(bool ok,string message)
    {
        if(!ok) throw new Exception(message);
    }

    public static CropSquare[] Prepared(int x,int z,Crop crop=Crop.Wheat) =>
        new[]{new CropSquare(x,z,crop){Tilled=true},new CropSquare(x+1,z){Tilled=true}};

    static Town Farm(Town t=null)
    {
        t??=new Town {GrainSeeds=4};
        t.Trees.Clear();
        t.RegisterSite(new Site {Kind=Kind.Farm,X=5,Z=6,Complete=true,Progress=1});
        t.Sites[1].Furnish();
        return t;
    }

    static void Until(Town t,Func<bool> done)
    {
        for(int i=0;i<3500 && !done();i++) t.Tick(.05f);
        Check(done(),"Field stalled at "+t.Sites[1].Status);
    }

    static void RootOrders()
    {
        foreach(var crop in new[]{Crop.Carrot,Crop.Potato,Crop.Turnip})
        {
            int amount=crop==Crop.Carrot ? 2 : crop==Crop.Potato ? 4 : 1;
            var t=crop==Crop.Turnip ? Farm(Town.NewVillage(9,Difficulty.Normal)) : Farm();
            if(crop==Crop.Turnip)
            {
                t.SetStock(Good.Grain,0);
                t.Fish=4; // Keep provisioners from adding fresh fish to the same ledger.
                t.Cave.MinedMasks[0]=1;
                t.Cave.RootSecrets=1;
                Check(!t.MarkField(1,new CropSquare(4,4,crop)),"Wait for demonstration");
                t.FarmTurnips=true;
            }
            t.MixedSeeds=0;
            t.GrainSeeds=0;
            Check(!t.MarkField(1,new CropSquare(4,4,Crop.Herbs)) &&
                t.MarkField(1,new CropSquare(4,4,crop)) && t.SetPlanting(1,Planting.Once),"Only field crops");
            var farm=t.Sites[1];
            Until(t,()=>farm.Field[0].Tilled);
            t.Tick(5);
            Check(t.FarmNeedsMixedSeed && !t.FarmNeedsSeed && !farm.Sown,"Wait for mixed seed");
            t.MixedSeeds=1;
            Until(t,()=>farm.Sown);
            int growth=t.FieldTicks(farm,0);
            Check(t.MixedSeeds==0 && t.GrainSeeds==0 && growth==crop.Seconds()*20,"Charge mixed seed at sowing");
            farm.Beds[0]=farm.RipeAt(0)+1;
            Check(!t.ValidFields(),"Reject growth beyond maturity");
            farm.Beds[0]=1;
            farm.Field[0].Crop=Crop.None;
            Check(!t.ValidFields(),"Reject a missing field crop");
            farm.Field[0].Crop=crop;
            var salvage=BreadRouteChecks.Copy(t);
            salvage.Suspend(1);
            Check(salvage.Demolish(1) && salvage.MixedSeeds==1 && salvage.GrainSeeds==0,"Recover the right seed");
            for(int i=1;i<growth;i++) t.Tick(.05f);
            Check(farm.Beds[0]==farm.RipeAt(0)-1 && t.FieldTicks(farm,0)==1,"No early harvest or care stop");
            Until(t,()=>t.Workers.Any(w=>w.Task==Work.CarrySheaf));
            var loads=t.Loads();
            Check(t.Roots==0 && loads.Roots==amount && loads.MixedSeeds==1 && loads.GrainSeeds==0 &&
                !t.ClearField(1),"Carry uncredited roots and seed");
            t=BreadRouteChecks.Copy(t);
            var carrier=t.Workers.Single(w=>w.Task==Work.CarrySheaf);
            Check(carrier.Produce==crop && carrier.Cargo==Good.None && SettlementCheckpoint.Accepts(t,true),"Restore root trip");
            carrier.CarriesSeed=true;
            Check(!SettlementCheckpoint.Accepts(t,true),"No extra grain seed on a root trip");
            carrier.CarriesSeed=false;
            if(crop==Crop.Turnip)
            {
                t.FarmTurnips=false;
                Check(!t.ValidFields(),"No unearned field on restore");
                t.FarmTurnips=true;
            }
            carrier.Produce=crop==Crop.Turnip ? Crop.Carrot : Crop.Turnip;
            Check(!t.ValidFields(),"Reject a mismatched harvest");
            carrier.Produce=crop;
            Until(t,()=>t.Roots>0);
            t.Tick(10);
            Check(t.Roots==amount && t.MixedSeeds==1 && t.GrainSeeds==0 && t.Available(Good.Grain)==0 &&
                t.Today.Fresh.Made==amount && t.Sites[1].Field[0].Spent,$"One {crop} harvest reaches the pantry");
            if(crop==Crop.Turnip) t.Fish=0;
            t.DayTick=Town.SupperTick-1;
            t.PackedSupper=false;
            t.Tick(.05f);
            Check(t.Roots==0 && t.LastSupper>=amount,"Eat field roots at supper");
        }
        var full=Farm();
        full.MixedSeeds=1;
        full.SetStock(Good.Grain,full.SpaceFor(Good.Grain));
        Check(full.MarkField(1,new CropSquare(4,4),new CropSquare(5,4,Crop.Carrot)),"Paint with full granary");
        Until(full,()=>full.Roots==2 && full.Sites[1].Beds[1]>0);
        Check(full.GrainSeeds==4 && !full.Sites[1].Field[0].Tilled && full.MixedSeeds==0 &&
            full.WinterOutlook().GrainEstimate==0,"Repeat roots while grain waits for space");
        var capped=Farm();
        capped.SetStock(Good.Grain,1);
        capped.Sites[1].StockTarget=1;
        Check(capped.MarkField(1,new CropSquare(4,4),new CropSquare(5,4,Crop.Carrot)),"Paint with grain target met");
        Until(capped,()=>capped.Roots==2);
        Check(capped.GrainSeeds==4 && capped.Available(Good.Grain)==1,"Meet the grain target without blocking roots");
        var mixed=Farm();
        mixed.MixedSeeds=1;
        Check(mixed.MarkField(1,new CropSquare(4,4,Crop.Carrot),new CropSquare(5,4,Crop.Potato),
            new CropSquare(4,3),new CropSquare(5,3,Crop.Barley)),"Paint all four crops");
        Until(mixed,()=>mixed.Roots>=2 && mixed.Sites[1].Beds[1]>0);
        Check(mixed.MixedSeeds==0 && mixed.Available(Good.Grain)>0,"Reuse returned seed alongside grain");
        mixed.SetPlanting(1,Planting.Finish);
        Until(mixed,()=>mixed.Roots==6 && mixed.GrainSeeds==4);
        Check(!mixed.Sites[1].Sown && mixed.MixedSeeds==1,"Finish the current planting");
    }

    public static void Run()
    {
        RootOrders();
        for(int facing=0;facing<4;facing++)
        {
            var village=new Town();
            village.Trees.Clear();
            var yard=Town.Yard(-6,0,Kind.Farm,facing);
            Check(village.Place(Kind.Farm,-6,0,facing) && village.ValidFields(),"Compact farm "+facing);
            var barn=village.Sites[1];
            var gate=Town.StepArea(barn.GateX,barn.GateZ);
            Check(!barn.Extended && yard.Width*yard.Height==24 && yard.Overlaps(gate) &&
                !Town.Body(-6,0,facing,Kind.Farm).Overlaps(gate),"Three by two with open gate");
        }
        var radius=Farm();
        Check(radius.MarkField(1,new CropSquare(-3,-1)) && radius.ValidFields(),"Eight by eight inside radius");
        Check(!radius.MarkField(1,new CropSquare(-4,-2)),"Nine by nine outside radius");
        radius.Sites[1].Field[0]=new CropSquare(-4,-2);
        Check(!radius.ValidFields(),"Reject saved corner outside radius");
        var large=Farm();
        var wide=large.Sites[1];
        large.GrainSeeds=0;
        large.Tick(5);
        Check(!wide.Extended && !wide.Sown,"No automatic starter plots");
        var squares=Enumerable.Range(-6,9).SelectMany(x=>Enumerable.Range(3,5).Select(z=>new CropSquare(x,z))).ToArray();
        Check(large.MarkField(1,squares) && !wide.Field.Any(p=>p.Tilled) && large.ValidFields(),"45 reserved grass squares");
        Check(!large.MarkField(1,new CropSquare(-8,7)) && large.MarkField(1,new CropSquare(-7,7)),
            "Twelve tile boundary from gate");
        Until(large,()=>large.WorkingField(1)==2);
        Check(large.ValidFields() && large.Workers.Where(w=>w.Task==Work.Till).Select(w=>w.Field).Distinct().Count()==2,
            "Two distinct tillers");
        Check(large.SetFarmCrew(1,1) && large.ValidFields() && !large.ClearField(1),"Finish current jobs on reduction");
        Until(large,()=>wide.Field.Count(p=>p.Tilled)>=2);
        Check(!wide.Sown && large.GrainSeeds==0 && large.WorkingField(1)<=1,"Prepare without seed");
        Check(large.SetFarmCrew(1,4) && !large.SetFarmCrew(1,5),"Adjust crew");
        Until(large,()=>large.WorkingField(1)==4);
        var replayOptions=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
        var resumed=JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(large,replayOptions),replayOptions);
        Check(resumed.ValidFields() && resumed.WorkingField(1)==4,"Restore four tillers");
        Until(resumed,()=>resumed.Sites[1].Field[35].Tilled);
        Check(resumed.GrainSeeds==0 && !resumed.Sites[1].Sown && resumed.ValidFields(),"Prepare beyond one bit mask");
        var repeat=Farm();
        Check(repeat.MarkField(1,new CropSquare(4,4)),"Mark repeat field");
        Until(repeat,()=>repeat.WorkingField(1)==1);
        repeat.Suspend(1);
        repeat.Tick(5);
        Check(!repeat.Sites[1].Field[0].Tilled && repeat.GrainSeeds==4,"Interrupted preparation");
        repeat.Suspend(1);
        Until(repeat,()=>repeat.Available(Good.Grain)==1);
        Until(repeat,()=>repeat.Sites[1].Sown);
        Check(repeat.Sites[1].Field[0].Tilled && repeat.GrainSeeds==3,"Repeat on prepared land");
        var plan=Farm();
        Check(plan.MarkField(1,new CropSquare(4,4),new CropSquare(5,4),new CropSquare(4,3,Crop.Barley)) &&
            !plan.Occupied(Town.StepArea(5,3)) && plan.ValidFields(),"L leaves its corner open");
        Check(!plan.MarkField(1,new CropSquare(5,3),new CropSquare(4,4)) && plan.Sites[1].Field.Length==3,
            "Stale plan rejected atomically");
        var shared=Farm();
        shared.Sites.Add(new Site {Kind=Kind.Farm,X=0,Z=5,Complete=true,Policy=Planting.Finish});
        Check(shared.MarkField(1,new CropSquare(4,4)) && shared.AssignHut(1,2,true) &&
            shared.AssignHut(2,3,true),"Two harvest crews");
        shared.Sites[1].Policy=Planting.Finish;
        shared.Sites[1].Field[0].Tilled=true;
        shared.Sites[1].Beds[0]=Site.Ripe;
        shared.Workers[2].Task=Work.Rest;
        shared.Workers[2].SiteIndex=0;
        shared.GrainSeeds=0;
        shared.Sites[2].X=-5;
        shared.Sites[2].Z=-6; // Door nine tiles away on both axes.
        shared.Tick(.05f);
        Check(shared.Workers[3].Task!=Work.Harvest,"Distant barn cannot cover a resting harvester");
        shared.Sites[2].X=0;
        shared.Sites[2].Z=5;
        shared.Tick(.05f);
        Check(shared.Workers[3].Task==Work.Harvest && shared.Workers[3].SiteIndex==1 &&
            shared.ValidFields(),"Neighbour helps the resting harvester");
        Until(shared,()=>shared.Available(Good.Grain)==1);
        shared.Tick(10);
        Check(shared.GrainSeeds==1 && shared.Available(Good.Grain)==1 && shared.HutWorker(shared.Sites[2],true)==shared.Workers[3],
            "One sheaf and seed, original appointment");
        var t=Farm();
        var farm=t.Sites[1];
        Check(!t.MarkField(1,new CropSquare(0,0)) && !t.MarkField(1,new CropSquare[626]) && !t.MarkField(1,new CropSquare(-9,0)),"Reject hall, oversized and distant fields");
        Check(t.MarkField(1,new CropSquare(4,4),new CropSquare(5,4,Crop.Barley)) && farm.Beds.Length==2 && t.ValidFields(),"Two painted crops");
        Check(!t.CanRoad(4,4) && !t.GardenGround(4,4) && !t.CanPlace(Kind.Cottage,4,4),"Protect the field");
        Check(t.SetPlanting(1,Planting.Once) && t.AssignHut(1,2) && t.AssignHut(1,3,true),"One round with a crew");
        Until(t,()=>farm.Beds[0]>0);
        Check(t.GrainSeeds==3 && !t.ClearField(1) && farm.Field[0].Crop==Crop.Wheat,"Charge one seed on the field");
        Until(t,()=>farm.Beds[1]>0);
        Check(farm.Field[1].Crop==Crop.Barley && farm.Field[0].Crop==Crop.Wheat && farm.Beds[0]>=60,"Staggered crop change");
        Until(t,()=>t.Workers[3].Task==Work.CarrySheaf);
        Check(t.Workers[3].Cargo==Good.Grain && t.ValidFields(),"Carry from field before loading gate");
        var options=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
        Town Copy()=>JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,options),options);
        var broken=Copy();
        Check(broken.Sites[1].Field[0].Crop==Crop.Wheat && broken.Sites[1].Field[1].Crop==Crop.Barley && broken.ValidFields(),
            "Each painted square keeps its own crop after recovery");
        Check(broken.Sites[1].Field[broken.Workers[3].Field].Stubble,"Cut grain survives a save");
        var invalidCut=Copy();
        invalidCut.Sites[1].Field[1-invalidCut.Workers[3].Field].Stubble=true;
        Check(!invalidCut.ValidFields(),"Reject live crops under cut grain");
        broken.Sites[1].Field[0].X=99;
        Check(!broken.ValidFields(),"Reject corrupt bounds");
        var duplicate=Copy();
        duplicate.Workers[4].SiteIndex=1;
        duplicate.Workers[4].Field=duplicate.Workers[3].Field;
        duplicate.Workers[4].Task=Work.CarrySheaf;
        duplicate.Workers[4].Cargo=Good.Grain;
        duplicate.Workers[4].CarriesSeed=true;
        Check(!duplicate.ValidFields(),"Reject a second copy of the trip");
        var interrupted=Copy();
        interrupted.Suspend(1);
        Until(interrupted,()=>interrupted.Carried(Good.Grain)==0);
        Check(interrupted.Demolish(1) && interrupted.GrainSeeds==4 && interrupted.GardenGround(4,4),"Return each seed once");
        t=Copy();
        farm=t.Sites[1];
        Until(t,()=>t.Available(Good.Grain)==2);
        t.Tick(30);
        Check(!farm.Sown && t.GrainSeeds==4 && t.ValidFields() && t.ClearField(1),"One harvest per bed and explicit release");
        Check(t.SetPlanting(1,Planting.Repeat) && t.MarkField(1,new CropSquare(4,4)),"Resume sowing");
        Until(t,()=>farm.Sown);
        t.SetPlanting(1,Planting.Finish);
        t.Tick(60);
        Check(!farm.Sown && t.GrainSeeds==4,"Finish standing barley without planting again");
        Check(farm.Field[0].Stubble && t.SetPlanting(1,Planting.Repeat),"Cut rows remain until sowing");
        Until(t,()=>farm.Sown);
        Check(!farm.Field[0].Stubble && t.ValidFields(),"Resowing clears the cut stems");
        var small=Farm();
        small.Sites.Add(new Site {Kind=Kind.Farm,X=0,Z=5,Complete=true,Suspended=true});
        small.GrainSeeds=0;
        var road=small.PlanRoad(3,4,5,4);
        Check(road.Issue==null && small.MarkField(1,new CropSquare(4,4)) && !road.IsCurrent(small),"Invalidate a crossing road preview");
        small.Tick(20);
        Check(!small.Sites[1].Sown && small.FarmNeedsSeed,"No free seed on marked ground");
        small.Suspend(2);
        Check(!small.MarkField(2,new CropSquare(4,4)) && !small.Decorate(Town.Fine(4),Town.Fine(4),PlotKind.Flowers),"No competing farm or garden");
        small.Suspend(2);
        small.GrainSeeds=1;
        small.Tick(.05f);
        Check(!small.ClearField(1),"Keep a bed booked for sowing");
        small.SetPlanting(1,Planting.Finish);
        small.Tick(20);
        Check(small.GrainSeeds==1 && small.ClearField(1),"Stop before the seed is spent");
        Console.WriteLine("Passed field boundaries, crop rotation, one round, gate delivery, recovery and release.");
    }
}
