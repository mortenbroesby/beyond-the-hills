using System.IO;
using Hills;
using UnityEngine;
using static UnityEngine.Object;

// Run with -batchmode -executeMethod FisherHutProof.Capture and graphics enabled.
public static class FisherHutProof
{
    public static void Capture()
    {
        const int size=640;
        var sheet=new Texture2D(size*2,size*2,TextureFormat.RGB24,false);
        var target=RenderTexture.GetTemporary(size,size,24,RenderTextureFormat.ARGB32);
        var previous=RenderTexture.active;
        var view=new GameObject("Fisher study").AddComponent<Camera>();
        var hut=new GameObject("Fisher hut",typeof(MeshFilter),typeof(MeshRenderer));
        var surface=new Material(Resources.Load<Shader>("ValleySolid"));
        Mesh model=null;
        try
        {
            surface.SetFloat("_Hall",1);
            hut.GetComponent<MeshRenderer>().sharedMaterial=surface;
            hut.layer=30;
            view.cullingMask=1<<hut.layer;
            view.targetTexture=target;
            view.clearFlags=CameraClearFlags.SolidColor;
            view.backgroundColor=new Color(.32f,.41f,.37f);
            view.orthographic=true;
            view.orthographicSize=1.94f;
            int last=0;
            for(int stage=0;stage<=4;stage++)
            {
                DestroyImmediate(model);
                model=stage==4 ? FisherHutModel.Build() : FisherHutModel.Build(stage);
                var b=model.bounds;
                if(model.vertexCount<=last || model.colors.Length!=model.vertexCount ||
                    b.min.x< -1.5f || b.max.x>1.5f || b.min.z< -.5f || b.max.z>1.5f)
                    throw new System.Exception($"Stage {stage}: {model.vertexCount} vertices, {b}");
                last=model.vertexCount;
                Debug.Log($"Fisher hut {stage}: {last} vertices, {b}");
            }
            hut.GetComponent<MeshFilter>().sharedMesh=model;
            for(int i=0;i<4;i++)
            {
                view.transform.rotation=Quaternion.Euler(30,90*i-45,0);
                view.transform.position=new Vector3(0,1,.5f)-view.transform.forward*8;
                view.Render();
                RenderTexture.active=target;
                sheet.ReadPixels(new Rect(0,0,size,size),size*(i%2),size*(1-i/2));
            }
            File.WriteAllBytes("captures/FisherHut.jpg",sheet.EncodeToJPG(94));
        }
        finally
        {
            RenderTexture.active=previous;
            DestroyImmediate(view.gameObject);
            DestroyImmediate(hut);
            DestroyImmediate(surface);
            DestroyImmediate(model);
            DestroyImmediate(sheet);
            RenderTexture.ReleaseTemporary(target);
        }
    }
}
