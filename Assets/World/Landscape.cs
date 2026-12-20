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
            solidSurface=Keep(new Material(Resources.Load<Shader>("ValleySolid")));
            solidSurface.SetTexture("_Survey",knowledge);
            hall=Keep(new HallModel().Build());
            for(int i=0;i<firs.Length;i++) firs[i]=Keep(FirModel.Build(325+i));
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
                var tree=species==5 && x*x+z*z<144 ? Fir(x,z,width/1.48f) :
                    Place("Nordic",species,x,z,width,width*.36f);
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
            float night=Clamp01(Min((town.DayTick-3000)/800f,(Town.DaySeconds*20-town.DayTick)/360f));
            dusk.enabled=night>0;
            if(dusk.enabled) dusk.sharedMaterial.SetFloat("_Evening",night);
            paint.SetFloat("_Lamps",night);
            solidSurface.SetFloat("_Lamps",night);
            ovenPaint.SetFloat("_Lamps",night);
            // The sun is highest around noon. Keep the contact shade at night.
            float low=Abs(Clamp01(town.DayTick/(float)Town.SupperTick)*2-1);
            var sun=new Vector4(.32f+.27f*low,.46f+.26f*low,.32f*(1-.82f*night),0);
            shade.SetVector("_Sun",sun);
            solidSurface.SetVector("_Sun",sun);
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
            // The deck runs from (122,1106) to (524,812) in the painting.
            // Match that span to the 30° travel axis. Draw below passing feet.
            var root=Root("Bridge",8,0);
            var deck=Draw("Timber crossing",quad,lowPaint,root);
            const float span=3.12f;
            float width=span/Sqrt(2)*623/402;
            float height=span/Sqrt(6)*623/294;
            Frame(deck,"Riverside",new Rect(2,629,623,623),width,Vector2.zero);
            deck.transform.localScale=new Vector3(width,height,1);
            deck.transform.localPosition=Vector3.up*.105f-
                View.transform.rotation*new Vector3(width*321/623,height*293/623,0);
            // Give the deck a small depth bias away from the viewer, so that
            // walkers at the far end of the crossing stay in front too.
            deck.transform.localPosition+=View.transform.forward*1.17f;
        }

        public static int CottageStyle(int x,int z) => (x+z)&1;

        // A square parcel projects to its diagonal at the fixed isometric bearing.
        public static float BuildingWidth(Kind kind) => Town.Parcel*Sqrt(2)*(kind switch {
            Kind.Hall => .96f, Kind.Woodcutter => .69f, Kind.Sawmill => .84f,
            Kind.Quarry => .80f, Kind.Farm => .79f, Kind.Windmill => .8f,
            Kind.Bakery => .79f, Kind.Cottage => .62f, _ => .8f
        });

        Transform Construction(Site site,float width)
        {
            int tile=3*((int)site.Kind-1)+site.Stage-1;
            var root=Root("Construction",site.X,site.Z);
            var cell=new Rect(tile%5*400,tile/5*400,400,400);
            // Tools/frames.swift centres each deck at (200,274). Leave the near
            // half step clear for the builder, as in FloorPivot.
            float apron=.5f/Sqrt(2)/width;
            Frame(Draw("Paint",quad,paint,root),"Frames",cell,width,
                new Vector2(.5f+apron,.315f-apron/Sqrt(3)),cast:SunShadow(root,width));
            return root;
        }

        Transform Fir(float x,float z,float scale)
        {
            var root=Root("Fir",x,z);
            int hash=Abs(RoundToInt(x*73+z*131));
            var branches=Draw("Boughs",firs[hash%firs.Length],solidSurface,root);
            branches.transform.localScale=new Vector3(1,.9f+.038f*(hash%7),1);
            branches.transform.localRotation=Quaternion.Euler(0,hash%360,0);
            Shadow(root,.83f);
            root.localScale=Vector3.one*scale;
            return root;
        }

        Transform Hall(int x,int z)
        {
            var root=Root("Hall",x,z);
            Draw("Timber hall",hall,solidSurface,root);
            var contact=Shadow(root,2.38f);
            contact.transform.localPosition+=new Vector3(.24f,0,.68f);
            return root;
        }

        Transform FinishedBuilding(Kind kind,int x,int z)
        {
            float width=BuildingWidth(kind);
            float radius=width*.38f;
            return kind switch {
                Kind.Hall => Hall(x,z),
                Kind.Woodcutter => Place("Nordic",0,x,z,width,radius),
                Kind.Sawmill => Place("Nordic",1,x,z,width,radius),
                Kind.Quarry => Place("Workshops",1,x,z,width,radius),
                Kind.Cottage => Place("Riverside",CottageStyle(x,z),x,z,width,radius),
                Kind.Farm => Place("Workshops",2,x,z,width,radius),
                Kind.Windmill => Windmill(x,z,width),
                _ => Place("Nordic",2,x,z,width,radius)
            };
        }

        Transform Windmill(int x,int z,float width)
        {
            var tower=Root("Windmill",x,z);
            Frame(Draw("Paint",quad,paint,tower),"HarvestMill",new Rect(2,0,622,646),width,
                new Vector2(.51f,.106f),cast:SunShadow(tower,width));
            // The hub is fixed to the painted axle. Project the whole vertical
            // rotor plane once, then spin the sails within that plane.
            var axle=new GameObject("Axle").transform;
            axle.SetParent(tower,false);
            axle.localRotation=View.transform.rotation;
            axle.localPosition=axle.localRotation*new Vector3(0,width*((646-222)/622f-.106f*646/622),-.06f);
            axle.localScale=new Vector3(1,Sqrt(2f/3),1);
            var hub=new GameObject("Hub").transform;
            hub.SetParent(axle,false);
            hub.localRotation=Quaternion.Euler(0,0,36);
            var blades=Draw("Sails",quad,paint,hub);
            Frame(blades,"HarvestMill",new Rect(630,2,622,622),width*1.03f,new Vector2(302/622f,306/622f));
            blades.transform.localPosition=new Vector3(-302,-306,0)*(width*1.03f/622);
            blades.transform.localRotation=Quaternion.identity;
            return tower;
        }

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
                if(!cutting)
                {
                    if(working) houses[i].Find("Axle/Hub").Rotate(0,0,-38*dt);
                    continue;
                }
                // The race keeps flowing between orders. Engage the blade
                // only during a cut and leave each wheel at its own angle.
                var face=houses[i].Find("Paint").GetComponent<MeshRenderer>();
                face.GetPropertyBlock(props);
                props.SetFloat("_WheelTime",Repeat(props.GetFloat("_WheelTime")+dt,240));
                if(working) props.SetFloat("_CutTime",Repeat(props.GetFloat("_CutTime")+dt,12));
                face.SetPropertyBlock(props);
            }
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
                int stage=site.Stage;
                int x=site.X,z=site.Z;
                // The front apron can be shared with a road. Refresh its
                // ornaments when either side becomes a route.
                int key=stage+8*(int)site.Kind;
                if (RouteAt(x-1,z+1)) key|=64;
                if (RouteAt(x+1,z+1)) key|=128;
                if (!site.Complete && site.Planks>0) key|=256;
                if (!site.Complete && site.Stones>0) key|=512;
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
                    4 => FinishedBuilding(site.Kind,x,z),
                    _ => Construction(site,width)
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
