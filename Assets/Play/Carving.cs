using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        Texture2D tools,frameArt,stone,carved;
        Font lettering;
        static readonly Color Ink=new Color32(32,20,16,255), Brass=new Color32(170,116,49,255);

        void LoadCarving()
        {
            stone=Resources.Load<Texture2D>("Stone");
            carved=Resources.Load<Texture2D>("Carved");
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
            // Keep the frame visible. Feather all four edges into the surround.
            Sprite(inside,carved,new Rect(0,504,1024,516));
        }

        // A painted headboard. Keep the two leaf sprays away from long titles.
        void Lintel(float x,float y,float width)
        {
            if(Event.current.type!=EventType.Repaint) return;
            float w=Min(width-100,426),left=x+(width-w)*.5f;
            float end=Clamp((w-178)*.5f,22,82);
            Sprite(new Rect(left+end-1,y,w-2*end+2,48),carved,new Rect(142,402,396,96));
            Sprite(new Rect(left,y,end,48),carved,new Rect(2,402,142,96));
            Sprite(new Rect(left+w-end,y,end,48),carved,new Rect(536,402,142,96));
        }

        // Recessed fillet with a short polished centre.
        void Inlay(float x,float y,float width)
        {
            if(Event.current.type!=EventType.Repaint) return;
            float mid=x+width*.5f;
            Box(new Rect(x,y-1,width,3),Ink,0);
            Box(new Rect(x,y,width,1),Brass,0);
            Box(new Rect(mid-14,y-1,28,2),Gold,1);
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

        // Tools/carve-controls.py lays out slate, highlight, primary, warning and shadow.
        static int Finish(Color fill) => fill==Pine ? 0 : fill==Moss ? 1 : fill==Gold ? 2 : fill==Walnut ? 3 : 4;

        void Well(Rect r,Color fill,int index)
        {
            if(Event.current.type!=EventType.Repaint) return;
            Sprite(r,carved,new Rect(688+112*(index%3),2+100*Finish(fill),100,96));
        }

        // Clip the same 24 source pixels from either end as the retained dialogs.
        // Overlap the centre slightly to avoid seams at fractional scales.
        void PaintedFace(Rect r,int row)
        {
            float v=2+row*100;
            if(r.width<=r.height*1.35f)
            {
                Sprite(r,carved,new Rect(2,v,100,96));
                return;
            }
            float cap=Min(14,r.height*.25f);
            Sprite(new Rect(r.x+cap-1,r.y,r.width-2*cap+2,r.height),carved,new Rect(322,v,340,96));
            Sprite(new Rect(r.x,r.y,cap,r.height),carved,new Rect(300,v,24,96));
            Sprite(new Rect(r.xMax-cap,r.y,cap,r.height),carved,new Rect(660,v,24,96));
        }

        void Inset(Rect r,Color fill)
        {
            if(Event.current.type!=EventType.Repaint) return;
            if(fill==Cream) { Box(r,Cream,4); return; }
            if(fill==Gold) { Box(r,new Color32(217,194,146,255),4); return; }
            if(r.height>=90)
            {
                bool hot=fill==Moss;
                Box(r,hot ? Gold : new Color32(88,111,135,255),5);
                Box(new Rect(r.x+1,r.y+1,r.width-2,r.height-2),
                    hot ? new Color32(53,80,106,255) : new Color32(37,52,71,255),4);
                return;
            }
            if(fill==Walnut)
            {
                Box(r,new Color32(36,47,59,255),5);
                return;
            }
            PaintedFace(r,Finish(fill));
        }

        void ToolFace(Rect r,bool hot,bool selected=false)
        {
            if(Event.current.type!=EventType.Repaint) return;
            Box(r,selected ? Gold : hot ? Cream : new Color32(75,101,110,255),4);
            float edge=selected ? 2 : 1;
            var inner=new Rect(r.x+edge,r.y+edge,r.width-2*edge,r.height-2*edge);
            Sprite(inner,carved,new Rect(20,selected ? 220 : hot ? 120 : 20,64,60));
        }

        bool Command(float x,float y,int tile,string title,PlotKind? work=null)
        {
            Rect r=new Rect(x,y,80,68);
            bool hover=r.Contains(Event.current.mousePosition) && !Input.touchSupported;
            ToolFace(new Rect(x+3,y+1,74,66),hover,work==gardenTool);
            float size=hover ? 44 : 39;
            float left=r.center.x-size*.5f,top=y+24-size*.5f;
            if(work==PlotKind.Sapling) Sprite(new Rect(left,top,size,size),nordic,ValleyWorld.Nordic[5]);
            else if(work==PlotKind.Fell) Icon(left,top,size,0);
            else if(work==PlotKind.Stone) Icon(left,top,size,10);
            else Emblem(left,top,size,tile);
            Label(x,y+43,r.width,22,title,15,true,work==gardenTool ? Gold : Cream);
            return GUI.Button(r,GUIContent.none,GUIStyle.none);
        }
    }
}
