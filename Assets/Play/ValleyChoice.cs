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

        // Survey the starting district, including the bridge and the nearest
        // shelves. Each contour, the shading and the building checks use Rise.
        static Texture2D Survey(Valley map)
        {
            const int size=256;
            var image=new Texture2D(size,size,TextureFormat.RGBA32,true);
            var pixels=new Color32[size*size];
            for(int j=0;j<size;j++)
                for(int i=0;i<size;i++)
                {
                    float x=(i-size/2)/8f, z=(size/2-j)/8f;
                    int a=RoundToInt(x), b=RoundToInt(z);
                    int h=Town.Rise(map,a,b);
                    float noise=PerlinNoise(31+x*.25f,42+z*.25f);
                    float grit=PerlinNoise(i*.31f,j*.31f);
                    var meadow=Color.Lerp(new Color32(80,127,59,255),new Color32(223,201,107,255),noise);
                    var wood=Color.Lerp(new Color32(23,66,57,255),new Color32(69,117,72,255),grit);
                    float trees=SmoothStep(0,1,InverseLerp(.4f,.72f,PerlinNoise(x*.16f+7,z*.16f+9)+.2f*(grit-.5f)));
                    var high=map==Valley.Pine ? wood : (Color)new Color32(206,168,112,255);
                    Color shade=Color.Lerp(meadow,high,h*.19f);
                    shade=Color.Lerp(shade,wood,trees*.82f*Clamp01((x*x+z*z-6)/18));
                    int slope=Town.Rise(map,a+1,b)+Town.Rise(map,a,b+1)-Town.Rise(map,a-1,b)-Town.Rise(map,a,b-1);
                    shade*=.9f+.2f*grit+.13f*slope;
                    if(h>Town.Rise(map,a-1,b) && x-a<-.38f || h>Town.Rise(map,a,b-1) && z-b<-.38f)
                        shade*=.69f;
                    float water=Abs(x-Town.CrossingX)+.22f*(grit-.5f);
                    if(water<1.46f) shade=new Color32(218,204,147,255);
                    if(water<1.12f) shade=Color.Lerp(new Color32(44,100,121,255),new Color32(114,204,201,255),grit);
                    if(Abs(z)<.5f && water<2) shade=Abs(z)<.36f ? new Color32(177,113,66,255) : Ink;
                    shade.a=1;
                    pixels[j*size+i]=shade;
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
                float span=narrow ? Min(111,h-16) : w-18;
                var area=new Rect(r.x+9,narrow ? r.center.y-span/2 : r.y+10,span,narrow ? span : 151);
                Box(new Rect(area.x-2,area.y-2,area.width+4,area.height+4),Brass,3);
                GUI.DrawTexture(area,surveys[i]);
                Emblem(area.center.x-18,area.center.y-18,36,7);
                float left=narrow ? area.xMax+6 : r.x, top=narrow ? r.center.y-48 : r.y+167;
                float textWidth=narrow ? r.xMax-left-6 : w;
                Label(left,top,textWidth,30,ValleyName(map),21,true,Gold);
                string benefit=i==0 ? "Wide, level fields" : i==1 ? "3 extra logs" : "2 extra stone";
                string cost=i==0 ? "Standard supplies" : i==1 ? "Narrow terraces" : "Uphill from the bridge";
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
