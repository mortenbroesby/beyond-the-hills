using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal static class FirModel
    {
        // Orthographic silhouettes baked once from the same mature meshes shown on the land.
        internal static Texture2D Profile(Mesh mesh)
        {
            const int size=96;
            var pixels=new Color32[size*size];
            var bounds=mesh.bounds;
            float scale=(size-6)/Max(bounds.size.x,bounds.size.y);
            var vertices=mesh.vertices;
            for(int i=0;i<vertices.Length;i++)
                vertices[i]=(vertices[i]-bounds.center)*scale+Vector3.one*(size/2);
            var indices=mesh.triangles;
            for(int i=0;i<indices.Length;i+=3)
            {
                var a=vertices[indices[i]];
                var b=vertices[indices[i+1]];
                var c=vertices[indices[i+2]];
                int bottom=CeilToInt(Min(a.y,Min(b.y,c.y)));
                int top=FloorToInt(Max(a.y,Max(b.y,c.y)));
                for(int y=bottom;y<=top;y++)
                {
                    float left=size,right=0;
                    void Edge(Vector3 u,Vector3 v)
                    {
                        if(y<Min(u.y,v.y) || y>Max(u.y,v.y) || u.y==v.y) return;
                        float x=Lerp(u.x,v.x,(y-u.y)/(v.y-u.y));
                        left=Min(left,x);
                        right=Max(right,x);
                    }
                    Edge(a,b); Edge(b,c); Edge(c,a);
                    for(int x=FloorToInt(left);x<=CeilToInt(right);x++) pixels[y*size+x]=Color.white;
                }
            }
            var texture=new Texture2D(size,size,TextureFormat.RGBA32,true) {wrapMode=TextureWrapMode.Clamp};
            texture.SetPixels32(pixels);
            texture.Apply(true,true);
            return texture;
        }

        // Birch has a slender ivory bole, pine a high tufted crown and oak low spreading limbs.
        internal static Mesh Crown(WoodOrder species,int stage)
        {
            bool pine=species==WoodOrder.Pine, oak=species==WoodOrder.Oak, apple=species==WoodOrder.Apple;
            var random=new System.Random(843+(int)species);
            float Range(float a,float b) => Lerp(a,b,(float)random.NextDouble());
            var points=new List<Vector3>();
            var colours=new List<Color>();
            var triangles=new List<int>();
            const int sides=9;
            void Ring(Vector3 centre,float radius,Color colour,bool join,bool leaves=false)
            {
                for(int i=0;i<sides;i++)
                {
                    float angle=2*PI*i/sides;
                    var axis=new Vector3(Sin(angle),0,Cos(angle));
                    float variation=leaves ? Range(.74f,1.19f) : 1;
                    int a=points.Count,b=a+(i==sides-1 ? 1-sides : 1);
                    points.Add(centre+axis*(radius*variation));
                    colours.Add(colour*Range(.82f,1.12f));
                    if(!join) continue;
                    triangles.Add(a-sides); triangles.Add(b-sides); triangles.Add(a);
                    triangles.Add(a); triangles.Add(b-sides); triangles.Add(b);
                }
            }

            var trunk=pine ? new Color(.56f,.31f,.18f) : oak || apple ? new Color(.38f,.28f,.19f) : new Color(.91f,.86f,.79f);
            float thickness=oak ? 2.45f : pine ? 1.4f : 1;
            float height=pine ? 3.1f : apple ? 1.24f : oak ? 1.93f : 2.07f;
            var bark=new Color(.24f,.2f,.16f);
            Vector3 Stem(float h) => new Vector3(.045f*Sin(h*3),h,.025f*h);
            for(int i=0;i<=18;i++)
            {
                float h=i*height/18;
                Ring(Stem(h),thickness*Lerp(.064f,.012f,i/18f),i==0 ? bark : trunk,i!=0);
                if(i%3==1) colours[colours.Count-random.Next(1,sides+1)]=bark;
            }
            int clusters=5+Min(stage,3)*3;
            for(int i=0;i<clusters;i++)
            {
                float t=i/(clusters-1f), angle=i*2.4f;
                var origin=Stem(Lerp(pine ? 1.65f : oak ? .52f : .72f,height,t));
                var axis=new Vector3(Sin(angle),0,Cos(angle));
                var centre=origin+axis*((oak ? .69f : apple ? .57f : pine ? .5f : .43f)*(1-t*t))+Vector3.up*Range(.12f,.29f);
                Ring(origin,.032f*thickness,trunk,false);
                Ring(centre,.012f,bark,true);
                float r=Range(.27f,.39f)*(oak ? 1.55f : 1);
                var green=Color.Lerp(new Color(.29f,.5f,.14f),new Color(.72f,.81f,.24f),t*.6f+Range(0,.37f));
                if(apple) green=Color.Lerp(new Color(.07f,.35f,.13f),new Color(.57f,.76f,.19f),t);
                if(pine) green=Color.Lerp(new Color(.07f,.25f,.19f),new Color(.31f,.56f,.32f),t);
                if(oak) green=Color.Lerp(new Color(.16f,.31f,.08f),new Color(.55f,.65f,.14f),t);
                for(int j=0;j<=5;j++)
                {
                    float theta=j*PI/5;
                    Ring(centre-Vector3.up*(Cos(theta)*r*(pine ? .72f : oak ? .95f : 1.24f)),r*Sin(theta),
                        green*(.63f+j*.094f),j>0,true);
                }
                if(apple && stage==3)
                {
                    var fruit=centre+axis*r-Vector3.up*.08f;
                    for(int j=0;j<=4;j++)
                    {
                        float theta=j*PI/4;
                        Ring(fruit-Vector3.up*(Cos(theta)*.075f),.078f*Sin(theta),
                            new Color(.92f,.12f,.05f)*(.66f+j*.12f),j>0);
                    }
                }
            }
            var mesh=new Mesh {name="Valley "+species};
            mesh.SetVertices(points);
            mesh.SetColors(colours);
            mesh.SetTriangles(triangles,0);
            mesh.RecalculateNormals();
            return mesh;
        }

        internal static Mesh Build(int seed,int tiers=10,bool limbed=false)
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

            // Blue-green mature needles in the shade, lime and gold at the ends.
            // Vary the spring flush across the three shared woodland forms.
            float warmth=(uint)seed%3*.5f;
            var shade=Color.Lerp(new Color(.065f,.24f,.235f),new Color(.14f,.29f,.19f),warmth);
            var sun=Color.Lerp(new Color(.19f,.475f,.35f),new Color(.47f,.54f,.195f),warmth);
            var bud=Color.Lerp(new Color(.47f,.68f,.36f),new Color(.825f,.76f,.26f),warmth);

            // A folded, forked spray. The two shorter shoots hang either side of
            // the central leader. Keep the same six triangles per spray.
            void Spray(Vector3 start,Vector3 run,float width,Color green)
            {
                var side=Vector3.Cross(up,run).normalized*width;
                var ridge=start+run*.44f+up*(width*.48f);
                var edge=ridge-up*(width*.86f);
                var fresh=Color.Lerp(green,bud,Range(.25f,.96f));
                int root=Point(start,shade*.74f);
                int top=Point(ridge,green*1.13f);
                int left=Point(edge-side,green*.72f);
                int right=Point(edge+side,green*.8f);
                int tip=Point(start+run,fresh);
                int leftTip=Point(start+run*Range(.66f,.84f)-side*1.14f-up*(width*.55f),fresh*.84f);
                int rightTip=Point(start+run*Range(.66f,.84f)+side*1.14f-up*(width*.55f),fresh*.91f);
                Face(root,left,top);
                Face(root,top,right);
                Face(top,left,leftTip);
                Face(top,leftTip,tip);
                Face(top,tip,rightTip);
                Face(top,rightTip,right);
            }

            float bearing=Range(0,2*PI);
            float spread=Range(.91f,1.04f);
            float skirt=Range(.8f,.94f);
            float taper=Range(.94f,1.36f);
            // At a cutter's working tree lift only the low whorls. Keep the
            // seed sequence, trunk, tip and branch bearings of that exact fir.
            if(limbed) skirt+=.52f;
            // New growth starts with a few open, upward-facing whorls.
            float youth=(10-tiers)/8f;
            spread*=1+.34f*youth*youth;
            shade=Color.Lerp(shade,sun,.55f*youth);
            sun=Color.Lerp(sun,bud,.72f*youth);
            for(int level=0;level<tiers;level++)
            {
                int count=9-level/2-RoundToInt(3*youth);
                float t=level/(tiers-1f);
                float radius=spread*.68f*(1-(.82f-.4f*youth*youth)*Pow(t,taper));
                // Alternate sweeping lower branches with shorter shaded tiers.
                if(level%2==1) radius*=.84f;
                bearing+=Range(2.1f,2.7f);
                for(int i=0;i<count;i++)
                {
                    var axis=Radial(bearing+i*2*PI/count+Range(-.13f,.13f));
                    var across=Vector3.Cross(up,axis);
                    var start=Stem(Lerp(skirt,2.25f,t)+Range(-.05f,.05f));
                    float length=radius*Range(.78f,1.08f);
                    var run=length*(axis+across*Range(-.16f,.16f)-up*(Range(.29f,.55f)-.54f*youth));
                    var green=Color.Lerp(shade,sun,.31f+.5f*t)*Range(.84f,1.18f);
                    float width=(.19f+.11f*youth*youth)*length+.016f;
                    Spray(start,run,width,green);
                    for(int pair=0;pair<(tiers<5 ? 1 : level<7 ? 3 : 2);pair++)
                    for(int sign=-1;sign<=1;sign+=2)
                    {
                        float at=.17f+.215f*pair+Range(-.04f,.04f);
                        var fork=start+run*at+up*(width*Sin(PI*at)*.42f);
                        var shoot=run*(.45f-.06f*pair)+across*(sign*width*Range(1.04f,1.78f))
                            -up*(width*Range(.66f,1.24f));
                        Spray(fork,shoot,width*.48f,green*Range(.92f,1.14f));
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
