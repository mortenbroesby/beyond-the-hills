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
            // Cantilever the motor plate from the saw frame, behind the drive belt.
            Block(BeltLength*.5f,1.528f,-.245f,BeltLength,.082f,.09f,Bark);
            Beam(new Vector3(0,1.44f,-.245f),new Vector3(.56f,1.527f,-.245f),.055f,Iron);
            Block(motor.x,1.49f,-.26f,.39f,.08f,.38f,Tar);
            Block(motor.x,1.4f,-.21f,.18f,.18f,.19f,Verdigris);
            Dynamo(motor+Vector3.forward*.234f,.162f);
            Log(SawDrive,Vector3.up*SawDrive.y,.042f,Iron,Gold);
            for(int side=-1;side<=1;side+=2)
                Block(BeltLength/2,SawDrive.y+side*PulleyRadius,SawDrive.z,BeltLength,.023f,.067f,Tar);
            return Join("Copper motor and leather belt");
        }

        // The carriage rides above the inlet only. The last rollers carry the cut clear
        // of the saw sash while the empty jaws return to the next log.
        internal Mesh FeedRail()
        {
            foreach(float x in new[]{-2.04f,-.155f})
            {
                Block(x,.897f,-.165f,.089f,.757f,.084f,Verdigris);
                Block(x,.626f,-.165f,.147f,.105f,.131f,Burnished);
                Block(x,1.245f,-.165f,.137f,.124f,.119f,Copper);
                Beam(new Vector3(x,.966f,-.165f),
                    new Vector3(x<-1 ? x+.246f : x-.246f,1.221f,-.165f),.048f,Iron);
            }
            Block(-1.098f,1.257f,-.165f,2.053f,.108f,.115f,Verdigris);
            Block(-1.098f,1.322f,-.165f,2.064f,.028f,.122f,Burnished);
            for(int i=0;i<14;i++)
                Block(-1.937f+.13f*i,1.252f,-.231f,.064f,.034f,.028f,Gold);
            return Join("Rack and pinion");
        }

        internal Mesh FeedCarriage()
        {
            Block(0,0,-.165f,.244f,.204f,.16f,Red);
            Block(0,.067f,-.039f,.178f,.078f,.327f,Burnished);
            Log(new Vector3(0,0,-.256f),new Vector3(0,0,-.284f),.069f,Iron,Gold);
            Log(new Vector3(0,-.171f,.04f),new Vector3(0,.13f,.04f),.086f,Verdigris,Copper);
            Log(new Vector3(0,-.179f,.04f),new Vector3(0,-.133f,.04f),.098f,Copper,Burnished);
            return Join("Feeder carriage");
        }

        internal Mesh FeedClaw()
        {
            Log(Vector3.zero,Vector3.up*.281f,.047f,Iron,Gold);
            Block(0,.046f,0,.135f,.073f,.251f,Ochre);
            for(int side=-1;side<=1;side+=2)
            {
                Beam(new Vector3(0,.046f,side*.094f),new Vector3(0,-.078f,side*.166f),.062f,Ochre);
                Block(0,-.092f,side*.166f,.154f,.064f,.054f,Iron);
            }
            return Join("Timber gripper");
        }

        internal const float RollerRadius=.061f;
        internal Mesh FeedRoller()
        {
            // Sleeves over four of the original wooden rollers. The stamped ends turn
            // with the stock and make the rotation readable even with the table full.
            Log(Vector3.back*.276f,Vector3.forward*.267f,RollerRadius,Burnished,Iron);
            Log(Vector3.back*.314f,Vector3.back*.272f,.096f,Verdigris,Iron);
            for(int i=0;i<3;i++)
            {
                var q=Quaternion.Euler(0,0,i*120);
                Board(q*new Vector3(0,.051f,-.319f),new Vector3(.031f,.076f,.014f),Gold,q);
                Board(q*new Vector3(0,.06f,0),new Vector3(.026f,.009f,.512f),Iron,q);
            }
            Log(Vector3.back*.338f,Vector3.back*.32f,.03f,Copper,Gold);
            return Join("Powered roller");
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
