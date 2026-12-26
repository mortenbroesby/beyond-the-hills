using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        // The near left corner stays open for the operator and arriving carriers.
        internal static Vector3 YardSocket(Machine kind)
        {
            float corner=Town.MachineSize(kind)*.5f-.13f;
            float height=kind switch { Machine.Battery=>1.48f, Machine.Factory=>2.66f, _=>2.22f };
            return new Vector3(-corner,height,corner);
        }

        internal Mesh UtilityPad(Machine kind)
        {
            float radius=Town.MachineSize(kind)*.5f;
            int boards=RoundToInt(radius*12);
            Block(0,.01f,0,2*radius-.06f,.14f,2*radius-.06f,Tar);
            for(int i=0;i<boards;i++)
                Block(0,.082f,(i+.5f)/6-radius,2*radius-.05f,.044f,.157f,Weather(Pine));
            for(int side=-1;side<=1;side+=2)
            {
                Block(side*(radius-.07f),.087f,0,.09f,.055f,2*radius-.05f,Bark);
                for(int end=-1;end<=1;end+=2)
                    Block(side*(radius-.07f),.122f,end*(radius-.08f),.048f,.025f,.048f,Iron);
            }
            var tip=YardSocket(kind);
            var basePoint=new Vector3(tip.x,.1f,tip.z);
            Beam(basePoint,tip-Vector3.up*.21f,.09f,Bark);
            Beam(basePoint+Vector3.right*.052f,tip+new Vector3(.052f,-.21f,0),.023f,Copper);
            Insulator(tip);
            switch(kind)
            {
                case Machine.Workshop: WindingBench(); break;
                case Machine.Battery: ZincCells(); break;
                case Machine.Generator: LogEngine(); break;
                case Machine.Factory: PlankLine(); break;
            }
            return Join(kind+" yard");
        }

        void WindingBench()
        {
            // A shallow verdigris canopy shades the reel, leaving the bench open.
            for(int side=-1;side<=1;side+=2)
            {
                Block(side*.73f,.885f,.56f,.103f,1.56f,.107f,Red);
                Beam(new Vector3(side*.73f,1.34f,.56f),new Vector3(side*.73f,1.54f,.02f),.067f,Heart);
                for(int leg=0;leg<2;leg++)
                    Block(side*.63f,.385f,.42f-leg*.59f,.104f,.56f,.113f,Bark);
                Block(side*.63f,.42f,.11f,.087f,.08f,.65f,Pine);
            }
            for(int i=0;i<9;i++)
                Board(new Vector3((i-4)*.194f,1.66f,.4f),new Vector3(.19f,.069f,.94f),
                    Weather(Verdigris),Quaternion.Euler(-14,0,0));
            Block(0,1.54f,-.052f,1.8f,.106f,.079f,Trim);
            Block(0,1.788f,.85f,1.8f,.08f,.082f,Copper);
            for(int i=-3;i<=3;i++)
                Board(new Vector3(.242f*i,1.54f,-.096f),new Vector3(.064f,.064f,.023f),
                    i%2==0 ? Red : Patina,Quaternion.Euler(0,0,45));
            for(int i=0;i<4;i++) Block(0,.69f,i*.195f-.18f,1.58f,.096f,.19f,Weather(Heart));
            Block(0,.61f,-.227f,1.46f,.125f,.066f,Red);
            // Twin geared mandrels facing the worker.
            Block(.33f,.98f,.15f,.58f,.48f,.23f,Verdigris);
            Dynamo(new Vector3(.33f,1.041f,.25f),.19f);
            Log(new Vector3(.33f,1.04f,-.196f),new Vector3(.33f,1.04f,.16f),.044f,Iron,Gold);
            Block(-.34f,.772f,.128f,.48f,.06f,.49f,Bark);
            Log(new Vector3(-.34f,.77f,.128f),new Vector3(-.34f,1.25f,.128f),.036f,Iron,Gold);
        }

        void ZincCells()
        {
            Block(0,.19f,0,.865f,.16f,.86f,Verdigris);
            for(int x=-1;x<=1;x+=2)
            for(int z=-1;z<=1;z+=2)
            {
                var cell=new Vector3(.165f*x,0,.165f*z);
                Log(cell+Vector3.up*.26f,cell+Vector3.up*.91f,.154f,Dye(0x9eb7bf),Porcelain);
                Log(cell+Vector3.up*.91f,cell+Vector3.up*1.04f,.112f,Porcelain,Copper);
                Log(cell+Vector3.up*1.04f,cell+Vector3.up*1.14f,.053f,Copper,Gold);
                Block(.37f*x,.61f,.37f*z,.067f,.73f,.067f,Iron);
                Block(.165f*x,1.112f,0,.07f,.041f,.35f,Burnished);
            }
            Block(0,.921f,0,.868f,.094f,.868f,Verdigris);
            Block(0,.862f,0,.84f,.045f,.84f,Gold);
            Block(0,1.111f,.164f,.335f,.041f,.068f,Copper);
            for(int i=0;i<4;i++)
            {
                var q=Quaternion.Euler(0,i*90,0);
                Board(q*new Vector3(0,.55f,-.385f),new Vector3(.272f,.594f,.067f),Iron,q);
                for(int n=0;n<5;n++)
                    Board(q*new Vector3(.134f,.303f+n*.125f,-.424f),new Vector3(.061f,.019f,.02f),Trim,q);
            }
        }

        internal Mesh ZincLevel()
        {
            // One mesh wraps all four readouts. Its pivot stays at the zero mark.
            for(int i=0;i<4;i++)
            {
                var q=Quaternion.Euler(0,i*90,0);
                Board(q*new Vector3(0,.25f,-.429f),new Vector3(.19f,.50f,.014f),new Color(.14f,.97f,.81f,.2f),q);
            }
            return Join("Bank charge");
        }

        void LogEngine()
        {
            var centre=new Vector3(-.3f,0,.33f);
            void Ring(float y,float height,float r,Color metal) =>
                Log(centre+Vector3.up*y,centre+Vector3.up*(y+height),r,metal,metal);
            Ring(.11f,.59f,.421f,Iron);
            Ring(.67f,.64f,.38f,Red);
            Ring(1.31f,.096f,.392f,Copper);
            Ring(1.406f,.097f,.315f,Burnished);
            Ring(1.503f,.079f,.235f,Copper);
            Ring(1.582f,.763f,.147f,Slate);
            Ring(2.24f,.067f,.187f,Copper);
            Ring(2.342f,.085f,.2f,Iron);
            Ring(2.425f,.006f,.139f,Dye(0x171c22));
            for(int i=0;i<3;i++) Ring(.67f+i*.29f,.057f,.405f,Ochre);
            Block(-.3f,.428f,-.084f,.465f,.383f,.083f,Copper);
            Block(-.3f,.42f,-.14f,.386f,.28f,.043f,Iron);
            for(int i=-2;i<=2;i++) Block(i*.069f-.3f,.42f,-.187f,.02f,.27f,.026f,Slate);
            Block(.547f,.315f,.42f,.594f,.42f,.647f,Slate);
            Dynamo(new Vector3(.547f,.804f,.42f),.279f);
            Beam(new Vector3(-.28f,1.24f,.33f),new Vector3(.547f,1.24f,.33f),.091f,Copper);
            Beam(new Vector3(.547f,1.24f,.33f),new Vector3(.547f,.82f,.33f),.091f,Copper);
            for(int side=-1;side<=1;side+=2)
            {
                Block(.435f+side*.31f,.198f,-.552f,.101f,.17f,.673f,Bark);
                Block(.435f+side*.31f,.323f,-.85f,.082f,.42f,.08f,Heart);
            }
        }

        void PlankLine()
        {
            // Exposed brass gantry over the conveyor. The front opening faces the carriers.
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*1.198f;
                Block(x,.348f,.35f,.335f,.49f,.95f,Slate);
                for(int leg=-1;leg<=1;leg+=2)
                {
                    float z=.35f+leg*.378f;
                    Block(x,1.205f,z,.155f,1.74f,.154f,Verdigris);
                    Beam(new Vector3(x,1.541f,z),new Vector3(side*.713f,1.986f,z),.086f,Ochre);
                    Block(x,1.48f,z,.182f,.099f,.182f,Gold);
                }
                Block(0,1.99f,.35f+side*.378f,2.725f,.207f,.167f,Verdigris);
                Block(0,2.114f,.35f+side*.378f,2.765f,.057f,.186f,Burnished);
                for(int i=-4;i<=4;i++)
                    Board(new Vector3(i*.268f,1.992f,.35f+side*.473f),new Vector3(.084f,.084f,.043f),
                        Gold,Quaternion.Euler(0,0,45));
                Block(0,.65f,.35f+side*.339f,2.51f,.239f,.109f,Red);
                Block(.56f,.211f,-.885f+side*.138f,1.36f,.202f,.104f,Bark);
            }
            for(int i=-5;i<=5;i++)
                Log(new Vector3(i*.217f,.771f,.045f),new Vector3(i*.217f,.771f,.657f),.087f,Iron,Ochre);
            Dynamo(new Vector3(0,1.461f,.4f),.365f);
            Block(0,1.79f,.35f,.566f,.297f,.41f,Ochre);
            Log(new Vector3(0,1.46f,-.23f),new Vector3(0,1.46f,.34f),.076f,Iron,Gold);
        }

        internal Mesh FactoryBlade()
        {
            Log(Vector3.back*.028f,Vector3.forward*.028f,.42f,Dye(0x97acaf),Porcelain);
            for(int i=0;i<20;i++)
            {
                var q=Quaternion.Euler(0,18*i,0);
                Board(q*Vector3.up*.418f,new Vector3(.111f,.116f,.045f),Slate,q*Quaternion.Euler(0,0,25));
                if(i%5==0) Beam(Vector3.zero,q*Vector3.up*.311f,.061f,Ochre);
            }
            Log(Vector3.back*.065f,Vector3.forward*.063f,.132f,Verdigris,Gold);
            return Join("Plank saw");
        }

        internal Mesh YardLog()
        {
            Log(Vector3.left*.428f,Vector3.right*.428f,.123f,Bark,Heart);
            return Join("Yard timber");
        }

        internal Mesh YardBoard()
        {
            Block(0,0,0,1.195f,.098f,.355f,Heart);
            return Join("Finished plank");
        }

        internal Mesh FireBed()
        {
            Block(0,0,0,.346f,.204f,.012f,new Color(1,.341f,.042f,.2f));
            return Join("Embers");
        }

        internal Mesh YardCorners(int size,bool warning)
        {
            float edge=size*.5f-.03f;
            var colour=warning ? new Color(1,.19f,.065f,.2f) : new Color(1,.81f,.265f,.2f);
            for(int i=0;i<4;i++)
            {
                var q=Quaternion.Euler(0,90*i,0);
                Board(q*new Vector3(edge-.136f,.138f,edge),new Vector3(.33f,.057f,.067f),colour,q);
                Board(q*new Vector3(edge,.138f,edge-.136f),new Vector3(.067f,.057f,.33f),colour,q);
            }
            return Join("Machine corners");
        }
    }
}
