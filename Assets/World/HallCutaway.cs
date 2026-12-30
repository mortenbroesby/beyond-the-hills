using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        Camera hallView;
        MeshRenderer hallGround;
        Transform hallFire;
        RenderTexture hallImage;
        float hallBearing;
        Site framedHall;

        // Photograph the approach only on entry or a change of view. The room still owns
        // all projection, picking and movement. Never run two cameras on idle frames.
        void FrameHall(RoomVisit room)
        {
            if(!BuildingModel.VillageHall(room)) { CloseHall(); return; }
            if(!hallView)
            {
                hallView=new GameObject("Hall approach").AddComponent<Camera>();
                hallView.enabled=false;
                hallView.transform.SetParent(transform,false);
                hallView.orthographic=true;
                hallView.farClipPlane=View.farClipPlane;
                hallView.clearFlags=CameraClearFlags.SolidColor;
                hallView.backgroundColor=new Color32(27,45,46,255);
                hallGround=Draw("Valley behind hall",quad,Keep(new Material(Resources.Load<Shader>("HallGround"))),inside.transform);
                hallFire=DrawFire(roomWalls[1]).transform;
                hallFire.localPosition=new Vector3(0,.27f,-.345f);
                hallFire.localScale=new Vector3(.91f,.64f,1);
            }
            hallGround.enabled=true;
            hallFire.gameObject.SetActive(true);
            boards.SetFloat("_Hall",1);
            float h=inside.orthographicSize,w=h*inside.aspect;
            hallGround.transform.localPosition=new Vector3(-w,-h,21);
            hallGround.transform.localScale=new Vector3(2*w,2*h,1);
            float scale=Min(.5f,768f/Max(inside.pixelWidth,inside.pixelHeight));
            int width=Max(1,RoundToInt(inside.pixelWidth*scale)),height=Max(1,RoundToInt(inside.pixelHeight*scale));
            if(hallImage && (hallImage.width!=width || hallImage.height!=height)) ReleaseHallImage();
            if(hallImage && hallImage.IsCreated() && framedHall==room.House && hallBearing==roomYaw) return;
            if(!hallImage)
            {
                hallImage=new RenderTexture(width,height,16) {name="Hall surroundings",filterMode=FilterMode.Bilinear};
                hallGround.sharedMaterial.mainTexture=hallImage;
            }
            var rotation=inside.transform.rotation;
            // Match the footprint centre and the street-level stone step.
            var centre=Ground(room.House.X,room.House.Z)+new Vector3(0,.12f,.54f);
            var ground=hallGround.sharedMaterial;
            var right=rotation*Vector3.right;
            var front=rotation*Vector3.forward;
            var up=rotation*Vector3.up;
            // Project the shadow of the stone foundation onto the village plane.
            var across=right*w;
            var along=(up-front*(up.y/front.y))*h;
            var offset=front*(-1.06f/front.y);
            ground.SetVector("_Across",new Vector4(across.x,across.z,offset.x,offset.z));
            ground.SetVector("_Along",new Vector4(along.x,along.z,HalfWidth,HalfDepth));
            hallView.transform.SetPositionAndRotation(centre-rotation*Vector3.forward*105,rotation);
            hallView.orthographicSize=h*.49f;
            hallView.targetTexture=hallImage;
            var roof=houses.Count>0 && houses[0] ? houses[0].gameObject : null;
            bool visible=roof && roof.activeSelf;
            try
            {
                if(visible) roof.SetActive(false);
                hallView.Render();
                hallBearing=roomYaw;
                framedHall=room.House;
            }
            finally
            {
                hallView.targetTexture=null;
                if(visible) roof.SetActive(true);
            }
        }

        void ReleaseHallImage()
        {
            if(!hallImage) return;
            if(hallGround) hallGround.sharedMaterial.mainTexture=null;
            hallImage.Release();
            Destroy(hallImage);
            hallImage=null;
            framedHall=null;
        }

        void CloseHall()
        {
            if(!hallGround || !hallGround.enabled) return;
            hallGround.enabled=false;
            hallFire.gameObject.SetActive(false);
            boards.SetFloat("_Hall",0);
            ReleaseHallImage();
        }
    }
}
