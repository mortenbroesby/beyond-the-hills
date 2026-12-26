using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class ResidentRig
    {
        internal static Material Cloth()
        {
            var cloth=new Material(Resources.Load<Shader>("Resident"));
            cloth.SetTexture("_RunaColour",Resources.Load<Texture2D>("RunaColour"));
            cloth.SetTexture("_RunaRelief",Resources.Load<Texture2D>("RunaRelief"));
            return cloth;
        }

        // Tools/Runa/bake.mjs samples the approved GLB. Keep a single immutable
        // copy of the walk (including the cloth solver) across all hero views.
        sealed class Traveller
        {
            sealed class Pattern
            {
                internal readonly Vector3[][] Frames;
                internal readonly Color32[] Colours;
                internal readonly Vector4[] UV;
                internal readonly float[] Arms;
                internal readonly int[] Triangles;
                internal readonly Matrix4x4[] Bind=new Matrix4x4[4];

                public Pattern()
                {
                    using var input=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Runa").bytes));
                    int count=input.ReadInt32(),indices=input.ReadInt32(),steps=input.ReadInt32();
                    Vector3 Point()=>new Vector3(input.ReadInt16(),input.ReadInt16(),input.ReadInt16())*.0001f;
                    for(int i=0;i<4;i+=2)
                    {
                        var shoulder=Point();
                        var elbow=Point();
                        var palm=Point();
                        Bind[i]=Segment(shoulder,elbow).inverse;
                        Bind[i+1]=Segment(elbow,palm).inverse;
                    }
                    Colours=new Color32[count];
                    UV=new Vector4[count];
                    Arms=new float[count];
                    for(int i=0;i<count;i++)
                    {
                        float u=input.ReadSingle(),v=input.ReadSingle();
                        Arms[i]=input.ReadSingle();
                        Colours[i]=new Color32(input.ReadByte(),input.ReadByte(),input.ReadByte(),255);
                        UV[i]=new Vector4(u,v,input.ReadByte()-1,-1);
                    }
                    Triangles=new int[indices];
                    for(int i=0;i<indices;i++) Triangles[i]=input.ReadUInt16();
                    Frames=new Vector3[steps+1][];
                    for(int j=0;j<=steps;j++)
                    {
                        Frames[j]=new Vector3[count];
                        for(int i=0;i<count;i++) Frames[j][i]=Point();
                    }
                }
            }

            static readonly Pattern pattern=new Pattern();
            readonly Vector3[] posed=new Vector3[pattern.UV.Length];
            readonly Matrix4x4[] arms=new Matrix4x4[4];
            internal readonly Mesh Skin=new Mesh {name="Runa"};

            internal Traveller()
            {
                Skin.MarkDynamic();
                Skin.vertices=pattern.Frames[0];
                Skin.colors32=pattern.Colours;
                Skin.SetUVs(0,pattern.UV);
                Skin.triangles=pattern.Triangles;
            }

            internal void Pose(float cycle,float weight,Matrix4x4 torso,Matrix4x4[] joints,
                bool loaded,float strike,float tend,float lift,float height,float run)
            {
                var frames=pattern.Frames;
                int steps=frames.Length-1;
                float phase=Repeat(cycle,1)*steps;
                int frame=FloorToInt(phase);
                var a=frames[1+frame%steps];
                var b=frames[1+(frame+1)%steps];
                var idle=frames[0];
                for(int j=0;j<4;j++)
                    arms[j]=joints[(j<2 ? (int)Bone.LArm : (int)Bone.RArm)+j%2]*pattern.Bind[j];
                float reach=loaded ? 1 : Max(run,Max(strike,tend));
                for(int i=0;i<posed.Length;i++)
                {
                    var p=Vector3.Lerp(idle[i],Vector3.Lerp(a[i],b[i],phase-frame),weight);
                    // Lift the swinging boot while keeping the supporting foot planted.
                    if(run>0 && idle[i].y<.45f)
                        p.y+=Max(0,p.y-idle[i].y)*run*InverseLerp(.45f,.12f,idle[i].y)*.8f;
                    float arm=pattern.Arms[i];
                    // Bend the upper body over the work, leaving feet planted.
                    float bend=Max(Abs(arm)>.1f ? 1 : 0,InverseLerp(.28f,.61f,p.y));
                    p=Vector3.LerpUnclamped(p,torso.MultiplyPoint3x4(p),bend);
                    float action=arm>0 ? Max(lift,reach) : reach;
                    if(action>0 && Abs(arm)>.08f)
                    {
                        int j=arm<0 ? 0 : 2;
                        var target=Vector3.Lerp(arms[j].MultiplyPoint3x4(idle[i]),
                            arms[j+1].MultiplyPoint3x4(idle[i]),InverseLerp(.28f,.4f,Abs(arm)));
                        p=Vector3.Lerp(p,target,action*InverseLerp(.08f,.18f,Abs(arm)));
                    }
                    posed[i]=p*height;
                }
                Skin.vertices=posed;
                Skin.RecalculateNormals();
                Skin.RecalculateBounds();
            }
        }
    }
}
