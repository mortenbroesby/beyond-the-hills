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
        // copy of both authored strides across all hero views.
        internal bool IsTraveller => traveller!=null;
        internal Matrix4x4 PackPose => traveller.PackPose;
        internal void Dress(int tier) => traveller.Dress(tier);

        sealed class Traveller
        {
            sealed class Pattern
            {
                internal readonly Vector3[][] Frames;
                internal readonly Color32[] Colours;
                internal readonly Vector4[] UV;
                internal readonly float[] Arms;
                internal readonly (int vertex, Vector3 shift)[] Smile;
                internal readonly int[] Triangles, Sleeve, Plait;
                internal readonly int Left, Right, Hem;
                internal readonly Matrix4x4[] Bind=new Matrix4x4[4];
                internal readonly Matrix4x4 ToolBind;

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
                        // A load rests on the open knuckles. A handle sits nearer the wrist.
                        if(i==2) ToolBind=Segment(elbow,Vector3.Lerp(palm,elbow,.21f)).inverse;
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
                    Frames=new Vector3[2*steps+1][];
                    for(int j=0;j<Frames.Length;j++)
                    {
                        Frames[j]=new Vector3[count];
                        for(int i=0;i<count;i++) Frames[j][i]=Point();
                    }
                    // Resolve landmarks once from the rest mesh, never by vertex order.
                    int Mantle(Vector3 target)
                    {
                        float best=float.PositiveInfinity;
                        int at=-1;
                        for(int i=0;i<count;i++)
                        {
                            if(UV[i].z!=0) continue;
                            float d=(Frames[0][i]-target).sqrMagnitude;
                            if(d<best) { best=d; at=i; }
                        }
                        return at;
                    }
                    Left=Mantle(new(-.05f,.70f,-.062f));
                    Right=Mantle(new(.05f,.70f,-.062f));
                    Hem=Mantle(new(0,.566f,-.071f));
                    var plait=new List<int>();
                    for(int i=0;i<count;i++)
                        if(UV[i].z==4 && Frames[0][i].y<.78f) plait.Add(i);
                    Plait=plait.ToArray();
                    Smile=new (int,Vector3)[input.ReadUInt16()];
                    for(int i=0;i<Smile.Length;i++) Smile[i]=(input.ReadUInt16(),Point());
                    if(input.BaseStream.Position!=input.BaseStream.Length)
                        throw new InvalidDataException("Unexpected traveller pose data");
                }
            }

            static readonly Pattern pattern=new Pattern();
#if VALLEY_PROOF
            internal static Vector3 Sample(Vector3[] pose,float at) => ArmCentre(pose,pattern.Arms,pattern.Sleeve,at);
#endif
            internal readonly Vector3[] Forearm=new Vector3[2];
            readonly Vector3[] trim=new Vector3[2];
            readonly Vector3[] posed=new Vector3[pattern.UV.Length];
            readonly Matrix4x4[] arms=new Matrix4x4[4];
            internal readonly Mesh Skin=new Mesh {name="Runa"};

            internal Matrix4x4 PackPose {get; private set;}

            // The samples wrap, so a camera cut or pause needs no simulation history.
            static Vector3 ShoulderCentre(int first,int steps,float frame)
            {
                float at=Repeat(frame,steps);
                int i=FloorToInt(at)%steps;
                Vector3 Mid(Vector3[] pose)=>(pose[pattern.Left]+pose[pattern.Right])*.5f;
                return Vector3.Lerp(Mid(pattern.Frames[first+i]),Mid(pattern.Frames[first+(i+1)%steps]),at-i);
            }

            void FitPack(float height,float phase,int steps,float weight,float run)
            {
                var left=posed[pattern.Left];
                var right=posed[pattern.Right];
                var top=(left+right)*.5f;
                var up=(top-posed[pattern.Hem]).normalized;
                var forward=Vector3.Cross(right-left,up).normalized;
                var rotation=Quaternion.LookRotation(forward,up);
                var contact=top-up*(.102f*height)+forward*(.009f*height);
                // Let the lower edge follow the last fraction of a stride. Keep
                // the top of the bag tethered rather than shifting it wholesale.
                if(weight>0)
                {
                    Vector3 Lag(int first,float at)=>ShoulderCentre(first,steps,at-steps*.075f)
                        -ShoulderCentre(first,steps,at);
                    var lag=Vector3.Lerp(Lag(1,phase),Lag(1+steps,phase+steps*.5f),run)*weight;
                    float lift=Clamp(lag.y*Lerp(.16f,.24f,run),-.007f,.007f);
                    var pivot=Vector3.up*.075f;
                    var sway=Quaternion.Euler(Clamp(-lag.y*160,-2,5),0,Clamp(lag.x*145,-4,4));
                    contact+=rotation*(pivot-sway*pivot+Vector3.up*lift)*height;
                    rotation*=sway;
                }
                PackPose=Matrix4x4.TRS(contact,rotation,Vector3.one*height);
                // Bend the plait over the flap, preserving its lateral motion.
                var local=PackPose.inverse;
                foreach(int i in pattern.Plait)
                {
                    var p=local.MultiplyPoint3x4(posed[i]);
                    var rest=pattern.Frames[0][i];
                    float bend=SmoothStep(0,1,InverseLerp(.78f,.661f,rest.y));
                    // Use each strand's offset from the braid centre. Clamping
                    // vertices to the surface flattens the braid in profile.
                    float centre=Lerp(-.087f,-.101f,InverseLerp(.619f,.545f,rest.y));
                    p.z=Lerp(p.z,-.103f+rest.z-centre,bend);
                    p.y=Lerp(p.y,rest.y-.598f+.031f*bend,bend);
                    posed[i]=PackPose.MultiplyPoint3x4(p);
                }
            }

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
                bool loaded,float strike,float tend,float lift,float height,float run,Hold hold,float smile,float seated)
            {
                bool oneHanded=hold is Hold.Rod or Hold.Spear;
                var frames=pattern.Frames;
                int steps=(frames.Length-1)/2;
                float phase=Repeat(cycle,1)*steps;
                int frame=FloorToInt(phase);
                var a=frames[1+frame%steps];
                var b=frames[1+(frame+1)%steps];
                // The source run starts on the opposite foot to the walk.
                int sprint=(frame+steps/2)%steps;
                var fastA=frames[1+steps+sprint];
                var fastB=frames[1+steps+(sprint+1)%steps];
                var idle=frames[0];
                for(int j=0;j<4;j++)
                    arms[j]=joints[(j<2 ? (int)Bone.LArm : (int)Bone.RArm)+j%2]*pattern.Bind[j];
                if(oneHanded || !loaded && lift>0)
                    arms[3]=joints[(int)Bone.RArm+1]*pattern.ToolBind;
                // Lock the spear hand through the entire stride. Leave the other arm free.
                float Reach(float mark) => hold==Hold.Seated ? seated : hold==Hold.Feed ? 1 : oneHanded && mark<0 ? 0 : hold==Hold.Spear ? 1 : hold==Hold.Plane ? lift :
                    loaded ? 1 : Max(mark>0 ? lift : 0,Max(strike,tend));
                var gripPoint=joints[(int)Bone.RHand].MultiplyPoint3x4(Vector3.zero);
                for(int i=0;i<posed.Length;i++)
                {
                    var stride=Vector3.Lerp(a[i],b[i],phase-frame);
                    if(run>0) stride=Vector3.Lerp(stride,Vector3.Lerp(fastA[i],fastB[i],phase-frame),run);
                    var p=Vector3.Lerp(idle[i],stride,weight);
                    float arm=pattern.Arms[i];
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
                if(smile>0)
                    foreach(var (vertex,shift) in pattern.Smile)
                        posed[vertex]+=torso.MultiplyVector(shift)*smile;
                FitPack(height,phase,steps,weight,run);
                if(seated>0)
                {
                    // Hinge thighs about the hips and counter-rotate the shins.
                    // Translate boots with the knees so both soles stay on deck.
                    var hip=Vector3.up*(.45f*height);
                    var knee=Vector3.up*(.23f*height);
                    var fold=Quaternion.Euler(-83*seated,0,0);
                    var advance=hip+fold*(knee-hip)-knee;
                    for(int i=0;i<posed.Length;i++)
                    {
                        var v=posed[i];
                        if(v.y>.52f*height || Abs(pattern.Arms[i])>.08f) continue;
                        var thigh=hip+fold*(v-hip);
                        var leg=Vector3.Lerp(v+advance,thigh,SmoothStep(0,1,InverseLerp(.19f,.29f,v.y/height)));
                        posed[i]=Vector3.Lerp(leg,v,SmoothStep(0,1,InverseLerp(.37f,.52f,v.y/height)));
                    }
                }
                Skin.vertices=posed;
                Skin.RecalculateNormals();
                Skin.RecalculateBounds();
            }
        }
    }
}
