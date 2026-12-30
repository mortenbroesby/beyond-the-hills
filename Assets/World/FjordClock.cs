using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        FjordClock fjord;
        public Texture2D FieldClock()
        {
            fjord??=new FjordClock(Keep(new Texture2D(FjordClock.Width,FjordClock.Height,TextureFormat.RGBA32,false)
                {name="Field clock",wrapMode=TextureWrapMode.Clamp}));
            return fjord.Draw(town);
        }

        // Two layers in register. Sample the painted shore once, then move light behind it.
        sealed class FjordClock
        {
            public const int Width=208,Height=80;
            readonly Texture2D image;
            readonly Color32[] pixels=new Color32[Width*Height];
            readonly Color[] shore=new Color[Width*Height];
            readonly float[] distance=new float[Width*Height];
            readonly float[] shade=new float[Width];
            int lastTick=-1,lastDay;

            public FjordClock(Texture2D target)
            {
                image=target;
                var paint=Resources.Load<Texture2D>("FjordShore");
                for(int x=0;x<Width;x++)
                {
                    shade[x]=SmoothStep(0,.96f,InverseLerp(51,126,x));
                    for(int y=0;y<Height;y++)
                    {
                        int i=y*Width+x;
                        shore[i]=paint.GetPixelBilinear((x+.5f)/Width,(y+.5f)/Height);
                        float u=Max(0,Abs(x+.5f-Width/2)-Width/2+16);
                        float v=Max(0,Abs(y+.5f-Height/2)-Height/2+16);
                        distance[i]=16-Sqrt(u*u+v*v);
                    }
                }
            }

            public Texture2D Draw(Town town)
            {
                if(town.DayTick==lastTick && town.Day==lastDay) return image;
                lastTick=town.DayTick;
                lastDay=town.Day;
                float progress=(float)lastTick/(Town.DaySeconds*20);
                float hour=3+24*progress;
                // Include tomorrow's dawn before the 03:00 calendar boundary.
                float rise=town.SunriseHour,set=town.SunsetHour;
                float horizon=Max(Min(hour-rise,set-hour),hour-24-town.TomorrowSunriseHour);
                float light=SmoothStep(0,1,InverseLerp(-1.6f,.8f,horizon));
                float noon=SmoothStep(0,1,InverseLerp(0,4,horizon));
                Color zenith=Color.Lerp(new Color32(14,24,66,255),Color.Lerp(new Color32(119,88,133,255),new Color32(49,134,182,255),noon),light);
                Color haze=Color.Lerp(new Color32(89,106,167,255),Color.Lerp(new Color32(255,154,70,255),new Color32(206,239,244,255),noon),light);
                Color tint=Color.Lerp(new Color(.29f,.42f,.72f),Color.Lerp(new Color(1,.78f,.69f),Color.white,noon),light);
                bool moon=horizon<0;
                float path=moon ? Repeat(hour-12,24)/24 : InverseLerp(rise,set,hour);
                float sx=moon ? 4+92*path : 19+62*path;
                float sy=moon ? 52+8*Sin(PI*path) : 33+30*Sin(PI*path);
                float strength=SmoothStep(0,1,Abs(horizon));
                Color disc=moon ? new Color32(245,248,255,255) : new Color32(255,246,170,255);
                Color glow=moon ? new Color32(120,169,231,255) : new Color32(255,185,69,255);
                Color ink=new Color32(9,30,48,255),brass=new Color32(234,184,100,255);
                for(int y=0;y<Height;y++)
                {
                    Color sky=Color.Lerp(haze,zenith,InverseLerp(31,83,y));
                    for(int x=0;x<Width;x++)
                    {
                        int i=y*Width+x;
                        float edge=distance[i];
                        if(edge<=0) continue;
                        Color c=shore[i]*tint;
                        float dx=x-sx,dy=y-sy;
                        if(shore[i].a<1)
                        {
                            float r=dx*dx+dy*dy;
                            Color back=Color.Lerp(sky,glow,strength*.75f/(1+r/240));
                            back=Color.Lerp(back,disc,strength*InverseLerp(84,58,r));
                            c=Color.Lerp(back,c,shore[i].a);
                        }
                        if(y<12 && y%3==1 && x>34)
                            c=Color.Lerp(c,disc,.6f*strength/(1+dx*dx/100));
                        c=Color.Lerp(c,ink,shade[x]);
                        // Ivory marker travels along the top edge of the sky.
                        if(y>=68 && y<=76)
                        {
                            float marker=Clamp01((y-67)*.59f+.5f-Abs(x-16-progress*78));
                            c=Color.Lerp(c,new Color32(255,247,211,255),marker*Clamp01(Min(progress,1-progress)*60));
                        }
                        c=Color.Lerp(brass,c,InverseLerp(1.3f,2.4f,edge));
                        c.a=Clamp01(edge);
                        pixels[i]=c;
                    }
                }
                image.SetPixels32(pixels);
                image.Apply(false);
                return image;
            }
        }
    }
}
