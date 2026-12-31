using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        enum InnPage { Journal, Inbox, Archive, Requests, StoneBook, Read, Door, Bed, Table, Stones, Stories, Care, Kitchen, Guest, Edda, Welcome, Beacon, Market, Angling, News, Gems, Explore, Invitation, Song, Chat, Stairs, Company, Mittens }
        InnPage innPage;
        Letter reading;
        InnPage readOrigin;
        string MailLabel => $"Unread · {town.UnreadLetters}";
        string SupperLabel => town.SupperPromised ? "Signe · Bring a grilled fish" : "Signe · A supper request";
        string LampLabel => town.Beacon switch
        {
            BeaconJob.Agreed => "River lamp · Hang it at the post",
            BeaconJob.Lit => "River lamp · Return to Edda",
            BeaconJob.Paid => "River lamp · Completed",
            _ => "River lamp · A merchant’s request"
        };

        float journalPress;
        float JournalInset(bool held,float elapsed)
        {
            journalPress=reduced ? 0 : Mathf.MoveTowards(journalPress,held ? 1 : 0,elapsed/.09f);
            return 2*journalPress;
        }

        void JournalKey(float x,float y)
        {
            journalVisible=true;
            var bounds=new Rect(x,y,50,48);
            bool hot=bounds.Contains(pointer);
            if(hot) Box(bounds,Moss,18);
            bool held=hot && Input.GetMouseButton(0);
            float inset=JournalInset(held,Time.unscaledDeltaTime);
            ActionIcon(x+4+inset,y+3+inset,42-2*inset,MarkArt.Journal);
            if(panel!=Panel.Cave && town.UnreadLetters>0)
            {
                Outline(new Rect(x+29,y-2,20,20),new Color32(145,39,26,255),Brass,10);
                Label(x+29,y-2,20,20,town.UnreadLetters.ToString(),13,true,Cream);
            }
            if(ActionAt(bounds,"Journal"))
            {
                if(panel==Panel.Cave) InspectMine(MinePage.Gems);
                else OpenToday();
            }
        }

        void OpenToday()
        {
            town.AcknowledgeMail();
            ShowInnPage(InnPage.Journal);
        }

        void ReadFrom(Letter letter,InnPage origin)
        {
            if(!town.ReadLetter(letter)) return;
            readOrigin=origin;
            reading=letter;
            innPage=InnPage.Read;
        }

        void ShowInnPage(InnPage next)
        {
            journalOffset=0;
            innPage=next;
            Open(Panel.Lantern);
        }

        void LeaveInnPage()
        {
            if(innPage is InnPage.Explore or InnPage.Invitation or InnPage.Chat) innPage=InnPage.Door;
            else if(innPage==InnPage.Mittens) innPage=InnPage.Stairs;
            else if(innPage is InnPage.Stairs or InnPage.Song) innPage=InnPage.Chat;
            else if(innPage==InnPage.Company) innPage=InnPage.Table;
            else if(innPage==InnPage.Welcome) innPage=InnPage.Edda;
            else if(innPage is InnPage.Edda or InnPage.Guest or InnPage.News) innPage=InnPage.Table;
            else if(innPage==InnPage.Kitchen) innPage=InnPage.Door;
            else if(innPage==InnPage.Beacon) innPage=town.AtTable ? InnPage.Table : InnPage.Journal;
            else if(innPage==InnPage.Read) innPage=readOrigin;
            else if(innPage is InnPage.Inbox or InnPage.Archive or InnPage.Requests or InnPage.StoneBook or InnPage.Care or InnPage.Market or InnPage.Angling or InnPage.Gems) innPage=InnPage.Journal;
            else if(innPage==InnPage.Bed) innPage=InnPage.Door;
            else if(innPage is InnPage.Stories or InnPage.Stones) innPage=InnPage.Table;
            else CloseJournal();
        }

        void CloseJournal()
        {
            if(WalkingInCutaway) ReturnToWalk();
            else CloseTrail();
        }

        void WalkFromLetter(int x,int z)
        {
            CloseTrail();
            framingResident=true;
            Notice(town.MoveTo(x,z));
        }

        void InnPanel()
        {
            float x=(W-370)/2,y=H-338;
            if(town.KitchenTicks==0 && BookPage) { IllustratedJournal(); return; }
            bool inside=InPaintedInn;
            if(inside && InnRoom()) return;
            if(inside && W>=940) x=W-382;
            bool mail=town.KitchenTicks==0 && innPage==InnPage.Read;
            if(mail)
            {
                float height=MailHeight();
                y=(H-height)/2;
                HudPanel(x,y,370,height);
                Rule(x+16,y+height-69,338);
                bool close=readOrigin!=InnPage.Door;
                if(MailButton(x+14,y+height-58,close ? 144 : 342,"Back")) { LeaveInnPage(); return; }
                if(close && MailButton(x+164,y+height-58,192,"Close journal")) { CloseJournal(); return; }
                y+=12;
            }
            else
            {
                HudPanel(x,y,370,330);
                if(Button(x+10,y+275,100,"Back",size:16)) { LeaveInnPage(); return; }
            }
            void Heading(string text) => Label(x+4,y+6,362,31,text,21,true,Gold);
            void Body(string text) => Label(x+12,y+(mail ? 47 : 40),346,mail ? 99 : 107,text,16,true,Cream);
            bool Key(int row,string text,bool ready=true) => mail
                ? MailButton(x+14,y+148+row*49,342,text,row==0 && ready,ready)
                : Button(x+10,y+148+row*49,350,text,row==0,ready,16);
            if(!mail && !inside) Label(x+112,y+275,246,44,$"Day {town.Day}    {town.Hour:00}:{town.Minute:00}    ·    Runa",16,true,Gold);
            bool ready=town.CanArrangePack;
            if(town.KitchenTicks>0 && innPage!=InnPage.Care)
            {
                Heading("Cooking at the Lantern");
                Body($"Stay by the kitchen for {SimulationClock.NormalSeconds(town.KitchenTicks)}s to earn {town.KitchenPay} coins.\nWalking away cancels the shift.");
                if(Key(0,"Continue cooking")) CloseTrail();
                if(Key(1,"Leave without pay")) { town.KitchenTicks=0; CloseTrail(); }
                return;
            }
            switch(innPage)
            {
                case InnPage.News:
                    Heading("Around the Lantern table");
                    if(!town.AtTable) { Body("The table is cleared. Come back at 18:00."); return; }
                    int market=town.Day+3-town.Day%3;
                    string forecast=town.WeatherTomorrow==Weather.Rain ?
                        "Rain tomorrow. The trout will be rising." : town.SilverFly ?
                        "Try the silver fly at dawn for silver trout." : "A silver fly lies under the falls.";
                    string lead=!town.AppleSeedling ? "Take a sapling from the wild orchard." :
                        !town.LookoutSurveyed ? "Try the old tower for a view beyond the mist." :
                        !town.ToolSalvaged ? "There’s a hammer in the lumber camp." : "The old stone arch leads underground.";
                    string speaker=town.SeatedGuest?.Name ?? "Edda";
                    string visit=town.MarketOpen ? "Yrsa leaves at 19:00." : $"Yrsa returns on day {market}.";
                    Body($"{speaker} · {lead}\nTrader · {visit}\nEdda · {forecast}");
                    if(Key(0,$"Stew · {town.StewPrice} coins · Have {town.Purse}",town.Purse>=town.StewPrice && town.StewLeft>0)
                        && town.BuyStew(false)) Save();
                    if(Key(1,"Trade grilled fish for stew",town.GrilledFish>0 && town.StewLeft>0)
                        && town.BuyStew(true)) Save();
                    return;
                case InnPage.Read:
                    LetterHeading(x,y);
                    if(reading==Letter.Edda)
                    {
                        Body(town.SoloJourney ? "It’s Lantern Night! Come help me call\nour friends and light the courtyard.\n\nLantern Inn · 18:00 to 22:00" : "I’ve set a place by the lantern. Bring a tale\nor try to beat me at Last Stone.\n\nTonight, 18:00 to 22:00. No charge.");
                        if(!Personal) break;
                        if(town.DayTick>=Town.NightTick) Label(x,y+148,370,44,"Closed tonight · Try again tomorrow",16);
                        else if(town.InvitedDay!=town.Day)
                        {
                            if(Key(0,"Accept tonight")) town.AcceptEvening();
                        }
                        else Label(x,y+148,370,44,town.VisitDay==town.Day ? "You joined tonight" : "Your seat is saved",17,true,Gold);
                        if(Key(1,town.AtInn ? "Lantern Inn" : "Walk to inn",ready))
                        {
                            if(town.AtInn) innPage=InnPage.Door;
                            else WalkFromLetter(town.InnX,town.InnZ+1);
                        }
                    }
                    else if(reading==Letter.Village)
                    {
                        Body("Runa, we linger by the hall after supper.\nCome say hello or suggest a walk for two.\nWe left a book of our favourite places\nby the door.");
                        if(!Personal) break;
                        if(Key(0,"Neighbour book")) OpenNeighbour(0);
                    }
                    else if(reading==Letter.Marta)
                    {
                        Body("Erik and I have packed the cart.\nChoose a site and we’ll bring supplies\nto build your village hall.");
                        if(!Personal) break;
                        if(town.InvitationSent) Label(x,y+148,370,44,"The cart has arrived",16);
                        else if(Key(0,"Found village",ready)) ChooseHall();
                    }
                    else
                    {
                        Body(reading==Letter.Nils ?
                            "The wheel’s song woke me this morning.\nI’ve put aside the first sack for you.\nCome by the river when you can." :
                            "Dear Runa, the wheel stopped turning.\nA traveller came in hungry. Could you\nbring a grilled fish to the trading post?\nI’ll tell you what happened.    — Signe");
                        if(!Personal) break;
                        if(SigneMissions && Key(2,"Unfold the sketch")) { Open(Panel.Enclosure); return; }
                        if(SigneMissions && Key(1,"Missions")) { Open(Panel.Missions); return; }
                        if(reading==Letter.Nils || town.SupperShared)
                        {
                            if(Key(0,"Mill story",ready))
                            {
                                if(town.SoloJourney) Map(); else Open(Panel.PersonalMeals);
                                trailPage=TrailPage.Mill;
                            }
                        }
                        else if(Key(0,town.AtPost ? "Talk to Signe" : "Walk to Signe",ready))
                        {
                            if(!town.AtPost) WalkFromLetter(town.PostX,Town.PostZ+1);
                            else
                            {
                                if(town.SoloJourney) Map(); else Open(Panel.PersonalMeals);
                                trailPage=TrailPage.Neighbour;
                            }
                        }
                    }
                    break;
                case InnPage.Door:
                    Conversation(x,y,town.Visits==0 ? "Cold hands? Come in, traveller. There’s always a free bed upstairs." :
                        town.Wins>0 ? "Our Last Stone champion! I’ve been practising, you know." :
                        town.LastTale==Tale.Mill ? "I can hear that wheel from here, Runa." :
                        "Welcome back, Runa. The usual seat?");
                    Label(x+10,y+113,350,31,"Free beds   ·   Evening table 18:00–22:00",15,true,Gold);
                    if(Key(0,"Walk to inn",ready)) WalkFromLetter(town.InnX,town.InnZ+1);
                    break;
                case InnPage.Care: case InnPage.Guest:
                case InnPage.Welcome: case InnPage.Beacon:
                    LanternLife(x,y);
                    break;
                case InnPage.Stories:
                    if(town.TaleDay==town.Day)
                    {
                        Speech(x,y+10,"Runa",town.LastTale switch
                        {
                            Tale.Mill => "The wheel turned. Nils stood quite still. Then he started singing!",
                            Tale.Supper => "He offered me half the fish before he even knew my name.",
                            Tale.Home => "We lifted the last beam and a swallow flew in. Our first neighbour!",
                            _ => "I chased a light into the mist. By dawn I’d found a whole valley!"
                        },height:113);
                        Speech(x,y+130,"Edda",TaleReply(town.LastTale),reply:true,height:110);
                        Label(x,y+241,370,30,"Another tale tomorrow",15,true,Gold);
                        break;
                    }
                    Heading("A tale for the table");
                    for(var tale=Tale.Road;tale<=Tale.Home;tale++)
                    {
                        string topic=tale switch
                        {
                            Tale.Road => "My first morning on the road",
                            Tale.Supper => "A hot supper for Signe’s guest",
                            Tale.Mill => "How the mill got its wheel back",
                            _ => "The day we raised a village"
                        };
                        bool known=town.KnowsTale(tale);
                        if(Button(x+10,y+46+((int)tale-1)*55,350,known ? topic : "Still to discover",false,known,16))
                            town.ShareTale(tale);
                    }
                    break;
            }
        }

        static string TaleReply(Tale tale) => tale switch
        {
            Tale.Mill => "“Nils brought flour for our first loaf.\nI saved you the heel, Runa.”",
            Tale.Supper => "“That traveller came by here next.\nHe still talks about your grilled fish.”",
            Tale.Home => "“I saw the roof go up. You can see it\nfrom the bend in the road.”",
            _ => "“I came here on foot too. One bag,\ntwo wet boots and no idea I’d stay.”"
        };
    }
}
