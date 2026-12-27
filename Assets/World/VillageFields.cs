using System.Collections.Generic;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        static int FieldStage(Site farm,int i)
        {
            int ticks=farm.Beds[i];
            if(ticks==0) return farm.Field[i].Tilled ? 0 : -1;
            if(farm.IsBarley(i)) return ticks<Site.NeedsCare ? 5 : ticks<Site.Ripe ? 6 : 7;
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
            var triangles=new int[steps*steps*6];
            var centre=Ground(x,z);
            for(int j=0;j<=steps;j++)
            for(int i=0;i<=steps;i++)
            {
                int k=j*side+i;
                float u=i/(float)steps-.5f,v=j/(float)steps-.5f;
                bool end=j==0 && (ends&1)!=0 || j==steps && (ends&2)!=0;
                float ridge=end ? 0 : (i%4==2 ? 1 : i%2==1 ? .66f : 0);
                points[k]=Ground(x+u,z+v)-centre+Vector3.up*Mathf.Lerp(.009f,Crest,ridge);
                uv[k]=new Vector2(ridge,end ? 0 : i%4==1 ? 1 : i%4==3 ? -1 : 0);
                if(i==steps || j==steps) continue;
                int t=(j*steps+i)*6;
                triangles[t]=k; triangles[t+1]=k+1; triangles[t+2]=k+side;
                triangles[t+3]=k+1; triangles[t+4]=k+side+1; triangles[t+5]=k+side;
            }
            mesh=Keep(new Mesh {name="Raised grain rows",vertices=points,uv=uv,triangles=triangles});
            soils.Add(key,mesh);
            return mesh;
        }

#if VALLEY_PROOF
        public void CheckFurrows(int index)
        {
            Refresh(0);
            var farm=town.Sites[index];
            int count=0;
            for(int i=0;i<farm.Field.Length;i++)
            {
                var cell=farm.Field[i];
                var soil=fields[index].Rows[i].root.Find("Soil");
                if((soil!=null)!=cell.Tilled) throw new System.Exception("Soil before tilling or lost after harvest");
                if(!soil) continue;
                count++;
                int peaks=0;
                foreach(var local in soil.GetComponent<MeshFilter>().sharedMesh.vertices)
                {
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
        readonly Mesh[] fieldGrain=new Mesh[3];

        sealed class FieldView
        {
            public readonly (Transform root,int stage,int ends)[] Rows;
            public FieldView(int length) => Rows=new (Transform,int,int)[length];
        }

        // A growing crop changes just its own row.
        void FieldRows(Transform house,Site site,FieldView view)
        {
            for(int i=0;i<site.Beds.Length;i++)
            {
                int stage=FieldStage(site,i);
                var (x,z)=site.BedAt(i);
                int ends=stage<0 ? 0 : (tilled.Contains((x,z-1)) ? 0 : 1) |
                    (tilled.Contains((x,z+1)) ? 0 : 2);
                var old=view.Rows[i];
                if(old.root && old.stage==stage && old.ends==ends) continue;
                if(old.root)
                {
                    old.root.gameObject.SetActive(false);
                    Destroy(old.root.gameObject);
                }
                var row=Root("Field "+(i+1),x,z);
                row.SetParent(house,true);
                view.Rows[i]=(row,stage,ends);
                if(stage<0)
                {
                    if(!stake) stake=Keep(new BuildingModel().FieldStake());
                    Draw("Planned crop",stake,solidSurface,row);
                    continue;
                }
                Draw("Soil",FieldSoil(x,z,ends),grainSoil,row);
                if(stage==0) continue;
                bool barley=site.IsBarley(i);
                int growth=stage is 4 or 7 ? 2 : stage is 1 or 5 ? 0 : 1;
                // Half a row of clearance on both sides gives the same pitch across tiles.
                if(!fieldGrain[growth]) fieldGrain[growth]=Keep(GrainModel.Crop(growth,true));
                int rows=barley ? 3 : 2;
                for(int j=0;j<2*rows;j++)
                {
                    var crop=Draw(barley ? "Barley" : "Wheat",fieldGrain[growth],solidSurface,row).transform;
                    crop.position=Ground(x+(j%2==0 ? -.25f : .25f),z+(j/2+.5f)/rows-.5f)+Vector3.up*Crest;
                    crop.localRotation=Quaternion.Euler(0,90*j,0);
                    // Quarter turns swap the short and long axes of barley clumps.
                    crop.localScale=!barley ? new Vector3(1.3f,stage==2 ? .55f : 1,1.3f) :
                        j%2==0 ? new Vector3(1.3f,.78f,.87f) : new Vector3(.87f,.78f,1.3f);
                }
            }
        }
    }
}
