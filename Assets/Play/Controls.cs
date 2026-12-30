using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        Texture2D tools,fjordActions,mapIcon;
        enum MarkArt { Pack, Journal, Axe, Fish, Cook, Seed, Door, Work, Home, Wheat, Logs, Anvil, Bell, Bridge, Road, Power }

        void ActionIcon(float x,float y,float side,MarkArt mark)
        {
            // The hand-painted cutouts follow slightly different column edges on each row.
            int tile=(int)mark;
            float pitch=fjordActions.width/4f;
            float u=pitch/313.5f;
            float left=tile%4*pitch,top=tile/4*pitch;
            if(mark==MarkArt.Bridge) left-=12*u;
            if(mark==MarkArt.Fish || mark==MarkArt.Work || mark==MarkArt.Anvil) left-=3*u;
            if(tile>=(int)MarkArt.Bell) top-=16*u;
            if(tile>=(int)MarkArt.Home && tile<(int)MarkArt.Bell) top-=9*u;
            var region=new Rect(left+2*u,top+2*u,pitch-4*u,pitch-4*u);
            Sprite(new Rect(x,y,side,side),fjordActions,region);
        }
        Font lettering, titleFont;
        static readonly Color Ink=new Color32(10,24,38,255), Brass=new Color32(218,176,107,255),
            Surface=new Color32(13,30,46,242), Line=new Color32(117,137,150,255),
            Selected=new Color32(48,82,107,255), Warning=new Color32(106,44,43,255);

        void LoadControls()
        {
            tools=Illustration("Toolbar",t=>tools=t);
            fjordActions=Illustration("FjordActions",t=>fjordActions=t);
            mapIcon=Resources.Load<Texture2D>("MapIcon");
            titleFont=Resources.Load<Font>("BreeSerif-Regular");
            lettering=Resources.Load<Font>("Lato-Medium");
        }

        void PanelSurface(Rect inside)
        {
            float padding=Min(12,Max(4,inside.x-4));
            var outer=new Rect(inside.x-padding,inside.y-10,inside.width+2*padding,inside.height+20);
            zones.Add(outer);
            PanelBorder(outer);
        }

        void Rule(float x,float y,float width) => Box(new Rect(x,y,width,1),Brass,0);

        static int VillageTile(MapCommand command) => command switch {
            MapCommand.Sculpt=>1,
            MapCommand.Build=>0,     // Hammer
            MapCommand.People=>2,    // Neighbours
            MapCommand.Overview=>3,  // Scroll
            MapCommand.More=>13,     // Village services
            _=>throw new System.ArgumentOutOfRangeException(nameof(command))
        };

        Rect EmblemRegion(int tile)
        {
            float pitch=tools.width/4f;
            return new Rect(tile%4*pitch+2,tile/4*pitch+2,pitch-4,pitch-4);
        }

        void Emblem(float x,float y,float side,int tile) =>
            Sprite(new Rect(x,y,side,side),tools,EmblemRegion(tile));

        bool SettingsCog(float x,float y,bool grouped=false)
        {
            var hit=new Rect(x,y,48,48);
            bool hot=hit.Contains(pointer);
            if(!grouped) Outline(hit,hot ? Moss : Surface,hot ? Gold : Brass,24,2);
            else if(hot) Box(hit,Moss,18);
            Emblem(x+7,y+7,34,14);
            if(!ActionAt(hit,"Settings")) return false;
            Settings();
            return true;
        }

        void Well(Rect r,Color fill)
        {
            bool selected=fill==Moss;
            Outline(r,selected ? Selected : fill==Pine ? Pine : Ink,selected ? Gold : Line);
        }

        void Inset(Rect r,Color fill)
        {
            if(fill==Cream || fill==Gold) Box(r,fill,Min(16,r.height/2));
            else Outline(r,fill==Walnut ? Ink : fill,fill==Moss ? Gold : Line);
        }

        void ToolFace(Rect r,bool hot,bool selected=false) =>
            ActionPlate(r,hot,quiet:!selected);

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
