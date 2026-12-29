using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        static readonly Color Bark=Dye(0x65402c), Heart=Dye(0xe4b775), Ash=Dye(0x94816b),
            Ochre=Dye(0xd38c37), Spruce=Dye(0x355d50), Slate=Dye(0x4b5155);
        internal static readonly Vector3 OvenFlue=new(.73f,2.38f,.76f);
        const float Centre=.5f;

        void Beam(Vector3 a,Vector3 b,float size,Color tone)
        {
            var axis=b-a;
            Board((a+b)*.5f,new Vector3(size,size,axis.magnitude),tone,
                Quaternion.FromToRotation(Vector3.forward,axis));
        }

        // Separate end grain from the bark, including on the exposed log pile.
        void Log(Vector3 a,Vector3 b,float radius,Color bark,Color end,float taper=1)
        {
            var axis=(b-a).normalized;
            var u=Vector3.Cross(axis,Abs(axis.y)>.9f ? Vector3.right : Vector3.up).normalized*radius;
            var v=Vector3.Cross(axis,u);
            Vector3 Rim(int i)=>u*Cos(i*PI/5)+v*Sin(i*PI/5);
            void Triangle(Vector3 p,Vector3 q,Vector3 r,Color dye)
            {
                int n=vertices.Count;
                vertices.Add(p); vertices.Add(q); vertices.Add(r);
                for(int i=0;i<3;i++) { triangles.Add(n+i); colours.Add(dye); }
            }
            for(int i=0;i<10;i++)
            {
                var p=Rim(i); var q=Rim(i+1);
                var wood=Weather(bark);
                Triangle(a+p,a+q,b+q*taper,wood); Triangle(a+p,b+q*taper,b+p*taper,wood);
                Triangle(a,a+q,a+p,end); Triangle(b,b+p*taper,b+q*taper,end);
            }
        }

        // Plane the corners off heavy uprights. Keep the same section at
        // the joints so existing braces, straps and sill plates still fit.
        void Post(float x,float y,float z,float w,float h,float d,Color tint)
        {
            if(installation!=null)
            {
                Block(x,y,z,w,h,d,tint);
                return;
            }
            float a=w*.5f,b=d*.5f,cut=Min(w,d)*.17f;
            Vector3 foot=new(x,y-h*.5f,z),top=foot+Vector3.up*h;
            Vector3 Corner(int i) => (i%8) switch
            {
                0=>new(-a+cut,0,-b), 1=>new(-a,0,-b+cut),
                2=>new(-a,0,b-cut), 3=>new(-a+cut,0,b),
                4=>new(a-cut,0,b), 5=>new(a,0,b-cut),
                6=>new(a,0,-b+cut), _=>new(a-cut,0,-b)
            };
            for(int i=0;i<8;i++)
            {
                var u=Corner(i); var v=Corner(i+1);
                int n=vertices.Count;
                vertices.Add(foot+u); vertices.Add(foot+v);
                vertices.Add(top+v); vertices.Add(top+u);
                colours.Add(tint*.76f); colours.Add(tint*.76f);
                colours.Add(tint); colours.Add(tint);
                triangles.Add(n); triangles.Add(n+1); triangles.Add(n+2);
                triangles.Add(n); triangles.Add(n+2); triangles.Add(n+3);
            }
            for(int end=0;end<2;end++)
            {
                int n=vertices.Count;
                for(int i=0;i<8;i++)
                {
                    vertices.Add((end==0 ? foot : top)+Corner(end==0 ? 7-i : i));
                    colours.Add(tint);
                    if(i>=2) { triangles.Add(n); triangles.Add(n+i-1); triangles.Add(n+i); }
                }
            }
        }

        // A stepped throat and four separate coping stones leave an open
        // flue at the smoke anchor. The cap stays within the former footprint.
        void ChimneyCap(Vector3 top,float width,float depth,Color stone)
        {
            float x=top.x,y=top.y,z=top.z;
            Block(x,y-.103f,z,width*.93f,.054f,depth*.93f,stone*.72f);
            Block(x,y-.068f,z,width,.045f,depth,stone);
            Block(x,y-.044f,z,width*.83f,.012f,depth*.83f,Dye(0x211c1a));
            for(int side=-1;side<=1;side+=2)
            {
                Block(x+side*width*.38f,y-.022f,z,width*.215f,.052f,depth*.96f,stone*1.12f);
                Block(x,y-.022f,z+side*depth*.38f,width*.52f,.052f,depth*.215f,stone*.88f);
            }
        }

        void Sill(float w,float d)
        {
            Block(0,.085f,Centre,2*w,.22f,2*d,Stone*.47f);
            for(int side=-1;side<=1;side+=2)
            for(int row=0;row<2;row++)
            {
                void Course(float length,bool front)
                {
                    float start=-length;
                    while(start<length-.01f)
                    {
                        float span=Min(length-start,.21f+.24f*Roll());
                        float along=start+span*.5f;
                        float high=.05f+.106f*row;
                        float depth=.08f+.04f*Roll();
                        if(front) Block(along,high,Centre+side*d,span-.016f,.092f,depth,Weather(Color.Lerp(Stone,Ash,Roll())));
                        else Block(side*w,high,Centre+along,depth,.092f,span-.016f,Weather(Color.Lerp(Stone,Ash,Roll())));
                        start+=span;
                    }
                }
                Course(w,true); Course(d,false);
            }
            for(int i=0;i<15;i++) Block((i-7)*w/7.5f,.219f,Centre,w/7.5f-.006f,.055f,2*d,Weather(Pine));
        }

        void Frame(float w,float d,float eave,float rise,Color wood)
        {
            for(int side=-1;side<=1;side+=2)
            {
                float x=w*side;
                Block(x,eave,Centre,.105f,.12f,2*d+.18f,wood);
                Block(0,eave,Centre+d*side,2*w,.11f,.102f,wood);
                for(int end=-1;end<=1;end+=2)
                {
                    float z=Centre+d*end;
                    Post(x,(eave+.21f)/2,z,.113f,eave-.21f,.113f,wood);
                    Beam(new Vector3(x,eave-.38f,z),new Vector3(x-side*.34f,eave,z),.07f,wood);
                    Beam(new Vector3(x,eave-.38f,z),new Vector3(x,eave,z-end*.35f),.065f,wood);
                }
                for(int i=-2;i<=2;i++)
                    Beam(new Vector3(x,eave,Centre+i*d/2),new Vector3(0,eave+rise,Centre+i*d/2),.075f,wood);
            }
            Block(0,eave+rise,Centre,.085f,.09f,2*d+.19f,wood);
        }

        void Shingles(float w,float d,float eave,float rise,Color roof,Color edging,bool splitShakes=false)
        {
            float length=Sqrt(w*w+rise*rise)+.14f;
            int rows=CeilToInt(length/.135f);
            float step=length/rows;
            for(int side=-1;side<=1;side+=2)
            {
                var r=Quaternion.Euler(0,0,-side*Atan2(rise,w)*Rad2Deg);
                void Tile(float t,float lift,float z,float width,float height,float depth,Color c) =>
                    Board(new Vector3(0,eave+rise,z)+r*new Vector3(t*side,lift,0),new Vector3(width,height,depth),c,r);
                // Pitch each shake off the backing so the lower edge laps
                // the next course. Reuse the six faces of the original tile.
                var pitch=r*Quaternion.Euler(0,0,side*8);
                Tile(length/2,.034f,Centre,length,.066f,2*d+.27f,Tar);
                for(int row=0;row<rows;row++)
                {
                    float z=Centre-d-.12f;
                    while(z<Centre+d+.11f)
                    {
                        float span=Min(Centre+d+.12f-z,.108f+Roll()*.067f);
                        float moss=PerlinNoise(row*.28f+side*7,12+z*2);
                        Color c=Color.Lerp(roof,Dye(0x798042),SmoothStep(0,.63f,InverseLerp(.46f,.81f,moss+.06f*Roll())));
                        float lift=.077f+.021f*Roll();
                        if(splitShakes)
                        {
                            // Expose the tar backing at the joints and catch light on each cut end.
                            Tile((row+.5f)*step,lift,z+span*.5f,step-.006f,.056f,span-.009f,Weather(c));
                            Tile((row+.91f)*step,lift+.028f,z+span*.5f,.011f,.008f,span-.015f,c*1.14f);
                        }
                        else Board(new Vector3(0,eave+rise,z+span*.5f)+
                            r*new Vector3((row+.5f)*step*side,lift,0),
                            new Vector3(step+.012f,.056f,Max(.004f,span-.006f)),Weather(c),pitch);
                        z+=span;
                    }
                }
                for(int end=-1;end<=1;end+=2)
                {
                    Tile(length/2,.046f,Centre+end*(d+.15f),length+.05f,.138f,.074f,edging);
                    Tile(length/2,.081f,Centre+end*(d+.19f),length+.06f,.022f,.017f,Weather(Pine));
                    for(int i=0;i<7;i++)
                        Tile((i+.5f)*length/7,.024f,Centre+end*(d+.193f),.025f,.025f,.016f,Iron);
                }
                Tile(length-.02f,-.008f,Centre,.086f,.11f,2*d+.34f,Weather(Bark));
                Tile(length+.019f,.029f,Centre,.025f,.045f,2*d+.32f,edging);
            }
            // Forged ridge straps at the two barge boards.
            for(int end=-1;end<=1;end+=2)
            {
                float z=Centre+end*(d+.135f);
                Log(new Vector3(0,eave+rise+.092f,z-.033f),new Vector3(0,eave+rise+.092f,z+.033f),.078f,Iron,Iron);
            }
            Log(new Vector3(0,eave+rise+.092f,Centre-d-.2f),new Vector3(0,eave+rise+.092f,Centre+d+.2f),.063f,Bark,Heart);
        }

        // The back wall is the positive Z gable even on the open sheds.
        // Set reliefs between the shutters, clear of the sill and rear path.
        void RearElevation(Kind kind,float halfWidth,float wall)
        {
            float face=wall+.074f;
            if(kind==Kind.FamilyCottage || kind==Kind.Tavern)
            {
                // A pair of planted boxes below the warm windows.
                for(int side=-1;side<=1;side+=2)
                {
                    float x=halfWidth*.67f*side;
                    Block(x,.46f,face,.56f,.127f,.18f,Bark);
                    Block(x,.51f,face,.59f,.044f,.2f,Heart);
                    for(int i=-2;i<=2;i++)
                    {
                        float u=x+i*.105f;
                        Block(u,.56f,face+.043f,.11f,.093f,.115f,Weather(Spruce));
                        Block(u,.61f,face+.086f,.065f,.069f,.069f,i%2==0 ? Gold : Trim);
                    }
                }
            }
            else if(kind==Kind.School || kind==Kind.HaulingPost || kind==Kind.Windmill)
            {
                // Compass rose, wagon wheel or millstone.
                bool compass=kind==Kind.School, stone=kind==Kind.Windmill;
                var hub=new Vector3(0,compass ? 1f : .76f,face);
                float radius=stone ? .273f : .36f;
                Log(hub-Vector3.forward*.066f,hub,radius,compass ? Blue : Bark,compass ? Trim : stone ? Stone : Tar);
                for(int i=0;i<12;i++)
                {
                    float a=i*PI/6;
                    var ray=new Vector3(Sin(a),Cos(a),0)*radius;
                    var centre=hub+Vector3.forward*.017f;
                    if(compass) Beam(centre,centre+ray*(i%3==0 ? .9f : .52f),i%3==0 ? .048f : .029f,Blue);
                    else if(!stone && i%2==0) Beam(centre,centre+ray,.045f,Heart);
                    else if(stone) Beam(centre+ray*.37f,centre+ray*.94f,.022f,Ash);
                }
                Log(hub,hub+Vector3.forward*.09f,.063f,Iron,Gold);
            }
            else if(kind==Kind.Carpenter || kind==Kind.Blacksmith || kind==Kind.Woodcutter)
            {
                // Tool handles hang from a pegged rail.
                Block(0,1.09f,face,.8f,.106f,.129f,Heart);
                for(int side=-1;side<=1;side+=2)
                {
                    float x=.18f*side;
                    Beam(new Vector3(x,.48f,face+.098f),new Vector3(x,1.22f,face+.098f),.065f,Pine);
                    Block(x,1.09f,face+.068f,.107f,.065f,.117f,Iron);
                    Block(x,1.21f,face+.095f,.27f,.119f,.092f,kind==Kind.Carpenter ? Bark : Iron);
                    if(kind==Kind.Woodcutter)
                        Block(x+.118f*side,1.2f,face+.095f,.068f,.198f,.096f,Ash);
                }
            }
            else if(kind==Kind.Forester || kind==Kind.Forager)
            {
                // Painted spruce or lingonberries, also visible on the little stall.
                bool fir=kind==Kind.Forester;
                Block(0,.76f,face,.428f,.61f,.101f,Heart);
                Block(0,.76f,face+.051f,.376f,.56f,.023f,fir ? Spruce : Trim);
                if(fir)
                {
                    Block(0,.735f,face+.078f,.043f,.43f,.04f,Trim);
                    for(int side=-1;side<=1;side+=2)
                    for(int row=0;row<3;row++)
                        Beam(new Vector3(0,.72f+.11f*row,face+.076f),
                            new Vector3(side*(.15f-.029f*row),.59f+.11f*row,face+.076f),.04f,Trim);
                }
                else
                {
                    for(int i=-1;i<=1;i++)
                    {
                        var berry=new Vector3(.092f*i,.653f+.108f*Abs(i),face+.06f);
                        Log(berry,berry+Vector3.forward*.056f,.068f,Red,Red);
                    }
                    for(int i=-1;i<=1;i+=2)
                        Beam(new Vector3(0,.837f,face+.081f),new Vector3(.11f*i,.936f,face+.081f),.071f,Spruce);
                }
            }
            else
            {
                // Vent the oven and kiln. Other stores have a timber loading hatch.
                bool vent=kind==Kind.Kiln || kind==Kind.Bakery;
                float width=kind==Kind.Fishery ? .52f : .74f;
                Block(0,.779f,face,width,.79f,.104f,vent ? Iron : Bark);
                if(vent)
                    for(int row=0;row<6;row++)
                        Board(new Vector3(0,.51f+row*.108f,face+.082f),new Vector3(width-.094f,.052f,.129f),
                            Ash,Quaternion.Euler(28,0,0));
                else
                {
                    for(int i=-2;i<=2;i++)
                        Block(i*width*.18f,.78f,face+.058f,width*.17f,.71f,.032f,Weather(Pine));
                    for(int i=-1;i<=1;i+=2)
                        Beam(new Vector3(i*width*.41f,.47f,face+.09f),new Vector3(0,1.07f,face+.09f),.055f,Bark);
                }
                Block(0,1.18f,face,width+.06f,.068f,.21f,Trim);
            }
        }

        void Cladding(float w,float d,float eave,float rise,Color paint,bool open,int sideBays=1,bool step=true,bool banked=false)
        {
            for(int side=-1;side<=1;side+=2)
            {
                int count=CeilToInt(w*2/.11f);
                float span=2*w/count;
                for(int i=0;i<count;i++)
                {
                    float x=(i+.5f)*span-w;
                    float top=eave+rise*(1-Abs(x)/w);
                    float bottom=open && side<0 ? eave : .23f;
                    Block(x,(top+bottom)/2,Centre+side*d,span-.002f,top-bottom,.051f,Weather(paint));
                    Block(x-span/2,(top+bottom)/2,Centre+side*(d+.03f),.016f,top-bottom,.02f,Weather(paint));
                }
                if(!open || side<0)
                {
                    int boards=sideBays==1 ? 14 : CeilToInt(2*d/.11f);
                    float pitch=2*d/boards;
                    for(int i=0;i<boards;i++)
                        Block(w*side,(eave+.23f)/2,Centre-d+(i+.5f)*pitch,.06f,eave-.23f,pitch-.005f,Weather(paint));
                    for(int bay=0;bay<(banked ? 1 : sideBays);bay++)
                        Window(new Vector3(side*(w+.046f),.83f,Centre-d+(2*bay+1)*d/sideBays),-90*side,.78f);
                }
                Block(0,eave-.07f,Centre+side*(d+.064f),2*w+.09f,.082f,.064f,open ? Pine : Trim);
                if((!open || side>0) && (!banked || side<0))
                {
                    for(int end=-1;end<=1;end+=2)
                    {
                        float x=w*.67f*end;
                        Window(new Vector3(x,.86f,Centre+side*(d+.05f)),side<0 ? 0 : 180,.75f);
                        if(w<.9f) continue;
                        for(int edge=-1;edge<=1;edge+=2)
                        {
                            float hinge=x+.253f*edge;
                            Block(hinge,.86f,Centre+side*(d+.063f),.114f,.449f,.04f,Weather(Spruce));
                            for(int i=-2;i<=2;i++)
                                Block(hinge,.86f+.077f*i,Centre+side*(d+.088f),.096f,.019f,.019f,Weather(Spruce));
                        }
                    }
                }
                if(rise>.56f) Window(new Vector3(0,eave+rise*.35f,Centre+side*(d+.042f)),side<0 ? 0 : 180,.54f);
            }
            if(open) return;
            float front=Centre-d-.07f;
            Block(0,.757f,front,.66f,1.08f,.1f,Trim);
            for(int i=-3;i<=3;i++)
                Block(.079f*i,.741f,front-.056f,.077f,1.015f,.04f,Weather(Spruce));
            for(int side=-1;side<=1;side+=2)
                Block(-.18f,.76f+side*.32f,front-.085f,.18f,.034f,.021f,Iron);
            Block(.18f,.72f,front-.103f,.051f,.08f,.052f,Gold);
            Board(new Vector3(0,1.33f,front-.09f),new Vector3(.81f,.065f,.32f),Bark,Quaternion.Euler(-12,0,0));
            Block(0,1.294f,front-.235f,.83f,.044f,.058f,Trim);
            if(step) Block(0,.103f,front-.125f,.77f,.18f,.32f,Stone);
        }
    }
}
