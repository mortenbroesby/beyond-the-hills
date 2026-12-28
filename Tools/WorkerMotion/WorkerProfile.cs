#if WORKER_PROFILE && VALLEY_PROFILE && !UNITY_EDITOR
using System;
using System.Collections;
using Unity.Profiling;
using UnityEngine;

namespace Hills
{
    internal sealed partial class ResidentRig
    {
        internal static bool MeasureGraph;
        internal static int Graphs,Evaluations;
    }

    public sealed partial class ValleyWorld
    {
        // Vary the phase so Pose cannot satisfy the test from its previous-pose cache.
        internal int PoseCarriers(int frame,int limit,bool carry)
        {
            int count=0;
            foreach(var actor in walkers)
            {
                if(actor.Model.IsTraveller) continue;
                float phase=Mathf.Repeat((frame+count*7)/37f,1);
                actor.Model.Pose(phase,1,carry ? Good.Plank : Good.None,0,
                    hold:carry ? ResidentRig.Hold.Timber : ResidentRig.Hold.Ordinary);
                if(++count==limit) break;
            }
            return count;
        }
    }

    public sealed partial class ValleyGame
    {
        IEnumerator PoseWindow(string name,int limit,bool carry)
        {
            int before=ResidentRig.Evaluations;
            double start=Now;
            int count=world.PoseCarriers(0,limit,carry);
            double setup=Now-start;
            if(count==0 || limit>1 && count<20) throw new Exception("Insufficient fitted workers");
            Debug.Log($"PROFILE pose {name} {count} firstUs {Math.Round(setup*1000000)} graphs {ResidentRig.Graphs}");
            using var gc=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"GC Allocated In Frame");
            const int warm=30,n=120;
            for(int i=1;i<=warm;i++)
            {
                world.PoseCarriers(i,limit,carry);
                yield return null;
            }
            bool observed=false;
            double previous=Now;
            for(int i=0;i<n;i++)
            {
                start=Now;
                world.PoseCarriers(i+warm+1,limit,carry);
                residents[i]=Now-start;
                yield return null;
                double current=Now;
                frames[i]=current-previous;
                previous=current;
                if(gc.Valid)
                {
                    allocations[i]=gc.LastValue;
                    observed|=allocations[i]>0;
                }
            }
            int expected=ResidentRig.MeasureGraph && carry ? (warm+n+1)*count : 0;
            if(ResidentRig.Evaluations-before!=expected) throw new Exception("Unexpected arm evaluation count");
            Report(name+".pose",residents,n);
            Report(name+".frame",frames,n);
            Report(name+".gc",allocations,observed ? n : 0,1);
        }

        IEnumerator WorkerProfile()
        {
            Debug.Log($"PROFILE worker {Application.platform} {Screen.width} {Screen.height} {SystemInfo.graphicsDeviceName}");
            string[] modes={"original","fitted","graph"};
            for(int round=0;round<modes.Length;round++)
            for(int trial=0;trial<modes.Length;trial++)
            {
                string mode=modes[(trial+round)%modes.Length];
                string name=mode+round;
                ResidentRig.Rehearse=ResidentRig.LookAtTask=ResidentRig.CorrectHands=ResidentRig.FitReach=mode!="original";
                ResidentRig.MeasureGraph=mode=="graph";
                ResidentRig.Graphs=ResidentRig.Evaluations=0;
                StartValley(null,Town.NewVillage(9,Difficulty.Normal,appointMayor:true));
                world.Focus(-2,0);
                world.Size=zoom=5;
                for(int i=0;i<30;i++) yield return null;
                if(!town.Place(Kind.Woodcutter,-5,0)) throw new Exception("Missing work site");
                yield return Measure(name+".job",0,false,437,1f/24);
                if(!town.Sites[1].Complete || ResidentRig.MeasureGraph && ResidentRig.Evaluations==0)
                    throw new Exception("Missing completed worker sequence");
                Debug.Log($"PROFILE activity {name}.job {ResidentRig.Graphs} {ResidentRig.Evaluations}");
                ResidentRig.Graphs=ResidentRig.Evaluations=0;
                yield return Restart(-1);
                yield return Measure(name+".rush",0,false,300);
                Debug.Log($"PROFILE activity {name}.rush {ResidentRig.Graphs} {ResidentRig.Evaluations}");
                ResidentRig.Graphs=ResidentRig.Evaluations=0;
                yield return Restart(-1);
                yield return PoseWindow(name+".one",1,true);
                yield return PoseWindow(name+".rest",1,false);
                yield return PoseWindow(name+".many",int.MaxValue,true);
                yield return PoseWindow(name+".walk",int.MaxValue,false);
            }
            Debug.Log("PROFILE done");
#if !UNITY_WEBGL
            Application.Quit();
#endif
        }
    }
}
#endif
