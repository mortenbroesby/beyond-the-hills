using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    // One joined mesh. X spans the parcel, the gate is on the -Z side
    // and the last walking row remains outside the walls.
    internal sealed partial class BuildingModel
    {
        // Keep the rear path clear and the front step just short of the gate centre.
        const float HallFront=-.16f;
        const float OriginalCentre=.54f,OriginalSpan=2.52f,Enlargement=1.485f;
        const float PortalWidth=.82f, PortalHeight=.79f;
        const float DoorLeaf=1.04f;
        internal const float HallDoorHeight=DoorLeaf*PortalHeight*Enlargement;
        internal const float HallDoorWidth=.78f*PortalWidth*Enlargement;
        internal const float HallFloor=.24f, HallSpan=OriginalSpan*Enlargement;
        internal const float HallSill=OriginalCentre-1.06f;
        // Match the extra row of floorboards. Keep the stair and front wall fixed.
        internal static readonly float HallCentre=HallSill+HallSpan*.5f*Site.HallAspect;
        internal static readonly Vector3 HallDatum=new(0,HallFloor,HallCentre);
        internal const float FirstTread=-.926f,TreadRun=.096f;
        static readonly Vector3 OriginalFlue=new(.83f,2.565f,1.23f);
        readonly List<Vector3> vertices=new List<Vector3>();
        readonly List<Color> colours=new List<Color>();
        readonly List<int> triangles=new List<int>();
        readonly System.Random random=new System.Random(184);
        static Color Dye(int hex) => new Color32((byte)(hex>>16),(byte)(hex>>8),(byte)hex,255);
        static readonly Color Red=Dye(0xa53522),Trim=Dye(0xffedcb),Pine=Dye(0xc98140),
            Gold=Dye(0xffbf55),Blue=Dye(0x20539d),
            Tar=Dye(0x48362c),Iron=Dye(0x33302c),Stone=Dye(0x867c6d);
        // Alpha marks panes so the shared daylight clock can warm them.
        static readonly Color Glass=new Color(.98f,.58f,.17f,0);
        float Roll() => (float)random.NextDouble();
        Color Weather(Color c) => Color.Lerp(c*.81f,c*1.12f,Roll());

        // Only a construction frame needs per-member installation heights.
        internal List<Vector2> installation;

        void Board(Vector3 centre,Vector3 size,Color tint,Quaternion rotation)
        {
            if(installation!=null && centre.y>.25f)
            {
                // Place complete posts before braces and rafters. Stagger matching pairs.
                float height=centre.y+Clamp(.065f*centre.x+.13f*centre.z,-.24f,.24f);
                while(installation.Count<vertices.Count) installation.Add(Vector2.zero);
                for(int i=0;i<24;i++) installation.Add(new Vector2(Max(.26f,height),0));
            }
            var x=rotation*Vector3.right*(size.x*.5f);
            var y=rotation*Vector3.up*(size.y*.5f);
            var z=rotation*Vector3.forward*(size.z*.5f);
            void Face(Vector3 normal,Vector3 a,Vector3 b)
            {
                var p=centre+normal;
                int n=vertices.Count;
                vertices.Add(p-a-b); vertices.Add(p+a-b);
                vertices.Add(p+a+b); vertices.Add(p-a+b);
                for(int i=0;i<4;i++) colours.Add(tint);
                triangles.Add(n); triangles.Add(n+1); triangles.Add(n+2);
                triangles.Add(n); triangles.Add(n+2); triangles.Add(n+3);
            }
            Face(x,y,z); Face(-x,z,y); Face(y,z,x);
            Face(-y,x,z); Face(z,x,y); Face(-z,y,x);
        }

        void Block(float x,float y,float z,float w,float h,float d,Color c) =>
            Board(new Vector3(x,y,z),new Vector3(w,h,d),c,Quaternion.identity);

        void Window(Vector3 origin,float angle,float scale)
        {
            var r=Quaternion.Euler(0,angle,0);
            void Part(float x,float y,float z,float w,float h,float d,Color c) =>
                Board(origin+r*new Vector3(x,y,z)*scale,new Vector3(w,h,d)*scale,c,r);
            Part(0,0,0,.49f,.65f,.053f,Tar);
            Part(0,0,-.031f,.406f,.55f,.027f,Glass);
            for(int i=-1;i<=1;i++)
            {
                Part(i*.208f,0,-.05f,i==0 ? .022f : .048f,.63f,.046f,Trim);
                Part(0,i*.288f,-.05f,.465f,i==0 ? .022f : .052f,.05f,Trim);
            }
            Part(0,-.33f,-.062f,.54f,.05f,.15f,Weather(Pine));
            Part(0,.34f,-.05f,.52f,.052f,.145f,Trim);
            // Drip cap and a pair of small sill corbels, turned with the wall.
            Part(0,.374f,-.061f,.56f,.025f,.165f,Tar);
            for(int side=-1;side<=1;side+=2)
                Part(.166f*side,-.382f,-.058f,.052f,.066f,.094f,Bark);
        }

        static readonly Color CutOak=Dye(0xebae57), IronOxide=Dye(0x883624);
        const float Ridge=3.04f;
        static float HallPitch(float x) => Ridge-1.72f*Abs(x)+.51f*x*x;

        // Build first in both meshes. The same seed gives each block its
        // matching bevels and tint on both sides of the doorway.
        void HallFoundation()
        {
            for(int side=-1;side<=1;side+=2)
            {
                float wall=OriginalCentre+side*1.06f;
                for(int row=0;row<2;row++)
                {
                    // SplitStone takes the top surface, not the centre.
                    float top=(row+1)*HallFloor/2;
                    for(int i=0;i<8;i++)
                        SplitStone(side*1.25f,top,OriginalCentre+(i-3.5f)*.265f,.14f,.114f,.258f,Weather(Stone));
                    for(int i=0;i<10;i++)
                        SplitStone((i-4.5f)*.26f,top,wall,.253f,.114f,.13f,Weather(Stone));
                }
                Block(side*1.392f,.205f,OriginalCentre,.304f,.077f,2.33f,Weather(Oak));
                for(int i=-1;i<=1;i++)
                    SplitStone(side*1.447f,HallFloor,OriginalCentre+i*.33f,.18f,HallFloor,.204f,Stone);
                for(int end=-1;end<=1;end+=2)
                    SplitStone(end*1.418f,HallFloor,wall+side*.068f,.208f,HallFloor,.231f,Weather(Stone));
            }
            for(int step=0;step<3;step++)
            {
                float front=FirstTread+step*TreadRun;
                float back=OriginalCentre-1.06f;
                Block(0,.035f+step*.07f,(front+back)/2,1.008f,.068f,back-front,Weather(Oak));
            }
        }

        void Walls()
        {
            Block(0,.79f,OriginalCentre,OriginalSpan,1.56f,2.06f,Tar);
            for(int end=-1;end<=1;end+=2)
            {
                for(int i=0;i<20;i++)
                    Block(end*1.255f,.937f,OriginalCentre+(i-9.5f)*.106f,.05f,1.41f,.103f,Weather(Bark));
                for(int bay=-1;bay<=1;bay++)
                    Window(new(end*1.302f,.895f,OriginalCentre+.66f*bay),-end*90,.84f);
                // Open side gallery under the kicked-out eaves.
                Block(end*1.421f,1.493f,OriginalCentre,.146f,.128f,2.56f,Oak);
                Block(end*1.482f,.38f,OriginalCentre,.17f,.065f,1.13f,CutOak);
                for(int i=-1;i<=1;i+=2)
                {
                    float z=OriginalCentre+i*.33f;
                    float x=end*1.447f;
                    Block(x,.82f,z,.146f,.218f,.146f,IronOxide);
                    Block(x,.938f,z,.154f,.029f,.151f,CutOak);
                    Post(x,.865f,z,.121f,1.21f,.134f,Oak);
                    for(int dir=-1;dir<=1;dir+=2)
                        Beam(new(x,1.15f,z),new(x,1.48f,z+dir*.295f),.078f,Oak);
                }
                Gable(end);
            }
        }

        void Gable(int end)
        {
            float wall=OriginalCentre+end*1.06f;
            for(int i=-12;i<=12;i++)
            {
                float x=i*.104f;
                float top=HallPitch(x);
                float bottom=end<0 && Abs(i)<=3 ? HallFloor+1.12f*PortalHeight : .24f;
                Block(x,(top+bottom)/2,wall,.102f,top-bottom,.065f,Weather(i%3==0 ? Dye(0x975631) : Dye(0x804127)));
            }
            float z=wall+end*.175f;
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*1.418f;
                float corner=wall+end*.068f;
                Post(x,.883f,corner,.157f,1.256f,.153f,Weather(Oak));
                Block(x,.376f,corner,.179f,.05f,.169f,CutOak);
                Beam(new(x,1.127f,corner),new(side*1.118f,1.482f,corner),.086f,Oak);
                Beam(new(x,1.11f,corner),new(x,1.48f,corner-end*.374f),.078f,Oak);
                Block(x,.832f,corner,.173f,.257f,.167f,IronOxide);
                for(int band=-1;band<=1;band+=2)
                    Block(x,.832f+band*.131f,corner,.181f,.031f,.179f,CutOak);
                Board(new(x,.832f,corner+end*.089f),new(.084f,.084f,.016f),CutOak,Quaternion.Euler(0,0,45));
                if(end>0) Window(new(side*.89f,.893f,wall+.056f),180,.95f);
                float post=side*.51f;
                Post(post,.868f,z,.142f,1.283f,.14f,Oak);
                for(int i=0;i<3;i++)
                {
                    float h=.455f+i*.381f;
                    Block(post,h,z+end*.074f,.127f,.293f,.019f,IronOxide);
                    for(int k=-1;k<=1;k++)
                        Board(new(post,h+.077f*k,z+end*.087f),new(.054f,.054f,.012f),CutOak,Quaternion.Euler(0,0,45));
                    Block(post,h-.155f,z,.162f,.035f,.156f,CutOak);
                }
            }
            Block(0,1.508f,z,2.928f,.147f,.157f,Oak);
            Block(0,1.579f,z+end*.081f,2.91f,.033f,.034f,CutOak);
            Block(0,2.244f,z,.105f,1.38f,.127f,Oak);
            if(end<0)
            {
                int first=vertices.Count;
                Pennant(-.94f);
                Pennant(.94f);
                int door=vertices.Count;
                Entry();
                // Keep the doorway at resident scale beneath the tall gable.
                for(int i=door;i<vertices.Count;i++)
                {
                    var p=vertices[i];
                    p.x*=PortalWidth;
                    p.y=HallFloor+(p.y-HallFloor)*PortalHeight;
                    vertices[i]=p;
                }
                for(int i=first;i<vertices.Count;i++) vertices[i]+=Vector3.forward*HallFront;
                for(int side=-1;side<=1;side+=2)
                {
                    Beam(new(.486f*side,1.173f,z-.093f),new(.389f*side,1.341f,z-.093f),.067f,CutOak);
                    Beam(new(.389f*side,1.341f,z-.093f),new(.199f*side,1.45f,z-.093f),.067f,CutOak);
                    Block(.353f*side,1.951f,z,.051f,.795f,.068f,Oak);
                }
                SunCarving(z-.112f);
            }
            else
            {
                for(int i=-1;i<=1;i++)
                    Block(i*.125f,1.954f,z+end*.072f,.096f,.434f,.038f,Glass);
                Block(0,1.716f,z,.525f,.066f,.22f,CutOak);
                Block(0,2.194f,z,.525f,.066f,.22f,CutOak);
            }
        }

        void SunCarving(float z)
        {
            var centre=new Vector3(0,2.006f,z);
            Log(centre,centre-Vector3.forward*.053f,.116f,Oak,Gold);
            for(int i=0;i<8;i++)
            {
                var turn=Quaternion.Euler(0,0,i*45);
                var axis=turn*Vector3.up;
                var across=turn*Vector3.right*.052f;
                var mid=centre+axis*.174f;
                var tip=mid-Vector3.forward*.068f;
                var rim=new[]{mid+across,mid+axis*.12f,mid-across,mid-axis*.095f};
                for(int j=0;j<4;j++)
                {
                    int n=vertices.Count;
                    vertices.Add(rim[(j+1)%4]); vertices.Add(rim[j]); vertices.Add(tip);
                    for(int k=0;k<3;k++) { colours.Add(j<2 ? Dye(0xffdf78) : CutOak); triangles.Add(n+k); }
                }
            }
        }

        void Pennant(float x)
        {
            // Split the cloth at the crest to give each tail a true V cut.
            Block(x,1.365f,-.465f,.61f,.048f,.07f,Pine);
            for(int side=-1;side<=1;side+=2)
            {
                Block(x+side*.3f,1.365f,-.465f,.056f,.077f,.09f,Gold);
                Block(x+side*.115f,.973f,-.47f,.23f,.74f,.042f,side<0 ? Blue : Dye(0x2466af));
                Block(x+side*.224f,.885f,-.494f,.028f,.916f,.023f,Gold);
                int n=vertices.Count;
                vertices.Add(new Vector3(x,.605f,-.49f));
                vertices.Add(new Vector3(x+side*.23f,.605f,-.49f));
                vertices.Add(new Vector3(x+side*.23f,.421f,-.49f));
                for(int i=0;i<3;i++) colours.Add(Blue);
                triangles.Add(n); triangles.Add(n+(side>0 ? 1 : 2)); triangles.Add(n+(side>0 ? 2 : 1));
                Board(new Vector3(x+side*.114f,.513f,-.497f),new Vector3(.30f,.032f,.024f),
                    Gold,Quaternion.Euler(0,0,-side*39));
            }
            // An eight-point embroidered star and a brass centre.
            for(int i=0;i<4;i++)
                Board(new Vector3(x,.949f,-.503f),new Vector3(i%2==0 ? .345f : .261f,.036f,.02f),
                    Trim,Quaternion.Euler(0,0,45*i));
            Board(new Vector3(x,.949f,-.52f),new Vector3(.091f,.091f,.024f),Gold,Quaternion.Euler(0,0,45));
        }

        void Entry()
        {
            // A dark recess, lit rails and a hanging light between open doors.
            Block(0,.753f,-.41f,.84f,1.22f,.054f,Dye(0x381c0d));
            for(int i=0;i<3;i++)
                Block(0,.285f+i*.15f,-.445f,.72f,.052f,.025f,Weather(Pine));
            Block(0,1.31f,-.448f,.029f,.10f,.025f,Iron);
            Block(0,1.205f,-.465f,.255f,.047f,.057f,Gold);
            for(int i=-1;i<=1;i++) Block(.098f*i,1.277f,-.467f,.042f,.10f,.04f,Glass);
            for(int side=-1;side<=1;side+=2)
            {
                Post(.468f*side,.80f,-.474f,.11f,1.26f,.116f,Oak);
                Block(.468f*side,.301f,-.48f,.147f,.157f,.148f,Stone);
                Board(new Vector3(.315f*side,1.245f,-.485f),new Vector3(.33f,.081f,.097f),
                    Oak,Quaternion.Euler(0,0,-side*43));
                var turn=Quaternion.Euler(0,-side*49,0);
                void Door(float x,float y,float z,float w,float h,float d,Color c) =>
                    Board(new Vector3(.39f*side,y,-.485f)+turn*new Vector3(-side*x,0,z),new Vector3(w,h,d),c,turn);
                for(int i=0;i<4;i++)
                    Door(.035f+.07f*i,HallFloor+DoorLeaf/2,0,.068f,DoorLeaf,.043f,Weather(Pine));
                for(int row=0;row<2;row++)
                {
                    Door(.14f,.34f+row*.635f,-.029f,.28f,.043f,.027f,Tar);
                    Door(.22f,.34f+row*.635f,-.053f,.035f,.035f,.028f,Gold);
                }
                Door(.236f,.682f,-.043f,.038f,.108f,.044f,Iron);
            }
            Block(0,1.39f,-.47f,1.07f,.105f,.18f,Oak);
            Block(0,1.466f,-.49f,1.15f,.065f,.26f,Tar);
            for(int i=-2;i<=2;i++)
                Board(new Vector3(.18f*i,1.393f,-.565f),new Vector3(.063f,.063f,.02f),
                    Red,Quaternion.Euler(0,0,45));
        }

        void Roof()
        {
            const int rows=10;
            float Run(float t) => 1.61f*t*(.62f+.38f*t);
            for(int side=-1;side<=1;side+=2)
            {
                for(int row=0;row<rows;row++)
                {
                    float x=Run((float)row/rows), next=Run((row+1f)/rows);
                    float y=HallPitch(x), low=HallPitch(next);
                    var slope=Quaternion.Euler(0,0,-side*Atan2(y-low,next-x)*Rad2Deg);
                    var centre=new Vector3(side*(x+next)/2,(y+low)/2,OriginalCentre);
                    float length=Vector2.Distance(new(x,y),new(next,low));
                    Board(centre,new(length+.024f,.074f,2.66f),Tar,slope);
                    // The lower edge of each course stands proud of the next.
                    var tilt=slope*Quaternion.Euler(0,0,side*12);
                    for(int i=0;i<12+(row%2);i++)
                    {
                        float a=Max(0,i-.5f*(row%2)), b=Min(12,i+1-.5f*(row%2));
                        var tile=centre+slope*Vector3.up*.085f+Vector3.forward*((a+b)*.11f-1.32f);
                        Color shade=Color.Lerp(Dye(0x48322b),Dye(0x916048),.17f+Roll()*.69f);
                        if((row==4 && i==6) || (row==5 && (i==6 || i==7)) || (row==7 && i==4))
                            shade=Weather(Dye(0x85833e));
                        Board(tile,new(length+.033f,.054f,(b-a)*.22f-.008f),shade,tilt);
                        var edge=tile+tilt*new Vector3(side*(length+.034f)*.5f,0,0);
                        Board(edge,new(.006f,.055f,(b-a)*.22f-.008f),Tar,tilt);
                    }
                    for(int end=-1;end<=1;end+=2)
                    {
                        var trim=centre+Vector3.forward*(1.365f*end);
                        Board(trim,new(length+.025f,.153f,.098f),CutOak,slope);
                        Board(trim+slope*Vector3.up*.062f,new(length+.035f,.055f,.114f),Gold,slope);
                    }
                }
                Block(side*1.595f,HallPitch(1.61f),OriginalCentre,.085f,.156f,2.72f,Oak);
                for(int end=-1;end<=1;end+=2)
                {
                    float z=OriginalCentre+1.37f*end;
                    if(end<0)
                    {
                        Beam(new(-side*.256f,2.642f,z),new(side*.281f,3.439f,z),.084f,CutOak);
                        Log(new(side*.284f,3.429f,z-.06f),new(side*.284f,3.429f,z+.06f),.084f,Oak,CutOak);
                        Log(new(side*.284f,3.429f,z-.061f),new(side*.284f,3.429f,z-.075f),.039f,CutOak,Gold);
                    }
                    Beam(new(side*.49f,2.248f,z-end*.046f),new(-side*.142f,2.765f,z-end*.046f),.093f,Oak);
                }
            }
            for(int i=0;i<11;i++)
                Block(0,3.106f,OriginalCentre+(i-5)*.242f,.176f,.123f,.239f,Weather(Bark));
            for(int i=0;i<6;i++)
                Block(OriginalFlue.x,OriginalFlue.y-.14f-i*.114f,OriginalFlue.z,.267f,.112f,.294f,Weather(Stone));
            ChimneyCap(OriginalFlue,.31f,.34f,Stone);
            Belfry();
        }

        void Belfry()
        {
            const float z=.61f;
            // Deck above the ridge cap, with a timber sill on each slope.
            Block(0,3.105f,z,.82f,.137f,.82f,Oak);
            for(int i=-3;i<=3;i++)
                Block(i*.116f,3.191f,z,.114f,.041f,.811f,Weather(Bark));
            for(int side=-1;side<=1;side+=2)
            {
                Block(side*.328f,2.881f,z,.118f,.422f,.714f,Bark);
                Block(side*.399f,3.091f,z,.039f,.045f,.84f,CutOak);
                Block(side*.328f,3.803f,z,.118f,.093f,.856f,Oak);
                for(int end=-1;end<=1;end+=2)
                {
                    float corner=z+end*.319f;
                    Post(side*.317f,3.478f,corner,.083f,.704f,.083f,Heart);
                    Block(side*.317f,3.236f,corner,.109f,.072f,.109f,CutOak);
                    Beam(new(side*.317f,3.56f,corner),new(side*.317f,3.801f,z),.048f,Oak);
                    Beam(new(0,4.163f,z+end*.461f),new(side*.478f,3.792f,z+end*.461f),.079f,Heart);
                }
                var slope=Quaternion.Euler(0,0,-side*38);
                var peak=new Vector3(0,4.163f,z);
                Board(peak+slope*new Vector3(side*.3f,0,0),new(.61f,.07f,.88f),Tar,slope);
                for(int i=0;i<4;i++)
                for(int j=-2;j<=2;j++)
                    Board(peak+slope*new Vector3(side*(i+.5f)*.153f,.06f,j*.175f),
                        new(.17f,.042f,.17f),Weather(Dye(0x684433)),slope*Quaternion.Euler(0,0,side*11));
            }
            Block(0,4.212f,z,.099f,.082f,.98f,Oak);
            Log(new(0,4.22f,z),new(0,4.565f,z),.019f,Oak,Gold);
            Nodule(new(0,4.331f,z),Vector3.one*.053f,Gold);
            Block(0,4.469f,z,.528f,.024f,.026f,Gold);
            for(int side=-1;side<=1;side+=2)
            {
                Beam(new(.274f,4.469f,z),new(.19f,4.469f+side*.046f,z),.026f,Gold);
                Beam(new(-.144f,4.469f,z),new(-.263f,4.469f+side*.055f,z),.047f,Gold);
            }
            Block(0,3.802f,z-.095f,.684f,.093f,.126f,Bark);
            const float hanger=z-.095f;
            Log(new(0,3.716f,hanger),new(0,3.801f,hanger),.039f,Iron,Gold);
            Log(new(0,3.297f,hanger),new(0,3.383f,hanger),.021f,Tar,Gold);
            Nodule(new(0,3.29f,hanger),Vector3.one*.052f,Dye(0xe28c24));
            Bell(hanger);
        }

        void Bell(float z)
        {
            // Turn the hollow lip, waist and crown as one continuous casting.
            const int slices=24;
            var profile=new (float radius,float y)[]{
                (0,3.505f),(.188f,3.36f),(.229f,3.36f),(.233f,3.397f),
                (.203f,3.416f),(.153f,3.493f),(.131f,3.622f),(.136f,3.651f),
                (.122f,3.681f),(.077f,3.718f),(0,3.73f)};
            int start=vertices.Count;
            for(int row=0;row<profile.Length;row++)
            for(int i=0;i<slices;i++)
            {
                float angle=i*2*PI/slices;
                var (radius,y)=profile[row];
                int n=vertices.Count;
                vertices.Add(new(radius*Sin(angle),y,z+radius*Cos(angle)));
                colours.Add(row<2 ? Bark : row==3 || row==7 ? Dye(0xffdf77) : Dye(0xea9526));
                if(row==0) continue;
                int next=start+row*slices+(i+1)%slices;
                triangles.Add(n-slices); triangles.Add(next-slices); triangles.Add(n);
                triangles.Add(n); triangles.Add(next-slices); triangles.Add(next);
            }
        }

        static Vector3 HallPoint(Vector3 p) => new Vector3(p.x*Enlargement,
            p.y+Max(0,p.y-HallFloor)*(Enlargement-1),
            p.z+Max(0,p.z-HallSill)*((HallCentre-HallSill)/1.06f-1));
        internal static Vector3 Flue => HallPoint(OriginalFlue);

        internal Mesh Hall()
        {
            // Reserve only for the finished hall.
            vertices.Capacity=colours.Capacity=39000;
            triangles.Capacity=60000;
            HallFoundation();
            Walls();
            Roof();
            for(int i=0;i<vertices.Count;i++) vertices[i]=HallPoint(vertices[i]);
            return Join("Timber hall");
        }

        Mesh Join(string name)
        {
            var mesh=new Mesh {name=name};
            mesh.SetVertices(vertices);
            if(installation!=null)
            {
                while(installation.Count<vertices.Count) installation.Add(Vector2.zero);
                mesh.SetUVs(1,installation);
            }
            mesh.SetColors(colours);
            mesh.SetTriangles(triangles,0);
            mesh.RecalculateNormals();
            return mesh;
        }
    }
}
