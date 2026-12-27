using System.IO;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class ResidentRig
    {
        internal static Material Cloth()
        {
            var cloth=new Material(Resources.Load<Shader>("Resident"));
#if !UNITY_WEBGL || UNITY_EDITOR
            cloth.SetTexture("_RunaColour",Resources.Load<Texture2D>("RunaColour"));
            cloth.SetTexture("_RunaRelief",Resources.Load<Texture2D>("RunaRelief"));
#endif
            return cloth;
        }

        // A signed distance along the outstretched bind arm identifies the
        // same sleeve cross-section in every baked pose.
        static Vector3 ArmCentre(Vector3[] vertices,float[] marks,int[] indices,float at)
        {
            Vector3 centre=Vector3.zero;
            int count=0;
            foreach(int i in indices)
                if(Abs(marks[i]-at)<.015f) { centre+=vertices[i]; count++; }
            if(count==0) throw new InvalidDataException("Missing traveller sleeve");
            return centre/count;
        }

#if VALLEY_PROOF
        internal float SourceForearm(int side) => traveller.Forearm[side<0 ? 0 : 1].magnitude;
        internal static Vector3 SampleArm(Vector3[] pose,float at) => Traveller.Sample(pose,at);
#endif

        // Tools/Runa/bake.mjs samples the approved GLB. Keep a single immutable
        // copy of the walk (including the cloth solver) across all hero views.
        internal bool IsTraveller => traveller!=null;
        internal Matrix4x4 PackPose {get; private set;}
        internal void Dress(int tier) => traveller.Dress(tier);

        sealed class Traveller
        {
            sealed class Pattern
            {
                internal readonly Vector3[][] Frames;
                internal readonly Vector3[,] Elbows, Knuckles;
                internal readonly Color32[] Colours;
                internal readonly Vector4[] UV;
                internal readonly float[] Arms;
                internal readonly int[] Triangles, Sleeve;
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
                    var sleeve=new List<int>();
                    for(int i=0;i<count;i++)
                    {
                        float u=input.ReadSingle(),v=input.ReadSingle();
                        Arms[i]=input.ReadSingle();
                        if(Abs(Arms[i])>.14f) sleeve.Add(i);
                        Colours[i]=new Color32(input.ReadByte(),input.ReadByte(),input.ReadByte(),255);
                        UV[i]=new Vector4(u,v,input.ReadByte()-1,-1);
                    }
                    Sleeve=sleeve.ToArray();
                    Triangles=new int[indices];
                    for(int i=0;i<indices;i++) Triangles[i]=input.ReadUInt16();
                    Frames=new Vector3[steps+1][];
                    Elbows=new Vector3[steps+1,2];
                    Knuckles=new Vector3[steps+1,2];
                    for(int j=0;j<=steps;j++)
                    {
                        Frames[j]=new Vector3[count];
                        for(int i=0;i<count;i++) Frames[j][i]=Point();
                        for(int side=0;side<2;side++)
                        {
                            float sign=side==0 ? -1 : 1;
                            Elbows[j,side]=ArmCentre(Frames[j],Arms,Sleeve,sign*.35f);
                            Knuckles[j,side]=ArmCentre(Frames[j],Arms,Sleeve,sign*.68f);
                        }
                    }
                }
            }

            static readonly Pattern pattern=new Pattern();
#if VALLEY_PROOF
            internal static Vector3 Sample(Vector3[] pose,float at) => ArmCentre(pose,pattern.Arms,pattern.Sleeve,at);
#endif
            internal readonly Vector3[] Forearm=new Vector3[2];
            readonly Vector3[] trim=new Vector3[2];
            readonly Vector3[] posed=new Vector3[pattern.UV.Length];
            readonly Matrix4x4[] flex=new Matrix4x4[2];
            readonly Vector3[] knuckles=new Vector3[2], tips=new Vector3[2];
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

            int coat;
            internal void Dress(int tier)
            {
                if(coat==tier) return;
                coat=tier;
                // The first fabric tile is the cape. Reuse the blue weave and boot leather.
                var uv=(Vector4[])pattern.UV.Clone();
                if(tier!=0)
                    for(int i=0;i<uv.Length;i++)
                        if(uv[i].z==0) uv[i].z=tier==1 ? 2 : 3;
                Skin.SetUVs(0,uv);
            }

            internal void Pose(float cycle,float weight,Matrix4x4 torso,Matrix4x4[] joints,
                bool loaded,float strike,float tend,float lift,float height,float run,Hold hold)
            {
                bool oneHanded=hold is Hold.Rod or Hold.Spear;
                var frames=pattern.Frames;
                int steps=frames.Length-1;
                float phase=Repeat(cycle,1)*steps;
                int frame=FloorToInt(phase);
                var a=frames[1+frame%steps];
                var b=frames[1+(frame+1)%steps];
                var idle=frames[0];
                for(int j=0;j<4;j++)
                    arms[j]=joints[(j<2 ? (int)Bone.LArm : (int)Bone.RArm)+j%2]*pattern.Bind[j];
                // Lock the spear hand through the entire stride. Leave the other arm free.
                float Reach(float mark) => oneHanded && mark<0 ? 0 : hold==Hold.Spear ? 1 :
                    loaded ? 1 : Max(mark>0 ? lift : 0,Max(strike,tend));
                var gripPoint=joints[(int)Bone.RHand].MultiplyPoint3x4(Vector3.zero);
                // Keep the sampled shoulder swing. Flex each forearm about its
                // moving elbow, folding a little further on the forward swing.
                if(run>0 && !loaded)
                for(int side=0;side<2;side++)
                {
                    Vector3 Pivot(Vector3[,] points) => Vector3.Lerp(points[0,side],
                        Vector3.Lerp(points[1+frame,side],points[1+(frame+1)%steps,side],phase-frame),weight);
                    var elbow=Pivot(pattern.Elbows);
                    float angle=Lerp(47,68,InverseLerp(-.08f,.06f,elbow.z))*run;
                    Matrix4x4 Around(Vector3 pivot,Quaternion turn) =>
                        Matrix4x4.TRS(pivot,turn,Vector3.one)*Matrix4x4.Translate(-pivot);
                    flex[side]=Around(elbow,Quaternion.Euler(-angle,0,0));
                    var palm=knuckles[side]=Pivot(pattern.Knuckles);
                    var inward=side==0 ? Vector3.right : Vector3.left;
                    tips[side]=palm+.022f*inward+.018f*(elbow-palm).normalized;
                }
                for(int i=0;i<posed.Length;i++)
                {
                    var p=Vector3.Lerp(idle[i],Vector3.Lerp(a[i],b[i],phase-frame),weight);
                    // Lift the swinging boot while keeping the supporting foot planted.
                    if(run>0 && idle[i].y<.45f)
                        p.y+=Max(0,p.y-idle[i].y)*run*InverseLerp(.45f,.12f,idle[i].y)*.8f;
                    float arm=pattern.Arms[i];
                    if(run>0 && !loaded && Abs(arm)>.32f)
                    {
                        int side=arm<0 ? 0 : 1;
                        if(Abs(arm)>.65f)
                        {
                            // Fold the fingertips back toward the palm while retaining
                            // the width of the knuckles and the relaxed thumb.
                            float t=InverseLerp(.65f,.81f,Abs(arm));
                            var curled=Vector3.Lerp(knuckles[side],tips[side],t*t);
                            p=Vector3.Lerp(p,curled,run*SmoothStep(0,.92f,t));
                        }
                        p=Vector3.Lerp(p,flex[side].MultiplyPoint3x4(p),SmoothStep(0,1,InverseLerp(.32f,.39f,Abs(arm))));
                    }
                    // Bend the upper body over the work, leaving feet planted.
                    float bend=Max(Abs(arm)>.1f ? 1 : 0,InverseLerp(.28f,.61f,p.y));
                    p=Vector3.LerpUnclamped(p,torso.MultiplyPoint3x4(p),bend);
                    float action=Reach(arm);
                    if(action>0 && Abs(arm)>.08f)
                    {
                        int j=arm<0 ? 0 : 2;
                        var target=Vector3.Lerp(arms[j].MultiplyPoint3x4(idle[i]),
                            arms[j+1].MultiplyPoint3x4(idle[i]),InverseLerp(.28f,.4f,Abs(arm)));
                        // The sampled mesh ends in extended fingers. Curl them back
                        // around the grip, leaving the wrist and forearm untouched.
                        if(hold==Hold.Trout && Abs(arm)>.60f)
                        {
                            // Cup the belly, then turn the fingertips up the near flank.
                            float t=InverseLerp(.60f,.81f,Abs(arm));
                            var wrist=joints[arm<0 ? (int)Bone.LHand : (int)Bone.RHand].MultiplyPoint3x4(Vector3.zero);
                            var knuckle=Vector3.ClampMagnitude(target-wrist,.026f);
                            var palm=wrist+knuckle*.64f+new Vector3(-Sign(arm)*.009f*t,.098f*t*t-.024f*t,.071f*Sin(t*1.94f));
                            target=Vector3.Lerp(target,palm,SmoothStep(0,1,t*3));
                        }
                        else if((oneHanded || !loaded && lift>0) && arm>.615f)
                        {
                            float curl=InverseLerp(.615f,.81f,arm);
                            var knuckle=Vector3.ClampMagnitude(target-gripPoint,.028f);
                            var closed=gripPoint+knuckle*(1-.65f*curl)+Vector3.left*(curl*.019f);
                            target=Vector3.Lerp(target,closed,(oneHanded ? 1 : lift)*SmoothStep(0,1,curl*3));
                        }
                        p=Vector3.Lerp(p,target,action*InverseLerp(.08f,.18f,Abs(arm)));
                    }
                    posed[i]=p*height;
                }
                // Fit after posing so the same proportion applies even when the
                // work rig takes over. A free hand shifts as a unit. A grip stays
                // fixed and the elbow moves toward it instead.
                for(int side=0;side<2;side++)
                {
                    float sign=side==0 ? -1 : 1;
                    Vector3 Centre(float mark) => ArmCentre(posed,pattern.Arms,pattern.Sleeve,sign*mark);
                    var wrist=Centre(.58f);
                    Forearm[side]=wrist-Centre(.35f);
                    // The forearm transform extends through the open fingers.
                    // Remove excess reach along the palm without narrowing the
                    // hand or lengthening fingers already curled around a grip.
                    var hand=Centre(.81f)-wrist;
                    trim[side]=hand-Vector3.ClampMagnitude(hand,.10f*height);
                }
                foreach(int i in pattern.Sleeve)
                {
                    float mark=pattern.Arms[i], distance=Abs(mark);
                    int side=mark<0 ? 0 : 1;
                    float grip=Reach(mark);
                    float anchor=grip*InverseLerp(.16f,.33f,distance);
                    float along=InverseLerp(.37f,.56f,distance);
                    posed[i]-=trim[side]*InverseLerp(.60f,.81f,distance);
                    posed[i]+=.1f*(anchor-along)*Forearm[side];
                }
                Skin.vertices=posed;
                Skin.RecalculateNormals();
                Skin.RecalculateBounds();
            }
        }
    }
}
