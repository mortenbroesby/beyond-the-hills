#if VALLEY_PROOF
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        // The seeded shift has one producer and at most one consumer per good,
        // ordinary recipes, no imports, and no opening grain, flour or bread.
        readonly struct FoodCount
        {
            public readonly int Stored,Carried,Ready,Input,Made,Used;
            public readonly long Faces;
            public FoodCount(Town t,Good good,int opening=0)
            {
                Stored=t.Loose[(int)good];
                Carried=Ready=Input=0;
                Faces=0;
                foreach(var site in t.Sites)
                {
                    foreach(var chest in site.Chests)
                        if(site.Floor[chest.Cell]==Furnishing.Store)
                            foreach(var slot in chest.Slots)
                                if(slot.Good==good) Stored+=slot.Count;
                    if(site.Ready==good) Ready+=site.ReadyCount;
                    Input+=site.Stores[(int)good];
                }
                foreach(var w in t.Workers)
                    if(w.Cargo==good)
                    {
                        if(w.LoadCount!=1) throw new Exception("Expected a single food load");
                        Carried++;
                        Faces|=1L<<w.Face;
                    }
                var flow=t.Today.Goods[(int)good];
                Made=flow.Made;
                Used=flow.Used;
                var r=t.GoodsReport(good,false);
                if(r.Free!=Stored || r.Carried!=Carried || r.Held!=Ready+Input ||
                    r.Total!=Stored+Carried+Ready+Input || r.Total!=opening+Made-Used)
                    throw new Exception($"{t.DayTick} {good}: {this}, report {r}, opening {opening}");
            }
            public override string ToString() => $"{Stored}/{Carried}/{Ready}/{Input} faces={Faces:X} +{Made}-{Used}";
        }

        readonly struct MealTick
        {
            public readonly FoodCount Grain,Flour,Bread;
            public readonly bool Milling,Kneading,Baking,Sheaf;
            public MealTick(Town t)
            {
                Grain=new FoodCount(t,Good.Grain);
                Flour=new FoodCount(t,Good.Flour);
                Bread=new FoodCount(t,Good.Bread);
                Milling=t.InsideAtWork(t.Sites[2])!=null;
                Kneading=t.Baking(t.Sites[3]) && t.InsideAtWork(t.Sites[3]).Timer>30;
                Baking=t.Baking(t.Sites[3]) && !Kneading;
                Sheaf=t.Workers.Exists(w=>w.Task==Work.CarrySheaf);
                var grind=ProductionCatalog.Batch(Good.Flour);
                var bake=ProductionCatalog.Batch(Good.Bread);
                if(Grain.Used*grind.Yield!=Flour.Made*grind.Amount ||
                    Flour.Used*bake.Yield!=Bread.Made*bake.Amount ||
                    Bread.Made!=t.Today.Baked || Bread.Used!=t.Today.Supper)
                    throw new Exception("Recipe mismatch at "+t.DayTick);
            }

            public (string name,int site) Change(MealTick old)
            {
                if(Bread.Used!=old.Bread.Used) return ("Supper",0);
                if(Grain.Made!=old.Grain.Made) return ("Harvest",1);
                if(Grain.Ready>old.Grain.Ready) return ("Landing",1);
                if(Grain.Ready<old.Grain.Ready) return ("LoadGrain",1);
                if(Grain.Input>old.Grain.Input) return ("DeliverGrain",2);
                if(Milling && !old.Milling) return ("Grind",2);
                if(Flour.Made!=old.Flour.Made) return ("Flour",2);
                if(Flour.Ready<old.Flour.Ready) return ("LoadFlour",2);
                if(Flour.Input>old.Flour.Input) return ("DeliverFlour",3);
                if(Kneading && !old.Kneading) return ("Knead",3);
                if(Baking && !old.Baking) return ("Oven",3);
                if(Bread.Made!=old.Bread.Made) return ("Counter",3);
                if(Bread.Stored>old.Bread.Stored) return ("Hall",0);
                if(Bread.Ready<old.Bread.Ready) return ("LoadBread",3);
                return ("Route",Sheaf!=old.Sheaf ? 1 : 0);
            }
            public override string ToString() => $"grain {Grain}, flour {Flour}, bread {Bread}";
        }

        Town nextMealTick;
        int mealStops;
        readonly HashSet<string> mealViews=new();
        string mealFrame;

        void FreezeMeal(MealTick expected)
        {
            int tick=town.DayTick;
            paused=true;
            Advance(.25f);
            if(town.DayTick!=tick || !expected.Equals(new MealTick(town)))
                throw new Exception("Goods moved on pause at "+tick);
            world.VerifyBreadShift(reduced);
            toast="";
        }

        void CheckBreadDiners(int loaves,int fed)
        {
            int full=0,missed=0;
            foreach(var w in town.Workers)
            {
                if(w.Adventurer) continue;
                if(w.Meals.Latest==Plate.Bread) full++;
                else if(w.Meals.Latest==Plate.Missed) missed++;
                else throw new Exception("Unexpected meal "+w.Meals.Latest);
            }
            if(full!=fed || missed+full!=town.LastDiners || town.LastSupper!=full ||
                town.Today.Fed!=full || town.Today.Supper!=loaves || (full+1)/2!=loaves)
                throw new Exception($"Served {full}, missed {missed}, spent {town.Today.Supper}");
        }

        ProofAction CheckBreadCount(int frame)
        {
            if(frame==0) return ProofAction.Hold;
            if(frame==1)
            {
                CheckBreadShift(1);
                if(!Save()) throw new Exception("Cannot copy opening shift");
                // The checkpoint runs one tick ahead to locate the last
                // pre-transfer frame without guessing timing or rewinding.
                nextMealTick=saved.Town;
                return ProofAction.Hold;
            }
            if(frame>=999) throw new Exception("Unfinished meal accounting");
            if(nextMealTick!=null)
            {
                if(nextMealTick.DayTick>town.DayTick)
                {
                    paused=false;
                    Advance(.05f);
                    if(town.DayTick!=nextMealTick.DayTick) throw new Exception("Skipped a transfer tick");
                    FreezeMeal(new MealTick(nextMealTick));
                    if(mealFrame!=null) Shot(mealFrame+"After");
                    if(town.DayTick==Town.SupperTick)
                    {
                        CheckBreadDiners(4,8);
                        foreach(string key in new[]{"Harvest","Landing","LoadGrain","DeliverGrain","Grind","Flour",
                            "LoadFlour","DeliverFlour","Knead","Oven","Counter","LoadBread","Hall","Supper"})
                            if(!mealViews.Contains(key)) throw new Exception("Missing transfer "+key);
                        Debug.Log($"VALLEY {mealStops} paused transfers through {town.DayTick}: {new MealTick(town)}");
                        nextMealTick=null;
                    }
                    return ProofAction.Hold;
                }
                paused=false;
                for(int n=0;n<40;n++)
                {
                    var before=new MealTick(town);
                    nextMealTick.Tick(.05f);
                    var after=new MealTick(nextMealTick);
                    if(!before.Equals(after))
                    {
                        mealStops++;
                        var (name,index)=after.Change(before);
                        mealFrame=mealViews.Add(name) ? name : null;
                        var s=town.Sites[index];
                        if(name=="Harvest")
                        {
                            var (x,z)=s.BedAt(0);
                            world.Focus(x,z);
                            world.Size=zoom=narrow ? 2.4f : 1.65f;
                        }
                        else if(index==1)
                        {
                            world.Focus(s.GateX,s.GateZ);
                            world.Size=zoom=narrow ? 2.25f : 1.55f;
                        }
                        else FrameWorkshop(s.X,s.Z,2.1f);
                        FreezeMeal(before);
                        if(mealFrame!=null)
                        {
                            Debug.Log($"VALLEY {name} {town.DayTick}->{nextMealTick.DayTick}: {before} -> {after}");
                            Shot(name+"Before");
                        }
                        return ProofAction.Hold;
                    }
                    Advance(.05f);
                    if(town.DayTick!=nextMealTick.DayTick || !after.Equals(new MealTick(town)))
                        throw new Exception("Unexpected transfer at "+town.DayTick);
                }
                return ProofAction.Hold;
            }
            return CheckMealInterruption();
        }

        int interruptionStep;
        ProofAction CheckMealInterruption()
        {
            void OneSack(int stored)
            {
                var flour=new FoodCount(town,Good.Flour,1);
                if(flour.Stored!=stored || flour.Carried!=1-stored || flour.Input!=0 || flour.Ready!=0)
                    throw new Exception("Diverted load "+flour);
                world.VerifyBreadShift(reduced);
            }
            switch(++interruptionStep)
            {
                case 1:
                    paused=false;
                    CheckFoodCart(28);
                    CheckFoodCart(29);
                    OneSack(0);
                    break;
                case 2:
                    CheckFoodCart(30);
                    OneSack(0);
                    if(!Save()) throw new Exception("Cannot save diverted cart");
                    break;
                case 3:
                    StartValley(saved);
                    world.RotateMap(-45-world.Yaw);
                    paused=true;
                    Advance(.25f);
                    OneSack(0);
                    if(town.Workers[6].Cargo!=Good.Flour || town.Workers[6].Task!=Work.Back)
                        throw new Exception("Changed porter on recovery");
                    Shot("Recovered");
                    break;
                case 4:
                    // Keep the reloaded checkpoint one tick ahead until the
                    // same porter reaches the hall. No intermediate deposit.
                    paused=false;
                    var lead=saved.Town;
                    for(int i=0;i<600;i++)
                    {
                        lead.Tick(.05f);
                        if(lead.Available(Good.Flour)==1) break;
                        Advance(.05f);
                        OneSack(0);
                    }
                    if(lead.Available(Good.Flour)!=1) throw new Exception("Cart never returned");
                    var feet=world.Feet(town.Workers[6]);
                    world.Focus(feet.x,feet.y);
                    paused=true;
                    Advance(.25f);
                    OneSack(0);
                    Shot("ReturnBefore");
                    break;
                case 5:
                    paused=false;
                    Advance(.05f);
                    paused=true;
                    Advance(.25f);
                    OneSack(1);
                    world.InspectCart(town.Workers[6],false);
                    Shot("ReturnAfter");
                    break;
                case 6:
                    FourCottages();
                    Map();
                    Deselect();
                    town.PackedSupper=false;
                    town.DayTick=Town.SupperTick-1;
                    town.Berries=town.Roots=town.Fish=town.SmokedFish=0;
                    town.SetStock(Good.Bread,2);
                    var centre=world.Feet(town.Workers.Find(w=>!w.Adventurer));
                    world.Focus(centre.x,centre.y);
                    world.Size=zoom=narrow ? 3 : 1.95f;
                    paused=true;
                    Advance(.25f);
                    if(new FoodCount(town,Good.Bread,2).Stored!=2) throw new Exception("Early spend");
                    world.VerifyBreadShift(reduced);
                    toast="";
                    Shot("ShortBefore");
                    break;
                case 7:
                    paused=false;
                    Advance(.05f);
                    paused=true;
                    Advance(.25f);
                    CheckBreadDiners(2,4);
                    if(new FoodCount(town,Good.Bread,2).Stored!=0) throw new Exception("Late spend");
                    world.VerifyBreadShift(reduced);
                    Shot("ShortAfter");
                    break;
                case 8:
                    paused=false;
                    Advance(2.4f);
                    world.CheckDiners(true);
                    Shot("ShortDiners");
                    break;
                default: return ProofAction.Finish;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
