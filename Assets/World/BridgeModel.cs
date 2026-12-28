using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal static class BridgeModel
    {
        // Both boot placement and plank heights use the same ramp on either bank.
        internal static float Height(float x,int reach) => SmoothStep(0,.105f,InverseLerp(reach,reach-.7f,Abs(x)));

        internal static Mesh Build(int stage,int reach,float start,float end)
        {
            // The first dry tile is at water level. The next may rise uphill.
            float Deck(float x) => Height(x,reach)+Clamp01(Abs(x)-reach+1)*(x<0 ? start : end);
            var vertices=new List<Vector3>();
            var colours=new List<Color>();
            var indices=new List<int>();
            Color oak=new Color32(179,111,59,255);
            Color pine=new Color32(226,169,102,255);
            Color iron=new Color32(75,65,56,255);
            var random=new System.Random(812);
            Color Timber() => Color.Lerp(oak,pine,(float)random.NextDouble());

            // End heights are relative to the deck so each tread slopes into
            // the next. Keep hard edges between the top, grain and cut ends.
            void Beam(float from,float to,float bottom,float top,float z,float width,Color wood)
            {
                var span=new Vector3(to-from,Deck(to)-Deck(from),0);
                var rise=Vector3.up*(top-bottom);
                var depth=Vector3.forward*width;
                var origin=new Vector3(from,Deck(from)+bottom,z-width*.5f);
                void Face(Vector3 offset,Vector3 a,Vector3 b,Color tone)
                {
                    int n=vertices.Count;
                    var p=origin+offset;
                    vertices.Add(p); vertices.Add(p+a); vertices.Add(p+a+b); vertices.Add(p+b);
                    for(int i=0;i<4;i++) colours.Add(tone);
                    indices.Add(n); indices.Add(n+1); indices.Add(n+2);
                    indices.Add(n); indices.Add(n+2); indices.Add(n+3);
                }
                Face(rise,depth,span,wood);
                Face(Vector3.zero,span,depth,wood*.66f);
                Face(Vector3.zero,rise,span,wood*.86f);
                Face(depth,span,rise,wood*.86f);
                Face(Vector3.zero,depth,rise,wood*.77f);
                Face(span,rise,depth,wood*.77f);
            }

            int boards=12*reach;
            for(int i=0;i<boards*stage/3;i++)
            {
                float a=-reach+i/6f, b=-reach+(i+1)/6f;
                // Recessed dark joints hide the water between the boards.
                Beam(a,b,-.06f,-.015f,0,1.18f,oak*.63f);
                Beam(a+.005f,b-.005f,-.016f,0,0,1.22f,Color.Lerp(Timber(),pine,.45f));
                for(int side=-1;side<=1;side+=2)
                {
                    float x=(a+b)*.5f;
                    Beam(x-.012f,x+.012f,-.006f,.006f,side*.44f,.024f,iron);
                }
            }

            for(int side=-1;side<=1;side+=2)
            {
                float z=side*.57f;
                int intervals=RoundToInt((reach-.5f)/.75f);
                float spacing=(reach-.5f)/intervals;
                for(int i=-intervals;i<=intervals;i++)
                {
                    float x=i*spacing;
                    // Inset paired trestles carry the span through the water.
                    if(i%2==0 && Abs(i)<intervals)
                    {
                        Beam(x-.082f,x+.082f,-.61f,-.075f,z,.164f,oak*.72f);
                        Beam(x-.092f,x+.092f,-.16f,-.094f,z,.184f,iron);
                    }
                    Beam(x-.051f,x+.051f,-.116f,.37f,z,.102f,Timber());
                    Beam(x-.056f,x+.056f,.31f,.338f,z,.112f,iron);
                    Beam(x-.065f,x+.065f,.365f,.395f,z,.13f,pine);
                    if(i==intervals || stage<3) continue;
                    // A single low rail leaves the load visible from either bank.
                    Beam(x+.047f,x+spacing-.047f,.238f,.296f,z,.064f,Timber());
                    Beam(x,x+spacing,-.105f,-.023f,z,.102f,oak);
                }
            }
            var mesh=new Mesh {name="Timber crossing"};
            mesh.SetVertices(vertices);
            mesh.SetColors(colours);
            mesh.SetTriangles(indices,0);
            mesh.RecalculateNormals();
            return mesh;
        }
    }
}
