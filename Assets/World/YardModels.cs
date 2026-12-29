using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        internal const float BankBase=.132f, CellPitch=.83f, GaugeBase=.17f, GaugeHeight=.48f;
        internal static readonly Vector3 CellTerminal=new(-.225f,.26f,.204f);

        // Battery leads climb with the terminal on the top cell.
        internal static Vector3 YardSocket(Machine kind,int cells=1)
        {
            if(kind==Machine.Battery) return CellTerminal+Vector3.up*(BankBase+CellPitch*cells);
            float corner=Town.MachineSize(kind)*.5f-.13f;
            return new Vector3(-corner,2.22f,corner);
        }

        internal Mesh UtilityPad(Machine kind,bool twin=false)
        {
            if(kind is Machine.Boiler or Machine.Engine or Machine.Dynamo) return SteamHouse(kind,twin);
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
            if(kind==Machine.Battery) return Join("Battery plinth");
            var tip=YardSocket(kind);
            var basePoint=new Vector3(tip.x,.1f,tip.z);
            Beam(basePoint,tip-Vector3.up*.21f,.09f,Bark);
            Beam(basePoint+Vector3.right*.052f,tip+new Vector3(.052f,-.21f,0),.023f,Copper);
            Insulator(tip);
            switch(kind)
            {
                case Machine.Workshop: WindingBench(); break;
                case Machine.Generator: LogEngine(); break;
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

        internal Mesh ZincCell()
        {
            // Rolled zinc panels inside copper corner straps and painted cast-iron rims.
            Block(0,.412f,0,.75f,.685f,.75f,Dye(0x97adb4));
            foreach(float y in new[]{.053f,.764f})
            {
                Block(0,y,0,.831f,.098f,.831f,Verdigris);
                Block(0,y+.031f,0,.846f,.024f,.846f,Burnished);
            }
            Block(0,.821f,0,.707f,.018f,.707f,Iron);
            for(int i=0;i<4;i++)
            {
                var q=Quaternion.Euler(0,i*90,0);
                void Plate(float x,float y,float z,float w,float h,float depth,Color dye) =>
                    Board(q*new Vector3(x,y,z),new Vector3(w,h,depth),dye,q);
                Plate(.361f,.41f,-.361f,.086f,.64f,.086f,Copper);
                Plate(.36f,.42f,-.41f,.029f,.625f,.016f,Burnished);
                for(int side=-1;side<=1;side+=2)
                {
                    float x=side*.237f;
                    Plate(x,.404f,-.381f,.104f,.484f,.021f,Slate);
                    for(int n=0;n<5;n++) Plate(x,.217f+n*.094f,-.398f,.122f,.048f,.031f,Porcelain);
                    Plate(x,.755f,-.421f,.104f,.099f,.05f,Copper);
                    Plate(x,.757f,-.451f,.052f,.05f,.018f,Gold);
                }
                Plate(0,.41f,-.39f,.294f,.555f,.062f,Tar);
                for(int n=0;n<=4;n++)
                    Plate(.118f,GaugeBase+n*GaugeHeight/4,-.431f,.047f,.022f,.023f,Trim);
            }
            return Join("Zinc accumulator cell");
        }

        internal Mesh BatteryLid()
        {
            Block(0,.022f,0,.76f,.044f,.76f,Verdigris);
            Block(0,.047f,.204f,.53f,.043f,.068f,Copper);
            Insulator(CellTerminal);
            Insulator(new Vector3(-CellTerminal.x,CellTerminal.y,CellTerminal.z));
            // An enamel lightning inlay on the inspection hatch, visible from above.
            Block(0,.061f,-.103f,.448f,.041f,.341f,Iron);
            Beam(new Vector3(.076f,.09f,.024f),new Vector3(-.059f,.09f,-.112f),.044f,Gold);
            Block(0,.09f,-.111f,.153f,.044f,.044f,Gold);
            Beam(new Vector3(.059f,.09f,-.111f),new Vector3(-.073f,.09f,-.231f),.044f,Gold);
            return Join("Porcelain battery terminals");
        }

        internal Mesh BatteryRails()
        {
            // Local X spans one gap. Each rail meets the matching copper shoes.
            for(int side=-1;side<=1;side+=2)
            {
                Block(0,0,.237f*side,1,.072f,.095f,Copper);
                Block(0,.039f,.237f*side,1,.018f,.055f,Burnished);
            }
            Block(0,0,0,.269f,.065f,.415f,Porcelain);
            Block(0,.027f,0,.328f,.041f,.104f,Gold);
            return Join("Paired copper rails");
        }

        internal Mesh ZincLevel()
        {
            // One mesh wraps all four readouts. Its pivot stays at the zero mark.
            for(int i=0;i<4;i++)
            {
                var q=Quaternion.Euler(0,i*90,0);
                Board(q*new Vector3(0,GaugeHeight/2,-.431f),new Vector3(.177f,GaugeHeight,.014f),
                    new Color(.14f,.97f,.81f,.2f),q);
            }
            return Join("Cell charge");
        }

        internal Mesh ReserveMark()
        {
            // Brass stop across each gauge at the bottom quarter, even on an empty bank.
            for(int i=0;i<4;i++)
            {
                var q=Quaternion.Euler(0,i*90,0);
                Board(q*new Vector3(0,0,-.453f),new Vector3(.303f,.038f,.037f),Gold,q);
                Board(q*new Vector3(-.134f,0,-.455f),new Vector3(.069f,.069f,.044f),
                    Burnished,q*Quaternion.Euler(0,0,45));
            }
            return Join("Battery reserve stop");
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

        internal Mesh YardLog()
        {
            Log(Vector3.left*.428f,Vector3.right*.428f,.123f,Bark,Heart);
            return Join("Yard timber");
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
