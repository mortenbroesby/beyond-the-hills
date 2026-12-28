using System;
using Hills;

static class FirstSupperChecks
{
    static void Check(bool ok,string message)
    {
        if(!ok) throw new Exception(message);
    }

    public static void Run()
    {
        var t=Town.NewValley(7,Valley.Meadow,Difficulty.Hard);
        t.TakeCharge();
        void Expect(Kind kind,int index=-1)
        {
            var step=t.BreadStep();
            Check(step.Kind==kind && step.Index==index,$"Expected {kind} {index}, got {step}");
        }
        Expect(Kind.Hall,0);
        Check(t.Sites[0].Suspended && t.Available(Good.Plank)==5,"Read-only camp");
        Check(t.FoundHall(),"Order hall");
        Expect(Kind.Hall,0);
        t.Tick(35);
        Check(t.HallReady,"Built hall");
        Expect(Kind.Woodcutter);
        t.Sites.Add(new Site {Kind=Kind.Woodcutter});
        Expect(Kind.Woodcutter,1);
        t.Sites[1].Complete=true;
        Expect(Kind.Sawmill);
        t.Sites.Add(new Site {Kind=Kind.Sawmill,Complete=true});
        Expect(Kind.Farm);
        t.Sites.Add(new Site {Kind=Kind.Farm,Suspended=true,Complete=true});
        Expect(Kind.Farm,3);
        t.Sites[3].Suspended=false;
        Expect(Kind.Windmill);
        t.Sites.Add(new Site {Kind=Kind.Windmill});
        Expect(Kind.Windmill,4);
        t.SetStock(Good.Flour,1);
        t.SetStock(Good.Stone,4);
        Expect(Kind.Bakery);
        t.SetStock(Good.Stone,2);
        Expect(Kind.Quarry);
        t.SetStock(Good.Stone,4);
        Expect(Kind.Bakery);
        t.Sites.Add(new Site {Kind=Kind.Bakery,Complete=true,Suspended=true});
        Expect(Kind.Bakery,5);
        t.Sites.Add(new Site {Kind=Kind.Bakery,Complete=true});
        Expect(Kind.Bakery,6);
        t.SetStock(Good.Flour,0);
        t.SetStock(Good.Grain,1);
        Expect(Kind.Windmill,4);
        t.Sites[6].Stores[(int)Good.Flour]=1;
        Expect(Kind.Bakery,6);
        foreach(var map in Enum.GetValues<Valley>())
        {
            var control=Town.NewValley(7,map,Difficulty.Hard);
            var helped=Town.NewValley(7,map,Difficulty.Hard);
            control.TakeCharge();
            helped.TakeCharge();
            control.DayTick=helped.DayTick=1200;
            Check(helped.TakeControl(helped.Adventurer),"Handoff");
            int expected=0;
            while(helped.DayTick<Town.SupperTick)
            {
                if(helped.Workers[helped.Adventurer].Task==Work.Manual && helped.CoveredAtNextSupper()<helped.Villagers)
                    Check(helped.FishFromShore(),"Cast on "+map);
                expected=helped.CoveredAtNextSupper();
                helped.Tick(.05f);
                control.Tick(.05f);
            }
            Check(control.LastSupper==0 && helped.LastSupper==expected && expected>0,"Delivered by supper "+map);
            Console.WriteLine($"{map} Hard at 20:00 · {control.LastSupper} fed without fishing vs {expected} with casts");
        }
        Console.WriteLine("Passed camp, bread steps, shared commitments and local flour.");
    }
}
