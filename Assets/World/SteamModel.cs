using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal enum SteamPart { Fuel, Grate, Wheel, Rod, Piston, Pulley, Flange, Bearing, Pipe, Elbow, Band, Shaft, Pier }

    internal sealed partial class BuildingModel
    {
        static readonly Vector3 SteamStack=new(-.21f,2.64f,.32f);
        internal const float TwinWidth=.90f;
        internal static readonly Vector3 TwinScale=new(.79f,1,.78f);
        internal static float RackX(bool twin) => twin ? 0 : .492f;
        // The twin pair sits further back to leave the left delivery tile open.
        // Use the same transform for the ironwork and its moving parts.
        static Vector3 VesselPoint(Vector3 p,int bank) => bank==0 ? p :
            new Vector3(bank*.41f,.0f,.215f)+Vector3.Scale(p-Vector3.right*.133f,TwinScale);
        internal static Vector3 GrateCentre(int bank) => VesselPoint(new(.133f,.707f,-.574f),bank);
        static Vector3 StackTop(bool twin) => twin ? new(.133f,2.808f,.32f) : SteamStack;
        internal static Vector3 SmokeOrigin(int bank) => VesselPoint(StackTop(bank!=0),bank);
        internal static readonly Vector3 FlywheelCentre=new(.39f,.75f,-.41f);
        internal const float StrokeRadius=.192f, RodLength=.57f, SteamHeight=1.68f, BandHeight=1.92f;
        internal const float BoilerWidth=.72f, BoilerDepth=.71f, EngineWidth=.91f, EngineDepth=.60f;
        static readonly Color Enamel=Dye(0x356345), Lacquer=Dye(0xb13722);

        // A turned surface with independent edges on the end caps. Close bearings and
        // small bands have a different material on the shoulder than on the barrel.
        void Turn(Vector3 from,Vector3 to,float radius,Color tint,Color end,int count=24)
        {
            var axis=(to-from).normalized;
            var u=Vector3.Cross(axis,Abs(axis.y)>.9f ? Vector3.right : Vector3.up).normalized;
            var v=Vector3.Cross(axis,u);
            int start=vertices.Count;
            for(int i=0;i<count;i++)
            {
                float a=i*2*PI/count;
                var r=radius*(u*Cos(a)+v*Sin(a));
                vertices.Add(from+r); vertices.Add(to+r);
                vertices.Add(from+r); vertices.Add(to+r);
                colours.Add(tint); colours.Add(tint);
                colours.Add(end); colours.Add(end);
            }
            for(int i=0;i<count;i++)
            {
                int j=start+i*4,k=start+((i+1)%count)*4;
                triangles.Add(j); triangles.Add(k); triangles.Add(j+1);
                triangles.Add(k); triangles.Add(k+1); triangles.Add(j+1);
                if(i==0 || i==count-1) continue;
                triangles.Add(start+2); triangles.Add(k+2); triangles.Add(j+2);
                triangles.Add(start+3); triangles.Add(j+3); triangles.Add(k+3);
            }
        }

        internal static Vector3 Vent(bool boiler,bool twin) =>
            new((twin ? TwinWidth : boiler ? BoilerWidth : EngineWidth)-.047f,1.67f,
                -(boiler ? BoilerDepth : EngineDepth)-.28f);

        internal Mesh SteamHouse(Machine kind,bool twin=false)
        {
            bool boiler=kind==Machine.Boiler;
            float w=twin ? TwinWidth : boiler ? BoilerWidth : EngineWidth, d=boiler ? BoilerDepth : EngineDepth;
            const float eave=1.48f;
            Color frame=boiler ? Trim : Heart, paint=boiler ? Red : Dye(0x355239);
            Block(0,.045f,0,w*2,.161f,d*2,Slate);
            for(int i=-5;i<=5;i++)
            {
                Block(i*w*.175f,.83f,d,.171f*w,1.31f,.067f,Weather(paint));
                Block(i*w*.175f,.163f,0,.172f*w,.079f,d*2,Weather(Bark));
            }
            for(int side=-1;side<=1;side+=2)
            {
                for(int i=-4;i<=4;i++)
                    Block(side*w,.83f,i*d*.213f,.059f,1.31f,d*.205f,Weather(paint));
                // Deep framed light facing each machine aisle.
                Block(side*(w+.036f),.91f,0,.026f,.552f,.531f,Dye(0x293d48));
                for(int i=-1;i<=1;i++)
                {
                    Block(side*(w+.057f),.91f+i*.273f,0,.052f,.033f,.574f,frame);
                    Block(side*(w+.059f),.91f,i*.27f,.052f,.56f,.034f,frame);
                }
                Block(side*(w+.055f),.603f,0,.129f,.053f,.64f,Weather(Oak));
                for(int i=-2;i<=2;i++)
                {
                    SplitStone(i*w*.404f,.128f,side*d,w*.402f,.182f,.115f,Weather(Stone));
                    SplitStone(side*w,.128f,i*d*.373f,.124f,.182f,d*.366f,Weather(Slate));
                }
                Block(0,.167f,d*side,2*w+.064f,.078f,.108f,Bark);
                Block(0,1.448f,d*side,2*w+.104f,.105f,.131f,frame);
                for(int end=-1;end<=1;end+=2)
                {
                    float x=side*w,z=end*d;
                    Post(x,.817f,z,.105f,1.36f,.111f,Weather(frame));
                    Block(x,.234f,z,.118f,.075f,.119f,Iron);
                    Block(x,1.367f,z,.119f,.077f,.129f,Bark);
                    Beam(new(x,1.115f,z),new(x-side*.3f,1.43f,z),.065f,frame);
                    foreach(float y in new[]{.234f,1.36f})
                        Log(new(x,y,z),new(x,y,z+end*.078f),.018f,Iron,Gold);
                }
            }

            // Reuse village shakes and turn the converter ridge along the drive.
            int roof=vertices.Count;
            float rise=boiler ? .455f : .279f;
            Shingles(boiler?w:d,boiler?d:w-.09f,eave,rise,Dye(0x7f5a36),frame);
            var rot=Quaternion.Euler(0,boiler ? 0 : 90,0);
            for(int i=roof;i<vertices.Count;i++) vertices[i]=rot*(vertices[i]-Vector3.forward*Centre);
            for(int end=-1;end<=1;end+=2)
            for(int i=-5;i<=5;i++)
            {
                float h=rise*(1-Abs(i)/6f);
                var p=new Vector3(i*(boiler?w:d)/6f,eave+h*.5f,end*(boiler?d:w));
                Board(rot*p,new Vector3((boiler?w:d)*.164f,h,.063f),Weather(paint),rot);
            }
            if(boiler) BrickBoiler(twin);
            else EngineBed(kind==Machine.Dynamo);
            // Brass relief pipe follows the corner post and clears the eave.
            var tip=Vent(boiler,twin);
            var knee=tip-Vector3.up*.53f;
            Turn(knee+Vector3.forward*.42f,knee,.048f,Copper,Iron);
            Turn(knee-Vector3.up*.04f,tip,.05f,Copper,Iron);
            Turn(tip-Vector3.up*.26f,tip-Vector3.up*.17f,.093f,Iron,Gold);
            Turn(tip-Vector3.up*.081f,tip,.078f,Burnished,Gold);
            Turn(tip,tip+Vector3.up*.006f,.049f,Tar,Tar);
            return Join(kind+" house");
        }

        void BrickBoiler(bool twin)
        {
            for(int i=-1;i<=1;i++)
                Nodule(new(i*.059f,1.583f,-.761f),new(.028f,.093f,.028f),Trim,lean:-i*43);
            BoilerVessel(twin ? -1 : 0);
            if(twin) BoilerVessel(1);

            // On the larger model the taller rack sits between the two doors.
            float rack=RackX(twin), height=twin ? .815f : .487f;
            Block(rack,.114f,-.754f,.392f,.088f,.391f,Bark);
            for(int i=-1;i<=1;i+=2)
                Post(rack+i*.183f,.0875f+height*.5f,-.871f,.036f,height,.049f,Iron);
        }

        void BoilerVessel(int bank)
        {
            int start=vertices.Count;
            const float x=.133f;
            for(int row=0;row<2;row++)
            for(int i=-2;i<=2;i++)
                Block(x+i*.184f,.25f+row*.101f,0,.18f,.096f,.988f,Weather(Lacquer));
            Block(x,.406f,0,.964f,.031f,1.016f,Iron);
            void Shell(float y,float height,float r,Color metal) =>
                Turn(new(x,y,0),new(x,y+height,0),r,metal,metal,36);
            Shell(.42f,.769f,.432f,Dye(0x383942));
            Nodule(new(x,1.182f,0),new(.434f,.231f,.434f),Slate);
            foreach(float y in new[]{.466f,1.155f})
            {
                Shell(y-.044f,.088f,.453f,Iron);
                Shell(y+.036f,.013f,.456f,Ash);
                for(int i=0;i<18;i++)
                {
                    var r=Quaternion.Euler(0,i*20,0)*Vector3.forward;
                    var centre=new Vector3(x,y,0);
                    Log(centre+r*.444f,centre+r*.476f,.022f,Slate,Ash);
                }
            }
            Block(x,.689f,-.439f,.514f,.512f,.159f,Iron);
            Block(x,.70f,-.526f,.403f,.366f,.035f,Tar);
            Block(x,.70f,-.548f,.352f,.315f,.022f,Iron);
            for(int side=-1;side<=1;side+=2)
                Block(x-.225f,.688f+side*.14f,-.532f,.137f,.04f,.045f,Ash);
            Log(new(.333f,.753f,-.544f),new(.412f,.668f,-.589f),.023f,Gold,Burnished);
            Turn(new(.369f,1.068f,-.31f),new(.369f,1.068f,-.556f),.123f,Burnished,Gold);
            Turn(new(.369f,1.068f,-.556f),new(.369f,1.068f,-.568f),.097f,Bark,Trim);
            Beam(new(.369f,1.068f,-.574f),new(.417f,1.129f,-.574f),.014f,Tar);
            for(int i=-3;i<=3;i++)
            {
                var mark=Quaternion.Euler(0,0,i*35)*Vector3.up;
                Beam(new Vector3(.369f,1.068f,-.575f)+mark*.077f,
                    new Vector3(.369f,1.068f,-.575f)+mark*.094f,.008f,i==3 ? Red : Tar);
            }
            var top=StackTop(bank!=0);
            Turn(new(x,1.312f,0),new(top.x,1.75f,top.z),.145f,Iron,Iron);
            int courses=bank==0 ? 9 : 11;
            for(int i=0;i<courses;i++)
            for(int j=-1;j<=1;j+=2)
            {
                bool odd=i%2==1;
                Block(top.x+(odd?0:.082f*j),1.81f+i*.084f,top.z+(odd?.082f*j:0),
                    odd?.324f:.16f,.08f,odd?.16f:.324f,Weather(Dye(0xa3482f)));
            }
            ChimneyCap(top,.404f,.404f,Slate);
            if(bank!=0)
                for(int i=start;i<vertices.Count;i++) vertices[i]=VesselPoint(vertices[i],bank);
        }

        void EngineBed(bool electric)
        {
            // Louvered ridge vent with an overhanging slate cap.
            Block(0,1.969f,0,.61f,.318f,.34f,Tar);
            for(int i=-1;i<=1;i++)
                Block(0,2.008f+i*.063f,0,.618f,.026f,.409f,Weather(Oak));
            for(int s=-1;s<=1;s+=2)
            {
                Block(.308f*s,1.968f,0,.054f,.312f,.405f,Heart);
                for(int i=-3;i<=3;i++)
                    Board(new(i*.099f,2.153f,s*.114f),new(.095f,.054f,.252f),
                        Weather(Bark),Quaternion.Euler(16*s,0,0));
            }
            Block(0,2.196f,0,.716f,.054f,.049f,Oak);
            if(electric)
                for(int i=-1;i<=1;i+=2)
                    Insulator(new Vector3(.238f*i,2.359f,0));
            Turn(new(-.43f,.75f,.11f),new(-.59f,.75f,-.5f),.061f,Copper,Burnished);
            // Sleeved horizontal cylinder and guides on a green cast-iron bed.
            Block(-.598f,.48f,-.37f,.31f,.536f,.16f,Enamel);
            Block(-.594f,.249f,-.441f,.407f,.082f,.336f,Enamel);
            Block(-.606f,.916f,-.482f,.258f,.068f,.18f,Enamel);
            Block(-.606f,.95f,-.482f,.274f,.019f,.188f,Gold);
            Turn(new(-.805f,.75f,-.53f),new(-.405f,.75f,-.53f),.147f,Enamel,Iron);
            for(int side=-1;side<=1;side+=2)
            {
                float x=-.607f+side*.169f;
                Turn(new(x-.022f,.75f,-.53f),new(x+.022f,.75f,-.53f),.16f,Iron,Burnished);
                Turn(new(x-.009f,.75f,-.53f),new(x+.009f,.75f,-.53f),.165f,Burnished,Copper);
                Log(new(x,.29f,-.527f),new(x,.317f,-.527f),.022f,Iron,Gold);
            }
            Block(.39f,.48f,-.187f,.183f,.55f,.178f,Verdigris);
            Block(.39f,.238f,-.187f,.324f,.084f,.268f,Enamel);
            Log(FlywheelCentre,new(.39f,.75f,.32f),.057f,Iron,Gold);
            if(!electric) return;

            // Offset the dynamo under the slide. Belt transmission on the rear shaft
            // keeps the copper windings visible through the front of the shed.
            var coil=new Vector3(-.363f,.40f,-.695f);
            Block(coil.x,.202f,coil.z,.65f,.082f,.396f,Verdigris);
            int start=vertices.Count;
            Dynamo(Vector3.zero,.191f);
            var tilt=Quaternion.Euler(0,90,0);
            for(int i=start;i<vertices.Count;i++) vertices[i]=coil+tilt*vertices[i];
            var drive=coil+Vector3.right*.283f;
            Block(drive.x,coil.y,coil.z,.113f,.147f,.157f,Verdigris);
            Turn(drive,new(drive.x,drive.y,.29f),.044f,Iron,Burnished);
            Vector3 a=new(.39f,.75f,.22f), b=new(drive.x,drive.y,.22f);
            var offset=Vector3.Cross((a-b).normalized,Vector3.forward)*.112f;
            foreach(var p in new[]{a,b}) Turn(p-Vector3.forward*.047f,p+Vector3.forward*.047f,.112f,Iron,Copper);
            Beam(a+offset,b+offset,.038f,Tar);
            Beam(a-offset,b-offset,.038f,Tar);
            var tap=YardSocket(Machine.Dynamo);
            Post(tap.x,1.183f,tap.z,.068f,1.998f,.068f,Bark);
            Beam(coil,new(tap.x,.56f,tap.z),.029f,Iron);
            Beam(new(tap.x+.039f,.56f,tap.z),tap-Vector3.up*.132f,.028f,Copper);
            Insulator(tap);
        }

        // All workshops share a vertical input shaft. Horizontal overhead belts can
        // meet the pulley from any compass bearing without crossing the worker's path.
        internal static Vector3 ClutchBase(bool mill) => mill ? new(1.671f,1.101f,1.03f) : DrumCentre+Vector3.forward*.412f;

        void RimCasting()
        {
            // Curved inside and outside edges, near and far machined lips.
            for(int i=0;i<48;i++)
            {
                var q=Quaternion.Euler(0,0,i*7.5f);
                Board(q*new Vector3(.401f,0,0),new(.064f,.055f,.1f),Lacquer,q);
                Board(q*new Vector3(.428f,0,-.05f),new(.011f,.057f,.01f),Dye(0xe4653f),q);
                if(i%6!=0) continue;
                Board(q*new Vector3(.207f,0,0),new(.34f,.044f,.054f),Red,q);
                Board(q*new Vector3(.351f,0,0),new(.053f,.066f,.069f),Lacquer,q);
            }
            Turn(Vector3.forward*.07f,Vector3.back*.054f,.117f,Red,Lacquer);
            Turn(Vector3.back*.054f,Vector3.back*.083f,.071f,Burnished,Gold);
            Log(Vector3.back*.083f,Vector3.back*.094f,.038f,Iron,Slate);
            var stud=Vector3.right*StrokeRadius;
            Turn(stud,stud+Vector3.back*.178f,.037f,Iron,Gold);
        }

        internal Mesh SteamPiece(SteamPart part)
        {
            switch(part)
            {
                case SteamPart.Wheel:
                    RimCasting();
                    break;
                case SteamPart.Rod:
                    Block(RodLength*.5f,0,0,RodLength,.039f,.045f,Dye(0xa6a7a5));
                    for(int i=0;i<=1;i++)
                    {
                        var p=new Vector3(i*RodLength,0,0);
                        Turn(p+Vector3.forward*.026f,p+Vector3.back*.037f,.054f,Iron,Ash);
                        Log(p,p+Vector3.back*.047f,.025f,Slate,Gold);
                    }
                    break;
                case SteamPart.Piston:
                    Turn(Vector3.left*.425f,Vector3.zero,.032f,Ash,Slate);
                    Block(-.054f,0,0,.11f,.119f,.112f,Enamel);
                    break;
                case SteamPart.Grate:
                    for(int i=-1;i<=1;i++)
                    {
                        Block(i*.09f,0,0,.065f,.215f,.02f,new Color(1,.26f,.03f,.2f));
                        Block(i*.09f,-.016f,-.012f,.04f,.17f,.008f,new Color(1,.8f,.14f,.2f));
                    }
                    break;
                case SteamPart.Fuel:
                    for(int i=-1;i<=1;i+=2)
                    {
                        var root=new Vector3(i*.083f,0,0);
                        Log(root,root+Vector3.back*.344f,.083f,Weather(Bark),Heart);
                        Log(root+Vector3.back*.345f,root+Vector3.back*.348f,.046f,Pine,Oak);
                    }
                    break;
                case SteamPart.Pulley:
                    Turn(Vector3.down*.059f,Vector3.up*.059f,.153f,Tar,Iron);
                    for(int i=-1;i<=1;i+=2)
                        Turn(Vector3.up*(i*.053f),Vector3.up*(i*.069f),.167f,Copper,Burnished);
                    Log(Vector3.up*.06f,Vector3.up*.107f,.067f,Iron,Gold);
                    Block(.098f,.073f,0,.093f,.016f,.039f,Iron);
                    break;
                case SteamPart.Flange:
                case SteamPart.Bearing:
                    // The local X axis points out of the wall along the stub.
                    bool pipe=part==SteamPart.Flange;
                    Turn(Vector3.left*.06f,Vector3.right*.045f,.148f,Iron,Slate);
                    Turn(Vector3.right*.043f,Vector3.right*.074f,.128f,pipe ? Copper : Enamel,Gold);
                    Turn(Vector3.right*.07f,Vector3.right*.11f,.087f,Burnished,Iron);
                    for(int i=0;i<6;i++)
                    {
                        var pin=Quaternion.AngleAxis(60*i,Vector3.right)*Vector3.up*.108f;
                        Turn(pin+Vector3.right*.071f,pin+Vector3.right*.089f,.015f,Iron,Gold,6);
                    }
                    break;
                case SteamPart.Pipe:
                    Turn(Vector3.zero,Vector3.right,.065f,Dye(0xdf773e),Copper);
                    for(int i=0;i<3;i++)
                    {
                        var p=Vector3.right*(.168f+i*.332f);
                        Turn(p,p+Vector3.right*.013f,.083f,Copper,Burnished);
                    }
                    break;
                case SteamPart.Elbow:
                    Nodule(Vector3.zero,Vector3.one*.092f,Burnished);
                    break;
                case SteamPart.Shaft:
                    Turn(Vector3.zero,Vector3.right,.048f,Iron,Gold);
                    break;
                case SteamPart.Band:
                    for(int i=-1;i<=1;i+=2)
                        Block(.5f,0,i*.152f,1,.087f,.019f,Bark);
                    break;
                case SteamPart.Pier:
                    SplitStone(0,.098f,0,.23f,.128f,.224f,Stone);
                    Post(0,.84f,0,.092f,1.54f,.092f,Oak);
                    Block(0,1.56f,0,.593f,.094f,.118f,Bark);
                    for(int i=-1;i<=1;i+=2)
                    {
                        Beam(Vector3.up*1.26f,new(i*.228f,1.55f,0),.058f,Pine);
                        Log(new(i*.198f,1.55f,-.071f),new(i*.198f,1.55f,.071f),.019f,Iron,Ash);
                    }
                    break;
            }
            return Join(part.ToString());
        }
    }
}
