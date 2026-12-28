#if VALLEY_PROFILE && !UNITY_EDITOR
using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Hills
{
    // Disposable copy in Assembly-CSharp only. Never change the live Town or its renderer.
    static class VisibilityTrial
    {
        const int Side=229, Half=Side/2, Size=Side*Side, Offset=Town.Width/2;
        const int Samples=60, Batch=8;
        enum Mode { Current, Rows, Native, Job, CompiledRun, CompiledJob }

        struct Scan : IJob
        {
            [ReadOnly] public NativeArray<int> Bits;
            public NativeArray<float> Output;
            public NativeArray<int> Bounds;
            public int X,Radius;

            public void Execute()
            {
                int left=Side,bottom=Side,right=-1,top=-1;
                for(int z=0;z<Side;z++)
                {
                    int row=(z-Half+Offset)*Town.Width+Offset;
                    for(int x=0;x<Side;x++)
                    {
                        int col=X+x-Half,cell=row+col;
                        bool known=col>=-Radius && col<Radius && z-Half>=-Radius && z-Half<Radius &&
                            (Bits[cell>>5] & (1<<(cell&31)))!=0;
                        Output[z*Side+x]=known ? 10 : -10;
                        if(!known) continue;
                        left=Math.Min(left,x);
                        right=Math.Max(right,x);
                        bottom=Math.Min(bottom,z);
                        top=z;
                    }
                }
                Bounds[0]=left; Bounds[1]=bottom; Bounds[2]=right; Bounds[3]=top;
            }
        }

        [BurstCompile]
        struct Compiled : IJob
        {
            public Scan Work;
            [BurstDiscard] static void Managed(ref int flag) => flag=0;
            public void Execute()
            {
                Work.Execute();
                int flag=1;
                Managed(ref flag);
                var result=Work.Bounds;
                result[4]=flag;
            }
        }

        static void Current(Town town,int origin,float[] output,int[] bounds)
        {
            int left=Side,bottom=Side,right=-1,top=-1;
            for(int z=0;z<Side;z++)
            for(int x=0;x<Side;x++)
            {
                bool known=town.Known(origin+x-Half,z-Half);
                output[z*Side+x]=known ? 10 : -10;
                if(!known) continue;
                left=Mathf.Min(left,x);
                right=Mathf.Max(right,x);
                bottom=Mathf.Min(bottom,z);
                top=z;
            }
            bounds[0]=left; bounds[1]=bottom; bounds[2]=right; bounds[3]=top;
        }

        static void Rows(Town town,int origin,float[] output,int[] bounds)
        {
            int left=Side,bottom=Side,right=-1,top=-1;
            int radius=town.MapRadius;
            var bits=town.Discovered;
            for(int z=0;z<Side;z++)
            {
                int row=(z-Half+Offset)*Town.Width+Offset;
                for(int x=0;x<Side;x++)
                {
                    int col=origin+x-Half,cell=row+col;
                    bool known=col>=-radius && col<radius && z-Half>=-radius && z-Half<radius &&
                        (bits[cell>>5] & (1<<(cell&31)))!=0;
                    output[z*Side+x]=known ? 10 : -10;
                    if(!known) continue;
                    left=Math.Min(left,x);
                    right=Math.Max(right,x);
                    bottom=Math.Min(bottom,z);
                    top=z;
                }
            }
            bounds[0]=left; bounds[1]=bottom; bounds[2]=right; bounds[3]=top;
        }

        public static void Run(Town town)
        {
            using var bits=new NativeArray<int>(town.Discovered.Length,Allocator.Persistent);
            using var output=new NativeArray<float>(Size,Allocator.Persistent);
            using var bounds=new NativeArray<int>(5,Allocator.Persistent);
            var expected=new float[Size];
            var expectedRect=new int[4];
            var actual=new float[Size];
            var rect=new int[5];
            const int modes=6;
            var timings=new double[modes,Samples];
            var compiled=new int[modes];
            var allocated=new long[modes];
            Debug.Log($"TRIAL residents={town.Villagers} workers={Unity.Jobs.LowLevel.Unsafe.JobsUtility.JobWorkerCount} nativeBytes={4*(bits.Length+Size+5)}");
            for(int round=-6;round<Samples;round++)
            {
                int origin=-24*((round+6)%6);
                Current(town,origin,expected,expectedRect);
                var scan=new Scan { Bits=bits,Output=output,Bounds=bounds,X=origin,Radius=town.MapRadius };
                var fast=new Compiled { Work=scan };
                for(int k=0;k<modes;k++)
                {
                    int index=(k+(round+6)/6)%modes;
                    var mode=(Mode)index;
#if !UNITY_WEBGL
                    long gc=GC.GetAllocatedBytesForCurrentThread();
#endif
                    double start=Time.realtimeSinceStartupAsDouble;
                    for(int n=0;n<Batch;n++)
                    {
                        if(mode==Mode.Current) Current(town,origin,actual,rect);
                        else if(mode==Mode.Rows) Rows(town,origin,actual,rect);
                        else
                        {
                            bits.CopyFrom(town.Discovered);
                            switch(mode)
                            {
                                case Mode.Native: scan.Execute(); break;
                                case Mode.Job: scan.Schedule().Complete(); break;
                                case Mode.CompiledRun: fast.Run(); break;
                                case Mode.CompiledJob: fast.Schedule().Complete(); break;
                            }
                            output.CopyTo(actual);
                            bounds.CopyTo(rect);
                        }
                    }
                    double elapsed=Time.realtimeSinceStartupAsDouble-start;
                    if(round>=0)
                    {
#if UNITY_WEBGL
                        allocated[index]=-1; // Web IL2CPP does not implement the per-thread allocation counter.
#else
                        allocated[index]+=GC.GetAllocatedBytesForCurrentThread()-gc;
#endif
                        timings[index,round]=elapsed*1e6/Batch;
                        if(index>=4) compiled[index]+=rect[4];
                    }
                    for(int i=0;i<Size;i++) if(actual[i]!=expected[i]) throw new Exception($"Cell {mode} {i}");
                    for(int i=0;i<4;i++) if(rect[i]!=expectedRect[i]) throw new Exception($"Bounds {mode} {i}");
                }
            }
            for(int k=0;k<modes;k++)
            {
                var values=new double[Samples];
                for(int i=0;i<Samples;i++) values[i]=timings[k,i];
                Array.Sort(values);
                Debug.Log($"TRIAL {(Mode)k} us median={values[29]:F2} p95={values[56]:F2} max={values[59]:F2} burst={compiled[k]} gc={allocated[k]}");
            }
            Debug.Log("TRIAL parity passed");
        }
    }
}
#endif
