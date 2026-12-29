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

        void Stratum(Cut cut,Vector3 foot,Vector3 size,Quaternion tilt,Color stone,bool flip=false,
            System.Action<int,Vector3,Vector3,Vector3> capFace=null)
        {
            var rim=Rims[(int)cut];
            int count=rim.Length;
            Vector3 Place(Vector3 v) => foot+tilt*Vector3.Scale(size,v*.01f);
            Vector3 Point(int i,int band)
            {
                var v=rim[(flip ? count-i%count : i)%count];
                if(flip) v.x=-v.x;
                float bevel=band==0 ? 1.06f : band==1 ? 1.02f : band==2 ? .99f : .89f;
                float y=band==0 ? -12 : band==1 ? v.y*.54f : band==2 ? v.y-4 : v.y;
                return Place(new Vector3(v.x*bevel+y*.09f,y,v.z*bevel-y*.135f));
            }
            Vector3 peak=Place(new(6,cut==Cut.Flake ? 68 : cut==Cut.Saddle ? 62 : 88,-9));
            Color Tone(float factor)
            {
                var c=stone*factor;
                c.a=.45f; // Rock material in the shared mine shader.
                return c;
            }
            for(int i=0;i<count;i++)
            {
                float value=.88f+Roll()*.23f;
                var a=Point(i,0);
                var b=Point(i+1,0);
                for(int band=1;band<=3;band++)
                {
                    var c=Point(i,band);
                    var d=Point(i+1,band);
                    Facet(a,c,d,b,Tone(value*(band==1 ? .61f : band==2 ? .94f : 1.47f)));
                    a=c;
                    b=d;
                }
                int n=vertices.Count;
                capFace?.Invoke(i,a,peak,b);
                vertices.Add(a); vertices.Add(peak); vertices.Add(b);
                var cap=Tone(value*1.08f);
                for(int j=0;j<3;j++) { triangles.Add(n+j); colours.Add(cap); }
                if(cut==Cut.Split && (i==1 || i==4 || i==6))
                {
                    var joint=Vector3.Lerp(peak,a,.55f)+tilt*new Vector3(.016f,.014f,0);
                    Beam(peak,joint,.037f,Tar);
                    Beam(joint,a,.033f,Tar);
                    Beam(a,Point(i,1),.032f,Tar);
                    if(i==4) Beam(joint,Vector3.Lerp(joint,b,.56f),.022f,Burnished);
                }
            }
        }

        void Ledge(Vector3 p,float h,Color wall,Vector3 inward,bool loading)
        {
            var turn=Quaternion.LookRotation(inward);
            var side=turn*Vector3.right;
            var flip=Roll()<.5f;
            var foot=p-Vector3.up*.08f;
            if(loading) h=.41f;
            var tone=Color.Lerp(wall,Dye(0x747582),.45f);
            Stratum((Cut)(int)(Roll()*7.99f),foot,new(2.12f,h*1.09f,1.58f),turn,tone,flip);
            if(!loading)
            {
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
