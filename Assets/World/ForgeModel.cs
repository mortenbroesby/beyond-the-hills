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
                    foreach(float z in new[]{-.166f,1.14f})
                    {
                        float h=z<0 ? 1.956f : 1.35f;
                        Block(x,.103f,z,.205f,.115f,.205f,Weather(Stone));
                        Block(x,.171f,z,.182f,.032f,.182f,Slate);
                        Vector3 At(float y) => new Vector3(x,y,z);
                        Log(At(.184f),At(h),.086f,Weather(Pine),Bark,.89f);
                        foreach(float y in new[]{.223f,h-.137f})
                        {
                            float radius=y<.3f ? .093f : .085f;
                            Log(At(y-.026f),At(y+.026f),radius,Iron,Iron);
                            for(int sideBolt=-1;sideBolt<=1;sideBolt+=2)
                                Block(x,y,z+sideBolt*radius,.021f,.02f,.014f,Gold);
                        }
                        Beam(new Vector3(x,h-.41f,z),new Vector3(x-side*.29f,h-.065f,z),.065f,Pine);
                        Beam(new Vector3(x,h-.4f,z),new Vector3(x,h-.12f,z+(z<0?.29f:-.29f)),.065f,Pine);
                    }
                }
                Block(0,1.901f,-.166f,2.77f,.125f,.12f,Bark);
                for(int i=-5;i<=5;i++)
                    Beam(new Vector3(i*.268f,1.299f,1.27f),new Vector3(i*.268f,1.953f,-.185f),.063f,Bark);
            }
            if(stage>=3)
            {
                for(int i=-12;i<=12;i++) Block(i*.104f,.69f,1.148f,.101f,1.27f,.053f,Weather(Red));
                foreach(float y in new[]{.17f,1.25f}) Block(0,y,1.1f,2.64f,.085f,.077f,Bark);
                for(int j=0;j<9;j++)
                    for(int i=-11;i<=11;i++)
                    {
                        float x=i*.124f,z=1.235f-j*.174f;
                        if(Abs(x-.664f)<.19f && Abs(z-.87f)<.19f) continue;
                        Board(new Vector3(x,1.385f+j*.078f,z+.014f*Roll()),new Vector3(.122f,.045f,.221f),
                            Weather(Dye((i+j)%3==0?0x864531:0x9f6242)),Quaternion.Euler(24,0,0));
                    }
                Block(0,1.992f,-.215f,2.92f,.082f,.063f,Pine);
                Block(0,1.941f,-.215f,2.89f,.019f,.065f,Iron);
                for(int i=-5;i<=5;i++)
                {
                    float x=i*.261f;
                    Block(x,1.992f,-.251f,.02f,.02f,.014f,Iron);
                    for(int s=-1;s<=1;s+=2)
                        Board(new Vector3(x+s*.053f,1.991f,-.25f),new Vector3(.064f,.013f,.01f),Bark,Quaternion.Euler(0,0,s*32));
                }
                for(int s=-1;s<=1;s+=2)
                {
                    Beam(new Vector3(s*1.436f,1.32f,1.33f),new Vector3(s*1.436f,2.013f,-.24f),.071f,Pine);
                    float x=s*1.009f;
                    Block(x,1.705f, -.166f,.021f,.23f,.02f,Iron);
                    Block(x,1.59f, -.166f,.088f,.112f,.088f,Glass);
                    foreach(float y in new[]{1.527f,1.653f}) Block(x,y, -.166f,.127f,.021f,.126f,Iron);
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
            Board(new Vector3(.664f,1.566f,.87f),new Vector3(.586f,.063f,.587f),Iron,Quaternion.Euler(24,0,0));
            for(int i=0;i<9;i++)
                for(int j=0;j<2;j++) Block(.58f+j*.168f,1.196f+i*.102f,.87f,.165f,.098f,.31f,Weather(Stone));
            ChimneyCap(MetalFlue(Kind.Blacksmith),.41f,.39f,Stone);
        }

        // Gate stays open between the ore and finished iron bins.
        void ForgeStores()
        {
            // The low lip lets the smith shovel out a charge from the front.
            const float x=-.84f,z=-.86f;
            Block(x,.048f,z,.66f,.088f,.45f,Bark);
            for(int i=0;i<5;i++)
            {
                Block(x,.128f+i*.067f,z+.203f,.656f,.064f,.041f,Weather(Pine));
                if(i<2) Block(x,.128f+i*.067f,z-.203f,.656f,.064f,.041f,Weather(Dye(0xb24b25)));
            }
            Block(x,.23f,z-.203f,.68f,.033f,.054f,Iron);
            Block(x,.44f,z+.203f,.68f,.033f,.054f,Iron);
            foreach(int side in new[]{-1,1})
            {
                float edge=x+side*.31f;
                for(int i=0;i<6;i++)
                {
                    float h=.15f+i*.033f;
                    Block(edge,.078f+h/2,z-.15f+i*.06f,.041f,h,.058f,Weather(Bark));
                }
                Board(new Vector3(edge,.33f,z),new Vector3(.059f,.045f,.465f),Pine,Quaternion.Euler(-27,0,0));
                Block(edge,.157f,z-.23f,.046f,.17f,.022f,Iron);
                Block(edge,.17f,z-.245f,.022f,.022f,.01f,Gold);
            }

            const float c=.84f;
            Block(c,.055f,z,.62f,.09f,.41f,Bark);
            Block(c,.168f,z,.526f,.163f,.318f,Tar);
            foreach(int side in new[]{-1,1})
            {
                for(int i=0;i<4;i++)
                {
                    float y=.124f+i*.059f;
                    Block(c,y,z+side*.184f,.6f,.056f,.036f,Weather(Dye(0x256377)));
                    Block(c+side*.282f,y,z,.036f,.056f,.332f,Weather(Dye(0x256377)));
                }
                Block(c,.342f,z+side*.184f,.626f,.027f,.042f,Gold);
                Block(c+side*.289f,.342f,z,.042f,.027f,.33f,Gold);
                Block(c+side*.217f,.20f,z-.213f,.042f,.29f,.02f,Iron);
                Block(c+side*.312f,.206f,z,.026f,.044f,.137f,Gold);
            }
            Block(c,.293f,z-.221f,.081f,.077f,.036f,Gold);
        }

        void ForgeLid()
        {
            // Local origin is the rear hinge. Slats and bands turn together.
            for(int i=-3;i<=3;i++)
            {
                float z=-.205f+i*.058f,y=.088f-.007f*i*i;
                var angle=Quaternion.Euler(13*i,0,0);
                Board(new Vector3(0,y,z),new Vector3(.62f,.042f,.067f),Weather(Dye(0x287789)),angle);
                foreach(int side in new[]{-1,1})
                {
                    Block(.29f*side,y*.5f,z,.04f,y,.059f,Bark);
                    Board(new Vector3(.217f*side,y+.024f,z),new Vector3(.044f,.019f,.077f),Iron,angle);
                }
            }
            Block(0,.002f,-.421f,.062f,.092f,.025f,Gold);
        }

        void QuenchBucket()
        {
            var basePoint=new Vector3(1.09f,.056f,-.38f);
            const int count=16;
            Vector3 Rim(int i,float height,float radius) =>
                basePoint+Quaternion.Euler(0,i*360f/count,0)*new Vector3(0,height,radius);

            // Thin, splayed staves leave a real inner wall above the waterline.
            for(int i=0;i<count;i++)
            {
                var turn=Quaternion.Euler(0,i*360f/count,0);
                Board(Rim(i,.121f,.122f),new Vector3(.057f,.245f,.017f),
                    Weather(i%3==0 ? Bark : Pine),turn*Quaternion.Euler(9,0,0));
                Beam(Rim(i,.033f,.118f),Rim(i+1,.033f,.118f),.018f,Iron);
                Beam(Rim(i,.207f,.146f),Rim(i+1,.207f,.146f),.017f,Iron);
            }
            Log(basePoint,basePoint+Vector3.up*.016f,.105f,Bark,Bark);
            var water=basePoint+Vector3.up*.132f;
            Log(water,water+Vector3.up*.004f,.118f,Dye(0x254556),Dye(0x41848d));
            var pivot=basePoint+Vector3.up*.207f;
            Vector3 Bail(float angle) => pivot+new Vector3(.15f*Cos(angle),.164f*Sin(angle),-.052f*Sin(angle));
            for(int i=0;i<12;i++) Beam(Bail(i*PI/12),Bail((i+1)*PI/12),.013f,Iron);
            foreach(int side in new[]{-1,1})
                Log(pivot+Vector3.right*(side*.127f),pivot+Vector3.right*(side*.165f),.021f,Iron,Gold);
            Log(Bail(5*PI/12),Bail(7*PI/12),.019f,Bark,Pine);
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
            QuenchBucket();
            foreach(float x in new[]{-.88f,-.33f})
                foreach(float z in new[]{.72f,.96f}) Block(x,.226f,z,.057f,.35f,.059f,Bark);
            for(int i=0;i<3;i++) Block(-.60f,.424f,.727f+i*.11f,.68f,.053f,.108f,Weather(Pine));
            for(int i=0;i<5;i++) Block(-.823f+i*.103f,.48f,.84f,.089f,.058f,.185f,Weather(Slate));
        }
    }
}
