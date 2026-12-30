using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        // Built once for all landings. Local -Z faces the rails.
        internal Mesh MountainDoor()
        {
            var iron=Dye(0x291e22);
            var brass=Dye(0xffbb4e);
            var oak=Dye(0x552116);
            Vector3 Arc(float a,float r,float z) => new(r*Cos(a),r*Sin(a),z);
            void Ring(float r,float z,float tube,Color metal)
            {
                for(int i=0;i<64;i++)
                    Beam(Arc(i*PI/32,r,z),Arc((i+1)*PI/32,r,z),tube,metal);
            }

            // Recessed red staves with a fine shadow joint between boards.
            for(int i=-6;i<=6;i++)
            {
                float x=i*.15f;
                var red=Weather(Dye(i%2==0 ? 0xc12312 : 0xa6160d));
                red.a=.35f;
                for(int j=0;j<6;j++)
                {
                    float l=x-.072f+j*.024f,r=l+.024f;
                    float a=Sqrt(1-l*l),b=Sqrt(1-r*r);
                    Facet(new(l,-a,0),new(l,a,0),new(r,b,0),new(r,-b,0),red);
                }
            }
            // Wedge-shaped granite blocks and a bevel around the opening.
            for(int i=0;i<24;i++)
            {
                float a=i*PI/12,b=a+PI/12;
                float r=1.31f+Roll()*.09f;
                float front=-.13f-Roll()*.05f;
                var stone=Weather(Dye(i==6 ? 0xae9372 : 0x8c8276));
                stone.a=.45f;
                Facet(Arc(a,0,.03f),Arc(b,1.08f,.03f),Arc(a,1.08f,.03f),Arc(a,0,.03f),oak);
                // Recessed mortar follows the arch so there are no open seams.
                Facet(Arc(a,1,.08f),Arc(b,1,.08f),Arc(b,1.31f,.08f),Arc(a,1.31f,.08f),Slate);
                a+=.004f; b-=.004f;
                void Course(float inner,float z,float outer,float end) =>
                    Facet(Arc(a,inner,z),Arc(b,inner,z),Arc(b,outer,end),Arc(a,outer,end),stone);
                Course(1,.32f,1,front+.05f);
                Course(1,front+.05f,1.05f,front);
                Course(1.05f,front,r-.04f,front);
                Course(r-.04f,front,r,front+.06f);
                Course(r,front+.06f,r,.76f);
                Course(r,.76f,1,.32f);
            }
            Ring(.96f,-.04f,.062f,oak);
            Ring(.91f,-.043f,.022f,brass);
            for(int side=-1;side<=1;side+=2)
            {
                float y=side*.43f;
                Block(.61f,y,-.066f,.51f,.094f,.061f,iron);
                Block(.83f,y,-.088f,.1f,.26f,.094f,iron);
                for(int i=0;i<3;i++) Nodule(new(.41f+i*.19f,y,-.104f),Vector3.one*.027f,brass);
            }
            // Ring pull, raised stem and paired leaves echo the interior painting.
            Nodule(new(-.58f,.08f,-.077f),new(.087f,.087f,.072f),brass);
            for(int i=0;i<24;i++)
            {
                Vector3 Pull(int j) => new Vector3(-.58f,-.05f,-.147f)+Arc(j*PI/12,.135f,0);
                Log(Pull(i),Pull(i+1),.023f,brass,brass);
            }
            Beam(new(0,-.62f,-.032f),new(0,.61f,-.032f),.03f,brass);
            for(int i=0;i<4;i++)
            for(int side=-1;side<=1;side+=2)
            {
                float y=-.47f+i*.26f;
                Nodule(new(.135f*side,y+.115f,-.036f),new(.177f,.047f,.024f),brass,false,side*39);
            }
            Nodule(new(0,.62f,-.036f),new(.061f,.144f,.024f),brass);
            Block(0,-1.03f,-.12f,1.4f,.12f,.58f,Slate);
            // Small crystal shelves bridge the sill and the recessed gallery wall.
            for(int side=-1;side<=1;side+=2)
            {
                var basePoint=new Vector3(side*1.29f,-1.06f,-.12f);
                Stratum(Cut.Shelf,basePoint,new(1.38f,.51f,.89f),Quaternion.identity,Slate,side<0);
                Stratum(Cut.Drum,basePoint+new Vector3(side*.32f,0,.22f),
                    new(.93f,1.06f,.79f),Quaternion.identity,Slate,side>0);
                var tint=ValleyWorld.GemColor(side<0 ? 3 : 1);
                for(int i=-1;i<=1;i++)
                    Crystal(basePoint+new Vector3(i*.15f,.32f,-.12f),.092f,i==0 ? .55f : .38f,tint,i*23);
            }
            return Join("Mosgrim’s round door");
        }
    }
}
