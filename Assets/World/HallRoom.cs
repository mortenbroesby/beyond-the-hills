using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        internal static bool HasInterior(Kind kind) => kind is Kind.Hall or Kind.Windmill or
            Kind.Cottage or Kind.FamilyCottage or Kind.Longhouse or Kind.LoftHouse or
            Kind.Bakery or Kind.Farm or Kind.School or Kind.Tavern or Kind.Warehouse;

        internal static bool Cutaway(RoomVisit room) =>
            !room.Merchant && room.Ruin==null && HasInterior(room.House.Kind);

        internal static bool VillageHall(RoomVisit room) =>
            room.House.Kind==Kind.Hall && !room.Merchant && room.Ruin==null;

        internal const float StandHeight=.32f;
        internal Mesh ChestStand()
        {
            // A low oak stand lifts the lock without distorting the hinged lid.
            Block(0,-.025f,0,.84f,.07f,.53f,Oak);
            for(int side=-1;side<=1;side+=2)
            {
                Block(0,-.096f,side*.19f,.72f,.09f,.055f,Bark);
                Block(side*.32f,-.113f,0,.072f,.095f,.41f,Heart);
                for(int end=-1;end<=1;end+=2)
                {
                    float x=end*.32f,z=side*.19f;
                    Block(x,-StandHeight/2,z,.095f,StandHeight,.095f,Bark);
                    Block(x,-StandHeight+.035f,z,.093f,.055f,.093f,Iron);
                    Block(x,-.097f,z+side*.052f,.024f,.024f,.013f,Gold);
                }
            }
            return Join("Chest stand");
        }

        internal const float SheetThickness=.062f;
        internal Mesh HallCradle()
        {
            // The stake origin is the top of one continuous oak sheet.
            Block(0,-.038f,0,2.38f,SheetThickness-.014f,1.72f,Dye(0xb7662d));
            Block(0,-.007f,0,2.36f,.014f,1.70f,Dye(0xe19a4a));
            // Four freestanding oak stakes, with iron shoes set into the floor.
            for(int side=-1;side<=1;side+=2)
            for(int end=-1;end<=1;end+=2)
            {
                float x=side*1.03f,z=end*.57f;
                Post(x,.75f,z,.154f,1.5f,.154f,Oak);
                Block(x,.078f,z,.193f,.156f,.196f,Iron);
                Nodule(new(x,.085f,z+end*.101f),new(.033f,.033f,.014f),Ochre);
                Block(x,1.463f,z,.171f,.065f,.171f,Bark);
                Block(x,1.524f,z,.18f,.077f,.18f,CutOak);
                Block(x,1.57f,z,.142f,.018f,.142f,Heart);
            }
            return Join("Hall fir stakes");
        }

        void CutawaySill(float x,float z)
        {
            // Exposed joinery and the same split stone footings as the street facade.
            for(int side=-1;side<=1;side+=2)
            {
                for(int i=-(int)(x*2);i<x*2;i++)
                    SplitStone(i*.5f,-.09f,side*(z+.09f),.49f,.31f,.22f,Weather(Stone));
                for(int i=-(int)(z*2);i<z*2;i++)
                    SplitStone(side*(x+.094f),-.09f,i*.5f,.22f,.31f,.493f,Weather(Stone));
                Block(side*(x+.08f),.016f,0,.18f,.052f,z*2+.32f,Oak);
                Block(0,.016f,side*(z+.08f),x*2,.052f,.18f,Oak);
                for(int corner=-1;corner<=1;corner+=2)
                {
                    float a=side*(x+.06f),b=corner*(z+.06f);
                    Post(a,.125f,b,.27f,.32f,.27f,Bark);
                    Block(a,.21f,b,.285f,.06f,.285f,Iron);
                    Block(a,.297f,b,.251f,.036f,.251f,CutOak);
                }
            }
            for(int step=0;step<2;step++)
                for(int i=-1;i<=1;i++)
                    SplitStone(i*.52f,-.019f-.165f*step,-z-.31f-.253f*step,.51f,.195f,.28f,Weather(Ash));
        }

        internal const float InsideLeafHeight=1.86f;
        Mesh HallWall(int side,float half)
        {
            // The street elevation has three side bays, two back windows and a steep
            // gable. Leave real apertures so the valley shows between the mullions.
            bool gable=side%2==0;
            float doorHalf=side==2 ? half*HallDoorWidth/HallSpan : 0;
            float bay=gable ? 2.03f : 1.76f;
            float Crown(float x)=>gable ? 2.23f+1.18f*Pow(Max(0,1-Abs(x)/half),1.5f) : 2.23f;
            int boards=gable ? 32 : 28;
            float pitch=2*half/boards;
            for(int i=0;i<boards;i++)
            {
                float x=(i+.5f)*pitch-half;
                float high=Crown(x);
                bool window=Abs(Abs(x)-bay)<.49f || side==3 && Abs(x)<.48f;
                bool door=Abs(x)<doorHalf;
                Color grain=Weather(i%3==0 ? Dye(0xa5663f) : Dye(0x935335));
                void Plank(float bottom,float top)
                {
                    Block(x,(bottom+top)/2,0,pitch,top-bottom,.142f,Bark);
                    Block(x,(bottom+top)/2,-.073f,pitch-.012f,top-bottom,.048f,grain);
                }
                Plank(window ? 1.84f : door ? 1.88f : .43f,high);
                if(window) Plank(.43f,.86f);
                if(!door)
                {
                    Block(x,.25f,0,pitch,.5f,.19f,Tar);
                    Block(x,.32f,-.102f,pitch-.007f,.47f,.048f,Weather(Dye(0x23475b)));
                }
            }
            for(int sign=-1;sign<=1;sign+=2)
            {
                float span=half-doorHalf;
                Block(sign*(half-span/2),.55f,-.133f,span,.086f,.11f,CutOak);
                Block(sign*(half-span/2),.073f,-.138f,span,.14f,.15f,Bark);
                Post(half*sign,1.12f,0,.24f,2.24f,.24f,Oak);
                float post=sign*(side==2 ? doorHalf+.09f : gable ? .98f : .82f);
                Post(post,1.11f,-.141f,.162f,2.22f,.164f,Bark);
                Block(post,.84f,-.157f,.182f,.44f,.186f,IronOxide);
                for(int j=-1;j<=1;j+=2)
                    Block(post,.84f+j*.212f,-.157f,.196f,.035f,.199f,CutOak);
                Board(new(post,.84f,-.256f),new(.098f,.098f,.026f),Gold,Quaternion.Euler(0,0,45));
                HallWindow(sign*bay);
                if(!gable) continue;
                for(int j=0;j<8;j++)
                {
                    float a=half*j/8,b=half*(j+1)/8;
                    Beam(new(sign*a,Crown(a),0),new(sign*b,Crown(b),0),.195f,Bark);
                    Beam(new(sign*a,Crown(a),-.104f),new(sign*b,Crown(b),-.104f),.055f,CutOak);
                }
                Beam(new(sign*1.63f,2.13f,-.119f),new(0,3.21f,-.119f),.112f,Oak);
            }
            if(gable)
            {
                Post(0,2.73f,-.098f,.154f,1.47f,.196f,Oak);
                for(int j=0;j<4;j++)
                    Board(new(0,2.57f,-.23f),new(j%2==0?.62f:.46f,.065f,.052f),CutOak,Quaternion.Euler(0,0,45*j));
                Nodule(new(0,2.57f,-.28f),new(.109f,.109f,.049f),Gold);
                if(side==2)
                {
                    for(int sign=-1;sign<=1;sign+=2)
                    {
                        float x=sign*doorHalf*.5f;
                        float width=doorHalf/5;
                        for(int j=-2;j<=2;j++) Block(x+j*width,InsideLeafHeight/2,-.085f,width-.008f,InsideLeafHeight,.134f,Weather(Oak));
                        for(int j=-1;j<=1;j++)
                            Block(x,.94f+j*.647f,-.173f,doorHalf-.046f,.074f,.046f,Iron);
                        Nodule(new(sign*.122f,.92f,-.242f),new(.054f,.075f,.062f),Gold);
                    }
                }
                else
                {
                    // Hang the same star pennants as the outside porch.
                    int start=vertices.Count;
                    Pennant(-.47f);
                    Pennant(.47f);
                    for(int i=start;i<vertices.Count;i++)
                        vertices[i]=vertices[i]*1.37f+new Vector3(0,.196f,.366f);
                    Block(0,1.42f,-.133f,.835f,1.07f,.06f,Iron);
                    Block(0,1.42f,-.178f,.76f,.99f,.046f,Dye(0xe4c89e));
                    for(int j=-3;j<=3;j++)
                        Board(new(Sin(j*.73f)*.146f,1.42f+j*.118f,-.214f),new(.067f,.174f,.015f),
                            Dye(0x367383),Quaternion.Euler(0,0,-38*Cos(j*.73f)));
                }
            }
            else if(side==1) HallShield();
            else HallWindow(0);
            HallJoinery(side,half);
            return Join("Moot hall bay");
        }

        void HallWindow(float x)
        {
            for(int i=-1;i<=1;i++)
            {
                float trim=i==0?.043f:.089f;
                Block(x+i*.468f,1.35f,-.082f,trim,1.076f,.19f,Trim);
                Block(x,1.35f+i*.49f,-.09f,1.01f,trim,.19f,Trim);
            }
            Block(x,.794f,-.119f,1.16f,.097f,.349f,Oak);
            Block(x,1.922f,-.14f,1.16f,.083f,.23f,Bark);
            for(int i=-1;i<=1;i+=2)
                Beam(new(x+i*.341f,.59f,-.13f),new(x+i*.341f,.753f,-.272f),.068f,Oak);
        }

        void HallJoinery(int side,float half)
        {
            Block(0,2.025f,-.117f,half*2,.175f,.161f,Bark);
            Block(0,1.951f,-.21f,half*2,.036f,.033f,CutOak);
            for(int sign=-1;sign<=1;sign+=2)
            {
                float x=(half-.29f)*sign;
                Post(x,1.05f,-.112f,.22f,2.11f,.22f,Oak);
                Beam(new(x,1.41f,-.148f),new(x-sign*.628f,2.02f,-.148f),.128f,Bark);
                for(int j=0;j<3;j++)
                {
                    float y=j==0 ? .19f : j==1 ? .75f : 1.83f;
                    Block(x,y,-.12f,.248f,.083f,.239f,Iron);
                    Nodule(new(x,y,-.243f),new(.028f,.028f,.016f),Gold);
                }
                // Hook and riveted lantern cage on each inner pillar.
                float lamp=sign*(side%2==0 ? .98f : .82f);
                CageLamp(lamp);
            }
            if(side==1) HallHearth();
        }

        void HallHearth()
        {
            // Soot-dark firebrick, staggered joints and a stone throat below the shield.
            Block(0,.46f,-.127f,1.24f,.87f,.1f,Tar);
            for(int row=0;row<6;row++)
            for(int col=0;col<4;col++)
            {
                float x=(col-1.5f)*.278f+(row%2)*.139f;
                Block(x,.18f+row*.118f,-.189f,.27f,.11f,.039f,Weather(Dye(row<3 ? 0x7d3523 : 0x392622)));
            }
            for(int sign=-1;sign<=1;sign+=2)
            {
                for(int row=0;row<5;row++)
                    SplitStone(sign*.567f,.106f+row*.162f,-.28f,.23f,.16f,.38f,Weather(Ash));
                Block(.53f*sign,.88f,-.315f,.3f,.127f,.40f,Slate);
                // Iron dogs lift the burning wood above the coals.
                float x=sign*.29f;
                Block(x,.204f,-.348f,.046f,.042f,.32f,Iron);
                Post(x,.241f,-.493f,.048f,.294f,.048f,Iron);
                Nodule(new(x,.395f,-.493f),new(.039f,.046f,.039f),Iron);
            }
            SplitStone(0,.867f,-.287f,1.41f,.183f,.445f,Slate);
            Block(0,.99f,-.31f,1.55f,.098f,.49f,Oak);
            Block(0,1.051f,-.322f,1.61f,.041f,.522f,CutOak);
            for(int i=-2;i<=2;i++)
                SplitStone(i*.303f,.059f,-.27f,.3f,.118f,.526f,Weather(Slate));
            for(int i=-5;i<=5;i++)
            {
                float x=i*.076f;
                Nodule(new(x,.136f,-.41f+.047f*Sin(i*5)),new(.057f,.038f,.072f),Dye(i%3==0 ? 0xffac38 : 0xbb4420));
            }
            Log(new(-.401f,.28f,-.41f),new(.404f,.295f,-.404f),.062f,Tar,Ochre);
            Log(new(-.354f,.399f,-.29f),new(.354f,.301f,-.31f),.069f,Bark,Heart);
            for(int i=-3;i<=3;i++)
                Beam(new(i*.103f,.302f,-.466f),new(i*.103f+.055f,.289f,-.47f),.013f,Dye(0xff7621));
        }

        void CageLamp(float lamp)
        {
            Block(lamp,1.81f,-.292f,.054f,.061f,.386f,Iron);
            Block(lamp,1.73f,-.45f,.04f,.16f,.04f,Iron);
            Block(lamp,1.51f,-.45f,.193f,.29f,.19f,Dye(0xffde86));
            for(int i=-1;i<=1;i+=2)
            {
                Block(lamp,1.51f+i*.15f,-.45f,.264f,.048f,.26f,Iron);
                for(int j=-1;j<=1;j+=2)
                    Block(lamp+i*.10f,1.51f,-.45f+j*.10f,.022f,.31f,.022f,Iron);
            }
            Nodule(new(lamp,1.308f,-.45f),new(.044f,.054f,.044f),Ochre);
        }

        void CouncilDesk()
        {
            for(int j=-2;j<=2;j++)
                Block(0,.61f,j*.179f,1.45f,.092f,.176f,Weather(Oak));
            for(int sign=-1;sign<=1;sign+=2)
            {
                float x=.488f*sign;
                Block(x,.285f,0,.411f,.562f,.765f,Bark);
                for(int j=0;j<3;j++)
                {
                    float y=.146f+.156f*j;
                    Block(x,y,-.395f,.361f,.136f,.046f,Weather(Spruce));
                    Nodule(new(x,y,-.438f),new(.044f,.03f,.037f),Gold);
                }
                Block(x,.055f,0,.455f,.094f,.82f,Tar);
                Block(sign*.704f,.563f,0,.037f,.043f,.881f,CutOak);
            }
            // Keep the sample shelf clear. The seal, inkwell and quill sit at the front corner.
            Nodule(new(.48f,.78f,-.261f),new(.098f,.094f,.09f),Iron);
            Log(new(.48f,.824f,-.261f),new(.48f,.876f,-.261f),.071f,Ochre,Tar);
            Beam(new(.48f,.865f,-.261f),new(.624f,1.204f,-.313f),.016f,Heart);
            Nodule(new(.59f,1.124f,-.30f),new(.043f,.14f,.023f),Trim,lean:-23);
            Nodule(new(-.39f,.724f,-.216f),new(.063f,.019f,.062f),Red);
            for(int s=-1;s<=1;s+=2)
            {
                Block(.61f*s,.38f,-.417f,.053f,.502f,.051f,Ochre);
                Block(.61f*s,.148f,-.417f,.09f,.059f,.077f,Iron);
            }
        }

        void HallShield()
        {
            Color flax=Dye(0xe4c388);
            void Tilt(float x,float y,float z,float w,float h,float depth,float angle,Color color) =>
                Board(new Vector3(x,y,z),new Vector3(w,h,depth),color,Quaternion.Euler(0,0,angle));
            void Disc(float x,float y,float z,float r,Color edge,Color face) =>
                Log(new Vector3(x,y,z+.065f),new Vector3(x,y,z),r,edge,face);
            // Paired pennants frame the town's round shield.
            Block(0,1.93f,-.18f,2.44f,.08f,.1f,Gold);
            for(int s=-1;s<=1;s+=2)
            {
                float x=s*.84f;
                Block(x,1.29f,-.21f,.48f,1.24f,.065f,Red);
                Tilt(x,.68f,-.21f,.34f,.34f,.064f,45,Red);
                Block(x,1.29f,-.265f,.075f,1.24f,.05f,Gold);
                Block(x,1.47f,-.265f,.49f,.07f,.05f,Gold);
            }
            Disc(0,1.53f,-.25f,.405f,Iron,Gold);
            Disc(0,1.53f,-.32f,.36f,Iron,Spruce);
            for(int i=0;i<4;i++) Tilt(0,1.53f,-.37f,.60f,.038f,.025f,i*45,flax);
            Disc(0,1.53f,-.43f,.12f,Ochre,Gold);
        }

        void HallStation()
        {
            Color sea=Dye(0x397980), paper=Dye(0xf1d49a);
            CouncilDesk();
            // Raised sample shelf behind the chart and its survey pins.
            for(int i=-1;i<=1;i+=2)
            {
                Block(i*.56f,.845f,.389f,.057f,.42f,.069f,Spruce);
                Beam(new Vector3(i*.56f,.80f,.37f),new Vector3(i*.56f,1.012f,.177f),.038f,Heart);
            }
            Block(0,1.04f,.292f,1.38f,.06f,.345f,Bark);
            Block(0,1.04f,.117f,1.394f,.024f,.024f,Gold);
            Block(0,.678f,0,1.02f,.032f,.706f,paper);
            for(int i=-1;i<=1;i+=2)
                Log(new Vector3(i*.53f,.72f,-.36f),new Vector3(i*.53f,.72f,.36f),.064f,Trim,Ochre);
            // River valley chart, a tiny bridge and a pair of survey pins.
            for(int i=-3;i<=3;i++)
                Board(new Vector3(i*.127f,.698f,Sin(i*.8f)*.143f),new Vector3(.185f,.015f,.074f),
                    sea,Quaternion.Euler(0,-39*Cos(i*.8f),0));
            Block(0,.718f,0,.083f,.028f,.24f,Bark);
            for(int s=-1;s<=1;s+=2)
            {
                Block(s*.26f,.781f,-s*.162f,.039f,.177f,.039f,Iron);
                Block(s*.26f+.044f,.866f,-s*.162f,.14f,.085f,.035f,s==1?Red:Gold);
            }
        }
    }
}
