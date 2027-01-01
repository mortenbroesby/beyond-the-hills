using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        static (Color floor,Color trim) HomeColours(RoomVisit room) => room.House.Kind switch
        {
            Kind.FamilyCottage => (Dye(0xd59760),Dye(0xa63626)),
            Kind.Longhouse => (Dye(0xbc7b42),Dye(0x375850)),
            Kind.LoftHouse => (Dye(0xe4b883),Dye(0x386467)),
            _ when room.House.Cabin==CabinStyle.Fjord => (Dye(0xd39b57),Dye(0x386887)),
            _ => (Dye(0xc78e50),Dye(0x75733f))
        };

        // Keep all runners flush with the boards. The longhouse has three
        // working veranda doors, each serving a different pair of beds.
        void HomeFloor(RoomVisit room,float x,float z)
        {
            var wool=HomeColours(room).trim;
            bool shared=room.House.Kind==Kind.Longhouse;
            for(int i=shared ? -1 : 0;i<=(shared ? 1 : 0);i++)
            {
                float centre=i*RoomVisit.DoorSpacing*.5f;
                if(i!=0)
                {
                    EntryRug(centre,.29f-z,wool);
                    for(int step=0;step<2;step++)
                        for(int slab=-1;slab<=1;slab++)
                            SplitStone(centre+slab*.52f,-.019f-.165f*step,-z-.31f-.253f*step,.51f,.195f,.28f,Weather(Ash));
                }
                float length=shared ? .91f : Min(1.86f,z-.45f);
                float start=.69f-z;
                Block(centre,.005f,start+length/2,.84f,.012f,length,wool);
                for(int sign=-1;sign<=1;sign+=2)
                {
                    Block(centre+sign*.362f,.013f,start+length/2,.035f,.006f,length,Heart);
                    float end=start+(sign==1 ? length : 0);
                    Block(centre,.013f,end-sign*.065f,.84f,.006f,.034f,Trim);
                    for(int j=-5;j<=5;j++)
                        Block(centre+j*.073f,.005f,end+sign*.024f,.041f,.009f,.064f,Trim);
                }
                int repeats=shared ? 2 : 4;
                for(int j=0;j<repeats;j++)
                {
                    var p=new Vector3(centre,.014f,start+(j+.5f)*length/repeats);
                    Board(p,new(.202f,.009f,.202f),Trim,Quaternion.Euler(0,45,0));
                    Board(p+Vector3.up*.005f,new(.115f,.01f,.115f),Ochre,Quaternion.Euler(0,45,0));
                }
            }
        }

        Mesh HomeWall(RoomVisit room,int side,float half)
        {
            var kind=room.House.Kind;
            var trim=HomeColours(room).trim;
            bool veranda=kind==Kind.Longhouse;
            bool family=kind==Kind.FamilyCottage;
            bool loft=kind==Kind.LoftHouse;
            bool front=side==2, across=side%2==0;
            bool gable=!loft && (veranda ? !across : across);
            float rise=family ? 1.04f : veranda ? .78f : .52f;
            const float eaves=2.19f;
            // Cut real openings between post pairs. Window bays are measured
            // from the centre so the gables stay symmetrical at every width.
            void Bay(float left,float right)
            {
                int count=CeilToInt((right-left)/.175f);
                float pitch=(right-left)/count;
                for(int i=0;i<count;i++)
                {
                    float x=left+(i+.5f)*pitch;
                    Block(x,1.095f,0,pitch,2.19f,.115f,Bark);
                    Block(x,1.36f,-.061f,pitch-.009f,1.51f,.041f,Weather(loft ? Heart : Pine));
                    Block(x,.30f,-.066f,pitch-.008f,.6f,.054f,Weather(trim));
                }
                float centre=(left+right)*.5f;
                Block(centre,.61f,-.098f,right-left,.061f,.081f,Heart);
                Block(centre,.065f,-.084f,right-left,.13f,.109f,Bark);
            }

            float cursor=-half;
            void Opening(float x,bool door=false)
            {
                const float radius=.46f;
                if(x-radius>cursor) Bay(cursor,x-radius);
                cursor=x+radius;
                for(int sign=-1;sign<=1;sign+=2)
                    Post(x+sign*radius,1.075f,-.018f,.099f,2.15f,.2f,Trim);
                Block(x,1.986f,0,.92f,.408f,.134f,Oak);
                Block(x,1.813f,-.083f,1.105f,.098f,.169f,Trim);
                if(door) { ClosedLeaf(x,.92f,1.77f,trim); return; }
                Block(x,.43f,0,.92f,.86f,.129f,trim);
                Block(x,.81f,-.054f,1.11f,.093f,.263f,Trim);
                Block(x,1.3f,-.016f,.04f,.93f,.094f,Trim);
                Block(x,1.32f,-.02f,.92f,.044f,.092f,Trim);
                // Traditional tied curtains clear the centre of the glazing.
                for(int sign=-1;sign<=1;sign+=2)
                {
                    float edge=x+sign*.39f;
                    var tie=new Vector3(edge,1.12f,-.123f);
                    for(int j=0;j<3;j++)
                    {
                        Color fold=j==1 ? trim : Color.Lerp(trim,Trim,.32f);
                        Beam(tie,new Vector3(edge-sign*j*.075f,1.76f,-.118f),.074f,fold);
                        Beam(tie,new Vector3(edge-sign*j*.043f,.89f,-.115f),.064f,fold);
                    }
                    Block(edge,1.12f,-.134f,.112f,.054f,.087f,Gold);
                }
            }

            if(veranda && across)
            {
                if(front)
                {
                    float spacing=RoomVisit.DoorSpacing*.5f;
                    Opening(.63f-half); Opening(-spacing,true); Opening(-1.5f);
                    Opening(0,true);
                    Opening(1.5f); Opening(spacing,true); Opening(half-.63f);
                }
                else for(int i=-2;i<=2;i++) Opening(i*1.76f);
            }
            else if(family || (loft && across))
            {
                Opening(-half*.55f);
                if(front) Opening(0,true);
                Opening(half*.55f);
            }
            else if(front) { Opening(0,true); Opening(1.34f); }
            else Opening(0);
            if(cursor<half) Bay(cursor,half);

            Block(0,eaves,-.012f,2*half,.146f,.211f,Bark);
            Block(0,2.108f,-.116f,2*half,.036f,.046f,Heart);
            if(gable)
            {
                int slats=CeilToInt(half/.15f);
                for(int i=-slats;i<slats;i++)
                {
                    float x=half*(i+.5f)/slats, height=rise*(1-Abs(x)/half);
                    Block(x,eaves+height*.5f,0,half/slats,height,.105f,Weather(Oak));
                }
                Post(0,eaves+rise*.5f,-.069f,.113f,rise,.132f,Bark);
            }
            for(int sign=-1;sign<=1;sign+=2)
            {
                float x=sign*half;
                Post(x,1.12f,0,.21f,2.24f,.21f,Bark);
                Beam(new(x,1.71f,-.055f),new(x-sign*.455f,eaves,-.055f),.097f,Oak);
                if(gable)
                    Beam(new(x,eaves,0),new(0,eaves+rise,0),.145f,Bark);
            }
            if(family && !front) RoseHanging(trim);
            else if(veranda && side==0)
            {
                for(int i=-2;i<2;i++) RoseHanging(i%2==0 ? Red : trim,(i+.5f)*1.76f);
            }
            else if(loft && side==0) BookLedge();
            else if(!across) HomeSprig(side==1 ? 1.27f : -1.27f);
            return Join(kind+" wall");
        }

        void RoseHanging(Color wool,float x=0)
        {
            Log(new(x-.43f,1.874f,-.115f),new(x+.43f,1.874f,-.115f),.034f,Oak,Gold);
            Block(x,1.346f,-.123f,.681f,1.059f,.032f,wool);
            for(int i=-1;i<=1;i+=2)
            {
                Block(x+i*.289f,1.347f,-.149f,.022f,1.04f,.019f,Heart);
                Block(x,1.347f+i*.449f,-.151f,.667f,.028f,.019f,Heart);
            }
            for(int j=0;j<8;j++)
            {
                var turn=Quaternion.Euler(0,0,j*45);
                Board(new Vector3(x,1.347f,-.153f)+turn*Vector3.up*.167f,
                    new(.071f,.16f,.027f),j%2==0 ? Trim : Gold,turn);
            }
            for(int j=-4;j<=4;j++)
                Block(x+j*.074f,.79f,-.124f,.043f,.088f,.024f,Trim);
        }

        void BookLedge()
        {
            Block(0,1.17f,-.132f,1.43f,.079f,.22f,Bark);
            for(int i=-1;i<=1;i+=2)
                Beam(new(i*.51f,.982f,-.081f),new(i*.51f,1.135f,-.202f),.057f,Oak);
            for(int i=-4;i<=4;i++)
            {
                float height=.255f+Roll()*.181f;
                Block(i*.125f,1.21f+height*.5f,-.144f,.112f,height,.16f,
                    i%3==0 ? Red : i%2==0 ? Spruce : Ochre);
                Block(i*.125f,1.27f,-.227f,.112f,.021f,.02f,Gold);
            }
        }

        void HomeSprig(float x)
        {
            Block(x,1.627f,-.094f,.435f,.094f,.108f,Bark);
            for(int i=-1;i<=1;i++)
            {
                float end=x+i*.162f;
                Beam(new(x,1.625f,-.146f),new(end,1.091f,-.145f),.027f,Spruce);
                for(int j=0;j<3;j++)
                    Nodule(new(end+i*j*.032f,1.102f+j*.094f,-.137f),new(.048f,.094f,.034f),
                        j==0 ? Ochre : Spruce,lean:i*19);
            }
            Block(x,1.531f,-.161f,.136f,.046f,.06f,Trim);
        }

        // Only Runa's cabin has the reserved three-by-two work area.
        void HomeStation()
        {
            for(int i=-1;i<=1;i+=2)
            {
                for(int j=-1;j<=1;j+=2) Post(i*.518f,.355f,j*.272f,.115f,.644f,.115f,Oak);
                Block(0,.558f,i*.273f,1.18f,.128f,.082f,Bark);
                Log(new(-.58f,.227f,i*.089f),new(.58f,.227f,i*.089f),.089f,Bark,Heart);
                Block(i*.518f,.146f,0,.097f,.071f,.629f,Oak);
            }
            for(int j=-1;j<=1;j++)
                Block(0,.695f,j*.25f,1.364f,.113f,.245f,Weather(Heart));
            Block(.03f,.794f,0,1.105f,.084f,.303f,Pine);
            Block(.162f,.897f,0,.364f,.122f,.173f,Bark);
            Block(.162f,.854f,0,.385f,.034f,.185f,Iron);
            Board(new(.127f,.975f,0),new(.039f,.151f,.136f),Iron,Quaternion.Euler(0,0,32));
            Nodule(new(.282f,.986f,0),new(.056f,.083f,.057f),Oak);
            for(int j=0;j<4;j++)
                Log(new(-.49f+j*.087f,.779f,-.222f),new(-.45f+j*.087f,.784f,-.262f),.032f,Trim,Heart);
        }

        internal Mesh HouseholdBed()
        {
            for(int end=-1;end<=1;end+=2)
            {
                float height=end==1 ? .69f : .45f;
                Post(.375f*end,.227f,0,.092f,.131f,1.21f,Oak);
                for(int hand=-1;hand<=1;hand+=2)
                {
                    float x=hand*.375f,z=end*.602f;
                    Post(x,height/2,z,.111f,height,.112f,Oak);
                    Nodule(new(x,height,z),new(.057f,.049f,.057f),Heart);
                }
                Block(0,.18f+height*.325f,end*.602f,.725f,height*.65f,.083f,Bark);
                Block(0,height-.051f,end*.602f,.731f,.081f,.094f,Heart);
            }
            Block(0,.295f,0,.725f,.135f,1.12f,Trim);
            Nodule(new(0,.411f,.381f),new(.338f,.099f,.178f),Dye(0xffefd6));
            var cover=Dye(0x35646a);
            Block(0,.392f,-.177f,.751f,.109f,.765f,cover);
            Block(0,.448f,.151f,.756f,.049f,.127f,Trim);
            for(int end=-1;end<=1;end+=2)
            {
                Block(0,.45f,-.226f+end*.251f,.751f,.017f,.039f,Heart);
                Block(.316f*end,.45f,-.226f,.038f,.017f,.516f,Heart);
            }
            for(int j=0;j<4;j++)
                Board(new(0,.452f+j*.001f,-.226f),new(.438f,.019f,.068f),Trim,Quaternion.Euler(0,45*j,0));
            return Join("Carved bed with wool cover");
        }
    }
}
