using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        static Color ServicePaint(Kind kind) => kind switch
        {
            Kind.School => Dye(0x355572),
            Kind.Farm => Dye(0x396581),
            Kind.Bakery => Ochre,
            Kind.Warehouse => Dye(0x3f706b),
            _ => Dye(0x992d21)
        };

        // Each fitting belongs to its wall, so it leaves with the near face on a turn.
        Mesh ServiceWall(Kind kind,int side,float half)
        {
            var paint=ServicePaint(kind);
            bool window=side%2==1 && kind!=Kind.Farm;
            bool door=side==2, store=kind==Kind.Warehouse;
            float bay=door && store ? .82f : .47f;
            float rise=side%2==1 ? 0 : kind==Kind.Farm ? .47f : .86f;
            for(int sign=-1;sign<=1;sign+=2)
            {
                float span=half-bay, mid=(half+bay)*.5f*sign;
                Block(mid,.32f,0,span,.64f,.16f,Tar);
                int boards=CeilToInt(span/.19f);
                for(int j=0;j<boards;j++)
                {
                    float x=bay+(j+.5f)*span/boards;
                    Block(x*sign,.338f,-.085f,span/boards-.008f,.54f,.05f,Weather(paint));
                }
                Block(mid,.067f,-.074f,span,.126f,.13f,Bark);
                Block(mid,.637f,-.082f,span,.066f,.126f,Heart);
                Post(sign*half,1.08f,0,.224f,2.16f,.224f,Bark);
                Beam(new(sign*half,1.51f,-.093f),new(sign*(half-.6f),2.09f,-.093f),.103f,Oak);
                if(kind==Kind.Farm)
                    for(int i=0;i<8;i++)
                        Log(new(sign*half,.742f+i*.182f,0),new(sign*bay,.742f+i*.182f,0),.098f,Oak,Heart);
                else
                    for(int i=0;i<9;i++)
                        Block(mid,.74f+i*.16f,0,span,.157f,.135f,Weather(store ? Bark : Pine));
                if(rise>0)
                {
                    for(int j=0;j<boards;j++)
                    {
                        float pitch=half/boards, height=rise*(1-(j+.5f)/boards);
                        Block(sign*(j+.5f)*pitch,2.14f+height*.5f,0,pitch-.006f,height,.12f,Weather(Oak));
                    }
                    Beam(new(sign*half,2.14f,0),new(0,2.14f+rise,0),.159f,Bark);
                    Beam(new(sign*half,2.14f,-.09f),new(0,2.14f+rise,-.09f),.047f,Heart);
                }
                // Place shallow lanterns between the corner braces and central bay.
                float lamp=sign*(half-.78f);
                Block(lamp,1.49f,-.087f,.245f,.54f,.089f,Bark);
                Block(lamp,1.47f,-.174f,.164f,.269f,.092f,Dye(0xffda73));
                for(int i=-1;i<=1;i+=2)
                {
                    Block(lamp,1.47f+i*.149f,-.165f,.239f,.043f,.138f,Iron);
                    Block(lamp+i*.069f,1.47f,-.221f,.019f,.28f,.027f,Iron);
                }
                Nodule(new(lamp,1.69f,-.141f),new(.033f,.033f,.032f),Gold);
            }
            Block(0,2.12f,0,half*2+.18f,.144f,.189f,Bark);
            Block(0,2.07f,-.113f,half*2,.056f,.056f,Heart);
            if(window)
            {
                Block(0,.419f,0,bay*2,.838f,.133f,paint);
                Block(0,1.971f,0,bay*2,.192f,.133f,Pine);
                HallWindow(0);
                for(int sign=-1;sign<=1;sign+=2)
                {
                    if(kind==Kind.Tavern)
                    {
                        // Folded red drapery gathered by a brass tie.
                        for(int j=0;j<5;j++)
                        {
                            float x=(.534f+j*.094f)*sign;
                            Beam(new(x,1.927f,-.174f),new(.84f*sign,1.184f,-.184f),.088f,Weather(paint));
                            Beam(new(.84f*sign,1.184f,-.184f),new(x,.654f,-.174f),.088f,Weather(paint));
                        }
                        Block(.84f*sign,1.184f,-.196f,.173f,.078f,.087f,Gold);
                    }
                    if(kind==Kind.School)
                    {
                        // Short shelf beneath the sconce. Gilt bands pick out the spines.
                        float x=sign*(half-.78f);
                        Block(x,.776f,-.135f,.93f,.058f,.209f,Bark);
                        for(int j=-3;j<=3;j++)
                        {
                            float h=.232f+Roll()*.172f;
                            Block(x+j*.113f,.805f+h/2,-.146f,.106f,h,.148f,
                                j%3==0 ? Red : j%2==0 ? Spruce : paint);
                            Block(x+j*.113f,.748f+h,-.221f,.098f,.022f,.012f,Gold);
                        }
                    }
                }
            }
            else if(door)
            {
                Block(0,1.02f,0,bay*2,2.04f,.134f,Tar);
                int boards=store ? 12 : 7;
                for(int j=0;j<boards;j++)
                    Block((j+.5f)*2*bay/boards-bay,.955f,-.08f,2*bay/boards-.009f,1.91f,.073f,Weather(store ? Pine : paint));
                Block(0,1.986f,-.086f,bay*2+.34f,.13f,.158f,Trim);
                for(int i=-1;i<=1;i+=2)
                {
                    Post(i*bay,.97f,-.07f,.104f,1.94f,.158f,Trim);
                    Block(0,.945f+i*.649f,-.13f,bay*1.84f,.089f,.039f,Iron);
                    if(store || i==1) Nodule(new(i*(store ? .102f : .287f),.932f,-.163f),new(.058f,.07f,.05f),Gold);
                }
                if(store) Block(0,.963f,-.144f,.026f,1.91f,.033f,Tar);
            }
            else
            {
                Block(0,1.035f,0,bay*2,2.07f,.14f,Oak);
                if(side==0) ServicePanel(kind,paint);
                else Block(0,1.04f,-.076f,.173f,2.08f,.106f,Bark);
            }
            return Join(kind+" wall");
        }

        void ServicePanel(Kind kind,Color paint)
        {
            if(kind==Kind.Warehouse)
            {
                for(int i=-1;i<=1;i+=2)
                    Post(i*1.15f,1.093f,-.062f,.172f,2.14f,.174f,Bark);
                SackHoistRope();
                return;
            }
            if(kind==Kind.School)
            {
                // Compass lesson echoes the rose carved on the outside gable.
                Block(0,1.294f,-.086f,2.19f,1.242f,.101f,Heart);
                Block(0,1.294f,-.143f,2.076f,1.12f,.023f,Dye(0x22423d));
                Block(0,.727f,-.146f,2.232f,.063f,.15f,Oak);
                Block(.52f,.781f,-.178f,.19f,.04f,.04f,Trim);
                var hub=new Vector3(-.386f,1.29f,-.16f);
                Vector3 Ray(int j)=>Quaternion.Euler(0,0,15*j)*Vector3.up;
                for(int j=0;j<24;j++)
                {
                    Beam(hub+Ray(j)*.375f,hub+Ray(j+1)*.375f,.019f,Trim);
                    if(j%3==0) Beam(hub,hub+Ray(j)*(j%6==0 ? .466f : .279f),.026f,Trim);
                }
                for(int j=0;j<4;j++)
                    Block(.491f,1.58f-j*.183f,-.16f,j%2==0 ? .674f : .435f,.032f,.018f,Trim);
                return;
            }
            if(kind==Kind.Bakery)
            {
                // The oven stands outdoors. Hang two long, rounded peels over the mixing bench.
                Block(0,1.47f,-.105f,1.76f,.122f,.114f,Oak);
                for(int i=-1;i<=1;i+=2)
                {
                    float x=i*.397f;
                    Log(new(x,.475f,-.164f),new(x,1.51f,-.164f),.04f,Heart,Oak);
                    Nodule(new(x,1.523f,-.154f),new(.268f,.351f,.051f),Pine);
                    Log(new(x,1.62f,-.147f),new(x,1.62f,-.219f),.034f,Iron,Gold);
                }
                return;
            }
            // Woven wheat and eight-pointed stars in the granary and public house.
            Block(0,1.919f,-.132f,1.627f,.073f,.067f,Heart);
            Block(0,1.291f,-.143f,1.25f,1.26f,.049f,paint);
            for(int sign=-1;sign<=1;sign+=2)
            {
                Block(.54f*sign,1.29f,-.173f,.035f,1.26f,.015f,Gold);
                for(int i=0;i<5;i++)
                    Board(new(.54f*sign,.819f+i*.24f,-.185f),new(.078f,.078f,.016f),Trim,Quaternion.Euler(0,0,45));
            }
            if(kind==Kind.Farm)
            {
                Block(0,1.24f,-.178f,.034f,.94f,.019f,Gold);
                for(int s=-1;s<=1;s+=2)
                    for(int i=0;i<4;i++)
                        Nodule(new(.126f*s,1.03f+i*.194f,-.181f),new(.063f,.179f,.022f),Gold,lean:-48*s);
            }
            else
                for(int i=0;i<8;i++)
                {
                    var q=Quaternion.Euler(0,0,45*i);
                    Board(new Vector3(0,1.29f,-.18f)+q*Vector3.up*.244f,new(.134f,.264f,.017f),i%2==0 ? Trim : Gold,q);
                }
        }

        // The plinth reserves three by two cells. Leave the right hand end for the worker.
        void ServiceStation(Kind kind)
        {
            if(kind==Kind.Warehouse)
            {
                // Hand winch, rope drum and geared crank beneath the hoist.
                for(int s=-1;s<=1;s+=2)
                {
                    float x=s*.417f;
                    Post(x,.382f,0,.134f,.715f,.211f,Oak);
                    Block(x,.082f,0,.172f,.101f,.841f,Bark);
                    for(int i=-1;i<=1;i+=2)
                        Beam(new(x,.123f,i*.36f),new(x,.5f,0),.074f,Heart);
                    Log(new(x*.63f,.631f,0),new(x*.78f,.631f,0),.316f,Bark,Heart);
                }
                Log(new(-.541f,.631f,0),new(.563f,.631f,0),.061f,Iron,Iron);
                for(int i=-5;i<=5;i++)
                    Log(new(i*.048f-.024f,.631f,0),new(i*.048f+.022f,.631f,0),.203f,Weather(Heart),Pine);
                Beam(new(.54f,.631f,0),new(.54f,.89f,-.155f),.055f,Iron);
                Log(new(.525f,.89f,-.155f),new(.709f,.89f,-.155f),.043f,Oak,Gold);
                return;
            }
            if(kind==Kind.Farm)
            {
                // Empty grain cart. The harvest itself stays on its real outdoor rack.
                for(int i=-1;i<=1;i+=2)
                {
                    float z=i*.244f;
                    Beam(new(-.479f,.271f,z),new(.677f,.419f,z),.072f,Oak);
                    Post(.326f,.192f,z,.078f,.324f,.078f,Bark);
                    var hub=new Vector3(-.386f,.285f,.389f*i);
                    Vector3 Rim(int j)=>hub+Quaternion.Euler(0,0,20*j)*Vector3.up*.218f;
                    for(int j=0;j<18;j++)
                    {
                        Beam(Rim(j),Rim(j+1),.064f,Oak);
                        if(j%3==0) Beam(hub,Rim(j),.029f,Heart);
                    }
                    Log(hub-Vector3.forward*.071f,hub+Vector3.forward*.071f,.069f,Iron,Gold);
                    for(int j=0;j<3;j++)
                    {
                        Block(-.159f,.464f+j*.106f,.302f*i,.929f,.098f,.046f,Weather(Pine));
                        Block(-.159f+.452f*i,.464f+j*.106f,0,.049f,.098f,.579f,Weather(Pine));
                    }
                }
                Log(new(-.386f,.285f,-.384f),new(-.386f,.285f,.384f),.044f,Iron,Iron);
                Block(-.159f,.386f,0,.962f,.074f,.638f,Bark);
                return;
            }

            var paint=ServicePaint(kind);
            for(int i=-1;i<=1;i+=2)
            {
                float x=-.219f+i*.376f;
                for(int j=-1;j<=1;j+=2) Post(x,.31f,j*.295f,.085f,.55f,.085f,Oak);
                Block(x,.172f,0,.089f,.093f,.65f,Bark);
                Block(-.219f,.489f,i*.294f,.739f,.123f,.074f,paint);
                Board(new(-.219f,.489f,i*.341f),new(.066f,.066f,.024f),Gold,Quaternion.Euler(0,0,45));
            }
            Block(-.219f,.177f,0,.785f,.066f,.072f,Heart);
            for(int j=-2;j<=2;j++)
                Block(-.219f,.59f,j*.169f,.983f,.082f,.167f,Weather(Heart));
            if(kind==Kind.School)
            {
                Block(-.186f,.654f,-.108f,.672f,.045f,.428f,Red);
                for(int i=-1;i<=1;i+=2)
                {
                    float x=-.186f+i*.157f;
                    Block(x,.693f,-.108f,.305f,.045f,.388f,Trim);
                    for(int j=-2;j<=2;j++) Block(x,.72f,-.105f+j*.061f,.228f,.012f,.018f,Bark);
                }
                for(int j=0;j<3;j++)
                    Block(-.395f,.673f+j*.084f,.26f,.39f,.08f,.219f,j==1 ? Spruce : paint);
                Nodule(new(.078f,.693f,.222f),new(.074f,.073f,.074f),Iron);
                Beam(new(.078f,.734f,.222f),new(.137f,.981f,.284f),.017f,Oak);
                Nodule(new(.137f,.981f,.284f),new(.046f,.134f,.023f),Trim,lean:-14);
            }
            else if(kind==Kind.Bakery)
            {
                Log(new(-.297f,.631f,.129f),new(-.297f,.819f,.129f),.132f,Spruce,Bark,1.57f);
                Log(new(-.297f,.814f,.129f),new(-.297f,.842f,.129f),.218f,Trim,Trim);
                Log(new(-.297f,.842f,.129f),new(-.297f,.85f,.129f),.184f,Oak,Tar);
                Beam(new(-.268f,.843f,.144f),new(.013f,1.09f,.242f),.037f,Heart);
                Log(new(-.641f,.706f,-.209f),new(.196f,.706f,-.209f),.031f,Bark,Bark);
                Log(new(-.494f,.706f,-.209f),new(.048f,.706f,-.209f),.075f,Pine,Heart);
            }
            else
            {
                Block(-.22f,.643f,0,.294f,.019f,.862f,paint);
                for(int i=-1;i<=1;i+=2)
                {
                    Block(-.22f,.654f,.327f*i,.298f,.012f,.036f,Gold);
                    float x=-.22f+.277f*i;
                    Log(new(x,.632f,0),new(x,.835f,0),.096f,Oak,Tar);
                    for(int j=0;j<2;j++)
                    {
                        float y=.656f+.156f*j;
                        Log(new(x,y,0),new(x,y+.026f,0),.104f,Iron,Iron);
                        Beam(new(x,y,0),new(x,y,.158f*i),.029f,Heart);
                    }
                    Log(new(x,.839f,0),new(x,.845f,0),.079f,Tar,Tar);
                    Beam(new(x,.656f,.158f*i),new(x,.812f,.158f*i),.031f,Heart);
                }
                Log(new(-.22f,.652f,0),new(-.22f,.727f,0),.109f,Iron,Gold);
                Log(new(-.22f,.727f,0),new(-.22f,.97f,0),.06f,Trim,Trim);
                Nodule(new(-.22f,1.032f,0),new(.036f,.077f,.036f),Gold);
            }
        }
    }
}
