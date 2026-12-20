using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal static class BridgeModel
    {
        // Same bank transitions as the worker's foot placement, relative to x=8.
        static float Deck(float x) => SmoothStep(0,.105f,InverseLerp(2,1.3f,Abs(x)));

        internal static Mesh Build(int stage=3)
        {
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

            const int boards=24;
            for(int i=0;i<boards*stage/3;i++)
            {
                float a=-2+i*(4f/boards), b=-2+(i+1)*(4f/boards);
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
                for(int i=-2;i<=2;i++)
                {
                    float x=i*.75f;
                    Beam(x-.051f,x+.051f,-.116f,.37f,z,.102f,Timber());
                    Beam(x-.056f,x+.056f,.31f,.338f,z,.112f,iron);
                    Beam(x-.065f,x+.065f,.365f,.395f,z,.13f,pine);
                    if(i==2 || stage<3) continue;
                    // A single low rail leaves the load visible from either bank.
                    Beam(x+.047f,x+.703f,.238f,.296f,z,.064f,Timber());
                    Beam(x,x+.75f,-.105f,-.023f,z,.102f,oak);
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
