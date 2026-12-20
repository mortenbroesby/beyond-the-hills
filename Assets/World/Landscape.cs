using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        Texture2D paths;
        Material solidSurface;
        Mesh hall;
        readonly Mesh[] firs=new Mesh[3];
        // A blank texel border keeps clamp sampling outside the map empty.
        const int MapSide=Town.Width+3;
        readonly Color32[] mask = new Color32[MapSide*MapSide];
        // Ten steps of falloff beyond the playable edge, even at the last tile.
        const int Horizon=10, SightSide=n+1+2*Horizon;
        readonly Color32[] sight = new Color32[SightSide*SightSide];
        readonly float[] distance = new float[SightSide*SightSide];
        Texture2D knowledge;
        Material fog;
        MeshRenderer dusk;
        int seenRevision=-1;
        readonly List<(Transform root,GridFootprint area,bool tree)> groves = new List<(Transform,GridFootprint,bool)>();
        readonly List<Transform> houses = new List<Transform>();
        readonly List<int> stages = new List<int>();

        // Shared by the ground, tree mix and flowers. Slow changes in aspect
        // and moisture meet at irregular edges, with no tile boundaries.
        Color Habitat(float x,float z)
        {
            float warp=10*(PerlinNoise(21+x*.078f,35+z*.078f)-.5f);
            float wet=SmoothStep(1,0,InverseLerp(1.35f,5.3f,BankDistance(x,z)+warp*.28f));
            float spruce=SmoothStep(0,1,InverseLerp(3,14,z-x*.52f+warp))*(1-wet);
            float birch=SmoothStep(0,1,InverseLerp(3,14,-z+x*.38f-warp))*(1-wet);
            if(town.Definition.Shape==Relief.Terraces) spruce=Max(spruce,.8f*(1-wet)*Clamp01((Abs(z)-3)/3));
            if(town.Definition.Shape==Relief.Highland && x<7) birch=Max(birch,.7f*(1-wet));
            return new Color(spruce,birch,wet,1);
        }

        const int n=208;
        Mesh relief;
        int originX=int.MinValue,originZ;
        readonly Vector3[] vertices=new Vector3[(n+1)*(n+1)];
        readonly Color32[] habitats=new Color32[(n+1)*(n+1)];
        readonly Vector2[] coast=new Vector2[(n+1)*(n+1)];
        readonly Vector2[] channel=new Vector2[(n+1)*(n+1)];

        float BankDistance(float x,float z)
        {
            int row=RoundToInt(z);
            return Min(town.SeaDistance(RoundToInt(x),row),Abs(x-town.RiverX(row))-town.HalfWidth(row));
        }

        // All three passes share this moving window and world-space samples.
        void StreamLandscape()
        {
            int x=RoundToInt(Centre.x/24)*24, z=RoundToInt(Centre.y/24)*24;
            if(x==originX && z==originZ) return;
            const int side=n+1;
            // Each retained sample comes from (i+dx,j+dz) in the old window.
            // Copy rows toward the vacated edge so no unread row is overwritten.
            int dx=originX==int.MinValue ? side : x-originX;
            int dz=originZ==int.MinValue ? side : z-originZ;
            int width=Max(0,side-Abs(dx)), left=Max(0,-dx);
            for(int r=0;r<side;r++)
            {
                int j=dz<0 ? n-r : r, oldRow=j+dz;
                int row=z+j-n/2;
                var section=new Vector2(town.RiverX(row),town.HalfWidth(row));
                if(width>0 && oldRow>=0 && oldRow<side)
                {
                    int dst=j*side+left, src=oldRow*side+left+dx;
                    System.Array.Copy(vertices,src,vertices,dst,width);
                    System.Array.Copy(habitats,src,habitats,dst,width);
                    System.Array.Copy(channel,src,channel,dst,width);
                    System.Array.Copy(coast,src,coast,dst,width);
                    Sample(0,left);
                    Sample(left+width,side);
                }
                else Sample(0,side);

                void Sample(int first,int end)
                {
                    for(int i=first;i<end;i++)
                    {
                        int k=j*side+i, col=x+i-n/2;
                        vertices[k]=Ground(col,row);
                        habitats[k]=Habitat(col,row);
                        channel[k]=section;
                        coast[k]=new Vector2(town.SeaDistance(col,row),0);
                    }
                }
            }
            originX=x;
            originZ=z;
            relief.vertices=vertices;
            relief.colors32=habitats;
            relief.uv=channel;
            relief.uv2=coast;
            relief.RecalculateBounds();
            relief.RecalculateNormals();
            var centre=new Vector4(x,z,0,0);
            fog.SetVector("_Origin",centre);
            dusk.sharedMaterial.SetVector("_Origin",centre);
            paint.SetVector("_Origin",centre);
            solidSurface.SetVector("_Origin",centre);
            seenRevision=-1;
        }

        void Landscape()
        {
            var indices = new int[n*n*6];
            for (int j=0; j<n; j++)
                for (int i=0; i<n; i++)
                {
                    int k=j*(n+1)+i;
                    int t=(j*n+i)*6;
                    indices[t]=k; indices[t+1]=k+1; indices[t+2]=k+n+1;
                    indices[t+3]=k+1; indices[t+4]=k+n+2; indices[t+5]=k+n+1;
                }
            var mesh=relief=Keep(new Mesh { vertices=vertices, triangles=indices });
            paths=Keep(new Texture2D(MapSide,MapSide,TextureFormat.RGBA32,false,true) {wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Point});
            paths.SetPixels32(mask);
            paths.Apply();
            terrain.mainTexture=sheets["Grass"];
            terrain.SetTexture("_Clover",sheets["Clover"]);
            terrain.SetTexture("_Routes",paths);
            Draw("Meadow and stream",mesh,terrain);
            knowledge=Keep(new Texture2D(SightSide,SightSide,TextureFormat.RGBA32,false,true)
                {wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear});
            fog=Keep(new Material(Resources.Load<Shader>("Mist")));
            fog.mainTexture=knowledge;
            paint.SetTexture("_Survey",knowledge);
            solidSurface=Keep(new Material(Resources.Load<Shader>("ValleySolid")));
            solidSurface.SetTexture("_Survey",knowledge);
            hall=Keep(new BuildingModel().Hall());
            for(int i=0;i<firs.Length;i++) firs[i]=Keep(FirModel.Build(325+i));
            Draw("Unexplored valley",mesh,fog);
            // Tint the rendered valley after its upright paintings, before the HUD.
            var evening=Keep(new Material(fog) {renderQueue=3990});
            dusk=Draw("Evening light",mesh,evening);
        }

        readonly HashSet<Vector2Int> planted=new();
        // Keep at most 192 roots within two window shifts of the mesh.
        // Roots remain children of this world and never cross a restart.
        const int GroveLimit=192;
        readonly Dictionary<Vector2Int,(Transform root,GridFootprint area,bool tree)> parked=new();
        readonly List<Vector2Int> expired=new();

        bool Nearby(Vector2Int cell) =>
            Abs(cell.x-originX)<=n/2+48 && Abs(cell.y-originZ)<=n/2+48;

        void Woodland(bool moved,int left,int bottom,int right,int top)
        {
            // Exploration only adds cells. Eviction is needed only after a move.
            if(moved)
            {
                expired.Clear();
                foreach(var cell in parked.Keys)
                    if(!Nearby(cell)) expired.Add(cell);
                foreach(var cell in expired)
                {
                    Destroy(parked[cell].root.gameObject);
                    parked.Remove(cell);
                }
                for(int i=groves.Count-1;i>=0;i--)
                {
                    var grove=groves[i];
                    var cell=new Vector2Int(Town.Parent(grove.area.GX),Town.Parent(grove.area.GZ));
                    if(Abs(cell.x-originX)<=n/2 && Abs(cell.y-originZ)<=n/2) continue;
                    // Reeds depend on current bridge work. Only reuse dry land.
                    if(parked.Count<GroveLimit && Nearby(cell) && BankDistance(cell.x,cell.y)>=1.5f)
                    {
                        grove.root.gameObject.SetActive(false);
                        parked.Add(cell,grove);
                    }
                    else Destroy(grove.root.gameObject);
                    groves.RemoveAt(i);
                }
                planted.RemoveWhere(p=>Abs(p.x-originX)>n/2 || Abs(p.y-originZ)>n/2);
            }

            // Reuse the unswept mask. The extra fog border is outside the mesh.
            right=Min(right,Horizon+n);
            top=Min(top,Horizon+n);
            for(int j=Max(bottom,Horizon);j<=top;j++)
            for(int i=Max(left,Horizon);i<=right;i++)
            {
                if(distance[j*SightSide+i]<0) continue;
                int x=originX+i-SightSide/2,z=originZ+j-SightSide/2;
                var cell=new Vector2Int(x,z);
                if(!planted.Add(cell)) continue;
                // RefreshGroves applies current occupancy before rendering.
                if(parked.Remove(cell,out var grove)) groves.Add(grove);
                else Populate(x,z);
            }
        }

        void Populate(int col,int row)
        {
            if(Abs(col-town.PostX)<=2 && Abs(row-Town.PostZ)<=2) return;
            for(int i=0;i<Town.LeadCount;i++)
            {
                var clue=town.Lead(i);
                if(Abs(col-clue.X)<=2 && Abs(row-clue.Z)<=2) return;
            }
            var random=new System.Random(391+71*(int)town.Map+col*7919+row*104729);
            float Roll() => (float)random.NextDouble();
            if(town.Bank(col,row)) { Reeds(random,col,row); return; }
            if(BankDistance(col,row)<1.5f || col*col+row*row<18) return;
            var area=Town.StepArea(col,row);
            float x=col,z=row;
            float stand=PerlinNoise(18+x*.092f,23+z*.092f);
            float thicket=PerlinNoise(47+x*.31f,16+z*.31f);
            float density=SmoothStep(.04f,1,(stand*.77f+thicket*.23f-.29f)*2.65f);
            var habitat=Habitat(x,z);
            density=Lerp(density,.93f,habitat.r*.68f);
            density*=1-.4f*habitat.b;
            // Keep the centre open, then blend into the existing forest.
            // Harvestable firs are separate plots and remain at the camp.
            density*=SmoothStep(0,1,InverseLerp(7,15,Sqrt(x*x+z*z)));
            if(Roll()>.48f*density || town.Rise(col,row)>30)
            {
                if(Roll()<.21f)
                {
                    int tile=town.Rise(col,row)>22 ? 10 : random.Next(8,12);
                    var patch=Detail(tile,x+.5f*Roll()-.25f,z+.5f*Roll()-.25f,.48f);
                    groves.Add((patch,area,false));
                }
                return;
            }
            float width=(2+Roll())*Width*(1.46f+.32f*Roll());
            float mix=Lerp(.18f+.53f*thicket,.93f,habitat.r);
            int species=Roll()<Lerp(mix,.08f,habitat.g+.76f*habitat.b) ? 5 : 4;
            width*=1+habitat.r*.12f;
            var tree=species==5 && x*x+z*z<144 ? Fir(x,z,width/1.48f) :
                Place("Nordic",species,x,z,width,width*.36f);
            groves.Add((tree,area,true));
        }

        void RefreshGroves()
        {
            foreach(var (root,area,tree) in groves)
            {
                int x=Town.Parent(area.GX),z=Town.Parent(area.GZ);
                bool approach=(town.Bridges.Contains(z) || town.BridgeBuilder?.PickupZ==z) && Abs(x-town.RiverX(z))<=2;
                bool show=!approach && (town.Bank(x,z) || !town.Occupied(area));
                // The camera looks along (+x,-z). Check the ground behind the
                // trunk too, so a crown cannot cover a path, yard or garden.
                if(tree)
                {
                    // A tall spruce projects up to three trunk widths along
                    // each map axis. Widen the upper checks for the branches.
                    for(int offset=1; show && offset<=area.Width*3;offset+=2)
                        show=!town.Occupied(new GridFootprint(area.GX+offset-1,area.GZ-offset-1,area.Width+2,area.Height+2));
                }
                root.gameObject.SetActive(show);
            }
        }

        int lastRevision=-1;
        void Roads()
        {
            if(lastRevision==town.MapRevision) return;
            lastRevision=town.MapRevision;
            bool dirty=false;
            for (int z=-Town.Radius;z<=Town.MaxCoord;z++)
                for (int x=-Town.Radius;x<=Town.MaxCoord;x++)
                {
                    int k=x+MapSide/2+(z+MapSide/2)*MapSide;
                    byte built=(byte)town.RoadEdges(x,z);
                    if(mask[k].g==built) continue;
                    roadChanged=true;
                    mask[k]=new Color32(0,built,0,255);
                    dirty=true;
                }
            if (!dirty) return;
            paths.SetPixels32(mask);
            paths.Apply();
        }

        void Discovery()
        {
            float night=Clamp01(Min((town.DayTick-3000)/800f,(Town.DaySeconds*20-town.DayTick)/360f));
            dusk.enabled=night>0;
            if(dusk.enabled) dusk.sharedMaterial.SetFloat("_Evening",night);
            solidSurface.SetFloat("_Lamps",night);
            // The sun is highest around noon. Keep the contact shade at night.
            float low=Abs(Clamp01(town.DayTick/(float)Town.SupperTick)*2-1);
            var sun=new Vector4(.32f+.27f*low,.46f+.26f*low,.32f*(1-.82f*night),0);
            shade.SetVector("_Sun",sun);
            solidSurface.SetVector("_Sun",sun);
            fog.SetFloat("_Clock",clock);
            if(seenRevision==town.DiscoveryRevision) return;
            bool moved=seenRevision<0;
            seenRevision=town.DiscoveryRevision;
            roadChanged=true;

            // Both fog and woodland need the same explored cells.
            int left=SightSide,bottom=SightSide,right=-1,top=-1;
            for(int z=0;z<SightSide;z++)
            for(int x=0;x<SightSide;x++)
            {
                bool known=town.Known(originX+x-SightSide/2,originZ+z-SightSide/2);
                distance[z*SightSide+x]=known ? Horizon : -Horizon;
                if(!known) continue;
                left=Min(left,x);
                right=Max(right,x);
                bottom=Min(bottom,z);
                top=z;
            }
            BeginWoodlandSample();
            Woodland(moved,left,bottom,right,top);
            EndWoodlandSample();

            // Every chamfer step costs at least one. Beyond this margin an
            // unknown pixel stays at -Horizon, including after a camera jump.
            System.Array.Fill(sight,new Color32(0,0,0,255));
            if(right>=0)
            {
                left=Max(0,left-Horizon);
                right=Min(SightSide-1,right+Horizon);
                bottom=Max(0,bottom-Horizon);
                top=Min(SightSide-1,top+Horizon);
                Sweep(1,left,bottom,right,top);
                Sweep(-1,left,bottom,right,top);
                for(int z=bottom;z<=top;z++)
                for(int x=left;x<=right;x++)
                {
                    int i=z*SightSide+x;
                    sight[i]=new Color32((byte)RoundToInt(127.5f*(1+distance[i]/Horizon)),0,0,255);
                }
            }
            knowledge.SetPixels32(sight);
            knowledge.Apply(false);
        }

        void Sweep(int step,int left,int bottom,int right,int top)
        {
            // Keep the outside ring fixed, as in the full texture pass.
            left=Max(1,left);
            bottom=Max(1,bottom);
            right=Min(SightSide-2,right);
            top=Min(SightSide-2,top);
            for(int z=step>0 ? bottom : top;z>=bottom && z<=top;z+=step)
            for(int x=step>0 ? left : right;x>=left && x<=right;x+=step)
            {
                int i=z*SightSide+x;
                float sign=Sign(distance[i]);
                int row=i-step*SightSide;
                float Across(int j,float cost) => sign*distance[j]<0 ? cost*.5f : sign*distance[j]+cost;
                float straight=Min(Across(i-step,1),Across(row,1));
                float corner=Min(Across(row-1,1.414f),Across(row+1,1.414f));
                distance[i]=sign*Min(Abs(distance[i]),Min(straight,corner));
            }
        }

        readonly Mesh[] decks=new Mesh[4];
        int spans,deckStage=-1,workRow;
        Transform bridgeWork;

        Transform Span(string label,int z,int stage)
        {
            if(!decks[stage]) decks[stage]=Keep(BridgeModel.Build(stage));
            var root=Root(label,town.RiverX(z),z);
            Draw("Timber crossing",decks[stage],solidSurface,root);
            if(town.RiverX(0)<0) root.localRotation=Quaternion.Euler(0,180,0);
            return root;
        }

        void Crossings()
        {
            if(spans<town.Bridges.Count) RefreshGroves();
            while(spans<town.Bridges.Count) Span("Bridge",town.Bridges[spans++],3);
            var worker=town.BridgeBuilder;
            int stage=worker==null || worker.Timer==Town.BridgeTicks ? -1 : (Town.BridgeTicks-worker.Timer)*3/Town.BridgeTicks;
            if(stage==deckStage && (stage<0 || workRow==worker.PickupZ)) return;
            if(bridgeWork) Destroy(bridgeWork.gameObject);
            if(stage<0 || deckStage<0) RefreshGroves();
            deckStage=stage;
            if(stage>=0) bridgeWork=Span("Bridge works",workRow=worker.PickupZ,stage);
        }

        public void PreviewBridge(int z,bool valid)
        {
            GuideArea(new GridFootprint((town.RiverX(z)-2)*Town.Subdivisions,z*Town.Subdivisions,
                5*Town.Subdivisions,Town.Subdivisions),valid);
        }

        public static int CottageStyle(int x,int z) => (x+z)&1;

        // A square parcel projects to its diagonal at the fixed isometric bearing.
        public static float BuildingWidth(Kind kind) => Town.Parcel*Sqrt(2)*(kind switch {
            Kind.Hall => .96f, Kind.Woodcutter => .69f, Kind.Sawmill => .84f,
            Kind.Quarry => .80f, Kind.Farm => .79f, Kind.Windmill => .8f,
            Kind.Bakery => .79f, Kind.Cottage => .62f, _ => .8f
        });

        Transform Fir(float x,float z,float scale)
        {
            var root=Root("Fir",x,z);
            int hash=Abs(RoundToInt(x*73+z*131));
            var branches=Draw("Boughs",firs[hash%firs.Length],solidSurface,root);
            props.Clear();
            props.SetFloat("_Canopy",1);
            branches.SetPropertyBlock(props);
            branches.transform.localScale=new Vector3(1,.9f+.038f*(hash%7),1);
            branches.transform.localRotation=Quaternion.Euler(0,hash%360,0);
            Shadow(root,.83f);
            root.localScale=Vector3.one*scale;
            return root;
        }

        Transform Hall(int x,int z)
        {
            var root=Root("Hall",x,z);
            var walls=Draw("Timber hall",hall,solidSurface,root);
            props.Clear();
            props.SetFloat("_Hall",1);
            walls.SetPropertyBlock(props);
            var contact=Shadow(root,2.38f);
            contact.transform.localPosition+=new Vector3(.24f,0,.68f);
            return root;
        }

        readonly List<float> cranks=new();

        void RunMills(float dt)
        {
            if(dt<=0) return;
            for(int i=0;i<town.Sites.Count;i++)
            {
                var mill=town.Sites[i];
                if(!mill.Complete || mill.Suspended ||
                    (mill.Kind!=Kind.Sawmill && mill.Kind!=Kind.Windmill)) continue;
                bool cutting=mill.Kind==Kind.Sawmill;
                bool working=false;
                foreach(var worker in town.Workers)
                    if(worker.SiteIndex==i && worker.Task==Work.Processing &&
                        worker.Product==(cutting ? Good.Plank : Good.Flour))
                    {
                        working=true;
                        break;
                    }
                var house=houses[i];
                if(!cutting)
                {
                    if(working) house.Find("Sails").Rotate(0,0,-38*dt);
                    continue;
                }
                var wheel=house.Find("Waterwheel");
                if(wheel) wheel.Rotate(30*dt,0,0);
                if(!working) continue;
                // Keep the crank phase per mill. It holds its last stroke between orders.
                var blade=house.Find("Blade");
                float phase=Repeat(cranks[i]+dt*2,1);
                cranks[i]=phase;
                float stroke=Sin(phase*2*PI);
                blade.localPosition=new Vector3(0,.965f+.123f*stroke,.04f);
                if(!wheel) house.Find("Treadle").localRotation=Quaternion.Euler(12*stroke,0,0);
            }
        }

        void Buildings()
        {
            bool changes=houses.Count!=town.Sites.Count;
            while (houses.Count>town.Sites.Count)
            {
                int last=houses.Count-1;
                houses[last].gameObject.SetActive(false);
                Destroy(houses[last].gameObject);
                houses.RemoveAt(last);
                stages.RemoveAt(last);
                cranks.RemoveAt(last);
            }
            for (int i=0;i<town.Sites.Count;i++)
            {
                var site=town.Sites[i];
                int stage=site.Stage;
                int x=site.X,z=site.Z;
                // The front apron can be shared with a road. Refresh its
                // ornaments when either side becomes a route.
                int key=stage+8*((int)site.Kind&7);
                if(site.Kind==Kind.School) key|=1<<20;
                if(site.Kind==Kind.Warehouse) key|=1<<18;
                bool crates=i==0 && (!site.Complete || town.Overflow>0);
                if(crates) key|=1<<19;
                if(site.Kind==Kind.Fishery) key|=1<<17;
                if (RouteAt(x-1,z+1)) key|=64;
                if (RouteAt(x+1,z+1)) key|=128;
                if (!site.Complete && site.Planks>0) key|=256;
                if (!site.Complete && site.Stones>0) key|=512;
                if(site.Kind==Kind.Farm && site.Complete)
                    key|=(FieldStage(site.Beds[0])<<10) | (FieldStage(site.Beds[1])<<13);
                if (i<houses.Count)
                {
                    if (stages[i]==key && houses[i].position==Ground(x,z)) continue;
                    houses[i].gameObject.SetActive(false);
                    Destroy(houses[i].gameObject);
                }
                else { houses.Add(null); stages.Add(-1); cranks.Add(0); }
                changes=true;
                stages[i]=key;
                houses[i]=Structure(site.Kind,x,z,stage);
                cranks[i]=0;
                Outfit(houses[i],site);
                if(site.Kind==Kind.School && site.Complete)
                {
                    if(!lanternMesh) lanternMesh=Keep(new BuildingModel().StudyLantern());
                    var lamp=Draw("Study lantern",lanternMesh,solidSurface,houses[i]);
                    lamp.transform.localPosition=BuildingModel.SchoolLight;
                    schoolLamp=lamp.gameObject;
                }
                if(i==0)
                {
                    if(!chestMesh) chestMesh=Keep(new BuildingModel().PersonalChest());
                    chest=Draw("Personal chest",chestMesh,solidSurface,houses[i]).transform;
                    chest.localPosition=new Vector3(-1.02f,0,-.96f);
                }
                if(crates)
                {
                    if(!crateMesh) crateMesh=Keep(new BuildingModel().SupplyCrates());
                    var stack=Draw("Crates",crateMesh,solidSurface,houses[i]);
                    if(stage==0) stack.transform.localPosition=new Vector3(-.6f,0,.3f);
                    else
                    {
                        stack.transform.localPosition=new Vector3(1.46f,0,.08f);
                        stack.transform.localRotation=Quaternion.Euler(0,-90,0);
                    }
                }
            }
            if(schoolLamp) schoolLamp.SetActive(town.ScholarPresent);
            if (changes || roadChanged)
            {
                RefreshGroves();
                roadChanged=false;
            }
        }
        Mesh crateMesh,chestMesh,lanternMesh;
        GameObject schoolLamp;
        Transform chest;

        public Vector2 ChestPoint => View.WorldToScreenPoint(chest.position+Vector3.up*.25f);

        public bool PicksChest(Vector2 point,float scale)
        {
            // The chest is at the front left corner. Only the opposite diagonal hides it.
            if(!chest || !chest.gameObject.activeInHierarchy) return false;
            var direction=View.transform.forward;
            if(direction.z<0 && direction.x<0 && town.HallReady) return false;
            float pixels=Screen.height/(2*Size);
            return pixels>=30*scale && Vector2.Distance(point,ChestPoint)<=Max(21*scale,.41f*pixels);
        }
        bool roadChanged;
    }
}
