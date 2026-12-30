using System.Collections.Generic;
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
        const float CutawayUnit=.49f;
        float hallBearing,hallExtent;
        Vector2 hallAnchor;
        Vector3 approachFeet;
#if VALLEY_PROOF
        public float RoomViewSize => inside.orthographicSize/roomWalker.localScale.y;
#endif
        Site framedHall;
        bool hallNight;
        readonly List<GameObject> hiddenForHall=new();

        readonly MeshRenderer[] hallCradles=new MeshRenderer[2];
        readonly Transform[] hallLogs=new Transform[16];
        int visibleHallLogs;

        void ShowHallLogs()
        {
            if(!hallCradles[0])
            {
                var frame=Keep(new BuildingModel().HallCradle());
                var log=Keep(new BuildingModel().HallBillet());
                for(int i=0;i<hallCradles.Length;i++)
                {
                    var rack=hallCradles[i]=Draw("Log rack",frame,equipment,interior);
                    rack.transform.localRotation=Quaternion.Euler(0,90,0);
                    rack.transform.localPosition=new Vector3((i==0 ? -1 : 1)*(HalfWidth-.36f),0,1.12f-HalfDepth);
                }
                for(int i=0;i<hallLogs.Length;i++)
                {
                    var part=hallLogs[i]=Draw("Log",log,equipment,hallCradles[i%2].transform).transform;
                    part.localPosition=new Vector3(.016f*Sin(i*3.7f),.283f+.158f*(i/4),i%4<2 ? -.082f : .082f);
                    part.localRotation=Quaternion.Euler(37*i,0,0);
                    part.gameObject.SetActive(false);
                }
            }
            foreach(var rack in hallCradles)
                if(!rack.gameObject.activeSelf) rack.gameObject.SetActive(true);
            int count=Min(town.Available(Good.Log),hallLogs.Length);
            while(visibleHallLogs<count) hallLogs[visibleHallLogs++].gameObject.SetActive(true);
            while(visibleHallLogs>count) hallLogs[--visibleHallLogs].gameObject.SetActive(false);
        }

        public Vector2 HallRackPixel(int side) => inside.WorldToScreenPoint(hallCradles[side].bounds.center);

        public bool HitHallRack(Vector2 point)
        {
            var ray=inside.ScreenPointToRay(point);
            foreach(var rack in hallCradles)
                if(rack && rack.gameObject.activeInHierarchy && rack.bounds.IntersectRay(ray)) return true;
            return false;
        }

        void HideForHall(Transform root)
        {
            if(!root || !root.gameObject.activeSelf) return;
            hiddenForHall.Add(root.gameObject);
            root.gameObject.SetActive(false);
        }

        // Photograph the approach only on entry or a change of view. The room still owns
        // all projection, picking and movement. Never run two cameras on idle frames.
        void FrameCutaway(RoomVisit room)
        {
            if(!BuildingModel.Cutaway(room)) { CloseHall(); return; }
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
            bool hall=BuildingModel.VillageHall(room);
            if(hall) ShowHallLogs();
            hallGround.enabled=true;
            hallFire.gameObject.SetActive(hall);
            bool walking=roomWalker.gameObject.activeSelf;
            var camera=inside.transform;
            var origin=Vector3.up*.66f;
            var pan=Vector3.zero;
            if(walking)
            {
                // Express the player's valley zoom in room units. Keep the resident,
                // scenery and furnishings on one scale as the camera follows the feet.
                inside.orthographicSize=Size/CutawayUnit;
                float horizontal=Size*View.aspect*.6f;
                float x=Clamp(hallAnchor.x,-horizontal,horizontal);
                float y=Clamp(hallAnchor.y,-Size*.5f,Size*.5f);
                var focus=roomWalker.localPosition-(camera.right*x+camera.up*y)/CutawayUnit;
                camera.localPosition=focus-camera.forward*12;
                pan=Quaternion.Inverse(camera.localRotation)*(focus-origin);
            }
            else if(hall) inside.orthographicSize=Max(6.14f,inside.orthographicSize);
            boards.SetFloat("_Hall",hall ? (town.MoonUp ? 2 : 1) : 0);
            // Overscan in steps so walking and small zoom adjustments reuse the same image.
            float h=inside.orthographicSize;
            if(walking) h=Ceil((h+Max(Abs(pan.x)/inside.aspect,Abs(pan.y)))/4)*4;
            if(walking && hallImage && hallExtent>=h && hallExtent<=h*2) h=hallExtent;
            float w=h*inside.aspect;
            hallGround.transform.localPosition=new Vector3(-w-pan.x,-h-pan.y,21);
            hallGround.transform.localScale=new Vector3(2*w,2*h,1);
            // Retain the outdoor detail at walking zoom. Bound the render target
            // independently of the overscan so steps and pinches reuse its allocation.
            float scale=Min(walking ? 1f : .5f,(walking ? 1536f : 768f)/Max(inside.pixelWidth,inside.pixelHeight));
            int width=Max(1,RoundToInt(inside.pixelWidth*scale)),height=Max(1,RoundToInt(inside.pixelHeight*scale));
            if(hallImage && (hallImage.width!=width || hallImage.height!=height)) ReleaseHallImage();
            if(hallImage && hallImage.IsCreated() && framedHall==room.House && hallExtent==h && hallBearing==roomYaw && hallNight==town.MoonUp) return;
            if(!hallImage)
            {
                hallImage=new RenderTexture(width,height,16) {name="Hall surroundings",filterMode=FilterMode.Bilinear};
                hallGround.sharedMaterial.mainTexture=hallImage;
            }
            var facing=Quaternion.Euler(0,90f*room.House.Facing,0);
            var rotation=facing*inside.transform.rotation;
            // In walking view pin the room door to the actual approach, including
            // off-centre steps and slopes. Inspection uses the building centre.
            var centre=walking ? approachFeet+facing*(origin-RoomPoint(room.Door))*CutawayUnit :
                Ground(room.House.X,room.House.Z)+facing*new Vector3(0,.12f,.54f);
            var ground=hallGround.sharedMaterial;
            ground.SetFloat("_Walking",walking ? 1 : 0);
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
            hallView.orthographicSize=h*CutawayUnit;
            hallView.targetTexture=hallImage;
            try
            {
                // Capture scenery only. A frozen visitor can otherwise protrude
                // through the steps or duplicate the resident walking indoors.
                int index=town.Sites.IndexOf(room.House);
                if(index>=0 && index<houses.Count) HideForHall(houses[index]);
                foreach(var walker in walkers) HideForHall(walker.Root);
                foreach(var child in young) HideForHall(child);
                hallView.Render();
                hallNight=town.MoonUp;
                hallExtent=h;
                hallBearing=roomYaw;
                framedHall=room.House;
            }
            finally
            {
                hallView.targetTexture=null;
                foreach(var part in hiddenForHall) if(part) part.SetActive(true);
                hiddenForHall.Clear();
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
            foreach(var rack in hallCradles) if(rack) rack.gameObject.SetActive(false);
            hallGround.enabled=false;
            hallFire.gameObject.SetActive(false);
            boards.SetFloat("_Hall",0);
            ReleaseHallImage();
        }
    }
}
