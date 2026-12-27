using System;

namespace Hills
{
    public enum FishKind { None, Perch, Pike, Trout, SilverTrout }

    public partial class Town
    {
        public FishKind Hook, LastFish;
        public int LineTicks, Tension, LineOut, CastLength, LastLength;
        public bool Pulling;
        public int[] FishRecords=new int[4];
        public bool FightingFish => Hook!=FishKind.None;
        public bool CanLongCast => OpenMeadow && Reeling && !FightingFish && !HelpingVillage &&
            !Independent && ReelAttempt==0;
        public bool RunningFish => FightingFish && (LineTicks+12)%(62-(int)Hook*6)<8+(int)Hook*2;
        public static string FishName(FishKind fish) => fish==FishKind.SilverTrout ? "Silver trout" : fish.ToString();
        static int Typical(FishKind fish) => fish switch { FishKind.Perch=>18, FishKind.Pike=>47, FishKind.Trout=>27, _=>36 };
        public string LastQuality => (LastLength-Typical(LastFish)) switch { >=16=>"Trophy", >=9=>"Fine", _=>"Common" };
        public string FishReport => $"{FishName(LastFish)} · {LastLength} cm · {LastQuality}";

        public bool LongCast()
        {
            if(!CanLongCast) return false;
            bool rain=WeatherToday==Weather.Rain;
            bool dusk=Hour>=17 && Hour<21, dawn=Hour>=4 && Hour<8;
            Hook=!ReelReady ? FishKind.Perch :
                SilverFly && (dawn || dusk || rain) ? FishKind.SilverTrout :
                dawn || rain ? FishKind.Trout : dusk ? FishKind.Pike : FishKind.Perch;
            int precision=Math.Max(0,CatchMargin-Math.Abs(FloatPosition-ReelTarget));
            CastLength=Typical(Hook)+precision*2+(Day+Minute+ReelTicks)%9;
            LineOut=48+8*(int)Hook-4*RodTier;
            Tension=38;
            Pulling=true;
            return true;
        }

        void ClearLine()
        {
            Hook=FishKind.None;
            Tension=LineOut=LineTicks=CastLength=0;
            Pulling=false;
        }

        bool FightTick(Worker w)
        {
            bool run=RunningFish;
            Tension+=Pulling ? run ? 3 : 1 : run ? -1 : -2;
            if(Pulling && !run) LineOut--;
            if(++LineTicks>=480 || Tension<=0 || Tension>=100)
            {
                StopFishing();
                return false;
            }
            if(LineOut>0) return false;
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
            if(!FightingFish) return !Pulling && LineTicks==0 && Tension==0 && LineOut==0 && CastLength==0;
            return OpenMeadow && !HelpingVillage && !Independent && Reeling && ReelAttempt==0 &&
                (uint)LineTicks<480 && Tension is >0 and <100 && LineOut>0 && LineOut<=48+8*(int)Hook &&
                CastLength>=Typical(Hook) && CastLength<=Typical(Hook)+24 && (Hook!=FishKind.SilverTrout || SilverFly);
        }
    }
}
