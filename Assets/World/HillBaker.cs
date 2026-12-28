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

        // A single shell curls from inside the cave out over the exposed
        // brow and rises back into the pasture. These are the surveyed points
        // along the mouth, starting at the left foot and crossing the arch.
        internal Mesh OvenBluff()
        {
            Vector3[] opening={
                new(-1.07f,-.2f,.07f),new(-1.15f,.34f,.13f),new(-1.02f,.69f,.18f),
                new(-1.05f,.85f,.25f),new(-.89f,1.08f,.23f),new(-.54f,1.27f,.26f),
                new(-.24f,1.31f,.29f),new(.09f,1.42f,.34f),new(.47f,1.38f,.46f),
                new(.85f,1.29f,.42f),new(1.05f,1.05f,.43f),new(1.16f,.61f,.41f),
                new(1.12f,.31f,.34f),new(1.22f,-.23f,.27f)
            };
            var prior=new Vector3[10];
            var next=new Vector3[prior.Length];
            for(int i=0;i<opening.Length;i++)
            {
                var a=opening[i];
                float u=i/(opening.Length-1f), side=2*u-1;
                float arch=Sin(PI*u);
                var outcrop=new Vector3(.43f*side,.31f*arch,-.08f-.085f*Roll());
                next[0]=new Vector3(a.x*.94f,a.y*.95f,1.32f);
                next[1]=a;
                next[2]=a+outcrop*.63f;
                next[3]=a+outcrop;
                next[4]=next[3]+new Vector3(.076f*side,.12f*arch,.034f);
                next[5]=next[4]+new Vector3(.03f*side,.087f*arch,.22f);
                next[6]=new Vector3(1.66f*side*(1+.61f*arch),1.99f*(1-side*side*side*side)-.1f,1.1f);
                next[7]=new Vector3(1.78f*side*(1+.44f*arch),2.18f*(1-side*side*side*side)-.13f,1.88f);
                next[8]=new Vector3(1.79f*side*(1+.41f*arch),1.99f*(1-side*side*side*side)-.12f,2.77f);
                next[9]=new Vector3(1.88f*side,-.23f,3.54f);
                if(i>0)
                {
                    for(int j=0;j<next.Length-1;j++)
                    {
                        var stone=j==0 ? Dye(0x41312e) : j==3 ? Dye(0x534d37) : Gneiss;
                        var tint=Weather(j>=4 && i>2 && i<12 ? LedgeGrass : stone);
                        Facet(prior[j],prior[j+1],next[j],tint);
                        Facet(next[j],prior[j+1],next[j+1],tint);
                        if(j>=4 && j<=7 && i>2 && i<12)
                        {
                            var p=Vector3.Lerp(prior[j],next[j],Roll());
                            Tuft(p,.12f+Roll()*.16f,i%4==0);
                        }
                    }
                }
                (prior,next)=(next,prior);
            }
            // Tilted buttresses taper from the ridge to a pair of broken jaws.
            for(int side=-1;side<=1;side+=2)
            for(int i=0;i<6;i++)
            {
                float z=i*.43f+(side<0 ? .03f : .31f);
                float y=.51f+Min(1,i*.41f)*1.12f+Roll()*.16f;
                var p=new Vector3(side*(1.34f+.095f*Roll()),y,z);
                Slab(p,.32f,.53f,y+.2f,side*(16+Roll()*29),i%2==0);
                if(i%2==0) Tuft(p,.22f,true);
                Slab(new Vector3(side*1.52f,y*.54f,z-.12f),.31f,.39f,y*.7f,-side*16,true);
            }
            return Join("Heather over the oven");
        }

        internal Mesh HillOven()
        {
            // The dark rear wall sits inside the mouth. The shelf and the
            // brick arch alone project into daylight.
            Block(0,.71f,1.17f,2.47f,1.58f,.52f,Tar);
            Block(0,.187f,1.178f,2.33f,.496f,1.36f,Slate);
            for(int i=-3;i<=3;i++)
                Block(.315f*i,.197f,.499f,.31f,.39f,.154f,Weather(Stone));
            Block(0,.44f,.56f,2.25f,.098f,.415f,Ash);
            Beam(new(.13f,.46f,.76f),new(.14f,1.42f,.76f),.085f,Bark);
            Beam(new(.14f,1.02f,.76f),new(.54f,1.39f,.76f),.063f,Pine);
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
            CragSurface(Draw("Cave mouth",FitLedge(new BuildingModel().OvenBluff(),hillBakery),solidSurface,hillBakery));
            var oven=Draw("Stone oven",Keep(new BuildingModel().HillOven()),solidSurface,hillBakery);
            props.Clear();
            props.SetFloat("_Oven",1);
            oven.SetPropertyBlock(props);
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
