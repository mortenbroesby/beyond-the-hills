using System;
using Hills;

static class MillGroundChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }

    internal static void Run()
    {
        var t=Town.NewJourney(17);
        int x=t.MillX,z=t.MillZ,px=t.PartX,pz=t.PartZ;
        Check(Math.Abs(z)>=13 && t.LevelYard(x,z) && t.Known(x,z+1) && Math.Abs(pz-z)>=5,
            "Give the mill a separate reach of bank away from arrival and the hub");
        Check(t.FrontierBank==1 && t.Known(x,z) && t.Known(px,pz) && t.Bank(px+1,pz) &&
            t.ValidMillGround() && t.Sites.Count==0,"A real west-bank mill and a visible shore, independent of Runa");
        Check(t.MoveTo(x,z)!="" && t.TravelTime(0,1,x,z)<0 && t.MoveTo(x,z+1)=="","Walk to the mill door only");
        t.Tick(10);
        Check(t.AtMill && !t.LightFire(x,z) && !t.PitchCamp(x,z) && !t.CanRoad(x,z) &&
            !t.GardenGround(x,z+1),"Leave the mill yard clear");
        Check(t.MoveTo(px,pz)=="","Find a route around the mill to the shore");
        t.Tick(10);
        Check(t.AtHub && !t.PartRecovered && !t.CanRoad(px-1,pz) && !t.GardenGround(px-1,pz),
            "Walking leaves the part and its inland approach intact");

        var v=CommunityChecks.Arrived();
        Check(v.SettleHere(false),"Found nearby");
        v.Tick(15);
        Check(v.HallReady && !v.CanPlace(Kind.Farm,x,z) && v.BridgeSiteIssue(z)!=null &&
            v.BridgeSiteIssue(pz)!=null && v.TravelTime(v.HomeX,v.HomeZ,x,z+1)>0 &&
            v.TravelTime(x,z+1,px,pz)>0,"The new hall preserves access and respects both destinations");
        v.Bridges.Add(z);
        Check(!v.ValidMillGround() && !v.ValidBridges(),"Reject a saved bridge across the wheel");
        v.Bridges.Remove(z);
        v.Sites.Add(new Site { Kind=Kind.Farm,X=x,Z=z });
        Check(!v.ValidMillGround(),"Reject a saved building on the mill");
        v.Sites.RemoveAt(v.Sites.Count-1);
        var hut=new Site { Kind=Kind.Forager,X=x-3,Z=z };
        v.Sites.Add(hut);
        Check(v.ValidMillGround(),"A neighbouring hut is fine");
        hut.Patches.Add(new BerryPatch { X=x,Z=z+1 });
        Check(!v.ValidMillGround(),"Reject a saved berry patch at the mill door");
        v.Sites.Remove(hut);
        v.Plots.Add(new Plot { Kind=PlotKind.Flowers,GX=Town.Fine(px-1),GZ=Town.Fine(pz) });
        Check(!v.ValidMillGround(),"Reject planting over the outstanding part's approach");
        v.Mill=MillStage.Hub;
        Check(v.ValidMillGround() && v.BridgeSiteIssue(pz)==null && v.BridgeSiteIssue(z)!=null,
            "Recovering the part releases only its bank");

        var ordinary=Town.NewValley(17,Valley.Meadow,Difficulty.Easy);
        // Beyond the ordinary start’s 13-tile sight line, check the bank after discovery.
        Array.Fill(ordinary.Discovered,-1);
        Check(ordinary.ValidMillGround() && ordinary.TravelTime(0,1,x,z)>0 &&
            ordinary.CanPlace(Kind.Farm,x,z) && ordinary.BridgeSiteIssue(z)==null,
            "The same bank remains available for an ordinary village");
    }
}
