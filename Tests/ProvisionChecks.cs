using Hills;
using System;
using System.Linq;

static class ProvisionChecks
{
    static void Check(bool ok,string message)
    {
        if(!ok) throw new Exception("Daily work: "+message);
    }

    internal static void Run()
    {
        foreach(var mode in new[]{Difficulty.Normal,Difficulty.Easy})
        foreach(bool mayor in new[]{false,true})
        {
            var t=Town.InhabitedVillage(9,mode,mayor);
            var team=t.Workers.Take(t.Adults).ToList();
            Check(team.All(w=>w.Task!=Work.Visit),"established residents already moved in");
            t.Tick(4);
            Check(team.Any(w=>w.Task==Work.KitchenHarvest) && team.Any(w=>w.Task==Work.WildBerries) &&
                team.Any(w=>w.Task==Work.Fishing) && t.ActiveBuilders>0,"parallel jobs");
            Check(t.Roots+t.Berries+t.Fish==0 && SettlementCheckpoint.Accepts(t,true),"in transit");
            var lost=BreadRouteChecks.Copy(t);
            foreach(var p in lost.Plots) p.Communal=false;
            lost.Tick(20);
            Check(lost.Roots==0 && lost.Plots.Count==t.Plots.Count,"leave private beds intact");
            var resumed=BreadRouteChecks.Copy(t);
            t.Tick(30);
            resumed.Tick(30);
            Check(t.Roots>0 && t.Berries>0 && t.Fish>0 && t.Roots==resumed.Roots &&
                t.Berries==resumed.Berries && t.Fish==resumed.Fish,"deliver on both timelines");
        }
        foreach(var mode in new[]{Difficulty.Normal,Difficulty.Easy})
        {
            var camp=Town.NewJourney(9,mode);
            Check(camp.OrderVillage(-5,0,0),"order a hall");
            camp.Tick(9,busy:true);
            Check(camp.FoundedVillage && camp.Fish+camp.Berries==0,"build before deliveries");
            for(int i=0;i<800 && !camp.HallReady;i++) camp.Tick(.05f,busy:true);
            Check(camp.HallReady,"finish the hall before measuring provisioning");
            camp.Tick(28,busy:true);
            Check(camp.Fish>0 && camp.Berries>0 && !camp.HelpingVillage,"provision independently of Runa");
        }

        var reserved=Town.NewVillage(9,Difficulty.Normal);
        Check(reserved.AssignBuilder(1,0) && reserved.AssignBuilder(2,1),"name both builders");
        Check(reserved.TakeControl(reserved.Player),"keep Runa occupied");
        reserved.Tick(30,busy:true);
        Check(reserved.Berries+reserved.Fish==0,"leave dedicated crew available");

        var village=Town.InhabitedVillage(9,Difficulty.Normal);
        village.DayTick=Town.NightTick-1;
        int departures=0,waking=0;
        for(int i=0;i<1201;i++)
        {
            var resting=village.Workers.Count(w=>w.Task is Work.Rest or Work.Sleeping);
            village.Tick(.05f);
            int delta=village.Workers.Count(w=>w.Task is Work.Rest or Work.Sleeping)-resting;
            Check(Math.Abs(delta)<=1,"one household departure per tick");
            if(delta>0) departures++;
            if(delta<0) waking++;
            if(village.DayTick==20) Check(SettlementCheckpoint.Accepts(village,true),"restore during wake-up");
        }
        Check(departures>=3 && departures==waking,"stagger both ends of sleep");
        Console.WriteLine("Passed shared food work and staggered household trips.");
    }
}
