using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        static int FieldStage(Site farm,int i)
        {
            int ticks=farm.Beds[i];
            if(farm.IsBarley(i)) return ticks<Site.NeedsCare ? 5 : ticks<Site.Ripe ? 6 : 7;
            return ticks==0 ? 0 : ticks<Site.NeedsCare ? 1 : ticks==Site.NeedsCare ? 2 : ticks<Site.Ripe ? 3 : 4;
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
                points[j*3+i]=Ground(x+(i-1)*.46f,z+(j-1)*.46f)-centre+Vector3.up*.012f;
                uv[j*3+i]=new Vector2(i*.5f,1-j*.5f);
            }
            mesh=Keep(new Mesh {name="Field soil",vertices=points,uv=uv,
                triangles=new[]{0,1,3,1,4,3, 1,2,4,2,5,4, 3,4,6,4,7,6, 4,5,7,5,8,7}});
            soils.Add(slope,mesh);
            return mesh;
        }

        Mesh rail,gatePost;

        void Fence(Transform house,Site farm)
        {
            if(!rail) rail=Keep(new BuildingModel().FieldRail(false));
            if(!gatePost) gatePost=Keep(new BuildingModel().FieldRail(true));
            // Leave an opening on the exposed edge nearest the gate, never into a wall.
            var body=Town.Body(farm.X,farm.Z,farm.Facing,Kind.Farm);
            var edges=new System.Collections.Generic.List<(int x,int z,int dx,int dz)>();
            int gate=-1,best=int.MaxValue;
            void Edge(int x,int z,int dx,int dz)
            {
                int nx=x+dz,nz=z-dx;
                if(farm.HasSquare(nx,nz)) return;
                int distance=Mathf.Abs(nx-farm.GateX)+Mathf.Abs(nz-farm.GateZ);
                if(distance<best && !body.Overlaps(Town.StepArea(nx,nz)))
                {
                    best=distance;
                    gate=edges.Count;
                }
                edges.Add((x,z,dx,dz));
            }
            int visited=0;
            void Visit(int index)
            {
                if((visited & (1<<index))!=0) return;
                visited|=1<<index;
                var p=farm.Field[index];
                Edge(p.X,p.Z,1,0); Edge(p.X,p.Z,-1,0);
                Edge(p.X,p.Z,0,1); Edge(p.X,p.Z,0,-1);
                for(int j=0;j<farm.Field.Length;j++)
                    if(Mathf.Abs(p.X-farm.Field[j].X)+Mathf.Abs(p.Z-farm.Field[j].Z)==1) Visit(j);
            }
            // Disconnected patches each need an entrance.
            for(int n=0;n<farm.Field.Length;n++)
            {
                if((visited & (1<<n))!=0) continue;
                edges.Clear();
                gate=-1;
                best=int.MaxValue;
                Visit(n);
                DrawEdges();
            }
            void DrawEdges()
            {
                for(int i=0;i<edges.Count;i++)
                {
                    var (x,z,dx,dz)=edges[i];
                    var a=Ground(x+(dz-dx)*.49f,z-(dx+dz)*.49f);
                    var b=Ground(x+(dz+dx)*.49f,z+(dz-dx)*.49f);
                    var part=Draw("Rail",i==gate ? gatePost : rail,solidSurface,house).transform;
                    part.position=(a+b)*.5f;
                    var forward=Vector3.Cross(b-a,Vector3.up);
                    part.rotation=Quaternion.LookRotation(forward,Vector3.Cross(forward,b-a));
                }
            }
        }

        void FieldRows(Transform house,Site site)
        {
            if(site.Extended) Fence(house,site);
            for(int i=0;i<site.Beds.Length;i++)
            {
                var (x,z)=site.BedAt(i);
                if(RouteAt(x,z)) continue;
                var row=Root("Field "+(i+1),x,z);
                row.SetParent(house,true);
                var soil=Draw("Soil",FieldSoil(x,z),shade,row);
                props.Clear();
                props.SetFloat("_Bed",2);
                soil.SetPropertyBlock(props);
                int stage=FieldStage(site,i);
                if(stage==0) continue;
                bool barley=site.IsBarley(i);
                int growth=stage is 4 or 7 ? 2 : stage is 1 or 5 ? 0 : 1;
                for(int j=0;j<(barley ? 6 : 4);j++)
                {
                    var crop=Draw(barley ? "Barley" : "Wheat",Wheat(growth),solidSurface,row).transform;
                    crop.position=Ground(x+(j%2==0 ? -.215f : .215f),z+(barley ? (j/2-1)*.29f : j<2 ? -.215f : .215f));
                    crop.localRotation=Quaternion.Euler(0,90*j,0);
                    crop.localScale=barley ? new Vector3(.8f,.78f,.8f) : new Vector3(1,stage==2 ? .55f : 1,1);
                }
            }
        }
    }
}
