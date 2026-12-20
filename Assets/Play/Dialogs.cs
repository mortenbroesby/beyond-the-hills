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
            bool Entry(float dy,string text,bool primary=false)
            {
                var r=new Rect(centre-108,y+dy,216,48);
                bool hot=!Input.touchSupported && r.Contains(Event.current.mousePosition);
                if(primary || hot) Box(r,hot?Cream:Gold,5);
                Box(new Rect(r.x+1,r.y+1,r.width-2,46),new Color(.025f,.105f,.115f,primary||hot?1:.86f),4);
                Text(r.y,text,primary?23:19,primary&&!hot?Gold:Cream);
                return GUI.Button(r,GUIContent.none,GUIStyle.none);
            }
            if(Entry(12,saved==null?"Play":"Continue",true)) { EnterValley(); return; }
            if(Entry(66,saved==null?"How to play":"New valley"))
            { returnPanel=Panel.Title; Open(saved==null ? Panel.Guide : Panel.StartOver); }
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
            bool confirm=panel==Panel.DismissResident || panel==Panel.StartOver || panel==Panel.Remove || panel==Panel.Quit;
            float width=narrow ? 330 : confirm || panel==Panel.Settings ? 440 : 612;
            float height=confirm ? 208 : panel==Panel.Settings && !playing ? 354 : 492;
            float x=(W-width)/2,y=(H-height)/2;
            StonePanel(new Rect(x,y,width,height));
            string title=panel switch {
                Panel.Trades=>"Skills and tools",Panel.DismissResident=>"Manage village",Panel.Construct=>"Build",Panel.StartOver=>"New valley",Panel.Remove=>"Remove building",
                Panel.Daily=>$"Day {town.Day} · {town.Phase}",
                Panel.Forge=>"Hall forge",Panel.Mine=>"Iron mine",
                Panel.Pack=>town.Workers[town.Controlled].Name+"’s pack",Panel.Council=>"Village council",
                Panel.Guide=>"How to play",_=>panel.ToString()
            };
            int emblem=panel switch {
                Panel.Construct=>0,Panel.People=>2,Panel.Buildings=>13,Panel.Goods=>12,Panel.Settings=>14,
                Panel.Guide=>11,Panel.StartOver=>8,Panel.Remove=>10,_=>7
            };
            Emblem(x+6,y+5,42,emblem);
            bool settings=panel==Panel.Settings;
            Label(x+48,y,width-96,settings?31:52,title,narrow?22:27,true,Gold);
            if(settings) Label(x+48,y+29,width-96,21,VersionLabel,15,true);
            if(Button(x+width-46,y+4,44,"×",false,true,24)) { Back(); return; }
            Box(new Rect(x+6,y+52,width-12,1),Brass,0);
            x+=5; width-=10; y+=58;
            switch(panel)
            {
                case Panel.DismissResident:
                    Label(x,y,width,72,$"{town.Workers[town.Controlled].Name} will return to work. You’ll decide what to build.",18);
                    if(Button(x,y+86,width/2-4,"Keep playing")) Back();
                    else if(Button(x+width/2+4,y+86,width/2-4,"Manage village",true,true,16)) ConfirmDismissal();
                    break;
                case Panel.Trades: Trades(x,y,width); break;
                case Panel.Daily: DayReport(x,y,width); break;
                case Panel.Mine: Mine(x,y,width); break;
                case Panel.Forge: Forge(x,y,width); break;
                case Panel.Pack:
                    Pack(x,y,width);
                    break;
                case Panel.Council:
                    Council(x,y,width);
                    break;
                case Panel.Construct:
                    WorkshopMenu(x,y,width);
                    break;
                case Panel.Guide:
                    string[] lines={
                        "Build a woodcutter and sawmill for planks. Add a quarry for stone. Leave room around the hall.",
                        "A farm grows grain. A windmill grinds it. A bakery makes bread. Select a building to prioritise or suspend it.",
                        "In Village, open More and choose Decorate. Tap open ground to preview, then Place. Clear removes a decoration.",
                        "Bring four loaves to the hall to unlock biscuits. Select the bakery to switch recipes. Each biscuit uses two loaves.",
                        "Choose Play as under People. Gather wild seeds, plant grain or fell firs. Choose Village to switch back.",
                        "Drag to pan. Pinch or scroll to zoom. Open Tools to choose your work. Home returns to the hall. Space pauses."
                    };
                    int[] images={0,13,5,12,5,3};
                    for(int i=0;i<lines.Length;i++)
                    {
                        float top=y+i*71;
                        Emblem(x,top+14,40,images[i]);
                        Label(x+46,top,width-46,70,lines[i],narrow?14:18);
                        if(i<5) Box(new Rect(x+48,top+70,width-55,1),Brass,0);
                    }
                    break;
                case Panel.Settings:
                    Preferences(x,y,width);
                    break;
                case Panel.StartOver:
                case Panel.Remove:
                case Panel.Quit:
                    Label(x,y,width,72,panel==Panel.StartOver?"Replace your saved settlement with a new valley?":
                        panel==Panel.Remove?(town.Sites[site].Complete ? "Demolish this "+town.Sites[site].Kind+"?" : "Remove this unfinished site? Workers will recover the materials."):"Leave Beyond the Hills?",19);
                    if(Button(x,y+86,width/2-4,"Go back")) Back();
                    else if(Button(x+width/2+4,y+86,width/2-4,"Confirm",true))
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
                if(Button(x,y+190,width,town.Temporary?"Resume stewardship":"Take control for now",true))
                {
                    if(town.Temporary) { town.Appoint(leader); Map(); Deselect(); }
                    else RequestVillage(()=>TakeCharge(true));
                    return;
                }
                Label(x,y+233,width,38,town.Temporary?"Resume planning immediately.":"Ends when you play as a villager.",15);
                if(Button(x,y+279,width,"Take control permanently")) { RequestVillage(()=>TakeCharge(false)); return; }
            }
            if(Button(x,y+326,width,$"Expansion · {(town.Brisk ? "Brisk" : "Relaxed")} ({town.PlanningInterval/20}s)",size:16))
            {
                town.TogglePace();
                return;
            }
            if(Button(x,y+374,width,"Choose a steward"))
            {
                RequestVillage(()=>{ Deselect(); Open(Panel.People); });
            }
        }

        Good selectedGood=Good.Plank;
        void Pack(float x,float y,float width)
        {
            Worker w=town.Workers[town.Controlled];
            bool mine=town.Controlled==town.Player;
            Label(x,y,width,32,$"{w.Packed} / {Town.PackSize} packed   ·   Seeds   {town.GrainSeeds} grain   {town.FirSeeds} fir",15,true,Gold);
            float slot=width/7;
            for(int i=1;i<=7;i++)
            {
                var cell=new Rect(x+(i-1)*slot,y+34,slot-2,66);
                Inset(cell,selectedGood==(Good)i?Moss:Walnut);
                Icon(cell.center.x-17,cell.y+4,34,i-1);
                Label(cell.x,cell.y+38,cell.width,23,w.Pack[i].ToString(),16,true);
                if(GUI.Button(cell,GUIContent.none,GUIStyle.none)) selectedGood=(Good)i;
            }
            Label(x,y+104,width,31,$"{selectedGood}   ·   Hall {town.Available(selectedGood)}   ·   Pack {w.Pack[(int)selectedGood]}",17,true);
            float half=width/2-3;
            if(town.AtHall)
            {
                if(Button(x,y+138,half,"Take one",false,town.CanTransfer(selectedGood,true))) town.Transfer(selectedGood,true);
                if(Button(x+half+6,y+138,half,"Give one",false,town.CanTransfer(selectedGood,false))) town.Transfer(selectedGood,false);
            }
            else if(Button(x,y+138,width,"Walk to the hall",true))
            {
                Map();
                Choose(PlotKind.Walk);
                Notice(town.MoveTo(0,1));
                return;
            }
            string gear=w.Gear==Gear.None?"No tool":(w.IronTool?"Iron ":"")+w.Gear;
            Label(x,y+187,width,40,$"{gear}   ·   {w.Ore} ore in pack",17,true,Gold);
            if(Button(x,y+231,half,"Forge",true)) Open(Panel.Forge);
            bool pick=w.Gear==Gear.Pickaxe;
            if(Button(x+half+6,y+231,half,"Go to mine",false,pick && town.Entrance!=null && w.Task==Work.Manual))
            {
                if(town.HeadToMine())
                {
                    Map();
                    Choose(PlotKind.Walk);
                    paused=false;
                    speed=1;
                    Notice("Walking to the quarry.");
                }
            }
            Label(x+4,y+280,width-8,56,!pick?"Craft a pickaxe at the hall to mine." :
                town.Entrance==null?"Finish or resume a quarry to enter the mine." :
                "Pack logs for deeper seams. Unload ore at the forge.",15);
            Box(new Rect(x+6,y+345,width-12,1),Brass,0);
            if(Button(x,y+363,half,"Skills and tools",size:16))
            {
                neighbour=town.Controlled;
                Open(Panel.Trades);
            }
            if(mine) Label(x+half+6,y+363,half,44,"You · "+w.Name,17,true,Gold);
            else if(Button(x+half+6,y+363,half,"Make "+w.Name+" mine",size:15)) town.MakeMine();
        }

        int neighbour;
        void Trades(float x,float y,float width)
        {
            Worker own=town.Workers[town.Controlled];
            string ToolName(Worker w) => w.Gear==Gear.None ? "Empty hands" : (w.IronTool?"Iron ":"")+w.Gear;
            float slot=width/4;
            for(int i=0;i<town.Workers.Count;i++)
            {
                var cell=new Rect(x+i%4*slot,y+i/4*78,slot-3,75);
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
                var row=new Rect(x,y+i*52,width,49);
                bool hover=!Input.touchSupported && row.Contains(Event.current.mousePosition);
                Label(x,row.y,width-96,48,name,18,true,hover?Gold:Cream);
                float left=row.xMax-90;
                Inset(new Rect(left,row.y+5,86,39),value?Moss:Walnut);
                Label(left+(value?2:33),row.y+4,51,39,value?"On":"Off",16,true);
                Box(new Rect(left+(value?52:5),row.y+10,29,27),value?Gold:Cream,13);
                if(GUI.Button(row,GUIContent.none,GUIStyle.none))
                {
                    value=!value; PlayerPrefs.SetInt(key,value?1:0); PlayerPrefs.Save();
                }
            }
            Toggle("Music","music",ref music,0);
            Toggle("Nature sounds","nature",ref nature,1);
            Toggle("Reduce motion","less-motion",ref reduced,2);
            Toggle("Reverse wheel zoom","reverse",ref reverse,3);
            Box(new Rect(x+6,y+210,width-12,1),Brass,0);
            if(playing)
            {
                if(Button(x,y+230,width/2-4,"Save now") && Save()) Notice("Valley saved");
                if(Button(x+width/2+4,y+230,width/2-4,"Restore save",false,saved!=null)) { StartValley(saved); return; }
                Label(x,y+278,width,38,saved==null?"Autosave every minute of valley time":"Last save   /   "+saved.When,16);
                if(Button(x,y+320,width,"Save and return to title") && Save()) { ClearScene(); Open(Panel.Title); return; }
            }
            if(playing && Button(x,y+378,width/2-4,"How to play")) Open(Panel.Guide);
            if(Button(playing?x+width/2+4:x,y+(playing?378:230),playing?width/2-4:width,playing?"Resume valley":"Back",true)) Back();
        }

        void WorkshopPicture(int i,Rect dest,Site building=null)
        {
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
            Sprite(dest,legacy?nordic:workshops,sample);
        }

        void WorkshopMenu(float x,float y,float width)
        {
            if(!town.HallReady)
            {
                var camp=town.Sites[0];
                Sprite(new Rect(x+width/2-78,y+12,156,156),workshops,new Rect(2,2,508,508));
                Label(x,y+176,width,40,"Village hall",24,true,Gold);
                Label(x,y+224,width,78,"Raise the hall at camp first.\nSave the next two planks for a\nwoodcutter and sawmill.",17);
                if(Button(x,y+325,width,camp.Suspended ? "Build at camp · 1 plank" : "View construction",true))
                {
                    if(camp.Suspended) town.FoundHall();
                    Centre();
                }
                return;
            }
            float w=width/2-4;
            for(int i=1;i<=6;i++)
            {
                var k=(Kind)i;
                float dx=x+(i-1)%2*(w+8),dy=y+(i-1)/2*108;
                var row=new Rect(dx,dy,w,104);
                bool hot=!Input.touchSupported && row.Contains(Event.current.mousePosition);
                Inset(row,hot?Moss:Walnut);
                bool needsStone=Town.StoneCost(k)>0;
                float side=narrow?58:96;
                WorkshopPicture(i,new Rect(dx+5,dy+4,side,side));
                float left=narrow?dx:dx+109, textWidth=narrow?w:w-111;
                Label(left,dy+(narrow?57:8),textWidth,26,k.ToString(),narrow?17:21,true,Gold);
                Label(left,dy+(narrow?79:39),textWidth,22,Jobs[i],narrow?13:15);
                float costX=narrow?dx+85:left+textWidth/2-(needsStone?57:25);
                float costY=dy+(narrow?(needsStone?6:20):74);
                Icon(costX,costY,30,1);
                Label(costX+31,costY,22,30,"1",17,true);
                if(needsStone)
                {
                    if(narrow) costY+=31; else costX+=60;
                    Icon(costX,costY,30,2);
                    Label(costX+31,costY,22,30,"2",17,true);
                }
                if(GUI.Button(row,GUIContent.none,GUIStyle.none)) { PlaceMode(k); return; }
            }
            if(Button(x,y+326,w,"Cottage · 1 plank",size:16)) PlaceMode(Kind.Cottage);
            if(Button(x+w+8,y+326,w,"Fisher hut · 1 plank",size:16)) PlaceMode(Kind.Fishery);
            if(Button(x,y+377,w,"Bridge · 1 plank",size:16)) BridgeMode();
            if(Button(x+w+8,y+377,w,"Warehouse · 1 plank",size:14)) PlaceMode(Kind.Warehouse);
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
                string name=people?town.Workers[i].Name:$"{town.Sites[i].Kind} {i+1}";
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
