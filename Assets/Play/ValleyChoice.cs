using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        Valley chosenValley;
        readonly Texture2D[] surveys=new Texture2D[3];

        static string ValleyName(Valley map) => map switch {
            Valley.Meadow=>"River Meadow", Valley.Pine=>"Pine Steps", _=>"Stone Crown"
        };

        // Rasterise the camera's X+Z / X-Z bearings from back to front.
        static Texture2D Survey(Valley map)
        {
            const int w=512,h=336;
            var t=new Town {Map=map};
            var image=new Texture2D(w,h,TextureFormat.RGBA32,true);
            var pixels=new Color32[w*h];
            var random=new System.Random(701+(int)map);
            void Dot(int x,int y,Color colour)
            {
                if(x<0 || y<0 || x>=w || y>=h) return;
                colour.a=1;
                pixels[y*w+x]=colour;
            }
            for(int d=248;d>=-248;d--)
            {
                int span=248-Abs(d);
                for(int u=-span;u<=span;u++)
                {
                    float x=(u+d)/6f,z=(u-d)/6f;
                    int a=RoundToInt(x),b=RoundToInt(z);
                    int level=t.Rise(a,b);
                    int i=256+u, y=RoundToInt(167+d*.55f+level*2.35f);
                    float grit=(float)random.NextDouble();
                    float noise=PerlinNoise(31+x*.15f,42+z*.15f);
                    float slope=t.Rise(a-1,b)-t.Rise(a+1,b);
                    int water=Min(t.SeaDistance(a,b),Abs(a-t.RiverX(b))-t.HalfWidth(b));
                    float forest=PerlinNoise(19+x*.08f,8+z*.08f);
                    Color grass=Color.Lerp(new Color32(93,138,63,255),new Color32(234,197,99,255),noise);
                    Color pine=Color.Lerp(new Color32(22,72,65,255),new Color32(87,138,75,255),noise);
                    Color ground=Color.Lerp(grass,pine,SmoothStep(0,1,InverseLerp(.36f,.68f,forest+(map==Valley.Pine ? .17f : 0))));
                    ground=Color.Lerp(ground,new Color32(126,127,122,255),Clamp01((level-6)*.083f));
                    ground=Color.Lerp(ground,new Color32(224,238,238,255),Clamp01((level+noise*5-22)*.18f));
                    ground*=.95f+.14f*grit+.18f*slope;
                    if(water==1) ground=new Color32(207,187,124,255);
                    if(water<=0) ground=Color.Lerp(new Color32(23,105,143,255),new Color32(107,213,218,255),grit*.65f);
                    if(t.SeaDistance(a,b)<0) ground=Color.Lerp(ground,new Color32(17,58,98,255),Clamp01(-water*.14f));
                    if(d<=0 && Abs(u)==span)
                        for(int k=1;k<=level*2.35f+17;k++)
                            Dot(i,y-k,new Color(.42f,.29f,.19f)*(u<0 ? .8f : 1.24f)*(.72f+.24f*grit+.18f*Cos(k*.7f)));
                    for(int k=3;k>=0;k--) Dot(i,y-k,ground*(k>1 ? .66f : 1));
                    if(water>1 && level<22 && grit<.018f && forest>(map==Valley.Pine ? .35f : .53f))
                    {
                        int size=random.Next(5,14);
                        for(int k=0;k<size;k++)
                            for(int m=-(size-k)/4;m<=(size-k)/4;m++)
                                Dot(i+m,y+k,pine*(m<0 ? 1.35f : .52f));
                    }
                }
            }
            image.SetPixels32(pixels);
            image.Apply(true,true);
            return image;
        }

        void ChooseValley()
        {
            float width=narrow ? 328 : Min(846,W-68);
            float height=narrow ? Min(586,H-76) : 426;
            float x=(W-width)/2,y=(H-height)/2;
            StonePanel(new Rect(x,y,width,height));
            Label(x,y,width,40,"Choose a valley",26,true,Gold);
            Label(x,y+39,width,25,"Tap a map to choose your role",16);
            for(int i=0;i<3;i++)
            {
                var map=(Valley)i;
                float w=narrow ? width-8 : width/3-8, h=narrow ? (height-125)/3-5 : 295;
                var r=new Rect(x+4+(narrow ? 0 : i*width/3),y+69+(narrow ? i*(h+5) : 0),w,h);
                bool hot=!Input.touchSupported && r.Contains(Event.current.mousePosition);
                Inset(r,hot ? Moss : Pine);
                if(!surveys[i]) surveys[i]=Survey(map);
                float span=narrow ? Min(134,h-10) : w-18;
                var area=new Rect(r.x+9,narrow ? r.center.y-span*.33f : r.y+10,span,span*.66f);
                GUI.DrawTexture(area,surveys[i]);
                Emblem(area.center.x-12,area.center.y-17,24,7);
                float left=narrow ? area.xMax+6 : r.x, top=narrow ? r.center.y-48 : r.y+182;
                float textWidth=narrow ? r.xMax-left-6 : w;
                Label(left,top,textWidth,30,ValleyName(map),21,true,Gold);
                string benefit=i==0 ? "Wide, level fields" : i==1 ? "3 extra logs" : "2 extra stone";
                string cost=i==0 ? "Standard supplies" : i==1 ? "Narrow terraces" : "Hills, river & sea";
                Label(left,top+34,textWidth,26,benefit,17,true);
                Label(left,top+61,textWidth,29,cost,16);
                if(GUI.Button(r,GUIContent.none,GUIStyle.none))
                {
                    chosenValley=map;
                    Open(Panel.Roles);
                    return;
                }
            }
            if(Button(W/2-68,y+height-49,136,"Back",size:16)) Back();
        }
    }
}
