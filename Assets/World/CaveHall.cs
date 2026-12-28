using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        // Warm iron-rich shale gives way to colder, blue-green strata at depth.
        static readonly int[] Strata={0x8e7568,0x89758f,0x955d54,0x648890,0x557e73,0x525993};

        // Colour alpha marks polished crystal faces for the mine shader only.
        void Crystal(Vector3 foot,float width,float height,Color dye,float lean)
        {
            var turn=Quaternion.Euler(0,Roll()*360,lean);
            Vector3 Point(float radius,float h,int side) =>
                foot+turn*Radial(width*radius,height*h,side*PI/3);
            var peak=Point(0,1,0);
            for(int i=0;i<6;i++)
            {
                var a=Point(1,.69f,i);
                var b=Point(1,.69f,i+1);
                var tint=Color.Lerp(dye*.72f,dye*1.25f,Roll());
                tint.a=.25f;
                Facet(Point(.86f,0,i),a,b,Point(.86f,0,i+1),tint);
                var tip=Color.Lerp(dye,Color.white,i%3==0 ? .8f : .28f);
                tip.a=.1f;
                Facet(a,peak,peak,b,tip);
            }
        }

        internal Mesh MineSeam(int gem,Good ore)
        {
            Nodule(new(0,.18f,0),new(.70f,.47f,.63f),Slate,true);
            for(int i=0;i<8;i++)
            {
                float a=i*PI/4;
                Nodule(Radial(.59f,.075f,a),new(.19f,.11f+Roll()*.18f,.24f),Weather(Stone),true);
            }
            if(gem>=0)
            {
                var hue=ValleyWorld.GemColor(gem);
                Crystal(new(0,.52f,0),.21f,.9f,hue,12);
                for(int i=0;i<6;i++)
                    Crystal(Radial(.32f,.42f,i*PI/3),.12f,.28f+Roll()*.42f,hue,Roll()*44-22);
                return Join(GemMine.GemNames[gem]);
            }
            for(int i=0;i<9;i++)
            {
                var tint=ore==Good.Gold ? (i%2==0 ? Dye(0xffe890) : Dye(0xe7a526)) :
                    (i%3==0 ? Patina : i%2==0 ? Burnished : Copper);
                Nodule(Radial(.07f+.06f*i,.71f-.034f*i,i*2.4f),new(.21f,.19f,.18f),tint,true);
            }
            return Join(ore+" seam");
        }

        internal Mesh ShaftCover()
        {
            Stratum(Cut.Split,Vector3.zero,new(2.07f,1.02f,1.92f),Quaternion.identity,Dye(0x797470));
            for(int i=0;i<9;i++)
                Stratum(i%2==0 ? Cut.Wedge : Cut.Flake,Radial(.78f,0,i*PI/4.5f),
                    new(.27f+Roll()*.24f,.13f+Roll()*.19f,.33f),Quaternion.Euler(0,i*40,0),Slate);
            return Join("Fallen slab");
        }

        // Join only short stretches. Even in heavily fractured rock each
        // four-cell square stays below 16-bit indices and culls independently.
        internal const int MineChunk=4;
        internal Mesh MineRock(CaveTrail floor,int x0,int z0)
        {
            int depth=floor.Level;
            Color wall=Dye(Strata[depth]);
            Color dirt=Color.Lerp(Dye(0x958779),wall,.44f);
            for(int z=z0;z<z0+MineChunk;z++)
            for(int x=x0;x<x0+MineChunk;x++)
            {
                bool near=floor.Floor(x+1,z) || floor.Floor(x-1,z) || floor.Floor(x,z+1) || floor.Floor(x,z-1);
                bool edge=!floor.Floor(x+1,z) || !floor.Floor(x-1,z) || !floor.Floor(x,z+1) || !floor.Floor(x,z-1);
                var p=new Vector3(x,0,z);
                if(floor.Floor(x,z))
                {
                    if(floor.HasDown && x==floor.DownX && z==floor.DownZ) continue;
                    Facet(p+new Vector3(-.5f,0,-.5f),p+new Vector3(-.5f,0,.5f),
                          p+new Vector3(.5f,0,.5f),p+new Vector3(.5f,0,-.5f),dirt);
                    if(floor.HasDown)
                    {
                        // Pull the four inner grid corners back under the timbers.
                        for(int i=vertices.Count-4;i<vertices.Count;i++)
                        {
                            var v=vertices[i];
                            float dx=v.x-floor.DownX,dz=v.z-floor.DownZ;
                            if(Abs(dx)==.5f && Abs(dz)==.5f)
                                vertices[i]=v+new Vector3(.26f*dx,0,.26f*dz);
                        }
                    }
                    // Shared corner shading under stone and timber.
                    for(int i=vertices.Count-4;i<vertices.Count;i++)
                    {
                        var v=vertices[i];
                        int u=FloorToInt(v.x),w=FloorToInt(v.z);
                        bool clear=floor.Floor(u,w) && floor.Floor(u+1,w) && floor.Floor(u,w+1) && floor.Floor(u+1,w+1);
                        float shade=clear ? 1 : .53f;
                        if(Abs(v.x-floor.TrolleyX)<.85f && Abs(v.z-floor.UpZ)<1) shade*=.52f;
                        foreach(var d in floor.Deposits)
                            if(Abs(v.x-d.x)<1 && Abs(v.z-d.z)<1) shade*=.62f;
                        colours[i]=Color.Lerp(Color.black,dirt,shade);
                    }
                    if(edge || Roll()<.12f)
                    {
                        float r=edge ? .11f : .044f;
                        Board(p+new Vector3(Roll()-.5f,.01f,Roll()-.5f),new(2*r,r,1.3f*r),
                            Weather(wall),Quaternion.Euler(9,Roll()*180,6));
                    }
                    continue;
                }
                if(!near) continue;
                float h=.46f+PerlinNoise((x+50)*.29f,(z+50)*.29f)*1.6f+Roll()*.76f;
                var inward=floor.Floor(x+1,z) ? Vector3.right : floor.Floor(x-1,z) ? Vector3.left :
                    floor.Floor(x,z+1) ? Vector3.forward : Vector3.back;
                // Keep the cart and buffer visible behind the lip of the loading bay.
                float distance=Vector3.Distance(p,new Vector3(floor.TrolleyX,0,floor.UpZ));
                Ledge(p,h,wall,inward,distance<2.8f);
                if(depth==GemMine.Levels-1 && Abs(z-floor.DownZ)<6 && Abs(x-floor.DownX)<7)
                {
                    var ice=ValleyWorld.GemColor((x-z+60)%GemMine.GemNames.Length);
                    for(int i=-1;i<=1;i++)
                        Crystal(p+new Vector3(i*.28f,h*.82f,0),.19f,1.12f+Roll(),ice,18*i);
                }
            }
            return vertices.Count==0 ? null : Join("Quarried stone");
        }

        void PitLamp(Vector3 p)
        {
            // Tapered hood and shackle.
            Plate(.183f,.20f);
            Plate(.218f,.155f);
            Block(p.x,p.y+.265f,p.z,.07f,.085f,.07f,Iron);
            // Glass has a dedicated emissive channel, held inside an iron cage.
            void Plate(float dy,float size) => Block(p.x,p.y+dy,p.z,size,.044f,size,Iron);
            Plate(-.135f,.23f);
            Plate(.135f,.25f);
            Block(p.x,p.y,p.z,.17f,.25f,.17f,Glass);
            for(int i=0;i<4;i++)
                Block(p.x+(i%2==0 ? -.089f : .089f),p.y,p.z+(i<2 ? -.089f : .089f),.018f,.26f,.018f,Tar);
            Block(p.x,p.y+.19f,p.z,.11f,.07f,.11f,Tar);
        }

        void MinePortal(Vector3 p)
        {
            // A dark inset between three receding timber sets.
            Block(p.x,1.05f,p.z+.59f,1.91f,2.1f,.12f,Dye(0x080808));
            for(int frame=0;frame<3;frame++)
            {
                float z=p.z+.26f*frame;
                var wood=frame==0 ? Bark : Tar;
                Block(p.x,2.05f,z,2.31f,.24f,.24f,wood);
                for(int s=-1;s<=1;s+=2)
                {
                    float x=p.x+s*.88f;
                    Block(x,1,z,.23f,2,.22f,wood);
                    Beam(new(x,1.37f,z),new(x-s*.52f,1.95f,z),.14f,wood);
                    if(frame!=0) continue;
                    foreach(float y in new[]{.17f,1.73f,2.05f})
                    {
                        Block(x,y,z,.265f,.14f,.262f,Iron);
                        Block(x,y,z-.14f,.054f,.054f,.045f,Burnished);
                    }
                }
            }
            PitLamp(p+new Vector3(.57f,1.58f,-.21f));
            Block(p.x+.57f,1.88f,p.z-.21f,.04f,.16f,.04f,Iron);
            for(int i=-1;i<=1;i++) Block(p.x,.032f,p.z+i*.16f,1.54f,.071f,.146f,Weather(Heart));
        }

        // Shape the four worn corners before cutting the ends. Alpha selects
        // the grain direction for the side rails and cross pieces.
        void ShaftTimber(Vector3 a,Vector3 b,float width,float depth,Color timber)
        {
            var axis=(b-a).normalized;
            var across=Vector3.Cross(axis,Abs(axis.y)>.9f ? Vector3.forward : Vector3.up).normalized;
            var up=Vector3.Cross(axis,across);
            float channel=Abs(axis.y)>.9f ? .73f : Abs(axis.x)>.9f ? .79f : .85f;
            Vector3 Rim(int i)
            {
                float t=PI*.25f*(i+.5f);
                return (across*(width*Clamp(Cos(t)*1.76f,-1,1))+
                    up*(depth*Clamp(Sin(t)*1.76f,-1,1)))*.5f;
            }
            for(int i=0;i<8;i++)
            {
                var left=Rim(i);
                var right=Rim(i+1);
                var colour=Weather(timber);
                colour.a=channel;
                Facet(a+left,a+right,b+right,b+left,colour);
                Facet(a,a+right,a+left,a,colour);
                Facet(b,b+left,b+right,b,colour);
            }
        }

        internal Mesh Shaft()
        {
            var p=Vector3.zero;
            Block(p.x,-1.7f,p.z,1.7f,.06f,1.7f,Dye(0x090806));
            for(int s=-1;s<=1;s+=2)
            {
                // Darker boards with depth. Seat both sets beneath the rim.
                for(int i=0;i<8;i++)
                {
                    var lining=Color.Lerp(Bark,Dye(0x0e0b0a),.32f+i*.095f);
                    Block(p.x+.635f*s,-.106f-i*.21f,p.z,.11f,.204f,1.37f,lining);
                    Block(p.x,-.106f-i*.21f,p.z+.635f*s,1.17f,.204f,.11f,lining);
                }
                ShaftTimber(new(.698f*s,.048f,-.81f),new(.698f*s,.048f,.81f),.227f,.2f,Bark);
                ShaftTimber(new(-.59f,.048f,.698f*s),new(.59f,.048f,.698f*s),.227f,.2f,Heart);
                for(int end=-1;end<=1;end+=2)
                {
                    float x=p.x+.692f*s,z=p.z+.692f*end;
                    Block(x,.156f,z,.25f,.035f,.25f,Iron);
                    Block(x,.19f,z,.079f,.045f,.079f,Burnished);
                    Block(x,.049f,z+.113f*end,.16f,.19f,.032f,Iron);
                    Block(x+.113f*s,.049f,z,.032f,.19f,.16f,Iron);
                }
                // Recess the tops into the frame, with an iron strap across each mortise.
                float xRail=s*.355f;
                ShaftTimber(new(xRail,-1.69f,.12f),new(xRail,.265f,.445f),.117f,.124f,Pine);
                Block(xRail,.206f,.439f,.128f,.069f,.14f,Iron);
                Block(xRail,.067f,.527f,.133f,.115f,.183f,Iron);
                Log(new(xRail,.204f,.34f),new(xRail,.204f,.38f),.025f,Iron,Burnished);
            }
            for(int i=0;i<7;i++)
            {
                float y=.024f-i*.257f,z=.405f+(y-.025f)*.166f;
                ShaftTimber(new(-.395f,y,z),new(.395f,y,z),.097f,.074f,Color.Lerp(Heart,Tar,i*.11f));
                for(int side=-1;side<=1;side+=2)
                    Log(new(.352f*side,y,z-.072f),new(.352f*side,y,z-.047f),.018f,Tar,Iron);
            }
            return Join("Timber shaft");
        }

        void Trolley(Vector3 origin,Quaternion turn)
        {
            int first=vertices.Count;
            Block(0,.255f,0,.91f,.119f,1.14f,Tar);
            for(int i=0;i<3;i++)
            {
                float h=.33f+i*.155f;
                for(int side=-1;side<=1;side+=2)
                {
                    Block(side*.43f,h,0,.065f,.145f,1.12f,Weather(Pine));
                    Block(0,h,side*.525f,.8f,.145f,.065f,Weather(Bark));
                }
            }
            for(int side=-1;side<=1;side+=2)
            {
                Block(side*.44f,.72f,0,.09f,.082f,1.13f,Iron);
                for(int end=-1;end<=1;end+=2)
                {
                    Block(side*.475f,.495f,end*.43f,.04f,.46f,.088f,Tar);
                    for(int row=0;row<3;row++)
                        Block(side*.501f,.327f+row*.157f,end*.43f,.028f,.044f,.044f,Burnished);
                    Log(new(side*.32f,.18f,end*.38f),new(side*.46f,.18f,end*.38f),.17f,Iron,Slate);
                    Log(new(side*.455f,.18f,end*.38f),new(side*.49f,.18f,end*.38f),.126f,Tar,Iron);
                    Block(side*.51f,.18f,end*.38f,.045f,.084f,.084f,Burnished);
                }
            }
            Block(0,.49f,0,.8f,.18f,1,Slate);
            for(int i=0;i<7;i++)
                Stratum(i%2==0 ? Cut.Wedge : Cut.Drum,new(Roll()*.48f-.24f,.59f,Roll()*.68f-.34f),
                    new(.41f,.27f,.38f),Quaternion.Euler(0,Roll()*360,9),Weather(Stone));
            for(int n=first;n<vertices.Count;n++) vertices[n]=origin+turn*vertices[n];
        }

        // Sample both rails from one curve so bends share endpoints and gauge.
        void Track(Vector3 a,Vector3 b,Vector3 c,Vector3 d,ref float nextTie,bool siding=false)
        {
            Vector3 CentreAt(float t)
            {
                float u=1-t;
                return u*u*u*a+3*u*u*t*b+3*u*t*t*c+t*t*t*d;
            }
            Vector3 RightAt(float t)
            {
                float u=1-t;
                var tangent=u*u*(b-a)+2*u*t*(c-b)+t*t*(d-c);
                return Vector3.Cross(Vector3.up,tangent.normalized);
            }
            var prev=a;
            var right=RightAt(0);
            for(int k=1;k<=12;k++)
            {
                float t=k/12f;
                var point=CentreAt(t);
                var edge=RightAt(t);
                var delta=point-prev;
                var along=delta.normalized;
                var turn=Quaternion.LookRotation(along);
                var mid=(prev+point)*.5f;
                if(!siding || k>5)
                    Board(mid,new(1.34f,.038f,delta.magnitude+.024f),Weather(Dye(0x51483e)),turn);
                while(nextTie<delta.magnitude)
                {
                    var tie=prev+nextTie*along;
                    Board(tie+Vector3.up*.04f,new(1.2f,.073f,.175f),Weather(Dye(0xa67246)),turn);
                    for(int sign=-1;sign<=1;sign+=2)
                    {
                        var pin=tie+sign*.446f*right;
                        Block(pin.x,.085f,pin.z,.065f,.04f,.065f,Iron);
                        var chip=tie+sign*(.62f+.14f*Roll())*right;
                        Board(chip,new(.13f,.073f,.105f),Weather(Slate),Quaternion.Euler(10,Roll()*180,7));
                    }
                    nextTie+=.46f;
                }
                nextTie-=delta.magnitude;
                for(int sign=-1;sign<=1;sign+=2)
                {
                    var lift=Vector3.up*(siding ? .112f : .109f);
                    Beam(prev+lift+sign*.37f*right-along*.014f,point+lift+sign*.37f*edge+along*.014f,.073f,Dye(0xa89b88));
                }
                prev=point;
                right=edge;
            }
        }

        void Haulage(CaveTrail floor)
        {
            var path=floor.RoutePoints;
            Vector3 P(int i) => new(path[i].x,0,path[i].z);
            Vector3 Direction(int i) => (P(Min(path.Length-1,i+1))-P(Max(0,i-1))).normalized;
            float tie=.14f;
            for(int i=0;i<path.Length-1;i++)
            {
                var a=P(i);
                var b=P(i+1);
                if(i==path.Length-2) b-=1.42f*Direction(i+1);
                Track(a,a+Direction(i)*2,b-Direction(i+1)*2,b,ref tie);
            }

            // Branch backwards from the first length to the loaded wagon.
            var axis=Direction(0);
            var side=Vector3.right*Sign(floor.TrolleyX);
            var cart=P(0)+Vector3.right*floor.TrolleyX;
            // The switch shares the midpoint and tangent of the first cubic.
            var start=(P(0)+P(1))*.5f+.75f*(axis-Direction(1));
            axis=(P(1)-P(0)-axis-Direction(1)).normalized;
            var stop=cart+side*.79f;
            tie=1.48f;
            Track(start,start-axis*2.35f,P(0)+side*1.2f,stop,ref tie,true);
            Trolley(cart+Vector3.up*.13f,Quaternion.Euler(0,90,0));
            foreach(int sign in new[]{-1,1})
            {
                var post=stop+Vector3.forward*(sign*.44f);
                Block(post.x,.36f,post.z,.16f,.72f,.16f,Bark);
                Beam(post+side*.38f,post+Vector3.up*.56f,.11f,Pine);
            }
            Block(stop.x,.63f,stop.z,.21f,.19f,1.34f,Pine);
            var lever=start-axis*.6f+Vector3.Cross(Vector3.up,axis)*Sign(floor.TrolleyX)*.82f;
            Block(lever.x,.08f,lever.z,.28f,.15f,.32f,Bark);
            var handle=lever+Vector3.up*.49f+axis*.17f;
            Beam(lever,handle,.056f,Iron);
            Nodule(handle,new(.115f,.115f,.115f),Dye(0xb36234),true);
        }

        // Old square-cut pit props, with an iron collar and hanging lamp.
        Vector3 Support(Vector3 centre,Vector3 across)
        {
            for(int side=-1;side<=1;side+=2)
            {
                Vector3 edge=centre+across*side;
                Block(edge.x,1.08f,edge.z,.27f,2.18f,.27f,Weather(Bark));
                Block(edge.x,.19f,edge.z,.32f,.21f,.32f,Iron);
                Block(edge.x,1.93f,edge.z,.314f,.16f,.314f,Iron);
                var pin=Vector3.Cross(across.normalized,Vector3.up)*.166f;
                for(int face=-1;face<=1;face+=2)
                    Block(edge.x+face*pin.x,1.93f,edge.z+face*pin.z,.065f,.064f,.065f,Burnished);
                Beam(edge+Vector3.up*1.35f,edge-across.normalized*side*.78f+Vector3.up*2.17f,.155f,Pine);
            }
            Beam(centre-across+Vector3.up*2.2f,centre+across+Vector3.up*2.2f,.242f,Weather(Bark));
            var lamp=centre+across*.54f+Vector3.up*1.78f;
            PitLamp(lamp);
            Block(lamp.x,2.074f,lamp.z,.037f,.11f,.037f,Iron);
            return lamp;
        }

        internal Mesh MineTimbers(CaveTrail floor,Vector4[] lights)
        {
            Vector3 Pos((int x,int z) p) => new(p.x,0,p.z);
            var path=floor.RoutePoints;
            Vector3 entry=Pos(path[0]),end=Pos(path[^1]);
            MinePortal(entry+Vector3.forward);
            Haulage(floor);
            lights[0]=entry+new Vector3(.57f,1.58f,.79f);
            for(int i=1;i<path.Length;i++)
            {
                var a=Pos(path[i-1]);
                var b=Pos(path[i]);
                var axis=(b-a).normalized;
                var side=Vector3.Cross(Vector3.up,axis);
                lights[i]=Support(Vector3.Lerp(a,b,i==1 ? .72f : .5f),side*(i%2==0 ? 2.42f : -2.42f));
            }
            for(int i=0;i<2;i++)
            {
                var seam=floor.Deposits[i];
                var b=new Vector3(seam.x,0,seam.z);
                var a=Pos(path[seam.z>0 ? 1 : 3]);
                lights[path.Length+i]=Support((a+b)*.5f,Vector3.Cross(Vector3.up,(b-a).normalized)*1.78f);
            }
            // The broken base remains even when its collectible facets are gone.
            foreach(var d in floor.Deposits)
                for(int i=0;i<5;i++)
                    Nodule(new Vector3(d.x,.06f,d.z)+Radial(.33f,0,i*PI*.4f),
                        new(.32f,.11f+Roll()*.12f,.29f),Slate,true);
            var lampPost=end+new Vector3(-1.75f,0,.65f);
            Block(lampPost.x,.58f,lampPost.z,.15f,1.14f,.15f,Bark);
            lights[^1]=lampPost+Vector3.up*1.31f;
            PitLamp(lights[^1]);
            return Join("Haulage rails and pit props");
        }
    }
}
