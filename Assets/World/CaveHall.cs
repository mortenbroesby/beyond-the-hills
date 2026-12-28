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
            Nodule(new(0,.33f,0),new(.88f,.76f,.89f),Weather(Stone),true);
            for(int i=0;i<9;i++) Nodule(Radial(.72f,.13f,i*PI/4.5f),new(.29f,.22f,.28f),Slate,true);
            return Join("Fallen slab");
        }

        // A split cap with a sloping bedding plane and a stepped, darker foot.
        void Ledge(Vector3 p,float h,Color wall)
        {
            float split=.31f+.38f*Roll(),angle=Roll()*PI;
            var tilt=Radial(.25f,0,Roll()*2*PI);
            Vector3 Corner(int i,float r,float y)
            {
                var radial=Radial(r,y*h,angle+(i%6)*PI/3);
                return p+radial+Vector3.up*Vector3.Dot(tilt,radial)*y;
            }
            float cap=.59f+.24f*Roll();
            for(int i=0;i<6;i++)
            {
                var a=Corner(i,cap,1);
                var b=Corner(i+1,cap,1);
                Facet(Corner(i,.86f,-.08f),Corner(i,.82f,split),Corner(i+1,.82f,split),Corner(i+1,.86f,-.08f),Weather(wall*.67f));
                Facet(Corner(i,.82f,split),Corner(i,.69f,split),Corner(i+1,.69f,split),Corner(i+1,.82f,split),wall*.55f);
                Facet(Corner(i,.69f,split),a,b,Corner(i+1,.69f,split),Weather(wall));
                Facet(a,p+Vector3.up*h,p+Vector3.up*h,b,Weather(wall));
            }
        }

        // Join only short stretches. Even in heavily fractured rock each
        // eight-cell square stays below 16-bit indices and culls independently.
        internal Mesh MineRock(CaveTrail floor,int x0,int z0)
        {
            int depth=floor.Level;
            Color wall=Dye(Strata[depth]);
            Color dirt=Color.Lerp(Dye(0x958779),wall,.44f);
            for(int z=z0;z<z0+8;z++)
            for(int x=x0;x<x0+8;x++)
            {
                bool near=floor.Floor(x+1,z) || floor.Floor(x-1,z) || floor.Floor(x,z+1) || floor.Floor(x,z-1);
                bool edge=!floor.Floor(x+1,z) || !floor.Floor(x-1,z) || !floor.Floor(x,z+1) || !floor.Floor(x,z-1);
                var p=new Vector3(x,0,z);
                if(floor.Floor(x,z))
                {
                    if(floor.HasDown && x==floor.DownX && z==floor.DownZ) continue;
                    Facet(p+new Vector3(-.5f,0,-.5f),p+new Vector3(-.5f,0,.5f),
                          p+new Vector3(.5f,0,.5f),p+new Vector3(.5f,0,-.5f),dirt);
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
                // Two ragged ledges with a recessed horizontal fracture.
                float h=.46f+PerlinNoise((x+50)*.29f,(z+50)*.29f)*1.6f+Roll()*.76f;
                Ledge(p,h,wall);
                if(Roll()<.43f)
                    Nodule(p+Radial(.59f,.14f,Roll()*2*PI),new(.41f,.25f+Roll()*.43f,.35f),wall,true);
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
            // Glass has a dedicated emissive channel, held inside an iron cage.
            void Plate(float dy,float size) => Block(p.x,p.y+dy,p.z,size,.044f,size,Iron);
            Plate(-.135f,.23f);
            Plate(.135f,.25f);
            Block(p.x,p.y,p.z,.17f,.25f,.17f,Glass);
            for(int i=0;i<4;i++)
                Block(p.x+(i%2==0 ? -.089f : .089f),p.y,p.z+(i<2 ? -.089f : .089f),.018f,.26f,.018f,Tar);
            Block(p.x,p.y+.19f,p.z,.11f,.07f,.11f,Tar);
        }

        void Ladder(Vector3 p,bool down)
        {
            // The rails and lower rungs run through a real opening in the floor.
            if(down) Block(p.x,-1.16f,p.z,1.8f,.08f,1.8f,Dye(0x111423));
            float low=down ? -1.05f : 0, top=down ? .56f : 2.44f;
            float z=p.z+(down ? .16f : .86f);
            for(int side=-1;side<=1;side+=2)
            {
                Block(p.x+side*.36f,(low+top)*.5f,z,.102f,top-low,.11f,Pine);
                Block(p.x+side*.36f,top-.12f,z,.12f,.085f,.13f,Iron);
                if(down)
                {
                    Block(p.x+side*.59f,.065f,p.z,.19f,.17f,1.4f,Bark);
                    Block(p.x,.065f,p.z+side*.59f,1,.17f,.19f,Heart);
                }
            }
            for(float y=low+.13f;y<top-.05f;y+=.275f) Block(p.x,y,z,.74f,.067f,.085f,Heart);
            if(!down)
            {
                for(int s=-1;s<=1;s+=2)
                {
                    Block(p.x+.56f*s,1.23f,z+.47f,.17f,2.45f,.17f,Bark);
                    Block(p.x+.56f*s,2.42f,z+.42f,.18f,.18f,1.12f,Heart);
                    Block(p.x,2.54f,z+.42f+.48f*s,1.42f,.19f,.17f,Bark);
                    Block(p.x+.56f*s,.12f,z+.47f,.2f,.21f,.2f,Iron);
                }
                PitLamp(new(p.x+.53f,2.14f,z-.14f));
            }
        }

        void Trolley(Vector3 origin,Quaternion turn)
        {
            int first=vertices.Count;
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
                    Log(new(side*.36f,.18f,end*.38f),new(side*.46f,.18f,end*.38f),.17f,Iron,Slate);
                    Block(side*.47f,.18f,end*.38f,.04f,.10f,.10f,Iron);
                }
            }
            Block(0,.49f,0,.8f,.18f,1,Slate);
            for(int i=0;i<7;i++)
                Nodule(new(Roll()*.52f-.26f,.63f,Roll()*.75f-.37f),new(.19f,.18f,.21f),Weather(Slate),true);
            for(int n=first;n<vertices.Count;n++) vertices[n]=origin+turn*vertices[n];
        }

        void Rails(Vector3 start,Vector3 end)
        {
            Vector3 axis=(end-start).normalized,right=Vector3.Cross(Vector3.up,axis);
            for(float d=.25f;d<(end-start).magnitude;d+=.58f)
            {
                var tie=start+d*axis+Vector3.up*.016f;
                Beam(tie-.61f*right,tie+.61f*right,.07f,Weather(Bark));
            }
            for(int side=-1;side<=1;side+=2)
            {
                var rail=side*.37f*right+Vector3.up*.073f;
                Beam(start+rail-axis*.18f,end+rail+axis*.18f,.055f,Dye(0x756c62));
            }
        }

        // Old square-cut pit props, with an iron collar and hanging lamp.
        Vector3 Support(Vector3 centre,Vector3 across)
        {
            for(int side=-1;side<=1;side+=2)
            {
                Vector3 edge=centre+across*side;
                Block(edge.x,1.08f,edge.z,.27f,2.18f,.27f,Weather(Bark));
                Block(edge.x,.19f,edge.z,.32f,.21f,.32f,Iron);
                Beam(edge+Vector3.up*1.35f,edge-across.normalized*side*.78f+Vector3.up*2.17f,.155f,Pine);
            }
            Beam(centre-across+Vector3.up*2.2f,centre+across+Vector3.up*2.2f,.242f,Weather(Bark));
            var lamp=centre+across*.54f+Vector3.up*1.78f;
            PitLamp(lamp);
            Block(lamp.x,2,lamp.z,.031f,.19f,.031f,Iron);
            return lamp;
        }

        internal Mesh MineTimbers(CaveTrail floor,Vector4[] lights)
        {
            Vector3 Pos((int x,int z) p) => new(p.x,0,p.z);
            var path=floor.RoutePoints;
            Vector3 entry=Pos(path[0]),end=Pos(path[^1]);
            Ladder(entry,false);
            var spur=entry+Vector3.right*floor.TrolleyX;
            Rails(entry,spur);
            Trolley(spur,Quaternion.Euler(0,90,0));
            lights[0]=entry+new Vector3(.53f,2.14f,.72f);
            for(int i=1;i<path.Length;i++)
            {
                var a=Pos(path[i-1]);
                var b=Pos(path[i]);
                var axis=(b-a).normalized;
                Rails(a,i==path.Length-1 ? b-axis*1.22f : b);
                var side=Vector3.Cross(Vector3.up,axis);
                lights[i]=Support((a+b)*.5f,side*(i%2==0 ? 2.42f : -2.42f));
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
            if(floor.HasDown) Ladder(end,true);
            var lampPost=end+new Vector3(-1.75f,0,.65f);
            Block(lampPost.x,.58f,lampPost.z,.15f,1.14f,.15f,Bark);
            lights[^1]=lampPost+Vector3.up*1.31f;
            PitLamp(lights[^1]);
            return Join("Haulage rails and pit props");
        }
    }
}
