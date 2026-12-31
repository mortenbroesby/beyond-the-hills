using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        Texture2D ledgerArt;
        int ledgerSite=-1, profile=-1, rosterFilter;
        Panel ledgerReport;
        string gridSummary;
        int ledgerProject;
        readonly System.Collections.Generic.List<int> roster=new();
        static readonly string[] Filters={"Everyone","Active","Free"};
        static readonly Color InkRule=new Color32(179,139,92,190);

        void VillageBook()
        {
            if(!journalArt) journalArt=Resources.Load<Texture2D>("JournalArt");
            if(!builderTrim) builderTrim=Resources.Load<Texture2D>("BuilderTrim");
            float width=Min(W-12,450), height=Min(H-14,690), x=(W-width)/2, y=H-height-7;
            bool detail=profile>=0 || ledgerSite>=0;
            bool people=panel==Panel.People;
            Outline(new Rect(x,y,width,height),Binding,JournalBrass,21,2);
            bool overview=!people && !detail;
            float header=overview ? 96 : detail ? 54 : 68;
            var paper=new Rect(x+5,y+header,width-10,height-header-57);
            if(people || detail) JournalPaper(paper);
            string title=people || profile>=0 ? "Village Register" : detail ? "Construction" : "Village Ledger";
            var scene=people || profile>=0 ? BookScene.People : detail ? BookScene.Build : BookScene.Village;
            string date=overview ? $"{town.CurrentSeason} {town.SeasonDay} · {(town.MoonUp ? "Night" : town.Phase)}" : null;
            BookHeading(new Rect(x+8,y+6,width-16,header-10),scene,title,date);
            if(detail)
            {
                Outline(new Rect(x+8,y+7,34,34),Binding,Brass,17);
                Label(x+2,y,46,44,"‹",32,true);
                if(ActionAt(new Rect(x,y,46,46),"Back")) { Back(); return; }
            }
            if(Dismiss(new Rect(x+width-48,y,46,46),"Close")) { ReturnToWalk(); return; }
            float half=paper.width/2;
            Box(new Rect(paper.center.x,paper.yMax+15,1,25),InkRule,0);
            for(int i=0;i<2;i++)
            {
                string name=i==0 ? "Ledger" : "People";
                float left=paper.x+half*i;
                bool selected=people==(i==1);
                Label(left,paper.yMax,half,49,name,21,true);
                if(selected) Box(new Rect(left+half/2-43,paper.yMax+44,86,3),Gold,1);
                if(ActionAt(new Rect(left,paper.yMax,half,53),name))
                {
                    if(!selected) Open(i==0 ? Panel.Ledger : Panel.People);
                    else profile=ledgerSite=-1;
                    return;
                }
            }
            if(profile>=0) WorkerPage(paper);
            else if(ledgerSite>=0) ConstructionPage(paper);
            else if(people) RegisterPage(paper);
            else { LedgerPage(paper); return; }
            float s=builderTrim.width;
            Sprite(new Rect(paper.xMax-32,paper.y,19,44),builderTrim,new Rect(.17f*s,.045f*s,.15f*s,.44f*s));
        }

        // Source rectangles in pixels of the painted 1254-square sheet.
        static readonly Rect[] LedgerRegions={
            new(0,490,439,384),new(444,541,410,315),new(863,492,382,369),
            new(4,907,423,309),new(437,921,389,303),new(833,903,420,317),new(0,0,1254,477)
        };

        void LedgerReport()
        {
            float width=Min(W-16,470),height=Min(H-16,580);
            float x=(W-width)/2,y=(H-height)/2;
            float banner=height-478;
            Outline(new Rect(x,y,width,height),Binding,JournalBrass,20,2);
            Panorama(panel switch { Panel.Suppers=>Vista.Inn, Panel.Power or Panel.Mine=>Vista.Smith, Panel.Trades=>Vista.Fire, _=>Vista.Meadow },new Rect(x+6,y+6,width-12,banner));
            if(Dismiss(new Rect(x+width-54,y+9,44,44),"×")) { Back(); return; }
            string title=panel switch {
                Panel.Daily=>page==TimberPage ? "Timber choices" : page==HeatPage ? "Winter fires" : page==ReadinessPage ? "Readiness" :
                    page==1 ? "Seasons" : "Daily life",
                Panel.Families=>page switch { 1=>"Households", 2=>"Generations", 3=>"Successor", 4=>"Retirement", _=>"Families" }, Panel.Growth=>"Housing goals",
                Panel.Suppers=>benefitWorker!=null ? "Work benefits" : showComfort ? "Home & table" : "Suppers",
                Panel.Trends=>"Resource trends", Panel.Projects=>"Projects", Panel.Power=>"Power grid",
                Panel.Trades=>"Personal mastery", Panel.Mine=>"Quarry mine", Panel.Tutorials=>"Tutorials",
                _=>"Village mayor"
            };
            float top=y+banner-9;
            Outline(new Rect(x+width/2-111,top,222,39),FjordInk,Brass,18,1);
            Label(x,top,width,38,title,23,true,Cream,titleFont);
            if(panel==Panel.Families && page==0 && Button(x+10,y+10,134,"Households",size:16))
            {
                ReadHouseholds();
                page=1;
                return;
            }
            if(panel==Panel.Daily)
            {
                Outline(new Rect(x+10,y+9,143,33),FjordInk,Brass,14,1);
                Label(x+10,y+9,143,33,$"Day {town.Day} · {town.CurrentSeason}",15,true,Gold,titleFont);
            }
            if(panel is Panel.Trends or Panel.Projects or Panel.Power)
                LedgerPicture(panel==Panel.Trends ? 1 : panel==Panel.Projects ? 3 : 4,new Rect(x+10,y+9,48,48));
            if(panel is Panel.Trades or Panel.Mine or Panel.Tutorials)
                ActionIcon(x+9,y+8,45,panel==Panel.Trades ? MarkArt.Mastery : panel==Panel.Mine ? MarkArt.Mine : MarkArt.Journal);
            x+=13; width-=26; y=top+48;
            switch(panel)
            {
                case Panel.Mine: Mine(x,y,width); break;
                case Panel.Trades: Trades(x,y,width); break;
                case Panel.Tutorials: TutorialMenu(x,y,width); break;
                case Panel.Trends: ResourceTrends(x,y,width); break;
                case Panel.Projects: ProjectReport(x,y,width); break;
                case Panel.Power: PowerMenu(x,y,width); break;
                case Panel.Families: FamilyReport(x,y,width); break;
                case Panel.Growth: GrowthReport(x,y,width); break;
                case Panel.Daily: DayReport(x,y,width); break;
                case Panel.Suppers: SupperReport(x,y,width); break;
                case Panel.Mayor: MayorProfile(x,y,width); break;
            }
        }

        void LedgerPicture(int index,Rect area)
        {
            if(!ledgerArt) ledgerArt=Resources.Load<Texture2D>("LedgerArt");
            var r=LedgerRegions[index];
            float scale=Min(area.width/r.width,area.height/r.height);
            float w=r.width*scale,h=r.height*scale;
            float k=ledgerArt.width/1254f;
            Sprite(new Rect(area.center.x-w/2,area.center.y-h/2,w,h),ledgerArt,
                new Rect(r.x*k,r.y*k,r.width*k,r.height*k));
        }

        void LedgerLine(float x,float y,float width) => Box(new Rect(x,y,width,1),InkRule,0);

        void EntryText(Rect row,string title,string summary,bool warning=false)
        {
            var prior=alignment;
            alignment=TextAnchor.MiddleLeft;
            float cy=row.center.y;
            Label(row.x+90,cy-27,row.width-110,28,title,21,true,Pen);
            Label(row.x+90,cy-1,row.width-110,31,summary,14,false,warning ? new Color32(152,49,22,255) : Pen);
            alignment=prior;
            Label(row.xMax-20,cy-21,20,42,"›",24,true,Pen);
        }

        static bool FreeWorker(Worker w) => w.Task is Work.Idle or Work.Standby;

        string GridSummary()
        {
            var grid=town.PowerGrid();
            if(grid.Groups==0) return "No network yet";
            int supply=0,used=0;
            for(int i=0;i<grid.Poles.Count;i++)
            {
                var pole=grid.Poles[i];
                if(grid.GroupAt(pole.X,pole.Z)!=i) continue;
                var group=town.PowerAt(pole.X,pole.Z);
                supply+=group.Generation;
                used+=group.Used;
            }
            return $"{supply} supplied · {used} in use";
        }

        int Carrier(int index) => town.Workers.FindIndex(w=>w.SiteIndex==index && w.Task==Work.Out &&
            w.Cargo is Good.Plank or Good.Stone);

        static string Needs(Site site)
        {
            if(site.Suspended) return "Paused";
            if(site.Clearing) return "Clearing land";
            var cost=new BuildingCost(site.Kind);
            int boards=cost.Planks-site.Planks,stone=cost.Stone-site.Stones;
            if(boards>0) return boards==1 ? "Needs 1 plank" : $"Needs {boards} planks";
            return stone>0 ? $"Needs {stone} stone" : "Materials ready";
        }

        // The book pauses the simulation. Read the grid and choose the featured site once per visit.
        void ReadLedger()
        {
            gridSummary=town.HallReady ? GridSummary() : "Build the village hall first";
            ledgerProject=town.Sites.FindIndex(s=>!s.Complete && !s.Suspended);
            if(ledgerProject<0) ledgerProject=town.Sites.FindIndex(s=>!s.Complete);
            foreach(var w in town.Workers)
            {
                if(w.Task!=Work.Out || w.Cargo is not (Good.Plank or Good.Stone) || (uint)w.SiteIndex>=town.Sites.Count) continue;
                var target=town.Sites[w.SiteIndex];
                if(target.Complete || target.Suspended) continue;
                ledgerProject=w.SiteIndex;
                break;
            }
        }

        void LedgerPage(Rect paper)
        {
            float x=paper.x+10,width=paper.width-20;
            int diners=town.Villagers, covered=town.CoveredAtNextSupper();
            int missing=diners-covered, meals=town.FullSuppers();
            string reserve=meals==Town.SeasonDays ? $"{meals}+" : meals.ToString();
            string note=missing>0 ? $"Short {missing} meals" :
                meals==1 ? "1 supper in reserve" : $"{reserve} suppers in reserve";
            var card=new Rect(x,paper.y+2,width,96);
            JournalPaper(card);
            ValleyItem(2,3,x+7,card.y+9,78);
            float left=x+87,span=width-110;
            string when=town.DayTick>=Town.SupperTick ? "Tomorrow’s" : "Tonight’s";
            Label(left,card.y+6,span,25,when+" supper",20,true,Pen);
            Label(left,card.y+31,span,23,$"{covered} of {diners} covered",17,true,Pen);
            Box(new Rect(left,card.y+56,span,7),InkRule,3);
            if(covered>0) Box(new Rect(left,card.y+56,span*covered/Max(1,diners),7),new Color32(193,113,26,255),3);
            Label(left,card.y+65,span,24,note,15,true,Pen);
            Label(card.xMax-27,card.y,22,96,"›",24,true,Pen);
            if(ActionAt(card,"Food")) { Open(Panel.Overview); return; }

            int free=0;
            foreach(var w in town.Workers) if(FreeWorker(w)) free++;
            int project=ledgerProject;
            float top=card.yMax+3, stride=(paper.yMax-top-54)/4;
            bool Row(int i,int picture,string title,string summary)
            {
                var row=new Rect(x,top+stride*i,width,stride);
                if(i>0) Rule(x,row.y,width);
                LedgerPicture(picture,new Rect(row.x,row.y+4,68,stride-8));
                var prior=alignment;
                alignment=TextAnchor.MiddleLeft;
                Label(x+77,row.center.y-24,width-98,22,title,18,true,Gold,titleFont);
                Label(x+77,row.center.y-3,width-98,28,summary,14);
                alignment=prior;
                Label(row.xMax-20,row.center.y-21,20,42,"›",24,true);
                return ActionAt(row,title);
            }
            float bottom=paper.yMax-51;
            SupplyIcon(x+3,bottom+3,39,Good.Grain);
            SupplyIcon(x+58,bottom+3,39,Good.Flour);
            SupplyIcon(x+113,bottom+3,39,Good.Bread);
            Label(x+42,bottom,16,46,"→",17,true,Gold);
            Label(x+97,bottom,16,46,"→",17,true,Gold);
            if(Button(x+160,bottom,width-160,"View food supply",true,size:16))
            { Open(Panel.Overview); return; }
            if(Row(0,0,"Homes",$"{town.Villagers} villagers · {town.Beds} beds")) Open(Panel.Families);
            else if(Row(1,2,"Work",$"{town.Workers.Count-free} active · {free} free")) Open(Panel.People);
            else if(Row(2,3,"Construction",project<0 ? "No active sites · Projects" :
                BuildingName(town.Sites[project].Kind)+" · "+Needs(town.Sites[project])))
            {
                if(project<0) ShowProjects(null);
                else ledgerSite=project;
            }
            else if(Row(3,4,"Power",gridSummary))
            {
                if(town.HallReady) { Open(Panel.Power); page=2; }
                else ExecuteMap(MapCommand.Build,0);
            }
        }

        static int RowsPerPage(Rect area) => Clamp(FloorToInt(area.height/74),1,6);
        static float RowHeight(Rect area) => area.height/RowsPerPage(area);
        float PersonStride => RowHeight(listArea);
        float peopleOffset;

        Rect PersonRow(int index) => new Rect(0,index*PersonStride-peopleOffset,
            listArea.width-(listLimit>0 ? 20 : 0),PersonStride);

        void PeopleInput(ListGesture gesture)
        {
            if(profile>=0 || !ScrollInput(listArea,listLimit,ref peopleOffset,gesture)) return;
            Vector2 point=gesture.mousePosition-listArea.position;
            int index=FloorToInt((point.y+peopleOffset)/PersonStride);
            if(index<0 || index>=roster.Count) return;
            var row=PersonRow(index);
            if(row.Contains(point) && row.Contains(scrollStart-listArea.position)) profile=roster[index];
        }

        static MarkArt ActivityArt(Work task) => task switch {
            Work.Chop=>MarkArt.Axe,
            Work.Replant=>MarkArt.Sapling,
            Work.Sow or Work.Garden=>MarkArt.Seed,
            Work.Forage or Work.WildBerries=>MarkArt.Gather,
            Work.Till=>MarkArt.Hoe,
            Work.Explore=>MarkArt.Compass,
            Work.Fire=>MarkArt.Anvil,
            Work.Bench or Work.Joinery or Work.Dismantle or Work.FitRoom=>MarkArt.Tools,
            Work.TendField or Work.Harvest or Work.CarrySheaf=>MarkArt.Wheat,
            Work.Fishing=>MarkArt.Fish,
            Work.FetchLog or Work.HaulLog=>MarkArt.Logs,
            Work.Back or Work.Homeward=>MarkArt.Pack,
            Work.Bridge=>MarkArt.Bridge,
            Work.Studying=>MarkArt.Journal,
            Work.Square or Work.Gather or Work.Recreation or Work.Visit=>MarkArt.Bell,
            Work.Bonfire=>MarkArt.Fire,
            Work.FetchFood or Work.DeliverFood=>MarkArt.Meal,
            Work.Sleeping or Work.Rest=>MarkArt.Bed,
            Work.StrollHome=>MarkArt.Home,
            _=>MarkArt.Work
        };

        static string Activity(Worker w) => w.Task==Work.Out && w.Cargo!=Good.None ?
            w.Cargo==Good.Plank ? "Delivering a plank" : "Delivering "+w.Cargo.ToString().ToLowerInvariant() : w.Status;

        string ResidentName(int index) => town.Workers[index].Name+
            (index==town.Steward ? " · Mayor" : index==town.Player ? " · You" : "");

        void RegisterPage(Rect paper)
        {
            roster.Clear();
            for(int i=0;i<town.Workers.Count;i++)
                if(rosterFilter==0 || FreeWorker(town.Workers[i])==(rosterFilter==2)) roster.Add(i);
            float x=paper.x+12,y=paper.y+5,width=paper.width-24;
            string count=rosterFilter==0 ? town.Adults+(town.Adults==1 ? " villager" : " villagers")+
                (town.Adventurer>=0 ? " + "+town.Workers[town.Adventurer].Name : "") : $"{roster.Count} of {town.Workers.Count}";
            Label(x,y,width-211,45,count,15,true,Pen);
            string filter=Filters[rosterFilter];
            Label(x+width-211,y,96,45,filter+"  ›",15,true,Sepia);
            Label(x+width-115,y,90,45,"Free time",15,true,Sepia);
            if(ActionAt(new Rect(x+width-211,y,96,45),filter))
            {
                rosterFilter=(rosterFilter+1)%Filters.Length;
                peopleOffset=0;
                return;
            }
            if(ActionAt(new Rect(x+width-115,y,90,45),"Free time")) { Open(Panel.FreeTime); return; }
            LedgerLine(x,y+45,width);
            var area=new Rect(x,y+50,width,paper.height-68);
            float limit=Max(0,roster.Count*RowHeight(area)-area.height);
            peopleOffset=Clamp(peopleOffset,0,limit);
            if(limit>0)
            {
                float grip=ThumbHeight(area,limit);
                float top=area.y+(area.height-grip)*peopleOffset/limit;
                Outline(new Rect(area.xMax-17,area.y,15,area.height),new Color32(231,195,143,255),InkRule,7);
                Outline(new Rect(area.xMax-16,top+1,13,grip-2),Sepia,Pen,6);
            }
            if(roster.Count==0) Label(x,area.y+30,width,36,rosterFilter==2 ? "No one is free" : "Everyone is free",19,true,Sepia);
            BeginList(area,limit);
            // Keep each resident in the same visual slot until it leaves the page.
            // One spare covers a partial row. The viewport clips the unused slot.
            int slots=Min(roster.Count,RowsPerPage(area)+1);
            int first=Min(FloorToInt(peopleOffset/PersonStride),roster.Count-slots);
            for(int slot=0;slot<slots;slot++)
            {
                int i=first+(slot+slots-first%slots)%slots;
                var row=PersonRow(i);
                if(row.yMax<=0 || row.y>=area.height) row.y=-2*row.height;
                int index=roster[i];
                var w=town.Workers[index];
                StoryFace(9,row.center.y-34,68,w.Name,w.Face);
                EntryText(row,ResidentName(index),Activity(w));
                LedgerLine(2,i+1<roster.Count ? row.yMax : -2,row.width-6);
            }
            EndList();
        }

        void WorkerPage(Rect paper)
        {
            var w=town.Workers[profile];
            float cx=paper.center.x,cy=paper.y+paper.height*.41f;
            float size=cy-paper.y-21;
            LedgerPicture(6,new Rect(paper.x+10,paper.y+10,paper.width-20,size));
            StoryFace(cx-size/2,paper.y+12,size,w.Name,w.Face);
            Label(paper.x,cy,paper.width,34,ResidentName(profile),26,true,Pen);
            Label(paper.x+12,cy+34,paper.width-24,36,Activity(w),17,false,Pen);
            LedgerLine(paper.x+20,cy+73,paper.width-40);
            float bottom=paper.yMax-110,mid=(cy+73+bottom)/2;
            if(w.Task==Work.Out && (uint)w.SiteIndex<town.Sites.Count && w.Cargo!=Good.None)
            {
                var destination=town.Sites[w.SiteIndex];
                float icon=Min(86,bottom-cy-99);
                WorkshopPicture(Kind.Hall,new Rect(cx-91-icon/2,mid-13-icon/2,icon,icon));
                WorkshopPicture(destination.Kind,new Rect(cx+91-icon/2,mid-13-icon/2,icon,icon),destination);
                Label(cx-152,mid+icon/2-13,122,26,"Village hall",15,true,Pen);
                Label(cx+24,mid+icon/2-13,134,26,BuildingName(destination.Kind),15,true,Pen);
                Label(cx-28,mid-21,56,42,"›",32,true,Sepia);
            }
            else
            {
                if(w.Cargo!=Good.None) ItemPicture(new PackSlot {Good=w.Cargo,Count=w.LoadCount},cx-28,mid-28,56);
                else if(w.Task==Work.Processing && (uint)w.SiteIndex<town.Sites.Count)
                {
                    var workplace=town.Sites[w.SiteIndex];
                    WorkshopPicture(workplace.Kind,new Rect(cx-35,mid-35,70,70),workplace);
                }
                else if(w.Task==Work.Idle && w.Gear!=Gear.None) ItemPicture(w.Slots[w.Equipped],cx-28,mid-28,56);
                else ActionIcon(cx-28,mid-28,56,ActivityArt(w.Task));
            }
            LedgerLine(paper.x+20,bottom,paper.width-40);
            var home=w.Adventurer ? town.Sites.Find(s=>s.PersonalHome && s.Complete) : town.HomeOf(w);
            Label(paper.x,bottom,paper.width,44,home!=null ? "Home · "+SiteName(home) :
                w.Adventurer ? "Adventurer" : "No bed assigned",17,true,Pen);
            if(MailButton(cx-115,bottom+47,230,"Find "+w.Name,true)) SelectWorker(profile);
        }

        void ConstructionPage(Rect paper)
        {
            var site=town.Sites[ledgerSite];
            var cost=new BuildingCost(site.Kind);
            float cx=paper.center.x,x=paper.x+19,width=paper.width-38;
            float h=paper.height-339,y=paper.y+12+h;
            LedgerPicture(6,new Rect(x,paper.y+10,width,h));
            WorkshopPicture(site.Kind,new Rect(cx-h/2,paper.y+12,h,h),site);
            Label(x,y,width,34,SiteName(site),25,true,Pen);
            Label(x,y+34,width,26,Needs(site),17,true,Sepia);
            void Material(float top,int art,string name,int have,int need)
            {
                LedgerLine(x,top,width);
                LedgerPicture(art,new Rect(x,top+3,64,43));
                Label(x+64,top,88,49,name,18,true,Pen);
                Label(x+width-99,top,99,49,need==0 ? "Not needed" : $"{have} of {need}",16,false,Pen);
            }
            Material(y+66,3,"Planks",site.Planks,cost.Planks);
            Material(y+115,5,"Stone",site.Stones,cost.Stone);
            LedgerLine(x,y+164,width);
            int carrier=Carrier(ledgerSite);
            if(carrier>=0)
            {
                var w=town.Workers[carrier];
                var row=new Rect(x,y+170,width,84);
                StoryFace(x+6,row.y+8,68,w.Name,w.Face);
                EntryText(row,w.Name,"On the way · "+w.Cargo.ToString().ToLowerInvariant());
                if(ActionAt(row,w.Name)) { profile=carrier; return; }
            }
            else Label(x,y+170,width,84,site.Status,17,true,Pen);
            if(MailButton(x,y+262,113,"Projects")) ShowProjects(null);
            else if(MailButton(x+121,y+262,width-121,"View site",true)) SelectSite(ledgerSite,true);
        }
    }
}
