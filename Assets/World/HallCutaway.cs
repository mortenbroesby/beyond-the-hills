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
        // Keep the exterior wall span, even on a diagonal approach.
        const float OverviewUnit=.49f;
        float CutawayUnit => BuildingModel.VillageHall(layout) ? BuildingModel.HallSpan/(2*HalfWidth) : OverviewUnit;
        MeshRenderer softValley;
        float hallBearing,hallExtent;
        Vector2 hallAnchor;
        Vector3 roomOrigin,thresholdFeet,approachOffset;
        Vector3 WalkingPoint(int cell) => cell==layout.Door && BuildingModel.VillageHall(layout) && roomWalker.gameObject.activeSelf ? thresholdFeet : RoomPoint(cell);
#if VALLEY_PROOF
        public bool LiveValleyVisible => hallView && hallView.enabled && !hallImage &&
            inside.clearFlags==(opening==1 ? CameraClearFlags.Depth : CameraClearFlags.Nothing) && !hallGround.enabled &&
            outsideShell.Count>0 && outsideVisitor.Count>0;
        internal bool DoorwayScreened => byDoor.Count!=0;
        internal float HallCornerError
        {
            get
            {
                var corner=shellRoot.TransformPoint(new Vector3(BuildingModel.HallSpan*.5f,BuildingModel.HallFloor,BuildingModel.HallSill));
                var sill=interior.TransformPoint(new Vector3(HalfWidth,0,-HalfDepth));
                return Vector2.Distance(hallView.WorldToScreenPoint(corner),inside.WorldToScreenPoint(sill));
            }
        }
        internal void CheckHallLogs(int expected)
        {
            foreach(var rack in hallCradles)
            {
                var point=inside.WorldToViewportPoint(rack.bounds.center);
                if(point.x<0 || point.x>1 || point.y<0 || point.y>1)
                    throw new System.Exception($"Rack outside inspection {point}");
            }
            int active=0;
            foreach(var log in hallLogs) if(log && log.gameObject.activeInHierarchy) active++;
            if(active!=expected || opening!=1) throw new System.Exception($"Visible hall logs {active}/{expected} reveal {opening}");
        }
        internal Vector3 IndoorFeet => roomWalker.localPosition/roomWalker.localScale.y;
        internal void CheckIndoorStep(Vector3 start,float seconds)
        {
            var change=IndoorFeet-start;
            float distance=new Vector2(change.x,change.z).magnitude;
            float height=roomRig.Skin.bounds.size.y;
            float lid=(StandLift(Furnishing.Chest)+chestMesh.bounds.max.y*PieceScale(Furnishing.Chest).y)/roomWalker.localScale.y;
            Debug.Log($"VALLEY {layout.House.Kind} walk {distance/seconds} visitor {height} chest {lid}");
            if(lid<height*.29f || lid>height*.41f) throw new System.Exception("Chest out of reach");
            if(BuildingModel.VillageHall(layout))
            {
                float door=roomWalls[2].localScale.y*BuildingModel.InsideLeafHeight*CutawayUnit;
                if(Abs(door-BuildingModel.HallDoorHeight)>.001f || door<height*1.12f || door>height*1.36f)
                    throw new System.Exception("Hall door clearance "+door);
            }
            if(Abs(distance-Town.WalkingTilesPerSecond*seconds)>.003f)
                throw new System.Exception("Indoor walking distance "+distance);
        }
        internal float HallFootHeight => BuildingModel.HallFloor+roomWalker.localPosition.y*CutawayUnit;
        public Vector2 VisitorPixel => inside.WorldToScreenPoint(roomWalker.position);
        public float RoomViewSize => inside.orthographicSize/roomWalker.localScale.y;
#endif
        Site framedHall;
        bool hallNight;
        readonly List<GameObject> hiddenForHall=new();

        readonly MeshRenderer[] hallCradles=new MeshRenderer[2];
        readonly Transform[] hallLogs=new Transform[16];
        int visibleHallLogs;

        // Follow a short ramp across the three treads. The visitor is upright
        // and reaches board height before the first indoor cell.
        Vector3 RoomStride(Vector3 target,float distance)
        {
            var here=roomWalker.localPosition;
            if(BuildingModel.VillageHall(layout) && thresholdFeet.y!=0)
            {
                float start=thresholdFeet.z*CutawayUnit+BuildingModel.HallCentre;
                float low=Max(start,BuildingModel.FirstTread-.06f);
                float high=BuildingModel.FirstTread+3*BuildingModel.TreadRun;
                if(low<high)
                {
                    target.y=here.y;
                    var next=Vector3.MoveTowards(here,target,distance);
                    float z=next.z*CutawayUnit+BuildingModel.HallCentre;
                    next.y=Lerp(thresholdFeet.y,0,InverseLerp(low,high,z));
                    return next;
                }
            }
            return Vector3.MoveTowards(here,target,distance);
        }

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
                    rack.transform.localScale=new Vector3(1.12f,1.26f,1.26f);
                    rack.transform.localPosition=new Vector3((i==0 ? -1 : 1)*(HalfWidth-.36f),0,1.12f-HalfDepth);
                }
                for(int i=0;i<hallLogs.Length;i++)
                {
                    var part=hallLogs[i]=Draw("Log",log,equipment,hallCradles[1-i%2].transform).transform;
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

        // A personal visit keeps the valley rendering behind the room. Suppress
        // just the shell and the outdoor copy of the visitor, without deactivating
        // machinery, audio or the objects that track their work.
        readonly List<Renderer> outsideShell=new(),outsideVisitor=new();
        Transform shellRoot,visitorRoot;

        static void SetHiddenRoot(List<Renderer> parts,ref Transform current,Transform next)
        {
            if(ReferenceEquals(current,next)) return;
            foreach(var part in parts) if(part) part.forceRenderingOff=false;
            parts.Clear();
            current=next;
            if(!next) return;
            next.GetComponentsInChildren(true,parts);
            foreach(var part in parts) part.forceRenderingOff=true;
        }

        // A body standing just beyond the sill can project over the boards.
        // Suppress the whole figure and its load together, without stopping work.
        readonly List<Renderer> byDoor=new(),figureParts=new();

        void ClearDoorway()
        {
            foreach(var part in byDoor) if(part) part.forceRenderingOff=false;
            byDoor.Clear();
            if(opening<.5f) return;
            var inverse=Quaternion.Inverse(doorFacing);
            float across=HalfWidth*CutawayUnit+.32f,along=HalfDepth*CutawayUnit+.55f;
            void Check(Transform root)
            {
                if(!root || root.parent==interior || !root.gameObject.activeInHierarchy) return;
                var p=inverse*(root.position-roomOrigin);
                if((Abs(p.x)>across || Abs(p.z)>along) &&
                    (p-thresholdFeet*CutawayUnit).sqrMagnitude>1.8f*1.8f) return;
                root.GetComponentsInChildren(false,figureParts);
                foreach(var part in figureParts)
                {
                    if(part.forceRenderingOff) continue;
                    part.forceRenderingOff=true;
                    byDoor.Add(part);
                }
                figureParts.Clear();
            }
            for(int i=0;i<walkers.Count;i++)
                if(i!=town.Controlled) Check(walkers[i].Root);
            foreach(var child in young) Check(child);
        }

        float opening,roofHeight;
        bool closing;
        Quaternion doorFacing;
        MaterialPropertyBlock sillProps;
        static readonly int Sill=Shader.PropertyToID("_Sill");
#if VALLEY_PROOF
        internal float DoorOpening => opening;
#endif

        void Shell(float amount)
        {
            // Keep the roof depth through the cut. At rest no outdoor silhouette should eat into the floor.
            inside.clearFlags=opening==1 ? CameraClearFlags.Depth : CameraClearFlags.Nothing;
            softValley.enabled=amount>0;
            softValley.sharedMaterial.SetFloat("_Focus",amount);
            if(!shellRoot) return;
            foreach(var part in outsideShell)
            {
                if(!part) continue;
                part.forceRenderingOff=amount>=1 || amount>0 && part.sharedMaterial!=solidSurface;
                if(part.sharedMaterial!=solidSurface) continue;
                part.GetPropertyBlock(sillProps);
                sillProps.SetVector(Sill,new Vector4(amount,shellRoot.position.y,roofHeight,0));
                part.SetPropertyBlock(sillProps);
            }
        }

        public void StepSill(float elapsed,bool reduced)
        {
            if(!shellRoot && !closing) return;
            if(closing && !View.enabled)
            {
                ShowOutside();
                View.enabled=false;
                return;
            }
            float target=closing ? 0 : 1;
            if(opening==target && !closing)
            {
                ClearDoorway();
                return;
            }
            opening=reduced ? target : MoveTowards(opening,target,elapsed/.26f);
            Shell(SmoothStep(0,1,opening));
            ClearDoorway();
            if(!closing) return;
            if(opening==0 || !shellRoot)
            {
                ShowOutside();
                return;
            }
            // Keep the empty cutaway on its plot while the outdoor camera and
            // visitor are already free to move away.
            var inverse=Quaternion.Inverse(doorFacing);
            var centre=View.transform.position+View.transform.forward*105;
            var focus=inverse*(centre-roomOrigin)/CutawayUnit;
            inside.transform.rotation=inverse*View.transform.rotation;
            inside.transform.localPosition=focus-inside.transform.forward*12;
            inside.orthographicSize=Size/CutawayUnit;
            FitBackdrop(softValley);
        }

        void LiveApproach(RoomVisit room,Vector3 focus,Quaternion facing)
        {
            var rotation=facing*inside.transform.rotation;
            var centre=roomOrigin+facing*focus*CutawayUnit;
            const float distance=105;
            hallView.transform.SetPositionAndRotation(centre-rotation*Vector3.forward*distance,rotation);
            hallView.orthographicSize=inside.orthographicSize*CutawayUnit;
            FitBackdrop(softValley);
            hallView.depth=inside.depth-1;
            hallView.enabled=true;
            // Preserve foreground depth. Both orthographic cameras must map each
            // metre to the same depth, with the boards just clear of the grass.
            float clearance=BuildingModel.VillageHall(room) ? .005f : .32f;
            float offset=12-(distance-clearance)/CutawayUnit;
            inside.nearClipPlane=offset+hallView.nearClipPlane/CutawayUnit;
            inside.farClipPlane=offset+hallView.farClipPlane/CutawayUnit;

            int index=town.Sites.IndexOf(room.House);
            var shell=index>=0 && index<houses.Count ? houses[index] : null;
            if(!ReferenceEquals(shellRoot,shell))
            {
                SetHiddenRoot(outsideShell,ref shellRoot,shell);
                roofHeight=1;
                foreach(var part in outsideShell)
                    if(part) roofHeight=Max(roofHeight,part.bounds.max.y-shell.position.y+.5f);
                Shell(SmoothStep(0,1,opening));
            }
            SetHiddenRoot(outsideVisitor,ref visitorRoot,
                town.Controlled>=0 && town.Controlled<walkers.Count ? walkers[town.Controlled].Root : null);
        }

        void FitBackdrop(MeshRenderer backdrop)
        {
            float h=inside.orthographicSize,w=h*inside.aspect;
            backdrop.transform.localPosition=new Vector3(-w,-h,21);
            backdrop.transform.localScale=new Vector3(2*w,2*h,1);
            if(backdrop==softValley)
            {
                // In camera space the quad and doorway share the same room units, even during exit.
                var door=inside.transform.InverseTransformPoint(interior.TransformPoint(thresholdFeet));
                backdrop.sharedMaterial.SetVector("_Door",new Vector4(door.x,door.y,CutawayUnit,0));
            }
        }

        void FrameCutaway(RoomVisit room,bool inspectingRack)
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
                softValley=Draw("Outdoor focus",quad,Keep(new Material(Resources.Load<Shader>("OutdoorFocus"))),inside.transform);
                softValley.enabled=false;
                hallFire=DrawFire(roomWalls[1]).transform;
                hallFire.localPosition=new Vector3(0,.27f,-.345f);
                hallFire.localScale=new Vector3(.91f,.64f,1);
            }
            bool hall=BuildingModel.VillageHall(room);
            bool fitted=!hall && room.House.Kind!=Kind.Windmill;
            if(hall) ShowHallLogs();
            hallGround.enabled=!roomWalker.gameObject.activeSelf;
            hallFire.gameObject.SetActive(hall);
            boards.SetFloat("_Hall",hall ? (town.MoonUp ? 2 : 1) : 0);
            var camera=inside.transform;
            var facing=Quaternion.Euler(0,90f*room.House.Facing,0);
            if(roomWalker.gameObject.activeSelf)
            {
                // Express the player's valley zoom in room units. Keep the resident,
                // scenery and furnishings on one scale as the camera follows the feet.
                inside.orthographicSize=Size/CutawayUnit;
                float horizontal=Size*View.aspect*.6f;
                float x=Clamp(hallAnchor.x,-horizontal,horizontal);
                float y=Clamp(hallAnchor.y,-Size*.5f,Size*.5f);
                if(fitted)
                {
                    // Ease away from a panned approach without losing the walker near a side door.
                    var position=roomWalker.localPosition-Vector3.up*.6f;
                    float ease=SmoothStep(0,1,opening);
                    float limit=Size*inside.aspect*.38f;
                    x=Lerp(x,Clamp(Vector3.Dot(position,camera.right)*CutawayUnit,-limit,limit),ease);
                    y=Lerp(y,Clamp(Vector3.Dot(position,camera.up)*CutawayUnit,-Size*.36f,Size*.36f),ease);
                }
                var focus=roomWalker.localPosition-(camera.right*x+camera.up*y)/CutawayUnit;
                if(hall && inspectingRack)
                {
                    // Keep both ends of the stack above the transfer drawer, even in portrait.
                    // Size remains the player's walking zoom.
                    float reach=HalfWidth+1;
                    inside.orthographicSize=Max(reach/inside.aspect,reach);
                    focus=hallCradles[0].transform.localPosition;
                    focus.x=0;
                    focus.y=.5f;
                    focus-=camera.up*(inside.orthographicSize*.1f);
                }
                camera.localPosition=focus-camera.forward*12;
                LiveApproach(room,focus,facing);
                return;
            }

            // Village inspection retains its cached overview.
            if(hall) inside.orthographicSize=Max(6.14f,inside.orthographicSize);
            float h=inside.orthographicSize,w=h*inside.aspect;
            FitBackdrop(hallGround);
            float scale=Min(.5f,(fitted ? 128f : 768f)/Max(inside.pixelWidth,inside.pixelHeight));
            int width=Max(1,RoundToInt(inside.pixelWidth*scale)),height=Max(1,RoundToInt(inside.pixelHeight*scale));
            if(hallImage && (hallImage.width!=width || hallImage.height!=height)) ReleaseHallImage();
            if(hallImage && hallImage.IsCreated() && framedHall==room.House && hallExtent==h && hallBearing==roomYaw && hallNight==town.MoonUp) return;
            if(!hallImage)
            {
                hallImage=new RenderTexture(width,height,16) {name="Hall surroundings",filterMode=FilterMode.Bilinear};
                hallGround.sharedMaterial.mainTexture=hallImage;
            }
            var rotation=facing*inside.transform.rotation;
            var centre=Ground(room.House.X,room.House.Z)+facing*new Vector3(0,.12f,BuildingModel.HallCentre);
            var ground=hallGround.sharedMaterial;
            ground.SetFloat("_Shade",fitted ? 1 : 0);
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
            hallView.orthographicSize=h*OverviewUnit;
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
            if(!hallGround) return;
            hallView.enabled=false;
            inside.depth=0;
            inside.nearClipPlane=.3f;
            inside.farClipPlane=25;
            closing=false;
            opening=0;
            ClearDoorway();
            Shell(0);
            inside.clearFlags=CameraClearFlags.SolidColor;
            SetHiddenRoot(outsideShell,ref shellRoot,null);
            SetHiddenRoot(outsideVisitor,ref visitorRoot,null);
            foreach(var rack in hallCradles) if(rack) rack.gameObject.SetActive(false);
            hallGround.enabled=false;
            hallFire.gameObject.SetActive(false);
            boards.SetFloat("_Hall",0);
            ReleaseHallImage();
        }
    }
}
