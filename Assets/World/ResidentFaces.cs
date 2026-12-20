using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class ResidentRig
    {
        const int Head=(int)Bone.Head;
        const int SkullSides=32;

        // Section measurements separate the projecting chin from the back of
        // the skull. The bridge of the nose, sockets and cheeks are part of
        // the same surface, including in profile.
        void Features(int face,Color skin,Color hair)
        {
            bool broad=face==2 || face==6;
            bool mature=face==1 || face==4;
            var shadow=Color.Lerp(skin,Ink,.3f);
            var cheek=Color.Lerp(skin,Tint(0xad5344),.18f);
            var lips=Color.Lerp(skin,Tint(0x75392e),.57f);
            float jaw=broad ? .086f : mature ? .078f : .07f;
            void Slice(float y,float width,float front,float rear,float nose,Color dye,bool first=false)
            {
                int start=rest.Count;
                for(int i=0;i<SkullSides;i++)
                {
                    float t=i*2*PI/SkullSides;
                    float x=Sin(t)*width;
                    float c=Cos(t);
                    float z=(front+rear)*.5f+c*(front-rear)*.5f;
                    var colour=dye;
                    if(c>0)
                    {
                        float socket=Exp(-Pow((Abs(x)-.042f)/.026f,2)-Pow(y/.017f,2));
                        float cheekbone=Exp(-Pow((Abs(x)-.06f)/.032f,2)-Pow((y+.03f)/.03f,2));
                        z+=nose*Exp(-Pow(x/.016f,2))+.008f*cheekbone-.006f*socket;
                        colour=Color.Lerp(colour,shadow,socket);
                        colour=Color.Lerp(colour,cheek,cheekbone);
                    }
                    rest.Add(new Vector3(x,y,z));
                    colours.Add(colour);
                    bones.Add(Head);
                }
                if(!first) JoinRing(start,SkullSides);
            }
            Slice(-.119f,0,.063f,.063f,0,shadow,true);
            Slice(-.115f,.031f,.091f,.016f,0,skin);
            Slice(-.105f,.049f,.103f,-.015f,0,skin);
            Slice(-.091f,jaw,.103f,-.045f,0,skin);
            Slice(-.079f,jaw+.009f,.102f,-.067f,0,cheek);
            Slice(-.065f,.092f,.108f,-.091f,0,skin);
            Slice(-.05f,.097f,.105f,-.107f,.005f,skin);
            Slice(-.043f,.099f,.104f,-.113f,.018f,shadow);
            Slice(-.037f,.101f,.104f,-.115f,broad ? .042f : .035f,cheek);
            Slice(-.031f,.103f,.105f,-.119f,.032f,skin);
            Slice(-.019f,.104f,.105f,-.121f,.022f,skin);
            Slice(-.004f,.103f,.105f,-.122f,.012f,skin);
            Slice(.011f,.102f,.109f,-.123f,.007f,skin);
            Slice(.021f,.103f,.11f,-.121f,.003f,skin);
            Slice(.044f,.103f,.107f,-.113f,0,skin);
            Slice(.073f,.098f,.098f,-.106f,0,skin);
            Slice(.1f,.073f,.073f,-.085f,0,skin);
            Slice(.119f,.042f,.039f,-.058f,0,hair);
            Slice(.125f,0,0,0,0,hair);

            Cord(Head,lips,.0034f,new(-.03f,-.063f,.103f),new(-.012f,-.064f,.109f),
                new(0,-.065f,.11f),new(.012f,-.064f,.109f),new(.03f,-.062f,.103f));
            Cord(Head,cheek,.0034f,new(-.02f,-.068f,.105f),new(0,-.07f,.109f),new(.02f,-.068f,.105f));
            for(int side=-1;side<=1;side+=2)
            {
                float s=side;
                Oval(Head,s*.104f,-.022f,-.005f,.012f,.026f,.017f,cheek);
                Oval(Head,s*.112f,-.021f,0,.005f,.014f,.01f,shadow);
                Oval(Head,s*.014f,-.04f,.116f,.009f,.006f,.009f,cheek);
                Oval(Head,s*.011f,-.044f,.121f,.004f,.002f,.003f,Ink);
                // The eyelid, rather than a round eyeball, shapes the visible iris.
                var lid=Color.Lerp(shadow,Ink,.44f);
                Oval(Head,s*.042f,-.004f,.094f,.016f,.0058f,.004f,Tint(0xc5ac90));
                Oval(Head,s*.041f,-.004f,.098f,.0056f,.0059f,.002f,Tint(0x383330));
                Cord(Head,lid,.0025f,new(s*.025f,-.005f,.101f),new(s*.039f,.001f,.1f),new(s*.051f,0,.095f),new(s*.061f,-.003f,.09f));
                Cord(Head,Color.Lerp(hair,Ink,.48f),.004f,new(s*.022f,.015f,.11f),new(s*.042f,.019f,.104f),
                    new(s*.055f,.02f,.097f),new(s*.072f,.016f,.081f));
                if(mature)
                    Cord(Head,shadow,.0018f,new(s*.03f,-.014f,.106f),new(s*.05f,-.016f,.097f),new(s*.064f,-.012f,.09f));
                if(face==4)
                {
                    var rim=new Vector3[21];
                    for(int i=0;i<rim.Length;i++)
                    {
                        float t=i*PI/10;
                        rim[i]=new Vector3(s*.043f+.029f*Cos(t),-.007f+.024f*Sin(t),.115f);
                    }
                    Cord(Head,Boot,.0024f,rim);
                    Cord(Head,Boot,.0028f,new(0,0,.124f),new(s*.015f,0,.115f));
                    Cord(Head,Boot,.0025f,new(s*.072f,0,.115f),new(s*.108f,0,-.008f));
                }
                if(broad || face==4)
                    Cord(Head,hair,.01f,new(s*.003f,-.052f,.114f),new(s*.022f,-.054f,.112f),
                        new(s*.039f,-.061f,.099f),new(s*.048f,-.071f,.086f));
            }
            if(broad)
            {
                for(int i=-8;i<=8;i++)
                {
                    float u=i/8f;
                    Cord(Head,hair*(.91f+.1f*Cos(i*7)),.01f,
                        new(u*.096f,-.078f+.046f*u*u,.104f-.066f*u*u),
                        new(u*.085f,-.105f+.035f*u*u,.105f-.044f*u*u),
                        new(u*.058f,-.136f+.026f*u*u,.085f-.031f*u*u));
                }
            }
            HairAndHeadwear(face,hair);
        }

        void HairAndHeadwear(int face,Color hair)
        {
            // The hairline dips at the temples and runs behind the ears.
            for(int j=0;j<=10;j++)
            {
                int start=rest.Count;
                for(int i=0;i<SkullSides;i++)
                {
                    float t=i*2*PI/SkullSides;
                    float line=.054f-.144f*Pow((1-Cos(t))*.5f,.7f);
                    float a=Lerp(Asin(line/.148f),PI/2,j/10f);
                    float wave=.003f*Sin(11*t+3*a);
                    rest.Add(new Vector3((.119f+wave)*Sin(t)*Cos(a),.15f*Sin(a),(.135f+wave)*Cos(t)*Cos(a)-.009f));
                    bones.Add(Head);
                    colours.Add(hair*(.91f+.12f*Sin(11*t+3*a)));
                }
                if(j>0) JoinRing(start,SkullSides);
            }
            for(int s=-1;s<=1;s+=2)
            for(int i=0;i<4;i++)
            {
                float y=.006f*i;
                Cord(Head,hair*(1.15f-.095f*i),.009f,new(s*.008f,.061f+y,.112f-y*.4f),
                    new(s*.051f,.047f+y,.105f),new(s*.088f,.024f+y,.076f),
                    new(s*.105f,-.012f+y,.036f),new(s*.106f,-.026f+y,.012f));
            }
            if(face==0)
            {
                // A rust-coloured kerchief gathered at the nape.
                for(int j=0;j<=9;j++)
                {
                    int start=rest.Count;
                    for(int i=0;i<SkullSides;i++)
                    {
                        float t=i*2*PI/SkullSides;
                        float a=Lerp(.53f*Cos(t)+.05f,PI/2,j/9f);
                        float fold=.002f*Sin(t*8+2*a);
                        rest.Add(new Vector3((.128f+fold)*Sin(t)*Cos(a),.16f*Sin(a),
                            (.156f+fold)*Cos(t)*Cos(a)-.011f));
                        bones.Add(Head);
                        colours.Add(j==0 ? Tint(0xc18a60) : Red*(.91f+.12f*Cos(8*t+a)));
                    }
                    if(j>0) JoinRing(start,SkullSides);
                }
                Oval(Head,0,-.066f,-.148f,.027f,.023f,.024f,Red);
                for(int s=-1;s<=1;s+=2)
                    Cord(Head,Red,.013f,new(0,-.063f,-.152f),new(.022f*s,-.114f,-.17f),new(.04f*s,-.166f,-.151f));
            }
            if(face==1 || face==3 || face==5 || face==7)
            {
                float drop=face==5 ? .115f : .057f;
                Oval(Head,0,face==1 ? .048f : -.057f,-.122f,.061f,drop,.054f,hair);
            }
            if(face==2 || face==4)
            {
                var hat=face==2 ? Tint(0x5c4938) : Tint(0x9b8054);
                Form(Head,new Vector3(0,0,-.01f),(.043f,.129f,.141f,Ink),(.057f,.132f,.144f,hat),
                    (.071f,.129f,.144f,hat),(.114f,.118f,.128f,hat),(.14f,.094f,.102f,hat),(.154f,0,0,hat));
                Oval(Head,0,.054f,.041f,face==2 ? .112f : .162f,.009f,.141f,hat);
            }
        }
    }
}
