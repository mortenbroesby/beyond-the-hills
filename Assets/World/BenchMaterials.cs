using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        static readonly Color Copper=Dye(0xc95b2e), Burnished=Dye(0xffad62), Patina=Dye(0x3f9182);

        // Independent faces keep cut timber, hammered metal and fractures crisp at close range.
        void Facet(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color colour)
        {
            int n=vertices.Count;
            vertices.Add(a); vertices.Add(b); vertices.Add(c); vertices.Add(d);
            for(int i=0;i<4;i++) colours.Add(colour);
            triangles.Add(n); triangles.Add(n+1); triangles.Add(n+2);
            triangles.Add(n); triangles.Add(n+2); triangles.Add(n+3);
        }

        static Vector3 Radial(float r,float h,float angle) => new Vector3(r*Cos(angle),h,r*Sin(angle));

        void Band(float bottom,float r,float top,float radius,Color colour,int count=40)
        {
            for(int i=0;i<count;i++)
            {
                float a=i*2*PI/count,b=(i+1)*2*PI/count;
                Facet(Radial(r,bottom,a),Radial(radius,top,a),Radial(radius,top,b),Radial(r,bottom,b),colour);
            }
        }

        internal Mesh CopperLoad()
        {
            void Nugget(Vector3 centre,Vector3 size,Color body,Color highlight)
            {
                const int count=9;
                var bottom=new Vector3[count];
                var waist=new Vector3[count];
                var crown=new Vector3[count];
                for(int i=0;i<count;i++)
                {
                    float a=2*PI*(i+Roll()*.24f)/count;
                    Vector3 Point(float r,float h)=>centre+Vector3.Scale(size,Radial(r,h,a));
                    bottom[i]=Point(.53f+.26f*Roll(),-.68f);
                    waist[i]=Point(.78f+.28f*Roll(),Roll()*.48f-.26f);
                    crown[i]=Point(.32f+.31f*Roll(),.61f+.3f*Roll());
                }
                for(int i=0;i<count;i++)
                {
                    int j=(i+1)%count;
                    Facet(bottom[i],waist[i],waist[j],bottom[j],Weather(body*.79f));
                    Facet(waist[i],crown[i],crown[j],waist[j],Weather(body));
                    var peak=centre+Vector3.up*size.y;
                    Facet(crown[i],peak,peak,crown[j],Weather(highlight));
                    var foot=centre-Vector3.up*size.y*.73f;
                    Facet(bottom[j],foot,foot,bottom[i],body*.6f);
                }
            }
            Nugget(Vector3.zero,new Vector3(.198f,.129f,.151f),Slate,Dye(0x838789));
            for(int i=0;i<17;i++)
            {
                float a=i*2*PI/17;
                var p=new Vector3(.139f*Cos(a),.024f+.035f*Sin(3*a),.112f*Sin(a));
                bool metal=i%3!=0;
                Nugget(p,Vector3.one*(.031f+.032f*Roll()),metal?Copper:Patina,metal?Burnished:Dye(0x81bda3));
            }
            for(int i=-3;i<=3;i++)
                Nugget(new Vector3(i*.033f,.113f-Abs(i)*.012f,i*.017f),Vector3.one*(.024f+.019f*Roll()),Copper,Burnished);
            return Join("Veined copper ore");
        }

        internal Mesh CopperBar()
        {
            Vector3 Corner(int i,float y,float inset)
            {
                float x=i is 0 or 7 ? .19f : i is 1 or 6 ? .17f : i is 2 or 5 ? -.17f : -.19f;
                float z=i is 0 or 3 ? .067f : i is 1 or 2 ? .087f : i is 4 or 7 ? -.067f : -.087f;
                return new Vector3(x-inset*Sign(x),y,z-inset*Sign(z));
            }
            for(int i=0;i<8;i++)
            {
                int j=(i+1)%8;
                void Edge(float y,float inset,float top,float bevel,Color color) =>
                    Facet(Corner(i,y,inset),Corner(i,top,bevel),Corner(j,top,bevel),Corner(j,y,inset),color);
                Edge(0,.01f,.009f,0,Dye(0x83371e));
                Edge(.009f,0,.079f,.012f,Weather(Copper));
                Edge(.079f,.012f,.088f,.024f,Burnished);
                Facet(Corner(i,.088f,.024f),Vector3.up*.088f,Vector3.up*.088f,Corner(j,.088f,.024f),Dye(0xe8874e));
                Facet(Corner(j,0,.01f),Vector3.zero,Vector3.zero,Corner(i,0,.01f),Copper);
            }
            // Foundry stamp and two shallow score lines.
            for(int s=-1;s<=1;s+=2)
            {
                Block(.115f*s,.089f,0,.006f,.003f,.12f,Copper);
                for(int i=0;i<2;i++)
                    Beam(new Vector3(.045f*s,.09f,.008f-i*.033f),new Vector3(0,.09f,.045f-i*.033f),.009f,Tar);
            }
            return Join("Stamped copper");
        }

        internal Mesh WireReel()
        {
            for(int i=0;i<2;i++)
            {
                float y=i*.246f;
                Band(y,.042f,y,.154f,Bark);
                Band(y,.154f,y+.009f,.164f,Heart);
                Band(y+.009f,.164f,y+.026f,.164f,Bark);
                Band(y+.026f,.164f,y+.036f,.152f,Heart);
                Band(y+.036f,.152f,y+.036f,.042f,Pine);
            }
            Band(.282f,.042f,0,.042f,Iron);
            Band(.036f,.117f,.246f,.117f,Dye(0x79391d));
            for(int i=0;i<12;i++)
            {
                float y=.036f+.0175f*i;
                Band(y,.116f,y+.006f,.129f,Copper);
                // A broken streak of reflected light across the polished turns.
                for(int j=0;j<40;j++)
                {
                    float a=j*PI/20,b=(j+1)*PI/20;
                    float glint=Pow(Max(0,Cos(a+2.35f+.05f*Sin(i))),18);
                    Facet(Radial(.129f,y+.006f,a),Radial(.129f,y+.013f,a),
                        Radial(.129f,y+.013f,b),Radial(.129f,y+.006f,b),
                        Color.Lerp(Dye(0xda592c),Dye(0xffcd86),glint));
                }
                Band(y+.013f,.129f,y+.0175f,.116f,Burnished);
            }
            Band(.282f,.074f,.284f,.043f,Gold);
            Band(.282f,.136f,.283f,.131f,Bark);
            for(int i=0;i<4;i++)
            {
                float a=i*PI/2;
                Log(Radial(.102f,.281f,a),Radial(.102f,.286f,a),.006f,Iron,Gold);
            }
            Beam(new Vector3(-.12f,.098f,0),new Vector3(-.115f,.072f,-.161f),.014f,Burnished);
            Beam(new Vector3(-.115f,.072f,-.161f),new Vector3(-.181f,.04f,-.19f),.014f,Copper);
            return Join("Copper winding");
        }

        internal Mesh WoodenGear()
        {
            // A single bored wheel with twelve tapered teeth, pinned spokes and a brass bush.
            const int count=72;
            Vector3 Tooth(int i,float h,float trim)
            {
                float radius=i%6 is 2 or 3 ? .192f : i%6 is 1 or 4 ? .154f : .145f;
                return Radial(radius-trim,h,i*2*PI/count);
            }
            for(int i=0;i<count;i++)
            {
                int j=i+1;
                float a=i*2*PI/count,b=j*2*PI/count;
                Facet(Tooth(i,0,0),Tooth(i,.049f,0),Tooth(j,.049f,0),Tooth(j,0,0),Weather(Bark));
                Facet(Tooth(i,.049f,0),Tooth(i,.057f,.007f),Tooth(j,.057f,.007f),Tooth(j,.049f,0),Heart);
                Facet(Tooth(i,.057f,.007f),Radial(.111f,.057f,a),Radial(.111f,.057f,b),Tooth(j,.057f,.007f),Weather(Pine));
                Facet(Tooth(j,0,0),Radial(.111f,0,b),Radial(.111f,0,a),Tooth(i,0,0),Bark);
            }
            Band(.057f,.111f,0,.111f,Tar,count);
            for(int i=0;i<6;i++)
            {
                float a=2*PI*i/6;
                Beam(Radial(.038f,.027f,a),Radial(.123f,.027f,a),.043f,Heart);
                Log(Radial(.124f,.056f,a),Radial(.124f,.063f,a),.008f,Iron,Gold);
            }
            Band(0,.061f,.063f,.061f,Bark);
            Band(.063f,.061f,.065f,.045f,Heart);
            Band(.065f,.045f,.076f,.038f,Gold);
            Band(.076f,.038f,.076f,.024f,Ochre);
            Band(.076f,.024f,0,.024f,Iron);
            Band(0,.024f,0,.061f,Bark);
            return Join("Oak gear");
        }
    }
}
