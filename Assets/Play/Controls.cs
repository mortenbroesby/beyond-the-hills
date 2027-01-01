using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        Texture2D toolbar,actionsSheet,fieldActions,mapIcon,walkingBoot,runaPaces;
        Texture2D tools => toolbar??=Illustration("Toolbar",t=>toolbar=t);
        Texture2D fjordActions => actionsSheet??=Illustration("FjordActions",t=>actionsSheet=t);
        enum MarkArt {
            // FjordActions
            Pack, Journal, Axe, Fish, Cook, Seed, Door, Work, Home, Wheat, Logs, Anvil, Bell, Bridge, Road, Power,
            // FieldActions
            Fire, Tent, Bed, Chest, Boulder, Hoe, Sapling, Spade, Gather, Mastery, Mine, Compass, Tools, Hall, Meal, Bread,
            // Reuse the original equipment and stock pictures.
            Boot, Pickaxe, Planks, Hammer, Handcart
        }

        void ActionIcon(float x,float y,float side,MarkArt mark)
        {
            switch(mark)
            {
                case MarkArt.Boot: Emblem(x,y,side,4); return;
                case MarkArt.Pickaxe: PackPicture(PackArt.Pickaxe,x,y,side); return;
                case MarkArt.Hammer: PackPicture(PackArt.Hammer,x,y,side); return;
                case MarkArt.Handcart: HarvestIcon(new Rect(x,y,side,side),15); return;
                case MarkArt.Planks: PackPicture(PackArt.Planks,x,y,side); return;
            }
            if(mark>=MarkArt.Fire)
            {
                fieldActions??=Illustration("FieldActions",t=>fieldActions=t);
                int index=(int)mark-(int)MarkArt.Fire;
                float cell=fieldActions.width/4f;
                // Keep bilinear samples inside each cutout, including the 512px Web preview.
                float inset=cell*.01f;
                Sprite(new Rect(x,y,side,side),fieldActions,
                    new Rect(index%4*cell+inset,index/4*cell+inset,cell-2*inset,cell-2*inset));
                return;
            }
            Sprite(new Rect(x,y,side,side),fjordActions,FjordRegion(mark));
        }

        Rect FjordRegion(MarkArt mark)
        {
            // The hand-painted cutouts follow slightly different column edges on each row.
            int tile=(int)mark;
            float pitch=fjordActions.width/4f;
            float u=pitch/313.5f;
            float left=tile%4*pitch,top=tile/4*pitch;
            // The bell ends at 278 and the bridge starts at 304 on the 1254px sheet.
            // Keep each square inside the gutter, including on the Web preview.
            if(mark==MarkArt.Bell) return new Rect(2*u,930*u,294*u,294*u);
            if(mark==MarkArt.Bridge) return new Rect(296*u,925*u,326*u,326*u);
            if(mark==MarkArt.Fish || mark==MarkArt.Work || mark==MarkArt.Anvil) left-=3*u;
            if(tile>=(int)MarkArt.Bell) top-=16*u;
            if(tile>=(int)MarkArt.Home && tile<(int)MarkArt.Bell) top-=9*u;
            return new Rect(left+2*u,top+2*u,pitch-4*u,pitch-4*u);
        }
        Font lettering, titleFont;
        static readonly Color Ink=new Color32(10,24,38,255), Brass=new Color32(218,176,107,255),
            Surface=new Color32(13,30,46,242), Line=new Color32(117,137,150,255),
            Selected=new Color32(48,82,107,255), Warning=new Color32(120,60,64,255);

        void LoadControls()
        {
            runaPaces=Resources.Load<Texture2D>("RunaPaces");
            walkingBoot=Resources.Load<Texture2D>("WalkingBoot");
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

        void ToolFace(Rect r,bool hot,bool selected=false)
        {
            ActionPlate(r,hot,quiet:!selected);
            if(selected) Outline(new Rect(r.x+2,r.y+1,r.width-4,r.height-5),Color.clear,Gold,9,2);
        }

        void LandIcon(PlotKind kind,float x,float y,float side)
        {
            switch(kind)
            {
                case PlotKind.Flowers: Emblem(x,y,side,8); return;
                case PlotKind.Fence: Emblem(x,y,side,9); return;
                case PlotKind.Stone: HarvestIcon(new Rect(x,y,side,side),10); return;
            }
            ActionIcon(x,y,side,kind switch {
                PlotKind.Walk=>MarkArt.Boot, PlotKind.Plant=>MarkArt.Seed, PlotKind.Harvest=>MarkArt.Work,
                PlotKind.Clear=>MarkArt.Spade, PlotKind.Sapling=>MarkArt.Sapling,
                PlotKind.Fell=>MarkArt.Axe, PlotKind.Gather=>MarkArt.Gather,
                PlotKind.Hoe=>MarkArt.Hoe, PlotKind.Break=>MarkArt.Boulder,
                _=>throw new System.ArgumentOutOfRangeException(nameof(kind))
            });
        }

        bool Command(float x,float y,PlotKind kind,string title,bool selectable=true)
        {
            Rect r=new Rect(x,y,80,68);
            bool hover=r.Contains(pointer) && !Input.touchSupported;
            ToolFace(new Rect(x+3,y+1,74,66),hover,selectable && kind==gardenTool);
            float size=hover ? 44 : 39;
            float left=r.center.x-size*.5f,top=y+24-size*.5f;
            LandIcon(kind,left,top,size);
            Label(x,y+43,r.width,22,title,15,true,selectable && kind==gardenTool ? Gold : Cream);
            return ActionAt(r,title);
        }
    }
}
