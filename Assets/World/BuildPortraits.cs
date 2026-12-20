using System.Collections.Generic;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        readonly Dictionary<(Kind?,int),RenderTexture> buildPictures=new();
        Material catalogueSurface;

        // Use the same finished geometry as placement. The catalogue has no
        // selected site yet, so show the inland mill and first cottage style.
        internal RenderTexture BuildPortrait(Kind? project,int x=0,int z=0)
        {
            int style=project==Kind.Cottage ? CottageStyle(x,z) :
                project==Kind.Sawmill ? town.MillBank(x,z) : 0;
            var key=(project,style);
            if(buildPictures.TryGetValue(key,out var picture) && picture.IsCreated()) return picture;

            var model=project.HasValue ? FinishedBuilding(project.Value,x,z) : Span("Bridge portrait",0,3);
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
                camera.transform.rotation=Quaternion.LookRotation(new Vector3(
                    project==Kind.Sawmill && style>0 ? -1 : 1,-1,1));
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
                if(!picture) picture=Keep(new RenderTexture(192,192,16));
                camera.targetTexture=picture;
                camera.Render();
                buildPictures[key]=picture;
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
