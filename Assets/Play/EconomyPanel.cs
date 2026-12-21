using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        static string Signed(int n) => n.ToString("+0;-0;0");

        void VillageOverview(float x,float y,float width)
        {
            int diners=town.Villagers, covered=town.CoveredAtNextSupper();
            int missing=diners-covered, meals=town.FullSuppers();
            bool served=town.DayTick>=Town.SupperTick;
            string when=served ? "Tomorrow" : "Tonight";
            Color accent=missing>0 ? new Color(1,.7f,.51f) : Gold;
            Label(x,y,width,28,when+" at 20:00",17,true,Gold);
            Label(x,y+26,width,42,$"{covered} of {diners} covered",27,true,Cream);
            float slot=(width-32)/diners;
            for(int i=0;i<diners;i++)
                Box(new Rect(x+16+slot*i,y+76,slot-2,12),i<covered ? Gold : Warning,2);
            string status=town.PackedSupper ? "First supper packed · Stores untouched" :
                missing==0 ? "Enough in shared stores" :
                $"Short by {missing} · Bring {missing} fish or {(missing+1)/2} {((missing+1)/2==1 ? "loaf" : "loaves")}";
            Label(x,y+93,width,30,status,16,true,accent);
            Rule(x+12,y+129,width-24);

            string count=meals==Town.SeasonDays ? $"{meals}+" : meals.ToString();
            Label(x,y+137,width,34,count+(meals==1 ? " full supper" : " full suppers")+" in reserve",21,true,Gold);
            Label(x,y+171,width,22,town.PackedSupper ? "Includes the packed meal" : "At current population · No future harvests",14);
            float half=(width-6)/2;
            void Supply(int column,int row,string text)
            {
                float left=x+column*(half+6), top=y+204+row*37;
                Box(new Rect(left,top,half,33),Walnut,4);
                Label(left,top,half,33,text,16,true);
            }
            Supply(0,0,$"Bread · {town.Available(Good.Bread)}");
            Supply(1,0,$"Fish · {town.Fish+town.SmokedFish}");
            Supply(0,1,$"Berries · {town.Berries}");
            Supply(1,1,$"Roots · {town.Roots}");
            int carried=town.Carried(Good.Bread);
            Label(x,y+280,width,25,carried>0 ? $"Bread in transit · {carried} excluded" : "Each loaf feeds two · Other food feeds one",15);
            Rule(x+12,y+314,width-24);
            string result=town.LastDiners>0 ? $"Last supper · {town.LastSupper} of {town.LastDiners} fed" : "First supper ahead";
            Label(x,y+319,width,42,result,17,true,Gold);
            if(Button(x,y+372,half,"Goods",size:16)) Open(Panel.Goods);
            if(Button(x+half+6,y+372,half,"Bread report",true,size:16)) OpenBread();
        }

        void GoodsReport(float x,float y,float width)
        {
            float col=(width-104)/4;
            Label(x,y,104,40,$"{town.FreeHammers}/2 hammers\n{town.Overflow} overflow",13,true,Gold);
            for(int i=0;i<4;i++)
                Label(x+104+i*col,y,col,40,i switch {0=>"Stock",1=>"Carried",2=>"Held",_=>page==0?"Today":"Y'day"},14,true,Gold);
            for(int i=1;i<=7;i++)
            {
                Good good=(Good)i;
                float row=y+40+(i-1)*43;
                if(i%2==1) Box(new Rect(x,row,width,43),Walnut,4);
                Icon(x+2,row+5,32,i-1);
                Label(x+34,row,70,43,good.ToString(),15,true);
                Label(x+104,row,col,43,town.Available(good).ToString(),15,true,Gold);
                Label(x+104+col,row,col,43,town.Carried(good).ToString(),15,true);
                Label(x+104+2*col,row,col,43,town.Reserved(good).ToString(),15,true);
                Label(x+104+3*col,row,col,43,Signed(town.Balance(good,page==1)),16,true,Gold);
                if(good==Good.Bread && ActionAt(new Rect(x,row,width,43)))
                { OpenBread(page); return; }
            }
            Label(x,y+341,width,35,$"Seeds · {town.GrainSeeds} grain · {town.MixedSeeds} mixed · {town.FirSeeds} fir\n"+
                $"{town.Roots} roots · {town.Blankets} blankets · {town.Remedies} remedies",14,true,Gold);
            float third=(width-8)/3;
            if(Button(x,y+377,third,page==0?"Yesterday":"Today",false,town.Day>1,15)) page=1-page;
            if(Button(x+third+4,y+377,third,"Bread report",true,size:15)) OpenBread(page);
            if(Button(x+2*third+8,y+377,third,"Trading post",size:15)) ShowPost();
        }

        void OpenBread(int day=0)
        {
            Open(Panel.Bread);
            page=day;
        }

        void BreadReport(float x,float y,float width)
        {
            float half=(width-6)/2;
            if(Button(x,y,half,"Today",page==0)) page=0;
            if(Button(x+half+6,y,half,"Yesterday",page==1,town.Day>1)) page=1;
            EconomyDay day=page==0 ? town.Today : town.Yesterday;
            int change=town.Balance(Good.Bread,page==1);
            int opening=day.Opening[(int)Good.Bread];
            int other=change-day.Baked+day.Supper+day.Biscuits;
            Icon(x+5,y+51,36,(int)Good.Bread-1);
            Label(x+42,y+47,width-46,42,$"Day {town.Day-page}    {opening} → {opening+change} loaves   ({Signed(change)})",18,true,Gold);
            Label(x,y+89,width,24,$"Baked {day.Baked}   ·   Supper {day.Supper}   ·   For biscuits {day.Biscuits}",15);
            string meal=day.Diners>0 ? $"{day.Fed} of {day.Diners} fed" : "Supper ahead";
            Label(x,y+113,width,24,$"{meal}   ·   Other changes {Signed(other)}",14);
            Rule(x,y+141,width);

            int Seconds(Oven activity) => SimulationClock.NormalSeconds(day.Ticks(activity));
            Oven longest=Oven.Flour;
            for(int i=1;i<day.Time.Length;i++)
                if(i!=(int)Oven.Baking && day.Time[i]>day.Ticks(longest)) longest=(Oven)i;
            string reason=longest switch {
                Oven.Flour=>"No flour available", Oven.Labour=>"No free worker",
                Oven.Delivery=>"Bringing flour", Oven.Collection=>"Worker travelling",
                Oven.Full=>"Stocked or full", _=>"Bakery paused"
            };
            Label(x,y+149,width,27,$"Bakery time at 1×   ·   Baking {Seconds(Oven.Baking)}s",16,true,Gold);
            Label(x,y+177,width,27,day.Ticks(longest)>0 ? $"Longest delay · {reason} ({Seconds(longest)}s)" :
                day.Ticks(Oven.Baking)>0 ? "No delays recorded" : "No bakery work recorded",15,true);
            Label(x,y+205,width,25,$"No flour {Seconds(Oven.Flour)}s   ·   Delivery {Seconds(Oven.Delivery)}s   ·   No staff {Seconds(Oven.Labour)}s",14);
            Rule(x,y+236,width);
            Label(x,y+242,width,28,"Find a workplace · current hall stock",15,true,Gold);
            float third=(width-8)/3;
            void Find(int slot,Kind kind,Good good)
            {
                int index=town.Sites.FindIndex(s=>s.Kind==kind && s.Complete && !s.Suspended);
                if(index<0) index=town.Sites.FindIndex(s=>s.Kind==kind);
                if(Button(x+slot*(third+4),y+272,third,$"{kind}\n{town.Available(good)} {good}",false,index>=0,14,h:49))
                    SelectSite(index,true);
            }
            Find(0,Kind.Farm,Good.Grain);
            Find(1,Kind.Windmill,Good.Flour);
            Find(2,Kind.Bakery,Good.Bread);
            Label(x,y+328,width,36,"Compare studies · one scholar",16,true,Gold);
            if(Button(x,y+366,half,"Milling\n"+MillingRate,size:15,h:54))
            { OpenKnowledge(); inspected=Study.Milling; }
            if(Button(x+half+6,y+366,half,"Sawing\n"+SawingRate,size:15,h:54))
            { OpenKnowledge(); inspected=Study.Sawing; }
        }
    }
}
