#if VALLEY_PROOF || WORKER_PROFILE
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.Playables;
using Clock=System.Diagnostics.Stopwatch;

namespace Hills
{
    // Copy into the isolated Animation Rigging project only. Render bones are
    // siblings, so solve shoulder-relative chains and transfer their pose.
    internal sealed partial class ResidentRig
    {
        sealed partial class Fitted
        {
#if WORKER_PROFILE
            static bool UseGraph => MeasureGraph;
#else
            static readonly bool UseGraph=System.Environment.GetEnvironmentVariable("VALLEY_WORK_GRAPH")=="1";
#endif
            sealed class Chain
            {
                internal Transform upper,lower,tip,target,hint;
                internal Vector3 shoulder;
            }
            readonly Chain[] arms=new Chain[2];
            RigBuilder graph;
#if VALLEY_PROOF
            long setupTicks,solveTicks,transferTicks;
            int samples;
#endif
            static Transform Child(Transform parent,string name)
            {
                var t=new GameObject(name).transform;
                t.SetParent(parent,false);
                return t;
            }
            void BuildArms()
            {
#if VALLEY_PROOF
                long start=Clock.GetTimestamp();
#endif
                var root=Child(Host,"Arm comparison");
                var animator=root.gameObject.AddComponent<Animator>();
                animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
                graph=root.gameObject.AddComponent<RigBuilder>();
                graph.enabled=false;
                var layer=Child(root,"Work").gameObject.AddComponent<Rig>();
                for(int s=0;s<2;s++)
                {
                    int arm=s==0 ? 28 : 10;
                    var c=arms[s]=new Chain();
                    c.upper=Child(root,"Shoulder"+s);
                    c.lower=Child(c.upper,"Elbow");
                    c.tip=Child(c.lower,"Wrist");
                    c.lower.localPosition=Vector3.down*Vector3.Distance(bind[arm],bind[arm+1]);
                    c.tip.localPosition=Vector3.forward*Vector3.Distance(bind[arm+1],bind[arm+2]);
                    c.target=Child(layer.transform,"Target"+s);
                    c.hint=Child(layer.transform,"Hint"+s);
                    c.hint.localPosition=new Vector3(s==0 ? -.66f : .66f,-1,-.72f);
                    var ik=Child(layer.transform,"Arm"+s).gameObject.AddComponent<TwoBoneIKConstraint>();
                    var data=ik.data;
                    data.root=c.upper;
                    data.mid=c.lower;
                    data.tip=c.tip;
                    data.target=c.target;
                    data.hint=c.hint;
                    data.targetPositionWeight=data.targetRotationWeight=data.hintWeight=1;
                    ik.data=data;
                    ik.weight=1;
                }
                graph.layers.Add(new RigLayer(layer));
                if(!graph.Build()) throw new System.Exception("Unable to create arm graph");
                graph.graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
#if WORKER_PROFILE
                Graphs++;
#endif
#if VALLEY_PROOF
                setupTicks=Clock.GetTimestamp()-start;
#endif
            }

            partial void SolveArms(int side,Vector3 shoulder,Vector3 at,Quaternion hand,ref bool solved)
            {
                if(!UseGraph || !Host || !(Supporting || Bracing)) return;
                solved=true;
                if(!graph) BuildArms();
                var chain=arms[side];
                chain.shoulder=shoulder;
                chain.target.SetLocalPositionAndRotation(at-shoulder,hand);
                if(side==0) return;

#if WORKER_PROFILE
                Evaluations++;
#endif
#if VALLEY_PROOF
                long start=Clock.GetTimestamp();
#endif
                graph.Evaluate(0);
#if VALLEY_PROOF
                long end=Clock.GetTimestamp();
                solveTicks+=end-start;
                float residual=0, excess=0;
#endif
                for(int s=0;s<2;s++)
                {
                    int arm=s==0 ? 28 : 10;
                    var c=arms[s];
                    var elbow=c.lower.localPosition;
                    elbow=c.upper.localRotation*elbow;
                    var rotation=c.upper.localRotation*c.lower.localRotation;
                    var tip=elbow+rotation*c.tip.localPosition;
                    var down=Quaternion.FromToRotation(s==0 ? Vector3.left : Vector3.right,Vector3.down);
                    World[arm]=Matrix4x4.TRS(c.shoulder,Quaternion.FromToRotation(Vector3.down,elbow)*down,Vector3.one);
                    World[arm+1]=Matrix4x4.TRS(c.shoulder+elbow,Quaternion.FromToRotation(Vector3.down,tip-elbow)*down,Vector3.one);
                    var wrist=Matrix4x4.TRS(c.shoulder+tip,rotation*c.tip.localRotation,Vector3.one);
                    var offset=wrist*World[arm+2].inverse;
                    for(int i=arm+2;i<=arm+12;i++) World[i]=offset*World[i];
#if VALLEY_PROOF
                    float miss=Vector3.Distance(tip,c.target.localPosition);
                    float over=Mathf.Max(0,c.target.localPosition.magnitude-c.lower.localPosition.magnitude-c.tip.localPosition.magnitude);
                    residual=Mathf.Max(residual,miss);
                    excess=Mathf.Max(excess,over);
                    if(!float.IsFinite(miss) || miss>over+.002f)
                        throw new System.Exception($"Arm {s} missed reachable target by {miss-over:F5}");
#endif
                }
#if VALLEY_PROOF
                transferTicks+=Clock.GetTimestamp()-end;
                samples++;
                Debug.Log($"ARM {samples} {Supporting} {residual:F5} {excess:F5} {setupTicks} {solveTicks} {transferTicks} {Clock.Frequency}");
#endif
            }
        }
    }
}
#endif
