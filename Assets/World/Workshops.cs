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

        internal const float OutdoorChestScale=.84f;

        internal Mesh PersonalChest(bool open=false,bool shared=false,bool boxOnly=false)
        {
            Color paint=shared ? Dye(0x20609b) : Red;
            Color brass=Dye(0xe4b65d);
            Block(0,.044f,0,.775f,.068f,.507f,Bark);
            Block(0,.095f,0,.72f,.043f,.465f,Tar);
            // Separate rails enclose an actual hollow box. The rims show end grain.
            for(int side=-1;side<=1;side+=2)
            {
                for(int row=0;row<4;row++)
                {
                    float y=.105f+row*.069f;
                    Block(0,y,side*.228f,.75f,.066f,.041f,Weather(paint));
                    Block(.353f*side,y,0,.044f,.066f,.414f,Weather(paint));
                }
                Block(0,.355f,side*.231f,.775f,.029f,.047f,Pine);
                Block(.358f*side,.355f,0,.047f,.029f,.42f,Pine);
                Block(.38f*side,.215f,0,.024f,.11f,.175f,Iron);
                for(int end=-1;end<=1;end+=2)
                {
                    Block(.408f*side,.211f,.075f*end,.04f,.074f,.024f,brass);
                    Block(.265f*end,.208f,.253f*side,.048f,.31f,.021f,Iron);
                    for(int i=0;i<2;i++)
                        Block(.265f*end,.108f+i*.197f,.268f*side,.022f,.022f,.012f,brass);
                }
                Block(.414f*side,.17f,0,.024f,.029f,.174f,brass);
                Block(.265f*side,.372f,.26f,.09f,.048f,.038f,Iron);
            }

            Block(0,.302f,-.265f,.113f,.101f,.033f,brass);
            Block(0,.303f,-.285f,.028f,.046f,.012f,Tar);
            if(!boxOnly) ChestCover(open,shared,open);
            return Join(shared ? "Village chest" : "Resident chest");
        }

        internal static readonly Vector3 ChestHinge=new(0,.37f,.253f);

        internal Mesh MovingCover(bool shared)
        {
            ChestCover(false,shared,true);
            return Join("Hinged cover");
        }

        void ChestCover(bool open,bool shared,bool lined)
        {
            Color lid=shared ? Dye(0x3487b8) : Dye(0xc2863f);
            Color brass=Dye(0xe4b65d);
            // Seven fitted slats and iron straps turn together around the back hinge.
            var hinge=ChestHinge;
            var tilt=Quaternion.Euler(open ? 98 : 0,0,0);
            void Cap(Vector3 at,Vector3 size,Color tone,float angle=0) =>
                Board(hinge+tilt*(at-hinge),size,tone,tilt*Quaternion.Euler(angle,0,0));
            Cap(new(0,.381f,0),new(.797f,.033f,.524f),Bark);
            if(lined)
            {
                for(int i=-3;i<=3;i++)
                    Cap(new(0,.362f,.064f*i),new(.70f,.012f,.061f),Weather(Pine));
                for(int side=-1;side<=1;side+=2)
                {
                    Cap(new(side*.265f,.347f,0),new(.046f,.021f,.46f),Iron);
                    for(int end=-1;end<=1;end+=2)
                        Cap(new(side*.265f,.33f,end*.175f),new(.02f,.015f,.02f),brass);
                }
            }
            for(int i=-3;i<=3;i++)
            {
                float z=i*.073f, y=.462f-.0068f*i*i;
                Cap(new(0,(y+.38f)/2,z),new(.774f,y-.377f,.071f),Weather(lid));
                Cap(new(0,y,z),new(.786f,.013f,.073f),Weather(lid),i*10);
                for(int side=-1;side<=1;side+=2)
                {
                    Cap(new(side*.265f,y+.012f,z),new(.048f,.017f,.077f),Iron,i*10);
                    if(i%2==0) Cap(new(side*.265f,y+.023f,z),new(.018f,.012f,.018f),brass,i*10);
                }
            }
            Cap(new(0,.384f,-.269f),new(.076f,.068f,.028f),brass);
        }

        internal Mesh SupplyCrates()
        {
            Crate(0,0,0);
            Crate(0,.4f,0);
            Crate(.54f,0,0);
            return Join("Supply crates");
        }

        void Stakes(float w,float d)
        {
            for(int x=-1;x<=1;x+=2)
            for(int z=-1;z<=1;z+=2)
            {
                Block(x*w,.16f,Centre+z*d,.065f,.34f,.065f,Pine);
                Block(x*w,.31f,Centre+z*d,.075f,.058f,.075f,Red);
                Beam(new Vector3(x*w,.14f,Centre+z*d),new Vector3(z*w,.14f,Centre-x*d),.014f,Heart);
            }
        }

        internal Mesh KitchenGarden(bool ready,bool apple)
        {
            // Gate is at x=0. Keep the planter and nesting box to its left.
            Block(-.84f,.10f,-.46f,.81f,.19f,.32f,Bark);
            Block(-.84f,.19f,-.46f,.85f,.045f,.35f,Heart);
            Block(-.84f,.22f,-.46f,.76f,.03f,.28f,Tar);
            for(int i=0;i<5;i++)
            {
                float x=-1.14f+i*.15f;
                for(int side=-1;side<=1;side+=2)
                    Beam(new(x,.23f,-.46f),new(x+.05f*side,ready?.39f:.30f,-.46f+i%2*.055f*side),
                        ready?.079f:.05f,side==1 ? Dye(0x739338) : Spruce);
                if(ready) Block(x,.27f,-.53f,.09f,.09f,.095f,Dye(0xe98e36));
            }
            Block(-1.43f,.13f,.06f,.31f,.22f,.48f,Bark);
            Block(-1.47f,.25f,.06f,.32f,.048f,.48f,Heart);
            if(ready)
                for(int i=0;i<2;i++) Block(-1.53f,.31f,i*.14f,.08f,.106f,.085f,Trim);

            void Hen(float x,float z,int facing,Color feathers)
            {
                for(int leg=-1;leg<=1;leg+=2)
                    Block(x,.073f,z+leg*.047f,.025f,.14f,.025f,Ochre);
                Block(x,.19f,z,.25f,.17f,.17f,feathers);
                Block(x,.205f,z,.18f,.115f,.205f,feathers);
                Beam(new(x-.10f*facing,.22f,z),new(x-.17f*facing,.32f,z),.084f,Tar);
                x+=.10f*facing;
                Block(x,.297f,z,.133f,.145f,.122f,feathers);
                Block(x,.39f,z,.08f,.057f,.044f,Red);
                Block(x+.089f*facing,.288f,z,.069f,.038f,.04f,Ochre);
                Block(x+.023f*facing,.323f,z,.021f,.02f,.128f,Tar);
                Block(x+.069f*facing,.248f,z,.034f,.046f,.034f,Red);
            }
            Hen(-1.47f,-.48f,ready ? -1 : 1,Trim);
            Hen(-1.49f,.65f,ready ? 1 : -1,Dye(0xc67637));
            if(apple) AppleTree(-1.51f,1.08f,.63f);
            return Join("Hens and kitchen garden");
        }

        internal Mesh PersonalCabin() => CottageShell(true,4,"Runa’s cabin",personal:true);

        Mesh CottageShell(bool turf,int stage,string label,bool miller=false,bool personal=false,bool inset=false,bool hillside=false)
        {
            float w=turf ? .79f : 1.26f, d=turf ? .74f : 1.38f;
            float eave=turf ? 1.27f : 1.55f, rise=turf ? .36f : 1.18f;
            if(stage==0) Stakes(w,d);
            if(stage>=1) Sill(w,d);
            if(stage>=2) Frame(w,d,eave,rise,stage==2 ? Pine : Trim);
            if(stage==2 || stage==3)
            {
                // A temporary plank walk with crossed braces, clear of the doorway.
                float x=-w-.21f;
                for(int side=-1;side<=1;side+=2)
                {
                    float z=Centre+side*d;
                    Block(x,.68f,z,.07f,1.36f,.07f,Bark);
                    Block(x+.08f,.87f,z,.44f,.075f,.066f,Heart);
                    Beam(new Vector3(x,.08f,z),new Vector3(x,.83f,Centre-side*d),.043f,Pine);
                }
                for(int i=0;i<2;i++) Block(x+.145f*i,.94f,Centre,.14f,.055f,2*d+.24f,Pine);
                Block(x,1.28f,Centre,.055f,.05f,2*d+.15f,Heart);
            }
            if(stage>=3)
            {
                if(turf)
                {
                    Color siding=personal ? Dye(0x386887) : Red;
                    for(int side=-1;side<=1;side+=2)
                    {
                        for(int i=-7;i<=7;i++)
                        {
                            float x=i*.101f, h=eave+rise*(1-Abs(x)/w)-.22f;
                            Block(x,.22f+h/2,Centre+side*d,.098f,h,.064f,Weather(siding));
                            Block(side*w,.74f,Centre+i*.096f,.069f,1.04f,.093f,Weather(siding));
                        }
                        Window(new Vector3(side*(w+.048f),.77f,Centre),-90*side,.71f);
                    }
                    Window(new Vector3(-.34f,.81f,Centre-d-.052f),0,.76f);
                    Window(new Vector3(0,.82f,Centre+d+.052f),180,.75f);
                }
                else Cladding(w,d,eave,rise,Red,false,sideBays:2,step:!hillside,banked:inset);
            }
            if(!turf)
            {
                if(stage==4 && inset) SodRoof(w,d,eave,rise,hillside);
                else if(stage==4)
                {
                    Shingles(w,d,eave,rise,Dye(0x65443b),Trim);
                    RearElevation(Kind.FamilyCottage,w,Centre+d);
                    Dormer(-1);
                    Dormer(1);
                }
                // Keep the front wall just inside the open lane and the ridge cap inside the rear row.
                for(int i=0;i<vertices.Count;i++) vertices[i]+=Vector3.forward*.39f;
            }
            if(stage==4)
            {
                if(turf)
                {
                    SodRoof(w,d,eave,rise,hillside);
                    float front=Centre-d-.067f;
                    Block(.33f,.71f,front,.62f,.99f,.09f,Trim);
                    for(int i=-2;i<=2;i++)
                        Block(.33f+i*.1f,.697f,front-.056f,.096f,.927f,.038f,Weather(Dye(personal ? 0xd89540 : 0x606338)));
                    Block(.46f,.68f,front-.09f,.056f,.09f,.052f,Iron);
                    if(!hillside) Block(.33f,.112f,front-.13f,.64f,.18f,.31f,Stone);
                }
                else
                {
                    const float front=-.49f;
                    foreach(int side in new[]{-1,1})
                    {
                        Post(side*.36f,.74f,front-.34f,.068f,1.08f,.072f,Trim);
                        Beam(new Vector3(side*.36f,1.04f,front-.34f),new Vector3(side*.17f,1.28f,front-.34f),.048f,Heart);
                        Block(side*.84f,.52f,front-.14f,.54f,.115f,.17f,Bark);
                        for(int i=-2;i<=2;i++)
                            Block(side*.84f+i*.093f,.615f+.05f*Roll(),front-.153f,.087f,.099f,.079f,Weather(Spruce));
                        for(int i=-2;i<=2;i++)
                            Block(side*.84f+i*.093f,.69f+.04f*Roll(),front-.153f,.049f,.059f,.051f,i%2==0 ? Ochre : Red);
                    }
                    Board(new Vector3(0,1.4f,front-.23f),new Vector3(.94f,.073f,.57f),Slate,Quaternion.Euler(-14,0,0));
                    if(!hillside) Block(0,.058f,front-.4f,.92f,.108f,.25f,Stone);
                }
                float flueX=turf ? -.16f : -.39f, flueZ=turf ? .96f : 1.96f, height=turf ? 2.22f : 2.9f;
                for(int i=0;i<9;i++)
                    Block(flueX,height-.14f-i*.099f,flueZ,.265f+.028f*Roll(),.096f,.28f+.026f*Roll(),Weather(Stone));
                ChimneyCap(new Vector3(flueX,height,flueZ),.34f,.35f,Ash);
            }
            if(miller)
            {
                // A millstone propped beside the door, with a square eye and iron rim.
                var centre=new Vector3(-.44f,.312f,-.53f);
                for(int i=0;i<16;i++)
                {
                    var turn=Quaternion.Euler(0,0,i*22.5f);
                    Board(centre+turn*Vector3.up*.187f,new Vector3(.116f,.218f,.126f),Weather(Stone),turn);
                    Board(centre+turn*Vector3.up*.297f,new Vector3(.12f,.023f,.13f),Iron,turn);
                }
            }
            // The second column of the turf plot lies to the left of the gate.
            if(turf && !miller) for(int i=0;i<vertices.Count;i++) vertices[i]+=Vector3.left*.5f;
            return Join(label);
        }

        void SodRoof(float w,float d,float eave,float rise,bool hillside=false)
        {
            float length=Sqrt(w*w+rise*rise)+.11f;
            foreach(int side in new[]{-1,1})
            {
                var rotation=Quaternion.Euler(0,0,-side*Atan2(rise,w)*Rad2Deg);
                Vector3 Point(float t,float lift,float z) =>
                    new Vector3(0,eave+rise,z)+rotation*new Vector3(t*side,lift,0);
                Board(Point(length/2,.045f,Centre),new Vector3(length,.12f,2*d+.29f),Dye(hillside ? 0x75814b : 0x5c6428),rotation);
                foreach(int edge in new[]{-1,1})
                    Board(Point(length/2,.013f,Centre+edge*(d+.15f)),new Vector3(length,.098f,.057f),Trim,rotation);
                // The turf rests behind a pine curb held by wooden hooks.
                Board(Point(length-.012f,.071f,Centre),new Vector3(.066f,.159f,2*d+.3f),Bark,rotation);
                for(int hook=-2;hook<=2;hook++)
                    Board(Point(length+.024f,.05f,Centre+hook*d*.45f),new Vector3(.042f,.16f,.046f),Heart,rotation);
                // Scatter irregular clumps along the slope and break up the eave outline.
                for(int i=0;i<290;i++)
                {
                    float t=Roll()*length, z=Centre+(Roll()-.5f)*(2*d+.26f);
                    float patch=PerlinNoise(t*3+side*7,z*2);
                    var moss=hillside ? Color.Lerp(Dye(0x687b50),Dye(0xa6ac63),patch) :
                        Weather(Color.Lerp(Dye(0x69741f),Dye(0xbfbe42),patch));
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

        // The veranda and both landings share the same boarded door and iron latch.
        void PanelDoor(Vector3 foot,float yaw)
        {
            var turn=Quaternion.Euler(0,yaw,0);
            void Part(float x,float y,float z,float w,float h,float d,Color c) =>
                Board(foot+turn*new Vector3(x,y,z),new Vector3(w,h,d),c,turn);
            Part(0,.428f,0,.49f,.86f,.046f,Tar);
            for(int i=-2;i<=2;i++)
                Part(.089f*i,.419f,-.03f,.085f,.834f,.039f,Weather(Dye(0x626335)));
            foreach(int side in new[]{-1,1})
                Part(side*.253f,.428f,-.04f,.059f,.86f,.073f,Heart);
            Part(0,.878f,-.043f,.62f,.074f,.1f,Trim);
            Part(.144f,.421f,-.064f,.055f,.104f,.035f,Iron);
            Part(.144f,.435f,-.09f,.033f,.037f,.031f,Ochre);
        }

        const float LongDepth=.805f, LongEave=1.31f, LongRise=.72f;
        internal static readonly Vector3 LonghouseFlue=new(1.16f,2.4f,Centre);
        const float LoftOffset=.35f, LoftFloor=.246f, LoftStorey=1.075f;
        internal static readonly Vector4 LonghouseRoof=new(LongEave+LongRise,LongRise/LongDepth,Centre,0);

        Mesh LargeHome(bool loft,int stage,string label)
        {
            float w=loft ? .86f : 2.22f, d=loft ? .74f : LongDepth;
            if(stage==0) Stakes(w,d);
            else Sill(w,d);
            if(stage>=2)
            {
                if(loft) Loft(w,d,stage);
                else Longhouse(w,d,stage);
            }
            // Leave room inside the east side of the plot for the stairs.
            if(loft) for(int i=0;i<vertices.Count;i++) vertices[i]+=Vector3.left*LoftOffset;
            return Join(label);
        }

        void Longhouse(float w,float d,int stage)
        {
            const float eave=LongEave,rise=LongRise,front=.078f;
            var wood=stage==2 ? Pine : Trim;
            // Run the roof ridge along the long axis. Keep the porch under the same slope.
            int roofStart=vertices.Count;
            if(stage==4)
            {
                Shingles(d,w,eave,rise,Dye(0x654736),wood);
                // Paired smoke hoods give the long ridge a rhythm above its three doors.
                for(int end=-1;end<=1;end+=2)
                {
                    float z=Centre+end*LonghouseFlue.x;
                    Block(0,2.108f,z,.38f,.34f,.489f,Tar);
                    for(int side=-1;side<=1;side+=2)
                    {
                        for(int row=0;row<3;row++)
                            Block(side*.196f,2.135f+row*.055f,z,.054f,.026f,.49f,Heart);
                        Board(new Vector3(side*.132f,2.316f,z),new Vector3(.32f,.063f,.639f),
                            Slate,Quaternion.Euler(0,0,-side*29));
                    }
                }
            }
            else Frame(d,w,eave,rise,wood);
            for(int i=roofStart;i<vertices.Count;i++)
            {
                var v=vertices[i];
                vertices[i]=new Vector3(v.z-Centre,v.y,Centre-v.x);
            }
            foreach(int side in new[]{-1,1})
            {
                Block(side*w,.78f,front,.086f,1.1f,.091f,wood);
                Block(side*w,.78f,Centre+d,.1f,1.1f,.1f,wood);
                Block(side*w,eave,Centre,.09f,.084f,2*d,wood);
                foreach(float span in new[]{.41f,1.12f,w})
                {
                    float x=span*side,z=Centre-d;
                    Post(x,.78f,z,.087f,1.1f,.094f,wood);
                    for(int dir=-1;dir<=1;dir+=2)
                    {
                        if(span==w && dir==side) continue;
                        Beam(new Vector3(x,1.074f,z),new Vector3(x+.2f*dir,eave,z),.053f,wood);
                        Block(x+.066f*dir,1.24f,z,.067f,.08f,.062f,wood);
                    }
                }
            }
            Block(0,eave,Centre-d,2*w,.102f,.094f,wood);
            Block(0,eave,Centre+d,2*w,.106f,.1f,wood);
            if(stage<3) return;
            var timber=Dye(0xb87535);
            for(int i=-18;i<=18;i++)
            {
                float x=i*.12f;
                Block(x,.775f,front,.118f,1.07f,.059f,Weather(timber));
                Block(x,.775f,Centre+d,.118f,1.07f,.059f,Weather(timber));
            }
            foreach(int side in new[]{-1,1})
            {
                for(int i=-6;i<=6;i++)
                {
                    float z=Centre+i*.12f;
                    float bottom=z<front ? eave : .24f;
                    float h=eave+rise*(1-Abs(z-Centre)/d)-bottom;
                    Block(side*w,bottom+h/2,z,.06f,h,.118f,Weather(timber));
                }
                Window(new Vector3(side*(w+.049f),.796f,.67f),-90*side,.78f);
                foreach(float span in new[]{.75f,1.939f})
                    Window(new Vector3(side*span,.815f,front-.05f),0,.64f);
            }
            for(int i=-2;i<=2;i++) Window(new Vector3(i*.87f,.804f,Centre+d+.05f),180,.72f);
            if(stage<4) return;
            for(int i=-1;i<=1;i++)
            {
                float x=i*1.5f;
                PanelDoor(new Vector3(x,.247f,front-.053f),0);
                Block(x,.092f,-.427f,.647f,.18f,.209f,Stone);
                Block(x,.046f,-.594f,.698f,.09f,.164f,Ash);
            }
        }

        void Loft(float w,float d,int stage)
        {
            const float floor=LoftFloor,storey=LoftStorey;
            var wood=stage==2 ? Pine : Trim;
            var blue=Dye(0x386467);
            for(int level=0;level<3;level++)
            {
                float sill=floor+level*storey,y=sill+storey/2;
                float a=w+(level==2 ? .085f : 0), b=d+(level==2 ? .067f : 0);
                foreach(int side in new[]{-1,1})
                {
                    Block(0,sill,Centre+side*b,2*a,.093f,.092f,wood);
                    Block(side*a,sill,Centre,.094f,.093f,2*b,wood);
                    for(int end=-1;end<=1;end+=2)
                    {
                        Post(side*a,y,Centre+end*b,.1f,storey,.102f,wood);
                        if(level==2) Beam(new Vector3(side*w,sill-.233f,Centre+end*d),
                            new Vector3(side*a,sill,Centre+end*b),.084f,wood);
                    }
                    if(stage<3) continue;
                    for(int i=-7;i<=7;i++)
                    {
                        Block(i*a/7.5f,y,Centre+side*b,a/7.5f-.003f,storey,.058f,Weather(blue));
                        Block(side*a,y,Centre+i*b/7.5f,.06f,storey,b/7.5f-.003f,Weather(blue));
                    }
                    if(side<0 || level==2)
                        Window(new Vector3(side*(a+.046f),y,Centre),-90*side,.78f);
                    Window(new Vector3(side*.44f,y,Centre+b+.046f),180,.72f);
                }
                if(stage<3) continue;
                float front=Centre-b-.047f;
                if(level==0) Window(new Vector3(-.394f,y,front),0,.742f);
                else for(int i=0;i<=level;i++)
                    Window(new Vector3((i-level*.5f)*(level==2 ? .586f : .805f),y,front),0,.715f);
            }
            float eave=floor+3*storey;
            Block(0,eave,Centre,2*w+.272f,.096f,2*d+.227f,wood);
            if(stage==4)
            {
                PanelDoor(new Vector3(.35f,floor,Centre-d-.052f),0);
                Block(.35f,.105f,-.41f,.68f,.18f,.31f,Stone);
                Block(.35f,.052f,-.627f,.73f,.102f,.172f,Ash);
                LoftStair(w,floor+storey);
                HipRoof(eave,Dye(0x55413b),1.085f,.943f,.736f,8);
                Post(0,eave+.87f,Centre,.109f,.19f,.109f,Bark);
                Nodule(new Vector3(0,eave+.972f,Centre),new Vector3(.084f,.119f,.084f),Ochre);
            }
        }

        void LoftStair(float wall,float deck)
        {
            const float start=-.483f, landing=.563f;
            float x=wall+.384f;
            PanelDoor(new Vector3(wall+.049f,deck,.89f),-90);
            Block(x,deck-.064f,.895f,.777f,.117f,.674f,Bark);
            for(int i=0;i<6;i++) Block(x,deck-.015f,.62f+.11f*i,.75f,.036f,.105f,Weather(Pine));
            for(int i=0;i<10;i++)
                Block(x,deck*(i+1)/10-.046f,Mathf.Lerp(start,landing,(i+.5f)/10),.654f,.093f,.129f,Weather(Pine));
            for(int side=-1;side<=1;side+=2)
            {
                float edge=x+side*.324f;
                Beam(new Vector3(edge,.042f,start),new Vector3(edge,deck,landing),.083f,Bark);
                Beam(new Vector3(edge,.474f,start),new Vector3(edge,deck+.433f,landing),.062f,Heart);
                for(int post=0;post<=4;post++)
                {
                    float t=post/4f;
                    Block(edge,.245f+t*deck,Lerp(start,landing,t),.045f,.482f,.046f,Bark);
                }
                float z=side<0 ? landing : 1.205f;
                Block(x+.324f,deck+.42f,z,.078f,.967f,.081f,Bark);
                Beam(new Vector3(wall,.57f,z),new Vector3(x+.314f,deck-.091f,z),.086f,Bark);
            }
            Block(x+.324f,deck+.434f,.884f,.077f,.065f,.68f,Heart);
            Block(x,deck+.434f,1.205f,.684f,.065f,.073f,Heart);
            for(int i=1;i<5;i++)
            {
                Block(x+.324f,deck+.208f,landing+i*.128f,.042f,.411f,.038f,Bark);
                Block(wall+i*.142f,deck+.208f,1.205f,.039f,.411f,.042f,Bark);
            }
            var slope=Quaternion.Euler(0,0,-16);
            var pivot=new Vector3(x,deck+1.01f,.874f);
            Board(pivot,new Vector3(.916f,.078f,.857f),Bark,slope);
            for(int i=-2;i<=2;i++)
            for(int j=-2;j<=2;j++)
                Board(pivot+slope*new Vector3(.18f*i,.051f,.166f*j),
                    new Vector3(.176f,.041f,.163f),Weather(Tar),slope);
        }

        void HipRoof(float eave,Color slate,float width,float depth,float rise,int rows)
        {
            var basePoint=new Vector3(0,eave,Centre);
            // Taper each course to the hip so no tile projects past a corner.
            for(int face=0;face<4;face++)
            {
                float length=face%2==0 ? width : depth, run=face%2==0 ? depth : width;
                var orientation=Quaternion.Euler(0,face*90,0);
                Vector3 Point(float x,float t,float lift) => basePoint+orientation*
                    new Vector3(x*Lerp(length,.078f,t),t*rise+lift,-Lerp(run,.078f,t));
                void Tile(float left,float right,float lo,float hi,float lift,Color shade)
                {
                    int n=vertices.Count;
                    vertices.Add(Point(left,lo,lift));
                    vertices.Add(Point(left,hi,lift));
                    vertices.Add(Point(right,hi,lift));
                    vertices.Add(Point(right,lo,lift));
                    for(int i=0;i<4;i++) colours.Add(shade);
                    triangles.Add(n); triangles.Add(n+1); triangles.Add(n+2);
                    triangles.Add(n); triangles.Add(n+2); triangles.Add(n+3);
                }
                Tile(-1,1,0,1,0,Iron);
                for(int row=0;row<rows;row++)
                {
                    int count=CeilToInt(length*11.5f)-row;
                    for(int tile=0;tile<count;tile++)
                    {
                        float x=2f*tile/count-1;
                        Tile(x+.005f,x+2f/count-.005f,(float)row/rows,(row+.958f)/rows,.018f+.011f*Roll(),Weather(slate));
                    }
                }
                Beam(Point(-1,0,.026f),Point(-1,1,.026f),.066f,Tar);
                Beam(Point(-1,0,0),Point(1,0,0),.074f,Bark);
            }
            Block(0,eave+rise+.021f,Centre,.226f,.076f,.226f,Tar);
        }

        // A low line shaft behind the saw leaves the log and blade exposed
        // from both banks. Its trestles go up before the decks and rollers.
        internal const float SawDeckZ=-.51f, SawDeckX=1.52f, RollerTop=.526f+.057f;

        void SawBench(float w,float d,int stage)
        {
            float rear=Centre+d-.21f;
            for(int i=-1;i<=1;i++)
            {
                float x=i*1.45f;
                for(int end=-1;end<=1;end+=2)
                {
                    float z=rear+end*.172f;
                    Post(x,.576f,z,.119f,.69f,.112f,Bark);
                    Beam(new Vector3(x,.48f,z),new Vector3(x+.32f,.9f,z),.059f,Pine);
                    Beam(new Vector3(x,.48f,z),new Vector3(x-.32f,.9f,z),.059f,Pine);
                }
                Block(x,.903f,rear,.751f,.106f,.49f,Heart);
                if(stage<4) continue;
                Block(x,1.005f,rear,.183f,.123f,.269f,Iron);
                Log(new Vector3(x-.097f,1.101f,rear),new Vector3(x+.097f,1.101f,rear),.094f,Iron,Iron);
            }
            for(int side=-1;side<=1;side+=2)
            {
                Block(side*w*.5f,.69f,rear+.173f,w,.097f,.086f,Bark);
                if(stage<3) continue;
                // Broad loading decks. The inlet has upright stops for two pairs of round logs.
                for(int i=-4;i<=4;i++)
                    Block(side*SawDeckX+i*.145f,RollerTop-.044f,SawDeckZ,.14f,.088f,.62f,Weather(Pine));
                for(int end=-1;end<=1;end+=2)
                {
                    float foot=side*SawDeckX+end*.48f;
                    float height=RollerTop-.088f;
                    Block(foot,height/2,SawDeckZ,.115f,height,.554f,Bark);
                    if(side>0) continue;
                    for(int lip=-1;lip<=1;lip+=2)
                    {
                        float z=SawDeckZ+.285f*lip;
                        Block(foot,RollerTop+.169f,z,.075f,.454f,.053f,Red);
                        Block(foot,RollerTop+.388f,z,.085f,.053f,.063f,Iron);
                    }
                }
                if(stage<4) continue;
                for(int i=0;i<3;i++)
                {
                    float post=side*(.42f+i*.771f);
                    Block(post,.43f,.04f,.127f,.402f,.466f,Bark);
                    Block(post,.528f,.04f,.163f,.077f,.499f,Heart);
                }
                // Keep the rear guide continuous. Leave a loading gap between the stops.
                Block(side*1.081f,.565f,.241f,2.088f,.088f,.071f,Iron);
                Block(side*.576f,.565f,-.161f,1.078f,.088f,.071f,Iron);
                Block(side*2.025f,.565f,-.161f,.20f,.088f,.071f,Iron);
                for(int i=0;i<11;i++)
                {
                    float roller=side*(.134f+i*.189f);
                    Log(new Vector3(roller,.526f,-.221f),new Vector3(roller,.526f,.301f),
                        .057f,Weather(Heart),Iron);
                }
                // Stationary guides flank the vertical saw sash, clear of the log.
                float guide=.04f+side*.303f;
                Block(0,.902f,guide,.079f,1.365f,.069f,Bark);
                Block(0,1.44f,guide,.116f,.098f,.088f,Iron);
            }
            if(stage<4) return;
            // The operator works the ratchet from the open apron, beside the blade.
            Beam(new Vector3(.48f,.29f,-.15f),FeedPivot,.087f,Iron);
            Block(.48f,.128f,-.5f,.14f,.256f,.123f,Bark);
            Block(0,1.557f,.04f,.105f,.084f,.755f,Heart);
            Log(new Vector3(-1.68f,1.101f,rear),new Vector3(1.68f,1.101f,rear),.055f,Iron,Heart);
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*1.078f;
                Log(new Vector3(x-.115f,1.101f,rear),new Vector3(x+.115f,1.101f,rear),.196f,Bark,Heart);
                for(int rim=-1;rim<=1;rim+=2)
                {
                    float edge=x+rim*.09f;
                    Log(new Vector3(edge-.016f,1.101f,rear),new Vector3(edge+.016f,1.101f,rear),.204f,Iron,Iron);
                }
            }
        }

        void Storehouse(float w,float d,int stage)
        {
            const float eave=1.938f,rise=.892f;
            float front=Centre-d;
            Frame(w,d,eave,rise,stage==2 ? Pine : Trim);
            if(stage<3) return;
            var paint=Dye(0x3f706b);
            for(int side=-1;side<=1;side+=2)
            {
                for(int i=-10;i<=10;i++)
                {
                    float x=i*w/10.5f;
                    float bottom=side<0 && Abs(i)<=5 ? 1.633f : .223f;
                    float height=eave+rise*(1-Abs(x)/w)-bottom;
                    Block(x,bottom+height/2,Centre+side*d,w/10.5f-.003f,height,.063f,Weather(paint));
                    Block(side*w,1.085f,Centre+i*d/10.5f,.062f,1.705f,d/10.5f-.003f,Weather(paint));
                }
                // Deep stone base with separate ashlar courses and capstones.
                for(int i=-4;i<=4;i++)
                {
                    Block(i*w/4.5f,.29f,Centre+side*d,w/4.5f-.011f,.159f,.159f,Weather(Stone));
                    Block(side*w,.29f,Centre+i*d/4.5f,.159f,.159f,d/4.5f-.011f,Weather(Stone));
                }
                Block(side*w,.407f,Centre,.158f,.084f,2*d+.151f,Ash);
                Post(side*w,1.15f,Centre,.105f,1.525f,.112f,Trim);
                for(int end=-1;end<=1;end+=2)
                {
                    Window(new Vector3(side*(w+.044f),1.344f,Centre+end*.652f),-90*side,.803f);
                    Beam(new Vector3(side*(w+.053f),.476f,Centre+end*1.222f),
                        new Vector3(side*(w+.053f),.928f,Centre+end*.095f),.067f,Heart);
                }
                Window(new Vector3(side*.758f,1.27f,Centre+d+.05f),180,.915f);
                Block(side*.771f,.961f,front-.048f,.098f,1.442f,.141f,Trim);
            }
            Block(0,1.697f,front-.072f,2*w,.136f,.147f,Trim);
            Block(0,.121f,front-.197f,3.126f,.277f,.413f,Stone);
            for(int i=-10;i<=10;i++)
                Block(i*.15f,.27f,front-.212f,.145f,.054f,.427f,Weather(Pine));
            if(stage==3) return;
            Shingles(w,d,eave,rise,Slate,Trim);
            Block(0,.958f,front,1.51f,1.356f,.082f,Tar);
            for(int side=-1;side<=1;side+=2)
            {
                // Two cross-braced leaves. Stock on the dock is drawn by the live rack.
                for(int i=0;i<6;i++) Block(side*(.066f+.117f*i),.974f,front-.058f,
                    .114f,1.322f,.073f,Weather(Pine));
                for(int end=-1;end<=1;end+=2)
                {
                    float y=.968f+end*.529f;
                    Block(.365f*side,y,front-.112f,.694f,.084f,.053f,Heart);
                    Beam(new Vector3(.053f*side,y,front-.119f),
                        new Vector3(.68f*side,.968f-end*.529f,front-.119f),.065f,Heart);
                    Block(.608f*side,y,front-.157f,.292f,.057f,.049f,Iron);
                    Block(.556f*side,y,front-.19f,.032f,.033f,.02f,Gold);
                }
                Block(.069f*side,.947f,front-.169f,.083f,.137f,.061f,Iron);
                Block(.069f*side,.973f,front-.208f,.051f,.048f,.035f,Gold);
            }
            // Cantilevered hoist over the store doors. Keep the dock clear.
            Block(0,2.49f,front-.209f,.122f,.127f,.63f,Bark);
            Beam(new Vector3(0,2.36f,front-.135f),new Vector3(0,2.49f,front-.39f),.058f,Heart);
            Block(0,2.415f,front-.47f,.146f,.211f,.06f,Iron);
            Log(new Vector3(-.059f,2.323f,front-.47f),new Vector3(.059f,2.323f,front-.47f),.095f,Bark,Ochre);
            Block(0,2.224f,front-.043f,.708f,.369f,.073f,Tar);
            for(int i=-2;i<=2;i++)
                Block(0,2.225f+i*.069f,front-.102f,.688f,.041f,.111f,Heart);
            Block(0,.093f,front-.529f,1.28f,.193f,.211f,Ash);
        }

        internal const float GranaryFloor=.39f;
        const float GranaryWidth=.78f,GranaryDepth=.52f,GranaryDoor=-.09f;
        const float GranaryEave=1.38f,GranaryRise=.41f;
        internal const float GranaryOffset=.2f;

        Mesh Granary(int stage,string label)
        {
            const float w=GranaryWidth,d=GranaryDepth;
            Mesh Finish()
            {
#if VALLEY_PROOF
                if(vertices.Count>=65535) throw new System.Exception("Granary mesh exceeds index limit");
#endif
                // Inset the stair within the original front clearance.
                for(int i=0;i<vertices.Count;i++) vertices[i]+=Vector3.forward*GranaryOffset;
                return Join(label);
            }
            if(stage==0)
            {
                Stakes(w,d);
                for(int i=0;i<vertices.Count;i++) vertices[i]-=Vector3.forward*Centre;
                return Finish();
            }

            // Broad capstones carry two runners. Leave daylight under the deck.
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*.70f;
                for(int end=-1;end<=1;end+=2)
                {
                    float z=end*.48f;
                    var granite=Color.Lerp(Stone,Ash,Roll());
                    SplitStone(x,.072f,z,.368f,.094f,.33f,Weather(granite));
                    SplitStone(x+.009f*end,.131f,z,.307f,.073f,.296f,Weather(granite));
                    for(int chip=0;chip<4;chip++)
                    {
                        float angle=chip*PI*.5f+.21f;
                        Nodule(new Vector3(x+.133f*Cos(angle),.059f,z+.127f*Sin(angle)),
                            new Vector3(.064f,.052f,.059f),Weather(granite),true);
                    }
                    SplitStone(x,.215f,z,.216f,.15f,.214f,Weather(Stone));
                    SplitStone(x,.267f,z,.345f,.081f,.31f,Weather(Ash));
                }
                Block(x,.30f,-.11f,.144f,.087f,1.42f,Bark);
                Beam(new Vector3(GranaryDoor+side*.301f,.03f,-.975f),
                    new Vector3(GranaryDoor+side*.301f,.32f,-.746f),.084f,Bark);
            }
            for(int i=0;i<10;i++)
                Block(0,GranaryFloor-.03f,.566f-i*.14f,1.797f,.06f,.138f,Weather(Pine));
            for(int i=0;i<3;i++)
            {
                Post(GranaryDoor,.069f+i*.096f,-1.035f+i*.101f,.733f,.068f,.128f,Weather(Pine));
                for(int side=-1;side<=1;side+=2)
                    Nodule(new Vector3(GranaryDoor+side*.291f,.103f+i*.096f,-1.035f+i*.101f),
                        new Vector3(.012f,.004f,.012f),Iron);
                Block(GranaryDoor,.035f+i*.096f,-1.013f+i*.101f,.644f,.08f,.095f,Bark);
            }
            // The deck is already present when the framing sweep begins.
            installation?.Clear();
            if(stage==1) return Finish();

            for(int side=-1;side<=1;side+=2)
            {
                Post(side*w,.89f,d,.105f,1,.105f,Bark);
                Post(side*w,.89f,-d,.105f,1,.105f,Bark);
                Post(GranaryDoor+side*.353f,.863f,-d-.035f,.09f,.95f,.149f,Pine);
                Beam(new Vector3(side*w,GranaryEave,-d),new Vector3(side*w,GranaryEave,d),.09f,Bark);
                Beam(new Vector3(-w,GranaryEave,side*d),new Vector3(w,GranaryEave,side*d),.09f,Bark);
                for(int end=-1;end<=1;end+=2)
                    Beam(new Vector3(side*w,GranaryEave,end*d),new Vector3(0,GranaryEave+GranaryRise,end*d),.074f,Pine);
            }
            if(stage==2) return Finish();

            var wood=Dye(0x814627);
            var cut=Dye(0xcf9150);
            for(int i=0;i<7;i++)
            {
                float y=GranaryFloor+.069f+i*.139f;
                GranaryLog(new Vector3(-.91f,y,d),new Vector3(.91f,y,d),.081f,Weather(wood),cut);
                for(int side=-1;side<=1;side+=2)
                {
                    GranaryLog(new Vector3(side*.91f,y,-d),new Vector3(GranaryDoor+side*.35f,y,-d),.081f,Weather(wood),cut);
                    float tip=-.68f-.022f*Roll();
                    GranaryLog(new Vector3(side*w,y+.032f,tip),new Vector3(side*w,y+.032f,.67f),.08f,Weather(wood),cut);
                }
            }
            for(int end=-1;end<=1;end+=2)
                for(int i=0;i<3;i++)
                {
                    float x=.66f-i*.225f,y=1.439f+i*.122f;
                    GranaryLog(new Vector3(-x,y,end*d),new Vector3(x,y,end*d),.073f,Weather(wood),cut);
                }
            GranaryEntrance();
            if(stage==4) GranaryTurf();
            return Finish();
        }

        void GranaryEntrance()
        {
            const float x=GranaryDoor,z=-GranaryDepth;
            Block(x,.859f,z,.64f,.937f,.066f,Tar);
            for(int i=-3;i<=3;i++)
                Post(x+i*.088f,.854f,z-.052f,.086f,.921f,.052f,Weather(Dye(0x396581)));
            Post(x,1.33f,z-.062f,.91f,.108f,.158f,Pine);
            Post(x,1.386f,z-.067f,.958f,.037f,.177f,Heart);
            Post(x,.407f,z-.088f,.659f,.036f,.081f,Heart);
            for(int i=-3;i<=3;i++)
                Block(x+i*.088f-.031f,.855f,z-.079f,.006f,.871f,.005f,Dye(0x7291a5));
            for(int side=-1;side<=1;side+=2)
            {
                float y=.87f+side*.286f;
                Block(x-.172f,y,z-.09f,.326f,.044f,.026f,Iron);
                Beam(new Vector3(x-.067f,y,z-.1f),new Vector3(x-.033f,y+.034f,z-.1f),.017f,Iron);
                Beam(new Vector3(x-.067f,y,z-.1f),new Vector3(x-.033f,y-.034f,z-.1f),.017f,Iron);
                Post(x-.313f,y,z-.11f,.033f,.092f,.032f,Iron);
                for(int i=0;i<3;i++)
                    Nodule(new Vector3(x-.264f+i*.105f,y,z-.107f),Vector3.one*.013f,Stone);
                Nodule(new Vector3(x+side*.35f,1.33f,z-.14f),Vector3.one*.021f,Bark);
            }
            Block(x+.212f,.86f,z-.089f,.072f,.096f,.026f,Iron);
            Vector3 Ring(int n)=>new(x+.212f+.039f*Cos(n*PI/6),.824f+.042f*Sin(n*PI/6),z-.112f);
            for(int i=0;i<12;i++) Beam(Ring(i),Ring(i+1),.012f,Gold);
        }

        // Lathe a peeled trunk with a rolled bark lip and concentric end grain.
        void GranaryLog(Vector3 a,Vector3 b,float radius,Color bark,Color cut)
        {
            const int sides=20;
            var axis=(b-a).normalized;
            var u=Vector3.Cross(axis,Vector3.up).normalized;
            var v=Vector3.Cross(axis,u);
            float phase=Roll()*PI;
            int first=vertices.Count,last=-1;
            void Ring(Vector3 centre,float size,Color tone,bool join=true)
            {
                int start=vertices.Count;
                for(int i=0;i<sides;i++)
                {
                    float t=i*2*PI/sides;
                    float grain=Sin(5*t+phase)+.5f*Cos(9*t-phase);
                    vertices.Add(centre+(u*Cos(t)+v*Sin(t))*(radius*size*(1+.019f*grain)));
                    colours.Add(tone*(1+.063f*grain));
                    if(!join) continue;
                    int j=(i+1)%sides;
                    if(last!=first)
                    {
                        triangles.Add(last+i); triangles.Add(last+j); triangles.Add(start+j);
                    }
                    if(size>0)
                    {
                        triangles.Add(last+i); triangles.Add(start+j); triangles.Add(start+i);
                    }
                }
                last=start;
            }
            Ring(a,0,Bark,false);
            Ring(a,.25f,cut); Ring(a,.32f,Pine); Ring(a,.54f,cut);
            Ring(a,.62f,cut*.72f); Ring(a,.81f,cut); Ring(a,.9f,bark);
            Ring(a+axis*.012f,1,bark);
            Ring((a+b)*.5f,1.015f,bark);
            Ring(b-axis*.012f,1,bark);
            Ring(b,.9f,bark); Ring(b,.81f,cut); Ring(b,.62f,cut*.72f);
            Ring(b,.54f,cut); Ring(b,.32f,Pine); Ring(b,.25f,cut); Ring(b,0,Bark);
        }

        void GranaryTurf()
        {
            const float apex=GranaryEave+GranaryRise;
            float pitch=Atan2(GranaryRise,GranaryWidth)*Rad2Deg;
            Color sod=Dye(0x415622),leaf=Dye(0x779535),birch=Dye(0xf2d295);
            GranaryLog(new Vector3(0,apex,-.961f),new Vector3(0,apex,.693f),.084f,Bark,Heart);
            for(int side=-1;side<=1;side+=2)
            {
                var slope=Quaternion.Euler(0,0,-side*pitch);
                Vector3 Point(float run,float height,float z) =>
                    new Vector3(0,apex,z)+slope*new Vector3(side*run,height,0);
                for(int j=0;j<10;j++)
                    Board(Point(.057f+j*.115f,.018f,-.12f),new Vector3(.116f,.065f,1.41f),Weather(Bark),slope);
                // Keep the liner below even the lowest dip in the rounded ridge.
                Board(Point(.546f,.062f,-.12f),new Vector3(1.203f,.057f,1.39f),Tar,slope);
                for(int end=-1;end<=1;end+=2)
                {
                    float z=end<0 ? -.847f : .604f;
                    Board(Point(.58f,.023f,z),new Vector3(1.19f,.113f,.116f),Bark,slope);
                    Board(Point(.58f,.076f,z+end*.046f),new Vector3(1.19f,.092f,.062f),Heart,slope);
                    for(int i=0;i<18;i++)
                    {
                        float run=.032f+i*.064f;
                        Board(Point(run,.121f,z+end*.049f),new Vector3(.066f,.078f+.021f*Roll(),.078f),
                            Weather(birch),slope);
                        Board(Point(run,.121f+.024f*Roll(),z+end*.089f),
                            new Vector3(.015f+.032f*Roll(),.006f,.005f),Bark,slope);
                    }
                    for(int i=0;i<4;i++)
                        Nodule(Point(.148f+i*.29f,.062f,z+end*.077f),Vector3.one*.013f,Iron);
                }
                GranaryLog(Point(1.135f,.04f,-.965f),Point(1.135f,.04f,.69f),.088f,Bark,Heart);
                for(int j=0;j<5;j++)
                    Beam(Point(.82f,-.046f,-.71f+j*.29f),Point(1.146f,-.046f,-.71f+j*.29f),.078f,Pine);
            }

            // One rounded blanket across the ridge. Curl the last strip down to the fascia.
            const float width=1.054f,depth=.723f;
            Vector3 Turf(float x,float z)
            {
                float roll=.012f*Sin(11*x+7*z)+.008f*Cos(17*z-9*x)+.005f*Sin(24*x-21*z);
                float y=apex+.201f-Sqrt(x*x+.006f)*(GranaryRise/GranaryWidth)+roll;
                return new Vector3(x,y,z-.12f);
            }
            const int cols=48,rows=32;
            for(int j=0;j<=rows;j++)
            for(int i=0;i<=cols;i++)
            {
                float x=(i*2f/cols-1)*width,z=(j*2f/rows-1)*depth;
                bool edge=i==0 || i==cols || j==0 || j==rows;
                int n=vertices.Count;
                var p=Turf(x,z);
                if(edge) p.y-=.053f;
                vertices.Add(p);
                float patch=.48f+.18f*Sin(x*9-z*8)+.12f*Sin(z*21+x*7)+.16f*Roll();
                colours.Add(edge ? sod*.66f : Color.Lerp(sod,leaf,patch));
                if(i==0 || j==0) continue;
                triangles.Add(n-cols-2); triangles.Add(n-1); triangles.Add(n);
                triangles.Add(n-cols-2); triangles.Add(n); triangles.Add(n-cols-1);
            }
            for(int i=0;i<480;i++)
            {
                float x=(Roll()-.5f)*2,z=(Roll()-.5f)*1.33f;
                var root=Turf(x,z)-Vector3.up*.015f;
                var green=Color.Lerp(sod,leaf,Roll());
                for(int k=0;k<4;k++)
                {
                    var spin=Quaternion.Euler(0,Roll()*360,0);
                    var tip=root+spin*new Vector3(0,.039f+Roll()*.06f,.013f+Roll()*.031f);
                    var edge=spin*Vector3.right*.012f;
                    for(int face=-1;face<=1;face+=2)
                    {
                        int n=vertices.Count;
                        vertices.Add(root-edge*face); vertices.Add(tip); vertices.Add(root+edge*face);
                        colours.Add(sod); colours.Add(green*1.22f); colours.Add(sod);
                        triangles.Add(n); triangles.Add(n+1); triangles.Add(n+2);
                    }
                }
            }
            for(int i=0;i<9;i++)
            {
                float x=(Roll()-.5f)*1.73f,z=(Roll()-.5f)*1.06f;
                for(int j=0;j<4;j++)
                {
                    var root=Turf(x+.102f*Cos(j*2.4f+i),z+.083f*Sin(j*2.4f+i));
                    var head=root+Vector3.up*(.049f+.055f*Roll());
                    Beam(root-Vector3.up*.011f,head,.009f,leaf);
                    Nodule(head,new Vector3(.026f,.011f,.026f),i%3==0 ? Dye(0xe4c6ff) : Trim);
                    Nodule(head+Vector3.up*.011f,Vector3.one*.011f,Gold);
                }
            }
        }

        internal Mesh FieldStake()
        {
            Block(0,.19f,0,.048f,.41f,.048f,Heart);
            Block(.06f,.34f,0,.18f,.12f,.032f,Ash);
            return Join("Survey stake");
        }

        internal static bool OpenBay(Kind kind) =>
            kind is Kind.Woodcutter or Kind.Carpenter or Kind.HaulingPost or Kind.Forager || Town.Furnace(kind);

        internal Mesh SiteModel(Kind kind,int stage,bool flourMill,bool greenShingles)
        {
            string label=kind+" stage "+stage;
            if(kind==Kind.Sauna) return Sauna(stage,label);
            if(kind==Kind.Woodcutter) return TimberLodge(stage,label);
            if(kind==Kind.Bakery) return Bakehouse(stage,label,greenShingles);
            if(kind==Kind.Blacksmith) return ForgeShell(stage,label);
            if(kind==Kind.Farm) return Granary(stage,label);
            if(kind is Kind.Longhouse or Kind.LoftHouse) return LargeHome(kind==Kind.LoftHouse,stage,label);
            if(Site.CapacityOf(kind)>0) return CottageShell(kind==Kind.Cottage,stage,label);
            if(flourMill) return CottageShell(true,stage,"Miller’s cottage",miller:true);
            if(kind==Kind.Warehouse || kind==Kind.Sawmill)
            {
                bool store=kind==Kind.Warehouse;
                float halfWidth=store ? 1.47f : 2.209f, halfDepth=store ? 1.32f : .741f;
                if(stage==0) Stakes(halfWidth,halfDepth);
                else Sill(halfWidth,halfDepth);
                if(stage>=2)
                {
                    if(store) Storehouse(halfWidth,halfDepth,stage);
                    else SawBench(halfWidth,halfDepth,stage);
                }
                if(store) for(int i=0;i<vertices.Count;i++) vertices[i]+=new Vector3(-.4f,0,.46f);
                return Join(label);
            }
            if(kind==Kind.Quarry && stage>0) return QuarryWorks(stage);
            bool wind=kind==Kind.Windmill;
            bool open=OpenBay(kind);
            float w=wind ? .77f : 1.17f;
            float d=.76f;
            float eave=wind ? 1.97f : 1.59f;
            float rise=wind ? .64f : .81f;
            Color paint=Red;
            Color roof=wind ? Slate : Dye(0x755745);
            if(kind==Kind.Kiln) { eave=1.28f; rise=.55f; paint=Bark; roof=Slate; }
            if(kind==Kind.School) { eave=SchoolEave; rise=SchoolRise; roof=Dye(0x405e72); }
            if(kind==Kind.Carpenter) { paint=Ochre; roof=Slate; rise=.72f; }
            if(kind==Kind.HaulingPost) { paint=Dye(0x446172); roof=Tar; eave=1.28f; rise=.51f; }
            if(kind==Kind.Tavern) { paint=Dye(0x992d21); roof=Dye(0x74332d); eave=1.78f; rise=1.03f; w=1.27f; }
            if(kind==Kind.Forager) return BerryStall(stage,label);
            if(kind==Kind.Forester) { paint=Spruce; roof=Dye(0x694331); eave=1.48f; rise=1.04f; w=1.02f; }
            // Match the hall's stakes, sill and frame to the completed shell.
            if(kind==Kind.Hall)
            {
                w=OriginalSpan*.5f;
                d=OriginalCentre-HallSill;
            }
            Mesh JoinStage()
            {
                if(kind==Kind.Hall)
                    for(int i=0;i<vertices.Count;i++)
                        vertices[i]=HallPoint(vertices[i]+Vector3.forward*(OriginalCentre-Centre));
                return Join(label);
            }
            if(stage==0)
            {
                for(int i=-1;i<=1;i+=2)
                for(int j=-1;j<=1;j+=2)
                {
                    Block(i*w,.16f,Centre+j*d,.062f,.34f,.062f,Weather(Pine));
                    Block(i*w,.29f,Centre+j*d,.067f,.05f,.067f,Red);
                    Beam(new Vector3(i*w,.14f,Centre+j*d),new Vector3(j*w,.14f,Centre-i*d),.014f,Heart);
                }
                return JoinStage();
            }
            Sill(w,d);
            if(stage==1) return JoinStage();
            int firstPost=vertices.Count;
            void ShapeFrame()
            {
                if(!wind) return;
                for(int i=firstPost;i<vertices.Count;i++)
                {
                    var v=vertices[i];
                    v.x*=Lerp(1.16f,.86f,InverseLerp(.25f,eave,v.y));
                    vertices[i]=v;
                }
            }
            Frame(w,d,eave,rise,stage==2 ? Pine : open ? Weather(Pine) : Trim);
            if(stage==2) { ShapeFrame(); return JoinStage(); }
            Cladding(w,d,eave,rise,paint,open);
            if(stage==3)
            {
                for(int side=-1;side<=1;side+=2)
                for(int i=1;i<=3;i++)
                    Block(w*side*i/4,eave+rise*(1-i*.25f)+.05f,Centre,.079f,.052f,d*2+.18f,Pine);
                ShapeFrame();
                return JoinStage();
            }
            Shingles(w,d,eave,rise,roof,open ? Heart : Trim,kind==Kind.Tavern);
            RearElevation(kind,w,Centre+d);
            if(kind==Kind.Carpenter) JoinersBench();
            if(kind==Kind.HaulingPost) LoadingBay();
            if(kind==Kind.Tavern) InnFront();
            if(kind==Kind.Forester) SaplingBeds();
            if(kind==Kind.Kiln) CharcoalKiln();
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
            // Paired knee braces under the tie beam, clear of the loft pane.
            if(!wind && w>.9f)
            {
                for(int side=-1;side<=1;side+=2)
                for(int end=-1;end<=1;end+=2)
                {
                    float z=Centre+end*(d+.078f);
                    Beam(new Vector3(side*w*.78f,eave-.035f,z),
                        new Vector3(side*w*.3f,eave+rise*.655f,z),.053f,open ? Heart : Trim);
                    Block(side*w*.78f,eave-.035f,z+end*.034f,.038f,.038f,.023f,Iron);
                }
            }
            if(kind==Kind.School) SchoolTower(eave+rise,roof);
            if(wind)
            {
                ShapeFrame();
                Block(0,1.96f,-.36f,.43f,.48f,.23f,Bark);
                Log(new Vector3(0,1.96f,-.48f),new Vector3(0,1.96f,-.529f),.184f,Iron,Ochre);
                for(int side=-1;side<=1;side+=2)
                for(int end=-1;end<=1;end+=2)
                    Beam(new Vector3(side*.78f,1.19f,Centre+end*.64f),
                        new Vector3(side*1.012f,1.44f,Centre+end*.64f),.065f,Bark);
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
                Post(i*.263f,ridge+.48f,Centre+j*.263f,.084f,.51f,.084f,Trim);
            }
            Block(0,ridge+.746f,Centre,.79f,.075f,.79f,Trim);
            for(int side=-1;side<=1;side+=2)
            {
                // Keep the dark recess until the working scholar lights it.
                Block(0,ridge+.49f,Centre+side*.274f,.035f,.459f,.028f,Trim);
                Block(side*.274f,ridge+.49f,Centre,.028f,.459f,.035f,Trim);
            }
            HipRoof(ridge+.8f,slate,.445f,.445f,.415f,5);
            Block(0,ridge+1.26f,Centre,.055f,.19f,.055f,Iron);
            Nodule(new Vector3(0,ridge+1.39f,Centre),Vector3.one*.081f,Gold);
        }

        internal Mesh StudyLantern()
        {
            // The solid shader treats alpha .2 as self-lit even in deep shade.
            Block(0,0,0,.525f,.45f,.525f,new Color(1,.65f,.14f,.2f));
            Block(0,0,0,.531f,.27f,.531f,new Color(1,.87f,.49f,.2f));
            return Join("Study lantern");
        }

        // Lay shakes from the ridge outwards. The raised toe of each shake
        // covers the head of the next, with half-width starts on alternate rows.
        void WorkshopRoof(float w,float d,float ridge,float peak,float left,float right,Color trim,bool moss,bool greenShingles=false)
        {
            for(int side=-1;side<=1;side+=2)
            {
                float run=w-side*ridge,fall=peak-(side<0 ? left : right);
                var slope=Quaternion.Euler(0,0,-side*Atan2(fall,run)*Rad2Deg);
                Vector3 Point(float t,float lift,float z) =>
                    new Vector3(ridge,peak,z)+slope*new Vector3(side*t,lift,0);
                float length=Sqrt(run*run+fall*fall)+.138f;
                int rows=RoundToInt(length/.216f);
                float step=length/rows;
                Board(Point(length/2,.017f,Centre),new(length,.062f,2*d+.272f),Tar,slope);
                for(int end=-1;end<=1;end+=2)
                    Board(Point(length/2,.014f,Centre+end*(d+.144f)),new(length+.04f,.126f,.079f),trim,slope);
                for(int row=0;row<rows;row++)
                {
                    float span=(2*d+.35f)/7;
                    for(int i=0;i<7+row%2;i++)
                    {
                        float start=Max(0,i-.5f*(row%2)),stop=Min(7,i+1-.5f*(row%2));
                        float z=Centre+((start+stop)/2-3.5f)*span;
                        float t=(row+.5f)*step;
                        Color tile=greenShingles ? Color.Lerp(Dye(0x374824),Dye(0x839246),Roll()) :
                            Color.Lerp(Dye(0x51362e),Dye(0x996546),.14f+Roll()*.76f);
                        var pitch=slope*Quaternion.Euler(0,0,side*16);
                        float width=step+.048f+.016f*Roll(),depthZ=(stop-start)*span-.015f;
                        var centre=Point(t,.093f+.013f*Roll(),z);
                        Board(centre,new(width,.062f,depthZ),tile,pitch);
                        // Dark end grain defines the overlap even on the sunlit slope.
                        Board(centre+pitch*new Vector3(side*width*.5f,0,0),new(.006f,.065f,depthZ),tile*.47f,pitch);
                        Board(centre+pitch*new Vector3(0,0,depthZ*.5f),new(width,.062f,.005f),tile*.56f,pitch);
                    }
                }
                if(!moss || side>0) continue;
                // Broken mats hug the damp edge and trail off below the ridge.
                for(int i=0;i<48;i++)
                {
                    float t=(i%24+1)*length/25;
                    float z=Centre+(i<24 ? -.59f+.24f*Sin(t*2.7f) : .42f-.36f*Sin(t*3.1f));
                    z+=.196f*(Roll()-.5f);
                    if(Abs(z-Centre)>d || (i>=24 && t>1.5f) || Roll()<.15f) continue;
                    Color green=Color.Lerp(Dye(0x46511d),Dye(0x99952d),Roll());
                    Nodule(Point(t,.146f,z),new(.09f+Roll()*.093f,.043f,.054f+.104f*Roll()),green,slope);
                    for(int j=0;j<7;j++)
                    {
                        var root=Point(t+.18f*(Roll()-.5f),.174f,z+.178f*(Roll()-.5f));
                        Beam(root,root+new Vector3(.084f*(Roll()-.5f),.035f+Roll()*.084f,.064f*(Roll()-.5f)),
                            .018f,green*(.8f+.64f*Roll()));
                    }
                }
            }
            float depth=(2*d+.39f)/7;
            for(int i=-3;i<=3;i++)
            {
                var cap=new Vector3(ridge,peak+.116f,Centre+i*depth);
                Log(cap-Vector3.forward*(depth*.49f),cap+Vector3.forward*(depth*.49f),.104f,Weather(Dye(0x684338)),trim);
            }
        }

        Mesh Bakehouse(int stage,string label,bool greenShingles)
        {
            // Reserve the left third of the original plot for the outside oven.
            const float w=.91f,d=.73f,eave=1.62f,rise=.77f,front=Centre-d;
            if(stage==0) Stakes(w,d);
            else Sill(w,d);
            if(stage>=2) Frame(w,d,eave,rise,stage==2 ? Pine : Trim);
            if(stage>=3)
            {
                for(int end=-1;end<=1;end+=2)
                {
                    for(int i=-8;i<=8;i++)
                    {
                        float x=i*.106f;
                        float top=eave+rise*(1-Abs(x)/w);
                        if(end<0 && i>=-7 && i<=1)
                        {
                            Block(x,.433f,front,.103f,.386f,.06f,Weather(Ochre));
                            Block(x,(top+1.35f)/2,front,.103f,top-1.35f,.06f,Weather(Ochre));
                            continue;
                        }
                        Block(x,(top+.24f)/2,Centre+end*d,.103f,top-.24f,.06f,Weather(Ochre));
                        Block(x-.05f,(top+.24f)/2,Centre+end*(d+.034f),.015f,top-.24f,.017f,Weather(Ochre));
                    }
                    for(int i=-6;i<=6;i++)
                        Block(w*end,.926f,Centre+i*.111f,.06f,1.38f,.108f,Weather(Ochre));
                }
            }
            if(stage>=4)
            {
                WorkshopRoof(w,d,0,eave+rise,eave,eave,Trim,false,greenShingles);
                Window(new(0,1.91f,front-.047f),0,.57f);
                Window(new(0,.94f,Centre+d+.052f),180,.95f);
                Window(new(w+.05f,1,Centre),-90,.74f);
                // Set the back of the serving hatch inside the front wall.
                Block(-.319f,.992f,front+.061f,1.03f,.765f,.045f,Dye(0x321f18));
                Block(-.319f,.638f,front+.054f,1.024f,.063f,.26f,Tar);
                Block(-.319f,1.36f,front+.042f,1.048f,.098f,.297f,Heart);
                foreach(float jamb in new[]{-.804f,.164f})
                    Block(jamb,1,front+.035f,.069f,.738f,.278f,Weather(Heart));
                // Carved ears of wheat above the loft.
                for(int i=-1;i<=1;i++)
                {
                    var stem=new Vector3(0,2.117f,front-.048f);
                    var tip=stem+new Vector3(i*.107f,.176f-.043f*Abs(i),0);
                    Beam(stem,tip,.012f,Heart);
                    Nodule(tip,new(.029f,.061f,.019f),Gold,false,-i*34);
                }
                // Recessed right door, keeping the gate tile clear.
                Block(.537f,.825f,front-.054f,.64f,1.23f,.077f,Trim);
                Block(.537f,.78f,front-.103f,.522f,1.132f,.041f,Tar);
                for(int i=-2;i<=2;i++)
                    Block(.537f+i*.096f,.797f,front-.132f,.093f,1.074f,.033f,Weather(Bark));
                foreach(float y in new[]{.458f,1.144f})
                {
                    Block(.66f,y,front-.166f,.304f,.051f,.029f,Iron);
                    Block(.79f,y,front-.17f,.042f,.102f,.035f,Iron);
                    for(int i=0;i<3;i++) Block(.545f+i*.104f,y,front-.185f,.019f,.019f,.015f,Slate);
                }
                Block(.368f,.772f,front-.161f,.065f,.115f,.028f,Iron);
                Nodule(new(.368f,.772f,front-.195f),new(.038f,.04f,.035f),Gold);
                Block(.537f,1.435f,front-.099f,.711f,.088f,.148f,Trim);
                for(int side=-1;side<=1;side+=2)
                    SplitStone(side*w,.207f,front,.189f,.282f,.21f,Weather(Stone));
                SplitStone(.537f,.119f,front-.222f,.68f,.171f,.347f,Stone);
                // Canvas panels share a pitched rail. The hanging edge is scalloped.
                Color blue=Dye(0x416993);
                for(int i=-3;i<=3;i++)
                {
                    float x=-.349f+i*.154f;
                    var dye=Weather(blue);
                    Board(new(x,1.409f,front-.22f),new(.151f,.041f,.365f),dye,Quaternion.Euler(-18,0,0));
                    Block(x,1.312f,front-.393f,.153f,.098f,.035f,dye);
                    Nodule(new(x,1.266f,front-.394f),new(.076f,.037f,.019f),dye);
                    Beam(new(x-.076f,1.485f,front-.048f),new(x-.076f,1.37f,front-.394f),.012f,Dye(0x97b1c2));
                }
                foreach(float x in new[]{-.804f,.105f})
                {
                    Beam(new(x,1.064f,front-.067f),new(x,1.336f,front-.367f),.063f,Heart);
                    Beam(new(x,1.431f,front-.053f),new(x,1.319f,front-.383f),.051f,Heart);
                    Block(x,1.212f,front-.084f,.073f,.38f,.072f,Heart);
                    float support=x<0 ? -.694f : .054f;
                    Beam(new(support,.397f,front-.051f),new(support,.607f,front-.295f),.073f,Bark);
                    Block(support,.556f,front-.199f,.089f,.089f,.336f,Weather(Heart));
                }
                // Keep the ledge between the hatch jambs, clear of the arch and doorway.
                for(int board=0;board<2;board++)
                    Block(-.32f,.635f,front-.125f-.163f*board,.948f,.072f,.16f,Weather(Heart)*.83f);
                Block(-.32f,.625f,front-.367f,.955f,.051f,.029f,Bark);
            }
            for(int i=0;i<vertices.Count;i++) vertices[i]+=Vector3.right*.26f;
            if(stage>=1) BakeOven(stage);
            var mesh=Join(label);
            if(stage>=3)
            {
                // Split after Join so the curved normals include all the dome faces.
                var masonry=triangles.GetRange(masonryStart,triangles.Count-masonryStart);
                triangles.RemoveRange(masonryStart,masonry.Count);
                mesh.subMeshCount=2;
                mesh.SetTriangles(triangles,0);
                mesh.SetTriangles(masonry,1);
            }
            return mesh;
        }

        int masonryStart;

        const float Mouth=.226f, ArchSpring=.636f, Cutout=Mouth+.016f;

        // A tapered solid between two radii. Each joint follows a radius so
        // neighbouring stones meet at the inside and outside of the bend.
        void MasonryWedge(Vector3 origin,Quaternion turn,float a,float b,float inner,float outer,
            float front,float back,Color tint)
        {
            Vector3 Corner(float angle,float radius,float z) =>
                origin+turn*new Vector3(-Cos(angle)*radius,Sin(angle)*radius,z);
            var p=Corner(a,inner,front);
            var q=Corner(b,inner,front);
            var r=Corner(b,outer,front);
            var t=Corner(a,outer,front);
            var d=turn*Vector3.forward*(back-front);
            void Face(Vector3 v0,Vector3 v1,Vector3 v2,Vector3 v3)
            {
                int n=vertices.Count;
                vertices.Add(v0); vertices.Add(v1); vertices.Add(v2); vertices.Add(v3);
                for(int k=0;k<4;k++) colours.Add(tint);
                triangles.Add(n); triangles.Add(n+1); triangles.Add(n+2);
                triangles.Add(n); triangles.Add(n+2); triangles.Add(n+3);
            }
            Face(p,t,r,q);
            Face(p+d,q+d,r+d,t+d);
            Face(p,q,q+d,p+d);
            Face(t,t+d,r+d,r);
            Face(p,p+d,t+d,t);
            Face(q,r,r+d,q+d);
        }

        void BakeOven(int stage)
        {
            const float x=OvenX;
            var brick=Dye(0xa34b32);
            var plinth=new Vector3(x,0,.105f);
            var horizontal=Quaternion.Euler(-90,0,0);
            Log(plinth+Vector3.up*.015f,plinth+Vector3.up*.415f,.489f,Dye(0x584941),Stone);
            for(int layer=0;layer<2;layer++)
            for(int i=0;i<12;i++)
            {
                float a=(i+.5f*layer)*PI/6;
                MasonryWedge(plinth,horizontal,a+.009f,a+PI/6-.009f,.397f,.506f,
                    .016f+layer*.204f,.211f+layer*.204f,Weather(Dye(0xa78a70)));
            }
            if(stage<3) return;
            // Keep the outside stack in the masonry material. The timber material
            // projects an eave shadow even beyond the edge of the roof.
            masonryStart=triangles.Count;
            OvenShell();
            for(int row=0;row<(stage==3 ? 2 : 10);row++)
            {
                float width=row==0 ? .356f : row==1 ? .338f : .308f;
                float y=OvenFlue.y-.124f-(9.5f-row)*.116f;
                int count=row%2==0 ? 2 : 3;
                Block(OvenFlue.x,y,OvenFlue.z,width-.015f,.117f,width-.015f,Dye(0x653c32));
                for(int face=0;face<4;face++)
                for(int i=0;i<count;i++)
                {
                    var r=Quaternion.Euler(0,90*face,0);
                    var centre=new Vector3(OvenFlue.x,y,OvenFlue.z);
                    float span=(width-.042f)/count;
                    Board(centre+r*new Vector3((i-(count-1)*.5f)*span+.021f,0,width*.5f-.021f),
                        new(span-.006f,.109f,.042f),Weather(brick),r);
                }
            }
            if(stage==4) ChimneyCap(OvenFlue,.38f,.38f,brick);
            if(stage<4) return;

            // The arch returns into the dome. Its inner faces mask the fire as
            // the camera turns, leaving a clear floor in front of the coals.
            var archCentre=new Vector3(x,ArchSpring,0);
            var lining=Dye(0x512d23);
            Block(x,.65f,.115f,.52f,.477f,.057f,Dye(0x241413));
            const int wedges=11;
            for(int i=0;i<wedges;i++)
            {
                float a=i*PI/wedges,b=(i+1)*PI/wedges;
                MasonryWedge(archCentre,Quaternion.identity,a,b,Mouth+.004f,.302f,-.477f,.095f,lining);
                MasonryWedge(archCentre,Quaternion.identity,a+.009f,b-.009f,Mouth,.324f,-.493f,-.379f,Weather(brick));
            }
            for(int side=-1;side<=1;side+=2)
            {
                Block(x+side*(Mouth+.04f),(.42f+ArchSpring)/2,-.191f,.072f,ArchSpring-.42f,.572f,lining);
                for(int row=0;row<2;row++)
                    Block(x+side*(Mouth+.049f),.477f+.105f*row,-.436f,.098f,.098f,.114f,Weather(brick));
            }
            // One continuous sill under the jambs. The floor butts into its back edge.
            for(int i=-1;i<=1;i++)
                Block(x+i*.154f,.424f,-.158f,.152f,.052f,.5f,Weather(Dye(0x634737)));
            Block(x,.35f,-.404f,.586f,.1f,.153f,Stone);
            SplitStone(x,.412f,-.498f,.676f,.076f,.18f,Slate);
        }

        // Each ring omits the part inside the arched mouth. Above the opening
        // the clay rounds into a continuous shoulder under the first brick.
        void OvenShell()
        {
            const int sides=32;
            void Ring(float y,float rx,float rz,float opening,float shift)
            {
                float angle=Asin(opening/rx);
                int start=vertices.Count;
                for(int i=0;i<=sides;i++)
                {
                    float a=Lerp(angle,2*PI-angle,i/(float)sides);
                    vertices.Add(new Vector3(Lerp(OvenX,OvenFlue.x,shift)+rx*Sin(a),y,
                        Lerp(.111f,OvenFlue.z,shift)-rz*Cos(a)));
                    colours.Add(Color.Lerp(Dye(0xac805e),Dye(0xe5bd94),InverseLerp(.4f,1.15f,y)));
                    if(i==0 || y<=.4f) continue;
                    int b=start+i,a0=b-sides-1;
                    triangles.Add(a0-1); triangles.Add(b-1); triangles.Add(a0);
                    triangles.Add(a0); triangles.Add(b-1); triangles.Add(b);
                }
            }
            Ring(.399f,.471f,.493f,Cutout,0);
            Ring(.52f,.474f,.496f,Cutout,0);
            for(int i=0;i<=8;i++)
            {
                float angle=i*PI/16;
                float y=ArchSpring+Cutout*Sin(angle);
                float scale=Sqrt(1-Pow((y-.467f)/.735f,2));
                Ring(y,.474f*scale,.496f*scale,Max(0,Cutout*Cos(angle)),0);
            }
            Ring(.988f,.338f,.352f,0,.15f);
            Ring(1.079f,.298f,.305f,0,.54f);
            Ring(1.166f,.259f,.259f,0,1);
            Ring(1.183f,.248f,.248f,0,1);
            int centre=vertices.Count;
            vertices.Add(new Vector3(OvenFlue.x,1.183f,OvenFlue.z));
            colours.Add(Dye(0xe5bd94));
            for(int i=1;i<=sides;i++)
            {
                triangles.Add(centre);
                triangles.Add(centre-i);
                triangles.Add(centre-i-1);
            }
        }

        internal Mesh OvenEmbers()
        {
            for(int i=-5;i<=5;i++)
            {
                var ember=Color.Lerp(Dye(0xb22a0e),Dye(0xff982f),Roll());
                ember.a=.2f;
                Nodule(new(i*.036f,.467f,-.085f+Roll()*.069f),new(.031f,.014f+Roll()*.021f,.034f),ember);
            }
            return Join("Banked oven coals");
        }

        Mesh TimberLodge(int stage,string label)
        {
            const float w=1.09f,d=.635f,left=1.08f,right=1.435f,peak=1.77f,ridge=.56f;
            const float postBase=.31f;
            float Height(float x) => x<ridge ? Lerp(left,peak,(x+w)/(ridge+w)) : Lerp(peak,right,(x-ridge)/(w-ridge));
            var wood=Dye(0xa26230);
            if(stage==0) Stakes(w,d);
            else
            {
                for(int i=-7;i<=7;i++)
                    Block(i*.145f,.194f,Centre,.142f,.105f,2*d+.02f,Weather(Bark));
                for(int end=-1;end<=1;end+=2)
                foreach(float x in new[]{-w,ridge,w})
                {
                    float z=Centre+d*end;
                    SplitStone(x,postBase,z,.246f,postBase,.248f,Weather(Stone));
                    if(stage<2) continue;
                    float h=Height(x);
                    Post(x,(h+postBase)/2,z,.149f,h-postBase,.149f,Weather(wood));
                    float dir=x==w ? -1 : 1;
                    Beam(new(x,h-.346f,z),new(x,h,z-end*.322f),.101f,wood);
                    if(x<0) Beam(new(x,h-.29f,z),new(x+.265f,Height(x+.265f),z),.091f,wood);
                    else Beam(new(x,right-.306f,z),new(x+dir*.247f,right,z),.106f,wood);
                }
            }
            if(stage>=2)
            {
                for(int end=-1;end<=1;end+=2)
                {
                    float z=Centre+d*end;
                    Block((ridge+w)/2,right,z,w-ridge+.15f,.151f,.142f,wood);
                    for(int i=0;i<=4;i++)
                        Beam(new(w*end,Height(w*end),Centre+d*(i*.5f-1)),
                            new(ridge,peak,Centre+d*(i*.5f-1)),.101f,wood);
                }
                foreach(float x in new[]{-w,ridge,w})
                    Block(x,Height(x),Centre,.113f,.124f,2*d+.38f,wood);
            }
            if(stage>=3)
            {
                for(int i=-9;i<=9;i++)
                {
                    float h=Height(i*.113f)-.25f;
                    Block(i*.113f,.25f+h/2,Centre+d,.111f,h,.072f,Weather(Bark));
                }
                for(int i=0;i<8;i++)
                    Block(-w,(left+.25f)/2,Centre+(i-3.5f)*d/4,.073f,left-.25f,d/4-.003f,Weather(Bark));
            }
            if(stage>=4)
            {
                WorkshopRoof(w,d,ridge,peak,left,right,wood,true);
                // Stops flank the live six-log bottom row, with the block outside it.
                foreach(float x in new[]{-.869f,.489f})
                {
                    Block(x,.308f,-.044f,.082f,.122f,.945f,Heart);
                    foreach(float z in new[]{-.414f,.303f})
                    {
                        Post(x,.485f,z,.069f,.54f,.068f,Heart);
                        Block(x,.674f,z,.078f,.044f,.079f,Iron);
                    }
                }
                ChoppingBlock();
            }
            return Join(label);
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

        void ChoppingBlock()
        {
            var stump=new Vector3(.836f,.245f,-.448f);
            SplitStone(stump.x,stump.y,stump.z,.49f,stump.y,.49f,Weather(Stone));
            Log(stump,stump+Vector3.up*.434f,.24f,Bark,Heart,.932f);
            Log(stump+Vector3.up*.341f,stump+Vector3.up*.376f,.236f,Iron,Iron);
            for(int i=1;i<=3;i++)
                Log(stump+Vector3.up*(.433f+i*.001f),stump+Vector3.up*(.434f+i*.001f),.205f-i*.045f,Heart,i==2 ? Pine : Heart);
            var head=stump+new Vector3(-.064f,.52f,0);
            var grip=head+new Vector3(.461f,.226f,.047f);
            Log(head-Vector3.right*.06f,grip,.027f,Heart,Pine,.91f);
            var tilt=Quaternion.Euler(0,0,24);
            Board(head,new(.11f,.118f,.066f),Iron,tilt);
            Board(head+tilt*Vector3.down*.068f,new(.154f,.056f,.032f),Slate,tilt);
            Board(head+tilt*Vector3.down*.093f,new(.154f,.014f,.02f),Ash,tilt);
        }

        internal Mesh MillAxle(int bank,int extra)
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
            for(int i=0;i<vertices.Count;i++) vertices[i]+=Vector3.right*(bank*extra);
            Log(new Vector3(bank*.8f,.65f,Centre),new Vector3(bank*(2.85f+extra),.65f,Centre),.08f,Iron,Iron);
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
            Block(0,0,0,.058f,.729f,.094f,Dye(0xb4bbb5));
            for(int side=-1;side<=1;side+=2)
            {
                Block(0,.369f*side,0,.093f,.083f,.54f,Iron);
                Block(0,0,.232f*side,.052f,.757f,.043f,Ochre);
                Block(0,.369f,.234f*side,.105f,.057f,.079f,Gold);
            }
            for(int i=-5;i<=5;i++)
                Board(new Vector3(.032f,i*.052f,0),new Vector3(.047f,.047f,.092f),Iron,Quaternion.Euler(0,0,45));
            return Join("Saw teeth");
        }

        internal static readonly Vector3 FeedPivot=new(.48f,.25f,-.5f);
        internal static readonly Vector3 FeedHandle=Vector3.up*.39f;
        internal Mesh FeedLever()
        {
            Log(Vector3.zero,FeedHandle,.027f,Iron,Slate);
            Log(Vector3.left*.084f,Vector3.right*.084f,.052f,Slate,Ochre);
            Log(FeedHandle+Vector3.left*.195f,FeedHandle+Vector3.right*.195f,.028f,Heart,Pine);
            for(int side=-1;side<=1;side+=2)
                Log(FeedHandle+Vector3.right*(.064f*side),FeedHandle+Vector3.right*(.161f*side),.032f,Bark,Ochre);
            return Join("Log feed lever");
        }

        internal Mesh Treadle()
        {
            Block(0,0,-.29f,.16f,.054f,.6f,Weather(Pine));
            Block(0,.265f,-.53f,.042f,.53f,.043f,Iron);
            return Join("Foot lever");
        }
    }
}
