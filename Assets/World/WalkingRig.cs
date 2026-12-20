using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        // Each figure has a continuous torso and two independently skinned legs.
        // The middle column of each painted view is the neutral bind pose.
        internal sealed class WalkingRig
        {
            const int Columns=13, Rows=33, Half=Columns*Rows;
            readonly Vector3[] vertices=new Vector3[2*Half];
            readonly Vector2[] uv=new Vector2[2*Half];
            public readonly Mesh Skin;
            bool standing;

            public WalkingRig()
            {
                Skin=new Mesh { name="Villager stride" };
                Skin.MarkDynamic();
                int[] triangles=new int[12*(Columns-1)*(Rows-1)];
                int k=0;
                for(int side=0;side<2;side++)
                for(int row=0;row<Rows;row++)
                for(int col=0;col<Columns;col++)
                {
                    int i=side*Half+row*Columns+col;
                    float x=.5f*(side+(float)col/(Columns-1)), y=(float)row/(Rows-1);
                    uv[i]=new Vector2(x,y);
                    vertices[i]=new Vector3(x,y,0);
                    if(row==0 || col==0) continue;
                    triangles[k++]=i-Columns-1; triangles[k++]=i-1; triangles[k++]=i;
                    triangles[k++]=i-Columns-1; triangles[k++]=i; triangles[k++]=i-Columns;
                }
                Skin.vertices=vertices;
                Skin.uv=uv;
                Skin.triangles=triangles;
                Skin.bounds=new Bounds(new Vector3(.5f,.5f,0),new Vector3(1.6f,1.5f,.6f));
            }

            // Contact lasts just over half a cycle. During recovery the heel
            // rises first, then the knee leads the boot into the next landing.
            internal static Vector2 Foot(float phase)
            {
                const float support=.56f;
                if(phase<=support) return new Vector2(Lerp(.134f,-.134f,phase/support),0);
                float t=(phase-support)/(1-support);
                return new Vector2(SmoothStep(-.134f,.134f,t),.074f*Sin(PI*t)*(1.3f-.6f*t));
            }

            public Vector3 Pose(float cycle,float weight,bool rear,int face,bool loaded)
            {
                if(weight==0 && standing) return Vector3.zero;
                standing=weight==0;
                float sign=rear ? 1 : -1;
                // Project forward and up onto the fixed isometric camera.
                Vector3 forward=new Vector3(.7071f,sign*.40825f,sign*.57735f);
                Vector3 up=new Vector3(0,.8165f,-.57735f);
                float angle=cycle*2*PI;
                float rise=.017f*weight*(1-Cos(2*angle))*.5f;
                Vector3 hip=new Vector3(.018f*Sin(angle)*weight,rise,0);
                bool dress=face==1 || face==5;
                float hem=dress ? .121f : face==6 ? .225f : .303f;
                for(int side=0;side<2;side++)
                {
                    float near=(side==0)!=rear ? 1 : -1;
                    Vector2 step=Foot(Repeat(cycle+side*.5f,1))*weight;
                    Vector3 ankle=forward*step.x+up*step.y;
                    // Two equal length leg segments. Flex the knee in the
                    // direction of travel as hip-to-ankle distance shortens.
                    float drop=.32f+rise-step.y;
                    float length=Sqrt(drop*drop+step.x*step.x);
                    float bend=Sqrt(Max(0,.175f*.175f-length*length*.25f));
                    Vector3 knee=(ankle+hip)*.5f+forward*(bend*drop/length-.036f)*weight
                        +up*(bend*step.x/length);
                    for(int row=0;row<Rows;row++)
                    {
                        float y=uv[row*Columns].y;
                        float leg=Clamp01((hem-y)/(hem*.75f));
                        Vector3 shift=leg<.5f ? Vector3.Lerp(hip,knee,leg*2) : Vector3.Lerp(knee,ankle,leg*2-1);
                        shift.z-=near*.032f*leg*weight;
                        float swing=SmoothStep(0,1,InverseLerp(.28f,.4f,y))*(1-InverseLerp(.41f,.66f,y));
                        for(int col=0;col<Columns;col++)
                        {
                            int i=side*Half+row*Columns+col;
                            Vector2 rest=uv[i];
                            float arm=swing*InverseLerp(.045f,.2f,Abs(rest.x-.5f));
                            Vector3 v=new Vector3(rest.x,y,0)+shift;
                            v-=forward*(step.x*arm*(loaded ? .12f : .41f));
                            vertices[i]=v;
                        }
                    }
                }
                Skin.SetVertices(vertices,0,vertices.Length,UnityEngine.Rendering.MeshUpdateFlags.DontRecalculateBounds);
                return hip;
            }
        }
    }
}
