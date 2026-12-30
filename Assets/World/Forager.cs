using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        void FillBasket(Vector3 centre,Crop crop)
        {
            for(int i=0;i<5;i++)
            {
                var a=centre+Vector3.up*(i*.034f-.08f);
                Log(a,a+Vector3.up*.034f,.132f+.012f*i,i%2==0 ? Pine : Heart,Bark);
            }
            for(int i=0;i<13;i++)
            {
                float a=i*2.4f, r=.036f*Sqrt(i);
                var b=centre+new Vector3(Cos(a)*r,.115f-r*.36f,Sin(a)*r);
                if(crop==Crop.Carrot)
                {
                    var shoulder=b+Vector3.up*.08f;
                    Log(b-Vector3.up*.025f,shoulder,.03f,Dye(0xd95316),Dye(0xff9229));
                    Beam(shoulder,shoulder+new Vector3(Cos(a)*.042f,.052f,Sin(a)*.042f),.021f,Dye(0x82a933));
                }
                else if(crop==Crop.Turnip)
                {
                    var top=b+Vector3.up*.053f;
                    Log(b,top,.046f,Dye(0xfde6b3),Dye(0xb43d7b));
                    Log(top,top+Vector3.up*.019f,.04f,Dye(0xb43d7b),Dye(0xd85495));
                    Beam(top,top+new Vector3(Cos(a)*.026f,.066f,Sin(a)*.026f),.018f,Dye(0x80b837));
                }
                else if(crop==Crop.Potato)
                    Log(b,b+Vector3.up*.062f,.048f,Dye(0xa56834),Dye(0xe1b473));
                else Log(b,b+Vector3.up*.052f,.041f,Red,Dye(0xe64232));
            }
            for(int i=-1;i<=1;i+=2)
                Beam(centre+new Vector3(i*.153f,.07f,0),centre+new Vector3(i*.07f,.226f,0),.022f,Bark);
            Beam(centre+new Vector3(-.07f,.226f,0),centre+new Vector3(.07f,.226f,0),.022f,Pine);
        }

        internal Mesh Basket(Crop crop=Crop.None)
        {
            FillBasket(Vector3.zero,crop);
            return Join(crop==Crop.None ? "Lingonberries" : crop+" basket");
        }

        internal Mesh WillowBasket()
        {
            // Same grip and rim as the delivery basket. Alternating courses bend
            // in front of and behind the upright willow ribs.
            var willow=Dye(0xe4ae62);
            for(int i=0;i<16;i++)
            {
                Vector3 Rim(int n,int row)
                {
                    float a=PI*n/8;
                    float r=.119f+row*.009f+(((n+row)&1)==0 ? .006f : -.006f);
                    return new Vector3(Cos(a)*r,-.072f+.03f*row,Sin(a)*r);
                }
                Log(Rim(i,0),Rim(i,5),.011f,Oak,Oak);
                for(int row=0;row<6;row++)
                    Log(Rim(i,row),Rim(i+1,row),.017f,Weather(row%2==0 ? willow : Oak),Pine);
            }
            Log(Vector3.down*.077f,Vector3.up*.067f,.109f,Bark,Heart,1.42f);
            for(int i=0;i<21;i++)
            {
                float a=i*2.4f,r=.029f*Sqrt(i);
                Nodule(new(Cos(a)*r,.144f-r*.42f,Sin(a)*r),Vector3.one*.034f,Weather(Dye(0xd32123)));
            }
            Vector3 Arc(int i)=>new(.155f*Cos(i*PI/14),.074f+.152f*Sin(i*PI/14),0);
            for(int i=0;i<14;i++) Log(Arc(i),Arc(i+1),.015f,Weather(willow),Oak);
            return Join("Willow picking basket");
        }

        Mesh BerryStall(int stage,string label)
        {
            const float w=.66f,d=.46f,eave=1.23f,rise=.54f;
            if(stage==0) Stakes(w,d);
            else Sill(w,d);
            if(stage<2) return Join(label);
            Frame(w,d,eave,rise,Pine);
            for(int side=-1;side<=1;side+=2)
            for(int end=-1;end<=1;end+=2)
            {
                float x=side*w,z=Centre+end*d;
                SplitStone(x,.12f,z,.193f,.265f,.195f,Weather(Stone));
                Post(x,.304f,z,.147f,.054f,.147f,CutOak);
                Log(new(x,.917f,z),new(x,.917f,z+end*.072f),.018f,Bark,Heart);
            }
            if(stage==2) return Join(label);
            for(int end=-1;end<=1;end+=2)
            {
                for(int i=-6;i<=6;i++)
                {
                    float x=.1f*i;
                    float top=eave+rise*(1-Abs(x)/w);
                    Block(x,(top+eave)/2,Centre+end*d,.098f,top-eave,.062f,Weather(Red));
                    float h=end<0 ? .177f : .96f;
                    Block(x,.242f+h/2,Centre+end*d,.098f,h,.054f,Weather(Red));
                }
                for(int i=-3;i<=3;i++)
                    Block(w*end,.391f,Centre+i*.116f,.062f,.292f,.112f,Weather(Red));
                Block(w*end,.547f,Centre,.109f,.046f,.821f,Oak);
            }
            if(stage==3) return Join(label);
            WorkshopRoof(w,d,0,eave+rise,eave,eave,CutOak,false,greenShingles:true);
            for(int side=-1;side<=1;side+=2)
            {
                for(int end=-1;end<=1;end+=2)
                {
                    float z=Centre+end*(d+.19f);
                    Beam(new(0,1.818f,z),new(side*.79f,1.17f,z),.082f,CutOak);
                    for(int i=0;i<8;i++)
                        Nodule(new(side*(.079f+i*.091f),1.752f-i*.075f,z+.043f*end),
                            new(.034f,.009f,.006f),Oak,false,side*(i%2==0 ? -23 : -55));
                }
                Beam(new(side*.445f,.224f,.04f),new(side*.445f,.435f,-.177f),.063f,Oak);
            }
            // The rack centre is .569. Its feet sit on the counter at .477.
            for(int i=0;i<3;i++) Block(0,.446f,-.191f+i*.137f,1.2f,.062f,.134f,Weather(Pine));
            for(int i=-5;i<=5;i++)
            {
                float x=i*.108f;
                Color linen=i%2==0 ? Trim : Dye(0xb33e36);
                Board(new(x,1.141f,-.145f),new(.108f,.026f,.381f),linen,Quaternion.Euler(-16,0,0));
                Block(x,1.061f,-.326f,.108f,.062f,.026f,linen);
                Log(new(x,1.036f,-.312f),new(x,1.036f,-.34f),.054f,linen,linen);
            }
            Log(new(0,1.46f,.012f),new(0,1.46f,-.059f),.155f,Oak,CutOak);
            for(int i=-1;i<=1;i++)
                Nodule(new(.059f*i,1.39f+.045f*Abs(i),-.071f),new(.04f,.042f,.032f),Red);
            for(int side=-1;side<=1;side+=2)
            {
                Nodule(new(.044f*side,1.524f,-.076f),new(.059f,.029f,.018f),Spruce,false,side*33);
                var knot=new Vector3(.445f+side*.067f,1.01f,-.031f);
                Beam(knot,knot+Vector3.up*.174f,.009f,Rope);
                for(int i=0;i<7;i++)
                {
                    var p=knot+new Vector3(.016f*(i-3),-.12f-.062f*Roll(),.033f*Sin(i*3));
                    Beam(knot,p,.009f,Spruce);
                    Nodule(p,new(.014f,.048f,.017f),side>0 ? Dye(0xad77af) : Dye(0x779643),false,(i-3)*9);
                }
            }
            return Join(label);
        }

        internal Mesh BerryBush(int stage)
        {
            for(int i=0;i<13;i++)
            {
                var outwards=Quaternion.Euler(0,i*137.5f,0)*Vector3.right;
                float r=.317f*Sqrt(i/13f);
                var root=outwards*r*.28f;
                var fork=outwards*r*.79f+Vector3.up*(.237f-.24f*r);
                var tip=outwards*r+Vector3.up*(.49f-.57f*r+.074f*Roll());
                Log(root,fork,.021f,Heart,Bark,.67f);
                Log(fork,tip,.014f,Oak,Oak,.42f);
                for(int j=0;j<8;j++)
                {
                    var turn=Quaternion.Euler(0,j*138+i*42,0);
                    var centre=Vector3.Lerp(fork,tip,j/7f)+turn*Vector3.right*.052f;
                    var green=Color.Lerp(Dye(0x17472b),Dye(0x71a439),j/8f);
                    Nodule(centre,new(.089f,.018f,.048f),Weather(green),turn*Quaternion.Euler(0,0,j*8-23));
                }
                if(stage==0) continue;
                var crown=Vector3.Lerp(fork,tip,.77f)+outwards*.11f;
                Log(Vector3.Lerp(fork,tip,.86f),crown,.008f,Oak,Spruce);
                for(int j=-1;j<=1;j++)
                {
                    var p=crown+Vector3.Cross(outwards,Vector3.up)*(.062f*j)
                        +Vector3.up*(Abs(j)*.032f-.045f);
                    Beam(crown,p,.006f,Spruce);
                    if(stage==2)
                    {
                        Nodule(p,Vector3.one*.04f,Weather(Dye(0xc31921)));
                        Nodule(p+new Vector3(-.015f,.031f,-.017f),Vector3.one*.006f,Dye(0xffbe88));
                    }
                    else
                    {
                        Nodule(p,new(.028f,.036f,.028f),Dye(0xfff4d8));
                        Nodule(p-Vector3.up*.034f,Vector3.one*.014f,Gold);
                    }
                }
            }
            return Join("Lingonberry bush");
        }
    }

    public sealed partial class ValleyWorld
    {
        readonly Mesh[] berryStages=new Mesh[3];
        readonly Dictionary<Vector2Int,MeshFilter> bushes=new();

        void BerryBeds()
        {
            occupied.Clear();
            foreach(var hut in town.Sites)
            {
                if(hut.Kind!=Kind.Forager) continue;
                foreach(var p in hut.Patches)
                {
                    var cell=new Vector2Int(p.X,p.Z);
                    occupied.Add(cell);
                    int stage=p.Ripe ? 2 : p.Age<BerryPatch.Ripen/2 ? 0 : 1;
                    if(p.Pending && !stake) stake=Keep(new BuildingModel().FieldStake());
                    if(!p.Pending && !berryStages[stage]) berryStages[stage]=Keep(new BuildingModel().BerryBush(stage));
                    var mesh=p.Pending ? stake : berryStages[stage];
                    if(!bushes.TryGetValue(cell,out var plant))
                    {
                        var root=Root("Berry patch",p.X,p.Z);
                        plant=Draw("Lingonberries",mesh,p.Pending ? solidSurface : plantSurface,root).GetComponent<MeshFilter>();
                        plant.transform.localRotation=Quaternion.Euler(0,p.X*73+p.Z*113,0);
                        bushes.Add(cell,plant);
                        roadChanged=true;
                    }
                    if(plant.sharedMesh!=mesh)
                    {
                        plant.sharedMesh=mesh;
                        plant.GetComponent<MeshRenderer>().sharedMaterial=p.Pending ? solidSurface : plantSurface;
                    }
                    plant.transform.localScale=Vector3.one*(!p.Pending && !p.Picked && stage==0 ? Lerp(.36f,.98f,p.Age*2f/BerryPatch.Ripen) : 1);
                }
            }
            if(occupied.Count==bushes.Count) return;
            removed.Clear();
            foreach(var pair in bushes)
                if(!occupied.Contains(pair.Key)) removed.Add(pair.Key);
            foreach(var cell in removed)
            {
                Destroy(bushes[cell].transform.parent.gameObject);
                bushes.Remove(cell);
                roadChanged=true;
            }
        }
    }
}
