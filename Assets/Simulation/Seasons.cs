using System;

namespace Hills
{
    public enum Season { Spring, Summer, Autumn, Winter }
    public enum SnowOffer { None, Logs, Straw }
    public enum Weather { Clear, Rain, Snow }

    public partial class Town
    {
        public const int SeasonDays=14;
        const int YearDays=SeasonDays*4;
        public bool ShortFirstYear;
        // Calendar position only. Work, history and visits still use elapsed village days.
        int CalendarIndex(int day) => !ShortFirstYear ? day-1 :
            day<=YearDays/2 ? (day-1)*2 : day-1+YearDays/2;
        public int Year => 1+CalendarIndex(Day)/YearDays;
        public int SeasonLength => ShortFirstYear && Year==1 ? SeasonDays/2 : SeasonDays;
        Season SeasonOn(int day) => (Season)(CalendarIndex(day)/SeasonDays%4);
        public Season CurrentSeason => SeasonOn(Day);
        public int SeasonDay => (Day-1)%SeasonLength+1;
        public int DaysToChange => SeasonLength+1-SeasonDay;
        public Season NextSeason => (Season)(((int)CurrentSeason+1)%4);

        public bool HeatingTrial;
        public int LastHeatNeed, LastHeatUsed;
        public bool ColdWork => HeatingTrial && CurrentSeason==Season.Winter &&
            Mode!=Difficulty.Easy && LastHeatUsed<LastHeatNeed;

        public bool Sheltered(int x,int z)
        {
            int ridge=Rise(x,z)+2;
            bool Higher(int i,int j) => Known(i,j) && Rise(i,j)>=ridge;
            if(Higher(x-3,z) || Higher(x+3,z) || Higher(x,z-3) || Higher(x,z+3)) return true;
            foreach(var neighbour in Sites)
            {
                if(!neighbour.Complete || neighbour.Kind!=Kind.Hall && !neighbour.IsHome) continue;
                int dx=Math.Abs(neighbour.X-x),dz=Math.Abs(neighbour.Z-z);
                if(Math.Min(dx,dz)<=1 && Math.Max(dx,dz) is 3 or 4) return true;
            }
            return false;
        }

        public int HeatEighths(int x,int z,bool furnished) =>
            (Sheltered(x,z) ? 1 : 2)*(furnished ? 1 : 2);

        public int HeatDemand
        {
            get
            {
                int eighths=0;
                foreach(var s in Sites)
                    if(s.HomeBeds>0 && s.Occupants>0) eighths+=HeatEighths(s.X,s.Z,s.Furnished);
                return (eighths+7)/8;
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

        int WorkshopLogs => Math.Max(0,Available(Good.Log)-HeatTarget-(Machines.Count==0 ? 0 : PublicFuelClaims()));

        void HeatHomes()
        {
            LastHeatNeed=HeatingTrial && CurrentSeason==Season.Winter ? HeatDemand : 0;
            LastHeatUsed=Math.Min(LastHeatNeed,Available(Good.Log));
            if(LastHeatUsed==0) return;
            Take(Good.Log,LastHeatUsed);
            Today.Consume(Good.Log,LastHeatUsed);
        }

        // Solstices fall near the middle of summer and winter.
        int SunOffset(int day)
        {
            int distance=Math.Abs(CalendarIndex(day)%YearDays-21);
            return (Math.Min(distance,YearDays-distance)*5+14)/28;
        }
        public int SunriseHour => 3+SunOffset(Day);
        public int TomorrowSunriseHour => 3+SunOffset(Day+1);
        public int SunsetHour => 22-SunOffset(Day);
        public bool MoonUp => Hour<SunriseHour || Hour>=SunsetHour;

        Weather WeatherOn(int day)
        {
            var season=SeasonOn(day);
            int showers=season==Season.Summer ? 2 : season==Season.Spring ? 4 : 5;
            if((day*7+1)%13>=showers) return Weather.Clear;
            return season==Season.Winter ? Weather.Snow : Weather.Rain;
        }
        public Weather WeatherToday => WeatherOn(Day);
        public Weather WeatherTomorrow => WeatherOn(Day+1);

        public SnowOffer SnowGift;
        public int SnowDay;
        public Season SnowSeason => SeasonOn(SnowDay);
        public int WinterBaseRate => Mode==Difficulty.Easy ? 75 : 50;
        public int StrawRate => WinterBaseRate+10;
        public int WinterRate => SnowGift==SnowOffer.Straw ? StrawRate : WinterBaseRate;

        public bool VisitSnowstead(SnowOffer offer)
        {
            if(!OnFoot || !AtSecret(Secret.Snowstead) || SnowGift!=SnowOffer.None ||
                offer is not (SnowOffer.Logs or SnowOffer.Straw)) return false;
            if(offer==SnowOffer.Logs && !Workers[Controlled].Add(Good.Log,2)) return false;
            SnowGift=offer;
            SnowDay=Day;
            return true;
        }

        // Count eligible growth steps, not worker ticks. Barley already grows on even ticks.
        bool CropStep(int tick) => CurrentSeason!=Season.Winter || WinterStep(tick);
        bool WinterStep(int tick)
        {
            if(Mode==Difficulty.Easy ? tick%4!=0 : tick%2!=0) return true;
            // Keep every ordinary step. Straw restores two missed steps per twenty.
            return SnowGift==SnowOffer.Straw && (Mode==Difficulty.Easy ? tick%20 is 0 or 8 : tick%10==0);
        }

        public float CropSeconds(float remaining)
        {
            float today=DaySeconds-DayTick/20f;
            float rate=CurrentSeason==Season.Winter ? WinterRate/100f : 1;
            if(remaining<=today*rate) return remaining/rate;
            float tomorrow=DaysToChange==1 && NextSeason==Season.Winter ? WinterRate/100f :
                DaysToChange==1 ? 1 : rate;
            return today+(remaining-today*rate)/tomorrow;
        }

        public int SuppersUntilSpring => DaysToChange+(3-(int)CurrentSeason)*SeasonLength-(DayTick>=SupperTick ? 1 : 0);

        int WinterNights(int suppers,int remaining) =>
            Math.Max(0,suppers-Math.Max(0,remaining-SeasonLength));

        // Follow Readiness without estimating crops or calculating heating per job.
        int WorkSupperTarget()
        {
            int remaining=SuppersUntilSpring;
            return remaining>=3 && WinterNights(3,remaining)>0 ? 3 : 2;
        }

        public readonly struct WinterPlan
        {
            public readonly int Suppers, Fed, Nights, Warm, LoavesMissing, LogsMissing, GrainEstimate;
            internal WinterPlan(Town t,bool nextThree)
            {
                int remaining=t.SuppersUntilSpring;
                Suppers=nextThree ? Math.Min(3,remaining) : remaining;
                Fed=t.RehearseSuppers(t.Villagers,true,Suppers,out LoavesMissing);
                Nights=t.WinterNights(Suppers,remaining);
                int demand=t.HeatingTrial ? t.HeatDemand : 0;
                int logs=t.Available(Good.Log);
                Warm=demand>0 ? Math.Min(Nights,logs/demand) : 0;
                LogsMissing=Math.Max(0,Nights*demand-logs);
                GrainEstimate=0;
                foreach(var farm in t.Sites)
                    if(farm.Kind==Kind.Farm && farm.Complete)
                        for(int i=0;i<farm.Beds.Length;i++)
                            if(farm.Beds[i]>0 && farm.Field[i].Crop.Grain()) GrainEstimate++;
            }
        }

        public WinterPlan WinterOutlook(bool nextThree=false) => new WinterPlan(this,nextThree);

        // Rehearse the same serving order without touching inventories. Exclude
        // private packs, standing crops and cargo that has not arrived.
        public int FullSuppers() => FullSuppers(Villagers);

        int FullSuppers(int diners,bool includePacked=true) =>
            RehearseSuppers(diners,includePacked,SeasonDays,out _);

        public int LoavesShortForTwo()
        {
            RehearseSuppers(Villagers,true,2,out int missing);
            return missing;
        }

        int SupperGap(int diners,SupperPlan tonight,int nights=2)
        {
            RehearseSuppers(diners,false,nights,out int gap,tonight);
            return gap+(DayTick<SupperTick ? SupperPlan.Cost(Villagers-tonight.Served,0,0,0,0) : 0);
        }

        int RehearseSuppers(int diners,bool includePacked,int limit,out int missing,SupperPlan served=default)
        {
            missing=0;
            int fish=Fish-served.Fish,smoked=SmokedFish-served.Smoked,fruit=Berries-served.Fruit,
                roots=Roots-served.Roots,bread=Available(Good.Bread)-served.Loaves;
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
