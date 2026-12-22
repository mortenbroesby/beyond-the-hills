using System;
using System.Linq;
using System.Text.Json;
using Hills;

static class MealChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }
    static readonly JsonSerializerOptions Fields=new(){IncludeFields=true,IgnoreReadOnlyProperties=true};
    static Town Copy(Town t) => JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,Fields),Fields);
    static void Eat(Town t,int day,int bread)
    {
        t.Day=day;
        t.DayTick=Town.SupperTick-1;
        t.SetStock(Good.Bread,bread);
        t.Tick(.05f);
    }

    static int FirstPlanks(Town original)
    {
        var t=Copy(original);
        t.SetStock(Good.Plank,0);
        t.SetStock(Good.Log,4);
        t.Sites.Add(new Site{Kind=Kind.Sawmill,Complete=true,X=5,Z=0});
        for(int tick=1;tick<=900;tick++)
        {
            t.Tick(.05f);
            if(t.Available(Good.Plank)>0) return tick;
        }
        throw new Exception("No plank delivery");
    }

    public static void Run()
    {
        var t=Town.NewValley(7,mode:Difficulty.Easy);
        t.SetPlanning(false);
        t.ReleaseControl();
        t.Trees.Clear();
        foreach(var (x,z) in new[]{(-5,-5),(0,-5),(5,-5),(-5,0)})
            t.Sites.Add(new Site{Kind=Kind.Cottage,X=x,Z=z,Complete=true});
        t.FillHomes();
        Eat(t,1,4);
        Check(t.Workers.Take(8).All(w=>w.Meals.Latest==Plate.Packed) && t.Available(Good.Bread)==4,"Packed receipt");
        Eat(t,2,4);
        var basic=Copy(t);
        Eat(basic,3,4);
        Check(basic.Workers.Take(8).All(w=>basic.WorkSaving(w)==15 && basic.Happiness(w)==100),"Staple meals");
        var varied=Copy(t);
        varied.Fish=8;
        Eat(varied,3,0);
        var preserved=Copy(t);
        preserved.SmokedFish=8;
        Eat(preserved,3,0);
        int plain=FirstPlanks(basic), fresh=FirstPlanks(varied), smoked=FirstPlanks(preserved);
        Console.WriteLine($"First plank ticks · bread {plain}, varied {fresh}, varied and smoked {smoked}");
        Check(plain>fresh && fresh>smoked && varied.LastSupper==basic.LastSupper &&
            preserved.Workers.Take(8).All(w=>preserved.WorkSaving(w)==25),"Equal food, different work");
        var rich=Copy(preserved);
        foreach(var house in rich.Sites.Where(s=>s.Kind==Kind.Cottage)) house.Furnished=true;
        var worker=rich.Workers[0];
        var gain=rich.Savings(worker);
        int comfortable=FirstPlanks(rich);
        Check(gain.Basic==15 && gain.Variety==5 && gain.Smoked==5 && gain.Furniture==5 &&
            gain.Total==30 && rich.JoineryTicks(worker)==84 && comfortable<smoked,"Comfort shortens work");
        var ordinary=Copy(rich);
        foreach(var house in ordinary.Sites) if(house.Kind==Kind.Cottage) house.Furnished=false;
        Eat(ordinary,4,4);
        Eat(ordinary,5,4);
        int recovered=FirstPlanks(ordinary);
        Console.WriteLine($"First plank ticks · furnished smoked {comfortable}, back to plain bread {recovered}");
        Check(ordinary.JoineryTicks(ordinary.Workers[0])==102 && recovered==FirstPlanks(Copy(ordinary)) &&
            ordinary.Workers.Take(8).All(w=>w.Warnings==0 && ordinary.WorkSaving(w)==15),"Staple recovery");
        worker.MissedMeals=1;
        Check(rich.Savings(worker).Total==0 && rich.JoineryTicks(worker)==120,"Paused work benefits");
        var reload=Copy(varied);
        foreach(var v in new[]{varied,reload})
        {
            v.SmokedFish=8;
            Eat(v,4,0);
            Check(v.Workers.Take(8).All(w=>v.WorkSaving(w)==20 && !w.Meals.Varied),"Smoked is still fish");
            Eat(v,5,4);
            Eat(v,6,4);
            Check(v.Workers.Take(8).All(w=>v.WorkSaving(w)==15 && w.Warnings==0),"Return to bread");
        }
        Check(JsonSerializer.Serialize(varied,Fields)==JsonSerializer.Serialize(reload,Fields),"Diet replay");
        t.Fish=1;
        t.SmokedFish=2;
        t.Berries=1;
        t.Roots=1;
        Eat(t,3,2);
        int Count(Plate food) => t.Workers.Take(8).Count(w=>w.Meals.Latest==food);
        Check(Count(Plate.Fish)==1 && Count(Plate.Smoked)==2 && Count(Plate.Berries)==1 &&
            Count(Plate.Roots)==1 && Count(Plate.Bread)==3 && t.Available(Good.Bread)==0 &&
            t.Workers[t.Player].Meals.Latest==Plate.None,"Mixed portions and odd loaf");
        var rotating=Copy(t);
        rotating.SmokedFish=1;
        Eat(rotating,4,4);
        int first=rotating.Workers.FindIndex(w=>w.Meals.Latest==Plate.Smoked);
        rotating.SmokedFish=1;
        Eat(rotating,5,4);
        Check(first>=0 && rotating.Workers[first].Meals.Latest==Plate.Bread &&
            rotating.Workers.Count(w=>w.Meals.Latest==Plate.Smoked)==1,"Rotate preserved portions");
        Eat(rotating,6,0);
        Check(rotating.Workers.Take(8).All(w=>rotating.WorkSaving(w)==0 && w.Meals.Latest==Plate.Missed),"Missed supper");
        t.HeatingTrial=true;
        t.Day=43;
        t.Mode=Difficulty.Normal;
        t.LastHeatNeed=2;
        Check(t.Workers.Take(8).All(w=>t.WorkSaving(w)==0),"Cold suspends all");
        t.Workers[0].Meals.Latest=(Plate)99;
        Check(!t.ValidHomes(),"Invalid receipt");
        Console.WriteLine("Passed supper receipts, meal variety, smoked fish, replay and staple recovery.");
    }
}
