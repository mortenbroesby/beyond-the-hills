using System;

namespace Hills
{
    public enum Season { Spring, Summer, Autumn, Winter }
    public enum Weather { Clear, Rain, Snow }

    public partial class Town
    {
        public const int SeasonDays=14;
        const int YearDays=SeasonDays*4;
        public int Year => 1+(Day-1)/YearDays;
        public Season CurrentSeason => (Season)((Day-1)/SeasonDays%4);
        public int SeasonDay => (Day-1)%SeasonDays+1;
        public int DaysToChange => SeasonDays+1-SeasonDay;
        public Season NextSeason => (Season)(((int)CurrentSeason+1)%4);

        public bool HeatingTrial;
        public int LastHeatNeed, LastHeatUsed;
        public bool ColdWork => HeatingTrial && CurrentSeason==Season.Winter &&
            Mode!=Difficulty.Easy && LastHeatUsed<LastHeatNeed;

        public int HeatDemand
        {
            get
            {
                int quarters=0;
                foreach(var s in Sites)
                    if(s.HomeBeds>0 && s.Occupants>0) quarters+=s.Furnished ? 1 : 2;
                return (quarters+3)/4;
            }
        }

        public int HeatTarget
        {
            get
            {
                if(!HeatingTrial) return 0;
                int nights=CurrentSeason==Season.Autumn ? 3 : CurrentSeason==Season.Winter ?
                    Math.Min(3,DaysToChange-(DayTick>=SupperTick ? 1 : 0)) : 0;
                return nights==0 ? 0 : nights*HeatDemand;
            }
        }

        int WorkshopLogs => Math.Max(0,Available(Good.Log)-HeatTarget);

        void HeatHomes()
        {
            LastHeatNeed=HeatingTrial && CurrentSeason==Season.Winter ? HeatDemand : 0;
            LastHeatUsed=Math.Min(LastHeatNeed,Available(Good.Log));
            if(LastHeatUsed==0) return;
            Take(Good.Log,LastHeatUsed);
            Today.Consume(Good.Log,LastHeatUsed);
        }

        // Solstices fall near the middle of summer and winter.
        static int SunOffset(int day)
        {
            int distance=Math.Abs((day-1)%YearDays-21);
            return (Math.Min(distance,YearDays-distance)*5+14)/28;
        }
        public int SunriseHour => 3+SunOffset(Day);
        public int TomorrowSunriseHour => 3+SunOffset(Day+1);
        public int SunsetHour => 22-SunOffset(Day);
        public bool MoonUp => Hour<SunriseHour || Hour>=SunsetHour;

        static Weather WeatherOn(int day)
        {
            var season=(Season)((day-1)/SeasonDays%4);
            int showers=season==Season.Summer ? 2 : season==Season.Spring ? 4 : 5;
            if((day*7+1)%13>=showers) return Weather.Clear;
            return season==Season.Winter ? Weather.Snow : Weather.Rain;
        }
        public Weather WeatherToday => WeatherOn(Day);
        public Weather WeatherTomorrow => WeatherOn(Day+1);

        public int WinterRate => Mode==Difficulty.Easy ? 75 : 50;
        // Count eligible growth steps, not worker ticks. Barley already grows on even ticks.
        bool CropStep(int tick) => CurrentSeason!=Season.Winter ||
            (Mode==Difficulty.Easy ? tick%4!=0 : tick%2!=0);

        public float CropSeconds(float remaining)
        {
            float today=DaySeconds-DayTick/20f;
            float rate=CurrentSeason==Season.Winter ? WinterRate*.01f : 1;
            if(remaining<=today*rate) return remaining/rate;
            float tomorrow=DaysToChange==1 && NextSeason==Season.Winter ? WinterRate*.01f :
                DaysToChange==1 ? 1 : rate;
            return today+(remaining-today*rate)/tomorrow;
        }

        public readonly struct WinterPlan
        {
            public readonly int Suppers, Fed, Nights, Warm, LoavesMissing, LogsMissing, GrainEstimate;
            internal WinterPlan(Town t)
            {
                Suppers=YearDays-(t.Day-1)%YearDays-(t.DayTick>=SupperTick ? 1 : 0);
                Fed=t.RehearseSuppers(t.Villagers,true,Suppers,out LoavesMissing);
                Nights=Math.Min(Suppers,SeasonDays);
                int demand=t.HeatingTrial ? t.HeatDemand : 0;
                int logs=t.Available(Good.Log);
                Warm=demand>0 ? Math.Min(Nights,logs/demand) : 0;
                LogsMissing=Math.Max(0,Nights*demand-logs);
                GrainEstimate=0;
                foreach(var farm in t.Sites)
                    if(farm.Kind==Kind.Farm && farm.Complete)
                        foreach(int bed in farm.Beds)
                            if(bed>0) GrainEstimate++;
            }
        }

        public WinterPlan WinterOutlook() => new WinterPlan(this);

        // Rehearse the same serving order without touching inventories. Exclude
        // private packs, standing crops and cargo that has not arrived.
        public int FullSuppers() => FullSuppers(Villagers);

        int FullSuppers(int diners,bool includePacked=true) =>
            RehearseSuppers(diners,includePacked,SeasonDays,out _);

        int RehearseSuppers(int diners,bool includePacked,int limit,out int missing)
        {
            missing=0;
            int fish=Fish,smoked=SmokedFish,fruit=Berries,roots=Roots,bread=Available(Good.Bread);
            int meals=includePacked && PackedSupper ? 1 : 0;
            if(diners<=0 || limit<=0) return 0;
            while(meals<limit)
            {
                var meal=SupperPlan.Serve(diners,fish,smoked,fruit,roots,bread,false);
                if(meal.Served<diners)
                {
                    // A partial supper has used every other portion. Round each later night separately.
                    missing=SupperPlan.Cost(diners-meal.Served,0,0,0,0)+
                        (limit-meals-1)*SupperPlan.Cost(diners,0,0,0,0);
                    break;
                }
                fish-=meal.Fish;
                smoked-=meal.Smoked;
                fruit-=meal.Fruit;
                roots-=meal.Roots;
                bread-=meal.Loaves;
                meals++;
            }
            return meals;
        }
    }
}
