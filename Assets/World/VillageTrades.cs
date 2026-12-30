using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        internal const float JoineryDepth=.23f;

        void JoinersBench()
        {
            // Long clamps hung along the boarded side of the workshop.
            for(int i=0;i<4;i++)
            {
                float z=.5f+(i<2 ? -1 : 1)*(.42f+i%2*.17f);
                Block(-1.22f,.83f,z,.052f,.79f,.05f,Iron);
                for(int end=-1;end<=1;end+=2)
                    Block(-1.267f,.83f+end*(.23f+.028f*i),z,.154f,.056f,.083f,Heart);
            }
            // Leave room on the plank floor for both feet in front of the vise.
            int first=vertices.Count;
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
            for(int i=first;i<vertices.Count;i++) vertices[i]+=Vector3.forward*JoineryDepth;
            // The moving plane is fitted separately in ShowService.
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
            // Stagger the joints of the flue around a dark mortar core.
            Block(.66f,2.52f,.72f,.33f,1.08f,.37f,Dye(0x4c3b39));
            for(int row=0;row<10;row++)
            {
                bool across=row%2==0;
                for(int side=-1;side<=1;side+=2)
                    Block(.66f+(across ? .09f*side : 0),2.035f+.108f*row,.72f+(across ? 0 : .10f*side),
                        across ? .169f : .35f,.098f,across ? .39f : .19f,Weather(Dye(0x94766b)));
            }
            Block(.66f,3.09f,.72f,.435f,.108f,.475f,Iron);
            for(int i=-1;i<=1;i++) Block(.66f+.14f*i,3.15f,.72f,.134f,.03f,.468f,Weather(Iron));

            for(int i=-5;i<=5;i++)
            {
                Color cloth=i%2==0 ? Dye(0xb53a29) : Trim;
                Board(new Vector3(i*.107f,1.46f,-.485f),new Vector3(.107f,.06f,.472f),
                    cloth,Quaternion.Euler(-17,0,0));
                Block(i*.107f,1.353f,-.714f,.106f,.092f,.035f,cloth*.93f);
            }

            // A copper lantern with a glazed core and four iron uprights.
            const float hook=1.13f;
            Block(hook,1.62f,-.55f,.054f,.055f,.59f,Iron);
            Beam(new Vector3(hook,1.42f,-.31f),new Vector3(hook,1.61f,-.59f),.034f,Iron);
            Block(hook,1.515f,-.79f,.024f,.19f,.024f,Iron);
            Block(hook,1.29f,-.79f,.143f,.196f,.143f,Glass);
            for(int i=-1;i<=1;i+=2)
            {
                Block(hook,1.29f+i*.105f,-.79f,.205f,.03f,.205f,Iron);
                Block(hook,1.29f+i*.083f,-.79f,.17f,.015f,.17f,Gold);
                for(int j=-1;j<=1;j+=2) Block(hook+.073f*i,1.29f,-.79f+.073f*j,.018f,.2f,.018f,Iron);
            }
            Block(hook,1.43f,-.79f,.13f,.043f,.13f,Bark);
            for(int side=-1;side<=1;side+=2)
                Block(hook+side*.073f,1.29f,-.87f,.019f,.225f,.021f,Iron);
            Block(hook,1.46f,-.79f,.067f,.028f,.067f,Gold);

            // A low landing, confined to the threshold.
            for(int row=0;row<2;row++)
            for(int i=-1;i<=1;i++)
                Block(i*.293f,.052f-row*.033f,-.683f-.157f*row,.282f,.091f,.147f,Weather(Stone));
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
                        var basePoint=new Vector3(x+i*.2f,y-.05f+j*.087f,-.55f);
                        Color green=j==2 ? Dye(0x89ae43) : Spruce;
                        Log(basePoint,basePoint+Vector3.up*.167f,.104f-j*.018f,green,green,.07f);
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
            // Round the outer corners and leave the hall side flush with the entrance.
            for(int row=0;row<10;row++)
                for(int x=-2;x<=2;x++)
                {
                    bool end=x==-2 || x==2;
                    float inset=!end ? 0 : row==9 ? .52f : row==8 ? .21f : row==7 ? .05f : 0;
                    bool rim=end || row==0 || row==9;
                    Block(x*.56f-x*inset*.25f,rim ? .027f : .012f,1.26f-row*.28f,
                        .551f-inset,rim ? .065f : .036f,.27f,Weather(Dye(rim ? 0x746e64 : 0xaea490)));
                }
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*1.17f;
                for(int end=-1;end<=1;end+=2)
                    Block(x,.13f,end*.28f,.22f,.24f,.09f,Bark);
                Block(x,.27f,0,.29f,.07f,.88f,Pine);
                for(int end=-1;end<=1;end+=2)
                    Block(x+side*.12f,.4f,end*.35f,.051f,.34f,.066f,Bark);
                Block(x+side*.12f,.54f,0,.055f,.13f,.87f,Red);
            }
            // Keep the gate clear so the hall opens directly onto the paving.
            const float board=.72f;
            for(int side=-1;side<=1;side+=2)
            {
                Block(board+.43f*side,.49f,1.14f,.079f,.98f,.078f,Bark);
                Board(new Vector3(board,1.02f,1.14f+side*.093f),new Vector3(1.15f,.05f,.24f),
                    Red,Quaternion.Euler(side*24,0,0));
            }
            for(int row=0;row<4;row++) Block(board,.49f+.126f*row,1.14f,.83f,.121f,.045f,Weather(Pine));
            for(int i=-1;i<=1;i++)
            {
                float y=i==0 ? .73f : .65f;
                Board(new Vector3(board+i*.22f,y,1.107f),new Vector3(.171f,.22f,.01f),Trim,Quaternion.Euler(0,0,7*i));
                Block(board+i*.22f,y+.077f,1.095f,.035f,.035f,.016f,Red);
                for(int line=0;line<3;line++)
                    Block(board+i*.22f,y-.03f*line,1.097f,.1f-.015f*line,.009f,.009f,Bark);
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
