using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        // Keep the outside camera at the approach point. This small stage is above its far plane.
        Transform interior,roomWalker;
        readonly int[] chestCells=new int[RoomVisit.Limit];
        Transform cover;
        readonly Transform[] stands=new Transform[RoomVisit.Limit];
        Mesh chestBox,storeBox,chestCover,storeCover;
        int moving=-1,movingCell=-1;
        internal float LidProgress { get; private set; }

        void ResetCover()
        {
            if(moving<0) return;
            var filter=furniture[moving].GetComponent<MeshFilter>();
            if(filter.sharedMesh==storeBox) filter.sharedMesh=storeMesh;
            if(filter.sharedMesh==chestBox) filter.sharedMesh=chestMesh;
            cover.gameObject.SetActive(false);
            moving=movingCell=-1;
            LidProgress=0;
        }

        internal void AnimateChest(int cell,float dt,bool reduced)
        {
            int target=cell<0 ? -1 : System.Array.IndexOf(chestCells,cell);
            if(moving>=0 && ((target>=0 && moving!=target) || chestCells[moving]!=movingCell))
                ResetCover();
            if(target>=0) { moving=target; movingCell=cell; }
            if(moving<0) return;
            float end=target>=0 ? 1 : 0;
            LidProgress=reduced ? end : MoveTowards(LidProgress,end,dt/.28f);
            if(LidProgress==0) { ResetCover(); return; }

            var piece=furniture[moving];
            var filter=piece.GetComponent<MeshFilter>();
            bool shared=filter.sharedMesh==storeMesh || filter.sharedMesh==storeBox;
            filter.sharedMesh=shared ? storeBox : chestBox;
            if(cover.parent!=piece) cover.SetParent(piece,false);
            cover.GetComponent<MeshFilter>().sharedMesh=shared ? storeCover : chestCover;
            cover.gameObject.SetActive(true);
            var tilt=Quaternion.Euler(SmoothStep(0,98,LidProgress),0,0);
            cover.localRotation=tilt;
            cover.localPosition=BuildingModel.ChestHinge-tilt*BuildingModel.ChestHinge;
        }

        readonly Transform[] furniture=new Transform[RoomVisit.Limit];
        readonly Vector4[] footprints=new Vector4[RoomVisit.Limit];
        Mesh storeMesh,chestMesh,bedMesh;
        readonly Transform[] roomWalls=new Transform[4];
        Camera inside;
        Material boards,equipment;
        ResidentRig roomRig;
        float stride,roomWeight;
        public Camera InteriorCamera(bool cave) => cave ? caveCamera : inside;

        RoomVisit layout;
        Transform floor,station;
        float HalfWidth => layout.Width*.25f;
        float HalfDepth => layout.Rows*.25f;
        Vector3 RoomPoint(int cell) => new Vector3(
            cell%layout.Width-(layout.Width-1)*.5f,0,(layout.Rows-1)*.5f-cell/layout.Width)*.5f;
        Vector3 CentreOfPiece(int cell,Furnishing item) =>
            RoomPoint(cell)+new Vector3(.25f,StandLift(item),item==Furnishing.Bed ? -.5f : 0);
        float StandLift(Furnishing item) => item!=Furnishing.Bed && BuildingModel.Cutaway(layout)
            ? BuildingModel.StandHeight*PieceScale(item).y : 0;
        public Vector2 RoomPixel(int cell) => inside.WorldToScreenPoint(interior.position+RoomPoint(cell));


        // A lid may project beyond its floor cells, especially against a cutaway wall.
        public int FurnitureCell(RoomVisit room,Vector2 pixel)
        {
            var ray=inside.ScreenPointToRay(pixel);
            int hit=-1;
            float closest=float.PositiveInfinity;
            for(int cell=0;cell<layout.Cells;cell++)
            {
                var item=room.ItemAt(cell);
                if(item==Furnishing.None) continue;
                // Other rooms retain their generous target around the smaller chest.
                bool small=item!=Furnishing.Bed && !BuildingModel.Cutaway(room);
                var bounds=small ?
                    new Bounds(new Vector3(0,.26f,0),new Vector3(.826f,.486f,.615f)) : item==Furnishing.Bed ? bedMesh.bounds : chestMesh.bounds;
                var scale=small ? Vector3.one*.76f : PieceScale(item);
                bounds.center=interior.position+CentreOfPiece(cell,item)+Vector3.Scale(bounds.center,scale);
                bounds.size=Vector3.Scale(bounds.size,scale);
                float lift=StandLift(item);
                bounds.center-=Vector3.up*(lift*.5f);
                bounds.size+=Vector3.up*lift;
                if(!bounds.IntersectRay(ray,out float distance) || distance>=closest) continue;
                hit=cell;
                closest=distance;
            }
            return hit;
        }

        Vector3 PieceScale(Furnishing item)
        {
            if(item==Furnishing.Bed) return Vector3.one;
            // Restore chest width relative to the visitor. Keep the hinge plane uniform
            // and the closed chest inside its single half-unit row.
            if(BuildingModel.Cutaway(layout)) return new Vector3(.49f,.396f,.396f)/CutawayUnit;
            return Vector3.one*.63f;
        }

        public Vector2 ChestLidPixel(int cell,float offset=0) => inside.WorldToScreenPoint(interior.position+
            CentreOfPiece(cell,Furnishing.Chest)+new Vector3(offset,chestMesh.bounds.max.y*PieceScale(Furnishing.Chest).y,0));

        public int FloorCell(Vector2 pixel)
        {
            var ray=inside.ScreenPointToRay(pixel);
            var p=ray.origin-interior.position;
            p-=ray.direction*(p.y/ray.direction.y);
            if(Abs(p.x)>=HalfWidth || Abs(p.z)>=HalfDepth) return -1;
            return FloorToInt((p.x+HalfWidth)*2)+layout.Width*FloorToInt((HalfDepth-p.z)*2);
        }

        void BuildRoom()
        {
            interior=new GameObject("Cottage interior").transform;
            interior.SetParent(transform,false);
            interior.position=Vector3.up*500;
            inside=new GameObject("Room camera").AddComponent<Camera>();
            inside.transform.SetParent(interior,false);
            inside.clearFlags=CameraClearFlags.SolidColor;
            inside.backgroundColor=Color.black;
            inside.orthographic=true;
            inside.farClipPlane=25;
            var timber=Keep(new Material(Resources.Load<Shader>("Cottage")));
            boards=Keep(new Material(timber));
            boards.EnableKeyword("FLOOR");
            floor=Draw("Room floor",null,boards,interior).transform;
            equipment=Keep(new Material(timber));
            equipment.EnableKeyword("EQUIPMENT");
            station=Draw("Work area",null,equipment,interior).transform;
            apparatus=Draw("Equipment",null,equipment,station).transform;
            drive=Draw("Moving part",null,equipment,apparatus).transform;
            for(int i=0;i<4;i++)
            {
                var wall=Draw("Timber wall",null,timber,interior).transform;
                wall.localRotation=Quaternion.Euler(0,i*90,0);
                roomWalls[i]=wall;
            }
            bedMesh=Keep(new BuildingModel().HouseholdBed());
            chestMesh=Keep(new BuildingModel().PersonalChest());
            storeMesh=Keep(new BuildingModel().PersonalChest(shared:true));
            chestBox=Keep(new BuildingModel().PersonalChest(boxOnly:true));
            storeBox=Keep(new BuildingModel().PersonalChest(shared:true,boxOnly:true));
            chestCover=Keep(new BuildingModel().MovingCover(false));
            storeCover=Keep(new BuildingModel().MovingCover(true));
            cover=Draw("Chest lid",chestCover,timber,interior).transform;
            cover.gameObject.SetActive(false);
            var stand=Keep(new BuildingModel().ChestStand());
            for(int i=0;i<furniture.Length;i++)
            {
                furniture[i]=Draw("Furniture",chestMesh,timber,interior).transform;
                stands[i]=Draw("Oak stand",stand,timber,furniture[i]).transform;
            }
            roomWalker=Draw("Visitor",null,Keep(ResidentRig.Cloth()),interior).transform;
        }

        // Keep only the current shell. Repeated visits never accumulate meshes.
        void SetModel(Transform part,Mesh model)
        {
            var filter=part.GetComponent<MeshFilter>();
            var old=filter.sharedMesh;
            if(old) { owned.Remove(old); Destroy(old); }
            filter.sharedMesh=model ? Keep(model) : null;
            part.gameObject.SetActive(model!=null);
        }

        public void FitRoom()
        {
            var room=layout;
            SetModel(floor,new BuildingModel().RoomFloor(room));
            SetModel(station,room.HasStation ? new BuildingModel().RoomStation(room) : null);
            station.localScale=BuildingModel.VillageHall(room) ? new Vector3(1.12f,1.56f,1) : Vector3.one;
            station.localPosition=Vector3.forward*(HalfDepth-1);
            boards.SetVector("_HalfSize",new Vector4(HalfWidth,HalfDepth,0,0));
            boards.SetFloat("_Station",room.HasStation ? 1 : 0);
            PrepareWork(room);
            for(int i=0;i<4;i++)
            {
                var wall=roomWalls[i];
                SetModel(wall,new BuildingModel().RoomWall(room,i));
                wall.gameObject.SetActive(Vector3.Dot(inside.transform.forward,wall.forward)>.0001f);
                wall.localScale=BuildingModel.VillageHall(room)
                    ? new Vector3(1,BuildingModel.HallDoorHeight/(BuildingModel.InsideLeafHeight*CutawayUnit),1)
                    : Vector3.one;
                wall.localPosition=wall.forward*(i%2==0 ? HalfDepth : HalfWidth);
            }
        }

        public void ShowRoom(Worker worker,RoomVisit room,bool reduced)
        {
            float resume=closing && worker!=null && room.House==layout.House ? opening : 0;
            if(closing) ShowOutside();
            if(!interior) BuildRoom();
            ResetCover();
            layout=room;
            FitRoom();
            interior.gameObject.SetActive(true);
            View.enabled=false;
            roomYaw=Yaw-(BuildingModel.Cutaway(room) ? 90f*room.House.Facing : 0);
            TurnRoom(0);
            roomWalker.gameObject.SetActive(worker!=null);
            if(worker!=null)
            {
                roomRig=new ResidentRig(worker.Face,worker.Name);
                roomWalker.GetComponent<MeshFilter>().sharedMesh=roomRig.Skin;
            }
            roomWalker.localRotation=Quaternion.LookRotation(Vector3.back);
            roomWalker.localScale=Vector3.one*(BuildingModel.Cutaway(room) ? 1/CutawayUnit : 1.23f);
            if(worker!=null && BuildingModel.Cutaway(room))
            {
                var feet=Feet(worker);
                var approachFeet=Ground(feet.x,feet.y);
                doorFacing=FacingRotation(room.House.Facing);
                roomOrigin=BuildingModel.VillageHall(room)
                    ? Ground(room.House.X,room.House.Z)+doorFacing*BuildingModel.HallDatum
                    : approachFeet-doorFacing*RoomPoint(room.Feet)*CutawayUnit;
                thresholdFeet=Quaternion.Inverse(doorFacing)*(approachFeet-roomOrigin)/CutawayUnit;
                // Enter can also be chosen from beside or behind the hall. Start
                // those visits at the door instead of walking through a side wall.
                approachOffset=Vector3.zero;
                if(BuildingModel.VillageHall(room))
                {
                    var gate=Ground(room.House.GateX,room.House.GateZ);
                    var offset=Quaternion.Inverse(doorFacing)*(approachFeet-gate);
                    if(Abs(offset.x)>.46f || offset.z<-.28f || offset.z>1)
                    {
                        thresholdFeet=RoomPoint(room.Door);
                        approachOffset=approachFeet-(roomOrigin+doorFacing*thresholdFeet*CutawayUnit);
                    }
                }
                var point=View.transform.InverseTransformPoint(approachFeet);
                // Keep the doorway under the resident even after an outdoor camera pan.
                hallAnchor=new Vector2(point.x,point.y);
            }
            ArriveOnLevel();
            if(worker!=null)
            {
                opening=reduced ? 1 : resume;
                var actor=walkers[town.Workers.IndexOf(worker)];
                roomWalker.localRotation=Quaternion.Inverse(doorFacing)*actor.Body.transform.rotation;
                stride=actor.Cycle;
                roomWeight=actor.Weight;
            }
        }

        public void ArriveOnLevel()
        {
            ResetCover();
            roomWalker.localPosition=WalkingPoint(layout.Feet);
            stride=roomWeight=0;
        }

        float roomYaw;
        public void LeaveSill(bool animate)
        {
            RotateMap(roomYaw+90f*layout.House.Facing-Yaw);
            if(town.Controlled>=0 && town.Controlled<walkers.Count)
            {
                var actor=walkers[town.Controlled];
                actor.Body.transform.rotation=doorFacing*roomWalker.localRotation;
                actor.Heading=actor.Body.transform.forward;
                actor.Cycle=stride;
                actor.Weight=roomWeight;
                actor.Run=0;
            }
            if(layout.House.IsHome) ShowChildren();
            if(!layout.IsDoor(layout.Feet)) { ShowOutside(); return; }
            // Recover the centre on the terrain at the current camera bearing.
            var pixel=View.WorldToScreenPoint(hallView.transform.position+hallView.transform.forward*105+approachOffset);
            var ground=GroundAt(pixel);
            Focus(ground.x,ground.y);
            if(!animate || opening<=0) { ShowOutside(); return; }
            SetHiddenRoot(outsideVisitor,ref visitorRoot,null);
            hallView.enabled=false;
            View.enabled=true;
            inside.depth=View.depth+1;
            roomWalker.gameObject.SetActive(false);
            closing=true;
            StepSill(0,false);
        }
        public void TurnRoom(int steps) => RotateRoom(90f*steps);
        public void RotateRoom(float degrees)
        {
            roomYaw=Repeat(roomYaw+degrees,360);
            var t=inside.transform;
            t.rotation=Projection(roomYaw);
            t.localPosition=Vector3.up*.66f-t.forward*12;
            foreach(var wall in roomWalls)
                wall.gameObject.SetActive(Vector3.Dot(t.forward,wall.forward)>.0001f);
        }

        public void ShowOutside()
        {
            ResetCover();
            if(layout!=null && layout.House.IsHome) ShowChildren();
            CloseHall();
            View.enabled=true;
            interior.gameObject.SetActive(false);
            if(roomRig!=null) Destroy(roomRig.Skin);
            roomRig=null;
            layout=null;
        }

        public void RoomFrame(RoomVisit room,int goal,bool arranging,float dt,bool reduced,bool inspectingRack=false)
        {
            // Reserve the header and the action strip even on a short landscape phone.
            float span=Sqrt(HalfWidth*HalfWidth+HalfDepth*HalfDepth);
            inside.orthographicSize=Max(4.25f,Max(1.95f+.83f*span,(span+.50f)/inside.aspect));
            ShowWork(room.House);
            ShowFitter(room,reduced);
            var foot=WalkingPoint(room.Feet);

            Vector3 step=foot-roomWalker.localPosition;
            if(step.sqrMagnitude>.0001f)
            {
                step.y=0;
                if(step.sqrMagnitude>.0001f) roomWalker.localRotation=TurnBody(roomWalker.localRotation,step,dt);
                // Match outdoor walking in real seconds, including rooms drawn at another scale.
                float units=roomWalker.localScale.y;
                var next=RoomStride(foot,dt*Town.WalkingTilesPerSecond*units);
                var motion=next-roomWalker.localPosition;
                motion.y=0;
                stride=Repeat(stride+motion.magnitude/(units*WalkingStride),1);
                roomWalker.localPosition=next;
            }
            FrameCutaway(room,inspectingRack);
            roomWeight=MoveTowards(roomWeight,step.sqrMagnitude>.0001f ? 1 : 0,dt*9);
            roomRig?.Pose(stride,reduced ? 0 : SmoothStep(0,1,roomWeight),Good.None,0);
            OutfitTraveller(roomRig,roomWalker,ref roomBag);
            ShowChildren(room,arranging);
            FinishSupperFrame();
            int used=0;
            System.Array.Fill(chestCells,-1);
            for(int cell=0;cell<layout.Cells;cell++)
            {
                var item=room.ItemAt(cell);
                if(item==Furnishing.None) continue;
                if(item==Furnishing.Store || (item==Furnishing.Chest && room.Ruin==null))
                    chestCells[used]=cell;
                var piece=furniture[used];
                var model=item==Furnishing.Bed ? bedMesh : item==Furnishing.Store ? storeMesh : chestMesh;
                var filter=piece.GetComponent<MeshFilter>();
                if(filter.sharedMesh!=model) filter.sharedMesh=model;
                piece.localScale=PieceScale(item);
                piece.localPosition=CentreOfPiece(cell,item);
                stands[used].gameObject.SetActive(StandLift(item)>0);
                footprints[used++]=Footprint(cell,item);
            }
            for(int i=0;i<furniture.Length;i++) furniture[i].gameObject.SetActive(i<used);
            boards.SetVector("_Feet",roomRig==null ? Vector3.right*100 : roomWalker.localPosition);
            boards.SetVectorArray("_Pieces",footprints);
            boards.SetInt("_Count",used);
            boards.SetVector("_Goal",goal>=0 ? RoomPoint(goal) : Vector3.right*10);
            boards.SetFloat("_Arrange",arranging ? 1 : 0);
            equipment.SetFloat("_Arrange",arranging ? 1 : 0);
        }

        Vector4 Footprint(int cell,Furnishing item)
        {
            var centre=CentreOfPiece(cell,item);
            return new Vector4(centre.x,centre.z,.5f,.25f*RoomVisit.Height(item));
        }

        public void PreviewPiece(int cell,Furnishing item,bool allowed)
        {
            boards.SetVector("_Preview",cell<0 ? Vector4.zero : Footprint(cell,item));
            boards.SetFloat("_Allowed",allowed ? 1 : 0);
        }

        public bool AtRoomCell(int cell) => (roomWalker.localPosition-WalkingPoint(cell)).sqrMagnitude<.0001f;
    }
}
