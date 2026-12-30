using System.Collections.Generic;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        const int CutGrain=17;
        static int FieldStage(Site farm,int i)
        {
            int ticks=farm.Beds[i];
            if(ticks==0) return farm.Field[i].Stubble ? CutGrain : farm.Field[i].Tilled ? 0 : -1;
            var crop=farm.Field[i].Crop;
            if(!crop.Grain())
            {
                int ripe=farm.RipeAt(i);
                return (crop==Crop.Carrot ? 8 : crop==Crop.Potato ? 11 : 14)+(ticks>=ripe ? 2 : ticks*3<ripe ? 0 : 1);
            }
            if(crop==Crop.Barley) return ticks<Site.NeedsCare ? 5 : ticks<Site.Ripe ? 6 : 7;
            return ticks<Site.NeedsCare ? 1 : ticks==Site.NeedsCare ? 2 : ticks<Site.Ripe ? 3 : 4;
        }

        // Both grains have two columns a half tile apart. A trough at the
        // centre and both sides lets neighbouring columns share a low edge.
        const float Crest=.088f;
        readonly HashSet<(int x,int z)> tilled=new();
        readonly Dictionary<(int,int,int,int,int,int,int),Mesh> soils=new();

        void IndexTilledGround()
        {
            tilled.Clear();
            foreach(var farm in town.Sites)
                foreach(var cell in farm.Field)
                    if(cell.Tilled) tilled.Add((cell.X,cell.Z));
        }

        // Match the landscape diagonal even on hills. Sample the full surface
        // only once per slope and pair of open ends.
        Mesh FieldSoil(int x,int z,int ends)
        {
            int level=town.Rise(x,z);
            int Delta(int dx,int dz) => town.Rise(x+dx,z+dz)-level;
            var key=(Delta(-1,0),Delta(1,0),Delta(0,-1),Delta(0,1),Delta(-1,1),Delta(1,-1),ends);
            if(soils.TryGetValue(key,out var mesh)) return mesh;
            const int steps=8, side=steps+1;
            var points=new Vector3[side*side];
            var uv=new Vector2[points.Length];
            // Batching may put vertex positions in world space. Keep the
            // footprint in its own UV channel for the perimeter fade.
            var tile=new Vector2[points.Length];
            var triangles=new int[steps*steps*6];
            var centre=Ground(x,z);
            for(int j=0;j<=steps;j++)
            for(int i=0;i<=steps;i++)
            {
                int k=j*side+i;
                float u=i/(float)steps-.5f,v=j/(float)steps-.5f;
                tile[k]=new Vector2(u,v);
                bool end=j==0 && (ends&1)!=0 || j==steps && (ends&2)!=0;
                float ridge=end ? 0 : (i%4==2 ? 1 : i%2==1 ? .66f : 0);
                points[k]=Ground(x+u,z+v)-centre+Vector3.up*Mathf.Lerp(.009f,Crest,ridge);
                uv[k]=new Vector2(ridge,end ? 0 : i%4==1 ? 1 : i%4==3 ? -1 : 0);
                if(i==steps || j==steps) continue;
                int t=(j*steps+i)*6;
                triangles[t]=k; triangles[t+1]=k+1; triangles[t+2]=k+side;
                triangles[t+3]=k+1; triangles[t+4]=k+side+1; triangles[t+5]=k+side;
            }
            mesh=Keep(new Mesh {name="Raised grain rows",vertices=points,uv=uv,uv2=tile,triangles=triangles});
            soils.Add(key,mesh);
            return mesh;
        }

#if VALLEY_PROOF
        public void CheckFarmPaths(Site farm,bool present)
        {
            var map=paths.GetPixels32();
            for(int z=farm.Z-1;z<=farm.Z+1;z++)
            for(int x=farm.X-1;x<=farm.X+1;x++)
            {
                if(x==farm.X && z==farm.Z) continue;
                var cell=map[x+MapSide/2+(z+MapSide/2)*MapSide];
                if((cell.a!=0)!=present || cell.g!=town.RoadEdges(x,z)) throw new System.Exception("Farm path "+x+","+z);
            }
        }

        public void CheckFurrows(int index)
        {
            Refresh(0);
            var farm=town.Sites[index];
            int count=0;
            var adjacent=new (int x,int z)[]{(0,-1),(0,1),(-1,0),(1,0),(-1,-1),(1,-1),(-1,1),(1,1)};
            for(int i=0;i<farm.Field.Length;i++)
            {
                var cell=farm.Field[i];
                var soil=fields[index].Rows[i].root.Find("Soil");
                if((soil!=null)!=cell.Tilled) throw new System.Exception("Soil before tilling or lost after harvest");
                if(!soil) continue;
                count++;
                soil.GetComponent<MeshRenderer>().GetPropertyBlock(props);
                var sides=props.GetVector("_Sides");
                var corners=props.GetVector("_Corners");
                for(int bit=0;bit<8;bit++)
                {
                    var (dx,dz)=adjacent[bit];
                    bool present=town.Sites.Exists(s=>System.Array.Exists(s.Field,p=>
                        p.Tilled && p.X==cell.X+dx && p.Z==cell.Z+dz));
                    if((bit<4 ? sides[bit] : corners[bit-4])!=(present ? 1 : 0))
                        throw new System.Exception("Incorrect tilled perimeter");
                }
                int peaks=0;
                var mesh=soil.GetComponent<MeshFilter>().sharedMesh;
                var vertices=mesh.vertices;
                var tile=mesh.uv2;
                for(int k=0;k<vertices.Length;k++)
                {
                    var local=vertices[k];
                    if(tile.Length!=vertices.Length || tile[k]!=new Vector2(local.x,-local.z))
                        throw new System.Exception("Lost local soil coordinates");
                    var v=soil.TransformPoint(local);
                    float rise=v.y-Height(v.x,-v.z);
                    if(rise<0 || rise>.101f) throw new System.Exception("Soil outside relief bounds");
                    if(Mathf.Abs(local.x)==.25f && local.z==0 && rise>=.06f) peaks++;
                    if(Mathf.Abs(local.x)==.5f && rise>.02f) throw new System.Exception("Raised side seam");
                    if(Mathf.Abs(local.z)!=.5f || Mathf.Abs(local.x)!=.25f) continue;
                    bool joined=town.Sites.Exists(s=>System.Array.Exists(s.Field,p=>
                        p.Tilled && p.X==cell.X && p.Z==cell.Z-Mathf.Sign(local.z)));
                    if(joined ? rise<.06f : rise>.02f) throw new System.Exception("Field end mismatch");
                }
                if(peaks!=2) throw new System.Exception("Expected two raised planting rows");
            }
            if(count==0) throw new System.Exception("Missing worked ground");
        }
#endif

        Mesh stake;
        readonly Mesh[,] fieldGrain=new Mesh[2,3];
        Mesh stubble;

        sealed class FieldView
        {
            public readonly (Transform root,int stage,int neighbours,bool lastRow)[] Rows;
            public FieldView(int length) => Rows=new (Transform,int,int,bool)[length];
        }

        // A growing crop changes just its own row.
        void FieldRows(Transform house,Site site,FieldView view)
        {
            // One harvester per farm. During the final stroke leave the row
            // ahead of the blade. A cancelled job shows all the stems again.
            int cutting=-1,gathering=-1;
            foreach(var w in town.Workers)
                if(w.Task==Work.Harvest && w.Timer<=20 && town.Sites[w.SiteIndex]==site)
                {
                    if(Reaping(w))
                    {
                        if(w.Timer<=BindTicks) gathering=w.Field;
                        else cutting=w.Field;
                    }
                    else if(w.Timer<=RootLiftTicks && Digging(w)) gathering=w.Field;
                    break;
                }
            for(int i=0;i<site.Beds.Length;i++)
            {
                bool lastRow=i==cutting;
                int stage=i==gathering ? 0 : FieldStage(site,i);
                var (x,z)=site.BedAt(i);
                int Link(int dx,int dz,int bit) => tilled.Contains((x+dx,z+dz)) ? 1<<bit : 0;
                int neighbours=stage<0 ? 0 :
                    Link(0,-1,0) | Link(0,1,1) | Link(-1,0,2) | Link(1,0,3) |
                    Link(-1,-1,4) | Link(1,-1,5) | Link(-1,1,6) | Link(1,1,7);
                var old=view.Rows[i];
                if(old.root && old.stage==stage && old.neighbours==neighbours && old.lastRow==lastRow) continue;
                if(old.root)
                {
                    old.root.gameObject.SetActive(false);
                    Destroy(old.root.gameObject);
                }
                var row=Root("Field "+(i+1),x,z);
                row.SetParent(house,true);
                view.Rows[i]=(row,stage,neighbours,lastRow);
                if(stage<0)
                {
                    if(!stake) stake=Keep(new BuildingModel().FieldStake());
                    Draw("Planned crop",stake,solidSurface,row);
                    continue;
                }
                // Only the two row ends change the mesh. The perimeter blend
                // also needs diagonals for the inside corners of L-shaped plots.
                var soil=Draw("Soil",FieldSoil(x,z,~neighbours&3),grainSoil,row);
                float Joined(int bit) => (neighbours>>bit)&1;
                props.Clear();
                props.SetVector("_Sides",new Vector4(Joined(0),Joined(1),Joined(2),Joined(3)));
                props.SetVector("_Corners",new Vector4(Joined(4),Joined(5),Joined(6),Joined(7)));
                soil.SetPropertyBlock(props);
                if(stage==0) continue;
                // Vary the plants without moving the bases off the two soil crests.
                float Variation(int j) => Mathf.Sin(x*51.7f+z*13.9f+j*7.83f);
                if(stage==CutGrain)
                {
                    if(!stubble) stubble=Keep(GrainModel.Stubble());
                    for(int j=0;j<4;j++)
                    {
                        var straw=Draw("Stubble",stubble,solidSurface,row).transform;
                        straw.position=Ground(x+(j%2==0 ? -.25f : .25f),z+(j<2 ? -.25f : .25f))+Vector3.up*Crest;
                        straw.localRotation=Quaternion.Euler(0,90*j+Variation(j)*22,0);
                    }
                    continue;
                }
                var plant=site.Field[i].Crop;
                if(!plant.Grain())
                {
                    var mesh=PlantMesh(plant,(stage-8)%3);
                    for(int j=0;j<4;j++)
                    {
                        var roots=Draw(plant.ToString(),mesh,plantSurface,row).transform;
                        roots.position=Ground(x+(j%2==0 ? -.25f : .25f),z+(j<2 ? -.25f : .25f)+.041f*Variation(j+8))
                            +Vector3.up*(Crest-.03f);
                        roots.localRotation=Quaternion.Euler(0,90*j+Variation(j)*47,0);
                        roots.localScale=Vector3.one*(1+.1f*Variation(j));
                    }
                    continue;
                }
                bool barley=plant==Crop.Barley;
                int growth=stage is 4 or 7 ? 2 : stage is 1 or 5 ? 0 : 1;
                // Half a row of clearance on both sides gives the same pitch across tiles.
                ref Mesh grain=ref fieldGrain[barley ? 1 : 0,growth];
                if(!grain) grain=Keep(GrainModel.Crop(growth,true,barley));
                int rows=barley ? 3 : 2;
                for(int j=lastRow ? 2*(rows-1) : 0;j<2*rows;j++)
                {
                    var crop=Draw(barley ? "Barley" : "Wheat",grain,plantSurface,row).transform;
                    crop.position=Ground(x+(j%2==0 ? -.25f : .25f),z+(j/2+.5f)/rows-.5f)+Vector3.up*Crest;
                    crop.localRotation=Quaternion.Euler(0,90*j+Variation(j)*13,0);
                    float height=1+.088f*Variation(j);
                    // Quarter turns swap the short and long axes of barley clumps.
                    crop.localScale=!barley ? new Vector3(1.3f,stage==2 ? .66f*height : height,1.3f) :
                        j%2==0 ? new Vector3(1.3f,.78f*height,.87f) : new Vector3(.87f,.78f*height,1.3f);
                }
            }
        }
    }
}
