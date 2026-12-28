using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        internal Mesh BakerArms()
        {
            // Both arms swing about the same shoulder line. The palms, shaft,
            // blade and loaf stay in one frame through the offering gesture.
            for(int s=-1;s<=1;s+=2)
            {
                float x=s*.357f;
                Round(x,-.06f,0,.155f,.198f,.171f,BrickShirt,13*s);
                Round(x*1.07f,-.175f,-.027f,.151f,.087f,.168f,Dye(0x873d30));
                Round(x*1.365f,-.092f,-.031f,.022f,.075f,.096f,Dye(0xc49353));
                var elbow=new Vector3(x*1.08f,-.212f,-.022f);
                var palm=new Vector3(.227f*s,-.257f,-.481f);
                Round(elbow.x,elbow.y,elbow.z,.132f,.124f,.131f,MossSkin);
                Curl(elbow,new(x*1.12f,-.291f,-.28f),palm,.132f,.109f,.074f,MossSkin);
                Round(palm.x,palm.y,palm.z,.097f,.089f,.072f,MossSkin);
                for(int i=-1;i<=1;i++)
                {
                    float finger=palm.x+i*.051f;
                    Curl(new(finger,-.28f,-.49f),new(finger,-.367f,-.612f),
                        new(finger,-.219f,-.589f),.036f,.031f,.022f,MossSkin);
                    Round(finger,-.219f,-.589f,.022f,.021f,.02f,MossSkin);
                }
                Curl(new(palm.x,-.217f,-.487f),new(palm.x-s*.069f,-.162f,-.565f),
                    new(palm.x-s*.065f,-.222f,-.591f),.043f,.035f,.023f,MossSkin);
                Round(palm.x-s*.065f,-.222f,-.591f,.024f,.024f,.024f,MossSkin);
            }
            Log(new(.457f,-.24f,-.556f),new(-.663f,-.24f,-.556f),.028f,Pine,Heart);
            Round(-.702f,-.227f,-.556f,.245f,.024f,.179f,Heart);
            return Join("Hill baker · two handed peel");
        }

        internal Mesh RyeLoaf()
        {
            Round(0,.049f,0,.165f,.103f,.125f,Dye(0xbf6026));
            for(int i=-1;i<=1;i++)
            {
                float x=i*.062f;
                Curl(new(x-.025f,.096f,-.093f),new(x,.197f-Abs(x)*.37f,0),
                    new(x+.025f,.097f,.09f),.006f,.013f,.004f,Flax);
            }
            // The loaf rotates around the shoulder on the same axis as the peel.
            for(int i=0;i<vertices.Count;i++) vertices[i]+=new Vector3(-.702f,-.184f,-.556f);
            return Join("Hill baker · scored rye loaf");
        }

        internal Mesh HillOven()
        {
            // Recess the open oven into the hill, behind the baker's bench.
            var granite=Dye(0x77757a);
            Block(0,.66f,1.51f,2.77f,1.56f,1.4f,Tar);
            Block(0,.187f,1.178f,2.72f,.496f,1.36f,Slate);
            Block(0,1.275f,1.1f,2.7f,.45f,1.068f,Bark);
            for(int i=-3;i<=3;i++)
                Block(.377f*i,.197f,.499f,.37f,.39f,.154f,Weather(Stone));
            Block(0,.44f,.56f,2.66f,.098f,.415f,Ash);
            for(int s=-1;s<=1;s+=2)
            {
                Block(1.11f*s,.746f,.655f,.16f,1.503f,.29f,Bark);
                Beam(new(.83f*s,1.4f,.55f),new(1.11f*s,1.09f,.55f),.089f,Pine);
                for(int i=0;i<5;i++)
                {
                    Block(1.29f*s,.143f+i*.284f,1.281f,.285f,.289f,1.696f,Weather(granite));
                    Nodule(new(1.302f*s,.141f+i*.29f,.562f),new(.245f,.247f,.257f),Weather(granite),true);
                }
            }
            Block(0,1.44f,.572f,2.852f,.152f,.249f,Pine);
            for(int i=0;i<11;i++)
            {
                float a=i*PI/10;
                Board(new(-.467f+.43f*Cos(a),.58f+.43f*Sin(a),.576f),new(.199f,.138f,.245f),
                    Weather(Dye(0xab7350)),Quaternion.Euler(0,0,i*18));
            }
            Round(-.467f,.532f,.788f,.414f,.453f,.068f,Dye(0x381c17));
            for(int i=-3;i<=3;i++)
            {
                Round(-.467f+i*.084f,.536f,.646f,.092f,.061f,.09f,new Color(1,.31f,.04f,.2f));
                Log(new(-.46f+i*.066f,.523f,.498f),new(-.46f+i*.059f,.55f,.787f),.031f,Bark,Tar);
            }
            for(int j=0;j<3;j++)
            {
                Block(.591f,.507f+j*.244f,.638f,.804f,.042f,.277f,Heart);
                for(int i=0;i<3;i++)
                    Round(.335f+i*.252f,.59f+j*.244f,.658f,.117f,.084f,.126f,Weather(Ochre));
            }
            // Break the sides into courses of angular stone and soft moss.
            var moss=Dye(0x788b3f);
            for(int side=-1;side<=1;side+=2)
            for(int row=0;row<4;row++)
            for(int col=0;col<4;col++)
            {
                float y=.17f+row*.416f+.063f*Roll(),z=.732f+col*.487f;
                Nodule(new(1.37f*side,y,z),new(.176f,.353f,.46f),Weather(granite),true);
                if(Roll()<.49f)
                    Nodule(new(1.43f*side,y+.123f,z),new(.111f,.144f,.243f),Weather(moss),true);
            }
            // A roll of turf continues over the lintel and down the back.
            Block(0,1.602f,1.477f,2.9f,.268f,1.938f,Slate);
            for(int i=-3;i<=3;i++)
            {
                Board(new(.415f*i,1.596f,.557f),new(.41f,.254f,.534f),Weather(granite),Quaternion.Euler(0,0,Roll()*5-2));
                Nodule(new(.41f*i,.941f,2.122f),new(.538f,.973f,.383f),Weather(granite),true);
                for(int j=0;j<4;j++)
                {
                    float x=.397f*i+.125f*Roll()-.0625f;
                    float z=.747f+j*.421f+.106f*Roll();
                    float h=1.723f+.075f*Roll()-.009f*i*i;
                    Round(x,h,z,.391f,.248f,.425f,Weather(moss),Roll()*16-8);
                }
            }
            for(int i=0;i<50;i++)
            {
                float x=(Roll()-.5f)*2.732f,z=i<20 ? .468f+.12f*Roll() : .743f+1.421f*Roll();
                float y=(i<20 ? 1.751f : 1.927f)-.051f*x*x;
                var sod=Weather(Dye(0x91a343));
                Nodule(new(x,y,z),new(.219f,.116f,.2f),sod,true);
                for(int k=-1;k<=1;k++)
                {
                    var stem=new Vector3(x+k*.026f,y+.066f,z);
                    int n=vertices.Count;
                    vertices.Add(stem-Vector3.right*.022f);
                    vertices.Add(stem+new Vector3(k*.058f,.088f+.115f*Roll(),.044f));
                    vertices.Add(stem+Vector3.right*.022f);
                    colours.Add(Spruce); colours.Add(sod); colours.Add(Spruce);
                    triangles.Add(n); triangles.Add(n+1); triangles.Add(n+2);
                }
                if(i%3==0) Round(x,y+.183f,z+.034f,.028f,.033f,.027f,i%2==0 ? Trim : Gold);
            }
            // Store dry split wood beneath the oven lip.
            for(int j=0;j<3;j++)
            for(int i=0;i<4-j;i++)
            {
                var end=new Vector3(-.854f+i*.133f+j*.066f,.077f+j*.115f,.135f+.034f*Roll());
                Log(end,end+Vector3.forward*.296f,.069f,Bark,Heart);
            }
            for(int i=0;i<5;i++)
            {
                float w=.486f-.035f*i;
                Block(-.48f,1.909f+i*.146f,1.412f,w,.143f,w,Weather(Stone));
            }
            Block(-.48f,2.586f,1.412f,.441f,.082f,.441f,Slate);
            Block(-.48f,2.629f,1.412f,.272f,.018f,.272f,Tar);
            return Join("Hill baker · turf oven");
        }
    }

    public sealed partial class ValleyWorld
    {
        Transform hillBakery,hillBaker,bakerHead,bakerArms,bakerLoaf,bakerSmoke;
        int lastBatch;
        float giftStart;

        void OpenHillBakery()
        {
            hillBakery=Root("Hillside bakehouse",Town.BakerX,Town.BakerZ);
            Draw("Turf oven",Keep(new BuildingModel().HillOven()),solidSurface,hillBakery);
            var fire=DrawFire(hillBakery).transform;
            fire.localPosition=new Vector3(-.467f,.539f,.57f);
            fire.localScale=new Vector3(.394f,.219f,1);
            hillBaker=Draw("Hill baker",Keep(new BuildingModel().BakerCoat()),solidSurface,hillBakery).transform;
            hillBaker.localPosition=new Vector3(.566f,0,.063f);
            hillBaker.localRotation=Quaternion.Euler(0,28,0);
            Shadow(hillBaker,.434f);
            // The projection pass needs the height of each moving pivot above
            // the floor, otherwise the peel casts a dark stripe over his apron.
            Transform Limb(Mesh mesh,Transform parent,Vector3 position)
            {
                var part=Draw(mesh.name,Keep(mesh),solidSurface,parent);
                part.transform.localPosition=position;
                props.Clear();
                props.SetFloat("_PivotHeight",part.transform.position.y-hillBakery.position.y);
                part.SetPropertyBlock(props);
                return part.transform;
            }
            bakerHead=Limb(new BuildingModel().BakerFace(),hillBaker,new Vector3(0,1.183f,-.18f));
            bakerArms=Limb(new BuildingModel().BakerArms(),hillBaker,new Vector3(0,.996f,0));
            bakerLoaf=Limb(new BuildingModel().RyeLoaf(),bakerArms,Vector3.zero);
            // Restoring an earlier exchange must not replay the hand-off.
            lastBatch=town.BakerDay;
            giftStart=-10;
        }

        void UpdateHillBaker(bool reduced)
        {
            if(!town.OpenMeadow || !town.Known(Town.BakerX,Town.BakerZ)) return;
            if(!hillBakery) OpenHillBakery();
            if(lastBatch!=town.BakerDay)
            {
                lastBatch=town.BakerDay;
                giftStart=clock;
            }
            if(reduced) giftStart=-10;
            float elapsed=clock-giftStart;
            float lift=Sin(PI*Clamp01(elapsed/1.45f));
            float breath=Sin(clock*1.86f);
            bakerArms.localRotation=Quaternion.Euler(2+2*breath+lift*13,0,0);
            bakerHead.localRotation=Quaternion.Euler(17+breath*1.8f-lift*13,Sin(clock*.92f)*6,breath*2);
            bool visible=town.BakerDay!=town.Day || elapsed<.63f;
            if(visible!=bakerLoaf.gameObject.activeSelf) bakerLoaf.gameObject.SetActive(visible);
            if(!smoke) return;
            if(!bakerSmoke) bakerSmoke=Draw("Hill chimney",quad,smoke,hillBakery).transform;
            if(bakerSmoke.gameObject.activeSelf==reduced) bakerSmoke.gameObject.SetActive(!reduced);
            bakerSmoke.rotation=View.transform.rotation;
            bakerSmoke.localScale=new Vector3(1.26f,1.51f,1);
            bakerSmoke.localPosition=new Vector3(-.48f,2.615f,1.412f)-View.transform.right*.353f;
        }
    }
}
