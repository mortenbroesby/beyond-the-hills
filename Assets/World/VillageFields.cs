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

        Mesh rail,gatePost,stake;

        void Fence(Transform house,Site farm)
        {
            if(!rail) rail=Keep(new BuildingModel().FieldRail(false));
            if(!gatePost) gatePost=Keep(new BuildingModel().FieldRail(true));
            // Leave an opening on the exposed edge nearest the gate, never into a wall.
            var body=Town.Body(farm.X,farm.Z,farm.Facing,Kind.Farm);
            var edges=new System.Collections.Generic.List<(int x,int z,int dx,int dz)>();
            var soil=new HashSet<(int x,int z)>();
            foreach(var p in farm.Field) if(p.Tilled) soil.Add((p.X,p.Z));
            var pending=new Queue<(int x,int z)>();
            var visited=new HashSet<(int x,int z)>();
            int gate=-1,best=int.MaxValue;
            void Edge(int x,int z,int dx,int dz)
            {
                int nx=x+dz,nz=z-dx;
                if(soil.Contains((nx,nz)))
                {
                    if(visited.Add((nx,nz))) pending.Enqueue((nx,nz));
                    return;
                }
                int distance=Mathf.Abs(nx-farm.GateX)+Mathf.Abs(nz-farm.GateZ);
                if(distance<best && !body.Overlaps(Town.StepArea(nx,nz)))
                {
                    best=distance;
                    gate=edges.Count;
                }
                edges.Add((x,z,dx,dz));
            }
            // Disconnected patches each need an entrance.
            foreach(var square in soil)
            {
                if(!visited.Add(square)) continue;
                edges.Clear();
                gate=-1;
                best=int.MaxValue;
                pending.Enqueue(square);
                while(pending.Count>0)
                {
                    var (x,z)=pending.Dequeue();
                    Edge(x,z,1,0); Edge(x,z,-1,0);
                    Edge(x,z,0,1); Edge(x,z,0,-1);
                }
                DrawEdges();
            }
            void DrawEdges()
            {
                for(int i=0;i<edges.Count;i++)
                {
                    var (x,z,dx,dz)=edges[i];
                    Vector3 End(int sign)
                    {
                        int nx=x+sign*dx,nz=z+sign*dz;
                        // Meet the next panel at the same inset corner, including inside bends.
                        float reach=!soil.Contains((nx,nz)) ? .45f :
                            soil.Contains((nx+dz,nz-dx)) ? .55f : .5f;
                        return Ground(x+dz*.45f+sign*dx*reach,z-dx*.45f+sign*dz*reach);
                    }
                    var a=End(-1);
                    var b=End(1);
                    var part=Draw("Rail",i==gate ? gatePost : rail,solidSurface,house).transform;
                    part.position=(a+b)*.5f;
                    part.localScale=new Vector3((b-a).magnitude,1,1);
                    var forward=Vector3.Cross(b-a,Vector3.up);
                    part.rotation=Quaternion.LookRotation(forward,Vector3.Cross(forward,b-a));
#if VALLEY_PROOF
                    foreach(var vertex in (i==gate ? gatePost : rail).vertices)
                    {
                        var v=part.TransformPoint(vertex);
                        if(!soil.Contains((Mathf.RoundToInt(v.x),Mathf.RoundToInt(-v.z))) ||
                            i==gate && vertex.x>-.4f) throw new System.Exception("Field rail clearance");
                    }
#endif
                }
            }
        }

        sealed class FieldView
        {
            public readonly (Transform root,int stage)[] Rows;
            public Transform Rails;
            public int Revision;
            public FieldView(int length) => Rows=new (Transform,int)[length];
        }

        // A growing crop changes just its own row. Rails change only when new ground opens.
        void FieldRows(Transform house,Site site,FieldView view)
        {
            if(!view.Rails || view.Revision!=site.FieldRevision)
            {
                if(view.Rails)
                {
                    view.Rails.gameObject.SetActive(false);
                    Destroy(view.Rails.gameObject);
                }
                view.Revision=site.FieldRevision;
                view.Rails=Root("Perimeter",site.X,site.Z);
                view.Rails.SetParent(house,true);
                Fence(view.Rails,site);
            }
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
