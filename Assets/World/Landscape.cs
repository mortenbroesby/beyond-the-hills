using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        Texture2D paths;
        // A blank texel border keeps clamp sampling outside the map empty.
        const int MapSide=Town.Width+2;
        readonly Color32[] mask = new Color32[MapSide*MapSide];
        // Ten steps of falloff beyond the playable edge, even at the last tile.
        const int Horizon=10, SightSide=Town.Width+2*Horizon;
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
        static Color Habitat(float x,float z)
        {
            float warp=10*(PerlinNoise(21+x*.078f,35+z*.078f)-.5f);
            float wet=SmoothStep(1,0,InverseLerp(1.35f,5.3f,Abs(x-8)+warp*.28f));
            float spruce=SmoothStep(0,1,InverseLerp(3,14,z-x*.52f+warp))*(1-wet);
            float birch=SmoothStep(0,1,InverseLerp(3,14,-z+x*.38f-warp))*(1-wet);
            return new Color(spruce,birch,wet,1);
        }

        void Landscape()
        {
            const int n=240;
            var vertices = new Vector3[(n+1)*(n+1)];
            var habitats=new Color32[vertices.Length];
            var indices = new int[n*n*6];
            for (int j=0; j<=n; j++)
                for (int i=0; i<=n; i++)
                {
                    int k=j*(n+1)+i;
                    vertices[k]=Ground(i*.75f-90,j*.75f-90);
                    habitats[k]=Habitat(vertices[k].x,-vertices[k].z);
                    if (i==n || j==n) continue;
                    int t=(j*n+i)*6;
                    indices[t]=k; indices[t+1]=k+1; indices[t+2]=k+n+1;
                    indices[t+3]=k+1; indices[t+4]=k+n+2; indices[t+5]=k+n+1;
                }
            var mesh=Keep(new Mesh { vertices=vertices, colors32=habitats, triangles=indices });
            mesh.RecalculateNormals();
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
            Draw("Unexplored valley",mesh,fog);
            // Tint the rendered valley after its upright paintings, before the HUD.
            var evening=Keep(new Material(fog) {renderQueue=3990});
            dusk=Draw("Evening light",mesh,evening);
            Bridge();
            Woodland();
        }

        // Reserve ground, not the entire painted canopy. Tree crowns may meet,
        // but no two trunks, rocks or flower patches share a fine cell.
        static bool Reserve(HashSet<Vector2Int> used,GridFootprint area)
        {
            for(int z=area.GZ;z<=area.MaxGZ;z++)
                for(int x=area.GX;x<=area.MaxGX;x++)
                    if(used.Contains(new Vector2Int(x,z))) return false;
            for(int z=area.GZ;z<=area.MaxGZ;z++)
                for(int x=area.GX;x<=area.MaxGX;x++)
                    used.Add(new Vector2Int(x,z));
            return true;
        }

        void Woodland()
        {
            var random=new System.Random(391);
            var used=new HashSet<Vector2Int>();
            float Roll() => (float)random.NextDouble();
            int extent=50*Town.Subdivisions;
            for(int j=0;j<6000;j++)
            {
                int side=Roll()<.34f ? 3 : 2;
                var area=new GridFootprint(random.Next(-extent,extent),random.Next(-extent,extent),side,side);
                float x=area.CentreX,z=area.CentreZ;
                if(Abs(x-8)<2.1f || x*x+z*z<22) continue;
                float stand=PerlinNoise(18+x*.092f,23+z*.092f);
                float thicket=PerlinNoise(47+x*.31f,16+z*.31f);
                float density=SmoothStep(.04f,1,(stand*.77f+thicket*.23f-.29f)*2.65f);
                var habitat=Habitat(x,z);
                density=Lerp(density,.93f,habitat.r*.68f);
                density*=1-.4f*habitat.b;
                if(Abs(x)<10 && Abs(z)<9) density*=.36f;
                if(Roll()>density || !Reserve(used,area)) continue;
                float width=side*Width*(1.46f+.32f*Roll());
                float mix=Lerp(.18f+.53f*thicket,.93f,habitat.r);
                int species=Roll()<Lerp(mix,.08f,habitat.g+.76f*habitat.b) ? 5 : 4;
                width*=1+habitat.r*.12f;
                if(Abs(x)>Town.Radius+.5f || Abs(z)>Town.Radius+.5f) continue;
                var tree=Place("Nordic",species,x,z,width,width*.36f);
                groves.Add((tree,area,true));
            }
            Flowers(random,used);
        }

        void RefreshGroves()
        {
            foreach(var (root,area,tree) in groves)
            {
                bool show=town.Known(RoundToInt(area.CentreX),RoundToInt(area.CentreZ)) && !town.Occupied(area);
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
            if(lastRevision==town.TrailRevision) return;
            lastRevision=town.TrailRevision;
            bool dirty=false;
            for (int z=-Town.Radius;z<=Town.Radius;z++)
                for (int x=-Town.Radius;x<=Town.Radius;x++)
                {
                    int k=x+MapSide/2+(z+MapSide/2)*MapSide;
                    byte built=(byte)(town.Road(x,z) ? 255 : 0);
                    byte wear=(byte)Max(built,Min(210,town.Worn(x,z)*37));
                    byte links=(byte)town.Edges(x,z);
                    if (mask[k].r==wear && mask[k].g==built && mask[k].b==links) continue;
                    if (mask[k].g!=built) roadChanged=true;
                    mask[k]=new Color32(wear,built,links,255);
                    dirty=true;
                }
            if (!dirty) return;
            paths.SetPixels32(mask);
            paths.Apply();
        }

        void Discovery()
        {
            float shade=Clamp01(Min((town.DayTick-3000)/800f,(Town.DaySeconds*20-town.DayTick)/360f));
            dusk.enabled=shade>0;
            if(dusk.enabled) dusk.sharedMaterial.SetFloat("_Evening",shade);
            fog.SetFloat("_Clock",clock);
            if(seenRevision==town.DiscoveryRevision) return;
            seenRevision=town.DiscoveryRevision;
            roadChanged=true;

            // Two chamfer sweeps measure distance to the frontier on both sides.
            // Positive is explored. The border is always beyond the falloff.
            for(int i=0;i<distance.Length;i++)
                distance[i]=town.Known(i%SightSide-SightSide/2,i/SightSide-SightSide/2) ? Horizon : -Horizon;
            Sweep(1);
            Sweep(-1);
            for(int i=0;i<sight.Length;i++)
                sight[i]=new Color32((byte)RoundToInt(127.5f*(1+distance[i]/Horizon)),0,0,255);
            knowledge.SetPixels32(sight);
            knowledge.Apply(false);
        }

        void Sweep(int step)
        {
            int from=SightSide+1;
            for(int n=from;n<distance.Length-from;n++)
            {
                int i=step>0 ? n : distance.Length-1-n;
                if(i%SightSide==0 || i%SightSide==SightSide-1) continue;
                float sign=Sign(distance[i]);
                int row=i-step*SightSide;
                float Across(int j,float cost) => sign*distance[j]<0 ? cost*.5f : sign*distance[j]+cost;
                float straight=Min(Across(i-step,1),Across(row,1));
                float corner=Min(Across(row-1,1.414f),Across(row+1,1.414f));
                distance[i]=sign*Min(Abs(distance[i]),Min(straight,corner));
            }
        }

        void Bridge()
        {
            var wood=Keep(new Material(Resources.Load<Shader>("Timber")));
            void Beam(float x,float y,float z,float w,float h,float d,int tone)
            {
                var block=GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(block.GetComponent<BoxCollider>());
                block.name="Bridge";
                block.transform.SetParent(transform,false);
                block.transform.position=new Vector3(x,y,-z);
                block.transform.localScale=new Vector3(w,h,d);
                var r=block.GetComponent<MeshRenderer>();
                r.sharedMaterial=wood;
                props.Clear();
                props.SetFloat("_Tone",tone*.08f);
                r.SetPropertyBlock(props);
            }
            for (int i=0;i<17;i++) Beam(6.56f+i*.18f,.035f,0,.172f,.095f,1.37f,i%3);
            foreach (float z in new[]{-.62f,.62f})
            {
                Beam(8,.29f,z,3.14f,.065f,.06f,-2);
                for (int i=0;i<5;i++) Beam(6.52f+i*.74f,.199f,z,.105f,.425f,.105f,-1);
            }
        }

        // A square parcel projects to its diagonal at the fixed isometric bearing.
        public static float BuildingWidth(Kind kind) => Town.Parcel*Sqrt(2)*(kind switch {
            Kind.Hall => .96f, Kind.Woodcutter => .69f, Kind.Sawmill => .84f,
            Kind.Quarry => .80f, Kind.Farm => .79f, Kind.Windmill => .95f,
            Kind.Bakery => .79f, Kind.Cottage => .62f, _ => .8f
        });

        Transform FinishedBuilding(Kind kind,int x,int z)
        {
            float width=BuildingWidth(kind);
            float radius=width*.38f;
            return kind switch {
                Kind.Hall => Place("Workshops",0,x,z,width,radius),
                Kind.Woodcutter => Place("Nordic",0,x,z,width,radius),
                Kind.Sawmill => Place("Nordic",1,x,z,width,radius),
                Kind.Quarry => Place("Workshops",1,x,z,width,radius),
                Kind.Cottage => Place("Workshops",2,x,z,width,radius),
                Kind.Farm => Place("Workshops",2,x,z,width,radius),
                Kind.Windmill => Place("Workshops",3,x,z,width,radius),
                _ => Place("Nordic",2,x,z,width,radius)
            };
        }

        void Buildings()
        {
            bool changes=houses.Count!=town.Sites.Count;
            while (houses.Count>town.Sites.Count)
            {
                int last=houses.Count-1;
                Destroy(houses[last].gameObject);
                houses.RemoveAt(last);
                stages.RemoveAt(last);
            }
            for (int i=0;i<town.Sites.Count;i++)
            {
                var site=town.Sites[i];
                int stage=site.Complete ? 3 : site.Progress>=.55f ? 2 : site.Progress>0 ? 1 : 0;
                int x=site.X,z=site.Z;
                // The front apron can be shared with a road. Refresh its
                // ornaments when either side becomes a route.
                int key=stage+4*(int)site.Kind;
                if (RouteAt(x-1,z+1)) key|=32;
                if (RouteAt(x+1,z+1)) key|=64;
                if (!site.Complete && site.Planks>0) key|=128;
                if (!site.Complete && site.Stones>0) key|=256;
                if (i<houses.Count)
                {
                    if (stages[i]==key && houses[i].position==Ground(x,z)) continue;
                    Destroy(houses[i].gameObject);
                }
                else { houses.Add(null); stages.Add(-1); }
                changes=true;
                stages[i]=key;
                float width=BuildingWidth(site.Kind);
                float radius=width*.38f;
                houses[i]=stage switch {
                    0 => Place("Yard",0,x,z,width,radius),
                    1 => Place("Yard",1,x,z,width,radius),
                    2 => Place("Nordic",3,x,z,width,radius),
                    _ => FinishedBuilding(site.Kind,x,z)
                };
                houses[i].name=site.Kind.ToString();
                Outfit(houses[i],site);
            }
            if (changes || roadChanged)
            {
                RefreshGroves();
                roadChanged=false;
            }
        }
        bool roadChanged;
    }
}
