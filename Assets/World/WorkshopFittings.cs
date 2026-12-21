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
                case Kind.Quarry:
                    // Empty, riveted mine tub cradled between short rails.
                    for(int side=-1;side<=1;side+=2)
                    {
                        Block(0,.04f,side*.37f,1.478f,.08f,.116f,Iron);
                        Block(0,.581f,side*.312f,1.127f,.424f,.073f,Slate);
                        Block(0,.81f,side*.32f,1.241f,.073f,.106f,steel);
                        Block(side*.56f,.59f,0,.071f,.44f,.614f,Slate);
                        Block(side*.56f,.81f,0,.116f,.073f,.57f,steel);
                        for(int end=-1;end<=1;end+=2)
                        {
                            float x=end*.363f;
                            Log(new Vector3(x,.247f,side*.305f),new Vector3(x,.247f,side*.438f),.17f,Iron,Iron);
                            Log(new Vector3(x,.247f,side*.428f),new Vector3(x,.247f,side*.474f),.075f,Stone,brass);
                            Block(end*.457f,.602f,side*.352f,.073f,.403f,.047f,Ochre);
                        }
                    }
                    Block(0,.371f,0,1.215f,.106f,.688f,Tar);
                    break;
                case Kind.Windmill:
                    // Banded millstone casing with a hoisted wooden hopper.
                    Drum(0,0,0,.486f,.443f,Pine,Heart);
                    Drum(0,0,.054f,.119f,.459f,Iron,Iron);
                    Drum(0,0,.369f,.434f,.459f,Iron,Iron);
                    Drum(0,0,.486f,.597f,.394f,Stone,Dye(0xc9bb9a));
                    Drum(0,0,.595f,.743f,.08f,Iron,Iron);
                    for(int i=-1;i<=1;i+=2)
                    {
                        Block(i*.531f,.382f,0,.136f,.764f,.218f,Red);
                        Block(0,.727f,i*.101f,1.294f,.076f,.098f,Bark);
                        Board(new Vector3(.233f*i,.893f,0),new Vector3(.06f,.326f,.477f),Pine,Quaternion.Euler(0,0,-28*i));
                        Board(new Vector3(0,.892f,.223f*i),new Vector3(.501f,.327f,.067f),Heart,Quaternion.Euler(26*i,0,0));
                    }
                    break;
                case Kind.Woodcutter:
                    Drum(-.123f,0,0,.462f,.43f,Bark,Heart);
                    Drum(-.123f,0,.462f,.473f,.364f,Ochre,Ochre);
                    Drum(-.123f,0,.473f,.482f,.265f,Heart,Heart);
                    for(int i=0;i<8;i++)
                    {
                        var dir=Quaternion.Euler(0,45*i,0)*Vector3.right;
                        Beam(new Vector3(-.123f,.045f,0)+dir*.454f,new Vector3(-.123f,.409f,0)+dir*.397f,.076f,Weather(Bark));
                    }
                    Beam(new Vector3(-.379f,.632f,-.076f),new Vector3(.645f,1.028f,.124f),.1f,Red);
                    Block(-.236f,.589f,-.056f,.204f,.243f,.297f,Iron);
                    Block(-.236f,.494f,-.056f,.097f,.064f,.381f,steel);
                    break;
                case Kind.Sawmill:
                    Trestle(Slate);
                    // Cross-feed rollers on either side of the blade slot.
                    for(int i=-1;i<=1;i+=2)
                    {
                        Block(0,.657f,.31f*i,1.401f,.11f,.087f,Red);
                        Log(new Vector3(.49f*i,.677f,-.29f),new Vector3(.49f*i,.677f,.29f),.072f,Slate,Iron);
                    }
                    Log(new Vector3(0,.645f,-.031f),new Vector3(0,.645f,.031f),.303f,Slate,steel);
                    for(int i=-4;i<=4;i++)
                    {
                        var turn=Quaternion.Euler(0,0,i*20);
                        Board(Vector3.up*.645f+turn*Vector3.up*.318f,new Vector3(.067f,.077f,.048f),steel,
                            turn*Quaternion.Euler(0,0,33));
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
                case Kind.HaulingPost:
                    // Teamsters' balance for weighing freight.
                    Block(0,.084f,0,1.315f,.168f,.577f,Spruce);
                    Drum(0,0,.168f,.313f,.191f,Bark,Gold);
                    Block(0,.611f,0,.103f,.78f,.11f,Iron);
                    Block(0,.924f,0,1.158f,.085f,.096f,brass);
                    Drum(0,0,.955f,1.074f,.086f,Gold,Gold);
                    for(int i=-1;i<=1;i+=2)
                    {
                        float x=i*.49f;
                        Drum(x,0,.359f,.417f,.231f,Ochre,Gold);
                        for(int j=0;j<3;j++)
                            Beam(new Vector3(x,.94f,0),new Vector3(x,.41f,0)+
                                Quaternion.Euler(0,120*j,0)*Vector3.forward*.202f,.03f,Iron);
                    }
                    break;
                case Kind.Forester:
                    // Slatted propagating bed with six rooted seedlings.
                    Block(0,.192f,0,1.29f,.372f,.761f,Bark);
                    for(int i=-1;i<=1;i+=2)
                    {
                        Block(0,.372f,i*.391f,1.364f,.176f,.086f,Spruce);
                        Block(i*.643f,.372f,0,.082f,.176f,.726f,Spruce);
                        for(int j=-1;j<=1;j++)
                        {
                            float x=j*.396f,z=.182f*i,h=.71f+.23f*Roll();
                            Drum(x,z,.38f,h,.034f,Bark,Bark);
                            for(int side=-1;side<=1;side+=2)
                                Board(new Vector3(x+.076f*side,h-.061f,z),new Vector3(.201f,.063f,.127f),
                                    Weather(Dye(0x76a04c)),Quaternion.Euler(0,j*22,side*33));
                        }
                    }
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
                // Dark arched throat with amber clinker and a pale stone rim.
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
                for(int i=-2;i<=2;i++)
                {
                    float h=.51f-.088f*Abs(i);
                    Slat(i*.18f,.54f+h*.48f,-.35f,.165f,h,13*i,Dye(0xed5927));
                    Slat(i*.18f,.575f,-.44f,.14f,h*.46f,-9*i,Gold);
                }
                if(kiln)
                    for(int i=-2;i<=2;i++) Block(i*.2f,.77f,-.496f,.044f,.53f,.05f,Iron);
            }

            switch(kind)
            {
                case Kind.Quarry:
                    // Mason's dressing yard with crossed picks or hanging plumb bob.
                    for(int j=0;j<3;j++)
                    for(int i=-1;i<=1;i++)
                        Block(i*.745f+(j==1 ? .115f : 0),.145f+.298f*j,-.306f,.728f,.278f,.379f,
                            Weather(j==1 ? Stone : Dye(0xb8ac93)));
                    if(feature)
                    {
                        for(int i=-1;i<=1;i+=2)
                        {
                            Slat(0,1.364f,-.27f+i*.067f,.107f,1.58f,-i*53,Heart);
                            Slat(i*.568f,1.79f,-.357f,.71f,.117f,37*i,Slate);
                            Slat(i*.801f,1.906f,-.36f,.234f,.081f,19*i,steel);
                        }
                    }
                    else
                    {
                        Block(0,1.84f,-.22f,2.13f,.106f,.18f,Heart);
                        for(int i=-1;i<=1;i+=2) Slat(i*.455f,1.417f,-.23f,1.22f,.093f,i*42,Pine);
                        Block(0,1.53f,-.355f,.03f,.63f,.04f,Trim);
                        Slat(0,1.19f,-.37f,.223f,.223f,45,Gold);
                    }
                    break;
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
                case Kind.Woodcutter:
                    if(feature)
                    {
                        Disc(0,1.14f,-.218f,.798f,Spruce);
                        for(int i=-1;i<=1;i+=2)
                        {
                            Slat(0,.994f,-.308f+i*.055f,.102f,2.15f,-i*39,Heart);
                            Slat(i*.786f,1.665f,-.383f,.552f,.304f,-i*39,Iron);
                            Slat(i*.991f,1.499f,-.4f,.116f,.406f,-i*39,steel);
                        }
                        Disc(0,.994f,-.48f,.108f,Gold);
                    }
                    else Crosscut();
                    break;
                case Kind.Sawmill:
                    if(feature)
                    {
                        for(int i=-1;i<=1;i+=2) Block(i*.941f,.958f,-.213f,.189f,1.916f,.18f,Bark);
                        Block(0,1.88f,-.235f,2.324f,.18f,.187f,Heart);
                        for(int i=-2;i<=2;i++) Block(.288f*i,1.144f,-.236f,.107f,1.297f,.087f,steel);
                        Block(0,.545f,-.324f,2.53f,.212f,.351f,Red);
                        Wheel(.817f,.64f,.4f,false);
                    }
                    else Crosscut();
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
                case Kind.HaulingPost:
                    if(feature)
                    {
                        Block(0,.95f,-.146f,2.54f,.146f,.128f,Red);
                        Wheel(0,1.022f,.892f,false);
                    }
                    else
                    {
                        // Rope coils on pegs above a pair of cart shafts.
                        for(int i=-1;i<=1;i+=2)
                        {
                            for(int j=0;j<3;j++)
                            {
                                Vector3 Point(int k)=>new Vector3(i*.59f+(.436f-.076f*j)*Sin(PI*k/6),
                                    1.357f+(.545f-.076f*j)*Cos(PI*k/6),-.226f);
                                for(int k=0;k<12;k++) Beam(Point(k),Point(k+1),.074f,Weather(Heart));
                            }
                            Block(i*.59f,1.835f,-.304f,.141f,.289f,.234f,Iron);
                            Block(0,.431f+i*.109f,-.275f,2.38f,.131f,.176f,Pine);
                        }
                    }
                    break;
                case Kind.Forester:
                    Bench(Bark);
                    for(int i=-1;i<=1;i++)
                    {
                        float x=i*.753f;
                        Block(x,.866f,-.296f,.362f,.275f,.28f,brick);
                        Block(x,.997f,-.296f,.413f,.074f,.32f,Ochre);
                        Block(x,1.381f,-.267f,.053f,.803f,.053f,Bark);
                        for(int j=0;j<3;j++)
                        {
                            float y=1.293f+j*.212f-.072f*Abs(i);
                            Color leaf=feature ? Spruce : Dye(0x76974b);
                            if(feature)
                                for(int side=-1;side<=1;side+=2)
                                    Slat(x+side*(.142f-.027f*j),y,-.29f,.444f-.065f*j,.144f,side*-44,Weather(leaf));
                            else Disc(x,y,-.34f,.261f-j*.038f,Weather(leaf));
                        }
                    }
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
