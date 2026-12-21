using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        void JoinersBench()
        {
            // Through-tenoned bench, iron screw vise and the plane on its workpiece.
            for(int side=-1;side<=1;side+=2)
            {
                for(int end=-1;end<=1;end+=2)
                    Block(side*.56f,.44f,end*.166f,.09f,.48f,.09f,Weather(Bark));
                Block(0,.35f,side*.166f,1.22f,.074f,.06f,Pine);
            }
            for(int i=-2;i<=2;i++) Block(0,.72f,i*.095f,1.53f,.112f,.093f,Weather(Pine));
            Block(-.5f,.66f,-.292f,.32f,.17f,.098f,Bark);
            Log(new Vector3(-.5f,.66f,-.32f),new Vector3(-.5f,.66f,-.425f),.052f,Iron,Iron);
            Beam(new Vector3(-.61f,.52f,-.39f),new Vector3(-.39f,.8f,-.39f),.032f,Heart);
            Block(-.04f,.801f,0,1.3f,.05f,.24f,Heart);
            Block(.13f,.87f,0,.32f,.084f,.12f,Bark);
            Beam(new Vector3(.14f,.88f,0),new Vector3(.24f,1.025f,0),.064f,Iron);
            for(int i=0;i<5;i++)
                Beam(new Vector3(-.87f+i*.29f,.19f,.58f),new Vector3(-.67f+i*.31f,1.49f-.11f*(i%3),.95f),
                    .16f,Weather(Pine));
        }

        void LoadingBay()
        {
            for(int i=0;i<3;i++) Crate(-.63f+i*.58f,.18f,.59f);
            Crate(-.38f,.59f,.59f);
            Crate(.66f,.18f,-.03f);
            // Spare spoked wagon wheel leaned against the loading platform.
            Vector3 hub=new(-.59f,.44f,-.31f);
            Vector3 Rim(int i) => hub+new Vector3(.42f*Cos(i*PI/10),.42f*Sin(i*PI/10),.065f*Sin(i*PI/10));
            for(int i=0;i<20;i++)
            {
                Beam(Rim(i),Rim(i+1),.064f,Iron);
                if(i%2==0) Beam(hub,Rim(i),.046f,Heart);
            }
            Log(hub+Vector3.back*.096f,hub+Vector3.forward*.096f,.098f,Bark,Gold);
            // Two painted direction boards pointing along the road.
            Block(.9f,.77f,-.46f,.065f,1.54f,.067f,Bark);
            for(int side=-1;side<=1;side+=2)
            {
                float y=1.18f+side*.117f;
                Block(.9f,y,-.536f,.63f,.17f,.064f,side>0 ? Blue : Red);
                Block(.9f,y,-.58f,.42f,.035f,.023f,Trim);
                for(int end=-1;end<=1;end+=2)
                    Beam(new Vector3(.9f+side*.23f,y,-.58f),new Vector3(.9f+side*.15f,y+end*.064f,-.58f),.029f,Trim);
            }
        }

        void InnFront()
        {
            for(int i=0;i<12;i++)
                Block(.66f,1.59f+i*.13f,.72f,.345f,.126f,.385f,Weather(Stone));
            Block(.66f,3.09f,.72f,.435f,.108f,.475f,Iron);
            // Stripe the fabric shade above the entrance.
            for(int i=-5;i<=5;i++)
                Board(new Vector3(i*.107f,1.46f,-.485f),new Vector3(.107f,.06f,.472f),
                    i%2==0 ? Red : Trim,Quaternion.Euler(-17,0,0));
            Block(0,1.368f,-.7f,1.178f,.105f,.045f,Bark);
            // Hanging tankard sign and an iron-bound cask.
            Block(.87f,1.67f,-.55f,.071f,.077f,.566f,Iron);
            Block(.87f,1.51f,-.752f,.036f,.27f,.036f,Iron);
            Block(.87f,1.23f,-.752f,.5f,.49f,.07f,Bark);
            Block(.87f,1.23f,-.793f,.44f,.43f,.023f,Spruce);
            Block(.84f,1.22f,-.825f,.174f,.236f,.039f,Gold);
            Block(.84f,1.35f,-.825f,.194f,.057f,.042f,Trim);
            for(int side=-1;side<=1;side+=2) Block(.965f,1.22f+side*.064f,-.825f,.109f,.032f,.037f,Gold);
            Block(1.006f,1.22f,-.825f,.034f,.156f,.037f,Gold);
            for(int i=0;i<7;i++)
            {
                var a=new Vector3(.89f,.08f*i,-.583f);
                Log(a,a+Vector3.up*.08f,.245f-.009f*Abs(3-i),i==1 || i==5 ? Iron : Pine,Bark);
            }
        }

        void SaplingBeds()
        {
            for(int side=-1;side<=1;side+=2)
            {
                float x=.8f*side;
                Block(x,.133f,-.527f,.632f,.26f,.37f,Bark);
                Block(x,.243f,-.527f,.671f,.061f,.398f,Heart);
                Block(x,.274f,-.527f,.586f,.018f,.337f,Tar);
                for(int i=-1;i<=1;i++)
                {
                    float y=i==0 ? .55f : .45f;
                    Block(x+i*.2f,(y+.27f)/2,-.55f,.026f,y-.27f,.026f,Pine);
                    for(int j=0;j<3;j++)
                    {
                        float span=.167f-j*.042f;
                        Block(x+i*.2f,y+j*.081f,-.55f,span,.103f,span,Weather(j==2 ? Dye(0x89ae43) : Spruce));
                    }
                }
            }
        }

        // Stools and legs are strapped to the underside of the top in transit.
        void Tabletop(float y)
        {
            for(int i=-1;i<=1;i++) Block(0,y,i*.114f,.487f,.058f,.109f,Weather(Heart));
        }

        internal Mesh TableBundle()
        {
            Tabletop(.076f);
            for(int i=-1;i<=1;i++) Block(0,-.024f,i*.092f,.445f,.14f,.088f,Weather(Pine));
            for(int side=-1;side<=1;side+=2) Block(side*.146f,0,0,.036f,.222f,.35f,Bark);
            return Join("Bundled table and stools");
        }

        internal Mesh Square()
        {
            // Stagger the paving and leave a clear path between the benches.
            for(int row=0;row<4;row++)
                for(int x=-3;x<=3;x++)
                    Block(x*.46f+(row%2==0 ? .08f : -.08f),.012f,-.89f-row*.28f,
                        .448f,.036f,.27f,Weather(Dye(0xa19784)));
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*1.48f;
                for(int end=-1;end<=1;end+=2)
                    Block(x,.13f,-1.34f+end*.28f,.22f,.24f,.09f,Bark);
                Block(x,.27f,-1.34f,.29f,.07f,.88f,Pine);
                for(int end=-1;end<=1;end+=2)
                    Block(x+side*.12f,.4f,-1.34f+end*.35f,.051f,.34f,.066f,Bark);
                Block(x+side*.12f,.54f,-1.34f,.055f,.13f,.87f,Red);
            }
            return Join("Village square");
        }

        internal Mesh DiningSet()
        {
            Tabletop(.395f);
            for(int side=-1;side<=1;side+=2)
            {
                Block(side*.16f,.184f,0,.065f,.368f,.258f,Pine);
                Block(side*.351f,.105f,0,.126f,.21f,.164f,Bark);
                Block(side*.351f,.23f,0,.192f,.051f,.245f,Heart);
                var a=new Vector3(side*.137f,.424f,0);
                Log(a,a+Vector3.up*.064f,.044f,Trim,Tar);
            }
            Block(0,.43f,0,.154f,.017f,.35f,Red);
            return Join("Table for two");
        }
    }
}
