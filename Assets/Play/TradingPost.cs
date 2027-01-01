using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        string postReceipt="";
        int noticeDay;
        bool surveyPage,orePage,merchantPage,gemPage,districtPage;

        bool TrailButton(float x,float y,float width,string title,bool primary=false,bool enabled=true)
        {
            zones.Add(new Rect(x,y,width,44));
            return Button(x,y,width,title,primary,enabled,16);
        }

        void ReadTrail()
        {
            ShowPost();
            surveyPage=true;
        }

        void AcceptTrail()
        {
            if(!town.StartSearch()) return;
            if(!Save()) postReceipt="Search started · Could not save";
        }

        void FollowSurveyor()
        {
            if(!town.GuidingHero || town.Survey!=SurveyState.Searching) return;
            for(int i=0;i<3;i++)
                if(town.Lead(i).Kind==Secret.Cabin)
                {
                    rumour=i;
                    FollowLead();
                    return;
                }
        }

        void SurveyCard(float x,float y)
        {
            bool found=town.Survey==SurveyState.Charted, active=town.Survey==SurveyState.Searching;
            string chartSide=town.SurveyChartOffset<0 ? "west" : "east";
            Label(x,y+98,336,29,"Trusted courier  ·  "+(found ? "Complete" : active ? "Searching" : "New lead"),16,true,Gold);
            Label(x,y+128,336,38,found ? "The surveyor’s chart" : "The missing surveyor",21,true);
            Inset(new Rect(x+15,y+173,306,105),Walnut);
            Label(x+27,y+175,282,100,found ?
                "With Runa’s directions the surveyor found the way home. Their chart shows the land "+chartSide+" of the cabin." :
                "Our surveyor went "+town.CabinFromHall+" before the storm. Look for shelter in the lost cabin. Show them the way home.",16);
            Label(x+10,y+285,316,35,found ? "Chart recorded on the map" : "Reward · A chart of distant land",17,true,Gold);
            Label(x+10,y+320,316,30,found ? "One rescue in this valley" : "Free to accept  ·  No deadline",16);
            bool near=active && town.AtSecret(Secret.Cabin);
            Label(x+7,y+352,322,62,postReceipt!="" ? postReceipt : found ? "Daily contracts are still available." :
                !town.GuidingHero ? "Guide Runa to take this lead." :
                near ? "Go inside to help the surveyor." : active ? "You can leave the trail and return later." :
                town.AtPost ? "Accept first, then choose when to walk." : "Meet the merchant at the trading post.",16,true);
            if(Button(x+9,y+426,105,active || found ? "Close" : "Later",size:16)) { Back(); return; }
            float action=x+120;
            if(found)
            {
                if(Button(action,y+426,207,"Contracts",true)) ReadBoard();
            }
            else if(!town.GuidingHero)
            {
                if(Button(action,y+426,207,"Guide Runa",true)) GuideRuna();
            }
            else if(near)
            {
                if(Button(action,y+426,207,"Visit cabin",true)) OpenRoom(town.EnterRuin());
            }
            else if(!active && town.AtPost)
            {
                if(Button(action,y+426,207,"Accept search",true)) AcceptTrail();
            }
            else if(Button(action,y+426,207,paused ? "Resume first" : !town.CanArrangePack ?
                "Finish action first" : active ? "Walk to cabin" : "Walk to post",true,!paused && town.CanArrangePack,16))
            {
                if(active) FollowSurveyor(); else VisitPost();
            }
        }

        string UntilDawn
        {
            get
            {
                int left=SimulationClock.NormalSeconds(Town.DaySeconds*20-town.DayTick);
                return $"{left/60}:{left%60:00}";
            }
        }

        void ReadBoard()
        {
            ShowPost();
            noticeDay=town.Day;
        }

        void SignParcel()
        {
            if(!town.AcceptParcel(noticeDay)) return;
            Map();
            if(Save()) Notice("Sealed parcel · Deliver before dawn");
        }

        void WalkParcel()
        {
            Map();
            Deselect();
            Choose(PlotKind.Walk);
            town.Hold();
            string issue=town.MoveTo(town.HomeX,town.HomeZ);
            Notice(issue=="" ? "Walking to the village hall" : issue);
        }

        void HandInParcel()
        {
            if(!town.DeliverParcel()) { Notice("Make room in the village purse"); return; }
            ReadBoard();
            if(!Save()) postReceipt="Payment made · Could not save";
        }

        void ContractCard(float x,float y)
        {
            bool paid=town.Contract==ContractState.Paid, carrying=town.Contract==ContractState.Carrying;
            int rep=town.HeroReputation;
            string next=rep==0 ? "1 for Courier" : rep<3 ? "3 for Trusted" : "";
            Label(x,y+98,336,29,"Day "+town.Day+"  ·  "+(paid ? "Completed" : carrying ? "In Runa’s care" : "Merchant request"),16,true,Gold);
            Label(x,y+128,336,38,town.ParcelTitle,21,true);
            Inset(new Rect(x+15,y+173,306,96),Walnut);
            Label(x+16,y+178,304,28,paid ? "Sealed parcel delivered" : "Sealed parcel to the village hall",17,true);
            Label(x+16,y+205,304,28,(paid ? "Next notice in " : "Due at dawn  ·  ")+UntilDawn,16);
            Label(x+16,y+233,304,28,(paid ? "Earned " : "")+Town.ParcelPay+" village coins  ·  +1 reputation",16,true,Gold);
            if(town.Adventurer>=0) Portrait(town.Adventurer,x+23,y+280,64);
            Label(x+84,y+282,231,28,"Runa  ·  "+town.HeroStanding,17,true);
            Label(x+84,y+311,231,25,"Reputation "+rep+(next=="" ? "" : "  ·  "+next),15,true,Gold);
            string hint=noticeDay!=town.Day ? "Dawn has brought a new posting." :
                paid && town.TrustedCourier && town.Survey==SurveyState.Unheard ? "New lead · Open Search at the post." :
                paid ? "The village purse now holds "+Purse+"." :
                !town.HallReady ? "Finish the village hall first." :
                !town.GuidingHero ? "Only Runa can handle this parcel." :
                carrying ? town.AtHall ? "Hand it over to receive payment." : "Take the parcel to the hall entrance." :
                !town.AtPost ? "Visit the post as Runa to accept." : "Free to accept · Uses no pack slots";
            Label(x+7,y+350,322,55,postReceipt!="" ? postReceipt : hint,16,true,Cream);
            if(Button(x+9,y+426,105,paid || carrying ? "Close" : "Decline",size:16)) { Back(); return; }
            float action=x+120;
            if(noticeDay!=town.Day)
            {
                if(Button(action,y+426,207,"Review new notice",true,size:16)) ReadBoard();
            }
            else if(paid || !town.HallReady || town.Adventurer<0)
            {
                if(Button(action,y+426,207,"Trading post",true)) ShowPost();
            }
            else if(!town.GuidingHero)
            {
                if(Button(action,y+426,207,"Guide Runa",true)) GuideRuna();
            }
            else if(carrying && town.AtHall)
            {
                if(Button(action,y+426,207,"Deliver parcel",true)) HandInParcel();
            }
            else if(!carrying && town.AtPost)
            {
                if(Button(action,y+426,207,"Accept for free",true)) SignParcel();
            }
            else if(Button(action,y+426,207,paused ? "Resume first" : !town.CanArrangePack ?
                "Finish action first" : carrying ? "Walk to hall" : "Walk to post",true,!paused && town.CanArrangePack,16))
            {
                if(carrying) WalkParcel(); else VisitPost();
            }
        }

        string Purse => town.Coins==1 ? "1 coin" : town.Coins+" coins";

        void ShowPost(bool ores=false)
        {
            relayRevision=null;
            districtPage=false;
            merchantPage=false;
            orePage=ores;
            gemPage=false;
            Deselect();
            postReceipt="";
            noticeDay=0;
            surveyPage=false;
            Open(Panel.Post);
        }

        void VisitPost()
        {
            follow=town.Controlled>=0 ? town.Controlled : town.Player;
            PlayAs();
            town.Hold();
            Choose(PlotKind.Walk);
            string issue=town.MoveTo(town.PostX,Town.PostZ+1);
            Notice(issue=="" ? "Walking to the trading post" : issue);
        }

        void GuideRuna()
        {
            follow=town.Adventurer;
            PlayAs();
            if(!Save()) Notice("Could not save your hero");
        }

        void Exchange(Good good,bool buy)
        {
            int price=town.TradePrice(good,buy);
            if(!town.Trade(good,buy)) return;
            postReceipt=(buy ? "Bought " : "Sold ")+good.ToString().ToLowerInvariant()+
                (buy ? "  ·  −" : "  ·  +")+price+(price==1 ? " coin" : " coins");
            if(!Save()) postReceipt="Trade made · Could not save";
        }

        int? relayRevision;
        bool connectedPass;

        bool MerchantRelay()
        {
            if(!town.PassOpen || !town.HallReady) return false;
            if(relayRevision!=town.MapRevision)
            {
                relayRevision=town.MapRevision;
                connectedPass=town.PassConnected;
            }
            return connectedPass;
        }

        void MerchantCard(float x,float y)
        {
            bool waiting=town.PickupWaiting, paid=town.PickupDay==town.Day;
            bool planning=town.HallStage<3;
            string region=town.RiverSource<0 ? "Across the river" : Town.Places[town.RiverSource].Name;
            Label(x,y+100,336,32,region,22,true,Gold);
            bool relay=waiting || paid ? town.ViaPass : MerchantRelay();
            int duration=SimulationClock.NormalSeconds(relay ? Town.RelayJourney : Town.MerchantJourney);
            string way=relay ? "Rowan Pass" : town.PassOpen ? "Old road" : "Hall pickup";
            Label(x,y+133,336,28,$"{way}  ·  Once a day  ·  {duration} s",16);
            Inset(new Rect(x+10,y+171,316,89),Pine);
            var left=town.Projects().Left;
            Label(x,y+174,336,26,"After building commitments",16,true,Gold);
            Label(x,y+200,336,28,$"{Mathf.Max(0,left.Planks)} spare {(left.Planks==1 ? "plank" : "planks")}   ·   {Mathf.Max(0,left.Stone)} spare stone",16);
            Label(x,y+228,336,26,$"{town.StoredSuppers} suppers stored   ·   Need 2",15);
            string Deal(Good good) => good==Good.Plank ? "2 planks for 1 stone" : "2 stone for 1 plank";
            if(waiting || paid)
            {
                string receipt=town.Pickup==Good.Plank ? "−2 planks   ·   +1 stone" : "−2 stone   ·   +1 plank";
                Label(x,y+275,336,34,paid ? receipt : "Promised  ·  "+Deal(town.Pickup),17,true,Gold);
                string issue=town.PickupIssue(town.Pickup);
                Label(x,y+312,336,31,paid ? "New offers at dawn" : town.PickupTicks>0 ?
                    $"Merchant arrives in {SimulationClock.NormalSeconds(town.PickupTicks)} s" : "Merchant at the hall",17);
                string status=paid ? "See today’s trade in Goods" : issue!="" ? issue : "Local needs come first";
                if(planning && (paid || issue=="")) status=HallForecast(paid ? Good.None : town.Pickup);
                if(waiting && planning && issue=="") status="If collected\n"+status;
                Label(x,y+346,336,49,status,15,true,Gold);
                if(waiting && Button(x+12,y+399,312,"Cancel pickup",size:17) && town.CancelPickup())
                    postReceipt=Save() ? "Cancelled · No goods taken" : "Cancelled · Could not save";
            }
            else
            {
                void Offer(Good good,float row)
                {
                    string issue=town.PickupIssue(good);
                    ItemPicture(new PackSlot {Good=good,Count=2},x+16,row+5,34);
                    if(Button(x+58,row,266,"Offer "+Deal(good),false,issue=="",16) && town.OrderPickup(good))
                        postReceipt=Save() ? "" : "Ordered · Could not save";
                    Label(x+8,row+45,320,29,issue!="" ? issue : planning ? HallForecast(good) : "Available",15,true,Gold);
                }
                Offer(Good.Plank,y+277);
                Offer(Good.Stone,y+363);
            }
            bool needsCraft=town.RiverCraft==RegionalCraft.None;
            Label(x,y+450,336,27,postReceipt!="" ? postReceipt : needsCraft ?
                town.HallReady ? RiverTip() : "Finish the village hall first" : paid ? "One exchange completed today" :
                waiting ? "Close to resume · Cancel before pickup" : planning ? "Estimates after pickup" : "Cancel any time before pickup",15);
            if(needsCraft) RiverButton(x+8,y+478,154);
            if(Button(x+(needsCraft ? 168 : 12),y+478,needsCraft ? 160 : 312,"Great Stave Hall",size:16))
            { projectPlan=null; projectPage=0; Open(Panel.StaveHall); }
        }

        void SellGemstones(float x,float y)
        {
            for(int i=0;i<GemMine.Levels;i++)
            {
                float row=y+102+54*i;
                bool found=town.Cave.Found(i);
                GemIcon(i,x+31,row+24,44,found);
                Label(x+53,row,132,27,found ? GemMine.GemNames[i] : "Level "+(i+1),17,true,Cream);
                Label(x+53,row+23,132,24,found ? "Held "+town.Cave.Gems[i] : "Undiscovered",15,false,Gold);
                if(Button(x+190,row,136,"Sell · "+GemMine.Prices[i]+(GemMine.Prices[i]==1 ? " coin" : " coins"),false,town.CanSellGem(i),15,47)
                    && town.SellGem(i))
                {
                    postReceipt=Save() ? GemMine.GemNames[i]+" sold · +"+GemMine.Prices[i]+(GemMine.Prices[i]==1 ? " coin" : " coins") : "Sold · Could not save";
                    return;
                }
            }
            Label(x+5,y+430,326,31,postReceipt!="" ? postReceipt : town.AtPost ?
                "Sold stones stay in your journal" : "Bring Runa to the trading post",16,true,Gold);
            if(Button(x+9,y+470,154,"Gem journal",size:16)) ShowInnPage(InnPage.Gems);
            if(!town.GuidingHero)
            {
                if(Button(x+169,y+470,158,"Guide Runa",true,town.CanGuideRunaToLandmark,16)) GuideRuna();
                return;
            }
            if(Button(x+169,y+470,158,town.AtPost ? "Back" : "Visit post",true,
                town.AtPost || !paused && town.CanGuideRunaToLandmark,16))
            {
                if(town.AtPost) Back();
                else VisitPost();
            }
        }

        void DistrictBoard(float x,float y,float height)
        {
            string leader=town.Leader==TradeDistrict.None ? "Sell two of one good to lead" : town.Leader+" leads · Beat its total to lead";
            Label(x+6,y+94,324,26,leader,16,true,Gold);
            Label(x+6,y+118,324,22,"Sell one from stores · Open workplace required",14);
            float pitch=(height-226)/5;
            for(var d=TradeDistrict.Fishing;d<=TradeDistrict.Industry;d++)
            {
                var (kind,good,_)=Town.Specialty(d);
                float row=y+142+((int)d-1)*pitch;
                bool fish=d==TradeDistrict.Fishing;
                string item=fish ? "Smoked fish" : good.ToString();
                int stock=fish ? town.SmokedFish : town.Available(good);
                int price=fish ? 1 : town.TradePrice(good,false);
                string issue=fish ? town.SmokedSaleIssue : town.TradeIssue(good,false);
                bool active=town.HasDistrict(d);
                Box(new Rect(x+6,row,217,pitch-4),Binding,9);
                Picture(new Rect(x+8,row,44,44),world.BuildPortrait(kind));
                Label(x+51,row,169,22,d+" · "+town.Exports[(int)d]+" sold",15,true,d==town.Leader ? Gold : Cream);
                Label(x+51,row+21,169,22,(active ? "" : "Need ")+BuildingName(kind),14,false,active ? Cream : Gold);
                if(PriceKey(new Rect(x+227,row,103,pitch-4),item+" ×"+stock+"\nSell +"+price,active && issue=="",14))
                {
                    if(!active) postReceipt="Build or resume "+BuildingName(kind);
                    else if(issue!="") postReceipt=issue;
                    else if(!fish) Exchange(good,false);
                    else if(town.SellSmokedFish()) postReceipt=Save() ? "Sold smoked fish · +1 coin" : "Trade made · Could not save";
                    return;
                }
            }
            string activity=town.FairHost==TradeDistrict.None ? "No gathering yet" :
                "Day "+town.FairDay+" · "+Town.Specialty(town.FairHost).Activity;
            Label(x+5,y+height-84,326,24,postReceipt!="" ? postReceipt : activity,15,true,Gold);
            Label(x+6,y+height-59,210,48,town.SalesLeft+" sales left today\n"+
                (town.FairPending ? town.Leader+" · Next free break" : town.FairHost==TradeDistrict.None ? "Ties keep the leader" :
                town.FairAtFire ? "At the bonfire" : "In the square"),14);
            if(Button(x+218,y+height-56,110,"Back",size:16)) Back();
        }

        // Unavailable quotes are still tappable to explain the trade constraint.
        bool PriceKey(Rect hit,string price,bool ready,int size)
        {
            if(ready) return Button(hit,price,size:size);
            Box(new Rect(hit.x+2,hit.y+1,hit.width-4,hit.height-5),Ink,10);
            Label(hit.x,hit.y,hit.width,hit.height-3,price,size,true,
                hit.Contains(pointer) ? Gold : new Color32(171,190,201,255));
            return ActionAt(hit,price);
        }

        void TradingPost()
        {
            float height=noticeDay==0 && !surveyPage ? Mathf.Min(H,526) : 482;
            float x=(W-336)/2,y=(H-height)/2;
            PanelSurface(new Rect(x,y,336,height));
            FieldHeading(x,y,336,Vista.Meadow,"Trading post",Purse);
            StoryFace(x+4,y+1,44,surveyPage ? "Surveyor" : "Merchant");
            if(Dismiss(new Rect(x+287,y+4,44,44))) { districtPage=false; Back(); return; }
            bool here=town.AtPost;
            int hero=town.Adventurer;
            bool unlocked=town.TrustedCourier;
            bool offers=overview && merchantPage;
            bool stores=noticeDay==0 && !surveyPage && !offers && !districtPage;
            if(town.SoloJourney || overview && gemPage)
            {
                Label(x+9,y+49,318,44,"Gemstones",19,true,Gold);
                SellGemstones(x,y);
                return;
            }
            if(overview)
            {
                if(Tab(x+6,y+48,60,"Stores",stores && !orePage)) { ShowPost(); return; }
                if(Tab(x+67,y+48,48,"Ores",stores && orePage)) { ShowPost(true); return; }
                if(Tab(x+116,y+48,84,"Contracts",noticeDay!=0)) { ReadBoard(); return; }
                if(Tab(x+201,y+48,61,"Offers",offers)) { ShowPost(); merchantPage=true; return; }
                if(unlocked && Tab(x+263,y+48,68,town.Survey==SurveyState.Charted ? "Chart" : "Search",surveyPage))
                { ReadTrail(); return; }
            }
            else
            {
                if(Tab(x+6,y+48,62,"Stores",stores && !orePage && !gemPage)) { ShowPost(); return; }
                if(Tab(x+69,y+48,48,"Ores",stores && orePage)) { ShowPost(true); return; }
                if(Tab(x+118,y+48,55,"Gems",gemPage)) { ShowPost(); gemPage=true; return; }
                if(Tab(x+174,y+48,85,"Contracts",noticeDay!=0)) { ReadBoard(); return; }
                if(unlocked && Tab(x+260,y+48,70,town.Survey==SurveyState.Charted ? "Chart" : "Search",surveyPage))
                { ReadTrail(); return; }
            }
            if(districtPage) { DistrictBoard(x,y,height); return; }
            if(offers) { MerchantCard(x,y); return; }
            if(surveyPage) { SurveyCard(x,y); return; }
            if(noticeDay!=0) { ContractCard(x,y); return; }
            if(!overview && gemPage)
            {
                SellGemstones(x,y);
                return;
            }
            int first=orePage ? (int)Good.Copper : 1;
            int end=orePage ? ProductionCatalog.GoodSlots : (int)Good.Copper;
            bool districts=town.OpenMeadow && town.FoundedVillage;
            float top=districts ? 142 : 124;
            float pitch=Mathf.Min(51,(height-top-86)/((int)Good.Copper-1));
            string order=town.SalesLeft==0 ? "Sales closed · Come back tomorrow" :
                $"Sell {town.SalesLeft} more today · "+(town.OrderLeft==0 ? "Order filled" :
                $"{town.OrderGood} ×{town.OrderLeft}  +{town.OrderBonus} each");
            if(districts)
            {
                if(Button(x+230,y+94,98,"Districts",size:16))
                {
                    districtPage=true;
                    postReceipt="";
                    return;
                }
                Label(x+6,y+94,221,44,order.Replace(" · ","\n"),15,true,Gold);
            }
            else Label(x+6,y+94,324,28,order,15,true,Gold);
            for(int i=first;i<end;i++)
            {
                var good=(Good)i;
                float row=y+top+pitch*(i-first);
                Box(new Rect(x+6,row,117,pitch-4),Binding,9);
                ItemPicture(new PackSlot {Good=good,Count=1},x+9,row+(pitch-42)/2,38);
                Label(x+46,row,76,23,good.ToString(),15,true,good==town.OrderGood && town.OrderLeft>0 ? Gold : (Color?)null);
                Label(x+46,row+20,76,pitch-24,town.Available(good).ToString(),16,true,Gold);
                for(int side=0;side<2;side++)
                {
                    bool buy=side==1;
                    string issue=town.TradeIssue(good,buy);
                    string price=(buy ? "Buy " : "Sell ")+town.TradePrice(good,buy);
                    if(PriceKey(new Rect(x+127+101*side,row,98,pitch-4),price,here && issue=="",16))
                    {
                        if(issue!="") postReceipt=issue;
                        else Exchange(good,buy);
                    }
                }
            }
            if(orePage)
            {
                float forge=y+top+pitch*(end-first);
                Panorama(Vista.Smith,new Rect(x+9,forge,318,50));
                Box(new Rect(x+83,forge+7,170,36),Binding,15);
                Label(x,forge+7,336,36,"At the hall forge",18,true,Gold,titleFont);
                Label(x,forge+52,336,84,"Copper ore → copper pickaxe\nZinc + copper ingot → brass grip\nGold ore → pickaxe inlay",16);
            }
            Label(x+6,y+height-81,324,25,postReceipt!="" ? postReceipt : !here ? "Visit to trade · Village stock" :
                "Village stores · Trade one per tap",15,true,Gold);
            bool playingHero=hero>=0 && town.Controlled==hero;
            if(here)
            {
                if(Button(x+9,y+height-56,154,"Read board",true,size:17)) ReadBoard();
                else if(Button(x+169,y+height-56,158,playingHero ? "Return to Runa" :
                    "Guide Runa",size:16))
                {
                    if(playingHero) Back(); else GuideRuna();
                }
            }
            else
            {
                int visitor=town.Controlled>=0 ? town.Controlled : town.Player;
                if(Button(x+9,y+height-56,hero<0 ? 318 : 170,paused ? "Resume first" :
                    "Visit as "+town.Workers[visitor].Name,true,!paused,16)) VisitPost();
                if(hero>=0 && Button(x+183,y+height-56,144,playingHero ? "Back" : "Guide Runa",size:16))
                { if(playingHero) Back(); else GuideRuna(); }
            }
        }
    }
}
