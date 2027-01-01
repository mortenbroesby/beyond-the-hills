using System;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    // The title and settlement use one camera and one live simulation.
    public sealed partial class ValleyGame : MonoBehaviour
    {
#if VALLEY_PROOF || (VALLEY_PROFILE && !UNITY_EDITOR)
        bool proof;
#else
        bool proof => false;
#endif

        enum Tool { Inspect, Place, Square, Bonfire, Road, Landscape, Decorate, Bridge, Field, Poles, Wind, Machinery }
        enum Panel { Map, Missions, LanternNight, Enclosure, MeadowMap, FreeTime, Planner, Title, Landscapes, Journey, Setup, Tutorials, Settings, Lighting, StartOver, Construct, Buildings, People, Ledger, Overview, Projects, Supplies, Trends, Goods, Bread, Chain, Roadmap, Quit, Remove, Pack, Chest, Mayor, Gathering, Requests, Restorations, Forge, Mine, Room, Cave, CaveBook, Rumour, SnowTrade, Daily, Suppers, Square, Families, Growth, Trades, Post, Knowledge, Smoking, StaveHall, Food, PersonalMeals, Lantern, Friends, Power, Landmark, Hints }
        Panel panel = Panel.Title;
        Tool tool;
        Town town;
        ValleyWorld world;
        ValleySave saved;
        Kind blueprint;
        int planFacing;
        int site=-1, follow=-1, page, speed=1;
        float age, nextSave, toastUntil;
        string toast="";
        bool paused, reduced, reverse, debug;
        bool music, nature;
        static string MusicKey => ValleySave.EditorScope+"music";
        static string NatureKey => ValleySave.EditorScope+"nature";
        static string MotionKey => ValleySave.EditorScope+"less-motion";
        static string TrailTimeKey => ValleySave.EditorScope+"trail-time";
        static string ReverseKey => ValleySave.EditorScope+"reverse";
        Vector2Int? roadStart, target;
        float zoom;
        Camera back;
        bool playing => town!=null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (!FindFirstObjectByType<ValleyGame>()) new GameObject("Beyond the Hills").AddComponent<ValleyGame>();
        }

#if VALLEY_PROOF
        enum Trial { None, Family, Winter, Hall, Crossing, BreadA, BreadB, Joinery, River, Space, Guest }
        Trial trial;
        bool TrialActive => trial!=Trial.None;
#else
        bool TrialActive => false;
#endif
        bool temporary;
        static ValleyLight ReadLighting(string key) =>
            (ValleyLight)PlayerPrefs.GetInt(key,(int)ValleyLight.All) & ValleyLight.All;

        void Awake()
        {
            Application.targetFrameRate=60;
            if (!FindFirstObjectByType<AudioListener>()) gameObject.AddComponent<AudioListener>();
            back=gameObject.AddComponent<Camera>();
            back.cullingMask=0;
            back.clearFlags=CameraClearFlags.SolidColor;
            back.backgroundColor=Pine;
            LoadControls();
            music=PlayerPrefs.GetInt(MusicKey,1)!=0;
            nature=PlayerPrefs.GetInt(NatureKey,1)!=0;
            lightOptions=ReadLighting(LightingKey);
            reduced=PlayerPrefs.GetInt(MotionKey,0)!=0;
            showTrailTime=PlayerPrefs.GetInt(TrailTimeKey,0)!=0;
            reverse=PlayerPrefs.GetInt(ReverseKey,0)!=0;
#if VALLEY_PROOF
            StartProofIfRequested();
#elif VALLEY_PROFILE && !UNITY_EDITOR
            StartProfile();
#endif
            introducePace=proof || !PlayerPrefs.HasKey(PaceSeenKey);
            hints=PlayerPrefs.GetInt(HintsKey,0)!=0;
            saved=ValleySave.Load();
#if UNITY_WEBGL && !UNITY_EDITOR
            if(Application.absoluteURL.Split('#')[0].EndsWith("?red-door",StringComparison.Ordinal)) OpenRedDoor();
#else
            if(Array.IndexOf(Environment.GetCommandLineArgs(),"-redDoor")>=0) OpenRedDoor();
#endif
        }

        void StartValley(ValleySave restore,Town fresh=null)
        {
            ClearScene();
            runningBoot=false;
            trailPage=TrailPage.Walk;
            back.enabled=false;
            overview=restore?.Overview ?? false;
            town=restore?.Town ?? fresh;
            heardMarket=town.MarketOpen ? town.Day : 0;
            // Restoring hands the loaded object to the live simulation. Keep an independent checkpoint.
            if(restore!=null) saved=temporary ? ValleySave.Parse(JsonUtility.ToJson(restore),true) : ValleySave.Load();
            world=new GameObject("Valley").AddComponent<ValleyWorld>();
            world.Lighting=lightOptions;
#if UNITY_WEBGL && !UNITY_EDITOR
            world.RequestScenery=SceneryDetail;
#endif
            world.Init(town);
            PrepareSkiff();
            DetailLandscape();
            world.BeginAtmosphere();
            if (restore!=null) { world.Focus(restore.X,restore.Z); world.Size=restore.Size; }
            choosingWork=previewNext=false;
            gardenTool=PlotKind.Walk;
            seed=Crop.Wheat;
            choosingCrop=false;
            gardenCell=null;
            zoom=world.Size;
            age=restore?.Seconds ?? 0;
            nextSave=age+60;
            framingResident=framingHall=false;
            speed=1;
            paused=false;
            liftPointer=null;
            if(town.FightingFish) town.Pulling=false;
            Map();
            if(restore?.ChoosingMayor==true) Open(Panel.Planner);
            else if(town.Cave.Active) ShowExpedition(true);
            else if(town.Depth>0) Open(Panel.Mine);
            else if(restore==null)
            {
                if(town.Controlled<0)
                {
                    overview=true;
                    Centre();
                    if(town.OldWorks==Restoration.All && town.Day==1)
                    {
                        world.Focus(-2,-1.5f);
                        zoom=Min(24,Max(9,8.35f/Aspect));
                    }
                }
                else FocusResident(true);
                world.Size=zoom;
            }
        }

        void ClearScene()
        {
            EndFilm();
            if(openingBell) openingBell.Stop();
            if(visit!=null) { if(!ManagingBuilding) world.ShowOutside(); visit=null; }
            if(world) { world.gameObject.SetActive(false); Destroy(world.gameObject); }
            if(chart) Destroy(chart);
            if(chartGrid) Destroy(chartGrid);
            if(chartPaint) Destroy(chartPaint);
            chart=null;
            chartGrid=null;
            chartPaint=null;
            mapHud=null;
            hudLayer?.Clear();
            siteLayer?.Clear();
            ClearWorldChoice();
            requested=default;
            town=null;
            bridgeAdvice=null;
            Deselect();
            toast="";
            fieldResult="";
            back.enabled=true;
        }

#if VALLEY_PROOF
        void LoadCrowd(bool restart)
        {
            ValleySave.StressSlot=true;
            saved=restart ? null : ValleySave.Load();
            if(saved!=null) StartValley(saved);
            else
            {
                StartValley(null,Town.CrowdedValley());
                world.Size=zoom=12;
                if(Save()) Notice("32 residents · Separate test save");
            }
        }
#endif

        void ReturnToTitle()
        {
            if(!temporary && !Save()) return;
            ClearScene();
            if(temporary || ValleySave.StressSlot)
            {
                temporary=false;
                ValleySave.StressSlot=false;
                saved=ValleySave.Load();
            }
            Open(Panel.Title);
        }

        bool Save()
        {
            if(!playing) return false;
            var slot=new ValleySave { Town=town, ChoosingMayor=panel==Panel.Planner, Overview=overview, X=SaveCentre.x, Z=SaveCentre.y, Size=InFilm ? zoom : panel==Panel.LanternNight ? priorSize : world.Size, Seconds=age };
            var checkpoint=slot.Write(temporary);
            if(checkpoint==null) { Notice("Could not save. Check local storage."); return false; }
            saved=checkpoint;
            nextSave=age+60;
            return true;
        }

        void OnApplicationPause(bool hidden) { if(hidden && playing && !proof) Save(); }
        void OnApplicationQuit() { if(playing && !proof) Save(); }
        void Notice(string s) { toast=s; toastUntil=Time.unscaledTime+3.4f; }
        Panel? breadOrigin;
        Panel scheduleOrigin;
        void Open(Panel p)
        {
            ClearWorldChoice();
            skyMenu=false;
            requested=default;
            benefitWorker=null;
            neighbourPage=-1;
            choosingWork=false;
            draggingList=draggingThumb=false;
            if(p==Panel.Requests) requestFromToday=panel==Panel.Lantern;
            if(p==Panel.Mayor) ReadMayorPriority();
            if(p==Panel.FreeTime) scheduleOrigin=panel is Panel.People or Panel.Mayor or Panel.Room ? panel : Panel.Map;
            if(p==Panel.Ledger) ReadLedger();
            if(p is Panel.Map or Panel.Construct) ledgerReport=Panel.Map;
            if(panel==Panel.Ledger) ledgerReport=p;
            if(p is Panel.Ledger or Panel.People)
            {
                profile=ledgerSite=-1;
                if(panel!=Panel.FreeTime) { peopleOffset=0; rosterFilter=0; }
            }
            if(p==Panel.Growth) growthSpace=town.GrowthSpace();
            if(p==Panel.Restorations) restorationAdvice=town.RestorationAdvice();
            if(p==Panel.Landscapes && panel!=Panel.Journey) { difficulty=Difficulty.Normal; highlands=true; }
            if(p==Panel.Setup) shortFirstYear=false;
            if(p==Panel.Construct && panel!=Panel.Power && !(panel==Panel.Knowledge && researchFromBuild)) BrowsePlans(0);
            if(p==Panel.Goods) goodsGroup=0;
            if(p==Panel.Pack) ResetPack();
            if(p==Panel.Chest) ResetChest();
            if(p==Panel.Forge) ResetCraft();
            steering=false; stickInput=Vector2.zero; ResetPace(); CancelBoot();
            if(p!=Panel.Bread && p!=Panel.Chain && p!=Panel.Food) breadOrigin=null;
            // Food options is a round trip inside a missing stage.
            if(!(panel==Panel.Chain && p==Panel.Food || panel==Panel.Food && p==Panel.Chain))
                chainFromSite=false;
            orders=false; panel=p; page=0; dragging=false;
        }
        void Map()
        {
            if(WalkingInCutaway) WalkOutside();
            Open(Panel.Map);
            if(tool==Tool.Decorate) gardenCell=null;
            if(tool==Tool.Bridge && Personal)
            {
                var centre=world.Feet(town.Workers[town.Controlled])+Headroom;
                world.Size=zoom=PersonalZoom;
                world.Focus(centre.x,centre.y);
            }
            tool=Tool.Inspect;
            painted.Clear();
            placingHall=false;
            roadStart=target=null;
            pinnedBank=null;
            currentWalk=otherWalk=default;
            roadPlan=null;
            alternateBend=false;
            world.HidePreview();
        }

        void Back()
        {
            if(panel==Panel.SnowTrade && Personal) { ReadRumour(Secret.Snowstead); return; }
            if(panel==Panel.Post && districtPage) { ShowPost(orePage); return; }
            if(panel==Panel.LanternNight) { EndLanternNight(); return; }
            if(panel==Panel.Enclosure) { Open(Panel.Lantern); return; }
            if(panel==Panel.Missions) { Map(); return; }
            if(panel==Panel.Map && follow>=0 && workerDetails) { workerDetails=false; return; }
            if(panel==Panel.FreeTime && scheduleOrigin!=Panel.Map) { Open(scheduleOrigin); return; }
            if(panel is Panel.Ledger or Panel.People)
            {
                if(profile>=0) profile=-1;
                else if(ledgerSite>=0) ledgerSite=-1;
                else ReturnToWalk();
                return;
            }
            if(panel==Panel.Families && page>0) { page--; return; }
            if(panel==ledgerReport && panel is Panel.Families or Panel.Overview or Panel.Power or Panel.Projects)
            { Open(Panel.Ledger); return; }
            if(panel==Panel.Planner) return;
            if(GroupedPanel) { CloseDialog(); return; }
            if(skyMenu) { skyMenu=false; return; }
            if(choosingTarget || resourceCell.HasValue || pickedNeighbour!=null) { ClearWorldChoice(); return; }
            if(panel==Panel.Lantern) { LeaveInnPage(); return; }
            if(panel==Panel.PersonalMeals) { trailPage=TrailPage.Walk; ReturnToWalk(); return; }
            if(panel==Panel.Map && trailPage==TrailPage.Found && placingHall) { trailPage=TrailPage.Walk; return; }
            if(WalkingHud && orders) { orders=false; return; }
            if(WalkingHud && choosingWork) { choosingWork=false; return; }
            if(MapControls && MeadowControls && ActionMenu) { BackFromActions(); return; }
            if(panel==Panel.Map && town.SoloJourney && (trailPage!=TrailPage.Walk || target.HasValue)) { CloseTrail(); return; }
            if(panel==Panel.Knowledge && page!=0) { page=0; return; }
            if(panel==Panel.Construct && expandedPlan>=0) { ExpandPlan(-1); return; }
            if(panel==Panel.Knowledge && researchFromBuild) { Open(Panel.Construct); return; }
            if(panel==Panel.CaveBook)
            {
                if(mineHistory.Count>0) { minePage=mineHistory.Pop(); Open(Panel.CaveBook); }
                else Open(Panel.Cave);
                return;
            }
            if(panel==Panel.Cave) { EndExpedition(); return; }
            if(panel==Panel.Smoking) { Open(smokingOrigin); return; }
            if(panel==Panel.Food) { Open(foodOrigin); return; }
            if(panel==Panel.Requests && requestFromToday) { ShowInnPage(InnPage.Journal); return; }
            if(panel is Panel.Gathering or Panel.Requests or Panel.Restorations) { Open(Panel.Mayor); return; }
            if(panel==Panel.StaveHall) { Open(Panel.Projects); page=projectPage; return; }
            if(chainFromSite && panel is Panel.Chain or Panel.Supplies) { Map(); return; }
            if(panel==Panel.Supplies) { Open(Panel.Projects); page=projectPage; return; }
            if(panel==Panel.Projects) { Open(projectPlan.HasValue ? Panel.Map : Panel.Overview); return; }
            if(panel==Panel.Trends) { Open(Panel.Overview); return; }
            if(panel==Panel.Chain) { OpenBread(page); return; }
            if(panel==Panel.Bread && breadOrigin.HasValue)
            {
                Open(breadOrigin.Value);
                if(panel==Panel.Daily) page=ReadinessPage;
                return;
            }
            if(panel==Panel.Bread) { int reportDay=page; Open(Panel.Goods); page=reportDay; return; }
            if(panel==Panel.Roadmap) { Open(roadmapOrigin); return; }
            if(panel==Panel.Pack && smithVisit) { smithVisit=false; return; }
            if(panel==Panel.Pack && (smithChoice!=Kit.None || movingSlot || hallPage || confirmDeposit)) { ResetPack(); return; }
            if(panel is Panel.Setup or Panel.Journey) { Open(Panel.Landscapes); return; }
            if(panel==Panel.Chest && visit!=null) { Open(Panel.Room); return; }
            if(panel==Panel.Map && tool==Tool.Bridge && bridgeForHomes) { Map(); Open(Panel.Growth); return; }
            if(panel==Panel.Growth) { Open(Panel.Families); return; }
            if(panel==Panel.Suppers)
            {
                if(benefitWorker!=null) { benefitWorker=null; return; }
                int group=page/2;
                Open(Panel.Daily);
                page=group==0 ? 0 : group+1;
                return;
            }
            if(panel==Panel.Families) { Open(Panel.Daily); return; }
            if(panel==Panel.Daily && page==TimberPage) { page=ReadinessPage; return; }
            if(panel==Panel.Daily && (page==HeatPage || page==ReadinessPage)) { page=1; return; }
            if(panel==Panel.Daily && page==1) { page=0; return; }
            if(panel==Panel.Room && gardenPage) { gardenPage=false; return; }
            if(panel==Panel.Room && usingRack) { LeaveRack(); return; }
            if(panel==Panel.Room && placing!=Furnishing.None) { CancelPlacement(); return; }
            if(panel==Panel.Room && confirmSleep) { confirmSleep=false; return; }
            if(panel==Panel.Room && roomServices) { roomServices=false; selectedFurniture=-1; return; }
            if(WalkingHud) { CrossThreshold(()=> { Map(); Deselect(); world.Refresh(0,reduced); }); return; }
            if(panel==Panel.Room) { if(!ManagingBuilding) world.ShowOutside(); visit=null; Map(); Deselect(); return; }
            if(panel==Panel.Power) { Open(Panel.Construct); return; }
            if(panel==Panel.Mine) { town.Surface(); Map(); return; }
            if(panel==Panel.Forge && narrow && recipeDetail) { recipeDetail=false; return; }
            if(panel==Panel.Chest || panel==Panel.Forge || panel==Panel.Trades) { Open(Panel.Pack); return; }
            if(orders) { drawer=drawer==Drawer.Root ? Drawer.Closed : Drawer.Root; return; }
            if(neighbourPage>=0) { neighbourPage=-1; return; }
            if(choosingWork) { choosingWork=false; return; }
            if(!playing) Open(Panel.Title);
            else if(panel!=Panel.Map || tool!=Tool.Inspect) ReturnToWalk();
            else if(Personal && gardenTool!=PlotKind.Walk) Choose(PlotKind.Walk);
            else if(site!=-1 || follow!=-1 || salvageGate.HasValue) CloseInspector();
            else Settings();
        }

        Vector2Int? salvageGate;

        bool GuideForRecovery()
        {
            if(Personal) return true;
            follow=town.Adventurer;
            PlayAs();
            return Personal;
        }

        void Deselect() { workerDetails=false; motorPage=false; workplacePage=false; salvageGate=null; follow=site=-1; atlas=false; }
        void Centre()
        {
            Map();
            Deselect();
            zoom=7.5f;
            world.Focus(town.HallX,town.HallZ);
        }

        void SelectSite(int index,bool focus)
        {
            Map(); Deselect();
            site=index;
            furnitureTarget=0;
            hutCandidate=null;
            staffOffset=0;
            builderPosition=0;
            crewSlot=0;
            editingOrders=editingField=staffingWorkshop=staffingFarm=staffHarvest=false;
            Site s=town.Sites[index];
            if(s.Clearing) FrameWork(s.X,s.Z);
            else if(s.Kind==Kind.Woodcutter && s.Complete) FrameRack(s);
            else if(Personal && s.Outdoor && s.Complete)
            {
                FrameWork(s.X,s.Z);
                if(narrow && s.Kind==Kind.Sawmill) world.Size=zoom=Max(5,3.7f/Aspect);
            }
            else if(!Personal && s.Kind==Kind.Farm && s.Complete) FrameWork(s.X,s.Z);
            else if(focus) world.Focus(s.X,s.Z);
        }

        void FrameRack(Site shed)
        {
            world.Focus(shed.X,shed.Z);
            world.Size=zoom=narrow ? 4.6f : 3.4f;
            world.Pan(narrow ? Vector2.up*(Screen.height*.055f) :
                Vector2.right*(Screen.width*.18f)-Vector2.up*(Screen.height*.09f));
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
        bool overview;
        bool MeadowControls => Personal && town.OpenMeadow && town.GuidingHero;
        bool Personal => playing && !overview && town.Controlled>=0;

        void PlayAs(bool initial=false)
        {
            bool changed=town.Controlled!=follow;
            if(!town.TakeControl(follow,keepFishing:true)) { Notice("Only Runa can be guided."); return; }
            Map();
            Deselect();
            FocusResident(initial);
            if(initial) world.Size=zoom;
            if(changed && !town.Workers[town.Controlled].Adventurer && !town.HasHut(town.Workers[town.Controlled]))
                town.CarryOn();
        }

        // Leave headroom for the resident at every bearing.
        Vector2 Headroom
        {
            get
            {
                var forward=world.View.transform.forward;
                return new Vector2(Sign(forward.x),-Sign(forward.z))*.55f;
            }
        }

        bool framingResident;

        void FocusResident(bool initial=false)
        {
            fieldResult="";
            choosingWork=previewNext=false;
            gardenTool=PlotKind.Walk;
            seed=Crop.Wheat;
            choosingCrop=false;
            gardenCell=null;
            overview=false;
            speed=1;
            framingResident=!initial;
            if(initial)
            {
                zoom=town.SoloJourney ? 6.5f : PersonalZoom;
                var point=world.Feet(town.Workers[town.Controlled])+Headroom;
                world.Focus(point.x,point.y);
            }
        }

        void RequestVillage(Action next=null)
        {
            if(Personal)
            {
                Map();
                Deselect();
                Village();
            }
            next?.Invoke();
        }

        void Village()
        {
            if(town.Controlled>=0 && town.Controlled==town.Adventurer) town.ReleaseControl(keepFishing:true);
            orders=false;
            overview=true;
            choosingWork=previewNext=false;
            gardenTool=PlotKind.Walk;
            seed=Crop.Wheat;
            choosingCrop=false;
            gardenCell=null;
            world.HideGarden();
            toast="";
        }

        void SquareMode(bool fire=false)
        {
            Map();
            Deselect();
            if(fire)
            {
                if(town.BonfireOpen) world.Focus(town.BonfireX,town.BonfireZ);
                else tool=Tool.Bonfire;
            }
            else if(town.SquareOpen) world.Focus(town.SquareX,town.SquareZ);
            else tool=Tool.Square;
        }

        void PlaceMode(Kind kind)
        {
            Map(); Deselect();
            blueprint=kind;
            planFacing=0;
            tool=Tool.Place;
            if(kind==Kind.Sauna)
            {
                SuggestSaunaBank();
                return;
            }
            if(town.Day!=1 || town.OldWorks==Restoration.None || !overview) return;
            // Offer a movable plan. Only the ordinary Build action can place it.
            foreach(var cell in new[]{new Vector2Int(-5,0),new Vector2Int(-4,-3),new Vector2Int(-7,1)})
            {
                if(!town.CanPlace(kind,cell.x,cell.y)) continue;
                target=cell;
                world.Focus(cell.x,cell.y);
                if(narrow) world.Size=zoom=Min(zoom,10);
                PreviewPlan(cell);
                break;
            }
        }

        void RotatePlan()
        {
            planFacing=(planFacing+1)%4;
            if(target is Vector2Int cell) PreviewPlan(cell);
        }

        // A movable suggestion only. Search outward from the current view, never through fog.
        void SuggestSaunaBank()
        {
            int cx=RoundToInt(world.Centre.x),cz=RoundToInt(world.Centre.y);
            for(int r=0;r<=16;r++)
            for(int z=cz-r;z<=cz+r;z++)
            for(int x=cx-r;x<=cx+r;x++)
            {
                if((Abs(x-cx)!=r && Abs(z-cz)!=r) || !town.Known(x,z) || town.RiverDistance(x,z)!=2) continue;
                for(int face=0;face<4;face++)
                {
                    if(!town.SaunaShore(x,z,face) || !town.CanPlace(Kind.Sauna,x,z,face,out _,allowClearing:true)) continue;
                    target=new Vector2Int(x,z);
                    planFacing=face;
                    world.Focus(x,z);
                    PreviewPlan(target.Value);
                    return;
                }
            }
        }

        void PreviewPlan(Vector2Int cell)
        {
            world.Preview(cell.x,cell.y,blueprint,town.CanPlace(blueprint,cell.x,cell.y,planFacing,out _,allowClearing:true),planFacing);
        }

        float CrossingSize(int row)
        {
            // Include both ramps and a margin at any of the four map bearings.
            var camera=world.View.transform;
            float radius=town.DeckReach(row)+1;
            return Max((radius*Abs(camera.right.x)+Abs(camera.right.z))/Aspect,
                       radius*Abs(camera.up.x)+Abs(camera.up.z)+1);
        }

        void BridgeMode(int lead=-1,bool homes=false)
        {
            Map(); Deselect();
            tool=Tool.Bridge;
            bridgeForHomes=homes;
            bridgeLead=lead;
            bridgeAdvice=null;
            int row=town.SuggestBridge();
            target=new Vector2Int(town.RiverX(row),row);
            world.Focus(target.Value.x,row);
            world.PreviewBridge(row,town.BridgeIssue(row)==null);
            zoom=world.Size=Max(narrow ? 5 : 3.8f,CrossingSize(row));
            FrameComparison(row);
        }

        void FrameComparison(int row)
        {
            if(bridgeForHomes || town.Bridges.Count==0 || town.BridgeIssue(row)!=null) return;
            CompareBridge(row);
            float timing=TimingHeight(proposedTrip.Forecast>0,TrackBridge(town.Shortcut));
            if(timing==0) return;

            // Reserve the header and the comparison card only when choosing a span.
            float top=58,bottom=150+timing;
            var up=world.View.transform.up;
            float radius=(town.DeckReach(row)+1)*Abs(up.x)+Abs(up.z);
            zoom=world.Size=Max(world.Size,radius*H/Max(1,H-top-bottom));
            world.Focus(town.RiverX(row),row);
            world.Pan(Vector2.up*((bottom-top)*.5f*scale));
        }

        void RoadMode()
        {
            Map(); Deselect();
            tool=Tool.Road;
        }

        void Update()
        {
#if VALLEY_PROOF
            if(proof) { ProofStep(); return; }
#elif VALLEY_PROFILE && !UNITY_EDITOR
            if(proof) return;
#endif
#if UNITY_WEBGL && !UNITY_EDITOR
            if(WaitForOpening()) return;
#endif
            if(redDoor!=null) { VisitInput(); return; }
            if(InFilm)
            {
                FilmInput();
                if(InFilm) RunFilm(Min(.1f,Time.unscaledDeltaTime));
                return;
            }
            if(doorShade!=null)
            {
                StepDoor(Min(.1f,Time.unscaledDeltaTime));
                return;
            }
            ReadPlayerInput();
            if(playing && panel is Panel.Map or Panel.Room or Panel.Mine or Panel.Knowledge or Panel.Cave)
                AdvanceFrame(Min(.25f,Time.unscaledDeltaTime));
            else if(playing) world.ClearDoorway();
        }

        void ReadPlayerInput()
        {
            if(playing && panel==Panel.Map && town.FightingFish)
            {
                ReadFishingInput();
                return;
            }
            if(Input.GetKeyDown(KeyCode.Escape))
            {
                requested=default;
                Back();
                return;
            }
            if(panel==Panel.Title && daylight>ButtonsAt && !ScreenActionFocused && Input.GetKeyDown(KeyCode.Return)) EnterValley();
            if(WalkingHud && (orders || MeadowControls && ActionMenu)) { stickInput=Vector2.zero; steering=false; return; }
            if(WalkingHud && requested.action!=MapCommand.None)
            {
                ConsumeMapCommand();
                return;
            }
            if(panel is Panel.Mine or Panel.Room or Panel.Knowledge or Panel.Cave)
            {
                if(panel==Panel.Room || panel==Panel.Cave)
                    InputInterior(!ScreenActionFocused && Input.GetKeyDown(KeyCode.F),WalkKeys());
                if(redDoor!=null) return;
                if(Input.GetKeyDown(KeyCode.F5)) Save();
                return;
            }
            if(panel!=Panel.Map || !playing) return;
            if(requested.action==MapCommand.None) ReadShortcut();
            ConsumeMapCommand();
            if(panel==Panel.Map) InputMap();
        }

        void ReadShortcut()
        {
            if(Input.GetKeyDown(KeyCode.V) && RoleShortcut()) return;
            // Queue the already displayed control. A fresh target cannot inherit the key press.
            if(MeadowControls && WalkingMode && !ScreenActionFocused && !paused && !skyMenu &&
                !pinching && !dragging && !steering && pending==null && Input.GetKeyDown(KeyCode.F))
            {
                for(int i=0;i<hitLayer.childCount;i++)
                    if(hitLayer[i] is ScreenAction action && action.subject.HasValue && !choosingTarget)
                    {
                        pending=action;
                        return;
                    }
            }
            if(town.SoloJourney)
            {
                if(WalkingMode && Input.GetKeyDown(KeyCode.I)) { Open(Panel.Pack); return; }
                if(WalkingMode)
                    for(int i=0;i<QuickCount;i++)
                        if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i))) QuickSelect(i);
                if(Input.GetKeyDown(KeyCode.Space)) paused=!paused;
                if(Input.GetKeyDown(KeyCode.F5) && Save()) Notice("Valley saved");
                return;
            }
            if(MeadowControls && ActionMenu) return;
            if(Personal && !orders && site<0 && follow<0)
            {
                if(Input.GetKeyDown(KeyCode.I)) { Open(Panel.Pack); return; }
                if(WalkingMode)
                    for(int i=0;i<QuickCount;i++)
                        if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i))) QuickSelect(i);
            }
            if(Input.GetKeyDown(KeyCode.B)) QueueMap(MapCommand.Build);
            else if(Input.GetKeyDown(KeyCode.G)) QueueMap(MapCommand.Goods);
            else if(Input.GetKeyDown(KeyCode.R))
            {
                if(MeadowControls && tool==Tool.Inspect) RoadMode();
                else QueueMap(tool==Tool.Place ? MapCommand.RotatePlan : MapCommand.Road);
            }
            else if(Input.GetKeyDown(KeyCode.Home)) Centre();
            else if(!ScreenActionFocused && Input.GetKeyDown(KeyCode.Space)) QueueMap(MapCommand.Pause);
            if(Input.GetKeyDown(KeyCode.F3)) debug=!debug;
            if(Input.GetKeyDown(KeyCode.F5) && Save()) Notice(temporary ? "Trial checkpoint" : "Valley saved");
        }

        // Keep fades responsive while a panel has paused the simulation.
        void LateUpdate()
        {
            RefreshScreen();
            float dt=Min(.1f,Time.unscaledDeltaTime);
            if(panel==Panel.Title && !reduced) daylight+=dt;
            if(!MapControls) journalPress=0;
            if(visit!=null && !ManagingBuilding) world.AnimateChest(panel==Panel.Chest ? selectedFurniture : -1,dt,reduced);
            UpdateMusic(dt,playing,music);
            if (playing) world.UpdateAtmosphere(dt,reduced,nature);
        }

        int heardMarket;
        void AdvanceFrame(float elapsed)
        {
            // An action can open the shop during this very input frame.
            if(redDoor==null) Advance(elapsed*SimulationClock.ClockRate,elapsed);
        }

        // Scripted proofs advance in valley seconds. Camera follow uses wall time.
        void Advance(float dt,float? elapsed=null)
        {
            float seconds=paused ? 0 : town.FightingFish ? dt : dt*speed;
            if(!steering || stickInput==Vector2.zero || panel!=Panel.Map || paused) ResetPace();
            var input=new FrameInput(this);
            if(!MapControls || input.Drive!=Vector2.zero || WalkingHud && stickInput!=Vector2.zero ||
                town.HasTarget || orders || site>=0 || follow>=0)
            {
                choosingWork=false;
                neighbourPage=-1;
                ClearWorldChoice();
            }
            if(input.Drive!=Vector2.zero || !town.HasTarget || town.Tool==PlotKind.Walk) previewNext=false;
            if(WalkingHud && stickInput!=Vector2.zero) DriveRoom(stickInput);
            stickInput=Vector2.zero;
            bool arriving=town.SettlersComing;
            bool casting=town.PersonalCast && !town.VillageJob && !town.Independent;
            bool feast=town.Gathering;
            bool fight=town.FightingFish;
            int fish=town.PersonalFish;
            int broken=town.BrokenBoulders.Count;
            BeginTickSample();
            bool busy=panel!=Panel.Map || !WalkingMode || resourceCell.HasValue || pickedNeighbour!=null ||
                skyMenu || choosingTarget || choosingWork || neighbourPage>=0 || site>=0 || follow>=0;
            bool mining=town.Cave.ExtractionTicks>0;
            int level=town.Cave.Level,seam=mining ? town.Cave.Outcrop : -1;
            int previousTrip=town.Shortcut.Actual;
            var changes=seconds>0 ? town.Tick(seconds,input.Drive.x,input.Drive.y,busy) : default;
            if(mining) FinishExtraction(level,seam);
            EndTickSample();
            if(arriving && town.FoundedVillage)
            {
                EnterFoundedVillage();
                return;
            }
            PresentChanges(changes,input);
            if(previousTrip==0 && town.Shortcut.Actual>0) Notice(TripResult(town.Shortcut));
            if(!feast && town.Gathering)
                Notice("Ten neighbours · Mayor → Gathering");
            if(town.MarketOpen && heardMarket!=town.Day)
            {
                heardMarket=town.Day;
                PlayOpeningBell();
                Notice("Yrsa’s cart · Journal · Bring logs by 19:00");
            }
            if(fight && !town.FightingFish)
                Notice(town.PersonalFish>fish || town.Workers[town.Player].Catch ? town.FishReport : "The fish got away");
            else if(casting && town.GuidingHero && (town.PersonalFish>fish || town.Workers[town.Player].Catch))
                Notice(town.SoloJourney ? $"+1 fish · {town.PersonalFish} in pack" : "Caught a fish · Taking it home");
            if(town.BrokenBoulders.Count>broken)
                Notice($"+{Town.BoulderYield} stone · {town.Workers[town.Player].Count(Good.Stone)} in pack");
            AdvanceSession(seconds);
            bool steeringRuna=panel==Panel.Map && input.Drive!=Vector2.zero && town.GuidingHero;
            bool trackStep=world.TrackSteering(steeringRuna ? input.Drive : Vector2.zero);
            UpdatePresentation(dt,elapsed ?? dt,input.FollowResident,trackStep,seconds);
        }

        // Keep identities, not worker indices, across a possible departure.
        readonly struct FrameInput
        {
            public readonly Vector2 Drive;
            public readonly Worker Tracked, Trading, Resident;
            public readonly PlotKind Order;
            public readonly Crop Produce;
            public readonly int TargetsBefore;
            public readonly bool Packing, Delivering, FollowResident;

            public FrameInput(ValleyGame game)
            {
                var town=game.town;
                Drive=game.panel==Panel.Cave || (game.WalkingMode && game.panel==Panel.Map) ? game.stickInput : Vector2.zero;
                Tracked=game.follow>=0 ? town.Workers[game.follow] : null;
                Trading=game.panel==Panel.Trades ? town.Workers[game.neighbour] : null;
                Resident=game.Personal ? town.Workers[town.Controlled] : null;
                Order=Resident!=null && town.HasTarget ? town.Tool : PlotKind.Walk;
                TargetsBefore=Order switch {
                    PlotKind.Fell=>Resident.Count(Good.Log),
                    PlotKind.Gather=>town.Finds.Count,
                    PlotKind.Plant or PlotKind.Hoe=>town.GroundActions,
                    _=>town.Plots.Count
                };
                Packing=town.PackHarvest;
                Produce=Resident?.Produce ?? Crop.None;
                Delivering=Resident!=null && Resident.PersonalGrain;
                bool fishing=Resident!=null && (Resident.Task==Work.Fishing || Resident.Catch);
                bool walking=Drive!=Vector2.zero || (game.WalkingMode && town.HasTarget && (town.Tool==PlotKind.Walk || town.Independent));
                FollowResident=walking || Resident!=null && (town.VillageJob || Resident.Adventurer && Resident.Cargo==Good.Log) || Delivering || Produce!=Crop.None || fishing;
            }
        }

        void AdvanceSession(float seconds)
        {
            age+=seconds;
            if(!proof && age>=nextSave) { nextSave=age+60; Save(); }
        }

        void PresentChanges(TickChanges changes,in FrameInput input)
        {
            if(changes.LearnedStudy is Study currentStudy)
                Notice(currentStudy switch {
                    Study.Practice=>BuildingName(Kind.Fishery)+" unlocked · Find it in Build",
                    Study.Sawing=>BuildingName(Kind.Warehouse)+" unlocked · Find it in Build",
                    Study.Smoking=>"Fish smoking · Ready at the fisher hut",
                    Study.Nursery=>"Forestry · Forester’s lodge unlocked",
                    Study.Metalworking=>"Kiln and blacksmith unlocked · Find them in Build",
                    Study.Handcarts=>"Hauling post unlocked · Two logs per trip",
                    Study.Joinery=>"Carpenter unlocked · Find it in Build",
                    Study.Sauna=>"Sauna unlocked · Build by the river",
                    Study.Hospitality=>"Tavern unlocked · Find it in Build",
                    Study.BatchBaking=>"Batch baking · One extra loaf every second batch",
                    Study.TimberFraming=>"Timber framing · 20% less labour on new building work",
                    Study.Rivercraft=>"River crafts learned · Choose a craft in Research",
                    _=>"Milling improved · "+StudyRate(Good.Flour,true)
                });
            if(changes.HallCompleted)
                Notice(town.Planning
                    ? $"Hall ready · {town.Workers[town.Steward].Name} is planning the next building."
                    : "Hall ready · Build a woodcutter and sawmill for more planks");
            else if(changes.HallOrdered && town.Steward>=0)
                Notice(town.Workers[town.Steward].Name+" ordered the village hall.");
            if(changes.BridgeCompleted) Notice("Bridge ready · The far bank is open");
            if(changes.NewDay)
            {
                world.AddFigures();
                if(input.Tracked!=null) follow=town.Workers.IndexOf(input.Tracked);
                if(input.Trading!=null) neighbour=Max(0,town.Workers.IndexOf(input.Trading));
                if(town.DepartureDay==town.Day) Notice(town.LastDeparture+". Belongings returned.");
                else if(town.Request!=Favour.None && town.Reply==Answer.Waiting)
                    Notice(town.Request==Favour.Roof ? "Nils needs help · Mayor → Requests" : "Signe needs help · Mayor → Requests");
                else if(town.FamilyDay==town.Day) Notice(town.FamilyNews);
                else if(town.VisitingPair) Notice(town.VisitorName+" and "+town.ApprenticeName+" are at the square");
                else if(town.GrowerWaiting) Notice(town.GrowerName+" from Snowstead is at the square");
                else if(town.VisitorWaiting) Notice(town.VisitorName+" is waiting in the village square");
            }
            if(town.Depth>0 && panel!=Panel.Mine) Open(Panel.Mine);
            if(changes.FirstProject is Kind project && town.Steward>=0)
                Notice(town.Workers[town.Steward].Name+" ordered a "+project.ToString().ToLowerInvariant()+".");
            if(input.Resident!=null && Personal && input.Resident==town.Workers[town.Controlled])
            {
                if(!town.HasTarget && input.Drive==Vector2.zero)
                    FieldOutcome(input.Order,input.TargetsBefore,input.Packing,input.Resident);
                if(input.Produce!=Crop.None && input.Resident.Produce==Crop.None)
                    FieldResult("+"+town.CropUse(input.Produce)+" · +1 seed");
                if(input.Delivering && !input.Resident.PersonalGrain)
                    FieldResult(GrainReceipt);
            }
            if(changes.JourneyDestination is int route && !Personal)
            {
                var place=Town.Places[route];
                if(changes.ScoutReturned && changes.BroughtFind && town.RiverSource==route && !town.Learned(Study.Rivercraft))
                    Notice(place.Reward+" · River notes in Research → River crafts");
                else if(changes.ScoutReturned) Notice(changes.BroughtFind ? "At the hall · "+place.Reward : "Scout returned to the hall");
                else Notice(place.Name+" found · Heading home");
            }
            if(changes.ParcelExpired) Notice("Parcel expired · A new notice is up");
        }

        void UpdatePresentation(float dt,float elapsed,bool followResident,bool trackStep=false,float seconds=0)
        {
            float blend=reduced ? 1 : 1-Exp(-elapsed*12);
            world.Size=Lerp(world.Size,zoom,blend);
            if(follow>=0)
            {
                var watched=town.Workers[follow];
                var point=world.Feet(watched);
                if(!watched.Adventurer)
                {
                    // Frame the feet in the space left by the neighbour inspector.
                    var view=world.View;
                    var centre=new Vector2(view.pixelWidth,view.pixelHeight)*.5f;
                    var offset=narrow ? new Vector2(0,(town.NeighboursOpen ? 158 : 134)*scale) : new Vector2(174*scale,0);
                    point+=world.GroundAt(centre-offset)-world.Centre;
                }
                var next=Vector2.Lerp(world.Centre,point,blend);
                world.Focus(next.x,next.y);
            }
            if(Personal || dragging || pinching || panel!=Panel.Map || tool!=Tool.Inspect || site>=0 || follow>=0)
                framingHall=false;
            if(framingHall)
            {
                var hall=new Vector2(town.HallX,town.HallZ);
                var next=Vector2.Lerp(world.Centre,hall,blend);
                world.Focus(next.x,next.y);
                if((next-hall).sqrMagnitude<.0001f) framingHall=false;
            }
            if(trackStep) framingResident=true;
            Vector2? beforeStep=null;
            if(!Personal || dragging || site>=0 || follow>=0 || gardenCell.HasValue) framingResident=false;
            if((framingResident || followResident) && !dragging && site<0 && follow<0 && !gardenCell.HasValue)
            {
                var walker=town.Workers[town.Controlled];
                var feet=world.Feet(walker);
                if(trackStep) beforeStep=feet;
                var goal=feet+Headroom;
                var next=Vector2.Lerp(world.Centre,goal,blend);
                if((next-goal).sqrMagnitude<.0001f) framingResident=false;
                world.Focus(next.x,next.y);
            }
            if(gardenCell.HasValue && panel==Panel.Map) UpdateSpot();
            BeginRefreshSample();
            world.SetWorkSounds(nature && !paused && panel is Panel.Map or Panel.Room);
            world.Refresh(paused ? 0 : dt,reduced,seconds);
            EndRefreshSample();
            // Track the exact rendered displacement, including the release frame.
            // Only the initial offset from a panned camera needs easing.
            if(beforeStep.HasValue)
            {
                var point=world.Centre+(world.Feet(town.Workers[town.Controlled])-beforeStep.Value);
                world.Focus(point.x,point.y);
            }
            if(panel==Panel.Room) AdvanceRoom(elapsed);
            world.ClearDoorway();
            if(panel==Panel.Cave)
            {
                if(!town.Cave.Active) EndExpedition();
                else world.CaveFrame(town.Cave,paused ? 0 : dt,reduced,nature);
            }
        }

        Vector2 press,last;
        bool dragging, pinching, steering;
        enum PairGesture { Pending, Pinch, Twist }
        PairGesture gesture;
        Vector2 previousPair;
        int firstFinger,secondFinger;
        Vector2 thumb;
        Vector2 StickCentre
        {
            get
            {
                if(panel==Panel.Cave) return new Vector2(70,H-70);
                if(MeadowControls) return new Vector2(70,H-70);
                bool aboveSlots=Personal && (!town.SoloJourney || JourneyDockVisible) && QuickStart()-5<136;
                return new Vector2(70,H-(aboveSlots ? 145+activityHeight : 70));
            }
        }
        bool WalkingMode => Personal && !town.FightingFish && tool==Tool.Inspect && !ActionMenu && !town.SettlersComing && !orders && gardenTool==PlotKind.Walk && !(town.SoloJourney && (target.HasValue || trailPage!=TrailPage.Walk || town.BuildingStop));
        bool CanTurnMap => !orders && site<0 && follow<0 && tool==Tool.Inspect &&
            (!Personal || gardenTool==PlotKind.Walk ||
             gardenCell.HasValue && SeedBar);

        void TurnView(int steps)
        {
            RotateView(90f*steps);
            world.Refresh(0,reduced);
        }

        void RotateView(float degrees)
        {
            // A press begun before a turn must never pick the newly exposed ground.
            dragging=false;
            if(gardenCell.HasValue && Personal)
            {
                var targetCell=gardenCell.Value;
                world.Focus(Town.FineCentre(targetCell.x),Town.FineCentre(targetCell.y));
            }
            world.RotateMap(degrees);
        }

        Vector2 stickInput,stickBearing;
        float stickPace;
        static string PaceSeenKey => ValleySave.EditorScope+"pace-stick-used";
        bool introducePace,remindPace;
        bool runningBoot,tappingBoot;
        float lastBoot=-1,bootDown,bootPulse=-1;
        Vector2 bootStart;

        void CancelBoot()
        {
            tappingBoot=false;
            lastBoot=-1;
        }

        // A press on the cap cannot interrupt an order. Once a drag starts
        // it owns the whole gesture, even if it ends back on the cap.
        bool BootTouch(Vector2 delta,bool down,bool up,float now)
        {
            if(down)
            {
                // Even a rim drag dismisses the introduction. Keep the first
                // cap tap available for a pair without repeating the hint on release.
                remindPace=!introducePace;
                if(introducePace && town.GuidingHero && !paused)
                {
                    introducePace=false;
                    if(!proof) PlayerPrefs.SetInt(PaceSeenKey,1);
                }
                tappingBoot=delta.magnitude<=34 && town.GuidingHero && !paused;
                bootStart=delta;
                bootDown=now;
            }
            if(!tappingBoot || Vector2.Distance(delta,bootStart)>6)
            {
                CancelBoot();
                return false;
            }
            thumb=Vector2.zero;
            if(!up) return true;
            tappingBoot=false;
            if(now-bootDown>.25f || paused || !town.GuidingHero)
            {
                CancelBoot();
                return true;
            }
            bootPulse=now;
            if(now-lastBoot<=.35f)
            {
                runningBoot=!runningBoot;
                lastBoot=-1;
            }
            else lastBoot=now;
            return true;
        }

        void ResetPace()
        {
            stickBearing=Vector2.zero;
            stickPace=0;
        }

        // Keep the thumb inside its bezel even when the finger pulls beyond it.
        // Momentum belongs to this touch, never to the simulation or keyboard.
        void SteerStick(Vector2 delta,float seconds)
        {
            stickInput=Vector2.zero;
            Steer(delta);
            if(stickInput==Vector2.zero || !town.RunningPace(town.Workers[town.Controlled]))
            {
                ResetPace();
                return;
            }
            float radius=delta.magnitude;
            var bearing=stickInput.normalized;
            if(Vector2.Dot(bearing,stickBearing)<0) ResetPace();
            stickBearing=bearing;
            float target=Town.WalkInput*InverseLerp(6,34,radius);
            if(runningBoot) target=Lerp(target,1,InverseLerp(34,56,radius));
            float rate=target<stickPace ? 5 : 3.5f;
            stickPace=MoveTowards(stickPace,target,rate*seconds);
            stickInput=bearing*stickPace;
        }

        // Project the requested bearing onto the level ground plane. A screen
        // direction keeps its bearing on hills and at every zoom.
        void Steer(Vector2 delta)
        {
            // The same physical drag keeps the boot in place across a doorway.
            thumb=Vector2.ClampMagnitude(delta*.6f,36);
            float strength=InverseLerp(6,36,delta.magnitude);
            if(strength==0) return;
            if(panel is Panel.Cave or Panel.Room)
            {
                if(panel==Panel.Cave && paused) return;
                var travel=GroundDirection(world.InteriorCamera(panel==Panel.Cave),thumb);
                stickInput=travel*strength;
                return;
            }
            if(paused) return;
            pressGeneration++;
            if(town.VillageJob) town.ResumeRuna();
            town.Hold();
            town.StopFishing();
            if(town.Workers[town.Controlled].Task!=Work.Manual) return;
            var walk=GroundDirection(world.View,thumb);
            stickInput=new Vector2(walk.x,-walk.y)*strength;
        }

        static Vector2 GroundDirection(Camera camera,Vector2 thumb)
        {
            var view=camera.transform;
            var ray=view.right*thumb.x-view.up*thumb.y;
            var level=ray-view.forward*(ray.y/view.forward.y);
            return new Vector2(level.x,level.z).normalized;
        }
        void KeyboardStep(Vector2 direction,bool walk)
        {
            Steer(direction*36);
            if(walk && panel==Panel.Map && town.GuidingHero) stickInput*=Town.WalkInput;
        }

        static Vector2 WalkKeys()
        {
            if(Input.touchCount!=0) return Vector2.zero;
            int Key(KeyCode arrow,KeyCode letter) => Input.GetKey(arrow) || Input.GetKey(letter) ? 1 : 0;
            return new Vector2(Key(KeyCode.RightArrow,KeyCode.D)-Key(KeyCode.LeftArrow,KeyCode.A),
                Key(KeyCode.DownArrow,KeyCode.S)-Key(KeyCode.UpArrow,KeyCode.W));
        }

        void KeyboardWalk(Vector2 direction)
        {
            if(direction!=Vector2.zero)
                KeyboardStep(direction,runningBoot==(Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)));
        }
        static float KeyTurn(bool left,bool right,float seconds) =>
            left==right ? 0 : (right ? 90 : -90)*seconds;

        // Both views consume a gesture through the last release. A trailing
        // finger must never pick the new ground or place furniture.
        bool CaptureGesture(int count)
        {
            if(count<2 && !pinching) return false;
            dragging=steering=false;
            pressGeneration++;
            pinching=count>0;
            if(count!=2) previousPair=default;
            return true;
        }

        bool CameraInput(bool room)
        {
            int count=Input.touchCount;
            if(CaptureGesture(count))
            {
                if(count==2) CameraPair(Input.GetTouch(0),Input.GetTouch(1),room);
                return true;
            }
            if(count==0)
            {
                float turn=KeyTurn(Input.GetKey(KeyCode.Q),Input.GetKey(KeyCode.E),Time.unscaledDeltaTime);
                if(turn!=0)
                {
                    dragging=false;
                    if(room) world.RotateRoom(turn);
                    else RotateView(turn);
                }
            }
            return false;
        }

        void CameraPair(Touch a,Touch b,bool room)
        {
            if(a.fingerId>b.fingerId) (a,b)=(b,a);
            var pair=b.position-a.position;
            if(a.phase is TouchPhase.Ended or TouchPhase.Canceled ||
               b.phase is TouchPhase.Ended or TouchPhase.Canceled || pair.sqrMagnitude<400)
            {
                previousPair=default;
                return;
            }
            if(previousPair==Vector2.zero || a.fingerId!=firstFinger || b.fingerId!=secondFinger ||
               a.phase==TouchPhase.Began || b.phase==TouchPhase.Began)
                gesture=PairGesture.Pending;
            else
            {
                float before=previousPair.magnitude, now=pair.magnitude;
                float cross=previousPair.x*pair.y-previousPair.y*pair.x;
                float radians=Atan2(cross,Vector2.Dot(previousPair,pair));
                if(gesture==PairGesture.Pending)
                {
                    // Compare span and arc in pixels. Keep the initial sample while
                    // undecided so even a slow deliberate gesture can cross the gate.
                    float pinch=Abs(now-before), twist=Abs(radians)*Min(before,now);
                    float motion=Max(pinch,twist);
                    if(motion<6*scale || (motion<16*scale && motion<1.25f*Min(pinch,twist))) return;
                    gesture=pinch>=twist ? PairGesture.Pinch : PairGesture.Twist;
                }
                if(gesture==PairGesture.Pinch)
                {
                    if(!room || WalkingInCutaway) Magnify(now/before);
                }
                else if(radians!=0)
                {
                    if(room) world.RotateRoom(radians*Rad2Deg);
                    else RotateView(radians*Rad2Deg);
                }
            }
            previousPair=pair;
            firstFinger=a.fingerId;
            secondFinger=b.fingerId;
        }

        void InputMap()
        {
            if(CameraInput(false)) { CancelBoot(); return; }
            if(!WalkingMode || site>=0) CancelBoot();
            else if(town.GuidingHero && !paused && Input.GetKeyDown(KeyCode.CapsLock))
                runningBoot=!runningBoot;
            if(WalkingMode) KeyboardWalk(WalkKeys());
            if(!WalkingMode || Input.touchCount==0) steering=false;
            bool touch=Input.touchCount==1;
            var finger=touch ? Input.GetTouch(0) : default;
            Vector2 point=touch ? finger.position : (Vector2)Input.mousePosition;
            if(touch && finger.phase==TouchPhase.Canceled) { CancelBoot(); dragging=steering=false; return; }
            bool down=touch ? finger.phase==TouchPhase.Began : Input.GetMouseButtonDown(0);
            bool up=touch ? finger.phase==TouchPhase.Ended : Input.GetMouseButtonUp(0);
            if(touch && TouchControls && WalkingMode && site<0)
            {
                var delta=HudPoint(point)-(steering ? stickOrigin : StickCentre);
                if(down && delta.magnitude<61)
                {
                    ResetPace();
                    stickOrigin=StickCentre;
                    stickFinger=finger.fingerId;
                    steering=true;
                    dragging=false;
                }
                if(steering)
                {
                    if(finger.fingerId!=stickFinger) { steering=false; CancelBoot(); return; }
                    bool tap=BootTouch(delta,down,up,Time.unscaledTime);
                    if(up) steering=false;
                    else if(!tap) SteerStick(delta,Min(.1f,Time.unscaledDeltaTime));
                    return;
                }
            }
            if(down) CancelBoot();
            bool hud=OverInterface(point);
            if(down && !hud)
            {
                if(orders) { orders=false; dragging=false; return; }
                press=last=point;
                paintStroke=false;
                dragging=true;
            }
            if(dragging && tool==Tool.Field && !panField && (paintStroke || Vector2.Distance(point,press)>=9*scale))
            {
                if(!hud) PaintLine(Anchor(world.GroundAt(last)),Anchor(world.GroundAt(point)));
                paintStroke=true;
                last=point;
            }
            else if(dragging && (tool!=Tool.Field || panField) && (touch || Input.GetMouseButton(0)) && !up && Vector2.Distance(point,press)>6*scale)
            {
                follow=-1;
                world.Pan(point-last);
                last=point;
            }
            if(up)
            {
                if(dragging && !hud && !paintStroke && Vector2.Distance(press,point)<9*scale) Pick(point);
                dragging=false;
            }
            if(!hud) WheelZoom();
            if(Input.GetMouseButtonDown(1)) Back();
            if((tool==Tool.Decorate || Personal && gardenTool!=PlotKind.Walk) && !gardenCell.HasValue && !hud && !Input.touchSupported && !dragging && !orders)
            {
                var at=world.GroundAt(point);
                var spot=SpotAt(point,at);
                world.ShowSpot(spot.x,spot.y,gardenTool,Issue(spot)==null,seed);
            }
            if(tool==Tool.Road)
            {
                if(roadPlan!=null && !roadPlan.IsCurrent(town))
                    RefreshRoad();
                if(!roadStart.HasValue && !hud && !Input.touchSupported)
                {
                    var hovered=RoadGate(Anchor(world.GroundAt(point)));
                    world.Preview(hovered.x,hovered.y,Kind.Hall,town.CanRoad(hovered.x,hovered.y));
                }
            }
            if(tool==Tool.Bonfire && target is Vector2Int fire)
                world.PreviewBonfire(fire.x,fire.y,town.CanBuildBonfire(fire.x,fire.y));
            if(tool==Tool.Square && target is Vector2Int square)
                world.PreviewSquare(square.x,square.y,town.CanBuildSquare(square.x,square.y));
            if(tool==Tool.Bridge && target.HasValue)
                world.PreviewBridge(target.Value.y,town.BridgeIssue(target.Value.y)==null);
            if(tool==Tool.Place)
            {
                var cell=target ?? Anchor(world.GroundAt(point));
                if(Input.touchSupported && !target.HasValue) world.HidePreview();
                else PreviewPlan(cell);
            }
        }

        void WheelZoom()
        {
            float scroll=Input.mouseScrollDelta.y;
            if(scroll!=0) Magnify(Pow(1.13f,Clamp(scroll,-3,3)*(reverse ? -1 : 1)));
        }

        void Magnify(float factor)
        {
            zoom=Clamp(zoom/factor,.75f,24);
        }
        static Vector2Int Anchor(Vector2 at) =>
            new Vector2Int(Town.Parent(Town.Fine(at.x)),Town.Parent(Town.Fine(at.y)));

        ValleyWorld.MapPlace selectedPlace;
        Kind clearanceKind;

        bool InspectBuilding(Vector2 point)
        {
            var (place,index)=world.BuildingAt(point);
            if(place==ValleyWorld.MapPlace.None) return false;
            Deselect();
            bool visiting=Personal && town.GuidingHero && town.CanArrangePack && !paused;
            switch(place)
            {
                case ValleyWorld.MapPlace.Site:
                    SelectSite(index,false);
                    break;
                case ValleyWorld.MapPlace.Camp:
                    trailPage=TrailPage.Camp;
                    break;
                case ValleyWorld.MapPlace.Discovery when Personal && !town.SettlersComing && !town.BuildingStop:
                    ReadRumour(index);
                    break;
                case ValleyWorld.MapPlace.Post when !town.SoloJourney:
                    ShowPost();
                    break;
                case ValleyWorld.MapPlace.Post when visiting && town.AtPost:
                    trailPage=TrailPage.Neighbour;
                    break;
                case ValleyWorld.MapPlace.Inn when visiting:
                    ShowInnPage(InnPage.Door);
                    break;
                case ValleyWorld.MapPlace.Mill when visiting:
                    trailPage=TrailPage.Mill;
                    if(!town.SoloJourney) Open(Panel.PersonalMeals);
                    break;
                default:
                    if(place==ValleyWorld.MapPlace.Clearance) clearanceKind=town.Dismantling[index].Kind;
                    if(place==ValleyWorld.MapPlace.Discovery) rumour=index;
                    selectedPlace=place;
                    Open(Panel.Landmark);
                    break;
            }
            return true;
        }

        void LandmarkCard()
        {
            float x=(W-330)/2,y=(H-258)/2+40;
            PanelSurface(new Rect(x,y-40,330,258));
            var (name,story)=selectedPlace switch {
                ValleyWorld.MapPlace.Clearance=>(BuildingName(clearanceKind),"This building is being taken down. Salvaged goods will be left at the gate."),
                ValleyWorld.MapPlace.Discovery=>(Mystery(CurrentClue.Kind),CurrentClue.Kind==Secret.Cabin ?
                    "The shutters are boarded up. The door is still standing." : "A stone arch marks the entrance to the ruins."),
                ValleyWorld.MapPlace.Inn=>("Lantern Inn","Edda offers a bed and an evening meal."),
                ValleyWorld.MapPlace.Mill=>("Nils’s mill",town.MillRepaired ?
                    "Nils is milling grain by the river." : "The flood took the wheel from Nils’s mill."),
                _=>("Trading post","Signe keeps the trading post. She may have a favour to ask.")
            };
            BookHeading(new Rect(x+10,y-30,310,68),BookScene.People,name);
            Label(x+16,y+48,298,66,story,17);
            bool visit=Personal && town.GuidingHero;
            bool walk=visit && !paused && town.CanArrangePack && selectedPlace==ValleyWorld.MapPlace.Post;
            Label(x+10,y+115,310,38,selectedPlace==ValleyWorld.MapPlace.Clearance ? "Dismantling" :
                selectedPlace==ValleyWorld.MapPlace.Discovery && town.SoloJourney ? "Explore after founding a village" :
                !visit ? "Visit as Runa" : paused ? "Resume to visit" :
                walk ? "Meet Signe at the door" : "Finish your current action first",15,true,Gold);
            if(Button(x+12,y+160,walk ? 98 : 306,"Back",size:16)) { Back(); return; }
            if(walk && Button(x+116,y+160,202,"Walk to Signe",true,size:16))
                WalkFromLetter(town.PostX,Town.PostZ+1);
        }

        void Pick(Vector2 point)
        {
            Vector2 at=world.GroundAt(point);
            var cell=Anchor(at);
            ClearWorldChoice();
            if(MeadowControls && ActionMenu) return;
            if(WalkingMode && town.MarketOpen && !placingHall && world.MarketHit(point))
            {
                ShowInnPage(InnPage.Market);
                return;
            }
            if(town.SoloJourney)
            {
                if(town.SettlersComing || town.BuildingStop || trailPage!=TrailPage.Walk) return;
                if(placingHall) { PreviewHall(cell); return; }
                if(target.HasValue) PreviewCamp(cell);
                else if(!InspectBuilding(point) && !PickSecret(point)) OfferResource(world.BoulderCell(point,cell));
                return;
            }
            if(tool==Tool.Inspect && (!Personal || WalkingMode))
                foreach(var pile in town.SalvagePiles)
                    if(pile.X==cell.x && pile.Z==cell.y)
                    {
                        Deselect();
                        salvageGate=cell;
                        return;
                    }
            if(tool==Tool.Field)
            {
                if(!panField) Paint(cell,true);
                return;
            }
            if(tool==Tool.Bonfire)
            {
                target=cell;
                world.PreviewBonfire(cell.x,cell.y,town.CanBuildBonfire(cell.x,cell.y));
                return;
            }
            if(tool==Tool.Square)
            {
                target=cell;
                world.PreviewSquare(cell.x,cell.y,town.CanBuildSquare(cell.x,cell.y));
                return;
            }
            if(tool==Tool.Inspect && town.InSquare(cell.x,cell.y) && (!Personal || gardenTool==PlotKind.Walk))
            {
                Deselect();
                if(!Personal || town.AtSquare && town.VisitorWaiting) Open(Panel.Square);
                else Notice(town.MoveTo(cell.x,cell.y));
                return;
            }
            if(tool==Tool.Landscape) { MarkLand(cell); return; }
            if(tool==Tool.Road) { RoadPoint(cell); return; }
            if(tool==Tool.Inspect && !Personal && world.MachineAtPixel(point) is YardMachine hit)
            {
                PickMachine(new Vector2Int(hit.X,hit.Z));
                return;
            }
            if(tool==Tool.Machinery || (tool==Tool.Inspect && !Personal && town.MachineAt(cell.x,cell.y)!=null))
            {
                PickMachine(cell);
                return;
            }
            if(tool is Tool.Poles or Tool.Wind) { PickPole(point,cell); return; }
            if(tool==Tool.Bridge)
            {
                if(Abs(cell.x-town.RiverX(cell.y))>town.DeckReach(cell.y) || !town.Known(cell.x,cell.y))
                {
                    target=null;
                    world.HidePreview();
                    Notice("Tap an explored riverbank");
                    return;
                }
                target=new Vector2Int(town.RiverX(cell.y),cell.y);
                world.PreviewBridge(cell.y,town.BridgeIssue(cell.y)==null);
                float fit=CrossingSize(cell.y);
                if(fit>world.Size)
                {
                    zoom=world.Size=fit;
                    world.Focus(target.Value.x,cell.y);
                }
                FrameComparison(cell.y);
                return;
            }
            if(!Personal && tool==Tool.Inspect && !town.Known(cell.x,cell.y) && InspectBuilding(point)) return;
            if(!town.Known(cell.x,cell.y) && !(Personal && gardenTool==PlotKind.Walk))
            {
                Notice("Walk here as a villager to lift the mist.");
                return;
            }
            if(Personal && tool==Tool.Inspect || tool==Tool.Decorate)
            {
                if(Personal && gardenTool==PlotKind.Walk)
                {
                    Deselect();
                    if(SelectHarvest(cell,at,point) || PickNeighbour(point)) return;
                    if(InspectBuilding(point) || PickSecret(point)) return;
                    // Stake outlines and early foundations have open centres.
                    for(int i=0;i<town.Sites.Count;i++)
                    {
                        var s=town.Sites[i];
                        if(!s.Complete && Town.Body(s.X,s.Z,s.Facing,s.Kind).Contains(Town.Fine(at.x),Town.Fine(at.y)))
                        { SelectSite(i,false); return; }
                    }
                    if(!OfferResource(world.BoulderCell(point,cell)) && !town.GuidingHero) Notice(town.MoveTo(cell.x,cell.y));
                }
                else SelectSpot(SpotAt(point,at));
                return;
            }
            if(tool==Tool.Place)
            {
                target=cell;
                PreviewPlan(cell);
                if(!town.CanPlace(blueprint,cell.x,cell.y,planFacing,out bool blockedAccess,allowClearing:true))
                    Notice(blueprint==Kind.Sawmill && town.TooCloseToHall(cell.x,cell.y,planFacing) ? "Leave 3 clear tiles from the village hall." : blockedAccess ? "Keep a path to the hall." : town.NearBridge(cell.x,cell.y,blueprint,planFacing) ? Town.BridgeWarning : "Try rotating or choose a clear, level yard.");
                return;
            }
            float px=Screen.height/(2*world.Size);
            Vector2 ScreenPoint(float x,float z,float h) => world.View.WorldToScreenPoint(world.Ground(x,z)+world.View.transform.up*h);
            float best=Max(14*scale,px*.45f);
            int found=-1;
            for(int i=0;i<town.Workers.Count;i++)
            {
                if(town.Workers[i].Task==Work.Sleeping) continue;
                float d=world.WorkerDistance(i,point);
                if(d<best) { best=d; found=i; }
            }
            if(found>=0) { SelectWorker(found); return; }
            if(InspectBuilding(point)) return;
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
            if(tool==Tool.Field)
            {
                if(PaintingWood)
                {
                    if(allCuts ? town.OpenCutting(site) : town.MarkWood(site,woodBrush,painted))
                    {
                        SelectSite(site,false);
                        Save();
                    }
                    else fieldIssue="Land changed · Reset and paint again";
                    return;
                }
                var plan=PaintPlan();
                if(PaintingBushes)
                {
                    if(town.MarkBushes(site,plan)) SelectSite(site,true);
                    else fieldIssue=town.BushIssue(site,plan);
                    return;
                }
                if(town.MarkField(site,plan))
                {
                    SelectSite(site,false);
                    FrameField(town.Sites[site]);
                }
                else fieldIssue=town.FieldIssue(site,plan);
                return;
            }
            if(!target.HasValue) return;
            var p=target.Value;
            if(tool==Tool.Bonfire && town.BuildBonfire(p.x,p.y))
            {
                Map();
                world.Focus(p.x,p.y);
                Notice("Bonfire ready · Neighbours meet at dusk");
                return;
            }
            if(tool==Tool.Square && town.BuildSquare(p.x,p.y))
            {
                Map();
                world.Focus(p.x,p.y);
                Notice("Square open · Prepare a bed and supper");
                return;
            }
            if(tool==Tool.Bridge && town.BuildBridge(p.y))
            {
                if(bridgeLead>=0) ReturnToAdventure();
                else Map();
                Notice(town.BridgeBuilder.Name+" is bringing a plank");
                return;
            }
            if(tool==Tool.Place && world.OrderBuilding(blueprint,p.x,p.y,planFacing))
            {
                int index=town.Sites.Count-1;
                if(town.Sites[index].Clearing) { Map(); Deselect(); }
                else SelectSite(index,false);
            }
        }
    }
}
