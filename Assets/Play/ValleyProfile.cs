#if VALLEY_PROFILE
using System;
using System.Collections;
using Unity.Profiling;
using Unity.Profiling.Memory;
using UnityEngine;
using UnityEngine.Profiling;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        double tickTime, refreshTime;
        static double Now => Time.realtimeSinceStartupAsDouble;

        // Buffer the whole phase. Logging and sorting stay outside measured frames.
        readonly double[] frames=new double[90000], ticks=new double[90000],
            refresh=new double[90000], streams=new double[90000],
            crossingFrames=new double[90000], allocations=new double[90000];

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
            while(previous-start<duration)
            {
                if(travel) world.Focus(-Mathf.PingPong((float)(previous-start)*8,120),0);
                float dt=Mathf.Min(.25f,Time.unscaledDeltaTime);
                int batch=(int)(town.Fraction+dt*20f);
                Advance(dt);
                if(batch>0) { ticks[active++]=tickTime; steps+=batch; }
                refresh[n]=refreshTime;
                yield return null;
                double current=Now;
                frames[n]=current-previous;
                previous=current;
                if(gc.Valid) allocations[n]=gc.LastValue;
                if(world.StreamTime>0)
                {
                    streams[crossed]=world.StreamTime;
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
                Report(phase+".crossing",crossingFrames,crossed);
            }
            Report(phase+".gc",allocations,gc.Valid && gc.LastValue>0 ? n : 0,1);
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
                double start=Now;
                if(!Save() || saved==null) throw new Exception("Profile checkpoint failed");
                frames[i]=Now-start;
            }
            Report("save",frames,20);
            for(int i=0;i<=10;i++) yield return Restart(i);
            foreach(string suffix in new[]{"0","1","head"}) PlayerPrefs.DeleteKey(ValleySave.Prefix+suffix);
            PlayerPrefs.Save();
            Debug.Log("PROFILE done");
#if !UNITY_WEBGL
            Application.Quit();
#endif
        }
    }
}
#endif
