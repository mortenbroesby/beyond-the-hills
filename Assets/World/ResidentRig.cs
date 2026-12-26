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
        (float cycle,float weight,Good cargo,float strike,float tend,float lift,float run)? previous;
        internal Vector3 Belt {get; private set;}
        internal Vector3 ToolGrip {get; private set;}
        internal Vector3 Grip {get; private set;}

        const int Head=(int)Bone.Head;
        readonly Traveller traveller;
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
            if(face==Worker.HeroFace)
            {
                traveller=new Traveller();
                Skin=traveller.Skin;
                return;
            }
            blends=ReadSkin(design.asset,variant);
            bind=BindSkin();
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

        internal void Pose(float cycle,float weight,Good cargo,float strike,float tend=0,float lift=0,float run=0)
        {
            run*=weight;
            var pose=(cycle,weight,cargo,strike,tend,lift,run);
            if(previous==pose) return;
            previous=pose;
            bool loaded=cargo!=Good.None;
            float wave=Sin(2*PI*cycle)*weight;
            float rise=-.017f*Cos(4*PI*cycle-1)*weight-(loaded ? .014f : 0)-strike*.035f;
            // Drop the hips over planted boots, then fold towards the bed.
            var shift=new Vector3(.018f*wave,rise-.166f*tend,-.046f*tend);
            var pivot=Vector3.up*.55f;
            var torso=Matrix4x4.Translate(pivot+shift)*Matrix4x4.Rotate(
                Quaternion.Euler((loaded ? 7 : 0)+run*10+strike*16+46*tend,loaded ? 0 : wave*8,0))*Matrix4x4.Translate(-pivot);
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
                // The traveller's left boot is behind at cycle zero. Pump the
                // opposite arm with a bent elbow and fixed segment lengths.
                var runningElbow=shoulder;
                if(run>0 && !loaded)
                {
                    float swing=-s*Cos(2*PI*cycle);
                    float upper=.57f*swing-.32f,forearm=upper+1.57f;
                    runningElbow+=new Vector3(s*.024f,-.15f*Cos(upper),.15f*Sin(upper));
                    var palm=runningElbow+new Vector3(-s*.018f,-.16f*Cos(forearm),.16f*Sin(forearm));
                    hand=Vector3.Lerp(hand,palm,run);
                }
                if(side==1)
                {
                    var raised=shoulder+new Vector3(.085f,.21f,.197f);
                    var impact=shoulder+new Vector3(.042f,-.21f,.311f);
                    hand=Vector3.Lerp(hand,Vector3.Lerp(raised,impact,strike),lift);
                    ToolGrip=hand*stature;
                }
                var elbow=(shoulder+hand)*.5f+new Vector3(s*.022f,loaded ? -.071f : 0,loaded ? -.09f : -.069f);
                if(!loaded) elbow=Vector3.Lerp(elbow,runningElbow,run);
                Limb(arm,shoulder,elbow);
                Limb(arm+1,elbow,hand);
                joints[arm+2]=Matrix4x4.Translate(hand);
            }
            if(traveller!=null)
            {
                traveller.Pose(cycle,weight,torso,joints,loaded,strike,tend,lift,stature,run);
                return;
            }
            PoseSkin(torso,gaze);
            Skin.vertices=posed;
            Skin.RecalculateNormals();
            Skin.RecalculateBounds();
        }
    }
}
