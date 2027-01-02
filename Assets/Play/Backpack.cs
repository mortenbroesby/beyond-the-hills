using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        Kit smithChoice;
        bool smithVisit;

        static string EquipmentName(Kit item,int tier) => item switch {
            Kit.Axe => tier<0 ? "Equip an axe" : tier==0 ? "Worn axe" : tier==1 ? "Iron axe" : "Forged axe",
            Kit.Rod => tier==0 ? "Simple rod" : tier==1 ? "Reinforced rod" : "River master rod",
            Kit.Pack => tier==0 ? "Small pack" : tier==1 ? "Leather pack" : "Expedition pack",
            _ => tier==0 ? "Travel clothes" : tier==1 ? "Wool cloak" : "Reinforced leather"
        };

        string SmithButton => town.SmithReady ? "Collect" : "Smith";
        void ShowSmith() => smithChoice=town.SmithJob!=Kit.None ? town.SmithJob : Kit.Axe;

        void SmithConversation()
        {
            var learner=town.SmithApprentice;
            float height=learner==null ? 430 : 378,x=(W-360)/2,y=(H-height)/2;
            HudPanel(x,y,360,height);
            Label(x+10,y+6,340,40,town.SmithFriend ? "Sindre · Friend" : "Sindre · Travelling smith",22,true,Gold);
            Panorama(Vista.Smith,new Rect(x+12,y+50,336,104));
            var pupil=town.ForgePupil;
            string words=learner!=null ? $"“How’s {learner.Name} getting on? A good bed of coals will hold its heat till morning.”" :
                town.SmithFriend ? "“Here’s my trick, Runa. Bank the coals under ash. Pass it on to someone at home.”" :
                town.SmithMet==0 ? "“Most folk ask the price of an axe before they ask my name.”" :
                town.SmithMet==town.Day ? "“My first winter I let the fire die every night. Come back tomorrow and I’ll show you what I learned.”" :
                "“Runa! You came back. Come warm your hands by the forge.”";
            Label(x+18,y+159,324,100,words,17,false,Cream);
            string note=learner!=null ? $"{learner.Name} learnt from you.\n10% less smelting time at the forge." :
                pupil!=null ? $"{pupil.Name} will need 10% less smelting time.\nThe forge still needs Metalworking." :
                town.SmithFriend ? !town.HallReady ? "Teach a local once your hall is ready." :
                    !town.AtHall ? "Return to the hall to teach a local." : "Wait for a free resident at the hall." :
                !town.AtSmith ? "Meet at camp, hall or the trading post." :
                    town.SmithMet==town.Day ? "Return on another day." : "A conversation costs nothing.";
            Label(x+12,y+258,336,54,note,16,true,Gold);
            if(learner==null)
            {
                if(town.SmithFriend)
                {
                    if(Button(x+12,y+320,336,pupil==null ? "Teach at the hall" : "Teach "+pupil.Name,true,pupil!=null,16) &&
                        town.TeachForge(pupil) && !Save()) Notice("Could not save the lesson");
                }
                else if(Button(x+12,y+320,336,town.SmithMet==0 ? "Ask about his first winter" : "Learn to bank coals",
                    true,town.CanTalkToSmith,16) && town.TalkToSmith() && !Save()) Notice("Could not save the visit");
            }
            if(Button(x+12,y+height-58,336,"Back to orders",size:16)) smithVisit=false;
        }

        void SmithBook(Worker w)
        {
            if(smithVisit) { SmithConversation(); return; }
            float height=Mathf.Min(H-20,680),x=(W-360)/2,y=(H-height)/2;
            HudPanel(x,y,360,height);
            Label(x+40,y,280,48,"Travelling smith",24,true);
            if(Dismiss(new Rect(x+308,y+2,46,46))) { ResetPack(); return; }
            float extra=height-540;
            float banner=62+extra*.3f;
            Panorama(Vista.Smith,new Rect(x+12,y+48,336,banner));
            float tabs=y+banner+55;
            bool busy=town.SmithJob!=Kit.None;
            for(int i=1;i<=(int)Kit.Coat;i++)
            {
                var item=(Kit)i;
                var r=new Rect(x+12+(i-1)*86,tabs,78,66);
                bool selected=item==smithChoice;
                int level=town.KitTier(item);
                Outline(r,selected ? Binding : Ink,selected ? Gold : Brass,11,selected ? 2 : 1);
                ValleyItem(i-1,Mathf.Max(0,level),r.x+19,tabs+3,40);
                Label(r.x,tabs+42,78,22,item.ToString(),15,true,selected ? Gold : Cream);
                if(!busy && ActionAt(r,EquipmentName(item,level))) smithChoice=item;
            }
            int tier=town.KitTier(smithChoice);
            string next=EquipmentName(smithChoice,tier+1);
            string benefit=smithChoice switch {
                Kit.Axe => tier==0 ? "Fell a tree in one strike" : "Brass grip · Faster cutting",
                Kit.Rod => "Easier hook timing",
                Kit.Pack => $"Carry {4+tier*2} oatcakes",
                _ => "New travel outfit"
            };
            bool full=town.SmithJob==Kit.Axe && w.Packed==Town.PackSize;
            string detail=tier<0 ? "Equip your axe to improve it" : tier==2 ? "Fully upgraded" : benefit;
            string note=!town.AtSmith ? "Visit camp, hall or the trading post" :
                busy ? !town.SmithReady ? $"Collect from day {town.SmithDay+1}" :
                    full ? "Make room in your pack" : "Your order is ready" :
                tier is 0 or 1 ? (smithChoice==Kit.Axe ? "Leave axe" : "Order today")+$" · Return here day {town.Day+1}" : "";
            float size=86+extra*.45f,top=tabs+74+extra*.15f;
            int row=(int)smithChoice-1;
            if(tier is 0 or 1)
            {
                ValleyItem(row,tier,x+96-size/2,top,size);
                ValleyItem(row,tier+1,x+264-size/2,top,size);
                Label(x+159,top,42,size,"→",26,true,Gold);
                Label(x+10,top+size,170,28,EquipmentName(smithChoice,tier),16,true);
                Label(x+180,top+size,170,28,next,16,true,Gold);
            }
            else
            {
                ValleyItem(row,Mathf.Max(0,tier),x+180-size/2,top,size);
                Label(x+10,top+size,340,28,EquipmentName(smithChoice,tier),17,true);
            }
            Label(x+10,y+height-229,340,37,detail,18,true,Gold);
            Rule(x+12,y+height-191,336);
            Label(x+8,y+height-187,344,39,$"My pack · {w.Count(Good.Log)} logs · {w.Count(Good.Stone)} stone",16);
            Label(x+8,y+height-149,344,38,note,15,true,Gold);
            int price=tier+1;
            string action=busy ? "Collect order" : tier<0 || tier==2 ? "Order" :
                price==1 ? "Pay 1 log + 1 stone" : "Pay 2 logs + 2 stone";
            if(Button(x+12,y+height-104,336,action,true,busy ? town.SmithReady && town.AtSmith && !full :
                town.CanCommission(smithChoice),16) && (busy ? town.CollectKit() : town.Commission(smithChoice)))
            {
                if(!Save()) Notice("Could not save your order");
                if(busy) ResetPack();
                return;
            }
            bool visit=town.OpenMeadow;
            if(visit && Button(x+12,y+height-53,165,"Talk to Sindre",size:16,h:42)) smithVisit=true;
            if(Button(x+(visit ? 183 : 12),y+height-53,visit ? 165 : 336,"Back to pack",size:16,h:42)) ResetPack();
        }

        bool hallPage, movingSlot, splitSlot, confirmDeposit;
        Good hallGood;
        string packResult;

        float packSelectionTime=float.NegativeInfinity;

        void ResetPack()
        {
            packSelectionTime=float.NegativeInfinity;
            packOffset=-1;
            smithChoice=Kit.None;
            smithVisit=false;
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

        float packOffset;
        float PackExtra => Min(124,Max(0,H-550));
        // Five rows fit exactly at full height. Keep the larger slots when space is tight.
        bool CompactPack => TouchControls && PackExtra>=124 && 56*scale>=50;
        int PackColumns => CompactPack ? 5 : 4;
        float PackPitch => CompactPack ? 61 : 76;
        float PackCell => CompactPack ? 56 : 70;

        // The last 50 units stay clear for the panel's own close control.
        void FieldHeading(float x,float y,float width,Vista scene,string title,string detail,bool close=true)
        {
            float span=close ? width-50 : width;
            Panorama(scene,new Rect(x,y,span,46));
            float centre=x+span/2;
            Box(new Rect(centre-92,y,184,46),Binding,14);
            Label(centre-91,y,182,26,title,20,true,Gold,titleFont);
            Label(centre-91,y+24,182,21,detail,15,true,Cream);
        }

        void PackHeading(Worker w,float x,float y,float width)
        {
            FieldHeading(x,y,width,Vista.Meadow,w.Name+"’s pack",$"{w.Packed} of {Town.PackSize} slots",!TouchControls);
            ActionIcon(x+3,y,46,MarkArt.Pack);
        }

        void Backpack()
        {
            var w=town.Workers[town.Controlled];
            if(smithChoice!=Kit.None && town.GuidingHero) { SmithBook(w); return; }
            if(town.SoloJourney)
            {
                float left=(W-344)/2,packTop=(H-492-PackExtra)/2;
                PanelSurface(new Rect(left,packTop,344,492+PackExtra));
                PackHeading(w,left,packTop,344);
                if(!TouchControls && Dismiss(new Rect(left+292,packTop+3,46,46))) { ReturnToWalk(); return; }
                void Supply(int column,MarkArt art,string value)
                {
                    float start=left+8+column*110;
                    if(TouchControls) Box(new Rect(start,packTop+54,106,36),Enamel,12);
                    ActionIcon(start,packTop+55,34,art);
                    Label(start+34,packTop+50,74,44,value,15,true,Cream);
                }
                Supply(0,MarkArt.Wheat,"Grain "+(town.CarriedGrain+town.CampGrain));
                Supply(1,MarkArt.Fish,"Fish "+town.PersonalFish);
                Supply(2,MarkArt.Meal,"Meals "+(town.GrilledFish+town.Porridge));
                PackGrid(w,left+10,packTop+99);
                Rect Footer(float offset) => TouchControls ? SatinTarget(left+offset,packTop+426+PackExtra,158,53) :
                    new Rect(left+offset,packTop+434+PackExtra,158,44);
                bool canLeave=!TouchControls || !movingSlot;
                if(Button(Footer(10),SmithButton,town.SmithReady,canLeave)) ShowSmith();
                if(Button(Footer(176),"Done",!TouchControls,canLeave)) ReturnToWalk();
                return;
            }
            float width=narrow ? 344 : 650;
            float info=w.Adventurer ? 16 : 0;
            float x=(W-width)/2, y=(H-492-PackExtra-info)/2;
            PanelSurface(new Rect(x,y,width,492+PackExtra+info));
            PackHeading(w,x,y,width);
            if(w.Adventurer) Label(x+74,y+46,width-122,20,
                "Gems "+town.Cave.FoundCount+" / "+GemMine.Levels+(town.HasCompass ? " · Sight 12 tiles" : " · See journal"),14,true,Cream);
            if(!TouchControls && Dismiss(new Rect(x+width-52,y+3,46,46))) { ReturnToWalk(); return; }
            x+=10;
            y+=52+info;
            if(narrow)
            {
                if(Button(x,y,102,"Pack",!TouchControls && !hallPage,size:16)) ResetPack();
                if(Button(x+108,y,108,"My chest",size:16)) { Open(Panel.Chest); return; }
                if(Button(x+222,y,102,"Hall stores",!TouchControls && hallPage,size:15)) { ResetPack(); hallPage=true; }
                if(TouchControls) Box(new Rect(x+(hallPage ? 222 : 0)+14,y+35,74,3),Gold,2);
            }
            else
            {
                hallPage=false;
                Label(x,y,324,44,ShowSlotKeys ? "Quick slots   ·   1 – 6" : "Pack",19,true,Gold);
                Label(x+344,y,143,44,"Hall stores",18,true,Gold);
                if(Button(x+489,y,141,"My chest",size:16)) { Open(Panel.Chest); return; }
                Box(new Rect(x+334,y,1,374+PackExtra),Brass,0);
            }
            if(!hallPage) PackGrid(w,x,y+49);
            if(panel!=Panel.Pack) return;
            if(!narrow || hallPage) Stores(w,narrow ? x : x+344,y+49,narrow ? 324 : 286);
            if(panel!=Panel.Pack) return;

            y+=PackExtra;
            Rule(x,y+375,width-20);
            float top=y+381, pitch=(width-14)/(town.GuidingHero ? 4 : 3);
            if(town.GuidingHero && Button(x+3*pitch,top,pitch-6,SmithButton,town.SmithReady,true,15)) ShowSmith();
            if(Button(x,top,pitch-6,"Craft",size:16)) Open(Panel.Forge);
            if(Button(x+pitch,top,pitch-6,"Skills",size:16))
            {
                neighbour=town.Controlled;
                Open(Panel.Trades);
            }
            if(Button(x+2*pitch,top,pitch-6,"Done",!TouchControls,size:16)) ReturnToWalk();
        }

        void PickPackSlot(Worker w,int i)
        {
            packResult="";
            confirmDeposit=false;
            if(movingSlot)
            {
                if(i==w.Selected || town.MoveSlot(w.Selected,i,splitSlot)) movingSlot=false;
                else packResult=splitSlot ? "Pick an empty or matching slot" : "That stack is full";
            }
            else if(!town.SelectSlot(i)) packResult="Finish your task to switch items";
            if(packResult=="" && !reduced) packSelectionTime=Time.unscaledTime;
        }

        void PackInput(ListGesture gesture)
        {
            if(!ScrollInput(listArea,listLimit,ref packOffset,gesture)) return;
            int Slot(Vector2 point)
            {
                var p=point-listArea.position+Vector2.up*packOffset;
                int col=FloorToInt(p.x/PackPitch);
                if(col>=PackColumns || p.x%PackPitch>=PackCell || p.y%PackPitch>=PackCell) return -1;
                return FloorToInt(p.y/PackPitch)*PackColumns+col;
            }
            int i=Slot(gesture.mousePosition);
            if(i>=0 && i<Town.PackSize && i==Slot(scrollStart)) PickPackSlot(town.Workers[town.Controlled],i);
        }

        void PackGrid(Worker w,float x,float y)
        {
            var area=new Rect(x+(CompactPack ? 12 : 0),y,CompactPack ? 300 : 324,176+PackExtra);
            int lastRow=(Town.PackSize-1)/PackColumns;
            float limit=Max(0,lastRow*PackPitch+PackCell-area.height);
            if(packOffset<0) packOffset=w.Selected/PackColumns*PackPitch+PackCell-area.height;
            packOffset=Clamp(packOffset,0,limit);
            BeginList(area,limit);
            for(int i=0;i<Town.PackSize;i++)
            {
                var r=new Rect(i%PackColumns*PackPitch,i/PackColumns*PackPitch-packOffset,PackCell,PackCell);
                if(r.yMax<=0 || r.y>=area.height) continue;
                DrawSlot(w.Slots[i],i,r,i==w.Selected,i==w.Equipped,true,false);
                var visible=new Rect(area.x+r.x,y+Max(0,r.y),PackCell,Min(area.height,r.yMax)-Max(0,r.y));
                if(ActionAt(visible,"Slot "+SlotNumber(i+1))) PickPackSlot(w,i);
                hitLayer[actionIndex-1].pickingMode=UnityEngine.UIElements.PickingMode.Ignore;
            }
            EndList();
            ScrollBar(area,limit,packOffset);
            y+=PackExtra;
            bool soloTouch=town.SoloJourney && TouchControls;
            var detail=new Rect(x,y+182,324,soloTouch ? 76 : 48);
            // Fade only the selected item's readout, never the moving list or hit areas.
            float feedback=reduced ? 0 : Clamp01(1-(Time.unscaledTime-packSelectionTime)/.18f);
            if(TouchControls) Outline(detail,Color.Lerp(Enamel,Selected,feedback),
                Color.Lerp(Brass,Gold,feedback),10,1+feedback);
            else Box(detail,Color.Lerp(Binding,Selected,feedback),10);
            var item=w.Slots[w.Selected];
            string text=item.Empty ? !ShowSlotKeys ? "Empty slot" : town.SoloJourney ? $"Slot {w.Selected+1}  ·  empty" : w.Packed==0 ? "Pack a harvest or take hall supplies" : "Slots 1–6 appear on your quick bar" :
                item.Tool!=Gear.None ? ItemName(item)+(w.Selected==w.Equipped ? "  ·  equipped" : "  ·  tap to equip") :
                $"{ItemName(item)}  ·  {item.Count} / {item.Limit}"+(item.Fresh>0 ? $"  ·  {item.Fresh} with seed" : "");
            if(soloTouch)
            {
                string help=movingSlot ? splitSlot ? "Choose an empty or matching slot." : "Tap a slot to move, stack or swap." :
                    item.Empty ? "Choose an item above to use it." : item.Tool==Gear.Axe ? "For felling trees." :
                    item.Count>1 ? "Move the stack or split it in half." : "Choose Move, then tap another slot.";
                if(!item.Empty) ItemPicture(item,x+9,y+194,52);
                float offset=item.Empty ? 6 : 66;
                float labelWidth=318-offset;
                Label(x+offset,y+186,labelWidth,34,text,17,true,Gold,titleFont);
                Label(x+offset,y+218,labelWidth,36,packResult!="" ? packResult : help,15,true,Cream);
            }
            else
            {
                if(movingSlot) text=splitSlot ? "Tap a slot for half the stack" : "Tap a slot to move, stack or swap";
                if(!item.Empty) ItemPicture(item,x+1,y+185,44);
                float inset=item.Empty ? 0 : 48;
                Label(x+inset,y+184,324-inset,48,packResult!="" ? packResult : text,16,true,Gold);
            }
            Rect action=soloTouch ? SatinTarget(x,detail.yMax+8,movingSlot ? 324 : 158,53) :
                new Rect(x,y+234,movingSlot ? 324 : 159,44);
            if(movingSlot)
            {
                if(Button(action,"Cancel",size:16)) { movingSlot=false; packResult=""; }
                return;
            }
            if(Button(action,"Move",false,!item.Empty && town.CanArrangePack,16))
            { movingSlot=true; splitSlot=false; packResult=""; confirmDeposit=false; }
            action.x+=soloTouch ? 166 : 165;
            if(Button(action,"Split",false,item.Count>1 && town.CanArrangePack,16))
            { movingSlot=splitSlot=true; packResult=""; confirmDeposit=false; }

            if(town.SoloJourney)
            {
                if(soloTouch) return;
                string hint=item.Tool==Gear.Axe ? "For felling trees." : "Slots 1–6 are your shortcuts.";
                Label(x,y+280,324,44,hint,15,true,Cream,titleFont);
                return;
            }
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
                if(Button(x+165,y+282,159,item.Count>1 ? $"Give {item.Count}" : "Give stack",true,item.Count>1,16)) Give(w,item,true);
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
            Map(); Choose(PlotKind.Walk); Notice(town.MoveTo(town.HomeX,town.HomeZ));
        }

        void Stores(Worker w,float x,float y,float width)
        {
            if(!town.AtHall)
            {
                StorageScene(new Rect(x,y+15,width,92),true);
                Label(x,y+122,width,64,"Visit the hall to exchange supplies.\nYour pack travels with you.",16,true);
                WalkToStores(x,y+210,width);
                return;
            }

            float extra=PackExtra;
            if(extra>=50) StorageScene(new Rect(x,y,width,extra-7),true);
            y+=extra;
            float pitch=width/5;
            for(int i=0;i<ProductionCatalog.GoodSlots-1;i++)
            {
                var good=(Good)(i+1);
                int count=town.Available(good);
                int row=i/5,columns=Min(5,ProductionCatalog.GoodSlots-1-row*5);
                var r=new Rect(x+(i%5+(5-columns)*.5f)*pitch+2,y+68*row,pitch-4,64);
                bool selected=good==hallGood;
                Outline(r,selected ? Pine : Ink,selected ? Gold : Line,10,selected ? 3 : 1);
                ItemPicture(new PackSlot {Good=good,Count=1},r.center.x-20,r.y+2,40);
                Label(r.x,r.y+40,r.width,22,count.ToString(),16,true,selected ? Gold : Cream);
                if(ActionAt(r,"Hall "+good))
                {
                    hallGood=good;
                    confirmDeposit=movingSlot=false;
                    packResult="";
                }
            }
            int spare=town.Transferable(hallGood);
            int room=w.Room(hallGood);
            int stack=Min(new PackSlot {Good=hallGood}.Limit,spare);
            int amount=Min(stack,room);
            int held=town.Available(hallGood)-spare;
            Label(x,y+134,width,28,$"{hallGood} · {spare} free · {w.Count(hallGood)} packed",16,true,Gold);
            string hint=spare==0 && held==0 ? "No stock at the hall" :
                room==0 ? "No room in your pack" :
                room<stack ? $"Hall → Pack · Room for {room}" :
                held>0 ? $"{held} held for timber work" : "Hall → Pack";
            Label(x,y+161,width,25,hint,15);
            float half=(width-6)/2;
            if(Button(x,y+190,half,"Take one",amount==1,amount>0,16)) Take(w,false);
            if(Button(x+half+6,y+190,half,amount>1 ? "Take "+amount : "Take stack",true,amount>1,16)) Take(w,true);

            int units=0;
            foreach(var slot in w.Slots) if(slot.Tool==Gear.None) units+=slot.Count;
            string quantity=units==1 ? "1 item" : $"{units} items";
            if(confirmDeposit)
            {
                Label(x,y+237,width,41,$"Pack → Hall · {quantity}\nKeep all equipped and spare tools.",15,true,Gold);
                if(Button(x,y+281,half,"Cancel",size:16)) confirmDeposit=false;
                if(Button(x+half+6,y+281,half,"Give all",true,units>0,16))
                {
                    if(town.DepositAll()) packResult=$"Delivered {quantity} to the hall";
                    confirmDeposit=hallPage=false;
                }
            }
            else
            {
                Label(x,y+237,width,41,hallPage && packResult!="" ? packResult :
                    $"Seeds · {town.GrainSeeds} grain · {town.MixedSeeds} mixed · {town.FirSeeds} fir",15);
                if(Button(x,y+281,width,"Deposit all goods",false,units>0,16)) { movingSlot=false; confirmDeposit=true; }
            }
        }

        void Take(Worker w,bool stack)
        {
            int before=w.Count(hallGood);
            if(!town.Transfer(hallGood,true,stack)) return;
            movingSlot=confirmDeposit=false;
            town.SelectSlot(System.Array.FindIndex(w.Slots,s=>s.Good==hallGood));
            packOffset=-1;
            packResult=$"Packed {w.Count(hallGood)-before} {hallGood}";
        }
    }
}
