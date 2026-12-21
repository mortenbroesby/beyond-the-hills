using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    // One mesh in a boot-centred frame. +Z is the resident's gaze, +Y is up.
    // The section profiles and colours are authored here in walking-step units.
    internal sealed partial class ResidentRig
    {
        enum Bone { Coat, Head, LThigh, LShin, LBoot, LArm, LSleeve, LHand,
            RThigh, RShin, RBoot, RArm, RSleeve, RHand, Count }
        readonly Matrix4x4[] joints=new Matrix4x4[(int)Bone.Count];
        readonly List<int> bones=new List<int>();
        readonly List<Vector3> rest=new List<Vector3>();
        readonly List<Color> colours=new List<Color>();
        readonly List<int> indices=new List<int>();
        readonly Vector3[] posed;
        internal readonly Mesh Skin;
        (float cycle,float weight,Good cargo,float strike,float tend,float lift)? previous;
        internal Vector3 Belt {get; private set;}
        internal Vector3 ToolGrip {get; private set;}
        internal Vector3 Grip {get; private set;}

        const int Head=(int)Bone.Head;
        static readonly Color Boot=Tint(0x583929), Ivory=Tint(0xead8b8), HeartThread=Tint(0xae8761);
        readonly float stature, waist, shoulders;
        internal float Stature => stature;
        readonly Vector3 headScale;
        // Face IDs are stable even after a departure changes the roster order.
        internal static readonly (string asset,float height,float waist,float shoulders)[] Cast={
            ("Marta",.95f,1,1), ("Liv",.91f,1.36f,1.11f), ("Erik",1.04f,1.17f,1.28f),
            ("Signe",.99f,.92f,.98f), ("Nils",.95f,1.36f,1.11f), ("Ida",.90f,1,1),
            ("Oskar",1.07f,.92f,.98f), ("Freja",.97f,1.17f,1.28f), ("Astrid",.99f,1.36f,1.11f),
            ("Runa",1.02f,1,1),
            ("Surveyor",1.03f,.92f,.98f), ("Merchant",1,1.17f,1.28f),
            ("Tor",1.07f,1.17f,1.28f), ("Ingrid",.98f,.92f,.98f), ("Leif",.93f,1,1),
            ("Solveig",1.02f,1.17f,1.28f), ("Birk",.96f,1.36f,1.11f),
            ("Alva",.94f,1,1), ("Rune",1.05f,.92f,.98f)
        };
        static Color Tint(int rgb) => new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);

        // A stack of elliptical rings. Each ring has its own radius and dye.
        void Form(int bone,Vector3 centre,params (float y,float x,float z,Color dye)[] rings)
        {
            // Spend the vertices on silhouettes rather than buttons or stitches.
            float radius=0;
            foreach(var ring in rings) radius=Max(radius,Max(ring.x,ring.z));
            int sides=radius>=.1f ? 24 : radius>=.05f ? 16 : radius>=.02f ? 10 : 6;
            for(int j=0;j<rings.Length;j++)
            {
                var r=rings[j];
                int start=rest.Count;
                for(int i=0;i<sides;i++)
                {
                    float angle=2*PI*i/sides;
                    rest.Add(centre+new Vector3(r.x*Sin(angle),r.y,r.z*Cos(angle)));
                    bones.Add(bone);
                    colours.Add(r.dye);
                }
                if(j>0) JoinRing(start,sides);
            }
        }

        void JoinRing(int start,int sides)
        {
            for(int i=0;i<sides;i++)
            {
                int a=start+i,b=start+(i+1)%sides;
                indices.Add(a-sides); indices.Add(b-sides); indices.Add(a);
                indices.Add(a); indices.Add(b-sides); indices.Add(b);
            }
        }

        void Oval(int bone,float x,float y,float z,float w,float h,float d,Color colour)
        {
            var centre=new Vector3(x,y,z);
            if(w>.048f || h>.055f)
                Form(bone,centre,(-h,0,0,colour),(-h*.924f,w*.383f,d*.383f,colour),
                    (-h*.707f,w*.707f,d*.707f,colour),(-h*.383f,w*.924f,d*.924f,colour),
                    (0,w,d,colour),(h*.383f,w*.924f,d*.924f,colour),
                    (h*.707f,w*.707f,d*.707f,colour),(h*.924f,w*.383f,d*.383f,colour),(h,0,0,colour));
            else
                Form(bone,centre,(-h,0,0,colour),(-h*.68f,w*.76f,d*.76f,colour),
                    (0,w,d,colour),(h*.68f,w*.76f,d*.76f,colour),(h,0,0,colour));
        }

        // Carry the cross-section along a curved strand without twisting it.
        void Cord(int bone,Color dye,float width,params Vector3[] path)
        {
            var normal=Vector3.forward;
            for(int j=0;j<path.Length;j++)
            {
                var tangent=(path[Min(j+1,path.Length-1)]-path[Max(0,j-1)]).normalized;
                normal=Vector3.ProjectOnPlane(normal,tangent).normalized;
                if(normal.sqrMagnitude<.5f) normal=Vector3.Cross(tangent,Vector3.up).normalized;
                var side=Vector3.Cross(tangent,normal);
                int start=rest.Count;
                float r=j==0 || j==path.Length-1 ? width*.57f : width;
                for(int i=0;i<6;i++)
                {
                    float a=PI*i/3;
                    rest.Add(path[j]+r*(Sin(a)*side+Cos(a)*normal));
                    bones.Add(bone);
                    colours.Add(dye);
                }
                if(j>0) JoinRing(start,6);
            }
        }

        internal ResidentRig(int face,string name)
        {
            // A slot follows the person through work and housing. Their name
            // determines the same template in the square, at home and at work.
            var (template,variant)=(Town.ResidentFace(face) || face>=Cast.Length) ? Town.Appearance(name) : (face,0);
            var design=Cast[template];
            stature=design.height*HeightFactor[variant];
            waist=design.waist;
            shoulders=design.shoulders;
            // Keep the approved kerchief silhouette. Give uncovered faces a fuller crown.
            headScale=template==0 || template==7 || template==17 ? Vector3.one : new Vector3(1.055f,1.05f,1.16f);
            blends=ReadSkin(design.asset,variant);
            bind=BindSkin();
            if(face==Worker.HeroFace) TravellingGear(Tint(0x582e20));
            posed=new Vector3[rest.Count];
            Skin=new Mesh {name=name};
            Skin.MarkDynamic();
            Skin.SetVertices(rest);
            Skin.SetColors(colours);
            var weave=new List<Vector4>(rest.Count);
            for(int i=0;i<rest.Count;i++)
            {
                var p=rest[i];
                weave.Add(new Vector4(p.x,p.y,p.z,bones[i]==Head ? 0 : 1));
            }
            Skin.SetUVs(0,weave);
            Skin.SetTriangles(indices,0);
        }

        void Limb(int bone,Vector3 start,Vector3 end) => joints[bone]=Segment(start,end);

        internal void Pose(float cycle,float weight,Good cargo,float strike,float tend=0,float lift=0)
        {
            var pose=(cycle,weight,cargo,strike,tend,lift);
            if(previous==pose) return;
            previous=pose;
            bool loaded=cargo!=Good.None;
            float wave=Sin(2*PI*cycle)*weight;
            float rise=-.017f*Cos(4*PI*cycle-1)*weight-(loaded ? .014f : 0)-strike*.035f;
            // Drop the hips over planted boots, then fold towards the bed.
            var shift=new Vector3(.018f*wave,rise-.166f*tend,-.046f*tend);
            var pivot=Vector3.up*.55f;
            var torso=Matrix4x4.Translate(pivot+shift)*Matrix4x4.Rotate(
                Quaternion.Euler((loaded ? 7 : 0)+strike*16+46*tend,loaded ? 0 : wave*8,0))*Matrix4x4.Translate(-pivot);
            joints[(int)Bone.Coat]=torso;
            var gaze=Quaternion.Euler(strike*12-6+52*tend,wave*3,0);
            var handle=shift+new Vector3(0,.64f-.17f*tend,.245f+.144f*tend);
            Grip=handle*stature;
            Belt=torso.MultiplyPoint3x4(new Vector3(.078f*waist,.569f,0))*stature;
            for(int side=0;side<2;side++)
            {
                float s=side==0 ? -1 : 1;
                int leg=(int)Bone.LThigh+side*6,arm=leg+3;
                float phase=Repeat(cycle+side*.5f,1);
                var step=ValleyWorld.WalkingRig.Foot(phase)*weight;
                var boot=new Vector3(s*.053f,step.y,step.x);
                var hip=shift+new Vector3(s*.046f,.556f,0);
                float roll=ValleyWorld.WalkingRig.BootRoll(phase,weight);
                var contact=Vector3.forward*(roll>0 ? -.056f : .112f);
                var rotation=Quaternion.Euler(-roll*Rad2Deg,0,0);
                joints[leg+2]=Matrix4x4.TRS(boot+contact-rotation*contact,rotation,Vector3.one);
                var ankle=joints[leg+2].MultiplyPoint3x4(Vector3.up*.06f);
                var reach=ankle-hip;
                var bend=Vector3.ProjectOnPlane(Vector3.forward,reach).normalized;
                var knee=(hip+ankle)*.5f+bend*Sqrt(Max(.0009f,.256f*.256f-reach.sqrMagnitude*.25f));
                Limb(leg,hip,knee);
                Limb(leg+1,knee,ankle);
                var shoulder=torso.MultiplyPoint3x4(Shoulder(s));
                var hand=cargo==Good.Bread ? handle+new Vector3(s*.127f,-.087f,.015f)
                    : loaded ? handle+new Vector3(s*.17f,cargo==Good.Plank ? -.065f : -.098f,.021f)
                    : shoulder+new Vector3(s*(.026f+(waist-1)*.056f),-.337f+strike*.17f,.032f-step.x*.87f+strike*.24f);
                if(!loaded)
                    hand=Vector3.Lerp(hand,side==0 ? new Vector3(-.174f,.296f,.195f) :
                        new Vector3(.084f,.166f,.337f),tend);
                if(side==1)
                {
                    var raised=shoulder+new Vector3(.085f,.21f,.197f);
                    var impact=shoulder+new Vector3(.042f,-.21f,.311f);
                    hand=Vector3.Lerp(hand,Vector3.Lerp(raised,impact,strike),lift);
                    ToolGrip=hand*stature;
                }
                var elbow=(shoulder+hand)*.5f+new Vector3(s*.022f,loaded ? -.071f : 0,loaded ? -.09f : -.069f);
                Limb(arm,shoulder,elbow);
                Limb(arm+1,elbow,hand);
                joints[arm+2]=Matrix4x4.Translate(hand);
            }
            PoseSkin(torso,gaze);
            if(cloakEnd>0)
            {
                // Leave the shoulders pinned. The lower folds lag behind the hips.
                float sweep=Sin(2*PI*cycle-.7f)*weight;
                for(int i=cloakStart;i<cloakEnd;i++)
                {
                    float fall=InverseLerp(.8f,.28f,rest[i].y);
                    float drag=fall*fall;
                    posed[i]+=new Vector3(.052f*sweep,.029f*weight,-.085f*weight)*drag;
                }
            }
            Skin.vertices=posed;
            Skin.RecalculateNormals();
            Skin.RecalculateBounds();
        }
    }
}
