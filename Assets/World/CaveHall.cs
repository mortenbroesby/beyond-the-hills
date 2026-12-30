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
                var lower=Color.Lerp(tint,Slate,.35f);
                lower.a=.25f;
                var glint=Color.Lerp(tint,Color.white,.25f);
                glint.a=.25f;
                var shoulder=Point(.965f,.65f,i);
                var next=Point(.965f,.65f,i+1);
                Facet(Point(.71f,0,i),Point(.89f,.23f,i),Point(.89f,.23f,i+1),Point(.71f,0,i+1),lower);
                Facet(Point(.89f,.23f,i),shoulder,next,Point(.89f,.23f,i+1),tint);
                Facet(shoulder,a,b,next,glint);
                var tip=Color.Lerp(dye,Color.white,i%3==0 ? .8f : .28f);
                tip.a=.1f;
                Facet(a,peak,peak,b,tip);
            }
        }

        internal Mesh MineSeam(int gem,Good ore)
        {
            Stratum(Cut.Drum,Vector3.zero,new(1.36f,.59f,1.18f),Quaternion.identity,Slate);
            Stratum(Cut.Shelf,new(0,.28f,0),new(1.09f,.35f,.86f),Quaternion.Euler(0,37,0),Stone);
            for(int i=0;i<8;i++)
            {
                float a=i*PI/4;
                Stratum(i%2==0 ? Cut.Wedge : Cut.Flake,Radial(.55f,0,a),
                    new(.41f,.15f+Roll()*.22f,.36f),Quaternion.Euler(0,45*i,0),Weather(Stone));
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
                var root=Radial(.07f+.06f*i,.61f-.037f*i,i*2.4f);
                Nodule(root,new(.21f,.19f,.18f),tint,true);
                Nodule(root+Radial(.12f,.1f,i*2.4f),new(.081f,.073f,.067f),Color.Lerp(tint,Burnished,.38f),true);
            }
            return Join(ore+" seam");
        }

        internal Mesh ShaftCover()
        {
            Block(0,-.08f,0,1.3f,.18f,1.3f,Slate);
            Stratum(Cut.Split,Vector3.zero,new(1.78f,1.28f,1.73f),Quaternion.identity,Weather(Stone));
            for(int i=0;i<9;i++) Nodule(Radial(.72f,.13f,i*PI/4.5f),new(.29f,.22f,.28f),Slate,true);
            return Join("Fallen slab");
        }

        // Join only short stretches. Even in heavily fractured rock each
        // eight-cell square stays below 16-bit indices and culls independently.
        internal const int MineChunk=8;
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
                    // Shared corner shading under stone and timber.
                    for(int i=vertices.Count-4;i<vertices.Count;i++)
                    {
                        var v=vertices[i];
                        if(floor.HasDown && Abs(v.x-floor.DownX)==.5f && Abs(v.z-floor.DownZ)==.5f)
                            vertices[i]+=new Vector3((v.x-floor.DownX)*.26f,0,(v.z-floor.DownZ)*.26f);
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
                var jamb=p-new Vector3(CaveTrail.DoorX,0,CaveTrail.DoorZ);
                if(jamb.sqrMagnitude<=6)
                {
                    p+=new Vector3(.6f,0,.8f)*.84f;
                    h=Max(h,2.52f);
                }
                Ledge(p,h,wall,inward,distance<2.8f);
                if(depth==GemMine.Levels-1 && Abs(z-floor.DownZ)<6 && Abs(x-floor.DownX)<7)
                {
                    var ice=ValleyWorld.GemColor((x-z+60)%GemMine.GemNames.Length);
                    for(int i=-1;i<=1;i++)
                        Crystal(p+new Vector3(i*.23f,h*.29f,0),.18f,h*.52f+.47f+Roll()*.75f,ice,16*i);
                }
            }
            return vertices.Count==0 ? null : Join("Quarried stone");
        }

        // A single turned lantern is shared by the entry, timber sets and shaft.
        internal Mesh PitLantern()
        {
            var brass=Dye(0xc58a44);
            var steel=Dye(0x45454a);
            var dark=Dye(0x222127);
            // Rolled base, oil reservoir and stepped brass lip.
            Band(-.177f,0,-.17f,.099f,dark);
            Band(-.17f,.099f,-.15f,.127f,steel);
            Band(-.15f,.127f,-.133f,.127f,brass);
            Band(-.133f,.127f,-.117f,.108f,dark);
            Band(-.117f,.108f,-.099f,.104f,steel);
            Band(-.099f,.104f,-.098f,0,brass);
            // Bowed glass under the guards, with a warmer foot and shoulder.
            for(int i=0;i<10;i++)
            {
                float Radius(int j) => .082f+.023f*Sin(PI*j/10);
                var pane=Glass;
                pane.g=.46f+.42f*Sin(PI*(i+.5f)/10);
                Band(-.1f+.021f*i,Radius(i),-.1f+.021f*(i+1),Radius(i+1),pane);
            }
            for(int i=0;i<6;i++)
            {
                float angle=i*PI/3;
                var mid=Radial(.116f,0,angle);
                Log(Radial(.107f,-.12f,angle),mid,.009f,steel,dark);
                Log(mid,Radial(.11f,.12f,angle),.009f,steel,dark);
            }
            Band(-.012f,.119f,.002f,.119f,brass);
            Band(.108f,0,.109f,.14f,dark);
            Band(.109f,.14f,.126f,.14f,brass);
            Band(.126f,.14f,.149f,.104f,steel);
            Band(.149f,.104f,.172f,.087f,dark);
            for(int i=0;i<12;i++)
                Beam(Radial(.076f,.168f,i*PI/6),Radial(.076f,.204f,i*PI/6),.023f,brass);
            Band(.197f,.105f,.211f,.104f,brass);
            Band(.211f,.104f,.235f,.04f,steel);
            Band(.235f,.04f,.236f,0,dark);
            Vector3 Bail(int j) => new(.063f*Cos(j*PI/12),.223f+.075f*Sin(j*PI/12),0);
            for(int i=0;i<12;i++) Log(Bail(i),Bail(i+1),.009f,steel,brass);
            for(int i=0;i<colours.Count;i++)
            {
                var c=colours[i];
                if(c.a==0) continue;
                c.a=.55f;
                colours[i]=c;
            }
            return Join("Guarded oil lantern");
        }

        void PitTimber(Vector3 a,Vector3 b,float width,float depth,Color timber)
        {
            var axis=(b-a).normalized;
            var across=Vector3.Cross(axis,Abs(axis.y)>.9f ? Vector3.forward : Vector3.up).normalized;
            var up=Vector3.Cross(axis,across);
            float channel=Abs(axis.y)>.9f ? .34f : Abs(axis.x)>.9f ? .36f : .38f;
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
            const float rail=.265f;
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
                PitTimber(new(.698f*s,.048f,-.81f),new(.698f*s,.048f,.81f),.227f,.2f,Bark);
                PitTimber(new(-.59f,.048f,.698f*s),new(.59f,.048f,.698f*s),.227f,.2f,Heart);
                for(int end=-1;end<=1;end+=2)
                {
                    float x=p.x+.692f*s,z=p.z+.692f*end;
                    Block(x,.156f,z,.25f,.035f,.25f,Iron);
                    Block(x,.19f,z,.079f,.045f,.079f,Burnished);
                    Block(x,.049f,z+.113f*end,.16f,.19f,.032f,Iron);
                    Block(x+.113f*s,.049f,z,.032f,.19f,.16f,Iron);
                }
                // Recess the tops into the frame, with an iron strap across each mortise.
                float xRail=s*rail;
                PitTimber(new(xRail,-1.69f,.12f),new(xRail,.265f,.445f),.117f,.124f,Pine);
                Block(xRail,.206f,.439f,.128f,.069f,.14f,Iron);
                Block(xRail,.067f,.527f,.133f,.115f,.183f,Iron);
                Log(new(xRail,.204f,.34f),new(xRail,.204f,.38f),.025f,Iron,Burnished);
            }
            for(int i=0;i<7;i++)
            {
                float y=.024f-i*.257f,z=.405f+(y-.025f)*.166f;
                PitTimber(new(-rail-.04f,y,z),new(rail+.04f,y,z),.097f,.074f,Color.Lerp(Heart,Tar,i*.11f));
                for(int side=-1;side<=1;side+=2)
                    Log(new(rail*side,y,z-.072f),new(rail*side,y,z-.047f),.018f,Tar,Iron);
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
                    PitTimber(new(side*.43f,h,-.56f),new(side*.43f,h,.56f),.065f,.145f,Pine);
                    PitTimber(new(-.4f,h,side*.525f),new(.4f,h,side*.525f),.065f,.145f,Bark);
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
                    var hub=new Vector3(side*.493f,.18f,end*.38f);
                    Log(hub,hub+Vector3.right*(side*.043f),.056f,Iron,Burnished);
                    for(int spoke=0;spoke<6;spoke++)
                    {
                        float angle=spoke*PI/3;
                        var ray=new Vector3(0,Sin(angle),Cos(angle));
                        Beam(hub+ray*.045f,hub+ray*.125f,.022f,Copper);
                    }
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
                    var basePoint=tie+Vector3.up*.04f;
                    PitTimber(basePoint-right*.6f,basePoint+right*.6f,.175f,.073f,Dye(0xa67246));
                    for(int sign=-1;sign<=1;sign+=2)
                    {
                        var pin=tie+sign*.446f*right;
                        Board(pin+Vector3.up*.08f,new(.09f,.021f,.118f),Iron,turn);
                        Board(pin+Vector3.up*.104f,new(.043f,.038f,.049f),Slate,turn);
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

        internal Mesh Haulage(CaveTrail floor)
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
            PitTimber(stop+new Vector3(0,.63f,-.67f),stop+new Vector3(0,.63f,.67f),.21f,.19f,Pine);
            return Join("Haulage rails and cart");
        }

        // Old square-cut pit props, with an iron collar and hanging lamp.
        Vector3 Support(Vector3 centre,Vector3 across)
        {
            var along=across.normalized;
            var face=Vector3.Cross(along,Vector3.up);
            var up=Vector3.up;
            var top=centre+up*2.2f;
            var rotation=Quaternion.LookRotation(face);
            for(int side=-1;side<=1;side+=2)
            {
                var edge=centre+across*side;
                var inward=-along*side;
                PitTimber(edge,edge+up*2.1f,.285f,.285f,Bark);
                // Iron shoe, bearing block and a housed diagonal brace.
                Board(edge+up*.16f,new(.34f,.3f,.34f),Iron,rotation);
                Board(edge+up*.29f,new(.355f,.045f,.355f),Copper,rotation);
                Board(edge+up*2.03f,new(.46f,.115f,.37f),Pine,rotation);
                PitTimber(edge+up*1.3f,edge+inward*.83f+up*2.12f,.165f,.17f,Pine);
                foreach(float h in new[]{.17f,1.34f,1.86f})
                {
                    if(h>1) Board(edge+up*h,new(.323f,.115f,.323f),Iron,rotation);
                    for(int f=-1;f<=1;f+=2)
                    {
                        var pin=edge+up*h+face*(f*.16f);
                        Log(pin,pin+face*(f*.03f),.034f,Iron,Burnished);
                    }
                }
                var strap=top+across*side+inward*.09f;
                Board(strap,new(.112f,.31f,.32f),Iron,rotation);
                for(int f=-1;f<=1;f+=2)
                {
                    var bolt=strap+face*(f*.154f);
                    Log(bolt,bolt+face*(f*.03f),.033f,Iron,Burnished);
                }
            }
            PitTimber(top-across-along*.25f,top+across+along*.25f,.29f,.29f,Bark);
            // The ends carry closely laid boards. Keep the span open above the track.
            for(int side=-1;side<=1;side+=2)
            {
                var shoulder=top+across*side;
                for(int j=0;j<3;j++)
                {
                    var seat=shoulder-along*(side*(j*.25f-.105f))+up*.207f;
                    var half=face*(j==1 ? .48f : .415f);
                    PitTimber(seat-half,seat+half,.238f,.13f,Weather(Pine));
                    Log(seat+up*.06f,seat+up*.083f,.028f,Iron,Iron);
                }
                var tie=shoulder-along*(side*.63f);
                Board(tie,new(.086f,.304f,.304f),Iron,rotation);
                for(int f=-1;f<=1;f+=2)
                    Log(tie+face*(f*.145f),tie+face*(f*.174f),.027f,Iron,Burnished);
            }
            var lamp=centre+across*.54f+up*1.74f;
            Board(lamp+up*.46f,new(.095f,.305f,.31f),Iron,rotation);
            Log(lamp+up*.284f,lamp+up*.347f,.019f,Iron,Iron);
            return lamp;
        }

        internal Mesh MineTimbers(CaveTrail floor,Vector4[] lights)
        {
            Vector3 Pos((int x,int z) p) => new(p.x,0,p.z);
            var path=floor.RoutePoints;
            Vector3 entry=Pos(path[0]),end=Pos(path[^1]);
            // The first wall row is five cells behind the arrival. Keep the floor open.
            var lamp=entry+new Vector3(.53f,1.61f,3.98f);
            PitTimber(new(lamp.x,0,entry.z+5),new(lamp.x,2.08f,entry.z+5),.19f,.19f,Bark);
            PitTimber(new(lamp.x,2.02f,entry.z+3.86f),new(lamp.x,2.02f,entry.z+5.1f),.18f,.17f,Pine);
            Beam(new(lamp.x,1.44f,entry.z+4.92f),new(lamp.x,1.99f,entry.z+4.31f),.11f,Bark);
            Block(lamp.x,1.89f,lamp.z,.035f,.15f,.035f,Iron);
            lights[0]=lamp;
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
            PitTimber(lampPost,lampPost+Vector3.up*1.14f,.15f,.15f,Bark);
            Block(lampPost.x,1.1f,lampPost.z,.185f,.08f,.185f,Iron);
            lights[^1]=lampPost+Vector3.up*1.31f;
            Block(lampPost.x,1.14f,lampPost.z,.225f,.035f,.225f,Copper);
            return Join("Pit props");
        }
    }
}
