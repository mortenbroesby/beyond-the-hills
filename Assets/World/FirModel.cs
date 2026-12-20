using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal static class FirModel
    {
        internal static Mesh Build(int seed)
        {
            var random=new System.Random(seed);
            float Range(float a,float b) => Lerp(a,b,(float)random.NextDouble());
            var points=new List<Vector3>();
            var colours=new List<Color>();
            var triangles=new List<int>();
            int Point(Vector3 p,Color colour)
            {
                points.Add(p);
                colours.Add(colour);
                return points.Count-1;
            }
            void Face(int a,int b,int c)
            {
                triangles.Add(a);
                triangles.Add(b);
                triangles.Add(c);
            }

            var up=Vector3.up;
            Vector3 Radial(float angle) => new Vector3(Sin(angle),0,Cos(angle));
            var lean=Radial(Range(0,2*PI))*Range(.018f,.06f);
            Vector3 Stem(float height) => up*height+lean*Pow(height/2.45f,2);

            // Fluted root flare, straight exposed bole and taper inside the crown.
            const int sides=10;
            for(int i=0;i<sides;i++)
            {
                var axis=Radial(i*2*PI/sides);
                Color bark=new Color(.37f,.265f,.195f)*Range(.72f,1.12f);
                Point(axis*(i%2==0 ? .127f : .074f),bark*.7f);
                Point(Stem(.21f)+axis*.064f,bark);
                Point(Stem(.78f)+axis*.051f,bark*.78f);
                Point(Stem(2.36f)+axis*.012f,bark*.55f);
            }
            for(int i=0;i<sides;i++)
            for(int j=0;j<3;j++)
            {
                int a=i*4+j,b=(i+1)%sides*4+j;
                Face(a,b,a+1);
                Face(a+1,b,b+1);
            }

            // Folded sprays with dark hanging edges and lighter new growth.
            // Three pairs of side shoots break up the outline of each bough.
            void Spray(Vector3 start,Vector3 run,float width,Color green)
            {
                var side=Vector3.Cross(up,run).normalized*width;
                var ridge=start+run*.48f+up*(width*.52f);
                var edge=ridge-up*(width*.95f);
                int root=Point(start,green*.64f);
                int top=Point(ridge,green);
                int left=Point(edge-side,green*.68f);
                int right=Point(edge+side,green*.73f);
                int tip=Point(start+run,green*1.14f);
                Face(root,left,top);
                Face(root,top,right);
                Face(top,left,tip);
                Face(top,tip,right);
                Face(root,right,left);
                Face(left,right,tip);
            }

            var shade=new Color(.235f,.285f,.175f);
            var sun=new Color(.405f,.445f,.235f);
            float bearing=Range(0,2*PI);
            float spread=Range(.82f,1.04f);
            float skirt=Range(.79f,1.02f);
            var needles=Color.Lerp(new Color(.82f,.95f,1.15f),new Color(1.05f,1.08f,.96f),Range(0,1));
            for(int level=0;level<10;level++)
            {
                int count=9-level/2;
                float t=level/9f;
                float radius=spread*.68f*(1-.82f*Pow(t,1.25f));
                bearing+=2.4f;
                for(int i=0;i<count;i++)
                {
                    var axis=Radial(bearing+i*2*PI/count+Range(-.13f,.13f));
                    var across=Vector3.Cross(up,axis);
                    var start=Stem(Lerp(skirt,2.25f,t)+Range(-.05f,.05f));
                    float length=radius*Range(.87f,1.04f);
                    var run=axis*length-up*length*Range(.38f,.58f);
                    var green=needles*Color.Lerp(shade,sun,.18f+.53f*t)*Range(.86f,1.16f);
                    float width=.21f*length+.018f;
                    Spray(start,run,width,green);
                    for(int pair=0;pair<(level<7 ? 3 : 2);pair++)
                    for(int sign=-1;sign<=1;sign+=2)
                    {
                        float at=.17f+.215f*pair+Range(-.04f,.04f);
                        var fork=start+run*at+up*(width*Sin(PI*at)*.42f);
                        var shoot=run*(.42f-.06f*pair)+across*(sign*width*Range(1.05f,1.64f))
                            -up*(width*Range(.7f,1.13f));
                        Spray(fork,shoot,width*.51f,green*Range(.92f,1.14f));
                    }
                }
            }
            for(int i=0;i<5;i++)
                Spray(Stem(2.2f),Stem(2.45f)-Stem(2.2f)+Radial(i*2*PI/5)*.032f,.054f,sun);

            var mesh=new Mesh {name="Valley spruce"};
            mesh.SetVertices(points);
            mesh.SetColors(colours);
            mesh.SetTriangles(triangles,0);
            mesh.RecalculateNormals();
            return mesh;
        }
    }
}
