using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        // A bridge uses a river crossing preview instead of a building yard.
        static readonly Kind?[] Projects={
            Kind.Woodcutter,Kind.Sawmill,Kind.Quarry,Kind.Farm,Kind.Forager,Kind.Windmill,
            Kind.Bakery,Kind.Cottage,Kind.FamilyCottage,Kind.Longhouse,Kind.LoftHouse,Kind.School,Kind.Kiln,Kind.Blacksmith,
            Kind.Carpenter,Kind.Tavern,Kind.HaulingPost,Kind.Forester,null,Kind.Fishery,Kind.Warehouse
        };
        const int AllProjects=-1;
        int buildGroup, expandedPlan=-1;
        float buildOffset;
        Texture2D builderTrim;
        static readonly (string name,MarkArt art,Kind?[] items)[] BuildFamilies={
            ("Homes",MarkArt.Home,new Kind?[]{Kind.Cottage,Kind.FamilyCottage,Kind.Longhouse,Kind.LoftHouse}),
            ("Food",MarkArt.Wheat,new Kind?[]{Kind.Farm,Kind.Forager,Kind.Fishery,Kind.Windmill,Kind.Bakery}),
            ("Materials",MarkArt.Logs,new Kind?[]{Kind.Woodcutter,Kind.Sawmill,Kind.Quarry,Kind.Forester}),
            ("Workshops",MarkArt.Anvil,new Kind?[]{Kind.Kiln,Kind.Blacksmith,Kind.Carpenter}),
            ("Village",MarkArt.Bell,new Kind?[]{Kind.School,Kind.Tavern}),
            ("Transport",MarkArt.Bridge,new Kind?[]{null,Kind.Warehouse,Kind.HaulingPost}),
            ("Power",MarkArt.Power,System.Array.Empty<Kind?>())
        };
        static int PowerGroup => BuildFamilies.Length-1;
        bool PowerBook => buildGroup==PowerGroup;
        Kind?[] DisplayedProjects => buildGroup==AllProjects ? Projects : BuildFamilies[buildGroup].items;
        int SquareCard => buildGroup==AllProjects ? Projects.Length :
            System.Array.IndexOf(DisplayedProjects,(Kind?)Kind.Tavern)>=0 ? 0 : -1;
        int BonfireCard => SquareCard<0 ? -1 : SquareCard+1;
        int GridStart => DisplayedProjects.Length+(SquareCard>=0 ? 2 : 0);
        static readonly Machine[] GridMachines={Machine.Battery,Machine.Generator,Machine.Workshop,
            Machine.Boiler,Machine.Dynamo,Machine.Engine};
        int BuildCount => GridStart+(PowerBook || buildGroup==AllProjects ? 2+GridMachines.Length : 0);
        Kind? ProjectAt(int i) => DisplayedProjects[SquareCard==0 ? i-2 : i];

        void BrowsePlans(int group)
        {
            buildGroup=group;
            expandedPlan=-1;
            buildOffset=0;
        }

        Rect BuildTray
        {
            get
            {
                float width=Min(W-10,narrow ? 416 : 464);
                float height=Floor(Min(654,H-(narrow ? Min(146,H-472) : 12)));
                return new Rect(narrow ? (W-width)/2 : W-width-8,H-height-6,width,height);
            }
        }

        // Leave the heading, tabs, grid shortcut and footer outside the scroll view.
        float BuildHeight => BuildTray.height-194-(PowerBook ? 54 : 0);
        float CardHeight
        {
            get
            {
                // Show complete rows at rest, including on short tablet screens.
                int rows=Min(PowerBook ? 3 : 4,FloorToInt(BuildHeight/86));
                float available=BuildHeight;
                if(expandedPlan>=0 && (BuildCount<=4 || PowerBook)) available-=PlanExtra;
                return Max(86,Floor(available/rows));
            }
        }
        const float PlanExtra=86;
        float BuildLimit => Max(0,BuildCount*CardHeight+(expandedPlan>=0 ? PlanExtra : 0)-BuildHeight);
        float PlanOffset(int i) => Min(BuildLimit,i*CardHeight);

        Rect BuildCard(int index,float width)
        {
            float top=index*CardHeight+(expandedPlan>=0 && index>expandedPlan ? PlanExtra : 0);
            return new Rect(0,top-Round(buildOffset),width-(BuildLimit>0 ? 20 : 0),
                CardHeight+(expandedPlan==index ? PlanExtra : 0));
        }

        static Rect PlanButton(Rect row) => new Rect(row.x+7,row.yMax-54,row.width-14,46);

        void ExpandPlan(int index)
        {
            expandedPlan=index;
            if(index>=0)
                buildOffset=Clamp(buildOffset,(index+1)*CardHeight+PlanExtra-BuildHeight,index*CardHeight);
            buildOffset=Clamp(buildOffset,0,BuildLimit);
        }

        void BuildInput(Rect area,ListGesture e)
        {
            if(!ScrollInput(area,BuildLimit,ref buildOffset,e)) return;
            var point=e.mousePosition-area.position;
            var start=scrollStart-area.position;
            for(int i=0;i<BuildCount;i++)
            {
                var row=BuildCard(i,area.width);
                if(!row.Contains(point) || !row.Contains(start)) continue;
                var button=PlanButton(row);
                if(i==expandedPlan && button.Contains(point) && button.Contains(start)) UsePlan(i);
                else if(DirectPlan(i) && point.x<row.xMax-64 && start.x<row.xMax-64) UsePlan(i);
                else ExpandPlan(i==expandedPlan ? -1 : i);
                return;
            }
        }

        // The illustration previews an ordinary building. The right edge keeps its details available.
        bool DirectPlan(int i) => buildGroup!=AllProjects && i<GridStart && i!=expandedPlan &&
            i!=SquareCard && i!=BonfireCard && ProjectAt(i) is Kind kind && town.Unlocked(kind) && ExistingSite(kind)<0;

        int ExistingSite(Kind kind) => kind switch {
            Kind.HaulingPost=>town.PostIndex,Kind.School=>town.SchoolIndex,_=>-1
        };

        void UsePlan(int i)
        {
            if(i>=GridStart)
            {
                int grid=i-GridStart;
                if(grid==0) { Map(); Deselect(); tool=Tool.Wind; toast=""; }
                else if(grid==1) PoleMode();
                else StartMachine(GridMachines[grid-2]);
                return;
            }
            if(i==SquareCard || i==BonfireCard) { SquareMode(i==BonfireCard); return; }
            if(ProjectAt(i) is not Kind kind) { BridgeMode(); return; }
            if(!town.Unlocked(kind))
            {
                var study=Town.RequiredStudy(kind).Value;
                if(!town.CanBuyKnowledge(study)) { OpenKnowledge(); inspected=study; }
                else if(town.BuyKnowledge(study)) { ExpandPlan(-1); Save(); }
                return;
            }
            int siteIndex=ExistingSite(kind);
            if(siteIndex>=0) SelectSite(siteIndex,true);
            else PlaceMode(kind);
        }

        sealed class BookStitches : UnityEngine.UIElements.VisualElement
        {
            public BookStitches()
            {
                generateVisualContent+=context=>
                {
                    var pen=context.painter2D;
                    pen.strokeColor=JournalBrass;
                    pen.lineWidth=1;
                    pen.BeginPath();
                    float w=contentRect.width,h=contentRect.height;
                    for(float i=15;i<w-15;i+=8)
                    {
                        pen.MoveTo(new Vector2(i,0)); pen.LineTo(new Vector2(i+4,0));
                        pen.MoveTo(new Vector2(i,h)); pen.LineTo(new Vector2(i+4,h));
                    }
                    for(float i=15;i<h-15;i+=8)
                    {
                        pen.MoveTo(new Vector2(0,i)); pen.LineTo(new Vector2(0,i+4));
                        pen.MoveTo(new Vector2(w,i)); pen.LineTo(new Vector2(w,i+4));
                    }
                    pen.Stroke();
                };
            }
        }

        bool BookShortcut(float x,float y,float width,string name,int emblem,bool selected=false)
        {
            var bounds=new Rect(x,y,width,46);
            bool tapped=ActionAt(bounds,name);
            bool hot=bounds.Contains(pointer);
            var plate=Visual<MailPlate>(bounds);
            plate.EnableInClassList("honey",selected);
            plate.style.opacity=1;
            plate.style.unityBackgroundImageTintColor=hot && Input.GetMouseButton(0) ? new Color(.86f,.86f,.86f) : Color.white;
            Emblem(x+8,y+9,25,emblem);
            Label(x+32,y,width-36,42,name,15,true,selected ? Pen : hot ? Gold : Cream,titleFont);
            return tapped;
        }

        void ConstructionTray()
        {
            if(!journalArt) journalArt=Resources.Load<Texture2D>("JournalArt");
            if(!builderTrim) builderTrim=Resources.Load<Texture2D>("BuilderTrim");
            var tray=BuildTray;
            Outline(tray,Binding,JournalBrass,21,2);
            float x=tray.x,y=tray.y,w=tray.width;
            Visual<BookStitches>(new Rect(x+6,y+6,w-12,tray.height-12));
            Emblem(x+20,y+11,39,VillageTile(MapCommand.Build));
            Label(x+64,y+5,w-128,48,"Build",28,true,Cream);
            if(Button(tray.xMax-57,y+7,46,"×",size:22,h:44)) { Map(); return; }

            float rail=narrow ? 82 : 95;
            var paper=new Rect(x+rail+10,y+56,w-rail-21,tray.height-122);
            float stride=(paper.height-8)/BuildFamilies.Length;
            for(int i=0;i<BuildFamilies.Length;i++)
            {
                var family=BuildFamilies[i];
                var tab=new Rect(x+11,paper.y+4+i*stride,rail,stride-2);
                bool selected=buildGroup==i;
                var leaf=tab;
                leaf.width+=13;
                Outline(leaf,selected ? Vellum : Binding,selected ? JournalBrass : Moss,11,1);
                float icon=Min(46,tab.height-21);
                ActionIcon(tab.center.x-icon/2,tab.center.y-icon/2-9,icon,family.art);
                Label(tab.x,tab.center.y+icon/2-11,tab.width,21,family.name,14,true,selected ? Pen : Cream,titleFont);
                if(ActionAt(tab,family.name)) { BrowsePlans(i); return; }
            }
            JournalPaper(paper);
            if(buildGroup>=0)
                Box(new Rect(paper.x-1,paper.y+5+buildGroup*stride,6,stride-4),Vellum,0);
            float cx=paper.center.x-10,py=paper.y;
            string title=buildGroup==AllProjects ? "All projects" : BuildFamilies[buildGroup].name;
            Label(cx-84,py+4,168,38,title,23,true,Pen);
            // Regions are in fractions of the original transparent ornament sheet.
            void TrimArt(Rect dest,float u,float v,float width,float height)
            {
                float size=builderTrim.width;
                Sprite(dest,builderTrim,new Rect(u*size,v*size,width*size,height*size));
            }
            float sprig=Min(52,(paper.width-202)/2);
            float gap=title.Length<=5 ? 43 : title.Length<=8 ? 60 : 72;
            sprig=Min(sprig,paper.width/2-gap-30);
            TrimArt(new Rect(cx-gap-sprig,py+15,sprig,16),.045f,.66f,.4f,.15f);
            TrimArt(new Rect(cx+gap,py+15,sprig,16),.535f,.66f,.4f,.15f);
            TrimArt(new Rect(paper.xMax-37,py-4,27,51),.17f,.045f,.15f,.44f);
            Box(new Rect(paper.x+13,py+43,paper.width-52,1),JournalBrass,0);

            var area=new Rect(paper.x+7,py+47,paper.width-14,BuildHeight);
            buildOffset=Clamp(buildOffset,0,BuildLimit);
            if(BuildLimit>0)
            {
                float grip=ThumbHeight(area,BuildLimit);
                Box(new Rect(area.xMax-8,area.y,3,area.height),new Color(.43f,.26f,.13f,.24f),1);
                Box(new Rect(area.xMax-10,area.y+(area.height-grip)*buildOffset/BuildLimit,7,grip),Sepia,4);
            }
            BeginList(area,BuildLimit);
            for(int i=0;i<BuildCount;i++)
            {
                var row=BuildCard(i,area.width);
                if(row.yMax>0 && row.y<area.height) DrawPlan(i,row,pointer-area.position);
            }
            EndList();
            if(PowerBook && MailButton(area.x+4,area.yMax+4,area.width-8,"Manage grid",size:18))
            { Open(Panel.Power); page=2; return; }
            TrimArt(new Rect(paper.center.x-48,paper.yMax-24,96,18),.505f,.21f,.46f,.11f);
            float foot=tray.yMax-58,span=(w-126)/2;
            if(BookShortcut(x+13,foot,88,"Road",1)) { RoadMode(); return; }
            if(BookShortcut(x+107,foot,span,"All projects",3,buildGroup==AllProjects)) BrowsePlans(AllProjects);
            if(BookShortcut(x+113+span,foot,span,"Research",11)) OpenKnowledge();
        }

        void DrawPlan(int i,Rect row,Vector2 cursor)
        {
            bool open=expandedPlan==i;
            float y=row.y,w=row.width;
            if(open) Outline(row,new Color32(255,235,184,255),JournalBrass,11,2);
            else
            {
                if(!Input.touchSupported && row.Contains(cursor)) Box(row,new Color(1,1,1,.28f),9);
                if(i>0 && expandedPlan!=i-1) Box(new Rect(6,y,w-12,1),new Color(.5f,.28f,.08f,.36f),0);
            }
            float size=Min(CardHeight-4,w*.34f)+(open ? 4 : 0);
            var art=new Rect(1,y+(CardHeight-size)/2,size,size);
            string name,job,cost,detail,action;
            int grid=i-GridStart;
            bool locked=false,home=false,existing=false;
            if(grid>=0)
            {
                if(grid<2)
                {
                    bool turbine=grid==0;
                    Picture(art,world.ConnectionPicture(turbine));
                    name=turbine ? "Wind turbine" : "Power poles";
                    job=turbine ? "Generates power" : "Connects buildings";
                    cost=turbine ? "3 planks · 1 gear · 2 wire" : "1 plank · 1 wire";
                    detail=turbine ? WindReport+" · "+town.WindPower+" power now" :
                        $"Span {Town.PoleRange} tiles · Reach {Town.LeadRange} tiles";
                    action=turbine ? "Place turbine" : "Place poles";
                }
                else
                {
                    var machine=GridMachines[grid-2];
                    Picture(art,world.MachinePicture(machine));
                    name=MachineName(machine);
                    job=machine switch { Machine.Battery=>"Stores power",Machine.Generator=>"Generates power",
                        Machine.Boiler=>"Logs into steam",Machine.Dynamo=>"Steam into electricity",
                        Machine.Engine=>"Steam into motion",_=>"Makes wire and gears" };
                    cost=town.MachineCost(machine);
                    detail=MachinePurpose(machine);
                    action=machine switch { Machine.Battery=>"Place battery",Machine.Generator=>"Place generator",
                        Machine.Boiler=>"Place boiler",Machine.Dynamo=>"Place dynamo",
                        Machine.Engine=>"Place engine",_=>"Place workshop" };
                }
            }
            else if(i==SquareCard || i==BonfireCard)
            {
                bool fire=i==BonfireCard;
                existing=fire ? town.BonfireOpen : town.SquareOpen;
                ActionIcon(art.x+8,art.y+8,size-16,fire ? MarkArt.Fire : MarkArt.Bell);
                name=fire ? "Bonfire" : "Village square";
                job=fire ? "Stories at dusk" : "Visitors and gatherings";
                cost=existing ? "Already built" : "1 spare plank";
                detail="3 × 3 plot";
                action=existing ? "View site" : fire ? "Place bonfire" : "Place square";
            }
            else
            {
                var project=ProjectAt(i);
                Picture(art,world.BuildChoice(project));
                name="Bridge"; job="Cross the river"; cost="1 plank";
                detail="Choose a river crossing"; action="Plan bridge";
                if(project is Kind kind)
                {
                    name=BuildingName(kind);
                    int beds=Site.CapacityOf(kind);
                    home=beds>0;
                    job=home ? beds+" beds" : ProductionCatalog.Building(kind).Job;
                    var (width,depth)=Town.Dimensions(kind);
                    detail=$"{width} × {depth} plot";
                    var bill=new BuildingCost(kind);
                    cost=bill.Planks==1 ? "1 plank" : bill.Planks+" planks";
                    if(bill.Stone>0) cost+=" · "+bill.Stone+" stone";
                    action=kind switch {
                        Kind.Cottage or Kind.FamilyCottage=>"Place cottage",
                        Kind.Longhouse or Kind.LoftHouse=>"Place home",
                        _=>"Place building"
                    };
                    existing=ExistingSite(kind)>=0;
                    if(existing) { cost="Already built"; action="View site"; }
                    else if(!town.Unlocked(kind))
                    {
                        locked=true;
                        var study=Town.RequiredStudy(kind).Value;
                        int price=town.StudyCost(study);
                        bool ready=town.CanBuyKnowledge(study);
                        cost="Locked · "+price+" points";
                        detail=StudyName(study)+(ready ? $" · {town.KnowledgePoints} → {town.KnowledgePoints-price} points" : " · View requirements");
                        action=ready ? $"Unlock · {price} points" : "View research";
                    }
                }
            }
            float left=size+3,span=w-left-3;
            var old=alignment;
            alignment=TextAnchor.MiddleLeft;
            int titleSize=name.Length>17 && span<195 ? 14 : name.Length>=16 && span<178 ? 16 : span<178 ? 17 : 19;
            float mid=y+CardHeight/2;
            Label(left,mid-41,span-(DirectPlan(i) ? 61 : open ? 0 : 11),31,name,titleSize,true,Pen,titleFont);
            if(home)
            {
                Box(new Rect(left,mid-6,3,14),Sepia,1);
                Box(new Rect(left+2,mid+1,15,4),Sepia,1);
                Box(new Rect(left+15,mid-3,3,11),Sepia,1);
                Box(new Rect(left+4,mid-3,5,3),Sepia,1);
            }
            float indent=home ? 24 : 0;
            Label(left+indent,mid-12,span-indent,24,job,span<175 ? 13 : 15,false,Pen);
            bool plank=!locked && !existing && (cost.Length<21 || span>=190 || span>=158 && cost.Length<=24);
            if(plank) SupplyIcon(left,mid+15,21,Good.Plank);
            indent=plank ? 24 : 0;
            Label(left+indent,mid+11,span-indent,30,cost,cost.Length>20 && span<190 ? 13 : 15,true,locked ? Sepia : Pen);
            alignment=old;
            if(!open)
            {
                if(DirectPlan(i)) Label(w-64,mid-42,64,32,"Details",13,true,Sepia);
                else Label(w-15,mid-42,15,29,"›",21,true,Sepia);
                return;
            }
            var button=PlanButton(row);
            Label(4,button.y-35,w-8,34,detail,14,true,Sepia);
            var plate=Visual<MailPlate>(button);
            plate.EnableInClassList("honey",true);
            plate.style.opacity=1;
            plate.style.unityBackgroundImageTintColor=Color.white;
            Label(button.x,button.y,button.width,42,action,18,true,Pen,titleFont);
        }
    }
}
