using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    // One mesh in a boot-centred frame. +Z is the resident's gaze, +Y is up.
    // The section profiles and colours are authored here in walking-step units.
    internal sealed class ResidentRig
    {
        const int Sides=12;
        enum Bone { Coat, Head, LThigh, LShin, LBoot, LArm, LSleeve, LHand,
            RThigh, RShin, RBoot, RArm, RSleeve, RHand, Count }
        readonly Matrix4x4[] joints=new Matrix4x4[(int)Bone.Count];
        readonly List<int> bones=new List<int>();
        readonly List<Vector3> rest=new List<Vector3>();
        readonly List<Color> colours=new List<Color>();
        readonly List<int> indices=new List<int>();
        readonly Vector3[] posed;
        internal readonly Mesh Skin;
        (float cycle,float weight,Good cargo,float strike,float tend)? previous;
        internal Vector3 Grip {get; private set;}

        static readonly Color Ink=Tint(0x48342c), Red=Tint(0xbe3526), Boot=Tint(0x774324),
            Ivory=Tint(0xffe6b6), Brass=Tint(0xffbf55);
        readonly float stature;
        static readonly (int coat,int trousers,int hair,int skin,float height)[] Wardrobe={
            (0xffe4b7,0x365985,0xbe5623,0xffbd8c,.95f), // Marta
            (0xffefd0,0x8c3743,0xddd2bb,0xf6b68d,.92f), // Liv
            (0x38577d,0xab7744,0x784322,0xe89a63,1.04f), // Erik
            (0x44664c,0x695343,0x39251f,0xae6038,.98f), // Signe
            (0xde9030,0x536178,0xe3dbc9,0xf1ba8c,.96f), // Nils
            (0x426746,0x8e492f,0xe2a348,0xffbe8a,.94f), // Ida
            (0xb7ab7b,0x4e5360,0xbb501d,0xeaa071,1.06f), // Oskar
            (0x305749,0x59483c,0x65311e,0xffac79,.97f) // Freja
        };
        static Color Tint(int rgb) => new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);

        // A stack of elliptical rings. Each ring has its own radius and dye.
        void Form(int bone,Vector3 centre,params (float y,float x,float z,Color dye)[] rings)
        {
            for(int j=0;j<rings.Length;j++)
            {
                var r=rings[j];
                int start=rest.Count;
                for(int i=0;i<Sides;i++)
                {
                    float angle=2*PI*i/Sides;
                    rest.Add(centre+new Vector3(r.x*Sin(angle),r.y,r.z*Cos(angle)));
                    bones.Add(bone);
                    colours.Add(r.dye);
                    if(j==0) continue;
                    int a=start+i,b=start+(i+1)%Sides;
                    indices.Add(a-Sides); indices.Add(b-Sides); indices.Add(a);
                    indices.Add(a); indices.Add(b-Sides); indices.Add(b);
                }
            }
        }

        void Oval(int bone,float x,float y,float z,float w,float h,float d,Color colour)
        {
            Form(bone,new Vector3(x,y,z),(-h,0,0,colour),(-h*.68f,w*.76f,d*.76f,colour),
                (0,w,d,colour),(h*.68f,w*.76f,d*.76f,colour),(h,0,0,colour));
        }

        internal ResidentRig(int face,string name)
        {
            var dress=Wardrobe[face];
            stature=dress.height;
            var Wool=Tint(dress.coat);
            var Blue=Tint(dress.trousers);
            var SkinTone=Tint(dress.skin);
            var Hair=Tint(dress.hair);
            Color pattern=face==0 ? Red : face==1 || face==4 ? Ivory : Ink;
            const int coat=(int)Bone.Coat, head=(int)Bone.Head;
            Oval(coat,0,.535f,0,.133f,.102f,.093f,Blue);
            Form(coat,Vector3.zero,(.54f,0,0,Boot),(.55f,.13f,.095f,Boot),(.579f,.13f,.095f,Boot),
                (.58f,.144f,.104f,Wool),(.61f,.146f,.107f,Wool),(.65f,.12f,.09f,Wool),
                (.75f,.15f,.111f,Wool),(.79f,.153f,.103f,Wool),(.795f,.153f,.103f,Ink),
                (.805f,.153f,.103f,Ink),(.81f,.15f,.10f,Wool),(.855f,.106f,.078f,Wool),
                (.86f,.076f,.069f,Ink),(.88f,.072f,.067f,Wool),(.88f,0,0,Wool));
            if(face==0 || face==1 || face==4)
            for(int i=0;i<16;i++)
            {
                float t=2*PI*i/16;
                Oval(coat,.134f*Sin(t),.829f,.092f*Cos(t),.011f,.017f,.011f,pattern);
                Oval(coat,.146f*Sin(t),.78f,.104f*Cos(t),.007f,.008f,.007f,pattern);
            }
            if(face==1 || face==5)
                Form(coat,Vector3.zero,(.296f,0,0,Ink),(.30f,.189f,.142f,Blue),
                    (.324f,.188f,.14f,Ivory),(.34f,.185f,.14f,Blue),(.59f,.134f,.112f,Blue));
            if(face==0 || face==1 || face==6)
            {
                var bib=face==6 ? Boot : Blue;
                Oval(coat,0,.668f,.093f,.114f,.126f,.032f,bib);
                for(int sign=-1;sign<=1;sign+=2)
                {
                    Oval(coat,.079f*sign,.751f,.089f,.022f,.107f,.029f,bib);
                    Oval(coat,.079f*sign,.755f,.119f,.012f,.012f,.007f,Brass);
                }
                Oval(coat,0,.694f,.124f,.065f,.037f,.009f,bib*.78f);
            }
            else for(int i=0;i<3;i++) Oval(coat,0,.64f+.069f*i,.114f,.011f,.011f,.01f,Brass);
            Oval(coat,0,.565f,.095f,.028f,.018f,.007f,Brass);
            Oval(coat,0,.88f,0,.055f,.065f,.052f,SkinTone);
            if(face==7)
            {
                Oval(coat,0,.866f,0,.129f,.06f,.103f,Red);
                Oval(coat,.064f,.741f,.115f,.042f,.162f,.02f,Red);
            }

            // Broad cheek planes, a lifted gaze and small catches of light.
            Oval(head,0,0,0,.112f,.118f,.108f,SkinTone);
            Oval(head,0,-.025f,.105f,.018f,.017f,.023f,SkinTone);
            for(int j=-3;j<=3;j++)
                Oval(head,j*.009f,-.058f+.0013f*j*j,.092f,.006f,.004f,.007f,Tint(0x8a392b));
            Oval(head,0,.012f,-.045f,.121f,.125f,.096f,Hair);
            if(face==0)
            {
                Oval(head,0,.089f,-.015f,.13f,.106f,.135f,Red);
                Oval(head,0,.053f,-.009f,.136f,.031f,.136f,Tint(0xdf4931));
                Oval(head,0,.191f,-.07f,.047f,.047f,.047f,Red);
                for(int i=0;i<18;i++)
                {
                    float t=i*PI/9;
                    Oval(head,.125f*Sin(t),.094f,.13f*Cos(t)-.015f,.01f,.018f,.011f,Ivory);
                }
                for(int i=0;i<8;i++)
                    Oval(head,i%2==0 ? .013f : -.013f,-.061f-i*.031f,-.136f,.037f-i*.002f,.034f,.031f,i==7 ? Red : Hair);
            }
            if(face==1 || face==5)
                Oval(head,0,face==1 ? .105f : -.068f,-.138f,.08f,face==1 ? .079f : .141f,.071f,Hair);
            if(face==2 || face==4)
            {
                var hat=face==2 ? Tint(0x765030) : Tint(0xb78a4b);
                Oval(head,0,.095f,-.015f,.142f,.076f,.134f,hat);
                Oval(head,0,.058f,.047f,face==2 ? .121f : .174f,.016f,.136f,hat);
            }
            if(face==3 || face==7)
            {
                Oval(head,0,.079f,-.007f,.123f,.083f,.115f,Hair);
                for(int i=0;i<13;i++)
                {
                    float t=i*2*PI/13;
                    Oval(head,.112f*Sin(t),.032f+.048f*Cos(t),-.025f+.099f*Cos(t),.052f,.065f,.05f,Hair);
                }
            }
            if(face==2 || face==6)
                Oval(head,0,-.083f,.043f,.108f,.084f,.08f,Hair);

            for(int side=0;side<2;side++)
            {
                float s=side==0 ? -1 : 1;
                Oval(head,s*.042f,-.008f,.101f,.012f,.016f,.009f,Tint(0x36251f));
                Oval(head,s*.042f-.003f,-.002f,.111f,.004f,.004f,.003f,Ivory);
                Oval(head,s*.043f,.018f,.1f,.021f,.005f,.007f,Hair);
                Oval(head,s*.112f,-.018f,0,.015f,.028f,.017f,SkinTone);
                Oval(head,s*.069f,-.035f,.08f,.021f,.012f,.009f,Color.Lerp(SkinTone,Red,.32f));
                Oval(head,s*.097f,.027f,.051f,.029f,.051f,.027f,Hair);
                if(face==2 || face==4 || face==6)
                    Oval(head,s*.036f,-.048f,.104f,.044f,.022f,.023f,Hair);
                if(face==4)
                    for(int i=0;i<16;i++)
                    {
                        float t=i*PI/8;
                        Oval(head,s*.042f+.033f*Cos(t),-.009f+.031f*Sin(t),.111f,.006f,.006f,.005f,Ink);
                    }
                int leg=(int)Bone.LThigh+side*6,arm=leg+3;
                // Long bones run from zero to one along local Y.
                Form(leg,Vector3.zero,(-.12f,0,0,Blue),(0,.074f,.082f,Blue),
                    (.47f,.073f,.077f,Blue),(1,.06f,.063f,Blue),(1.14f,0,0,Blue));
                Form(leg+1,Vector3.zero,(-.18f,0,0,Blue),(0,.062f,.068f,Blue),
                    (.47f,.065f,.066f,Blue),(.61f,.066f,.067f,Blue),(.62f,.058f,.059f,Boot),
                    (.72f,.06f,.06f,Boot),(1,.052f,.05f,Boot),(1.1f,0,0,Boot));
                Form(leg+2,new Vector3(0,0,.033f),(0,0,0,Ink),(0,.056f,.092f,Ink),
                    (.018f,.057f,.095f,Ink),(.025f,.057f,.095f,Boot),(.062f,.054f,.087f,Boot),(.09f,0,0,Boot));
                Form(arm,Vector3.zero,(-.27f,0,0,Wool),(-.13f,.051f,.051f,Wool),
                    (.12f,.062f,.063f,Wool),(.72f,.06f,.06f,Wool),(1,.054f,.055f,Wool),(1.2f,0,0,Wool));
                Form(arm+1,Vector3.zero,(-.24f,0,0,Wool),(0,.056f,.056f,Wool),
                    (.48f,.051f,.05f,Wool),(.53f,.05f,.05f,Ink),(.6f,.046f,.046f,Wool),
                    (.63f,.04f,.04f,SkinTone),(1,.031f,.031f,SkinTone),(1.06f,0,0,SkinTone));
                Oval(arm+2,0,0,0,.036f,.036f,.052f,SkinTone);
                Oval(arm+2,-s*.025f,.025f,.009f,.016f,.022f,.027f,SkinTone);
            }
            posed=new Vector3[rest.Count];
            Skin=new Mesh {name=name};
            Skin.MarkDynamic();
            Skin.SetVertices(rest);
            Skin.SetColors(colours);
            Skin.SetUVs(0,rest);
            Skin.SetTriangles(indices,0);
        }

        void Limb(int bone,Vector3 start,Vector3 end)
        {
            var axis=end-start;
            joints[bone]=Matrix4x4.TRS(start,Quaternion.FromToRotation(Vector3.up,axis),
                new Vector3(1,axis.magnitude,1));
        }

        internal void Pose(float cycle,float weight,Good cargo,float strike,float tend=0)
        {
            var pose=(cycle,weight,cargo,strike,tend);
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
            joints[(int)Bone.Head]=Matrix4x4.Translate(torso.MultiplyPoint3x4(Vector3.up*.991f))*
                Matrix4x4.Rotate(Quaternion.Euler(strike*12-14+52*tend,wave*3,0))*Matrix4x4.Scale(Vector3.one*1.25f);
            var handle=shift+new Vector3(0,.64f-.17f*tend,.245f+.144f*tend);
            Grip=handle*stature;
            for(int side=0;side<2;side++)
            {
                float s=side==0 ? -1 : 1;
                int leg=(int)Bone.LThigh+side*6,arm=leg+3;
                float phase=Repeat(cycle+side*.5f,1);
                var step=ValleyWorld.WalkingRig.Foot(phase)*weight;
                var boot=new Vector3(s*.078f,step.y,step.x);
                var hip=shift+new Vector3(s*.068f,.517f,0);
                float roll=ValleyWorld.WalkingRig.BootRoll(phase,weight);
                var contact=Vector3.forward*(roll>0 ? -.059f : .125f);
                var rotation=Quaternion.Euler(-roll*Rad2Deg,0,0);
                joints[leg+2]=Matrix4x4.TRS(boot+contact-rotation*contact,rotation,Vector3.one);
                var ankle=joints[leg+2].MultiplyPoint3x4(Vector3.up*.06f);
                var reach=ankle-hip;
                var bend=Vector3.ProjectOnPlane(Vector3.forward,reach).normalized;
                var knee=(hip+ankle)*.5f+bend*Sqrt(Max(.0009f,.237f*.237f-reach.sqrMagnitude*.25f));
                Limb(leg,hip,knee);
                Limb(leg+1,knee,ankle);
                var shoulder=torso.MultiplyPoint3x4(new Vector3(s*.139f,.808f,0));
                var hand=loaded ? handle+new Vector3(s*.17f,cargo==Good.Plank ? -.065f : -.098f,.021f)
                    : shoulder+new Vector3(s*.041f,-.351f+strike*.19f,.032f-step.x*.87f+strike*.24f);
                if(!loaded)
                    hand=Vector3.Lerp(hand,side==0 ? new Vector3(-.174f,.296f,.195f) :
                        new Vector3(.084f,.166f,.337f),tend);
                var elbow=(shoulder+hand)*.5f+new Vector3(s*.039f,loaded ? -.071f : 0,loaded ? -.09f : -.069f);
                Limb(arm,shoulder,elbow);
                Limb(arm+1,elbow,hand);
                joints[arm+2]=Matrix4x4.Translate(hand);
            }
            for(int i=0;i<posed.Length;i++) posed[i]=joints[bones[i]].MultiplyPoint3x4(rest[i])*stature;
            Skin.vertices=posed;
            Skin.RecalculateNormals();
            Skin.RecalculateBounds();
        }
    }
}
