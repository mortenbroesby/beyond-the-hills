using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        bool hallPage, movingSlot, splitSlot, confirmDeposit;
        Good hallGood;
        string packResult;

        void ResetPack()
        {
            hallPage=movingSlot=splitSlot=confirmDeposit=false;
            packResult="";
            hallGood=Good.Plank;
        }

        void FocusGood(Good good)
        {
            Open(Panel.Pack);
            var w=town.Workers[town.Controlled];
            int i=System.Array.FindIndex(w.Slots,s=>s.Good==good && s.Fresh>0);
            town.SelectSlot(i>=0 ? i : System.Array.FindIndex(w.Slots,s=>s.Good==good));
        }

        void Backpack()
        {
            var w=town.Workers[town.Controlled];
            float width=narrow ? 344 : 650;
            float x=(W-width)/2, y=(H-492)/2;
            StonePanel(new Rect(x,y,width,492));
            Lintel(x,y,width);
            Portrait(town.Controlled,x+5,y+2,46);
            bool compass=w.Adventurer && town.HasCompass;
            Label(x+50,y,width-100,compass ? 29 : 47,w.Name+"’s pack   "+w.Packed+" / "+Town.PackSize,21,true,Gold);
            if(compass) Label(x+50,y+27,width-100,21,"Compass  ·  Sight 12 tiles",15,true,Cream);
            if(Button(x+width-49,y+2,44,"×",size:24)) { Map(); return; }
            x+=10;
            y+=52;
            if(narrow)
            {
                if(Button(x,y,102,"Pack",!hallPage, size:16)) ResetPack();
                if(Button(x+108,y,108,"My chest",size:16)) { Open(Panel.Chest); return; }
                if(Button(x+222,y,102,"Hall stores",hallPage,size:15)) { ResetPack(); hallPage=true; }
            }
            else
            {
                Label(x,y,324,44,"Quick slots   ·   1 – 6",19,true,Gold);
                Label(x+344,y,143,44,"Hall stores",18,true,Gold);
                if(Button(x+489,y,141,"My chest",size:16)) { Open(Panel.Chest); return; }
                Box(new Rect(x+334,y,1,374),Brass,0);
            }
            if(!hallPage) PackGrid(w,x,y+49);
            if(panel!=Panel.Pack) return;
            if(!narrow || hallPage) Stores(w,narrow ? x : x+344,y+49,narrow ? 324 : 286);
            if(panel!=Panel.Pack) return;

            Inlay(x,y+375,width-20);
            float top=y+381, pitch=(width-14)/3;
            if(Button(x,top,pitch-6,"Craft",size:16)) Open(Panel.Forge);
            if(Button(x+pitch,top,pitch-6,"Skills",size:16))
            {
                neighbour=town.Controlled;
                Open(Panel.Trades);
            }
            if(town.Controlled!=town.Player)
            {
                if(Button(x+2*pitch,top,pitch-6,"Make mine",size:15)) town.MakeMine();
            }
            else if(Button(x+2*pitch,top,pitch-6,"Done",true,size:16)) Map();
        }

        void PackGrid(Worker w,float x,float y)
        {
            for(int i=0;i<Town.PackSize;i++)
            {
                int row=i/QuickCount;
                var r=new Rect(x+i%QuickCount*54,y+row*48+(row>0 ? 5 : 0),52,47);
                if(!ItemSlot(w,i,r)) continue;
                packResult="";
                confirmDeposit=false;
                if(movingSlot)
                {
                    if(i==w.Selected) movingSlot=false;
                    else if(town.MoveSlot(w.Selected,i,splitSlot)) movingSlot=false;
                    else packResult=splitSlot ? "Pick an empty or matching slot" : "That stack is full";
                }
                else if(!town.SelectSlot(i)) packResult="Finish your task to switch items";
            }
            var item=w.Slots[w.Selected];
            string text=item.Empty ? w.Packed==0 ? "Pack a harvest or take hall supplies" : "First row appears on your quick bar" :
                item.Tool!=Gear.None ? ItemName(item)+(w.Selected==w.Equipped ? "  ·  equipped" : "  ·  tap to equip") :
                $"{ItemName(item)}  ·  {item.Count} / {item.Limit}"+(item.Fresh>0 ? $"  ·  {item.Fresh} with seed" : "");
            if(movingSlot) text=splitSlot ? "Tap a slot for half the stack" : "Tap a slot to move, stack or swap";
            Label(x,y+199,324,32,packResult!="" ? packResult : text,16,true,Gold);
            if(movingSlot)
            {
                if(Button(x,y+234,324,"Cancel",size:16)) { movingSlot=false; packResult=""; }
                return;
            }
            if(Button(x,y+234,159,"Move",false,!item.Empty && town.CanArrangePack,16))
            { movingSlot=true; splitSlot=false; packResult=""; confirmDeposit=false; }
            if(Button(x+165,y+234,159,"Split",false,item.Count>1 && town.CanArrangePack,16))
            { movingSlot=splitSlot=true; packResult=""; confirmDeposit=false; }

            if(item.Tool==Gear.Lantern)
            {
                bool lit=w.Equipped==w.Selected;
                if(Button(x,y+282,324,lit ? "Put away  ·  Sight 10 → 7 tiles" :
                    "Equip  ·  Sight 7 → 10 tiles",true,town.CanArrangePack,16))
                {
                    if(lit) town.PutAwayLantern();
                    else town.SelectSlot(w.Selected);
                    packResult="";
                }
            }
            else if(item.Tool==Gear.Pickaxe)
            {
                bool enter=town.Entrance!=null && town.CanArrangePack && w.Equipped==w.Selected;
                if(Button(x,y+282,324,town.Entrance==null ? "Build a quarry to mine" : "Go to mine",true,enter,16) && town.HeadToMine())
                {
                    Map(); Choose(PlotKind.Walk); paused=false; speed=1; Notice("Walking to the quarry.");
                }
            }
            else if(item.Tool==Gear.Axe)
            {
                if(Button(x,y+282,324,"Choose a fir",true,town.CanArrangePack && w.Equipped==w.Selected,16))
                { Map(); Choose(PlotKind.Fell); }
            }
            else if(item.Tool==Gear.Hammer) Label(x,y+282,324,44,"Equipped builders work faster.",16);
            else if(!town.AtHall) WalkToStores(x,y+282,324);
            else if(item.Empty) Label(x,y+282,324,44,"Select a stack to give it to the hall.",15);
            else
            {
                if(Button(x,y+282,159,"Give one",false,true,16)) Give(w,item,false);
                if(Button(x+165,y+282,159,"Give stack",true,item.Count>1,16)) Give(w,item,true);
            }
        }

        void Give(Worker w,PackSlot item,bool stack)
        {
            int amount=stack ? item.Count : 1;
            if(!town.GiveSlot(w.Selected,stack)) return;
            int seeds=Min(item.Fresh,amount);
            packResult=$"Gave {amount} {ItemName(item)}"+(seeds>0 ? $"  ·  +{seeds} seed"+(seeds==1 ? "" : "s") : "");
            confirmDeposit=false;
        }

        void WalkToStores(float x,float y,float width)
        {
            if(!Button(x,y,width,"Walk to the hall",true,true,16)) return;
            Map(); Choose(PlotKind.Walk); Notice(town.MoveTo(0,1));
        }

        void VillageStores()
        {
            float x=W/2-172,y=H/2-209;
            StonePanel(new Rect(x,y,344,418));
            Lintel(x,y+1,344);
            Emblem(x+5,y+4,42,12);
            Label(x+50,y+5,244,40,"Village stores",21,true,Gold);
            if(Button(x+294,y+4,44,"×",size:24)) { Back(); return; }
            Label(x+10,y+47,324,28,$"Work and trade  ·  Capacity {town.BinLimit} per good",16);
            Stores(town.Workers[town.Controlled],x+10,y+80,324,visit);
        }

        void Stores(Worker w,float x,float y,float width,RoomVisit room=null)
        {
            if(!town.CanOpenStores(room))
            {
                if(room!=null) { Label(x,y+100,width,44,"Stores unavailable",16); return; }
                Emblem(x+width/2-36,y+37,72,7);
                Label(x,y+122,width,64,"Visit the hall to exchange supplies.\nYour pack travels with you.",16,true);
                WalkToStores(x,y+210,width);
                return;
            }
            float pitch=width/4;
            for(int i=0;i<7;i++)
            {
                var good=(Good)(i+1);
                var r=new Rect(x+(i%4)*pitch,y+70*(i/4),pitch-3,67);
                Well(r,good==hallGood ? Moss : Walnut,i);
                Icon(r.center.x-20,r.y+2,40,i);
                Label(r.x,r.y+40,r.width,23,town.Available(good).ToString(),16,true,good==hallGood ? Gold : Cream);
                if(GUI.Button(r,GUIContent.none,GUIStyle.none))
                {
                    hallGood=good;
                    confirmDeposit=movingSlot=false;
                    packResult="";
                }
            }
            var oreRect=new Rect(x+3*pitch,y+70,pitch-3,67);
            Well(oreRect,Ink,7);
            ItemPicture(new PackSlot {IsOre=true,Count=1},oreRect.center.x-19,y+73,38);
            Label(oreRect.x,y+110,oreRect.width,23,town.Ore+" ore",14,true);
            int spare=hallGood==Good.Plank ? town.SparePlanks : town.Available(hallGood);
            int amount=Min(new PackSlot {Good=hallGood}.Limit,Min(spare,w.Room(hallGood)));
            Label(x,y+141,width,28,$"{hallGood}   ·   {spare} free   ·   {w.Count(hallGood)} packed",16,true,Gold);
            string hint=amount==0 && w.Room(hallGood)==0 ? "No room for this item" :
                hallGood==Good.Plank && spare<town.Available(hallGood) ? "Reserved planks stay at the hall" :
                $"Seeds   ·   {town.GrainSeeds} grain   ·   {town.FirSeeds} fir";
            Label(x,y+167,width,26,hint,15);
            float half=(width-6)/2;
            if(Button(x,y+195,half,"Take one",false,amount>0,16)) Take(w,false,room);
            if(Button(x+half+6,y+195,half,amount>1 ? "Take "+amount : "Take stack",true,amount>1,16)) Take(w,true,room);
            if(room!=null)
            {
                Label(x,y+243,width,35,packResult!="" ? packResult : "Give goods from your pack to the village.",15);
                if(Button(x,y+282,half,"Give one",false,w.Count(hallGood)>0,16)) GiveGood(w,false);
                if(Button(x+half+6,y+282,half,"Give stack",false,w.Count(hallGood)>1,16)) GiveGood(w,true);
            }
            else if(confirmDeposit)
            {
                Label(x,y+243,width,35,"Give all goods and ore? Keep tools.",15,true,Gold);
                if(Button(x,y+282,half,"Cancel",size:16)) confirmDeposit=false;
                if(Button(x+half+6,y+282,half,"Give all",true,true,16))
                {
                    if(town.DepositAll()) packResult="All goods and ore delivered";
                    confirmDeposit=hallPage=false;
                }
            }
            else
            {
                Label(x,y+243,width,35,hallPage && packResult!="" ? packResult : "Give individual stacks from your pack.",15);
                bool any=System.Array.Exists(w.Slots,s=>!s.Empty && s.Tool==Gear.None);
                if(Button(x,y+282,width,"Deposit all goods",false,any,16)) { movingSlot=false; confirmDeposit=true; }
            }
        }

        void GiveGood(Worker w,bool stack)
        {
            int before=w.Count(hallGood);
            if(town.Transfer(hallGood,false,stack,visit))
                packResult=$"Gave {before-w.Count(hallGood)} {hallGood}";
        }

        void Take(Worker w,bool stack,RoomVisit room)
        {
            int before=w.Count(hallGood);
            if(!town.Transfer(hallGood,true,stack,room)) return;
            movingSlot=confirmDeposit=false;
            town.SelectSlot(System.Array.FindIndex(w.Slots,s=>s.Good==hallGood));
            packResult=$"Packed {w.Count(hallGood)-before} {hallGood}";
        }
    }
}
