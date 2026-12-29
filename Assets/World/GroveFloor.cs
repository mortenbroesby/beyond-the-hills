using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        // Only the ridge neighbourhood. The layer never participates in groves,
        // whose entries can become real clearing jobs.
        GroveFloor groveFloor;

        void DressWoodland()
        {
            if(!town.Hillside) return;
            groveFloor ??= new GroveFloor(this);
            groveFloor.Refresh();
        }

#if VALLEY_PROFILE && !UNITY_EDITOR
        internal void MeasureGrove(bool rebuild) => groveFloor.Refresh(rebuild);
#endif

        sealed class GroveFloor
        {
            const int Radius=17, Side=Radius*2+1;
            readonly ValleyWorld world;
            readonly Town town;
            readonly Mesh mesh;
            readonly Material leaves;
            readonly byte[] shade=new byte[Side*Side], planted=new byte[Side*Side];
            readonly List<Vector3> vertices=new();
            readonly List<Color32> colors=new();
            readonly List<int> triangles=new();
            int lastLand=-1;
            bool sculpted;

            public GroveFloor(ValleyWorld world)
            {
                this.world=world;
                town=world.town;
                mesh=world.Keep(new Mesh {name="Woodland edge"});
                leaves=world.Keep(new Material(Resources.Load<Shader>("Woodland")));
                leaves.SetTexture("_Survey",world.knowledge);
                System.Array.Resize(ref world.outdoors,world.outdoors.Length+1);
                world.outdoors[^1]=leaves;
                world.Draw(mesh.name,mesh,leaves);
            }

            // Overlapping crowns share one patch. Distance from a trunk
            // grades the outer flowers into fern fans and fallen leaves.
            void Crown(int x,int z)
            {
                if(!town.Known(x,z)) return;
                int u=x-town.HighlandX+Radius, v=z-town.HighlandZ+Radius;
                for(int j=Max(0,v-3);j<=Min(Side-1,v+3);j++)
                for(int i=Max(0,u-3);i<=Min(Side-1,u+3);i++)
                {
                    int d=(i-u)*(i-u)+(j-v)*(j-v);
                    int k=j*Side+i;
                    shade[k]=(byte)Max(shade[k],d<=1 ? 3 : d<=4 ? 2 : d<=9 ? 1 : 0);
                }
            }

            public void Refresh(bool rebuild=false)
            {
                leaves.SetVector("_Origin",world.paint.GetVector("_Origin"));
                System.Array.Clear(shade,0,shade.Length);
                foreach(var (root,area,tree) in world.groves)
                    if(tree && root.gameObject.activeSelf)
                        Crown(Town.Parent(area.GX),Town.Parent(area.GZ));
                foreach(var tree in town.Trees)
                    Crown(Town.Parent(tree.GX),Town.Parent(tree.GZ));

                bool changed=rebuild || lastLand!=town.LandRevision || sculpted!=world.Sculpted;
                for(int k=0;k<shade.Length;k++)
                {
                    int x=town.HighlandX+k%Side-Radius, z=town.HighlandZ+k/Side-Radius;
                    if(shade[k]>0)
                    {
                        if(!town.Known(x,z) || town.Bank(x,z) || town.Water(x,z) ||
                            town.Occupied(Town.StepArea(x,z)) || town.PendingClear(x,z)) shade[k]=0;
                        else if(town.Road(x-1,z) || town.Road(x+1,z) || town.Road(x,z-1) || town.Road(x,z+1))
                            shade[k]=1;
                    }
                    if(planted[k]!=shade[k]) changed=true;
                }
                if(!changed) return;
                lastLand=town.LandRevision;
                sculpted=world.Sculpted;
                vertices.Clear();
                triangles.Clear();
                colors.Clear();
                for(int k=0;k<shade.Length;k++)
                {
                    planted[k]=shade[k];
                    if(shade[k]!=0) Patch(town.HighlandX+k%Side-Radius,town.HighlandZ+k/Side-Radius,shade[k]);
                }
                mesh.Clear();
                mesh.indexFormat=vertices.Count>65535 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
                mesh.SetVertices(vertices);
                mesh.SetColors(colors);
                mesh.SetTriangles(triangles,0);
            }

            uint seed;
            float Roll()
            {
                seed=unchecked(seed*1664525u+1013904223u);
                return (seed>>8)*(1f/16777216);
            }

            // A tapered strip with its own bend and a lighter tip.
            void Blade(Vector3 a,Vector3 tip,Vector3 across,Color dye,float bend=0)
            {
                int n=vertices.Count;
                var mid=(a+tip)*.5f+Vector3.up*bend;
                vertices.Add(a); vertices.Add(mid-across); vertices.Add(mid+across); vertices.Add(tip);
                colors.Add(dye*.61f); colors.Add(dye); colors.Add(dye); colors.Add(dye*1.24f);
                triangles.Add(n); triangles.Add(n+1); triangles.Add(n+2);
                triangles.Add(n+2); triangles.Add(n+1); triangles.Add(n+3);
            }

            static Vector3 Direction(float angle) => new Vector3(Cos(angle),0,Sin(angle));

            void Patch(int x,int z,int depth)
            {
                seed=unchecked((uint)(x*73856093 ^ z*19349663));
                Roll(); // Mix adjacent seed values before choosing a patch.
                float pick=Roll(), angle=Roll()*6.28f;
                // Break up the carpet at the outer edge of the surveyed patch.
                int edge=Radius-Max(Abs(x-town.HighlandX),Abs(z-town.HighlandZ));
                if(edge<3 && Roll()>.25f*(edge+1)) return;
                if(pick>(depth==1 ? .17f : depth==2 ? .46f : .76f)) return;
                var root=world.Ground(x+.30f*(Roll()-.5f),z+.30f*(Roll()-.5f));
                if(depth==3)
                {
                    for(int i=0;i<10;i++)
                    {
                        var dir=Direction(angle+i*2.4f);
                        var a=root+dir*(.05f+.15f*Roll());
                        var b=a+Direction(6.28f*Roll())*.105f;
                        a.y=world.Height(a.x,-a.z)+.012f;
                        b.y=world.Height(b.x,-b.z)+.012f;
                        Blade(a,b,Vector3.Cross(b-a,Vector3.up)*.29f,
                            Color.Lerp(new Color(.37f,.22f,.095f),new Color(.71f,.49f,.21f),Roll()),.008f);
                    }
                    if(pick<.42f) { Fern(root,angle); return; }
                }
                bool flowers=depth<3 && pick<.085f;
                Tuft(root,angle,flowers);
                if(Roll()<.56f)
                {
                    var second=world.Ground(x+.5f*(Roll()-.5f),z+.5f*(Roll()-.5f));
                    Tuft(second,angle+.61f,flowers);
                }
            }

            void Tuft(Vector3 root,float angle,bool flowers)
            {
                for(int i=0;i<8;i++)
                {
                    var dir=Direction(angle+i*2.4f);
                    var tip=root+dir*(.07f+.12f*Roll())+Vector3.up*(.09f+.15f*Roll());
                    Blade(root,tip,Vector3.Cross(dir,Vector3.up)*.025f,
                        Color.Lerp(new Color(.24f,.39f,.14f),new Color(.69f,.76f,.27f),Roll()),.04f);
                    if(!flowers || i>3) continue;
                    for(int j=0;j<5;j++)
                    {
                        var petal=Direction(j*1.257f+angle);
                        Blade(tip,tip+petal*.047f+Vector3.up*.025f,Vector3.Cross(petal,Vector3.up)*.023f,
                            angle<3 ? new Color(.86f,.69f,1) : new Color(1,.87f,.49f));
                    }
                }
            }

            void Fern(Vector3 root,float angle)
            {
                for(int i=0;i<6;i++)
                {
                    var dir=Direction(angle+i*2.4f);
                    var side=Vector3.Cross(dir,Vector3.up);
                    var tip=root+dir*(.18f+.09f*Roll())+Vector3.up*(.14f+.16f*Roll());
                    var green=Color.Lerp(new Color(.19f,.43f,.22f),new Color(.55f,.72f,.24f),Roll());
                    Blade(root,tip,side*.018f,green,.09f);
                    for(int j=1;j<=4;j++)
                    {
                        float t=j*.19f;
                        var stem=Vector3.Lerp(root,tip,t)+Vector3.up*(.09f*(1-Abs(2*t-1)));
                        for(int sign=-1;sign<=1;sign+=2)
                            Blade(stem,stem+dir*.067f+side*(sign*.085f*(1-t)),dir*.021f,green,.014f);
                    }
                }
            }
        }
    }
}
