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
            if(window) WorkshopFitting(Kind.Windmill,side==1);
            else for(int i=-1;i<=1;i+=2) CageLamp(i*1.07f);
            return Join("Mill frame");
        }
    }
}
