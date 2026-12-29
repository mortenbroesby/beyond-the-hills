using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        bool LetterFolder => innPage is InnPage.Journal or InnPage.Inbox or InnPage.Archive;
        bool BookPage => LetterFolder || innPage is InnPage.Requests or InnPage.Angling or InnPage.StoneBook or InnPage.Market or InnPage.Gems;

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

        static readonly Color Binding=new Color32(11,35,48,255);
        static readonly Color JournalBrass=new Color32(219,164,76,255);
        static readonly Color Vellum=new Color32(247,227,191,255);

        void JournalPaper(Rect paper)
        {
            Outline(paper,new Color32(201,150,87,255),JournalBrass,15,2);
            var sheet=new Rect(paper.x+3,paper.y+3,paper.width-6,paper.height-6);
            Outline(sheet,Vellum,new Color32(157,103,49,255),12);
            // One continuous wash from the interior of the paper tile, clear of its painted rim.
            float cell=journalArt.width/4f;
            Sprite(new Rect(sheet.x+4,sheet.y+4,sheet.width-8,sheet.height-8),journalArt,
                new Rect(.20f*cell,3.20f*cell,.62f*cell,.60f*cell),new Color(1,1,1,.36f));
        }

        static readonly InnPage[] BookTabs={InnPage.Journal,InnPage.Requests,InnPage.Angling,InnPage.StoneBook,InnPage.Market,InnPage.Gems};
        static readonly string[] BookNames={"Today","River lamp","Fish log","Last Stone","Market days","Gemstones"};

        void IllustratedJournal()
        {
            if(!journalArt) journalArt=Resources.Load<Texture2D>("JournalArt");
            int available=0;
            for(var from=Letter.Edda;from<=Letter.Village;from++) if(town.HasLetter(from)) available++;
            float width=Min(W-18,448),height=Min(H-20,Max(510,194+available*LetterHeight));
            float x=(W-width)/2,y=(H-height)/2;
            var frame=new Rect(x,y,width-40,height);
            Outline(frame,Binding,JournalBrass,24,2);
            var paper=new Rect(x+12,y+108,frame.width-24,height-176);
            int selected=LetterFolder ? 0 : System.Array.IndexOf(BookTabs,innPage);
            float stride=Min(79,paper.height/BookTabs.Length);
            for(int i=0;i<BookTabs.Length;i++)
            {
                float cy=paper.center.y+(i-(BookTabs.Length-1)*.5f)*stride;
                var tab=new Rect(paper.xMax-4,cy-stride/2+1,56,stride-2);
                bool active=i==selected;
                // Extend each opaque tab under the page so its root never exposes the world.
                float leafHeight=(tab.height-6)*.88f;
                var leaf=new Rect(tab.x-10,cy-leafHeight/2,tab.width+10,leafHeight);
                Outline(leaf,active ? Vellum : Binding,active ? JournalBrass : new Color32(162,122,68,255),15,1);
                if(!active)
                {
                    float cell=journalArt.width/4f;
                    Sprite(new Rect(tab.x-4,leaf.y-7,tab.width+7,leaf.height+14),journalArt,new Rect(2*cell,3*cell,cell,cell));
                }
                if(BookTabs[i]==InnPage.Gems) GemIcon(4,tab.center.x,cy,Min(45,leafHeight),true);
                else BookIcon(7+i,tab.center.x,cy,Min(51,leafHeight-3));
                string name=i==4 && town.MarketOpen ? "Cart in town" : BookNames[i];
                if(ActionAt(tab,name))
                {
                    innPage=BookTabs[i];
                    journalOffset=0;
                    return;
                }
            }
            BookIcon(5,x+54,y+49,88);
            float dateCenter=x+96+(frame.width-110)/2;
            float rule=Min(41,(frame.width-210)/2);
            Box(new Rect(dateCenter-48-rule,y+61,rule,1),JournalBrass,0);
            Box(new Rect(dateCenter+48,y+61,rule,1),JournalBrass,0);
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
            JournalPaper(paper);
            float foot=frame.yMax-56;
            if(innPage==InnPage.Journal && available==0 && town.VillageStart)
            {
                if(TodayOpportunity(paper)) return;
                if(paper.height>=220)
                {
                    string planner=town.Planning ? town.Workers[town.Steward].Name+" plans construction." : "You plan construction.";
                    Label(paper.x+8,paper.y+146,paper.width-16,65,planner+"\n"+(Personal ? "Tap the house to see the village." : "Tap the portrait to guide Runa."),16,false,Pen);
                }
                if(MailButton(paper.x,foot,paper.width*.58f-4,Personal ? "Village view" : "Explore as Runa"))
                {
                    CloseTrail();
                    ExecuteMap(MapCommand.Role,0);
                    return;
                }
                if(MailButton(paper.x+paper.width*.58f,foot,paper.width*.42f,"Back")) LeaveInnPage();
                return;
            }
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
            if(innPage==InnPage.Journal)
            {
                if(TodayOpportunity(paper)) return;
                paper.yMin+=130;
            }
            if(LetterFolder) JournalLetters(paper);
            else if(innPage==InnPage.Gems) GemCollection(paper);
            else JournalActivity(paper);
        }

        // A different cut for each entry. The dark edge keeps a pale quartz
        // visible against the page. Unfound specimens show only the silhouette.
        readonly Texture2D[] cuts=new Texture2D[GemMine.Levels];
        void GemIcon(int index,float cx,float cy,float size,bool found)
        {
            const int side=96;
            if(!cuts[index])
            {
                var stone=cuts[index]=new Texture2D(side,side,TextureFormat.RGBA32,true);
                var pixels=new Color32[side*side];
                Color hue=ValleyWorld.GemColor(index);
                int sides=index switch { 0=>6,1=>5,2=>8,3=>6,4=>8,_=>4 };
                float arc=2*PI/sides;
                for(int y=0;y<side;y++)
                for(int x=0;x<side;x++)
                {
                    float u=(x-47.5f)/44,v=(y-47.5f)/44;
                    if(index==0 || index==1) u*=1.35f;
                    if(index==3 || index==4) v*=1.28f;
                    float a=Atan2(u,v)+(index==4 ? 0 : arc*.5f);
                    float sector=Round(a/arc)*arc;
                    float radius=Sqrt(u*u+v*v)*Cos(a-sector)/Cos(arc*.5f);
                    if(radius>1) continue;
                    float light=.48f+.39f*Cos(sector+.56f)+(a>sector ? .11f : -.09f);
                    Color face=Color.Lerp(hue*.42f,hue,light*1.35f);
                    if(radius<.52f) face=Color.Lerp(hue,Color.white,.22f+.33f*(v-u));
                    else if(light>.72f) face=Color.Lerp(face,Color.white,(light-.72f)*2.8f);
                    if(radius>.94f) face=Color.Lerp(Pen,hue,.25f);
                    if(Abs(u+.25f)*Abs(v-.32f)<.004f && Abs(u+.25f)+Abs(v-.32f)<.24f) face=Color.white;
                    face.a=1;
                    pixels[y*side+x]=face;
                }
                stone.SetPixels32(pixels);
                stone.Apply(true,true);
            }
            Sprite(new Rect(cx-size/2,cy-size/2,size,size),cuts[index],new Rect(0,0,side,side),
                found ? Color.white : new Color(.21f,.15f,.10f,.38f));
        }

        void GemCollection(Rect paper)
        {
            var c=town.Cave;
            string progress=c.FoundCount==GemMine.Levels ? "Collection complete" : $"{c.FoundCount} of {GemMine.Levels} discovered";
            Label(paper.x,paper.y+5,paper.width,31,progress,20,true,Pen,titleFont);
            float w=(paper.width-16)/2,h=(paper.height-86)/3;
            for(int i=0;i<GemMine.Levels;i++)
            {
                float x=paper.x+8+i%2*w,y=paper.y+38+i/2*h;
                bool found=c.Found(i);
                Outline(new Rect(x+3,y+2,w-6,h-4),new Color(.97f,.88f,.72f,.66f),new Color(.48f,.28f,.12f,.4f),9,1);
                GemIcon(i,x+27,y+h/2,42,found);
                Label(x+48,y+h/2-24,w-53,25,found ? GemMine.GemNames[i] : "Level "+(i+1),16,true,Pen);
                Label(x+48,y+h/2,w-53,23,found ? "Held "+c.Gems[i] : "Unfound",15,false,Sepia);
            }
            if(MailButton(paper.x+8,paper.yMax-48,paper.width-16,"Gem trading",true))
            {
                CloseTrail();
                ShowPost();
                gemPage=true;
            }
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
                if(from==Letter.Village) BookIcon(4,42,top+44,80);
                else StoryFace(10,top+12,64,from.ToString());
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
            if(!town.HasLetter(Letter.Signe))
            {
                if(Choice(148,"Browse fish")) ShowInnPage(InnPage.Angling);
            }
            else if(Choice(148,town.SupperShared ? "Mill story" : SupperLabel))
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
