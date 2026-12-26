using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        // Everything is joined to its wall so turning the cutaway reveals the whole floor.
        void LifeFitting(Kind kind,bool feature,bool merchant,bool cabin)
        {
            Color flax=Dye(0xe4c388), moss=Dye(0x719348), sea=Dye(0x327677), wine=Dye(0x892d40);
            void Tilt(float x,float y,float z,float w,float h,float depth,float angle,Color color) =>
                Board(new Vector3(x,y,z),new Vector3(w,h,depth),color,Quaternion.Euler(0,0,angle));
            void Disc(float x,float y,float z,float r,Color edge,Color face) =>
                Log(new Vector3(x,y,z+.065f),new Vector3(x,y,z),r,edge,face);
            void Shelf(float y,float span=2.22f)
            {
                Block(0,y,-.28f,span,.1f,.42f,Heart);
                Block(0,y-.06f,-.46f,span,.06f,.065f,Bark);
                for(int s=-1;s<=1;s+=2)
                    Beam(new Vector3(s*span*.39f,y-.32f,-.12f),new Vector3(s*span*.39f,y-.064f,-.42f),.085f,Bark);
            }
            void Balance(float y)
            {
                Shelf(y);
                Block(0,y+.54f,-.27f,.096f,1,.095f,Iron);
                Block(0,y+.15f,-.27f,.61f,.19f,.22f,Gold);
                Block(0,y+.91f,-.28f,1.88f,.09f,.1f,Gold);
                Disc(0,y+.91f,-.39f,.125f,Tar,Gold);
                for(int s=-1;s<=1;s+=2)
                {
                    float x=s*.77f;
                    for(int i=-1;i<=1;i+=2)
                        Beam(new Vector3(x,y+.9f,-.27f),new Vector3(x+i*.29f,y+.36f,-.27f),.037f,Trim);
                    Block(x,y+.335f,-.27f,.67f,.065f,.29f,Gold);
                    Block(x,y+.27f,-.27f,.44f,.083f,.23f,Ochre);
                }
            }
            void Herbs(float y)
            {
                Block(0,y,-.2f,2.4f,.09f,.11f,Bark);
                for(int i=-2;i<=2;i++)
                {
                    float x=i*.46f;
                    Block(x,y-.13f,-.25f,.05f,.35f,.04f,flax);
                    for(int j=-1;j<=1;j++)
                    {
                        float tip=y-.53f+.05f*Abs(j);
                        Tilt(x+j*.08f,tip+.08f,-.28f,.105f,.46f,.1f,23*j,Weather(moss));
                        Disc(x+j*.14f,tip-.1f,-.39f,.078f,Bark,i%2==0?wine:Gold);
                    }
                    Block(x,y-.27f,-.32f,.21f,.064f,.09f,flax);
                }
            }
            void Books(float y)
            {
                Shelf(y);
                Color[] covers={wine,sea,Ochre,Spruce,Red,Slate};
                for(int i=0;i<11;i++)
                {
                    float height=.37f+.16f*Roll(),x=(i-5)*.177f;
                    Block(x,y+.05f+height/2,-.27f,.165f,height,.32f,covers[i%6]);
                    Block(x,y+height-.04f,-.44f,.15f,.041f,.024f,flax);
                }
            }
            if(merchant)
            {
                // Market canopy over scales or a rail of cloth samples.
                for(int i=-4;i<=4;i++)
                {
                    Color stripe=i%2==0?Red:Trim;
                    Block(i*.27f,1.9f,-.27f,.27f,.12f,.4f,stripe);
                    Block(i*.27f,1.76f,-.44f,.27f,.24f,.06f,stripe);
                    Disc(i*.27f,1.64f,-.48f,.135f,stripe,stripe);
                }
                if(feature) Balance(.37f);
                else
                {
                    Color[] bolts={Spruce,Ochre,wine,sea,Red};
                    for(int i=-2;i<=2;i++)
                    {
                        Block(i*.43f,.93f,-.22f,.4f,.87f,.1f,bolts[i+2]);
                        Block(i*.43f,.61f,-.28f,.4f,.07f,.04f,flax);
                        Tilt(i*.43f,.95f,-.28f,.17f,.17f,.04f,45,Trim);
                    }
                }
                return;
            }
            if(cabin)
            {
                // An old trail map, or crossed skis with worn leather bindings.
                if(feature)
                {
                    Block(0,1.2f,-.17f,1.94f,1.42f,.14f,Tar);
                    Block(0,1.2f,-.26f,1.79f,1.26f,.05f,flax);
                    for(int i=-4;i<=4;i++)
                        Tilt(i*.172f,1.2f+Sin(i*.64f)*.3f,-.32f,.25f,.079f,.04f,45*Cos(i*.64f),sea);
                    Tilt(.52f,1.46f,-.37f,.09f,.34f,.04f,45,Red);
                    Tilt(.52f,1.46f,-.37f,.09f,.34f,.04f,-45,Red);
                }
                else for(int s=-1;s<=1;s+=2)
                {
                    Tilt(0,1.1f,-.23f+.07f*s,.17f,2.17f,.08f,s*46,Heart);
                    Tilt(-s*.71f,1.79f,-.31f,.18f,.18f,.15f,s*46,Red);
                    Tilt(s*.25f,.86f,-.34f,.24f,.2f,.15f,s*46,Tar);
                }
                return;
            }
            switch(kind)
            {
                case Kind.Hall:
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
                    Disc(0,1.26f,-.25f,.56f,Iron,Gold);
                    Disc(0,1.26f,-.32f,.49f,Iron,feature?Spruce:wine);
                    for(int i=0;i<4;i++) Tilt(0,1.26f,-.37f,.79f,.054f,.025f,i*45,flax);
                    Disc(0,1.26f,-.47f,.18f,Ochre,Gold);
                    break;
                case Kind.Bakery:
                    if(!feature)
                    {
                        // Long handled bread peels.
                        for(int i=-1;i<=1;i++)
                        {
                            Block(i*.64f,1.23f,-.21f,.089f,1.43f,.08f,Heart);
                            Block(i*.64f,.81f,-.23f,.51f,.64f,.13f,Weather(Heart));
                            Block(i*.64f,.82f,-.31f,.06f,.62f,.04f,Pine);
                        }
                        break;
                    }
                    Block(0,1.7f,-.21f,.75f,.72f,.28f,Red);
                    Block(0,.66f,-.22f,1.82f,1.22f,.32f,Stone);
                    Disc(0,.99f,-.39f,.61f,Tar,Iron);
                    for(int i=-4;i<=4;i++)
                    {
                        float a=i*PI/9;
                        Tilt(.715f*Sin(a),.99f+.715f*Cos(a),-.4f,.23f,.265f,.18f,-i*20,Weather(Dye(0xc95b36)));
                    }
                    Block(0,.87f,-.395f,1.13f,.43f,.038f,Iron);
                    Shelf(.63f);
                    break;
                case Kind.School:
                    Books(.53f);
                    if(!feature) { Books(1.17f); break; }
                    Block(0,1.5f,-.19f,2.1f,1.09f,.16f,Heart);
                    Block(0,1.5f,-.285f,1.95f,.95f,.04f,Dye(0x21413f));
                    // Chalk geometry and counting marks.
                    for(int s=-1;s<=1;s+=2)
                        Beam(new Vector3(-.44f,1.82f,-.33f),new Vector3(-.44f+s*.34f,1.25f,-.33f),.05f,Trim);
                    Block(-.44f,1.25f,-.33f,.71f,.05f,.037f,Trim);
                    for(int i=0;i<4;i++) Tilt(.22f+i*.17f,1.5f,-.33f,.049f,.43f,.045f,-9,flax);
                    Tilt(.48f,1.49f,-.37f,.78f,.05f,.035f,-19,Trim);
                    break;
                case Kind.Fishery:
                    Block(0,1.81f,-.2f,2.4f,.078f,.09f,Tar);
                    for(int i=-3;i<=3;i++)
                    {
                        float x=i*.28f;
                        Disc(x,1.75f,-.3f,.095f,Bark,i%2==0?Red:Trim);
                        for(int s=-1;s<=1;s+=2)
                            Beam(new Vector3(x,1.68f,-.22f),new Vector3(x+s*.36f,.61f,-.23f),.035f,flax);
                    }
                    // Painted cork ring.
                    float centre=feature?-.47f:.47f;
                    for(int i=0;i<12;i++)
                    {
                        float a=i*PI/6;
                        Tilt(centre+.37f*Sin(a),1.08f+.37f*Cos(a),-.4f,.21f,.171f,.16f,-i*30,
                            i%3==0?Trim:Red);
                    }
                    break;
                case Kind.Tavern:
                    Shelf(.65f);
                    for(int i=-1;i<=1;i++)
                    {
                        float x=i*.706f;
                        if(feature)
                        {
                            Disc(x,1.27f,-.29f,.36f,Tar,Iron);
                            Disc(x,1.27f,-.36f,.306f,Bark,Weather(Pine));
                            Block(x,1.18f,-.42f,.077f,.24f,.13f,Gold);
                            Block(x,1.29f,-.43f,.21f,.065f,.08f,Gold);
                        }
                        else
                        {
                            Log(new Vector3(x,.7f,-.3f),new Vector3(x,1.13f,-.3f),.177f,flax,Iron);
                            Block(x+.19f,.89f,-.29f,.16f,.22f,.13f,Ochre);
                            Block(x,1.094f,-.3f,.36f,.053f,.36f,Trim);
                        }
                    }
                    if(!feature) Herbs(1.99f);
                    break;
                case Kind.Warehouse:
                    if(feature) { Balance(.76f); break; }
                    // Sorting drawers with brass label holders.
                    Block(0,1.14f,-.17f,2.24f,1.49f,.26f,Tar);
                    for(int row=0;row<3;row++)
                    for(int col=-1;col<=1;col++)
                    {
                        float x=col*.7f,y=.7f+row*.45f;
                        Block(x,y,-.32f,.664f,.397f,.14f,Weather(Spruce));
                        Block(x,y,-.41f,.275f,.147f,.08f,Ochre);
                        Block(x,y,-.46f,.214f,.085f,.03f,Trim);
                    }
                    break;
                case Kind.Farm:
                    if(feature)
                    {
                        // A bound wheat sheaf, flared above the binding.
                        for(int i=-4;i<=4;i++)
                        {
                            var head=new Vector3(i*.22f,1.81f-Abs(i)*.08f,-.27f);
                            Beam(new Vector3(-i*.128f,.36f,-.21f),head,.078f,Heart);
                            Tilt(head.x,head.y,-.32f,.139f,.44f,.13f,-i*14,Weather(Gold));
                        }
                        Block(0,.92f,-.31f,.56f,.184f,.18f,Red);
                    }
                    else for(int s=-1;s<=1;s+=2)
                    {
                        float x=s*.48f;
                        Block(x,1.25f,-.21f,.094f,1.49f,.12f,Heart);
                        Block(x,.78f,-.24f,.8f,.13f,.15f,Slate);
                        for(int i=-2;i<=2;i++)
                            Block(x+i*.17f,.52f,-.25f,.066f,s<0?.46f:.29f,.09f,Iron);
                    }
                    break;
                case Kind.Forager:
                    Herbs(1.95f);
                    Shelf(.52f);
                    for(int i=-1;i<=1;i++)
                    {
                        float x=i*.69f;
                        for(int j=0;j<4;j++)
                            Block(x,.625f+j*.094f,-.28f,.47f+j*.043f,.089f,.32f,j%2==0?Pine:flax);
                        for(int j=-1;j<=1;j++)
                            Disc(x+j*.15f,.964f+Roll()*.066f,-.31f,.111f,Spruce,feature?wine:moss);
                    }
                    break;
                case Kind.Longhouse:
                case Kind.LoftHouse:
                case Kind.FamilyCottage:
                case Kind.Cottage:
                    if(feature)
                    {
                        Block(0,1.87f,-.165f,2.14f,.067f,.093f,Tar);
                        Block(0,1.22f,-.21f,1.88f,1.31f,.085f,wine);
                        for(int s=-1;s<=1;s+=2)
                        {
                            Block(s*.843f,1.22f,-.28f,.056f,1.3f,.067f,flax);
                            Block(0,1.22f+s*.564f,-.28f,1.84f,.043f,.067f,flax);
                            Tilt(.61f*s,1.22f,-.29f,.22f,.22f,.07f,45,Trim);
                        }
                        for(int i=0;i<3;i++)
                            Tilt(0,1.22f,-.28f-i*.04f,.71f-i*.22f,.71f-i*.22f,.046f,45,i==1?sea:Trim);
                        for(int i=-7;i<=7;i++) Block(i*.12f,.51f,-.23f,.053f,.14f,.04f,flax);
                    }
                    else
                    {
                        Shelf(.93f);
                        for(int i=-1;i<=1;i++)
                        {
                            float x=i*.684f;
                            Disc(x,1.31f,-.265f,.323f,Heart,Trim);
                            Disc(x,1.31f,-.33f,.222f,Trim,sea);
                            Tilt(x,1.31f,-.38f,.184f,.184f,.048f,45,Trim);
                        }
                    }
                    break;
            }
        }

        // The reserved work bay is three by two floor cells. All sides are visible.
        void LifeStation(Kind kind,bool merchant)
        {
            Color sea=Dye(0x397980), clay=Dye(0xa34b30), paper=Dye(0xf1d49a);
            void Table(Color paint,Color top)
            {
                for(int s=-1;s<=1;s+=2)
                {
                    for(int t=-1;t<=1;t+=2)
                        Block(s*.54f,.31f,t*.312f,.124f,.62f,.124f,paint);
                    Block(s*.54f,.15f,0,.1f,.12f,.72f,paint);
                    Block(0,.485f,s*.307f,1.14f,.178f,.098f,paint);
                }
                Block(0,.165f,0,1.12f,.09f,.09f,Bark);
                for(int i=-1;i<=1;i++) Block(0,.61f,i*.286f,1.39f,.104f,.28f,Weather(top));
            }
            void Counter(Color paint)
            {
                Block(0,.35f,.135f,1.25f,.7f,.51f,Bark);
                for(int i=-3;i<=3;i++)
                    Block(i*.174f,.38f,.135f,.16f,.56f,.545f,Weather(paint));
                Block(0,.695f,.127f,1.43f,.09f,.686f,Heart);
                Block(0,.12f,.135f,1.33f,.081f,.62f,Tar);
            }
            void Book(float x,float y,float z)
            {
                Block(x,y+.027f,z,.625f,.054f,.392f,Red);
                for(int s=-1;s<=1;s+=2)
                {
                    Block(x+s*.146f,y+.078f,z,.27f,.068f,.33f,Trim);
                    for(int i=-1;i<=1;i++)
                        Block(x+s*.146f,y+.117f,z+i*.073f,.162f,.012f,.02f,Slate);
                }
            }
            if(merchant)
            {
                Counter(sea);
                Book(-.227f,.74f,.067f);
                // Brass service bell and a patterned wool runner.
                Block(.387f,.752f,.128f,.41f,.022f,.69f,Red);
                Block(.387f,.531f,-.218f,.41f,.46f,.038f,Red);
                Block(.387f,.355f,-.241f,.41f,.06f,.02f,Gold);
                Log(new Vector3(.38f,.765f,.11f),new Vector3(.38f,.816f,.11f),.164f,Tar,Tar);
                Log(new Vector3(.38f,.816f,.11f),new Vector3(.38f,.932f,.11f),.119f,Ochre,Gold);
                Block(.38f,.98f,.11f,.068f,.099f,.068f,Gold);
                return;
            }
            switch(kind)
            {
                case Kind.Hall:
                    Table(Spruce,Bark);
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
                    break;
                case Kind.Farm:
                    // Empty hand barrow with high cheeks, axle and twin handles.
                    Log(new Vector3(-.442f,.26f,-.086f),new Vector3(-.442f,.26f,.086f),.26f,Iron,Pine);
                    Log(new Vector3(-.442f,.26f,-.143f),new Vector3(-.442f,.26f,.143f),.082f,Bark,Heart);
                    for(int s=-1;s<=1;s+=2)
                    {
                        Beam(new Vector3(-.49f,.25f,s*.145f),new Vector3(.71f,.62f,s*.313f),.088f,Bark);
                        Block(.212f,.25f,s*.213f,.09f,.5f,.09f,Bark);
                        Board(new Vector3(-.144f,.743f,s*.304f),new Vector3(.92f,.37f,.071f),Red,
                            Quaternion.Euler(s*20,0,0));
                        Block(-.147f,.908f,s*.364f,.993f,.067f,.078f,Heart);
                        Block(-.145f+s*.43f,.731f,0,.076f,.353f,.59f,Red);
                    }
                    Block(-.145f,.546f,0,.89f,.102f,.5f,Pine);
                    break;
                case Kind.Bakery:
                    Table(Red,Heart);
                    Block(.239f,.686f,0,.737f,.049f,.582f,Trim);
                    Log(new Vector3(-.4f,.662f,.08f),new Vector3(-.4f,.852f,.08f),.19f,clay,clay);
                    Log(new Vector3(-.4f,.852f,.08f),new Vector3(-.4f,.927f,.08f),.238f,Trim,Bark);
                    break;
                case Kind.Fishery:
                    // A tiny clinker boat on building trestles.
                    for(int s=-1;s<=1;s+=2)
                    {
                        for(int t=-1;t<=1;t+=2)
                            Beam(new Vector3(s*.36f,.04f,t*.336f),new Vector3(s*.36f,.51f,-t*.21f),.096f,Bark);
                        for(int i=0;i<3;i++)
                        {
                            float y=.362f+i*.096f,z=s*(.143f+i*.059f);
                            Color paint=i==2?Trim:sea;
                            Block(0,y,z,.75f,.111f,.072f,paint);
                            for(int t=-1;t<=1;t+=2)
                                Beam(new Vector3(.35f*t,y,z),new Vector3(.685f*t,y+.135f,0),.08f,paint);
                        }
                        Block(s*.23f,.532f,0,.153f,.052f,.46f,Heart);
                    }
                    Block(0,.317f,0,.847f,.075f,.31f,Bark);
                    break;
                case Kind.Warehouse:
                    // A winch for the loading doors, with an iron crank.
                    for(int s=-1;s<=1;s+=2)
                    {
                        Block(s*.439f,.08f,0,.202f,.16f,.822f,Tar);
                        Block(s*.439f,.44f,0,.144f,.716f,.21f,Heart);
                        for(int t=-1;t<=1;t+=2)
                            Beam(new Vector3(s*.439f,.14f,t*.345f),new Vector3(s*.439f,.56f,0),.084f,Pine);
                    }
                    Log(Vector3.up*.603f+Vector3.left*.61f,Vector3.up*.603f+Vector3.right*.61f,.075f,Iron,Iron);
                    for(int i=-3;i<=3;i++)
                    {
                        float x=i*.101f;
                        bool rim=Abs(i)==3;
                        Log(new Vector3(x-.048f,.603f,0),new Vector3(x+.048f,.603f,0),rim?.353f:.248f,
                            rim?Bark:Weather(Heart),rim?Pine:Bark);
                    }
                    Block(.61f,.739f,0,.055f,.33f,.08f,Iron);
                    Block(.655f,.898f,0,.173f,.065f,.081f,Gold);
                    break;
                case Kind.School:
                    Table(Spruce,Pine);
                    Book(0,.662f,-.089f);
                    for(int s=-1;s<=1;s+=2)
                    {
                        Block(.493f*s,.74f,.17f,.142f,.154f,.145f,Slate);
                        Beam(new Vector3(.493f*s,.818f,.17f),new Vector3(.603f*s,1.067f,.22f),.052f,Trim);
                    }
                    break;
                case Kind.Tavern:
                    Counter(Bark);
                    for(int i=-1;i<=1;i++)
                    {
                        float x=i*.493f;
                        Block(x,.199f,-.327f,.118f,.398f,.118f,Tar);
                        Log(new Vector3(x,.365f,-.327f),new Vector3(x,.46f,-.327f),.165f,Heart,Red);
                    }
                    for(int i=-1;i<=1;i+=2)
                        Log(new Vector3(i*.286f,.738f,.155f),new Vector3(i*.286f,.927f,.155f),.105f,Ochre,Bark);
                    break;
                case Kind.Forager:
                    // Apothecary's stone mortar, pestle and pressed-leaf journal.
                    Table(Bark,Spruce);
                    Book(-.297f,.662f,-.035f);
                    Log(new Vector3(.359f,.662f,0),new Vector3(.359f,.838f,0),.19f,Stone,Stone);
                    Log(new Vector3(.359f,.838f,0),new Vector3(.359f,.919f,0),.275f,Ash,Tar);
                    Log(new Vector3(.35f,.917f,0),new Vector3(.529f,1.036f,.055f),.069f,Heart,Trim);
                    break;
            }
        }
    }
}
