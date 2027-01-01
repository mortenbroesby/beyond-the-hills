#if VALLEY_PROOF
using UnityEngine;
using System.IO;
using UnityEngine.UIElements;
using System;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        string folder;
        int frame, wheelFrame, firFrame, fallFrame, firStage;
        ValleySave beforeJourney;
        readonly float[] soundSamples=new float[1024];
        float peak;
        bool playerError;
        void TakeCharge(bool temporary)
        {
            town.TakeCharge(temporary);
            Map();
            Deselect();
            Village();
        }

        void StartSettlementProof(Valley terrain=Valley.Meadow,Difficulty mode=Difficulty.Easy)
        {
            StartValley(null,Town.NewSettlement(0,terrain,mode));
        }

        void CheckVillageOpening(bool mayor)
        {
            if(Personal || !overview || town.Controlled>=0 || town.Steward!=(mayor ? 1 : -1) ||
               town.Planning!=mayor || town.Day!=1 || town.Hour!=9 || town.Minute!=0 || town.MoonUp ||
               world.Size!=7.5f || world.Centre.sqrMagnitude>.001f)
                throw new Exception("Expected daylight Village opening with chosen planner");
        }

        void OpenFoodReport()
        {
            ExecuteMap(MapCommand.Overview,0);
            GuestAction("Food");
        }

        void BeginVillageProof(bool mayor=false)
        {
            BeginValley(mayor);
            CheckVillageOpening(mayor);
        }

        // Some workshop demonstrations fill the lane east of the hall.
        // Set the crossing before the world draws it and the opening save is made.
        void BeginWorkshopProof(bool mayor=false)
        {
            var valley=Town.NewValley(0,chosenValley,difficulty);
            valley.Bridges[0]=-9;
            valley.Mode=Difficulty.Normal; // A built hall and a player-chosen crossing.
            if(!valley.ValidBridges()) throw new Exception("Workshop crossing");
            BeginValley(mayor,valley);
            CheckVillageOpening(mayor);
        }

        void BeginRunaProof(bool mayor,bool workshop=false)
        {
            if(workshop) BeginWorkshopProof(mayor);
            else BeginVillageProof(mayor);
            ExecuteMap(MapCommand.Role,0);
            FocusResident(true);
            world.Size=zoom;
            if(!Personal || !town.GuidingHero || town.Planning!=mayor) throw new Exception("Runa handoff");
        }

        void StartGuidedProof()
        {
            BeginRunaProof(true);
        }

        // Older isolated fishing, hauling and room scenes start after research.
        void SeedStudy(Study branch)
        {
            town.Knowledge[(int)Study.Practice]=true;
            town.Knowledge[(int)branch]=true;
        }

        void TapPlan(int index,bool confirm=false)
        {
            RefreshScreen();
            var area=listArea;
            var row=BuildCard(index,area.width);
            var point=area.position+(confirm ? PlanButton(row).center : DirectPlan(index) ?
                new Vector2(row.xMax-32,row.center.y) : row.center);
            if(panel!=Panel.Construct || !area.Contains(point) || (confirm && expandedPlan!=index))
                throw new Exception($"Plan {index} outside book or not expanded");
            foreach(var type in new[]{GestureType.MouseDown,GestureType.MouseUp})
                BuildInput(area,new ListGesture {type=type,mousePosition=point});
            RefreshScreen();
            if(!confirm && (panel!=Panel.Construct || expandedPlan!=index))
                throw new Exception("Plan did not expand in place");
        }

        void ChoosePlan(int index)
        {
            buildOffset=PlanOffset(index);
            TapPlan(index);
            TapPlan(index,true);
        }

        ProofAction CheckWorkerCard(int step)
        {
            switch(step)
            {
                case 1:
                    difficulty=Difficulty.Easy;
                    chosenValley=Valley.Meadow;
                    BeginVillageProof();
                    SelectWorker(0);
                    toast="";
                    break;
                case 3: Shot("Neighbour"); break;
                case 4:
                    if(siteLayer.Q<SiteAction>("WorkDetails")==null) throw new Exception("Missing work details");
                    ExecuteMap(MapCommand.WorkDetails,0);
                    break;
                case 6: Shot("Details"); break;
                case 7:
                    Back();
                    if(follow!=0 || workerDetails) throw new Exception("Work details Back");
                    ExecuteMap(MapCommand.WorkDetails,0);
                    ExecuteMap(MapCommand.NextResident,0);
                    if(follow!=1 || workerDetails || Personal) throw new Exception("Next worker");
                    CloseInspector();
                    ExecuteMap(MapCommand.Role,0);
                    if(!town.GuidingHero) throw new Exception("Runa control");
                    toast="";
                    break;
                case 9: Shot("Walk"); break;
                case 10:
                    var t=Town.NewValley(17,mode:Difficulty.Easy);
                    t.ReleaseControl();
                    t.SetPlanning(false);
                    t.PackedSupper=false;
                    t.SetStock(Good.Flour,0);
                    t.SetStock(Good.Bread,0);
                    t.SetStock(Good.Log,0);
                    t.RegisterSite(new Site {Kind=Kind.Sawmill,Complete=true,X=-6});
                    t.RegisterSite(new Site {Kind=Kind.Woodcutter,Complete=true,Z=-6});
                    t.RegisterSite(new Site {Kind=Kind.Bakery,Complete=true,X=5});
                    var helper=t.HaulerAt(1);
                    for(int i=0;i<t.Adults;i++) t.Workers[i].Task=t.Workers[i]==helper ? Work.Idle : Work.Standby;
                    t.Sites[3].Stores[(int)Good.Flour]=1;
                    for(int i=0;i<600 && helper.Task!=Work.Processing;i++) t.Tick(.05f,busy:true);
                    if(helper.Task!=Work.Processing || helper.Purpose!=WorkPurpose.Help) throw new Exception("Automatic baking");
                    StartValley(null,t);
                    SelectWorker(t.Workers.IndexOf(helper));
                    world.Focus(helper.X,helper.Z);
                    toast="";
                    break;
                case 13: Shot("Helping"); break;
                case 14:
                    StartSettlementProof();
                    TakeCharge(false);
                    town.RegisterSite(new Site {Kind=Kind.Bakery,Complete=true,X=5});
                    town.SetStock(Good.Flour,0);
                    town.SetStock(Good.Bread,0);
                    if(!town.AssignHut(1,0)) throw new Exception("Baker appointment");
                    town.Tick(.05f,busy:true);
                    SelectWorker(0);
                    if(!WorkLine(SelectedWorker,WorkLocation(SelectedWorker)).Contains("flour"))
                        throw new Exception("Baker missing flour "+SelectedWorker.Task);
                    toast="";
                    break;
                case 17: Shot("Waiting"); break;
                case 18:
                    StartValley(null,Town.NewVillage(17,Difficulty.Normal,true));
                    SelectWorker(0);
                    toast="";
                    break;
                case 20: Shot("Mayor"); break;
                case 21:
                    CloseInspector();
                    ExecuteMap(MapCommand.Role,0);
                    toast="";
                    break;
                case 23: Shot("Stick"); break;
                case 24:
                    steering=true;
                    thumb=Vector2.right*36;
                    break;
                case 26: Shot("Drag"); break;
                case 27:
                    steering=false;
                    thumb=Vector2.zero;
                    break;
                case 29: Shot("Release"); break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckLedger(int step)
        {
            switch(step)
            {
                case 1:
                    difficulty=Difficulty.Easy;
                    chosenValley=Valley.Meadow;
                    BeginVillageProof();
                    if(!town.Place(Kind.Cottage,-5,0)) throw new Exception("Order cottage");
                    Advance(.5f);
                    toast="";
                    ExecuteMap(MapCommand.Overview,0);
                    break;
                case 3:
                    Shot("Ledger");
                    break;
                case 4:
                    foreach(string name in new[]{"Homes","Food","View food supply","Power"})
                    {
                        GuestAction(name);
                        if(panel==Panel.Ledger) throw new Exception("Open "+name);
                        Back();
                        if(panel!=Panel.Ledger) throw new Exception("Return from "+name);
                    }
                    GuestAction("Construction");
                    if(ledgerSite<0 || Carrier(ledgerSite)<0) throw new Exception("Missing delivery");
                    Shot("Construction");
                    break;
                case 5:
                    int index=Carrier(ledgerSite);
                    GuestAction(town.Workers[index].Name);
                    if(profile!=index) throw new Exception("Follow delivery");
                    Shot("Delivery");
                    break;
                case 6:
                    GuestAction("Back");
                    GuestAction("Back");
                    GuestAction("Work");
                    if(panel!=Panel.People || listLimit<=0) throw new Exception("Work register");
                    Shot("Register");
                    break;
                case 7:
                    GuestAction("Everyone");
                    GuestAction("Free time");
                    GuestAction("Done");
                    if(rosterFilter!=1 || roster.Count==0 || roster.Exists(i=>FreeWorker(town.Workers[i])))
                        throw new Exception("Active filter");
                    GuestAction("Active");
                    GuestAction("Free");
                    PeopleInput(new ListGesture {type=GestureType.ScrollWheel,mousePosition=listArea.center,delta=Vector2.up*100});
                    RefreshScreen();
                    if(peopleOffset!=listLimit) throw new Exception("Scroll register");
                    Shot("Last");
                    break;
                case 8:
                    GuestAction("Ledger");
                    GuestAction("Construction");
                    int selected=ledgerSite;
                    GuestAction("View site");
                    if(panel!=Panel.Map || selected<0 || site!=selected) throw new Exception("View site");
                    return ProofAction.Finish;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckBuilderBook(int step)
        {
            if(step<=5) return CheckToolbar(step);
            switch(step)
            {
                case 6:
                    TapPlan(1);
                    Shot("Cottage");
                    break;
                case 7:
                    PressPower("Power");
                    if(!PowerBook || expandedPlan!=-1 || buildOffset!=0) throw new Exception("Power tab");
                    Shot("Power");
                    break;
                case 8:
                    if(BuildCard(2,listArea.width).center.y>=listArea.height)
                        BuildInput(listArea,new ListGesture {type=GestureType.ScrollWheel,mousePosition=listArea.center,delta=Vector2.up*5});
                    TapPlan(2);
                    Shot("Battery");
                    break;
                case 9:
                    PressPower("Manage grid");
                    if(panel!=Panel.Power || page!=2) throw new Exception("Manage grid");
                    Back();
                    if(!PowerBook || expandedPlan!=2) throw new Exception("Return from grid");
                    Back();
                    PressPower("Research");
                    Back();
                    if(panel!=Panel.Construct || !PowerBook || expandedPlan!=-1) throw new Exception("Return from research");
                    RefreshScreen();
                    BuildInput(listArea,new ListGesture {type=GestureType.ScrollWheel,mousePosition=listArea.center,delta=Vector2.up*100});
                    TapPlan(BuildCount-1);
                    if(BuildCard(expandedPlan,listArea.width).yMax>listArea.height) throw new Exception("Workshop action clipped");
                    Shot("Engineering");
                    break;
                case 10: case 11: case 12: case 13: case 14:
                    string category=BuildFamilies[step-9].name;
                    PressPower(category);
                    if(buildGroup!=step-9 || expandedPlan!=-1 || buildOffset!=0) throw new Exception(category);
                    Shot(category);
                    break;
                case 15:
                    PressPower("Homes");
                    var point=listArea.position+BuildCard(1,listArea.width).center;
                    foreach(var type in new[]{GestureType.MouseDown,GestureType.MouseUp})
                        BuildInput(listArea,new ListGesture {type=type,mousePosition=point});
                    if(tool!=Tool.Place || blueprint!=Kind.FamilyCottage) throw new Exception("Cottage preview");
                    return ProofAction.Finish;
            }
            return ProofAction.Hold;
        }

        void BrowseBuildMenu()
        {
            if(world.BuildChoice(Kind.Fishery)==world.BuildPortrait(Kind.Fishery) ||
                world.BuildChoice(Kind.Warehouse)==world.BuildPortrait(Kind.Warehouse))
                throw new Exception("Unavailable buildings need muted artwork");
            int count=town.Sites.Count;
            foreach(var project in Projects)
            {
                var picture=world.BuildPortrait(project);
                if(!picture || !picture.IsCreated() || picture!=world.BuildPortrait(project))
                    throw new Exception("Missing or uncached Build model "+project);
            }
            if(world.BuildPortrait(Kind.Cottage)==world.BuildPortrait(Kind.FamilyCottage) ||
               world.BuildPortrait(Kind.Sawmill)==world.BuildPortrait(Kind.Sawmill,4,4) ||
               town.Sites.Count!=count) throw new Exception("Build model variants");
            PressPower("All projects");
            foreach(var project in Projects)
            {
                int hits=0;
                foreach(var family in BuildFamilies)
                    if(Array.IndexOf(family.items,project)>=0) hits++;
                if(hits!=1) throw new Exception("Build category for "+project);
            }
            var area=new Rect(0,0,listArea.width,BuildHeight);
            var first=BuildCard(0,area.width);
            for(int i=1;i<Projects.Length;i++)
                if(BuildCard(i,area.width).size!=first.size) throw new Exception("Unequal Build cards");
            void Send(GestureType type,Vector2 point,float wheel=0) =>
                BuildInput(area,new ListGesture {type=type,mousePosition=point,delta=new Vector2(0,wheel)});
            var start=first.center+Vector2.up*180;
            Send(GestureType.MouseDown,start);
            Send(GestureType.MouseDrag,start-Vector2.up*130);
            Send(GestureType.MouseUp,start-Vector2.up*130);
            if(panel!=Panel.Construct || buildOffset<=0) throw new Exception("Build drag selected a project");
            var thumb=new Vector2(area.xMax-5,area.yMax-10);
            Send(GestureType.MouseDown,thumb);
            Send(GestureType.MouseDrag,new Vector2(thumb.x,0));
            Send(GestureType.MouseUp,new Vector2(thumb.x,0));
            if(buildOffset!=0 || panel!=Panel.Construct) throw new Exception("Build scrollbar");
            Send(GestureType.MouseDown,start);
            Send(GestureType.MouseDrag,start-Vector2.up*40);
            Send(GestureType.MouseUp,start);
            if(panel!=Panel.Construct || buildOffset!=0) throw new Exception("Drag back selected a project");
            Send(GestureType.ScrollWheel,first.center,200);
            if(BuildCard(BuildCount-1,area.width).yMax!=area.yMax || expandedPlan!=-1)
                throw new Exception("Last plan outside book or drag expanded a plan");
            int warehouse=Array.IndexOf(Projects,(Kind?)Kind.Warehouse);
            ChoosePlan(warehouse);
            if(panel!=Panel.Knowledge || inspected!=Study.Sawing || tool==Tool.Place)
                throw new Exception("Locked warehouse must explain its prerequisite");
            Back();
            if(panel!=Panel.Construct || buildGroup!=AllProjects || expandedPlan!=warehouse || buildOffset!=PlanOffset(warehouse))
                throw new Exception("Return from locked Warehouse");
            Back();
            if(expandedPlan!=-1) throw new Exception("Collapse warehouse");
            PressPower("Homes");
            if(buildGroup!=0 || buildOffset!=0) throw new Exception("Reopen Build");
        }

        void VerifyMix()
        {
            var tracks=world.GetComponents<AudioSource>();
            AudioSource Track(string name) => Array.Find(tracks,s=>s.clip && s.clip.name==name);
            var trees=Track("Birches"); var water=Track("Brook");
            if(tracks.Length!=2 || !trees || !water) throw new Exception("Nature assets");
            world.Focus(8,0);
            world.UpdateAtmosphere(2,false,true);
            foreach(var track in tracks)
                if(!track.loop || !track.isPlaying || track.volume<=0) throw new Exception("Loop "+track.name);
            // The first piece was selected on entry, before this proof frame.
            if(!music) UpdateMusic(.5f,true,true);
            if(!tune.isPlaying || tune.loop || tune.volume<=0) throw new Exception("Village music");
            if(music && (!outgoing.isPlaying || outgoing.clip.name!="FjordLights" || outgoing.volume<=0))
                throw new Exception("Opening fade");
            var heard=new System.Collections.Generic.HashSet<string>();
            if(pieces.Length!=6) throw new Exception("Expected six village pieces");
            for(int round=0;round<2;round++)
            {
                heard.Clear();
                for(int i=0;i<pieces.Length;i++)
                {
                    UpdateMusic(FadeSeconds,true,true);
                    if(!tune.isPlaying || tune.loop || outgoing.isPlaying)
                        throw new Exception("Playback after fade "+tune.clip.name);
                    if(!heard.Add(tune.clip.name)) throw new Exception("Playlist repeated "+tune.clip.name);
                    var last=tune.clip;
                    tune.time=last.length-FadeSeconds+.1f;
                    UpdateMusic(FadeSeconds/2,true,true);
                    if(tune.clip==last || outgoing.clip!=last || !tune.isPlaying || !outgoing.isPlaying ||
                        tune.volume<=0 || Mathf.Abs(tune.volume-outgoing.volume)>.01f)
                        throw new Exception("Crossfade from "+last.name);
                }
                if(!heard.SetEquals(pieces)) throw new Exception("Missing piece");
            }
            UpdateMusic(1,true,false);
            if(tune.isPlaying || outgoing.isPlaying || !trees.isPlaying) throw new Exception("Muted during fade");
            world.Focus(0,0);
            world.UpdateAtmosphere(2,false,true);
            if(water.volume>0) throw new Exception("Distance mix");
            world.UpdateAtmosphere(2,false,false);
            UpdateMusic(FadeSeconds,false,true);
            if(trees.isPlaying || !tune.isPlaying || tune.clip.name!="FjordLights") throw new Exception("Nature control");
            UpdateMusic(1,true,false);
            Debug.Log("VALLEY title, two rounds of six village pieces, crossfade, music and nature controls passed");
        }
        void StartProofIfRequested()
        {
            var args=Environment.GetCommandLineArgs();
            int i=Array.IndexOf(args,"-valleyProof");
            if(i<0 || i+1>=args.Length) return;
            folder=args[i+1];
            int selection=Array.IndexOf(args,"-valleyScenario");
            if(selection>=0) scenario=selection+1<args.Length ? args[selection+1] : "";
            Directory.CreateDirectory(folder);
            proof=true;
            if(scenario!="interface-motion") daylight=MenuSettled;
            Application.logMessageReceived += (_, __, type) =>
            {
                if(type==LogType.Exception || type==LogType.Error || type==LogType.Assert) playerError=true;
            };
            Application.runInBackground=true;
            // Concurrent packaged builds share the same macOS preferences.
            ValleySave.Prefix="proof."+Guid.NewGuid().ToString("N")+".";
            Application.quitting += () =>
            {
                foreach(string suffix in new[]{"hints","0","1","head","crowd.0","crowd.1","crowd.head"})
                    PlayerPrefs.DeleteKey(ValleySave.Prefix+suffix);
                PlayerPrefs.Save();
            };
        }
        static void CheckTravellingGear()
        {
            var runa=new ResidentRig(Worker.HeroFace,"Runa");
            try
            {
                runa.Pose(0,0,Good.None,0);
                var idle=runa.Skin.vertices;
                void CheckForearms(Vector3[] pose)
                {
                    foreach(int side in new[]{-1,1})
                    {
                        Vector3 Point(float mark) => ResidentRig.SampleArm(pose,side*mark);
                        float length=Vector3.Distance(Point(.35f),Point(.58f));
                        if(Mathf.Abs(length/runa.SourceForearm(side)-.9f)>.001f)
                            throw new Exception("Traveller forearm ratio "+length/runa.SourceForearm(side));
                    }
                }
                CheckForearms(idle);
                var uv=new System.Collections.Generic.List<Vector4>();
                runa.Skin.GetUVs(0,uv);
                runa.Pose(0,0,Good.None,0,smile:1);
                var happy=runa.Skin.vertices;
                bool lip=false,cheek=false;
                for(int i=0;i<idle.Length;i++)
                {
                    if(happy[i]==idle[i]) continue;
                    if(uv[i].z!=1) throw new Exception("Expression moved non-face geometry");
                    if(happy[i].y<=idle[i].y) continue;
                    lip|=uv[i].y>.59f;
                    cheek|=uv[i].y>.36f && uv[i].y<.49f;
                }
                if(!lip || !cheek) throw new Exception("Missing lip or cheek lift");
                runa.Pose(0,0,Good.None,0);
                if(!System.Linq.Enumerable.SequenceEqual(idle,runa.Skin.vertices))
                    throw new Exception("Smile did not settle");
                int hem=-1;
                for(int i=0;i<idle.Length;i++)
                    if(uv[i].w<0 && uv[i].z==0 && (hem<0 || idle[i].y<idle[hem].y)) hem=i;
                if(hem<0 || idle[hem].y<.4f || idle[hem].y>.6f || idle[hem].z>=0 || idle[hem].z<-.18f)
                    throw new Exception("Travelling cloak fit");
                float travel=0;
                var runningBend=new float[2];
                var raisedWrist=new bool[2];
                var walkingBend=new float[2];
                bool airborne=false, landed=false;
                for(int i=0;i<8;i++)
                {
                    runa.Pose(i/8f,1,Good.None,0);
                    var walk=runa.Skin.vertices;
                    CheckForearms(walk);
                    travel=Mathf.Max(travel,Vector3.Distance(idle[hem],walk[hem]));
                    runa.Pose(i/8f,1,Good.None,0,run:1);
                    var run=runa.Skin.vertices;
                    CheckForearms(run);
                    float sole=float.MaxValue;
                    foreach(var vertex in run) sole=Mathf.Min(sole,vertex.y);
                    airborne|=sole>.012f;
                    landed|=Mathf.Abs(sole)<.005f;
                    foreach(int side in new[]{-1,1})
                    {
                        float Length(Vector3[] pose) => Vector3.Distance(ResidentRig.SampleArm(pose,side*.16f),
                            ResidentRig.SampleArm(pose,side*.32f));
                        float ratio=Length(run)/Length(walk);
                        if(Mathf.Abs(ratio-1)>.05f) throw new Exception("Running upper arm stretch "+ratio);
                        float Bend(Vector3[] pose) => Vector3.Angle(ResidentRig.SampleArm(pose,side*.32f)-ResidentRig.SampleArm(pose,side*.16f),
                            ResidentRig.SampleArm(pose,side*.59f)-ResidentRig.SampleArm(pose,side*.39f));
                        int index=side<0 ? 0 : 1;
                        var forearm=ResidentRig.SampleArm(run,side*.58f)-ResidentRig.SampleArm(run,side*.35f);
                        raisedWrist[index]|=forearm.z>0 && forearm.y>.012f;
                        runningBend[index]+=Bend(run);
                        walkingBend[index]+=Bend(walk);
                    }
                }
                if(!airborne || !landed) throw new Exception("Missing running flight or landing");
                for(int i=0;i<2;i++)
                {
                    if(runningBend[i]<walkingBend[i]+8*20) throw new Exception("Stiff running elbow");
                    if(!raisedWrist[i]) throw new Exception("Running wrist stays below the elbow on side "+i);
                }
                if(travel<.01f) throw new Exception("Cloak stride");
                for(int phase=0;phase<8;phase++)
                {
                    runa.Pose(phase/8f,1,Good.Log,0,hold:ResidentRig.Hold.Trout);
                    var pose=runa.Skin.vertices;
                    foreach(int side in new[]{-1,1})
                    {
                        Vector3 Point(float mark) => ResidentRig.SampleArm(pose,side*mark);
                        float arm=Vector3.Distance(Point(.16f),Point(.35f))+Vector3.Distance(Point(.35f),Point(.58f));
                        var palm=Quaternion.Inverse(runa.LoadRotation)*(Point(.68f)-runa.Grip);
                        if(arm>.31f || side*palm.x<.045f || side*palm.x>.13f || palm.y>0 || palm.y<-.105f ||
                            Mathf.Abs(palm.z)>.075f || runa.Grip.z>.22f)
                            throw new Exception($"Trout support at phase {phase}, side {side}, arm {arm}, palm {palm}");
                    }
                }
                runa.Pose(.25f,1,Good.Log,0);
                CheckForearms(runa.Skin.vertices);
                if(runa.Grip.z<.2f || runa.Skin.vertices[hem].z>0) throw new Exception("Traveller load");
                runa.Pose(0,0,Good.None,1,0,1);
                var working=runa.Skin.vertices;
                CheckForearms(working);
                if(!Array.Exists(working,p=>Vector3.Distance(p,runa.ToolGrip)<.04f))
                    throw new Exception("Traveller lost tool");
                runa.Pose(0,0,Good.None,0,1);
                if(runa.Skin.vertices[hem].y<.1f) throw new Exception("Cloak drags while tending");
                runa.Pose(0,0,Good.None,0);
                if(runa.Skin.vertices[hem]!=idle[hem]) throw new Exception("Cloak did not settle");
                Debug.Log("VALLEY travelling cloak, carrying and tending passed");
            }
            finally { Destroy(runa.Skin); }
        }

        void Shot(string name)
        {
            // Compare the current paint rectangles. Resolved geometry may still be a frame behind.
            if(TouchControls)
            {
                static Rect Bounds(VisualElement item) => new Rect(item.style.left.value.value,
                    item.style.top.value.value,item.style.width.value.value,item.style.height.value.value);
                void Inspect(VisualElement layer)
                {
                    foreach(var plate in layer.Children())
                    {
                        if(plate is not (GamePlate or MailPlate)) continue;
                        var r=Bounds(plate);
                        foreach(var frame in layer.Children())
                        {
                            if(frame is not GameFrame) continue;
                            var outer=Bounds(frame);
                            if(!outer.Contains(r.center)) continue;
                            float left=r.xMin-outer.xMin,right=outer.xMax-r.xMax;
                            if(Mathf.Min(left,right)<4)
                                Debug.Log($"VALLEY GUTTER {name} {panel} {r} in {outer} L{left} R{right}");
                        }
                    }
                }
                Inspect(artLayer);
                Inspect(panelArt);
            }
            ScreenCapture.CaptureScreenshot(Path.Combine(folder,name+".png"));
        }
        void FrameFiring(int index)
        {
            var workshop=town.Sites[index];
            for(int i=0;i<600 && !town.Firing(workshop);i++) town.Tick(.05f);
            Advance(.5f);
            if(!town.Firing(workshop)) throw new Exception("Unstaffed furnace");
            toast="";
            FrameWorkshop(workshop.X,workshop.Z,2.5f);
        }

        void FrameWorkshop(float x,float z,float size)
        {
            var axis=world.View.transform.forward;
            world.Focus(x+axis.x*1.06f,z-axis.z*1.06f);
            world.Size=zoom=narrow ? size*1.52f : size;
        }

        void PackMineLogs(int braces)
        {
            var shed=town.Sites.Find(s=>s.Kind==Kind.Woodcutter && s.Logs>braces);
            if(shed==null || town.MoveTo(shed.GateX,shed.GateZ)!="") throw new Exception("Find stocked rack");
            Advance(24);
            for(int i=0;i<=braces;i++)
                if(!town.TakeLog(shed)) throw new Exception("Take log from rack");
            town.MoveTo(0,1);
            Advance(24);
            // Keep the extra log in the pack until the ore returns. A sawmill can use public fuel.
        }

        void ScoutSecret(Secret kind)
        {
            int index=0;
            while(town.Lead(index).Kind!=kind) index++;
            ReadRumour(index);
            var clue=CurrentClue;
            FollowLead();
            Advance(42);
            if(!town.AtSecret(kind) || town.ClaimedSecret(kind)) throw new Exception("Discovery walk "+kind);
            FrameWorkshop(clue.X,clue.Z+.12f,2.7f);
            for(int i=0;i<4;i++)
            {
                world.Turn(1);
                Pick(world.SecretPixel(clue));
                if(panel!=Panel.Rumour || CurrentClue.Kind!=kind) throw new Exception("Pick "+kind+" bearing "+i+" opened "+panel+" overview "+overview);
                Back();
            }
            toast="";
            Shot("Trail"+kind+(town.Map==Valley.Meadow ? "" : town.Map.ToString()));
        }

        void CheckRack(int count,string shot)
        {
            FrameWorkshop(-7,3.5f,2.4f);
            toast="";
            world.CheckStoredTimber(town.Sites[1]);
            int shown=Array.FindAll(world.GetComponentsInChildren<MeshRenderer>(),r=>r.name=="Stored fir").Length;
            if(town.Sites[1].Logs!=count || shown!=count) throw new Exception($"Rack {shot}: {shown} visible, {town.Sites[1].Logs} stored");
            Shot(shot);
        }

        // An unnumbered frame advances normally. Hold means the scenario owns time.
        enum ProofAction { Advance, Hold, Finish }
        string scenario;
        const int GemMineFrames=36;
        int scenarioEnd;

        ProofAction CheckRescue(int step)
        {
            void Help()
            {
                OpenFoodReport();
                GuestAction("Food options");
            }
            switch(step)
            {
                case 1:
                    difficulty=Difficulty.Hard;
                    chosenValley=Valley.Meadow;
                    BeginVillageProof();
                    OpenFoodReport();
                    if(town.Tutorial!=Lesson.Off || town.CoveredAtNextSupper()!=0) throw new Exception("Hard start");
                    Shot("Short");
                    break;
                case 2:
                    GuestAction("Bread report");
                    GuestAction("Trace bread chain");
                    GuestAction("Food options");
                    Back();
                    if(panel!=Panel.Chain || chainKind!=Kind.Bakery) throw new Exception("Chain return");
                    GuestAction("Food options");
                    GuestAction("View camp");
                    if(site!=0 || !town.Sites[0].Suspended || town.Available(Good.Plank)!=5) throw new Exception("Camp preview");
                    Shot("Camp");
                    break;
                case 3:
                    Deselect();
                    Help();
                    Shot("Choices");
                    break;
                case 4:
                    GuestAction("Guide Runa");
                    if(!town.GuidingHero || town.Workers[town.Adventurer].Task!=Work.Manual) throw new Exception("Explicit control");
                    ExecuteMap(MapCommand.More,0);
                    GuestAction("Fish once  ·  Skill 0/3");
                    for(int i=0;i<80 && !town.Workers[town.Adventurer].Catch;i++) Advance(.25f);
                    if(!town.Workers[town.Adventurer].Catch || town.CoveredAtNextSupper()!=0) throw new Exception("Exclude catch");
                    ExecuteMap(MapCommand.Role,0);
                    Help();
                    Shot("Returning");
                    break;
                case 5:
                    Map();
                    for(int i=0;i<80 && town.Fish==0;i++) Advance(.25f);
                    if(town.CoveredAtNextSupper()!=1 || !Save()) throw new Exception("Fish home");
                    StartValley(saved);
                    Advance((Town.SupperTick-town.DayTick)/20f+1);
                    if(town.LastSupper!=1 || town.Fish!=0) throw new Exception("Supper result "+town.LastSupper);
                    OpenFoodReport();
                    Shot("Served");
                    break;
                case 6:
                    GuestAction("Food options");
                    GuestAction("View camp");
                    PressOrder(MapCommand.FoundHall);
                    Deselect();
                    Advance(35);
                    Help();
                    GuestAction("Plan Woodcutter");
                    if(tool!=Tool.Place || blueprint!=Kind.Woodcutter || town.Sites.Count!=1 || town.Available(Good.Plank)!=4)
                        throw new Exception("Unconfirmed plan");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckNumbers(int step)
        {
            if(step==1)
            {
                difficulty=Difficulty.Easy;
                chosenValley=Valley.Meadow;
                BeginVillageProof();
                town.Trees.Clear();
                if(!town.Place(Kind.Bakery,-5,0) || !town.Place(Kind.Bakery,0,-6)) throw new Exception("Test plots");
                town.Cancel(1);
                if(!town.Place(Kind.Bakery,-5,0)) throw new Exception("Rebuild");
                town.Sites[1].Complete=town.Sites[2].Complete=true;
                Advance(1);
                if(!Save()) throw new Exception("Save workplaces");
                var bad=ValleySave.Load();
                bad.Town.Sites[2].Number=3;
                if(ValleySave.Parse(JsonUtility.ToJson(bad))!=null) throw new Exception("Duplicate number accepted");
                bad.Town.Sites[2].Number=4;
                bad.Build="other";
                if(ValleySave.Parse(JsonUtility.ToJson(bad))!=null) throw new Exception("Other build accepted");
                StartValley(saved);
                OpenBread();
                GuestAction("Trace bread chain");
                GuestAction("›");
                Shot("Chain");
            }
            if(step==2)
            {
                GuestAction("View site");
                if(site!=2 || town.Sites[site].Number!=4) throw new Exception("Wrong oven");
                Shot("Inspector");
            }
            if(step==3) { PressOrder(MapCommand.Orders); Shot("Orders"); }
            if(step==4) { Map(); Open(Panel.Buildings); Shot("List"); }
            if(step==5)
            {
                GuestAction("Bakery #4");
                if(site!=2 || town.Sites[site].X!=-5) throw new Exception("Wrong list destination");
                Shot("Reopened");
            }
            return ProofAction.Hold;
        }

        ProofAction CheckBreadRisk(int step)
        {
            void StartCase(bool first)
            {
                trial=first ? Trial.BreadA : Trial.BreadB;
                GuestAction(first ? "Try bakery A" : "Try bakery B");
                if(!temporary || saved==null || panel!=Panel.Overview || town.FullSuppers()!=1 || Personal)
                    throw new Exception("Bread trial start");
                Shot(first ? "Flour" : "Labour");
            }
            void CheckMeals()
            {
                Map();
                Advance(108);
                if(town.LastSupper!=8) throw new Exception("First supper");
                Advance(Town.DaySeconds);
                if(town.LastSupper!=8 || !Save()) throw new Exception("Second supper");
                StartValley(saved);
                Open(Panel.Overview);
            }
            switch(step)
            {
                case 1:
                    BeginVillageProof();
                    ReturnToTitle();
                    regularCheckpoint=JsonUtility.ToJson(saved);
                    StartCase(true);
                    break;
                case 2:
                    GuestAction("Bakery #6 · No flour  ›");
                    if(panel!=Panel.Chain || page!=0 || chainSite!=0 || town.Available(Good.Bread)!=4)
                        throw new Exception("Trace current oven");
                    GuestAction("Check windmills");
                    GuestAction("Review pause");
                    if(site!=6 || !town.Sites[6].Suspended) throw new Exception("Preserve pause");
                    PressOrder(MapCommand.Suspend);
                    break;
                case 3:
                    CheckMeals();
                    Shot("Milled");
                    break;
                case 4:
                    ReturnToTitle();
                    StartCase(false);
                    break;
                case 5:
                    GuestAction("Bakery #6 · No worker  ›");
                    GuestAction("Review work priority");
                    if(site!=5 || town.Priority!=7 || !editingOrders) throw new Exception("Preserve priority");
                    PressOrder(MapCommand.Priority);
                    break;
                case 6:
                    CheckMeals();
                    Shot("Baked");
                    break;
                case 7:
                    ReturnToTitle();
                    if(temporary || JsonUtility.ToJson(saved)!=regularCheckpoint) throw new Exception("Regular progress");
                    StartCase(true);
                    town.SetStock(Good.Bread,8);
                    RefreshScreen();
                    if(hitLayer.Q<ScreenAction>("Bakery #6 · No flour  ›")!=null) throw new Exception("Two suppers");
                    town.SetStock(Good.Bread,0);
                    RefreshScreen();
                    if(hitLayer.Q<ScreenAction>("Food options")==null) throw new Exception("Preserve rescue");
                    Shot("Urgent");
                    break;
                case 8:
                    town.SetStock(Good.Bread,4);
                    town.Day=42;
                    RefreshScreen();
                    if(hitLayer.Q<ScreenAction>("Readiness")==null) throw new Exception("Preserve winter");
                    Shot("Autumn");
                    break;
                case 9:
                    StartValley(saved);
                    town.Suspend(5);
                    town.Trees.Clear();
                    bool placed=false;
                    for(int z=-12;z<=12 && !placed;z++)
                        for(int x=-12;x<=12 && !placed;x++)
                            placed=town.Place(Kind.Bakery,x,z);
                    if(!placed) throw new Exception("Second bakery site");
                    var second=town.Sites[town.Sites.Count-1];
                    second.Complete=true;
                    Advance(.5f);
                    if(!Save()) throw new Exception("Save two ovens");
                    StartValley(saved);
                    Open(Panel.Overview);
                    GuestAction($"Bakery #{second.Number} · No flour  ›");
                    if(chainSite!=1 || chainKind!=Kind.Bakery) throw new Exception("Wrong bakery");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckDelay(int step)
        {
            void Prepare(bool flour)
            {
                difficulty=Difficulty.Easy;
                chosenValley=Valley.Meadow;
                BeginWorkshopProof();
                town.Trees.Clear();
                town.PackedSupper=false;
                town.DayTick=Town.SupperTick-800;
                town.SetStock(Good.Grain,1);
                town.SetStock(Good.Flour,flour ? 0 : 1);
                town.RegisterSite(new Site {Kind=Kind.Windmill,X=0,Z=-5,Complete=true,Suspended=true});
                town.RegisterSite(new Site {Kind=Kind.Quarry,X=-5,Z=0,Complete=true});
                town.RegisterSite(new Site {Kind=Kind.Bakery,X=5,Z=0,Complete=true});
                if(!flour)
                {
                    town.Prioritize(2);
                    for(int i=1;i<town.Adults;i++) town.Workers[i].Task=Work.Standby;
                }
                Advance(1);
                OpenBread();
                GuestAction("Trace bread chain");
            }
            void Supper()
            {
                Map();
                Advance(39);
                if(town.LastSupper!=4) throw new Exception("Bread delivery "+town.LastSupper);
                OpenFoodReport();
            }
            switch(step)
            {
                case 1:
                    Prepare(true);
                    Shot("NoFlour");
                    break;
                case 2:
                    GuestAction("Check windmills");
                    if(chainKind!=Kind.Windmill || !town.Sites[1].Suspended) throw new Exception("Inspect supply");
                    Shot("Paused");
                    break;
                case 3:
                    GuestAction("Review pause");
                    if(site!=1 || !town.Sites[1].Suspended) throw new Exception("Explicit resume");
                    PressOrder(MapCommand.Suspend);
                    Supper();
                    Shot("Resumed");
                    break;
                case 4:
                    Prepare(false);
                    Shot("NoWorker");
                    break;
                case 5:
                    GuestAction("Review work priority");
                    if(site!=3 || !editingOrders || town.Priority!=2) throw new Exception("Keep current priority");
                    Shot("Priority");
                    break;
                case 6:
                    PressOrder(MapCommand.Priority);
                    Supper();
                    Shot("Fed");
                    break;
                case 7:
                    Prepare(false);
                    Map();
                    if(!town.AssignHut(3,1)) throw new Exception("Appoint baker");
                    Advance(.1f);
                    OpenBread();
                    GuestAction("Trace bread chain");
                    GuestAction("Review staff");
                    if(site!=3 || !staffingWorkshop || town.HutWorker(town.Sites[3])!=town.Workers[1])
                        throw new Exception("Keep appointed baker");
                    Shot("Staff");
                    break;
                case 8:
                    Prepare(true);
                    GuestAction("Check windmills");
                    GuestAction("Review pause");
                    PressOrder(MapCommand.Suspend);
                    Map();
                    town.SetStock(Good.Grain,0);
                    Advance(1);
                    OpenBread();
                    GuestAction("Trace bread chain");
                    GuestAction("Check windmills");
                    GuestAction("Check farms");
                    GuestAction("Food options");
                    Back();
                    if(chainKind!=Kind.Farm || panel!=Panel.Chain) throw new Exception("Missing farm");
                    break;
                case 9:
                    GuestAction("Windmill");
                    Map();
                    Advance(Town.DaySeconds);
                    OpenBread(1);
                    GuestAction("Trace bread chain");
                    GuestAction("Windmill");
                    if(page!=1 || hitLayer.Q<ScreenAction>("Check farms")!=null)
                        throw new Exception("Historical grain");
                    GuestAction("Today");
                    GuestAction("Compare");
                    if(!compareShifts || hitLayer.Q<ScreenAction>("Check farms")!=null)
                        throw new Exception("Historical comparison");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckChain(int step)
        {
            void Press(string caption)
            {
                SubmitButton(hitLayer.Q<ScreenAction>(caption) ?? throw new Exception("Missing button: "+caption));
                RefreshScreen();
            }
            if(step==1)
            {
                difficulty=Difficulty.Easy;
                chosenValley=Valley.Meadow;
                BeginVillageProof();
                OpenFoodReport();
                RefreshScreen();
                Press("Bread report");
                Shot("ChainEntry");
            }
            if(step==2)
            {
                Press("Trace bread chain");
                if(panel!=Panel.Chain || town.Tutorial!=Lesson.Off || Personal) throw new Exception("Missing chain");
                Shot("MissingBakery");
            }
            if(step==3)
            {
                Map();
                town.Trees.Clear();
                if(!town.Place(Kind.Bakery,-5,0) || !town.Place(Kind.Bakery,0,-6)) throw new Exception("Test bakeries");
                town.Sites[1].Complete=town.Sites[2].Complete=true;
                town.SetStock(Good.Flour,0);
                Advance(3);
                OpenBread();
                RefreshScreen();
                Press("Trace bread chain");
                if(town.Sites[1].Shift.Last!=SiteActivity.Flour) throw new Exception("Missing flour");
                Shot("FlourWait");
            }
            if(step==4)
            {
                Press("Compare");
                Shot("EarlyDays");
            }
            if(step==5)
            {
                Map();
                foreach(var worker in town.Workers) worker.Task=Work.Standby;
                town.SetStock(Good.Flour,1);
                Advance(2);
                OpenBread();
                RefreshScreen();
                Press("Trace bread chain");
                if(town.Sites[1].Shift.Last!=SiteActivity.Labour) throw new Exception("Missing labour");
                Shot("LabourWait");
            }
            if(step==6)
            {
                Map();
                town.Workers[0].Task=Work.Idle;
                Advance(.05f);
                OpenBread();
                RefreshScreen();
                Press("Trace bread chain");
                if(town.Sites[1].Shift.Last!=SiteActivity.Delivery || town.Sites[2].Shift.Last!=SiteActivity.Flour)
                    throw new Exception("Competing bakeries");
                Shot("IncomingFlour");
            }
            if(step==7)
            {
                Press("›");
                Press("View site");
                if(site!=2 || Personal || town.Priority!=0 || town.HaulPriority!=0 || town.Carried(Good.Flour)!=1)
                    throw new Exception("Wrong workplace or changed order");
                Shot("SecondBakery");
            }
            if(step==8)
            {
                PressOrder(MapCommand.TraceWork);
                RefreshScreen();
                if(panel!=Panel.Chain || chainKind!=Kind.Bakery || chainSite!=1 || page!=0 || compareShifts)
                    throw new Exception("Wrong bakery report");
                Press("Check windmills");
                if(chainKind!=Kind.Windmill) throw new Exception("Missing upstream stage");
                Press("Food options");
                Press("×");
                if(panel!=Panel.Chain || chainKind!=Kind.Windmill) throw new Exception("Lost missing stage");
                Press("×");
                if(panel!=Panel.Map || site!=2 || town.Priority!=0) throw new Exception("Lost bakery on return");
                Advance(Town.DaySeconds);
                PressOrder(MapCommand.Orders);
                PressOrder(MapCommand.Priority);
                if(town.Priority!=2) throw new Exception("Work first did not reach second bakery");
                town.SetStock(Good.Flour,2);
                foreach(var worker in town.Workers) worker.Task=Work.Idle;
            }
            if(step==9)
            {
                Advance(Town.DaySeconds);
                OpenBread();
                RefreshScreen();
                Press("Trace bread chain");
                Press("›");
                Press("Compare");
                var oven=town.Sites[2];
                if(oven.EarlierShift.Made!=0 || oven.PreviousShift.Made==0 || town.Priority!=2 || chainSite!=1)
                    throw new Exception("Expected output at the prioritised oven");
                Shot("SecondOvenDays");
            }
            if(step==10)
            {
                BeginVillageProof(true);
                Advance(3*Town.DaySeconds);
                if(!Save()) throw new Exception("Save chain");
                StartValley(saved);
                OpenBread(1);
                RefreshScreen();
                Press("Trace bread chain");
                if(page!=1 || town.Yesterday.Diners!=8) throw new Exception("Yesterday after restore");
                Shot("YesterdayOven");
            }
            if(step==11)
            {
                Press("Farm");
                Press("Windmill");
                if(chainKind!=Kind.Windmill || page!=1) throw new Exception("Follow chain");
                Shot("YesterdayMill");
            }
            if(step==12)
            {
                Press("Compare");
                if(!compareShifts || page!=1 || Personal) throw new Exception("Lost day on comparison");
                Shot("MillDays");
            }
            if(step==13)
            {
                Press("Bakery");
                Shot("BakeryDays");
            }
            if(step==14)
            {
                Press("Details");
                if(compareShifts || page!=1 || chainKind!=Kind.Bakery) throw new Exception("Lost comparison selection");
                Press("Today");
                Press("Yesterday");
                Press("×");
                if(panel!=Panel.Bread || page!=1 || Personal) throw new Exception("Return from chain");
            }
            return ProofAction.Hold;
        }

        ProofAction CheckSupplies(int step)
        {
            void Press(string caption)
            {
                SubmitButton(hitLayer.Q<ScreenAction>(caption) ?? throw new Exception("Missing button: "+caption));
                RefreshScreen();
            }
            if(step==1)
            {
                difficulty=Difficulty.Easy;
                chosenValley=Valley.Meadow;
                BeginVillageProof();
                town.Trees.Clear();
                town.RegisterSite(new Site{Kind=Kind.Woodcutter,X=-7,Z=4,Complete=true});
                town.RegisterSite(new Site{Kind=Kind.Sawmill,X=-4,Z=-1,Complete=true});
                town.RegisterSite(new Site{Kind=Kind.Quarry,X=5,Complete=true,StockTarget=2});
                town.RegisterSite(new Site{Kind=Kind.Kiln,Z=-5,Complete=true});
                town.SetStock(Good.Stone,2);
                town.SetStock(Good.Log,0);
                town.SetStock(Good.Plank,0);
                town.Sites[1].Stores[(int)Good.Log]=1;
                town.SetHaulers(0);
                Advance(4);
                OpenFoodReport();
                RefreshScreen();
                Press("Projects");
                Press("Supplies");
                if(panel!=Panel.Supplies || chainKind!=Kind.Sawmill || town.Sites[2].Shift.Last!=SiteActivity.Logs ||
                    town.Tutorial!=Lesson.Off || Personal) throw new Exception("Missing sawmill diagnosis");
                Shot("MillWithoutLog");
            }
            if(step==2) { Press("Logs"); Shot("OccupiedRack"); }
            if(step==3) { Press("Kiln"); Shot("KilnFuel"); }
            if(step==4) { Press("Quarry"); Shot("StoneTarget"); }
            if(step==5)
            {
                Press("Logs");
                Press("View site");
                if(site!=1 || town.CrewSize!=0 || town.Priority!=0) throw new Exception("Supplier selection");
                PressOrder(MapCommand.TraceWork);
                RefreshScreen();
                if(panel!=Panel.Supplies || chainKind!=Kind.Woodcutter || page!=0 || compareShifts)
                    throw new Exception("Wrong rack report");
                Press("Planks");
                Press("View site");
                if(site!=2 || panel!=Panel.Map) throw new Exception("Missing sawmill inspector");
                PressOrder(MapCommand.TraceWork);
                RefreshScreen();
                Press("Logs");
                Press("View site");
                PressOrder(MapCommand.MoreHauling);
                if(town.CrewSize!=1) throw new Exception("Hire a porter from the rack");
                Map();
                Advance(.05f);
                ShowProjects(null);
                RefreshScreen();
                Press("Supplies");
                if(town.Sites[2].Shift.Last!=SiteActivity.Delivery) throw new Exception("Assigned delivery");
                Shot("MillHaul");
            }
            if(step==6)
            {
                Map();
                Advance(40);
                ShowProjects(null);
                RefreshScreen();
                Press("Supplies");
                if(town.Available(Good.Plank)!=2) throw new Exception("Missing planks");
                Shot("MillSupplied");
            }
            if(step==7)
            {
                Map();
                Advance(2*Town.DaySeconds);
                ShowProjects(null);
                RefreshScreen();
                Press("Supplies");
                Press("Planks");
                Press("Compare");
                if(town.Sites[2].EarlierShift.Made!=2 || town.Sites[2].PreviousShift.Made!=0)
                    throw new Exception("Compare mill output");
                Shot("SawDays");
            }
            if(step==8)
            {
                Press("Quarry");
                Press("View site");
                if(site!=3 || Personal || town.Sites[3].StockTarget!=2) throw new Exception("Inspect exact quarry");
            }
            if(step==9)
            {
                town.RegisterSite(new Site{Kind=Kind.Blacksmith,X=6,Z=-6,Complete=true});
                town.RegisterSite(new Site{Kind=Kind.Farm,X=8,Z=6,Complete=true});
                town.RegisterSite(new Site{Kind=Kind.Windmill,X=0,Z=6,Complete=true});
                town.RegisterSite(new Site{Kind=Kind.Bakery,X=-8,Z=-6,Complete=true});
            }
            if(step>=9 && step<=16)
            {
                int index=step-8;
                var kind=town.Sites[index].Kind;
                SelectSite(index,true);
                PressOrder(MapCommand.TraceWork);
                RefreshScreen();
                if(panel!=(index<=5 ? Panel.Supplies : Panel.Chain) || chainKind!=kind || chainSite!=0 || compareShifts || page!=0)
                    throw new Exception("Wrong report for "+kind);
                Press("×");
                if(panel!=Panel.Map || site!=index) throw new Exception("Wrong return from "+kind);
                var door=siteLayer.Q<SiteAction>(nameof(MapCommand.Inside));
                if((door!=null)!=SelectedSite.Enterable || door!=null &&
                    (door.text!=(BuildingModel.HasInterior(kind) ? "Inside" : "Manage") || door.Bounds.width<44 || door.Bounds.height<44))
                    throw new Exception("Wrong portrait entry for "+kind);
                Shot("Inspect"+kind);
            }
            if(step==17 || step==18)
            {
                PressOrder(MapCommand.Suspend,step==17 ? "Suspend" : "Resume");
                RefreshScreen();
                var staff=siteLayer.Q<SiteAction>(nameof(MapCommand.WorkshopStaff));
                if(SelectedSite.Kind!=Kind.Bakery || SelectedSite.Suspended!=(step==17) ||
                    staff==null || staff.enabledSelf==SelectedSite.Suspended)
                    throw new Exception("Bakery staff availability");
                Shot(step==17 ? "PausedBakery" : "RunningBakery");
            }
            if(step==19)
            {
                var orders=siteLayer.Q<SiteAction>(nameof(MapCommand.Orders));
                if(orders.childCount!=1 || orders[0].pickingMode!=PickingMode.Ignore)
                    throw new Exception("Decorative art must leave the order target intact");
                orders.Focus();
            }
            if(step==20)
            {
                var orders=siteLayer.Q<SiteAction>(nameof(MapCommand.Orders));
                if(orders.panel.focusController.focusedElement!=orders) throw new Exception("Orders lost focus");
                Shot("OrdersFocus");
            }
            if(step==21)
            {
                town.Ore=6;
                town.Charcoal=3;
                SelectSite(5,true);
                RefreshScreen();
                if(siteLayer.Q<SiteAction>(nameof(MapCommand.QueueIron))==null)
                    throw new Exception("Missing forge queue");
                Shot("QueueReady");
            }
            if(step==22)
            {
                SelectSite(8,true);
                var bakery=SelectedSite;
                PressOrder(MapCommand.Inside,"Inside");
                if(panel!=Panel.Room || world.View.enabled || !villageRoom || visit?.House!=bakery || bakery.Kind!=Kind.Bakery)
                    throw new Exception("Portrait door missed the bakery");
                Shot("BakeryServices");
            }
            if(step==23)
            {
                Back();
                if(panel!=Panel.Map || visit!=null) throw new Exception("Could not leave the bakery");
            }
            if(step==24)
            {
                SelectSite(8,true);
                town.SetStock(Good.Bread,6);
                PressOrder(MapCommand.Orders);
                PressOrder(MapCommand.StockTarget,"−");
                if(SelectedSite.StockTarget<=0) throw new Exception("Set bread target");
                Shot("Orders");
            }
            if(step==25)
            {
                PressOrder(MapCommand.DoneOrders);
                PressOrder(MapCommand.WorkshopStaff);
                RefreshScreen();
                StaffInput(new ListGesture {type=GestureType.ScrollWheel,mousePosition=listArea.center,delta=Vector2.up*100});
                if(staffOffset!=listLimit || listLimit<=0 || candidates.Count==0) throw new Exception("Browse staff");
                var tap=listArea.center;
                StaffInput(new ListGesture {type=GestureType.MouseDown,mousePosition=tap});
                StaffInput(new ListGesture {type=GestureType.MouseUp,mousePosition=tap});
                if(CandidateIndex()<0 || town.HutWorker(SelectedSite)!=null) throw new Exception("Preview staff");
                Shot("Staff");
            }
            if(step==26)
            {
                var choice=hutCandidate;
                PressOrder(MapCommand.Assign);
                if(town.HutWorker(SelectedSite)!=choice) throw new Exception("Assign baker");
                PressOrder(MapCommand.DoneWorkshop);
                SelectSite(6,true);
                PressOrder(MapCommand.Fields);
                bool sow=SelectedSite.SowFirst;
                PressOrder(MapCommand.Sow);
                if(SelectedSite.SowFirst==sow) throw new Exception("Change field priority");
                Shot("Fields");
            }
            if(step==27)
            {
                PressOrder(MapCommand.DoneFields);
                if(editingField) throw new Exception("Leave fields");
            }
            return ProofAction.Hold;
        }

        ProofAction CheckHousing(int step)
        {
            if(step==1)
            {
                FourCottages();
                town.PackedSupper=false;
                town.SetStock(Good.Bread,10);
                town.SetStock(Good.Plank,8);
                PlaceMode(Kind.Cottage);
                if(town.CottagePlan().Missing!=4) throw new Exception("Budget four more loaves");
                Shot("HousingBudget");
            }
            if(step==2)
            {
                ProofPlot(Kind.Cottage,5,4);
                RotatePlan();
                Shot("HousingSite");
            }
            if(step==3)
            {
                GuestAction("Projects");
                GuestAction("Back to plan");
                if(town.Sites.Count!=5 || planFacing!=1 || target!=new Vector2Int(5,4) ||
                    town.Available(Good.Plank)!=8) throw new Exception("Preview changed orders");
                town.SetStock(Good.Bread,14);
                if(town.CottagePlan().Missing!=0) throw new Exception("Two suppers covered");
                Shot("HousingReady");
            }
            if(step==4)
            {
                GuestAction("Build here");
                if(town.Beds!=8 || town.PlannedBeds()!=2 || !Save()) throw new Exception("Pending cottage");
                StartValley(saved);
                PlaceMode(Kind.Cottage);
                if(town.CottagePlan().Total!=12) throw new Exception("Count earlier order");
                Shot("HousingQueue");
            }
            if(step==5)
            {
                Map();
                Advance(100);
                if(town.Beds!=10 || town.PlannedBeds()!=0 || town.Villagers!=8)
                    throw new Exception("Two new beds without an automatic invitation");
            }
            return ProofAction.Hold;
        }

        ProofAction CheckProjects(int step)
        {
            void Press(string caption)
            {
                SubmitButton(hitLayer.Q<ScreenAction>(caption) ?? throw new Exception("Missing button: "+caption));
                RefreshScreen();
            }
            if(step==1)
            {
                difficulty=Difficulty.Easy;
                chosenValley=Valley.Meadow;
                BeginVillageProof();
                town.Trees.Clear();
                town.SetStock(Good.Stone,2);
                PlaceMode(Kind.Windmill);
                target=new Vector2Int(-5,0);
                PreviewPlan(target.Value);
                RotatePlan();
                Shot("MillCost");
            }
            if(step==2)
            {
                Press("Projects");
                if(town.Tutorial!=Lesson.Off || panel!=Panel.Projects || town.Projects(projectPlan).Left.Stone!=-1) throw new Exception("Forecast stone");
                Shot("MillPlan");
            }
            if(step==3)
            {
                Press("Supplies");
                if(panel!=Panel.Supplies || chainKind!=Kind.Quarry) throw new Exception("Trace missing stone");
                Press("Logs");
                Press("Projects");
                Press("Back to plan");
                if(panel!=Panel.Map || tool!=Tool.Place || target!=new Vector2Int(-5,0) || planFacing!=1 ||
                    town.Sites.Count!=1 || town.Available(Good.Plank)!=5) throw new Exception("Preserve plan");
                Press("Build here");
                if(town.Sites.Count!=2 || town.Sites[1].Facing!=1) throw new Exception("Place despite shortage");
                Deselect();
                Advance(.05f);
                if(!Save() || saved.Town.Projects().Travelling.Planks!=1) throw new Exception("Save building cargo");
                StartValley(saved);
                PlaceMode(Kind.Cottage);
                target=new Vector2Int(0,-6);
                PreviewPlan(target.Value);
                Shot("CottageCost");
            }
            if(step==4)
            {
                Press("Projects");
                if(town.Projects(projectPlan).Left.Planks!=-1) throw new Exception("Timber protection");
                Shot("CottagePlan");
            }
            if(step==5)
            {
                Press("×");
                if(tool!=Tool.Place || target!=new Vector2Int(0,-6)) throw new Exception("Close to cottage");
                Press("Build here");
                if(town.Sites.Count!=3) throw new Exception("Cottage placement");
                town.Suspend(2);
                Deselect();
                OpenFoodReport();
                RefreshScreen();
                Press("Projects");
                if(panel!=Panel.Projects || projectPlan.HasValue || town.Projects().Active!=1)
                    throw new Exception("Active projects");
                Shot("ActiveProjects");
            }
            if(step==6)
            {
                Press("›");
                Press("Supplies");
                Press("×");
                if(panel!=Panel.Projects || page!=1) throw new Exception("Browse paused sites");
                Shot("PausedProject");
            }
            if(step==7)
            {
                Press("×");
                if(panel!=Panel.Overview || Personal) throw new Exception("Return to Overview");
                Press("Projects");
                Press("View site");
                if(site!=1 || panel!=Panel.Map || town.Sites.Count!=3) throw new Exception("Focus mill");
                Shot("MillSite");
            }
            return ProofAction.Hold;
        }

        ProofAction CheckFlows(int step)
        {
            void Press(string caption)
            {
                SubmitButton(hitLayer.Q<ScreenAction>(caption) ?? throw new Exception("Missing button: "+caption));
                RefreshScreen();
            }
            if(step==1)
            {
                difficulty=Difficulty.Easy;
                chosenValley=Valley.Meadow;
                BeginVillageProof(true);
                OpenFoodReport();
                RefreshScreen();
                if(hitLayer.Q<ScreenAction>("Yesterday · Food unchanged  ›")!=null)
                    throw new Exception("Invented yesterday");
                Press("Trends");
                if(panel!=Panel.Trends || town.History.Count!=0) throw new Exception("New village trends");
                Shot("FirstTrends");
            }
            if(step==2)
            {
                Press("×");
                if(panel!=Panel.Overview) throw new Exception("Return from trends");
                Back();
                Advance(8*Town.DaySeconds);
                for(int i=1;i<town.Sites.Count;i++)
                    if(town.Sites[i].Kind==Kind.Bakery && !town.Sites[i].Suspended) town.Suspend(i);
                Advance(Town.DaySeconds);
                if(town.History.Count!=7 || !Save()) throw new Exception("Save week");
                StartValley(saved);
                if(town.History.Count!=7 || town.Day!=10) throw new Exception("Restore week");
                if(town.Flow(1).Net>=0 || town.Flow(1).Closing<=0 || town.Flow(7).Net<=0)
                    throw new Exception($"Expected stocked decline and earlier surplus: {town.Flow(1).Net}, {town.Flow(7).Net}");
                OpenFoodReport();
                RefreshScreen();
                int week=0;
                for(int age=1;age<=7;age++) week+=town.Flow(age).Net;
                if(week<=0 || town.FullSuppers()<2 || town.Flow(1).Made!=0 || town.Flow(1).Used!=8)
                    throw new Exception("Loss despite a positive week");
                string before=JsonUtility.ToJson(town);
                Press("Yesterday · Food down 8 portions  ›");
                if(panel!=Panel.Trends || trendAge!=1 || page!=0) throw new Exception("Inspect yesterday");
                Press("×");
                if(panel!=Panel.Overview || JsonUtility.ToJson(town)!=before) throw new Exception("Changed village");
                Press("Trends");
                if(trendAge!=0) throw new Exception("Return to partial day");
                Shot("FoodWeek");
            }
            if(step==3)
            {
                Press("›");
                Press("›");
                Press("Older");
                if(page!=(int)Good.Plank || trendAge!=1) throw new Exception("Inspect planks");
                Shot("PlankWeek");
            }
            if(step==4)
            {
                for(int i=1;i<7;i++) Press("Older");
                if(trendAge!=7) throw new Exception("Oldest day");
                Press("Newer");
                Press("‹");
                Press("‹");
                if(page!=0 || trendAge!=6) throw new Exception("Return to food");
                Shot("EarlyFood");
            }
            if(step==5)
            {
                Press("×");
                if(panel!=Panel.Overview || town.Day!=10 || town.DayTick!=Town.DaySeconds*20/4) throw new Exception("Reading changed time");
                Shot("WeekEntry");
            }
            if(step==6)
            {
                Back();
                BeginVillageProof(true);
                Advance(3*Town.DaySeconds/4);
                for(int i=0;i<Town.SupperTick && town.Carried(Good.Bread)==0;i++) Advance(.05f);
                int covered=town.CoveredAtNextSupper(), net=town.Flow(0).Net;
                if(net<=0 || covered>=town.Villagers || town.Carried(Good.Bread)==0)
                    throw new Exception("Bread must be counted before delivery but unavailable for supper");
                for(int i=0;i<400 && town.CoveredAtNextSupper()==covered;i++) Advance(.05f);
                if(town.CoveredAtNextSupper()<=covered || town.Flow(0).Net!=net)
                    throw new Exception("Delivery changes coverage only");
                Advance((Town.SupperTick-town.DayTick-20)/20f);
                var food=town.Flow(0);
                if(town.Day!=2 || town.Tutorial!=Lesson.Off || town.FullSuppers()<2 || food.Opening!=0 || food.Net<=0 || food.Made!=food.Net)
                    throw new Exception($"First harvest from empty stores: {food.Opening} to {food.Closing}, made {food.Made}");
                OpenFoodReport();
                RefreshScreen();
                Shot("FoodRecovery");
            }
            if(step==7)
            {
                Press("Yesterday · Food unchanged  ›");
                if(trendAge!=1 || town.Flow(1).Net!=0) throw new Exception("Packed day");
                Press("Newer");
                if(trendAge!=0 || town.Flow(0).Net<=0) throw new Exception("Recovery");
                Shot("FirstProduction");
            }
            return ProofAction.Hold;
        }

        ProofAction CheckSupper(int step)
        {
            if(step==1)
            {
                difficulty=Difficulty.Easy;
                chosenValley=Valley.Meadow;
                BeginVillageProof();
                Shot("OverviewEntry");
            }
            if(step==2)
            {
                OpenFoodReport();
                if(panel!=Panel.Overview || town.CoveredAtNextSupper()!=8 || !town.PackedSupper)
                    throw new Exception("Packed supper overview");
                Shot("PackedOverview");
            }
            if(step==3)
            {
                town.Fish=1;
                town.Roots=1;
                town.SetStock(Good.Bread,2);
                town.DayTick=Town.SupperTick-1;
                Advance(.05f);
                if(town.LastSupper!=8 || town.CoveredAtNextSupper()!=6) throw new Exception("Next supper after service");
                Shot("ShortOverview");
            }
            if(step==4)
            {
                Back();
                if(panel!=Panel.Ledger) throw new Exception("Close food report");
                Back();
                if(panel!=Panel.Map || Personal || !Save()) throw new Exception("Close overview");
                StartValley(saved);
                OpenFoodReport();
                if(town.CoveredAtNextSupper()!=6 || town.LastSupper!=8) throw new Exception("Restore supper");
                town.SetStock(Good.Bread,3);
                Shot("ReadyOverview");
            }
            return ProofAction.Hold;
        }

        void ProofPlot(Kind kind,int x,int z,bool valid=true)
        {
            PlaceMode(kind);
            target=new Vector2Int(x,z);
            PreviewPlan(target.Value);
            FrameWorkshop(x,z,4);
            if(town.CanPlace(kind,x,z)!=valid) throw new Exception(kind+" plot "+target);
        }

        ProofAction CheckStaveHall(int step)
        {
            if(step<=5) return CheckRiverCraft(step);
            switch(step)
            {
                case 6:
                    Map();
                    town.SetStock(Good.Plank,32);
                    town.SetStock(Good.Stone,30);
                    town.SetStock(Good.Bread,12);
                    Open(Panel.Overview);
                    GuestAction("Projects");
                    Shot("Projects");
                    break;
                case 7:
                    GuestAction("Great Stave Hall");
                    Shot("Plan");
                    break;
                case 8:
                    GuestAction("Lay footings");
                    if(town.HallStage!=1 || !Save()) throw new Exception("Spring");
                    Shot("Footings");
                    break;
                case 9:
                    StartValley(saved);
                    town.PackedSupper=false;
                    town.Day=15;
                    town.SetStock(Good.Plank,32);
                    Open(Panel.StaveHall);
                    GuestAction("Raise frame");
                    if(town.HallStage!=2) throw new Exception("Summer");
                    town.Day=29;
                    town.SetStock(Good.Plank,18);
                    town.SetStock(Good.Stone,8);
                    Shot("HallOpening");
                    break;
                case 10:
                    GuestAction("Open the hall");
                    if(town.HallStage!=3 || !Save()) throw new Exception("Autumn");
                    Shot("Open");
                    break;
                case 11:
                    StartValley(saved);
                    ExecuteMap(MapCommand.Role,0);
                    SelectSite(0,true);
                    if(!town.AtDoor(town.Sites[0])) PressOrder(MapCommand.Walk);
                    for(int i=0;i<120 && !town.AtDoor(town.Sites[0]);i++) Advance(.5f);
                    SelectSite(0,true);
                    Shot("Bell");
                    break;
                case 12:
                    nature=!narrow;
                    PressOrder(MapCommand.Bell);
                    if(town.HallBonus!=10 || !Save() || (nature ? !openingBell || !openingBell.isPlaying : openingBell))
                        throw new Exception("Opening celebration");
                    Shot("Ringing");
                    break;
                case 13:
                    StartValley(saved);
                    if(town.HallBonus!=10 || town.RingBell() || (openingBell && openingBell.isPlaying))
                        throw new Exception("Do not replay the bell");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckOpeningChoice(int step)
        {
            switch(step)
            {
                case 1:
                    BeginVillageProof();
                    ReturnToTitle();
                    regularCheckpoint=JsonUtility.ToJson(saved);
                    trial=Trial.Hall;
                    GuestAction("Try the hall");
                    if(!temporary || saved==null || panel!=Panel.StaveHall || town.HallExchange()!=Good.Plank ||
                        town.HallTargetSite()==null) throw new Exception("Opening choice");
                    Shot("Choice");
                    break;
                case 2:
                    GuestAction("View orders");
                    if(!editingOrders || SelectedSite.StockTarget!=4) throw new Exception("Inspect quarry");
                    PressOrder(MapCommand.StockTarget,"Auto target");
                    if(town.RaiseHall()) throw new Exception("Wait for stone");
                    Map();
                    Advance(90);
                    Open(Panel.Overview);
                    GuestAction("Projects");
                    GuestAction("Great Stave Hall");
                    GuestAction("Open the hall");
                    if(town.HallStage!=3 || town.Available(Good.Plank)!=6) throw new Exception("Local opening");
                    Shot("Local");
                    break;
                case 3:
                    ReturnToTitle();
                    GuestAction("Try the hall");
                    GuestAction("Review offers");
                    if(town.PickupWaiting || town.HallStage!=2) throw new Exception("Review only");
                    Shot("Offers");
                    break;
                case 4:
                    GuestAction("Offer 2 planks for 1 stone");
                    if(!town.PickupWaiting || town.RaiseHall() || !Save()) throw new Exception("Pending pickup");
                    StartValley(saved);
                    Advance(26);
                    Open(Panel.Overview);
                    GuestAction("Projects");
                    GuestAction("Great Stave Hall");
                    if(town.HallStage!=2 || town.HallIssue()!="") throw new Exception("Payment remains separate");
                    Shot("Payment");
                    break;
                case 5:
                    GuestAction("Open the hall");
                    if(town.HallBonus!=5 || town.Available(Good.Plank)!=4 || !Save()) throw new Exception("Trade opening");
                    Shot("Celebration");
                    break;
                case 6: case 7: case 8:
                    return CheckStaveHall(step+5);
                case 9:
                    ReturnToTitle();
                    if(temporary || JsonUtility.ToJson(saved)!=regularCheckpoint) throw new Exception("Regular progress");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckHallOrders(int step)
        {
            if(step<=5) return CheckRiverCraft(step);
            switch(step)
            {
                case 6:
                    Map();
                    town.SetStock(Good.Plank,14);
                    town.SetStock(Good.Stone,8);
                    town.SetStock(Good.Bread,20);
                    if(!town.Place(Kind.Quarry,4,1,1)) throw new Exception("Quarry order");
                    Advance(30);
                    var quarry=town.Sites.Find(s=>s.Kind==Kind.Quarry);
                    if(!quarry.Complete) throw new Exception("Quarry construction");
                    quarry.StockTarget=8;
                    Advance(20);
                    town.SetStock(Good.Stone,8);
                    if(!Save()) throw new Exception("Save target");
                    StartValley(saved);
                    Open(Panel.Overview);
                    GuestAction("Projects");
                    GuestAction("Great Stave Hall");
                    Shot("Limited");
                    break;
                case 7:
                    GuestAction("View orders");
                    if(!editingOrders || SelectedSite.Kind!=Kind.Quarry || SelectedSite.StockTarget!=8 ||
                        town.Available(Good.Stone)!=8 || town.HallStage!=0) throw new Exception("Inspect only");
                    Shot("Orders");
                    break;
                case 8:
                    PressOrder(MapCommand.StockTarget,"Auto target");
                    if(SelectedSite.StockTarget!=0 || town.HallTargetSite()!=null || town.RaiseHall())
                        throw new Exception("No advance credit");
                    Map();
                    Advance(100);
                    Open(Panel.Overview);
                    GuestAction("Projects");
                    GuestAction("Great Stave Hall");
                    if(town.HallStage!=0 || town.HallIssue()!="") throw new Exception("Restock "+town.HallIssue());
                    Shot("Restocked");
                    break;
                case 9:
                    GuestAction("Lay footings");
                    if(town.HallStage!=1 || !Save()) throw new Exception("Pay separately");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckHallTrade(int step)
        {
            if(step<=5) return CheckRiverCraft(step);
            switch(step)
            {
                case 6:
                    Map();
                    town.SetStock(Good.Plank,12);
                    town.SetStock(Good.Stone,18);
                    town.SetStock(Good.Bread,12);
                    Open(Panel.Overview);
                    GuestAction("Projects");
                    GuestAction("Great Stave Hall");
                    Shot("NeedStone");
                    break;
                case 7:
                    GuestAction("Review offers");
                    Shot("Choice");
                    break;
                case 8:
                    GuestAction("Offer 2 planks for 1 stone");
                    if(!town.PickupWaiting || town.HallIssue()=="" || !Save()) throw new Exception("Unpaid footings");
                    Shot("Pending");
                    break;
                case 9:
                    StartValley(saved);
                    Advance(26);
                    ShowPost();
                    GuestAction("Offers");
                    if(town.PickupDay!=town.Day || town.HallIssue()!="" || town.HallStage!=0)
                        throw new Exception("Merchant settlement");
                    Shot("Receipt");
                    break;
                case 10:
                    GuestAction("Great Stave Hall");
                    GuestAction("Lay footings");
                    if(town.HallStage!=1) throw new Exception("Fund footings");
                    Shot("Paid");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckOffers(int step)
        {
            if(step<=5) return CheckRiverCraft(step);
            switch(step)
            {
                case 6:
                    Map();
                    town.SetStock(Good.Plank,6);
                    town.SetStock(Good.Bread,12);
                    ShowPost();
                    GuestAction("Offers");
                    Shot("Offers");
                    break;
                case 7:
                    GuestAction("Offer 2 planks for 1 stone");
                    GuestAction("Cancel pickup");
                    if(town.PickupWaiting || town.Available(Good.Plank)!=6) throw new Exception("Withdraw pickup");
                    GuestAction("Offer 2 planks for 1 stone");
                    if(!town.PickupWaiting || !Save()) throw new Exception("Promise");
                    Shot("Promised");
                    break;
                case 8:
                    StartValley(saved);
                    town.SetStock(Good.Bread,0);
                    Advance(26);
                    ShowPost();
                    GuestAction("Offers");
                    if(!town.PickupWaiting || town.PickupTicks!=0) throw new Exception("Local needs first");
                    Shot("Waiting");
                    break;
                case 9:
                    Map();
                    town.SetStock(Good.Bread,12);
                    Advance(1);
                    ShowPost();
                    GuestAction("Offers");
                    if(town.PickupDay!=town.Day || !Save()) throw new Exception("Pickup");
                    Shot("Receipt");
                    break;
                case 10:
                    StartValley(saved);
                    ExecuteMap(MapCommand.Role,0);
                    ShowPost();
                    RefreshScreen();
                    if(!town.GuidingHero || town.PickupDay!=town.Day || hitLayer.Q<ScreenAction>("Offers")!=null)
                        throw new Exception("Personal post");
                    Shot("Personal");
                    break;
                case 11:
                    int funds=town.Coins,stock=town.Available(Good.Copper);
                    GuestAction("Ores");
                    if(!orePage || town.Coins!=funds || town.Available(Good.Copper)!=stock)
                        throw new Exception("Browsing ore changed stock or coins");
                    Shot("OrePrices");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckCraftWork(int step)
        {
            if(step<=4) return CheckRiverCraft(step);
            switch(step)
            {
                case 5:
                    GuestAction("Compare crafts");
                    if(page!=1 || town.RiverCraft!=RegionalCraft.None) throw new Exception("Inspect before choosing");
                    Shot("NoWork");
                    break;
                case 6:
                    GuestAction("Back to research");
                    Map();
                    town.Trees.Clear();
                    town.SetStock(Good.Stone,0);
                    town.SetStock(Good.Plank,10);
                    town.SetStock(Good.Log,0);
                    if(!town.Place(Kind.Quarry,4,1,1) || !town.Place(Kind.Sawmill,0,-10))
                        throw new Exception("Place workshops");
                    Advance(60);
                    OpenKnowledge();
                    GuestAction("River crafts");
                    GuestAction("Compare crafts");
                    if(town.CraftShift(RegionalCraft.Millwrights,false).Other!=SiteActivity.Logs ||
                        town.CraftShift(RegionalCraft.Stonecutters,false).Made==0) throw new Exception("Workshop differences");
                    Shot("NoLogs");
                    break;
                case 7:
                    GuestAction("Stonecutters  ›");
                    if(inspected!=Study.Rivercraft || proposedCraft!=RegionalCraft.Stonecutters ||
                        town.RiverCraft!=RegionalCraft.None) throw new Exception("Review without adopting");
                    GuestAction("Choose Stonecutters");
                    Map();
                    Advance(Town.DaySeconds-town.DayTick/20f+.1f);
                    if(!Save()) throw new Exception("Save closed workshop day");
                    StartValley(saved);
                    town.SetStock(Good.Log,12);
                    Advance(48);
                    OpenKnowledge();
                    GuestAction("River crafts");
                    GuestAction("Compare crafts");
                    Shot("Supplied");
                    break;
                case 8:
                    GuestAction("Yesterday");
                    if(page!=2 || town.CraftShift(RegionalCraft.Millwrights,true).Other!=SiteActivity.Logs)
                        throw new Exception("Retain closed day");
                    Shot("Yesterday");
                    break;
                case 9:
                    GuestAction("Millwrights  ›");
                    if(page!=0 || proposedCraft!=RegionalCraft.Millwrights || town.RiverCraft!=RegionalCraft.Stonecutters)
                        throw new Exception("Review an alternative");
                    GuestAction("Choose Millwrights");
                    if(town.RiverCraft!=RegionalCraft.Millwrights) throw new Exception("Explicit switch");
                    break;
            }
            return ProofAction.Hold;
        }

        void BeginRiverSchool()
        {
            difficulty=Difficulty.Easy;
            chosenValley=Valley.Meadow;
            BeginWorkshopProof();
            town.SetStock(Good.Bread,8);
            if(!town.Place(Kind.School,-5,0)) throw new Exception("Found school");
            Advance(25);
        }

        ProofAction CheckAmbition(int step)
        {
            void HallBoard()
            {
                Open(Panel.Overview);
                GuestAction("Projects");
                GuestAction("Great Stave Hall");
            }
            switch(step)
            {
                case 1:
                    BeginRiverSchool();
                    HallBoard();
                    Shot("Goal");
                    break;
                case 2:
                    GuestAction("Review offers");
                    Shot("Locked");
                    break;
                case 3:
                    int bread=town.Available(Good.Bread);
                    GuestAction("Find river notes");
                    if(!atlas || journey!=1 || town.Destination>=0 || bread!=town.Available(Good.Bread))
                        throw new Exception("Map before departure");
                    Shot("Lead");
                    break;
                case 4:
                    GuestAction("Send hero");
                    Map();
                    HallBoard();
                    GuestAction("View journey");
                    if(!atlas || journey!=town.Destination || journey!=1) throw new Exception("Active scout");
                    Map();
                    for(int i=0;i<120 && town.RiverSource<0;i++) Advance(.5f);
                    HallBoard();
                    GuestAction("View study");
                    if(inspected!=Study.Rivercraft || town.Scholar>=0) throw new Exception("Inspect river crafts");
                    Shot("Notes");
                    break;
                case 5:
                    GuestAction("+ Scholar");
                    Map();
                    Advance(32);
                    HallBoard();
                    if(town.KnowledgePoints<=0 || town.Learned(Study.Rivercraft)) throw new Exception("Save points");
                    Shot("Earning");
                    break;
                case 6:
                    GuestAction("View study");
                    Map();
                    Advance(10);
                    if(!Save()) throw new Exception("Save staffed school");
                    StartValley(saved);
                    HallBoard();
                    if(town.Scholar<0 || town.KnowledgePoints==0) throw new Exception("Keep scholar");
                    Shot("Progress");
                    break;
                case 7:
                    Map();
                    Advance(50);
                    HallBoard();
                    GuestAction("View study");
                    GuestAction("Unlock · 80 points");
                    GuestAction("Compare crafts");
                    if(panel!=Panel.Knowledge || page!=1 || town.RiverCraft!=RegionalCraft.None)
                        throw new Exception("Compare before adopting");
                    GuestAction("Millwrights  ›");
                    GuestAction("Choose Millwrights");
                    if(town.RiverCraft!=RegionalCraft.Millwrights) throw new Exception("Choose explicitly");
                    Map();
                    HallBoard();
                    Shot("Unlocked");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckRiverCraft(int step)
        {
            switch(step)
            {
                case 1:
                    BeginRiverSchool();
                    OpenKnowledge();
                    GuestAction("River crafts");
                    GuestAction("Compare crafts");
                    GuestAction("Millwrights  ›");
                    Shot("Discovery");
                    break;
                case 2:
                    GuestAction("Open adventure map");
                    if(!atlas || journey!=1) throw new Exception("Find a far bank scout target");
                    Shot("Atlas");
                    break;
                case 3:
                    GuestAction("Send hero");
                    if(town.Destination!=1) throw new Exception("Send Runa");
                    Map();
                    for(int i=0;i<120 && town.RiverSource<0;i++) Advance(.5f);
                    if(town.RiverSource!=1) throw new Exception("Bring river notes");
                    SeedStudy(Study.Handcarts);
                    OpenKnowledge();
                    GuestAction("River crafts");
                    GuestAction("Compare crafts");
                    GuestAction("Stonecutters  ›");
                    GuestAction("+ Scholar");
                    Advance(10);
                    if(!town.ScholarPresent || !Save()) throw new Exception("Occupied school");
                    Shot("Scholar");
                    break;
                case 4:
                    StartValley(saved);
                    Advance(42);
                    OpenKnowledge();
                    GuestAction("River crafts");
                    GuestAction("Unlock · 80 points");
                    if(!town.Learned(Study.Rivercraft) || town.RiverCraft!=RegionalCraft.None)
                        throw new Exception("Learn before choosing");
                    Shot("Choice");
                    break;
                case 5:
                    GuestAction("Choose Stonecutters");
                    GuestAction("Compare crafts");
                    GuestAction("Millwrights  ›");
                    if(town.RiverCraft!=RegionalCraft.Stonecutters || !Save()) throw new Exception("Explicit trade");
                    Shot("Active");
                    break;
                case 6:
                    StartValley(saved);
                    ExecuteMap(MapCommand.Role,0);
                    if(!town.GuidingHero || town.RiverCraft!=RegionalCraft.Stonecutters) throw new Exception("Handoff");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckCrossing(int step)
        {
            switch(step)
            {
                case 1:
                    BeginVillageProof();
                    ReturnToTitle();
                    regularCheckpoint=JsonUtility.ToJson(saved);
                    trial=Trial.Crossing;
                    GuestAction("Try crossing");
                    if(!temporary || saved==null || !atlas || journey!=1 || Personal) throw new Exception("Map start");
                    Shot("Map");
                    break;
                case 2:
                    GuestAction("Plan bridge");
                    GuestAction("Build bridge");
                    if(!atlas || journey!=1 || town.BridgeBuilder==null || town.Destination>=0 ||
                        town.Available(Good.Bread)!=16 || town.Available(Good.Plank)!=7)
                        throw new Exception("Retain destination without departure");
                    Shot("Building");
                    break;
                case 3:
                    Advance(18);
                    if(!atlas || journey!=1 || town.Bridges.Count!=1 || town.Destination>=0)
                        throw new Exception("Ready to scout");
                    GuestAction("Send hero");
                    if(town.Available(Good.Bread)!=15 || town.Destination!=1 || town.RiverSource>=0 ||
                        hitLayer.Q<ScreenAction>("View study")!=null) throw new Exception("No notes at departure");
                    break;
                case 4:
                    for(int i=0;i<140 && town.RiverSource<0;i++) Advance(.5f);
                    if(town.RiverSource!=1 || town.Scholar>=0 || !atlas) throw new Exception("Notes delivered");
                    Shot("Notes");
                    break;
                case 5:
                    GuestAction("View study");
                    if(inspected!=Study.Rivercraft || town.Scholar>=0) throw new Exception("Study preview");
                    GuestAction("+ Scholar");
                    Advance(8);
                    if(town.Scholar<0 || !Save()) throw new Exception("Staffed school");
                    StartValley(saved);
                    OpenAtlas();
                    Advance(55);
                    if(!town.BuyKnowledge(Study.Rivercraft) || town.RiverCraft!=RegionalCraft.None)
                        throw new Exception("Study without adoption");
                    Shot("Ready");
                    break;
                case 6:
                    GuideRuna();
                    OpenAtlas();
                    RefreshScreen();
                    if(!Personal || hitLayer.Q<ScreenAction>("Compare crafts")!=null) throw new Exception("Village only");
                    Village();
                    OpenAtlas();
                    GuestAction("Compare crafts");
                    if(page!=1 || town.RiverCraft!=RegionalCraft.None) throw new Exception("Review shifts");
                    Shot("Compare");
                    break;
                case 7:
                    GuestAction("Stonecutters  ›");
                    GuestAction("Choose Stonecutters");
                    OpenAtlas();
                    RefreshScreen();
                    if(town.RiverCraft!=RegionalCraft.Stonecutters || hitLayer.Q<ScreenAction>("Compare crafts")!=null)
                        throw new Exception("Adopt explicitly");
                    ReturnToTitle();
                    if(temporary || JsonUtility.ToJson(saved)!=regularCheckpoint) throw new Exception("Regular progress");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckFirstTrip(int step)
        {
            switch(step)
            {
                case 1:
                    var valley=Town.NewValley(7,Valley.Meadow,Difficulty.Easy);
                    valley.SetPlanning(false);
                    valley.ReleaseControl();
                    valley.Bridges.Clear();
                    valley.Mode=Difficulty.Normal;
                    valley.SetStock(Good.Plank,0);
                    valley.SetStock(Good.Bread,12);
                    StartValley(null,valley);
                    OpenAtlas();
                    journey=2;
                    Shot("Blocked");
                    break;
                case 2:
                    GuestAction("Plan bridge");
                    if(tool!=Tool.Bridge || BridgeDestination!=2 || town.Known(27,14) ||
                        !bridgeAdvice.Contains("round trip") || hitLayer.Q<ScreenAction>("Build bridge")!=null)
                        throw new Exception("Retain rumour");
                    Shot("Peaks");
                    break;
                case 3:
                    GuestAction("Back to atlas");
                    if(!atlas || journey!=2 || town.Destination>=0 || town.Available(Good.Plank)!=0)
                        throw new Exception("Return without spending");
                    town.SetStock(Good.Plank,8);
                    journey=1;
                    GuestAction("Plan bridge");
                    if(BridgeDestination!=1 || !bridgeAdvice.Contains("round trip")) throw new Exception("Preview grove");
                    Shot("Grove");
                    break;
                case 4:
                    GuestAction("Build bridge");
                    if(town.BridgeBuilder==null || town.Destination>=0 || town.Available(Good.Plank)!=7 ||
                        town.Available(Good.Bread)!=12 || !Save()) throw new Exception("Only build");
                    StartValley(saved);
                    Advance(24);
                    OpenAtlas();
                    journey=1;
                    if(town.Bridges.Count!=1 || town.Destination>=0) throw new Exception("Crossing ready");
                    Shot("Ready");
                    break;
                case 5:
                    GuestAction("Send hero");
                    if(town.Destination!=1 || town.RiverSource>=0) throw new Exception("Scout sent separately");
                    Map();
                    for(int i=0;i<120 && town.RiverSource<0;i++) Advance(.5f);
                    if(town.RiverSource!=1) throw new Exception("Bring back notes");
                    break;
                case 6:
                    var personal=Town.NewValley(7,Valley.Meadow,Difficulty.Easy);
                    personal.Bridges.Clear();
                    personal.Mode=Difficulty.Normal;
                    StartValley(null,personal);
                    GuideRuna();
                    OpenAtlas();
                    journey=1;
                    RefreshScreen();
                    if(!Personal || hitLayer.Q<ScreenAction>("Plan bridge")!=null) throw new Exception("Resident construction");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckBridgeGain(int step)
        {
            void Preview(int row)
            {
                target=new Vector2Int(town.RiverX(row),row);
                world.Focus(target.Value.x,row);
                if(town.BridgeIssue(row)!=null) throw new Exception(town.BridgeIssue(row));
                world.PreviewBridge(row,true);
                CompareBridge(row);
            }
            if(step==1 || step==2)
            {
                var valley=Town.NewValley(7,Valley.Meadow,Difficulty.Easy);
                valley.DayTick=Town.DaySeconds*20/4;
                valley.SetPlanning(false);
                valley.ReleaseControl();
                valley.Bridges.Clear();
                valley.Mode=Difficulty.Normal; // A built hall and a player-chosen first crossing.
                Array.Fill(valley.Discovered,-1);
                valley.SetStock(Good.Plank,8);
                if(step==2)
                {
                    valley.Bridges.Add(-9);
                    valley.RegisterSite(new Site {Kind=Kind.Quarry,X=14,Z=8,Facing=1,Complete=true});
                }
                StartValley(null,valley);
                BridgeMode();
                Preview(6);
                if(step==1 && (!bridgeAdvice.Contains("round trip") || town.Inside(8,6))) throw new Exception("Premature crossing");
                if(step==2 && !bridgeAdvice.Contains("Quarry")) throw new Exception("Stale bridge preview");
                Shot(step==1 ? "First" : "Saving");
            }
            if(step==3)
            {
                Preview(-12);
                if(!bridgeAdvice.Contains("No shorter")) throw new Exception("No improvement");
                Shot("Detour");
            }
            if(step==4)
            {
                Preview(6);
                ConfirmTool();
                if(town.Available(Good.Plank)!=7 || town.Inside(8,6) || !Save()) throw new Exception("Order one bridge");
                StartValley(saved);
                Advance(18);
                if(!town.Inside(8,6) || town.Bridges.Count!=2) throw new Exception("Finish shortcut");
            }
            return ProofAction.Hold;
        }

        ProofAction CheckAccess(int step)
        {
            if(step==1)
            {
                difficulty=Difficulty.Easy;
                chosenValley=Valley.Meadow;
                BeginVillageProof();
                town.Trees.Clear();
                town.SetStock(Good.Plank,8);
                void Built(Kind kind,int x,int z) => town.RegisterSite(new Site {Kind=kind,X=x,Z=z,Complete=true});
                Built(Kind.Sawmill,-6,5);
                Built(Kind.FamilyCottage,1,6);
                Built(Kind.FamilyCottage,-2,4);
                for(int i=0;i<8;i++) town.Sites[2+i/4].ResidentFaces |= 1L << town.Workers[i].Face;
                Advance(.1f);
                ProofPlot(Kind.FamilyCottage,-2,8,false);
                if(town.CanPlace(Kind.FamilyCottage,-2,8,0,out bool sealedDoor) || !sealedDoor)
                    throw new Exception("Missing access warning");
                ConfirmTool();
                if(town.Sites.Count!=4) throw new Exception("Sealed a door");
                Shot("Blocked");
            }
            if(step==2)
            {
                RotatePlan();
                RotatePlan();
                if(!town.CanPlace(Kind.FamilyCottage,-2,8,planFacing)) throw new Exception("Open passage");
                Shot("Passage");
            }
            if(step==3)
            {
                ConfirmTool();
                if(town.Sites.Count!=5 || town.Sites[4].Facing!=2) throw new Exception("Place rotated cottage");
                if(!Save()) throw new Exception("Save rotated cottage");
                StartValley(saved);
                if(town.TravelTime(0,1,-2,5)<0) throw new Exception("Restored passage");
            }
            return ProofAction.Hold;
        }

        ProofAction CheckBanks(int step)
        {
            void Start()
            {
                trial=Trial.River;
                GuestAction("Try river");
                if(!temporary || saved==null || Personal || !target.HasValue || pinnedBank==null ||
                    town.Sites.Count!=1 || town.Available(Good.Plank)!=5) throw new Exception("Fishing start");
            }
            void Build()
            {
                GuestAction("Build here");
                if(pinnedBank!=null || town.Sites.Count!=2) throw new Exception("Single fishing order");
                for(int i=0;i<80 && !town.Workers.Exists(w=>w.Task==Work.Fishing);i++) Advance(1);
                var w=town.Workers.Find(person=>person.Task==Work.Fishing);
                if(w==null || (town.SeaDistance(w.PickupX,w.PickupZ)==1) || !Save())
                    throw new Exception("Check actual bank");
                StartValley(saved);
                Advance((Town.SupperTick-town.DayTick)/20f);
                if(town.LastSupper!=8 || town.Today.Fresh.Made!=7)
                    throw new Exception($"Supper {town.LastSupper} caught {town.Today.Fresh.Made}");
                Open(Panel.Overview);
            }
            switch(step)
            {
                case 1:
                    BeginVillageProof();
                    ReturnToTitle();
                    regularCheckpoint=JsonUtility.ToJson(saved);
                    Start();
                    Shot("River");
                    break;
                case 2:
                    GuestAction("Unpin");
                    RotatePlan();
                    GuestAction("Pin site to compare");
                    ShowBank(new Vector2Int(3,-5),0);
                    RefreshScreen();
                    if(otherWalk.Bank!="River") throw new Exception("Pinned river");
                    GuestAction("View river · "+otherWalk.Time+"  ›");
                    if(planFacing!=1 || target!=new Vector2Int(3,0)) throw new Exception("Restore pinned plan");
                    GuestAction("Cancel");
                    if(pinnedBank!=null || town.Sites.Count!=1) throw new Exception("Clear unused plan");
                    ReturnToTitle();
                    Start();
                    Build();
                    Shot("RiverSupper");
                    break;
                case 5:
                    ReturnToTitle();
                    if(temporary || JsonUtility.ToJson(saved)!=regularCheckpoint) throw new Exception("Regular progress");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckStonePlots(int step)
        {
            switch(step)
            {
                case 1:
                    difficulty=Difficulty.Easy;
                    chosenValley=Valley.Meadow;
                    BeginVillageProof();
                    town.Trees.Clear();
                    town.SetStock(Good.Plank,8);
                    ProofPlot(Kind.Cottage,-5,0);
                    if(town.Sheltered(-5,0)) throw new Exception("Open meadow");
                    Shot("Open");
                    break;
                case 2:
                    ProofPlot(Kind.Cottage,-4,0);
                    if(!town.Sheltered(-4,0)) throw new Exception("Hall shelter");
                    Shot("Shelter");
                    break;
                case 3:
                    ConfirmTool();
                    Advance(40);
                    if(town.Beds!=2 || town.HeatDemand!=1) throw new Exception("Occupy shelter");
                    SelectSite(1,true);
                    Shot("Home");
                    break;
                case 4:
                    ProofPlot(Kind.Quarry,3,4);
                    Shot("Plain");
                    break;
                case 5:
                    ProofPlot(Kind.Quarry,5,0,false);
                    Shot("Blocked");
                    break;
                case 6:
                    Map();
                    chosenValley=Valley.Meadow;
                    BeginVillageProof();
                    town.Trees.Clear();
                    town.SetStock(Good.Plank,8);
                    Array.Fill(town.Discovered,-1);
                    ProofPlot(Kind.Quarry,-10,-27);
                    if(town.SeamAt(-10,-27)!=StoneSeam.Highland) throw new Exception("Highland");
                    Shot("Seam");
                    break;
                case 7:
                    RotatePlan();
                    Shot("Turn");
                    break;
                case 8:
                    ConfirmTool();
                    Advance(50);
                    if(town.HighlandCuts>=Town.RichCuts || !Save()) throw new Exception("Save after cutting");
                    SelectSite(1,true);
                    Shot("Cut");
                    break;
                case 9:
                    int left=town.HighlandCuts;
                    StartValley(saved);
                    if(town.HighlandCuts!=left) throw new Exception("Seam changed on restore");
                    bool found=false;
                    for(int z=-33;z<=-21 && !found;z++)
                        for(int x=-16;x<=-4;x++)
                            if(town.CanPlace(Kind.Quarry,x,z) && town.SeamAt(x,z)==StoneSeam.Highland)
                            {
                                ProofPlot(Kind.Quarry,x,z);
                                found=true;
                                break;
                            }
                    if(!found || town.CutsLeft(StoneSeam.Highland)!=left) throw new Exception("Share the restored seam");
                    Shot("Shared");
                    break;
                case 10:
                    Map();
                    chosenValley=Valley.Meadow;
                    BeginVillageProof();
                    town.Trees.Clear();
                    Array.Fill(town.Discovered,-1);
                    ProofPlot(Kind.Quarry,14,1);
                    RotatePlan();
                    if(town.SeamAt(14,1)!=StoneSeam.FarBank || Mathf.Abs(town.QuarryWalk(14,1,planFacing)-12.5f)>.01f)
                        throw new Exception("Far bank walk");
                    Shot("Crossing");
                    break;
                case 11:
                    ConfirmTool();
                    for(int i=0;i<1200 && !town.Workers.Exists(w=>w.PairedStone);i++) Advance(.1f);
                    if(!town.Workers.Exists(w=>w.PairedStone) || !Save()) throw new Exception("Save stone pair");
                    StartValley(saved);
                    int stock=town.Available(Good.Stone);
                    Advance(10);
                    if(town.Available(Good.Stone)!=stock+2) throw new Exception("Deliver stone pair once");
                    break;
                case 12:
                    Map();
                    ExecuteMap(MapCommand.Role,0);
                    if(!town.GuidingHero || town.Sites.Count!=2) throw new Exception("Return to Runa");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckSoil(int step)
        {
            switch(step)
            {
                case 1:
                    chosenValley=Valley.Meadow;
                    difficulty=Difficulty.Easy;
                    BeginVillageProof();
                    town.Trees.Clear();
                    town.GrainSeeds=0;
                    town.SetStock(Good.Plank,8);
                    town.SetStock(Good.Stone,4);
                    ProofPlot(Kind.Farm,5,4);
                    Shot("Mixed");
                    break;
                case 2:
                    ExecuteMap(MapCommand.RotatePlan,0);
                    if(planFacing!=1) throw new Exception("Rotate barn");
                    Shot("Dry");
                    break;
                case 3:
                    RotatePlan();
                    RotatePlan();
                    if(planFacing!=3) throw new Exception("Rotate to river");
                    Shot("River");
                    break;
                case 4:
                    ConfirmTool();
                    Advance(50);
                    var farm=town.Sites[1];
                    if(!farm.Complete || farm.Facing!=3 || farm.Extended) throw new Exception("Build river farm");
                    if(!town.MarkField(1,new CropSquare(3,6),new CropSquare(5,6)) ||
                        town.RiverSoil(farm.BedAt(0)) || !town.RiverSoil(farm.BedAt(1)))
                        throw new Exception("Paint inland and fertile ground");
                    SelectSite(1,true);
                    Shot("Built");
                    break;
                case 5:
                    ProofPlot(Kind.Windmill,-5,4);
                    Shot("Mill");
                    break;
                case 6:
                    ConfirmTool();
                    Advance(50);
                    if(!town.Sites[2].Complete || !Save()) throw new Exception("Mill save");
                    StartValley(saved);
                    ProofPlot(Kind.Bakery,-5,0);
                    if(town.FoodDistance(-5,0,0,Kind.Windmill)!=4) throw new Exception("Bakery distance");
                    Shot("Bakery");
                    break;
                case 7:
                    ProofPlot(Kind.Farm,5,0,false);
                    Shot("Blocked");
                    break;
                case 8:
                    town.Day=43;
                    ProofPlot(Kind.Farm,5,-4);
                    Shot("WinterFarm");
                    break;
                case 9:
                    Map();
                    if(town.Sites.Count!=3 || tool==Tool.Place) throw new Exception("Cancel farm");
                    ExecuteMap(MapCommand.Role,0);
                    if(!town.GuidingHero) throw new Exception("Runa handoff");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckWorkshopFronts(int step)
        {
            if(step==1 || step is >=14 and <=18 || step==21)
            {
                var demo=Town.NewVillage(9,Difficulty.Easy,appointMayor:true);
                demo.PausePlanning();
                demo.Trees.Clear();
                // Clear the outcrop under the staged baker between the two workshops.
                const int radius=Town.Width/2;
                demo.BrokenBoulders.Add((radius-6)*Town.Width+radius-7);
                bool complete=step is 1 or 18 or 21;
                float progress=complete ? 1 : (step-14)*.3f;
                demo.RegisterSite(new Site {Kind=Kind.Bakery,X=-5,Z=-6,Complete=complete,Progress=progress});
                if(step!=21) demo.RegisterSite(new Site {Kind=Kind.Woodcutter,X=-9,Z=-6,Complete=complete,Progress=progress});
                StartValley(null,demo);
                Deselect();
                town.AcknowledgeMail();
                paused=true;
            }
            if(step>=21)
            {
                bool hot=step>=27 && step<33;
                var bakery=town.Sites.Find(s=>s.Kind==Kind.Bakery);
                if(step==27) StageBake(bakery);
                if(step==33)
                {
                    town.Workers[0].Task=Work.Idle;
                    bakery.Stores[(int)Good.Flour]=0;
                    bakery.Ready=Good.Bread;
                    bakery.ReadyCount=2;
                }
                var (name,yaw,size)=((step-21)%6) switch
                {
                    0 => ("Close",-22,1.59f),
                    1 => ("Side",28,1.59f),
                    2 => ("Play",-22,7.5f),
                    3 => ("Front",-45,2.38f),
                    4 => ("Profile",45,2.38f),
                    _ => ("Rear",100,2.38f)
                };
                world.RotateMap(yaw-world.Yaw);
                FrameWorkshop(-5,-6,size);
                world.Refresh(0,false);
                world.VerifyBreadShift(false);
                if(town.Baking(bakery)!=hot) throw new Exception("Oven activity");
                Shot((step>=33 ? "Done" : hot ? "Hot" : "Idle")+name);
                return ProofAction.Hold;
            }
            if(step>=18)
            {
                bool close=step==18;
                world.RotateMap((step==20 ? 0 : -45)-world.Yaw);
                FrameWorkshop(-7,-6,3.64f);
                if(!close) world.Size=zoom=7.5f;
                else if(narrow) world.Size=zoom=8.55f;
                world.Refresh(0,false);
                Shot(close ? "Facade" : step==19 ? "FrontPlay" : "VillagePlay");
                return ProofAction.Hold;
            }
            if(step>=14)
            {
                FrameWorkshop(-7,-6,3.64f);
                world.Refresh(0,false);
                Shot("Stage"+town.Sites.Find(s=>s.Kind==Kind.Bakery).Stage);
                return ProofAction.Hold;
            }
            var oven=town.Sites.Find(s=>s.Kind==Kind.Bakery);
            var lodge=town.Sites.Find(s=>s.Kind==Kind.Woodcutter);
            if(step<=4)
            {
                oven.ReadyCount=step-1;
                oven.Ready=step==1 ? Good.None : Good.Bread;
            }
            else if(step==6) lodge.Stores[(int)Good.Log]=8;
            else if(step==7) lodge.Stores[(int)Good.Log]=0;
            else if(step==12) StageBake(oven);
            bool pair=step>=8 && step<=11;
            float bearing=pair ? (step-8)*90 : -22;
            world.RotateMap(bearing-world.Yaw);
            FrameWorkshop(pair ? -7 : step is 5 or 6 or 7 ? -9 : -5,-6,pair ? 3.64f : 2.51f);
            world.Refresh(0,step==13);
            world.CheckStoredTimber(lodge);
            world.VerifyBreadShift(step==13);
            Shot(step<=4 ? "Loaves"+(step-1) : step<=7 ? "Rack"+step : pair ? "Pair"+(step-8) :
                step==12 ? "Baking" : "Reduced");
            return ProofAction.Hold;
        }

        void StageBake(Site oven)
        {
            oven.Ready=Good.None;
            oven.ReadyCount=0;
            oven.Stores[(int)Good.Flour]=1;
            var baker=town.Workers[0];
            baker.X=oven.GateX;
            baker.Z=oven.GateZ;
            baker.SiteIndex=town.Sites.IndexOf(oven);
            baker.Task=Work.Processing;
            baker.Timer=24;
            baker.Product=Good.Bread;
        }

        ProofAction CheckTimber(int step)
        {
            switch(step)
            {
                case 1:
                    chosenValley=Valley.Meadow;
                    difficulty=Difficulty.Easy;
                    BeginValley(false);
                    Village();
                    ProofPlot(Kind.Woodcutter,-7,4);
                    if(town.TreeDistance(-7,4,0)<0) throw new Exception("Find mature tree");
                    Shot("Trees");
                    break;
                case 2:
                    town.SetStock(Good.Log,1);
                    ProofPlot(Kind.Sawmill,4,-10);
                    if(town.SawTicks(4,-7)!=60) throw new Exception("Wrong machine");
                    Shot("Wheel");
                    break;
                case 3:
                    ExecuteMap(MapCommand.RotatePlan,0);
                    if(town.LogDistance(4,-7,planFacing).distance!=11) throw new Exception("Turn toward hall");
                    Shot("Turn");
                    break;
                case 4:
                    ProofPlot(Kind.Sawmill,-8,0);
                    Shot("Treadle");
                    break;
                case 5:
                    if(town.Available(Good.Log)!=1 || town.Sites.Count!=1) throw new Exception("Spent logs");
                    town.SetStock(Good.Log,0);
                    Shot("Empty");
                    break;
                case 6:
                    ProofPlot(Kind.Sawmill,5,0,false);
                    Shot("Bridge");
                    break;
                case 7:
                    Map();
                    if(town.Sites.Count!=1 || tool==Tool.Place) throw new Exception("Cancel plot");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckBridgeMargin(int step)
        {
            if(step<=3) return CheckVillageStart(step,true);
            const int row=6;
            int centre=town.RiverX(row), reach=town.DeckReach(row);
            int ramp=centre-reach, legal=ramp-3, far=centre+reach+1;
            step-=3;
            if(step==1)
            {
                // Supply the demonstration without consuming protected timber.
                town.SetStock(Good.Plank,12);
                BridgeMode();
                target=new Vector2Int(centre,row);
                ConfirmTool();
                if(reach<4 || town.BridgeBuilder==null || !town.NearBridge(legal+1,row,Kind.Cottage) ||
                    town.NearBridge(legal,row,Kind.Cottage)) throw new Exception("Reserve the full river span");
                Advance(60);
                if(!town.Bridges.Contains(row)) throw new Exception("Finish the crossing");
                Village();
                PlaceMode(Kind.Cottage);
                target=new Vector2Int(legal+1,row);
                PreviewPlan(target.Value);
                int stock=town.Available(Good.Plank), count=town.Sites.Count;
                ConfirmTool();
                ConfirmTool();
                if(!town.NearBridge(legal+1,row,blueprint) || town.Sites.Count!=count || stock!=town.Available(Good.Plank))
                    throw new Exception("Repeated order inside the ramp margin");
                world.RotateMap(-45);
                world.Focus(ramp-1,row+(narrow ? 0 : 1.6f));
                world.Size=zoom=narrow ? 8 : 4;
                toast="";
                Shot("TooClose");
            }
            if(step==2)
            {
                target=new Vector2Int(legal,row);
                PreviewPlan(target.Value);
                if(!town.CanPlace(blueprint,legal,row)) throw new Exception("Nearest clear yard");
                Shot("ClearPlan");
            }
            if(step==3)
            {
                ConfirmTool();
                Deselect();
                Advance(80);
                if(!town.Sites.Exists(s=>s.X==legal && s.Z==row && s.Kind==Kind.Cottage && s.Complete) || !town.ValidBridges() || !Save())
                    throw new Exception("Build on the two-tile boundary");
                StartValley(saved);
                Village();
            }
            if(step>=3 && step<=10)
            {
                if(step>3) world.RotateMap(45);
                FrameWorkshop(ramp,row,narrow ? 5.2f : 4.5f);
                toast="";
                Shot("Bank"+(step-2));
            }
            if(step==11)
            {
                follow=town.Player;
                PlayAs();
                if(town.MoveTo(far,row)!="") throw new Exception("Reach the far bank");
                for(int n=0;n<600 && town.Workers[town.Player].X<centre-.1f;n++) Advance(.05f);
                if(town.Workers[town.Player].X<centre-.1f) throw new Exception("Walk onto the bridge");
                FrameWorkshop(centre,row,5);
                Shot("Walk");
            }
            if(step==12)
            {
                Advance(20);
                if(town.Workers[town.Player].X!=far) throw new Exception("Walk off the bridge");
            }
            return ProofAction.Hold;
        }

        ProofAction CheckOrientation(int step)
        {
            if(step==1)
            {
                chosenValley=Valley.Meadow;
                difficulty=Difficulty.Easy;
                BeginValley(false);
                Village();
                town.Trees.Clear();
                world.VerifyMillStyles();
                PlaceMode(Kind.School);
                target=new Vector2Int(-5,0);
                PreviewPlan(target.Value);
                FrameWorkshop(-5,0,3.8f);
            }
            if(step<=5)
            {
                var view=world.View.transform.rotation;
                if(step>1) ExecuteMap(MapCommand.RotatePlan,0);
                if(planFacing!=(step-1)%4 || target!=new Vector2Int(-5,0) || town.Sites.Count!=1 ||
                    view!=world.View.transform.rotation || !town.CanPlace(blueprint,-5,0,planFacing))
                    throw new Exception("Rotate plan in place");
                Shot("Plan"+planFacing);
            }
            if(step==6)
            {
                RotatePlan();
                ConfirmTool();
                if(town.Sites.Count!=2 || town.Sites[1].Facing!=1 || RoadGate(new Vector2Int(-5,0))!=new Vector2Int(-6,0))
                    throw new Exception("Rotated school entrance");
                Deselect();
                Advance(35);
                if(!town.Sites[1].Complete || !Save() || saved.Town.Sites[1].Facing!=1)
                    throw new Exception("School construction or save");
                StartValley(saved);
                world.VerifyFoundations();
                FrameWorkshop(-5,0,3.8f);
                toast="";
                Shot("TurnedSchool");
            }
            if(step==7)
            {
                follow=town.Player;
                PlayAs();
                if(town.MoveTo(-6,0)!="") throw new Exception("Walk to rotated gate");
                Advance(16);
                if(!town.AtGate(town.Sites[1]) || town.Workers[town.Player].X!=-6 || town.Workers[town.Player].Z!=0)
                    throw new Exception("Reach rotated gate");
                Village();
                PlaceMode(Kind.Cottage);
                target=new Vector2Int(5,0);
                PreviewPlan(target.Value);
                if(town.CanPlace(blueprint,5,0) || !town.NearBridge(5,0)) throw new Exception("Bridge landing reserved");
                FrameWorkshop(5,0,4);
                toast="";
                Shot("BridgeClearance");
            }
            int warehouse=8+Projects.Length;
            if(step==8) Map();
            if(step>=8 && step<warehouse)
            {
                var kind=Projects[step-8];
                if(kind.HasValue)
                {
                    world.Preview(5,4,kind.Value,true,2);
                    FrameWorkshop(5,4,3.9f);
                    toast="";
                    Shot("Rear"+kind.Value);
                }
            }
            if(step==warehouse)
            {
                BeginValley(false);
                Village();
                town.Trees.Clear();
                SeedStudy(Study.Sawing);
                PlaceMode(Kind.Warehouse);
                target=new Vector2Int(-7,-3);
                PreviewPlan(target.Value);
                FrameWorkshop(-7,-3,4.2f);
                toast="";
            }
            if(step>=warehouse && step<warehouse+4)
            {
                if(step>warehouse) RotatePlan();
                if(!town.CanPlace(blueprint,-7,-3,planFacing)) throw new Exception("Warehouse turn "+planFacing);
                Shot("WarehousePlan"+planFacing);
            }
            if(step==warehouse+4)
            {
                ConfirmTool();
                if(town.Sites.Count!=2 || RoadGate(new Vector2Int(-9,-1))!=new Vector2Int(-6,-3) ||
                    !Save() || saved.Town.Sites[1].Facing!=3) throw new Exception("Warehouse gate and restore");
            }
            return ProofAction.Hold;
        }

        ProofAction CheckHall(int step)
        {
            if(step==1)
            {
                chosenValley=Valley.Meadow;
                difficulty=Difficulty.Easy;
                BeginValley(false);
                Village();
                if(!town.HallReady || Array.IndexOf(Projects,(Kind?)Kind.Hall)>=0 || town.Place(Kind.Hall,5,0))
                    throw new Exception("Expected one founding hall");
                world.CheckHallFrame();
                if(world.BuildPortrait(Kind.Hall)!=world.BuildChoice(Kind.Hall) ||
                    world.BuildChoice(Kind.Fishery)==world.BuildPortrait(Kind.Fishery))
                    throw new Exception("Hall or locked portrait");
            }
            if(step<=4)
            {
                if(step>1) world.Turn(1,true);
                FrameHall(4.05f);
                Shot("LongHall"+step);
            }
            if(step>=10)
            {
                if(step==10) { Map(); Deselect(); }
                float yaw=step switch {10=>-45,11=>-20,12=>45,13=>135,_=>0};
                world.RotateMap(yaw-world.Yaw);
                FrameHall(step==14 ? 7.5f : 3.91f);
                Shot(step switch {10=>"HallFront",11=>"HallPorch",12=>"HallSide",13=>"HallRear",_=>"HallScale"});
            }

            void FrameHall(float size)
            {
                var axis=world.View.transform.forward;
                if(size>=7 && !narrow) world.Focus(axis.x*1.93f,-.5f-axis.z*1.93f);
                else world.Focus(axis.x*2.85f,-1.45f-axis.z*2.85f);
                world.Size=zoom=size>=7 ? size : narrow ? 8.6f : size*1.5f;
            }
            if(step==5)
            {
                world.Turn(1,true);
                SelectSite(0,true);
                toast="";
                if(Personal || site!=0) throw new Exception("Village hall inspector");
                Shot("VillageHall");
            }
            if(step==6)
            {
                follow=town.Player;
                PlayAs();
                SelectSite(0,true);
                if(!Personal || site!=0) throw new Exception("Personal hall inspector");
                if(town.MoveTo(0,-5)!="") throw new Exception("Rear path");
                Advance(12);
                if(town.HasTarget || town.MoveTo(0,1)!="") throw new Exception("Gate path");
                Advance(12);
                if(!town.AtDoor(town.Sites[0])) throw new Exception("Hall entrance");
                SelectSite(0,true);
                toast="";
                Shot("PersonalHall");
            }
            if(step==7) { Village(); Deselect(); OpenKnowledge(); Shot("HallStudies"); }
            if(step==8) { Map(); Open(Panel.Construct); Shot("HallBuild"); }
            if(step==9) { Map(); Open(Panel.Buildings); Shot("HallList"); }
            return ProofAction.Hold;
        }

        void SelectScenario()
        {
            // Only independent entry points with their own initial settlement.
            (frame,scenarioEnd)=scenario switch
            {
                "rescue" => (0,7),
                "numbers" => (0,6),
                "district" => (0,10),
                "electric-works" => (0,13),
                "steam-film" => (0,145),
                "steam" => (0,21),
                "fuel-rack" or "boiler-rack" => (0,27),
                "winding" => (0,25),
                "power-signals" => (0,49),
                "utility-yards" => (0,16),
                "wind-power" => (0,17),
                "role-tab" => (0,13),
                "fjord-clock" => (0,244),
                "meadow-map" => (0,12),
                "interface-motion" => (0,114),
                "satin-menu" => (0,8),
                "adventure-ui" => (0,13),
                "recovery" => (0,28),
                "chest-transfer" => (393,396),
                "cottage-services" => (393,441),
                "warehouse-chests" => (426,436),
                "first-gathering" => (0,14),
                "neighbour-help" => (0,10),
                "after-work" => (0,12),
                "long-cast" => (0,14),
                "cart-day" => (0,10),
                "seven-places" => (0,16),
                "river-orders" or "solo-orders" => (0,38),
                "freight" => (0,27),
                "harbour" or "solo-harbour" => (0,26),
                "rowan-pass" => (0,16),
                "snowstead" or "solo-snow" => (0,23),
                "abbey" or "solo-abbey" => (0,23),
                "alder-ford" or "solo-ford" => (0,28),
                "netters" or "solo-netters" => (0,24),
                "violet-wood" or "solo-wood" => (0,23),
                "stone-circle" or "solo-circle" => (0,15),
                "return-walk" or "solo-return" => (0,53),
                "solo-pass" => (0,13),
                "succession" => (0,17),
                "shingles" => (0,40),
                "trail-family" => (0,21),
                "solo-trails" => (0,12),
                "storage-ui" => (0,11),
                "chest-scale" => (0,89),
                "kit-ui" => (0,16), "touch-kit" => (0,12),
                "field-kit" => (0,15),
                "smith-lesson" => (0,24),
                "smith-order" => (0,16),
                "homestead" => (0,18),
                "cabin-life" => (0,17),
                "portable-home" => (0,9),
                "river-workshop" => (0,57),
                "cottage-stages" => (270,279),
                "power-view" => (0,10),
                "power-poles" => (0,16),
                "village-copper" => (0,12),
                "joinery" => (0,8),
                "breadrisk" => (0,12),
                "delay" => (0,10),
                "chain" => (0,15),
                "supplies" => (0,30),
                "housing" => (0,6),
                "projects" => (0,9),
                "flows" => (0,8),
                "supper" => (0,5),
                "stave" => (0,14),
                "opening" => (0,12),
                "hallorders" => (0,10),
                "halltrade" => (0,11),
                "offers" => (0,12),
                "craftwork" => (0,11),
                "ambition" => (0,8),
                "rivercraft" => (0,7),
                "river" => (0,11),
                "splines" => (0,6),
                "crossing" => (0,10),
                "firsttrip" => (0,8),
                "shortcut" => (0,26),
                "bridgegain" => (0,5),
                "access" => (0,3),
                "banks" => (0,5),
                "stoneplots" => (0,14),
                "soil" => (0,11),
                "workshop-fronts" => (0,38),
                "timber" => (0,8),
                "bridge-margin" => (0,16),
                "orientation" => (0,13+Projects.Length),
                "hall" => (0,14),
                "village-choices" => (0,11),
                "pacing" => (0,9),
                "hearth" => (0,10),
                "meals" => (0,9),
                "frost" => (0,8),
                "districts" => (0,30),
                "market-day" => (0,57),
                "opening-mill" => (0,27),
                "opening-knot" => (0,10),
                "quiet-camp" => (0,8),
                "quiet-yard" => (0,10),
                "exchange" => (0,27),
                "sawyer" => (0,15),
                "mill-queue" => (0,14),
                "two-winters" => (0,14),
                "timber-plan" => (0,14),
                "firewood" => (0,9),
                "winter" => (0,10),
                "gueststores" => (0,12),
                "space" => (0,6),
                "cottages" => (0,49),
                "winterhomes" => (0,45),
                "growth" => (0,302),
                "household" => (0,12),
                "families" => (0,12),
                "household-day" => (0,14),
                "childhood" => (0,11),
                "place-square" => (0,9),
                "greetings" => (0,15),
                "square" => (0,13),
                "population" => (0,22),
                "work-menu" => (0,8),
                "lanternday" => (0,24),
                "drawers" => (0,27),
                "ledger" => (0,12),
                "worker-card" => (0,31),
                "builder-book" => (0,16),
                "planning" => (0,22),
                "knowledge" => (0,14),
                "research-rewards" => (0,7),
                "red-door" => (0,39),
                "ember-turnips" => (0,43),
                "dock" => (0,31),
                "hints" => (0,28),
                "wish" => (0,10),
                "yard-stops" => (0,40),
                "trestle" => (0,11),
                "teacher" => (0,12),
                "friends" => (0,25),
                "lantern" => (0,15),
                "living-village" => (0,303),
                "village-help" => (0,13),
                "carry-fish" => (0,7),
                "reeling" => (0,12),
                "fishing-hands" => (0,6),
                "boulders" => (0,46),
                "building-taps" => (0,10),
                "mill-rounds" => (0,49),
                "millstory" or "mill-yard" => (0,39),
                "runa-pace" => (0,15),
                "camp-flames" => (0,51),
                "runa-stride" => (0,34),
                "saw-feed" => (0,72),
                "trout" => (0,400),
                "worker-motion" => (0,720),
                "clear-site" => (0,10),
                "quick-village" => (0,16),
                "restore-village" => (0,10),
                "travelling-family" => (0,13),
                "personal-welcome" => (0,10),
                "place-hall" => (0,11),
                "meadow" => (0,20),
                "mayor" => (0,18),
                "dialogs" => (0,48),
                "residents" => (299,333),
                "crops" => (698,705),
                "forager" => (517,522),
                "grove" => (514,520),
                "rack" => (426,434),
                "fisher" => (522,525),
                "farm-staff" => (525,529),
                "demolition" => (529,536),
                "haul-staff" => (536,540),
                "bread-staff" => (540,544),
                "bread-route" => (544,549),
                "orders" => (1816,1822),
                "workshop-stops" => (0,28),
                "busy-shift" => (0,10),
                "trade-contacts" => (0,11),
                "trade-shift" => (1802,1819),
                "bread-shift" => (800,1802),
                "bread-count" => (0,1000),
                "supper-plates" => (0,26),
                "bread-work" => (0,36),
                "grain-bind" => (0,27),
                "haul-bay" => (0,23),
                "trace-supply" => (0,28),
                "trace-load" => (0,9),
                "food-cart" => (0,36),
                "carrot-lift" or "potato-lift" => (0,24),
                "roots" => (0,12),
                "fields" => (549,556),
                "nearby" => (556,562),
                "village-rooms" => (0,12),
                "rack-transfers" => (0,21),
                "room-supplies" => (0,15),
                "interior-work" => (0,10),
                "rain" => (0,7),
                "seasons" => (0,15),
                "field-wind" => (0,86),
                "berry-garden" => (0,7),
                "berry-stall" => (0,16),
                "ornaments" => (0,18),
                "working-plots" => (0,14),
                "granary" => (0,15),
                "workplaces" => (0,22),
                "public-stores" => (0,30),
                "architecture" => (0,23),
                "phone" => (0,14), "today" => (0,13),
                "lantern-night" => (0,26), "river-opening" => (0,21), "river-film" => (0,Mathf.CeilToInt(RunningTime*20)+5),
                "skiff-flat" or "skiff-hills" => (0,3),
                "targets" => (0,28),
                "mail" => (0,21),
                "actions" => (0,16),
                "energy" => (0,12),
                "toolbar" => (0,21),
                "goods" => (0,18),
                "homes" => (0,24),
                "large-homes" => (0,33),
                "asset-demand" => (0,6),
                "scenarios" => (0,58),
                "crowd" => (0,145),
                "cast-crowd" => (0,266),
                "light-cost" => (0,6),
                "lakes" => (0,13),
                "home-fittings" => (0,119),
                "home-life" => (0,20),
                "threshold" => (0,9),
                "wash-day" => (0,50),
                "yards" => (0,85),
                "street" => (0,226),
                "places" => (0,66),
                "landscapes" => (0,5),
                "hillside" => (0,38),
                "grove-edge" => (0,178),
                "nordic" => (0,40),
                "daylight" => (0,10),
                "interiors" => (0,2+4*(Enum.GetValues(typeof(Kind)).Length+2)),
                "copper" => (0,19),
                "map-dungeon" => (0,7),
                "mine-header" => (0,11),
                "gem-mine" => (0,GemMineFrames),
                "crew" => (389,545),
                "lessons" => (377,382),
                "studies" => (483,503),
                "first-hearth" => (0,7),
                "barrel-sauna" => (0,24),
                "service-work" => (0,23),
                "outdoor-work" => (0,24),
                "furnace-contacts" => (0,29),
                "forge" => (0,31),
                "forge-motion" => (0,145),
                _ => throw new ArgumentException("Unknown valley scenario: "+scenario)
            };
        }

        ProofAction RunProofFrame(int step) => step switch
        {
            <= 28 => CheckOpeningAndRecovery(),
            <= 73 => CheckWorkshopsAndJourneys(),
            <= 127 => CheckMapAndFarming(),
            <= 161 => CheckHarvestAndForestry(),
            <= 236 => CheckResidentLife(),
            <= 299 => CheckMovementAndGear(),
            <= 333 => CheckResidentsAndCrops(),
            >= 699 and <= 705 => CheckResidentsAndCrops(),
            <= 349 => CheckVillageAndRoads(),
            <= 355 => CheckEquipment(),
            <= 389 => CheckExplorationAndLessons(),
            <= 393 => CheckConstructionCrew(),
            <= 409 => CheckRoomsAndStorage(),
            <= 419 => CheckPersonalChest(),
            <= 449 => CheckRoomLayouts(),
            <= 459 => CheckDiscoveries(),
            <= 483 => CheckTradeAndContracts(),
            <= 503 => CheckStudiesAndProduction(),
            <= 509 => CheckMetalworking(),
            <= 556 => CheckVillageTrades(),
            <= 562 => CheckNearbyDoors(),
            <= 562+GemMineFrames => CheckGemMine(step-562),
            _ => throw new InvalidOperationException("Unexpected proof frame "+step)
        };

        void ProofStep()
        {
            try
            {
                // Let LateUpdate create and scale the UI before the first scenario screenshot.
                if(frame==0 && dialogRoot==null) return;
                if(frame==0 && scenario!=null) SelectScenario();
                if(playing)
                {
                    AudioListener.GetOutputData(soundSamples,0);
                    foreach(float sample in soundSamples) peak=Mathf.Max(peak,Mathf.Abs(sample));
                }
                if(frame==50 && Environment.GetEnvironmentVariable("VALLEY_WHEEL_FRAMES")=="1")
                {
                    if(wheelFrame==40) { Application.Quit(); return; }
                    Shot($"Waterwheel{wheelFrame++:D2}");
                    Advance(.05f);
                    return;
                }
                if(scenario==null && frame==157 && town.Trees.Count==startingFirs)
                {
                    if(++firFrame>240) throw new Exception("Fir cut timeout");
                    Advance(.05f);
                    world.Focus(-3,3);
                    zoom=world.Size=2.35f;
                    if(town.Trees.Count==startingFirs && world.transform.Find("Falling fir")) throw new Exception("Early fall");
                    if(Environment.GetEnvironmentVariable("VALLEY_FIR_FRAMES")=="1") Shot($"FirCut{firFrame:D2}");
                    return;
                }
                if(scenario==null && frame==158 && fallFrame<25)
                {
                    Advance(.05f);
                    world.Focus(-3,3);
                    fallFrame++;
                    if(fallFrame==11)
                    {
                        var crown=world.transform.Find("Falling fir/Boughs");
                        if(Mathf.Abs(Vector3.Dot(crown.up,world.View.transform.right))<.15f)
                            throw new Exception("Starting fir fell along the sightline");
                        var pose=crown.rotation;
                        world.Refresh(0);
                        if(Vector3.Angle(crown.up,Vector3.up)<35 || pose!=crown.rotation)
                            throw new Exception("Fir did not tip or hold on pause");
                    }
                    if(Environment.GetEnvironmentVariable("VALLEY_FIR_FRAMES")=="1") Shot($"FirCut{++firFrame:D2}");
                    else if(fallFrame==11) Shot("FirFall");
                    return;
                }
                if(scenario==null && frame==159 && firStage<4)
                {
                    if(firStage>0) Advance(15);
                    world.Focus(-3,3);
                    zoom=world.Size=2.35f;
                    world.VerifyGrove(town.Trees[startingFirs-1],firStage);
                    Shot("FirGrowth"+firStage++);
                    return;
                }
                // After the branch capture, try to close the loop via the workshop gate.
                if(scenario==null && frame==349 && tool==Tool.Inspect)
                {
                    RoadMode();
                    RoadPoint(new Vector2Int(3,3));
                    RoadPoint(new Vector2Int(3,0));
                    if(roadPlan.Issue!="Already connected by road") throw new Exception("Second route to the workshop");
                    int beforeLoop=town.MapRevision;
                    LayRoad();
                    if(town.MapRevision!=beforeLoop) throw new Exception("Closed a road loop");
                    Shot("SingleRoad");
                    Debug.Log("VALLEY second workshop route rejected");
                    return;
                }
                if(scenario==null && frame==349) Back();
                frame++;
                var action=scenario switch
                {
                    "adventure-ui" => CheckAdventureUi(frame),
                    "role-tab" => CheckRoleTab(frame),
                    "fjord-clock" => CheckFjordClock(frame),
                    "meadow-map" => CheckMeadowMap(frame),
                    "first-hearth" => CheckFireAssembly(frame),
                    "barrel-sauna" => CheckSauna(frame),
                    "service-work" => CheckServices(frame),
                    "outdoor-work" => CheckOutdoorWork(frame),
                    "furnace-contacts" => CheckFurnaceContacts(frame),
                    "forge" => CheckForge(frame),
                    "forge-motion" => RecordForge(frame),
                    "interface-motion" => CheckInterfaceMotion(frame),
                    "satin-menu" => CheckSatinMenu(frame),
                    "hall" => CheckHall(frame),
                    "village-choices" => CheckVillageChoices(frame),
                    "pacing" => CheckPacing(frame),
                    "hearth" => CheckHearth(frame),
                    "meals" => CheckMeals(frame),
                    "frost" => CheckFrost(frame),
                    "districts" => CheckDistricts(frame),
                    "market-day" => CheckMarketDay(frame),
                    "opening-mill" or "opening-knot" or "quiet-camp" or "quiet-yard" => CheckTimedOpening(frame),
                    "exchange" => CheckExchange(frame),
                    "sawyer" => CheckSawyer(frame),
                    "mill-queue" => CheckMillQueue(frame),
                    "two-winters" => CheckTwoWinters(frame),
                    "timber-plan" => CheckTimberPlan(frame),
                    "firewood" => CheckFirewood(frame),
                    "winter" => CheckWinter(frame),
                    "gueststores" => CheckGuestStores(frame),
                    "space" => CheckSpaceTrial(frame),
                    "winterhomes" => CheckWinterHomes(frame),
                    "growth" => CheckGrowth(frame),
                    "household" => CheckHousehold(frame),
                    "families" => CheckFamilies(frame),
                    "household-day" => CheckHouseholdDay(frame),
                    "childhood" => CheckChildhood(frame),
                    "place-square" => CheckSquarePlacement(frame),
                    "greetings" => CheckGreetings(frame),
                    "square" => CheckSquare(frame),
                    "population" => CheckPopulation(frame),
                    "work-menu" => CheckWorkMenu(frame),
                    "lanternday" => CheckLanternDay(frame),
                    "drawers" => CheckDrawers(frame),
                    "ledger" => CheckLedger(frame),
                    "worker-card" => CheckWorkerCard(frame),
                    "builder-book" => CheckBuilderBook(frame),
                    "planning" => CheckPlanning(frame),
                    "knowledge" => CheckKnowledge(frame),
                    "research-rewards" => CheckResearchRewards(frame),
                    "red-door" => CheckRedDoor(frame),
                    "ember-turnips" => CheckEmberTurnips(frame),
                    "dock" => CheckNearby(frame),
                    "hints" => CheckHints(frame),
                    "wish" => CheckWish(frame),
                    "yard-stops" => CheckYardStops(frame),
                    "trestle" => CheckTrestle(frame),
                    "teacher" => CheckTeacher(frame),
                    "friends" => CheckFriends(frame),
                    "lantern" => CheckInn(frame),
                    "living-village" => CaptureVillage(frame),
                    "village-help" => CheckVillageHelp(frame),
                    "carry-fish" => CheckFishCarry(frame),
                    "reeling" => CheckReeling(frame),
                    "fishing-hands" => CheckFishingHands(frame),
                    "boulders" => CheckBoulders(frame),
                    "building-taps" => CheckBuildingTaps(frame),
                    "millstory" or "mill-yard" or "mill-rounds" => CheckMillStory(frame),
                    "runa-pace" => CheckRunaPace(frame),
                    "camp-flames" => CheckCampFlames(frame),
                    "carrot-lift" or "potato-lift" => CheckRootLift(frame),
                    "roots" => CheckRootCrops(frame),
                    "crew" => CheckConstructionCrew(),
                    "runa-stride" => CheckRunaStride(frame),
                    "saw-feed" => CheckSawFeed(frame),
                    "trout" => CheckTrout(frame),
                    "worker-motion" => CheckWorkerMotion(frame),
                    "clear-site" => CheckClearing(frame),
                    "quick-village" => CheckVillageStart(frame,true),
                    "first-gathering" => CheckGathering(frame),
                    "neighbour-help" => CheckRequests(frame),
                    "after-work" => CheckAfterWork(frame),
                    "long-cast" => CheckLongCast(frame),
                    "cart-day" => CheckMarket(frame),
                    "seven-places" => CheckSevenPlaces(frame),
                    "river-orders" or "solo-orders" => CheckRiverOrders(frame,scenario=="solo-orders"),
                    "freight" => CheckFreight(frame),
                    "harbour" or "solo-harbour" => CheckHarbour(frame,scenario=="solo-harbour"),
                    "rowan-pass" or "solo-pass" => CheckPass(frame,scenario=="solo-pass"),
                    "snowstead" or "solo-snow" => CheckSnowstead(frame,scenario=="solo-snow"),
                    "abbey" or "solo-abbey" => CheckAbbey(frame,scenario=="solo-abbey"),
                    "alder-ford" or "solo-ford" => CheckFord(frame,scenario=="solo-ford"),
                    "netters" or "solo-netters" => CheckNetters(frame,scenario=="solo-netters"),
                    "violet-wood" or "solo-wood" => CheckWood(frame,scenario=="solo-wood"),
                    "stone-circle" or "solo-circle" => CheckCircle(frame,scenario=="solo-circle"),
                    "return-walk" or "solo-return" => CheckReturnWalk(frame,scenario=="solo-return"),
                    "succession" => CheckSuccession(frame),
                    "shingles" => CheckShingles(frame),
                    "trail-family" => CheckTrailFamily(frame),
                    "solo-trails" => CheckSoloTrails(frame),
                    "storage-ui" => CheckStorageUi(frame),
                    "chest-scale" => CheckChestScale(frame),
                    "kit-ui" => CheckKitUi(frame), "touch-kit" => CheckTouchKit(frame),
                    "field-kit" => CheckFieldKit(frame),
                    "smith-lesson" => CheckSmithLesson(frame),
                    "smith-order" => CheckSmithOrder(frame),
                    "homestead" => CheckHomestead(frame),
                    "cabin-life" => CheckCabinLife(frame),
                    "portable-home" => CheckPortableHome(frame),
                    "restore-village" => CheckRestorationOrders(frame),
                    "travelling-family" => CheckTravellingFamily(frame),
                    "personal-welcome" => CheckTravellingFamily(frame,true),
                    "place-hall" => CheckVillageStart(frame,false),
                    "meadow" => CheckMeadow(frame),
                    "mayor" => CheckMayor(frame),
                    "rescue" => CheckRescue(frame),
                    "numbers" => CheckNumbers(frame),
                    "district" => CheckDistrict(frame),
                    "electric-works" => CheckElectricWorks(frame),
                    "steam-film" => RecordSteam(frame),
                    "steam" => CheckSteam(frame),
                    "fuel-rack" or "boiler-rack" => CheckFuelRack(frame),
                    "winding" => CheckWinding(frame),
                    "power-signals" => CheckPowerSignals(frame),
                    "utility-yards" => CheckUtilityYards(frame),
                    "wind-power" => CheckWindPower(frame),
                    "power-view" => CheckPowerView(frame),
                    "power-poles" => CheckPowerPoles(frame),
                    "village-copper" => CheckVillageCopper(frame),
                    "joinery" => CheckJoinery(frame),
                    "breadrisk" => CheckBreadRisk(frame),
                    "delay" => CheckDelay(frame),
                    "chain" => CheckChain(frame),
                    "supplies" => CheckSupplies(frame),
                    "housing" => CheckHousing(frame),
                    "projects" => CheckProjects(frame),
                    "flows" => CheckFlows(frame),
                    "supper" => CheckSupper(frame),
                    "stave" => CheckStaveHall(frame),
                    "opening" => CheckOpeningChoice(frame),
                    "hallorders" => CheckHallOrders(frame),
                    "halltrade" => CheckHallTrade(frame),
                    "offers" => CheckOffers(frame),
                    "craftwork" => CheckCraftWork(frame),
                    "ambition" => CheckAmbition(frame),
                    "rivercraft" => CheckRiverCraft(frame),
                    "river" => CheckRiver(frame),
                    "splines" => CheckSplines(frame),
                    "crossing" => CheckCrossing(frame),
                    "firsttrip" => CheckFirstTrip(frame),
                    "shortcut" => CheckShortcut(frame),
                    "bridgegain" => CheckBridgeGain(frame),
                    "access" => CheckAccess(frame),
                    "banks" => CheckBanks(frame),
                    "stoneplots" => CheckStonePlots(frame),
                    "soil" => CheckSoil(frame),
                    "workshop-fronts" => CheckWorkshopFronts(frame),
                    "timber" => CheckTimber(frame),
                    "bridge-margin" => CheckBridgeMargin(frame),
                    "orientation" => CheckOrientation(frame),
                    "orders" => CheckOrders(frame-1816),
                    "workshop-stops" => CheckWorkshopStops(frame),
                    "busy-shift" => CheckBusyShift(frame),
                    "trade-contacts" => CheckTradeContacts(frame),
                    "trade-shift" => CheckTradeShift(frame-1802),
                    "bread-shift" => CheckBreadShift(frame-800),
                    "bread-count" => CheckBreadCount(frame),
                    "supper-plates" => CheckSupperPlates(frame),
                    "bread-work" => CheckBreadWork(frame),
                    "grain-bind" => CheckGrainBind(frame),
                    "haul-bay" => CheckHaulingPost(frame),
                    "trace-supply" => CheckSupplyTrace(frame),
                    "trace-load" => CheckLoadTrace(frame),
                    "food-cart" => CheckFoodCart(frame),
                    "village-rooms" => CheckVillageRooms(frame),
                    "rack-transfers" => CheckRackTransfers(frame),
                    "room-supplies" => CheckRoomSupplies(frame),
                    "interior-work" => CheckInteriorWork(frame),
                    "rain" => CheckRain(frame),
                    "seasons" => CheckSeasons(frame),
                    "field-wind" => CheckFieldWind(frame),
                    "berry-garden" => CheckBerryGarden(frame),
                    "berry-stall" => CheckBerryStall(frame),
                    "ornaments" => CheckOrnaments(frame),
                    "working-plots" => CheckWorkingPlots(frame),
                    "granary" => CheckGranary(frame),
                    "workplaces" => CheckWorkplaces(frame),
                    "public-stores" => CheckPublicStores(frame),
                    "architecture" => CheckArchitecture(frame),
                    "phone" => CheckPhone(frame), "today" => CheckToday(frame),
                    "lantern-night" => CheckNight(frame), "river-opening" => CheckRiverOpening(frame), "river-film" => FilmFrame(frame),
                    "skiff-flat" => LandingFrame(frame,false), "skiff-hills" => LandingFrame(frame,true),
                    "targets" => CheckTargets(frame),
                    "mail" => CheckMail(frame),
                    "actions" => CheckActionMenus(frame),
                    "energy" => CheckEnergy(frame),
                    "toolbar" => CheckToolbar(frame),
                    "goods" => CheckGoods(frame),
                    "homes" => CheckCottages(frame),
                    "large-homes" => CheckLargerHomes(frame),
                    "mine-header" => CheckMineHeader(frame),
                    "gem-mine" => CheckGemMine(frame),
                    "copper" => CheckCopper(frame),
                    "map-dungeon" => CheckMapDungeon(frame),
                    "asset-demand" => CheckAssetDemand(frame),
                    "scenarios" => CheckScenarios(frame),
                    "crowd" => CheckCrowd(frame),
                    "cast-crowd" => CheckCastCrowd(frame),
                    "light-cost" => CheckLightCost(frame),
                    "lakes" => CheckLakes(frame),
                    "home-fittings" => CheckHomeFittings(frame),
                    "home-life" => CheckHouseholdWindows(frame),
                    "threshold" => CheckThreshold(frame),
                    "wash-day" => CheckWashDay(frame),
                    "yards" => CheckYards(frame),
                    "street" => CheckStreet(frame),
                    "places" => CapturePlaces(frame),
                    "landscapes" => CaptureLandscapes(frame),
                    "hillside" => CheckHillside(frame),
                    "grove-edge" => CheckGroveEdge(frame),
                    "nordic" => CheckNordic(frame),
                    "daylight" => CheckDaylight(frame),
                    "interiors" => CheckInterior(frame),
                    _ => RunProofFrame(frame)
                };
                if(action==ProofAction.Finish || frame==scenarioEnd)
                {
                    if(playerError) throw new Exception("Unity reported an error during the player proof");
                    Debug.Log(scenario==null ? "VALLEY PASS "+age : "VALLEY SCENARIO PASS "+scenario);
                    Application.Quit();
                    return;
                }
                if(action==ProofAction.Hold) return;
                if(frame>=197 && frame<=236 && Environment.GetEnvironmentVariable("VALLEY_WALK_FRAMES")=="1")
                    Shot($"Walk{frame}");
                if(playing) Advance(.05f);
            }
            catch(Exception e) { Debug.LogException(e); Application.Quit(1); }
        }
    }

    public sealed partial class ValleyWorld
    {
        // Independent, uncropped reference for both sides of the fog frontier.
        internal void VerifyDiscovery()
        {
            if(parked.Count>GroveLimit) throw new Exception("Woodland retention limit");
            foreach(var pair in parked)
                if(planted.Contains(pair.Key) || !Nearby(pair.Key) || pair.Value.root.gameObject.activeSelf ||
                   pair.Value.root.parent!=transform || BankDistance(pair.Key.x,pair.Key.y)<1.5f)
                    throw new Exception($"Invalid inactive decoration {pair.Key}");
            var pixels=knowledge.GetPixels32();
            var full=new float[pixels.Length];
            int count=0;
            for(int i=0;i<full.Length;i++)
            {
                int dx=i%SightSide-SightSide/2, dz=i/SightSide-SightSide/2;
                int x=originX+dx, z=originZ+dz;
                bool known=town.Known(x,z);
                full[i]=known ? Horizon : -Horizon;
                if(!known || Math.Abs(dx)>n/2 || Math.Abs(dz)>n/2) continue;
                if(!planted.Contains(new Vector2Int(x,z))) throw new Exception($"Missing tile {x},{z}");
                count++;
            }
            if(count!=planted.Count) throw new Exception("Stale woodland tile");
            var occupied=new System.Collections.Generic.HashSet<Vector2Int>();
            foreach(var grove in groves)
            {
                var cell=new Vector2Int(Town.Parent(grove.area.GX),Town.Parent(grove.area.GZ));
                if(!planted.Contains(cell) || !occupied.Add(cell)) throw new Exception($"Invalid grove {cell}");
            }

            for(int step=1;step>=-1;step-=2)
            for(int k=SightSide+1;k<full.Length-SightSide-1;k++)
            {
                int i=step==1 ? k : full.Length-1-k;
                if(i%SightSide==0 || i%SightSide==SightSide-1) continue;
                int row=i-step*SightSide;
                float sign=Mathf.Sign(full[i]);
                float Edge(int j,float cost) => sign*full[j]<0 ? cost*.5f : sign*full[j]+cost;
                float straight=Math.Min(Edge(i-step,1),Edge(row,1));
                float corner=Math.Min(Edge(row-1,1.414f),Edge(row+1,1.414f));
                full[i]=sign*Math.Min(Math.Abs(full[i]),Math.Min(straight,corner));
            }
            for(int i=0;i<full.Length;i++)
            {
                byte red=(byte)Mathf.RoundToInt(127.5f*(1+full[i]/Horizon));
                if(!pixels[i].Equals(new Color32(red,0,0,255)))
                    throw new Exception($"Fog differs at {originX},{originZ} pixel {i}");
            }
        }

        internal void VerifyLakeBanks()
        {
            CheckBanks();
            var trees=new System.Collections.Generic.HashSet<Vector2Int>();
            int shifted=0;
            foreach(var (root,area,tree) in groves)
            {
                if(!tree) continue;
                var cell=new Vector2Int(Town.Parent(area.GX),Town.Parent(area.GZ));
                var delta=new Vector2(root.position.x,-root.position.z)-cell;
                if(Mathf.Abs(delta.x)>.33f || Mathf.Abs(delta.y)>.33f)
                    throw new Exception($"Trunk left its clearing cell at {cell}");
                if(delta.sqrMagnitude>.01f) shifted++;
                trees.Add(cell);
            }
            int rising=0,falling=0;
            foreach(var cell in trees)
            {
                if(trees.Contains(cell+new Vector2Int(1,1))) rising++;
                if(trees.Contains(cell+new Vector2Int(1,-1))) falling++;
            }
            Debug.Log($"VALLEY woodland {trees.Count} trunks, {shifted} shifted, diagonals {rising}/{falling}");
            if(trees.Count<100 || shifted<trees.Count/2 || Mathf.Abs(rising-falling)>trees.Count*.15f)
                throw new Exception("Lake woodland aligned in rows");
        }
        internal void CheckHearth(bool homeSmoke,bool reduced)
        {
            // The test village contains only the hall, one home and a carpenter.
            int expected=(reduced ? 0 : 1)+(homeSmoke ? 1 : 0);
            if(chimneys.FindAll(c=>c.enabled).Count!=expected)
                throw new Exception("Unexpected hearths "+expected);
            var home=town.Sites[1];
            if(homeSmoke && home.Kind==Kind.Longhouse)
            {
                var source=chimneys[1].transform.position+View.transform.right*(.0896f*BuildingWidth(home.Kind));
                if(Vector3.Distance(source,houses[1].TransformPoint(BuildingModel.LonghouseFlue))>.01f)
                    throw new Exception("Detached longhouse smoke");
            }
        }

        internal Mesh CottageDetail(int index)
        {
            var house=houses[index];
            if(town.Sites[index].Furnished)
            {
                var set=house.Find("Table and stools");
                var pad=house.Find("Dining terrace");
                if(!pad || !set || Mathf.Abs(pad.position.y-set.position.y)>.002f ||
                    set.localPosition.x>-.9f || set.localPosition.z>-.55f)
                    throw new Exception("Unsupported dining set");
                foreach(var corner in new[]{new Vector3(-.5f,-1,-.5f),new Vector3(.5f,-1,.5f)})
                {
                    var p=pad.TransformPoint(corner);
                    if(p.y>Height(p.x,-p.z)) throw new Exception("Floating terrace");
                }
            }
            return house.Find("Structure/Household")?.GetComponent<MeshFilter>().sharedMesh;
        }

        void VerifyStreamedMesh()
        {
            // Compare the streamed mesh with the same view rebuilt from scratch.
            var points=window.Points.ToArray();
            var tint=window.Tint.ToArray();
            var shore=window.Shore.ToArray();
            var surface=window.Surface.ToArray();
            var flow=window.Flow.ToArray();
            var indices=triangles.ToArray();
            originX=int.MinValue;
            StreamLandscape();
            if(!System.Linq.Enumerable.SequenceEqual(points,window.Points) ||
                !System.Linq.Enumerable.SequenceEqual(tint,window.Tint) ||
                !System.Linq.Enumerable.SequenceEqual(shore,window.Shore) ||
                !System.Linq.Enumerable.SequenceEqual(surface,window.Surface) ||
                !System.Linq.Enumerable.SequenceEqual(flow,window.Flow) ||
                !System.Linq.Enumerable.SequenceEqual(indices,triangles))
                throw new System.Exception("Streamed terrain differs from fresh terrain");
        }

        internal void VerifyTerrainWindow()
        {
            var start=Centre;
            var known=(int[])town.Discovered.Clone();
            RefreshGroves();
            var original=groves.ConvertAll(g=>(g.area,g.tree,g.root.position));
            var trees=groves.FindAll(g=>g.tree);
            var visible=trees.ConvertAll(g=>g.root.gameObject.activeSelf);
            Focus(-120,0);
            StreamLandscape();
            Discovery();
            Focus(start.x,start.y);
            StreamLandscape();
            Discovery();
            RefreshGroves();
            int reused=0;
            for(int i=0;i<trees.Count;i++)
            {
                var old=trees[i];
                if(Town.Parent(old.area.GX)<=-16 || !groves.Contains(old)) continue;
                if(old.root.gameObject.activeSelf!=visible[i]) throw new Exception("Stale tree visibility");
                reused++;
            }
            if(reused==0) throw new Exception("No evicted tree reused");
            Debug.Log($"VALLEY reused {reused} trees with current visibility");
            foreach(var pos in new[]{(24,0),(0,0),(0,-24),(24,24),(-24,48),(0,0),
                                     (96,0),(120,0),(-120,0),(0,120),(0,-120),(120,120),
                                     (192,192),(-240,-240),(-216,-264),(336,336)})
            {
                Focus(pos.Item1,pos.Item2);
                StreamLandscape();
                if(pos==(0,-24) || pos==(-24,48) || pos==(-240,-240)) VerifyStreamedMesh();
                Discovery();
                VerifyDiscovery();
                CheckBanks();
                for(int j=0;j<=n;j++)
                for(int i=0;i<=n;i++)
                {
                    int x=pos.Item1+i-n/2,z=pos.Item2+j-n/2,k=j*(n+1)+i;
                    if(!vertices[k].Equals(Ground(x,z)) || !habitats[k].Equals((Color32)Habitat(x,z)) ||
                       !coast[k].Equals(new Vector2(town.SeaDistance(x,z),0)))
                        throw new Exception($"Stale landscape sample {x},{z} after move to {pos}");
                }
            }
            Focus(start.x,start.y);
            StreamLandscape();
            Discovery();
            VerifyDiscovery();
            if(!System.Linq.Enumerable.SequenceEqual(known,town.Discovered) ||
               !System.Linq.Enumerable.SequenceEqual(original,groves.ConvertAll(g=>(g.area,g.tree,g.root.position))))
                throw new Exception("Camera changed discovery or seeded decoration");
            Debug.Log("VALLEY full fog, planted tiles and woodland return passed");
            Debug.Log("VALLEY landscape overlap, reversals, diagonals and jumps passed");
        }
    }
}
#endif
