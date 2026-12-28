using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        // One shallow crossing in the broad approach. Clip the banks to this floor.
        internal Mesh MineStream(CaveTrail floor)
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

        // Three segments per leg meet at raised knees. The alternating
        // groups carry their own phase so the feet move only during retreat.
        internal Mesh MineSpider()
        {
            var shell=Dye(0x493729);
            var legs=Dye(0x261e1b);
            Nodule(new(0,.068f,-.044f),new(.058f,.049f,.077f),shell);
            Nodule(new(0,.057f,.044f),new(.045f,.038f,.045f),legs);
            for(int s=-1;s<=1;s+=2)
            {
                Nodule(new(s*.016f,.071f,.081f),Vector3.one*.008f,Copper);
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
            return Join("Stone spider");
        }
    }

    public sealed partial class ValleyWorld
    {
        Transform stream;
        readonly Transform[] spiders=new Transform[2];
        readonly float[] retreat=new float[2];

        void PlaceMineLife(CaveTrail floor)
        {
            if(!stream)
            {
                stream=Draw("Stream",null,caveStone,cavern).transform;
                var mesh=Keep(new BuildingModel().MineSpider());
                for(int i=0;i<spiders.Length;i++)
                    spiders[i]=Draw("Stone spider",mesh,caveStone,cavern).transform;
            }
            SetModel(stream,new BuildingModel().MineStream(floor));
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
                float side=i==0 ? -1 : 1;
                var start=new Vector3(side*(1.68f+i*.29f),.018f,mineFloor.UpZ-2.62f-i*.24f);
                if(!reduced && dt>0 && (retreat[i]>0 || (start-hero).sqrMagnitude<5.4f))
                    retreat[i]=Min(1,retreat[i]+dt*(1.18f+i*.26f));
                float t=retreat[i];
                spider.gameObject.SetActive(!reduced && t<1);
                if(reduced || t>=1) continue;
                spider.localRotation=Quaternion.Euler(0,90*side+12*Sin(t*12),0);
                spider.localPosition=Vector3.Lerp(start,new(side*4.53f,.018f,mineFloor.UpZ-3),t)
                    +new Vector3(0,.012f*Abs(Sin(t*37)),.13f*Sin(t*12));
            }
        }
    }
}
