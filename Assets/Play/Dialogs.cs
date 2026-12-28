using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        static readonly Color Walnut=new Color32(18,34,52,255);

        // The release job stamps the same version into both players.
        static string VersionLabel => "v" + Application.version;

        Texture2D satinMenu,lanternTitle,lanternGlass;

        // The panes of the 640 x 388 illustration meet at (547,345).
        // Keep the crossed brass bars dark, with a soft spill beyond the glass.
        static Texture2D LanternGlass()
        {
            const int size=128;
            var glow=new Texture2D(size,size,TextureFormat.RGBA32,true) { wrapMode=TextureWrapMode.Clamp };
            var pixels=new Color32[size*size];
            for(int i=0;i<pixels.Length;i++)
            {
                float x=Abs(i%size-63.5f),y=Abs(i/size-63.5f);
                float spill=Clamp01(1-Sqrt(x*x+y*y)/64);
                bool pane=x<17 && y<21 && Abs(y-1.2f*x)>2;
                float light=pane ? 1 : .65f*spill*spill;
                pixels[i]=new Color(1,.62f+.38f*spill*spill,.14f+.53f*spill*spill,light);
            }
            glow.SetPixels32(pixels);
            glow.Apply(true,true);
            return glow;
        }

        static float LanternLight(float time,bool still) => still ? .79f :
            .79f+.13f*Sin(5.1f*time)+.065f*Sin(12.7f*time)+.035f*Sin(19.2f*time);

        // Logical source rectangles in Tools/satin-menu.cjs include the plate shadows.
        void Satin(Rect bounds,Rect source,bool pressed=false)
        {
            if(!satinMenu) satinMenu=Resources.Load<Texture2D>("SatinMenu");
            float density=satinMenu.width/352f;
            Sprite(bounds,satinMenu,new Rect(source.position*density,source.size*density),
                pressed ? new Color(.86f,.86f,.86f) : Color.white);
        }

        float SatinPlate(Rect hit,float u,float v,float sourceWidth=0)
        {
            bool pressed=hit.Contains(pointer) && Input.GetMouseButton(0);
            float top=hit.y+(pressed && !reduced ? 2 : 0);
            var plate=new Rect(hit.x-12,top-12,hit.width+24,hit.height+24);
            Satin(plate,new Rect(u,v,sourceWidth>0 ? sourceWidth : plate.width,plate.height),pressed);
            return top;
        }

        bool LandingButton(Rect hit,string text,bool primary)
        {
            bool hot=hit.Contains(pointer);
            float top=SatinPlate(hit,0,primary ? (trial==Trial.None ? 0 : 92) : 184,240);
            int size=primary ? 29 : hit.width<130 ? 16 : 19;
            Label(hit.x,top+(primary ? 1 : 2),hit.width,hit.height,text,size,true,
                primary ? new Color(1,.96f,.78f,.7f) : new Color(0,.04f,.08f,.75f));
            Label(hit.x,top,hit.width,hit.height,text,size,true,
                primary ? new Color32(62,45,23,255) : hot ? Gold : Cream);
            return ActionAt(hit,text);
        }

        void TitleSpeaker()
        {
            bool audible=music;
            float unit=1;
#if UNITY_WEBGL && !UNITY_EDITOR
            // Match the loader in CSS pixels even when WebGL caps render resolution.
            unit=Screen.width/(scale*Max(1,ValleyCanvasWidth()));
            audible&=!needsMusicGesture;
#endif
            var hit=new Rect(W-54*unit,10*unit,44*unit,44*unit);
            bool pressed=hit.Contains(pointer) && Input.GetMouseButton(0);
            Satin(new Rect(hit.x-12*unit,hit.y-(pressed && !reduced ? 10 : 12)*unit,68*unit,68*unit),
                new Rect(audible ? 68 : 0,256,68,68),pressed);
            if(!ActionAt(hit,audible ? "Mute music" : "Enable music")) return;
            // Unlocking an enabled but suspended context must not turn music off.
            if(audible || !music) TogglePreference(MusicKey,ref music);
#if UNITY_WEBGL && !UNITY_EDITOR
            needsMusicGesture=false;
#endif
        }

        const float PortraitFooter=168;

        // Runa's boots are 66% down the portrait painting. Leave a small gap
        // above Play on shorter screens and phones with a bottom safe inset.
        float PortraitDrop
        {
            get
            {
                float height=fullScreen.height;
                float feet=fullScreen.center.y+.16f*Max(height,fullScreen.width*1825/862);
                return Min(.10f,(H-PortraitFooter-22-feet)/height);
            }
        }

        void Landing()
        {
            // Keep the illustration below the safe top edge.
            lanternTitle??=Illustration("LanternTitle",t=>lanternTitle=t);
            float sky=fullScreen.height;
            bool portrait=Screen.height>Screen.width;
            float titleWidth=Min(W*.56f,sky*(portrait ? .26f : .38f));
            float titleTop=Max(6,fullScreen.y+sky*(portrait ? .065f+Max(0,PortraitDrop) : .035f));
            var mark=new Rect((W-titleWidth)/2,titleTop,titleWidth,titleWidth*388/640);
            var shadow=mark;
            shadow.y+=titleWidth*.009f;
            if(lanternTitle)
            {
                float alpha=SmoothStep(0,1,(daylight-LandscapeHold)/LogoFade);
                var region=new Rect(0,0,lanternTitle.width,lanternTitle.height);
                var shade=Walnut;
                shade.a=alpha;
                Sprite(shadow,lanternTitle,region,shade);
                Sprite(mark,lanternTitle,region,new Color(1,1,1,alpha));
                if(!lanternGlass) lanternGlass=LanternGlass();
                float unit=titleWidth/640;
                var light=new Rect(mark.x+483*unit,mark.y+281*unit,128*unit,128*unit);
                float flame=LanternLight(daylight,reduced);
                Sprite(light,lanternGlass,new Rect(0,0,128,128),new Color(1,flame,flame*flame,alpha*flame));
            }

            // Leave the lit windows in the middle of the painting clear.
            float centre=narrow ? W/2 : Max(166,W*.19f);
            float y=portrait ? H-PortraitFooter : narrow ? H-258 : H*.38f+80;
            TitleSpeaker();
            bool secondRow=trial!=Trial.None || saved!=null;
            float settingsY=secondRow && !portrait ? 120 : 66;
#if UNITY_WEBGL
            float top=y+settingsY+54;
            string caption=(trial!=Trial.None ? "Resets on exit" : "Saved in this browser")+"   ·   "+VersionLabel;
#else
            float top=y+settingsY+(portrait ? 54 : 96);
            string caption=VersionLabel;
#endif
            Label(centre-166,top+2,332,48,caption,15,true,new Color(0,.035f,.055f,.85f));
            Label(centre-166,top,332,48,caption,15,true,Cream);

            // The first daylight view has no invisible menu hit targets.
            if(daylight<=ButtonsAt) return;
            BeginArrival(titleArt);
            titleArt.style.opacity=Mathf.SmoothStep(0,1,(daylight-ButtonsAt)/ButtonFade);
            bool Entry(float dy,string text,bool primary=false) =>
                LandingButton(new Rect(centre-108,y+dy-(primary?20:0),216,primary?68:48),text,primary);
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
            // Keep the portrait footer in the safe area even with a save and Quit.
            int columns=secondRow ? 2 : 1;
#if !UNITY_WEBGL
            columns++;
#endif
            bool Secondary(int column,float dy,string text)
            {
                if(!portrait || columns==1) return Entry(dy,text);
                float width=columns==2 ? 150 : 110;
                float x=centre+(column-(columns-1)*.5f)*(width+14)-width/2;
                return LandingButton(new Rect(x,y+66,width,48),text,false);
            }
            if(secondRow && Secondary(0,66,trial!=Trial.None ? "Regular game" : "New valley"))
            {
                if(trial!=Trial.None) trial=Trial.None;
                else ConfirmFrom(Panel.StartOver);
                return;
            }
            if(Secondary(secondRow ? 1 : 0,settingsY,"Settings")) Settings();
#if !UNITY_WEBGL
            if(Secondary(columns-1,settingsY+54,"Quit")) ConfirmFrom(Panel.Quit);
#endif
        }

        void Dialog()
        {
            if(panel==Panel.Construct && town.HallReady) { ConstructionTray(); return; }
            if(panel==Panel.HillPass && hillCloseup) { HillCard(); return; }
            Box(fullScreen,new Color(.02f,.08f,.055f,.57f),0);
            if(panel==Panel.HillPass) { HillCard(); return; }
            if(panel==Panel.FreeTime) { FreeTimePanel(); return; }
            if(panel==Panel.MeadowMap) { MeadowMap(); return; }
            if(panel==Panel.Friends) { NeighbourBook(); return; }
            if(panel==Panel.Lantern)
            {
                if(innPage==InnPage.Journal) BeginArrival(panelArt);
                InnPanel();
                return;
            }
            if(panel==Panel.PersonalMeals) { TrailCard((W-370)/2); return; }
            if(panel==Panel.Knowledge) { KnowledgeMap(); return; }
            if(panel==Panel.Smoking) { SmokingPanel(); return; }
            if(panel==Panel.Landmark) { LandmarkCard(); return; }
            if(panel==Panel.Post) { TradingPost(); return; }
            if(panel==Panel.Rumour) { RumourCard(); return; }
            if(panel==Panel.Chest) { BeginArrival(panelArt); PersonalChest(); return; }
            if(panel==Panel.Roadmap) { ReadRoadmap(); return; }
            if(panel==Panel.Pack) { Backpack(); return; }
            float width=narrow ? 330 : 612;
            const float height=492;
            float x=(W-width)/2,y=(H-height)/2;
            PanelSurface(new Rect(x,y,width,height));
            string title=panel switch {
                Panel.Hints=>"First neighbour",Panel.Food=>"Food options",Panel.StaveHall=>"Great Stave Hall",Panel.Square=>"Village square",Panel.Trades=>"Personal mastery",Panel.Construct=>"Build",Panel.Power=>"Power grid",
                Panel.Overview=>"Village overview",Panel.Trends=>"Resource trends",Panel.Projects=>"Projects",Panel.Supplies=>"Supply routes",Panel.Bread=>"Bread report",Panel.Chain=>"Bread chain",Panel.Daily=>$"Day {town.Day} · {town.CurrentSeason}",
                Panel.Forge=>"Craft",Panel.Mine=>"Quarry mine",
                _=>panel.ToString()
            };
            PanelEmblem(x+6,y+5);
            Label(x+48,y,width-96,52,title,narrow?22:27,true,Gold);
            if(Button(x+width-46,y+4,44,"×",false,true,24)) { Back(); return; }
            Rule(x+6,y+52,width-12);
            x+=5; width-=10; y+=58;
            switch(panel)
            {
                case Panel.Trades: Trades(x,y,width); break;
                case Panel.Hints: FirstNeighbour(x,y,width); break;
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
                case Panel.Gathering: GatheringChoices(x,y,width); break;
                case Panel.Requests: HelpNeighbour(x,y,width); break;
                case Panel.Restorations: RestorationOrders(x,y,width); break;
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
                    if(panel==Panel.People) PeopleRows(x,y,width);
                    else BuildingRows(x,y,width);
                    break;
            }
        }

        void PanelEmblem(float x,float y)
        {
            MarkArt? action=panel switch {
                Panel.Power=>MarkArt.Power, Panel.Forge=>MarkArt.Anvil,
                Panel.Square or Panel.Gathering=>MarkArt.Bell,
                Panel.Restorations=>MarkArt.Bridge,
                Panel.Food or Panel.Bread or Panel.Chain or Panel.Suppers=>MarkArt.Wheat,
                Panel.Tutorials or Panel.Daily=>MarkArt.Journal,
                _=>null
            };
            if(action.HasValue) { ActionIcon(x,y,42,action.Value); return; }
            int tile=panel switch {
                Panel.Construct=>VillageTile(MapCommand.Build),
                Panel.People or Panel.Hints or Panel.Families or Panel.Growth or Panel.Mayor=>VillageTile(MapCommand.People),
                Panel.Overview or Panel.Trends or Panel.Requests=>VillageTile(MapCommand.Overview),
                Panel.Buildings or Panel.StaveHall=>VillageTile(MapCommand.More),
                Panel.Projects=>0, Panel.Mine=>15, Panel.Trades=>14,
                Panel.Supplies or Panel.Goods=>12,
                _=>7
            };
            Emblem(x+2,y+2,38,tile);
        }

        void GatheringChoices(float x,float y,float width)
        {
            Label(x,y+2,width,35,"Ten neighbours",22,true,Gold);
            Label(x+4,y+41,width-8,63,town.Direction!=Pathway.None ? "The village chose "+town.Direction+"." :
                "Choose once, now or later. Gifts arrive today and every third day after.",16,true,Cream);
            string Benefit(Pathway path) => path switch {
                Pathway.Trade=>"3 village coins", Pathway.Farming=>"2 mixed seeds",
                Pathway.Craft=>"1 furniture set", _=>"3 extra tiles of sight for Runa"
            };
            for(int i=1;i<=4;i++)
            {
                var path=(Pathway)i;
                string label=path+" · "+Benefit(path);
                if(Button(x,y+109+(i-1)*60,width,label,town.Direction==path,town.Direction==Pathway.None,15) &&
                    town.ChooseDirection(path)) Save();
            }
            if(!town.Gathering)
            {
                Label(x,y+370,width,49,$"First gathering · Day {town.GatheringDay}",17,true,Gold);
                return;
            }
            if(Button(x,y+367,width,Personal ? "Walk to the square" : "Watch the gathering",true,
                !Personal || town.CanArrangePack,17))
            {
                Map();
                if(Personal)
                {
                    framingResident=true;
                    Notice(town.MoveTo(town.SquareX,town.SquareZ+1));
                }
                else
                {
                    world.Focus(town.SquareX,town.SquareZ);
                    zoom=world.Size=narrow ? 4.7f : 3.2f;
                }
            }
        }

        void HelpNeighbour(float x,float y,float width)
        {
            var favour=town.Request;
            if(favour==Favour.None) { Open(Panel.Mayor); return; }
            bool roof=favour==Favour.Roof;
            StoryFace(x+(width-68)/2,y+6,68,roof ? "Nils" : "Signe");
            Label(x,y+77,width,30,roof ? "Nils · The leaking seed store" : "Signe · A traveller’s fall",18,true,Gold);
            if(town.Reply!=Answer.Waiting)
            {
                string reply=town.Reply==Answer.Declined ? "I understand. I’ll ask at the Lantern." :
                    roof ? town.Reply==Answer.First ? "That board fits! The sacks are dry." : "I traded the seed for turf. The roof holds!" :
                    town.Reply==Answer.First ? "The swelling is down. She’s walking again." : "Hot broth helped. She’s resting upstairs.";
                Label(x+8,y+108,width-16,88,reply,17,true,Cream);
                if(town.Reply!=Answer.Declined)
                    Label(x,y+200,width,46,roof ? "+3 mixed seeds" : "+4 village coins",18,true,Gold);
                if(Button(x,y+320,width,"Back to mayor")) Back();
                return;
            }
            Label(x+6,y+110,width-12,80,roof ? "Rain came through the roof. Can you spare a board or seed to trade for turf?" :
                "She slipped by the post. Can you send medicine or a root for broth?",17,true,Cream);
            Label(x,y+191,width,36,roof ? "By day 5 · Earn 3 mixed seeds" : "By day 10 · Earn 4 village coins",16,true,Gold);
            void Offer(int row,Answer choice,string label)
            {
                if(Button(x,y+236+row*59,width,label,false,town.CanHelp(favour,choice),16) &&
                    town.Respond(favour,choice)) Save();
            }
            Offer(0,Answer.First,roof ? $"Give 1 board · {town.SparePlanks} spare" : $"Give 1 remedy · {town.Remedies} stored");
            Offer(1,Answer.Second,roof ? $"Give 1 fir seed · {town.FirSeeds} stored" :
                town.Roots>0 && !town.CanHelp(favour,Answer.Second) ? "Roots needed for supper" : $"Give 1 root · {town.Roots} stored");
            Offer(2,Answer.Declined,"Decline");
        }

        // The panel pauses the simulation. Only search for a yard on entry or a planning change.
        string mayorPriority;
        void ReadMayorPriority()
        {
            var order=town.NextOrder();
            mayorPriority=order.Detail.Replace("FamilyCottage","Family cottage")
                .Replace("HaulingPost","Hauling post");
        }

        void MayorProfile(float x,float y,float width)
        {
            int leader=town.Steward;
            string name=leader<0 ? "You" : town.Workers[leader].Name;
            bool appointed=leader>=0;
            float portrait=x+width/2-46;
            Outline(new Rect(portrait-4,y,100,100),Ink,Brass,50,2);
            Portrait(appointed ? leader : town.Player,portrait,y+4,92);
            Label(x,y+100,width,28,appointed ? name : "You’re in charge",22,true,Gold);
            Label(x+5,y+129,width-10,46,mayorPriority,16);
            if(appointed)
            {
                var toggle=new Rect(x+3,y+180,width-6,52);
                ActionPlate(toggle,toggle.Contains(pointer),quiet:true);
                Label(x+5,y+182,width-104,44,town.Temporary ? "Planning paused" : "Automatic planning",17,true,Cream);
                PlanningSwitch(x+width-98,y+185,town.Planning);
                if(ActionAt(toggle,town.Temporary ? "Resume planning" : "Pause planning"))
                {
                    if(town.Temporary) town.SetPlanning(true);
                    else town.PausePlanning();
                    ReadMayorPriority();
                    return;
                }
            }
            else if(Button(x+3,y+180,width-6,"Appoint mayor",true,h:52))
            {
                if(!town.SetPlanning(true)) Notice("No villager is available right now.");
                ReadMayorPriority();
                return;
            }

            bool requests=town.Request!=Favour.None, repairs=town.OldWorks!=Restoration.None;
            bool feast=town.GatheringDay>0;
            float half=width/2-4;
            if(Button(x+3,y+238,feast ? half : width-6,"Free time",size:16))
            { Open(Panel.FreeTime); return; }
            if(feast && Button(x+width-half-3,y+238,half,"Gathering",town.Direction==Pathway.None,size:16))
            { Open(Panel.Gathering); return; }
            if(repairs && Button(x+3,y+287,requests ? half : width-6,"Restorations",size:16))
            { Open(Panel.Restorations); return; }
            if(requests && Button(repairs ? x+width-half-3 : x+3,y+287,repairs ? half : width-6,"Requests",town.Reply==Answer.Waiting,size:16))
            { Open(Panel.Requests); return; }

            if(!repairs && !requests)
                Label(x,y+286,width,44,$"Social · {Duration(town.SocialTime)}     Fun · {Duration(town.FunTime)}",15,true,Gold);
            Rule(x+6,y+340,width-12);
            Label(x,y+343,width,26,appointed ? "Dismissal ends "+name+"’s appointment." : "Prefer to choose the mayor yourself?",14);
            if(Button(x+3,y+374,appointed ? half : width-6,appointed ? "Change mayor" : "Choose a villager",size:16))
            {
                RequestVillage(()=>{ Deselect(); Open(Panel.People); });
                return;
            }
            if(appointed && Button(x+width-half-3,y+374,half,"Dismiss mayor",size:16,destructive:true))
            {
                town.SetPlanning(false);
                ReadMayorPriority();
            }
        }

        // The panel pauses time. Search for clear fields and routes once on entry.
        (Restoration Pick,string Mill,string Field,string Crossing) restorationAdvice;

        void RestorationOrders(float x,float y,float width)
        {
            var pick=restorationAdvice.Pick;
            string tip=pick switch {
                Restoration.Mill=>"The river can turn our saw again.",
                Restoration.Field=>"We could use grain for winter.",
                Restoration.Crossing=>"Let’s get across the river.",
                _=>"Let’s check our supplies and crew."
            };
            Portrait(0,x+4,y,52);
            Label(x+60,y,width-64,52,"Marta · "+tip,16,true,Gold);
            Label(x,y+52,width,32,$"{town.Available(Good.Plank)} planks · {town.Available(Good.Stone)} stone in stock",15);
            bool Row(int row,Restoration work,string issue,string title,string benefit)
            {
                float top=y+87+row*101;
                Rule(x,top,width);
                Label(x,top+3,width,36,issue ?? benefit,15,true,work==pick ? Gold : Cream);
                if(!Button(x,top+41,width,title,work==pick,issue==null,16,48)) return false;
                if(!town.RestoreWorks(work)) return false;
                Map();
                if(Save()) Notice("Restoration underway");
                return true;
            }
            if(Row(0,Restoration.Mill,restorationAdvice.Mill,"Restore mill · 2 planks, 1 stone","Saw logs into planks by the river")) return;
            if(Row(1,Restoration.Field,restorationAdvice.Field,"Reclaim field · 1 stone","Grow grain for the bakery")) return;
            if(Row(2,Restoration.Crossing,restorationAdvice.Crossing,"Repair bridge · 1 stone","Open a path across the river")) return;
            Label(x,y+390,width,34,"Each site has one board to reuse.",15);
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
                float span=width/3,left=x+span*column;
                Box(new Rect(left+2,y+216,span-4,75),Pine,9);
                ItemPicture(new PackSlot { Tool=gear,Count=1 },left+span/2-16,y+216,32);
                Label(left,y+247,span,24,label+" "+n+"/"+Worker.Trained,14,true,Gold);
                for(int i=0;i<Worker.Trained;i++)
                    Box(new Rect(left+9+i*(span-16)/Worker.Trained,y+276,(span-16)/Worker.Trained-3,6),i<n ? Gold : Ink,3);
            }
            Skill(0,Gear.Hammer,"Building");
            Skill(1,Gear.Axe,"Felling");
            Skill(2,Gear.Pickaxe,"Mining");
            Label(x,y+291,width,30,"3 jobs with a tool · About 10% faster",15);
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
#if UNITY_WEBGL && !UNITY_EDITOR
            if(key==MusicKey) ValleyRememberMusic(value ? 1 : 0);
#endif
            PlayerPrefs.Save();
        }

        void WorkshopPicture(Kind kind,Rect dest,Site building=null,bool locked=false)
        {
            var model=world.BuildPortrait(kind,building?.X ?? 0,building?.Z ?? 0);
            Picture(dest,locked ? world.LockedPicture(model) : model);
        }

        void WorkshopMenu(float x,float y,float width)
        {
            if(!town.HallReady)
            {
                var camp=town.Sites[0];
                Picture(new Rect(x+width/2-78,y+12,156,156),world.BuildPortrait(Kind.Hall));
                Label(x,y+176,width,40,"Village hall",24,true,Gold);
                Label(x,y+224,width,78,"Raise the hall at camp first.\nKeep 4 planks and 1 stone for the\nwoodcutter and sawmill.",17);
                if(Button(x,y+376,width,"Road",size:17)) { RoadMode(); return; }
                if(Button(x,y+325,width,camp.Suspended ? "Build at camp · 1 plank" : "View construction",true))
                {
                    if(camp.Suspended) town.FoundHall();
                    Centre();
                }
                return;
            }
        }

        const float PersonStride=72;
        float peopleOffset;

        Rect PersonRow(int index) => new Rect(0,index*PersonStride-peopleOffset,
            listArea.width-(listLimit>0 ? 20 : 0),PersonStride-4);

        void PeopleInput(ListGesture gesture)
        {
            if(!ScrollInput(listArea,listLimit,ref peopleOffset,gesture)) return;
            Vector2 point=gesture.mousePosition-listArea.position;
            int index=FloorToInt((point.y+peopleOffset)/PersonStride);
            if(index<0 || index>=town.Workers.Count) return;
            var row=PersonRow(index);
            if(row.Contains(point) && row.Contains(scrollStart-listArea.position)) SelectWorker(index);
        }

        static MarkArt ActivityArt(Work task) => task switch {
            Work.Chop=>MarkArt.Axe,
            Work.Replant or Work.Sow or Work.Forage or Work.Garden or Work.WildBerries=>MarkArt.Seed,
            Work.Till or Work.TendField or Work.Harvest or Work.CarrySheaf=>MarkArt.Wheat,
            Work.Fishing=>MarkArt.Fish,
            Work.FetchLog or Work.HaulLog=>MarkArt.Logs,
            Work.Explore or Work.Back or Work.Homeward=>MarkArt.Pack,
            Work.Bridge=>MarkArt.Bridge,
            Work.Studying=>MarkArt.Journal,
            Work.Square or Work.Recreation or Work.Visit=>MarkArt.Bell,
            Work.Bonfire or Work.FetchFood or Work.DeliverFood=>MarkArt.Cook,
            Work.Sleeping or Work.Rest or Work.StrollHome=>MarkArt.Home,
            _=>MarkArt.Work
        };

        void PeopleRows(float x,float y,float width)
        {
            var area=new Rect(x+4,y+4,width-8,PersonStride*5);
            float limit=Max(0,town.Workers.Count*PersonStride-area.height);
            peopleOffset=Clamp(peopleOffset,0,limit);
            ScrollBar(area,limit,peopleOffset);
            BeginList(area,limit);
            var prior=alignment;
            alignment=TextAnchor.MiddleLeft;
            for(int i=0;i<town.Workers.Count;i++)
            {
                var row=PersonRow(i);
                if(row.yMax<=0 || row.y>=area.height) continue;
                var worker=town.Workers[i];
                ActionPlate(row,!Input.touchSupported && row.Contains(pointer-area.position),quiet:true);
                Portrait(i,7,row.y+6,54);
                string badge=i==town.Steward ? " · Mayor" : i==town.Player ? " · You" : "";
                Label(69,row.y+3,row.width-117,27,worker.Name+badge,20,true,Gold);
                Label(69,row.y+27,row.width-115,36,worker.Status,14);
                float iconX=row.width-42,iconY=row.y+15;
                if(worker.Cargo!=Good.None)
                    ItemPicture(new PackSlot {Good=worker.Cargo,Count=1},iconX,iconY,36);
                else if(worker.Task is Work.Out or Work.Processing && (uint)worker.SiteIndex<town.Sites.Count)
                    WorkshopPicture(town.Sites[worker.SiteIndex].Kind,new Rect(iconX,iconY,36,36));
                else if(worker.Task!=Work.Idle) ActionIcon(iconX,iconY,36,ActivityArt(worker.Task));
                else if(worker.Gear!=Gear.None) ItemPicture(worker.Slots[worker.Equipped],iconX,iconY,36);
            }
            alignment=prior;
            EndList();
            string count=town.Adults==1 ? "1 villager" : town.Adults+" villagers";
            if(town.Adventurer>=0) count+=" + "+town.Workers[town.Adventurer].Name;
            Label(x,y+378,width/2,44,count,15,true,Gold);
            if(Button(x+width/2,y+378,width/2-4,"Free time",size:16)) Open(Panel.FreeTime);
        }

        void BuildingRows(float x,float y,float width)
        {
            int count=town.Sites.Count;
            const int perPage=8;
            float stride=count>perPage?47:53;
            for(int i=page*perPage;i<Min((page+1)*perPage,count);i++)
            {
                var row=new Rect(x,y+i%perPage*stride,width,stride-3);
                bool hot=!Input.touchSupported && row.Contains(pointer);
                Inset(row,hot?Moss:Walnut);
                var building=town.Sites[i];
                WorkshopPicture(building.Kind,new Rect(x+5,row.y+2,row.height-5,row.height-5),building);
                string name=SiteName(building);
                string status=building.Status;
                float split=narrow?188:218;
                Label(x+49,row.y,split-49,row.height,name,narrow?15:19,true,Gold);
                Box(new Rect(x+split,row.y+9,1,row.height-19),Brass,0);
                Label(x+split+2,row.y,width-split-5,row.height,status,narrow?14:17);
                if(ActionAt(row,name))
                {
                    SelectSite(i,true);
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
