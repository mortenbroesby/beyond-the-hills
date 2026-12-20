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
        (float cycle,float weight,Good cargo,float strike)? previous;
        internal Vector3 Grip {get; private set;}

        static readonly Color Wool=Tint(0xdbc5a5), Ink=Tint(0x53463f), Red=Tint(0x9d372b),
            SkinTone=Tint(0xf2bc95), Hair=Tint(0x68351f), Blue=Tint(0x455b73), Boot=Tint(0x603e2a);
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

        internal ResidentRig()
        {
            const int coat=(int)Bone.Coat, head=(int)Bone.Head;
            Oval(coat,0,.535f,0,.133f,.102f,.093f,Blue);
            Form(coat,Vector3.zero,(.54f,0,0,Boot),(.55f,.13f,.095f,Boot),(.579f,.13f,.095f,Boot),
                (.58f,.144f,.104f,Wool),(.61f,.146f,.107f,Wool),(.65f,.12f,.09f,Wool),
                (.75f,.15f,.111f,Wool),(.79f,.153f,.103f,Wool),(.795f,.153f,.103f,Ink),
                (.805f,.153f,.103f,Ink),(.81f,.15f,.10f,Wool),(.855f,.106f,.078f,Wool),
                (.86f,.076f,.069f,Ink),(.88f,.072f,.067f,Wool),(.88f,0,0,Wool));
            for(int i=0;i<16;i++)
            {
                float t=2*PI*i/16;
                Oval(coat,.134f*Sin(t),.829f,.092f*Cos(t),.011f,.017f,.011f,Ink);
                Oval(coat,.146f*Sin(t),.78f,.104f*Cos(t),.007f,.008f,.007f,Ink);
            }
            Oval(coat,0,.565f,.095f,.028f,.018f,.007f,Tint(0xbc9453));
            Oval(coat,0,.88f,0,.055f,.065f,.052f,SkinTone);

            // Chin, cheekbones, brow, headscarf, knot and woven braid.
            Form(head,Vector3.zero,(-.104f,0,0,SkinTone),(-.088f,.061f,.081f,SkinTone),
                (-.032f,.097f,.099f,SkinTone),(.036f,.1f,.101f,SkinTone),(.088f,.078f,.08f,SkinTone),
                (.11f,0,0,SkinTone));
            Oval(head,0,-.029f,.099f,.014f,.02f,.019f,SkinTone);
            Oval(head,0,-.057f,.09f,.024f,.005f,.005f,Tint(0x9e5146));
            Oval(head,0,.008f,-.044f,.11f,.115f,.089f,Hair);
            Oval(head,0,.064f,-.017f,.119f,.094f,.126f,Red);
            Oval(head,0,.043f,-.012f,.12f,.032f,.125f,Tint(0xb64c34));
            Oval(head,0,.088f,-.056f,.109f,.066f,.108f,Red);
            Oval(head,0,-.015f,-.143f,.053f,.043f,.04f,Red);
            for(int i=0;i<8;i++)
                Oval(head,i%2==0 ? .013f : -.013f,-.061f-i*.031f,-.139f,.037f-i*.002f,.034f,.031f,i==7 ? Red : Hair);

            for(int side=0;side<2;side++)
            {
                float s=side==0 ? -1 : 1;
                Oval(head,s*.042f,-.008f,.092f,.011f,.011f,.008f,Tint(0x36251f));
                Oval(head,s*.043f,.012f,.091f,.024f,.006f,.009f,Hair);
                Oval(head,s*.098f,-.018f,0,.014f,.027f,.017f,SkinTone);
                Oval(head,s*.089f,.005f,.049f,.018f,.043f,.021f,Hair);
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
            Skin=new Mesh {name="Marta"};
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

        internal void Pose(float cycle,float weight,Good cargo,float strike)
        {
            var pose=(cycle,weight,cargo,strike);
            if(previous==pose) return;
            previous=pose;
            bool loaded=cargo!=Good.None;
            float wave=Sin(2*PI*cycle)*weight;
            float rise=-.017f*Cos(4*PI*cycle-1)*weight-(loaded ? .014f : 0)-strike*.035f;
            var shift=new Vector3(.018f*wave,rise,0);
            var pivot=Vector3.up*.55f;
            var torso=Matrix4x4.Translate(pivot+shift)*Matrix4x4.Rotate(
                Quaternion.Euler((loaded ? 7 : 0)+strike*16,loaded ? 0 : wave*8,0))*Matrix4x4.Translate(-pivot);
            joints[(int)Bone.Coat]=torso;
            joints[(int)Bone.Head]=Matrix4x4.Translate(torso.MultiplyPoint3x4(Vector3.up*.97f))*
                Matrix4x4.Rotate(Quaternion.Euler(strike*12-5,wave*3,0));
            Grip=shift+new Vector3(0,.64f,.245f);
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
                var hand=loaded ? Grip+new Vector3(s*.17f,cargo==Good.Plank ? -.065f : -.098f,.021f)
                    : shoulder+new Vector3(s*.041f,-.351f+strike*.19f,.032f-step.x*.87f+strike*.24f);
                var elbow=(shoulder+hand)*.5f+new Vector3(s*.039f,loaded ? -.071f : 0,loaded ? -.09f : -.069f);
                Limb(arm,shoulder,elbow);
                Limb(arm+1,elbow,hand);
                joints[arm+2]=Matrix4x4.Translate(hand);
            }
            for(int i=0;i<posed.Length;i++) posed[i]=joints[bones[i]].MultiplyPoint3x4(rest[i]);
            Skin.vertices=posed;
            Skin.RecalculateNormals();
            Skin.RecalculateBounds();
        }
    }
}
