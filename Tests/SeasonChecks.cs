using System;
using System.Text.Json;
using Hills;

static class SeasonChecks
{
    static void Check(bool ok,string detail)
    {
        if(!ok) throw new Exception("Season: "+detail);
    }

    public static void Run()
    {
        var t=new Town();
        foreach(var season in Enum.GetValues<Season>())
        {
            t.Day=1+14*(int)season;
            Check(t.CurrentSeason==season && t.SeasonDay==1,"first morning");
            int rain=0;
            for(int i=0;i<14;i++)
            {
                if(t.WeatherToday!=Weather.Clear) rain++;
                var observed=t.WeatherToday;
                var forecast=t.WeatherTomorrow;
                t.Day++;
                Check(t.WeatherToday==forecast,"forecast");
                Check(t.WeatherYesterday==observed,"wet ground follows yesterday across seasons");
            }
            Check(rain>0 && rain<14,"weather variety");
        }
        Check(t.CurrentSeason==Season.Spring && t.Year==2,"year two");
        t.Day=22;
        int hours=t.SunsetHour-t.SunriseHour;
        t.Day=50;
        Check(t.SunsetHour-t.SunriseHour<hours,"short winter days");
        foreach(var mode in Enum.GetValues<Difficulty>())
        {
            t=new Town {Day=43,Mode=mode};
            var p=new Plot {Kind=PlotKind.Plant,Crop=Crop.Turnip};
            t.Plots.Add(p);
            var farm=new Site { Kind=Kind.Farm,X=-5,Complete=true,Suspended=true,Field=FieldOrderChecks.Prepared(-5,3),Beds=new int[2] };
            t.Sites.Add(farm);
            farm.Field[1].Crop=Crop.Barley;
            farm.Beds[0]=farm.Beds[1]=1;
            var kept=new Site { Kind=Kind.Farm,X=5,Complete=true,Suspended=true,Field=FieldOrderChecks.Prepared(3,3),Beds=new int[2] };
            t.Sites.Add(kept);
            kept.Beds[0]=Site.Ripe;
            kept.Beds[1]=Site.NeedsCare;
            Check(Math.Abs(t.CropSeconds(30)-(mode==Difficulty.Easy ? 40 : 60))<.01,"winter estimate");
            t.Tick(4);
            int growth=mode==Difficulty.Easy ? 60 : 40;
            Check(p.Age==growth && farm.Beds[0]==growth+1 && farm.Beds[1]==growth/2+1,"winter rates");
            Check(kept.Beds[0]==Site.Ripe && kept.Beds[1]==Site.NeedsCare,"preserve ripe and care boundary");
            t.Day=56;
            t.DayTick=Town.DaySeconds*20-200;
            Check(Math.Abs(t.CropSeconds(30)-(mode==Difficulty.Easy ? 32.5 : 35))<.01,"thaw estimate");
            t.DayTick=Town.DaySeconds*20-1;
            t.Tick(.05f);
            Check(t.CurrentSeason==Season.Spring && p.Age==growth+1,"thaw");
            var options=new JsonSerializerOptions { IncludeFields=true,IgnoreReadOnlyProperties=true };
            var restore=JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,options),options);
            Check(restore.CurrentSeason==t.CurrentSeason && restore.WeatherToday==t.WeatherToday &&
                restore.Plots[0].Age==p.Age,"recover progress");
        }
        t=new Town();
        Check(t.Place(Kind.Cottage,-5,0),"cottage");
        var house=t.Sites[1];
        house.Complete=true;
        t.TakeControl(0);
        t.Workers[0].X=house.GateX;
        t.Workers[0].Z=house.GateZ;
        var room=new RoomVisit(house);
        t.Day=42;
        t.DayTick=Town.NightTick;
        var tomorrow=t.WeatherTomorrow;
        Check(room.Place(18,Furnishing.Bed) && t.SleepUntilMorning(room,18) &&
            t.CurrentSeason==Season.Winter && t.SeasonDay==1 && t.WeatherToday==tomorrow &&
            t.Hour==7 && t.Minute==0 && !t.MoonUp,"sleep through the first snowfall");
        t.Day=50;
        t.DayTick=10*20; // 04:00 after the calendar change
        Check(t.SleepUntilMorning(room,18) && t.Day==50 && t.Hour==8 && t.Minute==0,"winter sunrise today");
        t.Day=21;
        t.DayTick=220*20; // 01:00 before the calendar change
        Check(t.SleepUntilMorning(room,18) && t.Day==22 && t.Hour==7 && t.Minute==0,"summer wake after midnight");
        Check(t.SleepUntilMorning(room,18) && t.Day==23 && t.Hour==7,"next morning at the cutoff");
        t=new Town();
        t.PackedSupper=true;
        t.SetStock(Good.Bread,4);
        t.Fish=1;
        Check(t.FullSuppers()==2 && t.Fish==1 && t.Available(Good.Bread)==4,"packed and shared food");
        t.PackedSupper=false;
        t.Fish=0;
        t.SetStock(Good.Bread,0);
        Check(t.FullSuppers()==0,"empty stores");
        t.Roots=1;
        t.Fish=1;
        t.SetStock(Good.Bread,2);
        t.Workers[0].Cargo=Good.Bread;
        Check(t.Carried(Good.Bread)==1 && t.CoveredAtNextSupper()==6 && t.FullSuppers()==0,"exclude bread on the road");
        t.Workers[0].Cargo=Good.None;
        t.PackedSupper=true;
        t.DayTick=Town.SupperTick-1;
        Check(t.CoveredAtNextSupper()==8 && t.FullSuppers()==1,"packed food before supper");
        t.Tick(.05f);
        Check(t.LastSupper==8 && t.CoveredAtNextSupper()==6 && t.FullSuppers()==0,"keep served and next meal separate");
        var saveOptions=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
        string before=JsonSerializer.Serialize(t,saveOptions);
        var resumed=JsonSerializer.Deserialize<Town>(before,saveOptions);
        Check(resumed.CoveredAtNextSupper()==6 && JsonSerializer.Serialize(resumed,saveOptions)==before,"read-only forecast after restore");
        var odd=new Town();
        odd.Workers.Add(new Worker());
        odd.SetStock(Good.Bread,4);
        odd.SmokedFish=1;
        odd.Berries=1;
        int covered=odd.CoveredAtNextSupper();
        odd.DayTick=Town.SupperTick-1;
        odd.Tick(.05f);
        Check(covered==9 && odd.LastSupper==covered && odd.Available(Good.Bread)==0,"odd village serves the whole last loaf");
        Console.WriteLine("Passed four seasons, forecast, winter crops, supper reserves, recovery and thaw.");
    }
}
