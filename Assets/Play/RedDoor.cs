using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        DoorVisit redDoor;
        void OpenRedDoor()
        {
            DetailResidents();
            daylight=MenuSettled;
            var visit=redDoor=new DoorVisit();
            visit.room.mainTexture=Illustration("RedDoor",t=> { if(visit.room) visit.room.mainTexture=t; });
            visit.Step(Vector2.zero,0,reduced);
        }

        void CloseRedDoor()
        {
            if(redDoor==null) return;
            redDoor.Release();
            redDoor=null;
        }

        enum Shelf { Door, Stones, Liv, Seeds, Stove }
        enum Chat { None, Welcome, Offers, Stone, Seed, Inspect, Farewell }
        sealed class DoorVisit
        {
            const float Aspect=16f/9;
            readonly GameObject stage=new GameObject("Under the roots");
            readonly ResidentRig rig=new ResidentRig(Worker.HeroFace,"Runa");
            readonly Material cloth=ResidentRig.Cloth();
            internal readonly Material room=new Material(Resources.Load<Shader>("RedDoor"));
            readonly Transform floor,hero;
            readonly float height;
            internal Rect view;
            internal Vector2 feet=new Vector2(.411f,.79f),stick;
            internal Vector2? target;
            internal int finger=-2,magic;
            internal Chat chat;
            internal Shelf focus;
            internal bool stone,seed;
            internal int Bread=>2-(stone?1:0)-(seed?1:0);
            float stride,weight,yaw=22,clock;

            internal DoorVisit()
            {
                var lens=stage.AddComponent<Camera>();
                lens.orthographic=true;
                lens.orthographicSize=.5f;
                lens.depth=5;
                lens.cullingMask=1<<28;
                lens.clearFlags=CameraClearFlags.SolidColor;
                var quad=GameObject.CreatePrimitive(PrimitiveType.Quad);
                Destroy(quad.GetComponent<Collider>());
                quad.GetComponent<MeshRenderer>().sharedMaterial=room;
                floor=quad.transform;
                var actor=new GameObject("Runa");
                actor.AddComponent<MeshFilter>().sharedMesh=rig.Skin;
                actor.AddComponent<MeshRenderer>().sharedMaterial=cloth;
                hero=actor.transform;
                foreach(var piece in new[]{quad,actor})
                {
                    piece.layer=28;
                    piece.transform.SetParent(stage.transform,false);
                }
                floor.localPosition=Vector3.forward*13;
                rig.Pose(0,0,Good.None,0);
                height=rig.Skin.bounds.size.y;
            }

            internal void Release()
            {
                stage.SetActive(false);
                Destroy(stage);
                Destroy(rig.Skin);
                Destroy(room);
                Destroy(cloth);
            }

            internal static Shelf Station(float x)=> x<.171f ? Shelf.Door : x<.35f ? Shelf.Stones :
                x<.65f ? Shelf.Liv : x<.865f ? Shelf.Seeds : Shelf.Stove;

            internal void Examine(Shelf place)
            {
                target=null;
                stick=Vector2.zero;
                finger=-2;
                focus=place;
                float look=place switch { Shelf.Door=>.095f, Shelf.Stones=>.265f, Shelf.Liv=>.5f,
                    Shelf.Seeds=>.76f, _=>.935f };
                yaw=Atan2((look-feet.x)*Aspect,feet.y-.39f)*Rad2Deg;
                chat=place==Shelf.Liv ? Chat.Welcome : place==Shelf.Door ? Chat.Farewell : Chat.Inspect;
            }

            internal void Step(Vector2 input,float dt,bool reduced)
            {
                float aspect=(float)Screen.width/Screen.height;
                float w=Min(1,aspect/Aspect),h=Min(1,Aspect/aspect);
                var old=feet;
                if(input!=Vector2.zero) target=null;
                var delta=target.HasValue ? target.Value-feet : input;
                delta.x*=Aspect;
                if(target.HasValue && delta.magnitude<.002f) target=null;
                delta=target.HasValue ? Vector2.ClampMagnitude(delta,.47f*dt) : input.normalized*(.47f*dt);
                feet.x=Clamp(feet.x+delta.x/Aspect,.064f,.936f);
                feet.y=Clamp(feet.y+delta.y,.617f,.85f);
                var move=feet-old;
                move.x*=Aspect;
                if(move.sqrMagnitude>0) yaw=Atan2(move.x,-move.y)*Rad2Deg;
                stride+=move.magnitude*2.7f;
                float previous=weight;
                weight=MoveTowards(weight,move.sqrMagnitude>0 ? 1:0,dt*9);
                if(previous>0 || weight>0) rig.Pose(stride,weight,Good.None,0);
                // Keep Liv visible beside Runa when the narrow camera tracks her.
                float left=Clamp(feet.x-w*.41f,0,1-w);
                view=new Rect(left,Clamp(feet.y-.858f*h,0,1-h),w,h);
                float size=Lerp(.32f,.48f,InverseLerp(.61f,.85f,feet.y))/height/h;
                hero.localScale=Vector3.one*size;
                hero.localRotation=Quaternion.Slerp(hero.localRotation,Quaternion.Euler(12,0,0)*Quaternion.Euler(0,yaw,0),
                    dt==0 || reduced ? 1 : 1-Exp(-dt*20));
                hero.localPosition=new Vector3(((feet.x-left)/w-.5f)*aspect,.5f-(feet.y-view.y)/h-rig.Skin.bounds.min.y*size,10);
                floor.localScale=new Vector3(aspect,1,1);
                if(!reduced) clock+=dt;
                room.SetVector("_View",new Vector4(left,view.y,w,h));
                room.SetVector("_Foot",new Vector4(feet.x,feet.y,clock,magic));
            }
        }
    }
}
