#if VALLEY_PROOF
using System;
using System.IO;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        // Compare inventory silhouettes in profile at one orthographic scale.
        internal void CheckEquipment(string folder)
        {
            var rig=new ResidentRig(Worker.HeroFace,"Runa");
            var spear=new BuildingModel().AshSpear();
            var root=new GameObject("Equipment study");
            var body=Draw("Runa",rig.Skin,figureKnit,root.transform);
            var held=Draw("Tool",axe,figureWood,root.transform);
            var camera=root.AddComponent<Camera>();
            var target=new RenderTexture(720,520,24) {antiAliasing=4};
            var pixels=new Texture2D(720,520,TextureFormat.RGB24,false);
            var active=RenderTexture.active;
            try
            {
                camera.enabled=false;
                camera.orthographic=true;
                camera.orthographicSize=.83f;
                camera.targetTexture=target;
                camera.cullingMask=1<<30;
                camera.clearFlags=CameraClearFlags.SolidColor;
                camera.backgroundColor=new Color(.91f,.875f,.78f);
                body.gameObject.layer=held.gameObject.layer=30;
                body.transform.localPosition=new Vector3(-.72f,-.57f,3);
                body.transform.localRotation=Quaternion.Euler(0,97,0);
                rig.Pose(0,0,Good.None,0);
                float height=rig.Skin.bounds.size.y;
                void Show(Mesh mesh,float min,float max)
                {
                    bool fishing=mesh==rod;
                    rig.Pose(0,0,fishing ? Good.Log : Good.None,fishing ? 0 : .56f,0,fishing ? 0 : 1,
                        hold:fishing ? ResidentRig.Hold.Rod : ResidentRig.Hold.Ordinary);
                    var pose=rig.Skin.vertices;
                    foreach(int side in new[]{-1,1})
                    {
                        var wrist=ResidentRig.SampleArm(pose,side*.58f);
                        float reach=Vector3.Distance(wrist,ResidentRig.SampleArm(pose,side*.81f))/height;
                        if(reach>.115f) throw new Exception($"{mesh.name} stretched hand {side}: {reach}");
                        if(fishing && side<0 && wrist.z>.12f) throw new Exception("Free hand reaching for cargo");
                        if(fishing && side>0 && Vector3.Distance(wrist,rig.ToolGrip)>.035f)
                            throw new Exception("Lost fishing grip");
                    }
                    var size=mesh.bounds.size;
                    float ratio=Mathf.Max(size.y,size.z)/height;
                    Debug.Log($"VALLEY scale {mesh.name} {ratio:F3} height, bounds {size:F3}");
                    if(ratio<min || ratio>max) throw new Exception("Equipment size "+mesh.name);
                    held.GetComponent<MeshFilter>().sharedMesh=mesh;
                    held.transform.localPosition=body.transform.TransformPoint(fishing ? rig.Grip : rig.ToolGrip);
                    held.transform.localRotation=body.transform.rotation*(fishing || mesh==spear ?
                        Quaternion.identity : Quaternion.Euler(34,0,0));
                    camera.Render();
                    RenderTexture.active=target;
                    pixels.ReadPixels(new Rect(0,0,720,520),0,0);
                    File.WriteAllBytes(Path.Combine(folder,mesh.name+".png"),pixels.EncodeToPNG());
                }
                Show(flintPick,.25f,.37f);
                Show(pickaxe,.37f,.55f);
                Show(axe,.35f,.55f);
                Show(hammer,.18f,.31f);
                Show(hoe,.45f,.72f);
                Show(sickle,.2f,.34f);
                Show(rod,1,1.6f);
                Show(spear,1.3f,1.9f);
            }
            finally
            {
                RenderTexture.active=active;
                camera.targetTexture=null;
                Destroy(target); Destroy(pixels); Destroy(root); Destroy(rig.Skin); Destroy(spear);
            }
        }

        internal bool SampleResidents;
        internal double ResidentMilliseconds;
        internal int PoseRequests;
        partial void CountResidentPose() => PoseRequests++;
        double residentStart;
        partial void BeginResidentSample()
        {
            PoseRequests=0;
            if(SampleResidents) residentStart=Time.realtimeSinceStartupAsDouble;
        }
        partial void EndResidentSample()
        {
            if(SampleResidents) ResidentMilliseconds=(Time.realtimeSinceStartupAsDouble-residentStart)*1000;
        }
    }

    public sealed partial class ValleyGame
    {
        ProofAction CheckFishingHands(int step)
        {
            if(step<=2) return CheckMeadow(step);
            if(step==3)
            {
                GuestAction("Actions");
                GuestAction("Gather");
                GuestAction("Fish");
                var runa=town.Workers[town.Player];
                for(int i=0;i<600 && runa.Timer>=156;i++) Advance(.05f);
                if(runa.Task!=Work.Fishing || runa.Timer>=156) throw new Exception("Reach riverbank");
                framingResident=false;
                world.Focus(runa.X+.44f,runa.Z);
                world.Size=zoom=Mathf.Max(1.13f,1.05f/Aspect);
            }
            else world.Turn(1,true);
            Advance(.3f);
            Shot("Cast"+world.Bearing);
            if(step==6) world.CheckEquipment(folder);
            return ProofAction.Hold;
        }

        ProofAction CheckResidentCost(int step)
        {
            int frameInView=(step-1)%65;
            if(step<=130 && frameInView==0)
            {
                StartValley(null,Town.CrowdedValley());
                world.Size=zoom=step==1 ? 12 : 2;
                world.SampleResidents=true;
            }
            if(step<=130)
            {
                Advance(.05f);
                if(frameInView>=5)
                    Debug.Log($"VALLEY animation zoom={zoom} ms={world.ResidentMilliseconds:F4} poses={world.PoseRequests}");
                if(step==130 && world.PoseRequests>=town.Workers.Count)
                    throw new InvalidOperationException("Close view still poses the entire village");
                if(frameInView==64) Shot(step==65 ? "Village" : "Close");
            }
            else if(step==131)
            {
                world.Turn(1);
                world.Size=zoom=12;
                Advance(.05f);
                Shot("Return");
            }
            return ProofAction.Hold;
        }

        Mesh PosedMesh(Transform part)
        {
            if(!part.TryGetComponent<SkinnedMeshRenderer>(out var skin))
                return part.GetComponent<MeshFilter>().sharedMesh;
            var baked=new Mesh {name=skin.sharedMesh.name};
            Destroy(baked); // Available until end of frame.
            skin.BakeMesh(baked);
            baked.RecalculateBounds();
            return baked;
        }

        void CheckWalker(int face,string name,ResidentRig reference)
        {
            var skin=new GameObject(name).AddComponent<SkinnedMeshRenderer>();
            var walker=new ResidentRig(face,name,skin);
            try
            {
                void Compare(float cycle,float walk,Good cargo,float strike)
                {
                    var hold=cargo==Good.Log ? ResidentRig.Hold.Timber : ResidentRig.Hold.Ordinary;
                    reference.Pose(cycle,walk,cargo,strike,hold:hold);
                    walker.Pose(cycle,walk,cargo,strike,hold:hold);
                    var expected=reference.Skin.vertices;
                    var actual=PosedMesh(skin.transform).vertices;
                    if(expected.Length!=actual.Length || reference.Grip!=walker.Grip)
                        throw new Exception(name+" lost mesh or grip");
                    for(int i=0;i<expected.Length;i++)
                        if(!skin.localBounds.Contains(actual[i]) || Vector3.Distance(expected[i],actual[i])>.0001f)
                            throw new Exception(name+" invalid skinned vertex "+i);
                }
                Compare(0,0,Good.None,0);
                Compare(.32f,1,Good.None,0);
                Compare(0,0,Good.None,.95f);
                Compare(.25f,1,Good.Log,0);
            }
            finally
            {
                Destroy(skin.gameObject);
                Destroy(walker.Skin);
            }
        }

        // All designs at the same scale and light.
        void CheckCast()
        {
            if(ResidentRig.Cast.Length!=Town.BaseResidents+3 || ResidentRig.Cast[Worker.HeroFace].asset!="Runa" ||
                ResidentRig.Cast[Worker.AstridFace].asset!="Astrid") throw new Exception("Resident identity");
            const int width=384,height=600;
            var body=new GameObject("Cast study",typeof(MeshFilter),typeof(MeshRenderer));
            var camera=new GameObject("Cast camera").AddComponent<Camera>();
            var colour=ResidentRig.Cloth();
            var target=new RenderTexture(width,height,24) { antiAliasing=4 };
            var pixels=new Texture2D(width,height,TextureFormat.RGB24,false);
            var active=RenderTexture.active;
            try
            {
                body.layer=30;
                body.GetComponent<MeshRenderer>().sharedMaterial=colour;
                body.transform.position=Vector3.up*100;
                camera.enabled=false;
                camera.cullingMask=1<<body.layer;
                camera.clearFlags=CameraClearFlags.SolidColor;
                camera.backgroundColor=new Color(.91f,.875f,.78f);
                camera.orthographic=true;
                camera.orthographicSize=.65f;
                camera.nearClipPlane=.1f;
                camera.farClipPlane=4;
                camera.transform.rotation=Quaternion.Euler(9,158,0);
                camera.transform.position=body.transform.position+Vector3.up*.56f-camera.transform.forward*2;
                camera.targetTexture=target;
                for(int face=0;face<ResidentRig.Cast.Length;face++)
                foreach(string name in Town.ResidentFace(face) ? Town.Neighbours(face) : new[]{ResidentRig.Cast[face].asset})
                {
                    var rig=new ResidentRig(face,name);
                    try
                    {
                        rig.Pose(0,0,Good.None,0);
                        var bounds=rig.Skin.bounds;
                        if(rig.Skin.vertexCount>12000 || bounds.size.z<.2f || bounds.size.y<.85f ||
                            bounds.size.y>1.3f || Mathf.Abs(bounds.min.y)>.03f)
                            throw new Exception(name+" invalid cast mesh "+rig.Skin.vertexCount+" "+bounds);
                        body.GetComponent<MeshFilter>().sharedMesh=rig.Skin;
                        camera.Render();
                        RenderTexture.active=target;
                        pixels.ReadPixels(new Rect(0,0,width,height),0,0);
                        File.WriteAllBytes(Path.Combine(folder,"Cast-"+name+".png"),pixels.EncodeToPNG());
                        if(face!=Worker.HeroFace) CheckWalker(face,name,rig);
                        rig.Pose(.25f,1,Good.Log,0);
                        var vertices=rig.Skin.vertices;
                        var expected=new Bounds(vertices[0],Vector3.zero);
                        foreach(var vertex in vertices) expected.Encapsulate(vertex);
                        var actual=rig.Skin.bounds;
                        if(Vector3.Distance(expected.min,actual.min)>1e-5f ||
                            Vector3.Distance(expected.max,actual.max)>1e-5f)
                            throw new Exception(name+" stale pose bounds "+actual+" expected "+expected);
                        if(rig.Grip.z<.2f) throw new Exception(name+" lost grip");
                    }
                    finally { Destroy(rig.Skin); }
                }
                Debug.Log("VALLEY resident pool, bounds and grip passed");
            }
            finally
            {
                RenderTexture.active=active;
                camera.targetTexture=null;
                body.SetActive(false);
                Destroy(target); Destroy(pixels); Destroy(colour); Destroy(body); Destroy(camera.gameObject);
            }
        }
    }
}
#endif
