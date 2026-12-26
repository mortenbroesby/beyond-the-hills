using System;
using System.Text.Json;
using Hills;

static class SoilChecks
{
    static void Check(bool ok,string detail)
    {
        if(!ok) throw new Exception(detail);
    }

    static Town Meadow()
    {
        var t=Town.NewValley(7,mode:Difficulty.Easy);
        t.SetPlanning(false);
        t.ReleaseControl();
        t.Trees.Clear();
        return t;
    }

    static int ToCare(int facing)
    {
        var t=Meadow();
        t.DayTick=0;
        var farm=new Site{Kind=Kind.Farm,X=5,Z=4,Complete=true,Suspended=true,Facing=facing};
        t.Sites.Add(farm);
        farm.Beds=new[]{1,1};
        farm.Field=FieldOrderChecks.Prepared(facing==3 ? 5 : 3,6);
        farm.Field[1].Barley=true;
        for(int tick=1;tick<=130;tick++)
        {
            t.Tick(.05f);
            if(farm.Beds[0]<Site.NeedsCare) continue;
            Console.WriteLine($"Farm facing {facing}: care at {tick}, barley {farm.Beds[1]}");
            Check(farm.Beds[0]==Site.NeedsCare && farm.Beds[1]==(facing==3 ? 61 : 60),"Respect care and half-speed barley");
            t.Tick(25);
            Check(farm.Beds[0]==Site.NeedsCare && farm.Beds[1]==Site.Ripe,"Stop at care and ripeness");
            return tick;
        }
        throw new Exception("Wheat never reached care");
    }

    static int FirstGrain(int facing)
    {
        var t=Meadow();
        t.DayTick=0;
        t.GrainSeeds=1;
        t.SetStock(Good.Grain,0);
        var farm=new Site{Kind=Kind.Farm,X=5,Z=4,Complete=true,Facing=facing};
        t.Sites.Add(farm);
        Check(t.MarkField(1,new CropSquare(facing==3 ? 5 : 3,6)),"Designate grain");
        Check(t.AssignHut(1,2) && t.AssignHut(1,3,true),"Matched farmer and harvester");
        for(int tick=1;tick<=1800;tick++)
        {
            t.Tick(.05f);
            if(t.Available(Good.Grain)==0) continue;
            Console.WriteLine($"Farm facing {facing}: grain delivered at {tick}");
            Check(t.Today.Goods[(int)Good.Grain].Made==1,"One grain delivered");
            return tick;
        }
        throw new Exception("No grain delivery");
    }

    static void CheckSeason(int day,bool shortYear,Difficulty mode,bool barley)
    {
        var t=Meadow();
        t.Day=day;
        t.Mode=mode;
        t.ShortFirstYear=shortYear;
        t.DayTick=Town.DaySeconds*20-36;
        var farm=new Site{Kind=Kind.Farm,X=5,Z=4,Complete=true,Suspended=true,Facing=3,Field=FieldOrderChecks.Prepared(5,6,barley),Beds=new int[2]};
        farm.Beds[0]=1;
        t.Sites.Add(farm);
        int ticks=t.FieldTicks(farm,0);
        var fields=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
        var replay=JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,fields),fields);
        t.Tick((ticks-1)*.05f);
        int end=barley ? Site.Ripe : Site.NeedsCare;
        Check(farm.Beds[0]<end && t.FieldTicks(farm,0)==1,"Countdown at season boundary");
        t.Tick(.05f);
        replay.Tick((ticks-1)*.05f);
        replay.Tick(.05f);
        Check(farm.Beds[0]==end && t.FieldTicks(farm,0)==0 &&
            JsonSerializer.Serialize(t,fields)==JsonSerializer.Serialize(replay,fields),"Season save replay");
    }

    public static void Run()
    {
        int inland=ToCare(1),river=ToCare(3);
        Check(inland==119 && river==96,"Faster growth on river soil");
        int dryDelivery=FirstGrain(1),wetDelivery=FirstGrain(3);
        Check(wetDelivery>dryDelivery && dryDelivery>inland,"Longer walks can outweigh faster growth");
        var t=Meadow();
        Check(t.RiverBeds(5,4,0)==1 && t.RiverBeds(5,4,1)==0 && t.RiverBeds(5,4,3)==2,"Rotate the actual beds");
        var farm=new Site{Kind=Kind.Farm,X=3,Complete=true};
        t.Sites.Add(farm);
        Check(t.MarkField(1,new CropSquare(3,3),new CropSquare(4,3),new CropSquare(5,3),new CropSquare(3,4),new CropSquare(4,4),new CropSquare(5,4)),"Paint mixed soil");
        farm.Suspended=true;
        for(int i=0;i<farm.Field.Length;i++) farm.Field[i].Tilled=true;
        Array.Fill(farm.Beds,1);
        t.DayTick=0;
        t.Tick(2);
        for(int i=0;i<6;i++)
            Check(farm.Beds[i]==(i==2 || i==5 ? 51 : 41),"Two river beds in the extension");
        t.Day=43;
        t.DayTick=0;
        t.Tick(2);
        Check(farm.Beds[2]==81 && farm.Beds[3]==71,"No winter bonus");
        t.Day=1;
        t.DayTick=3;
        farm.Beds[0]=farm.Beds[2]=Site.NeedsCare-1;
        farm.Beds[5]=Site.Ripe-1;
        t.Tick(.05f);
        Check(farm.Beds[2]==Site.NeedsCare && farm.Beds[5]==Site.Ripe,"Double step clamps");
        foreach(bool barley in new[]{true,false})
        {
            CheckSeason(42,false,Difficulty.Normal,barley);
            CheckSeason(28,true,Difficulty.Easy,barley);
        }
        t=Meadow();
        Check(t.FoodDistance(5,4,1,Kind.Hall)==7 && t.FoodDistance(5,4,3,Kind.Hall)==9,"Hall reference");
        var mill=new Site{Kind=Kind.Windmill,X=-5,Z=4,Complete=true};
        t.Sites.Add(mill);
        Check(t.FoodDistance(5,4,0,Kind.Windmill)==10 && t.FoodDistance(5,4,1,Kind.Windmill)==10 &&
            t.FoodDistance(5,4,3,Kind.Windmill)==12,"Rotated door distance");
        mill.Facing=3;
        Check(t.FoodDistance(5,4,1,Kind.Windmill)==8,"Supplier rotation");
        t.Sites.Add(new Site{Kind=Kind.Windmill,X=3,Z=0});
        mill.Suspended=true;
        Check(t.FoodDistance(5,4,1,Kind.Windmill)<0,"Inactive neighbours excluded");
        Console.WriteLine("Passed river farms, mixed fields, winter, thaw, replay and food doors.");
    }
}
