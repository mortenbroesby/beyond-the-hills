using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        static string Signed(int n) => n.ToString("+0;-0;0");

        void WelcomeReport(float x,float y,float width)
        {
            if(town.VisitingPair) { TravellingFamily(x,y,width); return; }
            var now=town.Household(false);
            var next=town.Household(true);
            Color shortage=new Color(1,.7f,.51f);
            string visitor=town.VisitorName;
            bool waiting=town.VisitorWaiting;
            int planned=town.PlannedBeds();
            if(waiting) Face(x+4,y,72,visitor,town.WaitingFace);
            else Picture(new Rect(x+4,y,72,72),world.BuildPortrait(Kind.Cottage));
            Label(x+76,y,width-80,34,waiting ? visitor+" is waiting" : "One more neighbour",20,true,Gold);
            Label(x+76,y+33,width-80,30,town.GrowerWaiting ? "Snowstead · 25% less harvest time" : $"{town.Beds} beds · {planned} planned",15);
            void Row(int index,string name,string present,string future,bool warn=false)
            {
                float top=y+76+index*32, col=width*.235f;
                if(index%2==1) Box(new Rect(x,top,width,31),Walnut,3);
                Label(x,top,width-2*col,31,name,15,true,index==0 ? Gold : Cream);
                Label(x+width-2*col,top,col,31,present,15,true);
                Label(x+width-col,top,col,31,future,15,true,warn ? shortage : Gold);
            }
            string Count(int n) => n==Town.SeasonDays ? $"{n}+" : n.ToString();
            string Beds(int n) => n<0 ? $"{-n} short" : n.ToString();
            Row(0,"Household","Now","+1");
            Row(1,"Neighbours",now.People.ToString(),next.People.ToString());
            Row(2,"Workers",now.Workers.ToString(),next.Workers.ToString());
            Row(3,"Free beds",Beds(now.BedMargin),Beds(next.BedMargin),next.BedMargin<0);
            Row(4,town.DayTick<Town.SupperTick ? "Tonight at 20:00" : "Tomorrow at 20:00",
                $"{now.Covered}/{now.People}",$"{next.Covered}/{next.People}",next.Covered<next.People);
            Row(5,"Full suppers",Count(now.Suppers),Count(next.Suppers),next.Suppers==0);
            Row(6,"Loaves per meal",now.Loaves.ToString(),next.Loaves.ToString(),next.Loaves>town.Available(Good.Bread));
            string issue=town.WelcomeIssue;
            Label(x,y+303,width,30,town.PackedSupper ? $"Packed tonight · {town.Available(Good.Bread)} loaves stored" :
                $"Loaves in stores · {town.Available(Good.Bread)}",15);
            int missing=town.VisitorLoafGap;
            string advice=next.BedMargin<0 ? (planned>=-next.BedMargin ? "Wait for the new beds." : "Add beds before inviting.") :
                !waiting ? (missing>0 ? $"Guest at dawn · {Loaves(missing)} short" : "Ready for a guest at dawn.") :
                missing>0 ? (missing==1 ? "Store one more loaf." : $"Store {missing} more loaves.") :
                "A bed and food are ready.";
            Label(x,y+333,width,30,advice,16,true,issue=="" && missing==0 ? Gold : shortage);
            if(Button(x,y+371,100,"Back",size:16)) { Back(); return; }
            if(!waiting && missing>0 && next.BedMargin>=0)
            {
                if(Button(x+106,y+371,width-106,"Bread report",true,size:16))
                { OpenBread(); breadOrigin=Panel.Square; }
                return;
            }
            if(Button(x+106,y+371,width-106,waiting ? "Welcome "+visitor : "No visitor yet",true,
                waiting && issue=="" && (!Personal || town.AtSquare),16) &&
                town.WelcomeVisitor(Personal))
            {
                world.AddFigures();
                Map();
                Notice(visitor+" has joined the village");
            }
        }

        void TravellingFamily(float x,float y,float width)
        {
            string lead=town.VisitorName, junior=town.ApprenticeName;
            Face(x+4,y,65,lead,town.WaitingFace);
            Face(x+width-69,y,65,junior,town.ApprenticeFace);
            Label(x+71,y,width-142,65,lead+" & "+junior,18,true,Gold);
            Label(x,y+68,width,58,town.Cousins==CartVisit.AtSquare ?
                "“Your log got us here! Could we stay as carpenter and apprentice?”" :
                "“I’m a carpenter. My cousin is my apprentice. Could we live here?”",16);
            Label(x,y+128,width,34,"20% less time on hammer work",16,true,Gold);
            Rule(x,y+167,width);
            string issue=town.WelcomeIssue;
            Label(x,y+170,width,35,issue=="" ? SiteName(town.SharedHome)+" · Supper ready" : issue,16);
            int carpenter=town.Adults;
            bool near=!Personal || town.AtSquare;
            if(Button(x,y+207,width,"Offer a home together",true,near && issue=="",17,48) &&
                town.SettlePair(Personal))
            {
                world.AddFigures();
                if(!Personal && town.Workers[carpenter].Task==Work.Visit) SelectWorker(carpenter);
                else Map();
                if(Save()) Notice(lead+" and "+junior+" moved in");
                return;
            }
            if(!town.Lodging && Button(x,y+264,width,"Shelter for two more nights",false,near,16,46) &&
                town.OfferLodging(Personal))
            {
                Save();
                return;
            }
            if(town.Lodging) Label(x,y+264,width,46,"Staying as guests · "+(town.FamilyDeparture-town.Day)+" nights",16,true,Gold);
            Label(x,y+311,width,55,town.Lodging ? "They brought food and bedding.\nOffer a home before they leave." :
                "They’ll leave at dawn unless you offer shelter or a permanent home.",15);
            if(Button(x,y+372,width,"Wish them safe travels",false,near,16,46) && town.Farewell(Personal))
            {
                Map();
                if(Save()) Notice(lead+" and "+junior+" set off");
            }
        }

        Panel foodOrigin;
        void FoodHelp()
        {
            foodOrigin=panel;
            Open(Panel.Food);
        }

        void FoodOptions(float x,float y,float width)
        {
            int shortfall=town.Villagers-town.CoveredAtNextSupper();
            string when=town.DayTick<Town.SupperTick ? "Tonight" : "Tomorrow";
            Label(x,y,width,32,shortfall==0 ? "Next supper covered" :
                $"{when} at 20:00  ·  {shortfall} unfed",17,true,Gold);
            int catches=0;
            foreach(var w in town.Workers) if(w.Catch) catches++;
            int ticks=Town.SupperTick-town.DayTick;
            if(ticks<=0) ticks+=Town.DaySeconds*20;
            int seconds=SimulationClock.NormalSeconds(ticks);
            string portion=catches>0 ? $"{catches} fish en route" : "1 fish per diner";
            Label(x,y+34,width,26,$"{seconds/60}:{seconds%60:00} left at 1×  ·  {portion}",15);
            Label(x,y+65,width,54,$"At a bank, tap {(TouchControls ? "Ledger" : "Actions")} → Tools → Fish once.\nBring each catch home before supper.",15);
            bool free=town.Adventurer>=0 && town.Workers[town.Adventurer].Task==Work.Standby;
            if(Button(x+6,y+125,width-12,free ? "Guide Runa" : "Runa is busy",true,free,16))
            { GuideRuna(); return; }

            Rule(x+6,y+184,width-12);
            var (kind,index)=town.BreadStep();
            var site=index<0 ? null : town.Sites[index];
            string name=kind==Kind.Hall ? "camp" : BuildingName(kind);
            Picture(new Rect(x+8,y+199,88,84),world.BuildPortrait(kind));
            Label(x+99,y+203,width-103,31,"Build a bread supply",17,true,Gold);
            Label(x+99,y+235,width-103,46,"Farm → Windmill → Bakery\nAllow time for deliveries",15);
            string purpose=kind switch {
                Kind.Hall=>"Raise the hall before planning workshops.",
                Kind.Woodcutter=>"Cut logs to supply a sawmill.",
                Kind.Sawmill=>"Saw logs into building planks.",
                Kind.Quarry=>"Gather stone for the mill and bakery.",
                Kind.Farm=>"Grow grain for the windmill.",
                Kind.Windmill=>"Mill grain into flour for the bakery.",
                _=>"Bake flour into loaves for the hall."
            };
            Label(x,y+287,width,29,purpose,15,true);
            string cost=new BuildingCost(kind).ToString();
            string detail=site==null ? "Preview only · "+cost :
                kind==Kind.Hall && site.Suspended ? "Build at camp · 1 plank" :
                site.Suspended ? "Paused · Check the site" :
                !site.Complete ? "Under construction" : site.Status;
            Label(x,y+318,width,34,detail,15,true,Gold);
            if(Button(x+6,y+366,width-12,(site==null ? "Plan " : "View ")+name,true,size:16))
            {
                if(site==null) PlaceMode(kind);
                else SelectSite(index,true);
            }
        }

        static string FoodChange(string day,int net)
        {
            if(net==0) return day+" · Food unchanged";
            int portions=Mathf.Abs(net);
            return $"{day} · Food {(net>0 ? "up" : "down")} {portions} {(portions==1 ? "portion" : "portions")}";
        }

        void OpenTrends(int age)
        {
            trendAge=age;
            Open(Panel.Trends);
        }

        void VillageOverview(float x,float y,float width)
        {
            int diners=town.Villagers, covered=town.CoveredAtNextSupper();
            int missing=diners-covered, meals=town.FullSuppers();
            bool served=town.DayTick>=Town.SupperTick;
            string when=served ? "Tomorrow" : "Tonight";
            Color accent=missing>0 ? new Color(1,.7f,.51f) : Gold;
            var oven=overview && meals<=1 ? town.StalledBakery() : null;
            string coverage=$"{covered} of {diners} covered";
            if(oven==null)
            {
                Label(x,y,width,28,when+" at 20:00",17,true,Gold);
                Label(x,y+26,width,42,coverage,27,true,Cream);
            }
            else
            {
                Label(x,y,width,28,when+" at 20:00 · "+coverage,17,true,Gold);
                string trace=SiteName(oven)+" · "+ActivityName(oven.Shift.Last)+"  ›";
                if(Button(x+6,y+80,width-12,trace,true,size:16))
                { OpenBreadChain(0,oven); return; }
            }
            float slot=(width-32)/diners;
            for(int i=0;i<diners;i++)
                Box(new Rect(x+16+slot*i,y+(oven==null ? 76 : 33),slot-2,12),i<covered ? Gold : Warning,2);
            string status=town.PackedSupper ? "First supper packed · Stores untouched" :
                meals==1 ? $"Following supper · Short {Loaves(town.LoavesShortForTwo())}" :
                missing==0 ? FoodChange("Today so far",town.Flow(0).Net) :
                $"Short by {missing} · Bring {missing} fish or {(missing+1)/2} {((missing+1)/2==1 ? "loaf" : "loaves")}";
            Label(x,y+(oven==null ? 93 : 47),width,30,status,16,true,accent);
            Rule(x+12,y+129,width-24);

            string count=meals==Town.SeasonDays ? $"{meals}+" : meals.ToString();
            Label(x,y+137,width,34,count+(meals==1 ? " full supper" : " full suppers")+" in reserve",21,true,Gold);
            int carried=town.Carried(Good.Bread);
            var near=overview && missing==0 && town.CurrentSeason is Season.Autumn or Season.Winter
                ? town.WinterOutlook(true) : default;
            bool warning=near.LogsMissing>0 || near.LoavesMissing>0;
            bool compare=overview && !warning && missing==0 && town.History.Count>0;
            Label(x,y+171,width,22,(warning || compare) && carried>0 ? $"Supper excludes {Loaves(carried)} in transit" : town.PackedSupper ? "Includes the packed meal" : "At current population · No future harvests",14);
            float half=(width-6)/2;
            bool help=overview && missing>0;
            void Supply(int column,int row,string text)
            {
                float left=x+column*(half+6), top=help || warning || compare ? y+195+row*34 : y+204+row*37;
                Box(new Rect(left,top,half,33),Walnut,4);
                Label(left,top,half,33,text,16,true);
            }
            Supply(0,0,$"Bread · {town.Available(Good.Bread)}");
            Supply(1,0,$"Fish · {town.Fish+town.SmokedFish}");
            Supply(0,1,$"Foraged · {town.Berries}");
            Supply(1,1,$"Roots · {town.Roots}");
            if(warning)
            {
                string horizon=near.Suppers==1 ? "Next supper" : $"Next {near.Suppers} suppers";
                Label(x,y+265,width-120,44,horizon+" · Short\n"+SupplyGap(near),15,true,new Color(1,.73f,.56f));
                if(Button(x+width-116,y+265,116,"Readiness",true,size:15))
                { Open(Panel.Daily); page=ReadinessPage; nextThree=true; return; }
            }
            else if(help)
            {
                Label(x,y+265,width-132,44,carried>0 ? $"Bread en route · {carried}\nExcluded until arrival" :
                    "Each loaf feeds two",15);
                if(Button(x+width-128,y+265,128,"Food options",true,size:15)) { FoodHelp(); return; }
            }
            else if(compare)
            {
                int net=town.Flow(1).Net;
                if(Button(x,y+265,width,FoodChange("Yesterday",net)+"  ›",net<0,size:16))
                { OpenTrends(1); return; }
            }
            else Label(x,y+280,width,25,carried>0 ? $"Supper excludes {Loaves(carried)} in transit" : "Each loaf feeds two · Other food feeds one",15);
            Rule(x+12,y+314,width-24);
            string result=town.FarmNeedsMixedSeed ? "Farm needs mixed seeds" : town.FarmNeedsSeed ? "Farm needs grain seeds" : town.LastDiners>0 ? $"Last supper · {town.LastSupper} of {town.LastDiners} fed" : "First supper ahead";
            Label(x,y+319,width-110,44,result,16,true,Gold);
            if(Button(x+width-104,y+319,104,"Projects",size:15)) { ShowProjects(null); return; }
            float third=(width-8)/3;
            if(Button(x,y+372,third,"Goods",size:15)) Open(Panel.Goods);
            if(Button(x+third+4,y+372,third,"Trends",true,size:15)) OpenTrends(0);
            if(Button(x+2*third+8,y+372,third,"Bread report",size:15)) OpenBread();
        }

        int trendAge;

        void ResourceTrends(float x,float y,float width)
        {
            const int count=ProductionCatalog.GoodSlots;
            if(Button(x,y,48,"‹",size:24)) page=(page+count-1)%count;
            if(Button(x+width-48,y,48,"›",size:24)) page=(page+1)%count;
            Good? good=page==0 ? null : (Good)page;
            string title=good switch {
                null=>"Food · portions", Good.Log=>"Logs", Good.Plank=>"Planks",
                _=>good.ToString()
            };
            Outline(new Rect(x+54,y,width-108,44),FjordInk,Line,14,1);
            if(good.HasValue) SupplyIcon(x+60,y+3,38,good.Value);
            else ActionIcon(x+60,y+3,38,MarkArt.Meal);
            Label(x+99,y,width-156,44,title,18,true,Gold,titleFont);
            float first=width*.35f, col=(width-first)/3;
            void Row(float top,string name,string made,string used,string net,Color ink)
            {
                Label(x,top,first,24,name,15,true,ink);
                Label(x+first,top,col,24,made,15,true,ink);
                Label(x+first+col,top,col,24,used,15,true,ink);
                Label(x+first+2*col,top,col,24,net,15,true,ink);
            }
            Row(y+47,"Day","Made","Used","Net",Gold);
            int days=town.History.Count, produced=0, consumed=0, change=0;
            int largest=1;
            for(int age=0;age<=days;age++) largest=Mathf.Max(largest,Mathf.Abs(town.Flow(age,good).Net));
            for(int age=0;age<=days;age++)
            {
                var flow=town.Flow(age,good);
                float top=y+72+age*25;
                if(age==trendAge || age%2==1) Box(new Rect(x,top,width,24),age==trendAge ? Pine : Walnut,3);
                float centre=x+width-col*.5f;
                Box(new Rect(centre,top+20,1,5),Line,0);
                if(flow.Net!=0)
                {
                    float delta=(col*.46f)*flow.Net/largest;
                    Box(new Rect(centre+Mathf.Min(0,delta),top+22,Mathf.Abs(delta),3),
                        delta>0 ? new Color32(130,216,190,255) : new Color32(250,148,114,255),1);
                }
                Row(top,age==0 ? "Today · partial" : $"Day {town.Day-age}",flow.Made.ToString(),
                    flow.Used.ToString(),Signed(flow.Net),age==trendAge ? Gold : Cream);
                if(age==0) continue;
                produced+=flow.Made;
                consumed+=flow.Used;
                change+=flow.Net;
            }
            if(days<7)
            {
                float start=y+97+days*25;
                Label(x,start,width,272-(start-y),days==0 ? "The first full day appears at dawn." :
                    "Up to seven completed days",14);
            }
            Outline(new Rect(x,y+276,width,28),FjordInk,Brass,9,1);
            Outline(new Rect(x,y+357,width,59),Pine,Line,10,1);
            if(days>0) Row(y+278,days==1 ? "1 full day" : $"{days} full days",produced.ToString(),consumed.ToString(),Signed(change),Gold);
            else Label(x,y+278,width,24,"No completed days yet",15,true,Gold);
            if(Button(x,y+309,68,"Older",false,trendAge<days,15)) trendAge++;
            if(Button(x+width-68,y+309,68,"Newer",false,trendAge>0,15)) trendAge--;
            var selected=town.Flow(trendAge,good);
            string day=trendAge==0 ? "Today" : $"Day {town.Day-trendAge}";
            Label(x+68,y+307,width-136,24,day+" · Shared stock",15,true,Gold);
            Label(x+68,y+329,width-136,24,$"{selected.Opening} → {selected.Closing}",17,true);
            Label(x,y+358,width,24,$"Trade {Signed(selected.Trade)}   Personal {Signed(selected.Personal)}   Other {Signed(selected.Other)}",15,true);
            Label(x,y+380,width,35,good==null ? "Includes bread in transit · Packed meals excluded" :
                "Includes cargo, workshops and staged supplies",14);
        }

        int goodsGroup;
        static readonly string[] GoodsTabs={"Stock","Garden","Metals","Parts","Tools"};

        void GoodsReport(float x,float y,float width)
        {
            float tab=(width+4)/GoodsTabs.Length;
            for(int i=0;i<GoodsTabs.Length;i++)
                if(Button(x+i*tab,y,tab-4,GoodsTabs[i],goodsGroup==i,size:14)) goodsGroup=i;

            bool daily=goodsGroup==0;
            float names=daily ? 94 : width*.48f;
            float col=(width-names)/(daily ? 5 : 2);
            void Value(int index,float top,string text,bool main=false) =>
                Label(x+names+index*col,top,col,34,text,main ? 16 : 14,true,main ? Gold : Cream);
            Value(0,y+48,"Total",true);
            Value(1,y+48,daily ? "Free" : "Available");
            if(daily)
            {
                Value(2,y+48,"Road");
                Value(3,y+48,"Held");
                Value(4,y+48,page==0 ? "Today" : "Y’day");
            }
            int line=0;
            float Row(string title,int total,int free,Good icon=Good.None)
            {
                float top=y+82+line*35;
                if(line++%2==0) Box(new Rect(x,top,width,34),Walnut,4);
                if(icon!=Good.None) SupplyIcon(x+3,top+4,26,icon);
                Label(x+(icon!=Good.None ? 30 : 4),top,names-(icon!=Good.None ? 30 : 4),34,title,14,true);
                Value(0,top,total.ToString(),true);
                Value(1,top,free.ToString());
                return top;
            }

            var loads=town.Loads();
            void Supply(string title,int stock,int moving=0) => Row(title,stock+moving,stock);
            void Ore(string name,Good good) => Row(name,town.Inventory(good),town.Available(good));
            string note;
            switch(goodsGroup)
            {
                case 0:
                    for(Good good=Good.Log;good<=Good.Bread;good++)
                    {
                        var report=town.GoodsReport(good,page==1);
                        float row=Row(good.ToString(),report.Total,report.Free,good);
                        Value(2,row,report.Carried.ToString());
                        Value(3,row,report.Held.ToString());
                        Value(4,row,Signed(report.Change));
                        if(good==Good.Bread && ActionAt(new Rect(x,row,width,34))) { OpenBread(page); return; }
                    }
                    note="Road = carried · Held includes protected supplies";
                    break;
                case 1:
                    Supply("Fish",town.Fish,loads.Fish);
                    Supply("Smoked fish",town.SmokedFish);
                    Supply("Foraged",town.Berries,loads.Berries);
                    Supply("Roots",town.Roots,loads.Roots);
                    Supply("Grain seeds",town.GrainSeeds,loads.GrainSeeds);
                    Supply("Mixed seeds",town.MixedSeeds,loads.MixedSeeds);
                    Supply("Fir seeds",town.FirSeeds,loads.FirSeeds);
                    note=town.FarmNeedsMixedSeed ? "Gather wild seeds or deliver ripe roots" : town.FarmNeedsSeed ? "Gather wild seeds or deliver ripe grain" : town.PackedSupper ? "First supper packed separately" : "Fresh food counts once delivered for supper";
                    break;
                case 2:
                    Supply("Iron ore",town.Ore,loads.Ore);
                    Ore("Copper ore",Good.Copper);
                    Ore("Zinc ore",Good.Zinc);
                    Ore("Gold ore",Good.Gold);
                    Supply("Charcoal",town.Charcoal,loads.Charcoal);
                    note="See Parts for ingots, wire and gears";
                    break;
                case 3:
                    Supply("Iron ingots",town.Iron,loads.Iron);
                    Supply("Copper ingots",town.CopperIngots);
                    Supply("Gold ingots",town.GoldIngots);
                    Supply("Brass ingots",town.BrassIngots);
                    Supply("Copper wire",town.Wire);
                    Supply("Wooden gears",town.Gears);
                    Supply("Furniture sets",town.SpareFurniture,loads.Furniture);
                    note="Installed parts and furniture are in use";
                    break;
                default:
                    var tools=town.StoredTools();
                    Supply("Axes",tools.Axes,loads.Axes);
                    Supply("Hammers",tools.Hammers+town.FreeHammers,loads.Hammers+2-town.FreeHammers);
                    Supply("Pickaxes",tools.Picks,loads.Picks);
                    Supply("Lanterns",tools.Lanterns,loads.Lanterns);
                    Supply("Blankets",town.Blankets,loads.Blankets);
                    Supply("Remedies",town.Remedies,loads.Remedies);
                    Supply("Coins",town.Coins);
                    note="Village supplies only · Personal packs stay separate";
                    break;
            }
            Label(x,y+329,width,35,note,14,true,Gold);
            float third=(width-8)/3;
            if(daily && Button(x,y+373,third,page==0?"Yesterday":"Today",false,town.History.Count>0,15)) page=1-page;
            if(!daily) Label(x,y+373,third,44,$"{town.Overflow} overflow",14);
            if(Button(x+third+4,y+373,third,"Bread report",true,size:15)) OpenBread(page);
            if(Button(x+2*third+8,y+373,third,"Trading post",size:15)) ShowPost();
        }

        void OpenBread(int day=0)
        {
            Open(Panel.Bread);
            page=day;
        }

        void OpenBreadChain(int day,Site oven=null)
        {
            Open(Panel.Chain);
            page=day;
            ChooseStage(Kind.Bakery,oven);
        }

        void BreadReport(float x,float y,float width)
        {
            float half=(width-6)/2;
            if(Button(x,y,half,"Today",page==0)) page=0;
            if(Button(x+half+6,y,half,"Yesterday",page==1,town.History.Count>0)) page=1;
            EconomyDay day=page==0 ? town.Today : town.Yesterday;
            int change=town.Balance(Good.Bread,page==1);
            int opening=day.Opening[(int)Good.Bread];
            int other=change-day.Baked+day.Supper;
            SupplyIcon(x+5,y+51,36,Good.Bread);
            Label(x+42,y+47,width-46,42,$"Day {town.Day-page}    {opening} → {opening+change} loaves   ({Signed(change)})",18,true,Gold);
            Label(x,y+89,width,24,$"Baked {day.Baked}   ·   Supper {day.Supper}",15);
            string meal=day.Diners>0 ? $"{day.Fed} of {day.Diners} fed" : "Supper ahead";
            Label(x,y+113,width,24,$"{meal}   ·   Other changes {Signed(other)}",14);
            Rule(x,y+141,width);

            int Seconds(SiteActivity activity) => SimulationClock.NormalSeconds(day.Ticks(activity));
            SiteActivity longest=SiteActivity.Flour;
            for(int i=1;i<day.Time.Length;i++)
                if(i!=(int)SiteActivity.Baking && day.Time[i]>day.Ticks(longest)) longest=(SiteActivity)i;
            string reason=ActivityName(longest);
            Label(x,y+149,width,27,$"Bakery time at 1×   ·   Baking {Seconds(SiteActivity.Baking)}s",16,true,Gold);
            Label(x,y+177,width,27,day.Ticks(longest)>0 ? $"Longest · {reason} ({Seconds(longest)}s)" :
                day.Ticks(SiteActivity.Baking)>0 ? "No delays recorded" : "No bakery work recorded",15,true);
            if(Button(x,y+209,width, "Trace bread chain",true,size:16))
            {
                OpenBreadChain(page);
                return;
            }
            Label(x,y+252,width,22,"Find a workplace · current hall stock",14,true,Gold);
            float third=(width-8)/3;
            void Find(int slot,Kind kind,Good good)
            {
                int index=town.Sites.FindIndex(s=>s.Kind==kind && s.Complete && !s.Suspended);
                if(index<0) index=town.Sites.FindIndex(s=>s.Kind==kind);
                if(Button(x+slot*(third+4),y+276,third,$"{kind}\n{town.Available(good)} {good}",false,index>=0,14,h:49))
                    SelectSite(index,true);
            }
            Find(0,Kind.Farm,Good.Grain);
            Find(1,Kind.Windmill,Good.Flour);
            Find(2,Kind.Bakery,Good.Bread);
            Label(x,y+328,width,36,"Workshop improvements",16,true,Gold);
            if(Button(x,y+366,half,"Milling\n"+MillingRate,size:15,h:54))
            { OpenKnowledge(); inspected=Study.Milling; }
            if(Button(x+half+6,y+366,half,"Sawing\n"+SawingRate,size:15,h:54))
            { OpenKnowledge(); inspected=Study.Sawing; }
        }
    }
}
