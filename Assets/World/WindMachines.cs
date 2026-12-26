using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        internal static readonly Vector3 RotorHub=new(0,3.75f,-.41f), TowerTap=new(.33f,2.38f,.06f);

        // A ribbed copper armature between two dark iron end bells.
        void Dynamo(Vector3 centre,float radius)
        {
            void Ring(float a,float b,float r,Color metal) =>
                Log(centre+Vector3.forward*(a*radius),centre+Vector3.forward*(b*radius),radius*r,metal,metal);
            Ring(-1,1,.92f,Copper);
            for(int i=-3;i<=3;i++) Ring(i*.25f-.04f,i*.25f+.04f,1,Burnished);
            for(int i=-1;i<=1;i+=2)
            {
                Ring(i*.9f,i*1.14f,1.05f,Verdigris);
                Ring(i*1.14f,i*1.27f,.84f,Iron);
                Ring(i*1.27f,i*1.35f,.48f,Gold);
            }
        }

        internal Mesh WindTower(int style)
        {
            Color wood=style==2 ? Red : style==1 ? Gold : Pine;
            Color trim=style==2 ? Dye(0xff673a) : style==1 ? Porcelain : Verdigris;
            Vector3 Corner(int corner,float h)
            {
                float half=Lerp(.32f,.11f,h/3.5f);
                return new Vector3((corner&1)==0 ? -half : half,h,(corner&2)==0 ? -half : half);
            }
            for(int i=0;i<4;i++)
            {
                var basePoint=Corner(i,0);
                Block(basePoint.x,.06f,basePoint.z,.24f,.21f,.24f,Slate);
                Block(basePoint.x,.19f,basePoint.z,.20f,.075f,.20f,Stone);
                Beam(Corner(i,.19f),Corner(i,3.48f),.10f,wood);
                int neighbour=i^((i==0 || i==3) ? 1 : 2);
                for(int bay=0;bay<4;bay++)
                {
                    float y=.34f+bay*.76f;
                    Beam(Corner(i,y),Corner(neighbour,y),.072f,trim);
                    Beam(Corner(i,y),Corner(neighbour,y+.76f),.048f,Heart);
                    Beam(Corner(neighbour,y),Corner(i,y+.76f),.046f,Bark);
                }
            }
            Block(0,3.46f,0,.49f,.12f,.54f,wood);
            Block(0,3.53f,0,.42f,.07f,.47f,trim);
            Dynamo(Vector3.up*RotorHub.y,.21f);
            Log(RotorHub,Vector3.up*RotorHub.y,.074f,Iron,Iron);
            Beam(new Vector3(0,3.53f,.17f),new Vector3(.18f,2.17f,.06f),.034f,Copper);
            Block(.22f,2.14f,.06f,.43f,.09f,.116f,trim);
            Insulator(TowerTap);
            return Join("Braced wind generator");
        }

        internal Mesh WindRotor()
        {
            for(int wing=0;wing<3;wing++)
            {
                var rotation=Quaternion.Euler(0,0,120*wing);
                // Sweep the tip and flatten the pitch towards the end of each airfoil.
                Vector3 Edge(float t,float side,float face)
                {
                    float radius=.125f+1.025f*t;
                    float width=.042f+.068f*Sin(PI*Pow(t,.7f));
                    return rotation*new Vector3(t*t*.15f+width*side,radius,
                        side*(1-t)*.045f+face*.018f);
                }
                for(int i=0;i<10;i++)
                {
                    float a=i*.1f,b=a+.1f;
                    Color panel=i==0 ? Copper : i==8 ? Red : i==9 ? Gold : Trim;
                    for(int side=-1;side<=1;side+=2)
                    {
                        Facet(Edge(a,side,side),Edge(b,side,side),Edge(b,-side,side),Edge(a,-side,side),panel);
                        Facet(Edge(a,side,-side),Edge(b,side,-side),Edge(b,side,side),Edge(a,side,side),Ochre);
                    }
                }
                Facet(Edge(1,-1,-1),Edge(1,1,-1),Edge(1,1,1),Edge(1,-1,1),Burnished);
            }
            Log(Vector3.back*.083f,Vector3.forward*.07f,.17f,Verdigris,Patina);
            Log(Vector3.back*.128f,Vector3.back*.08f,.118f,Copper,Burnished);
            Log(Vector3.back*.163f,Vector3.back*.12f,.062f,Gold,Gold);
            return Join("Painted three-blade rotor");
        }

        internal static readonly Vector3 SawDrive=new(0,1.21f,-.417f);
        internal const float BeltLength=.82f, PulleyRadius=.147f;

        internal Mesh MillMotor()
        {
            var motor=SawDrive+Vector3.right*BeltLength;
            Block(motor.x,1.49f,-.26f,.39f,.08f,.38f,Tar);
            Block(motor.x,1.4f,-.21f,.18f,.18f,.19f,Verdigris);
            Dynamo(motor+Vector3.forward*.234f,.162f);
            Log(SawDrive,Vector3.up*SawDrive.y,.042f,Iron,Gold);
            for(int side=-1;side<=1;side+=2)
                Block(BeltLength/2,SawDrive.y+side*PulleyRadius,SawDrive.z,BeltLength,.023f,.067f,Tar);
            return Join("Copper motor and leather belt");
        }

        internal Mesh BeltWheel()
        {
            for(int step=0;step<16;step++)
            {
                var q=Quaternion.Euler(0,0,22.5f*step);
                Board(q*Vector3.up*PulleyRadius,new Vector3(.059f,.024f,.07f),Tar,q);
                Board(q*new Vector3(0,PulleyRadius-.016f,-.034f),new Vector3(.053f,.023f,.028f),Copper,q);
                if(step%4==0) Beam(Vector3.zero,q*Vector3.up*.132f,.033f,step==0 ? Gold : Heart);
            }
            Log(Vector3.back*.062f,Vector3.forward*.046f,.054f,Iron,Gold);
            return Join("Spoked belt pulley");
        }
    }
}
