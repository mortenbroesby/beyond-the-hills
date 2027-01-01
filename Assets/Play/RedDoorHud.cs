using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        static readonly Color DrawerWood=new Color32(66,34,21,250);
        static string CoinPrice(int value)=>value+(value==1?" coin":" coins");

        void RedDoorHud()
        {
            var v=redDoor;
            var picture=DoorVisit.Painting(fullScreen);
            if(picture.width<fullScreen.width) Box(fullScreen,Binding,0);
            float span=Min(1,picture.width*9/(picture.height*16));
            if(shopPainting)
                Sprite(picture,shopPainting,new Rect((1-span)*shopPainting.width/2,0,
                    span*shopPainting.width,shopPainting.height));
            float margin=Max(12,(W-picture.width)/2+12);
            Outline(new Rect(margin,12,134,46),Binding,JournalBrass,23,2);
            Outline(new Rect(margin+11,23,24,24),JournalBrass,Gold,12,2);
            Outline(new Rect(margin+16,28,14,14),JournalBrass,DrawerWood,7,1);
            Label(margin+34,14,94,17,"Village purse",12,true,Cream);
            Label(margin+34,29,94,25,v.visitor.Coins.ToString(),17,true,Gold);
            if(!playing)
            {
                Outline(new Rect(W/2-47,15,94,38),Binding,JournalBrass,19);
                Label(W/2-47,15,94,38,"Preview",16,true,Gold);
            }
            if(v.page!=CounterPage.Browse) { PurchasePanel(v); return; }
            if(Button(W-margin-118,12,118,"Leave") ||
                (span==1 && ActionAt(new Rect(picture.x+.03f*picture.width,picture.y+.14f*picture.height,
                    .125f*picture.width,.29f*picture.height),"Painted door",insetPress:false)))
            {
                v.page=CounterPage.Leave;
                return;
            }

            bool stack=W<610;
            float w=stack ? Min(W-20,430) : Min(W-32,760);
            float x=(W-w)/2;
            float h=stack ? Clamp((H*.59f-48)/3,110,152) : 214;
            float y=H-(stack ? h*3:h)-65;
            float pitch=stack ? w : w/3;
            for(int i=0;i<3;i++)
                SeedDrawer(v,v.first+i,new Rect(x+(stack ? 0:pitch*i),y+(stack ? h*i:0),pitch,h),stack);
            if(Button(W/2-97,H-55,194,v.first==0 ? "More seeds  ›" : "‹  First seeds",size:16,h:46))
                v.first=3-v.first;
        }

        Rect ProduceRegion(int gem)
        {
            float u=rootDrawers.width/1536f,t=rootDrawers.height/1024f;
            return new Rect((54+gem%3*480)*u,(64+gem/3*465)*t,450*u,387*t);
        }

        void ProduceArt(int gem,Rect bounds)
        {
            if(!rootDrawers) return;
            Sprite(bounds,rootDrawers,ProduceRegion(gem));
        }

        void SeedDrawer(DoorVisit v,int gem,Rect r,bool stack)
        {
            var c=v.visitor.Cave;
            bool available=c.Found(gem);
            int price=v.visitor.RootPrice(gem);
            float art=stack ? r.height*1.03f : Min(156,r.width-12);
            float x=stack ? r.x+art : r.x+6;
            float y=stack ? r.y+6 : r.yMax-116;
            float w=r.xMax-x-6;
            if(stack) Outline(new Rect(r.x,r.y+1,r.width,r.height-2),DrawerWood,JournalBrass,18,2);
            ProduceArt(gem,new Rect(stack ? r.x+1 : r.center.x-art/2,
                stack ? r.center.y-art*.43f : y-art*.72f,art,art*.86f));
            var face=new Rect(x,y,w,r.yMax-y-6);
            Outline(face,Binding,JournalBrass,15,1);
            Label(x,y+2,w,29,DoorVisit.Names[gem],w<196 ? 18:20,true,Cream,titleFont);
            string hint=available ? (c.Learned(gem) ? "Restock · 3 seeds" : "Start 25% grown") :
                "Find "+GemMine.GemNames[gem].ToLowerInvariant();
            Label(x,y+29,w,23,hint,15,false,Gold);
            var key=new Rect(x+10,face.yMax-46,w-20,42);
            // The whole drawer opens details. Reserve the gold face for confirming payment.
            ActionPlate(key,r.Contains(pointer),quiet:true);
            Label(key.x,key.y,key.width,key.height-3,available ? CoinPrice(price) : "Locked",16,true,
                available && v.visitor.Coins>=price ? Gold : Cream);
            if(ActionAt(r,DoorVisit.Names[gem])) v.Inspect(gem);
        }

        void PurchasePanel(DoorVisit v)
        {
            float w=Min(W-24,428),x=(W-w)/2,y=H-232;
            Outline(new Rect(x,y,w,218),DrawerWood,JournalBrass,20,2);
            Outline(new Rect(x+6,y+6,w-12,206),Binding,JournalBrass,15);
            bool Left(string s)=>Button(x+14,y+152,(w-36)/2,s,size:17,h:50);
            bool Right(string s,bool enabled=true)=>Button(x+w/2+4,y+152,(w-36)/2,s,true,enabled,17,50);
            if(v.page==CounterPage.Leave)
            {
                Label(x,y+16,w,42,"The red door",24,true,Gold,titleFont);
                Label(x,y+65,w,28,playing ? "Return to the mine?" : "Return to the main menu?",17,true);
                Label(x,y+95,w,30,!playing ? "Preview purchases stay here." :
                    v.saveFailed ? "Save failed. Check local storage." : "Your seeds travel home with you.",16);
                if(Left("Stay")) v.page=CounterPage.Browse;
                if(Right("Leave shop")) redDoor=null;
                return;
            }
            int gem=v.selected;
            var buyer=v.visitor;
            string jewel=GemMine.GemNames[gem];
            var crop=Town.RootCrop(gem);
            string stock=crop.Grain() ? "grain" : "mixed";
            ProduceArt(gem,new Rect(x+12,y+11,92,79));
            Label(x+106,y+16,w-120,35,DoorVisit.Names[gem],21,true,Gold,titleFont);
            bool bought=v.page==CounterPage.Receipt;
            bool found=buyer.Cave.Found(gem);
            Label(x+105,y+53,w-118,30,found ? (bought ? "+3 " : "3 ")+stock+" seeds" :
                "Discover "+jewel,17,true,Cream);
            int price=v.visitor.RootPrice(gem);
            string detail=!found ? "Mine the gem once. You can sell it." :
                bought && v.saveFailed ? "Could not save. Check local storage." :
                !bought && buyer.Seeds(crop)>int.MaxValue-3 ? "No room for more seeds" :
                !bought && buyer.Coins<price ? "Need "+CoinPrice(price-buyer.Coins)+" more" :
                bought && playing && buyer.OpenMeadow && crop==Crop.Turnip && !buyer.FarmTurnips ?
                    "Plant a turnip as Runa to teach your farmers." :
                "Runa’s "+crop+" starts 25% grown.";
            Label(x+10,y+94,w-20,44,detail,17,true,Gold);
            if(bought || !found)
            {
                if(Button(x+w/2-80,y+152,160,"Back",true,h:50)) v.page=CounterPage.Browse;
                return;
            }
            if(Left("Cancel")) v.page=CounterPage.Browse;
            if(Right("Pay "+CoinPrice(price),buyer.CanBuyRootSeeds(gem)) && buyer.BuyRootSeeds(gem))
            {
                v.saveFailed=playing && !Save();
                v.page=CounterPage.Receipt;
            }
        }
    }
}
