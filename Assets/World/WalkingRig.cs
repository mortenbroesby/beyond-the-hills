using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        // The jacket and face keep their painted silhouette. Both legs are
        // rounded sections in camera space, in the same draw as the jacket.
        internal sealed class WalkingRig
        {
            const int Columns=21, Rows=21, Body=Columns*Rows, Sides=12, Rings=14, Leg=Sides*Rings;
            readonly Vector3[] vertices=new Vector3[Body+2*Leg];
            readonly Vector2[] uv=new Vector2[Body+2*Leg];
            static readonly Vector3 Origin=new Vector3(.5f,.055f,0);
            static readonly Vector3 Up=new Vector3(0,.816497f,-.57735f);
            public readonly Mesh Skin;
            bool standing;

            public WalkingRig()
            {
                Skin=new Mesh { name="Villager stride" };
                Skin.MarkDynamic();
                int[] triangles=new int[6*((Columns-1)*(Rows-1)+2*Sides*(Rings-1))];
                int k=0;
                void Strip(int start,int count,bool wrap)
                {
                    for(int i=0;i<(wrap ? count : count-1);i++)
                    {
                        int a=start+i,b=start+(i+1)%count;
                        triangles[k++]=a; triangles[k++]=b; triangles[k++]=b+count;
                        triangles[k++]=a; triangles[k++]=b+count; triangles[k++]=a+count;
                    }
                }
                for(int row=0;row<Rows-1;row++) Strip(row*Columns,Columns,false);
                for(int side=0;side<2;side++)
                    for(int ring=0;ring<Rings-1;ring++) Strip(Body+side*Leg+ring*Sides,Sides,true);
                Skin.vertices=vertices;
                Skin.triangles=triangles;
                Skin.bounds=new Bounds(new Vector3(.5f,.5f,0),new Vector3(1.6f,1.5f,1));
            }

            internal static Vector2 Foot(float phase)
            {
                const float support=.56f;
                if(phase<=support) return new Vector2(Lerp(.158f,-.158f,phase/support),0);
                float t=(phase-support)/(1-support);
                return new Vector2(SmoothStep(-.158f,.158f,t),.074f*Sin(PI*t)*(1.3f-.6f*t));
            }

            internal static float BootRoll(float phase,float weight) => weight*(.22f*(1-SmoothStep(0,1,phase/.09f))
                    -.46f*SmoothStep(0,1,InverseLerp(.4f,.56f,phase))*(1-SmoothStep(0,1,InverseLerp(.56f,.85f,phase))));

            // Frame mirrors the horizontal component.
            internal static Vector3 ProjectStep(Vector2 travel)
            {
                var dir=travel.normalized;
                float depth=dir.x-dir.y;
                return new Vector3(Abs(dir.x+dir.y)*.707107f,depth*.408248f,depth*.57735f);
            }

            // Sample narrow bands inside each resident's own trousers, cuffs
            // and leather. Atlas coordinates are relative to the 250px crop.
            static readonly float[] Centres={.064f,.066f,.079f,.069f,.079f,.077f,.079f,.075f};
            static readonly float[] Cuffs={.16f,.12f,.17f,.158f,.174f,.12f,.164f,.17f};
            static readonly Vector2[] Circle=MakeCircle();
            static Vector2[] MakeCircle()
            {
                var points=new Vector2[Sides];
                for(int i=0;i<Sides;i++) points[i]=new Vector2(Cos(i*2*PI/Sides),Sin(i*2*PI/Sides));
                return points;
            }

            void Ring(int start,Vector3 centre,Vector3 across,Vector3 along,float u,float v,float span)
            {
                for(int i=0;i<Sides;i++)
                {
                    Vector3 rim=across*Circle[i].x+along*Circle[i].y;
                    // Fold the legs into a shallow depth range behind the painted hem.
                    Vector3 point=centre+rim;
                    point.z=.115f+.2f*point.z;
                    vertices[start+i]=point;
                    uv[start+i]=new Vector2(u+rim.x*span,v);
                }
            }

            void PoseLeg(int side,int face,bool rear,Vector3 forward,Vector3 lateral,Vector3 pelvis,
                float phase,Vector2 step,float weight)
            {
                bool skirt=face==1 || face==5;
                float sign=side==0 ? -1 : 1;
                float u=.5f+sign*Centres[face];
                float cuff=Cuffs[face];
                float sole=(side==0 ? !rear : rear) ? .038f : .055f;
                Vector3 lane=lateral*(sign*.086f);
                Vector3 hip=pelvis+lane;
                // Rotate about the heel on landing, about the toe at push-off.
                float roll=BootRoll(phase,weight);
                Vector3 toe=forward*Cos(roll)+Up*Sin(roll);
                Vector3 bootUp=Up*Cos(roll)-forward*Sin(roll);
                const float heel=.061f, soleRadius=.091f;
                float pivot=roll>0 ? heel : heel-2*soleRadius;
                Vector3 basePoint=Origin+lane+forward*step.x+Up*(step.y+pivot*Sin(roll));
                Vector3 ankle=basePoint+bootUp*.094f;
                Vector3 shin=ankle+bootUp*.025f;
                Vector3 leg=ankle-hip;
                Vector3 bend=Vector3.ProjectOnPlane(forward,leg).normalized;
                Vector3 knee=(hip+ankle)*.5f+bend*Sqrt(Max(0,.171f*.171f-leg.sqrMagnitude*.25f));
                int first=Body+side*Leg;
                void Section(int row,Vector3 centre,float radius,float v)
                {
                    Ring(first+row*Sides,centre,lateral*radius,forward*radius,u,v,.74f);
                }
                // The concealed tops tuck behind aprons and skirts.
                float width=skirt ? .047f : .073f;
                Section(0,hip+Up*.04f,.002f,.34f);
                Section(1,Vector3.Lerp(hip,knee,.18f),width,.31f);
                Section(2,knee,width,.235f);
                Section(3,Vector3.Lerp(knee,shin,.6f),width*.91f,cuff+.031f);
                Section(4,Vector3.Lerp(knee,shin,.65f),width*1.04f,cuff+.022f);
                Section(5,shin,width,cuff-.011f);
                Section(6,shin-bootUp*.008f,width*.8f,cuff-.025f);
                Section(7,ankle,.055f,sole+.068f);
                void Boot(int row,float height,float length,float radius,float v)
                {
                    Ring(first+row*Sides,basePoint+bootUp*height+toe*(length-heel),
                        lateral*radius,toe*length,u,v,.43f);
                }
                Boot(8,.078f,.075f,.058f,sole+.053f);
                Boot(9,.06f,.089f,.062f,sole+.039f);
                Boot(10,.032f,.093f,.065f,sole+.025f);
                Boot(11,.019f,.092f,.066f,sole+.013f);
                Boot(12,0,soleRadius,.064f,sole);
                Ring(first+13*Sides,basePoint,Vector3.zero,Vector3.zero,u,sole,0);
            }

            public Vector3 Pose(float cycle,float weight,bool rear,int face,bool loaded,Vector3 forward,float transition)
            {
                if(weight==0 && standing) return Vector3.zero;
                standing=weight==0;
                // Ease the boots back to the painted stance during braking.
                if(weight<1)
                {
                    Vector3 neutral=ProjectStep(rear ? Vector2.right : Vector2.up);
                    forward=standing ? neutral : Vector3.Slerp(neutral,forward,weight);
                }
                var lateral=Vector3.Cross(Up,forward)*(rear ? 1 : -1);
                float angle=cycle*2*PI;
                float transfer=Sin(angle-.16f)*weight;
                float compression=Cos(2*angle-1.08f);
                float rise=-weight*((loaded ? .014f : .018f)*compression+(loaded ? .009f : 0))-.022f*transition;
                Vector3 hip=Up*rise-Vector3.right*(.031f*transfer);
                Vector3 shoulder=hip+Vector3.right*(.011f*transfer)
                    +forward*((loaded ? .037f : .011f)*weight+.033f*transition);
                Vector3 pelvis=Origin+Up*.428f+hip;
                float hem=face==1 || face==5 ? .105f : face==6 ? .215f : .3f;
                for(int side=0;side<2;side++)
                {
                    float phase=Repeat(cycle+side*.5f,1);
                    Vector2 step=Foot(phase)*weight;
                    PoseLeg(side,face,rear,forward,lateral,pelvis,phase,step,weight);
                    for(int row=0;row<Rows;row++)
                    {
                        float y=Lerp(hem,1,(float)row/(Rows-1));
                        Vector3 shift=Vector3.Lerp(hip,shoulder,SmoothStep(0,1,InverseLerp(.3f,.6f,y)));
                        shift-=Up*(rise*.32f*SmoothStep(0,1,InverseLerp(.62f,.85f,y)));
                        float swing=SmoothStep(0,1,InverseLerp(.28f,.4f,y))*(1-InverseLerp(.41f,.66f,y));
                        for(int col=side;col<=Columns/2;col++)
                        {
                            int x=side*(Columns/2)+col,i=row*Columns+x;
                            float u=(float)x/(Columns-1);
                            float edge=y+Clamp01((.35f-y)/.085f)*Min(.085f,(u-.5f)*(u-.5f)*1.25f);
                            uv[i]=new Vector2(u,edge);
                            float arm=swing*InverseLerp(.045f,.2f,Abs(u-.5f));
                            Vector3 cloth=new Vector3(u,edge,0)+shift-forward*(step.x*arm*(loaded ? .12f : .41f));
                            cloth.z*=.18f;
                            vertices[i]=cloth;
                        }
                    }
                }
                Skin.SetVertices(vertices,0,vertices.Length,UnityEngine.Rendering.MeshUpdateFlags.DontRecalculateBounds);
                Skin.uv=uv;
                return shoulder;
            }
        }
    }
}
