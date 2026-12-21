using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        Texture2D tools;
        Font lettering, titleFont;
        static readonly Color Ink=new Color32(15,26,29,255), Brass=new Color32(150,134,99,255),
            Surface=new Color32(22,39,42,252), Line=new Color32(84,108,105,255),
            Selected=new Color32(46,85,81,255), Warning=new Color32(89,47,45,255);

        void LoadControls()
        {
            tools=Resources.Load<Texture2D>("Toolbar");
            titleFont=Resources.Load<Font>("BreeSerif-Regular");
            lettering=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        void PanelSurface(Rect inside)
        {
            float padding=Min(12,Max(4,inside.x-4));
            var outer=new Rect(inside.x-padding,inside.y-10,inside.width+2*padding,inside.height+20);
            zones.Add(outer);
            Outline(outer,Surface,Brass);
        }

        void Rule(float x,float y,float width) => Box(new Rect(x,y,width,1),Brass,0);

        void Emblem(float x,float y,float side,int tile)
        {
            float pitch=tools.width/4f;
            var crop=new Rect(tile%4*pitch+2,tile/4*pitch+2,pitch-4,pitch-4);
            Sprite(new Rect(x,y,side,side),tools,crop);
        }

        void Well(Rect r,Color fill)
        {
            bool selected=fill==Moss;
            Outline(r,selected ? Selected : fill==Pine ? Pine : Ink,selected ? Gold : Line);
        }

        void Inset(Rect r,Color fill)
        {
            if(fill==Cream || fill==Gold) Box(r,fill,2);
            else Outline(r,fill==Walnut ? Ink : fill,fill==Moss ? Gold : Line);
        }

        void ToolFace(Rect r,bool hot,bool selected=false) =>
            Outline(r,selected ? Selected : hot ? Moss : Pine,selected || hot ? Gold : Line);

        bool Command(float x,float y,int tile,string title,PlotKind? work=null)
        {
            Rect r=new Rect(x,y,80,68);
            bool hover=r.Contains(pointer) && !Input.touchSupported;
            ToolFace(new Rect(x+3,y+1,74,66),hover,work==gardenTool);
            float size=hover ? 44 : 39;
            float left=r.center.x-size*.5f,top=y+24-size*.5f;
            if(work==PlotKind.Sapling) Sprite(new Rect(left,top,size,size),nordic,ValleyWorld.Nordic[5]);
            else if(work==PlotKind.Fell) Icon(left,top,size,0);
            else if(work==PlotKind.Stone) Icon(left,top,size,10);
            else Emblem(left,top,size,tile);
            Label(x,y+43,r.width,22,title,15,true,work==gardenTool ? Gold : Cream);
            return ActionAt(r,title);
        }
    }
}
