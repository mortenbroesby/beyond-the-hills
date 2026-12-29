using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal enum ForgePart { Beam, Tongs, Pedal, Crank, Wheel, Gear, Pulley, Bearings, Motor, Belt, Straps, Sleeve, Pin, Spark, Fire, Apron, Skirt, Stores, Lid, OrePair, Bar }

    internal sealed partial class BuildingModel
    {
        internal Mesh ForgePiece(ForgePart part)
        {
            void Axle(float x,float y,float z,float width,float radius,Color c) =>
                Log(new Vector3(x-width/2,y,z),new Vector3(x+width/2,y,z),radius,c,c);
            void Rim(float x,float r,float width,Color c)
            {
                Vector3 Point(int i) => new Vector3(x,r*Cos(i*PI/20),r*Sin(i*PI/20));
                for(int i=0;i<40;i++) Beam(Point(i),Point(i+1),width,c);
            }
            void Gear(float x)
            {
                Axle(x,0,0,.063f,.166f,Iron);
                Axle(x,0,0,.078f,.139f,Bark);
                for(int i=0;i<18;i++)
                {
                    var r=Quaternion.Euler(i*20,0,0);
                    Board(new Vector3(x,0,0)+r*Vector3.up*.178f,new Vector3(.057f,.044f,.03f),Gold,r);
                    if(i%3==0) Axle(x,.102f*Cos(i*PI/9),.102f*Sin(i*PI/9),.092f,.012f,Gold);
                }
            }
            switch(part)
            {
                case ForgePart.Beam:
                    const float x=ArmLength*.42f;
                    Block((x-.437f)/2,0,0,x+.56f,.136f,.113f,Pine);
                    foreach(float band in new[]{-.437f,-.265f,.30f,.49f})
                    {
                        Block(band,0,0,.049f,.151f,.131f,Iron);
                        Block(band,0,-.071f,.023f,.023f,.015f,Gold);
                    }
                    Block(x,-.072f,0,.203f,.374f,.18f,Iron);
                    Block(x,.103f,0,.218f,.052f,.193f,Slate);
                    Block(x,-.247f,0,.224f,.054f,.195f,Dye(0x22242a));
                    Block(x,-.30f,0,.205f,.052f,.184f,Slate);
                    Block(x,0,0,.211f,.059f,.193f,Bark);
                    for(int i=-1;i<=1;i+=2) Block(x+.066f*i,0,-.101f,.021f,.02f,.017f,Gold);
                    Board(new Vector3(x,-.14f,-.093f),new Vector3(.044f,.044f,.012f),Gold,Quaternion.Euler(0,0,45));
                    break;
                case ForgePart.Tongs:
                    Block(0,0,0,.295f,.043f,.074f,Dye(0xff8a15));
                    Block(0,0,-.038f,.21f,.027f,.005f,Dye(0xffe26b));
                    Block(.196f,0,0,.1f,.041f,.068f,Dye(0xa4391c));
                    for(int s=-1;s<=1;s+=2)
                    {
                        Beam(new Vector3(.20f,0,.043f*s),new Vector3(.283f,0,.043f*s),.024f,Iron);
                        Beam(new Vector3(.283f,0,.043f*s),new Vector3(.352f,0,0),.023f,Slate);
                        Beam(new Vector3(.352f,0,0),new Vector3(.623f,.013f,-.068f*s),.023f,Iron);
                    }
                    Block(.352f,0,0,.047f,.038f,.043f,Gold);
                    break;
                case ForgePart.Pedal:
                    Axle(.889f,0,0,1.87f,.03f,Iron);
                    Block(0,0,-.186f,.055f,.042f,.372f,Slate);
                    Block(1.786f,0,-.234f,.054f,.037f,.469f,Bark);
                    Block(1.786f,.017f,-.469f,.191f,.037f,.153f,Iron);
                    for(int i=-3;i<=3;i++) Block(1.786f+.024f*i,.041f,-.469f,.011f,.009f,.136f,Gold);
                    break;
                case ForgePart.Crank:
                    Axle(-.227f,0,0,.316f,.039f,Slate);
                    Axle(.151f,0,0,.179f,.039f,Slate);
                    for(int i=-1;i<=1;i+=2) Axle(i*.066f,0,0,.034f,.121f,Iron);
                    Axle(0,.095f,0,.172f,.024f,Gold);
                    break;
                case ForgePart.Wheel:
                    Axle(.281f,0,0,1.116f,.055f,Bark);
                    Gear(.565f);
                    for(int s=-1;s<=1;s+=2)
                    {
                        float at=.159f*s;
                        Rim(at,.579f,.07f,Pine);
                        Rim(at-.038f,.588f,.023f,Iron);
                        Axle(at,0,0,.122f,.104f,Iron);
                        Axle(at,0,0,.149f,.061f,Gold);
                        for(int i=0;i<5;i++)
                            Board(new Vector3(at,0,0),new Vector3(.056f,.062f,1.117f),Bark,Quaternion.Euler(i*36,0,0));
                    }
                    for(int i=0;i<20;i++)
                    {
                        var r=Quaternion.Euler(i*18,0,0);
                        Board(r*Vector3.up*.63f,new Vector3(.406f,.144f,.044f),Weather(Pine),r);
                        Axle(0,.574f*Cos(i*PI/10),.574f*Sin(i*PI/10),.438f,.016f,Gold);
                    }
                    break;
                case ForgePart.Gear:
                    Gear(-.25f);
                    break;
                case ForgePart.Pulley:
                    Rim(-.242f,.199f,.026f,Iron);
                    for(int i=0;i<4;i++) Board(new Vector3(-.242f,0,0),new Vector3(.026f,.027f,.39f),Gold,Quaternion.Euler(i*45,0,0));
                    break;
                case ForgePart.Bearings:
                    foreach(float axis in new[]{-1.153f,-.863f})
                    {
                        Block(axis,.24f,.147f,.069f,.381f,.11f,Bark);
                        Block(axis,.437f,.147f,.08f,.116f,.134f,Iron);
                    }
                    break;
                case ForgePart.Motor:
                    Axle(.05f,0,0,.314f,.037f,Slate);
                    Axle(-.088f,0,0,.058f,.067f,Gold);
                    Axle(-.12f,.044f,0,.014f,.012f,Iron);
                    break;
                case ForgePart.Belt:
                    Color enamel=Dye(0x196761);
                    Block(-1.06f,.123f,.681f,.422f,.13f,.423f,Bark);
                    Axle(-1.039f,.376f,.68f,.311f,.174f,enamel);
                    for(int i=-2;i<=2;i++) Axle(-1.035f+i*.049f,.376f,.68f,.019f,.191f,enamel);
                    for(int s=-1;s<=1;s+=2)
                    {
                        Axle(-1.039f+s*.154f,.376f,.68f,.028f,.18f,Gold);
                    }
                    Beam(new Vector3(-1.04f,.457f,.81f),new Vector3(-1.04f,.457f,1.08f),.023f,Iron);
                    Beam(new Vector3(-1.04f,.457f,1.08f),new Vector3(-1.04f,1.66f,1.08f),.023f,Iron);
                    Block(-1.04f,1.65f,1.08f,.067f,.058f,.067f,Gold);
                    break;
                case ForgePart.Straps:
                    for(int s=-1;s<=1;s+=2)
                    {
                        Beam(new Vector3(-1.25f,.376f+s*.065f,.68f+.016f*s),
                            new Vector3(-1.25f,.437f+s*.196f,.147f+.051f*s),.024f,Bark);
                    }
                    break;
                case ForgePart.Sleeve:
                    Block(0,.109f,0,.048f,.218f,.047f,Iron);
                    for(int i=0;i<4;i++) Block(0,.115f+i*.03f,0,.062f,.016f,.062f,Gold);
                    Axle(0,0,0,.092f,.036f,Gold);
                    break;
                case ForgePart.Pin:
                    Block(0,-.153f,0,.028f,.306f,.029f,Slate);
                    Axle(0,0,0,.105f,.041f,Gold);
                    break;
                case ForgePart.Spark:
                    Block(0,0,0,.019f,.05f,.018f,Dye(0xffec6a)*2.5f);
                    break;
                case ForgePart.Fire:
                    for(int i=0;i<19;i++)
                        Block(.489f+.346f*Roll(),.626f,.683f+.18f*Roll(),.07f,.04f+.135f*Roll(),.079f,
                            i%3==0 ? Dye(0xffcf34) : Dye(0xff6a13));
                    break;
                case ForgePart.Stores: ForgeStores(); break;
                case ForgePart.Lid: ForgeLid(); break;
                case ForgePart.OrePair:
                    Block(0,-.078f,0,.151f,.158f,.29f,Bark);
                    for(int i=-1;i<=1;i+=2)
                        Board(new Vector3(0,0,i*.072f),new Vector3(.138f,.146f,.128f),i<0?Ochre:Dye(0x895139),Quaternion.Euler(15*i,30,17*i));
                    break;
                case ForgePart.Bar:
                    Block(0,0,0,.411f,.102f,.179f,Slate);
                    Block(0,.053f,0,.38f,.023f,.156f,Dye(0xb2c6d1));
                    break;
                case ForgePart.Apron:
                case ForgePart.Skirt:
                    SmithApron(part==ForgePart.Skirt);
                    break;
            }
            return Join("Forge "+part);
        }
    }
}
