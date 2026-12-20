using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        string postReceipt="";
        int noticeDay;

        string UntilDawn
        {
            get
            {
                int left=Town.DaySeconds-town.DayTick/20;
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
            string issue=town.MoveTo(0,1);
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
            string rank=rep>=3 ? "Trusted courier" : rep>0 ? "Courier" : "Newcomer";
            Label(x,y+98,336,29,"Day "+town.Day+"  ·  "+(paid ? "Completed" : carrying ? "In Runa’s care" : "Merchant request"),16,true,Gold);
            Label(x,y+128,336,38,town.ParcelTitle,21,true);
            Inset(new Rect(x+15,y+173,306,96),Walnut);
            Label(x+16,y+178,304,28,paid ? "Sealed parcel delivered" : "Sealed parcel to the village hall",17,true);
            Label(x+16,y+205,304,28,(paid ? "Next notice in " : "Due at dawn  ·  ")+UntilDawn,16);
            Label(x+16,y+233,304,28,(paid ? "Earned " : "")+Town.ParcelPay+" village coins  ·  +1 reputation",16,true,Gold);
            if(town.Adventurer>=0) Portrait(town.Adventurer,x+23,y+280,64);
            Label(x+84,y+282,231,28,"Runa  ·  "+rank,17,true);
            Label(x+84,y+311,231,25,"Reputation  "+rep+(rep<3 ? "  /  "+(rep==0 ? 1 : 3) : ""),16,true,Gold);
            string hint=noticeDay!=town.Day ? "Dawn has brought a new posting." :
                paid ? "The village purse now holds "+Purse+"." :
                !town.HallReady ? "Finish the village hall first." :
                town.Adventurer<0 ? "Invite Runa at the trading post first." :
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
                if(Button(action,y+426,207,"Guide Runa",true)) MeetRuna();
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

        void ShowPost()
        {
            Deselect();
            postReceipt="";
            noticeDay=0;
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

        void MeetRuna()
        {
            if(town.Adventurer<0)
            {
                if(!town.InviteHero()) return;
                world.AddFigures();
                world.Refresh(0,true);
            }
            follow=town.Adventurer;
            PlayAs();
            if(!Save()) Notice("Could not save your hero");
        }

        void Exchange(Good good,bool buy)
        {
            if(!town.Trade(good,buy)) return;
            postReceipt=(buy ? "Bought " : "Sold ")+good.ToString().ToLowerInvariant()+
                (buy ? "  ·  −" : "  ·  +")+Town.Price(good,buy)+(Town.Price(good,buy)==1 ? " coin" : " coins");
            if(!Save()) postReceipt="Trade made · Could not save";
        }

        void TradingPost()
        {
            float x=(W-336)/2,y=(H-482)/2;
            StonePanel(new Rect(x,y,336,482));
            Label(x+8,y+5,200,43,"Trading post",22,true,Gold);
            Label(x+199,y+6,87,42,Purse,16,true,Cream);
            if(Dismiss(new Rect(x+287,y+4,44,44))) { Back(); return; }
            bool here=town.AtPost;
            int hero=town.Adventurer;
            if(Tab(x+8,y+48,158,"Village stores",noticeDay==0)) { ShowPost(); return; }
            if(Tab(x+170,y+48,158,"Contracts",noticeDay!=0)) { ReadBoard(); return; }
            if(noticeDay!=0) { ContractCard(x,y); return; }
            for(int i=1;i<=(int)Good.Biscuit;i++)
            {
                var good=(Good)i;
                float row=y+94+44*(i-1);
                Icon(x+9,row+7,30,i-1);
                Label(x+39,row,88,44,good+"  "+town.Available(good),15,true);
                for(int side=0;side<2;side++)
                {
                    bool buy=side==1;
                    string issue=town.TradeIssue(good,buy);
                    string price=(buy ? "Buy " : "Sell ")+Town.Price(good,buy);
                    if(Button(x+127+101*side,row,98,price,here && issue=="",true,16))
                    {
                        if(issue!="") postReceipt=issue;
                        else Exchange(good,buy);
                    }
                }
            }
            Label(x+6,y+401,324,25,postReceipt!="" ? postReceipt : !here ? "Visit to trade · Village stock" :
                hero<0 ? "Trade one per tap · Runa joins for free" : "Village stores · Trade one per tap",15,true,Gold);
            bool playingHero=hero>=0 && town.Controlled==hero;
            if(here)
            {
                if(Button(x+9,y+426,318,hero<0 ? "Invite Runa & play" : playingHero ? "Return to Runa" :
                    "Guide Runa",true, size:17))
                {
                    if(playingHero) Back(); else MeetRuna();
                }
            }
            else
            {
                int visitor=town.Controlled>=0 ? town.Controlled : town.Player;
                if(Button(x+9,y+426,hero<0 ? 318 : 170,paused ? "Resume first" :
                    "Visit as "+town.Workers[visitor].Name,true,!paused,16)) VisitPost();
                if(hero>=0 && Button(x+183,y+426,144,playingHero ? "Back" : "Guide Runa",size:16))
                { if(playingHero) Back(); else MeetRuna(); }
            }
        }
    }
}
