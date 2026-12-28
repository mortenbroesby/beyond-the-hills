using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        readonly Mesh[] ridgePlants=new Mesh[4];

        // Low schist shelves lie partly in the slope. The large vertical
        // formations belong only to the non-walkable cascade.
        void RidgeCover(int x,int z,GridFootprint area,System.Random dice)
        {
            if(town.PassTrail(x,z)<.95f || town.OnCliff(x,z) ||
                Abs(x-Town.BakerX)<=2 && Abs(z-Town.BakerZ)<=2 ||
                Abs(x-Town.HillX)<=2 && Abs(z-Town.HillZ)<=3) return;
            float Roll() => (float)dice.NextDouble();
            float stand=PerlinNoise((x+44)*.26f,(z+50)*.24f);
            float roll=Roll();
            int h=town.Rise(x,z);
            if(roll<.12f+.25f*stand && h<15)
            {
                var tree=Fir(x,z,.58f+.49f*Roll());
                if(h<6 && stand<.41f)
                {
                    var top=tree.Find("Boughs");
                    top.GetComponent<MeshFilter>().sharedMesh=Crown(WoodOrder.Birch,3);
                    props.Clear();
                    props.SetFloat("_Canopy",2);
                    top.GetComponent<MeshRenderer>().SetPropertyBlock(props);
                }
                groves.Add((tree,area,true));
                return;
            }
            if(roll>.62f) return;
            if(roll<.41f)
            {
                groves.Add((Shrub(x,z,dice),area,false));
                return;
            }
            int k=stand>.43f && h<9 ? 3 : dice.Next(3);
            if(!ridgePlants[k]) ridgePlants[k]=Keep(new BuildingModel().FellPatch(k));
            var patch=Draw(k==3 ? "Heather" : "Lichen and schist",ridgePlants[k],solidSurface).transform;
            patch.position=Ground(x+Roll()*.54f-.27f,z+Roll()*.54f-.27f);
            patch.localRotation=Quaternion.Euler(0,Roll()*360,0);
            patch.localScale=Vector3.one*(.51f+.64f*Roll());
            groves.Add((patch,area,false));
        }

        Transform cascade,terrace,breadSign;

        void Trailhead()
        {
            // A removable waymark at the fork, never a building reservation.
            bool show=town.SoloJourney && !town.Road(-1,-2) && !town.Occupied(Town.StepArea(-1,-2));
            if(show && !breadSign)
            {
                breadSign=Root("Oven trail",-1,-2);
                breadSign.localRotation=Quaternion.Euler(0,45,0);
                Draw("Baker’s mark",Keep(new BuildingModel().BreadSign()),solidSurface,breadSign);
            }
            if(breadSign && breadSign.gameObject.activeSelf!=show) breadSign.gameObject.SetActive(show);
        }
        readonly Transform[] glints=new Transform[19];
        void UpdateHillLandscape(bool reduced)
        {
            if(!town.OpenMeadow) return;
            Trailhead();
            if(!terrace && town.Known(Town.HillX,Town.HillZ+2))
            {
                terrace=Root("Terrace approach",Town.HillX,Town.HillZ+2);
                Draw("Dry stone and steps",Keep(new BuildingModel().TerraceSteps()),solidSurface,terrace);
            }
            if(!town.Known(-8,-14)) return;
            if(!cascade)
            {
                cascade=Root("Spring above the pass",-8,-14);
                var rock=Draw("Granite and falling water",Keep(new BuildingModel().PassFalls()),solidSurface,cascade);
                props.Clear();
                props.SetFloat("_Hall",1);
                rock.SetPropertyBlock(props);
                Draw("High pasture",Keep(new BuildingModel().BakerRidge()),solidSurface,cascade).SetPropertyBlock(props);
                // Place windblown spruce on the actual ledges.
                void SpruceAt(float x,float y,float z,float scale)
                {
                    var spruce=Draw("Ridge fir",firs[Abs(RoundToInt(x*13))%3],solidSurface,cascade);
                    spruce.transform.localPosition=new Vector3(x,y-.16f,z);
                    spruce.transform.localScale=Vector3.one*scale;
                    props.Clear();
                    props.SetFloat("_Canopy",1);
                    spruce.SetPropertyBlock(props);
                }
                SpruceAt(-10.52f,1.98f,7.44f,.67f);
                SpruceAt(-8.57f,2.38f,7.45f,.85f);
                SpruceAt(-7.12f,2.65f,6.42f,.66f);
                SpruceAt(-5.96f,3.65f,5.7f,.72f);
                SpruceAt(-3.17f,1.18f,2.38f,.51f);
                SpruceAt(-4.22f,3.54f,4.35f,.86f);
                SpruceAt(-3.64f,3.54f,4.15f,.63f);
                SpruceAt(-1.9f,4.56f,4.74f,.79f);
                SpruceAt(1.7f,3.83f,4.8f,.72f);
                SpruceAt(4.44f,2.4f,2.16f,.92f);
                SpruceAt(5.02f,2.4f,2.53f,.51f);
                var mesh=Keep(new BuildingModel().WaterFoam());
                for(int i=0;i<glints.Length;i++)
                    glints[i]=Draw("White water",mesh,solidSurface,cascade).transform;
            }
            for(int i=0;i<glints.Length;i++)
            {
                var drop=glints[i];
                float t=Repeat((reduced ? 0 : clock)*(.85f+.14f*(i%3))+i*.38197f,1);
                int run=i%3;
                float down=t*t;
                drop.localPosition=BuildingModel.PassFlow(run,down,(i%7-3)*.072f)+new Vector3(0,.026f,-.027f);
                drop.localScale=new Vector3(.66f,.55f+1.6f*t,1f)*Sin(PI*t);
            }
        }
    }

    internal sealed partial class BuildingModel
    {
        internal Mesh FellPatch(int variant)
        {
            if(variant<3)
            {
                for(int i=0;i<4;i++)
                {
                    float scale=1-i*.20f;
                    var centre=new Vector3(i==0 ? 0 : .68f*Roll()-.34f,-.06f,i==0 ? 0 : .68f*Roll()-.34f);
                    var shape=new Vector3(.48f,.19f+.05f*variant,.3f)*scale;
                    var angle=Quaternion.Euler(4,variant*42+7*Roll(),-13);
                    Nodule(centre,shape,Weather(Dye(0x92949b)),angle,true);
                    if(i==0) Nodule(centre+new Vector3(-.08f,shape.y*.78f,.03f),
                        new Vector3(.31f,.066f,.18f),Dye(0x869649),angle,true);
                }
            }
            for(int i=0;i<(variant==3 ? 17 : 6);i++)
            {
                var a=new Vector3(.68f*Roll()-.34f,-.13f,.64f*Roll()-.32f);
                var b=a+new Vector3(.12f*Roll()-.06f,.26f+Roll()*.19f,.17f*Roll()-.085f);
                Beam(a,b,.027f,Weather(Dye(0x778437)));
                if(i%2==0) Beam(Vector3.Lerp(a,b,.82f),b,.047f,Weather(Dye(variant==3 ? 0xc07fb7 : 0xf1d596)));
            }
            return Join("Granite heath");
        }

        internal Mesh TerraceSteps()
        {
            for(int s=-1;s<=1;s+=2)
            for(int row=0;row<3;row++)
            {
                float x=.72f;
                while(x<2.39f)
                {
                    float span=Min(2.42f-x,.31f+.3f*Roll());
                    var c=new Vector3(s*(x+span*.5f),row*.116f-.075f,-.45f+.045f*Roll());
                    var size=new Vector3(span-.013f,.115f+.018f*Roll(),.25f+Roll()*.064f);
                    Board(c,size,Weather(Dye(row==2 ? 0xaaa18d : 0x8c8276)),Quaternion.Euler(0,7*Roll()-3,4*Roll()-2));
                    x+=span;
                }
            }
            for(int i=0;i<3;i++)
            {
                float width=.67f+.02f*i;
                for(int s=-1;s<=1;s+=2)
                    Board(new Vector3(s*(width+.027f)*.5f,.14f-.09f*i,-.29f-.3f*i),
                        new Vector3(width,.103f,.282f),Weather(Dye(i==1 ? 0x918672 : 0xb7ad94)),
                        Quaternion.Euler(0,4*Roll()-2,0));
            }
            for(int i=0;i<27;i++)
            {
                var a=new Vector3((i%2==0?1:-1)*(.79f+1.53f*Roll()),-.065f,-.64f-.22f*Roll());
                var b=a+new Vector3(.052f*Roll(),.19f+.15f*Roll(),.1f*Roll());
                Beam(a,b,.021f,Weather(Dye(0x80952e)));
                if(i%3==0) Nodule(b,Vector3.one*.034f,Dye(0xffedb5),true);
            }
            return Join("Stone terrace");
        }

        // Broken strata with a sloping cap, angled vertical joints and darker
        // undersides. Each rib is anchored to the bedrock, not stacked spheres.
        void Granite(float x,float top,float z,float width,float depth,float height,bool turf)
        {
            var origin=new Vector3(x,top,z);
            var stone=Color.Lerp(Dye(0x787581),Dye(0x9c988e),Roll());
            float pitch=.14f+.27f*Roll(), angle=(Roll()-.5f)*.65f;
            float joint=.19f+.33f*Roll(), skew=.17f*Roll();
            var rotation=Quaternion.Euler(0,angle*Rad2Deg,0);
            Vector3 Corner(int i,float y,float radius)
            {
                float a=i*PI/4+PI/8;
                float chip=Sin(3*a+angle*7);
                var point=rotation*new Vector3(Cos(a)*width,0,Sin(a)*depth)*radius*(1+chip*.085f);
                return origin+point+new Vector3(y*skew,y+point.x*pitch+.08f*chip*depth,0);
            }
            void Tri(Vector3 a,Vector3 b,Vector3 c,Color dye)
            {
                int n=vertices.Count;
                vertices.Add(a); vertices.Add(b); vertices.Add(c);
                colours.Add(dye); colours.Add(dye); colours.Add(dye);
                triangles.Add(n); triangles.Add(n+1); triangles.Add(n+2);
            }
            for(int i=0;i<8;i++)
            {
                var a=Corner(i,-height,1.18f);
                var b=Corner(i+1,-height,1.18f);
                var c=Corner(i,-.31f*depth,1);
                var d=Corner(i+1,-.31f*depth,1);
                var e=Corner(i,0,.79f);
                var f=Corner(i+1,0,.79f);
                var tint=Weather(stone);
                if(height>1.3f)
                {
                    float y=-height*joint;
                    var g=Corner(i,y-.22f,1.13f);
                    var h=Corner(i+1,y-.22f,1.13f);
                    var j=Corner(i,y-.055f,.93f);
                    var k=Corner(i+1,y-.055f,.93f);
                    Tri(a,g,b,tint*.76f);
                    Tri(b,g,h,tint*.93f);
                    Tri(g,j,h,tint*.78f);
                    Tri(h,j,k,tint*.81f);
                    Tri(j,c,k,tint*.88f);
                    Tri(k,c,d,tint);
                }
                else
                {
                    Tri(a,c,b,tint*.91f);
                    Tri(b,c,d,tint);
                }
                Tri(c,e,d,tint*1.07f);
                Tri(d,e,f,tint);
                Tri(origin,f,e,Weather(turf ? Dye(0x87963f) : stone));
            }
            if(!turf) return;
            for(int i=0;i<5;i++)
            {
                var p=Corner(i+3,-.05f,.68f);
                Nodule(p,new Vector3(width*.34f,.09f,depth*.29f),
                    Weather(Dye(0x788839)),Quaternion.Euler(0,0,pitch*Rad2Deg),true);
            }
            for(int i=0;i<17;i++)
            {
                var p=Corner(i%8,0,.29f+.47f*Roll());
                var q=p+new Vector3(.08f*Roll()-.04f,.074f+.17f*Roll(),.03f);
                Beam(p-Vector3.up*.03f,q,.024f,Weather(Dye(0x829537)));
                if(i%4==0) Beam(Vector3.Lerp(p,q,.6f),q,.039f,Weather(Dye(0xc288af)));
            }
        }

        internal static Vector3 PassFlow(int run,float down,float across)
        {
            float t=Sqrt(down);
            float swell=Sin(PI*t);
            across*=.86f+.36f*down;
            float surge=.08f*swell*Sin(17*across+run);
            return run switch {
                0=>new Vector3(.02f+across,3.27f-1.82f*down,3.33f-.98f*t+surge),
                1=>new Vector3(-.2f+across,1.51f-.99f*down,1.39f-.88f*t+surge),
                _=>new Vector3(.11f+across,.57f-1.12f*down,-.19f-.97f*t+surge)
            };
        }

        internal Mesh BreadSign()
        {
            Log(new(0,-.08f,0),new(0,1.33f,0),.071f,Bark,Pine);
            for(int j=0;j<2;j++)
            {
                float z=j==0 ? -.103f : .103f;
                Block(0,.99f,z,.99f,.41f,.085f,Heart);
                for(int i=0;i<8;i++)
                    Block(-.5f-i*.031f,.99f,z,.035f,.46f-i*.054f,.085f,Heart);
                Round(.03f,1,z*1.52f,.324f,.15f,.058f,Dye(0xefaa47));
                for(int i=-1;i<=1;i++)
                    Round(.03f+i*.119f,1.035f,z*2,.021f,.078f,.012f,Trim,-26);
                Round(.417f,1,z*1.5f,.023f,.023f,.016f,Iron);
            }
            return Join("Bread this way");
        }

        internal Mesh WaterFoam()
        {
            Nodule(Vector3.zero,new Vector3(.043f,.104f,.044f),Dye(0xc9f9ff),true);
            return Join("Sunlit spray");
        }

        // This continuation uses the same spring datum. Step down into the
        // turf roof on the left and into the cut directly above the terrace.
        internal Mesh BakerRidge()
        {
            Granite(-10.48f,1.98f,7.41f,1.04f,.93f,2.33f,true);
            Granite(-8.57f,2.38f,7.45f,1.54f,1.08f,2.7f,true);
            Granite(-6.48f,2.16f,7.53f,1.27f,.85f,2.27f,false);
            Granite(-5.18f,1.69f,7.46f,.81f,.99f,1.9f,true);
            Granite(-7.12f,2.65f,6.42f,.79f,.99f,2.85f,true);
            Granite(-5.96f,3.65f,5.7f,1.26f,1.53f,4.2f,true);
            Granite(-6.74f,2.36f,4.72f,.84f,1.29f,2.64f,false);
            Granite(-5.68f,2.95f,3.61f,.84f,1.13f,3.21f,false);
            Granite(-6.76f,1.26f,3.17f,.72f,1.24f,1.87f,true);
            Granite(-5.33f,1.84f,2.48f,1.01f,.67f,2.43f,true);
            Granite(-4.18f,1.48f,2.12f,1.04f,.81f,2.24f,false);
            Granite(-3.17f,1.18f,2.38f,.73f,.81f,1.85f,true);
            Granite(-2.28f,1.43f,2.17f,.73f,.73f,1.94f,false);
            // A ragged cap joins the soil face without covering the doorway.
            for(int i=0;i<19;i++)
            {
                float x=-6.93f+i*.239f;
                var c=new Vector3(x,.66f+.18f*Roll(),1.42f+.18f*Roll());
                Nodule(c,new Vector3(.34f,.31f,.42f),Weather(Dye(0x788736)),true);
                for(int j=0;j<4;j++)
                {
                    var p=c+new Vector3(Roll()*.31f,.1f,Roll()*.24f);
                    var tip=p+new Vector3(.08f,.23f+Roll()*.2f,.053f);
                    Beam(p,tip,.04f,Weather(Dye(0x719038)));
                    Beam(Vector3.Lerp(p,tip,.62f),tip,.05f,Weather(Dye(0xb579a5)));
                }
            }
            return Join("Heather ridge");
        }

        internal Mesh PassFalls()
        {
            // The spring cuts a channel between two buttresses. Upper and
            // lower ledges overlap all the way down to the valley floor.
            Granite(-4.1f,3.54f,4.35f,1.45f,1.17f,3.85f,true);
            Granite(-1.9f,4.56f,4.74f,1.4f,1.08f,4.38f,true);
            Granite(-.48f,3.96f,5.08f,.96f,.71f,3.44f,false);
            Granite(1.7f,3.83f,4.8f,1.61f,1.01f,3.7f,true);
            Granite(3.83f,3.27f,4.2f,1.37f,1.34f,4.5f,false);
            Granite(5.26f,2.17f,4.23f,1.02f,1.1f,4.1f,true);
            Granite(-4.5f,2.14f,3.45f,.85f,.81f,2.79f,false);
            Granite(-3.19f,2.68f,3.5f,1.11f,1.06f,3.66f,true);
            Granite(-1.95f,3.22f,3.38f,.76f,.9f,3.77f,false);
            Granite(1.43f,2.89f,3.42f,1.03f,.91f,3.52f,false);
            Granite(2.7f,2.17f,2.24f,1.14f,1.05f,3.33f,true);
            Granite(4.44f,2.4f,2.16f,1.46f,1.21f,4.01f,true);
            Granite(5.77f,.67f,2.25f,.7f,1.5f,2.64f,false);
            Granite(2.35f,1.39f,.79f,.84f,1.22f,2.11f,false);
            Granite(3.64f,.52f,.51f,1.12f,.81f,2.3f,true);
            Granite(5.29f,.07f,.45f,.89f,1,2.1f,false);
            // Broken scree follows the foot of the wall down into the meadow.
            for(int i=0;i<34;i++)
            {
                float x=i<13 ? -5.08f+i*.29f : 1.94f+(i-13)*.199f;
                float z=i<13 ? 2.91f : .03f;
                float y=i<13 ? .85f : .12f-(x-2)*.49f;
                float size=.24f+.43f*Roll();
                var rock=new Vector3(x,y-.23f*Roll(),z+.36f*Roll());
                Nodule(rock,new Vector3(size*.89f,size*1.52f,size),Weather(Dye(0x827d78)),true);
                if(i%3==0)
                    Nodule(rock+Vector3.up*size*1.15f,new Vector3(size*.67f,.14f,size*.61f),Dye(0x7d8c3f),true);
            }
            for(int i=0;i<3;i++)
            {
                var lip=PassFlow(i,0,0);
                Granite(lip.x,lip.y-.17f,lip.z+.56f,1.05f,.77f,1.98f,false);
                foreach(int side in new[]{-1,1})
                {
                    float rim=lip.y+.11f+.49f*Roll();
                    Granite(side*(1.02f+.13f*Roll()),rim,lip.z+.44f,.56f,1.1f,2.12f,i!=0);
                    Granite(side*(1+.11f*Roll()),rim-.57f,lip.z-.39f,.43f,.65f,1.76f,side==1);
                }
                Nodule(lip+new Vector3(0,-.095f,.46f),new Vector3(.89f,.132f,.8f),Dye(0x389399));
                for(int j=-7;j<=7;j++)
                {
                    float x=j*.065f;
                    var water=Weather(Dye(j%3==0 ? 0x96dcdd : 0x54aebf));
                    for(int step=0;step<6;step++)
                    {
                        float t=step/6f;
                        float next=t+1/6f;
                        Beam(PassFlow(i,t*t,x),PassFlow(i,next*next,x),.097f,water);
                    }
                    var end=PassFlow(i,1,x);
                    Nodule(end,new Vector3(.14f,.104f*Roll()+.05f,.19f),Weather(Dye(0xbde9ed)),true);
                }
            }
            Granite(0,-.73f,-1.47f,1.17f,.91f,.64f,false);
            Nodule(new Vector3(0,-.66f,-1.36f),new Vector3(1,.17f,.76f),Dye(0x37868f));
            for(int i=0;i<16;i++)
            {
                float x=Sin(i*.41f)*1.06f,z=Cos(i*.41f)*.74f-1.55f;
                Granite(x,-.56f+Roll()*.19f,z,.21f+.24f*Roll(),.25f,.84f,i%5==1);
            }
            return Join("Headwater and ledges");
        }
    }
}
