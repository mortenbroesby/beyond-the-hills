using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using Hills;

// Read one validated case per line. Only the simulation owns time and production.
record Order(int Day,bool Mayor);
record Experiment(string Opening,string Activity,string Map,string Difficulty,int Seed,int Days,bool Mayor,int? Bread,Order[] Orders);

static class Program
{
    static readonly JsonSerializerOptions Fields=new() { IncludeFields=true, IgnoreReadOnlyProperties=true };
    static readonly JsonSerializerOptions Json=new()
    {
        PropertyNamingPolicy=JsonNamingPolicy.CamelCase,
        Converters={new JsonStringEnumConverter(allowIntegerValues:false)}
    };

    static void Run(Experiment input)
    {
        if(!Enum.TryParse<Valley>(input.Map,out var map) || !Enum.IsDefined(map))
            throw new ArgumentException($"Unknown map {input.Map}");
        if(!Enum.TryParse<Difficulty>(input.Difficulty,out var mode) || !Enum.IsDefined(mode))
            throw new ArgumentException($"Unknown difficulty {input.Difficulty}");
        var t=input.Opening switch
        {
            "village" => Town.InhabitedVillage(input.Seed,mode),
            "runa" => Town.NewJourney(input.Seed,mode),
            "fixtureVillage" or "fixtureRuna" => Town.NewValley(input.Seed,map,mode),
            _ => throw new ArgumentException("Unknown opening")
        };
        if(input.Opening=="fixtureVillage")
        {
            t.DayTick=Town.DaySeconds*20/4;
            t.ReleaseControl();
        }
        if(input.Opening!="runa" && !t.SetPlanning(input.Mayor))
            throw new InvalidOperationException("Cannot set initial mayor");
        if(input.Opening=="village" && input.Activity!="watch" && !t.TakeControl(t.Player))
            throw new InvalidOperationException("Cannot guide Runa");
        if(input.Bread is int stock)
        {
            if(stock>t.Available(Good.Bread)+t.SpaceFor(Good.Bread))
                throw new InvalidOperationException("Starting bread exceeds storage");
            t.SetStock(Good.Bread,stock);
            t.OpenDay();
        }

        for(int day=1;day<=input.Days;day++)
        {
            foreach(var order in input.Orders)
                if(order.Day==day && !t.SetPlanning(order.Mayor))
                    throw new InvalidOperationException($"Cannot change mayor on day {day}");

            var season=t.CurrentSeason;
            var planning=t.Planning;
            int residents=t.Villagers,startTick=t.DayTick,diners=-1,helpSamples=0;
            bool guiding=t.GuidingHero;
            var jobs=new Dictionary<Work,int>();
            object beforeSupper=null;
            for(int seconds=t.DayTick/20;seconds<Town.DaySeconds;seconds+=10)
            {
                if(t.HelpingVillage) helpSamples++;
                float steer=input.Activity=="walk" ? (seconds%20==0 ? 1 : -1) : 0;
                void Advance(float duration) => t.Tick(duration,steer,busy:input.Activity=="busy");
                foreach(var worker in t.Workers)
                    if(!worker.Adventurer) jobs[worker.Task]=jobs.GetValueOrDefault(worker.Task)+1;
                int until=Town.SupperTick-1-t.DayTick;
                if(until>0 && until<=200)
                {
                    Advance(until/20f);
                    if(t.DayTick!=Town.SupperTick-1) throw new InvalidOperationException("Missed supper observation");
                    diners=t.Villagers;
                    beforeSupper=new {
                        tick=t.DayTick, t.PackedSupper, t.Today.Baked, bread=t.Available(Good.Bread),
                        flour=t.Available(Good.Flour), carriedBread=t.Carried(Good.Bread),
                        bakeries=t.Sites.Count(s=>s.Kind==Kind.Bakery && s.Complete)
                    };
                    Advance((200-until)/20f);
                }
                else Advance(10);
            }
            if(t.Day!=day+1 || t.DayTick!=0 || t.Yesterday.Diners!=diners || beforeSupper==null)
                throw new InvalidOperationException($"Unexpected day boundary after day {day}");

            // The first step of the new day has already run. Yesterday holds the completed ledger.
            var ledger=t.Yesterday;
            var row=new {
                day, startTick, guiding, helpSamples, season, planning, residents, beforeSupper, ledger.Diners, ledger.Fed, ledger.Baked,
                ovenTicks=Enum.GetValues<SiteActivity>().Take(WorkplaceShift.FoodSlots).ToDictionary(o=>o,ledger.Ticks),
                jobSamples=jobs,
                dawn=new {
                    t.Villagers, t.Beds, t.GrainSeeds, fullSuppers=t.Villagers==0 ? (int?)null : t.FullSuppers(),
                    departure=t.DepartureDay==t.Day ? t.LastDeparture : null,
                    stock=Enum.GetValues<Good>().Where(g=>g!=Good.None).ToDictionary(g=>g,t.Available),
                    buildings=t.Sites.Where(s=>s.Complete).GroupBy(s=>s.Kind).ToDictionary(g=>g.Key,g=>g.Count()),
                    pending=t.Sites.Where(s=>!s.Complete).Select(s=>new {s.Kind,s.Status}),
                    state=Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(t,Fields)))
                }
            };
            Console.WriteLine(JsonSerializer.Serialize(row,Json));
        }
    }

    static int Main()
    {
        try
        {
            while(Console.ReadLine() is string line)
                Run(JsonSerializer.Deserialize<Experiment>(line,Json));
            return 0;
        }
        catch(Exception ex)
        {
            Console.Error.WriteLine(ex.Message);
            return 1;
        }
    }
}
