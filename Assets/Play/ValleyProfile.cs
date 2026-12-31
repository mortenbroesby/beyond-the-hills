#if VALLEY_PROFILE && !UNITY_EDITOR
using System;
using System.Collections;
using Unity.Profiling;
using Unity.Profiling.Memory;
using UnityEngine;
using UnityEngine.Profiling;
#endif

namespace Hills
{
    // With no implementation, C# removes both the partial methods and their call sites.
    public sealed partial class ValleyWorld
    {
        partial void BeginGardenSample();
        partial void BeginBuildingSample();
        partial void EndBuildingSample();
        partial void BeginStreamSample();
        partial void BeginDiscoverySample();
        partial void EndDiscoverySample();
        partial void BeginWoodlandSample();
        partial void EndWoodlandSample();

#if VALLEY_PROFILE && !UNITY_EDITOR
        internal int Replacements, GroveScans;
        internal bool OriginalDelivery;

        internal void CheckDelivery()
        {
            int index=town.Sites.FindIndex(s=>!s.Complete && !s.Clearing);
            var site=town.Sites[index];
            site.Progress=0;
            site.Planks=site.Stones=0;
            Refresh(0);
            var root=houses[index];
            int scans=GroveScans;
            void Stock(int boards,int stones)
            {
                if(houses[index]!=root || GroveScans!=scans)
                    throw new Exception("Stock change rebuilt structure or woodland");
                foreach(Transform child in root)
                {
                    if(!child.gameObject.activeSelf) continue;
                    if(child.name=="Delivered plank" && child.localPosition!=StackPoint(site,--boards))
                        throw new Exception("Wrong board position");
                    if(child.name=="Delivered stone") stones--;
                }
                if(boards!=0 || stones!=0) throw new Exception("Wrong remaining stock");
            }
            site.Planks=1;
            Refresh(0);
            if(OriginalDelivery)
            {
                if(houses[index]==root || GroveScans==scans)
                    throw new Exception("Original did not reproduce delivery rebuild");
                Debug.Log("PROFILE stock reproduced");
                return;
            }
            Stock(1,0);
            site.Stones=2;
            Refresh(0);
            Stock(1,2);
            site.Planks=site.Stones=0;
            Refresh(0);
            Stock(0,0);
            site.Planks=3;
            site.Progress=.5f;
            Refresh(0);
            if(houses[index]==root || !assembly[index].next) throw new Exception("Missing assembly");
            root=houses[index];
            scans=GroveScans;
            site.Progress=.57f;
            Refresh(0);
            Stock(1,0);
            site.Complete=true;
            Refresh(0);
            if(houses[index]==root || houses[index].Find("Delivered plank"))
                throw new Exception("Stale stock after completion");
            Debug.Log("PROFILE stock checks passed");
        }

        double groupStart;
        internal double GardenTime { get; private set; }
        internal double BuildingTime { get; private set; }
        internal double ResidentTime { get; private set; }
        partial void BeginGardenSample() => groupStart=Time.realtimeSinceStartupAsDouble;
        partial void BeginBuildingSample()
        {
            double now=Time.realtimeSinceStartupAsDouble;
            GardenTime=now-groupStart;
            groupStart=now;
        }
        partial void EndBuildingSample() => BuildingTime=Time.realtimeSinceStartupAsDouble-groupStart;
        partial void BeginResidentSample() => groupStart=Time.realtimeSinceStartupAsDouble;
        partial void EndResidentSample() => ResidentTime=Time.realtimeSinceStartupAsDouble-groupStart;

        double streamStart, discoveryStart, woodlandStart;
        internal int GroveCount => groves.Count;
        internal int ParkedCount => parked.Count;
        internal double WoodlandTime { get; private set; }
        partial void BeginWoodlandSample() => woodlandStart=Time.realtimeSinceStartupAsDouble;
        partial void EndWoodlandSample() => WoodlandTime=Time.realtimeSinceStartupAsDouble-woodlandStart;
        int previousX, previousZ;
        internal bool Streamed { get; private set; }
        internal double StreamTime { get; private set; }
        internal double DiscoveryTime { get; private set; }

        partial void BeginStreamSample()
        {
            previousX=originX;
            previousZ=originZ;
            streamStart=Time.realtimeSinceStartupAsDouble;
        }
        partial void BeginDiscoverySample()
        {
            double end=Time.realtimeSinceStartupAsDouble;
            Streamed=originX!=previousX || originZ!=previousZ;
            StreamTime=end-streamStart;
            WoodlandTime=0;
            discoveryStart=Time.realtimeSinceStartupAsDouble;
        }
        partial void EndDiscoverySample() => DiscoveryTime=Time.realtimeSinceStartupAsDouble-discoveryStart;
#endif
    }

    public sealed partial class ValleyGame
    {
        partial void FilterProfileInput(ref bool skip);
        partial void BeginTickSample();
        partial void EndTickSample();
        partial void BeginRefreshSample();
        partial void EndRefreshSample();

#if VALLEY_PROFILE && !UNITY_EDITOR
        void StartProfile()
        {
            proof=true;
#if UNITY_WEBGL
            // Profiling bypasses the opening. Exercise Unity audio just as on Mac.
            awaitingOpening=false;
            ValleyTakeMusic(-1);
#endif
            ValleySave.Prefix=CheckpointTrial.Phase==null ? "profile." : "checkpoint-trial.";
            Application.runInBackground=true;
            music=nature=true;
            reduced=false;
        }

        bool suppressHud=false;
        partial void FilterProfileInput(ref bool skip) => skip=suppressHud;
        double tickStart, refreshStart, tickTime, refreshTime;
        partial void BeginTickSample() => tickStart=Now;
        partial void EndTickSample() => tickTime=Now-tickStart;
        partial void BeginRefreshSample() => refreshStart=Now;
        partial void EndRefreshSample() => refreshTime=Now-refreshStart;
        static double Now => Time.realtimeSinceStartupAsDouble;

        // Buffer the whole phase. Logging and sorting stay outside measured frames.
        const int Capacity=90000;
        readonly double[] frames=new double[Capacity], ticks=new double[Capacity],
            residents=new double[Capacity], buildings=new double[Capacity],
            gardens=new double[Capacity], other=new double[Capacity],
            refresh=new double[Capacity], streams=new double[64], discovery=new double[64],
            woodland=new double[64], fog=new double[64],
            crossingFrames=new double[64], allocations=new double[Capacity];

        static void Report(string name,double[] data,int count,double scale=1000000)
        {
            if(count==0) { Debug.Log($"PROFILE missing {name}"); return; }
            Array.Sort(data,0,count);
            long At(int index) => (long)Math.Round(data[index]*scale);
            Debug.Log($"PROFILE metric {name} {count} {At((count-1)/2)} {At((int)Math.Ceiling(.95*count)-1)} {At(count-1)}");
        }

        IEnumerator Measure(string phase,int duration,bool travel,int fixedFrames=0,bool paired=false)
        {
            using var gc=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"GC Allocated In Frame");
            for(int i=0;i<30;i++) yield return null;
            int n=0,active=0,crossed=0,steps=0;
            var dispatch=new double[Capacity];
            int scheduled=0,slow=0,tickOver=0,combinedOver=0;
            int lastPass=town.DispatchCount, passes=lastPass, decisions=town.PickupDecisions, claims=town.PickupClaims;
            long elapsed=town.DispatchTicks;
            double start=Now, previous=start;
            bool observed=false;
            while(fixedFrames>0 ? n<fixedFrames : previous-start<duration)
            {
                if(travel) world.Focus(-Mathf.PingPong((float)(previous-start)*8,120),0);
                float dt=fixedFrames>0 ? SimulationClock.TickSeconds : Mathf.Min(.25f,Time.unscaledDeltaTime);
                int batch=new SimulationClock(town.Fraction,dt*SimulationClock.ClockRate).Steps;
                if(paired) tickTime=refreshTime=0;
                AdvanceFrame(dt);
                if(town.DispatchCount!=lastPass)
                {
                    dispatch[scheduled++]=(town.DispatchTicks-elapsed)/(double)System.Diagnostics.Stopwatch.Frequency;
                    elapsed=town.DispatchTicks;
                    lastPass=town.DispatchCount;
                }
                if(batch>0) { ticks[active++]=tickTime; steps+=batch; }
                refresh[n]=refreshTime;
                residents[n]=world.ResidentTime;
                buildings[n]=world.BuildingTime;
                gardens[n]=world.GardenTime;
                other[n]=Math.Max(0,refreshTime-residents[n]-buildings[n]-gardens[n]);
                yield return null;
                double current=Now;
                frames[n]=current-previous;
                if(frames[n]>1.0/30)
                {
                    slow++;
                    if(tickTime>1.0/30) tickOver++;
                    else if(tickTime+refresh[n]>1.0/30) combinedOver++;
                }
                previous=current;
                if(gc.Valid)
                {
                    allocations[n]=gc.LastValue;
                    observed |= allocations[n]>0;
                }
                if(world.Streamed)
                {
                    streams[crossed]=world.StreamTime;
                    discovery[crossed]=world.DiscoveryTime;
                    woodland[crossed]=world.WoodlandTime;
                    fog[crossed]=world.DiscoveryTime-world.WoodlandTime;
                    crossingFrames[crossed++]=frames[n];
                }
                n++;
            }
            Debug.Log($"PROFILE phase {phase} {(int)((previous-start)*1000)} {steps} {town.Villagers} {town.Sites.Count}");
            if(fixedFrames>0) Debug.Log($"PROFILE decisions {phase} passes={town.DispatchCount-passes} pickups={town.PickupDecisions-decisions} claims={town.PickupClaims-claims} over33ms={slow}");
            // Disjoint slow frames: tick alone, tick plus refresh, or neither.
            if(paired) Debug.Log($"PROFILE paired {phase} {tickOver} {combinedOver} {slow-tickOver-combinedOver}");
            Report(phase+".dispatch",dispatch,scheduled);
            Report(phase+".frame",frames,n);
            Report(phase+".tick",ticks,active);
            Report(phase+".refresh",refresh,n);
            Report(phase+".residents",residents,n);
            Report(phase+".buildings",buildings,n);
            Report(phase+".gardens",gardens,n);
            Report(phase+".other",other,n);
            if(travel)
            {
                Report(phase+".stream",streams,crossed);
                Report(phase+".discovery",discovery,crossed);
                Report(phase+".woodland",woodland,crossed);
                Report(phase+".fog",fog,crossed);
                Report(phase+".crossing",crossingFrames,crossed);
            }
            Report(phase+".gc",allocations,observed ? n : 0,1);
        }

        IEnumerator Restart(int index,bool woodland=false)
        {
            double start=Now;
            if(woodland)
            {
                StartValley(new ValleySave { Town=Town.NewValley(7), Size=6 });
                town.Tick(160);
            }
            else
            {
                StartValley(null,Town.BuildingRush());
                world.Focus(-4,-5);
                world.Size=zoom=12;
            }
            world.Refresh(0);
            if(!woodland && index<0)
            {
                frames[0]=Now-start;
                Report("setup",frames,1);
            }
            for(int i=0;i<30;i++) yield return null;
            GC.Collect();
            yield return null;
            Debug.Log($"PROFILE memory {index} {Profiler.GetMonoUsedSizeLong()} {Profiler.GetTotalAllocatedMemoryLong()} {Profiler.GetTotalReservedMemoryLong()}");
#if UNITY_STANDALONE_OSX
            if(index==0 || index==10)
            {
                bool done=false;
                string path=System.IO.Path.Combine(Application.temporaryCachePath,$"valley-{index}.snap");
                MemoryProfiler.TakeSnapshot(path,(_,ok)=>{
                    Debug.Log($"PROFILE snapshot {index} {ok} {path}");
                    done=true;
                },CaptureFlags.ManagedObjects | CaptureFlags.NativeObjects);
                double timeout=Now+60;
                while(!done && Now<timeout) yield return null;
            }
#endif
        }

#if UNITY_STANDALONE_OSX
        // Mono thread allocation counters are unavailable. Compare matched frames
        // with and without each source of work after the timed benchmark.
        IEnumerator AllocationControl(string name,bool draw,bool advance,bool save)
        {
            suppressHud=!draw;
            using var gc=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"GC Allocated In Frame");
            for(int i=0;i<30;i++) yield return null;
            int count=save ? 20 : 180;
            bool observed=false;
            for(int i=0;i<count;i++)
            {
                if(advance) AdvanceFrame(Mathf.Min(.25f,Time.unscaledDeltaTime));
                if(save && !Save()) throw new Exception("Control save failed");
                yield return null;
                if(!gc.Valid) break;
                allocations[i]=gc.LastValue;
                observed |= allocations[i]>0;
            }
            Report(name+".gc",allocations,gc.Valid && observed ? count : 0,1);
        }
#endif

#if UNITY_STANDALONE_OSX
        // Alternate adjacent windows at the far end of the travel route.
        // No simulation steps, so every pair removes and restores the same roots.
        IEnumerator WoodlandTrial()
        {
            const int pairs=40;
            world.Focus(-96,0);
            world.Refresh(0);
            int home=world.GroveCount;
            for(int i=-2;i<pairs;i++)
            {
                double start=Now;
                world.Focus(-120,0);
                world.Refresh(0);
                int away=world.GroveCount;
                if(!world.Streamed || away>=home) throw new Exception("No woodland evicted");
                if(i>=0) streams[i]=world.WoodlandTime;
                yield return null;
                if(i>=0) frames[i]=Now-start;
                if(i==-1 || i==pairs-1)
                {
                    GC.Collect();
                    Debug.Log($"PROFILE grove {i+1} {home} {away} {Profiler.GetMonoUsedSizeLong()} {Profiler.GetTotalAllocatedMemoryLong()}");
                }
                start=Now;
                world.Focus(-96,0);
                world.Refresh(0);
                if(!world.Streamed || world.GroveCount!=home) throw new Exception("Woodland return mismatch");
                if(i>=0) woodland[i]=world.WoodlandTime;
                yield return null;
                if(i>=0) crossingFrames[i]=Now-start;
            }
            Report("grove.leave",streams,pairs);
            Report("grove.return",woodland,pairs);
            Report("grove.leaveFrame",frames,pairs);
            Report("grove.returnFrame",crossingFrames,pairs);

            for(int i=0;i<=10;i++)
            {
                world.Focus(-120,0);
                world.Refresh(0);
                yield return null;
                if(world.ParkedCount==0) throw new Exception("No decorations retained");
                GC.Collect();
                Debug.Log($"PROFILE retained {i} {world.ParkedCount} {Profiler.GetMonoUsedSizeLong()} {Profiler.GetTotalAllocatedMemoryLong()}");
                if(i==10) break;
                var previous=world;
                yield return Restart(-1,woodland:true);
                if(previous || world.ParkedCount!=0) throw new Exception("Woodland survived restart");
            }
            world.Focus(-240,0);
            world.Refresh(0);
            yield return null;
            if(world.ParkedCount!=0) throw new Exception("Distant decorations retained");
            GC.Collect();
            Debug.Log($"PROFILE released {world.ParkedCount} {Profiler.GetMonoUsedSizeLong()} {Profiler.GetTotalAllocatedMemoryLong()}");
        }
#endif

        IEnumerator CheckpointCost()
        {
            var save=CheckpointTrial.Developed();
            ValleySave.Prefix="cost-a.";
            CheckpointTrial.CheckReplacement(save);
            string[] keys={"cost-a.","cost-b."};
            foreach(string key in keys)
            {
                ValleySave.Prefix=key;
                CheckpointTrial.Clear();
            }
            const int count=40;
            var switched=new double[count];
            var repeated=new double[count];
#if UNITY_STANDALONE_OSX
            var switchedGc=new double[count];
            var repeatedGc=new double[count];
            using var gc=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"GC Allocated In Frame");
#endif
            suppressHud=true;
            for(int pair=-4;pair<count;pair++)
            {
                ValleySave.Prefix=keys[pair&1];
                for(int i=0;i<2;i++)
                {
                    save.Seconds++;
                    yield return null;
                    double start=Now;
                    var copy=save.Write();
                    double elapsed=Now-start;
                    CheckpointTrial.Require(copy!=null && copy.Seconds==save.Seconds &&
                        copy.Sequence==((pair+4)/2)*2+i+1, "Save trial failed");
                    yield return null;
                    if(pair<0) continue;
                    (i==0 ? switched : repeated)[pair]=elapsed;
#if UNITY_STANDALONE_OSX
                    if(gc.Valid) (i==0 ? switchedGc : repeatedGc)[pair]=gc.LastValue;
#endif
                }
            }
            Report("switched",switched,count);
            Report("repeated",repeated,count);
#if UNITY_STANDALONE_OSX
            Report("switched.gc",switchedGc,gc.Valid ? count : 0,1);
            Report("repeated.gc",repeatedGc,gc.Valid ? count : 0,1);
#endif
            foreach(string key in keys)
            {
                ValleySave.Prefix=key;
                CheckpointTrial.Clear();
            }
            Debug.Log("CHECKPOINT PASS cost");
        }

        IEnumerator GroveCost()
        {
            StartValley(null,Town.HillsideVillage());
            suppressHud=true;
            world.Focus(-18,-20);
            world.Size=zoom=6;
            world.Refresh(0,true);
            var layer=world.transform.Find("Woodland edge");
            if(!layer) throw new Exception("Missing woodland edge");
            var mesh=layer.GetComponent<MeshFilter>().sharedMesh;
            Debug.Log($"PROFILE woodland {mesh.vertexCount} vertices {mesh.GetIndexCount(0)/3} triangles");
            // Alternate draw order to reduce drift as the machine warms up.
            // Both views share an identical paused scene and light field.
            for(int pass=0;pass<4;pass++)
            {
                bool on=pass==1 || pass==2;
                layer.gameObject.SetActive(on);
                for(int i=0;i<30;i++) yield return null;
                double previous=Now;
                for(int i=0;i<120;i++)
                {
                    yield return null;
                    double current=Now;
                    frames[i]=current-previous;
                    previous=current;
                }
                Report("grove."+(on ? "on" : "off")+pass,frames,120);
            }
            layer.gameObject.SetActive(true);
            for(int i=0;i<30;i++)
            {
                yield return null;
                double before=Now;
                world.MeasureGrove(false);
                double between=Now;
                world.MeasureGrove(true);
                frames[i]=between-before;
                ticks[i]=Now-between;
            }
            Report("grove.rescan",frames,30);
            Report("grove.rebuild",ticks,30);
        }

        IEnumerator FrameComparison()
        {
            foreach(string phase in new[] { "normal", "noMSAA", "empty", "repeat" })
            {
                if(phase!="normal") yield return Restart(-1);
                var view=world.View;
                bool msaa=view.allowMSAA;
                int mask=view.cullingMask;
                try
                {
                    if(phase=="noMSAA") view.allowMSAA=false;
                    if(phase=="empty") view.cullingMask=0;
                    Debug.Log($"PROFILE camera {phase} mask={view.cullingMask} allowMSAA={view.allowMSAA} samples={QualitySettings.antiAliasing}");
                    yield return Measure(phase,0,false,300,paired:true);
                    if(view.cullingMask!=(phase=="empty" ? 0 : mask) || view.allowMSAA!=(msaa && phase!="noMSAA"))
                        throw new Exception("Camera changed during "+phase);
                }
                finally
                {
                    view.allowMSAA=msaa;
                    view.cullingMask=mask;
                }
            }
        }

        IEnumerator VillageProfile()
        {
            ValleySave.Prefix="profile.village.";
#if UNITY_STANDALONE_OSX
            var folder=Environment.GetEnvironmentVariable("VALLEY_VILLAGE_SHOTS");
#endif
            Town Restore(Town current)
            {
                if(town!=current || !Save()) throw new Exception("Village checkpoint failed");
                var checkpoint=ValleySave.Load();
                if(checkpoint==null || checkpoint.Sequence!=saved.Sequence)
                    throw new Exception("Village checkpoint did not recover the latest delivery");
                StartValley(checkpoint);
                return town;
            }

            foreach(int count in new[]{8,32})
            foreach(int route in new[]{0,2,-1})
            {
                var baseline=new System.Collections.Generic.Queue<string>(new VillageRun(count,route).Steps(null));
                var run=new VillageRun(count,route);
                StartValley(null,run.Current);
                world.Refresh(0);
                yield return null;
                foreach(string line in run.Steps(Restore))
                {
                    if(baseline.Count==0 || baseline.Dequeue()!=line)
                        throw new Exception("Recovery differed from uninterrupted play at "+line);
                    overview=!town.GuidingHero;
                    world.Refresh(0);
                    if(town.DayTick==Town.SupperTick) Open(Panel.Bread);
                    else if(town.Temporary) Open(Panel.Mayor);
                    else if(town.Carried(Good.Flour)>0)
                    {
                        var carrier=town.Workers.Find(w=>w.Cargo==Good.Flour);
                        OpenBreadChain(0,town.Sites[carrier.SiteIndex]);
                    }
                    else Map();
                    yield return null;
                    yield return null;
#if UNITY_STANDALONE_OSX
                    if(!string.IsNullOrEmpty(folder))
                        ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(folder,$"{count}-{route}-{town.Day}-{town.DayTick}.png"));
#endif
                    Debug.Log(line);
                    yield return null;
                }
                if(baseline.Count!=0) throw new Exception("Missing recovery steps");
            }
        }

        IEnumerator Start()
        {
            if (CheckpointTrial.Phase is string phase)
            {
                if(phase=="calendar" || Array.IndexOf(CalendarTrial.Routes,phase)>=0) yield return CalendarProfile(phase);
                else if(phase=="cost") yield return CheckpointCost();
                else CheckpointTrial.Run(phase);
#if !UNITY_WEBGL
                Application.Quit();
#endif
                yield break;
            }
            Debug.Log($"PROFILE begin {Application.platform} {Screen.width} {Screen.height} {SystemInfo.graphicsDeviceName}");
            if(Application.absoluteURL.EndsWith("?villageProfile") ||
                Array.IndexOf(Environment.GetCommandLineArgs(),"-villageProfile")>=0)
            {
                yield return VillageProfile();
                Debug.Log("PROFILE done");
#if !UNITY_WEBGL
                Application.Quit();
#endif
                yield break;
            }
            if(Application.absoluteURL.Contains("groveCost=1") ||
                Array.IndexOf(Environment.GetCommandLineArgs(),"-groveCost")>=0)
            {
                yield return GroveCost();
                Debug.Log("PROFILE done");
#if !UNITY_WEBGL
                Application.Quit();
#endif
                yield break;
            }
#if UNITY_STANDALONE_OSX
            if(Array.IndexOf(Environment.GetCommandLineArgs(),"-woodlandProfile")>=0)
            {
                yield return Restart(-1,woodland:true);
                yield return WoodlandTrial();
                Debug.Log("PROFILE done");
                Application.Quit();
                yield break;
            }
#endif
            yield return Restart(-1);
            int projects=town.Sites.FindAll(site=>!site.Complete).Count;
            Debug.Log($"PROFILE scene BuildingRush {town.Villagers} {town.Sites.Count} {projects}");
#if UNITY_STANDALONE_OSX
            bool decisionsOnly=Array.IndexOf(Environment.GetCommandLineArgs(),"-decisionProfile")>=0;
#else
            bool decisionsOnly=Application.absoluteURL.EndsWith("?decisionProfile");
#endif
            if(Application.absoluteURL.EndsWith("?frameProfile") ||
                Array.IndexOf(Environment.GetCommandLineArgs(),"-frameProfile")>=0)
            {
                yield return FrameComparison();
                Debug.Log("PROFILE done");
                Application.Quit();
                yield break;
            }
            if(Application.absoluteURL.EndsWith("?deliveryProfile") ||
                Array.IndexOf(Environment.GetCommandLineArgs(),"-deliveryProfile")>=0)
            {
                foreach(string window in new[] { "original", "incremental" })
                {
                    if(window=="incremental") yield return Restart(-1);
                    world.OriginalDelivery=window=="original";
                    world.Replacements=world.GroveScans=0;
                    yield return Measure(window,0,false,300);
                    Debug.Log($"PROFILE stock {window} replacements={world.Replacements} scans={world.GroveScans}");
                    world.CheckDelivery();
                }
                Debug.Log("PROFILE done");
                Application.Quit();
                yield break;
            }
            if(decisionsOnly)
            {
                yield return Measure("fixed",0,false,300);
                Debug.Log("PROFILE done");
                Application.Quit();
                yield break;
            }
#if UNITY_STANDALONE_OSX
            var args=Environment.GetCommandLineArgs();
            int sample=Array.IndexOf(args,"-refreshSample");
            if(sample>=0)
            {
                string folder=args[sample+1];
                System.IO.Directory.CreateDirectory(folder);
                yield return Measure("fixed",0,false,300);
                // Keep capture and camera changes outside the timed interval.
                foreach(string shot in new[]{"Village","Close","Return"})
                {
                    if(shot=="Close") world.Size=zoom=3;
                    if(shot=="Return") { world.Size=zoom=12; TurnView(1); }
                    AdvanceFrame(SimulationClock.TickSeconds);
                    yield return new WaitForEndOfFrame();
                    var pixels=ScreenCapture.CaptureScreenshotAsTexture();
                    System.IO.File.WriteAllBytes(System.IO.Path.Combine(folder,shot+".png"),pixels.EncodeToPNG());
                    Destroy(pixels);
                    yield return null;
                }
                Debug.Log("PROFILE done");
                Application.Quit();
                yield break;
            }
#endif
            yield return Measure("idle",300,false);
            yield return Measure("travel",60,true);
            for(int i=0;i<20;i++)
            {
                yield return null;
                double start=Now;
                if(!Save() || saved==null) throw new Exception("Profile checkpoint failed");
                frames[i]=Now-start;
            }
            Report("save",frames,20);
            for(int i=0;i<=10;i++) yield return Restart(i);
#if UNITY_STANDALONE_OSX
            yield return AllocationControl("frozen",false,false,false);
            yield return AllocationControl("hud",true,false,false);
            yield return AllocationControl("save",false,false,true);
            yield return AllocationControl("advance",false,true,false);
#endif
            foreach(string suffix in new[]{"0","1","head"}) PlayerPrefs.DeleteKey(ValleySave.Prefix+suffix);
            PlayerPrefs.Save();
            Debug.Log("PROFILE done");
#if !UNITY_WEBGL
            Application.Quit();
#endif
        }
#endif
    }
}
