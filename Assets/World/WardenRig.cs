using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        sealed class WardenRig
        {
            readonly Transform[] bones=new Transform[12];
            public readonly Transform Body;

            public WardenRig(ValleyWorld world)
            {
                Body=new GameObject("Vault warden").transform;
                Body.SetParent(world.cavern,false);
                var bind=new Matrix4x4[bones.Length];
                void Joint(int index,string name,int parent,float x,float y,float z)
                {
                    var joint=bones[index]=new GameObject(name).transform;
                    joint.SetParent(parent<0 ? Body : bones[parent],false);
                    joint.position=Body.TransformPoint(x,y,z);
                    bind[index]=joint.worldToLocalMatrix*Body.localToWorldMatrix;
                }
                // Rest pivots in the reflected, foot-centred space of rig_warden.py.
                Joint(0,"Hips",-1,0,.79f,0);
                Joint(1,"Spine",0,0,1.0f,0);
                Joint(2,"Head",1,0,1.52f,.24f);
                Joint(3,"Weapon arm",1,.42f,1.43f,0);
                Joint(4,"Weapon elbow",3,.62f,1.10f,-.04f);
                Joint(5,"Grip",4,.74f,.74f,.10f);
                Joint(6,"Free arm",1,-.42f,1.43f,0);
                Joint(7,"Free elbow",6,-.62f,1.10f,-.04f);
                Joint(8,"Right thigh",0,.21f,.76f,0);
                Joint(9,"Right knee",8,.30f,.43f,.04f);
                Joint(10,"Left thigh",0,-.21f,.76f,0);
                Joint(11,"Left knee",10,-.30f,.43f,.04f);

                var skin=Body.gameObject.AddComponent<SkinnedMeshRenderer>();
                skin.bones=bones;
                skin.rootBone=bones[0];
                skin.sharedMesh=world.Keep(ReadSkin(bind));
                skin.localBounds=new Bounds(Vector3.up*.6f,Vector3.one*6);
                skin.sharedMaterial=world.Keep(new Material(Resources.Load<Shader>("WardenSkin"))
                    { mainTexture=Resources.Load<Texture2D>("WardenHide") });
                Body.localScale=Vector3.one*1.49f;
            }

            static Mesh ReadSkin(Matrix4x4[] bind)
            {
                using var input=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Warden").bytes));
                int count=input.ReadInt32();
                var triangles=new int[input.ReadInt32()];
                var vertices=new Vector3[count];
                var normals=new Vector3[count];
                var uv=new Vector2[count];
                var weights=new BoneWeight[count];
                var materials=new Color32[count];
                Vector3 ReadPoint() => new Vector3(input.ReadSingle(),input.ReadSingle(),input.ReadSingle());
                for(int i=0;i<count;i++)
                {
                    vertices[i]=ReadPoint();
                    // Mask the fused club in the rest pose. Its shaft starts just beyond the fingers.
                    var p=vertices[i];
                    bool weapon=p.x>.5f && p.y<.8f && p.z>.36f;
                    materials[i]=new Color32((byte)(weapon ? 255 : 0),(byte)(weapon && p.z>.73f ? 255 : 0),0,255);
                    normals[i]=ReadPoint();
                    uv[i]=new Vector2(input.ReadSingle(),input.ReadSingle());
                    weights[i]=new BoneWeight {
                        boneIndex0=input.ReadByte(),boneIndex1=input.ReadByte(),
                        boneIndex2=input.ReadByte(),boneIndex3=input.ReadByte(),
                        weight0=input.ReadByte()/255f,weight1=input.ReadByte()/255f,
                        weight2=input.ReadByte()/255f,weight3=input.ReadByte()/255f
                    };
                }
                for(int i=0;i<triangles.Length;i++) triangles[i]=input.ReadUInt16();
                return new Mesh { name="Mint cave troll",vertices=vertices,normals=normals,uv=uv,
                    colors32=materials,triangles=triangles,bindposes=bind,boneWeights=weights };
            }

            public void Pose(TrollCave.Monster boss,float fraction,float stride,float walk,float flinch,bool reduced)
            {
                // Reach the apex early enough to read, then drive the club down into impact.
                float left=boss.Windup-fraction;
                float age=boss.RecoveryTicks-boss.Recovery+fraction;
                float raise=boss.Windup==0 ? 0 : reduced ? 1 :
                    SmoothStep(0,1,((boss.Quake ? 22 : 14)-left)/5)*SmoothStep(0,1,left/4);
                float strike=reduced ? 0 : boss.Windup>0 ? SmoothStep(1,0,left/4) : SmoothStep(1,0,age/10);
                float quake=boss.Quake ? raise : 0;
                float club=raise-quake;
                float step=reduced ? 0 : Sin(stride)*walk*(1-raise);
                float brace=12*strike;
                bones[0].localPosition=new Vector3(0,.79f-.035f*Abs(step)-.06f*strike,0);
                bones[1].localRotation=Quaternion.Euler(19*strike-11*raise-15*flinch,26*club-19*strike,4*step);
                bones[2].localRotation=Quaternion.Euler(-9*strike-13*quake,-22*club,0);
                bones[3].localRotation=Quaternion.Euler(-108*quake-89*club-26*strike+9*step,-19*strike,11*quake+34*club);
                bones[4].localRotation=Quaternion.Euler(-9-31*raise-9*strike,0,0);
                bones[5].localRotation=Quaternion.Euler(16*quake+14*club+42*strike,0,0);
                bones[6].localRotation=Quaternion.Euler(-90*quake-16*club-17*strike-16*step,0,-28*quake-10*strike);
                bones[7].localRotation=Quaternion.Euler(-10-24*quake-24*club,0,0);
                bones[8].localRotation=Quaternion.Euler(19*step-brace,0,0);
                bones[9].localRotation=Quaternion.Euler(25*Max(0,-step)+2*brace,0,0);
                bones[10].localRotation=Quaternion.Euler(-19*step-brace,0,0);
                bones[11].localRotation=Quaternion.Euler(25*Max(0,step)+2*brace,0,0);
            }
        }
    }
}
