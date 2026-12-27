using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        bool LetterFolder => innPage is InnPage.Journal or InnPage.Inbox or InnPage.Archive;
        bool BookPage => LetterFolder || innPage is InnPage.Requests or InnPage.Angling or InnPage.StoneBook or InnPage.Market;

        Texture2D journalArt;
        float journalOffset;
        const float LetterHeight=88;
        readonly Letter[] journalRows=new Letter[(int)Letter.Village+1];
        int letterCount;
        static readonly Color Pen=new Color32(54,34,21,255);
        static readonly Color Sepia=new Color32(109,68,34,255);

        // JournalArt is a 4 x 4 transparent sheet. Keep UVs independent of platform import resolution.
        void BookIcon(int index,float cx,float cy,float size)
        {
            float cell=journalArt.width/4f;
            Sprite(new Rect(cx-size/2,cy-size/2,size,size),journalArt,
                new Rect(index%4*cell,index/4*cell,cell,cell));
        }

        // Slice the corners of the parchment and leather independently of their destination size.
        void BookSurface(Rect bounds,bool paper)
        {
            float unit=journalArt.width/1254f;
            float left=paper ? 30 : 339;
            float side=paper ? 265 : 266;
            const float edge=48,corner=15;
            for(int j=0;j<3;j++)
            for(int i=0;i<3;i++)
            {
                float x=i==0 ? bounds.x : i==1 ? bounds.x+corner : bounds.xMax-corner;
                float y=j==0 ? bounds.y : j==1 ? bounds.y+corner : bounds.yMax-corner;
                float u=left+(i==0 ? 0 : i==1 ? edge : side-edge);
                float v=961+(j==0 ? 0 : j==1 ? edge : 258-edge);
                // Overlap inner edges to hide hairline gaps at fractional UI scales.
                if(i==1) x--;
                if(j==1) y--;
                Sprite(new Rect(x,y,i==1 ? bounds.width-2*corner+2 : corner,j==1 ? bounds.height-2*corner+2 : corner),
                    journalArt,new Rect(u*unit,v*unit,(i==1 ? side-edge*2 : edge)*unit,(j==1 ? 258-edge*2 : edge)*unit));
            }
        }

        static readonly InnPage[] BookTabs={InnPage.Journal,InnPage.Requests,InnPage.Angling,InnPage.StoneBook,InnPage.Market};
        static readonly string[] BookNames={"Letters","River lamp","Fish log","Last Stone","Market days"};

        void IllustratedJournal()
        {
            if(!journalArt) journalArt=Resources.Load<Texture2D>("JournalArt");
            int available=0;
            for(var from=Letter.Edda;from<=Letter.Village;from++) if(town.HasLetter(from)) available++;
            float width=Min(W-18,448),height=Min(H-20,Max(510,194+available*LetterHeight));
            float x=(W-width)/2,y=(H-height)/2;
            var frame=new Rect(x,y,width-40,height);
            BookSurface(frame,false);
            var paper=new Rect(x+12,y+108,frame.width-24,height-176);
            int selected=LetterFolder ? 0 : System.Array.IndexOf(BookTabs,innPage);
            float stride=Min(79,paper.height/5);
            for(int i=0;i<BookTabs.Length;i++)
            {
                float cy=paper.center.y+(i-2)*stride;
                var tab=new Rect(paper.xMax-4,cy-stride/2+1,56,stride-2);
                bool active=i==selected;
                if(active) BookSurface(tab,true);
                else
                {
                    float cell=journalArt.width/4f;
                    Sprite(new Rect(tab.x-4,tab.y-4,tab.width+7,tab.height+8),journalArt,new Rect(2*cell,3*cell,cell,cell));
                }
                BookIcon(7+i,tab.center.x,cy,51);
                string name=i==4 && town.MarketOpen ? "Cart in town" : BookNames[i];
                if(ActionAt(tab,name))
                {
                    innPage=BookTabs[i];
                    journalOffset=0;
                    return;
                }
            }
            BookIcon(5,x+54,y+49,88);
            Label(x+96,y+14,frame.width-110,35,"Runa’s journal",26,true,Cream);
            Label(x+96,y+49,frame.width-110,23,$"{town.CurrentSeason} {town.SeasonDay}",17,true,Cream,titleFont);
            string heading=innPage switch
            {
                InnPage.Archive=>"ARCHIVE", InnPage.Inbox=>"UNREAD", _=>BookNames[selected].ToUpperInvariant()
            };
            bool badge=LetterFolder && innPage!=InnPage.Archive && town.UnreadLetters>0;
            Label(paper.x-(badge ? 15 : 0),y+74,paper.width,28,heading,19,true,Gold,titleFont);
            if(badge)
            {
                float cx=paper.center.x+51;
                BookIcon(15,cx,y+88,31);
                Label(cx-13,y+74,26,28,town.UnreadLetters.ToString(),17,true,Pen,titleFont);
            }
            BookSurface(paper,true);
            float foot=frame.yMax-56;
            if(innPage==InnPage.Journal)
            {
                float third=paper.width/3;
                if(MailButton(paper.x,foot,third-3,MailLabel))
                {
                    town.AcknowledgeMail();
                    journalOffset=0;
                    innPage=InnPage.Inbox;
                    return;
                }
                if(MailButton(paper.x+third,foot,third-3,"Archive"))
                {
                    journalOffset=0;
                    innPage=InnPage.Archive;
                    return;
                }
                if(MailButton(paper.x+2*third,foot,third,"Back")) { LeaveInnPage(); return; }
            }
            else
            {
                if(MailButton(paper.x,foot,paper.width*.42f,"Back")) { LeaveInnPage(); return; }
                if(MailButton(paper.x+paper.width*.42f+4,foot,paper.width*.58f-4,"Close journal")) { CloseTrail(); return; }
            }
            if(LetterFolder) JournalLetters(paper);
            else JournalActivity(paper);
        }

        void JournalLetters(Rect paper)
        {
            letterCount=0;
            for(int pass=0;pass<2;pass++)
            for(var from=Letter.Edda;from<=Letter.Village;from++)
            {
                bool unread=pass==0;
                if(!town.HasLetter(from) || town.Unread(from)!=unread ||
                    (unread ? innPage==InnPage.Archive : innPage==InnPage.Inbox)) continue;
                journalRows[letterCount++]=from;
            }
            var area=new Rect(paper.x+5,paper.y+9,paper.width-10,paper.height-18);
            if(letterCount==0)
            {
                BookIcon(7,paper.center.x,paper.center.y-38,76);
                Label(area.x+18,paper.center.y+6,area.width-36,65,innPage==InnPage.Archive ?
                    "Letters you open will appear here." : "You’re caught up. Find past letters in Archive.",17,false,Pen);
                return;
            }
            float limit=Max(0,letterCount*LetterHeight-area.height);
            journalOffset=Clamp(journalOffset,0,limit);
            BeginList(area,limit);
            for(int i=0;i<letterCount;i++)
            {
                var from=journalRows[i];
                float top=i*LetterHeight-journalOffset;
                float bottom=Min(top+LetterHeight,area.height);
                if(top>=area.height || bottom<=0) continue;
                string subject=from switch
                {
                    Letter.Edda=>"Tonight at the Lantern", Letter.Signe=>"A place at supper",
                    Letter.Nils=>"The first flour", Letter.Marta=>"The cart is ready", _=>"Meet your neighbours"
                };
                var hit=new Rect(area.x,area.y+Max(0,top),area.width,bottom-Max(0,top));
                if(ActionAt(hit,from+" · "+subject))
                {
                    ReadFrom(from,innPage);
                    break;
                }
                // Let the viewport distinguish drags from taps. Keep keyboard submit.
                hitLayer[actionIndex-1].pickingMode=PickingMode.Ignore;
                if(i>0) Box(new Rect(10,top,area.width-20,1),new Color32(164,117,60,130),0);
                if(hit.Contains(pointer)) Box(new Rect(4,top+3,area.width-10,LetterHeight-6),new Color32(184,115,31,34));
                int portrait=from switch { Letter.Edda=>0, Letter.Marta=>1, Letter.Signe=>2, Letter.Nils=>3, _=>4 };
                BookIcon(portrait,42,top+44,80);
                alignment=TextAnchor.MiddleLeft;
                Label(86,top+10,area.width-130,29,from==Letter.Village ? "Village hall" : from.ToString(),21,true,Pen);
                Label(86,top+38,area.width-104,40,subject,16,false,Sepia,titleFont);
                alignment=TextAnchor.MiddleCenter;
                if(town.Unread(from)) BookIcon(6,area.width-28,top+25,39);
            }
            EndList();
            ScrollBar(area,limit,journalOffset);
        }

        void LetterInput(ListGesture gesture)
        {
            if(!ScrollInput(listArea,listLimit,ref journalOffset,gesture)) return;
            int row=FloorToInt((gesture.mousePosition.y-listArea.y+journalOffset)/LetterHeight);
            if(row>=0 && row<letterCount && row==FloorToInt((scrollStart.y-listArea.y+journalOffset)/LetterHeight))
                ReadFrom(journalRows[row],innPage);
        }

        void JournalActivity(Rect pageRect)
        {
            float x=pageRect.x+16,w=pageRect.width-32,y=pageRect.center.y-153;
            void Text(float top,float height,string text,int size=17,bool title=false) =>
                Label(x,y+top,w,height,text,size,title,title ? Pen : Sepia,title ? titleFont : lettering);
            bool Choice(float top,string text,bool ready=true) => MailButton(x,y+top,w,text,enabled:ready);

            if(innPage==InnPage.Angling)
            {
                Text(0,44,town.LastLength==0 ? "Long cast in the band to reach deep water" : "Last · "+town.FishReport,16);
                for(int i=0;i<4;i++)
                {
                    int cm=town.FishRecords[i];
                    Text(52+i*63,30,Town.FishName((FishKind)(i+1))+" · "+(cm==0 ? "—" : cm+" cm"),19,true);
                    Text(83+i*63,22,i switch { 0=>"Any hour", 1=>"Evening", 2=>"Dawn or rain", _=>"Fly at dawn, dusk or in rain" },15);
                }
                return;
            }
            if(innPage==InnPage.Market)
            {
                JournalMarket(pageRect);
                return;
            }
            bool stones=innPage==InnPage.StoneBook;
            BookIcon(stones ? 10 : 8,pageRect.center.x,y+42,92);
            if(!Personal)
            {
                Text(105,90,"Guide Runa to reply or start an activity.");
                if(Choice(217,"Play as Runa"))
                {
                    ExecuteMap(MapCommand.Role,0);
                    if(Personal) ShowInnPage(InnPage.Journal);
                }
                return;
            }
            if(stones)
            {
                Text(95,38,$"Games · {town.Games}     Wins · {town.Wins}",20,true);
                Text(137,82,"Join Edda at the Lantern Inn from 18:00 to 22:00 for a game of Last Stone.");
                if(Choice(237,"Read tonight’s invitation",town.HasLetter(Letter.Edda))) ReadFrom(Letter.Edda,InnPage.StoneBook);
                return;
            }
            if(Choice(95,LampLabel)) innPage=InnPage.Beacon;
            if(Choice(148,town.SupperShared ? "Mill story" : SupperLabel))
            {
                if(!town.SupperShared) ReadFrom(Letter.Signe,InnPage.Journal);
                else
                {
                    if(town.SoloJourney) Map(); else Open(Panel.PersonalMeals);
                    trailPage=TrailPage.Mill;
                }
            }
            if(Choice(201,"Runa’s day")) innPage=InnPage.Care;
            if(Choice(254,"Explore rumours",!town.SettlersComing && !town.BuildingStop)) ReadRumour();
        }

        void JournalMarket(Rect pageRect)
        {
            float x=pageRect.x+16,w=pageRect.width-32,y=pageRect.center.y-145;
            void Body(string text)
            {
                BookIcon(11,pageRect.center.x,y+53,110);
                Label(x,y+112,w,114,text,16,false,Pen);
            }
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
                if(MailButton(x,y+235,w,"Walk to the cart",enabled:town.CanArrangePack && !town.BuildingStop && !town.SettlersComing))
                    WalkFromLetter(town.MarketX,town.MarketZ+1);
                return;
            }
            Label(x,y+17,w,45,$"Leaving at 19:00 · Pack · {logs} logs",16,true,Pen);
            for(int i=0;i<3;i++)
            {
                var lot=town.Offer(i);
                string issue=town.BarterIssue(i);
                int cost=Town.LogsFor(lot);
                string price=cost==1 ? "1 log" : cost+" logs";
                string caption=LotName(lot)+" · "+(issue=="" ? price : issue=="Need logs" ? "Need "+price : issue);
                if(MailButton(x,y+81+i*66,w,caption,enabled:issue=="",size:15) && town.Barter(marketDay,i))
                {
                    Save();
                    return;
                }
            }

        }
    }
}
