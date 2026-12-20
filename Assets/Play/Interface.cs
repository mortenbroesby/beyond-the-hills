using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        static readonly Color Pine=new Color32(23,61,49,255), Cream=new Color32(255,246,218,255),
            Moss=new Color32(57,99,74,255), Gold=new Color32(244,197,107,255);
        Texture2D fjord,harvest,nordic,workshops,riverside;
        Texture2D[] folk;
        float scale,W,H;
        bool narrow => W<730;
        bool orders;
        readonly List<Rect> zones=new List<Rect>();
        GUIStyle font;
        void LoadArt()
        {
            LoadCarving();
            folk=new[]{Resources.Load<Texture2D>("VillagersA"),Resources.Load<Texture2D>("VillagersB")};
            fjord=Resources.Load<Texture2D>("Fjord");
            harvest=Resources.Load<Texture2D>("Harvest");
            nordic=Resources.Load<Texture2D>("Nordic");
            riverside=Resources.Load<Texture2D>("Riverside");
            workshops=Resources.Load<Texture2D>("Workshops");
        }

        static void Sprite(Rect r,Texture2D sheet,Rect region)
        {
            GUI.DrawTextureWithTexCoords(r,sheet,new Rect(region.x/sheet.width,1-region.yMax/sheet.height,
                region.width/sheet.width,region.height/sheet.height));
        }
        void Portrait(int index,float x,float y,float size)
        {
            index=town.Workers[index].Face;
            Rect region=ValleyWorld.PortraitRegion(index);
            Sprite(new Rect(x,y,size,size),folk[index/4],region);
        }
        void Icon(float x,float y,float size,int tile) =>
            Sprite(new Rect(x,y,size,size),harvest,ValleyWorld.HarvestCell(tile));

        bool Tab(float x,float y,float width,string name,bool selected=false)
        {
            var r=new Rect(x,y,width,44);
            bool highlight=selected || r.Contains(Event.current.mousePosition);
            if(highlight) Inset(new Rect(x,y+3,width,38),selected?Gold:Moss);
            Label(x,y,width,44,name,narrow?15:17,true,selected ? Pine : Cream);
            return GUI.Button(r,GUIContent.none,GUIStyle.none);
        }
        Vector2 hudOrigin=Vector2.zero;
        Rect fullScreen;
#if UNITY_WEBGL && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")]
        static extern float ValleyInset(int side);
#endif

        // Keep the camera edge to edge. Only controls use the inset rectangle.
        void LayoutHud()
        {
            float width=Screen.width,height=Screen.height;
#if UNITY_WEBGL && !UNITY_EDITOR
            hudOrigin=new Vector2(width*ValleyInset(0),height*ValleyInset(1));
            width-=hudOrigin.x+width*ValleyInset(2);
            height-=hudOrigin.y+height*ValleyInset(3);
#endif
            scale=Min(width/390f,height/560f);
            W=width/scale; H=height/scale;
            fullScreen=new Rect(-hudOrigin/scale,new Vector2(Screen.width,Screen.height)/scale);
            GUI.matrix=Matrix4x4.TRS(hudOrigin,Quaternion.identity,new Vector3(scale,scale,1));
        }

        Vector2 HudPoint(Vector2 pixel) => (new Vector2(pixel.x,Screen.height-pixel.y)-hudOrigin)/scale;

        bool OverInterface(Vector2 p)
        {
            p=HudPoint(p);
            foreach(var r in zones) if(r.Contains(p)) return true;
            return false;
        }
        void Box(Rect r,Color color,float radius=10) =>
            GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,color,0,radius);
        void Card(float x,float y,float w,float h)
        {
            Rect r=new Rect(x,y,w,h);
            if(Event.current.type==EventType.Repaint) zones.Add(r);
            Box(new Rect(x,y+3,w,h),new Color(.06f,.025f,.01f,.55f),5);
            FramePanel(r);
        }
        void Label(float x,float y,float w,float h,string s,int size=18,bool bold=false,Color? c=null)
        {
            font.fontSize=size;
            font.normal.textColor=c??Cream;
            font.font=lettering;
            GUI.Label(new Rect(x,y,w,h),s,font);
        }
        bool Button(float x,float y,float w,string s,bool active=false,bool enabled=true,int size=18,float h=44)
        {
            var r=new Rect(x,y,w,h);
            bool hot=enabled && r.Contains(Event.current.mousePosition);
            Inset(r,!enabled?Walnut:active?Gold:hot?Moss:Pine);
            Label(x,y,w,h,s,size,true,!enabled ? Brass : active ? Ink : Cream);
            return enabled && GUI.Button(r,GUIContent.none,GUIStyle.none);
        }
        void OnGUI()
        {
            if(Event.current.type==EventType.Layout) return;
            // A pinch that started on a button must not click it on finger-up.
            if(pinching && Event.current.isMouse) { GUIUtility.hotControl=0; return; }
            if(Event.current.type==EventType.Repaint) zones.Clear();
            if(font==null) font=new GUIStyle(GUI.skin.label){ alignment=TextAnchor.MiddleCenter,wordWrap=true,padding=new RectOffset() };
            LayoutHud();
            if(!playing)
            {
                GUI.DrawTexture(fullScreen,fjord,ScaleMode.ScaleAndCrop);
                if(panel==Panel.Title) Landing();
            }
            else
            {
                if(panel==Panel.Map) Hud();
            }
            if(panel!=Panel.Map && panel!=Panel.Title) Dialog();
            if(ShowingNotice && (panel==Panel.Map || panel==Panel.Settings))
            {
                font.font=lettering;
                font.fontSize=16;
                var text=new GUIContent(toast);
                float width=Min(W-24,Min(520,Max(192,font.CalcSize(text).x+38)));
                float height=Max(44,font.CalcHeight(text,width-32)+18);
                float y=panel==Panel.Map && !orders && !paused ? 10 : 72;
                float x=(W-width)/2;
                FramePanel(new Rect(x,y,width,height));
                Label(x+16,y,width-32,height,toast,16,true,Cream);
            }

        }

        bool ShowingNotice => Time.unscaledTime<toastUntil && toast.Length>0;
        static readonly string[] Jobs={"Village stores","Cut logs","Saw logs into planks","Gather stone","Grow grain","Mill grain into flour","Bake flour into bread"};
        void Hud()
        {
            if(debug) Label(12,120,360,40,$"{1/Max(.001f,Time.unscaledDeltaTime):0} fps    {age:0}s    {town.Sites.Count} sites    {world.Size:0.0} zoom",17,true,Cream);
            if(orders || paused)
            {
                Card(8,8,190,52);
                if(Button(12,12,182,$"Day {town.Day} · {town.Phase}",size:16)) { Open(Panel.Daily); return; }
                Card(W-159,8,151,52);
                Box(new Rect(W-107,23,1,22),Brass,0);
                Box(new Rect(W-65,23,1,22),Brass,0);
                if(GUI.Button(new Rect(W-151,12,45,44),GUIContent.none,GUIStyle.none)) paused=!paused;
                if(paused) Label(W-151,12,45,44,"Play",15,true,Gold);
                else for(int i=0;i<2;i++) Box(new Rect(W-135+i*9,25,5,17),Cream,1);
                if(Tab(W-106,12,40,speed+"x")) speed=speed==1 ? 3 : speed==3 ? 6 : 1;
                Emblem(W-56,20,28,14);
                if(GUI.Button(new Rect(W-66,12,54,44),GUIContent.none,GUIStyle.none)) Settings();
            }

            float x=W/2-185,y=H-65;
            if(tool==Tool.Decorate) { GardenBar(); return; }
            if(tool!=Tool.Inspect)
            {
                bool place=tool==Tool.Place;
                bool ok=target.HasValue && (!place || town.CanPlace(blueprint,target.Value.x,target.Value.y));
                Card(x,y-41,370,97);
                Emblem(x+14,y-34,32,place ? 0 : 1);
                string hint=place ? blueprint+(ok?"   ·   Site selected":"   ·   Choose open land") :
                    !roadStart.HasValue?"Choose where the road starts":"Choose where the road ends";
                Label(x+50,y-35,300,35,hint,17,true,Gold);
                if(Button(x+6,y+4,209,place?"Build here":"Lay road",true,ok)) ConfirmTool();
                if(Button(x+221,y+4,143,"Cancel")) Map();
                return;
            }
            if(site>=0 || follow>=0) { Inspector(); return; }
            if(orders) { Orders(); return; }
            if(Personal && !paused && !ShowingNotice && town.Guidance) ValleyLesson();
            bool tending=Personal && gardenTool!=PlotKind.Walk;
            if(CanTurnMap)
            {
                float row=H-(tending ? 175 : 77);
                TurnKey(W-200,row,-1);
                TurnKey(W-142,row,1);
            }
            if(Badge(W-76,H-(tending?178:80))) orders=true;
            if(tending) GardenBar();
            else if(WalkingMode) { WalkControls(); HarvestShortcuts(); }
        }

        void TurnKey(float x,float y,int direction)
        {
            // Share the badge row, below both lessons and away from the stick.
            var hit=new Rect(x,y,56,56);
            if(Event.current.type==EventType.Repaint)
            {
                zones.Add(hit);
                var c=hit.center;
                var fill=!Input.touchSupported && hit.Contains(Event.current.mousePosition) ? Moss : Pine;
                Box(new Rect(c.x-24,c.y-24,48,48),Ink,24);
                Box(new Rect(c.x-22,c.y-22,44,44),Brass,22);
                Box(new Rect(c.x-20,c.y-20,40,40),fill,20);
                // Draw a mirrored quarter-turn arrow without relying on font glyphs.
                Box(new Rect(c.x-12,c.y-12,24,24),Cream,12);
                Box(new Rect(c.x-9,c.y-9,18,18),fill,9);
                Box(new Rect(direction>0 ? c.x : c.x-13,c.y-13,13,16),fill,0);
                for(int i=0;i<5;i++)
                    Box(new Rect(c.x+direction*i-1,c.y-16+i,2,11-2*i),Cream,0);
            }
            if(GUI.Button(hit,GUIContent.none,GUIStyle.none)) TurnView(direction);
        }

        void WalkControls()
        {
            void Disc(Vector2 p,float radius,Color colour) =>
                Box(new Rect(p.x-radius,p.y-radius,2*radius,2*radius),colour,radius);
            if(!Input.touchSupported) return;
            var c=StickCentre;
            var knob=steering?c+thumb:c;
            Disc(c,57,new Color(.1f,.06f,.025f,.52f));
            Disc(c,54,new Color(.88f,.69f,.37f,.55f));
            Disc(c,52,new Color(.12f,.16f,.1f,.65f));
            Disc(knob,24,Ink); Disc(knob,22,Gold); Disc(knob,20,Pine);
            Emblem(knob.x-16,knob.y-16,32,4);
        }

        // Use the same carved mark at both font scales, independent of symbol coverage.
        void Mark(Vector2 centre,bool plus,bool cross=false)
        {
            if(cross)
            {
                Label(centre.x-15,centre.y-16,30,30,"×",24,true);
                return;
            }
            Box(new Rect(centre.x-9,centre.y-1.5f,18,3),Cream,1);
            if(plus) Box(new Rect(centre.x-1.5f,centre.y-9,3,18),Cream,1);
        }

        bool Dismiss(Rect hit)
        {
            var c=hit.center;
            bool hover=hit.Contains(Event.current.mousePosition) && !Input.touchSupported;
            Box(new Rect(c.x-17,c.y-17,34,34),Brass,17);
            Box(new Rect(c.x-15,c.y-15,30,30),hover?Moss:Pine,15);
            Mark(c,true,true);
            return GUI.Button(hit,GUIContent.none,GUIStyle.none);
        }

        bool ZoomKey(float x,float y,bool plus)
        {
            var hit=new Rect(x,y,60,44);
            Inset(new Rect(x+3,y+3,54,38),hit.Contains(Event.current.mousePosition)?Moss:Pine);
            Mark(hit.center,plus);
            return GUI.Button(hit,GUIContent.none,GUIStyle.none);
        }

        void Orders()
        {
            float width=narrow ? 328 : 526;
            float left=(W-width)/2,x=left+width-328,y=H-225-(Personal?70:50);
            StonePanel(new Rect(left,y,width,Personal?258:238));
            if(narrow)
            {
                if(Personal) Portrait(town.Controlled,x+14,y,46);
                else Emblem(x+14,y+3,39,7);
            }
            else
            {
                float middle=(left+x)/2;
                float span=x-left-16;
                Box(new Rect(x-6,y+14,1,158),Brass,0);
                if(Personal) Portrait(town.Controlled,middle-40,y,80);
                else Sprite(new Rect(middle-39,y+1,78,78),workshops,new Rect(2,2,508,508));
                Label(middle-span/2,y+78,span,24,Personal ? town.Workers[town.Controlled].Name : "Village hall",19,true,Gold);
                string detail=Personal ? town.Workers[town.Controlled].Status : town.Workers.Count+" villagers";
                Label(middle-span/2,y+101,span,31,detail,15);
                if(ZoomKey(middle-60,y+132,false)) Magnify(.8f);
                if(ZoomKey(middle,y+132,true)) Magnify(1.25f);
            }
            string leader=town.Steward<0 ? "You govern" : town.Temporary ? "You govern for now" :
                town.Workers[town.Steward].Name+" governs";
            if(Button(x+58,y,209,leader+"  ›",size:16)) Open(Panel.Council);
            if(Dismiss(new Rect(x+270,y,44,44))) { orders=false; return; }
            y+=44;
            if(Personal)
            {
                for(int i=0;i<6;i++)
                {
                    if(Command(x+i%4*82,y+i/4*70,GardenIcons[i],GardenTools[i],(int)gardenTool==i))
                    {
                        Choose((PlotKind)i);
                        return;
                    }
                }
                if(Command(x+164,y+70,5,"Plant fir")) Choose(PlotKind.Sapling);
                if(Command(x+246,y+70,6,"Fell fir")) Choose(PlotKind.Fell);
                if(Command(x,y+140,12,"Gather")) Choose(PlotKind.Gather);
                if(Command(x+82,y+140,13,"Pack")) Open(Panel.Pack);
                if(Command(x+164,y+140,2,"Find me"))
                {
                    var w=town.Workers[town.Controlled];
                    world.Focus(w.X+.55f,w.Z-.55f);
                    zoom=PersonalZoom;
                    Choose(PlotKind.Walk);
                }
                if(Command(x+246,y+140,7,"Village")) RequestVillage();
                return;
            }
            if(Button(x+4,y+140,320,"Play as "+town.Workers[town.Player].Name,true)) { follow=town.Player; PlayAs(); return; }
            if(Command(x,y,0,"Build")) Open(Panel.Construct);
            if(Command(x+82,y,1,"Road")) RoadMode();
            if(Command(x+164,y,2,"People")) Open(Panel.People);
            if(Command(x+246,y,13,"Buildings")) Open(Panel.Buildings);
            if(Command(x,y+70,12,"Goods")) Open(Panel.Goods);
            if(Command(x+82,y+70,8,"Decorate")) DecorateMode();
            if(Command(x+164,y+70,7,"Home")) { orders=false; Centre(); }
            if(Command(x+246,y+70,14,"Settings")) Settings();
        }

        void Inspector()
        {
            float x=W/2-158,y=H-286;
            if(!narrow && (atKeeper || (site>0 && town.Sites[site].Kind==Kind.Farm && town.Sites[site].Complete)))
                x=24;
            StonePanel(new Rect(x-6,y-3,328,256));
            if(Dismiss(new Rect(x+264,y+2,50,44))) { Deselect(); return; }

            void Heading(string name,string status)
            {
                var old=font.alignment;
                font.alignment=TextAnchor.MiddleLeft;
                Label(x+87,y+7,176,35,name,22,true,Gold);
                Label(x+87,y+40,214,44,status,16);
                font.alignment=old;
                Box(new Rect(x+5,y+89,306,1),Brass,0);
            }

            void Detail(int icon,string text)
            {
                Icon(x+22,y+96,42,icon);
                Label(x+71,y+94,235,46,text,17,true);
            }

            if(follow>=0)
            {
                Worker worker=town.Workers[follow];
                Portrait(follow,x+1,y+5,79);
                Heading(worker.Name+(follow==town.Player?" · You":follow==town.Steward?" · Steward":""),worker.Status);
                if(worker.Cargo==Good.None) Label(x,y+94,316,46,$"{town.Happiness(worker)}% happy · {town.Mood(worker)}\n"+
                    (worker.Warnings>0 ? $"Warnings {worker.Warnings}/{Town.WarningLimit}" : town.Happiness(worker)==100 ? "15% less village work time" : "Needs a bed and supper"),16,true);
                else Detail((int)worker.Cargo-1,"Carrying "+worker.Cargo.ToString().ToLowerInvariant());
                if(Button(x,y+150,316,"Play as "+worker.Name,true)) { PlayAs(); return; }
                bool steward=town.Steward==follow;
                if(Button(x,y+200,201,steward?"Take over":"Appoint steward",size:17))
                {
                    if(steward) { Open(Panel.Council); return; }
                    town.Appoint(follow);
                    Notice(worker.Name+" will build from timber to bread. Open commands to take over.");
                }
                if(Button(x+206,y+200,110,"Next")) SelectWorker((follow+1)%town.Workers.Count);
                return;
            }

            var s=town.Sites[site];
            int id=(int)s.Kind;
            if(site==0)
            {
                if(atKeeper) { KeeperPanel(x,y); return; }
                Sprite(new Rect(x+3,y+6,76,76),workshops,new Rect(2,2,508,508));
                Heading("Village hall",town.Workers.Count+" villagers");
                if(town.KeeperAwake)
                {
                    if(Button(x,y+95,316,"Visit the river keeper")) MeetKeeper();
                }
                else Detail(15,"Village stores");
                if(Button(x,y+150,316,"Inventory",true)) Open(Panel.Goods);
                if(Button(x,y+200,316,"Meals and homes")) Open(Panel.Daily);
                return;
            }

            WorkshopPicture(id,new Rect(x+2,y+6,78,78),s);
            string activity=s.Suspended?"Suspended":s.Status;
            Heading(s.Kind+" "+(site+1),s.Phase=="" ? activity : s.Phase+"\n"+activity);

            if(s.Complete && s.Kind==Kind.Cottage)
            {
                string residents=string.Join(" and ",town.Workers.FindAll(w=>town.HomeOf(w)==s).ConvertAll(w=>w.Name));
                Label(x,y+94,316,46,residents==""?"Two spare beds":residents,18,true,Gold);
                if(Button(x,y+150,316,"Meals and homes",true)) Open(Panel.Daily);
                if(Button(x,y+200,316,"Demolish")) Open(Panel.Remove);
                return;
            }
            bool forestry=s.Complete && s.Kind==Kind.Woodcutter;
            bool bakery=s.Complete && s.Kind==Kind.Bakery;
            bool farm=s.Complete && s.Kind==Kind.Farm;
            if(farm) FieldReport(s,x,y);
            else if(s.Complete)
            {
                bool biscuits=bakery && town.Recipe && town.BakeBiscuits;
                Detail(biscuits ? 6 : id-1,biscuits ? "Bake bread into biscuits" : Jobs[id]);
            }
            else
            {
                int need=Town.StoneCost(s.Kind);
                float start=x+(need>0?12:54);
                Icon(start,y+94,36,1);
                Label(start+38,y+93,52,38,s.Planks+" / 1",17,true);
                if(need>0)
                {
                    Icon(start+100,y+94,36,2);
                    Label(start+138,y+93,52,38,s.Stones+" / "+need,17,true);
                }
                Label(x+(need>0?224:177),y+93,78,38,RoundToInt(100*s.Progress)+"%",18,true,Gold);
                Box(new Rect(x+7,y+132,302,10),Brass,4);
                Box(new Rect(x+8,y+133,300,8),Ink,3);
                if(s.Progress>0) Box(new Rect(x+9,y+134,s.Progress*298,6),Gold,3);
            }
            if(Button(x,y+150,155,town.Priority==site?"Prioritised":"Prioritise",town.Priority==site)) town.Prioritize(site);
            if(Button(x+161,y+150,155,s.Suspended?"Resume":"Suspend",s.Suspended)) town.Suspend(site);
            if(Button(x,y+200,(bakery || forestry || farm)?110:316,s.Complete?"Demolish":"Cancel construction")) Open(Panel.Remove);
            if(farm && Button(x+116,y+200,200,s.SowFirst?"Sow first":"Harvest first",s.SowFirst))
                s.SowFirst=!s.SowFirst;
            if(forestry && Button(x+116,y+200,200,"Forester  ·  "+(s.Forester?"On":"Off"),s.Forester))
                s.Forester=!s.Forester;
            if(bakery && Button(x+116,y+200,200,town.Recipe?"Biscuits  ·  "+(town.BakeBiscuits?"On":"Off"):"Needs 4 bread",town.BakeBiscuits,town.Recipe))
                town.BakeBiscuits=!town.BakeBiscuits;
        }
    }
}
