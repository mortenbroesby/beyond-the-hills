using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        // Floor stations share a three-by-two cell footprint. All four faces
        // are visible as the room turns. The wall fittings are separate meshes.
        void WorkshopStation(Kind kind)
        {
            Color steel=Dye(0xb9c9cf), brass=Dye(0xe4ac48), leather=Dye(0x9c422b);
            void Drum(float x,float z,float bottom,float top,float radius,Color side,Color cap) =>
                Log(new Vector3(x,bottom,z),new Vector3(x,top,z),radius,side,cap);

            void Trestle(Color paint)
            {
                for(int end=-1;end<=1;end+=2)
                {
                    for(int i=-1;i<=1;i+=2)
                        Beam(new Vector3(end*.49f,.034f,i*.36f),new Vector3(end*.49f,.519f,i*.19f),.103f,paint);
                    Block(.49f*end,.227f,0,.12f,.092f,.73f,paint);
                }
                Block(0,.29f,0,1.26f,.11f,.093f,Bark);
                Block(0,.543f,0,1.373f,.125f,.705f,Heart);
            }

            switch(kind)
            {
                case Kind.Windmill:
                    // Banded millstone casing with a hoisted wooden hopper.
                    Drum(0,0,0,.486f,.443f,Pine,Heart);
                    Drum(0,0,.054f,.119f,.459f,Iron,Iron);
                    Drum(0,0,.369f,.434f,.459f,Iron,Iron);
                    Drum(0,0,.595f,.743f,.08f,Iron,Iron);
                    for(int i=-1;i<=1;i+=2)
                    {
                        Block(i*.531f,.382f,0,.136f,.764f,.218f,Red);
                        Block(0,.727f,i*.101f,1.294f,.076f,.098f,Bark);
                        Board(new Vector3(.233f*i,.893f,0),new Vector3(.06f,.326f,.477f),Pine,Quaternion.Euler(0,0,-28*i));
                        Board(new Vector3(0,.892f,.223f*i),new Vector3(.501f,.327f,.067f),Heart,Quaternion.Euler(26*i,0,0));
                    }
                    break;
                case Kind.Kiln:
                    // Concertina bellows with a brass nozzle and pump handle.
                    Block(0,.11f,0,1.25f,.22f,.743f,Slate);
                    for(int i=0;i<6;i++)
                        Drum(.146f,0,.22f+i*.084f,.304f+i*.084f,i%2==0 ? .392f : .342f,leather,Bark);
                    Drum(.146f,0,.724f,.797f,.41f,Iron,Heart);
                    Log(new Vector3(-.072f,.404f,0),new Vector3(-.644f,.404f,0),.124f,brass,Iron);
                    for(int i=-1;i<=1;i+=2)
                        Block(-.329f,.56f,i*.242f,.098f,.709f,.085f,Bark);
                    Beam(new Vector3(-.41f,.825f,0),new Vector3(.697f,.984f,0),.084f,Iron);
                    Block(.636f,.984f,0,.106f,.107f,.462f,Red);
                    break;
                case Kind.Blacksmith:
                    Drum(.054f,0,0,.38f,.37f,Bark,Heart);
                    Drum(.054f,0,.217f,.306f,.385f,Iron,Iron);
                    Block(.054f,.424f,0,.754f,.125f,.503f,Iron);
                    Block(.054f,.576f,0,.431f,.246f,.342f,Slate);
                    Block(.134f,.769f,0,.916f,.197f,.415f,Iron);
                    Block(.134f,.876f,0,.945f,.06f,.43f,steel);
                    for(int i=0;i<4;i++)
                        Log(new Vector3(-.31f-i*.099f,.766f+i*.018f,0),
                            new Vector3(-.409f-i*.099f,.784f+i*.018f,0),.131f-i*.03f,Slate,steel);
                    Block(.434f,.914f,.081f,.086f,.021f,.086f,Iron);
                    break;
                case Kind.Carpenter:
                    Trestle(Red);
                    // Wooden screw vise and the joiner's bright brass rule.
                    for(int i=-1;i<=1;i+=2) Block(-.385f+.159f*i,.709f,0,.123f,.261f,.538f,Bark);
                    Log(new Vector3(-.679f,.686f,0),new Vector3(-.143f,.686f,0),.061f,Iron,brass);
                    Beam(new Vector3(-.659f,.463f,-.17f),new Vector3(-.659f,.909f,.17f),.068f,Heart);
                    Block(.282f,.622f,-.176f,.65f,.036f,.109f,brass);
                    Block(.511f,.625f,.029f,.083f,.039f,.507f,brass);
                    break;
            }
        }

        // Shallow relief on the wall's local -Z face.
        void WorkshopFitting(Kind kind,bool feature)
        {
            Color steel=Dye(0xb9c9cf), brick=Dye(0xae5236), soot=Dye(0x261e1b);
            void Slat(float x,float y,float z,float w,float h,float angle,Color tint) =>
                Board(new Vector3(x,y,z),new Vector3(w,h,.084f),tint,Quaternion.Euler(0,0,angle));
            void Disc(float x,float y,float z,float r,Color tint) =>
                Log(new Vector3(x,y,z+.09f),new Vector3(x,y,z),r,Weather(tint),tint);

            void Wheel(float x,float y,float r,bool gear)
            {
                Vector3 centre=new Vector3(x,y,-.235f);
                Vector3 Rim(int i)=>centre+Quaternion.Euler(0,0,30*i)*Vector3.up*r;
                for(int i=0;i<12;i++)
                {
                    Beam(Rim(i),Rim(i+1),.093f,gear ? Bark : Iron);
                    if(i%2==0) Beam(centre,Rim(i),.079f,Heart);
                    if(gear) Beam(Rim(i),Rim(i)+(Rim(i)-centre).normalized*.124f,.11f,Ochre);
                    else Beam(Rim(i)+Vector3.back*.05f,Rim(i+1)+Vector3.back*.05f,.06f,Pine);
                }
                Disc(x,y,-.355f,r*.265f,gear ? Iron : Red);
                Disc(x,y,-.411f,.068f,Gold);
            }

            void Bench(Color legs)
            {
                for(int i=-1;i<=1;i+=2)
                {
                    Block(i*.95f,.33f,-.35f,.159f,.66f,.18f,legs);
                    Slat(i*.79f,.49f,-.36f,.11f,.41f,i*44,legs);
                }
                Block(0,.66f,-.285f,2.38f,.135f,.46f,Heart);
                Block(0,.585f,-.455f,2.34f,.074f,.069f,Bark);
            }

            void Hearth(bool kiln)
            {
                // Dark arched throat and a pale stone rim.
                Color casing=kiln ? brick : Stone;
                Block(0,1.34f,-.21f,kiln ? 1.18f : .91f,1.43f,.27f,soot);
                for(int i=0;i<4;i++)
                    Block(0,1.39f+i*.182f,-.29f,1.28f-.128f*i,.17f,.18f,Weather(casing));
                for(int i=-1;i<=1;i+=2)
                    for(int j=0;j<4;j++)
                        Block(i*.76f,.137f+.267f*j,-.29f,.42f,.25f,.37f,Weather(casing));
                Block(0,.23f,-.28f,1.33f,.46f,.34f,Iron);
                Block(0,.81f,-.235f,1.15f,.78f,.15f,soot);
                Disc(0,1.02f,-.31f,.56f,soot);
                for(int i=-4;i<=4;i++)
                {
                    float a=i*PI/9;
                    Board(new Vector3(.737f*Sin(a),1.01f+.737f*Cos(a),-.349f),
                        new Vector3(.249f,.385f,.28f),i==0 ? Heart : Weather(casing),Quaternion.Euler(0,0,-20*i));
                }
                Block(0,.44f,-.31f,2.16f,.115f,.435f,Slate);
                if(kiln)
                    for(int i=-2;i<=2;i++) Block(i*.2f,.77f,-.496f,.044f,.53f,.05f,Iron);
            }

            switch(kind)
            {
                case Kind.Windmill:
                    Block(0,1.01f,-.143f,2.5f,.195f,.12f,Bark);
                    if(feature)
                    {
                        Wheel(-.43f,1.15f,.695f,true);
                        Wheel(.784f,.837f,.393f,true);
                    }
                    else
                    {
                        // Paired grooved millstones leaning on a rail.
                        for(int i=-1;i<=1;i+=2)
                        {
                            Disc(i*.565f,.826f,-.313f,.548f,Dye(0xd0c3a6));
                            for(int j=0;j<4;j++) Slat(i*.565f,.826f,-.335f,.955f,.042f,j*45,Stone);
                            Disc(i*.565f,.826f,-.42f,.137f,Iron);
                        }
                        Block(0,.22f,-.329f,2.44f,.16f,.339f,Bark);
                    }
                    break;
                case Kind.Kiln:
                    if(feature) Hearth(true);
                    else
                    {
                        for(int i=-1;i<=1;i+=2)
                        {
                            Slat(i*.463f,1.222f,-.224f,.092f,1.475f,i*21,Heart);
                            Slat(i*.731f,.514f,-.249f,.449f,.64f,i*21,Slate);
                            Slat(i*.816f,.286f,-.26f,.468f,.104f,i*21,steel);
                            Slat(i*.206f,1.898f,-.23f,.332f,.097f,i*21,Iron);
                        }
                    }
                    break;
                case Kind.Blacksmith:
                    if(feature) Hearth(false);
                    else
                    {
                        Block(0,1.278f,-.167f,2.38f,.243f,.114f,Iron);
                        for(int i=-1;i<=1;i++)
                        {
                            float height=1.478f+.157f*i;
                            Block(i*.729f,height-.51f,-.294f,.125f,1.211f,.131f,Heart);
                            Block(i*.729f,height,-.294f,.597f,.294f,.289f,Slate);
                            Block(i*.729f-.258f,height,-.294f,.104f,.337f,.321f,steel);
                            Block(i*.729f,height-.861f,-.294f,.152f,.484f,.175f,Dye(0x9c422b));
                        }
                    }
                    break;
                case Kind.Carpenter:
                    Bench(Spruce);
                    if(feature)
                    {
                        // Joiner's square and a hand plane with a swept grip.
                        Block(-.93f,1.508f,-.206f,.146f,1.005f,.106f,Gold);
                        Block(-.398f,1.051f,-.208f,1.208f,.128f,.108f,Heart);
                        Slat(-.424f,1.509f,-.192f,1.256f,.068f,-43,Trim);
                        Block(.629f,.854f,-.341f,.885f,.231f,.218f,Red);
                        Slat(.72f,1.029f,-.34f,.145f,.422f,36,Slate);
                        Disc(.369f,1.05f,-.414f,.099f,Heart);
                    }
                    else Crosscut();
                    break;
            }

            void Crosscut()
            {
                float y=kind==Kind.Carpenter ? 1.432f : 1.17f;
                Block(0,y,-.252f,1.937f,.374f,.078f,steel);
                for(int i=-5;i<=5;i++)
                    Slat(.161f*i,y-.188f,-.251f,.122f,.122f,45,steel);
                for(int i=-1;i<=1;i+=2)
                {
                    Block(i*1.065f,y,-.231f,.195f,.764f,.192f,Red);
                    Block(i*1.065f,y+.353f,-.231f,.21f,.077f,.218f,Gold);
                }
            }
        }
    }
}
