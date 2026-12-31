using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        internal Mesh Handcart(bool timber)
        {
            for(int i=-2;i<=2;i++) Block(0,.224f,.54f+i*.084f,.42f,.04f,.079f,i%2==0 ? Pine : Heart);
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*.17f;
                Beam(new Vector3(x,.54f,.21f),new Vector3(x,.22f,.51f),.035f,Bark);
                Beam(new Vector3(x,.54f,.18f),new Vector3(x,.54f,.32f),.038f,Heart);
                Block(x,.31f,.54f,.035f,.15f,.46f,Ochre);
                if(!timber) continue;
                float z=.54f+side*.099f;
                Log(new Vector3(-.32f,.34f,z),new Vector3(.32f,.34f,z),.096f,Bark,Heart);
            }
            Log(new Vector3(-.28f,.18f,.54f),new Vector3(.28f,.18f,.54f),.038f,Iron,Iron);
            return Join(timber ? "Loaded handcart" : "Food handcart");
        }

        internal Mesh CartWheels()
        {
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*.245f;
                Vector3 Rim(int i) => new Vector3(x,.165f*Cos(i*PI/8),.165f*Sin(i*PI/8));
                for(int i=0;i<16;i++)
                {
                    Beam(Rim(i),Rim(i+1),.033f,Iron);
                    if(i%2==0) Beam(new Vector3(x,0,0),Rim(i),.022f,Heart);
                }
            }
            return Join("Cart wheels");
        }

        internal Mesh Trestle()
        {
            for(int s=-1;s<=1;s+=2)
            {
                float x=.19f*s;
                for(int foot=-1;foot<=1;foot+=2)
                    Beam(new Vector3(x,0,.37f+.115f*foot),new Vector3(x,.33f,.39f),.045f,Bark);
                Block(x,.327f,.39f,.066f,.055f,.184f,Pine);
            }
            Block(0,.17f,.39f,.42f,.039f,.04f,Ochre);
            Block(0,.384f,.39f,.59f,.071f,.159f,Pine);
            Block(0,.415f,.413f,.56f,.014f,.067f,Heart);
            Log(new Vector3(.138f,.415f,.442f),new Vector3(.138f,.438f,.442f),.015f,Iron,Slate);
            return Join("Joiner's trestle");
        }

        internal Mesh BenchPlane()
        {
            // Origin on the sole. The front knob and rear tote are a palm apart.
            Block(0,.019f,0,.19f,.032f,.058f,Heart);
            Block(0,.004f,0,.19f,.008f,.056f,Iron);
            Board(new Vector3(0,.049f,0),new Vector3(.012f,.066f,.047f),Slate,Quaternion.Euler(0,0,-28));
            Log(new Vector3(-.064f,.028f,0),new Vector3(-.064f,.074f,0),.014f,Bark,Heart);
            Block(-.064f,.072f,0,.036f,.023f,.035f,Ochre);
            Beam(new Vector3(.064f,.031f,0),new Vector3(.064f,.103f,0),.023f,Bark);
            return Join("Wooden plane");
        }

        internal Mesh Sawdust()
        {
            // One small cluster, in the same timber palette as the cut.
            for(int i=0;i<7;i++)
                Block(.012f*(i%3),.015f*Sin(i*3.7f),.019f*Cos(i*2.6f),
                    .011f,.008f,.016f,i%2==0 ? Pine : Ochre);
            return Join("Saw flecks");
        }

        internal Mesh FrameSaw()
        {
            // Closed wooden grip and a thin backed blade. The palm is the origin.
            Block(0,0,0,.03f,.116f,.029f,Heart);
            Block(0,-.013f,.076f,.032f,.13f,.032f,Heart);
            for(int side=-1;side<=1;side+=2)
                Beam(new Vector3(0,side*.05f,0),new Vector3(0,side*.055f-.012f,.082f),.024f,Pine);
            Block(0,-.046f,.282f,.009f,.095f,.39f,Dye(0xbac3c2));
            Block(0,.003f,.28f,.016f,.017f,.404f,Iron);
            for(int i=0;i<19;i++)
                Board(new Vector3(0,-.094f,.1f+i*.02f),new Vector3(.009f,.013f,.013f),Slate,Quaternion.Euler(45,0,0));
            return Join("Frame saw");
        }

        internal Mesh BuilderHammer()
        {
            // The palm is the origin. A leather grip ends in a small flared butt.
            Log(Vector3.down*.048f,Vector3.up*.193f,.0105f,Pine,Heart);
            Log(Vector3.down*.046f,Vector3.up*.045f,.013f,Bark,Tar);
            Log(Vector3.down*.05f,Vector3.down*.04f,.015f,Heart,Bark);
            Log(Vector3.up*.139f,Vector3.up*.161f,.014f,Slate,Iron);

            // Cross-peen, eye and polished striking face along local +Z.
            var steel=Dye(0x9ca7a9);
            int first=vertices.Count;
            void Ring(float z,float width,float height,Color dye)
            {
                int start=vertices.Count;
                for(int i=0;i<8;i++)
                {
                    float angle=(i+.5f)*PI/4;
                    vertices.Add(new Vector3(width*Cos(angle),.172f+height*Sin(angle),z));
                    colours.Add(dye);
                    if(start==first) continue;
                    int a=start+i,b=start+(i+1)%8;
                    triangles.Add(a-8); triangles.Add(b-8); triangles.Add(b);
                    triangles.Add(a-8); triangles.Add(b); triangles.Add(a);
                }
            }
            Ring(-.063f,0,0,steel);
            Ring(-.063f,.023f,.005f,steel);
            Ring(-.019f,.019f,.023f,Slate);
            Ring(.016f,.020f,.023f,Slate);
            Ring(.037f,.016f,.017f,Iron);
            Ring(.048f,.023f,.023f,Slate);
            Ring(.059f,.023f,.023f,steel);
            Ring(.063f,.019f,.019f,steel);
            Ring(.063f,0,0,steel);
            return Join("Forged hammer");
        }


        internal Mesh QuarryStone()
        {
            Board(Vector3.zero,new Vector3(.35f,.2f,.23f),Stone,Quaternion.Euler(0,6,0));
            Block(-.035f,.1f,0,.24f,.035f,.18f,Ash);
            return Join("Cut stone");
        }

        internal Mesh FieldTool(bool reap)
        {
            if(reap)
            {
                Log(Vector3.down*.052f,Vector3.up*.067f,.012f,Heart,Pine);
                Beam(new Vector3(0,.067f,0),new Vector3(0,.15f,.022f),.017f,Iron);
                Beam(new Vector3(0,.15f,.022f),new Vector3(0,.207f,.091f),.019f,Slate);
                Beam(new Vector3(0,.207f,.091f),new Vector3(0,.197f,.158f),.015f,Iron);
                Beam(new Vector3(0,.197f,.158f),new Vector3(0,.148f,.192f),.009f,Ash);
            }
            else
            {
                Log(Vector3.down*.17f,Vector3.up*.39f,.012f,Heart,Pine);
                Block(0,.37f,.03f,.032f,.033f,.085f,Iron);
                Block(0,.347f,.076f,.084f,.078f,.009f,Slate);
            }
            return Join(reap ? "Sickle" : "Hoe");
        }

        // Head sections run from the poll to the working edge along local +Z.
        void ToolHead(Color tone,params (float z,float y,float width,float depth)[] rings)
        {
            Vector3 Rim(int i,int j)
            {
                var r=rings[i];
                float a=j*PI/3;
                return new Vector3(r.width*Cos(a),r.y-r.depth*Sin(a),r.z);
            }
            for(int i=1;i<rings.Length;i++)
                for(int j=0;j<6;j++)
                    Facet(Rim(i-1,j),Rim(i,j),Rim(i,j+1),Rim(i-1,j+1),
                        j==4 ? Color.Lerp(tone,Color.white,.28f) : j<3 ? tone*.78f : tone);
        }

        internal Mesh TrailBag(int tier)
        {
            // Local origin is the centre of contact with the travelling cloak.
            float w=.076f+.009f*tier,h=.068f+.008f*tier;
            var hide=tier==0 ? Dye(0x92512c) : tier==1 ? Dye(0xa56638) : Spruce;
            var leather=Dye(0x613622);
            var saddle=Dye(0xb87543);
            var brass=Dye(0xdfaa53);

            // Rounded corners and a slightly tucked base give the leather volume.
            void Pouch(float x,float y,float z,float width,float height,float depth,Color tone)
            {
                const int count=24;
                int first=vertices.Count;
                float Round(float v)=>Sign(v)*Pow(Abs(v),.48f);
                void Ring(float level,float size)
                {
                    int start=vertices.Count;
                    for(int i=0;i<count;i++)
                    {
                        float a=i*2*PI/count;
                        float u=Round(Sin(a)),v=Round(Cos(a));
                        vertices.Add(new Vector3(x+width*size*u,y+height*level,
                            z+depth*size*v+.004f*u*u));
                        colours.Add(tone*(.89f+.09f*level+.025f*Sin(7*a)));
                        if(start==first) continue;
                        int k=start+i,j=start+(i+1)%count;
                        triangles.Add(k-count); triangles.Add(j-count); triangles.Add(k);
                        triangles.Add(k); triangles.Add(j-count); triangles.Add(j);
                    }
                }
                Ring(-1,0); Ring(-.96f,.71f); Ring(-.77f,.94f); Ring(-.28f,1);
                Ring(.64f,.97f); Ring(.92f,.84f); Ring(1,0);
            }
            Pouch(0,0,-.033f,w,h,.043f,hide);
            Pouch(0,h*.53f,-.044f,w*1.03f,h*.52f,.044f,tier==2 ? Dye(0x476953) : saddle);
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*w*.62f;
                // Shoulder straps turn over the mantle and back under the arms.
                var strap=new Vector3[]{
                    new(x,h*.66f,-.026f), new(side*.059f,.117f,-.012f),
                    new(side*.062f,.162f,.018f), new(side*.063f,.187f,.058f),
                    new(side*.061f,.16f,.102f), new(side*.063f,.116f,.111f),
                    new(side*.064f,.078f,.098f), new(side*.069f,.044f,.078f),
                    new(side*.078f,.012f,.04f),
                    new(side*w,-h*.4f,-.02f)
                };
                for(int i=1;i<strap.Length;i++) Beam(strap[i-1],strap[i],.012f,leather);
                Block(x,h*.51f,-.087f,.015f,h*.78f,.006f,leather);
                Block(x,-h*.22f,-.076f,.015f,h*.70f,.008f,leather);
                Block(x,h*.09f,-.087f,.022f,.021f,.009f,brass);
                Block(x,h*.09f,-.092f,.012f,.011f,.003f,leather);
                if(tier==2) Pouch(side*w,-.022f,-.033f,.016f,.037f,.031f,leather);
            }
            if(tier==2)
            {
                float y=-h-.019f;
                Log(new(-.114f,y,-.041f),new(.114f,y,-.041f),.027f,Dye(0xc9a66c),Heart);
                for(int side=-1;side<=1;side+=2)
                    Log(new(.05f*side,y,-.041f),new(.066f*side,y,-.041f),.029f,leather,leather);
            }
            return Join("Trail bag");
        }

        internal Mesh WorkTool(bool pick,int tier=0)
        {
            Log(Vector3.down*.084f,Vector3.up*.345f,.012f,Heart,Pine);
            Log(Vector3.down*.087f,Vector3.down*.069f,.014f,Bark,Heart);
            if(pick)
                ToolHead(Iron,(-.135f,.288f,0,0),(-.132f,.29f,.027f,.004f),(-.065f,.317f,.016f,.016f),
                    (0,.325f,.023f,.024f),(.084f,.305f,.014f,.014f),(.154f,.262f,0,0));
            else
                ToolHead(tier>0 ? Dye(0xc3d0d5) : Slate,(-.035f,.319f,0,0),(-.034f,.319f,.018f,.033f),(0,.319f,.022f,.034f),
                    (.049f,.312f,.013f,.04f),(.079f,.304f,.002f,.056f),(.08f,.304f,0,.056f));
            if(tier==2)
            {
                Log(Vector3.up*.244f,Vector3.up*.287f,.021f,Ochre,Heart);
                Log(Vector3.down*.068f,Vector3.up*.084f,.018f,Tar,Ochre);
                ToolHead(Iron,(-.091f,.319f,0,0),(-.079f,.319f,.01f,.04f),(0,.319f,.022f,.027f));
            }
            return Join(pick ? "Quarry pick" : "Felling axe");
        }

        internal Mesh FlintPick()
        {
            Band(-.053f,.014f,-.039f,.011f,Heart,8);
            Band(-.039f,.011f,.20f,.009f,Pine,8);
            Band(.20f,.009f,.268f,.016f,Heart,8);
            Log(Vector3.down*.053f,Vector3.down*.051f,.014f,Heart,Bark);
            Log(Vector3.up*.267f,Vector3.up*.27f,.016f,Heart,Pine);
            ToolHead(Dye(0x536378),(-.058f,.245f,0,0),(-.045f,.243f,.019f,.023f),
                (-.012f,.24f,.024f,.03f),(.041f,.234f,.018f,.023f),(.09f,.217f,.014f,.015f),
                (.105f,.205f,.009f,.013f),(.139f,.175f,0,0));
            var hide=Dye(0xC68A47);
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*.021f;
                Beam(new Vector3(x,.211f,-.018f),new Vector3(x,.263f,.018f),.009f,hide);
                Beam(new Vector3(x,.211f,.018f),new Vector3(x,.263f,-.018f),.008f,Heart);
            }
            Band(.195f,.014f,.214f,.015f,hide,8);
            return Join("Bound flint pick");
        }

        internal Mesh FishingRod(int tier=0)
        {
            var tip=new Vector3(.13f,.64f,.87f);
            var butt=new Vector3(.17f,-.175f,-.067f);
            Beam(butt,tip,.012f+.005f*tier,tier==2 ? Spruce : Heart);
            if(tier>0)
            {
                var reel=Vector3.Lerp(butt,tip,.19f)+Vector3.down*.043f;
                Log(reel-Vector3.right*.04f,reel+Vector3.right*.04f,.048f,tier==1 ? Slate : Ochre,Iron);
                for(int i=1;i<=tier+1;i++)
                    Beam(Vector3.Lerp(butt,tip,i*.29f),Vector3.Lerp(butt,tip,i*.29f+.04f),.032f,tier==2 ? Ochre : Iron);
            }
            Beam(tip,new Vector3(.13f,-.58f,.87f),.003f,Trim);
            Block(.13f,-.57f,.87f,.025f,.046f,.025f,Red);
            return Join("Rod and float");
        }

        internal Mesh FishingWake()
        {
            Vector3 Point(float a) => new Vector3(Cos(a),0,Sin(a));
            for(int i=0;i<32;i++)
            {
                if(i%8==0) continue;
                Beam(Point(i*PI/16),Point((i+1)*PI/16),.034f,Dye(0xc0ebe1));
            }
            return Join("Broken fishing ripple");
        }

        internal Mesh Trout()
        {
            // Cross sections run from the snout to the narrow root of the tail.
            var back=Dye(0x234658); var flank=Dye(0x93bdbe); var belly=Dye(0xfff1cf);
            var stripe=Dye(0xe98e72); var fin=Dye(0xc06937);
            var sections=new (float x,float height,float width)[] {
                (-.208f,.009f,.009f),(-.171f,.043f,.034f),(-.122f,.064f,.047f),
                (-.051f,.071f,.051f),(.029f,.062f,.042f),(.098f,.034f,.026f),(.14f,.017f,.012f)
            };
            Vector3 Rim(int i,int j)
            {
                var (x,h,w)=sections[i];
                float a=j*PI/6;
                return new Vector3(x,h*Cos(a),w*Sin(a));
            }
            void Tri(Vector3 a,Vector3 b,Vector3 c,Color colour)
            {
                int n=vertices.Count;
                vertices.Add(a); vertices.Add(b); vertices.Add(c);
                for(int i=0;i<3;i++) { triangles.Add(n+i); colours.Add(colour); }
            }
            void Fin(Vector3 a,Vector3 b,Vector3 c)
            {
                Tri(a,b,c,fin); Tri(c,b,a,fin);
                Beam(a,b,.005f,Ochre);
            }
            for(int i=0;i<sections.Length-1;i++)
            for(int j=0;j<12;j++)
            {
                int band=Min(j,11-j);
                Color dye=band==0 ? back : band>=4 ? belly : band==3 && i>0 ? stripe : band==1 ? Dye(0x548693) : flank;
                var a=Rim(i,j); var b=Rim(i,j+1); var c=Rim(i+1,j+1); var d=Rim(i+1,j);
                Tri(a,b,c,dye); Tri(a,c,d,dye);
                if(i==0) Tri(Vector3.left*.208f,b,a,Tar);
            }
            for(int side=-1;side<=1;side+=2)
            {
                Vector3 At(float x,float y,float z) => new Vector3(x,y,z*side);
                // Broad lobes and a deep fork separate the tail from the supporting hand.
                var tip=At(.231f,.074f*side,0);
                Fin(At(.132f,.014f*side,0),tip,At(.194f,0,0));
                Fin(At(.132f,.014f*side,0),At(.194f,0,0),At(.132f,0,0));
                Beam(At(-.205f,-.004f,.01f),At(-.171f,-.011f,.034f),.004f,Tar);
                Beam(At(-.131f,.027f,.042f),At(-.12f,0,.048f),.006f,back);
                Beam(At(-.12f,0,.048f),At(-.135f,-.033f,.038f),.006f,back);
                Fin(At(-.116f,-.015f,.041f),At(-.066f,-.058f,.067f),At(-.07f,-.022f,.048f));
                Log(At(-.162f,.014f,.029f),At(-.162f,.014f,.039f),.014f,Ochre,Heart);
                Log(At(-.162f,.014f,.039f),At(-.162f,.014f,.044f),.01f,Tar,Tar);
                Log(At(-.165f,.018f,.044f),At(-.165f,.018f,.046f),.003f,belly,belly);
                for(int i=2;i<=5;i++)
                {
                    var p=Rim(i,side*2);
                    Log(p-Vector3.up*.005f,p+Vector3.up*.002f,.005f,back,back);
                }
            }
            Fin(Rim(3,0),new Vector3(.012f,.106f,0),Rim(4,0));
            Fin(Rim(4,6),new Vector3(.094f,-.067f,0),Rim(5,6));
            return Join("Trout");
        }

    }

    public sealed partial class ValleyWorld
    {
#if VALLEY_PROOF
        internal void VerifySmile(Worker worker,bool expected)
        {
            var actor=walkers[town.Workers.IndexOf(worker)];
            float value=actor.Smile;
            Refresh(0);
            if((value>0)!=expected || actor.Smile!=value)
                throw new System.Exception($"Unexpected paused expression {value} → {actor.Smile}");
            Refresh(0,true);
            if(actor.Smile!=(expected ? 1 : 0))
                throw new System.Exception("Unexpected reduced expression");
            Refresh(0);
        }

        internal Vector3 WorkerPalm(Worker worker,int side)
        {
            var actor=walkers[town.Workers.IndexOf(worker)];
            return actor.Body.transform.TransformPoint(actor.Model.Palm(side));
        }

        internal bool FittingBoard(Worker worker) => FrameJob(walkers[town.Workers.IndexOf(worker)])!=null;

        internal bool CheckBenchContact(Worker worker,ref bool sawFlecks)
        {
            var actor=walkers[town.Workers.IndexOf(worker)];
            var job=FrameJob(actor);
            if(job!=null)
            {
                if(actor.Trestle && actor.Trestle.enabled || actor.Hammer.enabled) throw new System.Exception("Tools during fitting");
                if(job.Site.Kind==Kind.Woodcutter && job.Site.Progress>=.61f && job.Pieces[0].localPosition.x> -1.1f)
                    throw new System.Exception("Upright blocks the lodge opening");
                return false;
            }
            var bench=actor.Trestle.transform;
            var tool=actor.Hammer.transform;
            var hand=WorkerPalm(worker,1);
            var brace=bench.InverseTransformPoint(WorkerPalm(worker,0));
            if(Vector3.Distance(hand,tool.position)>.002f || brace.x>-.08f || brace.x<-.27f ||
                Abs(brace.y-.45f)>.02f || Abs(brace.z-.39f)>.07f)
                throw new System.Exception("Lost tool grip or bracing hand "+brace);
            if(actor.ToolFilter.sharedMesh==frameSaw)
            {
                sawFlecks|=actor.Dust && actor.Dust.enabled;
                var cut=tool.InverseTransformPoint(bench.TransformPoint(new Vector3(.235f,.418f,.39f)));
                var near=tool.InverseTransformPoint(bench.TransformPoint(new Vector3(.235f,.418f,.31f)));
                if(Abs(cut.x)>.005f || Abs(cut.y+.092f)>.005f || cut.z>.46f || near.z<.10f)
                    throw new System.Exception("Moving saw leaves the cut or grip hits wood "+near);
                return false;
            }
            var face=tool.TransformPoint(new Vector3(0,.172f,.063f));
            var peg=bench.TransformPoint(new Vector3(.138f,.438f,.442f));
            return Vector3.Distance(face,peg)<.001f;
        }

        internal Vector3 StandingHead(Worker worker) =>
            walkers[town.Workers.IndexOf(worker)].Body.transform.Find("Joint 4").localPosition;

        internal float StrideWeight(Worker worker) => walkers[town.Workers.IndexOf(worker)].Weight;
        internal float RunWeight(Worker worker) => walkers[town.Workers.IndexOf(worker)].Run;

        internal bool VerifyStrike(Worker worker)
        {
            var actor=walkers[town.Workers.IndexOf(worker)];
            if(FrameJob(actor)!=null) return false;
            if(!actor.Trestle || !actor.Trestle.enabled || !actor.Hammer.enabled)
                throw new System.Exception("Missing workpiece");
            var tool=actor.Hammer.transform;
            var grip=tool.position;
            var face=tool.TransformPoint(new Vector3(0,.172f,.063f));
            var peg=actor.Trestle.transform.TransformPoint(new Vector3(.138f,.438f,.442f));
            Refresh(0);
            if(Vector3.Distance(grip,tool.position)>.0001f) throw new System.Exception("Paused swing moved");
            Refresh(0,true);
            if(actor.Dust && actor.Dust.enabled) throw new System.Exception("Sawdust in reduced motion");
            if(town.Sites[worker.SiteIndex].Stage==2)
            {
                var cut=tool.InverseTransformPoint(actor.Trestle.transform.TransformPoint(new Vector3(.235f,.418f,.39f)));
                if(actor.ToolFilter.sharedMesh!=frameSaw || Abs(cut.x)>.005f || Abs(cut.y+.092f)>.005f ||
                    cut.z<.09f || cut.z>.48f) throw new System.Exception("Saw misses board");
                Refresh(0);
                if(Vector3.Distance(grip,tool.position)>.0001f) throw new System.Exception("Saw phase changed");
                return true;
            }
            if(Vector3.Distance(peg,tool.TransformPoint(new Vector3(0,.172f,.063f)))>.001f)
                throw new System.Exception("Resting hammer misses the peg");
            Refresh(0);
            if(Vector3.Distance(face,tool.TransformPoint(new Vector3(0,.172f,.063f)))>.001f)
                throw new System.Exception("Changed swing phase");
            return true;
        }
#endif
        sealed class Walker
        {
            public Worker Resident;
            public TimberReach Reach;
            public Fall Cut;
            public bool Cutting;
            public (object yard,TradeSound tool,int stroke) Bench;
            public Transform Root;
            public Renderer Body;
            public MeshRenderer Bundle,Solid,Hammer,Wheels,Trestle,Plane,Dust,Apron;
            public float WheelAngle;
            public FoodTrip Food;
            public MeshRenderer Dish;
            public int HarvestTimer,AxeLeft;
            public (Site site,int bed,int left,bool carrying) RootWork;
            public (Site site,Work job,Vector2Int tile,bool tree) Outdoor;
            public bool ShowingGrain;
            public MeshFilter Filter,ToolFilter;
            public Vector2 Previous, Velocity;
            public bool Positioned;
            public int PersonalFish;
            public float Smile,CatchJoy;
            public ResidentRig Model;
            public MeshFilter Bag;
            public Vector3 Heading=Vector3.back;
            public float Cycle, Weight, Run, Setup, Rest;
        }
        readonly List<Walker> walkers=new List<Walker>();
        Mesh charge,coal,bars,flatPack,basket,willow,carrots,potatoes,turnips,freightCrate;
        Mesh RootBasket(Crop crop) => crop==Crop.Carrot ? carrots : crop==Crop.Potato ? potatoes :
            turnips ? turnips : turnips=Keep(new BuildingModel().Basket(Crop.Turnip));
        Mesh FurnaceCharge => charge ? charge : charge=Keep(new BuildingModel().ForgeBundle(MetalLoad.Charge));
        Mesh CarriedMesh(Worker w) => w.Produce.FieldRoot() ? RootBasket(w.Produce) :
            w.Basket ? willow : w.WoodBasket!=WoodLoad.None || w.Produce!=Crop.None ? basket :
            w.Task==Work.Back && (w.Freight.Tool!=Gear.None || w.Freight.IsOre || w.Freight.IsBar) ? (freightCrate??=Keep(new BuildingModel().FreightCrate())) :
            w.Task==Work.DeliverFurniture || (w.Task==Work.Back && w.SalvagedSet) ? (flatPack??=Keep(new BuildingModel().TableBundle())) : w.Metal switch {
            MetalLoad.Charge or MetalLoad.Ore => FurnaceCharge,
            MetalLoad.Charcoal or MetalLoad.Fuel => (coal??=Keep(new BuildingModel().ForgeBundle(MetalLoad.Charcoal))),
            MetalLoad.Iron => (bars??=Keep(new BuildingModel().ForgeBundle(MetalLoad.Iron))),
            _ => w.CartLog ? (cart??=Keep(new BuildingModel().Handcart(true))) : SolidLoad(w.Cargo)
        };

        readonly Mesh[] bags=new Mesh[3], rods=new Mesh[3], axes=new Mesh[3];
        Mesh Axe(int tier) => axes[tier] ??= Keep(new BuildingModel().WorkTool(false,tier));
        Mesh Rod(int tier) => rods[tier] ??= Keep(new BuildingModel().FishingRod(tier));
        MeshFilter roomBag,caveBag;

        void OutfitTraveller(ResidentRig rig,Transform body,ref MeshFilter bag)
        {
            if(rig==null || !rig.IsTraveller)
            {
                if(bag && bag.gameObject.activeSelf) bag.gameObject.SetActive(false);
                return;
            }
            rig.Dress(town.CoatTier);
            int tier=town.PackTier;
            if(!bags[tier]) bags[tier]=Keep(new BuildingModel().TrailBag(tier));
            if(!bag) bag=Draw("Trail bag",bags[tier],figureWood,body).GetComponent<MeshFilter>();
            if(!bag.gameObject.activeSelf) bag.gameObject.SetActive(true);
            if(bag.sharedMesh!=bags[tier]) bag.sharedMesh=bags[tier];
            bag.transform.SetLocalPositionAndRotation(
                rig.PackPose.GetColumn(3),rig.PackPose.rotation);
            bag.transform.localScale=Vector3.one*rig.Stature;
        }

        // The plane runs along local -X on the trestle. Turn that axis into
        // the worker's forward direction and centre the cutting lane.
        static readonly Quaternion PlaneFacing=Quaternion.Euler(0,90,0);
        static readonly Vector3 PlaneOrigin=new Vector3(-.355f,0,.36f);
        Mesh trestle,benchPlane,sawdust,quarryStone,copperLoad,axe,pickaxe,flintPick,hoe,sickle,sheaf,flourSack,loaf,rod,trout,hammer,frameSaw,cart,wheels;
        Mesh SolidLoad(Good cargo) => cargo==Good.Log ? log : cargo==Good.Plank ? plank :
            cargo==Good.Copper ? copperLoad : cargo==Good.Stone ? quarryStone : cargo==Good.Grain ? sheaf : cargo==Good.Flour ? flourSack :
            cargo==Good.Bread ? loaf : null;

        Worker gardener;
        Vector2 workOrigin,workSpot;
        float workTime;
        internal float HarvestReach { get; private set; }

        // Called only on a completed field action. Capture the arrival position:
        // the last interpolated step may still be visible on this frame.
        public void CelebrateHarvest()
        {
            if(town.Controlled<0) return;
            gardener=town.Workers[town.Controlled];
            workOrigin=new Vector2(gardener.X,gardener.Z);
            workSpot=new Vector2(Town.FineCentre(town.TargetGX),Town.FineCentre(town.TargetGZ));
            workTime=HarvestReach=0;
        }

        void FieldGesture(float delta,bool reduced)
        {
            if(gardener==null) return;
            workTime+=delta;
            if(reduced || town.Controlled<0 || town.Workers[town.Controlled]!=gardener ||
                town.HasTarget || workOrigin!=new Vector2(gardener.X,gardener.Z) || workTime>=.56f)
            {
                gardener=null;
                HarvestReach=0;
                return;
            }
            HarvestReach=SmoothStep(0,1,workTime/.22f)*SmoothStep(1,0,(workTime-.22f)/.34f);
        }

        Material figureWood,figureKnit;
        void Figures()
        {
            basket=Keep(new BuildingModel().Basket());
            willow=Keep(new BuildingModel().WillowBasket());
            carrots=Keep(new BuildingModel().Basket(Crop.Carrot));
            potatoes=Keep(new BuildingModel().Basket(Crop.Potato));
            log=Keep(Timber(true));
            plank=Keep(Timber(false));
            hammer=Keep(new BuildingModel().BuilderHammer());
            frameSaw=Keep(new BuildingModel().FrameSaw());
            axe=axes[0]=Keep(new BuildingModel().WorkTool(false));
            hoe=Keep(new BuildingModel().FieldTool(false));
            sickle=Keep(new BuildingModel().FieldTool(true));
            flintPick=Keep(new BuildingModel().FlintPick());
            pickaxe=Keep(new BuildingModel().WorkTool(true));
            quarryStone=Keep(new BuildingModel().QuarryStone());
            copperLoad=Keep(new BuildingModel().CopperLoad());
            rod=rods[0]=Keep(new BuildingModel().FishingRod());
            trout=Keep(new BuildingModel().Trout());
            sheaf=Keep(GrainModel.Sheaf());
            flourSack=Keep(GrainModel.Sack());
            loaf=Keep(GrainModel.Loaf());
            figureWood=Keep(new Material(Resources.Load<Shader>("Timber")));
            figureKnit=Keep(ResidentRig.Cloth());
            AddFigures();
        }

        ResidentRig DrawWalker(int face,string name,Transform root,out Renderer body)
        {
            if(face==Worker.HeroFace)
            {
                var traveller=new ResidentRig(face,name);
                body=Draw("Walk",Keep(traveller.Skin),figureKnit,root);
                return traveller;
            }
            var skin=new GameObject("Walk").AddComponent<SkinnedMeshRenderer>();
            skin.transform.SetParent(root,false);
            skin.sharedMaterial=figureKnit;
            var model=new ResidentRig(face,name,skin);
            Keep(model.Skin);
            body=skin;
            return model;
        }

        public void AddFigures()
        {
            for(int j=walkers.Count-1;j>=0;j--)
                if(!town.Workers.Contains(walkers[j].Resident))
                {
                    Destroy(walkers[j].Root.gameObject);
                    walkers.RemoveAt(j);
                }
            var wood=figureWood;
            for(int i=0;i<town.Workers.Count;i++)
            {
                var w=town.Workers[i];
                if(i<walkers.Count && walkers[i].Resident==w) continue;
                var root=Root(w.Name,w.X,w.Z);
                var model=DrawWalker(w.Face,w.Name,root,out var body);
                Shadow(root,.23f);
                var solid=Draw("Timber",log,wood,root);
                solid.enabled=false;
                var tool=Draw("Work tool",hammer,wood,root);
                walkers.Insert(i,new Walker {
                    Resident=w, PersonalFish=town.PersonalFish, Root=root, Previous=new Vector2(w.FootX,w.FootZ), Heading=Quaternion.Euler(0,20+10*(w.Face%5),0)*Vector3.back,
                    Hammer=tool,ToolFilter=tool.GetComponent<MeshFilter>(),
                    Solid=solid, Filter=solid.GetComponent<MeshFilter>(),
                    Model=model, Body=body,
                    Bundle=Draw("Bundle",quad,paint,root)
                });
                model.Pose(0,0,Good.None,0);
            }
        }

        public Vector2 WorkerPoint(int index) =>
            View.WorldToScreenPoint(walkers[index].Root.position+View.transform.up*.43f);

        public Vector2? CargoPoint(int index)
        {
            var actor=walkers[index];
            if(actor.Resident.Cargo==Good.None || !actor.Solid.enabled || !actor.Solid.gameObject.activeInHierarchy)
                return null;
            return (Vector2)View.WorldToScreenPoint(actor.Solid.bounds.center);
        }

        public float WorkerDistance(int index,Vector2 point)
        {
            float body=Vector2.Distance(WorkerPoint(index),point);
            return CargoPoint(index) is Vector2 cargo ? Min(body,Vector2.Distance(cargo,point)) : body;
        }

        public Vector2 Feet(Worker w)
        {
            foreach(var actor in walkers)
                if(actor.Resident==w && actor.Positioned)
                {
                    if(actor.Food==null || actor.Food.Dock==0) return actor.Previous;
                    var foot=actor.Root.position;
                    return new Vector2(foot.x,-foot.z);
                }
            return StepPoint(w);
        }

        bool drivingRuna, brakingRuna, runRequested;
        Vector2 previousStep;
        AudioClip turfStep;
#if VALLEY_PROOF
        internal int BootContacts { get; private set; }
#endif

        void BootContact(Walker actor,float speed)
        {
            float gain=WorkGain(actor);
            if(gain<=0) return;
            if(!turfStep)
            {
                // Short damped heel and a soft brush of grass.
                const int rate=22050;
                var samples=new float[rate/9];
                var random=new System.Random(807);
                float soft=0;
                for(int i=0;i<samples.Length;i++)
                {
                    float t=(float)i/rate;
                    float noise=(float)random.NextDouble()*2-1;
                    soft=Lerp(soft,noise,.12f);
                    samples[i]=Min(1,t*400)*Exp(-52*t)*(.32f*Sin(2*PI*105*t)+soft+.12f*noise);
                }
                turfStep=Keep(AudioClip.Create("Runa on grass",samples.Length,1,rate,false));
                turfStep.SetData(samples,0);
            }
#if VALLEY_PROOF
            BootContacts++;
#endif
            workSounds.PlayOneShot(turfStep,gain*Lerp(.16f,.32f,speed/3.67f));
        }

        internal bool TrackSteering(Vector2 drive)
        {
            bool driving=drive!=Vector2.zero;
            runRequested=drive.sqrMagnitude>(Town.WalkInput+.001f)*(Town.WalkInput+.001f);
            if(!town.GuidingHero || !town.RunningPace(town.Workers[town.Controlled]))
            {
                drivingRuna=brakingRuna=false;
                return false;
            }
            // Keep the last authoritative foot position until a neutral tick
            // has replaced the old interpolation pair. Leave tap routes alone.
            var w=town.Workers[town.Controlled];
            brakingRuna=!driving && !town.HasTarget && w.Steps==0 &&
                (drivingRuna || brakingRuna && (w.PreviousFootX!=w.FootX || w.PreviousFootZ!=w.FootZ));
            drivingRuna=driving;
            return drivingRuna || brakingRuna;
        }

        Vector2 StepPoint(Worker w)
        {
            var current=new Vector2(w.FootX,w.FootZ);
            if (!w.HasPreviousFoot || (brakingRuna && w.Adventurer))
                return current;
            return Vector2.Lerp(new Vector2(w.PreviousFootX,w.PreviousFootZ),current,(float)town.Fraction);
        }

        // Follow the moving target with a short critically damped response.
        // Keep the command and work clocks independent of frame rate.
        internal static Vector2 EaseStride(Vector2 from,Vector2 target,ref Vector2 velocity,float dt)
        {
            if(dt<=0) return from;
            if(dt>.25f || (target-from).sqrMagnitude>4)
            {
                velocity=Vector2.zero;
                return target;
            }
            return Vector2.SmoothDamp(from,target,ref velocity,.105f,Mathf.Infinity,dt);
        }

        static readonly Vector3 CuttingDirection=new Vector3(1,0,-1).normalized;

        static float AxeStroke(int left,int ticks,float fraction)
        {
            // Recover from the previous bite, gather above the shoulder and
            // drive into the trunk just before the cut timer expires.
            float phase=Repeat((fraction-left)/ticks,1);
            if(phase<.55f) return SmoothStep(1,0,phase/.55f);
            float drop=InverseLerp(.6f,.93f,phase);
            return drop*drop;
        }

        static float HammerStroke(float ticks,bool reduced,out int stroke)
        {
            // A driving blow, a second shorter swing and a light setting tap.
            // A shared recoil joins cycles without a jump at the boundary.
            // Settle with the head just clear of the peg before the next set.
            float beat=Repeat(ticks,62);
            float start=beat<22 ? 0 : beat<40 ? 22 : 40;
            float duration=start==0 ? 22 : start==22 ? 18 : 14;
            float high=start==0 ? 0 : start==22 ? .16f : .45f;
            float phase=(beat-start)/duration;
            stroke=3*FloorToInt(ticks/62)+(start==0 ? 0 : start==22 ? 1 : 2)+(phase>=.73f ? 1 : 0);
            if(reduced) return 1;
            if(beat>=54) return .84f;
            const float rebound=.84f;
            if(phase<.51f) return SmoothStep(rebound,high,phase/.51f);
            if(phase<.73f)
            {
                float drop=InverseLerp(.54f,.73f,phase);
                return Lerp(high,1,drop*drop);
            }
            return SmoothStep(1,rebound,InverseLerp(.86f,1,phase));
        }

        internal static Quaternion TurnBody(Quaternion from,Vector3 heading,float dt) =>
            Quaternion.RotateTowards(from,Quaternion.LookRotation(heading),dt*600);

        // In VillageMotion the planted ankle sweeps 0.208 tile backwards
        // between samples 4 and 12 of 32. Match that speed at each stature.
        // Bound catch-up in valley time so fast-forward scales the cadence.
        internal static float VillagerCycle(float distance,float seconds,float stature) =>
            Min(distance/(.83f*stature),seconds*2.7f);

        const float WalkingStride=1.65f;
        internal static float WalkCycle(float distance,float seconds,bool stroll,bool running=false) =>
            Min(distance/1.5f,seconds*(running ? 1.87f : stroll ? .8f : .95f));

        partial void CountResidentPose();

        Transform swimmingFish,castWake;
        void ShowFishing(bool reduced)
        {
            bool visible=town.Reeling && layout==null;
            if(swimmingFish)
            {
                swimmingFish.gameObject.SetActive(visible);
                castWake.gameObject.SetActive(visible);
            }
            if(!visible) return;
            if(!swimmingFish)
            {
                swimmingFish=Draw("Rising fish",trout,solidSurface).transform;
                castWake=Draw("Cast",Keep(new BuildingModel().FishingWake()),solidSurface).transform;
            }
            var w=town.Workers[town.Controlled];
            bool ocean=town.SeaDistance(w.PickupX,w.PickupZ)==1;
            var cast=town.CastDirection(w.PickupX,w.PickupZ);
            var outward=new Vector3(cast.x,0,-cast.z);
            var across=Vector3.Cross(outward,Vector3.up);
            float seconds=reduced ? 0 : (town.LineTicks+town.ReelTicks)/20f;
            float phase=seconds*(town.RunningFish ? 5 : 2.4f);
            float distance=town.FightingFish ? .9f+town.LineOut*.012f : 1.14f;
            if(!ocean && !town.Water(w.PickupX+2*cast.x,w.PickupZ+2*cast.z)) distance=Min(distance,1);
            var water=Ground(w.X,w.Z)+outward*distance+across*(Sin(phase)*.31f);
            water.y=Height(water.x,-water.z)+.018f;
            if(!ocean) water.y-=RiverDepth(water.x,-water.z);
            swimmingFish.position=water;
            swimmingFish.rotation=Quaternion.LookRotation(outward)*Quaternion.Euler(0,Cos(phase)<0 ? 0 : 180,0);
            castWake.position=water;
            castWake.localScale=Vector3.one*(.19f+.24f*Repeat(seconds,1));
        }

        // Use the same stable order as the gate lanes. A builder on the road
        // does not displace a solo worker already fitting a board.
        int CrewStation(Worker worker)
        {
            if(town.Sites[worker.SiteIndex].CrewLimit<2) return -1;
            int slot=0;
            bool found=false;
            foreach(var other in town.Workers)
            {
                if(other==worker) found=true;
                else if(other.SiteIndex==worker.SiteIndex && other.BuildTicks>0)
                {
                    if(found) return slot;
                    slot++;
                }
            }
            return slot==0 ? -1 : slot;
        }

        void Animate(float delta,bool reduced)
        {
            ShowFishing(reduced);
            FieldGesture(delta,reduced);
            if(walkers.Count!=town.Workers.Count) AddFigures();
            // Project the feet once per walker. Pad both edges for height, stride and tools.
            const float poseMargin=2f;
            var cameraFrame=View.worldToCameraMatrix;
            float halfHeight=Size, halfWidth=halfHeight*View.aspect;
            var focus=Vector4.zero;
            for (int i=0;i<walkers.Count;i++)
            {
                var w=town.Workers[i];
                var actor=walkers[i];
                if(actor.Model.IsTraveller)
                {
                    actor.CatchJoy=town.PersonalFish>actor.PersonalFish ? 2 : Max(0,actor.CatchJoy-delta);
                    actor.PersonalFish=town.PersonalFish;
                    bool happy=actor.CatchJoy>0 || w.Catch || town.Dances(w) || town.Gathering && town.AtSquare;
                    float expression=happy ? 1 : 0;
                    actor.Smile=reduced ? expression : MoveTowards(actor.Smile,expression,delta*3.5f);
                }
                bool tending=OutdoorWork(actor,w);
                var benchWork=w.Task==Work.Joinery && services.TryGetValue(houses[w.SiteIndex],out var service) &&
                    service.Person==w ? service : null;
                var joiner=benchWork?.Approach==1 ? benchWork.Plane : null;
                bool visible=w.Task!=Work.Sleeping;
                if(actor.Root.gameObject.activeSelf!=visible) actor.Root.gameObject.SetActive(visible);
                if(!visible) { actor.Bench=default; actor.Reach=default; actor.Cut=null; actor.Cutting=false; actor.Positioned=false; actor.Velocity=Vector2.zero; continue; }
                var step=StepPoint(w);
                var pos=step;
                var clearing=w.Task==Work.Out && w.SiteIndex>0 && town.Sites[w.SiteIndex].Clearing &&
                    w.X==town.Sites[w.SiteIndex].GateX && w.Z==town.Sites[w.SiteIndex].GateZ ? town.Sites[w.SiteIndex] : null;
                if(clearing!=null)
                {
                    var plant=clearing.Brush[0];
                    pos=Vector2.Lerp(pos,new Vector2(plant.X,plant.Z),SmoothStep(0,1,clearing.ClearingTicks/10f));
                }
                bool felling=clearing!=null || w.Task==Work.Chop && w.X==w.PickupX && w.Z==w.PickupZ;
                actor.Cutting=felling && clearing==null;
                if(actor.Cutting)
                {
                    // The axe edge first reaches the bark with one tick left.
                    int period=w.WorkTicks(Gear.Axe,Town.StrikeTicks);
                    if(actor.AxeLeft>w.Timer && actor.AxeLeft-w.Timer<=period &&
                        (actor.AxeLeft+period-2)/period!=(w.Timer+period-2)/period)
                        TradeContact(TradeSound.Axe,new Vector2(w.PickupX,w.PickupZ),town.Sites[w.SiteIndex]);
                }
                actor.AxeLeft=actor.Cutting ? w.Timer : 0;
                bool chopping=felling || (town.Controlled==i && w.Task==Work.Manual && town.ChopTicks>0);
                var workplace=w.Task is Work.Fire or Work.Processing ? town.Sites[w.SiteIndex] : null;
                bool firing=w.Task==Work.Fire && town.FurnaceOperator(workplace)==w;
                bool smith=firing && workplace.Kind==Kind.Blacksmith;
                bool quarry=w.Task==Work.Processing && workplace.Complete && workplace.Kind==Kind.Quarry;
                bool building=w.Task==Work.Processing && !workplace.Complete;
                int station=building ? CrewStation(w) : -1;
                if(station>=0)
                {
                    // Even footprints extend one extra tile to the left of the anchor.
                    int width=Town.Dimensions(workplace.Kind).Width;
                    float centreX=width%2==0 ? -.5f : 0;
                    float flank=station==1 ? -1 : station==2 ? 1 : 0;
                    // The wider warehouse leaves space beside its walls for a trestle.
                    bool warehouse=workplace.Kind==Kind.Warehouse;
                    float across=width*.5f-.07f;
                    float depth=station==0 ? -1.36f : warehouse ? -.72f : -.93f;
                    var stand=new Vector3(centreX+flank*across,0,depth);
                    stand=FacingRotation(workplace.Facing)*stand;
                    pos=new Vector2(workplace.X+stand.x,workplace.Z-stand.z);
                }
                var breadBench=w.Task==Work.Processing && w.Product is Good.Flour or Good.Bread ?
                    Workbench(workplace) : null;
                if(breadBench!=null && breadBench.Work.Person!=w) breadBench=null;
                if(breadBench!=null)
                {
                    var stand=breadBench.Board.position-breadBench.Board.forward*(breadBench.Work.Milling ? .405f : .275f);
                    if(breadBench.Work.Step==BatchStep.Baking) stand-=breadBench.Board.right*.54f;
                    pos=new Vector2(stand.x,-stand.z);
                }
                bool feeding=w.Task==Work.Processing && workplace.Complete && !workplace.Suspended &&
                    workplace.Kind==Kind.Sawmill && w.Product==Good.Plank;
                if(feeding)
                {
                    var stand=FacingRotation(workplace.Facing)*new Vector3(BuildingModel.FeedPivot.x,0,-.806f);
                    pos=new Vector2(workplace.X+stand.x,workplace.Z-stand.z);
                }
                QuarryLift winch=null;
                if(quarry)
                {
                    foreach(var machine in lifts)
                        if(machine.operatorAtDrum==w) { winch=machine; break; }
                    if(winch!=null)
                    {
                        var stand=Vector3.Lerp(new Vector3(.94f,0,-.157f),new Vector3(.484f,0,-.91f),winch.step);
                        stand=FacingRotation(workplace.Facing)*stand;
                        pos=new Vector2(workplace.X+stand.x,workplace.Z-stand.z);
                    }
                }
                ForgeRig forge=null;
                if(smith)
                {
                    forge=forges[houses[w.SiteIndex]];
                    float approach=SmoothStep(0,1,1+forge.Time/.44f);
                    var path=Vector3.Lerp(Vector3.back,SmithStand,approach);
                    var stand=houses[w.SiteIndex].TransformPoint(path);
                    pos=new Vector2(stand.x,-stand.z);
                    smith=forge.Time>=0;
                    if(!actor.Apron)
                    {
                        actor.Apron=FitApron(actor.Body.transform,actor.Model.ApronFit);
                    }
                }
                if(actor.Apron) actor.Apron.gameObject.SetActive(smith);
                if(smith) PoseApron(actor.Apron.transform,forge);
                bool breakingStone=chopping && !felling && town.Tool==PlotKind.Break;
                if(benchWork!=null)
                {
                    var stand=benchWork.Plane.parent.TransformPoint(new Vector3(0,.2465f,BuildingModel.JoineryDepth-.32f));
                    pos=Vector2.Lerp(pos,new Vector2(stand.x,-stand.z),benchWork.Approach);
                }
                bool besideTree=false;
                if (chopping)
                {
                    // Stand beside the tree or rock, facing it.
                    if(actor.Cutting) pos=new Vector2(w.PickupX,w.PickupZ);
                    pos-=new Vector2(.39f,.39f);
                }
                else if(tending)
                {
                    // Only step clear of the crown when there is open ground beside it.
                    if(actor.Outdoor.tree)
                    {
                        var edge=actor.Outdoor.tile+Vector2Int.left;
                        besideTree=!firTiles.ContainsKey(edge) && !gardenTiles.Contains(edge) && !bushes.ContainsKey(edge) &&
                            town.GardenGround(edge.x,edge.y) && !town.BoulderAt(edge.x,edge.y);
                    }
                    pos=besideTree ? new Vector2(w.X-.84f,w.Z) : new Vector2(w.X-.36f,w.Z-.36f);
                }
                else if (town.Controlled==i && w.Task==Work.Manual)
                {
                    // Work from the far corner of an occupied tile. Leave the
                    // small plants visible while the villager tends the bed.
                    var tile=new Vector2Int(RoundToInt(pos.x),RoundToInt(pos.y));
                    float reach=1-SmoothStep(0,1,Vector2.Distance(pos,tile)*2);
                    if(firTiles.ContainsKey(tile)) pos-=new Vector2(.45f,.45f)*reach;
                    else if(gardenTiles.Contains(tile)) pos+=new Vector2(.51f,-.51f)*reach;
                }
                if(w.Task==Work.Visit && w.SiteIndex==-1 && w.Timer>0)
                {
                    pos=new Vector2(town.InnX+.39f,town.InnZ+1.39f);
                    actor.Heading=new Vector3(1.09f,0,.46f).normalized;
                }
                bool dance=town.Dances(w) && !reduced;
                float beat=town.DayTick*.16f;
                if(dance)
                {
                    float side=w.OffsetX<-.2f ? -1 : 1;
                    pos=new Vector2(town.SquareX+.39f*side*Cos(beat*.46f),
                        town.SquareZ+.25f+.32f*side*Sin(beat*.46f));
                }
                bool direct=w.Adventurer && (drivingRuna || brakingRuna);
                var target=pos;
                if(smith || benchWork!=null || !w.HasPreviousFoot || direct) actor.Velocity=Vector2.zero;
                else if(actor.Positioned) pos=EaseStride(actor.Previous,pos,ref actor.Velocity,delta);
                ApproachTimber(actor,target,ref pos,delta,reduced);
                var transfer=actor.Reach;
                bool handling=transfer.Bend>0;
                if(handling || transfer.Rejoining) building=feeding=false;
                var job=building && workplace.Stage==2 ? FrameJob(actor) : null;
                float reachBoard=0,tiltBoard=0;
                if(job!=null)
                {
                    FitBoard(job,target,ref pos,out reachBoard,out tiltBoard);
                    actor.Velocity=Vector2.zero;
                    building=false;
                }
                bool returning=w.Task==Work.Out && w.Cargo==Good.Log && w.CarriesSeed;
                // Trees and plants shift the rendered body sideways for clearance.
                // Measure the step before that adjustment so it cannot drive the legs.
                var stride=pos-actor.Previous;
                if(w.Adventurer)
                {
                    if(direct) stride=drivingRuna ? step-previousStep : Vector2.zero;
                    previousStep=step;
                }
                float gaitTime=direct ? delta/SimulationClock.ClockRate : delta;
                float pace=gaitTime>0 ? stride.magnitude/gaitTime : 0;
                var partner=town.GreetingPartner(w);
                bool resting=!w.Adventurer && w.Steps==0 && !dance && w.Cargo==Good.None &&
                    (w.Task is Work.Idle or Work.Standby || w.Task is Work.Visit or Work.Square or Work.Recreation or Work.Bonfire && w.Timer>0);
                actor.Rest=reduced ? 0 : MoveTowards(actor.Rest,resting ? 1 : 0,delta*3);
                // Settled neighbours still ease a few centimetres into their standing
                // spots. Only drive a step above a quarter tile per second there.
                float settling=partner==null ? 0 : .25f*delta;
                if (actor.Positioned && stride.sqrMagnitude>Max(.0000001f,settling*settling))
                {
                    // Start facing into the new step while weight is still transferring.
                    var intent=new Vector3(w.FootX-w.PreviousFootX,0,w.PreviousFootZ-w.FootZ);
                    if(transfer.Rejoining || returning) actor.Heading=new Vector3(stride.x,0,-stride.y).normalized;
                    else if(w.HasPreviousFoot && intent.sqrMagnitude>.0001f) actor.Heading=intent.normalized;
                    bool stroll=w.Task==Work.Visit || w.Task==Work.StrollHome;
                    float advance=direct
                        ? Min(stride.magnitude/Lerp(WalkingStride,2.1f,InverseLerp(2,3.6f,pace)),gaitTime*2)
                        : w.Adventurer || reduced || dance
                        ? WalkCycle(stride.magnitude,delta,stroll,returning || town.RunningPace(w))
                        : VillagerCycle(stride.magnitude,delta,actor.Model.Stature);
                    if(direct && drivingRuna && advance>0 && FloorToInt(2*actor.Cycle)!=FloorToInt(2*(actor.Cycle+advance)))
                        BootContact(actor,pace);
                    actor.Cycle=Repeat(actor.Cycle+advance,1);
                    actor.Weight=MoveTowards(actor.Weight,1,gaitTime*5);
                }
                else
                {
                    // Finish the swing into a planted stance rather than
                    // freezing a raised boot as soon as the route ends.
                    actor.Weight=MoveTowards(actor.Weight,0,gaitTime*4.5f);
                    if(actor.Weight==0) actor.Cycle=0;
                    else actor.Cycle=Repeat(actor.Cycle+delta*actor.Weight*.8f,1);
                }
                float run=town.RunningPace(w) && (!direct || runRequested) && !reduced && delta>0 ?
                    InverseLerp(2.5f,3.8f,pace) : 0;
                actor.Run=MoveTowards(actor.Run,run,gaitTime*9);
                bool foodCart=town.UsesFoodCart(w);
                bool pushing=w.CartLog || foodCart;
                if(w.CartLog) actor.WheelAngle=Repeat(actor.WheelAngle+stride.magnitude*Rad2Deg/.18f,360);
                actor.Previous=pos;

                int row=RoundToInt(pos.y);
                float bridge=town.Bridges.Contains(row) ? BridgeModel.Height(pos.x-town.RiverX(row),town.DeckReach(row)) : 0;
                actor.Root.position=smith ? houses[w.SiteIndex].TransformPoint(SmithStand) : Ground(pos.x,pos.y)+Vector3.up*bridge;
                if(benchWork!=null)
                {
                    var floor=benchWork.Plane.parent.position.y+.2465f;
                    actor.Root.position+=Vector3.up*((floor-actor.Root.position.y)*SmoothStep(0,1,InverseLerp(.62f,1,benchWork.Approach)));
                }
                bool winding=false,receiving=false;
                Vector3 feed=default;
                if(winch!=null)
                {
                    var house=houses[w.SiteIndex];
                    var here=house.InverseTransformPoint(actor.Root.position);
                    // Step up onto the timber apron before taking the crank.
                    actor.Root.position+=Vector3.up*(.174f*SmoothStep(0,1,InverseLerp(-.57f,-.35f,here.z)));
                    winding=winch.step==0 && Abs(here.x-.94f)<.055f && Abs(here.z+.157f)<.055f;
                    if(winding)
                    {
                        actor.Heading=house.forward;
                        var handle=winch.drum.TransformPoint(BuildingModel.CrankGrip);
                        feed=Quaternion.Inverse(house.rotation)*(handle-actor.Root.position);
                    }
                    else if(winch.reach>0)
                    {
                        // Approach the near edge of the load with both palms.
                        receiving=true;
                        actor.Heading=house.forward;
                        var loadPoint=winch.skip.transform.localPosition+new Vector3(0,.325f,-.082f);
                        feed=Vector3.Lerp(new Vector3(0,.49f,.11f),loadPoint-here,winch.reach);
                    }
                }

                if(town.Controlled==i)
                {
                    focus=actor.Root.position+Vector3.up*.62f;
                    focus.w=1;
                }

                float weight=chopping || winding || receiving ? 0 : SmoothStep(0,1,actor.Weight)*(reduced ? .55f : 1);
                bool casting=w.Task==Work.Fishing && w.X==w.PickupX && w.Z==w.PickupZ;
                bool fitting=w.Task==Work.Bridge && w.Timer<Town.BridgeTicks;
                if(casting || fitting)
                {
                    var face=town.CastDirection(w.PickupX,w.PickupZ);
                    actor.Heading=new Vector3(face.x,0,-face.z);
                }
                if((partner!=null || w.Task==Work.Visit && w.Timer>0 || w.Task==Work.Idle || w.Task is Work.Bonfire or Work.Recreation && w.Steps==0) &&
                    (partner ?? town.Companion(w)) is Worker neighbour && (neighbour.Task==Work.Idle || neighbour.Timer>0))
                {
                    var across=new Vector3(neighbour.FootX-w.FootX,0,w.FootZ-neighbour.FootZ);
                    if(across.sqrMagnitude>.001f) actor.Heading=across.normalized;
                }
                if(partner==null && w.Task==Work.Square && w.X==town.SquareX && w.Z==town.SquareZ) actor.Heading=w.OffsetX<-.2f ? Vector3.right : Vector3.left;
                bool picking=w.HammerPickup>0 && !reduced;
                float toolReach=picking ? Sin(PI*w.HammerPickup/Worker.PickupDuration) : 0;
                var load=joiner || picking || firing ? null : casting ? (w.Adventurer ? Rod(town.RodTier) : rod) : w.Catch ? trout : fitting ? null : CarriedMesh(w);
                bool reaping=Reaping(w);
                bool binding=reaping && w.Timer<=BindTicks;
                bool digging=Digging(w);
                RootContacts(actor,w,digging);
                bool lifting=digging && w.Timer<=RootLiftTicks;
                bool gathering=binding || lifting;
                actor.Solid.enabled=gathering || load!=null;
                actor.Bundle.enabled=!joiner && !firing && !picking && !fitting && load==null && w.Cargo!=Good.None;
                if(load) actor.Filter.sharedMesh=load;
                float strike=0, lift=0;
                bool atPlot=Town.FieldJob(w.Task) && w.Task!=Work.CarrySheaf && w.Steps==0 &&
                    town.Sites[w.SiteIndex].BedAt(w.Field)==(w.X,w.Z);
                if(reaping || digging)
                {
                    // Work along the furrow even after a checkpoint has lost
                    // the transient heading from the walk to the plot.
                    actor.Heading=Vector3.back;
                    if(reaping) HarvestSound(actor);
                }
                bool grain=binding || load==sheaf;
                if(actor.ShowingGrain!=grain)
                {
                    actor.ShowingGrain=grain;
                    actor.Solid.sharedMaterial=grain ? solidSurface : figureWood;
                }
                actor.HarvestTimer=reaping ? w.Timer : 0;
                bool fieldTool=atPlot && !gathering && (w.Task is Work.Till or Work.Harvest);
                if(fieldTool)
                {
                    lift=reduced ? .46f : 1;
                    if(!reduced)
                    {
                        float left=w.Timer-(float)town.Fraction;
                        strike=reaping && left<16 ? SmoothStep(0,1,InverseLerp(16,BindTicks,left)) :
                            Pow(Sin(PI*(w.Timer%16)/16),2);
                    }
                }
                else if(gathering)
                {
                    weight=0;
                    if(lifting) LiftRoots(actor,reduced,out feed,out toolReach);
                    else GatherStalks(actor,reduced,out feed,out toolReach);
                }
                else if(tending)
                {
                    actor.Heading=besideTree ? Vector3.right : CuttingDirection;
                    weight=0;
                    toolReach=reduced ? .65f : .16f+.79f*Pow(Sin(PI*(w.Timer-(float)town.Fraction)/20),2);
                    if(actor.Outdoor.tree) feed=new Vector3(0,.84f,.34f);
                }
                else if(atPlot) toolReach=reduced ? .45f : Pow(Sin(PI*(w.Timer%20)/20),2);
                if(chopping)
                {
                    actor.Heading=CuttingDirection;
                    lift=reduced ? .46f : 1;
                    if(breakingStone)
                    {
                        // Slow lift, accelerating cut, then a short recoil off the stone.
                        float phase=Repeat((town.ChopTicks+(float)town.Fraction)/Town.StrikeTicks,1);
                        float down=InverseLerp(.48f,.81f,phase);
                        float recoil=InverseLerp(.81f,1,phase);
                        strike=reduced ? .85f : .79f*(1-SmoothStep(0,1,phase/.46f))+
                            down*down-.21f*SmoothStep(0,1,recoil)-.085f*Sin(PI*recoil);
                        lift=reduced ? 1 : Clamp01((town.ChopTicks+(float)town.Fraction)/4);
                    }
                    else if(!reduced)
                    {
                        int ticks=w.WorkTicks(Gear.Axe,Town.StrikeTicks);
                        int left=clearing!=null ? clearing.ClearingTicks : felling ? w.Timer : town.ChopTicks;
                        strike=actor.Cutting ? AxeStroke(left,ticks,(float)town.Fraction) : Pow(Sin(PI*(left%ticks)/ticks),2);
                    }
                }
                if(firing)
                {
                    actor.Heading=FacingRotation(workplace.Facing)*Vector3.forward;
                    if(smith)
                    {
                        actor.Heading=FacingRotation(workplace.Facing)*Vector3.left;
                        weight=0;
                        strike=forge.Stroke*.24f;
                        feed=TongGrip(forge);
                        lift=forge.Manual ? forge.Foot : 0;
                    }
                }
                bool dismantling=w.Task==Work.Dismantle && w.X==w.PickupX && w.Z==w.PickupZ;
                bool planing=building && !w.HasHammer;
                float flecks=0;
                bool sawing=building && workplace.Stage==2 && w.HasHammer;
                var previousBench=actor.Bench;
                actor.Bench=default;
                if(building || dismantling)
                {
                    var shell=dismantling ? town.DismantlingGate(w.PickupX,w.PickupZ) : null;
                    // Turn the flank benches in towards the two front corners.
                    int side=dismantling ? shell.Facing : workplace.Facing;
                    float inward=workplace?.Kind==Kind.Warehouse ? 90 : 55;
                    float angle=station switch { 0=>0, 1=>inward, 2=>-inward, _=>-32 };
                    actor.Heading=Quaternion.Euler(0,90*side+angle,0)*Vector3.forward;
                    actor.Setup=reduced || station>=0 && !actor.Positioned ? 1 : MoveTowards(actor.Setup,1,delta*2.7f);
                    float ticks=w.Face*5-w.Timer+(float)town.Fraction;
                    float phase=Repeat(ticks/18f,1);
                    // Vary cadence without advancing a separate animation clock.
                    float tempo=.92f+.035f*(w.Face%6);
                    if(w.HasHammer || planing)
                    {
                        if(!actor.Trestle)
                        {
                            if(!trestle) trestle=Keep(new BuildingModel().Trestle());
                            actor.Trestle=Draw("Workpiece",trestle,figureWood,actor.Root);
                            actor.Trestle.transform.localScale=Vector3.one*actor.Model.Stature;
                        }
                        lift=SmoothStep(0,1,actor.Setup);
                        int contact;
                        TradeSound toolSound;
                        if(planing)
                        {
                            if(!actor.Plane)
                            {
                                if(!benchPlane) benchPlane=Keep(new BuildingModel().BenchPlane());
                                actor.Plane=Draw("Plane",benchPlane,figureWood,actor.Trestle.transform);
                            }
                            // Cut towards the front knob. Ease the sole off on the return.
                            toolSound=TradeSound.Plane;
                            contact=FloorToInt(ticks/32f-.16f);
                            float stroke=reduced ? 0 : Repeat(ticks/32f,1);
                            float back=InverseLerp(.56f,.94f,stroke);
                            strike=SmoothStep(0,1,stroke/.5f)-SmoothStep(0,1,back);
                            var sole=new Vector3(Lerp(.115f,-.115f,strike),.42f+.019f*Sin(PI*back),.355f);
                            actor.Plane.transform.localPosition=sole;
                            feed=PlaneOrigin+PlaneFacing*sole;
                        }
                        else if(sawing)
                        {
                            // Three cuts, then a short rest with the teeth in the kerf.
                            float set=Repeat(ticks*tempo,66);
                            toolSound=TradeSound.FrameSaw;
                            contact=3*FloorToInt(ticks*tempo/66)+Clamp(FloorToInt((set-4)/20)+1,0,3);
                            float stroke=set<60 ? Repeat(set/20,1) : 0;
                            strike=reduced ? .5f : SmoothStep(0,1,stroke/.54f)-SmoothStep(0,1,(stroke-.57f)/.43f);
                            if(!reduced && actor.Setup>=.99f) flecks=InverseLerp(.21f,.66f,stroke);
                        }
                        else
                        {
                            toolSound=TradeSound.Peg;
                            strike=HammerStroke(ticks*tempo,reduced,out contact)*lift;
                        }
                        // Count each working stroke once, including when a frame spans the contact.
                        // A new tool, job or freshly raised bench needs a sample before it can sound.
                        if(actor.Setup>=.99f)
                        {
                            object yard=dismantling ? (object)shell : workplace;
                            actor.Bench=(yard,toolSound,contact);
                            if(!reduced && previousBench.yard==yard && previousBench.tool==toolSound &&
                                contact==previousBench.stroke+1)
                                TradeContact(toolSound,pos,workplace);
                        }
                    }
                    else
                    {
                        float windup=SmoothStep(0,1,phase/.53f);
                        float drop=Clamp01((phase-.56f)/.17f);
                        float bounce=Clamp01((phase-.73f)/.18f);
                        strike=reduced ? 1 : 1-windup+drop*drop-.135f*Sin(PI*bounce);
                        toolReach=reduced ? .46f : .25f+strike*.55f;
                    }
                    weight*=1-actor.Setup;
                }
                else if(job!=null)
                {
                    actor.Heading=job.House.forward;
                    toolReach=reachBoard;
                    lift=tiltBoard;
                    var board=job.Pieces[job.Pieces.Count-1];
                    feed=Quaternion.Inverse(job.House.rotation)*(board.position-actor.Root.position);
                }
                else actor.Setup=0;
                bool hammering=(building || dismantling) && w.HasHammer;
                if(actor.Trestle) actor.Trestle.enabled=(hammering || planing) && actor.Setup>=.85f;
                if(actor.Plane) actor.Plane.enabled=planing && actor.Trestle.enabled;
                if(flecks>0 && flecks<1)
                {
                    if(!actor.Dust)
                    {
                        if(!sawdust) sawdust=Keep(new BuildingModel().Sawdust());
                        actor.Dust=Draw("Sawdust",sawdust,figureWood,actor.Trestle.transform);
                    }
                    var dust=actor.Dust.transform;
                    dust.localPosition=new Vector3(.235f+.14f*flecks,.42f+.18f*flecks-.33f*flecks*flecks,.39f+.1f*flecks);
                    dust.localScale=Vector3.one*Sin(PI*flecks);
                }
                if(actor.Dust) actor.Dust.enabled=flecks>0 && flecks<1;
                if(fitting && !reduced) strike=Pow(.5f+.5f*Cos(w.Timer*2*PI/14),3);
                if(town.BuildingStop && i==town.Player)
                {
                    var toward=new Vector3(town.BuildX-pos.x,0,pos.y-town.BuildZ);
                    if(toward.sqrMagnitude>.001f) actor.Heading=toward.normalized;
                    // Bend to place the stones and pegs. Both hands follow the work clock.
                    float reach=Sin(PI*town.StopProgress*(town.BuildingHome ? 6 : 3));
                    toolReach=reduced ? .45f : .17f+.82f*reach*reach;
                    weight=0;
                }
                if(w==gardener)
                {
                    var toward=new Vector3(workSpot.x-pos.x,0,pos.y-workSpot.y);
                    if(toward.sqrMagnitude>.001f) actor.Heading=toward.normalized;
                }
                if(dance)
                {
                    actor.Heading=new Vector3(town.SquareX-pos.x,0,pos.y-town.SquareZ-.25f).normalized;
                    actor.Root.position+=Vector3.up*(.06f*Abs(Sin(beat)));
                    actor.Cycle=Repeat(beat/(2*PI),1);
                    weight=.88f;
                    lift=.35f+.32f*Sin(beat);
                }
                if(feeding)
                {
                    var house=houses[w.SiteIndex];
                    actor.Heading=house.forward;
                    var handle=house.Find("Feed lever").TransformPoint(BuildingModel.FeedHandle);
                    feed=Quaternion.Inverse(house.rotation)*(handle-actor.Root.position);
                    // Walk into reach before taking the bar in both hands.
                    feeding=Abs(feed.x)<.09f && feed.z>.1f && feed.z<.47f;
                    if(feeding)
                    {
                        weight=0;
                        strike=InverseLerp(.2f,.41f,feed.z);
                        if(!reduced)
                            actor.Reach=new TimberReach {Site=workplace,Trip=Work.Processing,Turn=1,
                                Seat=new Vector3(CutLength/2,RollerTop+.15f,BladeZ)};
                    }
                }
                if(receiving) strike=.54f*winch.reach;
                bool grounded=actor.Cut!=null && actor.Cut.Motion<.75f;
                if(actor.Cut!=null)
                {
                    actor.Heading=CuttingDirection;
                    weight=0;
                    feed=new Vector3(0,.12f,.32f);
                    toolReach=transfer.Bend;
                }
                else if(transfer.Site!=null)
                {
                    var forward=FacingRotation(transfer.Site.Facing)*Vector3.forward;
                    actor.Heading=Vector3.Slerp(actor.Heading,forward,transfer.Turn);
                    if(handling)
                    {
                        weight*=1-transfer.Bend;
                        toolReach=transfer.Bend;
                        float surface=Height(transfer.Site.X,transfer.Site.Z)+transfer.Seat.y;
                        feed=new Vector3(0,surface-actor.Root.position.y,transfer.Depth);
                    }
                }
                bool bothHands=casting || w.Catch || w.Basket || w.WoodBasket!=WoodLoad.None || w.Produce!=Crop.None ||
                    w.Metal!=MetalLoad.None || (load && (load==flatPack || load==freightCrate));
                bool workingFood=false;
                if(breadBench!=null)
                {
                    var board=breadBench.Board;
                    var work=breadBench.Work;
                    actor.Heading=board.forward;
                    if(work.Step==BatchStep.Baking)
                        actor.Heading=board.TransformDirection(new Vector3(-.43f,0,.4f)).normalized;
                    else
                    {
                        var point=work.Drive.transform.position;
                        if(work.Milling) point+=board.up*.145f-board.forward*.14f;
                        feed=Quaternion.Inverse(board.rotation)*(point-actor.Root.position);
                        workingFood=Abs(feed.x)<.065f && feed.z>.1f && feed.z<.48f;
                        if(workingFood)
                        {
                            weight=0;
                            toolReach=work.Rolling ? .04f+.04f*work.Stroke : .52f+.12f*work.Stroke;
                        }
                    }
                }
                if(foodCart || actor.Food!=null)
                    UpdateFoodCart(actor,foodCart,reduced,ref toolReach,ref feed);
                if(foodCart && actor.Food.Dock==1) weight=0;
                bool collecting=CollectMeal(actor,w,reduced,ref feed);
                if(joiner)
                {
                    actor.Heading=joiner.forward;
                    feed=Quaternion.Inverse(joiner.rotation)*(joiner.position-actor.Root.position)+Vector3.up*.069f;
                    weight=0;
                }
                var grip=joiner || grounded || firing || fitting || picking ? Good.None : bothHands ? Good.Log : w.Cargo;
                float pitch=planing ? 0 : Lerp(150,-32+strike*129,lift);
                if(breakingStone) pitch=Lerp(138,-6+strike*94,lift);
                if(hammering) pitch=Lerp(150,sawing ? 0 : Lerp(3,90,strike*strike),lift);
                // Keep advancing movement and heading offscreen. Pose samples the current
                // cycle directly, so a camera jump needs no intermediate mesh updates.
                bool seated=w.Task==Work.Recreation && SeatGuest(actor,w);
                var foot=cameraFrame.MultiplyPoint3x4(actor.Root.position);
                if(Abs(foot.x)<=halfWidth+poseMargin && Abs(foot.y)<=halfHeight+poseMargin)
                {
                    CountResidentPose();
                    var hold=joiner ? ResidentRig.Hold.Joiner : collecting ? ResidentRig.Hold.Supper : workingFood ? ResidentRig.Hold.Roll : gathering ? ResidentRig.Hold.Bind : planing ? ResidentRig.Hold.Plane : smith ? ResidentRig.Hold.Smith : job!=null ? ResidentRig.Hold.Stud :
                        actor.Cutting ? ResidentRig.Hold.Axe : casting ? ResidentRig.Hold.Rod : breakingStone ? ResidentRig.Hold.Flint : winding ? ResidentRig.Hold.Winch : feeding || receiving ? ResidentRig.Hold.Feed : sawing ? ResidentRig.Hold.Saw : hammering ? ResidentRig.Hold.Builder : pushing ? ResidentRig.Hold.Cart :
                        w.Catch ? ResidentRig.Hold.Trout : handling && transfer.AtRack ? ResidentRig.Hold.Rack : handling || actor.Outdoor.tree || load==plank || load==log ? ResidentRig.Hold.Timber : ResidentRig.Hold.Ordinary;
                    if(seated) actor.Model.Pose(0,0,Good.None,0,hold:ResidentRig.Hold.Seated,feed:Vector3.up);
                    else actor.Model.Pose(actor.Cycle,weight,grip,strike,w==gardener ? HarvestReach : toolReach,lift,reduced ? 0 : actor.Run,hold,feed,
                        !smith && lift>0 && job==null && !casting && !feeding && !picking ? pitch : null,
                        actor.Rest>0 ? (clock*(.93f+.017f*(w.Face%9))+w.Face*2.71f,actor.Rest) : default,actor.Smile);
                    if(w.Adventurer) OutfitTraveller(actor.Model,actor.Body.transform,ref actor.Bag);
                }
                var facing=actor.Positioned && !seated && !joiner && !smith && job==null && !feeding && !winding && !receiving && !workingFood ? TurnBody(actor.Body.transform.localRotation,actor.Heading,returning ? workDelta : delta)
                    : Quaternion.LookRotation(actor.Heading);
                if(foodCart && actor.Food.Dock>0 && (workDelta>0 || !actor.Positioned))
                    facing=Quaternion.Slerp(facing,Quaternion.LookRotation(actor.Food.Along),SmoothStep(0,1,actor.Food.Dock));
                actor.Positioned=true;
                actor.Body.transform.localRotation=facing;
                if(hammering || planing)
                {
                    var bench=actor.Trestle.transform;
                    bench.localPosition=planing ? facing*PlaneOrigin*actor.Model.Stature : Vector3.zero;
                    bench.localRotation=planing ? facing*PlaneFacing : facing;
                }
                actor.Hammer.enabled=!smith && (fieldTool || chopping || (w.BorrowedHammer && !handling && job==null) || ((building || dismantling) && w.HasHammer));
                if(actor.Hammer.enabled)
                {
                    var tool=fieldTool ? (w.Task==Work.Till ||
                        !town.Sites[w.SiteIndex].Field[w.Field].Crop.Grain() ? hoe : sickle) :
                        breakingStone ? flintPick : chopping ? Axe(w.Gear!=Gear.Axe || !w.IronTool ? 0 : w.Fitted==Fitting.Brass ? 2 : 1) : sawing ? frameSaw : hammer;
                    if(actor.ToolFilter.sharedMesh!=tool) actor.ToolFilter.sharedMesh=tool;
                    bool packed=w.Cargo!=Good.None && !picking;
                    var position=packed ? new Vector3(.19f,.56f,-.12f) : actor.Model.ToolGrip;
                    if(packed && tool==hammer)
                    {
                        // Hang the head from the moving belt, handle down behind the thigh.
                        pitch=16;
                        position=actor.Model.Belt-Quaternion.Euler(pitch,0,0)*(Vector3.up*.172f);
                    }
                    if(picking)
                    {
                        bool reaching=w.HammerPickup>Worker.PickupDuration/2;
                        if(reaching) position=new Vector3(.085f,.11f,.34f);
                        pitch=Lerp(150,90,reaching ? 1 : toolReach);
                    }
                    actor.Hammer.transform.localPosition=facing*position;
                    actor.Hammer.transform.localRotation=facing*(actor.Cutting ? ResidentRig.AxeRotation(strike) : Quaternion.Euler(pitch,0,0));
                }
                var centre=facing*(grounded ? feed : actor.Model.Grip);
                if(pushing && !actor.Wheels) actor.Wheels=Draw("Wheels",(wheels??=Keep(new BuildingModel().CartWheels())),figureWood,actor.Root);
                if(actor.Wheels)
                {
                    actor.Wheels.enabled=pushing;
                    actor.Wheels.transform.localPosition=facing*new Vector3(0,.18f,.54f);
                    actor.Wheels.transform.localRotation=facing*Quaternion.Euler(actor.WheelAngle,0,0);
                }
                if(gathering)
                {
                    actor.Solid.transform.localPosition=facing*new Vector3(0,feed.y,feed.z);
                    actor.Solid.transform.localRotation=facing;
                }
                else if(foodCart) PlaceFoodCart(actor,load,facing);
                else if(load)
                {
                    actor.Solid.transform.localScale=load==loaf ? Vector3.one*.68f : Vector3.one;
                    actor.Solid.transform.localPosition=w.CartLog ? Vector3.zero : load==loaf ? centre-Vector3.up*.03f : centre;
                    float bob=casting && !reduced ? 4*Sin(w.Timer*PI/24) : 0;
                    actor.Solid.transform.localRotation=grounded ? facing : facing*actor.Model.LoadRotation*Quaternion.Euler(bob,0,0);
                    if(grounded) SettleCutLength(actor.Cut,actor.Solid.transform);
                    if(transfer.TakingBoard && transfer.Pickup<.2f)
                    {
                        var bed=Ground(transfer.Site.X,transfer.Site.Z)+facing*transfer.Seat;
                        actor.Solid.transform.position=Vector3.Lerp(bed,actor.Solid.transform.position,
                            SmoothStep(0,1,transfer.Pickup/.2f));
                    }
                }
                else if(actor.Bundle.enabled)
                {
                    Frame(actor.Bundle,"Harvest",HarvestCell((int)w.Cargo-1),.38f,new Vector2(.5f,.5f));
                    actor.Bundle.transform.localPosition+=centre;
                }
            }
            solidSurface.SetVector("_Resident",focus);
            plantSurface.SetVector("_Resident",focus);
            paint.SetVector("_Resident",focus);
        }
    }
}
