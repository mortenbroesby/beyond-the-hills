#if VALLEY_PROOF
using System;
using System.IO;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        // Sample the visible skin against the flat underside, excluding Timber's
        // chamfered edges. Positive distance is air, negative is penetration.
        internal void CheckPlankContact(Worker worker,int frame)
        {
            var actor=walkers[town.Workers.IndexOf(worker)];
            if(actor.Resident!=worker || actor.Body is not SkinnedMeshRenderer body ||
                !actor.Solid.enabled || actor.Filter.sharedMesh!=plank)
                throw new System.Exception("Expected a visible fitted plank carrier");
            var baked=new Mesh();
            try
            {
                body.BakeMesh(baked);
                var vertices=baked.vertices;
                var weights=body.sharedMesh.boneWeights;
                var bounds=plank.bounds;
                var relative=actor.Solid.transform.worldToLocalMatrix*body.transform.localToWorldMatrix;
                float Gap(int wrist,bool fingers,Matrix4x4 toPlank)
                {
                    float top=float.NegativeInfinity;
                    for(int i=0;i<vertices.Length;i++)
                    {
                        // BindWalker sorts weights with the dominant bone first.
                        int offset=weights[i].boneIndex0-wrist;
                        if(fingers ? offset<1 || offset>10 : offset!=0) continue;
                        var p=toPlank.MultiplyPoint3x4(vertices[i]);
                        if(Mathf.Abs(p.z)>.09f || Mathf.Abs(p.x)>bounds.extents.x) continue;
                        top=Mathf.Max(top,p.y);
                    }
                    if(float.IsNegativeInfinity(top)) throw new System.Exception("No hand samples below plank");
                    return bounds.min.y-top;
                }
                string Hand(int wrist)
                {
                    float palm=Gap(wrist,false,relative);
                    float tips=Gap(wrist,true,relative);
                    var displaced=Matrix4x4.Translate(Vector3.down*.1f)*relative;
                    if(Mathf.Abs(Gap(wrist,false,displaced)-palm-.1f)>.0001f)
                        throw new System.Exception("Missed displaced palm");
                    if(Environment.GetEnvironmentVariable("VALLEY_VERIFY_SUPPORT")=="1" &&
                        (Mathf.Min(palm,tips)<-.005f || Mathf.Min(palm,tips)>.005f))
                        throw new Exception($"Unsupported or embedded hand {wrist} at {frame}: {palm:F5} {tips:F5}");
                    return $"{palm:F5} {tips:F5}";
                }
                Debug.Log($"PLANK {frame} {worker.Name} {worker.Task} {Hand(30)} {Hand(12)}");
            }
            finally { Destroy(baked); }
        }

        internal void CheckSpearGrip()
        {
            var wrist=ResidentRig.SampleArm(caveRig.Skin.vertices,.58f);
            if(Vector3.Distance(wrist,caveSpear.localPosition)>.04f)
                throw new Exception($"Spear slipped from palm {wrist} to {caveSpear.localPosition}");
        }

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
                void Show(Mesh mesh,float min,float max,string view=null,float thrust=0,float guard=0,float stride=0)
                {
                    bool fishing=mesh==rod;
                    if(mesh==spear)
                        rig.Pose(stride,stride==0 ? 0 : 1,Good.None,thrust,lift:guard,hold:ResidentRig.Hold.Spear);
                    else rig.Pose(0,0,fishing ? Good.Log : Good.None,fishing ? 0 : .56f,0,fishing ? 0 : 1,
                        hold:fishing ? ResidentRig.Hold.Rod : ResidentRig.Hold.Ordinary);
                    var pose=rig.Skin.vertices;
                    foreach(int side in new[]{-1,1})
                    {
                        var wrist=ResidentRig.SampleArm(pose,side*.58f);
                        float reach=Vector3.Distance(wrist,ResidentRig.SampleArm(pose,side*.81f))/height;
                        if(reach>.115f) throw new Exception($"{mesh.name} stretched hand {side}: {reach}");
                        if(fishing && side<0 && wrist.z>.12f) throw new Exception("Free hand reaching for cargo");
                        if((fishing || mesh==spear) && side>0 && Vector3.Distance(wrist,rig.ToolGrip)>.035f)
                            throw new Exception("Lost grip "+mesh.name);
                    }
                    var size=mesh.bounds.size;
                    float ratio=Mathf.Max(size.y,size.z)/height;
                    Debug.Log($"VALLEY scale {mesh.name} {ratio:F3} height, bounds {size:F3}");
                    if(ratio<min || ratio>max) throw new Exception("Equipment size "+mesh.name);
                    held.GetComponent<MeshFilter>().sharedMesh=mesh;
                    held.transform.localPosition=body.transform.TransformPoint(fishing ? rig.Grip : rig.ToolGrip);
                    held.transform.localRotation=body.transform.rotation*(mesh==spear ? rig.LoadRotation : fishing ?
                        Quaternion.identity : Quaternion.Euler(34,0,0));
                    camera.Render();
                    RenderTexture.active=target;
                    pixels.ReadPixels(new Rect(0,0,720,520),0,0);
                    File.WriteAllBytes(Path.Combine(folder,(view ?? mesh.name)+".png"),pixels.EncodeToPNG());
                }
                Show(flintPick,.25f,.37f);
                Show(pickaxe,.37f,.55f);
                Show(axe,.35f,.55f);
                Show(hammer,.18f,.31f);
                Show(hoe,.45f,.72f);
                Show(sickle,.2f,.34f);
                Show(rod,1,1.6f);
                Show(spear,1.3f,1.9f);
                float ready=rig.ToolGrip.z;
                Show(spear,1.3f,1.9f,"Stride",stride:.25f);
                Show(spear,1.3f,1.9f,"Guard",guard:1);
                Show(spear,1.3f,1.9f,"Extend",thrust:.5f);
                Show(spear,1.3f,1.9f,"Point",thrust:1);
                if(rig.ToolGrip.z<ready+.15f) throw new Exception("Spear hand did not extend");
                Show(spear,1.3f,1.9f,"Recover");
                if(Mathf.Abs(rig.ToolGrip.z-ready)>.001f) throw new Exception("Lost ready pose");
            }
            finally
            {
                RenderTexture.active=active;
                camera.targetTexture=null;
                Destroy(target); Destroy(pixels); Destroy(root); Destroy(rig.Skin); Destroy(spear);
            }
        }

        // Compare the actual skinned walker to the CPU pose used in interiors.
        internal void CheckFittedWalkers(string folder)
        {
            var root=new GameObject("Cast actions");
            var camera=root.AddComponent<Camera>();
            var target=new RenderTexture(560,600,24) {antiAliasing=4};
            var pixels=new Texture2D(560,600,TextureFormat.RGB24,false);
            var active=RenderTexture.active;
            var baked=new Mesh();
            try
            {
                camera.enabled=false;
                camera.orthographic=true;
                camera.orthographicSize=.68f;
                camera.targetTexture=target;
                camera.cullingMask=1<<30;
                camera.clearFlags=CameraClearFlags.SolidColor;
                camera.backgroundColor=new Color(.91f,.875f,.78f);
                // Camera.Render can reuse the first GPU deformation within a frame.
                // Render each freshly baked pose being compared below.
                var study=Draw("Pose",baked,figureKnit,root.transform);
                study.gameObject.layer=30;
                var prop=Draw("Work",log,figureWood,root.transform);
                prop.gameObject.layer=30;
                for(int face=0;face<ResidentRig.Cast.Length;face++)
                {
                    if(face==Worker.HeroFace) continue;
                    string name=ResidentRig.Cast[face].asset;
                    var model=DrawWalker(face,name,root.transform,out var body);
                    var skin=(SkinnedMeshRenderer)body;
                    body.enabled=false;
                    var cpu=new ResidentRig(face,name);
                    try
                    {
                        if(skin.bones.Length!=46) throw new Exception(name+" missing fitted skeleton");
                        void Study(string label,float cycle,float yaw,ResidentRig.Hold hold,float strike=0)
                        {
                            bool carry=hold==ResidentRig.Hold.Timber,build=hold==ResidentRig.Hold.Builder;
                            var turn=Quaternion.Euler(0,yaw,0);
                            study.transform.localPosition=new Vector3(0,-.565f,3);
                            study.transform.localRotation=turn;
                            foreach(var rig in new[]{cpu,model})
                                rig.Pose(cycle,build ? 0 : 1,carry ? Good.Log : Good.None,strike,lift:build ? 1 : 0,hold:hold,pitch:build ? -30+120*strike*strike : null);
                            skin.BakeMesh(baked);
                            var a=baked.vertices;
                            var b=cpu.Skin.vertices;
                            for(int i=0;i<a.Length;i++)
                                if(Vector3.Distance(a[i],b[i])>.001f)
                                    throw new Exception(name+" pose mismatch "+label+" "+i+" "+a[i]+" "+b[i]);
                            prop.enabled=carry || build;
                            prop.GetComponent<MeshFilter>().sharedMesh=carry ? log : hammer;
                            prop.transform.localPosition=study.transform.localPosition+turn*(carry ? model.Grip : model.ToolGrip);
                            prop.transform.localRotation=turn*(carry ? model.LoadRotation : Quaternion.Euler(-30+120*strike*strike,0,0));
                            camera.Render();
                            RenderTexture.active=target;
                            pixels.ReadPixels(new Rect(0,0,560,600),0,0);
                            File.WriteAllBytes(Path.Combine(folder,name+"-"+label+".png"),pixels.EncodeToPNG());
                        }
                        Study("Walk",.05f,100,ResidentRig.Hold.Ordinary);
                        Study("Turn",.45f,35,ResidentRig.Hold.Ordinary);
                        Study("Carry",.2f,138,ResidentRig.Hold.Timber);
                        Study("Raise",0,145,ResidentRig.Hold.Builder);
                        Study("Strike",0,100,ResidentRig.Hold.Builder,1);
                        var timer=System.Diagnostics.Stopwatch.StartNew();
                        for(int i=0;i<512;i++) model.Pose((i%32)/32f,1,Good.None,0);
                        timer.Stop();
                        long buffers=model.Skin.GetIndexCount(0)*2;
                        for(int i=0;i<model.Skin.vertexBufferCount;i++)
                            buffers+=model.Skin.GetVertexBufferStride(i)*model.Skin.vertexCount;
                        Debug.Log("VALLEY "+name+" 512 walker poses "+timer.Elapsed.TotalMilliseconds+
                            " ms, vertex and index bytes "+buffers);
                    }
                    finally
                    {
                        Destroy(cpu.Skin);
                    }
                }
            }
            finally
            {
                RenderTexture.active=active;
                camera.targetTexture=null;
                Destroy(baked); Destroy(target); Destroy(pixels); Destroy(root);
            }
        }

        internal void CheckPack(string folder,int tier)
        {
            var root=new GameObject("Trail pack fit");
            var camera=root.AddComponent<Camera>();
            var rig=DrawWalker(Worker.HeroFace,"Runa",root.transform,out var body);
            MeshFilter bag=null;
            var target=new RenderTexture(480,600,24) {antiAliasing=4};
            var pixels=new Texture2D(480,600,TextureFormat.RGB24,false);
            var active=RenderTexture.active;
            try
            {
                camera.enabled=false;
                camera.orthographic=true;
                camera.orthographicSize=.46f;
                camera.targetTexture=target;
                camera.cullingMask=1<<30;
                camera.clearFlags=CameraClearFlags.SolidColor;
                camera.backgroundColor=new Color(.91f,.875f,.78f);
                body.gameObject.layer=30;
                body.transform.localPosition=new Vector3(0,-.565f,3);
                void Study(string label,float yaw,float speed,float reach=0,float cycle=.3f)
                {
                    rig.Pose(cycle,Mathf.Clamp01(speed),Good.None,0,tend:reach,run:Mathf.Max(0,speed-1));
                    OutfitTraveller(rig,body.transform,ref bag);
                    bag.gameObject.layer=30;
                    if(bag.sharedMesh!=bags[tier] || Vector3.Distance(bag.transform.localPosition,
                        rig.PackPose.GetColumn(3))>.001f) throw new Exception("Pack attachment "+tier);
                    body.transform.localRotation=Quaternion.Euler(0,yaw,0);
                    camera.Render();
                    RenderTexture.active=target;
                    pixels.ReadPixels(new Rect(0,0,480,600),0,0);
                    File.WriteAllBytes(Path.Combine(folder,"Pack"+tier+label+".png"),pixels.EncodeToPNG());
                }
                Study("Rear",0,0);
                Study("Front",180,1);
                Study("Walk",90,1);
                Study("Run",-65,2);
                Study("Bend",90,0,1);
                if(tier==2)
                {
                    foreach(string clip in new[]{"Walk","Run"})
                    {
                        Vector3 previous=default,first=default;
                        float low=1,high=-1;
                        for(int i=0;i<=20;i++)
                        {
                            Study(clip+i.ToString("D2"),-70,clip=="Walk" ? 1 : 2,cycle:i/20f);
                            var basePoint=bag.transform.localPosition+bag.transform.localRotation*Vector3.down*.09f;
                            if(i==0) first=basePoint;
                            else if(Vector3.Distance(basePoint,previous)>.065f) throw new Exception(clip+" pack jump");
                            if(i==20 && Vector3.Distance(first,basePoint)>.0001f) throw new Exception(clip+" pack seam");
                            previous=basePoint;
                            low=Mathf.Min(low,basePoint.y);
                            high=Mathf.Max(high,basePoint.y);
                        }
                        Debug.Log("VALLEY "+clip+" pack travel "+(high-low));
                    }
                    rig.Pose(0,0,Good.None,0);
                    var stopped=rig.PackPose;
                    rig.Pose(.6f,0,Good.None,0);
                    if(rig.PackPose!=stopped) throw new Exception("Pack moved at rest");
                }
            }
            finally
            {
                RenderTexture.active=active;
                camera.targetTexture=null;
                Destroy(target); Destroy(pixels); Destroy(root);
            }
        }

        internal int PoseRequests;
        partial void BeginResidentSample() => PoseRequests=0;
        partial void CountResidentPose() => PoseRequests++;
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

        // All designs at the same scale and light.
        void CheckCast()
        {
            if(ResidentRig.Cast.Length!=Town.BaseResidents+3 || ResidentRig.Cast[Worker.HeroFace].asset!="Runa" ||
                ResidentRig.Cast[Worker.AstridFace].asset!="Astrid") throw new Exception("Resident identity");
            const int width=384,height=600;
            const int size=128, side=size*PortraitGrid;
            var sheet=new Texture2D(side,side,TextureFormat.RGB24,false);
            var portrait=new RenderTexture(size,size,24) { antiAliasing=4 };
            var used=new bool[PortraitGrid*PortraitGrid];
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
                camera.orthographic=true;
                camera.nearClipPlane=.1f;
                camera.farClipPlane=4;
                // Capture headshots directly from each posed mesh, including its wool dye.
                sheet.SetPixels32(new Color32[side*side]);
                void DrawPortrait(string name,int slot,Bounds bounds,bool host)
                {
                    int tile=PortraitTile(name,slot);
                    if(used[tile]) throw new Exception("Repeated portrait "+name);
                    used[tile]=true;
                    camera.targetTexture=portrait;
                    camera.backgroundColor=host ? new Color(.69f,.48f,.27f) : new Color(.36f,.51f,.54f);
                    camera.transform.rotation=Quaternion.Euler(3,host ? 198 : 164,0);
                    camera.orthographicSize=.131f*bounds.size.y;
                    camera.transform.position=body.transform.position+
                        Vector3.up*(bounds.max.y-.78f*camera.orthographicSize)-camera.transform.forward*2;
                    camera.Render();
                    RenderTexture.active=portrait;
                    int x=tile%PortraitGrid*size, y=tile/PortraitGrid*size;
                    sheet.ReadPixels(new Rect(0,0,size,size),x,y,false);
                    if(sheet.GetPixel(x+size/2,y+size/2)==sheet.GetPixel(x+2,y+size-3))
                        throw new Exception("Empty portrait "+name);
                }
                var heights=new System.Collections.Generic.Dictionary<string,float>();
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
                        heights[name]=bounds.size.y;
                        if(name==ResidentRig.Cast[face].asset)
                            Debug.Log("VALLEY height "+name+" "+bounds.size.y);
                        body.GetComponent<MeshFilter>().sharedMesh=rig.Skin;
                        DrawPortrait(name,face,bounds,false);
                        if(name is "Nils" or "Signe" or ResidentRig.EddaModel)
                            DrawPortrait(name==ResidentRig.EddaModel ? "Edda" : name,-1,bounds,true);

                        camera.backgroundColor=new Color(.91f,.875f,.78f);
                        camera.orthographicSize=.65f;
                        camera.transform.rotation=Quaternion.Euler(9,158,0);
                        camera.transform.position=body.transform.position+Vector3.up*.56f-camera.transform.forward*2;
                        camera.targetTexture=target;
                        camera.Render();
                        RenderTexture.active=target;
                        pixels.ReadPixels(new Rect(0,0,width,height),0,0);
                        File.WriteAllBytes(Path.Combine(folder,"Cast-"+name+".png"),pixels.EncodeToPNG());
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
                foreach(var design in ResidentRig.Cast)
                    if(Mathf.Abs(heights[design.asset]/heights["Runa"]-1)>.07f) throw new Exception(design.asset+" height vs Runa");
                File.WriteAllBytes(Path.Combine(folder,"FjordCast.png"),sheet.EncodeToPNG());
                Debug.Log("VALLEY resident pool, bounds and grip passed");
            }
            finally
            {
                RenderTexture.active=active;
                camera.targetTexture=null;
                body.SetActive(false);
                Destroy(sheet); Destroy(portrait);
                Destroy(target); Destroy(pixels); Destroy(colour); Destroy(body); Destroy(camera.gameObject);
            }
        }
    }
}
#endif
