#if UNITY_STANDALONE_OSX && !VALLEY_PROFILE
using System;
using System.IO;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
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

        // All designs at the same scale and light.
        void CheckCast()
        {
            if(ResidentRig.Cast.Length!=Town.PopulationLimit+3 || ResidentRig.Cast[Worker.HeroFace].asset!="Runa" ||
                ResidentRig.Cast[Worker.AstridFace].asset!="Astrid") throw new Exception("Resident identity");
            const int width=384,height=600;
            var body=new GameObject("Cast study",typeof(MeshFilter),typeof(MeshRenderer));
            var camera=new GameObject("Cast camera").AddComponent<Camera>();
            var colour=new Material(Resources.Load<Shader>("Resident"));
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
                        rig.Pose(.25f,1,Good.Log,0);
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
