using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        static readonly Color Pine=new Color32(31,55,74,255), Cream=new Color32(255,248,231,255),
            Moss=new Color32(57,87,109,255), Gold=new Color32(255,222,161,255);
        Texture2D morning,morningWide,harvest,nordic;
        Texture2D TitlePainting => Screen.height>=Screen.width ? morning : morningWide;
        float scale,W,H;
        bool narrow => W<730;
        bool orders;
        readonly List<Rect> zones=new List<Rect>();
        void LoadArt()
        {
            LoadControls();
            morning=Resources.Load<Texture2D>("Morning");
            morningWide=Resources.Load<Texture2D>("MorningWide");
            harvest=Resources.Load<Texture2D>("Harvest");
            packArt=Resources.Load<Texture2D>("PackTools");
            nordic=Resources.Load<Texture2D>("Nordic");
        }

        // A separate element keeps portrait clipping out of the pooled icon renderer.
        sealed class Medallion : UnityEngine.UIElements.VisualElement
        {
            readonly UnityEngine.UIElements.Image image=new UnityEngine.UIElements.Image();

            public Medallion()
            {
                pickingMode=image.pickingMode=UnityEngine.UIElements.PickingMode.Ignore;
                style.overflow=UnityEngine.UIElements.Overflow.Hidden;
                style.backgroundColor=Pine;
                image.scaleMode=ScaleMode.StretchToFill;
                Add(image);
            }

            internal void Bind(float size,Texture art,Rect region)
            {
                style.borderTopLeftRadius=style.borderTopRightRadius=size/2;
                style.borderBottomLeftRadius=style.borderBottomRightRadius=size/2;
                PositionAt(image,new Rect(0,0,size,size));
                image.image=art;
                SetRegion(image,region);
            }
        }

        Texture2D innFaces,neighbourFaces;

        void BindFace(Medallion circle,float size,string name,Texture model)
        {
            bool inn=name=="Runa" || name=="Edda";
            if(inn || name=="Marta" || name=="Signe")
            {
                if(inn && !innFaces) innFaces=Resources.Load<Texture2D>("FjordInn");
                if(!inn && !neighbourFaces) neighbourFaces=Resources.Load<Texture2D>("FjordNeighbours");
                circle.Bind(size,inn ? innFaces : neighbourFaces,
                    new Rect(name=="Runa" || name=="Marta" ? 0 : .5f,0,.5f,1));
            }
            else circle.Bind(size,model ? model : world.Speaker(name),new Rect(.035f,.035f,.93f,.93f));
        }

        void Face(float x,float y,float size,string name,Texture model=null,bool speaking=true)
        {
            Box(new Rect(x,y,size,size),speaking ? Brass : Line,size/2);
            var circle=Visual<Medallion>(new Rect(x+2,y+2,size-4,size-4));
            BindFace(circle,size-4,name,model);
        }

        void SpeakerName(float centre,float y,string name)
        {
            Label(centre-62,y,124,30,name,22,true,Gold);
            for(int side=-1;side<=1;side+=2)
            {
                float dot=centre+side*64;
                Rule(side<0 ? dot-30 : dot,y+15,30);
                Box(new Rect(dot-3,y+12,6,6),Brass,3);
            }
        }

        // At the inn both participants can share the space above the choices.
        void Conversation(float x,float y,string words)
        {
            Face(x+14,y-78,86,"Runa",speaking:false);
            Face(x+244,y-104,112,"Edda");
            SpeakerName(x+185,y+7,"Edda");
            Label(x+20,y+38,330,74,words.Trim('“','”').Replace("\n"," "),18,true,Cream,titleFont);
        }

        void Speech(float x,float y,string name,string words,Texture face=null,bool reply=false,float height=104)
        {
            float size=Min(100,height-10);
            float left=reply ? x+355-size : x+15;
            float text=reply ? x+15 : left+size+10;
            float width=330-size;
            Face(left,y+(height-size)*.5f,size,name,face);
            SpeakerName(text+width/2,y,name);
            Label(text,y+30,width,height-31,words.Trim('“','”').Replace("\n"," "),height>=110 ? 17 : 16,false,Cream);
        }

        void Portrait(int index,float x,float y,float size)
        {
            var worker=town.Workers[index];
            Face(x,y,size,worker.Name,world.ResidentPortrait(worker.Face));
        }
        void Icon(float x,float y,float size,int tile) =>
            Sprite(new Rect(x,y,size,size),harvest,ValleyWorld.HarvestCell(tile));

        bool Tab(float x,float y,float width,string name,bool selected=false)
        {
            var r=new Rect(x,y,width,44);
            bool highlight=selected || r.Contains(pointer);
            if(highlight) Inset(new Rect(x,y+3,width,38),selected?Gold:Moss);
            Label(x,y,width,44,name,narrow?15:17,true,selected ? Pine : Cream);
            return ActionAt(r,name);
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
        }

        Vector2 HudPoint(Vector2 pixel) => (new Vector2(pixel.x,Screen.height-pixel.y)-hudOrigin)/scale;

        bool OverInterface(Vector2 p)
        {
            p=HudPoint(p);
            foreach(var r in zones) if(r.Contains(p)) return true;
            return false;
        }
        // Keep the landscape visible outside the controls. Register the whole
        // backing so gaps between buttons cannot issue a movement command.
        void HudPanel(float x,float y,float width,float height,float header=0)
        {
            var bounds=new Rect(x,y,width,height);
            zones.Add(bounds);
            PanelBorder(bounds);
            if(header>0) Rule(x+1,y+header,width-2);
        }

        void Card(float x,float y,float w,float h) => HudPanel(x,y,w,h);

        bool Button(float x,float y,float w,string s,bool active=false,bool enabled=true,int size=18,float h=44,bool destructive=false)
        {
            var r=new Rect(x,y,w,h);
            bool hot=enabled && r.Contains(pointer);
            bool clicked=enabled && ActionAt(r,s);
            bool primary=active && enabled && !destructive;
            Color fill=!enabled ? Ink : destructive ? Warning : primary ? Gold : hot ? Moss : Pine;
            Color border=!enabled ? Line : destructive ? new Color32(222,143,122,255) : primary || hot ? Gold : Line;
            Outline(r,fill,border,Min(24,h/2));
            Color text=!enabled ? new Color32(163,173,189,255) : primary ? Ink : hot ? Gold : Cream;
            Label(x,y,w,h,s,size,true,text);
            return clicked;
        }
        void ComposeScreen()
        {
            if(!playing)
            {
                Picture(fullScreen,TitlePainting,ScaleMode.ScaleAndCrop);
                if(panel==Panel.Title) Landing();
            }
            else
            {
                if(panel==Panel.Map) Hud();
            }
            if(GroupedPanel) return;
            if(panel==Panel.Cave) { CaveHud(); return; }
            if(panel==Panel.Room) { RoomHud(); return; }
            if(panel==Panel.Maps) ChooseValley();
            else if(panel==Panel.Setup) ValleySetup();
            else if(panel!=Panel.Map && panel!=Panel.Title) Dialog();
            if(ShowingNotice && panel==Panel.Map)
            {
                var measured=Measure(toast,16,Min(W-62,482));
                float width=Min(W-24,Max(192,measured.x+38));
                float height=Max(44,measured.y+18);
                float y=72;
                float x=(W-width)/2;
                HudPanel(x,y,width,height);
                Label(x+16,y,width-32,height,toast,16,true,Cream);
            }

        }

        bool ShowingNotice => Time.unscaledTime<toastUntil && toast.Length>0;
        bool bridgeForHomes;
        int bridgeRow,bridgeRevision,bridgeLead=-1;
        int BridgeDestination => town.Bridges.Count>0 ? -1 : bridgeLead>=0 ? bridgeLead : town.RiverDestination;
        string bridgeAdvice,bridgeDetail;

        void CompareBridge(int row)
        {
            if(bridgeAdvice!=null && row==bridgeRow && town.MapRevision==bridgeRevision) return;
            bridgeRow=row;
            bridgeRevision=town.MapRevision;
            bridgeDetail="Tap a riverbank to move the crossing";
            if(town.Bridges.Count==0)
            {
                int ticks=town.DiscoveryWalk(row,BridgeDestination);
                bridgeAdvice=ticks<0 ? "No route to this landmark" :
                    $"Hall round trip · ~{ticks/(20f*SimulationClock.ClockRate):0.#}s at 1×";
                bridgeDetail=$"Far bank quarries · {town.FarBankCuts} rich cuts left";
                return;
            }
            var gain=town.BridgeGain(row);
            bridgeAdvice="No shorter hall trip to a far bank site";
            if(gain.Site==null) return;
            bridgeAdvice="Biggest saving · "+SiteName(gain.Site);
            float speed=SimulationClock.ClockRate;
            bridgeDetail=$"Hall round trip at 1×   {gain.Before/speed:0.#}s → {gain.After/speed:0.#}s";
        }

        void Hud()
        {
            if(debug) Label(12,120,360,40,$"{1/Max(.001f,Time.unscaledDeltaTime):0} fps    {age:0}s    {town.Sites.Count} sites    {world.Size:0.0} zoom",17,true,Cream);
            if(panel!=Panel.Map) return;
            if(town.SoloJourney) { JourneyHud(); return; }
            float x=W/2-185,y=H-65;
            if(tool==Tool.Decorate) { GardenBar(); return; }
            if(tool==Tool.Road) { RoadPanel(x,y); return; }
            if(tool==Tool.Bridge)
            {
                string issue=target.HasValue ? town.BridgeIssue(target.Value.y) : "Tap an explored riverbank";
                int lead=bridgeForHomes ? -1 : BridgeDestination;
                bool compare=issue==null || (lead>=0 && target.HasValue && town.BridgeSiteIssue(target.Value.y)==null);
                float extra=compare ? 25 : 0;
                if(compare && bridgeForHomes)
                {
                    bridgeAdvice="Look for level ground across the river";
                    bridgeDetail="The mayor checks for sites after delivery.";
                }
                else if(compare) CompareBridge(target.Value.y);
                if(lead>=0) extra+=50;
                PanelSurface(new Rect(x,y-60-extra,370,116+extra));
                Label(x,y-57-extra,370,27,"Bridge · 1 plank",18,true,Gold);
                if(compare) Label(x+4,y-56,362,25,bridgeAdvice,16,true,Cream);
                if(lead>=0)
                {
                    var place=Town.Places[lead];
                    string name=town.Known(place.X,place.Z) ? place.Name : place.Rumour;
                    string cost=place.Price==Good.None ? "Free trip" : "Trip · 1 "+place.Price.ToString().ToLowerInvariant();
                    Label(x+4,y-31-extra,362,25,name+"   ·   "+cost,16,true);
                    Label(x+4,y-6-extra,362,25,"Return notes to study faster stone or timber cuts",15,true,Gold);
                }
                Label(x,y-31,370,26,issue ?? bridgeDetail,16);
                if(Button(x+6,y+4,209,"Build bridge",true,issue==null)) ConfirmTool();
                if(Button(x+221,y+4,143,bridgeLead>=0 ? "Back to atlas" : "Cancel"))
                {
                    if(bridgeLead<0) Back();
                    else ReturnToAdventure();
                }
                return;
            }
            if(tool==Tool.Field) { FieldControls(x,y); return; }
            if(tool==Tool.Grove) { GroveControls(x,y); return; }
            if(tool==Tool.Place)
            {
                bool blockedAccess=false;
                bool ok=target.HasValue && town.CanPlace(blueprint,target.Value.x,target.Value.y,planFacing,out blockedAccess);
                BuildingPreview(x,y,ok,blockedAccess);
                if(Button(x+6,y+4,148,"Build here",true,ok)) ConfirmTool();
                if(Button(x+160,y+4,110,Input.touchSupported ? "Rotate" : "Rotate (R)",size:16)) RotatePlan();
                if(Button(x+276,y+4,88,"Cancel",size:16)) Map();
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
            var c=hit.center;
            var fill=!Input.touchSupported && hit.Contains(pointer) ? Moss : Pine;
            Box(new Rect(c.x-24,c.y-24,48,48),Ink,24);
            Box(new Rect(c.x-22,c.y-22,44,44),Brass,22);
            Box(new Rect(c.x-20,c.y-20,40,40),fill,20);
            // Draw a mirrored quarter-turn arrow without relying on font glyphs.
            Box(new Rect(c.x-12,c.y-12,24,24),Cream,12);
            Box(new Rect(c.x-9,c.y-9,18,18),fill,9);
            Box(new Rect(direction>0 ? c.x : c.x-13,c.y-13,13,16),fill,0);
            for(int i=0;i<5;i++)
                Box(new Rect(c.x+direction*i-1,c.y-16+i,2,11-2*i),Cream,0);
            if(ActionAt(hit))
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

        // Use the same mark at both font scales, independent of symbol coverage.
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
            bool hover=hit.Contains(pointer) && !Input.touchSupported;
            Box(new Rect(c.x-17,c.y-17,34,34),Brass,17);
            Box(new Rect(c.x-15,c.y-15,30,30),hover?Moss:Pine,15);
            Mark(c,true,true);
            return ActionAt(hit);
        }

        bool ZoomKey(float x,float y,bool plus)
        {
            var hit=new Rect(x,y,60,44);
            Inset(new Rect(x+3,y+3,54,38),hit.Contains(pointer)?Moss:Pine);
            Mark(hit.center,plus);
            return ActionAt(hit);
        }

        void Orders()
        {
            float x=(W-328)/2,height=Personal ? (town.FoundedVillage && town.GuidingHero ? 504 : 404) : 266,y=H-height-38;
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
                if(town.FoundedVillage && town.GuidingHero)
                {
                    if(Button(x+4,y,156,"My supper",size:16))
                    {
                        trailPage=TrailPage.Table;
                        Open(Panel.PersonalMeals);
                        return;
                    }
                    if(Button(x+168,y,156,town.SupperShared ? "Mill story" : "Signe",size:16))
                    {
                        if(town.SupperShared) { trailPage=TrailPage.Mill; Open(Panel.PersonalMeals); }
                        else if(!town.AtPost) VisitPost();
                        else { trailPage=TrailPage.Neighbour; Open(Panel.PersonalMeals); }
                        return;
                    }
                    y+=50;
                    if(MailKey(x+4,y,156)) return;
                    if(Button(x+168,y,156,"Lantern Inn",size:16)) { ShowInnPage(InnPage.Door); return; }
                    y+=50;
                }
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
            if(Button(x+63,y,202,"Mayor",size:16)) Open(Panel.Mayor);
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
    }
}
