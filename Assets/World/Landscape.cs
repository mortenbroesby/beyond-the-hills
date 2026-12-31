using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        Texture2D paths;
        Material solidSurface,ovenPlaster;
        Mesh hall;
        Mesh HallMesh => hall ? hall : hall=Keep(new BuildingModel().Hall());
        readonly Mesh[] firs=new Mesh[3];
        // A blank texel border keeps clamp sampling outside the map empty.
        const int MapSide=Town.Width+3;
        readonly Color32[] mask = new Color32[MapSide*MapSide];
        // Ten steps of falloff beyond the playable edge, even at the last tile.
        const int Horizon=10, SightSide=n+1+2*Horizon;
        readonly Color32[] sight = new Color32[SightSide*SightSide];
        readonly float[] distance = new float[SightSide*SightSide];
        Texture2D knowledge;
        Material fog,weatherSurface;
        MeshRenderer precipitation;
        Material[] outdoors;
        int seenRevision=-1;
        readonly List<(Transform root,GridFootprint area,bool tree)> groves = new List<(Transform,GridFootprint,bool)>();
        readonly List<Transform> houses = new List<Transform>();
        readonly List<(int stage,(Site site,int key,CropSquare[] field,(int colour,bool shared) household) appearance)> stages = new();
        readonly List<FieldView> fields=new();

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

        float BankDistance(float x,float z)
        {
            int row=RoundToInt(z);
            return Min(town.SeaDistance(RoundToInt(x),row),town.RiverDistance(RoundToInt(x),row));
        }

        // All three passes share this moving window and world-space samples.
        void StreamLandscape()
        {
            if(town.Hillside && (landRevision!=town.LandRevision || classic!=lastClassic))
                RebuildHighlands();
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
                if(width>0 && oldRow>=0 && oldRow<side)
                {
                    int dst=j*side+left, src=oldRow*side+left+dx;
                    System.Array.Copy(vertices,src,vertices,dst,width);
                    System.Array.Copy(habitats,src,habitats,dst,width);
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
                        // Store light in habitat alpha. On the ridge, use the whole
                        // hillside grade so individual height steps cast no stripes.
                        if(town.Hillside && !InUplands(col,row)) habitats[k].a=128;
                        else if(town.Hillside)
                        {
                            int east=town.Rise(col+2,row)-town.Rise(col-2,row);
                            int south=town.Rise(col,row+2)-town.Rise(col,row-2);
                            habitats[k].a=(byte)Clamp(128+6*east+10*south,48,208);
                        }
                        // The spare shore coordinate measures distance from the
                        // spine. Keep its sunlit edge continuous between grid heights.
                        float offset=!town.Hillside ? 0 : RidgeOffset(col,row);
                        coast[k]=new Vector2(town.SeaDistance(col,row),offset);
                    }
                }
            }
            originX=x;
            originZ=z;
            ShapeLandscape(dx,dz);
            relief.RecalculateBounds();
            relief.RecalculateNormals();
            var centre=new Vector4(x,z,0,0);
            fog.SetVector("_Origin",centre);
            weatherSurface.SetVector("_Origin",centre);
            paint.SetVector("_Origin",centre);
            solidSurface.SetVector("_Origin",centre);
            plantSurface.SetVector("_Origin",centre);
            ovenPlaster.SetVector("_Origin",centre);
            seenRevision=-1;
        }

        internal void SetGroundArt(string key,Texture2D sheet)
        {
            sheets[key]=sheet;
            if(key=="Grass") terrain.mainTexture=sheet;
            else terrain.SetTexture("_Clover",sheet);
        }

        void Landscape()
        {
            var mesh=relief=Keep(new Mesh());
            paths=Keep(new Texture2D(MapSide,MapSide,TextureFormat.RGBA32,false,true) {wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Point});
            paths.SetPixels32(mask);
            paths.Apply();
            terrain.mainTexture=sheets["Grass"];
            terrain.SetTexture("_Clover",sheets["Clover"]);
            terrain.SetTexture("_Routes",paths);
            terrain.SetFloat("_Hillside",town.Hillside ? 1 : 0);
            paint.SetFloat("_SunlitRidge",town.Hillside ? 1 : 0);
            CreateWater();
            terrain.SetTexture("_Footpaths",Footpaths());
            terrain.SetVector("_CurveScale",new Vector4(0,PathSteps,PathSize,0));
            Draw("Meadow and stream",mesh,terrain);
            knowledge=Keep(new Texture2D(SightSide,SightSide,TextureFormat.RGBA32,false,true)
                {wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear});
            fog=Keep(new Material(Resources.Load<Shader>("Mist")));
            fog.mainTexture=knowledge;
            paint.SetTexture("_Survey",knowledge);
            plantSurface=Keep(new Material(Resources.Load<Shader>("Planted")));
            solidSurface=Keep(new Material(Resources.Load<Shader>("ValleySolid")));
            ovenPlaster=Keep(new Material(Resources.Load<Shader>("OvenPlaster")));
            solidSurface.SetTexture("_Survey",knowledge);
            plantSurface.SetTexture("_Survey",knowledge);
            ovenPlaster.SetTexture("_Survey",knowledge);
            for(int i=0;i<firs.Length;i++) firs[i]=Keep(FirModel.Build(325+i));
            Draw("Unexplored valley",mesh,fog);
            weatherSurface=Keep(new Material(Resources.Load<Shader>("Weather")) {renderQueue=3990});
            weatherSurface.mainTexture=knowledge;
            precipitation=Draw("Precipitation",mesh,weatherSurface);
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

        static float RidgeOffset(int col,int row) =>
            col>=-35 && col<=-5 && row>=-30 && row<=-8 ? row-(float)Town.RidgeRow(col) : 32;

        void Populate(int col,int row)
        {
            if(Abs(col-town.PostX)<=2 && Abs(row-Town.PostZ)<=2) return;
            int along=col-town.InnX;
            if(town.OpenMeadow && (Abs(col-town.MillX)<=2 && Abs(row-town.MillZ)<=2 ||
                Abs(col-town.InnX)<=2 && Abs(row-town.InnZ)<=2 ||
                along>0 && along<=12 && Abs(row-town.InnZ-1+.09f*along+
                    SmoothStep(0,2.5f,InverseLerp(.55f,3.8f,along))-.57f*Sin(.8f*along))<1.6f ||
                col==town.PartX && row==town.PartZ)) return;
            for(int i=0;i<town.LeadCount;i++)
            {
                var clue=town.Lead(i);
                int margin=clue.Kind==Secret.Snowstead ? 5 : 2;
                if(Abs(col-clue.X)<=margin && Abs(row-clue.Z)<=margin) return;
            }
            int mapSeed=391+71*(int)town.Map;
            int originalSeed=mapSeed+col*7919+row*104729;
            if(town.Bank(col,row)) { Reeds(new System.Random(originalSeed),col,row); return; }
            if(BankDistance(col,row)<1.5f || col*col+row*row<18) return;
            var area=Town.StepArea(col,row);
            float x=col,z=row;
            float stand=PerlinNoise(18+x*.092f,23+z*.092f);
            float thicket=PerlinNoise(47+x*.31f,16+z*.31f);
            float density=SmoothStep(.04f,1,(stand*.77f+thicket*.23f-.29f)*2.65f);
            var habitat=Habitat(x,z);
            density=Lerp(density,.93f,habitat.r*.68f);
            density*=1-.4f*habitat.b;
            // Only decorative woodland recedes at the edge of the solo pasture.
            float edge=town.OpenMeadow ? Town.PastureEdge(col,row) : Sqrt(x*x+z*z)-7;
            density*=SmoothStep(0,1,InverseLerp(0,8,edge));
            bool riverside=town.OpenMeadow && row>=12 && town.RiverDistance(col,row)<=4;
            if(riverside) density=Max(density,.76f);
            bool lakeside=town.OpenMeadow && town.RiverDistance(col,row)<=3 && town.Rivers.At(col,row).Lake;
            if(lakeside) density=Max(density,.96f);
            // Small birch stands follow the spine. Leave the lee open to the
            // grass and flowers. This pass only places decorative woodland.
            float across=town.Hillside ? Abs(RidgeOffset(col,row)) : 32;
            bool crest=across<=.5f && town.Rise(col,row)>=10;
            // Linear seeds give almost identical first draws along a diagonal.
            // Offset the tree sample from the shrub sample below. Keep the crest intact.
            int seed=unchecked((col+113)*73856093 ^ (row+137)*19349663 ^ mapSeed);
            var random=new System.Random(crest ? originalSeed : seed);
            float Roll() => (float)random.NextDouble();
            float pocket=Lerp(.6f,1.4f,InverseLerp(.3f,.7f,thicket));
            float chance=crest ? (thicket>.42f ? 1 : 0) :
                .48f*density*pocket*SmoothStep(.04f,1,InverseLerp(2,9,across));
            if(Roll()>=chance || town.Rise(col,row)>30)
            {
                if(across<7 && town.Rise(col,row)>2) return;
                if(town.OpenMeadow)
                {
                    // Mix both coordinates so neighbouring cells do not form rows.
                    random=new System.Random(unchecked(col*73856093 ^ row*19349663 ^ 391));
                    float patch=Roll();
                    if(patch<(riverside ? .28f : .055f))
                    {
                        float px=x+.56f*(Roll()-.5f),pz=z+.56f*(Roll()-.5f);
                        var plant=patch<.009f || town.Rise(col,row)>22 ?
                            Detail(10,px,pz,.52f) : Shrub(px,pz,random);
                        groves.Add((plant,area,false));
                    }
                }
                else if(Roll()<.21f)
                {
                    int tile=town.Rise(col,row)>22 ? 10 : random.Next(8,12);
                    var patch=Detail(tile,x+.5f*Roll()-.25f,z+.5f*Roll()-.25f,.48f);
                    groves.Add((patch,area,false));
                }
                return;
            }
            if(town.OpenMeadow && Abs(row-Town.AbbeyZ)<=5)
            {
                int dx=col-Town.AbbeyX,dz=row-Town.AbbeyZ;
                if(dx*dx+dz*dz<=25) return;
            }
            // The higher western slope projects fir crowns over the Netters' roof.
            if(town.OpenMeadow && Abs(row-Town.NettersZ)<=6)
            {
                float dx=(col-town.NettersX)/10f,dz=(row-Town.NettersZ)/6f;
                if(dx*dx+dz*dz<=1) return;
            }
            float width=(2+Roll())*Width*(1.46f+.32f*Roll());
            float mix=Lerp(.18f+.53f*thicket,.93f,habitat.r);
            int species=Roll()<Lerp(mix,.08f,habitat.g+.76f*habitat.b) ? 5 : 4;
            if(lakeside && thicket>.38f) species=5;
            if(crest) { species=4; width*=1.24f; }
            width*=1+habitat.r*.12f;
            if(town.Hillside && species==4 && InUplands(x,z))
                width*=1-.28f*SmoothStep(0,1,InverseLerp(6,13,town.Rise(col,row)));
            bool nearFir=species==5 && x*x+z*z<144;
            if(!crest)
            {
                // Keep the entire root displacement within its original clearing cell.
                x+=.64f*(Roll()-.5f);
                z+=.64f*(Roll()-.5f);
            }
            var tree=nearFir ? Fir(x,z,width/1.48f) :
                Place("Nordic",species,x,z,width,width*.36f);
            groves.Add((tree,area,true));
        }

        // Only visible incidental plants are part of the player's clearing order.
        // Managed timber is accounted for by Town, including when off camera.
        bool BrushIn(GridFootprint yard,List<BrushCell> order=null)
        {
            foreach(var (root,area,tree) in groves)
            {
                if(!yard.Overlaps(area) || !root.gameObject.activeSelf || (!tree && root.name!="Meadow shrub")) continue;
                if(order==null) return true;
                order.Add(new BrushCell(Town.Parent(area.GX),Town.Parent(area.GZ)));
            }
            return order!=null && order.Count>0;
        }

        public bool NeedsClearing(GridFootprint yard) => town.TimberIn(yard) || BrushIn(yard);

        public bool OrderBuilding(Kind kind,int x,int z,int facing)
        {
            var order=new List<BrushCell>();
            BrushIn(Town.Yard(x,z,kind,facing),order);
            return town.OrderBuilding(kind,x,z,facing,order);
        }

        void RefreshGroves()
        {
            RefreshTrailLights();
            foreach(var (root,area,tree) in groves)
            {
                int x=Town.Parent(area.GX),z=Town.Parent(area.GZ);
                bool approach=town.ReservedDeck(z) && Abs(x-town.RiverX(z))<=town.DeckReach(z);
                bool framing=town.BuildingStop && Town.InParcel(x,z,town.BuildX,town.BuildZ);
                bool bank=town.Bank(x,z);
                bool show=!approach && !framing && (bank ? !town.SaunaDeck(x,z) : !town.Occupied(area));
                if(show && town.Hillside && !bank)
                {
                    int h=town.Rise(x,z);
                    show=Abs(town.Rise(x-1,z)-h)<=2 && Abs(town.Rise(x+1,z)-h)<=2 &&
                        Abs(town.Rise(x,z-1)-h)<=2 && Abs(town.Rise(x,z+1)-h)<=2;
                }
                if(show && !tree && !bank && town.HallReady)
                {
                    // Decorative foliage can overhang the cell where it takes root.
                    // Keep the village green open and leave room around outlying yards.
                    int dx=x-town.HallX,dz=z-town.HallZ;
                    show=dx*dx+dz*dz>81 && !town.Occupied(new GridFootprint(
                        area.GX-1,area.GZ-1,area.Width+2,area.Height+2));
                }
                // The camera looks along (+x,-z). Check the ground behind the
                // trunk too, so a crown cannot cover a path, yard or garden.
                if(tree)
                {
                    // A tall spruce projects up to three trunk widths along
                    // each map axis. Widen the upper checks for the branches.
                    for(int offset=1; show && offset<=area.Width*3;offset+=2)
                        show=!town.Occupied(new GridFootprint(area.GX+offset-1,area.GZ-offset-1,area.Width+2,area.Height+2));
                }
                root.gameObject.SetActive(show || town.PendingClear(x,z));
            }
            DressWoodland();
        }

        // Each alpha bit points from this cell to a neighbouring granary.
        // Overlapping treads share the mask without changing the road graph.
        readonly List<int> farmTreads=new();
        void FarmTreads()
        {
            bool dirty=farmTreads.Count!=0;
            foreach(int k in farmTreads) mask[k].a=0;
            farmTreads.Clear();
            foreach(var farm in town.Sites)
            {
                if(farm.Kind!=Kind.Farm || !farm.Complete) continue;
                int bit=1;
                for(int dz=-1;dz<=1;dz++)
                for(int dx=-1;dx<=1;dx++)
                {
                    if(dx==0 && dz==0) continue;
                    int k=farm.X-dx+MapSide/2+(farm.Z-dz+MapSide/2)*MapSide;
                    if(mask[k].a==0) farmTreads.Add(k);
                    mask[k].a|=(byte)bit;
                    bit*=2;
                }
            }
            if(!dirty && farmTreads.Count==0) return;
            paths.SetPixels32(mask);
            paths.Apply();
        }

        int[] displayedRoads;
        void Roads()
        {
            if(displayedRoads==town.Roads) return;
            bool dirty=false;
            foreach(var (x,z,edges) in town.RoadChanges(displayedRoads))
            {
                mask[x+MapSide/2+(z+MapSide/2)*MapSide].g=(byte)edges;
                dirty=true;
            }
            displayedRoads=town.Roads;
            if(!dirty) return;
            roadChanged=true;
            paths.SetPixels32(mask);
            paths.Apply();
        }

#if VALLEY_PROOF
        public void CheckRainCoverage()
        {
            CheckPrecipitation(true);
            var previous=View.targetTexture;
            var active=RenderTexture.active;
            int w=View.pixelWidth,h=View.pixelHeight;
            var target=RenderTexture.GetTemporary(w,h,24);
            var pixels=new Texture2D(w,h,TextureFormat.RGBA32,false);
            Color32[] Capture(bool rain)
            {
                precipitation.enabled=rain;
                View.Render();
                RenderTexture.active=target;
                pixels.ReadPixels(new Rect(0,0,w,h),0,0);
                return pixels.GetPixels32();
            }
            try
            {
                View.targetTexture=target;
                var dry=Capture(false);
                var wet=Capture(true);
                // Reapply the original discovery cutoff to isolate drops in the mist.
                weatherSurface.SetInt("_DiscoveryMask",2);
                var clipped=Capture(true);
                int land=0,mist=0,distance=0;
                for(int i=0;i<dry.Length;i++)
                {
                    if(dry[i].r==0 && dry[i].g==0 && dry[i].b==0)
                    {
                        distance++;
                        if(wet[i].b>4) throw new System.Exception("Rain over black distance");
                    }
                    if(clipped[i].b>dry[i].b+4) land++;
                    if(wet[i].b>clipped[i].b+4) mist++;
                }
                if(land<5 || mist<5 || distance<100)
                    throw new System.Exception($"Rain coverage: {land} land, {mist} mist, {distance} black");
            }
            finally
            {
                weatherSurface.SetInt("_DiscoveryMask",0);
                precipitation.enabled=true;
                View.targetTexture=previous;
                RenderTexture.active=active;
                RenderTexture.ReleaseTemporary(target);
                Destroy(pixels);
            }
        }

        public void CheckPrecipitation(bool expected)
        {
            if(precipitation.enabled!=expected) throw new System.Exception("Precipitation motion");
        }
#endif

        void Discovery(bool reduced=false)
        {
            float seconds=town.DayTick/20f;
            float hour=3+seconds/10;
            float rise=town.SunriseHour, set=town.SunsetHour;
            // Summer twilight can begin before the 03:00 calendar rollover.
            float fromRise=hour<24 ? hour-rise : hour-24-town.TomorrowSunriseHour;
            float daylight=hour<24 ? Min(fromRise,set-hour) : Max(fromRise,set-hour);
            float night=SmoothStep(0,1,InverseLerp(1.25f,-1.25f,daylight));
            float dawn=SmoothStep(1,0,Abs(fromRise)/2.5f);
            float sunset=SmoothStep(1,0,Abs(hour-set+1)/2.5f);

            // Snow settles and thaws during the first morning of the new season.
            float blend=town.Day==1 ? 1 : SmoothStep(0,1,(town.SeasonDay-1+seconds/Town.DaySeconds)*3);
            Vector4 seasons=Vector4.zero;
            seasons[((int)town.CurrentSeason+3)%4]=1-blend;
            seasons[(int)town.CurrentSeason]=blend;
            bool wet=town.WeatherToday!=Weather.Clear;
            var light=new Vector4(night,dawn,sunset,wet ? 1 : 0);
            foreach(var surface in outdoors)
            {
                surface.SetVector("_Daylight",light);
                surface.SetVector("_Seasons",seasons);
            }
            plantSurface.SetFloat("_Breeze",reduced ? 0 : 1);
            precipitation.enabled=wet && !reduced;
            if(precipitation.enabled)
            {
                bool snow=town.WeatherToday==Weather.Snow;
                weatherSurface.SetInt("_DiscoveryMask",snow ? 2 : 0);
                weatherSurface.SetFloat("_Snow",snow ? 1 : 0);
                weatherSurface.SetFloat("_Clock",clock);
            }
            solidSurface.SetFloat("_Lamps",Clamp01(night*1.6f+.42f*sunset));
            // Long, soft shadows near the horizon, contact shade under moonlight.
            float low=Clamp01(Abs(hour-12)/(12-rise));
            var sun=new Vector4(.32f+.27f*low,.46f+.32f*low,.32f*(1-.82f*night),0);
            NordicSky(hour,rise,set,light,reduced,ref sun);
            shade.SetVector("_Sun",sun);
            solidSurface.SetVector("_Sun",sun);
            plantSurface.SetVector("_Sun",sun);
            ovenPlaster.SetVector("_Sun",sun);
            fog.SetFloat("_Clock",reduced ? 0 : clock);
            if(seenRevision==town.DiscoveryRevision) return;
            bool moved=seenRevision<0;
            seenRevision=town.DiscoveryRevision;
            roadChanged=true;

            // Both fog and woodland need the same explored cells.
            var (left,bottom,right,top)=town.SampleDiscovery(originX,originZ,SightSide,Horizon,distance);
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

        readonly Dictionary<(int stage,int reach,float start,float end),Mesh> decks=new();
        int spans,deckStage=-1,workRow;
        Transform bridgeWork,fordRemains;

        Transform Span(string label,int z,int stage)
        {
            int reach=town.DeckReach(z);
            int centre=town.RiverX(z), direction=town.RiverX(0)<0 ? -1 : 1;
            float start=Height(centre-direction*reach,z), end=Height(centre+direction*reach,z);
            var key=(stage,reach,start,end);
            if(!decks.TryGetValue(key,out var mesh))
                decks[key]=mesh=Keep(BridgeModel.Build(stage,reach,start,end));
            var root=Root(label,centre,z);
            Draw("Timber crossing",mesh,solidSurface,root);
            if(direction<0) root.localRotation=Quaternion.Euler(0,180,0);
            return root;
        }

        void Crossings()
        {
            if(town.FordBroken && !fordRemains && town.Known(town.RiverX(Town.FordRow)-town.DeckReach(Town.FordRow),Town.FordRow-1))
                fordRemains=Span("Broken span",Town.FordRow,1);
            if(fordRemains && !town.FordBroken)
            {
                Destroy(fordRemains.gameObject);
                fordRemains=null;
                RefreshGroves();
            }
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
            int reach=town.DeckReach(z);
            GuideArea(new GridFootprint((town.RiverX(z)-reach)*Town.Subdivisions,z*Town.Subdivisions,
                (2*reach+1)*Town.Subdivisions,Town.Subdivisions),valid);
        }


        // A square parcel projects to its diagonal at the fixed isometric bearing.
        public static float BuildingWidth(Kind kind) => Town.Parcel*Sqrt(2)*(kind switch {
            Kind.Hall => 1.296f, Kind.Woodcutter => .69f, Kind.Sawmill => .84f,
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

        Transform Hall(int x,int z,int facing)
        {
            var root=Root("Hall",x,z);
            root.localRotation=FacingRotation(facing);
            var walls=Draw("Timber hall",HallMesh,solidSurface,root);
            props.Clear();
            props.SetFloat("_Hall",1);
            walls.SetPropertyBlock(props);
            var contact=Shadow(root,3.213f);
            contact.transform.localPosition+=new Vector3(.24f,0,BuildingModel.HallCentre);
            return root;
        }

        readonly List<float> cranks=new();

        Mesh mountedMotor, beltWheel;
        internal int VisibleMotors { get; private set; }

        void FitMotor(Transform house)
        {
            if(!mountedMotor) mountedMotor=Keep(new BuildingModel().MillMotor());
            if(!beltWheel) beltWheel=Keep(new BuildingModel().BeltWheel());
            Draw("Copper motor",mountedMotor,solidSurface,house);
            for(int i=0;i<2;i++)
            {
                var wheel=Draw(i==0 ? "Saw pulley" : "Motor pulley",beltWheel,solidSurface,house);
                wheel.transform.localPosition=BuildingModel.SawDrive+Vector3.right*(i*BuildingModel.BeltLength);
                props.Clear();
                props.SetFloat("_PivotHeight",BuildingModel.SawDrive.y);
                wheel.SetPropertyBlock(props);
            }
        }

        void RunMills(float dt)
        {
            if(dt<=0) return;
            if(VisibleTurbines>0)
            {
                float angle=-dt*7.2f*town.WindPower;
                for(int i=0;i<VisibleTurbines;i++) towers[i].Rotor.Rotate(0,0,angle);
            }
            if(meadowWheel && town.MillRepaired) meadowWheel.Rotate(30*dt,0,0);
            for(int i=0;i<town.Sites.Count;i++)
            {
                var mill=town.Sites[i];
                if(!mill.Complete || mill.Suspended || mill.Kind!=Kind.Sawmill) continue;
                // Resolve power once per active drive. An automatic mill needs no worker.
                float speed=mill.Feeder ? town.MotorSpeed(mill) : 1;
                bool working=speed>1;
                if(!mill.Feeder)
                {
                    foreach(var worker in town.Workers)
                        if(worker.SiteIndex==i && worker.Task==Work.Processing &&
                            worker.Product==Good.Plank)
                        {
                            working=true;
                            if(mill.Motor || mill.Adapter) speed=town.MotorSpeed(mill);
                            break;
                        }
                }
                var house=houses[i];
                var wheel=house.Find("Waterwheel");
                if(wheel) wheel.Rotate(30*dt,0,0);
                if(!working) continue;
                // Keep the crank phase per mill. It holds its last stroke between orders.
                var blade=house.Find("Blade");
                float phase=Repeat(cranks[i]+dt*2*speed,1);
                if(speed>1 && mill.Motor)
                {
                    house.Find("Motor pulley").Rotate(0,0,dt*720*speed);
                    house.Find("Saw pulley").Rotate(0,0,dt*720*speed);
                }
                cranks[i]=phase;
                float stroke=Sin(phase*2*PI);
                // One controlled feed stroke per second, independent of blade gearing.
                if(!mill.Feeder) house.Find("Feed lever").localRotation=Quaternion.Euler(14*Sin(clock*2*PI),0,0);
                blade.localPosition=new Vector3(0,.965f+.123f*stroke,.04f);
                if(!wheel && speed<=1) house.Find("Treadle").localRotation=Quaternion.Euler(12*stroke,0,0);
            }
        }

        readonly Mesh[] kitchenGardens=new Mesh[4];

        readonly Dictionary<(Kind kind,int colour,bool shared,bool fitted),Mesh> homeWindows=new();

        static (int colour,bool shared) HouseholdStyle(Site site)
        {
            if(site.HomeBeds==0 || site.ResidentFaces==0) return default;
            // Faces are stable across load and independent of worker list order.
            ulong people=(ulong)site.ResidentFaces;
            int face=0;
            while((people&1)==0) { face++; people>>=1; }
            return (1+face%3,people!=1);
        }

        void DressHome(Transform house,Site site,(int colour,bool shared) style)
        {
            var key=(site.Kind,style.colour,style.shared,site.Furnished);
            if(!homeWindows.TryGetValue(key,out var mesh))
            {
                mesh=Keep(new BuildingModel().HouseholdWindows(site.Kind,
                    style.colour-1,style.shared,site.Furnished));
                homeWindows.Add(key,mesh);
            }
            var frame=house.Find("Structure");
            var windows=Draw("Household",mesh,solidSurface,frame);
            frame.GetComponent<MeshRenderer>().GetPropertyBlock(props);
            windows.SetPropertyBlock(props);
            DressYard(frame,site,style);
        }

        void Buildings(bool reduced)
        {
            IndexTilledGround();
            bool wasDry=dryDay;
            dryDay=!town.MoonUp && town.WeatherToday==Weather.Clear;
            bool changes=houses.Count!=town.Sites.Count || shells.Count!=town.Dismantling.Count;
            ShowDismantling();
            ShowSquare(reduced);
            ShowBonfire();
            ShowMarket(reduced);
            saunaSeats.Clear();
            VisibleMotors=0;
            while (houses.Count>town.Sites.Count)
            {
                int last=houses.Count-1;
                forges.Remove(houses[last]);
                services.Remove(houses[last]);
                houses[last].gameObject.SetActive(false);
                Destroy(houses[last].gameObject);
                houses.RemoveAt(last);
                stages.RemoveAt(last);
                assembly.RemoveAt(last);
                fields.RemoveAt(last);
                cranks.RemoveAt(last);
                stops.RemoveAt(last);
            }
            for (int i=0;i<town.Sites.Count;i++)
            {
                var site=town.Sites[i];
                int stage=site.Stage;
                int x=site.X,z=site.Z;
                // Keep the full building kind above the delivery and field flags.
                int key=(site.Brush.Count<<25) | (site.Facing<<16) | ((int)site.Kind<<20);
                if(site.Motor && site.Complete && site.Kind==Kind.Sawmill)
                {
                    key|=1<<5;
                    if(site.Feeder) key|=1<<4;
                    VisibleMotors++;
                }
                bool forge=site.Complete && site.Kind==Kind.Blacksmith;
                if(forge)
                {
                    if(site.Motor) key|=1<<5;
                    if(town.ForgeWheel(site)) key|=1<<4;
                    if(site.Adapter) key|=1<<6;
                }
                if(site.Complete && site.DistrictKit) key|=1<<12;
                if(site.PersonalHome) key|=1<<17;
                if(site.Homestead) key|=(site.GardenReady(town.Day) ? 1<<14 : 1<<13) | (town.AppleSeedling ? 1<<15 : 0);
                const int furnished=1<<18;
                if(site.Furnished) key|=furnished;
                bool crates=i==0 && !town.SoloJourney && (!site.Complete || town.Overflow>0);
                if(crates) key|=1<<19;
#if VALLEY_PROFILE && !UNITY_EDITOR
                if(OriginalDelivery && !site.Complete) key|=(site.Planks<<6) | (site.Stones<<9);
#endif
                var style=HouseholdStyle(site);
                var appearance=(site,key,site.Field,style);
                if (i<houses.Count)
                {
                    bool sameSite=stages[i].appearance==appearance && houses[i].position==Ground(x,z);
                    if (sameSite && stages[i].stage==stage)
                    {
                        if(wasDry!=dryDay && site.Kind==Kind.FamilyCottage && style.colour!=0)
                            houses[i].Find("Structure/Washing").gameObject.SetActive(dryDay);
                        ShowStop(i,site);
                        ShowService(i,site,reduced);
                        if(forge) RunForge(houses[i],site,reduced);
                        if(!site.Complete) Assemble(i,site);
                        if(fields[i]!=null) FieldRows(houses[i],site,fields[i]);
                        continue;
                    }
                    var before=stages[i];
                    if(site.IsHome && site.Furnished && before.stage==4 && before.appearance.site==site &&
                        (before.appearance.key & furnished)==0)
                        TradeContact(TradeSound.Table,new Vector2(site.GateX,site.GateZ),site);
                    forges.Remove(houses[i]);
                    services.Remove(houses[i]);
#if VALLEY_PROFILE && !UNITY_EDITOR
                    Replacements++;
                    if(OriginalDelivery) changes=true;
#endif
                    // Unfinished stages share the same reserved yard. Completion
                    // can open paths, activate a quarry or change hall clearance.
                    if(!sameSite || site.Complete || stages[i].stage==4) changes=true;
                    houses[i].gameObject.SetActive(false);
                    Destroy(houses[i].gameObject);
                }
                else { houses.Add(null); assembly.Add(default); fields.Add(null); stages.Add(default); cranks.Add(0); stops.Add(default); }
                stages[i]=(stage,appearance);
                stops[i]=default;
                if(site.Clearing)
                {
                    houses[i]=Reservation(site);
                    assembly[i]=default;
                    fields[i]=null;
                    ShowStop(i,site);
                    continue;
                }
                houses[i]=town.SoloJourney && !site.PersonalHome ? Shelter(x,z) : Structure(site.Kind,x,z,stage,site.Facing,personal:site.PersonalHome,greenShingles:site.GreenShingles);
                if(site.Homestead)
                {
                    bool ripe=site.GardenReady(town.Day);
                    ref var garden=ref kitchenGardens[(ripe ? 1 : 0)+(town.AppleSeedling ? 2 : 0)];
                    if(!garden) garden=Keep(new BuildingModel().KitchenGarden(ripe,town.AppleSeedling));
                    Draw("Kitchen garden",garden,solidSurface,houses[i]);
                }
                BeginAssembly(i,site);
                cranks[i]=0;
                if(style.colour!=0) DressHome(houses[i],site,style);
                Outfit(houses[i],site);
                ShowStop(i,site);
                ShowService(i,site,reduced);
                if(forge) RunForge(houses[i],site,reduced);
                if(site.Complete && site.DistrictKit) FitDistrict(houses[i],site.Kind);
                fields[i]=site.Extended ? new FieldView(site.Field.Length) : null;
                if(fields[i]!=null) FieldRows(houses[i],site,fields[i]);
                if(site.Motor && site.Complete && site.Kind==Kind.Sawmill) FitMotor(houses[i]);
                if(site.Kind==Kind.School && site.Complete)
                {
                    if(!lanternMesh) lanternMesh=Keep(new BuildingModel().StudyLantern());
                    var lamp=Draw("Study lantern",lanternMesh,solidSurface,houses[i]);
                    lamp.transform.localPosition=BuildingModel.SchoolLight;
                    schoolLamp=lamp.gameObject;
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
            if(changes)
            {
                SyncQuarries();
                FarmTreads();
                // Meadow coordinates invert world Z. A zero axis disables the apron.
                Vector4 apron=Vector4.zero;
                if(town.HallReady && !town.SoloJourney)
                {
                    var right=FacingRotation(town.Sites[0].Facing)*Vector3.right;
                    apron=new Vector4(town.HallX,town.HallZ,right.x,-right.z);
                }
                terrain.SetVector("_HallApron",apron);
            }
            if(schoolLamp) schoolLamp.SetActive(town.ScholarPresent);
            if (changes || roadChanged)
            {
#if VALLEY_PROFILE && !UNITY_EDITOR
                GroveScans++;
#endif
                RefreshGroves();
                roadChanged=false;
            }
        }
        Mesh crateMesh,lanternMesh;
        GameObject schoolLamp;
        bool roadChanged;
    }
}
