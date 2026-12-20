#if VALLEY_PROFILE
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
        partial void BeginStreamSample();
        partial void BeginDiscoverySample();
        partial void EndDiscoverySample();

#if VALLEY_PROFILE
        double streamStart, discoveryStart;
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
            discoveryStart=Time.realtimeSinceStartupAsDouble;
        }
        partial void EndDiscoverySample() => DiscoveryTime=Time.realtimeSinceStartupAsDouble-discoveryStart;
#endif
    }

    public sealed partial class ValleyGame
    {
        partial void FilterProfileInput(ref bool skip);
        partial void BeginHudSample();
        partial void EndHudSample();
        partial void BeginTickSample();
        partial void EndTickSample();
        partial void BeginRefreshSample();
        partial void EndRefreshSample();

#if VALLEY_PROFILE
        void StartProfile()
        {
            proof=true;
            ValleySave.Prefix="profile.";
            Application.runInBackground=true;
            music=nature=true;
            reduced=false;
        }

        partial void FilterProfileInput(ref bool skip) => skip=Event.current.type!=EventType.Repaint;
        double tickStart, refreshStart, tickTime, refreshTime;
        partial void BeginTickSample() => tickStart=Now;
        partial void EndTickSample() => tickTime=Now-tickStart;
        partial void BeginRefreshSample() => refreshStart=Now;
        partial void EndRefreshSample() => refreshTime=Now-refreshStart;
#if UNITY_STANDALONE_OSX
        long beforeHud, hudBytes;
        partial void BeginHudSample() => beforeHud=GC.GetAllocatedBytesForCurrentThread();
        partial void EndHudSample() => hudBytes+=GC.GetAllocatedBytesForCurrentThread()-beforeHud;
#endif
        static double Now => Time.realtimeSinceStartupAsDouble;

        // Buffer the whole phase. Logging and sorting stay outside measured frames.
        const int Capacity=90000;
#if UNITY_STANDALONE_OSX
        readonly double[] hud=new double[Capacity], advance=new double[Capacity];
#endif
        readonly double[] frames=new double[Capacity], ticks=new double[Capacity],
            refresh=new double[Capacity], streams=new double[64], discovery=new double[64],
            crossingFrames=new double[64], allocations=new double[Capacity];

        static void Report(string name,double[] data,int count,double scale=1000000)
        {
            if(count==0) { Debug.Log($"PROFILE missing {name}"); return; }
            Array.Sort(data,0,count);
            long At(int index) => (long)Math.Round(data[index]*scale);
            Debug.Log($"PROFILE metric {name} {count} {At((count-1)/2)} {At((int)Math.Ceiling(.95*count)-1)} {At(count-1)}");
        }

        IEnumerator Measure(string phase,int duration,bool travel)
        {
            using var gc=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"GC Allocated In Frame");
            for(int i=0;i<30;i++) yield return null;
            int n=0,active=0,crossed=0,steps=0;
            double start=Now, previous=start;
            bool observed=false;
            while(previous-start<duration)
            {
                if(travel) world.Focus(-Mathf.PingPong((float)(previous-start)*8,120),0);
                float dt=Mathf.Min(.25f,Time.unscaledDeltaTime);
                int batch=(int)(town.Fraction+dt*20f);
#if UNITY_STANDALONE_OSX
                hudBytes=0;
                long before=GC.GetAllocatedBytesForCurrentThread();
#endif
                Advance(dt);
#if UNITY_STANDALONE_OSX
                advance[n]=GC.GetAllocatedBytesForCurrentThread()-before;
#endif
                if(batch>0) { ticks[active++]=tickTime; steps+=batch; }
                refresh[n]=refreshTime;
                yield return null;
                double current=Now;
                frames[n]=current-previous;
                previous=current;
#if UNITY_STANDALONE_OSX
                hud[n]=hudBytes;
#endif
                if(gc.Valid)
                {
                    allocations[n]=gc.LastValue;
                    observed |= allocations[n]>0;
                }
                if(world.Streamed)
                {
                    streams[crossed]=world.StreamTime;
                    discovery[crossed]=world.DiscoveryTime;
                    crossingFrames[crossed++]=frames[n];
                }
                n++;
            }
            Debug.Log($"PROFILE phase {phase} {(int)((previous-start)*1000)} {steps} {town.Workers.Count} {town.Sites.Count}");
            Report(phase+".frame",frames,n);
            Report(phase+".tick",ticks,active);
            Report(phase+".refresh",refresh,n);
            if(travel)
            {
                Report(phase+".stream",streams,crossed);
                Report(phase+".discovery",discovery,crossed);
                Report(phase+".crossing",crossingFrames,crossed);
            }
#if UNITY_STANDALONE_OSX
            Report(phase+".hud.bytes",hud,n,1);
            Report(phase+".advance.bytes",advance,n,1);
#endif
            Report(phase+".gc",allocations,observed ? n : 0,1);
        }

        IEnumerator Restart(int index)
        {
            StartValley(new ValleySave { Town=Town.NewValley(7), Size=6 });
            town.Tick(160);
            world.Refresh(0);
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

        IEnumerator Start()
        {
            Debug.Log($"PROFILE begin {Application.platform} {Screen.width} {Screen.height} {SystemInfo.graphicsDeviceName}");
            yield return Restart(-1);
            Debug.Log($"PROFILE scene {town.Workers.Count} {town.Sites.Count}");
            yield return Measure("idle",300,false);
            yield return Measure("travel",60,true);
            for(int i=0;i<20;i++)
            {
                yield return null;
#if UNITY_STANDALONE_OSX
                long before=GC.GetAllocatedBytesForCurrentThread();
#endif
                double start=Now;
                if(!Save() || saved==null) throw new Exception("Profile checkpoint failed");
                frames[i]=Now-start;
#if UNITY_STANDALONE_OSX
                advance[i]=GC.GetAllocatedBytesForCurrentThread()-before;
#endif
            }
            Report("save",frames,20);
#if UNITY_STANDALONE_OSX
            Report("save.bytes",advance,20,1);
#endif
            for(int i=0;i<=10;i++) yield return Restart(i);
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
