using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        static readonly Color Walnut=new Color32(18,34,52,255);

        // The release job stamps the same version into both players.
        static string VersionLabel => "v" + Application.version;

        void Landing()
        {
            // Leave the lit windows in the middle of the painting clear.
            float centre=narrow ? W/2 : Max(166,W*.19f);
            float y=narrow ? H-258 : H*.38f+80;
            bool Entry(float dy,string text,bool primary=false) =>
                Button(centre-108,y+dy-(primary?20:0),216,text,primary,true,primary?29:19,primary?68:48);
            string start=trial switch {
                Trial.Guest=>"Try a guest",
                Trial.Space=>"Try expansion",
                Trial.River=>"Try river",
                Trial.Coast=>"Try coast",
                Trial.Joinery=>"Try joinery",
                Trial.BreadA=>"Try bakery A",
                Trial.BreadB=>"Try bakery B",
                Trial.Crossing=>"Try crossing",
                Trial.Hall=>"Try the hall",
                Trial.Winter=>"Try winter",
                Trial.Family=>"Try families",
                _=>saved==null ? "Play" : "Continue"
            };
            if(Entry(12,start,true)) { EnterValley(); return; }
            if(Entry(66,trial!=Trial.None ? "Regular game" : saved==null?"About & roadmap":"New valley"))
            {
                if(trial!=Trial.None) { trial=Trial.None; return; }
                if(saved==null) OpenRoadmap();
                else { returnPanel=Panel.Title; Open(Panel.StartOver); }
            }
            if(Entry(120,"Settings")) Settings();
#if UNITY_WEBGL
            float top=y+174;
            string caption=(trial!=Trial.None ? "Resets on exit" : "Saved in this browser")+"   ·   "+VersionLabel;
#else
            if(Entry(174,"Quit")) { returnPanel=Panel.Title; Open(Panel.Quit); }
            float top=y+216;
            string caption=VersionLabel;
#endif
            Label(centre-166,top+2,332,48,caption,15,true,new Color(0,.035f,.055f,.85f));
            Label(centre-166,top,332,48,caption,15,true,Cream);
        }

        void Dialog()
        {
            Box(fullScreen,new Color(.02f,.08f,.055f,.57f),0);
            if(panel==Panel.Friends) { NeighbourBook(); return; }
            if(panel==Panel.Lantern) { InnPanel(); return; }
            if(panel==Panel.PersonalMeals) { TrailCard((W-370)/2); return; }
            if(panel==Panel.Knowledge) { KnowledgeMap(); return; }
            if(panel==Panel.Smoking) { SmokingPanel(); return; }
            if(panel==Panel.Post) { TradingPost(); return; }
            if(panel==Panel.Rumour) { RumourCard(); return; }
            if(panel==Panel.Chest) { PersonalChest(); return; }
            if(panel==Panel.Roadmap) { ReadRoadmap(); return; }
            if(panel==Panel.Pack) { Backpack(); return; }
            float width=narrow ? 330 : 612;
            const float height=492;
            float x=(W-width)/2,y=(H-height)/2;
            PanelSurface(new Rect(x,y,width,height));
            string title=panel switch {
                Panel.Food=>"Food options",Panel.StaveHall=>"Great Stave Hall",Panel.Square=>"Village square",Panel.Trades=>"Skills and tools",Panel.Construct=>"Build",Panel.Power=>"Power grid",
                Panel.Overview=>"Village overview",Panel.Trends=>"Resource trends",Panel.Projects=>"Projects",Panel.Supplies=>"Supply routes",Panel.Bread=>"Bread report",Panel.Chain=>"Bread chain",Panel.Daily=>$"Day {town.Day} · {town.CurrentSeason}",
                Panel.Forge=>"Craft",Panel.Mine=>"Quarry mine",
                _=>panel.ToString()
            };
            int emblem=panel switch {
                Panel.Forge=>0,Panel.Square or Panel.Families or Panel.Growth=>2,Panel.Buildings or Panel.StaveHall or Panel.Projects or Panel.Supplies=>13,Panel.Food or Panel.Trends or Panel.Goods or Panel.Bread or Panel.Chain or Panel.Suppers=>12,
                _=>7
            };
            if(panel is Panel.Construct or Panel.People or Panel.Overview)
                Visual<VillageIcon>(new Rect(x+8,y+7,38,38)).Show(panel switch {
                    Panel.Construct=>MapCommand.Build, Panel.People=>MapCommand.People, _=>MapCommand.Overview });
            else Emblem(x+6,y+5,42,emblem);
            if(panel==Panel.Construct)
            {
                float right=x+width-52;
                if(town.HallReady)
                {
                    float grid=narrow ? 98 : 134;
                    right-=grid;
                    if(Button(right,y+4,grid,"Power grid",size:16)) { Open(Panel.Power); return; }
                    right-=6;
                }
                float road=narrow ? 64 : 94;
                Label(x+48,y,right-road-x-52,52,title,narrow?20:27,true,Gold);
                if(Button(right-road,y+4,road,"Road",size:16)) { RoadMode(); return; }
            }
            else Label(x+48,y,width-96,52,title,narrow?22:27,true,Gold);
            if(Button(x+width-46,y+4,44,"×",false,true,24)) { Back(); return; }
            Rule(x+6,y+52,width-12);
            x+=5; width-=10; y+=58;
            switch(panel)
            {
                case Panel.Trades: Trades(x,y,width); break;
                case Panel.Growth: GrowthReport(x,y,width); break;
                case Panel.Families: FamilyReport(x,y,width); break;
                case Panel.Square: WelcomeReport(x,y,width); break;
                case Panel.Suppers: SupperReport(x,y,width); break;
                case Panel.Daily: DayReport(x,y,width); break;
                case Panel.Mine: Mine(x,y,width); break;
                case Panel.Forge: Forge(x,y,width); break;
                case Panel.Mayor:
                    MayorProfile(x,y,width);
                    break;
                case Panel.Power: PowerMenu(x,y,width); break;
                case Panel.Construct:
                    WorkshopMenu(x,y,width);
                    break;
                case Panel.Tutorials:
                    TutorialMenu(x,y,width);
                    break;
                case Panel.Food: FoodOptions(x,y,width); break;
                case Panel.StaveHall: StaveHall(x,y,width); break;
                case Panel.Projects: ProjectReport(x,y,width); break;
                case Panel.Trends: ResourceTrends(x,y,width); break;
                case Panel.Overview: VillageOverview(x,y,width); break;
                case Panel.Goods: GoodsReport(x,y,width); break;
                case Panel.Supplies:
                case Panel.Chain: ChainReport(x,y,width); break;
                case Panel.Bread: BreadReport(x,y,width); break;
                default:
                    DirectoryRows(x,y,width,panel==Panel.People);
                    break;
            }
        }

        void MayorProfile(float x,float y,float width)
        {
            int leader=town.Steward;
            string name=leader<0 ? "You" : town.Workers[leader].Name;
            Portrait(leader>=0?leader:town.Player,x+width/2-36,y+8,72);
            Label(x,y+88,width,31,town.Temporary ? name+" · Planning paused" : town.Planning ? name : "You’re in charge",20,true,Gold);
            Label(x+4,y+122,width-8,56,town.Planning ? name+" runs the village and chooses what to build." :
                "You decide what to build. Current jobs continue.",16);
            if(leader>=0 && Button(x,y+190,width,town.Temporary ? "Resume planning" : "Pause planning",true))
            {
                if(town.Temporary) town.SetPlanning(true);
                else town.PausePlanning();
                return;
            }
            if(Button(x,y+(leader>=0 ? 240 : 190),width,town.Temporary ? "Dismiss mayor" : leader>=0 ? "Take charge" : "Appoint mayor",leader<0))
            {
                if(!town.SetPlanning(leader<0)) Notice("No villager is available right now.");
                return;
            }
            Label(x+6,y+(leader>=0 ? 293 : 245),width-12,54,leader<0 ?
                "A mayor plans homes and workshops for the village." :
                (town.Temporary ? "Dismiss mayor" : "Take charge")+" ends "+name+"’s appointment.",15);
            if(Button(x,y+374,width,leader>=0 ? "Change mayor" : "Choose a villager"))
            {
                RequestVillage(()=>{ Deselect(); Open(Panel.People); });
            }
        }

        static string ToolName(Worker w) => w.Gear==Gear.None ? "Empty hands" : ItemName(w.Slots[w.Equipped]);

        int neighbour;
        void Trades(float x,float y,float width)
        {
            Worker own=town.Workers[town.Controlled];
            int columns=town.Workers.Count>8 ? 5 : 4;
            float slot=width/columns;
            bool paged=town.Workers.Count>10;
            int first=paged && page*9<town.Workers.Count ? page*9 : 0;
            int end=paged ? Min(first+9,town.Workers.Count) : town.Workers.Count;
            for(int i=first;i<end;i++)
            {
                int position=i-first;
                var cell=new Rect(x+position%columns*slot,y+position/columns*78,slot-3,75);
                Inset(cell,i==neighbour ? Moss : Walnut);
                Portrait(i,cell.center.x-24,cell.y+1,48);
                Label(cell.x,cell.y+48,cell.width,24,town.Workers[i].Name,15,true);
                if(ActionAt(cell,town.Workers[i].Name)) neighbour=i;
            }
            if(paged && Button(x+4*slot,y+92,slot-3,end<town.Workers.Count ? "Next" : "First",size:14))
                page=end<town.Workers.Count ? end/9 : 0;
            Worker other=town.Workers[neighbour];
            Label(x,y+157,width,32,other.Name+" · "+ToolName(other),19,true,Gold);
            Label(x,y+188,width,28,other.Status,15);
            void Skill(int column,Gear gear,string label)
            {
                int n=other.Practice[(int)gear];
                Label(x+width/3*column,y+219,width/3,52,label+"\n"+(n==Worker.Trained?"Skilled":n+" / "+Worker.Trained),16,true);
            }
            Skill(0,Gear.Hammer,"Building");
            Skill(1,Gear.Axe,"Felling");
            Skill(2,Gear.Pickaxe,"Mining");
            Label(x,y+273,width,44,"Finish three jobs in a trade to cut its work time by about 10%.",15);
            string hint=other==own ? "Pick a neighbour to compare tools." :
                !town.AtHall ? "Walk to the hall to exchange tools." :
                other.Task!=Work.Idle ? "Wait for "+other.Name+" to be free at the hall." :
                own.Name+" · "+ToolName(own);
            Label(x,y+318,width,45,hint,16,true,Gold);
            float half=width/2-3;
            if(Button(x,y+372,half,"Back to pack",size:16)) { Back(); return; }
            string action=own.Gear==Gear.None?"Take tool":other.Gear==Gear.None?"Give tool":"Swap tools";
            if(Button(x+half+6,y+372,half,action,true,town.CanExchangeTool(neighbour),16))
                town.ExchangeTool(neighbour);
        }

        static void TogglePreference(string key,ref bool value)
        {
            value=!value;
            PlayerPrefs.SetInt(key,value?1:0);
            PlayerPrefs.Save();
        }

        void WorkshopPicture(Kind kind,Rect dest,Site building=null,bool locked=false)
        {
            var model=world.BuildPortrait(kind,building?.X ?? 0,building?.Z ?? 0);
            Picture(dest,locked ? world.LockedPicture(model) : model);
        }

        // A bridge uses a river crossing preview instead of a building yard.
        static readonly Kind?[] Projects={
            Kind.Woodcutter,Kind.Sawmill,Kind.Quarry,Kind.Farm,Kind.Forager,Kind.Windmill,
            Kind.Bakery,Kind.Cottage,Kind.FamilyCottage,Kind.Longhouse,Kind.LoftHouse,Kind.School,Kind.Kiln,Kind.Blacksmith,
            Kind.Carpenter,Kind.Tavern,Kind.HaulingPost,Kind.Forester,null,Kind.Fishery,Kind.Warehouse
        };
        const float CardHeight=100, CardGap=6, BuildHeight=4*CardHeight+3*CardGap;
        float buildOffset;
        int BuildColumns => narrow ? 1 : 2;
        float BuildLimit => Max(0,CeilToInt((float)Projects.Length/BuildColumns)*(CardHeight+CardGap)-CardGap-BuildHeight);

        Rect BuildCard(int index,float width)
        {
            float span=(width-22+CardGap)/BuildColumns;
            return new Rect(index%BuildColumns*span,index/BuildColumns*(CardHeight+CardGap)-Round(buildOffset),
                span-CardGap,CardHeight);
        }

        void BuildInput(Rect area,ListGesture e)
        {
            var point=e.mousePosition-area.position;
            if(!ScrollInput(area,BuildLimit,ref buildOffset,e)) return;
            for(int i=0;i<Projects.Length;i++)
            {
                var card=BuildCard(i,area.width);
                if(!card.Contains(point) || !card.Contains(scrollStart-area.position)) continue;
                if(Projects[i] is Kind kind)
                {
                    if(!town.Unlocked(kind)) { OpenKnowledge(); inspected=Town.RequiredStudy(kind).Value; }
                    else if(kind==Kind.HaulingPost && town.PostIndex>=0) SelectSite(town.PostIndex,true);
                    else if(kind==Kind.School && town.SchoolIndex>=0) SelectSite(town.SchoolIndex,true);
                    else PlaceMode(kind);
                }
                else BridgeMode();
                return;
            }
        }

        void WorkshopMenu(float x,float y,float width)
        {
            if(!town.HallReady)
            {
                var camp=town.Sites[0];
                Picture(new Rect(x+width/2-78,y+12,156,156),world.BuildPortrait(Kind.Hall));
                Label(x,y+176,width,40,"Village hall",24,true,Gold);
                Label(x,y+224,width,78,"Raise the hall at camp first.\nKeep 4 planks and 1 stone for the\nwoodcutter and sawmill.",17);
                if(Button(x,y+325,width,camp.Suspended ? "Build at camp · 1 plank" : "View construction",true))
                {
                    if(camp.Suspended) town.FoundHall();
                    Centre();
                }
                return;
            }
            var area=new Rect(x,y,width,BuildHeight);
            ScrollBar(area,BuildLimit,buildOffset);
            BeginList(area,BuildLimit);
            void Caption(float left,float top,float w,float h,string text,int size,Color color) =>
                Label(left,top,w,h,text,size,true,color);
            for(int i=0;i<Projects.Length;i++)
            {
                var row=BuildCard(i,width);
                if(row.yMax<=0 || row.y>=area.height) continue;
                bool hot=!Input.touchSupported && row.Contains(pointer-area.position);
                var project=Projects[i];
                bool locked=project.HasValue && !town.Unlocked(project.Value);
                if(locked) LockedPanel(row,hot);
                else Inset(row,hot?Moss:Walnut);
                var art=new Rect(row.x+6,row.y+6,88,88);
                Picture(art,world.BuildChoice(project));
                string name=project.HasValue ? BuildingName(project.Value) : "Bridge";
                string job=project.HasValue ? ProductionCatalog.Building(project.Value).Job : "Cross the river";
                float left=row.x+96, span=row.width-102;
                Caption(left,row.y+8,span,26,name,18,locked?Color.white:Gold);
                Caption(left,row.y+35,span,22,job,15,locked?MutedText:Cream);
                if(locked)
                {
                    Caption(left,row.y+60,span,34,"Learn "+StudyName(Town.RequiredStudy(project.Value).Value),14,Color.white);
                    continue;
                }
                if((project==Kind.School && town.SchoolIndex>=0) || (project==Kind.HaulingPost && town.PostIndex>=0))
                {
                    Caption(left,row.y+60,span,34,"View site",16,Gold);
                    continue;
                }
                var bill=project.HasValue ? new BuildingCost(project.Value) : new BuildingCost(1,0);
                int stone=bill.Stone;
                float costX=left+span/2-(stone>0?56:26),costY=row.y+62;
                Icon(costX,costY,30,1);
                Caption(costX+31,costY,22,30,bill.Planks.ToString(),17,Cream);
                if(stone>0)
                {
                    Icon(costX+60,costY,30,2);
                    Caption(costX+91,costY,22,30,stone.ToString(),17,Cream);
                }
            }
            EndList();
        }

        void DirectoryRows(float x,float y,float width,bool people)
        {
            int count=people?town.Workers.Count:town.Sites.Count;
            const int perPage=8;
            float stride=count>perPage?47:53;
            for(int i=page*perPage;i<Min((page+1)*perPage,count);i++)
            {
                var row=new Rect(x,y+i%perPage*stride,width,stride-3);
                bool hot=!Input.touchSupported && row.Contains(pointer);
                Inset(row,hot?Moss:Walnut);
                if(people) Portrait(i,x+3,row.y+1,row.height-3);
                else WorkshopPicture(town.Sites[i].Kind,new Rect(x+5,row.y+2,row.height-5,row.height-5),town.Sites[i]);
                string name=people?town.Workers[i].Name:SiteName(town.Sites[i]);
                if(people && i==town.Player) name+=" · You";
                string status=people?town.Workers[i].Status:town.Sites[i].Status;
                if(people && i==town.Steward) status=town.Temporary?"Mayor · Planning paused":"Mayor";
                float split=narrow?(people?144:188):218;
                Label(x+49,row.y,split-49,row.height,name,narrow?15:19,true,Gold);
                Box(new Rect(x+split,row.y+9,1,row.height-19),Brass,0);
                Label(x+split+2,row.y,width-split-5,row.height,status,narrow?14:17);
                if(ActionAt(row,name))
                {
                    if(people) SelectWorker(i); else SelectSite(i,true);
                    return;
                }
            }
            if(count<=perPage) return;
            if(Button(x,y+380,width*.34f,"Previous",false,page>0)) page--;
            Label(x+width*.34f,y+380,width*.32f,44,$"{page+1} / {(count+perPage-1)/perPage}");
            if(Button(x+width*.66f,y+380,width*.34f,"Next",false,(page+1)*perPage<count)) page++;
        }
    }
}
