using System.Collections.Generic;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        // A 128-point study icon at phone density can span 288 pixels.
        static int PortraitPixels => Mathf.Min(Screen.width/390f,Screen.height/560f)>1.5f ? 288 : 192;
        readonly Dictionary<(Kind?,int,int,bool),RenderTexture> buildPictures=new();
        Material catalogueSurface,unavailable;
        readonly Dictionary<RenderTexture,RenderTexture> lockedPictures=new();

        internal RenderTexture BuildChoice(Kind? project)
        {
            var picture=BuildPortrait(project);
            return project.HasValue && !town.Unlocked(project.Value)
                ? LockedPicture(picture) : picture;
        }

        internal RenderTexture LockedPicture(RenderTexture source)
        {
            if(lockedPictures.TryGetValue(source,out var picture) && picture.IsCreated()) return picture;
            if(!picture) picture=Keep(new RenderTexture(PortraitPixels,PortraitPixels,0));
            if(!unavailable) unavailable=Keep(new Material(Resources.Load<Shader>("Unavailable")));
            var previous=RenderTexture.active;
            try { Graphics.Blit(source,picture,unavailable); }
            finally { RenderTexture.active=previous; }
            lockedPictures[source]=picture;
            return picture;
        }

        // Use the same finished geometry as placement. The catalogue has no
        // selected site yet, so show the inland mill.
        internal RenderTexture BuildPortrait(Kind? project,int x=0,int z=0,int facing=0,bool greenShingles=false)
        {
            int style=project==Kind.Sawmill ? town.MillBank(x,z,facing) : 0;
            var key=(project,style,facing,greenShingles);
            if(buildPictures.TryGetValue(key,out var picture) && picture.IsCreated()) return picture;

            var model=project.HasValue ? Structure(project.Value,x,z,4,facing,greenShingles:greenShingles) : Span("Bridge portrait",0,3);
            return buildPictures[key]=RenderStudy(model,new Vector3(
                project==Kind.LoftHouse || (project==Kind.Sawmill && style>0) ? -1 : 1,-1,1),PortraitPixels,picture);
        }

        readonly Mesh[] benchMeshes=new Mesh[4];
        readonly RenderTexture[] samples=new RenderTexture[4];

        Mesh Sample(int i)
        {
            if(!benchMeshes[i]) benchMeshes[i]=i switch
            {
                0=>copperLoad,
                1=>Keep(new BuildingModel().CopperBar()),
                2=>Keep(new BuildingModel().WireReel()),
                _=>Keep(new BuildingModel().WoodenGear())
            };
            return benchMeshes[i];
        }

        // Share a single large target across the four close-ups on dense displays.
        RenderTexture detailPicture;
        int detailIndex=-1;

        internal RenderTexture BenchPicture(int i,bool detail=false)
        {
            var cached=detail ? detailPicture : samples[i];
            if(cached && cached.IsCreated() && (!detail || detailIndex==i)) return cached;
            var piece=Draw("Hall sample",Sample(i),solidSurface).transform;
            var direction=new Vector3(.56f,i==3 ? -1.65f : -.72f,1);
            var picture=RenderStudy(piece,direction,detail ? 1024 : 512,cached,true);
            if(!detail) return samples[i]=picture;
            detailIndex=i;
            return detailPicture=picture;
        }

        RenderTexture RenderStudy(Transform model,Vector3 direction,int pixels,RenderTexture picture,bool mip=false)
        {
            var camera=new GameObject("Build portrait").AddComponent<Camera>();
            camera.enabled=false;
            var previous=RenderTexture.active;
            try
            {
                const int layer=30; // Same isolated layer used for the hero portrait.
                camera.cullingMask=1<<layer;
                camera.orthographic=true;
                camera.clearFlags=CameraClearFlags.SolidColor;
                camera.backgroundColor=Color.clear;
                camera.nearClipPlane=.1f;
                camera.farClipPlane=32;
                camera.transform.rotation=Quaternion.LookRotation(direction);
                // No discovery mask, resident cutaway or night lighting in the menu.
                if(!catalogueSurface) catalogueSurface=Keep(new Material(solidSurface.shader));
                var bounds=new Bounds();
                bool first=true;
                var vertices=new List<Vector3>();
                foreach(var part in model.GetComponentsInChildren<MeshRenderer>())
                {
                    if(part.sharedMaterial!=solidSurface) continue;
                    part.gameObject.layer=layer;
                    part.sharedMaterial=catalogueSurface;
                    var local=camera.transform.worldToLocalMatrix*part.transform.localToWorldMatrix;
                    part.GetComponent<MeshFilter>().sharedMesh.GetVertices(vertices);
                    foreach(var vertex in vertices)
                    {
                        Vector3 point=local.MultiplyPoint3x4(vertex);
                        if(first) { bounds.center=point; first=false; }
                        else bounds.Encapsulate(point);
                    }
                }
                camera.transform.position=camera.transform.rotation*(bounds.center-Vector3.forward*16);
                camera.orthographicSize=Mathf.Max(bounds.extents.x,bounds.extents.y)*1.06f;
                if(!picture) picture=Keep(new RenderTexture(pixels,pixels,16)
                    { useMipMap=mip, filterMode=mip ? FilterMode.Trilinear : FilterMode.Bilinear });
                camera.targetTexture=picture;
                camera.Render();
                return picture;
            }
            finally
            {
                RenderTexture.active=previous;
                camera.targetTexture=null;
                model.gameObject.SetActive(false);
                Destroy(model.gameObject);
                Destroy(camera.gameObject);
            }
        }
    }
}
