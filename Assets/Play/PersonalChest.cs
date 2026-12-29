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

        void ChestGrid(Worker w,bool pack,float x,float y)
        {
            var slots=pack ? w.Slots : visit==null ? w.Chest : visit.ChestSlots;
            int used=0;
            foreach(var slot in slots) if(!slot.Empty) used++;
            string title=(pack ? "Pack" : "Chest")+"   "+used+" / "+slots.Length;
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
                var r=new Rect(x+i%6*54,y+49+i/6*49,52,47);
                if(!DrawSlot(slots[i],i,r,storing==pack && chestIndex==i,pack && w.Equipped==i,pack)) continue;
                storing=pack;
                chestIndex=i;
                chestReceipt="";
            }
        }

        void PersonalChest()
        {
            var w=town.Workers[town.Controlled];
            float width=narrow ? 344 : 680;
            float x=(W-width)/2,y=(H-492)/2;
            PanelSurface(new Rect(x,y,width,492));
            Portrait(town.Controlled,x+5,y+2,46);
            Label(x+50,y,width-100,47,visit==null ? w.Name+"’s chest" : visit.Shared ? "Public chest" : "Private chest",22,true,Gold);
            if(Button(x+width-49,y+2,44,"×",size:24)) { if(visit!=null) Back(); else Map(); return; }
            x+=10;
            y+=52;
            width-=20;
            if(!town.CanOpenChest(visit))
            {
                Emblem(x+width/2-36,y+54,72,7);
                Label(x,y+143,width,72,town.CanArrangePack ?
                    "Your belongings are safe.\nReturn to camp or hall to access them." :
                    "Finish your task first.\nOpen My chest at camp or hall.",17);
                if(town.CanArrangePack) WalkToStores(x+width/2-145,y+230,290);
            }
            else
            {
                ChestGrid(w,true,x,y);
                ChestGrid(w,false,narrow ? x : x+336,y);
                float mid=x+width/2-162;
                PackSlot item=chestIndex<0 ? default : (storing ? w.Slots : visit==null ? w.Chest : visit.ChestSlots)[chestIndex];
                bool locked=storing && chestIndex>=0 && chestIndex==w.Equipped;
                int amount=item.Empty ? 0 : town.ChestAmount(storing,chestIndex,true,visit);
                string target=storing ? "chest" : "pack";
                string action=storing ? "Store" : "Retrieve";
                string status=item.Empty ? "Choose an item from either side" :
                    ItemName(item)+"  × "+item.Count+(item.Fresh>0 ? "   ·   "+item.Fresh+" with seed" : "");
                if(locked) status=ItemName(item)+"   ·   equipped";
                else if(storing && item.IsBar && visit?.Shared==true) status="Give iron at the hall from Pack";
                else if(!storing && visit?.Shared==true && item.Good is Good.Plank or Good.Stone && town.Transferable(item.Good)<item.Count)
                    status=$"{ItemName(item)} · {town.Transferable(item.Good)} free · Timber reserve";
                else if(!item.Empty && amount==0) status="No room in your "+target;
                else if(amount>0 && amount<item.Count) status=ItemName(item)+"   ·   room for "+amount+" of "+item.Count;
                Label(x,y+247,width,38,chestReceipt!="" ? chestReceipt : status,16,true,Gold);
                if(locked)
                {
                    if(Button(mid,y+287,324,"Unequip first",false,true,17) && town.Unequip(visit))
                        chestReceipt="Unequipped   ·   ready to store";
                }
                else
                {
                    if(Button(mid,y+287,159,action+" one",amount==1,amount>0,16)) MoveBelonging(item,1,false);
                    else if(Button(mid+165,y+287,159,action+(amount>1 ? " "+amount : " stack"),amount>1,amount>1,16))
                        MoveBelonging(item,amount,true);
                }
                Label(x,y+336,width,40,visit?.Shared==true ?
                    "Public   ·   Villagers use these supplies" : "Private   ·   No goods go to the hall",15);
            }
            Rule(x,y+375,width);
            if(Button(x,y+381,width,visit==null ? "Back to pack" : "Back to room",size:17)) Back();
        }

        void MoveBelonging(PackSlot item,int amount,bool stack)
        {
            if(!town.TransferChest(storing,chestIndex,stack,visit)) return;
            chestReceipt=(storing ? "Stored " : "Retrieved ")+amount+" "+ItemName(item);
        }
    }
}
