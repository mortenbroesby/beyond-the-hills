using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        static readonly Color Walnut=new Color32(67,43,26,255);

        // The release job stamps the same version into both players.
        static string VersionLabel => "v" + Application.version;

        void Landing()
        {
            // Leave the lit windows in the middle of the painting clear.
            float centre=narrow ? W/2 : Max(166,W*.19f);
            float titleY=narrow ? H*.16f : H*.38f;
            float y=narrow ? H-258 : titleY+80;
            void Text(float top,string text,int size,Color tint)
            {
                Label(centre-166,top+2,332,48,text,size,true,new Color(0,.035f,.055f,.85f));
                Label(centre-166,top,332,48,text,size,true,tint);
            }
            Text(titleY,"Beyond the Hills",narrow?30:34,Cream);
            Box(new Rect(centre-57,titleY+52,114,1),new Color(.97f,.78f,.48f,.65f),0);
            bool Entry(float dy,string text,bool primary=false) =>
                Button(centre-108,y+dy-(primary?20:0),216,text,primary,true,primary?29:19,primary?68:48);
            if(Entry(12,saved==null?"Play":"Continue",true)) { EnterValley(); return; }
            if(Entry(66,saved==null?"About & roadmap":"New valley"))
            {
                if(saved==null) OpenRoadmap();
                else { returnPanel=Panel.Title; Open(Panel.StartOver); }
            }
            if(Entry(120,"Settings")) Settings();
#if UNITY_WEBGL
            Text(y+174,"Saved in this browser   ·   "+VersionLabel,15,Cream);
#else
            if(Entry(174,"Quit")) { returnPanel=Panel.Title; Open(Panel.Quit); }
            Text(y+216,VersionLabel,15,Cream);
#endif
        }

        void Dialog()
        {
            Box(fullScreen,new Color(.02f,.08f,.055f,.57f),0);
            if(panel==Panel.Knowledge) { KnowledgeMap(); return; }
            if(panel==Panel.Post) { TradingPost(); return; }
            if(panel==Panel.Rumour) { RumourCard(); return; }
            if(panel==Panel.Stores) { VillageStores(); return; }
            if(panel==Panel.Chest) { PersonalChest(); return; }
            if(panel==Panel.Roadmap) { ReadRoadmap(); return; }
            if(panel==Panel.Pack) { Backpack(); return; }
            bool confirm=panel==Panel.StartOver || panel==Panel.Remove || panel==Panel.Quit;
            float width=narrow ? 330 : confirm || panel==Panel.Settings ? 440 : 612;
            float height=confirm ? 208 : panel==Panel.Settings && !playing ? 354 : 492;
            float x=(W-width)/2,y=(H-height)/2;
            StonePanel(new Rect(x,y,width,height));
            string title=panel switch {
                Panel.Trades=>"Skills and tools",Panel.Construct=>"Build",Panel.StartOver=>"New valley",Panel.Remove=>"Remove building",
                Panel.Daily=>$"Day {town.Day} · {town.Phase}",
                Panel.Forge=>"Craft",Panel.Mine=>"Iron mine",
                Panel.Council=>"Village council",
                _=>panel.ToString()
            };
            int emblem=panel switch {
                Panel.Construct or Panel.Forge=>0,Panel.People=>2,Panel.Buildings=>13,Panel.Goods=>12,Panel.Settings=>14,
                Panel.StartOver=>8,Panel.Remove=>10,_=>7
            };
            if(panel!=Panel.Settings) Lintel(x,y+1,width);
            Emblem(x+6,y+5,42,emblem);
            bool settings=panel==Panel.Settings;
            Label(x+48,y,width-96,settings?31:52,title,narrow?22:27,true,Gold);
            if(settings) Label(x+48,y+29,width-96,21,VersionLabel,15,true);
            if(Button(x+width-46,y+4,44,"×",false,true,24)) { Back(); return; }
            Inlay(x+6,y+52,width-12);
            x+=5; width-=10; y+=58;
            switch(panel)
            {
                case Panel.Trades: Trades(x,y,width); break;
                case Panel.Daily: DayReport(x,y,width); break;
                case Panel.Mine: Mine(x,y,width); break;
                case Panel.Forge: Forge(x,y,width); break;
                case Panel.Council:
                    Council(x,y,width);
                    break;
                case Panel.Construct:
                    WorkshopMenu(x,y,width);
                    break;
                case Panel.Tutorials:
                    TutorialMenu(x,y,width);
                    break;
                case Panel.Settings:
                    Preferences(x,y,width);
                    break;
                case Panel.StartOver:
                case Panel.Remove:
                case Panel.Quit:
                    Label(x,y,width,72,panel==Panel.StartOver?"Replace your saved settlement with a new valley?":
                        panel==Panel.Remove?(town.Sites[site].HasBelongings ? "Empty the private chests before demolition." : town.Sites[site].Complete ? "Demolish this "+town.Sites[site].Kind+"?" : "Remove this unfinished site? Workers will recover the materials."):"Leave Beyond the Hills?",19);
                    if(Button(x,y+86,width/2-4,"Go back")) Back();
                    else if(Button(x+width/2+4,y+86,width/2-4,"Confirm",true,panel!=Panel.Remove || !town.Sites[site].HasBelongings))
                    {
                        if(panel==Panel.Quit) Application.Quit();
                        else if(panel==Panel.Remove)
                        {
                            if(!town.Sites[site].Complete) town.Cancel(site);
                            else if(!town.Demolish(site)) Notice("Cannot demolish this workshop yet.");
                            Deselect(); Map();
                        }
                        else Open(Panel.Maps);
                    }
                    break;
                case Panel.Goods:
                    float col=(width-116)/3;
                    for(int i=0;i<3;i++)
                        Label(x+116+i*col,y,col,42,i==0?"Stock":i==1?"Carried":"Held",16,true,Gold);
                    for(int i=1;i<=7;i++)
                    {
                        float row=y+42+(i-1)*50;
                        if(i%2==1) Box(new Rect(x,row,width,50),Walnut,4);
                        Icon(x+3,row+5,40,i-1);
                        Label(x+42,row,74,50,((Good)i).ToString(),16,true);
                        Label(x+116,row,col,50,$"{town.Stock[i]}/{town.BinLimit}",16,true,Gold);
                        Label(x+116+col,row,col,50,town.Carried((Good)i).ToString());
                        Label(x+116+2*col,row,col,50,town.Reserved((Good)i).ToString());
                    }
                    Label(x,y+392,width,32,$"Seeds · {town.GrainSeeds} grain · {town.FirSeeds} fir",15,true,Gold);
                    Label(x,y,116,42,$"{town.FreeHammers}/2 hammers\n{town.Overflow} overflow",13,true,Gold);
                    break;
                default:
                    DirectoryRows(x,y,width,panel==Panel.People);
                    break;
            }
        }

        void Council(float x,float y,float width)
        {
            int leader=town.Steward;
            string name=leader<0 ? "You" : town.Workers[leader].Name;
            var plan=town.NextOrder();
            Portrait(leader<0?town.Player:leader,x+width/2-29,y,58);
            Label(x,y+58,width,31,leader<0?"You govern":name+" · Steward",20,true,Gold);
            Label(x+4,y+88,width-8,46,plan.Detail,16);
            if(plan.Site>0 || plan.Ready)
            {
                bool suspended=plan.Site>0 && town.Sites[plan.Site].Suspended;
                float span=suspended ? width/2-3 : width;
                if(Button(x,y+137,span,"Show site",size:16))
                {
                    Map();
                    Deselect();
                    world.Focus(plan.X,plan.Z);
                    zoom=5;
                    if(!Personal && plan.Site>0) SelectSite(plan.Site,false);
                    Notice(plan.Detail);
                    return;
                }
                if(suspended && Button(x+span+6,y+137,span,"Resume work",size:16))
                {
                    town.Suspend(plan.Site);
                    return;
                }
            }
            if(leader>=0)
            {
                if(Button(x,y+190,width,town.Planning?"Pause new orders":"Resume automatic building",true))
                    town.SetPlanning(!town.Planning);
                Label(x,y+242,width,60,"Existing projects continue. You can always order buildings yourself.",16);
            }
            if(Button(x,y+326,width,$"Expansion · {(town.Brisk ? "Brisk" : "Relaxed")} ({Town.NormalSeconds(town.PlanningInterval)}s)",size:16))
            {
                town.TogglePace();
                return;
            }
            if(Button(x,y+374,width,"Choose a steward"))
            {
                RequestVillage(()=>{ Deselect(); Open(Panel.People); });
            }
        }

        int neighbour;
        void Trades(float x,float y,float width)
        {
            Worker own=town.Workers[town.Controlled];
            string ToolName(Worker w) => w.Gear==Gear.None ? "Empty hands" : (w.IronTool?"Iron ":"")+w.Gear;
            int columns=town.Workers.Count>8 ? 5 : 4;
            float slot=width/columns;
            for(int i=0;i<town.Workers.Count;i++)
            {
                var cell=new Rect(x+i%columns*slot,y+i/columns*78,slot-3,75);
                Inset(cell,i==neighbour ? Moss : Walnut);
                Portrait(i,cell.center.x-24,cell.y+1,48);
                Label(cell.x,cell.y+48,cell.width,24,town.Workers[i].Name,15,true);
                if(GUI.Button(cell,GUIContent.none,GUIStyle.none)) neighbour=i;
            }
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

        void Preferences(float x,float y,float width)
        {
            void Toggle(string name,string key,ref bool value,int i)
            {
                var row=new Rect(x,y+i*44,width,44);
                bool hover=!Input.touchSupported && row.Contains(Event.current.mousePosition);
                Label(x,row.y,width-96,48,name,18,true,hover?Gold:Cream);
                float left=row.xMax-90;
                Inset(new Rect(left,row.y+5,86,39),value?Moss:Walnut);
                Label(left+(value?2:33),row.y+4,51,39,value?"On":"Off",16,true);
                Box(new Rect(left+(value?52:5),row.y+10,29,27),value?Gold:Cream,13);
                if(GUI.Button(row,GUIContent.none,GUIStyle.none))
                {
                    value=!value;
                    if(key==null) return;
                    PlayerPrefs.SetInt(key,value?1:0); PlayerPrefs.Save();
                }
            }
            Toggle("Music","music",ref music,0);
            Toggle("Nature sounds","nature",ref nature,1);
            Toggle("Reduce motion","less-motion",ref reduced,2);
            Toggle("Reverse wheel zoom","reverse",ref reverse,3);
            bool enabled=playing ? town.Planning : autoBuild;
            Toggle("Automatic building",null,ref enabled,4);
            if(!playing) autoBuild=enabled;
            else if(enabled!=town.Planning && !town.SetPlanning(enabled)) Notice("Choose a steward in Council.");
            Box(new Rect(x+6,y+223,width-12,1),Brass,0);
            if(playing)
            {
                if(Button(x,y+230,width/2-4,"Save now") && Save()) Notice("Valley saved");
                if(Button(x+width/2+4,y+230,width/2-4,"Restore save",false,saved!=null)) { StartValley(saved); return; }
                Label(x,y+278,width,38,saved==null?"Autosave every minute of valley time":"Last save   /   "+saved.When,16);
                if(Button(x,y+320,width,"Save and return to title") && Save()) { ClearScene(); Open(Panel.Title); return; }
            }
            float bottom=y+(playing?378:230);
            if(Button(x,bottom,width/2-4,"About & roadmap",size:narrow?15:17)) OpenRoadmap();
            if(Button(x+width/2+4,bottom,width/2-4,playing?"Resume valley":"Back",true)) Back();
        }

        void WorkshopPicture(int i,Rect dest,Site building=null,bool locked=false)
        {
            if(i==(int)Kind.School)
            {
                if(!schoolArt) schoolArt=Resources.Load<Texture2D>("School");
                GUI.DrawTexture(dest,schoolArt,ScaleMode.ScaleToFit);
                return;
            }
            if(i==(int)Kind.Warehouse)
            {
                Emblem(dest.x,dest.y,dest.width,12);
                return;
            }
            if(i==(int)Kind.Fishery)
            {
                Emblem(dest.x,dest.y,dest.width,7);
                return;
            }
            if(i==(int)Kind.Cottage)
            {
                int style=building==null ? 0 : ValleyWorld.CottageStyle(building.X,building.Z);
                Sprite(dest,riverside,new Rect(style*627+2,2,623,623));
                return;
            }
            bool legacy=i==1 || i==2 || i==6;
            int tile=i==0?0:i==6?2:legacy?i-1:i-2;
            Rect sample=legacy ? ValleyWorld.Nordic[tile] : new Rect(tile%3*512+2,tile/3*512+2,508,508);
            var sheet=legacy?nordic:workshops;
            if(!locked) Sprite(dest,sheet,sample);
            else if(Event.current.type==EventType.Repaint) GUI.DrawTexture(dest,world.LockedPicture(sheet,sample));
        }

        // A bridge uses a river crossing preview instead of a building yard.
        static readonly Kind?[] Projects={
            Kind.Woodcutter,Kind.Sawmill,Kind.Quarry,Kind.Farm,Kind.Windmill,
            Kind.Bakery,Kind.Cottage,Kind.School,null,Kind.Fishery,Kind.Warehouse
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

        void BuildInput(Rect area,Event e)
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
                GUI.DrawTexture(new Rect(x+width/2-78,y+12,156,156),world.BuildPortrait(Kind.Hall));
                Label(x,y+176,width,40,"Village hall",24,true,Gold);
                Label(x,y+224,width,78,"Raise the hall at camp first.\nSave the next two planks for a\nwoodcutter and sawmill.",17);
                if(Button(x,y+325,width,camp.Suspended ? "Build at camp · 1 plank" : "View construction",true))
                {
                    if(camp.Suspended) town.FoundHall();
                    Centre();
                }
                return;
            }
            var area=new Rect(x,y,width,BuildHeight);
            BuildInput(area,Event.current);
            if(panel!=Panel.Construct) return;
            ScrollBar(area,BuildLimit,buildOffset);
            // Clip and draw the entire catalogue in one coordinate system.
            // Changing GUI.matrix inside a group also moves its clip origin.
            if(Event.current.type!=EventType.Repaint) return;
            var matrix=GUI.matrix;
            float density=Max(1,scale);
            Rect Pixels(Rect r) => new Rect(r.position*density,r.size*density);
            void Caption(float left,float top,float w,float h,string text,int size,Color color)
            {
                font.font=lettering;
                font.fontSize=RoundToInt(size*density);
                font.normal.textColor=color;
                GUI.Label(Pixels(new Rect(left,top,w,h)),text,font);
            }
            GUI.matrix=matrix*Matrix4x4.Scale(new Vector3(1/density,1/density,1));
            GUI.BeginGroup(Pixels(area));
            for(int i=0;i<Projects.Length;i++)
            {
                var row=BuildCard(i,width);
                if(row.yMax<=0 || row.y>=area.height) continue;
                bool hot=!Input.touchSupported && Pixels(row).Contains(Event.current.mousePosition);
                var project=Projects[i];
                bool locked=project.HasValue && !town.Unlocked(project.Value);
                if(locked) LockedPanel(Pixels(row),hot);
                else Inset(Pixels(row),hot?Moss:Walnut);
                var art=new Rect(row.x+6,row.y+6,88,88);
                GUI.DrawTexture(Pixels(art),world.BuildChoice(project));
                string name=project.HasValue ? BuildingName(project.Value) : "Bridge";
                string job=project switch {
                    Kind.Cottage=>"House two villagers",
                    Kind.Fishery=>"Catch fish by the river",
                    Kind.School=>"Study with one villager",
                    Kind.Warehouse=>"Store extra supplies",
                    null=>"Cross the river",
                    _=>Jobs[(int)project.Value]
                };
                float left=row.x+96, span=row.width-102;
                Caption(left,row.y+8,span,26,name,project==Kind.School?17:20,locked?Color.white:Gold);
                Caption(left,row.y+35,span,22,job,15,locked?MutedText:Cream);
                if(locked)
                {
                    Caption(left,row.y+60,span,34,"Learn "+StudyName(Town.RequiredStudy(project.Value).Value),14,Color.white);
                    continue;
                }
                if(project==Kind.School && town.SchoolIndex>=0)
                {
                    Caption(left,row.y+60,span,34,"View site",16,Gold);
                    continue;
                }
                int stone=project.HasValue ? Town.StoneCost(project.Value) : 0;
                float costX=left+span/2-(stone>0?56:26),costY=row.y+62;
                Icon(costX*density,costY*density,30*density,1);
                Caption(costX+31,costY,22,30,"1",17,Cream);
                if(stone>0)
                {
                    Icon((costX+60)*density,costY*density,30*density,2);
                    Caption(costX+91,costY,22,30,stone.ToString(),17,Cream);
                }
            }
            GUI.EndGroup();
            GUI.matrix=matrix;
        }

        void DirectoryRows(float x,float y,float width,bool people)
        {
            int count=people?town.Workers.Count:town.Sites.Count;
            const int perPage=8;
            float stride=count>perPage?47:53;
            for(int i=page*perPage;i<Min((page+1)*perPage,count);i++)
            {
                var row=new Rect(x,y+i%perPage*stride,width,stride-3);
                bool hot=!Input.touchSupported && row.Contains(Event.current.mousePosition);
                Inset(row,hot?Moss:Walnut);
                if(people) Portrait(i,x+3,row.y+1,row.height-3);
                else WorkshopPicture((int)town.Sites[i].Kind,new Rect(x+5,row.y+2,row.height-5,row.height-5),town.Sites[i]);
                string name=people?town.Workers[i].Name:BuildingName(town.Sites[i].Kind)+" "+(i+1);
                if(people && i==town.Player) name+=" · You";
                string status=people?town.Workers[i].Status:town.Sites[i].Status;
                if(people && i==town.Steward) status=town.Temporary?"Steward on break":"Steward";
                float split=narrow?144:218;
                Label(x+49,row.y,split-49,row.height,name,narrow?15:19,true,Gold);
                Box(new Rect(x+split,row.y+9,1,row.height-19),Brass,0);
                Label(x+split+2,row.y,width-split-5,row.height,status,narrow?14:17);
                if(GUI.Button(row,GUIContent.none,GUIStyle.none))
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
