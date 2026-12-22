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

    public static void Investment()
    {
        foreach(var map in Enum.GetValues<Valley>())
        foreach(bool limited in new[]{false,true})
        {
            var t=Town.NewValley(7,map,Difficulty.Normal);
            t.DayTick=1200;
            t.ReleaseControl();
            for(int i=0;i<5*Town.DaySeconds;i+=10)
            {
                if(limited)
                    foreach(var site in t.Sites.Where(s=>s.Kind==Kind.Sawmill)) site.StockTarget=4;
                t.Tick(10);
            }
            t.TakeCharge();
            Check(t.HallReady && t.Beds==8,"Ordinary homes");
            foreach(var topic in new[]{Study.Practice,Study.Sawing,Study.Joinery})
            {
                for(int i=0;i<1000 && !t.Learned(topic);i++)
                {
                    if(t.SchoolIndex<0) GrowthChecks.Place(t,Kind.School);
                    else if(t.Scholar<0) t.StartStudy(topic);
                    t.Tick(1);
                }
                Check(t.Learned(topic),"Study "+topic);
            }
            for(int i=0;i<Town.DaySeconds && t.DayTick!=0;i++) t.Tick(1);
            Check(t.DayTick==0 && t.ValidStudy() && t.Villagers==8,"Shared start");
            foreach(var site in t.Sites.Where(s=>s.Kind==Kind.Sawmill)) site.StockTarget=0;
            Console.WriteLine($"{map} day {t.Day}, {t.Available(Good.Plank)} planks");
            foreach(var policy in Enum.GetValues<InvestmentChoice>()) Compare(Copy(t),policy);
        }
    }

    enum InvestmentChoice { Save, Shop, Tables, Bunks }

    static void Compare(Town t,InvestmentChoice policy)
    {
        int orders=0,missed=0,made=0,used=0;
        bool bunks=policy==InvestmentChoice.Bunks;
        int sets=bunks || policy==InvestmentChoice.Tables ? 4 : 0;
        int cost=policy==InvestmentChoice.Save ? 0 : 1+sets;
        int threshold=2*ProductionCatalog.Item(Good.Plank).Stack;
        int initial=t.Available(Good.Plank);
        int restored=initial>=threshold && cost==0 ? 0 : -1;
        if(cost>0) GrowthChecks.Place(t,Kind.Carpenter);
        int shop=t.Sites.FindIndex(s=>s.Kind==Kind.Carpenter);
        var homes=t.Sites.FindAll(s=>s.Kind==Kind.Cottage);
        Check(homes.Count==4 && (cost==0 || shop>0),"Matched destinations");
        for(int day=1;day<=5;day++)
        {
            for(int second=1;second<=Town.DaySeconds;second++)
            {
                if(orders<sets)
                {
                    int target=t.Sites.IndexOf(homes[orders]);
                    if(bunks ? t.OrderBunks(target) : t.OrderFurniture(shop,target)) orders++;
                }
                t.Tick(1);
                if(restored<0 && t.Available(Good.Plank)>=threshold && (cost==0 || t.Sites[shop].Complete) &&
                    (bunks ? t.Beds==16 : t.FurnishedHomes==sets))
                    restored=(day-1)*Town.DaySeconds+second;
                if(t.DayTick==Town.SupperTick) missed+=t.LastDiners-t.LastSupper;
            }
            var flow=t.Flow(1,Good.Plank);
            made+=flow.Made;
            used+=flow.Used;
            Check(t.ValidHomes() && t.ValidEconomy() && t.ValidStudy(),"Daily state");
        }
        int end=t.Available(Good.Plank);
        Console.WriteLine($"{policy} beds {t.Beds} tables {t.FurnishedHomes} cut {made} used {used} planks {end} bread {t.Available(Good.Bread)} missed {missed} restored at 1x {SimulationClock.NormalSeconds(restored*20)}s");
        Check(orders==sets && used==cost && initial+made-used==end && restored>=0 &&
            t.Villagers==8 && missed==0 && t.Beds==(bunks ? 16 : 8) &&
            t.FurnishedHomes==(bunks ? 0 : sets),"Completed investment and balanced stock");
    }

    static void OnePlank()
    {
        var t=Town.JoineryValley();
        var home=t.Sites[1];
        int shop=t.Sites.FindIndex(s=>s.Kind==Kind.Carpenter);
        Check(t.ValidHomes() && t.ValidStudy() && t.ValidEconomy() && t.SparePlanks==1 &&
            t.TableBenefit(home)==(2,2),"Two adults can benefit");
        var paused=Copy(t);
        paused.Workers.First(w=>paused.HomeOf(w)==paused.Sites[1]).MissedMeals=1;
        Check(paused.TableBenefit(paused.Sites[1])==(1,2),"Hungry adult waits");
        paused.Mode=Difficulty.Normal;
        paused.Day=43;
        paused.HeatingTrial=true;
        paused.LastHeatNeed=2;
        Check(paused.TableBenefit(paused.Sites[1])==(0,2),"Cold stops benefits");
        Check(t.TableBenefit(new Site{Kind=Kind.Cottage,Complete=true})==(0,0),"No adults");
        foreach(bool bunks in new[]{false,true})
        {
            var play=Copy(t);
            Check(bunks ? play.OrderBunks(1) : play.OrderFurniture(shop,1),"One explicit purchase");
            Check(play.SparePlanks==0 && !play.OrderFurniture(shop,2),"Spend once");
            play=Copy(play);
            bool making=false,carrying=false;
            for(int i=0;i<1200;i++)
            {
                play.Tick(.05f);
                making|=play.Sites[shop].Status==(bunks ? "Making bunk beds" : "Making a table and seats");
                carrying|=play.Sites[shop].Status==(bunks ? "Delivering bunk beds" : "Delivering furniture");
            }
            Check(making && carrying,"Matching order status");
            Check(play.Beds==(bunks ? 10 : 8) && play.FurnishedHomes==(bunks ? 0 : 1) &&
                play.ValidHomes() && play.ValidEconomy(),"One plank delivery after restore");
        }
    }

    public static void Run()
    {
        OnePlank();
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
