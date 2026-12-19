using System;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    // The title and settlement use one camera and one live simulation.
    public sealed partial class ValleyGame : MonoBehaviour
    {
        enum Panel { Map, Title, Settings, StartOver, Construct, Buildings, People, Goods, Guide, Quit, Remove }
        enum Tool { Inspect, Place, Road }
        Panel panel = Panel.Title, returnPanel;
        Tool tool;
        Town town;
        ValleyWorld world;
        ValleySave saved;
        Kind blueprint;
        int site=-1, follow=-1, page, speed=1;
        float age, nextSave, toastUntil;
        string toast="";
        bool paused, tip, reduced, reverse, debug;
        bool music, nature;
        Vector2Int? roadStart, target;
        float zoom;
        Camera back;
        bool playing => town!=null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (!FindFirstObjectByType<ValleyGame>()) new GameObject("Beyond the Hills").AddComponent<ValleyGame>();
        }

        void Awake()
        {
            Application.targetFrameRate=60;
            if (!FindFirstObjectByType<AudioListener>()) gameObject.AddComponent<AudioListener>();
            back=gameObject.AddComponent<Camera>();
            back.cullingMask=0;
            back.clearFlags=CameraClearFlags.SolidColor;
            back.backgroundColor=Pine;
            LoadArt();
            music=PlayerPrefs.GetInt("music",1)!=0;
            nature=PlayerPrefs.GetInt("nature",1)!=0;
            reduced=PlayerPrefs.GetInt("less-motion",0)!=0;
            reverse=PlayerPrefs.GetInt("reverse",0)!=0;
            StartProofIfRequested();
            saved=ValleySave.Load();
        }

        void StartValley(ValleySave restore=null)
        {
            ClearScene();
            back.enabled=false;
            town=restore?.Town ?? new Town();
            // Restoring hands the loaded object to the live simulation. Keep an independent checkpoint.
            if(restore!=null) saved=ValleySave.Load();
            world=new GameObject("Valley").AddComponent<ValleyWorld>();
            world.Init(town);
            world.BeginAtmosphere();
            if (restore!=null) { world.Focus(restore.X,restore.Z); world.Size=restore.Size; }
            gardenTool=PlotKind.Walk;
            gardenCell=null;
            zoom=world.Size;
            age=restore?.Seconds ?? 0;
            nextSave=age+60;
            speed=1;
            paused=false;
            tip=PlayerPrefs.GetInt("tips",1)==1;
            Map();
            if(restore!=null) Notice("Valley restored");
        }

        void ClearScene()
        {
            if(world) { world.gameObject.SetActive(false); Destroy(world.gameObject); }
            town=null;
            follow=site=-1;
            toast="";
            back.enabled=true;
        }

        bool Save()
        {
            if(!playing) return false;
            var slot=new ValleySave { Town=town, X=world.Centre.x, Z=world.Centre.y, Size=world.Size, Seconds=age };
            if(!slot.Write()) { Notice("Could not save. Check local storage."); return false; }
            saved=ValleySave.Load();
            nextSave=age+60;
            return true;
        }

        void OnApplicationPause(bool hidden) { if(hidden && playing && !proof) Save(); }
        void OnApplicationQuit() { if(playing && !proof) Save(); }
        void Notice(string s) { toast=s; toastUntil=Time.unscaledTime+3.4f; }
        void Open(Panel p) { more=false; panel=p; page=0; dragging=false; }
        void Map()
        {
            Open(Panel.Map);
            tool=Tool.Inspect;
            roadStart=target=null;
            world.HidePreview();
        }

        void Settings() { returnPanel=panel; Open(Panel.Settings); }
        void Back()
        {
            if(more) { more=false; return; }
            if(panel==Panel.Settings || panel==Panel.StartOver || panel==Panel.Quit) Open(returnPanel);
            else if(!playing) Open(Panel.Title);
            else if(panel!=Panel.Map || tool!=Tool.Inspect) Map();
            else if(Personal) Village();
            else if(site!=-1 || follow!=-1) Deselect();
            else Settings();
        }

        void Deselect() { follow=site=-1; }
        void Centre()
        {
            Map();
            Deselect();
            zoom=7.5f;
            world.Focus(0,0);
        }

        void SelectSite(int index,bool focus)
        {
            Map(); Deselect();
            site=index;
            Site s=town.Sites[index];
            if(focus) world.Focus(s.X,s.Z);
        }

        void SelectWorker(int index)
        {
            Map(); Deselect();
            follow=index;
        }

        float Aspect => Screen.width/(float)Screen.height;
        float PersonalZoom => Max(2.45f,1.85f/Aspect);
        PlotKind gardenTool;
        Vector2Int? gardenCell;
        bool Personal => playing && town.Controlled>=0;

        void PlayAs()
        {
            if(!town.TakeControl(follow)) { Notice("Choose an available villager."); return; }
            Deselect();
            gardenTool=PlotKind.Walk;
            gardenCell=null;
            zoom=PersonalZoom;
            paused=false;
            speed=1;
            var w=town.Workers[town.Controlled];
            world.Focus(w.X+.55f,w.Z-.55f);
            Notice("Tap to walk. Choose Plant to start a garden.");
        }

        void Village()
        {
            more=false;
            town.ReleaseControl();
            gardenCell=null;
            world.GardenCursor(0,0,false);
            zoom=7.5f;
            toast="";
        }

        void FrameGarden(Vector2Int spot)
        {
            gardenCell=spot;
            world.GardenCursor(spot.x,spot.y,true);
            // Leave room for the enlarged picker on the left.
            int x=Town.Parent(Town.GardenStart(spot.x))+Town.Parcel/2;
            int z=Town.Parent(Town.GardenStart(spot.y))+Town.Parcel/2;
            if(narrow)
            {
                zoom=Max(3f,2.38f/Aspect);
                float below=zoom*Min(.52f,315/H);
                world.Focus(x-below,z+below);
            }
            else
            {
                zoom=2.55f;
                world.Focus(x-.65f,z-1.15f);
            }
        }

        void Tend(Vector2Int cell)
        {
            gardenCell=cell;
            world.GardenCursor(cell.x,cell.y,true);
            Notice(town.Tend(cell.x,cell.y,gardenTool));
        }

        void PlaceMode(Kind kind)
        {
            Map(); Deselect();
            blueprint=kind;
            tool=Tool.Place;
        }

        void RoadMode()
        {
            Map(); Deselect();
            tool=Tool.Road;
        }

        void Update()
        {
            if(proof) { ProofStep(); return; }
            if(Input.GetKeyDown(KeyCode.Escape)) Back();
            if(panel==Panel.Title && Input.GetKeyDown(KeyCode.Return)) StartValley(saved);
            if(panel!=Panel.Map || !playing) return;
            if(Personal && (Input.GetKeyDown(KeyCode.B) || Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.Home))) Village();
            if(Input.GetKeyDown(KeyCode.B)) Open(Panel.Construct);
            if(Input.GetKeyDown(KeyCode.G)) Open(Panel.Goods);
            if(Input.GetKeyDown(KeyCode.R)) RoadMode();
            if(Input.GetKeyDown(KeyCode.Home)) Centre();
            if(Input.GetKeyDown(KeyCode.Space)) paused=!paused;
            if(Input.GetKeyDown(KeyCode.F3)) debug=!debug;
            if(Input.GetKeyDown(KeyCode.F5) && Save()) Notice("Valley saved");
            if(panel!=Panel.Map) return;
            InputMap();
            Advance(Min(.25f,Time.unscaledDeltaTime));
        }

        // Keep fades responsive while a panel has paused the simulation.
        void LateUpdate()
        {
            if (playing) world.UpdateAtmosphere(Min(.1f,Time.unscaledDeltaTime),reduced,music,nature);
        }

        void Advance(float dt)
        {
            float seconds=paused ? 0 : dt*speed;
            bool had=town.Recipe;
            bool walking=Personal && town.HasTarget && town.Tool==PlotKind.Walk;
            if(seconds>0) town.Tick(seconds);
            age+=seconds;
            if(!proof && age>=nextSave) { nextSave=age+60; Save(); }
            if(!had && town.Recipe) Notice("Four loaves delivered! Biscuits unlocked at the bakery.");
            float blend=reduced ? 1 : 1-Exp(-dt*12);
            world.Size=Lerp(world.Size,zoom,blend);
            if(follow>=0)
            {
                var point=new Vector2(town.Workers[follow].X,town.Workers[follow].Z);
                var next=Vector2.Lerp(world.Centre,point,blend);
                world.Focus(next.x,next.y);
            }
            if(walking && !dragging)
            {
                var walker=town.Workers[town.Controlled];
                var next=Vector2.Lerp(world.Centre,new Vector2(walker.X+.55f,walker.Z-.55f),blend);
                world.Focus(next.x,next.y);
            }
            world.Refresh(paused ? 0 : dt,reduced);
        }

        Vector2 press,last;
        bool dragging, pinching;
        void InputMap()
        {
            if(Input.touchCount>=2)
            {
                Touch a=Input.GetTouch(0),b=Input.GetTouch(1);
                float span=(a.position-b.position).magnitude;
                if(pinching && span>20) Magnify(span/Max(20,(a.position-b.position-a.deltaPosition+b.deltaPosition).magnitude));
                pinching=true; dragging=false; return;
            }
            if(pinching) { if(Input.touchCount==0) pinching=false; return; }
            Vector2 point=Input.mousePosition;
            bool hud=OverInterface(point);
            if(Input.GetMouseButtonDown(0) && !hud)
            {
                more=false;
                press=last=point;
                dragging=true;
            }
            if(dragging && Input.GetMouseButton(0) && Vector2.Distance(point,press)>6*scale)
            {
                follow=-1;
                world.Pan(point-last);
                last=point;
            }
            if(Input.GetMouseButtonUp(0))
            {
                if(dragging && !hud && Vector2.Distance(press,point)<9*scale) Pick(point);
                dragging=false;
            }
            if(!hud && Input.mouseScrollDelta.y!=0)
                Magnify(Pow(1.13f,Clamp(Input.mouseScrollDelta.y,-3,3)*(reverse ? -1 : 1)));
            if(Input.GetMouseButtonDown(1)) Back();
            if(Personal && gardenTool!=PlotKind.Walk && !hud && !Input.touchSupported && !dragging)
            {
                var at=world.GroundAt(point);
                world.GardenCursor(Town.Fine(at.x),Town.Fine(at.y),true);
            }
            if(tool!=Tool.Inspect)
            {
                var cell=target ?? Anchor(world.GroundAt(point));
                bool valid=tool==Tool.Place ? town.CanPlace(blueprint,cell.x,cell.y) : town.CanRoad(cell.x,cell.y);
                if(Input.touchSupported && !target.HasValue && !roadStart.HasValue) world.HidePreview();
                else world.Preview(cell.x,cell.y,tool==Tool.Place ? blueprint : Kind.Hall,valid);
            }
        }

        void Magnify(float factor)
        {
            zoom=Clamp(zoom/factor,Personal ? .75f : 2.4f,24);
            if(Personal && zoom>=Max(4,3.15f/Aspect)) Village();
        }
        static Vector2Int Anchor(Vector2 at) =>
            new Vector2Int(Town.Parent(Town.Fine(at.x)),Town.Parent(Town.Fine(at.y)));

        void Pick(Vector2 point)
        {
            Vector2 at=world.GroundAt(point);
            var cell=Anchor(at);
            if(Personal)
            {
                if(gardenTool==PlotKind.Walk)
                {
                    Notice(town.MoveTo(cell.x,cell.y));
                }
                else
                {
                    var spot=new Vector2Int(Town.Fine(at.x),Town.Fine(at.y));
                    if(Input.touchSupported)
                    {
                        FrameGarden(spot);
                        Notice("Tap a square in the garden panel.");
                    }
                    else Tend(spot);
                }
                return;
            }
            if(tool==Tool.Place)
            {
                target=cell;
                if(!town.CanPlace(blueprint,cell.x,cell.y)) Notice("Choose a clear yard away from gardens, buildings and water.");
                return;
            }
            if(tool==Tool.Road)
            {
                if(!town.CanRoad(cell.x,cell.y)) { Notice("Choose open ground, a gate or the bridge."); return; }
                if(!roadStart.HasValue) roadStart=cell;
                else target=cell;
                return;
            }
            float px=Screen.height/(2*world.Size);
            Vector2 ScreenPoint(float x,float z,float h) => world.View.WorldToScreenPoint(world.Ground(x,z)+world.View.transform.up*h);
            float best=Max(14*scale,px*.45f);
            int found=-1;
            for(int i=0;i<town.Workers.Count;i++)
            {
                float d=Vector2.Distance(world.WorkerPoint(i),point);
                if(d<best) { best=d; found=i; }
            }
            if(found>=0) { SelectWorker(found); return; }
            best=1.65f*px;
            for(int i=0;i<town.Sites.Count;i++)
            {
                var s=town.Sites[i];
                float d=Vector2.Distance(ScreenPoint(s.X,s.Z,s.Complete ? 1.15f : .45f),point);
                if(d<best) { best=d; found=i; }
            }
            if(found>=0) SelectSite(found,false); else Deselect();
        }

        void ConfirmTool()
        {
            if(!target.HasValue) return;
            var p=target.Value;
            if(tool==Tool.Place && town.Place(blueprint,p.x,p.y)) SelectSite(town.Sites.Count-1,false);
            else if(tool==Tool.Road && roadStart.HasValue)
            {
                var start=roadStart.Value;
                float before=town.TravelTime(start.x,start.y,p.x,p.y);
                if(town.BuildRoad(start.x,start.y,p.x,p.y))
                {
                    Notice($"Road laid   •   Travel {before:0.0}s to {town.TravelTime(start.x,start.y,p.x,p.y):0.0}s");
                    Map();
                }
                else { Notice("Avoid buildings and gardens. Cross at the bridge."); roadStart=target=null; }
            }
        }
    }
}
