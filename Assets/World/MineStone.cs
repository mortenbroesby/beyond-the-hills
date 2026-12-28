using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        // Clockwise rims seen from below. Each point fixes the outline and
        // height of a broken edge. Local +Z faces the gallery.
        enum Cut { Fin, Shelf, Tooth, Saddle, Spur, Wedge, Step, Drum, Flake, Split }
        static readonly Vector3[][] Rims={
            // Long rising fin with a clipped summit.
            new Vector3[]{new(-48,24,-19),new(-24,43,-46),new(30,93,-40),new(49,87,-23),new(43,73,9),new(15,54,38),new(-26,22,47),new(-50,16,24)},
            // Wide shelf with a notch along the lip.
            new Vector3[]{new(-50,52,-21),new(-28,86,-44),new(14,79,-47),new(46,66,-28),new(48,54,16),new(27,52,43),new(10,48,32),new(-19,41,49),new(-44,54,29)},
            // Tall tooth, broken off towards the gallery.
            new Vector3[]{new(-32,72,-39),new(-6,96,-47),new(32,81,-33),new(47,54,0),new(30,39,42),new(8,28,47),new(-41,49,21),new(-50,56,-7)},
            // Two shoulders either side of a deep diagonal break.
            new Vector3[]{new(-48,75,-23),new(-24,89,-45),new(1,63,-29),new(30,84,-41),new(49,71,-9),new(32,61,40),new(4,38,27),new(-32,56,48),new(-50,58,14)},
            // Narrow projecting spur.
            new Vector3[]{new(-46,49,-35),new(-16,77,-49),new(20,88,-35),new(50,72,-8),new(8,47,45),new(-12,33,50),new(-37,28,18)},
            // Fallen wedge.
            new Vector3[]{new(-49,18,-5),new(-24,37,-42),new(26,79,-40),new(46,81,-14),new(49,63,21),new(22,51,48),new(-25,22,36)},
            // Stepped outcrop.
            new Vector3[]{new(-48,58,-34),new(8,86,-46),new(23,82,-23),new(48,61,-20),new(46,44,32),new(18,33,49),new(-11,46,26),new(-37,43,36),new(-50,61,3)},
            // Rounded block with broad facets.
            new Vector3[]{new(-44,57,-19),new(-21,72,-43),new(14,84,-48),new(41,76,-26),new(49,53,10),new(30,46,38),new(0,39,50),new(-32,49,42),new(-49,56,13)},
            // Thin blade of scree.
            new Vector3[]{new(-50,28,-21),new(-14,62,-41),new(39,70,-35),new(48,44,-14),new(23,37,35),new(-17,41,49),new(-43,30,12)},
            // Loose stone with three fracture lines meeting at its crown.
            new Vector3[]{new(-45,40,-23),new(-21,76,-45),new(20,82,-39),new(46,68,-11),new(41,52,27),new(16,44,45),new(-16,40,44),new(-47,33,23)}
        };

        void Stratum(Cut cut,Vector3 foot,Vector3 size,Quaternion tilt,Color stone,bool flip=false)
        {
            var rim=Rims[(int)cut];
            // Keep each silhouette's creases, splitting long edges around
            // individual chips. Small pieces of scree use only the main rim.
            int samples=size.x>.6f ? 3 : 1;
            int count=rim.Length*samples;
            Vector3 Place(Vector3 v) => foot+tilt*Vector3.Scale(size,v*.01f);
            Vector3 Corner(int i)
            {
                var v=rim[(flip ? rim.Length-i : i)%rim.Length];
                if(flip) v.x=-v.x;
                return v;
            }
            int first=vertices.Count;
            int Index(int i,int band) => first+i%count*7+band;
            void Vertex(Vector3 p,float light)
            {
                vertices.Add(p);
                var tone=stone*light;
                tone.a=cut==Cut.Shelf ? .56f : .45f;
                colours.Add(tone);
            }
            var crown=new Vector3(cut==Cut.Fin ? (flip ? -24 : 24) : 6,cut==Cut.Flake ? 68 : cut==Cut.Saddle ? 62 : cut==Cut.Fin ? 74 : 88,-9);
            for(int i=0;i<rim.Length;i++)
            {
                float value=.88f+Roll()*.23f;
                for(int s=0;s<samples;s++)
                {
                    float nick=((i*43+(int)cut*29+s*17)%19)/19f;
                    var v=Vector3.Lerp(Corner(i),Corner(i+1),s==0 ? 0 : s==1 ? .18f+.3f*nick : .88f);
                    float chip=s==1 ? .035f+.084f*nick : .012f*nick;
                    Vector3 Slice(float width,float y) => new(v.x*width+y*.09f,y,v.z*width-y*.135f);
                    var shoulder=Slice(.92f-chip,v.y*(1-chip));
                    bool shelf=cut==Cut.Shelf;
                    Vertex(Place(Slice(shelf ? .76f : 1.06f,-12)),value*.42f);
                    Vertex(Place(Slice((shelf ? 1.12f : 1.02f)-chip,v.y*(.32f+.12f*nick))),value*.73f);
                    Vertex(Place(Slice(1.04f-2*chip,v.y*.62f)),value*.84f);
                    Vertex(Place(Slice(.99f-chip,v.y*(.92f-chip))),value*.97f);
                    Vertex(Place(shoulder),value*1.29f);
                    // A second normal on the top lip keeps the bevel legible.
                    Vertex(Place(shoulder),value*1.12f);
                    var inner=Vector3.Lerp(shoulder,crown,.38f+nick*.19f);
                    inner.y+=nick*5-1;
                    Vertex(Place(inner),value*(.92f+.21f*nick));
                }
            }
            int tip=vertices.Count;
            Vertex(Place(crown),1.14f);
            for(int i=0;i<count;i++)
            {
                for(int band=0;band<=5;band++)
                {
                    if(band==4) continue;
                    int a=Index(i,band),b=Index(i+1,band);
                    triangles.Add(a); triangles.Add(a+1); triangles.Add(b+1);
                    triangles.Add(a); triangles.Add(b+1); triangles.Add(b);
                }
                triangles.Add(Index(i,6)); triangles.Add(tip); triangles.Add(Index(i+1,6));
                if(cut!=Cut.Split || i%samples!=0 || !(i/samples is 1 or 4 or 6)) continue;
                // Follow the actual crown and broken shoulder down to the base.
                var joint=vertices[Index(i,6)];
                Beam(vertices[tip],joint,.036f,Tar);
                Beam(joint,vertices[Index(i,5)],.033f,Tar);
                for(int j=4;j>1;j--) Beam(vertices[Index(i,j)],vertices[Index(i,j-1)],.03f,Tar);
                if(i/samples==4) Beam(joint,Vector3.Lerp(joint,vertices[Index(i+2,5)],.56f),.024f,Burnished);
            }
        }

        // Tangent is along the face. The two toes lean in the same direction
        // as the summit, even when the entire outcrop is mirrored.
        void Fin(Vector3 p,Quaternion turn,float h,Color tone,bool flip)
        {
            var forward=turn*Vector3.forward;
            var right=turn*Vector3.right*(flip ? -1 : 1);
            Stratum(Cut.Fin,p,new(2.84f,h,1.31f),turn,tone,flip);
            Stratum(Cut.Fin,p+forward*.31f-right*.32f,new(2.15f,h*.65f,.91f),turn,tone,flip);
            Stratum(Cut.Wedge,p+forward*.62f+right*.14f,new(1.47f,h*.46f,.58f),turn,tone,flip);
        }

        void Shelf(Vector3 p,Quaternion turn,float h,Color tone,bool flip)
        {
            var forward=turn*Vector3.forward;
            Stratum(Cut.Drum,p,new(2.28f,h*.83f,1.15f),turn,Color.Lerp(tone,Slate,.4f),flip);
            Stratum(Cut.Shelf,p+Vector3.up*(h*.48f)+forward*.07f,new(2.87f,h*.59f,1.51f),turn,tone,flip);
            Stratum(Cut.Flake,p+forward*.45f,new(1.94f,h*.43f,.7f),turn,tone,flip);
        }

        void Ledge(Vector3 p,float h,Color wall,Vector3 inward,bool loading)
        {
            var turn=Quaternion.LookRotation(inward);
            var side=turn*Vector3.right;
            var flip=Roll()<.5f;
            var foot=p-Vector3.up*.08f;
            if(loading) h=.41f;
            var tone=Color.Lerp(wall,Dye(0x747582),.45f);
            int type=(int)(Roll()*8);
            if(!loading && type==0) Fin(foot,turn,h,tone,flip);
            else if(!loading && type==1) Shelf(foot,turn,h,tone,flip);
            else
            {
                Stratum((Cut)type,foot,new(2.12f,h*1.09f,1.58f),turn,tone,flip);
                if(loading) return;
                var lean=turn*Quaternion.Euler(-7,Roll()*13-6,9);
                Stratum(Roll()<.5f ? Cut.Fin : Cut.Step,foot+inward*.28f-side*.21f,
                    new(1.87f,h*.89f,.91f),lean,Color.Lerp(tone,Slate,.28f),flip);
                Stratum(Roll()<.5f ? Cut.Shelf : Cut.Wedge,foot+inward*.54f+side*.12f,
                    new(1.38f,h*.51f,.64f),lean,tone,!flip);
            }
            for(int i=-1;i<=1;i++)
                Stratum(i==0 ? Cut.Flake : Cut.Drum,p+inward*.79f+side*(i*.33f),
                    new(.18f+Roll()*.29f,.08f+Roll()*.22f,.17f+Roll()*.23f),
                    turn*Quaternion.Euler(0,Roll()*90,7),Weather(tone),i<0);
        }
    }
}
