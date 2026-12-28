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
            Check(ridge.Rise(x,z)==3 && ridge.Rise(x,z+1)==1 &&
                ridge.TravelTime(x-1,z,x-2,z)>1 && ridge.TravelTime(x-1,z,x-2,z)<30,"accessible detour");
            Check(!ridge.BuildRoad(x-1,z,x-2,z) && ridge.SeamAt(x,z)==t.SeamAt(x,z),"no road up cliff or minted quarry");
            Check(!ridge.Shape(Town.Brush(x,z+1,0),Grade.Fill,3),"do not seal the ramp");
            Check(ridge.Shape(centre,Grade.Lower,3) && ridge.FillHeight(centre)==3 &&
                ridge.Shape(centre,Grade.Fill,3) && ridge.Rise(x,z)==3 &&
                SettlementCheckpoint.Accepts(BreadRouteChecks.Copy(ridge),true),"fill and reload");
            float walk=t.TravelTime(x-1,z,x,z);
            Check(t.GradeIssue(centre,Grade.Raise,0,out int moved)=="" && moved==1 &&
                t.Rise(x,z)==0 && t.Earth.Count==0,"preview");
            Check(t.Shape(centre,Grade.Raise,0) && t.Rise(x,z)==1 && neighbour.Rise(x,z)==0 &&
                t.TravelTime(x-1,z,x,z)>walk && !t.CanPlace(Kind.Cottage,x,z),"grade and route cost");
            Check(t.Shape(centre,Grade.Raise,0) && !t.Shape(centre,Grade.Raise,0) &&
                t.Shape(centre,Grade.Lower,0),"slope limit");
            t=BreadRouteChecks.Copy(t);
            Check(t.Rise(x,z)==1 && SettlementCheckpoint.Accepts(t,true),"reload");
            var bad=BreadRouteChecks.Copy(t);
            bad.Earth.Add(bad.Earth[0]);
            Check(!SettlementCheckpoint.Accepts(bad,true),"duplicate");
            Check(t.CanLevelSite(x,z,Kind.Cottage,0) && t.Shape(Town.Yard(x,z,Kind.Cottage),Grade.Level,1) &&
                t.LevelYard(x,z,Kind.Cottage) && t.CanPlace(Kind.Cottage,x,z),"level footprint");
            Check(t.Place(Kind.Cottage,x,z) && !t.Shape(centre,Grade.Lower,1) &&
                SettlementCheckpoint.Accepts(t,true),"place and protect");
            Console.WriteLine($"Passed {mode} graded construction at {x},{z}");
        }
    }

    static (int x,int z) Site(Town t)
    {
        for(int z=3;z<13;z++)
        for(int x=-5;x<4;x++)
            if(t.CanPlace(Kind.Cottage,x,z) && t.Rise(x,z)==0 && t.GradeIssue(Town.Brush(x,z,1),Grade.Raise,0,out _)=="")
                return (x,z);
        throw new Exception("No site");
    }
}
