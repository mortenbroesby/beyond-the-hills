using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        const int QuickCount=6;
        // Grain is the largest stack. Larger values still display in full.
        static readonly string[] slotNumbers=new string[51];
        static string SlotNumber(int value) => (uint)value<slotNumbers.Length
            ? slotNumbers[value] ??= value.ToString() : value.ToString();
        Texture2D packArt,storageOre;

        static string ItemName(PackSlot item) => item.Empty ? "Empty" :
            item.Tool!=Gear.None ? (item.Iron ? "Iron " : item.Copper ? "Copper " : "")+item.Tool+ (item.Fit==Fitting.None ? "" : " · "+item.Fit) :
            item.IsBar ? "Iron bar" : item.IsOre ? "Iron ore" : item.Good>=Good.Copper ? item.Good+" ore" : item.Good.ToString();

        // PackTools rows follow the simulation's ingot and gem order.
        enum PackArt { Hammer, Pickaxe, Lantern, Ore, Iron, Copper, Brass, Gold,
            Quartz, Amethyst, Garnet, Aquamarine, Emerald, Sapphire, Planks, Stone }

        void PackPicture(PackArt art,float x,float y,float side,Color? tint=null)
        {
            if(!packArt) packArt=Resources.Load<Texture2D>("PackTools");
            int i=(int)art;
            float cell=packArt.width/4f;
            // Keep the handle tips and quartz points inside the crop at every mip.
            float top=(i/4) switch { 0=>0f, 1=>.255f, 2=>.5f, _=>.75f };
            float height=i<4 ? .254f : .246f;
            Sprite(new Rect(x,y,side,side),packArt,
                new Rect(i%4*cell+2,top*packArt.height,cell-4,height*packArt.height),tint);
        }

        void ItemPicture(PackSlot item,float x,float y,float side)
        {
            if(item.Empty) return;
            if(item.Tool==Gear.Axe) ActionIcon(x,y,side,MarkArt.Axe);
            else if(item.Tool==Gear.Hammer) PackPicture(PackArt.Hammer,x,y,side);
            else if(item.Tool==Gear.Pickaxe) PackPicture(PackArt.Pickaxe,x,y,side);
            else if(item.Tool==Gear.Lantern) PackPicture(PackArt.Lantern,x,y,side);
            else if(item.IsBar) PackPicture(PackArt.Iron,x,y,side);
            else if(item.IsOre) PackPicture(PackArt.Ore,x,y,side);
            else if(item.Good==Good.Plank) PackPicture(PackArt.Planks,x,y,side);
            else if(item.Good==Good.Stone) PackPicture(PackArt.Stone,x,y,side);
            else if(item.Good>=Good.Copper)
            {
                if(!storageOre) storageOre=Resources.Load<Texture2D>("StorageOre");
                float cell=storageOre.width/3f;
                int index=(int)item.Good-(int)Good.Copper;
                Sprite(new Rect(x,y,side,side),storageOre,new Rect(index*cell,0,cell,storageOre.height));
            }
            else if(item.Good!=Good.None) Icon(x,y,side,(int)item.Good-1);
        }

        bool ItemSlot(Worker w,int index,Rect r)
        {
            return DrawSlot(w.Slots[index],index,r,index==w.Selected,index==w.Equipped,true);
        }

        bool DrawSlot(PackSlot item,int index,Rect r,bool chosen,bool equipped,bool pack,bool interactive=true)
        {
            bool quick=pack && index<QuickCount;
            if(interactive) Well(r,chosen ? Moss : quick ? Pine : Walnut);
            else Outline(r,chosen ? Pine : Ink,chosen ? Gold : Line,12,chosen ? 3 : 1);
            float size=Min(r.width,r.height)-9;
            ItemPicture(item,r.center.x-size/2,r.center.y-size/2-1,size);
            if(quick)
            {
                if(!item.Empty) Box(new Rect(r.x+2,r.y+2,15,17),Ink,4);
                Label(r.x+(item.Empty ? 0 : 2),r.y+(item.Empty ? -1 : 1),item.Empty ? r.width : 15,
                    item.Empty ? r.height : 18,SlotNumber(index+1),item.Empty ? 17 : 13,true,chosen ? Gold : Cream);
            }
            if(item.Tool!=Gear.None)
            {
                if(item.Fit!=Fitting.None)
                {
                    Box(new Rect(r.x+2,r.y+2,17,17),Ink,4);
                    Label(r.x+2,r.y+1,17,17,item.Fit==Fitting.Brass ? "B" : "G",12,true,Gold);
                }
                if(item.Iron || item.Copper)
                {
                    Box(new Rect(r.xMax-20,r.y+2,18,18),Ink,5);
                    Label(r.xMax-20,r.y+1,18,18,item.Copper ? "Cu" : "Fe",13,true,Gold);
                }
                if(equipped) Box(new Rect(r.x+8,r.yMax-8,r.width-16,4),Gold,2);
            }
            else if(!item.Empty)
            {
                Box(new Rect(r.xMax-25,r.yMax-22,23,19),Ink,4);
                Label(r.xMax-25,r.yMax-23,23,20,SlotNumber(item.Count),15,true,Cream);
            }
            return interactive && ActionAt(r,quick ? "Slot "+SlotNumber(index+1) : null);
        }

        void QuickSelect(int index)
        {
            var w=town.Workers[town.Controlled];
            if(!town.SelectSlot(index)) { Notice("Finish your task before switching."); return; }
            var item=w.Slots[index];
            Notice(item.Tool==Gear.Lantern ? "Lantern equipped  ·  Sight 7 → 10 tiles" :
                item.Empty ? "Empty slot  ·  Move items here in Pack" :
                item.Tool!=Gear.None ? ItemName(item)+" equipped" : $"{ItemName(item)}  ·  {item.Count} in this stack");
        }

        float QuickPitch => narrow ? 45 : 52;
        float PackLeft => W-(narrow ? 109 : 127);
        float QuickStart()
        {
            var w=town.Workers[town.Controlled];

            int occupied=0;
            for(int i=0;i<QuickCount;i++) if(!w.Slots[i].Empty) occupied++;
            return PackLeft-occupied*QuickPitch-4;
        }

        float activityHeight;
        void QuickBar(string activity=null)
        {
            if(MeadowControls) { PersonalDock(activity); return; }
            var w=town.Workers[town.Controlled];
            float left=PackLeft,top=H-74,pitch=QuickPitch,start=QuickStart();
            float width=W-start-3;
            activityHeight=string.IsNullOrEmpty(activity) ? 0 : 42;
            float y=top-5-activityHeight;
            HudPanel(start-5,y,width,72+activityHeight,activityHeight);
            if(activityHeight>0) Label(start+1,y,width-12,activityHeight,activity,15,true,Cream);
            float next=start;
            for(int i=0;i<QuickCount;i++)
            {
                if(w.Slots[i].Empty) continue;
                if(ItemSlot(w,i,new Rect(next,top+4,pitch-1,54))) QuickSelect(i);
                next+=pitch;
            }
            if(CommandSlot(left,top,15,"Pack")) Open(Panel.Pack);
            if(CommandSlot(left+(narrow ? 49 : 58),top,7,"Tools")) orders=true;
        }

        bool CommandSlot(float x,float y,int icon,string title)
        {
            float width=fieldKit ? KitPitch-6 : narrow ? 48 : 56;
            var hit=new Rect(x,y,width,inlineWork || fieldKit ? 60 : narrow ? 58 : 64);
            ActionPlate(hit,hit.Contains(pointer),quiet:true);
            if(icon==15) ActionIcon(x+width/2-20,y,40,MarkArt.Pack);
            else Icon(x+width/2-17,y+1,34,icon);
            Label(x,y+34,width,22,title,title=="Actions" ? 13 : 14,true,Cream);
            return ActionAt(hit,title);
        }
    }
}
