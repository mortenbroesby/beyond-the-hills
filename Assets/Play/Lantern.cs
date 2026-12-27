using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        enum InnPage { Journal, Inbox, Archive, Read, Door, Bed, Table, Stones, Stories, Care, Kitchen, Guest, Edda, Welcome, Beacon, Market, Angling, News }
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
            var bounds=new Rect(x,y,50,48);
            bool hot=bounds.Contains(pointer);
            Outline(bounds,hot ? Moss : Pine,hot ? Gold : Line,22);
            bool held=hot && Input.GetMouseButton(0);
            float inset=JournalInset(held,Time.unscaledDeltaTime);
            ActionIcon(x+4+inset,y+3+inset,42-2*inset,MarkArt.Journal);
            if(town.UnreadLetters>0)
            {
                Box(new Rect(x+28,y-2,22,22),Gold,11);
                Label(x+28,y-2,22,22,town.UnreadLetters.ToString(),14,true,Ink);
            }
            if(ActionAt(bounds,"Journal")) ShowInnPage(InnPage.Journal);
        }

        void ReadFrom(Letter letter,InnPage origin)
        {
            if(!town.ReadLetter(letter)) return;
            readOrigin=origin;
            reading=letter;
            innPage=InnPage.Read;
        }

        void JournalPage(float x,float y)
        {
            Label(x,y+5,370,33,"Runa’s journal",22,true,Gold);
            bool cart=town.OpenMeadow;
            Label(x,y+36,370,24,cart ? "Letters and trade" : "Letters",15,true,Cream);
            if(Button(x+10,y+61,cart ? 114 : 172,MailLabel,size:16,h:46)) innPage=InnPage.Inbox;
            if(Button(x+(cart ? 128 : 188),y+61,cart ? 96 : 172,"Archive",size:16,h:46)) innPage=InnPage.Archive;
            if(cart && Button(x+228,y+61,132,town.MarketOpen ? "Cart in town" : "Market days",town.MarketOpen,size:16,h:46))
                innPage=InnPage.Market;
            Label(x,y+108,370,24,"Activities",15,true,Cream);
            if(!Personal)
            {
                Label(x,y+143,370,40,"Guide Runa to reply or start an activity.",16,true,Cream);
                if(Button(x+10,y+190,350,"Play as Runa",size:16))
                {
                    ExecuteMap(MapCommand.Role,0);
                    if(Personal) ShowInnPage(InnPage.Journal);
                }
                return;
            }
            bool Entry(int row,string text) => Button(x+10,y+133+row*47,350,text,size:16,h:44);
            if(Entry(0,town.SupperShared ? "Mill story" : SupperLabel))
            {
                if(!town.SupperShared) ReadFrom(Letter.Signe,InnPage.Journal);
                else
                {
                    if(town.SoloJourney) Map(); else Open(Panel.PersonalMeals);
                    trailPage=TrailPage.Mill;
                }
            }
            if(Entry(1,LampLabel)) innPage=InnPage.Beacon;
            if(Button(x+10,y+227,172,"Runa’s day",size:16,h:46)) innPage=InnPage.Care;
            if(Button(x+188,y+227,172,"Last Stone",size:16,h:46)) ReadFrom(Letter.Edda,InnPage.Journal);
            if(cart && Button(x+114,y+275,92,"Fish log",size:16)) innPage=InnPage.Angling;
            if(Button(x+(cart ? 210 : 120),y+275,cart ? 150 : 240,"Explore rumours",size:16,enabled:!town.SettlersComing && !town.BuildingStop)) ReadRumour();
        }

        void ShowInnPage(InnPage next)
        {
            innPage=next;
            Open(Panel.Lantern);
        }

        void LeaveInnPage()
        {
            if(innPage==InnPage.Welcome) innPage=InnPage.Edda;
            else if(innPage is InnPage.Edda or InnPage.Guest or InnPage.News) innPage=InnPage.Table;
            else if(innPage==InnPage.Kitchen) innPage=InnPage.Door;
            else if(innPage==InnPage.Beacon) innPage=town.AtTable ? InnPage.Table : InnPage.Journal;
            else if(innPage==InnPage.Read) innPage=readOrigin;
            else if(innPage is InnPage.Inbox or InnPage.Archive or InnPage.Care or InnPage.Market or InnPage.Angling) innPage=InnPage.Journal;
            else if(innPage==InnPage.Bed) innPage=InnPage.Door;
            else if(innPage is InnPage.Stories or InnPage.Stones) innPage=InnPage.Table;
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
            HudPanel(x,y,370,330);
            Outline(new Rect(x+5,y+5,360,320),Color.clear,new Color32(206,168,103,74),14);
            void Heading(string text) => Label(x+4,y+6,362,31,text,21,true,Gold);
            void Body(string text) => Label(x+12,y+40,346,107,text,16,true,Cream);
            bool Key(int row,string text,bool ready=true) =>
                Button(x+10,y+148+row*49,350,text,row==0,ready,16);
            if(Button(x+10,y+275,100,"Back",size:16)) { LeaveInnPage(); return; }
            if(innPage==InnPage.Journal && town.KitchenTicks==0) { JournalPage(x,y); return; }
            if(innPage==InnPage.Table && town.AtTable)
            {
                if(Button(x+116,y+275,244,"Tonight’s news & supper",size:16)) innPage=InnPage.News;
            }
            else Label(x+112,y+275,246,44,$"Day {town.Day}    {town.Hour:00}:{town.Minute:00}    ·    Runa",16,true,Gold);
            bool ready=town.CanArrangePack;
            if(town.KitchenTicks>0 && innPage!=InnPage.Care)
            {
                Heading("Cooking at the Lantern");
                Body($"Stay by the kitchen for {(town.KitchenTicks+19)/20}s to earn {town.KitchenPay} coins.\nWalking away cancels the shift.");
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
                case InnPage.Angling:
                    Heading("Runa’s fishing records");
                    Label(x+7,y+39,356,28,town.LastLength==0 ? "Long cast in the band to reach deep water" : "Last · "+town.FishReport,16,true,Cream);
                    string[] tips={"Any hour","Evening","Dawn or rain","Fly at dawn, dusk or in rain"};
                    for(int i=0;i<4;i++)
                    {
                        int cm=town.FishRecords[i];
                        Label(x+12,y+70+i*48,346,26,Town.FishName((FishKind)(i+1))+" · "+(cm==0 ? "—" : cm+" cm"),17,true,Gold);
                        Label(x+12,y+94+i*48,346,21,tips[i],14,true,Cream);
                    }
                    return;
                case InnPage.Market:
                    Heading("Yrsa’s travelling cart");
                    string stop=town.SquareOpen ? "village square" : "trading post";
                    if(!town.MarketOpen)
                    {
                        int next=town.Day+(3-town.Day%3)%3;
                        if(next==town.Day && town.ClockMark>=96) next+=3;
                        Body($"Every third day · 07:00–19:00\nNext visit · Day {next} at the {stop}\nBring logs in Runa’s pack to barter.");
                        return;
                    }
                    if(!Personal || !town.GuidingHero) { Body("Guide Runa to trade at the "+stop+"."); return; }
                    int marketDay=town.Day;
                    int logs=town.Workers[town.Controlled].Count(Good.Log);
                    string LotName(Lot item) => item switch {
                        Lot.Boards=>"2 boards", Lot.Seeds=>"4 fir seeds", Lot.Pick=>"Gold-fitted pick",
                        Lot.Furniture=>"Cabin furniture kit", Lot.Hens=>"Garden kit & hens",
                        Lot.Map=>"Northern hills map", _=>"Wool cloak"
                    };
                    if(!town.AtMarket)
                    {
                        Body($"At the {stop} until 19:00 · Bring logs\n{LotName(town.Offer(0))} · {LotName(town.Offer(1))}\n{LotName(town.Offer(2))}");
                        if(Key(0,"Walk to the cart",ready && !town.BuildingStop && !town.SettlersComing))
                            WalkFromLetter(town.MarketX,town.MarketZ+1);
                        return;
                    }
                    Label(x+10,y+39,350,28,$"Leaving at 19:00 · Pack · {logs} logs",16,true,Cream);
                    for(int i=0;i<3;i++)
                    {
                        var lot=town.Offer(i);
                        string issue=town.BarterIssue(i);
                        int cost=Town.LogsFor(lot);
                        string price=cost==1 ? "1 log" : cost+" logs";
                        string caption=LotName(lot)+" · "+(issue=="" ? price : issue=="Need logs" ? "Need "+price : issue);
                        if(Button(x+10,y+73+i*64,350,caption,false,issue=="",16,54) && town.Barter(marketDay,i))
                        {
                            Save();
                            return;
                        }
                    }
                    return;
                case InnPage.Inbox:
                case InnPage.Archive:
                    bool archive=innPage==InnPage.Archive;
                    Heading(archive ? "Archived letters" : "Unread letters");
                    int row=0;
                    for(var from=Letter.Edda;from<=Letter.Village;from++)
                    {
                        if(!town.HasLetter(from) || town.Unread(from)==archive) continue;
                        string subject=from switch
                        {
                            Letter.Edda => "Tonight at the Lantern",
                            Letter.Signe => "A place at supper",
                            Letter.Nils => "The first flour",
                            Letter.Marta => "The cart is ready",
                            _ => "Meet your neighbours"
                        };
                        float top=y+41+row++*46;
                        if(Button(x+10,top,350,from+" · "+subject,false,true,16,44))
                        {
                            ReadFrom(from,innPage);
                            return;
                        }
                    }
                    if(row==0) Body(archive ? "Letters you open will appear here." : "You’re caught up. Find past letters in Archive.");
                    break;
                case InnPage.Read:
                    if(reading==Letter.Village) Heading("From the hall");
                    else
                    {
                        Face(x+104,y+6,34,reading.ToString());
                        Label(x+140,y+6,126,34,"From "+reading,21,true,Gold);
                    }
                    if(reading==Letter.Edda)
                    {
                        Body("I’ve set a place by the lantern. Bring a tale\nor try to beat me at Last Stone.\n\nTonight, 18:00 to 22:00. No charge.");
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
                            "A traveller came in hungry. Could you\nspare a grilled fish? You’ll find me\nat the trading post west of the river.");
                        if(!Personal) break;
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
                    if(!town.AtInn)
                    {
                        if(Key(0,"Walk to inn",ready)) WalkFromLetter(town.InnX,town.InnZ+1);
                        break;
                    }
                    if(town.DayTick>=Town.NightTick) Label(x,y+146,370,44,"The table is quiet until tomorrow.",16);
                    else if(town.InvitedDay!=town.Day)
                    {
                        if(Key(0,"Read tonight’s invitation")) ReadFrom(Letter.Edda,InnPage.Door);
                    }
                    else if(!town.InnEvening)
                    {
                        if(Key(0,"Wait until 18:00 · Time passes") && town.WaitForInn())
                        {
                            world.Refresh(0,true);
                            Save();
                        }
                    }
                    else if(Key(0,town.AtTable ? "Return to table" : "Join the table") &&
                        (town.AtTable || town.JoinEvening())) innPage=InnPage.Table;
                    if(Button(x+10,y+198,171,"Ask for a bed",size:16)) innPage=InnPage.Bed;
                    if(Button(x+188,y+198,172,"Food & work",true,size:16)) innPage=InnPage.Kitchen;
                    break;
                case InnPage.Bed:
                    Heading("A bed upstairs");
                    Body("Stay until morning for free.\nTime will pass for the whole valley.\nYour belongings stay with you.");
                    if(Key(0,$"Sleep until {town.WakeHour:00}:00") && town.SleepAtInn())
                    {
                        CloseTrail();
                        if(Save()) Notice("Morning at the Lantern Inn");
                    }
                    break;
                case InnPage.Table:
                    Conversation(x,y,town.TaleDay==0 ? "What have you seen on the road, Runa?" : TaleReply(town.LastTale));
                    Label(x+10,y+113,350,31,$"Evenings here · {town.Visits}    Games won · {town.Wins}/{town.Games}",15,true,Gold);
                    if(Button(x+10,y+147,171,town.StonesLeft==0 ? "Last Stone · Result" : "Play Last Stone",size:15)) innPage=InnPage.Stones;
                    if(Button(x+188,y+147,172,town.TaleDay==town.Day ? "Tonight’s story" : "Tell a story",size:15)) innPage=InnPage.Stories;
                    if(Button(x+10,y+197,111,"Company",town.InnGuest!=null,true,15)) { inviteIndex=0; innPage=InnPage.Guest; }
                    if(Button(x+129,y+197,111,"Edda",false,true,15)) innPage=InnPage.Edda;
                    if(Button(x+248,y+197,112,"Rumours",false,true,15)) innPage=InnPage.Beacon;
                    break;
                case InnPage.Care: case InnPage.Kitchen: case InnPage.Guest:
                case InnPage.Edda: case InnPage.Welcome: case InnPage.Beacon:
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
                case InnPage.Stones:
                    int left=town.StonesLeft;
                    if(left==0)
                    {
                        Conversation(x,y,town.EddaTook==0 ? "You took the last stone! Remind me never to play you for money." :
                            $"I took the last {town.EddaTook}. Close! Come back tomorrow, Runa.");
                        Label(x,y+169,370,44,$"Wins {town.Wins}    ·    Rounds {town.Games}",17,true,Gold);
                        break;
                    }
                    Heading("Last Stone");
                    Body("Take one, two or three. Edda takes a turn.\nWhoever takes the last stone wins.\n\n"+
                        (town.EddaTook==0 ? "You go first." : $"Edda took {town.EddaTook}. Your turn."));
                    for(int i=0;i<left;i++)
                    {
                        float sx=x+185+(i-(left-1)*.5f)*28;
                        Box(new Rect(sx-11,y+155,22,18),Brass,9);
                        Box(new Rect(sx-9,y+154,18,14),Cream,7);
                    }
                    Label(x,y+179,370,30,left==1 ? "1 stone left" : left+" stones left",16,true,Gold);
                    for(int n=1;n<=3;n++)
                        if(Button(x+10+(n-1)*118,y+218,114,"Take "+n,true,left>=n,16))
                            town.PlayStones(n);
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
