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
        Texture2D packArt;

        static string ItemName(PackSlot item) => item.Empty ? "Empty" :
            item.Tool!=Gear.None ? (item.Iron ? "Iron " : item.Copper ? "Copper " : "")+item.Tool+ (item.Fit==Fitting.None ? "" : " · "+item.Fit) :
            item.IsBar ? "Iron bar" : item.IsOre ? "Iron ore" : item.Good>=Good.Copper ? item.Good+" ore" : item.Good.ToString();

        void ItemPicture(PackSlot item,float x,float y,float side)
        {
            if(item.Empty) return;
            if(item.Tool==Gear.Lantern)
            {
                float u=side/20;
                void Bar(float a,float b,float w,float h,Color color) =>
                    Box(new Rect(x+a*u,y+b*u,w*u,h*u),color,1);
                Bar(7,1,6,6,Brass);
                Bar(8,2,4,4,Ink);
                Bar(4,6,12,12,Ink);
                Bar(6,7,8,9,Gold);
                Bar(9,9,2,6,Cream);
                Bar(3,5,14,2,Brass);
                Bar(3,16,14,2,Brass);
            }
            else if(item.Tool==Gear.Axe) ActionIcon(x,y,side,MarkArt.Axe);
            else if(item.IsBar)
            {
                Box(new Rect(x+side*.08f,y+side*.36f,side*.84f,side*.36f),new Color32(86,109,129,255),4);
                Box(new Rect(x+side*.14f,y+side*.28f,side*.72f,side*.24f),new Color32(205,220,231,255),3);
            }
            else if(item.Good>=Good.Copper)
            {
                if(item.Good!=Good.Copper)
                {
                    bool gold=item.Good==Good.Gold;
                    Box(new Rect(x+side*.1f,y+side*.32f,side*.8f,side*.54f),gold ? Brass : new Color32(102,131,152,255),7);
                    Box(new Rect(x+side*.22f,y+side*.16f,side*.55f,side*.46f),gold ? Gold : new Color32(192,219,230,255),6);
                    Label(x,y,side,side,gold ? "Au" : "Zn",12,true,Ink);
                    return;
                }
                Box(new Rect(x+side*.12f,y+side*.32f,side*.76f,side*.54f),new Color32(178,84,48,255),7);
                Box(new Rect(x+side*.23f,y+side*.18f,side*.48f,side*.41f),new Color32(255,168,95,255),5);
                Box(new Rect(x+side*.56f,y+side*.46f,side*.23f,side*.26f),new Color32(87,167,134,255),3);
            }
            else if(item.Good!=Good.None) Icon(x,y,side,(int)item.Good-1);
            else
            {
                int tile=item.IsOre ? 3 : (int)item.Tool-1;
                Sprite(new Rect(x,y,side,side),packArt,new Rect(128*tile,0,128,128));
            }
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
