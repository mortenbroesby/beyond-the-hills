using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        Texture2D tools,frameArt,stone;
        Font lettering;
        static readonly Color Ink=new Color32(32,20,16,255), Brass=new Color32(170,116,49,255);

        void LoadCarving()
        {
            stone=Resources.Load<Texture2D>("Stone");
            tools=Resources.Load<Texture2D>("Toolbar");
            frameArt=Resources.Load<Texture2D>("Frame");
            lettering=Resources.Load<Font>("BreeSerif-Regular");
        }

        // Original 1536 × 1024 artwork. The smallest panel is 312 wide.
        // Leave the knots, mushrooms, corner stones and centre rail at one scale.
        const float StoneScale=312f/1536;
        void StonePanel(Rect inside)
        {
            if(Event.current.type!=EventType.Repaint) return;
            var outer=new Rect(inside.x-22,inside.y-33,inside.width+44,inside.height+63);
            zones.Add(outer);
            Box(new Rect(inside.x-5,inside.y-10,inside.width+10,inside.height+19),
                new Color32(39,23,14,255),5);

            // Extend the uprights between the hanging leaves and the ferns.
            const float top=320, bottom=676;
            float y=outer.y+top*StoneScale;
            StoneRow(outer,outer.y,0,top);
            float extra=outer.height-stone.height*StoneScale;
            int pairs=CeilToInt(extra/(2*(bottom-top)*StoneScale));
            for(int i=0;i<pairs;i++)
            {
                float step=extra/(2*pairs);
                StoneRow(outer,y,top,step/StoneScale);
                StoneRow(outer,y+step,top+step/StoneScale,-step/StoneScale);
                y+=2*step;
            }
            StoneRow(outer,y,top,stone.height-top);
        }

        void StoneRow(Rect outer,float y,float v,float span)
        {
            // Mirror pairs meet at the same texel even when the last rock is
            // cropped. Signed source spans flip the art, never the GUI rect.
            const float join=594;
            float h=Abs(span)*StoneScale;
            float extra=(outer.width-stone.width*StoneScale)/2;
            float left=outer.x+join*StoneScale,right=outer.xMax-join*StoneScale;
            Sprite(new Rect(outer.x,y,left-outer.x,h),stone,new Rect(0,v,join,span));
            Sprite(new Rect(right,y,outer.xMax-right,h),stone,new Rect(stone.width-join,v,join,span));
            int pairs=CeilToInt(extra/(2*202*StoneScale));
            for(int i=0;i<pairs*2;i++)
            {
                float step=extra/(2*pairs);
                float from=i%2==0?0:step/StoneScale;
                float run=i%2==0?step/StoneScale:-step/StoneScale;
                Sprite(new Rect(left+i*step,y,step,h),stone,new Rect(join-from,v,-run,span));
                Sprite(new Rect(right-(i+1)*step,y,step,h),stone,new Rect(stone.width-join+from+run,v,-run,span));
            }
            float rail=(stone.width-2*join)*StoneScale;
            Sprite(new Rect(outer.center.x-rail/2,y,rail,h),stone,new Rect(join,v,stone.width-2*join,span));
        }

        void FramePanel(Rect r)
        {
            if(Event.current.type!=EventType.Repaint) return;
            const float cut=178;
            float corner=Min(26,r.height*.34f,r.width*.25f);
            float unit=corner/cut;
            Box(new Rect(r.x+5,r.y+5,r.width-10,r.height-10),Ink,3);

            // Tile the grain and brass together. Clip the last repeat on each
            // axis so even the long, low notification strip has round studs.
            float tileW=(frameArt.width-2*cut)*unit,tileH=(frameArt.height-2*cut)*unit;
            int cols=CeilToInt((r.width-2*corner)/tileW),rows=CeilToInt((r.height-2*corner)/tileH);
            for(int j=-1;j<=rows;j++)
            for(int i=-1;i<=cols;i++)
            {
                float x=i<0?r.x:i==cols?r.xMax-corner:r.x+corner+i*tileW;
                float y=j<0?r.y:j==rows?r.yMax-corner:r.y+corner+j*tileH;
                float w=i<0 || i==cols?corner:Min(tileW,r.xMax-corner-x);
                float h=j<0 || j==rows?corner:Min(tileH,r.yMax-corner-y);
                bool flipX=i>=0 && i<cols && i%2==1,flipY=j>=0 && j<rows && j%2==1;
                float u=i<0?0:i==cols || flipX?frameArt.width-cut:cut;
                float v=j<0?0:j==rows || flipY?frameArt.height-cut:cut;
                Sprite(new Rect(x,y,w,h),frameArt,new Rect(u,v,(flipX?-w:w)/unit,(flipY?-h:h)/unit));
            }
        }

        void Emblem(float x,float y,float side,int tile)
        {
            float pitch=tools.width/4f;
            var crop=new Rect(tile%4*pitch+2,tile/4*pitch+2,pitch-4,pitch-4);
            var tint=GUI.color;
            GUI.color=new Color(.07f,.035f,.015f,.68f);
            Sprite(new Rect(x-1,y+2,side+2,side+2),tools,crop);
            GUI.color=tint;
            Sprite(new Rect(x,y,side,side),tools,crop);
        }

        void Inset(Rect r,Color fill)
        {
            Box(r,Ink,5);
            Box(new Rect(r.x+1,r.y+1,r.width-2,r.height-3),Brass,4);
            Box(new Rect(r.x+2,r.y+2,r.width-4,r.height-5),fill,3);
            if(Event.current.type==EventType.Repaint)
            {
                // Grain cut from the same timber as the frame, at a constant pitch.
                var old=GUI.color;
                GUI.color=new Color(1,1,1,fill==Gold?.11f:.21f);
                for(float left=r.x+4;left<r.xMax-4;left+=136)
                {
                    float span=Min(136,r.xMax-4-left);
                    Sprite(new Rect(left,r.y+3,span,r.height-7),frameArt,new Rect(190,190,span*6,(r.height-7)*6));
                }
                GUI.color=old;
            }
            Box(new Rect(r.x+3,r.y+3,r.width-6,1),new Color(1,.93f,.65f,.4f),0);
        }

        bool Badge(float x,float y)
        {
            var r=new Rect(x,y,62,62);
            if(Event.current.type==EventType.Repaint) zones.Add(r);
            bool hot=r.Contains(Event.current.mousePosition) && !Input.touchSupported;
            Box(new Rect(x+2,y+5,58,58),new Color(0,0,0,.4f),29);
            Box(new Rect(x+2,y+2,58,58),Ink,29);
            Box(new Rect(x+4,y+4,54,54),hot?Cream:Brass,27);
            Box(new Rect(x+6,y+6,50,50),Pine,25);
            if(Personal && gardenTool==PlotKind.Walk) Portrait(town.Controlled,x+7,y+6,49);
            else Emblem(x+6,y+5,50,Personal ? GardenIcons[(int)gardenTool] : 15);
            return GUI.Button(r,GUIContent.none,GUIStyle.none);
        }

        bool Command(float x,float y,int tile,string title,bool selected=false)
        {
            Rect r=new Rect(x,y,80,68);
            bool hover=r.Contains(Event.current.mousePosition) && !Input.touchSupported;
            Inset(new Rect(x+3,y+1,74,66),selected?Moss:hover?Pine:Walnut);
            float size=hover ? 44 : 39;
            Emblem(r.center.x-size*.5f,y+24-size*.5f,size,tile);
            Label(x,y+43,r.width,22,title,15,true,selected ? Gold : Cream);
            return GUI.Button(r,GUIContent.none,GUIStyle.none);
        }
    }
}
