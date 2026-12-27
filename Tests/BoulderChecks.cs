using System;
using Hills;
using System.Linq;

static class BoulderChecks
{
    static void Check(bool ok,string why)
    {
        if(!ok) throw new Exception(why);
    }

    public static void Run()
    {
        foreach(var t in new[]{Town.NewJourney(),Town.NewVillage(7,Difficulty.Normal,appointMayor:true),Town.NewValley(mode:Difficulty.Easy)})
        {
            if(!t.GuidingHero) t.TakeControl(t.Player);
            var w=t.Workers[t.Player];
            Check(w.HasFlintPick && w.Gear!=Gear.Pickaxe && w.Count(Good.Stone)==0,"Starter flint");
            int count=0,x=0,z=0;
            for(int i=-10;i<10;i++)
            for(int j=-10;j<10;j++)
                if(t.BoulderAt(i,j)) { count++; x=i; z=j; }
            Check(count>=1 && count<=3,$"Boulder count {count}");
            string Break() => t.Tend(Town.Fine(x),Town.Fine(z),PlotKind.Break,true);
            Check(Break()=="","Approach");
            for(int i=0;i<500 && t.ChopTicks<12;i++) t.Tick(.05f);
            Check(t.ChopTicks==12 && t.ValidOpening() && t.ValidBoulders(),"Partial work");
            t.Tick(.05f,1,0);
            Check(t.ChopTicks==0 && t.BoulderAt(x,z) && w.Count(Good.Stone)==0,"Interrupt");
            Check(Break()=="","Restart");
            t.Tick(6);
            Check(!t.BoulderAt(x,z) && w.Count(Good.Stone)==2 && Break()!="" && t.ValidBoulders(),"Finite yield");
            if(t.SoloJourney) continue;
            t.MoveTo(t.HomeX,t.HomeZ);
            for(int i=0;i<200 && !t.AtHall;i++) t.Tick(.05f);
            int before=t.Available(Good.Stone);
            Check(t.Transfer(Good.Stone,false,true) && t.Available(Good.Stone)==before+2,"Deliver");
        }
        var journey=Town.NewJourney(9);
        Check(journey.BreakNearbyBoulder()=="","Find stone from the trail");
        journey.Tick(10);
        Check(journey.OrderVillage(-5,0,0),"Choose a site with personal stone");
        journey.Tick(5);
        var founded=BreadRouteChecks.Copy(journey);
        Check(founded.FoundedVillage && founded.ValidBoulders() && !founded.BoulderAt(-3,2) &&
            founded.Workers[founded.Player].Count(Good.Stone)==2 && founded.Available(Good.Stone)==Town.PartyStone,
            "Keep depletion and personal stone separate through founding");
        founded.BrokenBoulders.Add(founded.BrokenBoulders[0]);
        Check(!founded.ValidBoulders(),"Reject duplicate claims");
        var remote=Town.NewJourney();
        Check(!remote.BoulderAt(-43,2),"Keep unknown deposits hidden");
        remote.MoveTo(-43,2);
        remote.Tick(40);
        Check(remote.BoulderAt(-43,2),"Discover further outcrops");
        var occupied=Town.NewVillage(9,Difficulty.Normal,appointMayor:true);
        var hut=new Site { Kind=Kind.Forager,X=-8,Z=2,Complete=true };
        occupied.RegisterSite(hut);
        Check(occupied.BoulderAt(-3,2),"Clear rock");
        hut.Patches.Add(new BerryPatch { X=-3,Z=2 });
        Check(!occupied.BoulderAt(-3,2),"Keep berry patches clear");
        Array.Fill(remote.Discovered,-1);
        for(int x=-59;x<=59;x+=118)
        {
            var nearby=remote.BouldersNear(x,0,19).ToHashSet();
            for(int i=x-19;i<=x+19;i++)
            for(int j=-19;j<=19;j++)
                Check(nearby.Contains((i,j))==remote.BoulderAt(i,j),"Missing rock at view edge");
        }
        var full=Town.NewJourney();
        var hero=full.Workers[0];
        hero.Add(Good.Stone,hero.Room(Good.Stone)-1);
        Check(full.Tend(Town.Fine(-3),Town.Fine(2),PlotKind.Break,true)=="Pack full" &&
            !full.HasTarget && full.BoulderAt(-3,2),"One space left");
        Console.WriteLine("Boulders passed");
    }
}
