using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        static readonly Color Pine=new Color32(23,61,49,255), Cream=new Color32(255,246,218,255),
            Moss=new Color32(57,99,74,255), Gold=new Color32(244,197,107,255);
        Texture2D morning,morningWide,harvest,nordic;
        Texture2D TitlePainting => Screen.height>=Screen.width ? morning : morningWide;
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
            morning=Resources.Load<Texture2D>("Morning");
            morningWide=Resources.Load<Texture2D>("MorningWide");
            harvest=Resources.Load<Texture2D>("Harvest");
            packArt=Resources.Load<Texture2D>("PackTools");
            nordic=Resources.Load<Texture2D>("Nordic");
        }

        static void Sprite(Rect r,Texture2D sheet,Rect region)
        {
            GUI.DrawTextureWithTexCoords(r,sheet,new Rect(region.x/sheet.width,1-region.yMax/sheet.height,
                region.width/sheet.width,region.height/sheet.height));
        }
        void Portrait(int index,float x,float y,float size)
        {
            index=town.Workers[index].Face;
            if(index==Worker.HeroFace) { GUI.DrawTexture(new Rect(x,y,size,size),world.HeroPortrait); return; }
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
        // Keep the landscape visible outside the controls. Register the whole
        // backing so gaps between buttons cannot issue a movement command.
        void HudPanel(float x,float y,float width,float height,float header=0)
        {
            if(Event.current.type!=EventType.Repaint) return;
            var bounds=new Rect(x,y,width,height);
            zones.Add(bounds);
            Box(bounds,new Color32(14,25,32,247),6);
            Box(new Rect(x+1,y+1,width-2,height-2),new Color32(159,141,104,255),5);
            Box(new Rect(x+2,y+2,width-4,height-4),new Color32(25,41,50,255),4);
            if(header<=0) return;
            Box(new Rect(x+3,y+3,width-6,header-3),new Color32(34,58,68,255),3);
            Box(new Rect(x+3,y+header,width-6,1),new Color32(113,111,90,255),0);
        }

        void Card(float x,float y,float w,float h)
        {
            Rect r=new Rect(x,y,w,h);
            if(Event.current.type==EventType.Repaint) zones.Add(r);
            Box(new Rect(x,y+3,w,h),new Color(.06f,.025f,.01f,.55f),5);
            FramePanel(r);
        }
        // IMGUI's string overload builds whitespace-padded text on every draw.
        // Reuse a bounded set by draw order and always supply the current text.
        readonly GUIContent[] mapLabels=new GUIContent[32];
        int labelIndex;

        void Label(float x,float y,float w,float h,string s,int size=18,bool bold=false,Color? c=null)
        {
            font.normal.textColor=c??Cream;
            font.font=lettering;
            var rect=new Rect(x,y,w,h);
            GUIContent content=null;
            if(panel==Panel.Map && labelIndex<mapLabels.Length)
            {
                content=mapLabels[labelIndex++] ??= new GUIContent();
                content.text=s;
            }
            // Rasterize the font at display density. Invert only the extra
            // glyph scale, leaving the same wrapping and logical hit areas.
            bool dense=scale>1.1f && Event.current.type==EventType.Repaint;
            var matrix=GUI.matrix;
            font.fontSize=dense ? RoundToInt(size*scale) : size;
            if(dense)
            {
                float factor=(float)font.fontSize/size;
                GUI.matrix=matrix*Matrix4x4.Scale(new Vector3(1/factor,1/factor,1));
                rect=new Rect(x*factor,y*factor,w*factor,h*factor);
            }
            if(content==null) GUI.Label(rect,s,font);
            else GUI.Label(rect,content,font);
            if(dense) GUI.matrix=matrix;
        }
        bool Button(float x,float y,float w,string s,bool active=false,bool enabled=true,int size=18,float h=44,bool destructive=false)
        {
            var r=new Rect(x,y,w,h);
            var e=Event.current;
            bool hot=enabled && r.Contains(e.mousePosition);
            bool clicked=enabled && GUI.Button(r,GUIContent.none,GUIStyle.none);
            if(e.type!=EventType.Repaint) return clicked;
            if(enabled) PaintedFace(r,destructive ? 3 : hot ? 1 : active ? 2 : 0);
            else Inset(r,Walnut);
            Label(x,y,w,h,s,size,true,!enabled ? new Color32(163,173,189,255) : hot ? new Color32(255,230,167,255) : Cream);
            return clicked;
        }
        void OnGUI()
        {
            bool skip=Event.current.type==EventType.Layout;
            FilterProfileInput(ref skip);
            if(skip) return;
            // A pinch that started on a button must not click it on finger-up.
            if(pinching && Event.current.isMouse) { GUIUtility.hotControl=0; return; }
            if(Event.current.type==EventType.Repaint) zones.Clear();
            if(font==null) font=new GUIStyle(GUI.skin.label){ alignment=TextAnchor.MiddleCenter,wordWrap=true,padding=new RectOffset() };
            labelIndex=0;
            LayoutHud();
            if(GroupedPanel) return;
            if(!playing)
            {
                GUI.DrawTexture(fullScreen,TitlePainting,ScaleMode.ScaleAndCrop);
                if(panel==Panel.Title) Landing();
            }
            else
            {
                if(panel==Panel.Map) Hud();
            }
            if(GroupedPanel) return;
            if(panel==Panel.Room) { RoomHud(); return; }
            if(panel==Panel.Maps) ChooseValley();
            else if(panel==Panel.Setup) ValleySetup();
            else if(panel!=Panel.Map && panel!=Panel.Title) Dialog();
            if(ShowingNotice && panel==Panel.Map)
            {
                font.font=lettering;
                font.fontSize=16;
                var text=new GUIContent(toast);
                float width=Min(W-24,Min(520,Max(192,font.CalcSize(text).x+38)));
                float height=Max(44,font.CalcHeight(text,width-32)+18);
                float y=72;
                float x=(W-width)/2;
                FramePanel(new Rect(x,y,width,height));
                Label(x+16,y,width-32,height,toast,16,true,Cream);
            }

        }

        bool ShowingNotice => Time.unscaledTime<toastUntil && toast.Length>0;
        void Hud()
        {
            if(debug) Label(12,120,360,40,$"{1/Max(.001f,Time.unscaledDeltaTime):0} fps    {age:0}s    {town.Sites.Count} sites    {world.Size:0.0} zoom",17,true,Cream);
            RoleHeader();
            if(panel!=Panel.Map) return;
            float x=W/2-185,y=H-65;
            if(tool==Tool.Decorate) { GardenBar(); return; }
            if(tool==Tool.Road) { RoadPanel(x,y); return; }
            if(tool==Tool.Bridge)
            {
                string issue=target.HasValue ? town.BridgeIssue(target.Value.y) : "Tap an explored riverbank";
                StonePanel(new Rect(x,y-60,370,116));
                Label(x,y-57,370,27,"Bridge · 1 plank",18,true,Gold);
                Label(x,y-31,370,26,issue ?? "Tap a riverbank to move the crossing",16);
                if(Button(x+6,y+4,209,"Build bridge",true,issue==null)) ConfirmTool();
                if(Button(x+221,y+4,143,"Cancel")) Map();
                return;
            }
            if(tool==Tool.Grove) { GroveControls(x,y); return; }
            if(tool==Tool.Place)
            {
                bool ok=target.HasValue && town.CanPlace(blueprint,target.Value.x,target.Value.y);
                BuildingPreview(x,y,ok);
                if(Button(x+6,y+4,209,"Build here",true,ok)) ConfirmTool();
                if(Button(x+221,y+4,143,"Cancel")) Map();
                return;
            }
            if(salvageGate is Vector2Int gate)
            {
                var pile=town.SalvagePiles.Find(p=>p.X==gate.x && p.Z==gate.y);
                if(pile.Count>0) { SalvageCard(pile); return; }
                salvageGate=null;
            }
            if(site>=0 || follow>=0) { Inspector(); return; }
            if(orders) { Orders(); return; }
            if(Personal) ResidentHud();
            else VillageHud();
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
            if(GUI.Button(hit,GUIContent.none,GUIStyle.none))
            {
                if(panel==Panel.Room) world.TurnRoom(direction);
                else TurnView(direction);
            }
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
            float x=(W-328)/2,height=Personal ? 404 : 266,y=H-height-38;
            HudPanel(x-8,y-5,344,height+12,49);
            if(Personal) Portrait(town.Controlled,x+8,y,44);
            else Emblem(x+8,y,44,7);
            Label(x+52,y,224,45,Personal ? town.Workers[town.Controlled].Name+"’s tools" : "Village services",21,true,Gold);
            if(Dismiss(new Rect(x+280,y,44,44))) { orders=false; return; }
            y+=46;
            if(Personal)
            {
                void ToolSlot(int slot,PlotKind kind)
                {
                    if(Command(x+slot%4*82,y+slot/4*70,GardenIcons[(int)kind],GardenTools[(int)kind],kind))
                        Choose(kind);
                }
                ToolSlot(0,PlotKind.Walk);
                if(Command(x+82,y,12,"Gather"))
                {
                    var patch=town.Finds.Find(f=>town.Known(f.X,f.Z) && !town.AcrossRiver(f.X,f.Z));
                    if(patch==null) Choose(PlotKind.Gather);
                    else PreviewSeeds(patch);
                }
                if(Command(x+164,y,5,"Sow")) SuggestPlot();
                ToolSlot(3,PlotKind.Harvest);
                ToolSlot(4,PlotKind.Sapling);
                ToolSlot(5,PlotKind.Fell);
                ToolSlot(6,PlotKind.Flowers);
                ToolSlot(7,PlotKind.Fence);
                ToolSlot(8,PlotKind.Stone);
                ToolSlot(9,PlotKind.Clear);
                if(Command(x+164,y+140,11,"Daily life")) Open(Panel.Daily);
                if(Command(x+246,y+140,2,"Find me"))
                {
                    framingResident=true;
                    zoom=PersonalZoom;
                    Choose(PlotKind.Walk);
                }
                y+=210;
                var fisher=town.Workers[town.Controlled];
                bool casting=fisher.Task==Work.Fishing;
                if(Button(x+168,y,156,"Trading post",true,size:16)) { ShowPost(); return; }
                if(Button(x+4,y,156,casting ? "Cancel fishing" : $"Fish  ·  Skill {fisher.FishingSkill}/3",size:16))
                {
                    if(casting) town.StopFishing();
                    else if(town.FishFromShore()) Choose(PlotKind.Walk);
                    else Notice(fisher.Task==Work.Manual ? "Explore closer to a riverbank" : "Finish delivery first");
                    orders=false;
                }
                y+=50;
            }
            else
            {
                if(Command(x,y,13,"Buildings")) Open(Panel.Buildings);
                if(Command(x+82,y,8,"Decorate")) DecorateMode();
                if(Command(x+164,y,7,"Home")) Centre();
                if(Command(x+246,y,2,"Daily life")) Open(Panel.Daily);
                y+=70;
                if(Button(x+4,y,156,"Adventure map",size:16)) { OpenAtlas(); return; }
                if(Button(x+168,y,156,"Trading post",true,size:16)) { ShowPost(); return; }
                y+=50;
            }
            if(Personal && Button(x+4,y,156,"Rumours",true,true,16)) { ReadRumour(); return; }
            if(!Personal && Button(x+4,y,156,"Knowledge",size:16)) { OpenKnowledge(); return; }
            if(Button(x+168,y,156,"Tutorials",size:16)) { Open(Panel.Tutorials); return; }
            y+=50;
            if(ZoomKey(x,y,false)) Magnify(.8f);
            if(ZoomKey(x+268,y,true)) Magnify(1.25f);
            if(Button(x+63,y,202,"Village council",size:16)) Open(Panel.Council);
        }

        void SalvageCard(SalvagePile pile)
        {
            float x=W/2-158,y=H-184;
            HudPanel(x-10,y-5,336,158,92);
            if(Dismiss(new Rect(x+264,y+2,50,44))) { Deselect(); return; }
            Label(x,y+6,258,32,"Recovered supplies",21,true,Gold);
            var load=town.PickableSalvage(pile.X,pile.Z);
            Label(x,y+50,316,30,$"At gate {pile.Count} · Planks {pile.Planks}",17);
            bool near=Personal && town.AtSalvage(pile.X,pile.Z);
            string action=load==null ? "Waiting for haulers" : !near ? "Walk to crate" :
                "Pack "+(load.Freight.Empty ? load.Good.ToString() : ItemName(load.Freight));
            if(!Button(x,y+94,316,action,true,load!=null)) return;
            if(near)
            {
                if(!town.PackSalvage(load)) Notice("Make room in your pack.");
            }
            else WalkToSalvage(load);
        }

        void WalkToSalvage(Recovery load)
        {
            if(!GuideForRecovery()) return;
            salvageGate=new Vector2Int(load.X,load.Z);
            Notice(town.MoveTo(load.X,load.Z));
            // Give Runa time to reach this stack. Other loads remain available.
            if(town.HasTarget) load.Wait=240;
        }

        void Inspector()
        {
            if(atlas) { AdventureMap(); return; }
            float x=W/2-158,y=H-286;
            if(!narrow && site>0 && (town.Sites[site].Kind==Kind.Farm || town.Sites[site].Kind==Kind.Woodcutter) && town.Sites[site].Complete)
                x=24;
            HudPanel(x-10,y-5,336,260,94);
            if(Dismiss(new Rect(x+264,y+2,50,44))) { Deselect(); return; }

            void Heading(string name,string status,int size=22)
            {
                var old=font.alignment;
                font.alignment=TextAnchor.MiddleLeft;
                Label(x+87,y+7,176,35,name,size,true,Gold);
                Label(x+87,y+40,214,44,status,16);
                font.alignment=old;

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
                Heading(worker.Name+(worker.Adventurer?" · Hero":follow==town.Player?" · You":follow==town.Steward?" · Steward":town.Profession(worker) is string job?" · "+job:town.IsHauler(worker)?" · Hauler":""),
                    worker.FishingSkill>0 ? $"{worker.Status} · Fishing {worker.FishingSkill}/3" : worker.Status);
                if(worker.Adventurer) Label(x,y+94,316,46,"Hero · Lodging at the trading post",16,true);
                else if(worker.Cargo==Good.None) Label(x,y+94,316,46,$"{town.Happiness(worker)}% happy · {town.Mood(worker)}\n"+
                    (worker.Warnings>0 ? $"Warnings {worker.Warnings}/{Town.WarningLimit}" : town.Happiness(worker)==100 ? "15% less village work time" : "Needs a bed and supper"),16,true);
                else Detail((int)worker.Cargo-1,"Carrying "+worker.Cargo.ToString().ToLowerInvariant());
                if(worker.Adventurer)
                {
                    if(Button(x,y+150,316,"Guide Runa",true)) { PlayAs(); return; }
                }
                else
                {
                    // A steward may also hold a hut appointment.
                    string trade=follow==town.Steward && town.Profession(worker) is string role ? role+" · " : "";
                    Label(x,y+147,316,24,trade+ToolName(worker),16,true,Gold);
                    Label(x,y+170,316,25,$"Build {worker.Practice[(int)Gear.Hammer]}/{Worker.Trained}  ·  Fell {worker.Practice[(int)Gear.Axe]}/{Worker.Trained}  ·  Mine {worker.Practice[(int)Gear.Pickaxe]}/{Worker.Trained}",15,true);
                }
                if(worker.Adventurer || Town.Travelling(worker))
                {
                    if(Button(x,y+200,316,"Adventure map")) OpenAtlas();
                    return;
                }
                bool steward=town.Steward==follow;
                if(Button(x,y+200,201,steward?"Council":"Appoint steward",size:17))
                {
                    if(steward) { Open(Panel.Council); return; }
                    if(!town.Appoint(follow)) { Notice("Choose another resident."); return; }
                    Notice(worker.Name+" will plan new buildings. Review orders in Council.");
                }
                if(Button(x+206,y+200,110,"Next")) SelectWorker((follow+1)%town.Workers.Count);
                return;
            }

            var s=town.Sites[site];
            if(builderPosition>0)
            {
                BuilderPanel(x,y);
                return;
            }
            WorkshopPicture(s.Kind,new Rect(x+2,y+6,78,78),s);
            if(Personal && s.Enterable)
            {
                bool rack=s.Kind==Kind.Woodcutter;
                bool gate=town.AtDoor(s);
                bool timber=rack || s.Kind==Kind.Sawmill || s.Kind==Kind.Warehouse;
                var resident=town.Workers[town.Controlled];
                string storage=rack ? $"Rack {s.Logs}/{Site.LogCapacity}" : s.Kind==Kind.Sawmill ?
                    $"Mill input {s.Logs}/{town.MillCapacity}" : $"Village logs · {town.Available(Good.Log)}";
                Heading(RoomName(s),timber ? $"{storage} · Pack {resident.Count(Good.Log)}" : s.Kind==Kind.Cottage ? "Two beds" : "Village stores");
                if(Button(x,y+98,316,gate ? "Enter "+s.Kind.ToString().ToLowerInvariant() : "Walk to door",true))
                {
                    if(gate) { EnterRoom(s); return; }
                    Notice(town.MoveTo(s.X,s.Z+1));
                }
                if(gate && timber)
                {
                    if(Button(x,y+150,rack?154:316,rack?"Stack log":"Deliver log",false,town.CanDeliverLog(s))) town.DeliverLog(s);
                    if(rack && Button(x+162,y+150,154,"Take log",false,s.Logs>0 && resident.Room(Good.Log)>0)) town.TakeLog(s);
                }
                else Label(x,y+150,316,44,gate ? "Tap furniture inside to use it" : "Enter when you reach the door",16);
                if(Button(x,y+200,316,"Close")) Deselect();
                return;
            }
            if(site==0)
            {
                Heading(town.HallReady ? "Village hall" : "Supply camp",town.Villagers+" villagers");
                if(!town.HallReady)
                {
                    if(s.Suspended)
                    {
                        if(Button(x,y+95,316,"Build hall · 1 plank",true)) town.FoundHall();
                    }
                    else
                    {
                        Label(x,y+95,160,44,$"{town.Crew(0)} working · {RoundToInt(100*s.Progress)}%",16);
                        CrewButton(0,x+161,y+95,155);
                    }
                }
                else Detail(15,"Village stores");
                if(Button(x,y+150,152,"Inventory")) Open(Panel.Goods);
                if(Button(x+158,y+150,158,"Adventure map",true,size:16)) OpenAtlas();
                if(Button(x,y+200,152,"Builders",size:16)) OpenBuilders();
                if(Button(x+158,y+200,158,"Meals and homes",size:15)) Open(Panel.Daily);
                return;
            }

            if(s.Complete && s.Kind is Kind.Forager or Kind.Fishery)
            {
                var assigned=town.HutWorker(s);
                Heading(BuildingName(s.Kind),assigned==null ? s.Status : assigned.Name+" · "+s.Status,17);
                HutPanel(s,x,y);
                return;
            }
            string activity=s.Suspended?"Suspended":s.Status;
            if(s.Kind==Kind.Farm && s.Complete && !s.Suspended)
            {
                foreach(var worker in town.Workers)
                {
                    if(worker.SiteIndex!=site || worker.Task is not (Work.Sow or Work.TendField or Work.Harvest)) continue;
                    bool cutting=worker.Task==Work.Harvest;
                    var next=town.HutWorker(s,cutting);
                    if(next!=null && next!=worker) activity+="\nNext "+(cutting?"harvest":"farm trip")+" · "+next.Name;
                    break;
                }
            }
            bool woodland=s.Complete && s.Kind is Kind.Woodcutter or Kind.Forester;
            bool foodWorkshop=s.Complete && s.Kind is Kind.Windmill or Kind.Bakery;
            if(foodWorkshop && town.HutWorker(s) is Worker cook)
            {
                var current=town.Workers.Find(w=>w.SiteIndex==site && w.Task is Work.Out or Work.Processing);
                activity=current!=null && current!=cook ? current.Name+" finishing\nNext · "+cook.Name :
                    cook.Name+" · "+activity;
            }
            if((foodWorkshop || s.Kind==Kind.Farm) && !s.Suspended)
                foreach(var trip in town.Workers)
                {
                    if(trip.Task is not (Work.FetchFood or Work.DeliverFood)) continue;
                    if(trip.SiteIndex!=site && (trip.PickupX!=s.X || trip.PickupZ!=s.Z)) continue;
                    string leg=trip.Task==Work.FetchFood ? "collecting" : "carrying";
                    activity=$"{trip.Name} {leg}\n{trip.Product} to {town.Sites[trip.SiteIndex].Kind}";
                    break;
                }
            if(woodland && town.HutWorker(s) is Worker appointed && !activity.StartsWith(appointed.Name+" · "))
                activity=appointed.Name+" · "+activity;
            if(!Personal && s.Complete && s.Kind==Kind.Woodcutter)
            {
                var crew=town.Workers.FindAll(town.IsHauler);
                string names=crew.Count==0 ? "Manual hauling" : crew.Count<=2 ?
                    "Haul · "+string.Join(", ",crew.ConvertAll(w=>w.Name)) : $"Village haulers · {crew.Count}";
                activity+="\n"+names;
            }
            if(s.Kind==Kind.HaulingPost && s.Complete && !s.Suspended)
                activity=$"Logs · Hall {town.Available(Good.Log)} · In transit {town.Carried(Good.Log)}";
            if(s.Kind==Kind.Cottage && s.Furnished) activity="Furnished · Table and seats";
            if(s.Kind==Kind.School && s.Complete)
            {
                int scholar=town.Scholar;
                Heading(BuildingName(s.Kind),s.Suspended?"Suspended":scholar<0?"No scholar assigned":
                    town.Workers[scholar].Name+(town.ScholarPresent?" · Studying":" · On the way"),18);
                Label(x,y+94,316,44,scholar<0?"Choose a study to assign one villager":StudyName(town.Topic),16,true,Gold);
                if(Button(x,y+150,316,"Village knowledge",true)) OpenKnowledge();
                if(Button(x,y+200,155,s.Suspended?"Resume":"Suspend")) town.Suspend(site);
                if(Button(x+161,y+200,155,"Demolish",destructive:true)) Open(Panel.Remove);
                return;
            }
            if(s.Complete && (s.Kind==Kind.HaulingPost || s.Kind==Kind.Woodcutter) && crewSlot>0 && town.CrewSize>0)
            {
                crewSlot=Min(crewSlot,town.CrewSize);
                var next=town.HaulerAt(crewSlot);
                var carrier=town.TripCarrier(crewSlot);
                Heading($"Hauler {crewSlot} / {town.CrewSize}",carrier!=null && carrier!=next ?
                    carrier.Name+" finishing\nNext · "+(next?.Name ?? "Waiting") : next?.Status ?? "Waiting for crew",18);
                HaulStaffing(x,y,next);
                return;
            }
            Heading(s.Kind==Kind.School?BuildingName(s.Kind):BuildingName(s.Kind)+" "+(site+1),
                s.Phase=="" ? activity : s.Phase+"\n"+activity,s.Kind==Kind.School || s.Kind==Kind.Forester || s.Kind==Kind.HaulingPost?17:22);
            if(s.Kind==Kind.Farm && s.Complete && staffingFarm && !s.Suspended) { FieldStaffing(s,x,y); return; }
            if((woodland || foodWorkshop) && staffingWorkshop && !s.Suspended) { WorkshopStaffing(s,x,y); return; }
            if(s.Complete && s.Kind>=Kind.Carpenter) { TradeControls(s,x,y); return; }

            if(s.Complete && Town.Furnace(s.Kind))
            {
                bool kiln=s.Kind==Kind.Kiln;
                string stock=kiln ? $"Hall · Logs {town.Available(Good.Log)} · Charcoal {town.Charcoal}" :
                    $"Hall · Ore {town.Ore} · Charcoal {town.Charcoal} · Iron {town.Iron}";
                Label(x,y+94,316,22,stock,15,true,Gold);
                Label(x,y+117,316,26,kiln?"1 log makes 2 charcoal":"2 ore + 1 charcoal make 1 iron",16);
                bool busy=town.Workers.Exists(w=>w.SiteIndex==site && w.Task==Work.Fire);
                string button=s.BatchOrdered?"Cancel order":busy?"Working":town.HasFuel(s.Kind)?
                    (kiln?"Fire kiln":"Smelt iron"):kiln?"Need 1 log":town.Charcoal<1?"Need charcoal":"Need 2 ore";
                if(Button(x,y+150,155,button,!s.BatchOrdered,!s.Suspended && !busy &&
                    (s.BatchOrdered || town.HasFuel(s.Kind)),16))
                {
                    if(s.BatchOrdered) town.CancelBatch(site);
                    else town.OrderBatch(site);
                }
                if(Button(x+161,y+150,155,s.Suspended?"Resume":"Suspend")) town.Suspend(site);
                if(Button(x,y+200,155,town.Priority==site?"Prioritised":"Prioritise",town.Priority==site)) town.Prioritize(site);
                if(Button(x+161,y+200,155,"Demolish",destructive:true)) Open(Panel.Remove);
                return;
            }
            if(s.Complete && s.Kind==Kind.Warehouse)
            {
                Label(x,y+94,316,46,$"Village · {town.PublicSlots} public slots",17,true,Gold);
                if(Button(x,y+150,316,"Inventory",true)) Open(Panel.Goods);
                if(Button(x,y+200,316,"Demolish",destructive:true)) Open(Panel.Remove);
                return;
            }
            if(s.Complete && s.Kind==Kind.Cottage)
            {
                string residents=string.Join(" and ",town.Workers.FindAll(w=>town.HomeOf(w)==s).ConvertAll(w=>w.Name));
                Label(x,y+94,316,46,residents==""?"Two spare beds":residents,18,true,Gold);
                if(Button(x,y+150,316,"Meals and homes",true)) Open(Panel.Daily);
                if(Button(x,y+200,316,"Demolish",destructive:true)) Open(Panel.Remove);
                return;
            }
            bool forestry=s.Complete && s.Kind==Kind.Woodcutter;
            bool bakery=s.Complete && s.Kind==Kind.Bakery;
            bool farm=s.Complete && s.Kind==Kind.Farm;
            if(forestry)
            {
                Label(x,y+94,130,44,$"Logs {s.Logs}/{Site.LogCapacity}",17,true,Gold);
                HaulerControls(x+130,y+94,true);
            }
            else if(farm) FieldReport(s,x,y);
            else if(s.Complete && s.Kind==Kind.Sawmill && town.MillGifts>0)
                Detail(1,"Blessed loads left · "+town.MillGifts);
            else if(s.Complete)
            {
                if(foodWorkshop)
                {
                    bool treats=bakery && (s.Ready==Good.Biscuit || s.Stores[(int)Good.Bread]>0);
                    Good input=!bakery ? Good.Grain : treats ? Good.Bread : Good.Flour;
                    Good output=!bakery ? Good.Flour : treats ? Good.Biscuit : Good.Bread;
                    var batch=ProductionCatalog.Batch(output);
                    int limit=batch.Yield+(!bakery && town.Learned(Study.Milling) ? 1 : 0);
                    Detail((int)output-1,$"{input} {s.Stores[(int)input]}/{batch.Amount}  ·  {output} {s.ReadyCount}/{limit}");
                }
                else Detail((int)s.Kind-1,ProductionCatalog.Building(s.Kind).Job);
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
            if(!s.Complete)
            {
                if(Button(x,y+150,155,"Priority · "+BuildRanks[s.BuildPriority+2],s.BuildPriority>0,size:15))
                    s.BuildPriority=s.BuildPriority==2 ? -2 : s.BuildPriority+1;
            }
            else if(Button(x,y+150,155,town.Priority==site?"Prioritised":"Prioritise",town.Priority==site)) town.Prioritize(site);
            if(Button(x+161,y+150,155,s.Suspended?"Resume":"Suspend",s.Suspended)) town.Suspend(site);
            if(!s.Complete)
            {
                CrewButton(site,x,y+200,96);
                if(Button(x+101,y+200,97,"Builders",size:16)) OpenBuilders();
                if(Button(x+203,y+200,113,"Cancel build",size:15,destructive:true)) Open(Panel.Remove);
                return;
            }
            if(forestry) { ForestryButtons(s,x,y); return; }
            if(Button(x,y+200,(foodWorkshop || farm)?110:316,"Demolish",destructive:true)) Open(Panel.Remove);
            if(farm)
            {
                if(Button(x+116,y+200,72,"Staff",false,!s.Suspended,16)) staffingFarm=true;
                if(Button(x+194,y+200,122,s.SowFirst?"Sow first":"Harvest first",s.SowFirst,size:15))
                    s.SowFirst=!s.SowFirst;
            }
            if(foodWorkshop && Button(x+116,y+200,bakery?72:200,"Staff",false,!s.Suspended,16)) staffingWorkshop=true;
            if(bakery && Button(x+194,y+200,122,town.Recipe?"Biscuits · "+(town.BakeBiscuits?"On":"Off"):"Needs 4 bread",town.BakeBiscuits,town.Recipe,15))
                town.BakeBiscuits=!town.BakeBiscuits;
        }

        int builderPosition;
        static readonly string[] BuildRanks={"Very low","Low","Normal","High","Very high"};

        void OpenBuilders()
        {
            hutCandidate=null;
            builderPosition=1;
        }

        void BuilderPanel(float x,float y)
        {
            Label(x,y,248,32,"Village builders",21,true,Gold);
            Label(x,y+31,262,26,$"{town.ActiveBuilders} working · {town.FreeHammers} hammers free",15);
            var named=town.Builder(builderPosition);
            Label(x,y+58,316,32,named==null?"Automatic · best available":named.Name+" · "+named.Status,16,true);
            for(int i=1;i<=3;i++)
            {
                var member=town.Builder(i);
                bool enabled=i<=town.BuilderPositions;
                if(Button(x+(i-1)*107,y+97,102,enabled ? member?.Name ?? $"Auto {i}" : "—",builderPosition==i,enabled,15))
                {
                    builderPosition=i;
                    hutCandidate=null;
                }
            }
            StaffPicker(x,y,"Choose builder",builderSlot:builderPosition);
            if(Button(x,y+200,114,town.BuilderLimit==0?"Limit · Auto":"Limit · "+town.BuilderLimit,size:15))
            {
                town.SetBuilderLimit((town.BuilderLimit+1)%4);
                builderPosition=Min(builderPosition,town.BuilderPositions);
                hutCandidate=null;
            }
            if(Button(x+119,y+200,104,"Automatic",false,named!=null,15))
            {
                town.AssignBuilder(builderPosition,-1);
                hutCandidate=null;
            }
            if(Button(x+228,y+200,88,"Done",size:16)) { builderPosition=0; hutCandidate=null; }
        }

        void CrewButton(int index,float x,float y,float width)
        {
            int count=town.Sites[index].CrewLimit;
            if(Button(x,y,width,$"Crew {count}/3",size:16))
            {
                town.SetCrew(index,count%3+1);
                Notice($"Up to {count%3+1} builders · {town.FreeHammers} hammers free");
            }
        }
    }
}
