using System;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    // The title, settlement and expedition use one camera and one live simulation.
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
        bool paused, tip, trackingHero, hero, reduced, reverse, debug;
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
            back=gameObject.AddComponent<Camera>();
            back.cullingMask=0;
            back.clearFlags=CameraClearFlags.SolidColor;
            back.backgroundColor=Pine;
            LoadArt();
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
            if (restore!=null) { world.Focus(restore.X,restore.Z); world.Size=restore.Size; }
            zoom=world.Size;
            age=restore?.Seconds ?? 0;
            nextSave=age+60;
            speed=1;
            paused=false;
            tip=PlayerPrefs.GetInt("tips",1)==1;
            Map();
            if(town.Journey==Journey.Fight) { paused=true; SelectHero(); }
            if(restore!=null) Notice("Valley restored");
        }

        void ClearScene()
        {
            if(world) { world.gameObject.SetActive(false); Destroy(world.gameObject); }
            town=null;
            follow=site=-1;
            hero=trackingHero=false;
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
        void Open(Panel p) { panel=p; page=0; dragging=false; }
        void Map()
        {
            Open(Panel.Map);
            tool=Tool.Inspect;
            roadStart=target=null;
            world.Preview(0,0,0,false);
        }

        void Settings() { returnPanel=panel; Open(Panel.Settings); }
        void Back()
        {
            if(panel==Panel.Settings || panel==Panel.StartOver || panel==Panel.Quit) Open(returnPanel);
            else if(!playing) Open(Panel.Title);
            else if(panel!=Panel.Map || tool!=Tool.Inspect) Map();
            else if(site!=-1 || hero || follow!=-1) Deselect();
            else Settings();
        }

        void Deselect() { follow=site=-1; hero=trackingHero=false; }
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

        void SelectHero()
        {
            Map(); Deselect();
            trackingHero=hero=true;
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
            if(town.Journey==Journey.Fight && !hero && !paused) { paused=true; SelectHero(); }
            if(Input.GetKeyDown(KeyCode.B)) Open(Panel.Construct);
            if(Input.GetKeyDown(KeyCode.G)) Open(Panel.Goods);
            if(Input.GetKeyDown(KeyCode.R)) RoadMode();
            if(Input.GetKeyDown(KeyCode.H)) SelectHero();
            if(Input.GetKeyDown(KeyCode.Home)) Centre();
            if(Input.GetKeyDown(KeyCode.Space)) paused=!paused;
            if(Input.GetKeyDown(KeyCode.F3)) debug=!debug;
            if(Input.GetKeyDown(KeyCode.F5) && Save()) Notice("Valley saved");
            if(panel!=Panel.Map) return;
            InputMap();
            Advance(Min(.25f,Time.unscaledDeltaTime));
        }

        void Advance(float dt)
        {
            float seconds=paused ? 0 : dt*speed;
            var prior=town.Journey;
            bool had=town.Recipe;
            if(seconds>0) town.Tick(seconds);
            age+=seconds;
            if(!proof && age>=nextSave) { nextSave=age+60; Save(); }
            if(prior!=town.Journey)
            {
                if(town.Journey==Journey.Fight) { speed=1; paused=true; SelectHero(); Notice("Battle paused. Strike, then resume."); }
                if(town.Journey==Journey.Bank) Notice("The crossing is guarded. Bring provisions.");
                if(town.Journey==Journey.Mill) Notice("Recipe found! Return to the hall to share it.");
                if(town.Journey==Journey.Peak) Notice("You reached the lookout. Your valley is still growing.");
                if(town.Journey==Journey.Home && !had && town.Recipe) Notice("New recipe at the bakery: trail biscuits");
                if(town.Journey==Journey.Returning && town.Hearts==0) Notice("Retreating to safety. Try food or dodge the next blow.");
            }
            float blend=reduced ? 1 : 1-Exp(-dt*12);
            world.Size=Lerp(world.Size,zoom,blend);
            if(follow>=0 || trackingHero)
            {
                var point=trackingHero ? new Vector2(town.HeroX,town.HeroZ) : new Vector2(town.Workers[follow].X,town.Workers[follow].Z);
                var next=Vector2.Lerp(world.Centre,point,blend);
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
                press=last=point;
                dragging=true;
            }
            if(dragging && Input.GetMouseButton(0) && Vector2.Distance(point,press)>6*scale)
            {
                follow=-1; trackingHero=false;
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
            if(tool!=Tool.Inspect)
            {
                var cell=target ?? Vector2Int.RoundToInt(world.GroundAt(point));
                bool valid=tool==Tool.Place ? town.CanPlace(blueprint,cell.x,cell.y) : InBounds(cell);
                world.Preview(cell.x,cell.y,tool==Tool.Place ? 3 : 1,valid);
            }
        }

        void Magnify(float factor) => zoom=Clamp(zoom/factor,2.4f,16);
        bool InBounds(Vector2Int p) => p.x>=-11 && p.x<=7 && Abs(p.y)<=9;

        void Pick(Vector2 point)
        {
            Vector2 at=world.GroundAt(point);
            var cell=Vector2Int.RoundToInt(at);
            if(tool==Tool.Place)
            {
                target=cell;
                if(!town.CanPlace(blueprint,cell.x,cell.y)) Notice("Choose open meadow west of the bridge.");
                return;
            }
            if(tool==Tool.Road)
            {
                if(!InBounds(cell)) { Notice("Stay within the settlement."); return; }
                if(!roadStart.HasValue) roadStart=cell;
                else target=cell;
                return;
            }
            float px=Screen.height/(2*world.Size);
            Vector2 ScreenPoint(float x,float z,float h) => world.View.WorldToScreenPoint(world.Ground(x,z)+world.View.transform.up*h);
            if((point-ScreenPoint(town.HeroX,town.HeroZ,.65f)).magnitude<Max(15*scale,px*.52f) || at.x>=7.4f)
            { SelectHero(); return; }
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
                else { Notice("Road crosses a building. Pick new endpoints."); roadStart=target=null; }
            }
        }
    }
}
