#if VALLEY_PROOF || WORKER_PROFILE
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        // Sample the renderer after positioning. Keep allocations out of timed runs.
        internal void TraceWorkPose(Worker worker,int step)
        {
            var actor=walkers[town.Workers.IndexOf(worker)];
            if(actor.Body is not SkinnedMeshRenderer body || !actor.Trestle ||
                !actor.Trestle.enabled || actor.Setup<1 || !actor.Hammer.enabled) return;
            var joints=body.bones;
            var tool=actor.Hammer.transform;
            var bench=actor.Trestle.transform;
            bool saw=actor.ToolFilter.sharedMesh==frameSaw;
            Vector3 peg=bench.TransformPoint(new Vector3(.138f,.438f,.442f));
            var face=tool.TransformPoint(new Vector3(0,.172f,.063f));
            var cut=tool.InverseTransformPoint(bench.TransformPoint(new Vector3(.235f,.418f,.39f)));
            float contact=saw ? new Vector2(cut.x,cut.y+.092f).magnitude : Vector3.Distance(face,peg);
            float grip=Vector3.Distance(joints[12].TransformPoint(new Vector3(.055f,-.027f,0)),tool.position);
            float look=Vector3.Angle(joints[4].forward,(saw ? bench.TransformPoint(new Vector3(.235f,.418f,.39f)) : peg)-joints[4].position);
            float Scale(int i) => joints[i].localScale.x/actor.Model.Stature;
            var left=joints[44].position;
            var right=joints[26].position;
            Debug.Log(System.FormattableString.Invariant($"POSE {step} {worker.Name} {(saw ? "saw" : "hammer")} {contact:F5} {grip:F5} {look:F2} {Scale(28):F4} {Scale(29):F4} {Scale(10):F4} {Scale(11):F4} {left.x:F4} {left.z:F4} {right.x:F4} {right.z:F4}"));
        }
    }

    internal sealed partial class ResidentRig
    {
        // Only the worker journeys opt in. Each comparison starts a new player.
        internal static bool Rehearse,CorrectHands,LookAtTask,SecondFit,FitReach;
        float workPhase;
        internal void Stroke(float phase)
        {
            if(workPhase==phase) return;
            workPhase=phase;
            previous=null;
        }

        // Weight moves before the hand. The guide and peg remain fixed in foot space.
        Matrix4x4 WorkTorso(bool saw,float lift)
        {
            float lead=Repeat(workPhase+.055f,1);
            float push=.5f-.5f*Cos(2*PI*lead);
            float drive=1-SmoothStep(0,1,lead/.52f)+SmoothStep(0,1,(lead-.52f)/.22f);
            float weight=saw ? push : drive;
            var hips=new Vector3(Lerp(-.021f,.017f,weight),-.045f-.033f*weight,
                .015f+(saw ? .062f : .039f)*weight);
            var tilt=saw ? new Vector3(24+10*push,14-23*push,-4)
                : new Vector3(15+21*drive,21-29*drive,-7+10*drive);
            if(FitReach)
            {
                // Step the hips into the bench before loading the shoulder.
                hips+=new Vector3(0,-.026f,.044f);
                tilt.x+=saw ? 3 : 9*(1-drive);
            }
            var pivot=Vector3.up*.51f;
            return Matrix4x4.TRS(pivot+hips*lift,Quaternion.Euler(tilt*lift),Vector3.one)
                *Matrix4x4.Translate(-pivot);
        }

        sealed partial class Fitted
        {
            internal bool Bracing,Supporting;
            readonly float[] supportDepth=new float[2];

            // Measure the cupped hand in its bind pose once per fitted body.
            // Positive local X points towards the right fingertips in the source.
            internal void FitPalms(Vector3[] points,Blend[] weights,float stature)
            {
                for(int side=0;side<2;side++)
                {
                    int wrist=side==0 ? 30 : 12;
                    var centre=Vector3.Lerp(bind[wrist],bind[wrist+3],.87f);
                    var up=Quaternion.Euler(0,0,side==0 ? 9 : -9)*Vector3.down;
                    float depth=0;
                    for(int i=0;i<points.Length;i++)
                    {
                        var blend=weights[i];
                        int bone=blend.Weight>.5f ? blend.Other : blend.Bone;
                        if(bone>=wrist && bone<=wrist+10)
                            depth=Max(depth,Vector3.Dot(points[i]-centre,up));
                    }
                    // ResidentRig starts 0.006 world units below the sawn face.
                    supportDepth[side]=depth-.006f/stature;
                }
            }
            internal Transform Host;
            // The optional package adapter implements this in the isolated take.
            partial void SolveArms(int side,Vector3 shoulder,Vector3 at,Quaternion hand,ref bool solved);
            internal Quaternion Board;
            internal Vector3 Watch;
            internal float Attention;

            void Aim()
            {
                if(Attention<=0) return;
                Vector3 neck=World[3].GetColumn(3);
                var direction=World[3].rotation*Vector3.forward;
                var aim=Quaternion.RotateTowards(Quaternion.identity,
                    Quaternion.FromToRotation(direction,Watch-neck),18*Attention);
                var pivot=Matrix4x4.TRS(neck,aim,Vector3.one)*Matrix4x4.Translate(-neck);
                // The fitted neck owns the head, hair and braid, never the shoulders.
                for(int i=3;i<9;i++) World[i]=pivot*World[i];
            }
        }
    }
}
#endif
