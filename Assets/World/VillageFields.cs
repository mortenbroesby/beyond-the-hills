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

        // Each tile crosses six terrain triangles. Reuse the same soil mesh on like slopes.
        readonly System.Collections.Generic.Dictionary<(int,int,int,int,int,int),Mesh> soils=new();

        Mesh FieldSoil(int x,int z)
        {
            int level=town.Rise(x,z);
            int Delta(int dx,int dz) => town.Rise(x+dx,z+dz)-level;
            var slope=(Delta(-1,0),Delta(1,0),Delta(0,-1),Delta(0,1),Delta(-1,1),Delta(1,-1));
            if(soils.TryGetValue(slope,out var mesh)) return mesh;
            var points=new Vector3[9];
            var uv=new Vector2[9];
            var centre=Ground(x,z);
            for(int j=0;j<3;j++)
            for(int i=0;i<3;i++)
            {
                points[j*3+i]=Ground(x+(i-1)*.5f,z+(j-1)*.5f)-centre+Vector3.up*.012f;
                uv[j*3+i]=new Vector2(i*.5f,1-j*.5f);
            }
            mesh=Keep(new Mesh {name="Field soil",vertices=points,uv=uv,
                triangles=new[]{0,1,3,1,4,3, 1,2,4,2,5,4, 3,4,6,4,7,6, 4,5,7,5,8,7}});
            soils.Add(slope,mesh);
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

        sealed class FieldView
        {
            public readonly (Transform root,int stage)[] Rows;
            public FieldView(int length) => Rows=new (Transform,int)[length];
        }

        // A growing crop changes just its own row.
        void FieldRows(Transform house,Site site,FieldView view)
        {
            for(int i=0;i<site.Beds.Length;i++)
            {
                int stage=FieldStage(site,i);
                var old=view.Rows[i];
                if(old.root && old.stage==stage) continue;
                if(old.root)
                {
                    old.root.gameObject.SetActive(false);
                    Destroy(old.root.gameObject);
                }
                var (x,z)=site.BedAt(i);
                var row=Root("Field "+(i+1),x,z);
                row.SetParent(house,true);
                view.Rows[i]=(row,stage);
                if(stage<0)
                {
                    if(!stake) stake=Keep(new BuildingModel().FieldStake());
                    Draw("Planned crop",stake,solidSurface,row);
                    continue;
                }
                var soil=Draw("Soil",FieldSoil(x,z),shade,row);
                props.Clear();
                props.SetFloat("_Bed",3);
                soil.SetPropertyBlock(props);
                if(stage==0) continue;
                bool barley=site.IsBarley(i);
                int growth=stage is 4 or 7 ? 2 : stage is 1 or 5 ? 0 : 1;
                // Half a row of clearance on both sides gives the same pitch across tiles.
                int rows=barley ? 3 : 2;
                for(int j=0;j<2*rows;j++)
                {
                    var crop=Draw(barley ? "Barley" : "Wheat",Wheat(growth),solidSurface,row).transform;
                    crop.position=Ground(x+(j%2==0 ? -.25f : .25f),z+(j/2+.5f)/rows-.5f);
                    crop.localRotation=Quaternion.Euler(0,90*j,0);
                    // Quarter turns swap the short and long axes of barley clumps.
                    crop.localScale=!barley ? new Vector3(1.3f,stage==2 ? .55f : 1,1.3f) :
                        j%2==0 ? new Vector3(1.3f,.78f,.87f) : new Vector3(.87f,.78f,1.3f);
                }
            }
        }
    }
}
