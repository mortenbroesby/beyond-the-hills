using UnityEngine;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        // The rotating assembly shares the runner stone's origin and batch angle.
        void MillSpindle()
        {
            Log(Vector3.up*.11f,Vector3.up*2.15f,.065f,Iron,Iron);
            Log(Vector3.up*.77f,Vector3.up*2.06f,.116f,Oak,Heart);
            for(int i=0;i<3;i++)
            {
                float y=.80f+i*.54f;
                Log(Vector3.up*y,Vector3.up*(y+.095f),.134f,Iron,Iron);
            }
            const float hub=1.48f;
            for(int i=0;i<18;i++)
            {
                var turn=Quaternion.Euler(0,20*i,0);
                if(i%3==0)
                    Board(turn*new Vector3(.26f,hub,0),new(.44f,.13f,.106f),Bark,turn);
                Board(turn*new Vector3(.459f,hub,0),new(.103f,.16f,.166f),Weather(Heart),turn);
                Board(turn*new Vector3(.54f,hub,0),new(.131f,.118f,.081f),Pine,turn);
            }
        }

        // A flush service hatch over the lower gearing. No new solid floor cells.
        void MillHatch()
        {
            Block(0,.005f,-.37f,1.23f,.012f,1.04f,Tar);
            for(int i=-3;i<=3;i++)
                Block(i*.166f,.013f,-.37f,.16f,.012f,.965f,Weather(Oak));
            for(int i=-1;i<=1;i+=2)
            {
                float z=-.37f+i*.35f;
                Block(0,.021f,z,1.18f,.009f,.065f,Iron);
                for(int j=-2;j<=2;j++)
                    Block(j*.25f,.028f,z,.026f,.008f,.026f,CutOak);
            }
            Block(.43f,.023f,-.37f,.128f,.01f,.195f,Iron);
            Block(.43f,.034f,-.37f,.038f,.015f,.145f,Gold);
        }

        // The bearing travels with the work station even when the back wall cuts away.
        void MillBearing()
        {
            for(int i=-1;i<=1;i+=2)
            {
                float x=.04f+i*.292f;
                Post(x,1,.43f,.085f,1.96f,.108f,Bark);
                Block(x,1.88f,.43f,.102f,.075f,.124f,Iron);
            }
            Block(.04f,1.99f,.43f,.79f,.108f,.136f,Oak);
            Block(.04f,1.99f,.18f,.149f,.132f,.61f,Heart);
            Block(.04f,1.99f,0,.184f,.15f,.175f,Iron);
        }

        void SackHoistRope()
        {
            // Rope coils and a hooked strap hang beside the exit.
            for(int i=-1;i<=1;i+=2)
            {
                float x=i*1.15f;
                Block(x,1.17f,-.176f,.86f,.105f,.09f,Heart);
                for(int j=-1;j<=1;j++)
                    Log(new(x+j*.33f,1.17f,-.19f),new(x+j*.33f,1.19f,-.33f),.03f,Oak,Gold);
                if(i==1)
                {
                    Block(x,.89f,-.265f,.069f,.62f,.055f,Bark);
                    Block(x,.6f,-.265f,.107f,.14f,.085f,Iron);
                    Beam(new(x,.56f,-.265f),new(x+.083f,.448f,-.265f),.042f,Iron);
                    Beam(new(x+.083f,.448f,-.265f),new(x+.165f,.536f,-.265f),.042f,Iron);
                    continue;
                }
                for(int loop=0;loop<3;loop++)
                {
                    float r=.177f+loop*.039f;
                    Vector3 Coil(int j) => new(x+r*Mathf.Sin(j*Mathf.PI/10),
                        .88f+(r+.11f)*Mathf.Cos(j*Mathf.PI/10),-.258f);
                    for(int j=0;j<20;j++) Beam(Coil(j),Coil(j+1),.04f,Weather(Pine));
                }
                Block(x,1.178f,-.261f,.083f,.188f,.086f,Iron);
            }
        }

        void MillerTools()
        {
            // Flour sieve hanging by the rim with the woven screen set behind it.
            Vector3 centre=new(-1.16f,.937f,-.243f);
            Vector3 Rim(int i)=>centre+Quaternion.Euler(0,0,i*15)*Vector3.up*.326f;
            for(int i=0;i<24;i++) Beam(Rim(i),Rim(i+1),.064f,Weather(Pine));
            for(int i=-4;i<=4;i++)
            {
                float offset=i*.064f,span=2*Mathf.Sqrt(.097f-offset*offset);
                Block(centre.x+offset,centre.y,-.224f,.015f,span,.012f,Trim);
                Block(centre.x,centre.y+offset,-.223f,span,.015f,.012f,Oak);
            }
            Log(new(centre.x,1.219f,-.09f),new(centre.x,1.219f,-.296f),.032f,Iron,Gold);

            // The dark slate and a shallow ledge for chalk sit under the other lamp.
            Block(1.055f,.929f,-.193f,.664f,.625f,.058f,Heart);
            Block(1.055f,.929f,-.229f,.58f,.538f,.021f,Tar);
            Block(1.055f,.622f,-.249f,.74f,.052f,.166f,Oak);
            Block(.94f,.66f,-.27f,.144f,.029f,.034f,Trim);
            for(int row=0;row<2;row++)
            {
                float y=1.054f-row*.232f;
                for(int i=0;i<4;i++)
                    Beam(new(.88f+i*.108f,y-.083f,-.249f),new(.9f+i*.108f,y+.08f,-.249f),.021f,Trim);
                Beam(new(.827f,y-.05f,-.25f),new(1.279f,y+.053f,-.25f),.019f,Trim);
            }
            // A hollow box scoop with a turned handle, hung open side out.
            Log(new(1.53f,1.4f,-.12f),new(1.53f,1.4f,-.296f),.039f,Iron,Gold);
            Log(new(1.53f,1.01f,-.243f),new(1.53f,1.4f,-.243f),.038f,Oak,Pine);
            Block(1.53f,.901f,-.20f,.219f,.315f,.046f,Pine);
            Block(1.53f,1.039f,-.25f,.243f,.045f,.149f,Heart);
            for(int i=-1;i<=1;i+=2)
                Block(1.53f+i*.11f,.909f,-.252f,.032f,.298f,.127f,Oak);
        }

        Mesh MillWall(int side,float half)
        {
            bool door=side==2, window=side%2==1;
            var white=Dye(0xe9cd98);
            // A clear central bay for the entrance or a deep, open light.
            for(int sign=-1;sign<=1;sign+=2)
            {
                float span=half-.55f;
                float mid=sign*(half-span*.5f);
                for(int row=0;row<3;row++)
                {
                    int count=window ? 4 : 3;
                    for(int i=0;i<count;i++)
                        SplitStone(mid+((i+.5f)/count-.5f)*span,.106f+row*.21f,0,
                            span/count-.008f,.208f,.24f,Weather(row==0 ? Slate : Stone));
                }
                for(int i=0;i<10;i++)
                    Block(mid,.71f+i*.154f,0,span,.148f,.115f,Weather(i<2 ? Red : Oak));
                for(int column=0;column<2;column++)
                {
                    float x=column==0 ? .55f : half;
                    Post(sign*x,1.10f,-.044f,.15f,2.24f,.186f,Bark);
                    Block(sign*x,.62f,-.044f,.166f,.094f,.206f,Iron);
                }
                Beam(new(sign*.55f,.68f,-.10f),new(sign*half,2.09f,-.10f),.106f,Heart);
                for(int i=0;i<2;i++)
                    Block(sign*(i==0 ? .55f : half),i==0 ? .71f : 2.04f,-.17f,.057f,.057f,.052f,Iron);
            }
            Block(0,2.17f,0,half*2+.22f,.16f,.246f,Heart);
            Block(0,2.28f,0,half*2+.26f,.066f,.278f,Red);
            if(!door)
            {
                for(int i=0;i<(window ? 5 : 14);i++)
                    Block(0,.08f+i*.153f,0,1.1f,.15f,.112f,Weather(Red));
                if(window)
                {
                    for(int i=-1;i<=1;i++)
                        Block(i*.48f,1.43f,0,.056f,1.28f,.084f,white);
                    Block(0,1.53f,0,1.06f,.057f,.084f,white);
                    Block(0,.79f,-.043f,1.26f,.088f,.32f,Heart);
                    Block(0,2.035f,0,1.21f,.098f,.216f,white);
                }
            }
            if(window) MillFitting(side==1);
            else
            {
                for(int i=-1;i<=1;i+=2) CageLamp(i*1.07f);
                if(door) { ClosedLeaf(0,1.1f,2.1f,Oak); SackHoistRope(); }
                else MillerTools();
            }
            return Join("Mill frame");
        }

        void MillStation()
        {
            void Drum(float x,float z,float bottom,float top,float radius,Color side,Color cap) =>
                Log(new Vector3(x,bottom,z),new Vector3(x,top,z),radius,side,cap);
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
        }

        void MillFitting(bool feature)
        {
            void Slat(float x,float y,float z,float w,float h,float angle,Color tint) =>
                Board(new Vector3(x,y,z),new Vector3(w,h,.084f),tint,Quaternion.Euler(0,0,angle));
            void Disc(float x,float y,float z,float r,Color tint) =>
                Log(new Vector3(x,y,z+.09f),new Vector3(x,y,z),r,Weather(tint),tint);

            void Wheel(float x,float y,float r)
            {
                Vector3 centre=new Vector3(x,y,-.235f);
                Vector3 Rim(int i)=>centre+Quaternion.Euler(0,0,30*i)*Vector3.up*r;
                for(int i=0;i<12;i++)
                {
                    Beam(Rim(i),Rim(i+1),.093f,Bark);
                    if(i%2==0) Beam(centre,Rim(i),.079f,Heart);
                    Beam(Rim(i),Rim(i)+(Rim(i)-centre).normalized*.124f,.11f,Ochre);
                }
                Disc(x,y,-.355f,r*.265f,Iron);
                Disc(x,y,-.411f,.068f,Gold);
            }
            // Spare parts on either side of the light, clear of the sill.
            float stone=feature ? -1.39f : 1.39f;
            Wheel(-stone,1.23f,.48f);
            Block(stone,.66f,-.213f,1.07f,.115f,.192f,Bark);
            Disc(stone,1.14f,-.273f,.428f,Dye(0xd0c3a6));
            for(int j=0;j<6;j++) Slat(stone,1.14f,-.25f,.779f,.026f,j*30,Stone);
            Disc(stone,1.14f,-.314f,.096f,Iron);
        }
    }
}
