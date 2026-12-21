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

        static readonly Color Ink=Tint(0x48342c), Red=Tint(0x8e3727), Boot=Tint(0x583929),
            Ivory=Tint(0xead8b8), HeartThread=Tint(0xae8761), Brass=Tint(0xad814e);
        readonly float stature;
        static readonly (int coat,int trousers,int hair,int skin,float height)[] Wardrobe={
            (0xdacbb2,0x3e5264,0x693c28,0xe1aa87,.95f), // Marta
            (0xd9cdb5,0x763c3a,0xbbb0a0,0xd39f7e,.92f), // Liv
            (0x3b4e5e,0x896343,0x784322,0xb87b55,1.04f), // Erik
            (0x44664c,0x695343,0x39251f,0xae6038,.98f), // Signe
            (0xa37645,0x536178,0xe3dbc9,0xd3a282,.96f), // Nils
            (0x426746,0x8e492f,0xa57748,0xd79c73,.94f), // Ida
            (0xb7ab7b,0x4e5360,0x863f22,0xc08866,1.06f), // Oskar
            (0x305749,0x59483c,0x65311e,0xd89777,.97f), // Freja
            (0xb54c32,0x354858,0xe3aa52,0xc48559,.99f), // Astrid
            (0x285254,0x354858,0x532d1d,0xc98e66,1.02f) // Runa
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
            var dress=Wardrobe[face];
            stature=dress.height;
            if(face==0 && name=="Marta")
            {
                blends=ReadMarta();
                bind=BindMarta();
            }
            else BuildResident(face);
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

        void BuildResident(int face)
        {
            var Wool=Tint(Wardrobe[face].coat);
            var Blue=Tint(Wardrobe[face].trousers);
            var SkinTone=Tint(Wardrobe[face].skin);
            var Hair=Tint(Wardrobe[face].hair);
            const int coat=(int)Bone.Coat;
            bool knit=face==1 || face==4;
            float build=face==2 || face==6 ? 1.08f : face==1 ? .97f : 1;
            var seam=Color.Lerp(Wool,Ink,.37f);

            // Hip, waist and rib cage are separate sections. Drop the shoulder
            // line towards the sleeve, leaving a visible neck above the collar.
            Form(coat,Vector3.zero,(.484f,0,0,Blue),(.519f,.086f,.064f,Blue),
                (.553f,.093f,.069f,Blue),(.601f,.084f,.064f,Blue),(.625f,.078f,.062f,Ink),
                (.63f,.077f,.061f,Boot),(.645f,.077f,.061f,Boot),(.65f,.078f,.061f,Ink));
            Form(coat,Vector3.zero,(.644f,.079f,.064f,seam),(.653f,.084f,.065f,Wool),
                (.664f,.088f,.068f,Wool),(.674f,.084f,.067f,seam),(.681f,.084f,.066f,Wool),
                (.702f,.08f,.062f,Wool),(.747f,.087f,.071f,Wool),(.78f,.094f,.077f,Wool),
                (.81f,.099f,.072f,Wool),(.838f,.11f,.058f,Wool),(.853f,.101f,.053f,Wool),
                (.871f,.053f,.043f,Wool),(.882f,.043f,.038f,seam),(.888f,.041f,.039f,Wool),
                (.89f,.026f,.027f,Wool));
            Oval(coat,0,.637f,.064f,.015f,.009f,.004f,Brass);
            Form(coat,Vector3.zero,(.85f,.04f,.038f,SkinTone*.78f),(.89f,.032f,.034f,SkinTone*.88f),
                (.93f,.034f,.038f,SkinTone),(.958f,.039f,.044f,SkinTone));
            if(knit)
            {
                var yarn=Ivory;
                // Continuous knitted diamonds along the sweater yoke.
                Vector3 Stitch(float angle,float level) =>
                    new Vector3(Lerp(.098f,.109f,level)*Sin(angle),.802f+.036f*level,
                        Lerp(.077f,.061f,level)*Cos(angle));
                for(int i=0;i<18;i++)
                {
                    float t=i*PI/9;
                    Cord(coat,yarn,.0026f,Stitch(t,0),Stitch(t+.09f,.48f),Stitch(t+.175f,1),
                        Stitch(t+.26f,.48f),Stitch(t+.349f,0));
                }
            }
            else
            {
                Cord(coat,seam,.004f,new(0,.655f,.067f),new(0,.704f,.063f),
                    new(0,.779f,.078f),new(0,.848f,.057f));
                for(int i=0;i<4;i++) Oval(coat,0,.697f+.041f*i,.069f+.011f*Sin(i),.004f,.005f,.004f,Brass);
            }
            if(face==1 || face==5)
                Form(coat,Vector3.zero,(.23f,0,0,Ink),(.235f,.138f,.12f,Blue),
                    (.247f,.137f,.119f,HeartThread),(.258f,.135f,.117f,Blue),(.54f,.099f,.073f,Blue),(.625f,.086f,.065f,Blue));
            if(face==6 || face==1)
            {
                var bib=face==6 ? Boot : Blue;
                for(int s=-1;s<=1;s+=2)
                    Cord(coat,bib,.01f,new(s*.049f,.76f,.071f),new(s*.064f,.82f,.056f),
                        new(s*.066f,.868f,0),new(s*.058f,.794f,-.062f));
                Form(coat,new Vector3(0,0,.071f),(.585f,.069f,.009f,bib),(.704f,.059f,.011f,bib),
                    (.774f,.054f,.012f,bib),(.782f,.056f,.011f,HeartThread));
            }
            if(face==7)
            {
                Oval(coat,0,.871f,0,.068f,.032f,.052f,Red);
                Cord(coat,Red,.016f,new(.041f,.865f,.036f),new(.044f,.818f,.068f),new(.032f,.718f,.074f));
            }
            if(face==Worker.HeroFace) TravellingGear(Hair);
            for(int i=0;i<rest.Count;i++)
                rest[i]=Vector3.Scale(rest[i],new Vector3(build,1,build));
            Features(face,SkinTone,Hair);
            for(int side=0;side<2;side++)
            {
                float s=side==0 ? -1 : 1;
                int leg=(int)Bone.LThigh+side*6,arm=leg+3;
                // Cloth bunches at knee, boot top and elbow. Long bone Y is
                // measured between the animated joints, radii in world units.
                Form(leg,Vector3.zero,(-.11f,0,0,Blue),(0,.049f,.065f,Blue),(.21f,.048f,.061f,Blue),
                    (.63f,.039f,.049f,Blue),(.82f,.038f,.041f,Blue*.84f),(.89f,.041f,.044f,Blue),
                    (1,.038f,.04f,Blue),(1.13f,0,0,Blue));
                Form(leg+1,Vector3.zero,(-.13f,0,0,Blue),(0,.037f,.04f,Blue),(.12f,.039f,.043f,Blue),
                    (.38f,.04f,.044f,Blue),(.56f,.034f,.038f,Blue*.82f),(.6f,.039f,.042f,Blue),
                    (.64f,.035f,.038f,Blue),(.66f,.031f,.033f,Boot),(.69f,.034f,.035f,Boot),
                    (.73f,.031f,.033f,Ink),(.96f,.028f,.03f,Boot),(1.11f,0,0,Boot));
                Form(leg+2,new Vector3(0,0,.028f),(0,0,0,Ink),(0,.034f,.084f,Ink),
                    (.011f,.035f,.085f,Ink),(.017f,.034f,.084f,Boot),(.035f,.033f,.079f,Boot),
                    (.047f,.032f,.061f,Boot),(.071f,.025f,.039f,Boot),(.08f,0,0,Boot));
                Form(arm,Vector3.zero,(-.18f,0,0,Wool),(-.13f,.024f,.026f,Wool),
                    (0,.036f,.039f,Wool),(.26f,.038f,.042f,Wool),(.7f,.033f,.036f,Wool),
                    (.84f,.034f,.037f,seam),(.87f,.035f,.037f,Wool),(1,.032f,.034f,Wool),(1.14f,0,0,Wool));
                Form(arm+1,Vector3.zero,(-.17f,0,0,Wool),(0,.032f,.034f,Wool),
                    (.19f,.036f,.038f,Wool),(.28f,.032f,.035f,seam),(.32f,.039f,.04f,Wool),
                    (.45f,.037f,.038f,Wool),(.47f,.03f,.031f,seam),(.49f,.026f,.028f,SkinTone),
                    (.91f,.018f,.02f,SkinTone),(1,.018f,.019f,SkinTone),(1.08f,0,0,SkinTone));
                for(int lace=0;lace<3;lace++)
                {
                    float z=.036f+.012f*lace;
                    Cord(leg+2,HeartThread,.0018f,new(-.022f,.051f,z),new(0,.077f-.005f*lace,z+.006f),new(.022f,.051f,z));
                }
                Oval(arm+2,0,0,0,.017f,.03f,.025f,SkinTone);
                for(int finger=0;finger<4;finger++)
                    Oval(arm+2,0,-.027f,-.016f+.011f*finger,.011f,.021f,.006f,SkinTone);
                Oval(arm+2,-s*.014f,.004f,.015f,.009f,.02f,.013f,SkinTone);
            }
        }

        void Limb(int bone,Vector3 start,Vector3 end)
        {
            if(bind!=null) { joints[bone]=Segment(start,end); return; }
            var axis=end-start;
            joints[bone]=Matrix4x4.TRS(start,Quaternion.FromToRotation(Vector3.up,axis),
                new Vector3(1,axis.magnitude,1));
        }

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
            if(bind==null) joints[Head]=Matrix4x4.Translate(torso.MultiplyPoint3x4(Vector3.up*.978f))*
                Matrix4x4.Rotate(gaze)*Matrix4x4.Scale(new Vector3(.5f,.64f,.63f));
            var handle=shift+new Vector3(0,.64f-.17f*tend,.245f+.144f*tend);
            Grip=handle*stature;
            Belt=torso.MultiplyPoint3x4(bind==null ? new Vector3(.084f,.64f,0)
                : new Vector3(.078f,.569f,0))*stature;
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
                var shoulder=torso.MultiplyPoint3x4(bind==null ? new Vector3(s*.105f,.829f,0)
                    : new Vector3(s*.5f,4.11f,0)*SculptScale);
                var hand=cargo==Good.Bread ? handle+new Vector3(s*.127f,-.087f,.015f)
                    : loaded ? handle+new Vector3(s*.17f,cargo==Good.Plank ? -.065f : -.098f,.021f)
                    : shoulder+new Vector3(s*.026f,-.377f+strike*.19f,.032f-step.x*.87f+strike*.24f);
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
            if(bind!=null) PoseMarta(torso,gaze);
            else for(int i=0;i<posed.Length;i++) posed[i]=joints[bones[i]].MultiplyPoint3x4(rest[i])*stature;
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
