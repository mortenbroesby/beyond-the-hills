#if VALLEY_PROOF
using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.Playables;
using static UnityEngine.Mathf;
using Clock = System.Diagnostics.Stopwatch;

namespace Hills
{
    // Installed only for a standalone proof run. Use the actual timber geometry.
    public sealed partial class ValleyWorld
    {
        internal static Mesh StudyLog() => Timber(true);
    }

    internal sealed partial class ResidentRig
    {
        internal sealed class ConstraintStudy
        {
            readonly RigBuilder graph;
            readonly Transform neck, focus;
            readonly Transform[] roots=new Transform[4], ends=new Transform[4], goals=new Transform[4], poles=new Transform[4];
            readonly int[] first={(int)Bone.LArm,(int)Bone.RArm,(int)Bone.LThigh,(int)Bone.RThigh};
            internal float palmError, bootError, yawError;
            internal readonly Transform parent;

            internal static Transform Child(Transform parent,string name)
            {
                var t=new GameObject(name).transform;
                t.SetParent(parent,false);
                return t;
            }

            internal ConstraintStudy()
            {
                parent=new GameObject("Marta constraints").transform;
                var animator=parent.gameObject.AddComponent<Animator>();
                animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
                var rig=Child(parent,"Targets").gameObject.AddComponent<Rig>();
                for(int i=0;i<4;i++)
                {
                    var top=roots[i]=Child(parent,"Chain"+i);
                    var mid=Child(top,"Bend");
                    var tip=ends[i]=Child(mid,"End");
                    // Bent chains give the solver a well-defined initial plane.
                    float length=i<2 ? .21f : .256f;
                    mid.localPosition=new Vector3(0,-.8f,i<2 ? -.6f : .6f)*length;
                    tip.localPosition=new Vector3(0,-.8f,i<2 ? .6f : -.6f)*length;
                    var ik=Child(rig.transform,"IK"+i).gameObject.AddComponent<TwoBoneIKConstraint>();
                    ik.data.root=top;
                    ik.data.mid=mid;
                    ik.data.tip=tip;
                    ik.data.target=goals[i]=Child(ik.transform,"Target");
                    ik.data.hint=poles[i]=Child(ik.transform,"Pole");
                    ik.data.targetPositionWeight=ik.data.hintWeight=1;
                    ik.data.targetRotationWeight=0;
                }
                neck=Child(parent,"Gaze");
                var aim=Child(rig.transform,"Attention").gameObject.AddComponent<MultiAimConstraint>();
                focus=Child(aim.transform,"Focus");
                var sources=new WeightedTransformArray(0);
                sources.Add(new WeightedTransform(focus,1));
                aim.data.constrainedObject=neck;
                aim.data.sourceObjects=sources;
                aim.data.aimAxis=MultiAimConstraintData.Axis.Z;
                aim.data.upAxis=MultiAimConstraintData.Axis.Y;
                aim.data.constrainedXAxis=aim.data.constrainedYAxis=aim.data.constrainedZAxis=true;
                aim.data.limits=new Vector2(-60,60);
                graph=parent.gameObject.AddComponent<RigBuilder>();
                graph.enabled=false;
                graph.layers.Add(new RigLayer(rig));
                if(!graph.Build()) throw new Exception("Could not build Animator graph");
                graph.graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
            }

            // Evaluate in the resident's unstretched frame. Do not parent the skin
            // under the IK bones: the segment matrices carry nonuniform scale.
            internal void Solve(ResidentRig model,float yaw,float rise,bool measure)
            {
                var j=model.joints;
                for(int i=0;i<4;i++)
                {
                    int k=first[i];
                    roots[i].localPosition=j[k].GetColumn(3);
                    var mid=(Vector3)j[k+1].GetColumn(3);
                    var goal=i<2 ? (Vector3)j[k+2].GetColumn(3) :
                        j[k+2].MultiplyPoint3x4(Vector3.up*.06f)+Vector3.up*(i==2 ? rise : 0);
                    goals[i].localPosition=goal;
                    poles[i].localPosition=mid+(mid-(roots[i].localPosition+goal)*.5f).normalized*.3f;
                }
                // Aim in neck space. PoseSkin already translates the neck with the coat.
                focus.localPosition=Quaternion.Euler(-5,yaw,0)*Vector3.forward;
                graph.Evaluate(1f/60);
                for(int i=0;i<4;i++)
                {
                    int k=first[i];
                    var mid=ends[i].parent.position;
                    var end=ends[i].position;
                    model.Limb(k,roots[i].position,mid);
                    model.Limb(k+1,mid,end);
                    if(i<2) j[k+2]=Matrix4x4.Translate(end);
                    else
                    {
                        var ankle=j[k+2].MultiplyPoint3x4(Vector3.up*.06f);
                        j[k+2]=Matrix4x4.Translate(end-ankle)*j[k+2];
                    }
                }
                model.PoseSkin(j[0],neck.localRotation);
                if(!measure) return;
                for(int i=0;i<4;i++)
                {
                    var bone=model.bones[first[i]+2];
                    var point=i<2 ? bone.localPosition : bone.localPosition+bone.localRotation*Vector3.up*.06f*model.stature;
                    float error=Vector3.Distance(point,goals[i].position*model.stature);
                    if(i<2) palmError=Max(palmError,error);
                    else bootError=Max(bootError,error);
                }
                yawError=Max(yawError,Abs(DeltaAngle(yaw,model.bones[Head].localEulerAngles.y)));
            }
        }
    }

    public sealed class WorkerStudy : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Install()
        {
            if(Environment.GetEnvironmentVariable("HILLS_STUDY")!=null)
                new GameObject("Worker study").AddComponent<WorkerStudy>();
        }

        void Start()
        {
            try { Run(Environment.GetEnvironmentVariable("HILLS_STUDY")); Application.Quit(0); }
            catch(Exception e) { Debug.LogException(e); Application.Quit(1); }
        }

        static Material Face(string folder,Mesh mesh,Material cloth)
        {
            var face=new Material(cloth);
            foreach(string name in new[]{"Skin","Relief"})
            {
                var map=new Texture2D(2,2,TextureFormat.RGBA32,true,name=="Relief");
                if(!map.LoadImage(File.ReadAllBytes(Path.Combine(folder,name+".png")))) throw new Exception(name);
                face.SetTexture(name=="Skin" ? "_RunaColour" : "_RunaRelief",map);
            }
            var uv=new List<Vector4>();
            mesh.GetUVs(0,uv);
            var vertices=mesh.vertices;
            var colour=mesh.colors32;
            var original=mesh.triangles;
            var body=new List<int>();
            var head=new List<int>();
            // Project once in the neutral frame. Keep the nose, cheeks and lips
            // on the same vertices as the original head throughout every pose.
            bool Skin(int i) => vertices[i].y>.81f && colour[i].r==206 && colour[i].g==173 && colour[i].b==134;
            for(int i=0;i<original.Length;i+=3)
            {
                var list=Skin(original[i]) && Skin(original[i+1]) && Skin(original[i+2]) ? head : body;
                for(int k=0;k<3;k++) list.Add(original[i+k]);
            }
            if(head.Count==0) throw new Exception("Missing face material");
            foreach(int i in head)
            {
                var v=vertices[i];
                float u=Clamp(.5f+(v.x+.0078f)/.14f,.01f,.99f);
                float y=Clamp((.98f-v.y)/.14f,.01f,.99f);
                uv[i]=new Vector4(v.z>0 ? u : .01f,y,0,-1);
                colour[i]=Color.white;
            }
            mesh.SetUVs(0,uv);
            mesh.colors32=colour;
            mesh.subMeshCount=2;
            mesh.SetTriangles(body,0);
            mesh.SetTriangles(head,1);
            return face;
        }

        static void Run(string folder)
        {
            var cloth=ResidentRig.Cloth();
            var wood=new Material(Resources.Load<Shader>("Timber"));
            var log=ValleyWorld.StudyLog();
            var people=new ResidentRig[4];
            var actors=new Transform[4];
            var timber=new Transform[2];
            var baked=new Mesh[2];
            var watch=new Clock();
            for(int i=0;i<4;i++)
            {
                var actor=actors[i]=new GameObject("Person"+i).transform;
                actor.gameObject.layer=30;
                if(i<2)
                {
                    var skin=actor.gameObject.AddComponent<SkinnedMeshRenderer>();
                    skin.sharedMaterial=cloth;
                    skin.updateWhenOffscreen=true;
                    watch.Restart();
                    people[i]=new ResidentRig(0,"Marta",skin);
                    watch.Stop();
                    Debug.Log($"STUDY model setup {i} {watch.Elapsed.TotalMilliseconds:F3} ms");
                    // Several captures in a single frame otherwise reuse the first GPU pose.
                    skin.enabled=false;
                    var visible=ResidentRig.ConstraintStudy.Child(actor,"Baked");
                    visible.gameObject.layer=30;
                    baked[i]=new Mesh();
                    visible.gameObject.AddComponent<MeshFilter>().sharedMesh=baked[i];
                    visible.gameObject.AddComponent<MeshRenderer>().sharedMaterial=cloth;
                    timber[i]=ResidentRig.ConstraintStudy.Child(actor,"Log");
                    timber[i].gameObject.layer=30;
                    timber[i].gameObject.AddComponent<MeshFilter>().sharedMesh=log;
                    timber[i].gameObject.AddComponent<MeshRenderer>().sharedMaterial=wood;
                }
                else
                {
                    people[i]=new ResidentRig(Worker.HeroFace,"Runa");
                    var mesh=people[i].Skin;
                    actor.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
                    actor.gameObject.AddComponent<MeshRenderer>().sharedMaterials=i==2 ?
                        new[]{cloth} : new[]{cloth,Face(folder,mesh,cloth)};
                }
            }
            watch.Restart();
            var solver=new ResidentRig.ConstraintStudy();
            watch.Stop();
            Debug.Log($"STUDY extra setup {watch.Elapsed.TotalMilliseconds:F3} ms, transforms {solver.parent.childCount} direct, {solver.parent.GetComponentsInChildren<Transform>().Length} total");
            void Pose(int i,int frame,bool carry,bool measure=false,float rise=0)
            {
                float phase=(frame%60)/60f;
                people[i].Pose(phase,1,carry ? Good.Log : Good.None,0,hold:carry ? ResidentRig.Hold.Timber : ResidentRig.Hold.Ordinary);
                if(i==1) solver.Solve(people[i],26*Sin(PI*frame/60),rise,measure);
            }
            for(int i=0;i<2;i++) for(int frame=0;frame<120;frame++) Pose(i,frame,true);
            for(int round=0;round<7;round++) for(int a=0;a<2;a++)
            {
                int i=(round+a)%2;
                long bytes=GC.GetAllocatedBytesForCurrentThread();
                watch.Restart();
                for(int frame=0;frame<300;frame++) Pose(i,frame,true);
                watch.Stop();
                bytes=GC.GetAllocatedBytesForCurrentThread()-bytes;
                Debug.Log($"STUDY path {i} us {watch.Elapsed.TotalMilliseconds*1000/300:F3} bytes {bytes}");
            }
            void Check(string name,bool load,float rise)
            {
                solver.palmError=solver.bootError=solver.yawError=0;
                for(int f=0;f<120;f++) Pose(1,f,load,true,rise);
                if(float.IsNaN(solver.yawError+solver.bootError+solver.palmError) ||
                    solver.yawError>1 || solver.bootError>.001f || solver.palmError>.001f)
                    throw new Exception($"Constraint failure {name}: {solver.yawError} {solver.bootError} {solver.palmError}");
                Debug.Log($"STUDY {name} max palm {solver.palmError:F6} ankle {solver.bootError:F6} yaw {solver.yawError:F3}");
            }
            Check("stride",false,0);
            Check("timber",true,0);
            Check("step",true,.02f);
            var camera=new GameObject("Study camera").AddComponent<Camera>();
            camera.enabled=false;
            camera.cullingMask=1<<30;
            camera.clearFlags=CameraClearFlags.SolidColor;
            camera.backgroundColor=new Color(.91f,.875f,.78f);
            camera.orthographic=true;
            var target=new RenderTexture(1280,540,24){antiAliasing=4};
            var pixels=new Texture2D(1280,540,TextureFormat.RGB24,false);
            camera.targetTexture=target;
            void Shot(string file,float scale,float pitch,float y)
            {
                camera.orthographicSize=scale;
                camera.transform.rotation=Quaternion.Euler(pitch,180,0);
                camera.transform.position=Vector3.up*(100+y)-camera.transform.forward*5;
                camera.Render();
                var previous=RenderTexture.active;
                RenderTexture.active=target;
                pixels.ReadPixels(new Rect(0,0,1280,540),0,0);
                RenderTexture.active=previous;
                File.WriteAllBytes(Path.Combine(folder,file+".png"),pixels.EncodeToPNG());
            }
            void Place(int f,bool carry,float spacing,float bearing)
            {
                for(int i=0;i<4;i++)
                {
                    actors[i].position=new Vector3((1.5f-i)*spacing,100,0);
                    actors[i].rotation=Quaternion.Euler(0,bearing,0);
                    Pose(i,f,carry && i<2);
                    if(i>=2) continue;
                    actors[i].GetComponent<SkinnedMeshRenderer>().BakeMesh(baked[i]);
                    timber[i].gameObject.SetActive(carry);
                    timber[i].localPosition=people[i].Grip;
                    timber[i].localRotation=people[i].LoadRotation;
                }
            }
            Place(12,false,.345f,7);
            Shot("Face",.31f,5,.87f);
            Place(30,true,.75f,22);
            Shot("Carry",.645f,9,.54f);
            Shot("Distance",2.4f,35.264f,.54f);
            Place(20,true,1.12f,85);
            Shot("Side",1f,5,.54f);
            Place(90,true,.75f,-22);
            Shot("Opposite",.645f,9,.54f);

            if(Environment.GetEnvironmentVariable("HILLS_FRAMES")=="1")
                for(int f=0;f<240;f+=2)
                {
                    Place(f,f>=120,.75f,f<120 ? 28 : -14);
                    Shot($"Walk{f/2:D3}",.645f,9,.54f);
                }
            Debug.Log("STUDY DONE");
        }
    }
}
#endif
