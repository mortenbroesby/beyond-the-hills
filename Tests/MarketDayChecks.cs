using System;
using System.Linq;
using System.Text.Json;
using Hills;
using static Hills.MarketDayTrial;

static class MarketDayChecks
{
    public static void Run()
    {
        var options=new JsonSerializerOptions {IncludeFields=true,IgnoreReadOnlyProperties=true};
        string dawn=JsonSerializer.Serialize(Morning(),options);
        foreach(bool active in new[]{false,true})
        {
            var t=JsonSerializer.Deserialize<Town>(dawn,options);
            Require(SettlementCheckpoint.Accepts(t,true),"morning checkpoint");
            var day=new MarketDayTrial(t);
            var farm=Farm(t);
            var runa=t.Workers[t.Player];
            int timber=t.Available(Good.Log),boards=t.Available(Good.Plank);
            void Until(int tick,bool stopOnArrival=false)
            {
                while(t.Day==3 && t.DayTick<tick && (!stopOnArrival || t.HasTarget))
                {
                    t.Tick(.05f);
                    day.Observe();
                }
                Require(t.Day==3 && (!stopOnArrival || !t.HasTarget),"walk deadline");
            }
            Until(Dawn+100);
            Require(day.Sheaf && day.Harvester.Task==Work.CarrySheaf,"morning harvest");
            Until(Leave);
            day.CheckHarvest();
            if(active)
            {
                Require(t.TakeControl(t.Player) && t.MoveTo(t.LandingX(Town.LowerWharf),Town.LowerWharf)=="","leave");
                Until(1250,true);
                Require(t.RepairLanding(Town.LowerWharf) && runa.Count(Good.Log)==1,"one log repair");
                Require(t.MoveTo(t.SquareX,t.SquareZ+1)=="","market walk");
                Until(Invite,true);
                Require(t.Barter(t.Day,0) && !t.Barter(t.Day,0),"market "+t.BarterIssue(0));
                Require(t.Available(Good.Log)==timber && t.Available(Good.Plank)==boards,"public stores untouched");
                t.ReleaseControl();
                int x=farm.GateX,z=farm.GateZ;
                var plan=t.PlanRoad(x,z,RoadEnd,z);
                Require(plan.Issue==null && plan.Cells.Count==5 && !t.Road(x,z),"preview");
                Require(t.BuildRoad(x,z,RoadEnd,z) && t.TravelTime(x,z,RoadEnd,z)==plan.TripSeconds,"confirm road");
            }
            Until(Invite);
            if(active) Require(t.WelcomeVisitor(false),"welcome");
            Until(1840);
            Require(day.MovedIn==active,"guest reached cottage");
            Until(Evening);
            Console.WriteLine("Evening "+string.Join(", ",day.Residents.Select(w=>w.Name+" "+w.Task)));
            Until(2880);
            Require(day.Together,"evening outing");
            Until(Night);
            day.CheckNight(active);
            var copy=BreadRouteChecks.Copy(t);
            Require(SettlementCheckpoint.Accepts(copy,true),"night checkpoint");
            day.CheckRecovery(copy);
            Console.WriteLine($"Market active={active} {day.Harvester.Name} harvested, {copy.LastSupper} fed, "+
                string.Join(", ",copy.Workers.Take(copy.Adults).Select(w=>w.Name+" "+w.Meals.Latest+" "+w.Task)));
        }
    }
}
