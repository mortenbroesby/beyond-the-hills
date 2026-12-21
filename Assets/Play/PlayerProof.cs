using UnityEngine;
using System.IO;
using System;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        bool proof;
#if VALLEY_PROFILE
        void StartProofIfRequested() => StartProfile();
        void ProofStep() {} // The profile coroutine drives the player.
#elif UNITY_STANDALONE_OSX
        string folder;
        int frame, wheelFrame, firFrame, fallFrame, firStage;
        ValleySave beforeGift;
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

        void StartGuidedProof()
        {
            autoBuild=true;
            BeginValley();
            if(Personal || !town.Planning || !town.Independent) throw new Exception("Village-first opening");
            follow=town.Player;
            PlayAs();
        }

        // Older isolated fishing, hauling and room scenes start after research.
        void SeedStudy(Study branch)
        {
            town.StudyProgress[(int)Study.Practice]=town.StudyCost(Study.Practice);
            town.StudyProgress[(int)branch]=town.StudyCost(branch);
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
            if(world.BuildPortrait(Kind.Cottage)==world.BuildPortrait(Kind.Cottage,1,0) ||
               world.BuildPortrait(Kind.Sawmill)==world.BuildPortrait(Kind.Sawmill,5,4) ||
               town.Sites.Count!=count) throw new Exception("Build model variants");
            var area=new Rect(0,0,narrow?320:602,BuildHeight);
            var first=BuildCard(0,area.width);
            for(int i=1;i<Projects.Length;i++)
                if(BuildCard(i,area.width).size!=first.size) throw new Exception("Unequal Build cards");
            void Send(EventType type,Vector2 point,float wheel=0) =>
                BuildInput(area,new Event {type=type,mousePosition=point,delta=new Vector2(0,wheel)});
            var start=first.center+Vector2.up*220;
            Send(EventType.MouseDown,start);
            Send(EventType.MouseDrag,start-Vector2.up*130);
            Send(EventType.MouseUp,start-Vector2.up*130);
            if(panel!=Panel.Construct || buildOffset<=0) throw new Exception("Build drag selected a project");
            var thumb=new Vector2(area.xMax-5,area.yMax-10);
            Send(EventType.MouseDown,thumb);
            Send(EventType.MouseDrag,new Vector2(thumb.x,0));
            Send(EventType.MouseUp,new Vector2(thumb.x,0));
            if(buildOffset!=0 || panel!=Panel.Construct) throw new Exception("Build scrollbar");
            Send(EventType.MouseDown,start);
            Send(EventType.MouseDrag,start-Vector2.up*40);
            Send(EventType.MouseUp,start);
            if(panel!=Panel.Construct || buildOffset!=0) throw new Exception("Drag back selected a project");
            Send(EventType.ScrollWheel,first.center,100);
            var last=BuildCard(Projects.Length-1,area.width);
            if(last.yMax!=area.yMax || last.yMin<0) throw new Exception("Warehouse outside Build menu");
            Send(EventType.MouseDown,last.center);
            Send(EventType.MouseUp,last.center);
            if(panel!=Panel.Knowledge || inspected!=Study.Sawing || tool==Tool.Place)
                throw new Exception("Locked warehouse must explain its prerequisite");
            Map();
            Open(Panel.Construct);
            if(buildOffset!=0) throw new Exception("Reopen Build");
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
            for(int i=0;i<4;i++)
            {
                UpdateMusic(FadeSeconds,true,true);
                if(!tune.isPlaying || tune.loop || outgoing.isPlaying)
                    throw new Exception("Playback after fade "+tune.clip.name);
                if(!heard.Add(tune.clip.name)) throw new Exception("Playlist repeated "+tune.clip.name);
                var last=tune.clip;
                tune.time=last.length-1;
                UpdateMusic(.1f,true,true);
                if(tune.clip==last) throw new Exception("Track transition "+last.name);
            }
            if(!heard.SetEquals(pieces)) throw new Exception("Missing piece");
            UpdateMusic(1,true,false);
            if(tune.isPlaying || outgoing.isPlaying || !trees.isPlaying) throw new Exception("Muted during fade");
            world.Focus(0,0);
            world.UpdateAtmosphere(2,false,true);
            if(water.volume>0) throw new Exception("Distance mix");
            world.UpdateAtmosphere(2,false,false);
            UpdateMusic(FadeSeconds,false,true);
            if(trees.isPlaying || !tune.isPlaying || tune.clip.name!="FjordLights") throw new Exception("Nature control");
            UpdateMusic(1,true,false);
            Debug.Log("VALLEY title, four village pieces, crossfade, music and nature controls passed");
        }
        void StartProofIfRequested()
        {
            var args=Environment.GetCommandLineArgs();
            int i=Array.IndexOf(args,"-valleyProof");
            if(i<0 || i+1>=args.Length) return;
            folder=args[i+1];
            Directory.CreateDirectory(folder);
            proof=true;
            Application.logMessageReceived += (_, __, type) =>
            {
                if(type==LogType.Exception || type==LogType.Error || type==LogType.Assert) playerError=true;
            };
            Application.runInBackground=true;
            // Concurrent packaged builds share the same macOS preferences.
            ValleySave.Prefix="proof."+Guid.NewGuid().ToString("N")+".";
            Application.quitting += () =>
            {
                foreach(string suffix in new[]{"0","1","head"})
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
                int hem=Array.FindIndex(idle,p=>p.y<.46f && p.z<-.21f);
                if(hem<0) throw new Exception("Missing travelling cloak");
                runa.Pose(.25f,1,Good.None,0);
                if(runa.Skin.vertices[hem].z>=idle[hem].z-.02f) throw new Exception("Cloak stride");
                runa.Pose(.25f,1,Good.Log,0);
                if(runa.Grip.z<.2f || runa.Skin.vertices[hem].z>0) throw new Exception("Traveller load");
                runa.Pose(0,0,Good.None,0,1);
                if(runa.Skin.vertices[hem].y<.1f) throw new Exception("Cloak drags while tending");
                runa.Pose(0,0,Good.None,0);
                if(runa.Skin.vertices[hem]!=idle[hem]) throw new Exception("Cloak did not settle");
                Debug.Log("VALLEY travelling cloak, carrying and tending passed");
            }
            finally { Destroy(runa.Skin); }
        }

        void Shot(string name) => ScreenCapture.CaptureScreenshot(Path.Combine(folder,name+".png"));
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
            if(shed==null || town.MoveTo(shed.X,shed.Z+1)!="") throw new Exception("Find stocked rack");
            Advance(24);
            for(int i=0;i<=braces;i++)
                if(!town.TakeLog(shed)) throw new Exception("Take log from rack");
            town.MoveTo(0,1);
            Advance(24);
            if(!town.Transfer(Good.Log,false)) throw new Exception("Leave forge fuel");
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
                if(panel!=Panel.Rumour || CurrentClue.Kind!=kind) throw new Exception("Pick "+kind+" bearing "+i);
                Back();
            }
            toast="";
            Shot("Trail"+kind+(town.Map==Valley.Meadow ? "" : town.Map.ToString()));
        }

        void CheckRack(int count,string shot)
        {
            FrameWorkshop(-7,3.5f,2.4f);
            toast="";
            int shown=Array.FindAll(world.GetComponentsInChildren<MeshRenderer>(),r=>r.name=="Stored fir").Length;
            if(town.Sites[1].Logs!=count || shown!=count) throw new Exception($"Rack {shot}: {shown} visible, {town.Sites[1].Logs} stored");
            Shot(shot);
        }

        void ProofStep()
        {
            try
            {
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
                if(frame==157 && town.Trees.Count==3)
                {
                    if(++firFrame>240) throw new Exception("Fir cut timeout");
                    Advance(.05f);
                    world.Focus(-3,3);
                    zoom=world.Size=2.35f;
                    if(town.Trees.Count==3 && world.transform.Find("Falling fir")) throw new Exception("Early fall");
                    if(Environment.GetEnvironmentVariable("VALLEY_FIR_FRAMES")=="1") Shot($"FirCut{firFrame:D2}");
                    return;
                }
                if(frame==158 && fallFrame<25)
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
                if(frame==159 && firStage<4)
                {
                    if(firStage>0) Advance(15);
                    world.Focus(-3,3);
                    zoom=world.Size=2.35f;
                    world.VerifyGrove(town.Trees[2],firStage);
                    Shot("FirGrowth"+firStage++);
                    return;
                }
                // After the branch capture, try to close the loop via the workshop gate.
                if(frame==349 && tool==Tool.Inspect)
                {
                    RoadMode();
                    RoadPoint(new Vector2Int(3,3));
                    RoadPoint(new Vector2Int(5,0));
                    if(roadPlan.Issue!="Already connected by road") throw new Exception("Second route to the workshop");
                    int beforeLoop=town.MapRevision;
                    LayRoad();
                    if(town.MapRevision!=beforeLoop) throw new Exception("Closed a road loop");
                    Shot("SingleRoad");
                    Debug.Log("VALLEY second workshop route rejected");
                    return;
                }
                if(frame==349) Back();
                switch(++frame)
                {
                    case 1:
                        CheckTravellingGear();
                        return;
                    case 2:
                        if(music && (!tune || !tune.isPlaying || tune.clip.name!="FjordLights" || !tune.loop))
                            throw new Exception("Title music");
                        if(!music && tune && tune.isPlaying) throw new Exception("Muted title");
                        OpenRoadmap();
                        break;
                    case 3: Shot("Roadmap"); break;
                    case 4: JumpToChapter(1); Shot("Today"); break;
                    case 5: JumpToChapter(chapters.Count-3); Shot("Ideas"); break;
                    case 6: JumpToChapter(chapters.Count-1); Shot("Vision"); break;
                    case 7:
                        if(readOffset!=chapters[chapters.Count-1].top || readOffset<=0)
                            throw new Exception("Last chapter did not reach the top");
                        Back();
                        if(panel!=Panel.Title) throw new Exception("Roadmap return");
                        break;
                    case 8:
                        string release=Environment.GetEnvironmentVariable("VALLEY_RELEASE");
                        if(!string.IsNullOrEmpty(release) && VersionLabel!="v1.0."+release)
                            throw new Exception("Release label "+VersionLabel);
                        Debug.Log("VALLEY version "+VersionLabel);
                        Shot("Title"); break;
                    case 9: Settings(); Shot("TitleSettings"); break;
                    case 10: OpenRoadmap(); contents=true; Shot("RoadmapContents"); break;
                    case 11:
                        if(readOffset!=0) throw new Exception("Roadmap did not restart");
                        Back();
                        if(panel!=Panel.Settings) throw new Exception("Lost settings");
                        Back();
                        if(panel!=Panel.Title) throw new Exception("Lost title");
                        break;
                    case 12:
                        StartValley();
                        world.VerifyTerrainWindow();
                        if(DayLabel(1,"Morning")!="Day 1 · Morning" ||
                           DayLabel(1,"Midday")!="Day 1 · Midday" || DayLabel(1,"")!="Day 1" ||
                           DayLabel(2,"")!="Day 2" || DayLabel(2,"Morning")!="Day 2 · Morning")
                            throw new Exception("Stale day or phase");
                        if(SlotNumber(1)!="1" || SlotNumber(50)!="50" || SlotNumber(51)!="51")
                            throw new Exception("Stale slot count");
                        if(!Personal || town.Player!=0 || town.Controlled!=0 || town.Steward!=1) throw new Exception("personal opening");
                        break;
                    case 14: Shot("Arrival"); break;
                    case 15: TakeCharge(false); Centre(); world.Size=zoom; toast=""; break;
                    case 18:
                        orders=false;
                        foreach(float span in new[]{2.4f,7.5f,16f,24f})
                        {
                            world.Size=span;
                            var origin=world.Ground(0,0);
                            var a=world.View.WorldToScreenPoint(origin);
                            var u=world.View.WorldToScreenPoint(origin+Vector3.right)-a;
                            var v=world.View.WorldToScreenPoint(origin-Vector3.forward)-a;
                            float angle=Mathf.Atan2(u.y,u.x)*Mathf.Rad2Deg;
                            var slope=world.Ground(5,-3);
                            var pick=world.GroundAt(world.View.WorldToScreenPoint(slope));
                            if(Mathf.Abs(angle-30)>.01f || Mathf.Abs(u.y+v.y)>.01f || Mathf.Abs(u.x-v.x)>.01f ||
                                Vector2.Distance(pick,new Vector2(5,-3))>.01f) throw new Exception("Projection");
                            Debug.Log($"VALLEY projection {span} {angle} {pick}");
                        }
                        world.Size=zoom;
                        Shot("Opening"); break;
                    case 16: VerifyMix(); break;
                    case 17: orders=true; Shot("Commands"); break;
                    case 19:
                        Open(Panel.Construct);
                        BrowseBuildMenu();
                        Shot("Build");
                        break;
                    case 20:
                        PlaceMode(Kind.Woodcutter);
                        Pick(world.View.WorldToScreenPoint(world.Ground(-3,3)));
                        if(target!=new Vector2Int(-3,3)) throw new Exception("preview anchor");
                        world.Preview(-3,3,blueprint,town.CanPlace(blueprint,-3,3));
                        Shot("Preview"); break;
                    case 22:
                        void Build(Kind kind,int x,int z)
                        {
                            PlaceMode(kind);
                            Pick(world.View.WorldToScreenPoint(world.Ground(x,z)));
                            ConfirmTool();
                            if(site<0 || town.Sites[site].Kind!=kind) throw new Exception("Pick "+kind);
                        }
                        Build(Kind.Woodcutter,-7,4); Build(Kind.Sawmill,5,4);
                        Build(Kind.Quarry,-9,-5); Build(Kind.Farm,0,-5);
                        Build(Kind.Bakery,-4,-1); Build(Kind.Windmill,5,-4);
                        Advance(.5f);
                        if(town.Carried(Good.Plank)==0 || !Save() || saved==null) throw new Exception("save");
                        StartValley(saved);
                        if(town.Carried(Good.Plank)==0) throw new Exception("cargo");
                        break;
                    case 23: case 24: case 25:
                        world.Size=zoom=frame==23 ? 2.4f : frame==24 ? 7.5f : 16;
                        world.VerifyTimber(Good.Plank);
                        Shot("TimberPlank"+frame);
                        break;
                    case 26:
                        world.Size=zoom=saved.Size;
                        toast="";
                        if(ReferenceEquals(saved.Town,town) || saved.Seconds>=age) throw new Exception("shared checkpoint");
                        int active=PlayerPrefs.GetInt(ValleySave.Prefix+"head");
                        string key=ValleySave.Prefix+active;
                        string current=PlayerPrefs.GetString(key);
                        var badMap=ValleySave.Load();
                        badMap.Town.Map=(Valley)ValleyDefinition.Count;
                        PlayerPrefs.SetString(key,CheckpointStore.Encode(badMap));
                        if(ValleySave.Load()!=null) throw new Exception("Accepted unknown valley");
                        var foreign=ValleySave.Parse(JsonUtility.ToJson(saved));
                        foreign.Build="other-build";
                        PlayerPrefs.SetString(key,CheckpointStore.Encode(foreign));
                        if(ValleySave.Load()!=null) throw new Exception("Accepted a different build's save");
                        PlayerPrefs.SetString(key,current);
                        Debug.Log("VALLEY rejected foreign build and restored current save");
                        float previous=saved.Seconds;
                        if(!Save()) throw new Exception("second checkpoint");
                        if(saved.Seconds!=age || ReferenceEquals(saved.Town.Workers[0],town.Workers[0]))
                            throw new Exception("Checkpoint did not detach from live workers");
                        int latest=PlayerPrefs.GetInt(ValleySave.Prefix+"head");
                        PlayerPrefs.SetString(ValleySave.Prefix+latest,"{}");
                        var recovered=ValleySave.Load();
                        if(recovered==null || recovered.Seconds!=previous) throw new Exception("backup checkpoint");
                        if(badMap.Write()!=null || ValleySave.Load()?.Seconds!=previous)
                            throw new Exception("Rejected replacement lost the valid backup");
                        break;
                    case 29: Shot("Construction"); break;
                    case 36:
                        Advance(98);
                        zoom=8.7f; world.Focus(-2,-1);
                        break;
                    case 38: toast=""; FrameWorkshop(-7,3.5f,3.3f); Shot("TimberLodge"); break;
                    case 40: FrameWorkshop(-9,-5.5f,3.25f); Shot("StoneYard"); break;
                    case 42: FrameWorkshop(0,-.5f,3.45f); Shot("NordicHall"); break;
                    case 44:
                        world.Size=zoom=narrow ? 16 : 9;
                        world.Focus(-2,-1);
                        if(!world.transform.Find("Sawmill/Waterwheel")) throw new Exception("No solid wheel beside river");
                        Shot("Settlement");
                        break;
                    case 45: orders=true; Shot("Council"); break;
                    case 46: Settings(); Shot("Settings"); break;
                    case 47: SelectSite(2,false); Shot("Workshop"); break;
                    case 48: Map(); Deselect(); zoom=3.8f; world.Focus(6,3); break;
                    case 50:
                        toast="";
                        world.Turn(3);
                        FrameWorkshop(6.1f,3.5f,3.55f);
                        Shot("Wheel");
                        break;
                    case 51:
                        var wheel=world.transform.Find("Sawmill/Waterwheel");
                        var beforeWheel=wheel.localRotation;
                        float WheelAngle()=>Quaternion.Angle(beforeWheel,wheel.localRotation);
                        world.Refresh(.5f,true);
                        world.Refresh(0);
                        if(WheelAngle()>.01f) throw new Exception("Wheel moved during pause or reduced motion");
                        world.Refresh(.75f);
                        if(WheelAngle()<22) throw new Exception("Stationary waterwheel");
                        town.Sites[2].Suspended=true;
                        world.Refresh(.5f);
                        town.Sites[2].Suspended=false;
                        if(WheelAngle()>23) throw new Exception("Suspended wheel moved");
                        Debug.Log("VALLEY waterwheel turns and holds on pause, suspension and reduced motion");
                        Shot("WheelTurning");
                        break;
                    case 52: case 53: case 54: case 55:
                        world.Turn(1);
                        FrameWorkshop(6.1f,3.5f,3.55f);
                        world.VerifyFoundations();
                        Shot("MillBearing"+(frame-52));
                        break;
                    case 56:
                        world.Turn(-3);
                        FrameWorkshop(6.1f,3.5f,3.55f);
                        world.VerifyMillStyles();
                        break;
                    case 57:
                        foreach(float span in new[]{2.4f,7.5f,16f,24f}) { world.Size=span; world.VerifyFoundations(); }
                        world.Size=zoom; Shot("Mill"); break;
                    case 58: FrameWorkshop(0,-5.5f,3.4f); break;
                    case 59: Shot("Farm"); break;
                    case 60: FrameWorkshop(-4,-1.5f,3.25f); break;
                    case 61: Shot("Bakery"); break;
                    case 62:
                        int elapsed=0;
                        while(!town.Workers.Exists(w=>w.Task==Work.Processing && w.Product==Good.Flour) && elapsed<160)
                        {
                            Advance(1);
                            elapsed++;
                        }
                        var rotor=world.transform.Find("Windmill/Sails");
                        if(!rotor || elapsed>=160) throw new Exception("No milling");
                        var still=rotor.localRotation;
                        world.Refresh(.5f,true);
                        if(rotor.localRotation!=still) throw new Exception("Sails moved in reduced motion");
                        world.Refresh(.5f);
                        if(Quaternion.Angle(still,rotor.localRotation)<18) throw new Exception("Stationary sails");
                        Debug.Log("VALLEY milling turns sails and reduced motion holds them still");
                        FrameWorkshop(5,-4.5f,3.9f);
                        toast="";
                        Shot("Milling");
                        break;
                    case 63:
                        Advance(160);
                        if(!town.Recipe || town.Available(Good.Bread)<4) throw new Exception("bread");
                        town.BakeBiscuits=true;
                        Advance(150);
                        if(town.Available(Good.Biscuit)<1) throw new Exception("bakery");
                        if(!town.BuildRoad(0,1,5,1)) throw new Exception("road");
                        Centre(); toast="";
                        break;
                    case 64:
                        if(!town.KeeperAwake || Personal) throw new Exception("No keeper after harvest");
                        SelectSite(4,true);
                        toast="";
                        Shot("VillageFields");
                        break;
                    case 65:
                        Deselect();
                        world.Focus(Town.KeeperX,Town.KeeperZ);
                        for(int turn=0;turn<4;turn++)
                        {
                            world.Turn(1);
                            Pick(world.KeeperPoint);
                            if(!atKeeper) throw new Exception("Keeper bearing "+turn);
                            Deselect();
                        }
                        MeetKeeper();
                        Shot("RiverKeeper");
                        break;
                    case 66:
                        int bread=town.Available(Good.Bread);
                        if(!Save()) throw new Exception("Field checkpoint");
                        beforeGift=saved;
                        for(int i=0;i<200 && !town.OfferingUnderway;i++)
                        {
                            SendLoaf(false);
                            Advance(.05f);
                        }
                        if(!town.OfferingUnderway || town.Available(Good.Bread)!=bread-1 || !Save())
                            throw new Exception("Missing offering");
                        StartValley(saved);
                        zoom=narrow ? 16 : 9;
                        Advance(14);
                        if(!town.Known(0,-24) || town.OfferingDay==0) throw new Exception("No far sight after restore");
                        foreach(int north in new[]{Town.KeeperZ,-24})
                        {
                            var v=world.View.WorldToViewportPoint(world.Ground(0,north));
                            if(v.x<=0 || v.x>=1 || v.y<=0 || v.y>=1) throw new Exception("Far sight camera");
                        }
                        toast="";
                        Shot("FarSight");
                        break;
                    case 67:
                        // Hauling can occupy both night workers. Allow the next shift to arrive.
                        for(int i=0;i<1400 && town.Hero==null;i++)
                        {
                            town.SendHero(town.Workers.FindIndex(town.Eligible),2);
                            Advance(.05f);
                        }
                        if(town.Hero==null || town.Hero.Cargo!=Good.Biscuit || !Save()) throw new Exception("Pack biscuit: "+town.BlockedJourney(2)+" at "+town.DayTick);
                        string journeyKey=ValleySave.Prefix+PlayerPrefs.GetInt(ValleySave.Prefix+"head");
                        string intact=PlayerPrefs.GetString(journeyKey);
                        saved.Town.Hero.Cargo=Good.Bread;
                        PlayerPrefs.SetString(journeyKey,CheckpointStore.Encode(saved));
                        if(ValleySave.Load()?.Town.Hero!=null) throw new Exception("Accepted wrong provision");
                        PlayerPrefs.SetString(journeyKey,intact);
                        saved=ValleySave.Load();
                        StartValley(saved);
                        for(int i=0;i<800 && !town.FindInTransit;i++) Advance(.05f);
                        if(!town.FindInTransit || town.Ore!=0 || !Save()) throw new Exception("Ore before home");
                        StartValley(saved);
                        OpenAtlas();
                        Shot("IronTor");
                        return;
                    case 68:
                        Advance(40);
                        if(town.Hero!=null || town.Ore!=2) throw new Exception("Ore delivery");
                        Debug.Log("VALLEY journey with bakery provisions and both legs restored passed");
                        StartValley(beforeGift);
                        beforeGift=null;
                        Centre();
                        toast="";
                        Debug.Log("VALLEY village field, four keeper bearings and restored offering passed");
                        break;
                    case 74: Shot("Road"); break;
                    case 76:
                        if(!town.Bridges.Contains(0)) { town.Bridges.Add(0); town.MapRevision++; }
                        if(town.Known(18,-6) || town.CanPlace(Kind.Farm,18,-6)) throw new Exception("Unexplored farm");
                        town.TakeControl(0);
                        Advance(25);
                        if(town.MoveTo(18,-6)!="") throw new Exception("Scout east");
                        int steps=0;
                        while(town.Workers[0].X<7.9f && steps++<500) Advance(.05f);
                        if(steps>=500) throw new Exception("Missing crossing");
                        world.Focus(8,0); world.Size=zoom=narrow?3.7f:2.4f;
                        toast="";
                        Shot("BridgeWalk");
                        break;
                    case 77:
                        Advance(25);
                        if(!town.Known(18,-6) || !Save() || !saved.Town.Known(18,-6) || saved.Town.Known(-17,10))
                            throw new Exception("Discovery checkpoint");
                        world.VerifyDiscovery();
                        town.MoveTo(-17,11);
                        Advance(38);
                        town.ReleaseControl();
                        if(!town.Place(Kind.Farm,18,-6) || !town.Place(Kind.Woodcutter,-17,10)) throw new Exception("expansion");
                        Advance(160);
                        zoom=21; world.Focus(0,0); toast="";
                        break;
                    case 88: Shot("Valley"); break;
                    case 89:
                        world.Focus(8,0); world.Size=zoom=narrow?4.1f:2.6f;
                        Shot("Crossing"); break;
                    case 90:
                        if(!town.Sites[7].Complete || !town.Sites[8].Complete) throw new Exception("distant delivery");
                        StartValley(); Village(); Open(Panel.People);
                        Shot("People"); break;
                    case 91:
                        Map(); zoom=narrow?5.8f:2.55f; world.Size=zoom; world.Focus(-.6f,1.55f);
                        break;
                    case 92:
                        world.VerifyGrove();
                        world.Focus(-.41f,.30f);
                        world.Size=zoom=3.55f;
                        Shot("HallGrove");
                        break;
                    case 93:
                        world.Focus(-.6f,1.55f);
                        world.Size=zoom=narrow?5.8f:2.55f;
                        Shot("Folk"); break;
                    case 94:
                        StartValley();
                        TakeCharge(false);
                        world.Focus(2,3);
                        var beforeSelection=world.Centre;
                        speed=6;
                        SelectWorker(0);
                        PlayAs();
                        if(town.Controlled!=0 || world.Centre!=beforeSelection || speed!=1)
                            throw new Exception("Resident takeover jumped or retained fast forward");
                        Advance(0,.016f);
                        var goal=world.Feet(town.Workers[0])+Headroom;
                        if(Vector2.Distance(world.Centre,goal)>=Vector2.Distance(beforeSelection,goal) ||
                            (!reduced && world.Centre==goal)) throw new Exception("Resident camera easing");
                        gardenTool=PlotKind.Walk;
                        Pick(world.View.WorldToScreenPoint(world.Ground(2,3)));
                        Magnify(.1f);
                        if(!WalkingMode || !town.HasTarget || town.Controlled!=0) throw new Exception("Zoom cancelled walking");
                        world.Size=zoom;
                        Advance(6);
                        if(town.Workers[0].X!=2 || town.Workers[0].Z!=3) throw new Exception("walk");
                        break;
                    case 95:
                        var pilot=town.Workers[town.Controlled];
                        Pick(world.View.WorldToScreenPoint(world.Ground(6,1)));
                        if(!town.HasTarget || !WalkingMode || world.Size!=24) throw new Exception("Wide tap to walk");
                        Steer(Vector2.right*36);
                        Advance(.5f);
                        if(town.HasTarget || pilot.X<=2.6f || pilot.Z<=3.6f) throw new Exception("stick right");
                        Steer(Vector2.left*36);
                        Advance(.5f);
                        if(Mathf.Abs(pilot.X-2)+Mathf.Abs(pilot.Z-3)>.001f) throw new Exception("stick left");
                        break;
                    case 96:
                        // The touch stick uses GUI coordinates, positive down.
                        var walker=town.Workers[town.Controlled];
                        var known=(int[])town.Discovered.Clone();
                        var orbitCentre=world.Centre;
                        var originalView=world.View.transform.rotation;
                        float initialSize=world.Size;
                        for(int turn=0;turn<4;turn++)
                        {
                            world.Turn(1);
                            if(!System.Linq.Enumerable.SequenceEqual(known,town.Discovered) || town.HasTarget ||
                                walker.Task!=Work.Manual) throw new Exception("Turn changed exploration or work");
                            var camera=world.View;
                            var forward=camera.transform.forward;
                            var target=orbitCentre+new Vector2(.42f,-.21f);
                            var projected=camera.WorldToScreenPoint(world.Ground(target.x,target.y));
                            Steer(new Vector2(0,-36));
                            if(Vector2.Distance(world.GroundAt(projected),target)>.002f ||
                                world.Centre!=orbitCentre || world.Size!=initialSize || walker!=town.Workers[town.Controlled] ||
                                Mathf.Abs(forward.y+1/Mathf.Sqrt(3))>.0001f || Mathf.Abs(camera.transform.right.y)>.0001f ||
                                Mathf.Abs(Mathf.Abs(forward.x)-Mathf.Abs(forward.z))>.0001f ||
                                Vector2.Dot(stickInput,new Vector2(forward.x,-forward.z).normalized)<.999f)
                                throw new Exception("Camera or steering at turn "+turn);
                        }
                        if(world.View.transform.rotation!=originalView) throw new Exception("Orbit did not close");
                        Steer(new Vector2(0,-36));
                        Advance(.5f);
                        if(walker.X<=2.6f || walker.Z>=2.4f) throw new Exception("stick up");
                        Steer(new Vector2(0,36));
                        Advance(.5f);
                        float stopped=walker.X;
                        Advance(.25f);
                        if(walker.X!=stopped || Mathf.Abs(walker.X-2)+Mathf.Abs(walker.Z-3)>.001f)
                            throw new Exception("stick down or release");
                        break;
                    case 97:
                        Magnify(.01f);
                        if(zoom!=24 || !WalkingMode || town.Controlled!=0) throw new Exception("Zoom out lost control");
                        world.Size=zoom;
                        toast="";
                        if(!Save()) throw new Exception("Wide checkpoint");
                        Shot("PersonalWide");
                        return;
                    case 98:
                        StartValley(saved);
                        if(!WalkingMode || zoom!=24 || town.Controlled!=0) throw new Exception("Wide role restore");
                        RequestVillage();
                        world.Focus(town.Workers[0].X,town.Workers[0].Z);
                        Magnify(100);
                        if(Personal || WalkingMode || zoom!=2.4f) throw new Exception("Village close zoom changed role");
                        follow=0;
                        PlayAs();
                        if(!WalkingMode) throw new Exception("Explicit character return");
                        Magnify(100);
                        Magnify(4);
                        if(zoom!=.75f || town.Controlled!=0) throw new Exception("Zoom in lost control");
                        zoom=world.Size=PersonalZoom;
                        Back();
                        if(panel!=Panel.Settings || !Personal) throw new Exception("Back released resident");
                        Back();
                        break;
                    case 99: toast=""; Shot("Walk"); break;
                    case 100: orders=true; Shot("Tools"); break;
                    case 101:
                        orders=false;
                        // This footprint stress test needs more than the four starting seeds.
                        town.GrainSeeds=18;
                        for(int k=0;k<36;k++)
                        {
                            gardenTool=k<18 ? PlotKind.Plant : k<30 ? PlotKind.Flowers : PlotKind.Fence;
                            var pos=world.Ground(Town.FineCentre(4+k%6),Town.FineCentre(4+k/6));
                            Pick(world.View.WorldToScreenPoint(pos));
                            ConfirmSpot();
                            Advance(3);
                            if(!town.Plots.Exists(p=>p.GX==4+k%6 && p.GZ==4+k/6))
                                throw new Exception("fine pick "+k);
                        }
                        Advance(32);
                        if(!Save() || saved.Town.Plots.Count!=36) throw new Exception("garden save");
                        StartValley(saved);
                        if(town.Controlled!=0 || !town.Plots[0].Ripe) throw new Exception("garden restore");
                        gardenTool=PlotKind.Harvest;
                        world.Focus(3.35f,2.65f);
                        zoom=narrow ? 5.2f : 2.8f;
                        SelectSpot(new Vector2Int(4,4));
                        toast="";
                        break;
                    case 108:
                        Shot("Planting"); break;
                    case 110:
                        world.HideGarden();
                        gardenCell=null;
                        zoom=3.98f;
                        world.Focus(1.6f,1.3f);
                        break;
                    case 118: Shot("Scale"); break;
                    case 120:
                        Pick(world.View.WorldToScreenPoint(world.Ground(Town.FineCentre(4),Town.FineCentre(4))));
                        ConfirmSpot();
                        Advance(10);
                        if(town.Plots.Count!=35 || town.Available(Good.Grain)!=1) throw new Exception("harvest");
                        var selectedTool=gardenTool;
                        Magnify(.1f);
                        if(!Personal || gardenTool!=selectedTool || town.Controlled!=0) throw new Exception("Pullback after harvest");
                        RequestVillage(RoadMode);
                        if(Personal || tool!=Tool.Road || town.Controlled!=0) throw new Exception("Direct road access");
                        Map();
                        break;
                    case 122: Shot("PullBack"); break;
                    case 123:
                        Debug.Log("VALLEY zoom, 36 plots, save, harvest and direct planning passed");
                        StartValley();
                        TakeCharge(false);
                        DecorateMode();
                        world.Focus(1.7f,1.3f);
                        break;
                    case 128:
                        for(int k=0;k<6;k++)
                        {
                            Choose(k==2 ? PlotKind.Stone : k>3 ? PlotKind.Fence : PlotKind.Flowers);
                            Pick(world.View.WorldToScreenPoint(world.Ground(Town.FineCentre(4+k),Town.FineCentre(3))));
                            ConfirmSpot();
                        }
                        if(town.Plots.Count!=6 || town.Controlled>=0) throw new Exception("Decorate");
                        Choose(PlotKind.Flowers);
                        SelectSpot(new Vector2Int(6,4));
                        break;
                    case 131: Shot("Decorate"); break;
                    case 134:
                        if(!Save() || saved.Town.Plots.Count!=6) throw new Exception("Decoration save");
                        StartValley();
                        TakeCharge(false);
                        SelectWorker(1);
                        break;
                    case 137:
                        Shot("Appoint"); break;
                    case 138:
                        if(!town.Appoint(1)) throw new Exception("appoint");
                        SelectWorker(0);
                        PlayAs();
                        town.TogglePace();
                        Advance(6);
                        if(!Save() || saved.Town.Steward!=1 || !saved.Town.Brisk || saved.Town.Sites.Count!=2) throw new Exception("steward save");
                        StartValley(saved);
                        orders=true;
                        break;
                    case 140: toast=""; Shot("Steward"); break;
                    case 142:
                        Advance(600);
                        if(!town.Recipe || town.Controlled!=0 || town.Beds!=6) throw new Exception("steward growth");
                        // Capture a default village after the separate Brisk check.
                        StartValley();
                        AdvanceFrame(720);
                        if(town.Beds<4 || !town.Recipe) throw new Exception("Relaxed village growth");
                        Village();
                        Centre();
                        toast="";
                        break;
                    case 148:
                        Shot("Growth");
                        break;
                    case 151:
                        StartValley();
                        TakeCharge(false);
                        SelectWorker(0);
                        PlayAs();
                        Choose(PlotKind.Gather);
                        world.Focus(-3,-3);
                        zoom=world.Size=3;
                        break;
                    case 154: Shot("WildSeeds"); break;
                    case 155:
                        Pick(world.View.WorldToScreenPoint(world.Ground(-3,-3)));
                        ConfirmSpot();
                        Advance(12);
                        if(town.GrainSeeds!=6 || town.FirSeeds!=4 || town.Finds.Count!=6) throw new Exception("gather");
                        Choose(PlotKind.Fell);
                        world.Focus(-3,3);
                        Pick(world.View.WorldToScreenPoint(world.Ground(-3,3)));
                        ConfirmSpot();
                        for(int i=0;i<200 && town.ChopTicks<8;i++) Advance(.05f);
                        if(town.ChopTicks<8 || !Save()) throw new Exception("chop");
                        StartValley(saved);
                        Choose(PlotKind.Fell);
                        break;
                    case 157:
                        reduced=false;
                        Shot("Chopping");
                        break;
                    case 158:
                        world.VerifyTimber(Good.Log,town.Controlled);
                        if(!world.transform.Find("Falling fir")) throw new Exception("Missing fall on final axe strike");
                        Shot("TimberLog");
                        break;
                    case 159:
                        if(world.transform.Find("Falling fir")) throw new Exception("Lingering fall");
                        Advance(12);
                        world.VerifyTimber(Good.None,town.Controlled);
                        Debug.Log("VALLEY solid plank restore, log pickup and handoff");
                        if(town.Trees.Count!=2 || town.Available(Good.Log)!=1 || town.FirSeeds!=5) throw new Exception("log delivery");
                        world.VerifyGrove();
                        Choose(PlotKind.Sapling);
                        Pick(world.View.WorldToScreenPoint(world.Ground(-3,3)));
                        ConfirmSpot();
                        Advance(10);
                        if(town.Trees.Count!=3 || town.Trees[2].Ripe || town.FirSeeds!=4) throw new Exception("replant");
                        world.VerifyGrove();
                        break;
                    case 160:
                        if(!town.Trees[2].Ripe) throw new Exception("regrowth");
                        Debug.Log("VALLEY gathered, restored mid-chop, delivered log and regrew fir");
                        break;
                    case 161: Open(Panel.Goods); Shot("Seeds"); break;
                    case 162:
                        StartValley();
                        TakeCharge(false);
                        reduced=false;
                        if(!town.Place(Kind.Woodcutter,-7,4)) throw new Exception("Woodcutter placement");
                        for(int i=0;i<1200 && town.Trees.Count==3;i++) Advance(.05f);
                        if(!world.transform.Find("Falling fir")) throw new Exception("Woodcutter fall");
                        world.Refresh(0,true);
                        return;
                    case 163:
                        if(world.transform.Find("Falling fir")) throw new Exception("Reduced motion fall");
                        Debug.Log("VALLEY resident and woodcutter falls, pause, reduced motion and four fir stages passed");
                        StartValley();
                        Open(Panel.Pack);
                        break;
                    case 165: Shot("Pack"); break;
                    case 166:
                        if(!town.Transfer(Good.Stone,true) || !town.Equip(Gear.Axe) || !town.Transfer(Good.Stone,true)) throw new Exception("equip");
                        if(!Save()) throw new Exception("save equipped");
                        StartValley(saved);
                        if(town.Workers[0].Gear!=Gear.Axe || town.Workers[0].Packed!=2 || !town.Transfer(Good.Stone,false)) throw new Exception("restore equipment");
                        Open(Panel.Council);
                        break;
                    case 168: Shot("Leadership"); break;
                    case 169:
                        TakeCharge(true);
                        Advance(12);
                        if(!Save()) throw new Exception("save takeover");
                        StartValley(saved);
                        if(!town.Temporary || town.Sites.Count!=1 || Personal) throw new Exception("temporary takeover");
                        follow=town.Player;
                        PlayAs();
                        if(town.Planning) throw new Exception("Focus resumed planning");
                        town.SetPlanning(true);
                        Advance(36);
                        if(town.Sites.Count!=2 || town.Temporary) throw new Exception("resume planning");
                        TakeCharge(false);
                        follow=town.Player;
                        PlayAs();
                        Advance(90);
                        if(town.Sites.Count!=2 || town.Steward!=-1) throw new Exception("permanent takeover");
                        Debug.Log("VALLEY pack, gear and both council handoffs passed");
                        break;
                    case 171:
                        StartValley();
                        if(!town.Equip(Gear.Pickaxe)) throw new Exception("craft pickaxe");
                        Advance(600);
                        PackMineLogs(1);
                        if(!town.HeadToMine()) throw new Exception("pack brace");
                        Advance(24);
                        if(panel!=Panel.Mine || !town.Descend() || !town.MineOre()) throw new Exception("mine entry");
                        Advance(1);
                        if(!Save()) throw new Exception("mine save");
                        StartValley(saved);
                        if(panel!=Panel.Mine || town.MiningTicks!=40) throw new Exception("mine restore");
                        break;
                    case 174: Shot("Mine"); break;
                    case 175:
                        Advance(3);
                        Back();
                        town.MoveTo(0,1);
                        Advance(24);
                        if(!town.UnloadOre() || !town.Refine() || town.Iron!=1) throw new Exception($"forge at hall={town.AtHall} logs={town.Available(Good.Log)} ore={town.Ore} iron={town.Iron}");
                        Open(Panel.Forge);
                        metalwork=true;
                        break;
                    case 177: Shot("Forge"); break;
                    case 178:
                        if(!town.Upgrade() || !Save() || !saved.Town.Workers[0].IronTool) throw new Exception("iron tool");
                        Debug.Log("VALLEY pickaxe, mine, restore, forge and upgrade passed");
                        break;
                    case 180:
                        StartValley();
                        town.SetLesson(Lesson.Harvest);
                        Steer(Vector2.right*36);
                        Advance(.5f);
                        if(!town.Walked || !Save()) throw new Exception("Guided walk");
                        StartValley(saved);
                        if(!town.Walked) throw new Exception("Restore guided walk");
                        break;
                    case 181: toast=""; Shot("FirstSteps"); break;
                    case 182: ShowPatch(); break;
                    case 183:
                        toast="";
                        Shot("Lesson");
                        break;
                    case 184:
                        var wild=town.Finds[0];
                        Pick(world.View.WorldToScreenPoint(world.Ground(wild.X,wild.Z)));
                        ConfirmSpot();
                        Advance(8);
                        if(!town.FoundSeeds) throw new Exception("guided gather");
                        if(!WalkingMode) throw new Exception("Return from gathering");
                        SuggestPlot();
                        if(!gardenCell.HasValue || spotIssue!=null) throw new Exception("Suggested soil");
                        break;
                    case 185:
                        Shot("FirstSoil");
                        break;
                    case 186:
                        ConfirmSpot();
                        Advance(32);
                        if(town.Plots.Count!=1 || !town.Plots[0].Ripe) throw new Exception("guided sow");
                        if(!WalkingMode) throw new Exception("Return from sowing");
                        Choose(PlotKind.Harvest);
                        SelectSpot(new Vector2Int(town.Plots[0].GX,town.Plots[0].GZ));
                        ConfirmSpot();
                        Advance(8);
                        if(!town.DeliveredGrain) throw new Exception("guided grain");
                        town.SetLesson(Lesson.Off);
                        Advance(210-age);
                        if(!Save()) throw new Exception("night save");
                        StartValley(saved);
                        if(town.Tutorial!=Lesson.Off || town.Phase!="Night" || town.Beds<2) throw new Exception("restore first night");
                        Village();
                        Centre();
                        zoom=world.Size=10;
                        toast="";
                        break;
                    case 187: Shot("Night"); break;
                    case 188:
                        Advance(7*Town.DaySeconds-age+1);
                        if(town.Day!=8 || town.MealsServed!=56 || town.Beds!=8) throw new Exception("week");
                        Open(Panel.Daily);
                        break;
                    case 191: Shot("Week"); break;
                    case 192:
                        Map();
                        SelectSite(town.Sites.FindIndex(s=>s.Kind==Kind.Cottage),true);
                        toast="";
                        break;
                    case 194:
                        if(!world.transform.Find("Bridge/Timber crossing")) throw new Exception("Missing Easy crossing");
                        var cottage=world.transform.Find("Cottage/Structure");
                        if(!cottage || cottage.GetComponent<MeshFilter>().sharedMesh.bounds.size.z<1)
                            throw new Exception("Cottage missing from settlement");
                        break;
                    case 195: Shot("Cottage"); break;
                    case 196:
                        Debug.Log("VALLEY guided seed delivery, nightly restore, seven suppers and four cottages passed");
                        Map();
                        Deselect();
                        toast="";
                        Advance(20);
                        int guest=-1;
                        for(int tick=0;tick<600 && guest<0;tick++)
                        {
                            Advance(.05f);
                            guest=town.Workers.FindIndex(w=>w.Task==Work.Visit && w.Steps>0);
                        }
                        if(guest<0) throw new Exception("No morning visitor");
                        Advance(.5f);
                        for(int sample=0;sample<30;sample++) Advance(.025f);
                        zoom=world.Size=narrow ? 5 : 3.25f;
                        var feet=world.Feet(town.Workers[guest]);
                        var stop=town.Sites[town.Workers[guest].SiteIndex];
                        world.Focus((feet.x+stop.X)*.5f,(feet.y+stop.Z+1)*.5f);
                        var start=world.WorkerPoint(guest);
                        Advance(.025f);
                        var middle=world.WorkerPoint(guest);
                        Advance(0);
                        if(world.WorkerPoint(guest)!=middle) throw new Exception("Movement without time");
                        Advance(.025f);
                        var end=world.WorkerPoint(guest);
                        // A weighted step accelerates through a bend. Both halves must
                        // progress, with no backwards jump or single-frame teleport.
                        float firstHalf=Vector2.Distance(start,middle), secondHalf=Vector2.Distance(middle,end);
                        if(firstHalf<.005f || secondHalf<.005f || Vector2.Dot(middle-start,end-middle)<=0 ||
                            Mathf.Max(firstHalf,secondHalf)>2*Mathf.Min(firstHalf,secondHalf))
                            throw new Exception($"Uneven step {start} {middle} {end}");
                        var velocity=Vector2.zero;
                        var position=Vector2.zero;
                        var destination=Vector2.zero;
                        for(int sample=0;sample<30;sample++)
                        {
                            destination.x+=.03f;
                            position=ValleyWorld.EaseStride(position,destination,ref velocity,1f/60);
                        }
                        float incoming=velocity.x;
                        destination.x-=.03f;
                        position=ValleyWorld.EaseStride(position,destination,ref velocity,1f/60);
                        if(velocity.x<=0 || velocity.x>=incoming) throw new Exception("Missing braking step");
                        var facingBack=Quaternion.identity;
                        for(int sample=0;sample<20;sample++)
                        {
                            destination.x-=.03f;
                            position=ValleyWorld.EaseStride(position,destination,ref velocity,1f/60);
                            var turned=ValleyWorld.TurnBody(facingBack,Vector3.back,1f/60);
                            if(Quaternion.Angle(facingBack,turned)>10.1f) throw new Exception("Instant turn");
                            facingBack=turned;
                        }
                        if(velocity.x>=0 || Vector3.Dot(facingBack*Vector3.forward,Vector3.back)<.99f)
                            throw new Exception("Unfinished reversal");
                        Debug.Log("VALLEY braking and full reversal passed");
                        // Two planted steps per cycle, even during fast forward.
                        float stroll=ValleyWorld.WalkCycle(1f/15,.05f,true)*40;
                        float road=ValleyWorld.WalkCycle(.25f,.05f,false)*40;
                        if(stroll<1.4f || stroll>1.7f || road<=stroll || road>2 ||
                            ValleyWorld.WalkCycle(0,.05f,false)!=0 || ValleyWorld.WalkCycle(.25f,0,false)!=0)
                            throw new Exception("Walking cadence");
                        var gait=new ResidentRig(0,"Marta");
                        float HeightAt(float cycle,Good cargo=Good.None)
                        {
                            gait.Pose(cycle,1,cargo,0);
                            return gait.Grip.y;
                        }
                        float landing=HeightAt(0), compressed=HeightAt(.09f), passing=HeightAt(.32f);
                        float carrying=HeightAt(.09f,Good.Log);
                        if(compressed>=landing-.005f || passing<=landing || carrying>=compressed)
                            throw new Exception($"Missing weight transfer {landing} {compressed} {passing} {carrying}");
                        Debug.Log($"VALLEY weight transfer {landing} {compressed} {passing} {carrying}");
                        var poses=new System.Collections.Generic.HashSet<Vector2>();
                        for(int sample=0;sample<32;sample++)
                        {
                            float phase=sample/32f;
                            var left=ValleyWorld.WalkingRig.Foot(phase);
                            var right=ValleyWorld.WalkingRig.Foot((phase+.5f)%1);
                            if(left.y<0 || right.y<0 || (left.y>0 && right.y>0))
                                throw new Exception("Walking needs a supporting foot");
                            // A side-on boot must retain depth through the stride.
                            gait.Pose(phase,1,Good.None,0);
                            float minDepth=float.MaxValue,maxDepth=float.MinValue;
                            foreach(var point in gait.Skin.vertices)
                            {
                                if(point.y>.1f) continue;
                                minDepth=Mathf.Min(minDepth,point.z);
                                maxDepth=Mathf.Max(maxDepth,point.z);
                            }
                            if(maxDepth-minDepth<.008f)
                                throw new Exception("Missing boot volume at "+phase);
                            poses.Add(left);
                        }
                        Destroy(gait.Skin);
                        if(poses.Count!=32) throw new Exception("Repeated walking pose");
                        Debug.Log($"VALLEY interpolated visitor and stationary frame passed, steps/s {stroll} strolling, {road} on road");
                        break;
                    case 198: Shot("VisitStart"); break;
                    case 216: Shot("Visit"); break;
                    case 234: Shot("VisitEnd"); break;
                    case 237:
                        Debug.Log("VALLEY listener peak "+peak);
                        if((music || nature) && peak<=.00001f) throw new Exception("No audio output");
                        // Begin the sighting sequence in fresh woodland. A full
                        // week of construction can cover every nearby clearing.
                        StartValley();
                        Village();
                        zoom=world.Size=19; world.Focus(0,0);
                        break;
                    case 239:
                        if(town.Known(-30,20)) throw new Exception("Camera revealed distant ground");
                        Shot("Habitats"); break;
                    case 244: world.Refresh(2.5f); Shot("FoxLooking"); break;
                    case 245:
                        var fox=world.transform.Find("Woodland visitor/Visitor");
                        var paws=fox.localPosition;
                        var size=fox.localScale;
                        world.Refresh(3.7f);
                        if(!fox.gameObject.activeInHierarchy || fox.localScale!=size || fox.localPosition!=paws)
                            throw new Exception("Fox sank during departure");
                        Shot("FoxLeaving");
                        break;
                    case 240: case 242: case 246: case 247:
                        world.Focus(0,0); world.Size=zoom=narrow ? 19 : 9;
                        world.Refresh(45); world.Refresh(1.3f);
                        var wildlife=world.transform.Find("Woodland visitor");
                        if(!wildlife || !wildlife.gameObject.activeSelf) throw new Exception("Missing woodland visitor");
                        world.Focus(wildlife.position.x,-wildlife.position.z);
                        zoom=world.Size=2.65f;
                        break;
                    case 241: Shot("Hare"); break;
                    case 243:
                        Shot("Fox");
                        break;
                    case 248: Shot("Troll"); break;
                    case 249: world.Refresh(1.5f); Shot("TrollAwake"); break;
                    case 250:
                        world.Refresh(10);
                        if(world.transform.Find("Woodland visitor").gameObject.activeSelf) throw new Exception("Visitor lingered");
                        StartValley();
                        StartTutorial(Lesson.Iron);
                        toast="";
                        break;
                    case 252: Shot("IronLesson"); break;
                    case 253:
                        if(!town.Equip(Gear.Pickaxe)) throw new Exception("Lesson pickaxe");
                        Advance(36);
                        town.Suspend(1);
                        if(town.NextOrder().Site!=1 || !Personal) throw new Exception("Council focus");
                        Open(Panel.Council);
                        break;
                    case 255: Shot("Plan"); break;
                    case 256:
                        town.Suspend(1);
                        Map();
                        Advance(600);
                        PackMineLogs(2);
                        if(!town.HeadToMine())
                            throw new Exception("Two braces");
                        Advance(24);
                        if(!town.Descend() || !town.MineOre()) throw new Exception("Middle seam");
                        Advance(3);
                        if(!town.Descend() || !town.MineOre()) throw new Exception("Lower seam");
                        Advance(3);
                        if(town.Workers[0].Ore!=5) throw new Exception("Two hauls");
                        town.Veins[2]=1;
                        if(!town.CanChip) throw new Exception("Partial haul");
                        break;
                    case 258: Shot("Chip"); break;
                    case 259:
                        if(!town.ChipOre()) throw new Exception("Chip ore");
                        Advance(1);
                        if(!Save()) throw new Exception("Save partial swing");
                        StartValley(saved);
                        Advance(3);
                        if(town.Tutorial!=Lesson.Iron || town.Workers[0].Ore!=6 || town.Veins[2]!=0 || town.MiningDuration!=54)
                            throw new Exception("Restore partial swing");
                        Back();
                        town.MoveTo(0,1);
                        Advance(24);
                        if(!town.UnloadOre() || !town.Refine() || !town.Recycle() || !town.Equip(Gear.Hammer) || !town.Upgrade())
                            throw new Exception("Iron hammer");
                        neighbour=town.Controlled;
                        Open(Panel.Trades);
                        break;
                    case 261: Shot("Practice"); break;
                    case 262:
                        // Tending and harvest trips can take the last free neighbour.
                        for(int tick=0;tick<600 && !town.CanExchangeTool(neighbour);tick++)
                        {
                            int candidate=town.Workers.FindIndex(w=>w.Task==Work.Idle);
                            if(town.CanExchangeTool(candidate)) { neighbour=candidate; break; }
                            Advance(.05f);
                        }
                        if(!town.CanExchangeTool(neighbour)) throw new Exception("Available neighbour");
                        break;
                    case 264: Shot("Exchange"); break;
                    case 265:
                        if(!town.ExchangeTool(neighbour) || !town.Workers[neighbour].IronTool || !Save())
                            throw new Exception("Give iron tool");
                        StartValley(saved);
                        if(!town.Workers[neighbour].IronTool || town.Workers[0].Gear!=Gear.None ||
                            town.Workers[0].Practice[(int)Gear.Pickaxe]!=Worker.Trained || town.Tutorial!=Lesson.Iron)
                            throw new Exception("Restore training and gift");
                        Debug.Log("VALLEY steward, iron guidance, partial mining, practice and iron handoff passed");
                        StartValley();
                        TakeCharge(false);
                        Advance(3*Town.DaySeconds);
                        if(town.Workers[1].Warnings!=3 || !Save()) throw new Exception("Save warnings");
                        StartValley(saved);
                        Open(Panel.Daily);
                        break;
                    case 267: Shot("Warnings"); break;
                    case 268:
                        Map();
                        Advance(Town.DaySeconds);
                        if(town.Workers.Count!=7 || town.DepartureDay!=5 || !Save()) throw new Exception("Departure");
                        StartValley(saved);
                        if(town.Workers.Count!=7 || town.Workers[town.Player].Name!="Marta")
                            throw new Exception("Restore residents");
                        Open(Panel.Daily);
                        break;
                    case 270: Shot("Departure"); break;
                    case 271:
                        Debug.Log("VALLEY hardship, warnings and departure restore passed");
                        StartValley();
                        TakeCharge(false);
                        toast="";
                        if(!town.Place(Kind.Cottage,-5,0)) throw new Exception("Cottage site");
                        SelectSite(1,true);
                        world.Size=zoom=2.7f;
                        Deselect();
                        FrameWorkshop(-5,-.5f,3.25f);
                        break;
                    case 272: case 274: case 276: case 278:
                        int stage=(frame-270)/2;
                        for(int tick=0;tick<200 && town.Sites[1].Stage<stage;tick++) Advance(.05f);
                        if(town.Sites[1].Stage!=stage) throw new Exception("Missing stage "+stage);
                        world.VerifyStage(1);
                        break;
                    case 273: Shot("Foundation"); break;
                    case 275: Shot("TimberFrame"); break;
                    case 277: Shot("Enclosure"); break;
                    case 279: Shot("FinishedCottage"); break;
                    case 280:
                        // Check the whole figure and load on either side of the cottage.
                        var passer=town.Workers[0];
                        var person=world.transform.Find(passer.Name);
                        foreach(var load in new[]{Good.Plank,Good.Log,Good.Grain})
                        foreach(bool near in new[]{true,false})
                        {
                            passer.Cargo=load;
                            passer.ClearPreviousFoot();
                            passer.OffsetX=passer.OffsetZ=0;
                            passer.X=-5+(near ? 1.25f : -1.25f);
                            passer.Z=near ? .75f : -1.75f;
                            world.Refresh(0);
                            if(person.Find("Walk").localPosition.sqrMagnitude>.0001f)
                                throw new Exception("Carrier moved off path beside cottage");
                            foreach(string part in new[]{"Walk","Timber"})
                            {
                                var piece=person.Find(part);
                                if(!piece.GetComponent<MeshRenderer>().enabled) throw new Exception("Hidden "+part);
                                foreach(var vertex in piece.GetComponent<MeshFilter>().sharedMesh.vertices)
                                {
                                    var local=piece.TransformPoint(vertex)-world.Ground(-5,0);
                                    if(Mathf.Abs(local.x)<.96f && Mathf.Abs(local.z-.5f)<.68f)
                                        throw new Exception("Inside cottage "+part+" "+load+" "+local);
                                }
                            }
                        }
                        Debug.Log("VALLEY cottage stages and wall depth passed");
                        break;
                    case 281: case 282: case 283: case 284:
                    case 285: case 286: case 287: case 288:
                    case 289: case 290: case 291: case 292:
                    case 293: case 294: case 295: case 296:
                        // Exercise the real world renderer after the economy proof.
                        Deselect();
                        var marta=town.Workers[0];
                        var model=world.transform.Find(marta.Name).Find("Walk");
                        var mesh=model.GetComponent<MeshFilter>().sharedMesh;
                        if(frame==281) Debug.Log("VALLEY resident vertices "+mesh.vertexCount);
                        if(mesh.name!="Marta" || mesh.bounds.size.z<.2f) throw new Exception("Flat resident");
                        int sampleIndex=frame-281;
                        int bearing=sampleIndex%8;
                        var direction=Quaternion.Euler(0,45*bearing,0)*Vector3.back;
                        if(sampleIndex==0) { marta.X=2; marta.Z=3; }
                        marta.X+=direction.x*.15f;
                        marta.Z-=direction.z*.15f;
                        marta.OffsetX=marta.OffsetZ=0;
                        marta.Task=Work.Out;
                        marta.SetPreviousFoot(marta.X-direction.x*.06f, marta.Z+direction.z*.06f);
                        marta.Cargo=sampleIndex<8 ? Good.None : Good.Log;
                        world.Focus(marta.X+.5f,marta.Z-.5f);
                        zoom=world.Size=.85f;
                        // Give the first posed walker time to turn from any bearing.
                        world.Refresh(sampleIndex==0 ? .35f : .1f);
                        if(Vector3.Dot(model.forward,direction)<.999f) throw new Exception("Resident facing "+bearing+" "+model.forward+" expected "+direction);
                        var carried=model.parent.Find("Timber");
                        if(sampleIndex>=8 && (Vector3.Dot(model.right,carried.right)<.999f ||
                            Vector3.Distance(model.InverseTransformPoint(carried.position),new Vector3(0,.64f,.245f)*.95f)>.045f))
                            throw new Exception("Timber lost grip");
                        Shot("Marta"+sampleIndex);
                        return;
                    case 297: case 298: case 299:
                        // Reuse the staged carrier to exercise both sides of the solid hall.
                        var carrier=town.Workers[0];
                        carrier.ClearPreviousFoot();
                        carrier.X=frame==299 ? -2 : 0;
                        carrier.Z=frame==297 ? 1 : -2;
                        world.Focus(0,0);
                        zoom=world.Size=2.95f;
                        world.Refresh(0);
                        var figure=world.transform.Find(carrier.Name);
                        if(figure.Find("Walk").localPosition.sqrMagnitude>.0001f)
                            throw new Exception("Painted wall adjustment at solid hall");
                        Shot(frame==297 ? "HallGate" : frame==298 ? "HallBehind" : "HallSide");
                        return;
                    case 300:
                        StartValley();
                        Village();
                        Deselect();
                        toast="";
                        return;
                    case 301: case 302: case 303: case 304:
                    case 305: case 306: case 307: case 308:
                        bool crossing=frame>=305;
                        world.Focus(crossing ? 8 : 0,0);
                        zoom=world.Size=crossing ? 3 : 3.9f;
                        world.Turn(1);
                        foreach(var resident in town.Workers)
                        {
                            var skin=world.transform.Find(resident.Name).Find("Walk").GetComponent<MeshFilter>().sharedMesh;
                            if(skin.name!=resident.Name || skin.bounds.size.z<.2f || skin.vertexCount>12000) throw new Exception("Flat "+resident.Name);
                        }
                        Shot((crossing ? "BridgeTurn" : "VillageTurn")+(frame%4));
                        return;
                    case 309:
                        StartValley();
                        world.Turn(2);
                        Shot("ReverseGate");
                        return;
                    case 310:
                        Debug.Log("VALLEY solid hall depth, Marta eight directions and rotating timber passed");
                        return;
                    case 311: case 312: case 313: case 314:
                        StartValley();
                        world.Turn(frame-311);
                        var patch=town.Finds[0];
                        world.Focus(patch.X,patch.Z);
                        Pick(world.View.WorldToScreenPoint(world.Ground(patch.X,patch.Z)));
                        if(gardenTool!=PlotKind.Gather || !gardenCell.HasValue || town.HasTarget || orders)
                            throw new Exception("Selecting seeds must preview without walking or gathering");
                        ConfirmSpot();
                        Advance(8);
                        if(!town.FoundSeeds || !WalkingMode) throw new Exception("Direct gather");
                        int supply=town.GrainSeeds;
                        SuggestPlot();
                        ConfirmSpot();
                        Steer(Vector2.right*36);
                        Advance(.1f);
                        if(town.HasTarget || town.GrainSeeds!=supply || town.Plots.Count!=0 ||
                            fieldResult.Length!=0 || world.HarvestReach!=0)
                            throw new Exception("Steering should cancel planting without spending");
                        SuggestPlot();
                        ConfirmSpot();
                        Advance(33);
                        var grain=town.Plots.Find(p=>p.Kind==PlotKind.Plant && p.Ripe);
                        if(grain==null || town.GrainSeeds!=supply-1) throw new Exception("Direct sow");
                        Pick(world.View.WorldToScreenPoint(world.Ground(Town.FineCentre(grain.GX),Town.FineCentre(grain.GZ))));
                        if(gardenTool!=PlotKind.Harvest || town.HasTarget) throw new Exception("Select ripe grain");
                        ConfirmSpot();
                        Advance(12);
                        if(!town.DeliveredGrain || orders || town.Tutorial!=Lesson.Off) throw new Exception("Direct delivery");
                        Debug.Log("VALLEY direct selection, interruption and harvest passed at bearing "+(frame-311));
                        return;
                    case 315:
                        StartValley();
                        world.Focus(0,0);
                        zoom=world.Size=2.8f;
                        Shot("PersonalGate0");
                        return;
                    case 316: case 317: case 318: case 319:
                        world.Turn(1);
                        if(town.Controlled!=0 || town.HasTarget || world.Centre!=Vector2.zero)
                            throw new Exception("Gate turn changed personal state");
                        Shot("PersonalGate"+(frame-315));
                        return;
                    case 320:
                        StartValley();
                        SuggestPlot();
                        var planted=gardenCell.Value;
                        ConfirmSpot();
                        Advance(6);
                        if(town.Plots.Count!=1 || town.GrainSeeds!=3) throw new Exception("First bed");
                        SuggestPlot();
                        var nextBed=gardenCell.Value;
                        if(Mathf.Abs(nextBed.x-planted.x)+Mathf.Abs(nextBed.y-planted.y)!=1 ||
                           town.HasTarget || town.GrainSeeds!=3 || spotIssue!=null)
                            throw new Exception("Expected a free adjacent preview after planting "+planted+" got "+nextBed);
                        return;
                    case 321:
                        zoom=world.Size=1.6f;
                        Shot("FieldNext");
                        return;
                    case 322:
                        ConfirmSpot();
                        Advance(4);
                        if(town.Plots.Count!=2 || town.GrainSeeds!=2) throw new Exception("Two crops");
                        var shoot=world.transform.Find("Plant/Wheat").GetComponent<MeshFilter>();
                        if(shoot.sharedMesh.name!="Wheat shoots") throw new Exception("Missing shoot");
                        world.CelebrateHarvest();
                        world.Refresh(.22f);
                        if(world.HarvestReach<.8f) throw new Exception("Missing work gesture");
                        Shot("FieldShoot");
                        return;
                    case 323:
                        world.Refresh(0,true);
                        if(world.HarvestReach!=0) throw new Exception("Reduced motion at bed");
                        Advance(8);
                        PreviewCrop(town.Plots[0]);
                        ConfirmSpot();
                        if(town.HasTarget || spotIssue==null ||
                           world.transform.Find("Plant/Wheat").GetComponent<MeshFilter>().sharedMesh.name!="Wheat stems")
                            throw new Exception("Immature grain must be visible and protected");
                        Shot("FieldGrowth");
                        return;
                    case 324:
                        Advance(24);
                        var ripeMesh=world.transform.Find("Plant/Wheat").GetComponent<MeshFilter>().sharedMesh;
                        if(spotIssue!=null || ripeMesh.name!="Golden wheat" || ripeMesh.bounds.size.z<.1f)
                            throw new Exception("Missing golden ears");
                        Shot("FieldRipe");
                        return;
                    case 325: case 326: case 327: case 328:
                        var heldCell=gardenCell;
                        var heldZoom=world.Size;
                        var wheat=world.transform.Find("Plant/Wheat");
                        var fieldRotation=wheat.rotation;
                        if(!CanTurnMap) throw new Exception("No turn keys during crop inspection");
                        TurnView(1);
                        if(wheat.rotation!=fieldRotation || gardenCell!=heldCell || !gardenCell.HasValue ||
                           world.Size!=heldZoom || town.HasTarget)
                            throw new Exception("Camera moved wheat, lost target or ordered work");
                        Choose(PlotKind.Walk);
                        var hallSurface=world.transform.Find("Hall/Timber hall").GetComponent<MeshRenderer>().sharedMaterial;
                        if(hallSurface.GetVector("_FieldSpot").w!=0) throw new Exception("Stale field cutaway");
                        var ears=wheat.GetComponent<MeshRenderer>().bounds;
                        Pick(world.View.WorldToScreenPoint(ears.center+Vector3.up*ears.extents.y*.9f));
                        if(hallSurface.GetVector("_FieldSpot").w!=1 || gardenCell!=heldCell ||
                            gardenTool!=PlotKind.Harvest || town.HasTarget)
                            throw new Exception("Ear pick missed at bearing "+(frame-325));
                        Shot("FieldTurn"+(frame-325));
                        return;
                    case 329:
                        var farmer=town.Workers[town.Controlled];
                        int packBefore=farmer.FreshGrain;
                        PreviewCrop(town.Plots[0]);
                        ConfirmSpot(true);
                        Advance(6);
                        if(farmer.FreshGrain!=packBefore+1 || town.Plots.Count!=1 || town.GrainSeeds!=2)
                            throw new Exception("Harvest to pack");
                        Shot("FieldPack");
                        return;
                    case 330:
                        var picker=town.Workers[town.Controlled];
                        var previousSlots=(PackSlot[])picker.Slots.Clone();
                        if(!picker.Add(Good.Grain,picker.Room(Good.Grain))) throw new Exception("Fill backpack");
                        PreviewCrop(town.Plots[0]);
                        ConfirmSpot(true);
                        if(town.HasTarget || town.Plots.Count!=1) throw new Exception("Full pack accepted");
                        picker.Slots=previousSlots;
                        PreviewCrop(town.Plots[0]);
                        ConfirmSpot();
                        for(int tick=0;tick<150 && town.HasTarget;tick++) Advance(.05f);
                        if(!picker.PersonalGrain) throw new Exception("No sheaf on the journey");
                        world.VerifyTimber(Good.Grain,town.Controlled);
                        Shot("FieldLoad");
                        return;
                    case 331:
                        Advance(8);
                        if(!town.DeliveredGrain || town.GrainSeeds!=3 || town.Plots.Count!=0 || orders)
                            throw new Exception("Delivery seed");
                        GiveGrain();
                        if(town.GrainSeeds!=4 || town.Workers[town.Controlled].FreshGrain!=0)
                            throw new Exception("Fresh grain handoff");
                        GiveGrain();
                        if(town.GrainSeeds!=4) throw new Exception("Duplicate credit");
                        town.GrainSeeds=0;
                        SuggestPlot();
                        ConfirmSpot();
                        if(town.HasTarget || town.GrainSeeds!=0) throw new Exception("Sowing without seeds");
                        Debug.Log("VALLEY paired crops, stages, reduced motion, pack and delivery passed");
                        return;
                    case 332:
                        StartValley();
                        var returner=town.Workers[town.Controlled];
                        if(!returner.Add(Good.Grain,1,true)) throw new Exception("Pack a sheaf");
                        town.MoveTo(2,3);
                        Advance(6);
                        GiveGrain();
                        if(returner.FreshGrain!=1 || town.AtHall) throw new Exception("Remote gift");
                        BringGrainHome();
                        Advance(6);
                        if(!town.AtHall || town.GrainSeeds!=4 || returner.FreshGrain!=1)
                            throw new Exception("Walking must never give away grain");
                        Shot("FieldOffer");
                        return;
                    case 333:
                        GiveGrain();
                        if(town.GrainSeeds!=5 || fieldResult!=GrainReceipt || !town.DeliveredGrain) throw new Exception("No seed returned");
                        Shot("FieldReward");
                        return;
                    case 334:
                        ClearScene();
                        saved=null;
                        EnterValley();
                        if(panel!=Panel.Maps || playing) throw new Exception("Fresh terrain choice");
                        Open(Panel.Setup);
                        if(difficulty!=Difficulty.Normal) throw new Exception("Default difficulty");
                        Shot("ValleySetup");
                        return;
                    case 335:
                        difficulty=Difficulty.Easy;
                        Back();
                        if(panel!=Panel.Maps || playing) throw new Exception("Back to maps");
                        Back();
                        if(panel!=Panel.Title || playing) throw new Exception("Setup back");
                        autoBuild=false;
                        BeginValley();
                        Advance(40);
                        if(Personal || !town.Temporary || town.Sites.Count!=1 || PrioritySite()!=-1 ||
                           SuggestedWorkshop()!=Kind.Woodcutter) throw new Exception("Manual opening");
                        Shot("VillagePlan");
                        return;
                    case 336:
                        if(!Save()) throw new Exception("Village checkpoint");
                        ClearScene();
                        EnterValley();
                        if(Personal || !town.Temporary || panel!=Panel.Map) throw new Exception("Restore village");
                        if(!town.Place(Kind.Cottage,-5,0) || PrioritySite()!=1) throw new Exception("Show construction");
                        town.Suspend(1);
                        Advance(.1f);
                        Shot("VillagePaused");
                        return;
                    case 337:
                        SelectSite(PrioritySite(),true);
                        if(site!=1 || !town.Sites[1].Suspended) throw new Exception("Inspection changed work");
                        Deselect();
                        follow=town.Player;
                        PlayAs();
                        if(!Personal || !town.Temporary || town.Steward!=1 || site!=-1 || follow!=-1)
                            throw new Exception("Focus changed the planner");
                        StartGuidedProof();
                        if(!Personal || town.Controlled!=0 || town.Steward!=1) throw new Exception("Resident opening");
                        Shot("ResidentGuide");
                        return;
                    case 338:
                        SuggestPlot();
                        var retained=gardenCell;
                        Magnify(.1f);
                        if(!Personal || !retained.HasValue || gardenCell!=retained) throw new Exception("Lost the preview");
                        Choose(PlotKind.Walk);
                        FocusResident();
                        Advance(1);
                        Shot("ResidentWork");
                        return;
                    case 339:
                        Magnify(.1f);
                        if(!Personal || !town.Planning || !town.Independent || !town.HasTarget) throw new Exception("Lost gathering");
                        Advance(60);
                        if(!town.DeliveredGrain || town.Sites.Count<2) throw new Exception("Garden while building");
                        follow=town.Steward;
                        PlayAs();
                        if(!Personal || !town.Planning || town.Controlled!=town.Steward || !Save()) throw new Exception("Guide steward");
                        RequestVillage();
                        Debug.Log("VALLEY village opening, manual planning, inspection, restore and garden passed");
                        return;
                    case 340:
                        BeginValley();
                        town.SetStock(Good.Stone,0);
                        PlaceMode(Kind.Windmill);
                        target=new Vector2Int(-5,0);
                        Shot("VillageCost");
                        return;
                    case 341:
                        Back();
                        if(tool!=Tool.Inspect || target.HasValue || town.Sites.Count!=1 || town.Available(Good.Stone)!=0)
                            throw new Exception("Preview committed a site or changed stock");
                        Debug.Log("VALLEY material preview cancellation passed");
                        return;
                    case 342:
                        OpenAtlas();
                        if(town.Destination!=-1 || town.Known(-17,5)) throw new Exception("Preview revealed ridge");
                        Shot("AdventureMap");
                        return;
                    case 343:
                        if(!town.SendHero(town.Workers.FindIndex(town.Eligible),0)) throw new Exception("Free scouting");
                        paused=true;
                        for(int turn=0;turn<4;turn++) TurnView(1);
                        Advance(60);
                        if(town.Known(-17,5)) throw new Exception("Paused exploration");
                        paused=false;
                        for(int i=0;i<500 && !town.FindInTransit;i++) Advance(.05f);
                        if(!town.FindInTransit || town.Available(Good.Stone)!=0) throw new Exception("Stone custody");
                        toast="";
                        Shot("SlateRidge");
                        return;
                    case 344:
                        Advance(30);
                        if(town.Available(Good.Stone)!=1 || town.Hero!=null) throw new Exception("Stone delivery");
                        Deselect();
                        follow=town.Player;
                        PlayAs();
                        if(!Personal) throw new Exception("Return from adventure");
                        Debug.Log("VALLEY hero-first opening, pause and delivery passed");
                        return;
                    case 345:
                        BeginValley();
                        if(!town.Place(Kind.Woodcutter,5,0)) throw new Exception("Road test workshop");
                        world.Size=zoom=5.5f;
                        world.Focus(2.5f,1);
                        RoadMode();
                        RoadPoint(new Vector2Int(0,1));
                        RoadPoint(new Vector2Int(5,0));
                        if(target!=new Vector2Int(5,1) || roadPlan.Issue!=null || roadPlan.Cells.Count!=6 ||
                           roadPlan.TripSeconds!=2.25f || town.Road(2,1)) throw new Exception("Workplace route preview");
                        Advance(.1f);
                        Shot("GateRoad");
                        return;
                    case 346:
                        Back();
                        if(roadPlan!=null || roadStart.HasValue || town.Road(2,1)) throw new Exception("Cancelled paving");
                        RoadMode();
                        RoadPoint(new Vector2Int(0,0));
                        RoadPoint(new Vector2Int(5,0));
                        var estimate=roadPlan.TripSeconds;
                        LayRoad();
                        if(roadPlan!=null || town.TravelTime(0,1,5,1)!=estimate || !Save()) throw new Exception("Paved trip");
                        Advance(.2f);
                        Shot("PavedTrip");
                        return;
                    case 347:
                        StartValley(saved);
                        RoadMode();
                        RoadPoint(new Vector2Int(5,1));
                        RoadPoint(new Vector2Int(0,1));
                        if(roadPlan.Issue==null || town.RoadEdges(2,1)!=3) throw new Exception("Restored paving overlap");
                        int revision=town.MapRevision;
                        LayRoad();
                        if(revision!=town.MapRevision) throw new Exception("Repeated paving");
                        Shot("RoadOverlap");
                        return;
                    case 348:
                        RoadMode();
                        RoadPoint(new Vector2Int(0,1));
                        RoadPoint(new Vector2Int(3,3));
                        if(roadPlan.Issue==null) throw new Exception("Partial overlap accepted");
                        alternateBend=true;
                        RefreshRoad();
                        if(roadPlan.Issue!=null || roadPlan.Cells[1]!=(0,2)) throw new Exception("Other elbow");
                        Shot("RoadBend");
                        return;
                    case 349:
                        LayRoad();
                        if(town.RoadEdges(0,1)!=5 || !town.Road(3,3)) throw new Exception("Missing junction");
                        Advance(3);
                        Shot("RoadJunction");
                        Debug.Log("VALLEY gate road, cancellation, restore, overlap and alternate bend passed");
                        return;
                    case 350:
                        StartValley();
                        TakeCharge(false);
                        reduced=false;
                        if(!town.Place(Kind.Woodcutter,-7,4) || !town.Place(Kind.Sawmill,-4,-1))
                            throw new Exception("Dry saw shed placement");
                        for(int i=0;i<1200 && !town.Workers.Exists(w=>w.Task==Work.Processing && w.Product==Good.Plank);i++)
                            Advance(.05f);
                        var lever=world.transform.Find("Sawmill/Treadle");
                        var blade=world.transform.Find("Sawmill/Blade");
                        if(!lever || !blade || world.transform.Find("Sawmill/Waterwheel")) throw new Exception("Dry saw drive");
                        var rest=lever.localRotation;
                        var stroke=blade.localPosition;
                        world.Refresh(.12f,true);
                        if(rest!=lever.localRotation || stroke!=blade.localPosition) throw new Exception("Moving reduced treadle");
                        world.Refresh(.12f);
                        if(rest==lever.localRotation || stroke==blade.localPosition) throw new Exception("Idle treadle");
                        FrameWorkshop(-4,-1.5f,3.25f);
                        toast="";
                        Shot("TreadleMill");
                        return;
                    case 351:
                        StartValley();
                        TakeCharge(false);
                        Deselect();
                        toast="";
                        // Staged cast view. Compare the same eight rigs and camera scale.
                        for(int i=0;i<8;i++)
                        {
                            var actor=town.Workers[i];
                            float along=(i-3.5f)*.281f;
                            actor.X=2+along;
                            actor.Z=3+along;
                            actor.OffsetX=actor.OffsetZ=0;
                            actor.Task=Work.Out;
                            actor.SetPreviousFoot(actor.X+.04f, actor.Z-.04f);
                        }
                        world.Refresh(0);
                        world.Focus(2.42f,2.58f);
                        world.Size=zoom=narrow ? 3.9f : .985f;
                        Shot("VillageCast");
                        return;
                    case 352:
                        StartValley();
                        town.SetStock(Good.Plank,9);
                        town.SetStock(Good.Stone,6);
                        town.Iron=1;
                        var packer=town.Workers[town.Controlled];
                        if(!town.Equip(Gear.Axe) || !town.Upgrade() || !town.Equip(Gear.Pickaxe) ||
                           !town.Equip(Gear.Hammer) || !packer.Add(Good.Log,7,true) || !packer.Add(Good.Grain,16,true) ||
                           !packer.Add(Good.Bread,3) || !packer.AddOre(8) || !packer.Add(Good.Stone,11) ||
                           !packer.Add(Good.Plank,4) || !packer.Add(Good.Flour,6) || !packer.Add(Good.Biscuit,2))
                            throw new Exception("Resident supplies");
                        QuickSelect(0);
                        if(packer.Gear!=Gear.Axe || !packer.IronTool) throw new Exception("Quick axe");
                        toast="";
                        Advance(.1f);
                        Shot("QuickSlots");
                        return;
                    case 353:
                        Open(Panel.Pack);
                        Shot("Backpack");
                        return;
                    case 354:
                        hallPage=narrow;
                        Shot("PackStores");
                        return;
                    case 355:
                        if(!town.MoveSlot(4,23,true) || !town.MoveSlot(1,5) || !town.SelectSlot(5) || !Save())
                            throw new Exception("Move split and save");
                        StartValley(saved);
                        var equipped=town.Workers[town.Controlled];
                        if(equipped.Selected!=5 || equipped.Equipped!=5 || equipped.Gear!=Gear.Pickaxe ||
                           !equipped.Slots[0].Iron || equipped.Slots[23].Fresh!=8 || equipped.Slots[4].Count!=8)
                            throw new Exception("Backpack checkpoint");
                        int oldSeeds=town.GrainSeeds;
                        if(!town.DepositAll() || equipped.Packed!=3 || town.GrainSeeds!=oldSeeds+16 || town.DepositAll())
                            throw new Exception("Bulk deposit and tool custody");
                        RequestVillage();
                        follow=town.Player;
                        PlayAs();
                        if(!Personal || town.Workers[town.Controlled]!=equipped || equipped.Gear!=Gear.Pickaxe || equipped.Selected!=5)
                            throw new Exception("Gear during handoff");
                        Debug.Log("VALLEY pack slots, upgraded tools, split, deposit, restore and role switch passed");
                        frame=409;
                        return;
                    case 410:
                        StartValley();
                        town.SetLesson(Lesson.Off);
                        var owner=town.Workers[0];
                        town.Iron=1;
                        town.SetStock(Good.Plank,6);
                        if(!town.Equip(Gear.Axe) || !town.Upgrade() || !town.Unequip() ||
                            !owner.Add(Good.Grain,4,true) || !owner.Add(Good.Plank) ||
                            !owner.Add(Good.Log,3) || !town.TransferChest(true,0,true) ||
                            !town.TransferChest(true,1,true) || !Save())
                            throw new Exception("Storing private items");
                        StartValley(saved);
                        if(!town.Workers[0].Chest[0].Iron || town.Workers[0].Chest[1].Fresh!=4)
                            throw new Exception("Chest checkpoint");
                        toast="";
                        world.Focus(0,.35f);
                        world.Size=zoom=narrow ? 3.8f : 2.45f;
                        if(world.transform.Find("Hall/Personal chest")) throw new Exception("Outdoor hall chest");
                        Shot("ChestGate");
                        return;
                    case 411: case 412: case 413:
                        world.Turn(1);
                        if(world.transform.Find("Hall/Personal chest") || !town.CanOpenChest(null))
                            throw new Exception("Hall entrance at bearing "+(frame-410));
                        Shot("ChestGate"+(frame-410));
                        return;
                    case 414:
                        world.Turn(1);
                        Pick(world.View.WorldToScreenPoint(world.Ground(0,0)+new Vector3(-1.02f,.25f,-.96f)));
                        if(panel==Panel.Chest) throw new Exception("Invisible chest target");
                        StartValley(saved);
                        Open(Panel.Pack);
                        Open(Panel.Chest);
                        if(!town.CanOpenChest(null)) throw new Exception("Private storage at entrance");
                        storing=false;
                        chestIndex=1;
                        Shot("PersonalChest");
                        return;
                    case 415:
                        Back();
                        Open(Panel.Forge);
                        Shot("Recipes");
                        return;
                    case 416:
                        ChooseRecipe(Gear.Pickaxe);
                        Shot("PickaxeRecipe");
                        return;
                    case 417:
                        var price=town.Quote(Gear.Pickaxe);
                        if(price.PackPlanks!=1 || price.HallStone!=1 || !town.Craft(price) ||
                           town.Workers[0].Gear!=Gear.Pickaxe || !town.Workers[0].Chest[0].Iron ||
                           !town.TransferChest(false,0,true) || !Save())
                            throw new Exception("Private storage and crafting");
                        StartValley(saved);
                        if(!town.Workers[0].Slots[1].Iron || town.Workers[0].Chest[1].Fresh!=4)
                            throw new Exception("Retrieved upgrade");
                        Debug.Log("VALLEY personal chest, entrance, recipe payment, recovery passed");
                        frame=355;
                        return;
                    case 356:
                        ClearScene();
                        mapPage=1;
                        Open(Panel.Maps);
                        Shot("MoreValleys");
                        return;
                    case 357:
                        chosenValley=Valley.Inlet;
                        Open(Panel.Setup);
                        Back();
                        if(panel!=Panel.Maps || mapPage!=1) throw new Exception("Lost map page");
                        return;
                    case 359:
                        mapPage=0;
                        ClearScene();
                        Open(Panel.Maps);
                        Shot("ChooseValley");
                        return;
                    case 358: case 360: case 361: case 362:
                        chosenValley=frame==358 ? Valley.Inlet : (Valley)(frame-360);
                        StartGuidedProof();
                        if(!Personal || town.Map!=chosenValley) throw new Exception("Resident map");
                        BeginValley();
                        if(Personal || town.Map!=chosenValley || !Save()) throw new Exception("Village map");
                        ClearScene();
                        EnterValley();
                        if(town.Map!=chosenValley || Personal) throw new Exception("Map restore");
                        world.Size=zoom=narrow ? 14 : 9;
                        for(int mapTurn=0;mapTurn<4;mapTurn++)
                        {
                            TurnView(1);
                            foreach(var xy in new[]{new Vector2(4.3f,1.1f),new Vector2(-4.3f,-5.2f),new Vector2(8,0)})
                            {
                                var pixel=world.View.WorldToScreenPoint(world.Ground(xy.x,xy.y));
                                if(Vector2.Distance(world.GroundAt(pixel),xy)>.01f) throw new Exception("Terrain projection "+chosenValley);
                            }
                        }
                        toast="";
                        Shot("Terrain"+chosenValley);
                        return;
                    case 363:
                        PlaceMode(Kind.Farm);
                        target=new Vector2Int(5,0);
                        if(town.CanPlace(Kind.Farm,5,0)) throw new Exception("Slope accepted");
                        Shot("SlopePreview");
                        return;
                    case 364:
                        RoadMode();
                        RoadPoint(new Vector2Int(6,1));
                        RoadPoint(new Vector2Int(1,1));
                        if(roadPlan.Issue!=null || roadPlan.TripSeconds<=2.25f) throw new Exception("Climb omitted");
                        Shot("UphillRoad");
                        Debug.Log("VALLEY terrain, restore, projection and climbing passed");
                        return;
                    case 365:
                        StartValley();
                        if(!town.FishFromShore()) throw new Exception("Fishing order");
                        Advance(5);
                        var fisher=town.Workers[town.Controlled];
                        if(fisher.Task!=Work.Fishing || fisher.X!=fisher.PickupX || !Save()) throw new Exception("Shore save");
                        world.Size=zoom=narrow ? 3.8f : 2;
                        world.Focus(fisher.X+.4f,fisher.Z);
                        toast="";
                        Shot("Fishing");
                        return;
                    case 366:
                        StartValley(saved);
                        Advance(17);
                        if(town.Fish!=1 || !Personal) throw new Exception("Lost catch");
                        TakeCharge(false);
                        SeedStudy(Study.Practice);
                        if(!town.Place(Kind.Fishery,5,4)) throw new Exception("Fisher hut placement");
                        for(int i=0;i<800 && town.Fish<2;i++) Advance(.05f);
                        if(town.Fish<2 || !world.transform.Find("Fishery/Structure")) throw new Exception("Missing fisherman");
                        FrameWorkshop(5,3.5f,3.25f);
                        toast="";
                        Shot("Fisherman");
                        return;
                    case 367:
                        StartValley(null,Valley.Crown);
                        if(town.MoveTo(-116,83)!="") throw new Exception("Far journey");
                        town.Tick(150);
                        if(!town.Known(-116,83) || !town.BuildRoad(-116,83,-115,83)) throw new Exception("Distant paving");
                        world.Focus(-116,83);
                        world.Refresh(0);
                        if(!Save()) throw new Exception("Distant save");
                        StartValley(saved);
                        world.Refresh(0);
                        var centre=world.GroundAt(new Vector2(Screen.width,Screen.height)*.5f);
                        if(!town.Road(-116,83) || Vector2.Distance(centre,new Vector2(-116,83))>.01f)
                            throw new Exception("Distant centre "+centre);
                        world.VerifyDiscovery();
                        Debug.Log("VALLEY distant restore, fishing and hut passed");
                        toast="";
                        Shot("DistantRidge");
                        return;
                    case 368:
                        StartValley(mode:Difficulty.Normal);
                        if(world.transform.Find("Hall/Personal chest")) throw new Exception("Outdoor camp chest");
                        town.FoundHall();
                        Advance(9);
                        // Isolate bridge work with a spare plank after founding.
                        town.SetStock(Good.Plank,town.Available(Good.Plank)+1);
                        TakeCharge(false);
                        toast="";
                        if(town.Inside(8,0) || world.transform.Find("Bridge")) throw new Exception("Unexpected bridge");
                        Open(Panel.Construct);
                        buildOffset=BuildLimit;
                        Shot("BridgeMenu");
                        return;
                    case 369:
                        var catalog=new Rect(0,0,narrow?320:602,BuildHeight);
                        var crossingCard=BuildCard(Array.IndexOf(Projects,(Kind?)null),catalog.width).center;
                        int planksBefore=town.Available(Good.Plank);
                        foreach(var gesture in new[]{EventType.MouseDown,EventType.MouseUp})
                            BuildInput(catalog,new Event {type=gesture,mousePosition=crossingCard});
                        if(tool!=Tool.Bridge || town.Available(Good.Plank)!=planksBefore) throw new Exception("Bridge preview");
                        Debug.Log("VALLEY uniform Build cards, drag, scroll, reopen and previews passed");
                        Shot("BridgePlan");
                        return;
                    case 370:
                        ConfirmTool();
                        if(town.BridgeBuilder==null) throw new Exception("Bridge not ordered");
                        for(int i=0;i<300 && town.BridgeBuilder.Timer>41;i++) Advance(.05f);
                        if(town.Inside(8,0) || town.BridgeBuilder.Timer>41 || !Save()) throw new Exception("Unattended bridge");
                        toast="";
                        Shot("BridgeWork");
                        return;
                    case 371:
                        StartValley(saved);
                        Advance(3);
                        if(!toast.StartsWith("Bridge ready")) throw new Exception("Missing bridge notice after restore");
                        if(!town.Inside(8,0) || !world.transform.Find("Bridge/Timber crossing"))
                            throw new Exception("Missing crossing after restore");
                        Shot("BridgeDone");
                        return;
                    case 372:
                        StartValley(null,Valley.Crown);
                        if(town.MoveTo(-12,-28)!="") throw new Exception("Beach walk");
                        Advance(28);
                        if(!town.Known(-12,-29) || !town.FishFromShore()) throw new Exception("Sea fishing");
                        Advance(2);
                        world.Focus(-12,-28);
                        zoom=world.Size=narrow ? 6.2f : 4.8f;
                        toast="";
                        Shot("Coast");
                        return;
                    case 373:
                        chosenValley=Valley.Meadow;
                        difficulty=Difficulty.Normal;
                        autoBuild=false;
                        BeginValley();
                        Advance(40);
                        if(town.HallReady || !town.Sites[0].Suspended || town.Bridges.Count!=0 || !Save())
                            throw new Exception("Manual settlement must wait");
                        if(!town.SetPlanning(true) || !town.Sites[0].Suspended)
                            throw new Exception("Resuming should leave time for manual founding");
                        toast="";
                        Shot("NormalCamp");
                        return;
                    case 374:
                        StartValley(saved);
                        if(town.Mode!=Difficulty.Normal || !town.FoundHall()) throw new Exception("Camp restore");
                        Advance(3);
                        if(town.Sites[0].Stage!=2 || !Save()) throw new Exception("Hall frame");
                        toast="";
                        Shot("RaisingHall");
                        return;
                    case 375:
                        StartValley(saved);
                        Advance(5);
                        if(!toast.StartsWith("Hall ready")) throw new Exception("Missing hall notice after restore");
                        if(!town.HallReady || town.Bridges.Count!=0 || town.Available(Good.Plank)!=2)
                            throw new Exception("Founding recovery");
                        difficulty=Difficulty.Hard;
                        StartGuidedProof();
                        if(town.PackedSupper || town.HallReady || !town.FishFromShore()) throw new Exception("Hard start");
                        for(int i=0;i<110;i++) AdvanceFrame(.06f);
                        if(Vector2.Distance(world.Centre,world.Feet(town.Workers[town.Controlled]))>1.5f)
                            throw new Exception("Camera left the fisherman");
                        paused=true;
                        speed=3;
                        for(int turn=0;turn<4;turn++)
                        {
                            Magnify(.2f);
                            if(!Personal || !town.Planning || town.Workers[0].Task!=Work.Fishing) throw new Exception("Fishing pullback");
                            TurnView(1);
                            Magnify(zoom/PersonalZoom);
                            if(!Personal || !paused || speed!=3) throw new Exception("Zoom changed clock or focus");
                        }
                        paused=false;
                        speed=1;
                        if(!town.Sites[0].Suspended || town.Available(Good.Plank)!=3 || System.Math.Abs(town.DayTick+town.Fraction-110)>.001f)
                            throw new Exception("Opening cast should precede founding at the slower pace");
                        toast="";
                        Shot("HardFishing");
                        return;
                    case 376:
                        AdvanceFrame(36);
                        if(town.Sites[0].Suspended || town.HallReady) throw new Exception("Delayed hall order");
                        AdvanceFrame(48);
                        if(!town.HallReady || town.Sites.Count<2 || town.Fish!=1 || !Personal || !Save() || saved.Town.Mode!=Difficulty.Hard)
                            throw new Exception("Hard steward opening");
                        difficulty=Difficulty.Easy;
                        BeginValley();
                        if(!town.HallReady || town.Bridges.Count!=1 || !town.PackedSupper || !Save())
                            throw new Exception("Easy settlement");
                        toast="";
                        Shot("EasyStart");
                        Debug.Log("VALLEY starting difficulty, fishing camera and founding passed");
                        return;
                    case 377:
                        ClearScene();
                        difficulty=Difficulty.Normal;
                        Open(Panel.Setup);
                        Shot("FreeChoice");
                        return;
                    case 378:
                        StartGuidedProof();
                        if(town.Tutorial!=Lesson.Off || town.HallReady) throw new Exception("Free play default");
                        toast="";
                        Shot("FreeResident");
                        return;
                    case 379:
                        if(!town.FishFromShore()) throw new Exception("Day one free fishing");
                        Advance(1);
                        site=0;
                        Open(Panel.Tutorials);
                        StartTutorial(Lesson.Resident);
                        if(site>=0 || follow>=0 || panel!=Panel.Map) throw new Exception("Inspector hid lesson");
                        TurnLesson(1);
                        if(town.Workers[0].Task!=Work.Fishing || !town.Sites[0].Suspended || !Save())
                            throw new Exception("Fishing should start before delegated founding");
                        StartValley(saved);
                        if(town.LessonPage!=1 || town.Tutorial!=Lesson.Resident) throw new Exception("Tutorial page restore");
                        toast="";
                        Shot("ResidentLesson");
                        return;
                    case 380:
                        StartTutorial(Lesson.Off);
                        if(town.Workers[0].Task!=Work.Fishing || !Save()) throw new Exception("Dismissal interrupted cast");
                        StartValley(saved);
                        Advance(21);
                        if(town.Tutorial!=Lesson.Off || town.Fish!=1 || town.MoveTo(-7,1)!="") throw new Exception("Free exploration");
                        Advance(7);
                        Open(Panel.Tutorials);
                        Shot("Tutorials");
                        return;
                    case 381:
                        autoBuild=false;
                        BeginValley();
                        StartTutorial(Lesson.Village);
                        if(town.Tutorial!=Lesson.Village || !town.Sites[0].Suspended) throw new Exception("Village tutorial start");
                        Shot("VillageLesson");
                        return;
                    case 382:
                        TurnLesson(1);
                        TurnLesson(-1);
                        if(town.LessonPage!=0) throw new Exception("Previous page");
                        for(int i=0;i<Town.RolePages;i++) TurnLesson(1);
                        Advance(40);
                        if(town.Tutorial!=Lesson.Off || town.HallReady || !town.Sites[0].Suspended ||
                            town.Available(Good.Plank)!=3) throw new Exception("Lesson ordered work");
                        StartGuidedProof();
                        StartTutorial(Lesson.Resident);
                        if(town.Tutorial!=Lesson.Resident) throw new Exception("Resident opt-in");
                        Shot("ResidentWalk");
                        return;
                    case 383:
                        Debug.Log("VALLEY role tutorials, free exploration, fishing, skip and restore passed");
                        frame=389;
                        return;
                    case 390:
                        difficulty=Difficulty.Normal;
                        autoBuild=false;
                        BeginValley();
                        if(!town.FoundHall() || !town.SetCrew(0,3)) throw new Exception("Crew order");
                        Advance(.25f);
                        FrameWorkshop(0,1.8f,1.95f);
                        if(!town.Workers.Exists(w=>w.HammerPickup>0)) throw new Exception("Pickup");
                        toast="";
                        Shot("ToolPickup");
                        return;
                    case 391:
                        Advance(1.35f);
                        if(town.FreeHammers!=0 || town.Crew(0)!=3 || !Save()) throw new Exception("Hall crew");
                        StartValley(saved);
                        if(town.Sites[0].CrewLimit!=3 || town.FreeHammers!=0) throw new Exception("Restore loans");
                        paused=true;
                        float heldFrame=town.Sites[0].Progress;
                        Advance(3);
                        if(town.Sites[0].Progress!=heldFrame || town.FreeHammers!=0) throw new Exception("Paused crew");
                        paused=false;
                        FrameWorkshop(0,1,1.8f);
                        toast="";
                        Shot("HammerLift");
                        return;
                    case 392:
                        Advance(.3f);
                        Shot("HammerStrike");
                        return;
                    case 393:
                        Advance(4);
                        town.SetStock(Good.Plank,town.Available(Good.Plank)+1);
                        SeedStudy(Study.Sawing);
                        if(!town.HallReady || town.FreeHammers!=2 || !town.Place(Kind.Warehouse,-5,0))
                            throw new Exception("Return loans and order warehouse");
                        Advance(18);
                        if(town.PublicSlots!=288) throw new Exception("Warehouse capacity");
                        FrameWorkshop(-5,0,2.4f);
                        toast="";
                        Shot("Warehouse");
                        return;
                    case 394:
                        StartValley();
                        EnterRoom(town.Sites[0]);
                        if(panel!=Panel.Room || !visit.House.HasStore) throw new Exception("Hall starter stores");
                        Shot("VillageChest");
                        return;
                    case 395:
                        RoomTap(world.ChestLidPixel(RoomVisit.StoreCell));
                        if(selectedFurniture!=RoomVisit.StoreCell) throw new Exception("Blue chest lid");
                        UseFurniture();
                        if(panel!=Panel.Chest || !visit.Shared) throw new Exception("Village exchange");
                        if(visit.ChestSlots[0].Good!=Good.Plank || !town.TransferChest(false,0,false,visit) ||
                            !town.TransferChest(true,0,true,visit) || visit.ChestSlots[0].Count!=3)
                            throw new Exception("Public chest slot exchange");
                        Shot("VillageStores");
                        return;
                    case 396:
                        Back();
                        RoomTap(world.ChestLidPixel(28));
                        if(selectedFurniture!=28 || !visit.Toggle(28) || town.PublicSlots!=120) throw new Exception("Mark private");
                        Advance(.05f);
                        Shot("PrivateAccess");
                        return;
                    case 397:
                        if(!visit.Toggle(28) || town.PublicSlots!=144) throw new Exception("Restore public");
                        selectedFurniture=-1;
                        placing=Furnishing.Store;
                        RoomTap(world.RoomPixel(40));
                        ConfirmPiece();
                        if(visit.Count!=7 || town.PublicSlots!=168) throw new Exception("Build a public chest");
                        Back();
                        StartValley();
                        TakeCharge(false);
                        if(!town.Place(Kind.Cottage,-5,0)) throw new Exception("Room site");
                        Advance(30);
                        if(!town.Sites[1].Complete || !town.TakeControl(0)) throw new Exception("Room construction");
                        FrameWorkshop(-5,0,3.25f);
                        Pick(world.View.WorldToScreenPoint(world.Ground(-5,0)+world.View.transform.up*1.15f));
                        if(site!=1 || panel!=Panel.Map) throw new Exception("Cottage selection");
                        town.MoveTo(-5,1);
                        Advance(15);
                        EnterRoom(town.Sites[1]);
                        if(panel!=Panel.Room || world.View.enabled) throw new Exception("Room entry");
                        if(visit.Count!=3) throw new Exception("Cottage furnishings");
                        Shot("CottageFurnished");
                        frame=419;
                        return;
                    case 420:
                        for(int cell=0;cell<RoomVisit.Cells;cell++) visit.Remove(cell);
                        if(!visit.Place(40,Furnishing.Chest) || !visit.Place(32,Furnishing.Chest))
                            throw new Exception("Adjacent chest layout");
                        bool overlappingPick=false;
                        for(int turn=0;turn<4;turn++)
                        {
                            var lid=world.ChestLidPixel(40);
                            if(visit.Anchor(world.FloorCell(lid))==32) overlappingPick=true;
                            RoomTap(lid);
                            if(selectedFurniture!=40) throw new Exception("Adjacent lid selected the wrong chest");
                            world.TurnRoom(1);
                        }
                        visit.Remove(selectedFurniture);
                        if(!overlappingPick || visit.Anchor(32)!=32 || !visit.Open(40))
                            throw new Exception("Adjacent chest removal");
                        visit.Remove(32);
                        selectedFurniture=-1;
                        RoomTap(world.RoomPixel(67));
                        Advance(.4f);
                        Advance(.05f);
                        placing=Furnishing.Bed;
                        RoomTap(Vector2.zero);
                        RoomTap(world.RoomPixel(RoomVisit.Door));
                        if(placing!=Furnishing.Bed || !visit.Open(RoomVisit.Door) || visit.Feet!=67 || canPlacePiece) throw new Exception("Room bounds");
                        Advance(.05f);
                        RoomTap(world.RoomPixel(18));
                        if(!canPlacePiece || visit.Count!=0) throw new Exception("Preview changed floor");
                        Advance(.05f);
                        Shot("CottageGrid");
                        return;
                    case 421:
                        ConfirmPiece();
                        placing=Furnishing.Bed;
                        RoomTap(world.RoomPixel(6));
                        ConfirmPiece();
                        placing=Furnishing.Chest;
                        RoomTap(world.RoomPixel(79));
                        ConfirmPiece();
                        placing=Furnishing.Chest;
                        RoomTap(world.RoomPixel(72));
                        ConfirmPiece();
                        if(visit.Count!=4) throw new Exception("Multiple chests");
                        int enteredAt=town.DayTick;
                        RoomTap(world.RoomPixel(0));
                        for(int tick=0;tick<32;tick++) Advance(.1f);
                        if(placing!=Furnishing.None || visit.House.Floor[18]!=Furnishing.Bed || visit.Feet!=0 || !world.AtRoomCell(0) ||
                           enteredAt==town.DayTick || !town.AtDoor(visit.House) || !Save())
                            throw new Exception("Room furnishing, clock and walking");
                        Shot("CottageFloor");
                        return;
                    case 422: case 423: case 424: case 425:
                        world.TurnRoom(1);
                        for(int tile=0;tile<RoomVisit.Cells;tile++)
                            if(world.FloorCell(world.RoomPixel(tile))!=tile) throw new Exception("Room projection");
                        RoomTap(world.ChestLidPixel(79));
                        if(selectedFurniture!=79) throw new Exception("Chest lid picking");
                        selectedFurniture=-1;
                        Shot("CottageTurn"+(frame-421));
                        return;
                    case 426:
                        StartValley(saved);
                        EnterRoom(town.Sites[1]);
                        if(panel!=Panel.Room || visit.House.Floor[18]!=Furnishing.Bed || visit.House.Floor[79]!=Furnishing.Chest)
                            throw new Exception("Room restore");
                        RoomTap(world.RoomPixel(37));
                        UseFurniture();
                        Back();
                        if(confirmSleep || town.Day!=1 || panel!=Panel.Room) throw new Exception("Cancel sleep");
                        UseFurniture();
                        Shot("SleepPrompt");
                        frame=439;
                        return;
                    case 440:
                        WakeAtDawn();
                        if(town.Day!=2 || town.DayTick!=0 || !town.AtDoor(visit.House)) throw new Exception("Sleep to dawn");
                        RoomTap(world.RoomPixel(80));
                        UseFurniture();
                        var visitor=town.Workers[town.Controlled];
                        if(panel!=Panel.Chest || !visitor.Add(Good.Log) ||
                            !town.TransferChest(true,0,true,visit) || visit.ChestSlots[0].Good!=Good.Log) throw new Exception("Bedside chest");
                        Shot("RoomChest");
                        return;
                    case 441:
                        Back();
                        if(panel!=Panel.Room || !town.TransferChest(false,0,true,visit)) throw new Exception("Return from chest");
                        visit.Remove(37);
                        var outsideRotation=world.View.transform.rotation;
                        world.TurnRoom(1);
                        RoomTap(world.RoomPixel(RoomVisit.Door));
                        if(world.View.transform.rotation!=outsideRotation) throw new Exception("Exterior bearing changed");
                        if(panel!=Panel.Map || !world.View.enabled || !town.AtDoor(town.Sites[1]) || town.Sites[1].Floor[18]!=Furnishing.None)
                            throw new Exception("Room exit");
                        Debug.Log("VALLEY cottage visit passed");
                        frame=426;
                        break;
                    case 427:
                        StartValley();
                        TakeCharge(false);
                        if(!town.Place(Kind.Woodcutter,-7,4)) throw new Exception("Lodge placement");
                        for(int tick=0;tick<2000 && town.Carried(Good.Log)==0;tick++) town.Tick(.05f);
                        world.Refresh(0);
                        if(town.Carried(Good.Log)!=1 || !Save() || saved==null) throw new Exception("Save incoming log");
                        CheckRack(0,"RackEmpty");
                        return;
                    case 428:
                        StartValley(saved);
                        for(int tick=0;tick<600 && town.Sites[1].Logs==0;tick++) town.Tick(.05f);
                        world.Refresh(.15f);
                        CheckRack(1,"RackLanding");
                        return;
                    case 429:
                        world.Refresh(.5f);
                        CheckRack(1,"RackOne");
                        return;
                    case 430:
                        for(int tick=0;tick<1800 && town.Sites[1].Logs<2;tick++) town.Tick(.05f);
                        world.Refresh(.5f);
                        CheckRack(2,"RackTwo");
                        return;
                    case 431:
                        for(int tick=0;tick<24000 && town.Sites[1].Logs<Site.LogCapacity;tick++) town.Tick(.05f);
                        world.Refresh(0,true);
                        if(!Save() || saved==null) throw new Exception("Full rack save");
                        StartValley(saved);
                        CheckRack(Site.LogCapacity,"RackFull");
                        return;
                    case 432:
                        if(!town.Place(Kind.Sawmill,-4,-1)) throw new Exception("Rack mill placement");
                        for(int tick=0;tick<2000 && town.Sites[1].Logs==Site.LogCapacity;tick++) town.Tick(.05f);
                        world.Refresh(0);
                        if(!town.Workers.Exists(w=>w.Task==Work.HaulLog && w.Cargo==Good.Log) || !Save() || saved==null)
                            throw new Exception("Sawmill pickup");
                        CheckRack(Site.LogCapacity-1,"RackPickup");
                        Debug.Log("VALLEY timber rack passed");
                        return;
                    case 433:
                        SelectSite(1,true);
                        Shot("VillageRack");
                        return;
                    case 434:
                        Deselect();
                        SelectWorker(0);
                        PlayAs();
                        town.Hold();
                        Advance(14);
                        FrameRack(town.Sites[1]);
                        Pick(world.View.WorldToScreenPoint(world.Ground(-7,4)+world.View.transform.up*1.15f));
                        if(site!=1 || !Personal) throw new Exception("Resident rack picking");
                        town.MoveTo(-7,5);
                        Advance(20);
                        if(!town.AtGate(town.Sites[1]) || !town.TakeLog(town.Sites[1])) throw new Exception("Resident rack pickup");
                        world.Refresh(0);
                        Shot("ResidentRack");
                        return;
                    case 435:
                        EnterRoom(town.Sites[1]);
                        if(panel!=Panel.Room || visit.House.Kind!=Kind.Woodcutter) throw new Exception("Shed visit");
                        placing=Furnishing.Chest;
                        RoomTap(world.RoomPixel(1));
                        ConfirmPiece();
                        Advance(.05f);
                        Shot("InsideWoodcutter");
                        return;
                    case 436:
                        Back();
                        SeedStudy(Study.Sawing);
                        if(!town.Place(Kind.Warehouse,5,0)) throw new Exception("Room warehouse site");
                        Advance(40);
                        foreach(var door in new[]{town.Sites[0],town.Sites[2],town.Sites[3]})
                        {
                            FrameWorkshop(door.X,door.Z,3.25f);
                            Pick(world.View.WorldToScreenPoint(world.Ground(door.X,door.Z)+world.View.transform.up*1.15f));
                            if(site!=town.Sites.IndexOf(door)) throw new Exception("Pick "+door.Kind);
                            town.MoveTo(door.X,door.Z+1);
                            Advance(25);
                            EnterRoom(door);
                            if(panel!=Panel.Room || !visit.Place(3,Furnishing.Chest) || visit.Place(0,Furnishing.Bed))
                                throw new Exception("Visit "+door.Kind);
                            if(door.Kind==Kind.Hall || door.Kind==Kind.Warehouse)
                            {
                                RoomTap(world.ChestLidPixel(RoomVisit.StoreCell));
                                if(selectedFurniture!=RoomVisit.StoreCell) throw new Exception("Store selection");
                                UseFurniture();
                                if(panel!=Panel.Chest || !visit.Shared) throw new Exception("Store access");
                                Back();
                            }
                            Back();
                        }
                        Debug.Log("VALLEY five buildings, private chest, sleep and exit passed");
                        break;
                    case 437:
                        chosenValley=Valley.Meadow;
                        difficulty=Difficulty.Easy;
                        StartGuidedProof();
                        ReadRumour();
                        if(town.Known(CurrentClue.X,CurrentClue.Z)) throw new Exception("Early reveal");
                        Shot("Rumour");
                        return;
                    case 438:
                        ScoutSecret(Secret.Rune);
                        if(town.Independent || !town.Planning) throw new Exception("Rumour should override gardening only");
                        return;
                    case 439:
                        ReadRumour(rumour);
                        Shot("RuneChoice");
                        frame=449;
                        return;
                    case 450:
                        int seen=town.DiscoveryRevision;
                        FinishFind(Secret.Rune,RuneGift.Sight);
                        if(town.DiscoveryRevision==seen || saved?.Town.Rune!=RuneGift.Sight)
                            throw new Exception("Rune discovery");
                        StartValley(saved);
                        ScoutSecret(Secret.Chest);
                        return;
                    case 451:
                        ReadRumour(rumour);
                        var prize=CurrentClue;
                        int inPack=town.Workers[town.Controlled].Count(prize.Loot);
                        FinishFind(Secret.Chest);
                        if(town.Workers[town.Controlled].Count(prize.Loot)!=inPack+prize.Amount || !saved.Town.TreasureTaken)
                            throw new Exception("Outdoor chest");
                        Pick(world.SecretPixel(prize));
                        if(panel!=Panel.Rumour || !town.ClaimedSecret(CurrentClue.Kind)) throw new Exception("Revisit coffer");
                        Back();
                        Shot("EmptyCoffer");
                        return;
                    case 452:
                        ScoutSecret(Secret.Cabin);
                        frame=457;
                        return;
                    case 458:
                        OpenRoom(town.EnterRuin());
                        if(visit?.Ruin!=town || town.CabinSearched) throw new Exception("Cabin entry");
                        frame=452;
                        Shot("LostCabin");
                        return;
                    case 453:
                        FinishFind(Secret.Cabin);
                        Advance(.05f);
                        Shot("CabinFind");
                        return;
                    case 454:
                        Back();
                        StartValley(saved);
                        if(!town.CabinSearched || !town.TreasureTaken || town.Rune!=RuneGift.Sight ||
                            !town.AtSecret(Secret.Cabin) || town.SearchSecret(Secret.Cabin,town.EnterRuin()))
                            throw new Exception("Discovery restore");
                        Debug.Log("VALLEY three discoveries, four bearings and single rewards passed");
                        OpenRoom(town.EnterRuin());
                        RecoverLantern();
                        if(town.LanternCount()!=1) throw new Exception("Cabin lantern");
                        Shot("LanternFound");
                        frame=458;
                        return;
                    case 459:
                        Back();
                        var finder=town.Workers[town.Controlled];
                        if(!town.SelectSlot(finder.Selected) || town.ScoutRange(finder)!=10 || !Save())
                            throw new Exception("Equip lantern");
                        StartValley(saved);
                        var scout=town.Workers[town.Controlled];
                        if(town.ScoutRange(scout)!=10 || town.TakeLantern(town.EnterRuin()))
                            throw new Exception("Lantern recovery");
                        Open(Panel.Pack);
                        Shot("LanternPack");
                        frame=454;
                        Debug.Log("VALLEY lantern equip and recovery passed");
                        return;
                    case 455: case 456:
                        StartValley(null,frame==455 ? Valley.Pine : Valley.Crown);
                        ScoutSecret(Secret.Cabin);
                        return;
                    case 457:
                        StartValley();
                        town.SetPlanning(false);
                        Village();
                        ShowPost();
                        VisitPost();
                        Advance(28);
                        if(!town.AtPost) throw new Exception("Post walk");
                        FrameWorkshop(town.PostX,Town.PostZ+.12f,2.7f);
                        for(int turnPost=0;turnPost<4;turnPost++)
                        {
                            world.Turn(1);
                            Pick(world.PostPixel);
                            if(panel!=Panel.Post) throw new Exception("Post pick "+turnPost);
                            Back();
                        }
                        toast="";
                        Shot("TradingPost");
                        frame=459;
                        return;
                    case 460:
                        ShowPost();
                        town.SetStock(Good.Log,3);
                        town.SetStock(Good.Stone,0);
                        Exchange(Good.Log,false);
                        Exchange(Good.Log,false);
                        Exchange(Good.Log,false);
                        Exchange(Good.Stone,true);
                        if(Purse!="1 coin" || town.Available(Good.Stone)!=1) throw new Exception("Timber trade");
                        Shot("PostPrices");
                        return;
                    case 461:
                        MeetRuna();
                        if(!Personal || town.Adventurer<0 || town.Controlled!=town.Adventurer) throw new Exception("Runa");
                        StartValley(saved);
                        if(town.Coins!=1 || town.Adventurer<0 || town.Controlled!=town.Adventurer ||
                            !world.HeroPortrait || town.InviteHero() || town.MoveTo(0,1)!="") throw new Exception("Guest restore");
                        Advance(28);
                        if(!town.AtHall) throw new Exception("Guest walk");
                        toast="";
                        Shot("Runa");
                        return;
                    case 462:
                        Magnify(.01f);
                        if(!WalkingMode || !town.GuidingHero || zoom!=24) throw new Exception("Wide hero control");
                        RequestVillage();
                        if(Personal || town.GuidingHero) throw new Exception("Explicit hero handoff");
                        Debug.Log("VALLEY wide steering, tap, restore and explicit role switches passed");
                        OpenAtlas();
                        if(candidateFace!=Worker.HeroFace || town.Workers[town.Adventurer].Task!=Work.Standby || !Save())
                            throw new Exception("Guest release");
                        Shot("HeroOrders");
                        return;
                    case 463:
                        Debug.Log("VALLEY trading post, coins, hero and lodging passed");
                        follow=town.Adventurer;
                        PlayAs();
                        if(town.MoveTo(0,5)!="") throw new Exception("Hero walk");
                        Advance(6);
                        for(int settle=0;settle<8;settle++) Advance(.05f);
                        toast="";
                        break;
                    case 464: case 465: case 466: case 467:
                        world.Turn(1);
                        var heroFeet=world.Feet(town.Workers[town.Adventurer]);
                        var heroAxis=world.View.transform.forward;
                        world.Focus(heroFeet.x+heroAxis.x*.48f,heroFeet.y-heroAxis.z*.48f);
                        world.Size=zoom=narrow ? 1.48f : 1.03f;
                        Shot("RunaTurn"+(frame-464));
                        return;
                    case 468:
                        ReadBoard();
                        Back();
                        if(town.Contract!=ContractState.Open) throw new Exception("Reading signs a parcel");
                        VisitPost();
                        Advance(28);
                        if(!town.AtPost || !town.GuidingHero) throw new Exception("Hero at post");
                        ReadBoard();
                        Shot("MerchantNotice");
                        return;
                    case 469:
                        SignParcel();
                        if(town.Contract!=ContractState.Carrying || town.Coins!=1 || !Save())
                            throw new Exception("Signing");
                        RequestVillage();
                        if(!Save()) throw new Exception("Village parcel save");
                        StartValley(saved);
                        MeetRuna();
                        if(!town.GuidingHero || town.Contract!=ContractState.Carrying) throw new Exception("Lost parcel");
                        WalkParcel();
                        Advance(28);
                        if(!town.AtHall || town.Coins!=1 || town.HeroReputation!=0) throw new Exception("Premature delivery");
                        toast="";
                        Shot("HeroDelivery");
                        return;
                    case 470:
                        HandInParcel();
                        if(town.Coins!=3 || town.HeroReputation!=1 || town.Contract!=ContractState.Paid)
                            throw new Exception("Contract reward");
                        Shot("HeroStanding");
                        return;
                    case 471:
                        StartValley(saved);
                        if(town.Coins!=3 || town.HeroReputation!=1 || town.DeliverParcel() ||
                            town.Contract!=ContractState.Paid) throw new Exception("Repeat reward");
                        Debug.Log("VALLEY sealed contract, handoff and single payment passed");
                        break;
                    case 472: case 473:
                        VisitPost();
                        Advance(28);
                        // Include supper and overnight work in the checkpoint.
                        Advance((Town.DaySeconds-town.DayTick/20f+.05f)/speed);
                        ReadBoard();
                        SignParcel();
                        WalkParcel();
                        Advance(28);
                        HandInParcel();
                        if(town.HeroReputation!=frame-470) throw new Exception("Earn trusted standing");
                        break;
                    case 474:
                        VisitPost();
                        Advance(28);
                        ReadTrail();
                        Back();
                        if(town.Survey!=SurveyState.Unheard || !town.AtPost) throw new Exception("Defer search");
                        ReadTrail();
                        toast="";
                        Shot("SurveyOffer");
                        return;
                    case 475:
                        AcceptTrail();
                        Back();
                        RequestVillage();
                        if(!Save()) throw new Exception("Search checkpoint");
                        StartValley(saved);
                        MeetRuna();
                        if(town.Survey!=SurveyState.Searching) throw new Exception("Search restore");
                        return;
                    case 476:
                        if(!OverInterface(new Vector2(Screen.width-128*scale,214*scale)))
                            throw new Exception("Trail shortcut must block terrain taps");
                        ReadTrail();
                        FollowSurveyor();
                        Advance(45);
                        if(!town.AtSecret(Secret.Cabin) || town.Survey!=SurveyState.Searching)
                            throw new Exception("Resume search");
                        OpenRoom(town.EnterRuin());
                        if(!world.SurveyorVisible) throw new Exception("Missing visitor");
                        Shot("SurveyShelter");
                        return;
                    case 477:
                        if(!OverInterface(new Vector2(Screen.width/2f,136*scale)))
                            throw new Exception("Cabin action must block floor taps");
                        HelpSurveyor();
                        world.RoomFrame(visit,-1,false,.05f,reduced);
                        if(world.SurveyorVisible) throw new Exception("Surveyor stayed behind");
                        if(town.Survey!=SurveyState.Charted || town.CabinSearched || town.Coins!=7)
                            throw new Exception("Rescue without touching chest");
                        Shot("SurveyRescue");
                        return;
                    case 478:
                        Back();
                        StartValley(saved);
                        var shelter=town.SecretAt(Secret.Cabin);
                        if(town.Survey!=SurveyState.Charted || town.HelpSurveyor(town.EnterRuin()) ||
                            !town.Known(shelter.X+Math.Sign(shelter.X)*18,shelter.Z))
                            throw new Exception("Chart recovery");
                        ReadTrail();
                        Shot("SurveyChart");
                        return;
                    case 479:
                        Debug.Log("VALLEY Trusted courier search and chart recovery passed");
                        Back();
                        ScoutSecret(Secret.Ruins);
                        return;
                    case 480:
                        town.Tick(.05f,0,1);
                        if(!town.AtSecret(Secret.Ruins)) throw new Exception("Free steering at arch");
                        ReadRumour(3);
                        investigating=true;
                        Back();
                        if(town.Ruin!=RuinOutcome.Open || !Save()) throw new Exception("Leave ruins");
                        StartValley(saved);
                        ReadRumour(3);
                        if(investigating || !town.AtSecret(Secret.Ruins)) throw new Exception("Return to arch");
                        investigating=true;
                        Shot("RuinChoice");
                        return;
                    case 481:
                        ResolveRuins(true);
                        if(!town.HasCompass || town.ExploreRuins(false)) throw new Exception("Compass wager");
                        Shot("RuinCompass");
                        return;
                    case 482:
                        StartValley(saved);
                        if(!town.HasCompass || town.ScoutRange(town.Workers[town.Controlled])!=12 ||
                            town.ExploreRuins(true)) throw new Exception("Restored compass");
                        Open(Panel.Pack);
                        Shot("CompassPack");
                        return;
                    case 483:
                        Debug.Log("VALLEY four ruin bearings, choice and compass recovery passed");
                        return;
                    case 484:
                        difficulty=Difficulty.Easy;
                        autoBuild=false;
                        BeginValley();
                        OpenKnowledge();
                        Shot("LockedStudies");
                        return;
                    case 485:
                        if(town.StartStudy(Study.Practice) || !town.Place(Kind.School,-5,0) ||
                            town.StartStudy(Study.Practice)) throw new Exception("School required");
                        Map();
                        Advance(25);
                        if(!town.StartStudy(Study.Practice)) throw new Exception("Assign scholar");
                        Advance(.1f);
                        if(town.ScholarPresent || town.StudyTicks(Study.Practice)!=0)
                            throw new Exception("Study in transit");
                        for(int i=0;i<300 && !town.ScholarPresent;i++) Advance(.05f);
                        if(!town.ScholarPresent) throw new Exception("Scholar arrival");
                        Advance(.2f);
                        if(!world.transform.Find("School/Study lantern").gameObject.activeSelf)
                            throw new Exception("Unlit occupied school");
                        world.Turn(-1,true);
                        SelectSite(town.SchoolIndex,true);
                        FrameWorkshop(-5,0,3.3f);
                        toast="";
                        Shot("LearningHouse");
                        return;
                    case 486: case 487: case 488: case 489:
                        Deselect();
                        world.Turn(1);
                        FrameWorkshop(-5,0,2.7f);
                        Shot("SchoolTurn"+(frame-486));
                        return;
                    case 490:
                        Advance(27);
                        if(!town.Learned(Study.Practice) || !town.Unlocked(Kind.Fishery) || !town.StartStudy(Study.Milling))
                            throw new Exception("Workshop practice");
                        Advance(16);
                        if(!town.ScholarPresent || !Save() || saved==null || saved.Town.Scholar!=town.Scholar ||
                            saved.Town.StudyTicks(Study.Milling)!=town.StudyTicks(Study.Milling))
                            throw new Exception("Scholar checkpoint");
                        OpenKnowledge();
                        Shot("VillageKnowledge");
                        return;
                    case 491:
                        inspected=Study.Sawing;
                        if(!town.QueueStudy(inspected) || !Save() || saved.Town.QueuedStudy!=(int)inspected)
                            throw new Exception("Research queue checkpoint");
                        Shot("QueuedStudy");
                        return;
                    case 492:
                        town.QueuedStudy=-1;
                        inspected=Study.Milling;
                        Advance(40);
                        if(!town.Learned(Study.Milling) || town.Scholar!=-1 || !town.Unlocked(Kind.Fishery)
                            || town.Unlocked(Kind.Warehouse)) throw new Exception("Milling study");
                        if(world.transform.Find("School/Study lantern").gameObject.activeSelf)
                            throw new Exception("Lit empty school");
                        Shot("MillingLearned");
                        return;
                    case 493:
                        Open(Panel.Construct);
                        buildOffset=BuildLimit;
                        if(world.BuildChoice(Kind.Fishery)!=world.BuildPortrait(Kind.Fishery) ||
                            world.BuildChoice(Kind.Warehouse)==world.BuildPortrait(Kind.Warehouse))
                            throw new Exception("Only learned projects return to colour");
                        Shot("StudyUnlock");
                        return;
                    case 494:
                        if(!town.StartStudy(Study.Sawing)) throw new Exception("Research after milling");
                        if(!town.Place(Kind.Bakery,5,0)) throw new Exception("Bakery yard");
                        town.Sites[town.Sites.Count-1].Complete=true;
                        town.SetStock(Good.Flour,2);
                        Advance(43);
                        if(town.Today.Baked==0 || !Save() || saved.Town.Today.Baked!=town.Today.Baked)
                            throw new Exception("Bread balance checkpoint");
                        Open(Panel.Goods);
                        Shot("DailyGoods");
                        return;
                    case 495:
                        OpenBread();
                        Shot("BreadReport");
                        return;
                    case 496:
                        Back();
                        if(panel!=Panel.Goods) throw new Exception("Back to goods");
                        Debug.Log("VALLEY bread report and daily stock passed");
                        Map();
                        Advance(8);
                        if(!town.StartStudy(Study.Smoking) || !town.QueueStudy(Study.Nursery))
                            throw new Exception("Research the practical branches");
                        OpenKnowledge();
                        Shot("PracticalStudies");
                        return;
                    case 497:
                        Advance(90);
                        town.Fish=2;
                        town.SetStock(Good.Log,1);
                        if(!town.Learned(Study.Nursery) || !town.CanSmoke) throw new Exception("Missing practical skill");
                        Open(Panel.Daily);
                        Shot("MealsAfterStudy");
                        return;
                    case 498:
                        OpenKnowledge();
                        inspected=Study.Smoking;
                        OpenSmoking();
                        if(panel!=Panel.Smoking || town.Fish!=2 || town.Available(Good.Log)!=1)
                            throw new Exception("View recipe without spending");
                        Shot("SmokeFish");
                        return;
                    case 499:
                        Back();
                        if(panel!=Panel.Knowledge || inspected!=Study.Smoking) throw new Exception("Return from recipe");
                        Map();
                        if(!town.Place(Kind.Fishery,5,4)) throw new Exception("Fisher hut site");
                        town.Sites[town.Sites.Count-1].Complete=true;
                        SelectSite(town.Sites.Count-1,true);
                        OpenSmoking();
                        if(panel!=Panel.Smoking || !town.SmokeFish() || !Save() || saved.Town.SmokedFish!=3)
                            throw new Exception("Smoked supper restore");
                        Back();
                        if(panel!=Panel.Map || site<0) throw new Exception("Return to fisher hut");
                        BeginValley();
                        town.Trees.Clear();
                        SeedStudy(Study.Handcarts);
                        if(!town.Place(Kind.Woodcutter,-7,4) || !town.Place(Kind.Sawmill,-4,-1))
                            throw new Exception("Cart placement");
                        town.Sites[1].Complete=town.Sites[2].Complete=true;
                        town.Sites[1].Forester=false;
                        town.Sites[1].Stores[(int)Good.Log]=4;
                        for(int i=0;i<600 && !town.Workers.Exists(w=>w.CartLog);i++) town.Tick(.05f);
                        town.Tick(.8f);
                        if(!town.Workers.Exists(w=>w.CartLog) || !Save() || !saved.Town.Workers.Exists(w=>w.CartLog))
                            throw new Exception("Cart restore");
                        StartValley(saved);
                        Advance(.15f);
                        toast="";
                        return;
                    case 500: case 501: case 502: case 503:
                        if(frame>500) world.Turn(1,true);
                        var porter=town.Workers.Find(w=>w.CartLog);
                        world.Focus(porter.X,porter.Z);
                        world.Size=zoom=narrow ? 2.4f : 1.65f;
                        world.VerifyTimber(Good.Log,town.Workers.IndexOf(porter));
                        Shot("Handcart"+(frame-500));
                        return;
                    case 504:
                        Debug.Log("VALLEY practical studies, cooking and cart restore passed");
                        BeginValley();
                        town.Trees.Clear();
                        SeedStudy(Study.Metalworking);
                        OpenKnowledge();
                        inspected=Study.Metalworking;
                        Shot("MetalStudy");
                        return;
                    case 505:
                        Open(Panel.Construct);
                        buildOffset=Mathf.Min(BuildLimit,Array.IndexOf(Projects,(Kind?)Kind.Kiln)/BuildColumns*(CardHeight+CardGap));
                        Shot("MetalBuild");
                        return;
                    case 506:
                        Map();
                        Deselect();
                        town.SetStock(Good.Plank,4);
                        if(!town.Place(Kind.Kiln,-5,0) || !town.Place(Kind.Blacksmith,5,0))
                            throw new Exception("Workshop placement");
                        Advance(60);
                        town.SetStock(Good.Log,1);
                        town.Ore=4;
                        if(!town.OrderBatch(1)) throw new Exception("Kiln order");
                        FrameFiring(1);
                        Shot("CharcoalKiln");
                        return;
                    case 507:
                        Advance(22);
                        if(town.Charcoal!=2 || !town.OrderBatch(2)) throw new Exception("Blacksmith order");
                        FrameFiring(2);
                        if(!Save() || !saved.Town.Workers.Exists(w=>w.Metal==MetalLoad.Charge))
                            throw new Exception("Smelting checkpoint");
                        Shot("Blacksmith");
                        return;
                    case 508:
                        StartValley(saved);
                        Advance(22);
                        if(town.Charcoal!=1 || town.Iron!=1) throw new Exception("Iron delivery");
                        SelectSite(2,true);
                        toast="";
                        Shot("IronOrder");
                        return;
                    case 509:
                        if(!town.OrderBatch(2)) throw new Exception("Second smelt");
                        Advance(22);
                        if(town.Charcoal!=0 || town.Iron!=2 || town.Ore!=0) throw new Exception("Fuel economy");
                        Debug.Log("VALLEY paired metalworking and mid-smelt recovery passed");
                        BeginValley();
                        town.Trees.Clear();
                        foreach(var lesson in new[]{Study.Sawing,Study.Nursery,Study.Joinery,Study.Hospitality,Study.Handcarts})
                            SeedStudy(lesson);
                        OpenKnowledge();
                        inspected=Study.Joinery;
                        Shot("VillageTrades");
                        return;
                    case 510:
                        Open(Panel.Construct);
                        buildOffset=Mathf.Min(BuildLimit,Array.IndexOf(Projects,(Kind?)Kind.Carpenter)/BuildColumns*(CardHeight+CardGap));
                        Shot("TradeBuild");
                        return;
                    case 511:
                        Map();
                        town.SetStock(Good.Plank,8);
                        town.SetStock(Good.Stone,3);
                        if(!town.Place(Kind.Carpenter,-5,0) || !town.Place(Kind.Tavern,5,0) ||
                            !town.Place(Kind.HaulingPost,0,-5) || !town.Place(Kind.Forester,-5,5))
                            throw new Exception("Trade sites");
                        Advance(60);
                        SelectSite(1,true);
                        FrameWorkshop(-5,0,3.2f);
                        toast="";
                        Shot("Carpenter");
                        return;
                    case 512:
                        if(!town.OrderFurniture(1,2)) throw new Exception("Tavern furniture");
                        for(int i=0;i<600 && !town.Workers.Exists(w=>w.Task==Work.DeliverFurniture);i++) town.Tick(.05f);
                        Advance(.4f);
                        if(!Save() || !saved.Town.Workers.Exists(w=>w.Task==Work.DeliverFurniture))
                            throw new Exception("Furniture checkpoint");
                        StartValley(saved);
                        Advance(24);
                        town.SetStock(Good.Bread,town.SupperCost+1);
                        if(!town.Invite(2)) throw new Exception("Guests");
                        for(int i=0;i<600 && town.Sites[2].Gatherings==0;i++) town.Tick(.05f);
                        Advance(.2f);
                        if(town.Sites[2].Gatherings!=1 || town.Available(Good.Bread)!=town.SupperCost)
                            throw new Exception("Tavern reserve");
                        Deselect();
                        FrameWorkshop(5,0,2.7f);
                        toast="";
                        Shot("Tavern");
                        return;
                    case 513:
                        SelectSite(2,true);
                        FrameWorkshop(5,0,3.2f);
                        Shot("TavernGuests");
                        return;
                    case 514:
                        Advance(15);
                        town.Sites[3].SupplyHall=true;
                        SelectSite(3,true);
                        FrameWorkshop(0,-5,3.2f);
                        Shot("HaulingPost");
                        return;
                    case 515:
                        BeginValley();
                        town.Trees.Clear();
                        SeedStudy(Study.Sawing);
                        SeedStudy(Study.Nursery);
                        town.FirSeeds=6;
                        if(!town.Place(Kind.Forester,-5,0)) throw new Exception("Lodge");
                        Advance(30);
                        SelectSite(1,true);
                        plantBirch=true;
                        tool=Tool.Grove;
                        target=new Vector2Int(-5,-4);
                        world.GroveGuide(-5,-4,GroveAllowed());
                        world.Focus(-5,-2);
                        world.Size=zoom=narrow?8:6;
                        toast="";
                        Shot("GrovePlan");
                        return;
                    case 516:
                        ConfirmTool();
                        Advance(70);
                        if(!town.Trees.Exists(t=>t.Birch && t.Ripe) || !Save() || !saved.Town.Sites[1].GroveSet)
                            throw new Exception("Managed grove recovery");
                        SelectSite(1,true);
                        FrameWorkshop(-5,0,3.4f);
                        toast="";
                        Shot("Forester");
                        return;
                    case 517:
                        Deselect();
                        FrameWorkshop(-5,-3,4);
                        Shot("Birches");
                        return;
                    case 518:
                        Debug.Log("VALLEY trades, hosted meal and birch recovery passed");
                        if(playerError) throw new Exception("Unity reported an error during the player proof");
                        Debug.Log("VALLEY PASS "+age); Application.Quit(); return;
                }
                if(frame>=197 && frame<=236 && Environment.GetEnvironmentVariable("VALLEY_WALK_FRAMES")=="1")
                    Shot($"Walk{frame}");
                if(playing) Advance(.05f);
            }
            catch(Exception e) { Debug.LogException(e); Application.Quit(1); }
        }
#else
        void StartProofIfRequested() { proof=false; }
        void ProofStep() {}
#endif
    }

#if UNITY_STANDALONE_OSX && !VALLEY_PROFILE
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
                Discovery();
                VerifyDiscovery();
                for(int j=0;j<=n;j++)
                for(int i=0;i<=n;i++)
                {
                    int x=pos.Item1+i-n/2,z=pos.Item2+j-n/2,k=j*(n+1)+i;
                    if(!vertices[k].Equals(Ground(x,z)) || !habitats[k].Equals((Color32)Habitat(x,z)) ||
                       !channel[k].Equals(new Vector2(town.RiverX(z),town.HalfWidth(z))) ||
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
#endif
}
