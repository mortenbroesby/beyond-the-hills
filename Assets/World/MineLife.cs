using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        // One shallow crossing in the broad approach. Clip the banks to this floor.
        internal Mesh MineStream(CaveTrail floor,SpiderPath[] spiderPaths)
        {
            float phase=(floor.Seed%7)*.53f+floor.Level;
            Vector3 Bank(float x,int side)
            {
                float centre=floor.UpZ-3.39f+.32f*Sin(1.13f*x+phase)+.12f*Sin(x*2.7f);
                return new(x,.012f,centre+side*(.455f+.078f*Sin(x*2+side)));
            }
            var water=Dye(0x10151c);
            water.a=.06f;
            for(int i=-64;i<64;i++)
            {
                float x=i*.125f;
                var a=Bank(x,-1);
                var b=Bank(x,1);
                if(!floor.Floor(RoundToInt(x),RoundToInt((a.z+b.z)*.5f))) continue;
                Facet(a,b,Bank(x+.125f,1),Bank(x+.125f,-1),water);
                if(i%2!=0) continue;
                for(int side=-1;side<=1;side+=2)
                {
                    var edge=side<0 ? a : b;
                    if(!floor.Floor(RoundToInt(edge.x),RoundToInt(edge.z))) continue;
                    // Keep the crossing open under the main track and turnout.
                    var joint=floor.RoutePoints[1];
                    float rail=joint.x*(floor.UpZ-edge.z)/(floor.UpZ-joint.z);
                    if(Abs(edge.x-rail)<1.08f || (edge.z>floor.UpZ-4.45f &&
                        (edge.x-rail)*Sign(floor.TrolleyX)>0 && Abs(edge.x-rail)<1.86f)) continue;
                    float r=.05f+.145f*Roll();
                    edge.z+=side*Roll()*.095f;
                    Stratum(i%4==0 ? Cut.Flake : Cut.Wedge,edge,new(.14f+.19f*Roll(),r,.14f+.15f*Roll()),
                        Quaternion.Euler(0,Roll()*150,0),Weather(Slate));
                }
            }
            if(floor.Level==1 || floor.Level==4)
            {
                var vein=floor.Deposits[0];
                Spring(new Vector3(vein.x,0,vein.z),floor.Level==4);
            }
            // The bank opposite the loaded cart keeps the climbers clear of the turnout.
            float xBank=-Sign(floor.TrolleyX)*2.94f;
            var rock=Bank(xBank,1);
            rock.z=Max(rock.z+.27f,floor.UpZ-2.51f);
            Stratum(Cut.Drum,rock,new(1.13f,.61f,.93f),Quaternion.Euler(0,20,0),Weather(Slate),
                capFace:(i,a,peak,b)=>{
                    if(i>=4 && i<8) spiderPaths[i-4]=new SpiderPath(a,peak,b);
                });
            return Join("Underground stream");
        }

        void Spring(Vector3 vein,bool deep)
        {
            var centre=vein+new Vector3(0,.016f,1.42f);
            var pool=Dye(0x10232e);
            pool.a=.08f;
            Vector3 Rim(int i)
            {
                float a=i*PI/36;
                float r=1+.075f*Sin(5*a)+.05f*Cos(8*a);
                return centre+new Vector3(1.71f*r*Cos(a),0,1.03f*r*Sin(a));
            }
            for(int i=0;i<72;i++)
            {
                Facet(centre,Rim(i+1),Rim(i),centre,pool);
                if(i%3==0 && (i<39 || i>64))
                    Stratum(Cut.Flake,Rim(i),new(.25f+Roll()*.34f,.09f+Roll()*.22f,.34f),
                        Quaternion.Euler(0,Roll()*90,0),Weather(Slate));
            }

            // Five cuts across the worn face of a survey stone.
            var stone=vein+new Vector3(-1.22f,.055f,-.46f);
            Stratum(Cut.Drum,stone,new(1.08f,.23f,.84f),Quaternion.identity,Slate);
            var face=stone+Vector3.up*.21f;
            Nodule(stone,new(.54f,.21f,.4f),Slate);
            var chalk=Dye(0xdfc79c);
            for(int i=-2;i<=1;i++)
            {
                var mid=face+Vector3.right*(.06f+i*.12f);
                Log(mid+new Vector3(-.02f,-.018f,-.17f),mid+new Vector3(.02f,-.018f,.17f),.018f,chalk,chalk);
            }
            Log(face+new Vector3(-.27f,-.012f,-.12f),face+new Vector3(.27f,-.012f,.12f),.019f,chalk,chalk);
            if(!deep) return;
            for(int i=-3;i<=3;i++)
            {
                var lip=centre+new Vector3(i*.54f,1.92f+Roll()*.23f,1.51f-.11f*i*i);
                Stratum(Cut.Flake,lip,new(1.37f,.55f,1.69f),Quaternion.Euler(0,i*8,0),Weather(Slate));
                for(int j=0;j<4;j++)
                {
                    var top=lip+new Vector3(Roll()*.52f-.26f,0,-.27f-Roll()*.32f);
                    var tip=top-Vector3.up*(.3f+Roll()*.78f);
                    Log(top,tip,.008f,Slate,Slate);
                    int start=vertices.Count;
                    Nodule(tip,new(.034f,.069f,.034f),Dye(0x7affdb));
                    for(int k=start;k<colours.Count;k++)
                    {
                        var dye=colours[k];
                        dye.a=.19f;
                        colours[k]=dye;
                    }
                }
            }
        }

        // Follow a sloping triangle from its outer edge toward the crown.
        internal readonly struct SpiderPath
        {
            internal readonly Vector3 rim,uphill,normal;
            internal SpiderPath(Vector3 a,Vector3 peak,Vector3 b)
            {
                rim=(a+b)*.5f;
                uphill=peak-rim;
                normal=Vector3.Cross(peak-a,b-a).normalized;
            }
        }

        // Alternating groups of four feet contact the stone.
        internal Mesh MineSpider()
        {
            var shell=Dye(0x101116);
            var legs=Dye(0x060609);
            Nodule(new(0,.068f,-.044f),new(.058f,.049f,.077f),shell);
            Nodule(new(0,.057f,.044f),new(.045f,.038f,.045f),legs);
            for(int s=-1;s<=1;s+=2)
            {
                Nodule(new(s*.016f,.071f,.081f),new(.008f,.009f,.021f),legs);
                for(int j=0;j<4;j++)
                {
                    int start=vertices.Count;
                    float fan=(j-1.5f)*.068f;
                    var hip=new Vector3(.026f*s,.061f,fan*.32f+.019f);
                    var knee=new Vector3((.123f-.21f*Abs(fan))*s,.093f,fan+.015f);
                    var ankle=new Vector3(knee.x*1.35f,.012f,fan*1.4f);
                    Log(hip,knee,.009f,legs,shell);
                    Log(knee,ankle,.007f,shell,legs);
                    Log(ankle,ankle+new Vector3(.02f*s,-.01f,0),.005f,legs,legs);
                    for(int i=start;i<vertices.Count;i++)
                    {
                        var c=colours[i];
                        c.a=(j%2==0)==(s==1) ? .13f : .16f;
                        colours[i]=c;
                    }
                }
            }
            for(int i=0;i<colours.Count;i++)
            {
                var c=colours[i];
                if(c.a>.5f) c.a=.35f;
                colours[i]=c;
            }
            return Join("Stone spider");
        }
    }

    public sealed partial class ValleyWorld
    {
        Transform stream;
        const int Climbers=4;
        readonly Transform[] spiders=new Transform[Climbers];
        readonly BuildingModel.SpiderPath[] spiderPaths=new BuildingModel.SpiderPath[Climbers];
        readonly float[] retreat=new float[Climbers];
        readonly float[] perch=new float[Climbers];

        void PlaceMineLife(CaveTrail floor)
        {
            if(!stream)
            {
                stream=Draw("Stream",null,caveStone,cavern).transform;
                var mesh=Keep(new BuildingModel().MineSpider());
                for(int i=0;i<spiders.Length;i++)
                {
                    spiders[i]=Draw("Stone spider",mesh,caveStone,cavern).transform;
                    spiders[i].localScale=Vector3.one*(.16f+.026f*i);
                }
            }
            SetModel(stream,new BuildingModel().MineStream(floor,spiderPaths));
            stillness=0;
            ringAge=4;
            dripWait=1;
            var gem=floor.Deposits[0];
            caveStone.SetVector("_Pocket",new Vector4(gem.x,gem.z,floor.Level,0));
            for(int i=0;i<spiders.Length;i++) retreat[i]=0;
        }

        void Scurry(Vector3 hero,float dt,bool reduced)
        {
            for(int i=0;i<spiders.Length;i++)
            {
                var spider=spiders[i];
                var path=spiderPaths[i];
                if(!reduced && dt>0 && (retreat[i]>0 || (path.rim-hero).sqrMagnitude<1.6f))
                    retreat[i]=Min(1,retreat[i]+dt*(1.55f+i*.17f));
                float t=retreat[i];
                spider.gameObject.SetActive(!reduced && t<1);
                if(reduced || t>=1) continue;

                float phase=caveTime*(.93f+i*.19f)+i*2.35f;
                if(t==0) perch[i]=.32f+.23f*Sin(phase);
                float climb=perch[i]*(1-t*t);
                float turn=t>0 ? PI : PI*SmoothStep(0,1,InverseLerp(.2f,-.2f,Cos(phase)));
                var facing=Quaternion.AngleAxis(turn*Rad2Deg,path.normal)*path.uphill;
                spider.localRotation=Quaternion.LookRotation(facing,path.normal);
                spider.localPosition=path.rim+path.uphill*climb+path.normal*(.001f-.045f*SmoothStep(0,1,InverseLerp(.83f,1,t)));
            }
        }
    }
}
