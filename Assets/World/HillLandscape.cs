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
            CragSurface(patch.GetComponent<MeshRenderer>());
            patch.position=Ground(x+Roll()*.54f-.27f,z+Roll()*.54f-.27f);
            patch.localRotation=Quaternion.Euler(0,Roll()*360,0);
            patch.localScale=Vector3.one*(.51f+.64f*Roll());
            groves.Add((patch,area,false));
        }

        // The meadow does not write depth. Clip only the buried portion of
        // fixed ledges against the actual triangulated ground. Leave the
        // moving, reusable heath patches in their own local coordinates.
        Mesh FitLedge(Mesh mesh,Transform root)
        {
            var points=mesh.vertices;
            var ground=new Vector2[points.Length];
            for(int i=0;i<points.Length;i++)
            {
                var p=points[i]+root.position;
                ground[i]=new Vector2(p.y-Height(p.x,-p.z,true),1);
            }
            mesh.uv3=ground;
            return Keep(mesh);
        }

        void CragSurface(MeshRenderer surface)
        {
            props.Clear();
            props.SetFloat("_Hall",1);
            props.SetFloat("_Crag",1);
            surface.SetPropertyBlock(props);
        }

        Texture2D ridgeGrass,ridgeClover;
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
            // The browser streams the larger meadow sheets after startup.
            if(ridgeGrass!=sheets["Grass"] || ridgeClover!=sheets["Clover"])
            {
                ridgeGrass=sheets["Grass"];
                ridgeClover=sheets["Clover"];
                solidSurface.SetTexture("_RidgeGrass",ridgeGrass);
                solidSurface.SetTexture("_RidgeClover",ridgeClover);
            }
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
                var rock=Draw("Granite and falling water",FitLedge(new BuildingModel().PassFalls(),cascade),solidSurface,cascade);
                CragSurface(rock);
                CragSurface(Draw("High pasture",FitLedge(new BuildingModel().BakerRidge(),cascade),solidSurface,cascade));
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
                SpruceAt(-10.49f,1.31f,7.44f,.69f);
                SpruceAt(-9.57f,1.71f,7.45f,.85f);
                SpruceAt(-7.12f,1.87f,7.28f,.61f);
                SpruceAt(-6.07f,1.31f,4.88f,.88f);
                SpruceAt(-5.48f,1.32f,4.69f,.64f);
                SpruceAt(-4.43f,.23f,2.13f,.61f);
                SpruceAt(-3.69f,1.57f,4.18f,.89f);
                SpruceAt(-2.19f,1.95f,4.02f,.77f);
                SpruceAt(1.48f,1.62f,4.19f,.86f);
                SpruceAt(2.07f,1.57f,4.28f,.63f);
                SpruceAt(3.83f,.83f,1.73f,.78f);
                SpruceAt(4.29f,.74f,1.47f,.51f);
                var mesh=Keep(new BuildingModel().WaterFoam());
                for(int i=0;i<glints.Length;i++)
                    glints[i]=Draw("White water",mesh,solidSurface,cascade).transform;
            }
            for(int i=0;i<glints.Length;i++)
            {
                var drop=glints[i];
                float t=Repeat((reduced ? 0 : clock)*(.85f+.14f*(i%3))+i*.38197f,1);
                int run=i%2;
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
                Slab(new(0,.084f+variant*.045f,0),.44f,.24f,.49f,variant*42,true);
                for(int i=0;i<5;i++)
                {
                    float scale=.12f+.21f*Roll();
                    Slab(new(.58f*Roll()-.29f,.062f,.56f*Roll()-.28f),scale,scale*.72f,.24f,Roll()*190,false);
                }
            }
            for(int i=0;i<(variant==3 ? 5 : 2);i++)
            {
                var a=new Vector3(.58f*Roll()-.29f,-.044f,.53f*Roll()-.265f);
                Tuft(a,.21f+.16f*Roll(),variant==3);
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

        internal static Vector3 PassFlow(int run,float down,float across)
        {
            float t=Sqrt(down);
            float swell=Sin(PI*t);
            across*=.86f+.36f*down;
            float surge=.08f*swell*Sin(17*across+run);
            return run==0
                ? new Vector3(.06f+across,1.91f-.86f*down,3.54f-1.23f*t+surge)
                : new Vector3(-.14f+across,1.08f-1.64f*down,1.65f-2.59f*t+surge);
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

        // Local datum is the middle of the falls. The western spur runs
        // down to the oven roof, then turns back towards the cabin shelf.
        internal Mesh BakerRidge()
        {
            Scarp(true,
                (-11.45f,6.45f,8.35f,.34f,-.58f),(-10.52f,6.18f,8.4f,1.31f,-.58f),
                (-9.12f,6.28f,8.42f,1.79f,-.48f),(-7.48f,6.05f,8.42f,1.92f,-.48f),
                (-6.36f,5.51f,8.29f,1.71f,-.21f),(-5.07f,5.21f,8.23f,1.58f,.23f),
                (-4.65f,5.39f,8.22f,1.37f,.37f));
            Scarp(true,
                (-7.62f,4.11f,6.53f,.69f,-.64f),(-6.61f,2.54f,6.82f,1.28f,-.83f),
                (-5.85f,2.28f,6.85f,1.38f,-.81f),(-4.52f,2.03f,5.41f,1.25f,-.73f),
                (-3.26f,1.81f,5.17f,1.13f,-.54f),(-1.75f,1.69f,5.12f,.81f,-.54f));
            Scarp(true,
                (-7.06f,1.22f,3.42f,-.81f,-1.32f),(-6.54f,.95f,3.3f,-.19f,-1.24f),
                (-5.58f,.77f,3.03f,.23f,-1.22f),(-3.62f,1.14f,3.02f,.31f,-1.32f),
                (-2.74f,1.08f,2.93f,-.02f,-1.28f));
            return Join("Oven ridge and heather terraces");
        }

        internal Mesh PassFalls()
        {
            // Low grass-covered steps flank the spring. The saddle opens
            // towards the pool, following the slope of the playable land.
            Scarp(true,
                (-5.42f,3.26f,5.42f,1.35f,.23f),(-3.76f,2.4f,5.45f,1.53f,.23f),
                (-2.21f,2.24f,5.46f,1.99f,.38f),(-1.59f,2.42f,5.46f,2.08f,.58f),
                (-.81f,3.65f,5.46f,2.06f,1.19f),(.13f,4.11f,5.46f,1.91f,1.56f),
                (1.43f,2.67f,5.46f,1.64f,.72f),(2.57f,2.35f,5.46f,1.55f,.43f),
                (4.38f,2.03f,5.38f,1.12f,-.34f),(5.77f,1.64f,5.38f,.62f,-.61f),
                (6.34f,2.04f,5.37f,.07f,-.78f));
            Scarp(true,
                (1.05f,.04f,3.43f,.77f,-.55f),(2.28f,-.32f,3.81f,.94f,-.56f),
                (3.99f,-.39f,4.04f,.86f,-.68f),(4.57f,-.17f,4.05f,.63f,-.62f),
                (5.96f,-.14f,3.88f,.14f,-.85f),(6.33f,.08f,3.57f,-.21f,-.91f));
            // The broken walls hug the stream, leaving the full chute visible.
            for(int i=0;i<2;i++)
            {
                var lip=PassFlow(i,0,0);
                Slab(lip+new Vector3(0,-.224f,.54f),1.02f,.8f,1.63f,2,false);
                for(int side=-1;side<=1;side+=2)
                {
                    float x=lip.x+side*1.04f;
                    float rim=lip.y+.11f+.18f*Roll();
                    for(int j=0;j<4;j++)
                    {
                        var p=new Vector3(x+.09f*Roll(),rim-.34f*j,lip.z+.59f-.53f*j);
                        Slab(p,.58f,.75f,1.52f,Roll()*27-11,j%3!=2);
                        if(j%2==0) Tuft(p,.31f,i==0);
                    }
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
            // The still water has a narrow band of shallows and a rocky
            // outer bank underneath, so the downhill edge never floats.
            var centre=new Vector3(-.04f,-.534f,-1.53f);
            Vector3 Shore(int i)
            {
                float a=(i%26)*PI/13;
                float r=.95f+.071f*Sin(3*a)+.043f*Cos(7*a);
                return new Vector3(Sin(a)*1.27f,0,Cos(a)*1.04f)*r;
            }
            for(int i=0;i<26;i++)
            {
                var a=Shore(i);
                var b=Shore(i+1);
                var depth=Vector3.up*.62f;
                var p=centre+a*.84f;
                var q=centre+b*.84f;
                Facet(centre,p,q,Dye(0x398794));
                var shallow=Weather(Dye(0x529e9d));
                Facet(p,centre+a,q,shallow);
                Facet(q,centre+a,centre+b,shallow);
                Facet(centre+a,centre+a*1.18f-depth,centre+b,LedgeGrass);
                Facet(centre+b,centre+a*1.18f-depth,centre+b*1.18f-depth,LedgeGrass);
                if(i<2 || i==25 || i%4==0) continue;
                var rock=centre+a+Vector3.up*(.046f+.096f*Roll());
                Slab(rock,.16f+.15f*Roll(),.22f,.54f,Roll()*77,i%3!=1);
                if(i%3==0) Tuft(rock,.19f,false);
            }
            return Join("Headwater and ledges");
        }
    }
}
