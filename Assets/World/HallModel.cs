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
        const float HallFront=-.16f, HallBack=.24f, EaveLift=.24f;
        const float HallCentre=.50f+(HallBack+HallFront)/2, Extension=HallBack-HallFront;
        static readonly Vector3 Chimney=new Vector3(.73f,2.77f,1.04f);
        internal static Vector3 Flue=>Chimney+Vector3.up*EaveLift;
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

        void Walls()
        {
            Block(0,.79f,HallCentre,2.68f,1.58f,1.69f+Extension,Tar);
            WallPair(-1);
            WallPair(1);
        }

        // Each gable and its neighbouring long wall share the same details.
        // Measure offsets from the middle of the occupied rows, not the gate.
        void WallPair(int end)
        {
            // Twenty boards and three separate window bays along each long wall.
            for(int row=0;row<2;row++)
                for(int i=0;i<8;i++)
                    Block(end*1.34f,row*.12f+.06f,HallCentre+(i-3.5f)*.266f,.11f+Roll()*.03f,.114f,.258f,Weather(Stone));
            for(int i=0;i<20;i++)
            {
                float z=HallCentre+(i-9.5f)*.106f;
                Block(end*1.351f,.91f,z,.055f,1.35f,.104f,Weather(Red));
                Block(end*1.385f,.91f,z-.05f,.02f,1.35f,.013f,Weather(Red));
            }
            for(int bay=-1;bay<=1;bay++)
                Window(new Vector3(end*1.40f,.875f,HallCentre+.66f*bay),-end*90,.93f);

            int gable=vertices.Count;
            for(int row=0;row<2;row++)
                for(int i=0;i<10;i++)
                    Block((i-4.5f)*.274f,row*.12f+.06f,.5f+end*.85f,.267f,.114f,.11f+Roll()*.03f,Weather(Stone));
            for(int i=-12;i<=12;i++)
            {
                float x=i*.108f;
                float top=2.49f-.68f*Abs(x);
                Block(x,(top+.24f)/2,.5f+end*.86f,.107f,top-.24f,.05f,Weather(Red));
                Block(x-.05f,(top+.24f)/2,.5f+end*.893f,.013f,top-.24f,.017f,Weather(Red));
            }
            for(int side=-1;side<=1;side+=2)
            {
                Post(1.34f*side,.925f,.5f+end*.875f,.116f,1.41f,.12f,Trim);
                if(end<0) Pennant(.91f*side);
                else Window(new Vector3(.74f*side,.875f,1.407f),180,1);
            }
            Block(0,1.54f,.5f+end*.905f,2.75f,.079f,.067f,Trim);
            // Replacement boards below the gable, still waiting for a coat of red.
            for(int i=0;i<3;i++)
            {
                float x=(.54f+i*.108f)*end;
                float height=.47f-.086f*i;
                float z=.5f+end*.896f;
                Block(x,1.6f+height/2,z,.101f,height,.027f,i==0 ? Heart : Bark);
                Block(x,1.66f,z+end*.018f,.024f,.024f,.016f,Iron);
            }
            Block(0,1.49f,.5f+end*.914f,2.65f,.033f,.06f,Gold);
            for(int side=-1;side<=1;side+=2)
            {
                for(int i=0;i<4;i++)
                {
                    float x=.36f+i*.182f;
                    Board(new Vector3(side*x,2.26f-.68f*x,.5f+end*.925f),new Vector3(.096f,.096f,.05f),
                        i%2==0 ? Trim : Gold,Quaternion.Euler(0,0,45));
                }
            }
            Window(new Vector3(0,1.93f,.5f+end*.915f),end<0 ? 0 : 180,.76f);
            if(end<0) Entry();
            for(int i=gable;i<vertices.Count;i++)
                vertices[i]+=Vector3.forward*(end<0 ? HallFront : HallBack);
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
            Block(0,1.195f,-.448f,.029f,.275f,.025f,Iron);
            Block(0,1.044f,-.465f,.255f,.047f,.057f,Gold);
            for(int i=-1;i<=1;i++) Block(.098f*i,1.116f,-.467f,.042f,.10f,.04f,Glass);
            for(int side=-1;side<=1;side+=2)
            {
                Post(.468f*side,.80f,-.474f,.11f,1.26f,.116f,Trim);
                Block(.468f*side,.301f,-.48f,.147f,.157f,.148f,Stone);
                Board(new Vector3(.315f*side,1.245f,-.485f),new Vector3(.33f,.081f,.097f),
                    Trim,Quaternion.Euler(0,0,-side*43));
                var turn=Quaternion.Euler(0,-side*49,0);
                void Door(float x,float y,float z,float w,float h,float d,Color c) =>
                    Board(new Vector3(.39f*side,y,-.485f)+turn*new Vector3(-side*x,0,z),new Vector3(w,h,d),c,turn);
                for(int i=0;i<4;i++)
                    Door(.035f+.07f*i,.671f,0,.068f,.907f,.043f,Weather(Pine));
                for(int row=0;row<2;row++)
                {
                    Door(.14f,.34f+row*.635f,-.029f,.28f,.043f,.027f,Tar);
                    Door(.22f,.34f+row*.635f,-.053f,.035f,.035f,.028f,Gold);
                }
                Door(.236f,.646f,-.043f,.038f,.108f,.044f,Iron);
            }
            Block(0,1.39f,-.47f,1.07f,.105f,.18f,Trim);
            Block(0,1.466f,-.49f,1.15f,.065f,.26f,Tar);
            for(int i=-2;i<=2;i++)
                Board(new Vector3(.18f*i,1.393f,-.565f),new Vector3(.063f,.063f,.02f),
                    Red,Quaternion.Euler(0,0,45));
            Block(0,.085f,-.51f,.98f,.17f,.225f,Stone);
            Block(0,.042f,-.686f,1.08f,.084f,.16f,Weather(Stone));
        }

        void Roof()
        {
            // Parallel overlapping courses, staggered joints and occasional lichen.
            for(int side=-1;side<=1;side+=2)
            {
                var pitch=Quaternion.Euler(0,0,-side*Atan(.68f)*Rad2Deg);
                void Tile(float u,float lift,float z,float w,float h,float d,Color dye) =>
                    Board(new Vector3(0,2.49f,z)+pitch*new Vector3(side*u,lift,0),
                        new Vector3(w,h,d),dye,pitch);
                Tile(.93f,0,HallCentre,1.86f,.095f,2.11f+Extension,Tar);
                for(int row=0;row<11;row++)
                {
                    float start=-.545f+HallFront;
                    for(int i=0;i<17 && start<1.53f+HallBack;i++)
                    {
                        float width=Min(1.545f+HallBack-start,i==0 && row%2==1 ? .085f : .166f+Roll()*.032f);
                        Color slate=Color.Lerp(Dye(0x554435),Dye(0x987251),.32f+.4f*Roll());
                        float moss=PerlinNoise(row*.31f+side*7,start*1.6f+12);
                        if(moss+.19f*Roll()>.75f)
                            slate=Color.Lerp(Dye(0x5e622b),Dye(0x899244),Roll());
                        Tile(.094f+.169f*row,.071f+Roll()*.013f,start+width*.5f,
                            .160f,.045f,width-.009f,slate);
                        start+=width;
                    }
                }
                for(int end=-1;end<=1;end+=2)
                {
                    Tile(.94f,.027f,HallCentre+end*(1.071f+Extension/2),1.93f,.104f,.081f,Trim);
                    Tile(.94f,.087f,HallCentre+end*(1.072f+Extension/2),1.93f,.023f,.086f,Gold);
                    for(int i=0;i<10;i++)
                        Tile(.119f+.183f*i,.026f,HallCentre+end*(1.119f+Extension/2),.061f,.047f,.023f,Red);
                }
                Tile(1.846f,-.03f,HallCentre,.087f,.127f,2.18f+Extension,Weather(Pine));
                for(int i=0;i<11;i++)
                    Tile(1.787f,-.132f,HallCentre+(i-5)*.226f,.157f,.103f,.072f,Trim);
            }
            Block(0,2.584f,HallCentre,.148f,.104f,2.235f+Extension,Weather(Pine));
            for(int i=0;i<7;i++)
                Block(Chimney.x,Chimney.y-.14f-i*.106f,Chimney.z,.267f+.019f*Roll(),.103f,.31f,Weather(Stone));
            ChimneyCap(Chimney,.35f,.387f,Slate);
            for(int end=-1;end<=1;end+=2)
            {
                float z=HallCentre+end*(1.07f+Extension/2);
                Post(0,2.636f,z,.105f,.28f,.106f,Red);
                Block(0,2.694f,z,.144f,.044f,.15f,Gold);
                Nodule(new Vector3(0,2.797f,z),new Vector3(.075f,.104f,.075f),Gold);
            }
        }

        internal Mesh Hall()
        {
            Walls();
            Roof();
            // Lift the eaves and chimney together, leaving the threshold fixed.
            for(int i=0;i<vertices.Count;i++)
            {
                var point=vertices[i];
                point.y+=EaveLift*InverseLerp(1.29f,1.58f,point.y);
                vertices[i]=point;
            }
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
