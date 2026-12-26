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

    static Town Farm()
    {
        var t=new Town {GrainSeeds=4};
        t.Trees.Clear();
        t.Sites.Add(new Site {Kind=Kind.Farm,X=5,Z=6,Complete=true});
        return t;
    }

    static void Until(Town t,Func<bool> done)
    {
        for(int i=0;i<3500 && !done();i++) t.Tick(.05f);
        Check(done(),"Field stalled at "+t.Sites[1].Status);
    }

    public static void Run()
    {
        for(int facing=0;facing<4;facing++)
        {
            var village=new Town();
            village.Trees.Clear();
            var strip=Town.DefaultField(-6,0,facing);
            Check(village.Place(Kind.Farm,-6,0,facing) && village.ValidFields(),"Reserve before completion "+facing);
            var barn=village.Sites[1];
            Check(barn.FieldX==strip.x && barn.FieldZ==strip.z && barn.FieldWidth*barn.FieldDepth==5 &&
                !village.CanRoad(strip.x,strip.z) && !village.CanPlace(Kind.Cottage,strip.x,strip.z),
                "Protect all four rotated plans");
        }
        var plan=new Town();
        plan.Trees.Clear();
        Check(!plan.PlaceFarm(-6,0,0,-8,2,-4,2) && !plan.PlaceFarm(-6,0,0,-6,-3,-6,-3) &&
            !plan.PlaceFarm(-6,0,0,-9,0,-9,6) && plan.Sites.Count==1,"Reject front, detached and oversized plans atomically");
        Check(plan.PlaceFarm(-6,0,0,-9,1,-10,-1) && plan.ValidFields() && plan.Sites[1].Beds.Length==8,
            "Reserve six side plots in reverse before delivery");
        var t=Farm();
        var farm=t.Sites[1];
        Check(!t.MarkField(1,0,0,1,1) && !t.MarkField(1,2,-5,5,-4) && !t.MarkField(1,-5,0,-5,0),"Reject hall, oversized and distant fields");
        Check(t.MarkField(1,5,4,4,4) && farm.Beds.Length==4 && t.ValidFields(),"Two additional beds, reversed corners");
        Check(!t.CanRoad(4,4) && !t.GardenGround(4,4) && !t.CanPlace(Kind.Cottage,4,4),"Protect the field");
        Check(t.SetPlanting(1,Planting.Once) && t.AssignHut(1,2) && t.AssignHut(1,3,true),"One round with a crew");
        Until(t,()=>farm.Beds[2]>0);
        Check(t.GrainSeeds==3 && !t.ClearField(1) && !farm.IsBarley(2),"Charge one seed on the field");
        farm.SowBarley=true;
        Until(t,()=>farm.Beds[3]>0);
        Check(farm.IsBarley(3) && !farm.IsBarley(2) && farm.Beds[2]>=60,"Staggered crop change");
        Until(t,()=>t.Workers[3].Task==Work.CarrySheaf);
        Check(t.Workers[3].Cargo==Good.Grain && t.ValidFields(),"Carry from field before loading gate");
        var options=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
        Town Copy()=>JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,options),options);
        var broken=Copy();
        broken.Sites[1].FieldWidth=9;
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
        Until(t,()=>t.Available(Good.Grain)==4);
        t.Tick(30);
        Check(!farm.Sown && t.GrainSeeds==4 && t.ValidFields() && t.ClearField(1),"One harvest per bed and explicit release");
        Check(t.SetPlanting(1,Planting.Repeat),"Resume sowing");
        Until(t,()=>farm.Sown);
        t.SetPlanting(1,Planting.Finish);
        t.Tick(60);
        Check(!farm.Sown && t.GrainSeeds==4,"Finish standing barley without planting again");
        var small=Farm();
        small.Sites.Add(new Site {Kind=Kind.Farm,X=0,Z=5,Complete=true,Suspended=true});
        small.GrainSeeds=0;
        var road=small.PlanRoad(3,4,5,4);
        Check(road.Issue==null && small.MarkField(1,4,4,4,4) && !road.IsCurrent(small),"Invalidate a crossing road preview");
        small.Tick(12);
        Check(!small.Sites[1].Sown && small.FarmNeedsSeed,"No free seed on marked ground");
        small.Suspend(2);
        Check(!small.MarkField(2,4,4,4,4) && !small.Decorate(Town.Fine(4),Town.Fine(4),PlotKind.Flowers),"No competing farm or garden");
        small.Suspend(2);
        small.GrainSeeds=1;
        small.Tick(.05f);
        Check(!small.ClearField(1),"Keep a bed booked for sowing");
        small.SetPlanting(1,Planting.Finish);
        small.Tick(12);
        Check(small.GrainSeeds==1 && small.ClearField(1),"Stop before the seed is spent");
        Console.WriteLine("Passed field boundaries, crop rotation, one round, gate delivery, recovery and release.");
    }
}
