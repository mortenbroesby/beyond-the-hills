using System;
using Hills;

static class InnGroundChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }

    internal static void Run()
    {
        for(int seed=1;seed<=32;seed++)
        {
            var meadow=Town.NewJourney(seed);
            for(int i=0;i<meadow.LeadCount;i++)
            {
                var clue=meadow.Lead(i);
                int dx=clue.X+4;
                if(dx*dx+clue.Z*clue.Z>400)
                    Check(!meadow.Known(clue.X,clue.Z),"Leave undiscovered finds off the inn trail");
            }
        }
        var t=Town.NewJourney(17);
        int x=t.InnX,z=t.InnZ;
        Check(x*x+(z-1)*(z-1)>=32*32 && !t.Known(x,z-9),"Leave more space between arrival and the Lantern Inn");
        Check(t.Known(x,z) && t.Known(x,z+1) && t.LevelYard(x,z) && t.ValidInnGround() &&
            t.Sites.Count==0 && t.Workers.Count==1,"Find the independent inn on arrival");
        Check(t.TravelTime(0,1,x,z)<0 && t.MoveTo(x,z)!="" && t.MoveTo(x,z+1)=="",
            "The door is reachable and the house is solid");
        t.Tick(12);
        Check(t.HasTarget && !t.RunningPace(t.Workers[t.Player]),"Still walking when a run would have finished");
        for(int i=0;i<260 && t.HasTarget;i++) t.Tick(.05f);
        Check(t.Workers[t.Player].X==x && t.Workers[t.Player].Z==z+1 &&
            !t.PitchCamp(x,z) && !t.LightFire(x,z) && !t.GardenGround(x,z+1) &&
            !t.CanRoad(x,z) && t.CanRoad(x,z+1),"Keep the inn and doorway clear for visitors");

        var v=CommunityChecks.Arrived();
        Check(v.SettleHere(false),"Found nearby");
        v.Tick(20);
        Check(v.HallReady && v.ValidInnGround() && v.Sites.Count==1 && !v.CanPlace(Kind.Farm,x,z+1) &&
            v.CanPlace(Kind.Farm,x,z+2),"Protect the last yard row but allow the next parcel");
        Check(v.Place(Kind.Farm,x,z+2) && v.TravelTime(v.HomeX,v.HomeZ,x,z+1)>0 &&
            v.ValidInnGround(),"A neighbouring farm leaves a way to the door");
        v.Plots.Add(new Plot { Kind=PlotKind.Flowers,GX=Town.Fine(x),GZ=Town.Fine(z+1) });
        Check(!v.ValidInnGround(),"Reject a checkpoint with a planted doorway");
        v.Plots.Clear();
        v.Sites.Add(new Site { Kind=Kind.Farm,X=x,Z=z });
        Check(!v.ValidInnGround(),"Reject a checkpoint with a building over the inn");

        var ordinary=Town.NewValley(17,Valley.Meadow,Difficulty.Easy);
        Array.Fill(ordinary.Discovered,-1);
        ordinary.Trees.Clear();
        Check(ordinary.ValidInnGround() && ordinary.TravelTime(0,1,x,z)>0 &&
            ordinary.BuildRoad(x,z,x,z+1),"Keep ordinary paths and roads unrestricted");
        t.Roads=ordinary.Roads;
        Check(!t.ValidRoads(),"Reject a checkpoint road through the inn");
    }
}
