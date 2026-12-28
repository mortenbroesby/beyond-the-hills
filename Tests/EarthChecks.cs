using System;
using Hills;

static class EarthChecks
{
    static void Check(bool valid,string reason)
    {
        if(!valid) throw new Exception("Earthworks: "+reason);
    }

    public static void Run()
    {
        foreach(var mode in new[]{Difficulty.Normal,Difficulty.Easy})
        {
            var t=Town.InhabitedVillage(9,mode,false);
            var neighbour=Town.InhabitedVillage(9,mode,true);
            Check(t.CanGrade && !neighbour.CanGrade,"planning authority");
            Check(!t.Shape(Town.Brush(t.HallX,t.HallZ,0),Grade.Raise,0) &&
                !t.Shape(Town.Brush(t.RiverX(0),0,0),Grade.Raise,0) &&
                !t.Shape(Town.Brush(Town.HillX,Town.HillZ,1),Grade.Raise,0),"protected land");
            var terrace=BreadRouteChecks.Copy(t);
            var (tx,tz)=Site(terrace,2);
            Check(terrace.Shape(Town.Brush(tx,tz,2),Grade.Raise,0) &&
                terrace.Shape(Town.Brush(tx,tz,1),Grade.Raise,1) &&
                terrace.Place(Kind.Cottage,tx,tz),"build on two broad levels");
            var gate=terrace.Sites[terrace.Sites.Count-1];
            Check(terrace.TravelTime(terrace.Sites[0].GateX,terrace.Sites[0].GateZ,gate.GateX,gate.GateZ)>0 &&
                SettlementCheckpoint.Accepts(BreadRouteChecks.Copy(terrace),true),"terraced home access and reload");
            Console.WriteLine($"Terraced cottage {tx},{tz}");
            var p=Site(t);
            int x=p.x,z=p.z;
            var centre=Town.Brush(x,z,0);
            Check(t.Shape(centre,Grade.Lower,0) && t.Rise(x,z)==-1 && t.FillHeight(centre)==0 &&
                t.Shape(centre,Grade.Fill,0) && t.Earth.Count==0,"dig and refill original valley floor");
            var ridge=BreadRouteChecks.Copy(t);
            var shelf=Town.Brush(x,z,1);
            var walking=BreadRouteChecks.Copy(t);
            Check(walking.TakeControl(walking.Player),"start walk");
            var walker=walking.Workers[walking.Player];
            walker.X=x-2;
            walker.Z=z;
            Check(walking.MoveTo(x-1,z)=="","walk across planned face");
            for(int i=0;i<20 && walker.X<=x-1.5f;i++) walking.Tick(.05f,busy:true);
            Check(walker.X>x-1.5f && walker.X<x-1 && walker.Steps>0,"second half of step");
            Check(!walking.Shape(shelf,Grade.Ledge,0),"protect late step");
            walking.Tick(1,busy:true);
            Check(walker.Steps==0 && walking.Shape(shelf,Grade.Ledge,0),"release on arrival");
            string reason=ridge.GradeIssue(shelf,Grade.Ledge,0,out _);
            Check(reason=="" && ridge.Shape(shelf,Grade.Ledge,0),"ledge "+reason);
            Check(ridge.Rise(x,z)==2 && ridge.Rise(x,z+1)==1 &&
                ridge.TravelTime(x-1,z,x-2,z)>1 && ridge.TravelTime(x-1,z,x-2,z)<30,"accessible detour");
            Check(ridge.TravelTime(x,z+2,x,z+1)>0 && ridge.TravelTime(x,z+1,x,z)>0,
                "two half steps reach the shelf");
            Check(!ridge.SlopeOptions(x,z+1,Kind.Cottage,0).support &&
                !ridge.OrderBuilding(Kind.Cottage,x,z+1,0,new(),true),"reject full drop at the door");
            Check(!ridge.BuildRoad(x-1,z,x-2,z) && ridge.SeamAt(x,z)==t.SeamAt(x,z),"no road up cliff or minted quarry");
            Check(!ridge.Shape(Town.Brush(x,z+1,0),Grade.Fill,2),"do not seal the ramp");
            Check(ridge.Shape(centre,Grade.Lower,2) && ridge.FillHeight(centre)==2 &&
                ridge.Shape(centre,Grade.Fill,2) && ridge.Rise(x,z)==2 &&
                SettlementCheckpoint.Accepts(BreadRouteChecks.Copy(ridge),true),"fill and reload");
            float walk=t.TravelTime(x-1,z,x,z);
            Check(t.GradeIssue(centre,Grade.Raise,0,out int moved)=="" && moved==1 &&
                t.Rise(x,z)==0 && t.Earth.Count==0,"preview");
            Check(t.Shape(centre,Grade.Raise,0) && t.Rise(x,z)==1 && neighbour.Rise(x,z)==0 &&
                t.TravelTime(x-1,z,x,z)>walk && !t.CanPlace(Kind.Cottage,x,z),"grade and route cost");
            Check(!t.Shape(centre,Grade.Raise,1) && t.Rise(x,z)==1,"no isolated second level");
            t=BreadRouteChecks.Copy(t);
            Check(t.Rise(x,z)==1 && SettlementCheckpoint.Accepts(t,true),"reload");
            var bad=BreadRouteChecks.Copy(t);
            bad.Earth.Add(bad.Earth[0]);
            Check(!SettlementCheckpoint.Accepts(bad,true),"duplicate");
            var options=t.SlopeOptions(x,z,Kind.Cottage,0);
            Check(options==(true,true,0,1) && !t.Place(Kind.Cottage,x,z),"two slope previews, explicit consent");
            var cut=BreadRouteChecks.Copy(t);
            Check(cut.Shape(Town.Yard(x,z,Kind.Cottage),Grade.Level,options.low) &&
                cut.Earth.Count==0 && cut.CanPlace(Kind.Cottage,x,z),"excavate to low side");
            for(int facing=0;facing<4;facing++)
            {
                var raised=BreadRouteChecks.Copy(t);
                Check(raised.SlopeOptions(x,z,Kind.Cottage,facing).support,"rotated supports "+facing);
                Check(raised.OrderBuilding(Kind.Cottage,x,z,facing,new(){new BrushCell(x,z)},true),"order raised cottage");
                int index=raised.Sites.Count-1;
                var home=raised.Sites[index];
                Check(home.Clearing && home.Foundation && raised.Rise(x,z)==1 &&
                    raised.TravelTime(raised.HomeX,raised.HomeZ,home.GateX,home.GateZ)>=0 &&
                    SettlementCheckpoint.Accepts(BreadRouteChecks.Copy(raised),true),"raised order and gate survive");
                home.Foundation=false;
                Check(!SettlementCheckpoint.Accepts(BreadRouteChecks.Copy(raised),true),"reject missing support");
                home.Foundation=true;
                raised.Cancel(index);
                Check(raised.Earth.Count==1 && raised.Rise(x,z)==1 && raised.Sites.Count==index,"remove without grading");
            }
            Check(!cut.OrderBuilding(Kind.Cottage,x,z,0,new(),true),"reject stale foundation after cutting");
            Check(t.Shape(Town.Yard(x,z,Kind.Cottage),Grade.Level,1) &&
                t.LevelYard(x,z,Kind.Cottage) && t.CanPlace(Kind.Cottage,x,z),"level footprint");
            Check(t.Place(Kind.Cottage,x,z) && !t.Shape(centre,Grade.Lower,1) &&
                SettlementCheckpoint.Accepts(t,true),"place and protect");
            Console.WriteLine($"Passed {mode} graded construction at {x},{z}");
        }
    }

    static (int x,int z) Site(Town t,int radius=1)
    {
        for(int z=3;z<13;z++)
        for(int x=-5;x<4;x++)
            if(t.CanPlace(Kind.Cottage,x,z) && t.Rise(x,z)==0 && t.GradeIssue(Town.Brush(x,z,radius),Grade.Raise,0,out _)=="")
                return (x,z);
        throw new Exception("No site");
    }
}
