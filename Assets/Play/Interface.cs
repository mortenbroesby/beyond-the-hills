using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        static readonly Color Pine=new Color32(31,55,74,255), Cream=new Color32(255,248,231,255),
            Moss=new Color32(57,87,109,255), Gold=new Color32(255,222,161,255);
        Texture2D morning,morningWide;
        Texture2D TitlePainting => Screen.height>=Screen.width
            ? (morning??=Illustration("Morning",t=>morning=t))
            : (morningWide??=Illustration("MorningWide",t=>morningWide=t));
        float scale,W,safeHeight,dockHeight;
        // A button can open a different panel within the same refresh.
        float H => panel is Panel.Map or Panel.Room or Panel.Cave or Panel.Construct
            or Panel.Ledger or Panel.People or Panel.LanternNight ? dockHeight : safeHeight;
        bool narrow => W<730;
        enum Drawer { Closed, Root, Land, Life, Explore, View }
        Drawer drawer;
        bool orders
        {
            get => drawer!=Drawer.Closed;
            set => drawer=value ? Drawer.Root : Drawer.Closed;
        }
        readonly List<Rect> zones=new List<Rect>();
        void HarvestIcon(Rect destination,int tile)
        {
            var image=world ? world.ScenerySheet("Harvest") : Resources.Load<Texture2D>("Harvest");
            var rect=ValleyWorld.HarvestCell(tile);
            float scale=image.width/ValleyWorld.SquareAtlas;
            Sprite(destination,image,new Rect(rect.position*scale,rect.size*scale));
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

        Texture2D castFaces;
        const int PortraitGrid=10, PortraitVariants=5;

        // Five dyes per design. The unused dyes beside Runa hold the three
        // local speakers who share a neighbour’s model but face the other way.
        static int PortraitTile(string name,int slot)
        {
            if(slot<0)
            {
                int speaker=name switch { "Signe"=>1, "Nils"=>2, "Edda"=>3, _=>0 };
                if(speaker!=0) return Worker.HeroFace*PortraitVariants+speaker;
                slot=System.Array.FindIndex(ResidentRig.Cast,d=>d.asset==name);
                if(slot<0) throw new System.ArgumentException("Unknown speaker "+name);
            }
            var (template,variant)=ResidentRig.Appearance(slot,name);
            return template*PortraitVariants+variant;
        }

        (Texture2D sheet,Rect uv) FaceArt(string name,int slot=-1)
        {
            int tile=PortraitTile(name,slot);
            castFaces??=Illustration("FjordCast",t=>castFaces=t);
            const float cell=1f/PortraitGrid;
            // Keep the edge clear of neighbouring cells even on the WebGL preview.
            const float inset=cell*.04f;
            return (castFaces,new Rect(tile%PortraitGrid*cell+inset,tile/PortraitGrid*cell+inset,
                cell-2*inset,cell-2*inset));
        }

        void BindFace(Medallion circle,float size,string name,int slot)
        {
            var (sheet,uv)=FaceArt(name,slot);
            circle.Bind(size,sheet,uv);
        }

        // Read each four-person painting from the top left. Variants of a
        // villager share the same illustration even when their wool is dyed.
        readonly Texture2D[] storySheets=new Texture2D[5];
        (Texture2D sheet,Rect uv) StoryArt(string name,int slot=-1)
        {
            string design=slot<0 ? name : ResidentRig.Cast[ResidentRig.Appearance(slot,name).template].asset;
            int tile=design switch
            {
                "Runa"=>0, "Edda"=>1, "Signe"=>2, "Nils"=>3,
                "Marta"=>4, "Liv"=>5, "Erik"=>6, "Ida"=>7,
                "Oskar"=>8, "Freja"=>9, "Astrid"=>10, "Ingrid"=>11,
                "Tor"=>12, "Leif"=>13, "Solveig"=>14, "Rune"=>15,
                "Birk"=>16, "Alva"=>17, "Surveyor"=>18, "Merchant"=>19,
                _=>throw new System.ArgumentException("Unknown speaker "+design)
            };
            int page=tile/4;
            if(!storySheets[page])
                storySheets[page]=Illustration("FjordStories"+page,t=>storySheets[page]=t);
            const float edge=.008f;
            return (storySheets[page],new Rect(tile%2*.5f+edge,(1-tile/2%2)*.5f+edge,.5f-2*edge,.5f-2*edge));
        }

        void Face(float x,float y,float size,string name,int slot=-1) =>
            FramedFace(x,y,size,FaceArt(name,slot),Brass);

        void StoryFace(float x,float y,float size,string name,int slot=-1,bool speaking=true) =>
            FramedFace(x,y,size,StoryArt(name,slot),speaking ? Brass : Line);

        void FramedFace(float x,float y,float size,(Texture2D sheet,Rect uv) art,Color rim)
        {
            Box(new Rect(x,y,size,size),rim,size/2);
            var circle=Visual<Medallion>(new Rect(x+2,y+2,size-4,size-4));
            circle.Bind(size-4,art.sheet,art.uv);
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

        void Conversation(float x,float y,string words) =>
            Speech(x,y+8,"Edda",words,listener:true);

        void Speech(float x,float y,string name,string words,int slot=-1,bool reply=false,float height=104,bool listener=false)
        {
            float left=reply ? x+247 : x+12;
            float text=reply ? x+12 : x+132;
            Panorama(panel==Panel.Lantern ? Vista.Inn : Vista.Meadow,new Rect(left,y+4,111,height-8));
            float size=Min(94,height-14);
            StoryFace(left+(111-size)/2,y+(height-size)/2,size,name,slot);
            if(listener) StoryFace(left+1,y+height-46,42,"Runa",speaking:false);
            SpeakerName(text+113,y+(height-104)/4,name);
            Label(text,y+30+(height-104)/4,226,height-30-(height-104)/4,
                words.Trim('“','”').Replace("\n"," "),height>=110 ? 17 : 16,false,Cream);
        }

        void Portrait(int index,float x,float y,float size)
        {
            var worker=town.Workers[index];
            Face(x,y,size,worker.Name,worker.Face);
        }
        void SupplyIcon(float x,float y,float size,Good good)
        {
            switch(good)
            {
                case Good.None: return;
                case Good.Log: ActionIcon(x,y,size,MarkArt.Logs); return;
                case Good.Plank: PackPicture(PackArt.Planks,x,y,size); return;
                case Good.Stone: PackPicture(PackArt.Stone,x,y,size); return;
                case Good.Grain: ActionIcon(x,y,size,MarkArt.Wheat); return;
                case Good.Flour: HarvestIcon(new Rect(x,y,size,size),4); return;
                case Good.Bread: ActionIcon(x,y,size,MarkArt.Bread); return;
                case Good.Copper: case Good.Zinc: case Good.Gold:
                    storageOre??=Illustration("StorageOre",t=>storageOre=t);
                    float cell=storageOre.width/3f;
                    int index=(int)good-(int)Good.Copper;
                    Sprite(new Rect(x,y,size,size),storageOre,new Rect(index*cell,0,cell,storageOre.height));
                    return;
            }
        }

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
        [System.Runtime.InteropServices.DllImport("__Internal")]
        static extern int ValleyTouchPrimary();
        bool touchPrimary;
        bool TouchControls => touchPrimary || ShowProofStick;
#else
        bool TouchControls => ShowProofStick || Application.isMobilePlatform && Input.touchSupported;
#endif

#if VALLEY_PROOF
        static readonly bool phoneInsets=System.Environment.GetEnvironmentVariable("VALLEY_PHONE_INSETS")=="1";
        static bool InsetFixture => phoneInsets && Screen.width<=900 && Screen.height<=900;
#endif
        // Keep the camera edge to edge. Only controls use the inset rectangle.
        void LayoutHud()
        {
            float width=Screen.width,height=Screen.height;
#if UNITY_WEBGL && !UNITY_EDITOR
            touchPrimary=ValleyTouchPrimary()!=0;
            hudOrigin=new Vector2(width*ValleyInset(0),height*ValleyInset(1));
            width-=hudOrigin.x+width*ValleyInset(2);
            height-=hudOrigin.y+height*ValleyInset(3);
#elif VALLEY_PROOF
            if(InsetFixture)
            {
                bool portrait=height>=width;
                hudOrigin=portrait ? new Vector2(0,47) : new Vector2(47,0);
                width-=2*hudOrigin.x;
                height-=hudOrigin.y+(portrait ? 34 : 21);
            }
#endif
            scale=Min(width/390f,height/560f);
            // The dock already has a rounded margin and padded buttons.
            // Move the entire row together, keeping the safe-area scale.
            W=width/scale;
            safeHeight=height/scale;
            dockHeight=TouchControls ? Max(safeHeight,(Screen.height-hudOrigin.y)/scale-5) : safeHeight;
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
            if(!enabled && panel is Panel.Pack or Panel.Forge or Panel.Post)
                ActionPlate(r,false,quiet:true);
            else if(!enabled) Outline(r,Ink,Line,Min(24,h/2));
            else if(destructive) Outline(r,Warning,new Color32(222,143,122,255),Min(24,h/2));
            else ActionPlate(r,hot,primary);
            Color text=!enabled ? new Color32(163,173,189,255) : primary ? Ink : hot ? Gold : Cream;
            Label(x,y,w,h,s,size,true,text);
            return clicked;
        }
        void ComposeScreen()
        {
            if(redDoor!=null) { RedDoorHud(); return; }
            if(InFilm) { FilmHud(); return; }
            if(panel==Panel.LanternNight) { LanternNight(); return; }
            if(panel==Panel.Enclosure) { Enclosure(); return; }
            if(panel==Panel.Missions) { Missions(); return; }
            if(!playing)
            {
                PaintOpening(fullScreen);
                // A menu action can replace the panel. Compose its new surface on the fresh pass.
                if(panel==Panel.Title) { Landing(); return; }
            }
            else
            {
                if(panel==Panel.Map)
                {
                    journalVisible=false;
                    if(town.FightingFish) { RiverFight(); return; }
                    Hud();
                    if(panel==Panel.Map) MailArrival();
                }
            }
            if(GroupedPanel) return;
            if(panel==Panel.CaveBook) { MineBook(); return; }
            if(panel==Panel.Cave) { CaveHud(); return; }
            if(panel==Panel.Room) { RoomHud(); return; }
            if(panel==Panel.Planner) PlannerChoice();
            else if(panel==Panel.Landscapes) { BeginArrival(panelArt); ChooseLandscape(); }
            else if(panel==Panel.Journey) { BeginArrival(panelArt); JourneySetup(); }
            else if(panel==Panel.Setup) ValleySetup();
            else if(panel!=Panel.Map && panel!=Panel.Title) Dialog();
            if(ShowingNotice && panel==Panel.Map && !InlineChartNotice)
            {
                float left=atlas && ChartAtLeft ? AdventureBounds.xMax+12 : 0;
                float available=W-left;
                var measured=Measure(toast,16,Min(available-62,482));
                float width=Min(available-24,Max(192,measured.x+38));
                float height=Max(44,measured.y+18);
                float x=left+(available-width)/2;
                float y=roleKey==null ? 72 : BelowRole(x+width);
                if(town.OpenMeadow && skyMenu) y=town.SoloJourney ? 187 : 287;
                else if(MeadowControls && !town.SoloJourney && !string.IsNullOrEmpty(CareHint)) y=BelowRole(252)+58;
                HudPanel(x,y,width,height);
                Label(x+16,y,width-32,height,toast,16,true,Cream);
            }

        }

        bool ShowingNotice => Time.unscaledTime<toastUntil && toast.Length>0;
        bool bridgeForHomes;
        int bridgeRow,bridgeRevision,bridgeLead=-1,bridgeReceipts;
        CrossingTrial proposedTrip;

        string LoadName(LoadedTrip leg)
        {
            var from=town.DeliveryGate(leg.From);
            var to=town.DeliveryGate(leg.To);
            if(from==null || to==null) return null;
            string end=to.Kind==Kind.Hall ? "Hall" : SiteName(to);
            return $"{leg.Units} {leg.Product.ToString().ToLowerInvariant()} · {SiteName(from)} → {end}";
        }

        static string TripTime(int ticks) => $"{ticks/(20*SimulationClock.ClockRate):0.#}s";

        string TripResult(CrossingTrial trial) =>
            $"{(trial.Crossed ? "Via new bridge" : "Other route")} · {TripTime(trial.Before.Ticks)} → {TripTime(trial.Actual)} at 1×";

        void BridgeTrip(CrossingTrial trial,float x,float y,bool proposed)
        {
            var trip=trial.Before;
            Label(x,y,370,23,LoadName(trip),15,true,Gold);
            string detail=proposed ? $"Last {TripTime(trip.Ticks)} · Estimate {TripTime(trial.Forecast)} at 1×" :
                trial.Actual>0 ? TripResult(trial) : town.Bridges.Contains(trial.Row) ?
                    "Waiting for the next matching load" : "Building · timing starts after opening";
            Label(x,y+22,370,23,detail,15,true,Cream);
        }
        int BridgeDestination => town.Bridges.Count>0 ? -1 : bridgeLead>=0 ? bridgeLead : town.RiverDestination;
        string bridgeAdvice,bridgeDetail;

        bool TrackBridge(CrossingTrial trial)
        {
            return !bridgeForHomes && trial.Forecast>0 && LoadName(trial.Before)!=null &&
                (town.Bridges.Contains(trial.Row) ? town.MapRevision==trial.Before.Revision+1 :
                        town.MapRevision==trial.Before.Revision && town.BridgeBuilder?.PickupZ==trial.Row);
        }

        static float TimingHeight(bool preview,bool track) => (preview ? 47 : 0)+(track ? 53 : 0);

        void CompareBridge(int row)
        {
            if(bridgeAdvice!=null && row==bridgeRow && town.MapRevision==bridgeRevision &&
                town.ReceiptRevision==bridgeReceipts) return;
            bridgeReceipts=town.ReceiptRevision;
            proposedTrip=town.PreviewDelivery(row);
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
            if(town.SoloJourney)
            {
                JourneyHud();
                if(WalkingMode) WalkControls();
                return;
            }
            if(town.OpenMeadow)
            {
                TrailHeader();
                if(ActionMenu) { TrailActions(); return; }
            }
            float x=W/2-185,y=H-65;
            if(tool==Tool.Decorate) { GardenBar(); return; }
            if(tool==Tool.Landscape) { LandPanel(x,y); return; }
            if(tool==Tool.Road) { RoadPanel(x,y); return; }
            if(tool==Tool.Poles) { PolePanel(x,y); return; }
            if(tool==Tool.Machinery) { MachinePanel(x,y); return; }
            if(tool==Tool.Wind) { TurbinePanel(x,y); return; }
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
                bool preview=compare && !bridgeForHomes && proposedTrip.Forecast>0;
                var trial=town.Shortcut;
                bool track=TrackBridge(trial);
                extra+=TimingHeight(preview,track);
                PanelSurface(new Rect(x,y-60-extra,370,116+extra));
                int tiles=target.HasValue ? 2*town.HalfWidth(target.Value.y)+1 : 0;
                string span=tiles>1 ? $" · {tiles} water tiles" : "";
                float title=y-57-extra;
                if(track)
                {
                    BridgeTrip(trial,x,title,false);
                    Rule(x+12,title+48,346);
                    title+=53;
                }
                Label(x,title,370,27,(track ? "Another bridge" : "Bridge")+span+" · 1 plank",18,true,Gold);
                if(preview) BridgeTrip(proposedTrip,x,title+26,true);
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
            if(tool is Tool.Square or Tool.Bonfire)
            {
                bool fire=tool==Tool.Bonfire;
                bool allowed=target is Vector2Int at && (fire ? town.CanBuildBonfire(at.x,at.y) : town.CanBuildSquare(at.x,at.y));
                Card(x,y-78,370,134);
                Label(x,y-73,370,30,fire ? "Bonfire · 3×3 · 1 spare plank" : "Village square · 3×3 · 1 spare plank",17,true,Gold);
                Label(x,y-41,370,36,town.SparePlanks<1 ? "Reserve timber for the first sawmill" :
                    allowed ? (fire ? "Neighbours tell stories at dusk" : "Neighbours will gather here") :
                    fire ? "Choose open land away from the square" : "Leave one tile clear or centre on hall doors",15);
                if(Button(x+6,y+4,226,fire ? "Build bonfire" : "Build square",true,allowed)) ConfirmTool();
                if(Button(x+238,y+4,126,"Cancel")) Map();
                return;
            }
            if(tool==Tool.Place)
            {
                bool blockedAccess=false;
                bool ok=target.HasValue && town.CanPlace(blueprint,target.Value.x,target.Value.y,planFacing,out blockedAccess,allowClearing:true);
                BuildingPreview(x,y,ok,blockedAccess);
                bool clear=ok && world.NeedsClearing(Town.Yard(target.Value.x,target.Value.y,blueprint,planFacing));
                if(Button(x+6,y+4,148,clear ? "Clear & build" : "Build here",true,ok)) ConfirmTool();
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
            RoleTab();
        }

        bool ShowProofStick
        {
            get
            {
#if VALLEY_PROOF
                if(InsetFixture) return true;
                return proof && (scenario is "village-help" or "runa-stride" or "runa-pace" or "lantern" or "lantern-night" or "touch-kit" or "mail" or "river-opening" or "role-tab" or "worker-card" or "phone" or "today" or "hillside" or "clear-site" or "place-square" or "quick-village" or "portable-home" or "cabin-life" or "homestead" or "smith-order" or "smith-lesson" or "field-kit" or "rack-transfers" or "chest-scale" or "solo-trails" or "seven-places" or "rowan-pass" or "solo-pass" or "stone-circle" or "solo-circle" or "solo-wood" or "netters" or "solo-netters" or "districts" or "market-day" or "opening-mill" or "opening-knot" or "quiet-camp" or "quiet-yard" or "exchange" or "sawyer" or "mill-queue" or "two-winters" or "timber-plan" or "snowstead" or "solo-snow" or "abbey" or "solo-abbey" or "alder-ford" or "solo-ford" or "violet-wood" or "return-walk" or "solo-return" or "succession" or "shingles" or "trail-family" or "harbour" or "solo-harbour" or "freight" or "river-orders" or "solo-orders" or "cart-day" or "long-cast" or "after-work" or "neighbour-help" or "first-gathering" or "warehouse-chests" or "place-hall" or "meadow" or "meadow-map" or "crops" or "work-menu" or "dock" or "red-door" or "ember-turnips" or "boulders" or "reeling" or "carry-fish" or "village-help" or "scenarios" or "friends" or "trace-supply" or "shortcut" or "mill-rounds" or "targets" or "gem-mine" or "mine-header" or "lessons" or "energy") && Screen.width<=900 && Screen.height<=900;
#else
                return false;
#endif
            }
        }

        sealed class PaceDial : VisualElement
        {
            int lit;
            public void SetPace(float pace)
            {
                int ticks=RoundToInt(Clamp01(pace)*32);
                if(lit==ticks) return;
                lit=ticks;
                MarkDirtyRepaint();
            }

            public PaceDial() => generateVisualContent+=context=>
            {
                var pen=context.painter2D;
                var centre=contentRect.center;
                for(int i=0;i<32;i++)
                {
                    if(i>=lit && i%4!=0) continue;
                    float angle=i*PI/16;
                    var ray=new Vector2(Sin(angle),-Cos(angle));
                    bool cardinal=i%8==0;
                    Color accent=i<16 ? new Color32(131,215,193,255) : Gold;
                    if(i%8==4)
                    {
                        var gem=centre+ray*48;
                        pen.fillColor=i<lit ? accent : new Color32(51,146,153,255);
                        pen.BeginPath();
                        pen.MoveTo(gem+Vector2.up*4);
                        pen.LineTo(gem+Vector2.right*3.5f);
                        pen.LineTo(gem+Vector2.down*4);
                        pen.LineTo(gem+Vector2.left*3.5f);
                        pen.ClosePath();
                        pen.Fill();
                        continue;
                    }
                    pen.lineWidth=cardinal ? 3 : 2;
                    pen.strokeColor=i<lit ? accent : Brass;
                    pen.BeginPath();
                    pen.MoveTo(centre+ray*(cardinal ? 44 : 47));
                    pen.LineTo(centre+ray*51);
                    pen.Stroke();
                }
            };
        }

        sealed class PaceCrown : VisualElement
        {
            public PaceCrown() => generateVisualContent+=context=>
            {
                var pen=context.painter2D;
                pen.fillColor=Ink;
                pen.strokeColor=Brass;
                pen.lineWidth=1.6f;
                pen.BeginPath();
                pen.MoveTo(new Vector2(13,60));
                pen.BezierCurveTo(new Vector2(14,32),new Vector2(-4,19),new Vector2(11,11));
                pen.BezierCurveTo(new Vector2(38,-1),new Vector2(94,-1),new Vector2(121,11));
                pen.BezierCurveTo(new Vector2(136,19),new Vector2(118,32),new Vector2(119,60));
                pen.ClosePath();
                pen.Fill();
                pen.Stroke();
            };
        }

        sealed class PaceWord : UnityEngine.UIElements.Label { }

        void PaceCaption(Vector2 centre)
        {
            var bounds=new Rect(centre.x-66,centre.y-89,132,60);
            zones.Add(bounds);
            Visual<PaceCrown>(bounds);
            void Word(string text,float x,float y,float tilt)
            {
                var word=Visual<PaceWord>(new Rect(centre.x+x-28,centre.y+y-11,56,22));
                word.style.unityFont=titleFont;
                word.style.unityTextAlign=TextAnchor.MiddleCenter;
                word.style.fontSize=12;
                word.style.color=Gold;
                word.style.rotate=new Rotate(new Angle(tilt));
                word.text=text;
            }
            Word("Double-",runningBoot ? -31 : -29,-69,-10);
            Word("tap to",runningBoot ? 5 : 7,-72,1);
            Word(runningBoot ? "walk" : "run",37,-68,12);
        }

        void WalkControls()
        {
            if(!TouchControls) return;
            var c=StickCentre;
            // Fit the larger cap within the rim without shortening the input throw.
            var knob=steering ? c+thumb*(23f/36f) : c;
            float pace=steering && panel==Panel.Map ? stickPace : 0;
            Rect Disc(Vector2 p,float r) => new Rect(p.x-r,p.y-r,2*r,2*r);
            bool outdoor=panel==Panel.Map && town.GuidingHero;
            if(outdoor) PaceCaption(c);
            Outline(Disc(c,59),Ink,Brass,59,1.6f);
            Visual<PaceDial>(Disc(c,55)).SetPace(pace);
            Outline(Disc(knob,34),new Color32(20,54,67,255),pace>Town.WalkInput ? Gold : Brass,34,1.6f);
            if(!outdoor)
            {
                Picture(Disc(knob,23),walkingBoot);
                return;
            }
            float pulse=reduced ? 0 : Sin(PI*Clamp01((Time.unscaledTime-bootPulse)/.24f));
            if(pulse>0) Outline(Disc(c,53+pulse*5),Color.clear,Gold,58,1);
            float half=runaPaces.width*.5f;
            Sprite(Disc(knob,29+2*pulse),runaPaces,new Rect(runningBoot ? half : 0,0,half,runaPaces.height));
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

        bool Dismiss(Rect hit,string caption=null)
        {
            var c=hit.center;
            bool hover=hit.Contains(pointer) && !Input.touchSupported;
            Box(new Rect(c.x-17,c.y-17,34,34),Brass,17);
            Box(new Rect(c.x-15,c.y-15,30,30),hover?Moss:Pine,15);
            Mark(c,true,true);
            return ActionAt(hit,caption);
        }

        bool ZoomKey(float x,float y,bool plus)
        {
            var hit=new Rect(x,y,60,44);
            Inset(new Rect(x+3,y+3,54,38),hit.Contains(pointer)?Moss:Pine);
            Mark(hit.center,plus);
            return ActionAt(hit);
        }

        void ServiceIcon(float x,float y,Drawer group)
        {
            if(group==Drawer.Land) ActionIcon(x,y,44,MarkArt.Sapling);
            else if(group==Drawer.Explore) ActionIcon(x,y,44,MarkArt.Compass);
            else Emblem(x,y,44,group==Drawer.View ? 14 : VillageTile(MapCommand.More));
        }

        void Orders()
        {
            bool resident=Personal, home=resident && town.FoundedVillage && town.GuidingHero;
            bool root=drawer==Drawer.Root;
            float height=drawer switch {
                Drawer.Root=>WalkingHud ? 116 : resident ? 392 : 314,
                Drawer.Land=>230, Drawer.Life=>home ? 230 : 176, _=>176
            };
            float x=narrow ? (W-328)/2 : W-348,y=H-height-17;
            HudPanel(x-8,y-5,344,height+12,49);
            string title=drawer switch {
                Drawer.Land=>"Land and trees", Drawer.Life=>"Village life",
                Drawer.Explore=>"Explore and trade", Drawer.View=>"View and help",
                _=>resident ? town.Workers[town.Controlled].Name+"’s tools" : "Village services"
            };
            if(resident && root) Portrait(town.Controlled,x+8,y,44);
            else ServiceIcon(x+8,y,drawer);
            Label(x+52,y,root ? 224 : 195,45,title,20,true,Gold);
            if(root)
            {
                if(Dismiss(new Rect(x+280,y,44,44))) { orders=false; return; }
            }
            else if(Button(x+248,y,78,"Back",size:16)) { drawer=Drawer.Root; return; }
            y+=52;
            void ToolSlot(int slot,PlotKind kind)
            {
                if(Command(x+slot%4*82,y+slot/4*70,kind,GardenTools[(int)kind])) Choose(kind);
            }
            bool Key(int row,int column,string name) => Button(x+4+column*164,y+row*54,156,name,size:16,h:49);
            if(WalkingHud)
            {
                if(Key(0,0,visit.House.PersonalHome ? "Cabin" : "Build chest")) { orders=false; StartChestPlan(); }
                if(Key(0,1,"Outside")) { orders=false; Back(); }
                return;
            }
            bool Group(int row,Drawer next,string name,string hint)
            {
                var r=new Rect(x+4,y+row*66,320,61);
                Box(r,r.Contains(pointer) ? Moss : Pine,13);
                ServiceIcon(x+10,r.y+9,next);
                var old=alignment;
                alignment=TextAnchor.MiddleLeft;
                Label(x+60,r.y+4,241,26,name,18,true,Gold);
                Label(x+60,r.y+29,241,26,hint,15);
                alignment=old;
                Label(x+292,r.y,30,61,"›",24,true,Gold);
                if(!ActionAt(r,name)) return false;
                drawer=next;
                return true;
            }
            if(drawer==Drawer.Land)
            {
                ToolSlot(0,PlotKind.Sapling);
                ToolSlot(1,PlotKind.Fell);
                ToolSlot(2,PlotKind.Flowers);
                ToolSlot(3,PlotKind.Fence);
                ToolSlot(4,PlotKind.Stone);
                ToolSlot(5,PlotKind.Clear);
                Label(x+165,y+73,162,60,"Choose a tool, then preview a spot.",15);
                return;
            }
            if(drawer==Drawer.View)
            {
                if(Key(0,0,resident ? "Find me" : "Home"))
                {
                    if(!resident) Centre();
                    else { framingResident=true; zoom=PersonalZoom; Choose(PlotKind.Walk); }
                    return;
                }
                if(Key(0,1,"Tutorials")) { Open(Panel.Tutorials); return; }
                if(ZoomKey(x,y+60,false)) Magnify(.8f);
                Label(x+64,y+60,200,44,"Zoom",17,true,Gold);
                if(ZoomKey(x+268,y+60,true)) Magnify(1.25f);
                return;
            }
            if(drawer==Drawer.Explore)
            {
                if(Key(0,0,"Adventure map")) { OpenAtlas(); return; }
                if(Key(0,1,"Trading post")) { ShowPost(); return; }
                if(town.FoundedVillage && town.SnowGift!=SnowOffer.None)
                {
                    if(Button(x+4,y+55,320,"Snowstead trade",town.SnowTrade.Offer!=Good.None,size:16,h:49))
                        Open(Panel.SnowTrade);
                }
                else Label(x+4,y+55,320,54,"Scout the far bank or check market prices.",16);
                return;
            }
            if(drawer==Drawer.Life)
            {
                if(Key(0,0,"Daily life")) { Open(Panel.Daily); return; }
                if(!resident)
                {
                    if(Key(0,1,"Buildings")) { Open(Panel.Buildings); return; }
                    if(Button(x+4,y+55,320,"Decorate",size:16,h:49)) DecorateMode();
                    return;
                }
                if(Key(0,1,"Mayor")) { Open(Panel.Mayor); return; }
                if(Key(1,0,"Trading post")) { ShowPost(); return; }
                if(home)
                {
                    if(Key(1,1,"Lantern Inn")) { ShowInnPage(InnPage.Door); return; }
                    if(Key(2,0,"My supper")) { trailPage=TrailPage.Table; Open(Panel.PersonalMeals); return; }
                    if(Key(2,1,"Journal")) ShowInnPage(InnPage.Journal);
                }
                else if(Key(1,1,"Rumours")) ReadRumour();
                return;
            }
            if(resident)
            {
                ToolSlot(0,PlotKind.Walk);
                if(Command(x+82,y,PlotKind.Gather,"Gather",false)) { SeedChoice(PlotKind.Gather); return; }
                if(Command(x+164,y,PlotKind.Plant,"Sow",false)) { SuggestPlot(); return; }
                ToolSlot(3,PlotKind.Harvest);
                var fisher=town.Workers[town.Controlled];
                bool casting=fisher.Task==Work.Fishing;
                if(Button(x+4,y+72,320,casting ? "Cancel fishing" : $"Fish once  ·  Skill {fisher.FishingSkill}/3",size:16,h:47))
                {
                    if(casting) town.StopFishing();
                    else if(town.FishFromShore()) Choose(PlotKind.Walk);
                    else Notice(fisher.Task==Work.Manual ? "Explore closer to a riverbank" : "Finish delivery first");
                    orders=false;
                    return;
                }
                y+=129;
                if(Group(0,Drawer.Land,"Land and trees","Plant, cut, decorate or clear")) return;
                if(Group(1,Drawer.Life,"Village life",home ? "Meals, visits, trade and mayor" : "Trade, neighbours and mayor")) return;
            }
            else
            {
                if(Key(0,0,"Research")) { OpenKnowledge(); return; }
                if(Key(0,1,"Mayor")) { Open(Panel.Mayor); return; }
                y+=57;
                if(Group(0,Drawer.Life,"Village life","Buildings, daily life and decor")) return;
                if(Group(1,Drawer.Explore,"Explore and trade","Adventure map and prices")) return;
            }
            Group(2,Drawer.View,"View and help",resident ? "Find me, zoom and tutorials" : "Home, zoom and tutorials");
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
