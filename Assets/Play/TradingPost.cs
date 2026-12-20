using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        string postReceipt="";
        string Purse => town.Coins==1 ? "1 coin" : town.Coins+" coins";

        void ShowPost()
        {
            Deselect();
            postReceipt="";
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
            Label(x+6,y+48,324,26,here ? "Village stores  ·  Trade one per tap" : "Price board  ·  Visit to trade",16,true,Cream);
            for(int i=1;i<=(int)Good.Biscuit;i++)
            {
                var good=(Good)i;
                float row=y+78+45*(i-1);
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
            Label(x+6,y+394,324,30,postReceipt!="" ? postReceipt : hero<0 ?
                "Runa · A free hero with lodging here" : "Runa · "+town.Workers[hero].Status,15,true,Gold);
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
