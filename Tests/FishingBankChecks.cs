using System;
using System.Linq;
using Hills;

static class FishingBankChecks
{
    static void Check(bool ok,string message)
    {
        if(!ok) throw new Exception(message);
    }

    static int Survey(Valley map,int x,int z,bool sea)
    {
        var t=Town.FishingValley(map);
        Check(t.ValidBridges() && t.ValidEconomy() && t.ValidStudy() && t.ValidHomes() &&
            t.CanPlace(Kind.Fishery,x,z),"Legal site "+map);
        var plan=t.FishingTrip(x,z,0);
        Check(plan.Sea==sea && plan.WalkTicks>0,"Bank type "+map);
        for(int facing=3;facing>=0;facing--)
        {
            if(!t.CanPlace(Kind.Fishery,x,z,facing)) continue;
            var preview=t.FishingTrip(x,z,facing);
            Check(t.Place(Kind.Fishery,x,z,facing),"Place after preview");
            float walk=t.TravelTime(0,1,preview.X,preview.Z)+t.TravelTime(preview.X,preview.Z,0,1);
            Check(Math.Abs(walk*20-preview.WalkTicks)<.01,"Both legs with proposed walls");
            if(facing!=0) t.Sites.RemoveAt(t.Sites.Count-1);
        }
        Check(t.Sites.Count==2 && t.ValidBridges(),"Build for supper");
        int first=0,second=0,early=0;
        bool sent=false;
        for(int tick=1;t.DayTick<Town.SupperTick;tick++)
        {
            t.Tick(.05f);
            if(!sent && t.Workers.FirstOrDefault(p=>p.Task==Work.Fishing) is Worker w)
            {
                Check(w.PickupX==plan.X && w.PickupZ==plan.Z,"Preview matches the actual cast");
                sent=true;
            }
            if(first==0 && t.Fish>0) first=tick;
            if(second==0 && t.Fish>=2) second=tick;
            if(tick==1200) early=t.Fish;
        }
        int caught=t.Today.Fresh.Made;
        Check(sent && first>0 && caught==t.Fish+t.Today.Fresh.Used &&
            t.LastSupper==Math.Min(8,6+caught),"One portion per delivery");
        Console.WriteLine($"{map} {(sea?"sea":"river")} at {x},{z} shore {plan.X},{plan.Z} walk {plan.WalkTicks} ticks first {first} second {second} at 60s {early} got {caught} fed {t.LastSupper}");
        return caught;
    }

    public static void Run()
    {
        Survey(Valley.Meadow,3,0,false);
        Survey(Valley.Pine,-3,-1,false);
        int crown=Survey(Valley.Crown,1,-3,false);
        int coast=Survey(Valley.Crown,12,-13,true);
        int inlet=Survey(Valley.Inlet,3,0,false);
        int beach=Survey(Valley.Inlet,0,-18,true);
        Check(crown>=2 && coast==1 && inlet>beach && beach>=2,"Matched supper outcomes");
        var hidden=Town.FishingValley();
        Array.Clear(hidden.Discovered);
        Check(hidden.FishingTrip(12,-13,0).WalkTicks<0 && !hidden.CanPlace(Kind.Fishery,12,-13),
            "No route through unknown banks");
        Console.WriteLine("Passed bank selection, paired trips, delivery and supper.");
    }
}
