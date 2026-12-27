using System;

namespace Hills
{
    public enum FishKind { None, Perch, Pike, Trout, SilverTrout }

    public partial class Town
    {
        public FishKind Hook, LastFish;
        public int LineTicks, ZoneHeight, ZoneSpeed, CatchProgress, CastLength, LastLength;
        public const int FightLimit=480;
        public int ZoneRadius => 136-8*(int)Hook+RodTier*15+(Mode==Difficulty.Easy ? 22 : 0);
        public bool TrackingFish => FightingFish && Math.Abs(ZoneHeight-FishHeight)<=ZoneRadius;
        public int LineOut => (1000-CatchProgress)*8/100;
        public bool Pulling;
        public int[] FishRecords=new int[4];
        public bool FightingFish => Hook!=FishKind.None;
        public bool CanLongCast => OpenMeadow && Reeling && !FightingFish && !HelpingVillage &&
            !Independent && ReelAttempt==0;
        // Heights in thousandths of the water column. Each leg starts and ends at rest.
        static readonly int[] PerchPath={500,650,410,580,315,475,680,385};
        static readonly int[] PikePath={500,460,765,740,260,280,585,545,340};
        static readonly int[] TroutPath={500,740,415,665,260,430,225,620};
        static readonly int[] SilverPath={500,695,575,795,355,485,210,605,470,725};

        int DepthAt(int tick)
        {
            var path=Hook switch {
                FishKind.Pike=>PikePath, FishKind.Trout=>TroutPath,
                FishKind.SilverTrout=>SilverPath, _=>PerchPath
            };
            int span=Hook switch { FishKind.Perch=>36,FishKind.Pike=>23,FishKind.Trout=>25,_=>22 };
            int leg=tick/span%path.Length;
            int a=path[leg],b=path[(leg+1)%path.Length],t=tick%span;
            int depth=a+(b-a)*t*t*(3*span-2*t)/(span*span*span);
            return CastLength%2==0 ? depth : 1000-depth;
        }

        public int FishHeight => DepthAt(LineTicks);
        public bool RunningFish => FightingFish && Math.Abs(FishHeight-DepthAt(LineTicks+1))>=17;
        public static string FishName(FishKind fish) => fish==FishKind.SilverTrout ? "Silver trout" : fish.ToString();
        static int Typical(FishKind fish) => fish switch { FishKind.Perch=>18, FishKind.Pike=>47, FishKind.Trout=>27, _=>36 };
        public string LastQuality => (LastLength-Typical(LastFish)) switch { >=16=>"Trophy", >=9=>"Fine", _=>"Common" };
        public string FishReport => $"{FishName(LastFish)} · {LastLength} cm · {LastQuality}";

        public FishKind CastPreview
        {
            get
            {
                bool rain=WeatherToday==Weather.Rain;
                bool dusk=Hour>=17 && Hour<21, dawn=Hour>=4 && Hour<8;
                if(!ReelReady) return FishKind.Perch;
                if(SilverFly && (dawn || dusk || rain)) return FishKind.SilverTrout;
                return dawn || rain ? FishKind.Trout : dusk ? FishKind.Pike : FishKind.Perch;
            }
        }

        public bool LongCast()
        {
            if(!CanLongCast) return false;
            Hook=CastPreview;
            int precision=Math.Max(0,CatchMargin-Math.Abs(FloatPosition-ReelTarget));
            CastLength=Typical(Hook)+precision*2+(Day+Minute+ReelTicks)%9;
            ZoneHeight=500;
            CatchProgress=300;
            return true;
        }

        void ClearLine()
        {
            Hook=FishKind.None;
            ZoneHeight=ZoneSpeed=CatchProgress=LineTicks=CastLength=0;
            Pulling=false;
        }

        bool FightTick(Worker w)
        {
            ZoneSpeed=Math.Clamp(ZoneSpeed+(Pulling ? 3 : -3),-32,32);
            ZoneHeight+=ZoneSpeed;
            int edge=ZoneRadius;
            if(ZoneHeight<edge || ZoneHeight>1000-edge)
            {
                ZoneHeight=Math.Clamp(ZoneHeight,edge,1000-edge);
                ZoneSpeed=-ZoneSpeed/3;
            }
            LineTicks++;
            CatchProgress+=TrackingFish ? 6 : -5;
            if(CatchProgress<=0 || LineTicks>=FightLimit)
            {
                StopFishing();
                return false;
            }
            if(CatchProgress<1000) return false;
            LastFish=Hook;
            LastLength=CastLength;
            int i=(int)Hook-1;
            FishRecords[i]=Math.Max(FishRecords[i],LastLength);
            ClearLine();
            w.Timer=1;
            return true;
        }

        bool ValidLine()
        {
            if(FishRecords==null || FishRecords.Length!=4 || (uint)LastFish>4 || (uint)Hook>4) return false;
            for(int i=0;i<4;i++)
            {
                int cm=FishRecords[i];
                int min=Typical((FishKind)(i+1));
                if(cm!=0 && (LastFish==FishKind.None || cm<min || cm>min+24 || !OpenMeadow)) return false;
            }
            if(LastFish==FishKind.None ? LastLength!=0 :
                LastLength<Typical(LastFish) || LastLength>FishRecords[(int)LastFish-1]) return false;
            if(!FightingFish) return !Pulling && LineTicks==0 && ZoneSpeed==0 && ZoneHeight==0 && CatchProgress==0 && CastLength==0;
            return OpenMeadow && !HelpingVillage && !Independent && Reeling && ReelAttempt==0 &&
                (uint)LineTicks<FightLimit && CatchProgress is >0 and <1000 && ZoneSpeed is >=-32 and <=32 &&
                ZoneHeight>=ZoneRadius && ZoneHeight<=1000-ZoneRadius &&
                CastLength>=Typical(Hook) && CastLength<=Typical(Hook)+24 && (Hook!=FishKind.SilverTrout || SilverFly);
        }
    }
}
