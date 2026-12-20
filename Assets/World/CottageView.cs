using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        // Keep the outside camera on the gate. This small stage is above its far plane.
        Transform interior,roomWalker;
        readonly Transform[] furniture=new Transform[3];
        readonly Transform[] roomWalls=new Transform[4];
        Camera inside;
        Material boards;
        MeshFilter roomChest;
        ResidentRig roomRig;
        float stride;

        public static Vector3 RoomPoint(int cell) => new Vector3(cell%3-1,0,1-cell/3)*1.5f;
        public Vector2 RoomPixel(int cell) => inside.WorldToScreenPoint(interior.position+RoomPoint(cell));

        public int FloorCell(Vector2 pixel)
        {
            var ray=inside.ScreenPointToRay(pixel);
            var p=ray.origin-interior.position;
            p-=ray.direction*(p.y/ray.direction.y);
            if(Abs(p.x)>=2.25f || Abs(p.z)>=2.25f) return -1;
            return FloorToInt(p.x/1.5f+1.5f)+3*FloorToInt(1.5f-p.z/1.5f);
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
            Draw("Pine boards",Keep(new BuildingModel().RoomFloor()),boards,interior);
            for(int i=0;i<4;i++)
            {
                var wall=Draw("Timber wall",Keep(new BuildingModel().RoomWall(i==2,i%2==0)),timber,interior).transform;
                wall.localRotation=Quaternion.Euler(0,i*90,0);
                wall.localPosition=wall.forward*2.25f;
                roomWalls[i]=wall;
            }
            furniture[0]=Draw("Chest",chestMesh,timber,interior).transform;
            roomChest=furniture[0].GetComponent<MeshFilter>();
            furniture[0].localScale=Vector3.one*1.25f;
            var bed=Keep(new BuildingModel().RoomBed());
            for(int i=1;i<=2;i++) furniture[i]=Draw("Bed",bed,timber,interior).transform;
            roomWalker=Draw("Visitor",null,Keep(new Material(Resources.Load<Shader>("Resident"))),interior).transform;
        }

        public void ShowRoom(Worker worker)
        {
            if(!interior) BuildRoom();
            interior.gameObject.SetActive(true);
            View.enabled=false;
            inside.transform.rotation=View.transform.rotation;
            TurnRoom(0);
            roomRig=new ResidentRig(worker.Face,worker.Name);
            roomWalker.GetComponent<MeshFilter>().sharedMesh=roomRig.Skin;
            roomWalker.localRotation=Quaternion.LookRotation(Vector3.back);
            roomWalker.localScale=Vector3.one*1.23f;
            stride=0;
        }

        public void TurnRoom(int steps)
        {
            var t=inside.transform;
            t.rotation=Quaternion.Euler(0,90*steps,0)*t.rotation;
            t.localPosition=Vector3.up*.66f-t.forward*12;
            foreach(var wall in roomWalls)
                wall.gameObject.SetActive(Vector3.Dot(t.forward,wall.forward)>0);
        }

        public void ShowOutside()
        {
            View.enabled=true;
            interior.gameObject.SetActive(false);
            Destroy(roomRig.Skin);
            roomRig=null;
        }

        public void RoomFrame(RoomVisit room,int goal,bool arranging,float dt,bool reduced)
        {
            // Reserve the header and the action strip even on a short landscape phone.
            inside.orthographicSize=Max(4.58f,3.69f/inside.aspect);
            var foot=RoomPoint(room.Feet);
            if(dt<=0) roomWalker.localPosition=foot;
            Vector3 step=foot-roomWalker.localPosition;
            if(step.sqrMagnitude>.0001f)
            {
                roomWalker.localRotation=Quaternion.LookRotation(step);
                var next=Vector3.MoveTowards(roomWalker.localPosition,foot,dt*4.8f);
                stride+=Vector3.Distance(next,roomWalker.localPosition)*.8f;
                roomWalker.localPosition=next;
            }
            roomRig.Pose(stride,reduced || AtRoomCell(room.Feet) ? 0 : 1,Good.None,0);
            int bed=0;
            Vector3 away=Vector3.right*10;
            var floor=room.House.Floor;
            int chest=System.Array.IndexOf(floor,Furnishing.Chest);
            var chestShape=room.Ruin?.CabinSearched==true ? OpenCache : chestMesh;
            if(roomChest.sharedMesh!=chestShape) roomChest.sharedMesh=chestShape;
            furniture[0].localPosition=chest<0 ? away : RoomPoint(chest);
            furniture[0].gameObject.SetActive(chest>=0);
            for(int i=0;i<9;i++)
                if(floor[i]==Furnishing.Bed) furniture[++bed].localPosition=RoomPoint(i);
            for(int i=1;i<=2;i++)
            {
                furniture[i].gameObject.SetActive(i<=bed);
                if(i>bed) furniture[i].localPosition=away;
            }
            boards.SetVector("_Feet",roomWalker.localPosition);
            boards.SetVector("_Chest",furniture[0].localPosition);
            boards.SetVector("_BedA",furniture[1].localPosition);
            boards.SetVector("_BedB",furniture[2].localPosition);
            boards.SetVector("_Goal",goal>=0 ? RoomPoint(goal) : Vector3.right*10);
            boards.SetFloat("_Arrange",arranging ? 1 : 0);
        }

        public bool AtRoomCell(int cell) => (roomWalker.localPosition-RoomPoint(cell)).sqrMagnitude<.0001f;
    }
}
