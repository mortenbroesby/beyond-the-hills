using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    // One joined mesh. X spans the parcel, the gate is on the -Z side
    // and the last walking row remains outside the walls.
    internal sealed class HallModel
    {
        internal static readonly Vector3 Flue=new Vector3(.73f,2.77f,.84f);
        readonly List<Vector3> vertices=new List<Vector3>();
        readonly List<Color> colours=new List<Color>();
        readonly List<int> triangles=new List<int>();
        readonly System.Random random=new System.Random(184);
        static Color Dye(int hex) => new Color32((byte)(hex>>16),(byte)(hex>>8),(byte)hex,255);
        static readonly Color Red=Dye(0x9c4333),Trim=Dye(0xe9dcc1),Pine=Dye(0xa57b53),
            Tar=Dye(0x48362c),Iron=Dye(0x33302c),Stone=Dye(0x867c6d);
        // Alpha marks panes so the shared daylight clock can warm them.
        static readonly Color Glass=new Color(.27f,.32f,.31f,0);
        float Roll() => (float)random.NextDouble();
        Color Weather(Color c) => Color.Lerp(c*.81f,c*1.12f,Roll());

        void Board(Vector3 centre,Vector3 size,Color tint,Quaternion rotation)
        {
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
        }

        void Walls()
        {
            Block(0,.79f,.50f,2.68f,1.58f,1.69f,Tar);
            for(int row=0;row<2;row++)
            {
                for(int i=0;i<10;i++)
                    Block((i-4.5f)*.274f,row*.12f+.06f,-.35f,.267f,.114f,.11f+Roll()*.03f,Weather(Stone));
                for(int i=0;i<6;i++)
                    Block(-1.34f,row*.12f+.06f,.5f+(i-2.5f)*.29f,.11f+Roll()*.03f,.114f,.28f,Weather(Stone));
            }
            for(int i=-12;i<=12;i++)
            {
                float x=i*.108f;
                float top=2.49f-.68f*Abs(x);
                Block(x,(top+.24f)/2,-.36f,.107f,top-.24f,.05f,Weather(Red));
                Block(x-.05f,(top+.24f)/2,-.393f,.013f,top-.24f,.017f,Weather(Red));
            }
            for(int i=0;i<16;i++)
            {
                float z=.50f+(i-7.5f)*.108f;
                Block(-1.351f,.91f,z,.055f,1.35f,.105f,Weather(Red));
                Block(-1.385f,.91f,z-.05f,.02f,1.35f,.013f,Weather(Red));
            }
            for(int side=-1;side<=1;side+=2)
            {
                Block(1.34f*side,.925f,-.375f,.116f,1.41f,.12f,Trim);
                Window(new Vector3(.85f*side,.875f,-.407f),0,1);
                Window(new Vector3(-1.40f,.875f,.50f+.414f*side),90,.93f);
            }
            Block(-1.35f,.925f,1.34f,.13f,1.41f,.116f,Trim);
            Block(0,1.54f,-.405f,2.75f,.068f,.067f,Pine);
            for(int side=-1;side<=1;side+=2)
            {
                Board(new Vector3(side*.82f,1.754f,-.411f),new Vector3(.054f,.55f,.054f),
                    Weather(Pine),Quaternion.Euler(0,0,side*40));
            }
            Window(new Vector3(0,1.93f,-.415f),0,.76f);
        }

        void Entry()
        {
            Block(0,.746f,-.41f,.81f,1.21f,.09f,Tar);
            for(int i=0;i<8;i++)
                Block((i-3.5f)*.083f,.753f,-.463f,.08f,1.12f,.025f,Weather(Pine));
            for(int side=-1;side<=1;side+=2)
            {
                Block(.385f*side,.774f,-.474f,.084f,1.24f,.116f,Trim);
                Block(.074f*side,.745f,-.503f,.026f,.111f,.046f,Iron);
                for(int row=0;row<2;row++)
                    Block(.255f*side,.41f+row*.68f,-.49f,.17f,.035f,.023f,Iron);
                Block(.50f*side,1.18f,-.48f,.075f,.125f,.09f,Glass);
                Block(.50f*side,1.26f,-.48f,.105f,.041f,.12f,Iron);
            }
            Block(0,1.39f,-.47f,.97f,.105f,.18f,Trim);
            Block(0,1.466f,-.49f,1.07f,.065f,.26f,Tar);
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
                Tile(.93f,0,.5f,1.86f,.095f,2.11f,Tar);
                for(int row=0;row<11;row++)
                {
                    float start=-.545f;
                    for(int i=0;i<14 && start<1.53f;i++)
                    {
                        float width=Min(1.545f-start,i==0 && row%2==1 ? .085f : .166f+Roll()*.032f);
                        Color slate=Color.Lerp(Dye(0x64584b),Dye(0x8c8274),Roll());
                        if(Roll()<.14f) slate=Color.Lerp(slate,Dye(0x727340),.72f);
                        Tile(.094f+.169f*row,.071f+Roll()*.013f,start+width*.5f,
                            .160f,.045f,width-.009f,slate);
                        start+=width;
                    }
                }
                Tile(.94f,.027f,-.571f,1.93f,.104f,.081f,Trim);
                Tile(1.846f,-.03f,.5f,.087f,.127f,2.18f,Weather(Pine));
            }
            Block(0,2.584f,.5f,.148f,.104f,2.235f,Weather(Pine));
            for(int i=0;i<7;i++)
                Block(Flue.x,Flue.y-.14f-i*.106f,Flue.z,.267f+.019f*Roll(),.103f,.31f,Weather(Stone));
            Block(Flue.x,Flue.y-.052f,Flue.z,.35f,.104f,.387f,Iron);
            Block(Flue.x,Flue.y+.002f,Flue.z,.17f,.01f,.195f,Dye(0x171816));
        }

        internal Mesh Build()
        {
            Walls();
            Entry();
            Roof();
            var mesh=new Mesh {name="Timber hall"};
            mesh.SetVertices(vertices);
            mesh.SetColors(colours);
            mesh.SetTriangles(triangles,0);
            mesh.RecalculateNormals();
            return mesh;
        }
    }
}
