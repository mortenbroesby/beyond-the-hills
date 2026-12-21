using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        const int DialSize=112;
        readonly Color32[] dialPixels=new Color32[DialSize*DialSize];
        Texture2D dial;
        int dialMark=-1,dialDay;

        // A brass bezel around a miniature fjord. Repaint only when the printed
        // time changes. One texture follows the player between roles and rooms.
        public Texture2D SkyClock()
        {
            if(!dial)
                dial=Keep(new Texture2D(DialSize,DialSize,TextureFormat.RGBA32,false)
                    {name="Valley sky clock",wrapMode=TextureWrapMode.Clamp});
            if(dialMark==town.ClockMark && dialDay==town.Day) return dial;
            dialDay=town.Day;
            dialMark=town.ClockMark;
            float hour=dialMark/6f;
            float rise=town.SunriseHour-3, set=town.SunsetHour-3;
            float day=InverseLerp(rise,set,hour);
            bool moon=town.MoonUp;
            float path=moon ? Repeat(hour-set,24)/(24-set+rise) : day;
            float sx=Lerp(-31,31,path),sy=4+21*Sin(PI*path);
            // Noon at the crown, then a short indigo night sector past sunset.
            float angle=(hour<9 ? Lerp(-135,0,hour/9) : Lerp(0,135,(hour-9)/15))*Deg2Rad;
            float dx=Sin(angle),dy=Cos(angle);
            Color32 brass=new(245,193,101,255),rim=new(99,55,33,255),ink=new(31,39,49,255);
            Color sky=moon ? new Color32(27,39,85,255) : new Color32(51,146,185,255);
            Color horizon=moon ? new Color32(107,121,178,255) : new Color32(183,225,222,255);
            if(!moon)
            {
                float glow=SmoothStep(0,1,Abs(day-.5f)*2);
                sky=Color.Lerp(sky,new Color32(139,76,108,255),glow);
                horizon=Color.Lerp(horizon,new Color32(255,154,65,255),glow);
            }
            for(int j=0;j<DialSize;j++)
            for(int i=0;i<DialSize;i++)
            {
                float x=i-55.5f,y=j-55.5f,r=x*x+y*y;
                if(r>55*55) continue;
                Color32 c;
                if(r>42*42)
                {
                    bool track=y>=-Abs(x);
                    float bearing=Atan2(x,y);
                    bool elapsed=track && bearing<=angle;
                    c=r>53*53 || r<44*44 ? rim : r>51*51 || r<45*45 ? brass :
                        elapsed ? new Color32(255,176,53,255) :
                        track && (bearing>(set-9)*9*Deg2Rad || bearing<(-135+15*rise)*Deg2Rad) ? new Color32(107,128,203,255) : ink;
                }
                else
                {
                    c=Color.Lerp(horizon,sky,Clamp01((y+7)/46));
                    if(moon && ((i*13+j*31)%229==0) && y>0) c=Color.white;
                    float u=x-sx,v=y-sy;
                    if(u*u+v*v<13*13)
                    {
                        if(!moon) c=u*u+v*v<10*10 ? new Color32(255,252,174,255) : new Color32(255,181,48,255);
                        else if((u-6)*(u-6)+(v-4)*(v-4)>11*11) c=new Color32(242,247,255,255);
                    }
                    float ridge=Max(1-Abs(x+23)*.69f,4-Abs(x-21)*.78f);
                    if(y<ridge) c=moon ? new Color32(53,67,108,255) : new Color32(71,112,129,255);
                    if(y<-12) c=moon ? new Color32(55,83,133,255) : new Color32(74,159,179,255);
                    if(y<-13 && Abs(u)<8 && j%6<2) c=moon ? Color.white : brass;
                    if(y<-30+Abs(x)*.40f || y<-18 && Abs(x)>26) c=new Color32(18,55,58,255);
                }
                // Arrow on the perimeter stays legible against either sky.
                float along=x*dx+y*dy,across=Abs(x*dy-y*dx);
                if(along>30 && across<(along-30)*.53f)
                    c=along<35 || across>(along-35)*.52f ? ink : new Color32(255,246,198,255);
                dialPixels[j*DialSize+i]=c;
            }
            dial.SetPixels32(dialPixels);
            dial.Apply(false);
            return dial;
        }
    }
}
