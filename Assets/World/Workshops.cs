using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        void Crate(float x,float y,float z)
        {
            Block(x,y+.195f,z,.48f,.38f,.46f,Ochre);
            for(int side=-1;side<=1;side+=2)
            {
                Block(x,y+.196f+side*.16f,z,.51f,.056f,.49f,Heart);
                Block(x+side*.212f,y+.195f,z,.052f,.38f,.49f,Bark);
                Beam(new Vector3(x-.19f,y+.05f,z+side*.24f),new Vector3(x+.19f,y+.34f,z+side*.24f),.048f,Pine);
                Block(x+side*.137f,y+.394f,z,.047f,.024f,.45f,Pine);
            }
        }

        internal Mesh PersonalChest(bool open=false,bool shared=false)
        {
            Block(0,.064f,0,.78f,.094f,.52f,Tar);
            for(int i=0;i<3;i++) Block(0,.148f+.09f*i,0,.75f,.085f,.49f,Weather(shared ? Dye(0x20609b) : Red));
            if(open)
            {
                Block(0,.365f,0,.73f,.018f,.45f,Tar);
                Block(0,.37f,0,.65f,.015f,.37f,Iron);
                Block(0,.586f,.215f,.79f,.46f,.065f,Pine);
                Block(0,.59f,.171f,.68f,.36f,.033f,Bark);
            }
            else
            {
                Block(0,.399f,0,.8f,.065f,.54f,Pine);
                Block(0,.46f,0,.78f,.06f,.46f,shared ? Dye(0x318bd4) : Ochre);
            }
            for(int side=-1;side<=1;side+=2)
            {
                Block(.28f*side,.247f,0,.058f,.39f,.525f,Iron);
                if(open) Block(.28f*side,.596f,.215f,.058f,.46f,.14f,Iron);
                else Block(.28f*side,.464f,0,.058f,.078f,.478f,Iron);
                Block(.39f*side,.248f,0,.046f,.06f,.19f,Gold);
                Block(0,.334f,.276f*side,.114f,.167f,.038f,Gold);
                Block(0,.337f,.3f*side,.038f,.065f,.015f,Iron);
            }
            return Join(shared ? "Village chest" : "Resident chest");
        }

        internal Mesh SupplyCrates()
        {
            Crate(0,0,0);
            Crate(0,.4f,0);
            Crate(.54f,0,0);
            return Join("Supply crates");
        }

        Mesh CottageShell(bool turf,int stage)
        {
            float w=turf ? .79f : 1.26f, d=.74f;
            float eave=turf ? 1.27f : 1.55f, rise=turf ? .36f : 1.18f;
            if(stage==0)
            {
                foreach(int i in new[]{-1,1})
                foreach(int j in new[]{-1,1})
                {
                    Block(i*w,.16f,Centre+j*d,.065f,.34f,.065f,Pine);
                    Block(i*w,.31f,Centre+j*d,.075f,.058f,.075f,Red);
                    Beam(new Vector3(i*w,.14f,Centre+j*d),new Vector3(j*w,.14f,Centre-i*d),.014f,Heart);
                }
            }
            if(stage>=1) Sill(w,d);
            if(stage>=2) Frame(w,d,eave,rise,stage==2 ? Pine : Trim);
            if(stage>=3)
            {
                if(turf)
                {
                    for(int side=-1;side<=1;side+=2)
                    {
                        for(int i=-7;i<=7;i++)
                        {
                            float x=i*.101f, h=eave+rise*(1-Abs(x)/w)-.22f;
                            Block(x,.22f+h/2,Centre+side*d,.098f,h,.064f,Weather(Red));
                            Block(side*w,.74f,Centre+i*.096f,.069f,1.04f,.093f,Weather(Red));
                        }
                        Window(new Vector3(side*(w+.048f),.77f,Centre),-90*side,.71f);
                    }
                    Window(new Vector3(-.34f,.81f,Centre-d-.052f),0,.76f);
                    Window(new Vector3(0,.82f,Centre+d+.052f),180,.75f);
                }
                else Cladding(w,d,eave,rise,Red,false);
            }
            if(stage==4)
            {
                if(turf)
                {
                    SodRoof(w,d,eave,rise);
                    float front=Centre-d-.067f;
                    Block(.33f,.71f,front,.62f,.99f,.09f,Trim);
                    for(int i=-2;i<=2;i++)
                        Block(.33f+i*.1f,.697f,front-.056f,.096f,.927f,.038f,Weather(Dye(0x606338)));
                    Block(.46f,.68f,front-.09f,.056f,.09f,.052f,Iron);
                    Block(.33f,.112f,front-.13f,.64f,.18f,.31f,Stone);
                }
                else
                {
                    Shingles(w,d,eave,rise,Dye(0x65443b),Trim);
                    RearElevation(Kind.FamilyCottage,w,Centre+d);
                    // The front porch sits on the gate axis. Both roof slopes have a dormer.
                    foreach(int side in new[]{-1,1})
                    {
                        Block(side*.36f,.74f,-.58f,.068f,1.08f,.072f,Trim);
                        Beam(new Vector3(side*.36f,1.04f,-.58f),new Vector3(side*.17f,1.28f,-.58f),.048f,Heart);
                        Block(side*.84f,.52f,-.38f,.54f,.115f,.17f,Bark);
                        for(int i=-2;i<=2;i++)
                            Block(side*.84f+i*.093f,.615f+.05f*Roll(),-.393f,.087f,.099f,.079f,Weather(Spruce));
                        for(int i=-2;i<=2;i++)
                            Block(side*.84f+i*.093f,.69f+.04f*Roll(),-.393f,.049f,.059f,.051f,i%2==0 ? Ochre : Red);
                        Dormer(side);
                    }
                    Board(new Vector3(0,1.4f,-.47f),new Vector3(.94f,.073f,.57f),Slate,Quaternion.Euler(-14,0,0));
                    Block(0,.058f,-.64f,.92f,.108f,.25f,Stone);
                }
                float flueX=turf ? -.16f : -.39f, height=turf ? 2.22f : 2.9f;
                for(int i=0;i<9;i++)
                    Block(flueX,height-.14f-i*.099f,.96f,.265f+.028f*Roll(),.096f,.28f+.026f*Roll(),Weather(Stone));
                Block(flueX,height-.042f,.96f,.34f,.09f,.35f,Ash);
                Block(flueX,height+.006f,.96f,.19f,.01f,.19f,Tar);
            }
            // The second column of the turf plot lies to the left of the gate.
            if(turf) for(int i=0;i<vertices.Count;i++) vertices[i]+=Vector3.left*.5f;
            return Join((turf ? "Turf" : "Family")+" cottage "+stage);
        }

        void SodRoof(float w,float d,float eave,float rise)
        {
            float length=Sqrt(w*w+rise*rise)+.11f;
            foreach(int side in new[]{-1,1})
            {
                var rotation=Quaternion.Euler(0,0,-side*Atan2(rise,w)*Rad2Deg);
                Vector3 Point(float t,float lift,float z) =>
                    new Vector3(0,eave+rise,z)+rotation*new Vector3(t*side,lift,0);
                Board(Point(length/2,.045f,Centre),new Vector3(length,.12f,2*d+.29f),Dye(0x5c6428),rotation);
                foreach(int edge in new[]{-1,1})
                    Board(Point(length/2,.013f,Centre+edge*(d+.15f)),new Vector3(length,.098f,.057f),Trim,rotation);
                // Scatter irregular clumps along the slope and break up the eave outline.
                for(int i=0;i<290;i++)
                {
                    float t=Roll()*length, z=Centre+(Roll()-.5f)*(2*d+.26f);
                    float patch=PerlinNoise(t*3+side*7,z*2);
                    var moss=Weather(Color.Lerp(Dye(0x69741f),Dye(0xbfbe42),patch));
                    float lift=.106f+.038f*patch+.025f*Roll();
                    Board(Point(t,lift,z),new Vector3(.075f+.075f*Roll(),.064f,.071f+.082f*Roll()),
                        moss,rotation*Quaternion.Euler(0,Roll()*90,0));
                    var root=Point(t,lift+.018f,z);
                    Beam(root,root+new Vector3(.02f+side*.065f*Roll(),.035f+Roll()*.095f,.04f-Roll()*.08f),
                        .017f+.012f*Roll(),moss);
                }
            }
        }

        void Dormer(int side)
        {
            for(int i=-4;i<=4;i++)
            {
                float h=.74f-.062f*Abs(i);
                Block(side*.79f,1.955f+h/2,Centre+i*.065f,.55f,h,.065f,Weather(Red));
            }
            Window(new Vector3(side*1.08f,2.214f,Centre),-90*side,.62f);
            foreach(int end in new[]{-1,1})
            {
                var slope=Quaternion.Euler(end*38,0,0);
                Board(new Vector3(side*.79f,2.57f,Centre+end*.185f),new Vector3(.79f,.071f,.48f),Slate,slope);
                for(int row=0;row<4;row++)
                for(int col=0;col<6;col++)
                {
                    float offset=(row+.5f)*.12f-.24f;
                    var centre=new Vector3(side*(.466f+.13f*col),2.57f,Centre+end*.185f);
                    Board(centre+slope*new Vector3(0,.046f,end*offset),new Vector3(.126f,.029f,.115f),Weather(Slate),slope);
                }
                Board(new Vector3(side*1.18f,2.543f,Centre+end*.185f),new Vector3(.06f,.076f,.49f),Trim,slope);
            }
        }

        internal Mesh SiteModel(Kind kind,int stage)
        {
            if(Site.CapacityOf(kind)>0) return CottageShell(kind==Kind.Cottage,stage);
            bool wind=kind==Kind.Windmill, pit=kind==Kind.Quarry;
            bool saw=kind==Kind.Sawmill, barn=kind==Kind.Farm, lodge=kind==Kind.Woodcutter;
            bool open=saw || lodge || pit || Town.Furnace(kind) || kind==Kind.Carpenter || kind==Kind.HaulingPost;
            float w=wind ? .77f : barn ? 1.31f : 1.17f;
            float d=.76f;
            float eave=wind ? 1.97f : barn ? 1.73f : pit ? 1.18f : 1.59f;
            float rise=wind ? .64f : pit ? .45f : barn ? .97f : .81f;
            Color paint=lodge ? Bark : kind==Kind.Bakery ? Ochre : Red;
            Color roof=wind || barn ? Slate : Dye(0x755745);
            if(kind==Kind.Warehouse) { paint=Dye(0x46635c); roof=Slate; }
            if(kind==Kind.Kiln) { eave=1.28f; rise=.55f; paint=Bark; roof=Slate; }
            if(kind==Kind.School) { eave=SchoolEave; rise=SchoolRise; roof=Dye(0x405e72); }
            if(kind==Kind.Carpenter) { paint=Ochre; roof=Slate; rise=.72f; }
            if(kind==Kind.HaulingPost) { paint=Dye(0x446172); roof=Tar; eave=1.28f; rise=.51f; }
            if(kind==Kind.Tavern) { roof=Dye(0x70382a); eave=1.78f; rise=1.03f; w=1.27f; }
            if(kind==Kind.Forager) { open=true; paint=Red; roof=Dye(0x566338); eave=1.23f; rise=.54f; w=.66f; d=.46f; }
            if(kind==Kind.Forester) { paint=Spruce; roof=Dye(0x694331); eave=1.48f; rise=1.04f; w=1.02f; }
            string label=kind+" stage "+stage;
            if(stage==0)
            {
                for(int i=-1;i<=1;i+=2)
                for(int j=-1;j<=1;j+=2)
                {
                    Block(i*w,.16f,Centre+j*d,.062f,.34f,.062f,Weather(Pine));
                    Block(i*w,.29f,Centre+j*d,.067f,.05f,.067f,Red);
                    Beam(new Vector3(i*w,.14f,Centre+j*d),new Vector3(j*w,.14f,Centre-i*d),.014f,Heart);
                }
                return Join(label);
            }
            Sill(w,d);
            if(stage==1) return Join(label);
            // Leave an open lifting bay to the left of the quarry shelter.
            int firstPost=vertices.Count;
            if(pit) w=.52f;
            void ShapeFrame()
            {
                if(!pit && !wind) return;
                for(int i=firstPost;i<vertices.Count;i++)
                {
                    var v=vertices[i];
                    if(pit) v.x+=.66f;
                    else v.x*=Lerp(1.16f,.86f,InverseLerp(.25f,eave,v.y));
                    vertices[i]=v;
                }
            }
            Frame(w,d,eave,rise,stage==2 ? Pine : open ? Weather(Pine) : Trim);
            if(stage==2) { ShapeFrame(); return Join(label); }
            if(!pit) Cladding(w,d,eave,rise,paint,open);
            if(stage==3)
            {
                for(int side=-1;side<=1;side+=2)
                for(int i=1;i<=3;i++)
                    Block(w*side*i/4,eave+rise*(1-i*.25f)+.05f,Centre,.079f,.052f,d*2+.18f,Pine);
                ShapeFrame();
                return Join(label);
            }
            Shingles(w,d,eave,rise,roof,open ? Heart : Trim);
            RearElevation(kind,w,Centre+d);
            if(saw) SawBench();
            if(kind==Kind.Carpenter) JoinersBench();
            if(kind==Kind.HaulingPost) LoadingBay();
            if(kind==Kind.Tavern) InnFront();
            if(kind==Kind.Forester) SaplingBeds();
            if(kind==Kind.Forager) BerryStall();
            if(Town.Furnace(kind)) Metalworks(kind);
            if(!pit)
            {
                // Mortised barge boards and short exposed rafter tails.
                for(int side=-1;side<=1;side+=2)
                {
                    for(int i=-3;i<=3;i++)
                        Block(side*(w+.067f),eave-.096f,Centre+i*d/3,.18f,.095f,.073f,Weather(Bark));
                    for(int end=-1;end<=1;end+=2)
                    {
                        float z=Centre+end*(d+.074f);
                        Beam(new Vector3(side*w,eave,z),new Vector3(side*(w-.38f),eave+.36f*rise/w,z),
                            .056f,open ? Heart : Trim);
                        Block(side*w,.303f,Centre+end*d,.155f,.18f,.154f,Tar);
                    }
                }
            }
            if(kind==Kind.Warehouse)
            {
                for(int side=-1;side<=1;side+=2)
                {
                    for(int i=0;i<5;i++) Block(side*(.062f+.12f*i),.735f,-.39f,.114f,1.14f,.08f,Weather(Heart));
                    Beam(new Vector3(side*.06f,.23f,-.45f),new Vector3(side*.55f,1.23f,-.45f),.06f,Pine);
                    Block(side*.07f,.71f,-.46f,.08f,.095f,.07f,Gold);
                    Crate(side*.91f,0,-.55f);
                }
                Block(0,1.36f,-.41f,1.32f,.11f,.17f,Trim);
            }
            if(kind==Kind.School) SchoolTower(eave+rise,roof);
            if(lodge) ChoppingBlock();
            if(pit) { ShapeFrame(); Derrick(); }
            if(barn)
            {
                // Barn loft and hay hoist.
                Block(0,2.04f,-.35f,.54f,.56f,.085f,Bark);
                for(int i=-2;i<=2;i++) Block(i*.09f,2.04f,-.402f,.082f,.51f,.024f,Weather(Pine));
                Block(0,2.39f,-.4f,.095f,.095f,.54f,Bark);
                Block(0,2.01f,-.63f,.018f,.71f,.018f,Heart);
                for(int i=-1;i<=1;i+=2)
                    Beam(new Vector3(i*.22f,1.82f,-.433f),new Vector3(-i*.22f,2.24f,-.433f),.034f,Trim);
            }
            if(kind==Kind.Bakery)
            {
                float height=OvenFlue.y;
                float x=OvenFlue.x;
                for(int i=0;i<10;i++)
                    Block(x,height-.16f-.1f*i,.76f,.282f,.098f,.29f,Weather(Dye(0x923f26)));
                Block(x,height-.06f,.76f,.36f,.12f,.37f,Stone);
                Block(x,height+.003f,.76f,.21f,.01f,.22f,Iron);
                for(int side=-1;side<=1;side+=2)
                {
                    if(side>0) continue; // Bakery pickup shelf below this window.
                    Block(w*.67f*side,.56f,Centre-d-.15f,.46f,.106f,.16f,Bark);
                    for(int i=-2;i<=2;i++)
                        Block(w*.67f*side+i*.083f,.64f+.06f*Roll(),Centre-d-.16f,.076f,.115f,.086f,Weather(Spruce));
                }
                Oven();
            }
            if(wind)
            {
                ShapeFrame();
                Block(0,1.96f,-.36f,.43f,.48f,.23f,Bark);
                for(int i=0;i<3;i++) Block(0,2.73f+.12f*i,.5f,.19f,.13f,.19f,Bark);
                Block(0,3.08f,.5f,.4f,.052f,.05f,Iron);
                Block(.18f,3.08f,.5f,.15f,.127f,.048f,Gold);
                for(int side=-1;side<=1;side+=2)
                {
                    Block(side*.89f,1.47f,Centre,.33f,.097f,1.87f,Bark);
                    Block(side*1.013f,1.79f,Centre,.056f,.062f,1.86f,Trim);
                    for(int i=-3;i<=3;i++) Block(side*1.013f,1.63f,Centre+i*.29f,.038f,.34f,.038f,Trim);
                }
            }
            return Join(label);
        }

        // A square roof lantern above the ridge is visible at every bearing.
        const float LanternHeight=.49f;
        const float SchoolRise=1.02f, SchoolEave=1.59f;
        internal static Vector3 SchoolLight => new(0,SchoolEave+SchoolRise+LanternHeight,Centre);
        void SchoolTower(float ridge,Color slate)
        {
            Block(0,ridge-.035f,Centre,.56f,.55f,.56f,Red);
            Block(0,ridge+.21f,Centre,.69f,.09f,.69f,Trim);
            Block(0,ridge+LanternHeight,Centre,.45f,.48f,.45f,Tar);
            for(int i=-1;i<=1;i+=2)
            for(int j=-1;j<=1;j+=2)
            {
                Block(i*.263f,ridge+.48f,Centre+j*.263f,.084f,.51f,.084f,Trim);
                Beam(new Vector3(i*.415f,ridge+.8f,Centre+j*.415f),
                    new Vector3(0,ridge+1.23f,Centre),.042f,Heart);
            }
            Block(0,ridge+.746f,Centre,.79f,.075f,.79f,Trim);
            for(int row=0;row<8;row++)
            {
                float span=.89f-.103f*row;
                Block(0,ridge+.815f+.054f*row,Centre,span,.06f,span,Weather(slate));
            }
            Block(0,ridge+1.26f,Centre,.055f,.19f,.055f,Iron);
            Block(0,ridge+1.39f,Centre,.115f,.115f,.115f,Gold);
        }

        internal Mesh StudyLantern()
        {
            // The solid shader treats alpha .2 as self-lit even in deep shade.
            Block(0,0,0,.525f,.45f,.525f,new Color(1,.65f,.14f,.2f));
            Block(0,0,0,.531f,.27f,.531f,new Color(1,.87f,.49f,.2f));
            return Join("Study lantern");
        }

        void Oven()
        {
            Block(-.8f,.55f,-.38f,.76f,.88f,.38f,Stone);
            Block(-.8f,.64f,-.58f,.52f,.42f,.04f,Iron);
            for(int i=-4;i<=4;i++)
            {
                var r=Quaternion.Euler(0,0,i*20);
                Board(new Vector3(-.8f,.66f,-.6f)+r*Vector3.up*.29f,new Vector3(.105f,.15f,.102f),Weather(Bark),r);
            }
            Block(-.8f,.43f,-.6f,.68f,.077f,.215f,Heart);
        }

        internal Mesh OvenFire()
        {
            for(int i=-2;i<=2;i++)
                Block(-.8f+.074f*i,.54f,-.61f,.07f,.13f+.09f*Roll(),.042f,new Color(1,.38f,.04f,.25f));
            return Join("Oven fire");
        }

        internal Mesh BreadShelf()
        {
            for(int side=-1;side<=1;side+=2)
            {
                Block(side*.31f,.157f,0,.083f,.314f,.33f,Bark);
                Block(0,.32f,side*.116f,.91f,.062f,.222f,Weather(Heart));
                Block(side*.31f,.155f,-.17f,.046f,.046f,.03f,Iron);
            }
            Block(0,.32f,-.232f,.94f,.074f,.033f,Pine);
            return Join("Bread shelf");
        }

        internal Mesh StackedLog()
        {
            Log(Vector3.back*.72f,Vector3.forward*.72f,.123f,Bark,Heart);
            return Join("Stacked fir");
        }

        void ChoppingBlock()
        {
            Block(.8f,.43f,-.12f,.32f,.073f,.64f,Stone);
            Beam(new Vector3(.78f,.42f,-.27f),new Vector3(.72f,1.34f,.18f),.056f,Pine);
            Block(.72f,1.25f,.14f,.29f,.17f,.074f,Iron);
        }

        void Derrick()
        {
            for(int i=0;i<13;i++)
                Board(new Vector3(.32f+Roll()*.54f,.37f+i*.027f,Roll()),new Vector3(.41f,.25f,.38f),
                    Weather(Stone),Quaternion.Euler(7*i,31*i,0));
            int rig=vertices.Count;
            Log(new Vector3(-.6f,.24f,.2f),new Vector3(-.6f,2.33f,.2f),.096f,Bark,Heart);
            Beam(new Vector3(-.6f,2.23f,.2f),new Vector3(.46f,2.55f,-.39f),.13f,Pine);
            Beam(new Vector3(-.6f,1.61f,.2f),new Vector3(.12f,2.43f,-.2f),.089f,Bark);
            Block(.43f,1.78f,-.38f,.024f,1.52f,.024f,Tar);
            Block(.43f,.92f,-.38f,.43f,.27f,.32f,Stone);
            Block(.43f,.92f,-.38f,.049f,.302f,.34f,Iron);
            for(int i=rig;i<vertices.Count;i++) vertices[i]+=new Vector3(-.51f,0,.03f);
        }

        void SawBench()
        {
            for(int side=-1;side<=1;side+=2)
            {
                Block(.73f*side,.424f,.04f,.128f,.41f,.43f,Bark);
                Block(0,.614f,.04f+side*.19f,1.98f,.102f,.087f,Iron);
                Block(0,.93f,.04f+side*.29f,.083f,1.03f,.084f,Tar);
            }
        }

        internal Mesh SawLog()
        {
            Log(new Vector3(-.94f,.727f,.04f),new Vector3(.96f,.727f,.04f),.145f,Bark,Heart);
            return Join("Log on saw");
        }

        internal Mesh MillAxle(int bank)
        {
            // A timber outboard bearing and a raised axle cross the dry lip.
            for(int side=-1;side<=1;side+=2)
                Block(bank*1.76f,.35f,Centre+side*.19f,.15f,.81f,.13f,Bark);
            Block(bank*1.76f,.735f,Centre,.28f,.135f,.71f,Weather(Pine));
            for(int side=-1;side<=1;side+=2)
            {
                float z=Centre+side*.36f;
                Block(bank*1.61f,.16f,z,.9f,.143f,.17f,Weather(Bark));
                Beam(new Vector3(bank*1.29f,.19f,z),new Vector3(bank*1.78f,.67f,Centre+side*.16f),.093f,Pine);
            }
            Log(new Vector3(bank*.8f,.65f,Centre),new Vector3(bank*2.85f,.65f,Centre),.08f,Iron,Iron);
            return Join("Mill axle");
        }

        internal Mesh Wheel(bool broken=false)
        {
            const int count=24;
            for(int i=0;i<count;i++)
            {
                var r=Quaternion.Euler(360f*i/count,0,0);
                void Part(float x,float radius,float w,float h,float d,Color c) =>
                    Board(r*new Vector3(x,radius,0),new Vector3(w,h,d),c,r);
                if(broken)
                {
                    // The outer rim is gone. Keep the snapped ends of the spokes.
                    if(i%3==0)
                        for(int side=-1;side<=1;side+=2)
                            Part(side*.185f,.20f,.075f,.23f+Roll()*.12f,.085f,Weather(Heart));
                    continue;
                }
                Part(0,.674f,.47f,.158f,.044f,Weather(Pine));
                for(int side=-1;side<=1;side+=2)
                {
                    Part(side*.216f,.602f,.06f,.128f,.164f,Weather(Bark));
                    Part(side*.253f,.595f,.019f,.035f,.163f,Iron);
                    if(i%3==0)
                    {
                        Part(side*.185f,.325f,.075f,.536f,.085f,Weather(Pine));
                        Part(side*.265f,.595f,.023f,.047f,.045f,Heart);
                    }
                }
            }
            Log(Vector3.left*.29f,Vector3.right*.29f,.15f,Bark,Iron);
            return Join(broken ? "Broken wheel hub" : "Paddle wheel");
        }

        internal Mesh Sails()
        {
            for(int arm=0;arm<4;arm++)
            {
                var r=Quaternion.Euler(0,0,arm*90);
                void Part(float x,float y,float z,float w,float h,float d,Color c) =>
                    Board(r*new Vector3(x,y,z),new Vector3(w,h,d),c,r);
                Part(0,.757f,0,.066f,1.55f,.071f,Bark);
                Part(.32f,.985f,0,.031f,1.095f,.041f,Bark);
                Part(.16f,1.03f,.021f,.29f,.95f,.016f,Trim);
                for(int i=0;i<8;i++) Part(.16f,.48f+.147f*i,-.023f,.36f,.029f,.034f,Weather(Pine));
            }
            Log(Vector3.back*.12f,Vector3.forward*.28f,.14f,Iron,Heart);
            return Join("Linen sails");
        }

        internal Mesh Blade()
        {
            Block(0,0,0,.041f,.685f,.077f,Iron);
            for(int i=-5;i<=5;i++)
                Board(new Vector3(.025f,i*.052f,0),new Vector3(.042f,.042f,.074f),Ash,Quaternion.Euler(0,0,45));
            return Join("Saw teeth");
        }

        internal Mesh Treadle()
        {
            Block(0,0,-.29f,.16f,.054f,.6f,Weather(Pine));
            Block(0,.265f,-.53f,.042f,.53f,.043f,Iron);
            return Join("Foot lever");
        }
    }
}
