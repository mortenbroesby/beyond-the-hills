using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        // The study uses metres, with positive Z toward the viewer. Keep the
        // operating geometry in that frame and fit it into the three-cell yard.
        internal const float ArmLength=1.4872f;
        internal const float AnvilX=ArmLength-1.36f;
        internal static Vector3 ForgePoint(float x,float y,float z) =>
            new Vector3(x*.42f,.055f+y*.53f,.34f-z*.42f);

        Mesh ForgeShell(int stage,string label)
        {
            if(stage==0) { Stakes(1.38f,.84f); return Join(label); }
            for(int i=-5;i<=5;i++)
                for(int j=-3;j<=3;j++)
                    Block(i*.249f,.025f,.34f+j*.244f,.246f,.06f,.24f,Weather(Stone));
            foreach(float side in new[]{-1f,1f})
            {
                Block(side*1.301f,.121f,.415f,.139f,.138f,1.595f,Bark);
                for(int i=0;i<5;i++) Block(side*1.301f,.161f,-.314f+.37f*i,.15f,.098f,.055f,Iron);
            }
            if(stage>=2)
            {
                for(int side=-1;side<=1;side+=2)
                {
                    float x=1.30f*side;
                    foreach(float z in new[]{-.32f,1.14f})
                    {
                        float h=z<0 ? 1.68f : 1.35f;
                        Block(x,h/2,z,.104f,h,.11f,Weather(Red));
                        Block(x,.099f,z,.151f,.103f,.15f,Stone);
                        foreach(float y in new[]{.17f,h-.12f})
                        {
                            Block(x,y,z,.117f,.049f,.12f,Iron);
                            Block(x,y,z-.063f,.026f,.024f,.018f,Gold);
                        }
                        Beam(new Vector3(x,h-.41f,z),new Vector3(x-side*.29f,h-.065f,z),.065f,Pine);
                        Beam(new Vector3(x,h-.4f,z),new Vector3(x,h-.12f,z+(z<0?.29f:-.29f)),.065f,Pine);
                    }
                }
                Block(0,1.635f,-.32f,2.77f,.125f,.12f,Bark);
                for(int i=-5;i<=5;i++)
                    Beam(new Vector3(i*.268f,1.299f,1.27f),new Vector3(i*.268f,1.74f,-.53f),.063f,Bark);
            }
            if(stage>=3)
            {
                for(int i=-12;i<=12;i++) Block(i*.104f,.69f,1.148f,.101f,1.27f,.053f,Weather(Red));
                foreach(float y in new[]{.17f,1.25f}) Block(0,y,1.1f,2.64f,.085f,.077f,Bark);
                for(int j=0;j<11;j++)
                    for(int i=-11;i<=11;i++)
                    {
                        float x=i*.124f,z=1.235f-j*.174f;
                        if(Abs(x-.664f)<.19f && Abs(z-.87f)<.19f) continue;
                        Board(new Vector3(x,1.385f+j*.042f,z+.014f*Roll()),new Vector3(.122f,.045f,.221f),
                            Weather(Dye((i+j)%3==0?0x864531:0x9f6242)),Quaternion.Euler(18,0,0));
                    }
                Block(0,1.747f,-.55f,2.92f,.082f,.063f,Pine);
                Block(0,1.696f,-.55f,2.89f,.019f,.065f,Iron);
                for(int i=-5;i<=5;i++)
                {
                    float x=i*.261f;
                    Block(x,1.747f,-.586f,.02f,.02f,.014f,Iron);
                    for(int s=-1;s<=1;s+=2)
                        Board(new Vector3(x+s*.053f,1.746f,-.585f),new Vector3(.064f,.013f,.01f),Bark,Quaternion.Euler(0,0,s*32));
                }
                for(int s=-1;s<=1;s+=2)
                {
                    Beam(new Vector3(s*1.436f,1.32f,1.33f),new Vector3(s*1.436f,1.775f,-.58f),.071f,Pine);
                    float x=s*1.009f;
                    Block(x,1.505f,-.31f,.021f,.23f,.02f,Iron);
                    Block(x,1.39f,-.31f,.088f,.112f,.088f,Glass);
                    foreach(float y in new[]{1.327f,1.453f}) Block(x,y,-.31f,.127f,.021f,.126f,Iron);
                }
                ForgeHearth();
            }
            if(stage==4)
            {
                ForgeTools();
                ForgeStand();
            }
            return Join(label);
        }

        void ForgeStand()
        {
            float a=AnvilX*.42f;
            void Stump(float y,float height,float r,Color c) =>
                Log(new Vector3(a,y,.147f),new Vector3(a,y+height,.147f),r,c,c);
            Stump(.055f,.276f,.16f,Bark);
            foreach(float y in new[]{.093f,.279f}) Stump(y,.036f,.17f,Iron);
            Block(a,.354f,.147f,.284f,.05f,.159f,Iron);
            Block(a,.44f,.147f,.157f,.135f,.14f,Iron);
            Block(a,.522f,.147f,.314f,.067f,.153f,Slate);
            Log(new Vector3(a-.155f,.52f,.147f),new Vector3(a-.28f,.52f,.147f),.046f,Iron,Slate,.24f);
            foreach(float z in new[]{-.04f,.33f})
            {
                for(int s=-1;s<=1;s+=2)
                {
                    float x=-.5712f+s*.20f;
                    Beam(new Vector3(x,.09f,z),new Vector3(-.5712f,.9242f,z),.086f,Pine);
                    Block(x,.11f,z,.157f,.11f,.158f,Bark);
                    Block(x,.114f,z-.08f,.035f,.035f,.019f,Gold);
                }
                Block(-.5712f,.9242f,z,.165f,.18f,.09f,Bark);
            }
            Log(new Vector3(-.5712f,.9242f,-.115f),new Vector3(-.5712f,.9242f,.405f),.053f,Iron,Gold);
        }

        void ForgeHearth()
        {
            for(int j=0;j<6;j++)
                for(int i=-1;i<=1;i++) Block(.664f+i*.22f,.099f+j*.087f,.86f,.215f,.084f,.452f,Weather(Stone));
            Block(.664f,.59f,.86f,.703f,.048f,.48f,Iron);
            for(int s=-1;s<=1;s+=2) Block(.664f+s*.29f,.748f,.877f,.08f,.27f,.41f,Weather(Stone));
            for(int j=0;j<7;j++) Block(.664f,.893f+j*.041f,.86f,.754f-j*.067f,.044f,.53f-.033f*j,Weather(Iron));
            for(int i=0;i<10;i++) Block(.334f+i*.073f,.889f,.59f,.014f,.014f,.017f,Gold);
            for(int i=0;i<8;i++) Block(.988f+i*.033f,.732f,.86f,.034f,.07f+i*.044f,.14f+i*.024f,i%2==0?Bark:Pine);
            Beam(new Vector3(.96f,.75f,.86f),new Vector3(1.27f,.99f,.519f),.036f,Bark);
            Board(new Vector3(.664f,1.503f,.87f),new Vector3(.586f,.063f,.587f),Iron,Quaternion.Euler(14,0,0));
            for(int i=0;i<9;i++)
                for(int j=0;j<2;j++) Block(.58f+j*.168f,1.196f+i*.102f,.87f,.165f,.098f,.31f,Weather(Stone));
            ChimneyCap(MetalFlue(Kind.Blacksmith),.41f,.39f,Stone);
        }

        void ForgeTools()
        {
            Block(-.1f,1.04f,1.069f,1.57f,.063f,.06f,Bark);
            for(int i=0;i<6;i++)
            {
                float x=-.73f+i*.233f;
                if(i%2==0)
                {
                    Block(x,.918f,1.014f,.026f,.343f,.024f,Pine);
                    Block(x,1.063f,1.014f,.146f,.059f,.062f,Slate);
                }
                else for(int s=-1;s<=1;s+=2)
                    Beam(new Vector3(x+s*.055f,.748f,1.012f),new Vector3(x-s*.02f,1.062f,1.012f),.015f,Iron);
            }
            // Leave room at the right of the anvil for the operator and the tongs.
            for(int i=0;i<16;i++)
            {
                float angle=i*22.5f;
                var r=Quaternion.Euler(0,angle,0);
                Board(new Vector3(1.15f,.23f,-.38f)+r*Vector3.forward*.145f,new Vector3(.055f,.349f,.023f),Weather(Pine),r);
            }
            foreach(float y in new[]{.104f,.34f,.4f})
                Log(new Vector3(1.15f,y,-.38f),new Vector3(1.15f,y+.023f,-.38f),.165f,Iron,Iron);
            Log(new Vector3(1.15f,.42f,-.38f),new Vector3(1.15f,.426f,-.38f),.139f,Blue,Blue);
            foreach(float x in new[]{-.88f,-.33f})
                foreach(float z in new[]{.72f,.96f}) Block(x,.226f,z,.057f,.35f,.059f,Bark);
            for(int i=0;i<3;i++) Block(-.60f,.424f,.727f+i*.11f,.68f,.053f,.108f,Weather(Pine));
            for(int i=0;i<5;i++) Block(-.823f+i*.103f,.48f,.84f,.089f,.058f,.185f,Weather(Slate));
        }
    }
}
