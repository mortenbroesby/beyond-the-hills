#if VALLEY_PROOF || WORKER_PROFILE
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
#if VALLEY_PROOF
        internal ResidentRig WorkerModel(Worker worker) => walkers[town.Workers.IndexOf(worker)].Model;
#endif
        // Sample the renderer after positioning. Keep allocations out of timed runs.
        internal void TraceWorkPose(Worker worker,int step)
        {
            var actor=walkers[town.Workers.IndexOf(worker)];
            if(ResidentRig.Handoff && actor.Setup<1 && actor.Hammer.enabled && actor.Body is SkinnedMeshRenderer drawing)
            {
                var model=actor.Model;
                var hammer=actor.Hammer.transform;
                var hand=drawing.bones[12].TransformPoint(new Vector3(.055f,-.027f,0));
                var belt=actor.Body.transform.TransformPoint(model.StoredGrip);
                float gap=model.DrawHammer==0 ? Vector3.Distance(belt,hammer.position)
                    : Vector3.Distance(hand,hammer.TransformPoint(Vector3.up*model.ShaftGrip));
                Debug.Log(System.FormattableString.Invariant($"DRAW {step} {model.DrawHammer:F3} {gap:F5}"));
            }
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
        internal static bool Handoff;
#if VALLEY_PROOF
        internal void VerifyReleased()
        {
            if(fitted.Supporting || fitted.Bracing || fitted.Cup!=0 || fitted.Attention!=0 || release!=0)
                throw new System.Exception("Worker retained a previous task target");
        }
#endif
        float workPhase,release;
        Worker carrier;
        internal float DrawHammer => SmoothStep(0,1,1-release*2);
        // Catch the upper shaft below its collar. Slide down to the leather grip
        // as the hammer leaves the belt, without moving the head or scaling the arm.
        internal float ShaftGrip => .105f*(1-DrawHammer);
        internal Vector3 StoredGrip => Belt-Quaternion.Euler(16,0,0)*(Vector3.up*.172f);

        // Only the last few ticks of borrowing the hammer are available for the
        // reach. A recall keeps the load until deposit, even after losing its site.
        internal float Handover(Worker worker,bool board,bool reduced,float delta,float fraction)
        {
            if(fitted==null) return 0;
            float last=release;
            if(worker!=carrier || reduced) release=0;
            carrier=worker;
            float approach=worker.Cargo==Good.Plank && worker.HammerPickup>0 && !reduced
                ? SmoothStep(0,1,(4-worker.HammerPickup+fraction)/4) : 0;
            bool free=worker.Cargo==Good.None && (worker.Task==Work.Idle || worker.BuildTicks>0);
            release=board && !reduced ? 1 : free ? MoveTowards(release,0,delta/.32f) : 0;
            float cup=board ? 0 : Max(approach,SmoothStep(0,1,2*release-1));
            if(fitted.Cup!=cup || last!=release) previous=null;
            fitted.Cup=cup;
            return approach;
        }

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
            internal float Cup;

            internal void ReachForBoard(int side,Vector3 outward,ref Vector3 grip,ref Quaternion hand,ref Vector3 palm)
            {
                if(Cup<=0) return;
                var board=Quaternion.Euler(0,0,-4);
                var turn=Quaternion.FromToRotation(outward,Vector3.forward)*Quaternion.AngleAxis(180,outward);
                var centre=new Vector3(0,.681f,.215f);
                var support=new Vector3(outward.x*.174f,-.056f,0)/BodyHeight;
                if(CorrectHands)
                {
                    turn=Quaternion.Euler(9,0,0)*turn;
                    support.y-=FitReach ? supportDepth[side] : .011f;
                }
                grip=Vector3.Lerp(grip,centre+board*support,Cup);
                hand=Quaternion.Slerp(hand,board*turn,Cup);
                int wrist=side==0 ? 30 : 12;
                palm=Vector3.Lerp(palm,(bind[wrist+3]-bind[wrist])*.87f,Cup);
            }
            internal float BodyHeight;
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
