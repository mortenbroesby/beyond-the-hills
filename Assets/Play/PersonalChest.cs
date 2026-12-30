using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        bool storing;
        int chestIndex;
        string chestReceipt;

        void ResetChest()
        {
            storing=visit?.Shared!=true;
            chestIndex=storing ? town.Workers[town.Controlled].Selected : System.Array.FindIndex(visit.ChestSlots,s=>!s.Empty);
            if(chestIndex<0) storing=true;
            chestReceipt="";
        }

        Texture2D storageScenes;

        void StorageScene(Rect area,bool hall)
        {
            if(!storageScenes) storageScenes=Resources.Load<Texture2D>("StorageScenes");
            float half=storageScenes.height*.5f;
            float scale=Mathf.Min(storageScenes.width/area.width,(half-8)/area.height);
            float width=area.width*scale,height=area.height*scale;
            Sprite(area,storageScenes,new Rect((storageScenes.width-width)/2,
                (hall ? half : 0)+(half-height)/2,width,height));
        }

        void ChestGrid(Worker w,bool pack,float x,float y)
        {
            var slots=pack ? w.Slots : visit==null ? w.Chest : visit.ChestSlots;
            int used=0;
            foreach(var slot in slots) if(!slot.Empty) used++;
            string source=pack ? "Pack" : "Chest";
            string title=source+"   "+used+" / "+slots.Length;
            if(narrow)
            {
                if(Button(x+(pack ? 0 : 165),y,159,title,storing==pack,true,16) && storing!=pack)
                {
                    storing=pack;
                    chestIndex=-1;
                    chestReceipt="";
                }
                if(storing!=pack) return;
            }
            else Label(x,y,324,44,title,19,true,storing==pack ? Gold : Cream);
            for(int i=0;i<slots.Length;i++)
            {
                var r=new Rect(x+2+i%6*54,y+49+i/6*50,50,46);
                DrawSlot(slots[i],i,r,storing==pack && chestIndex==i,pack && w.Equipped==i,pack,false);
                if(!ActionAt(r,source+" slot "+SlotNumber(i+1))) continue;
                storing=pack;
                chestIndex=i;
                chestReceipt="";
            }
        }

        void PersonalChest()
        {
            var w=town.Workers[town.Controlled];
            bool shared=visit?.Shared==true;
            float width=narrow ? 348 : 684,height=Mathf.Min(H-16,650);
            float x=(W-width)/2,y=(H-height)/2;
            HudPanel(x,y,width,height);
            Portrait(town.Controlled,x+10,y+6,44);
            Label(x+54,y+2,width-108,30,visit==null ? w.Name+"’s chest" : shared ? "Public chest" : "Private chest",22,true);
            Label(x+50,y+30,width-100,22,shared ? "Shared with villagers" :
                visit==null ? "Personal belongings" : "Outside village stores",15,true,Gold);
            if(Dismiss(new Rect(x+width-54,y+5,46,46))) { if(visit!=null) Back(); else Map(); return; }
            x+=12;
            width-=24;
            float banner=height-478;
            if(narrow) StorageScene(new Rect(x,y+57,width,banner),shared);
            else
            {
                StorageScene(new Rect(x,y+57,324,banner),false);
                StorageScene(new Rect(x+336,y+57,324,banner),true);
            }
            y+=65+banner;
            float mid=x+width/2-162;
            if(!town.CanOpenChest(visit))
            {
                ActionIcon(mid+126,y+54,72,MarkArt.Chest);
                Label(mid,y+143,324,72,town.CanArrangePack ?
                    "Your belongings are safe.\nReturn to camp or hall to access them." :
                    "Finish your task first.\nOpen My chest at camp or hall.",17);
                if(town.CanArrangePack && town.Sites.Count>0) WalkToStores(mid,y+230,324);
            }
            else
            {
                ChestGrid(w,true,x,y);
                ChestGrid(w,false,narrow ? x : x+336,y);
                ChestSelection(w,mid,y+250,shared);
            }
            Rule(x,y+353,width);
            if(Button(mid,y+360,324,visit==null ? "Back to pack" : ManagingBuilding ? "Back to building" : "Back to room",size:17)) Back();
        }

        void ChestSelection(Worker w,float x,float y,bool shared)
        {
            PackSlot item=chestIndex<0 ? default : (storing ? w.Slots : visit==null ? w.Chest : visit.ChestSlots)[chestIndex];
            bool locked=storing && chestIndex>=0 && chestIndex==w.Equipped;
            int amount=item.Empty ? 0 : town.ChestAmount(storing,chestIndex,true,visit);
            string action=storing ? "Store" : "Retrieve";
            string direction=storing ? "Pack → Chest" : "Chest → Pack";
            string status=item.Empty ? "Select an item" :
                ItemName(item)+" × "+item.Count+(item.Fresh>0 ? " · "+item.Fresh+" with seed" : "");
            if(locked) status=ItemName(item)+" · equipped";
            else if(storing && item.IsBar && shared) status="Give iron at the hall from Pack";
            else if(!item.Empty && amount==0) status=storing ? "No room in this chest" : "No room in your pack";
            else if(amount>0 && amount<item.Count) status=$"{ItemName(item)} · room for {amount} of {item.Count}";
            if(!storing && shared && item.Good is Good.Plank or Good.Stone && town.Transferable(item.Good)<item.Count &&
                (amount>0 || town.Transferable(item.Good)==0))
                status=$"{ItemName(item)} · {amount} free · Timber reserve";
            Rule(x,y,324);
            bool blocked=!item.Empty && amount==0;
            Label(x,y+1,324,23,direction,16,true,Gold);
            Label(x,y+23,324,26,chestReceipt!="" && !blocked ? chestReceipt : status,15,true);
            if(locked)
            {
                if(Button(x,y+51,324,"Unequip first",true,true,17) && town.Unequip(visit))
                    chestReceipt="Unequipped · ready to store";
            }
            else
            {
                if(Button(x,y+51,159,action+" one",amount==1,amount>0,16)) MoveBelonging(item,1,false);
                else if(Button(x+165,y+51,159,action+(amount>1 ? " "+amount : " stack"),amount>1,amount>1,16))
                    MoveBelonging(item,amount,true);
            }
        }

        void MoveBelonging(PackSlot item,int amount,bool stack)
        {
            if(!town.TransferChest(storing,chestIndex,stack,visit)) return;
            chestReceipt=(storing ? "Stored " : "Retrieved ")+amount+" "+ItemName(item);
        }
    }
}
