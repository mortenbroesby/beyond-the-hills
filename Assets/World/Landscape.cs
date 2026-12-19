using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        Texture2D paths;
        readonly Color32[] mask = new Color32[64*64];
        readonly List<Transform> groves = new List<Transform>();
        readonly List<Transform> houses = new List<Transform>();
        readonly List<int> stages = new List<int>();

        void Landscape()
        {
            const int n=240;
            var vertices = new Vector3[(n+1)*(n+1)];
            var indices = new int[n*n*6];
            for (int j=0; j<=n; j++)
                for (int i=0; i<=n; i++)
                {
                    int k=j*(n+1)+i;
                    vertices[k]=Ground(i*.75f-90,j*.75f-90);
                    if (i==n || j==n) continue;
                    int t=(j*n+i)*6;
                    indices[t]=k; indices[t+1]=k+1; indices[t+2]=k+n+1;
                    indices[t+3]=k+1; indices[t+4]=k+n+2; indices[t+5]=k+n+1;
                }
            var mesh=Keep(new Mesh { vertices=vertices, triangles=indices });
            mesh.RecalculateNormals();
            paths=Keep(new Texture2D(64,64,TextureFormat.RGBA32,false,true) {wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Point});
            paths.SetPixels32(mask);
            paths.Apply();
            terrain.mainTexture=sheets["Grass"];
            terrain.SetTexture("_Clover",sheets["Clover"]);
            terrain.SetTexture("_Routes",paths);
            Draw("Meadow and stream",mesh,terrain);
            Bridge();
            var rand = new System.Random(391);
            float Roll() => (float)rand.NextDouble();
            for (int j=0;j<3750;j++)
            {
                float x=Roll()*100-50, z=Roll()*100-50;
                if (Abs(x-8)<2 || x*x+z*z<22) continue;
                bool inner=Abs(x)<=26 && Abs(z)<=26;
                float forest=PerlinNoise(18+x*.092f,23+z*.092f);
                if (inner && Roll()>(Abs(x)<10 && Abs(z)<9 ? .22f : SmoothStep(.08f,.99f,(forest-.32f)*2.6f))) continue;
                float width=inner ? 1.24f+Roll()*(forest+.57f) : 1.5f+Roll()*1.8f;
                var tree=Place("Nordic",Roll()<.34f+.23f*Sin(z*.25f) ? 4 : 5,x,z,width,width*.36f);
                if (inner) groves.Add(tree);
            }
            for (float z=-25;z<=25;z+=.42f+Roll()*.72f)
            {
                if (Abs(z)<.95f) continue;
                float bend=8-.18f*Sin(z*.82f)-.12f*Sin(z*1.7f);
                float bank=1.14f+.14f*Cos(z*.98f);
                foreach (int side in new[]{-1,1})
                    Place("Yard",3,bend+side*(bank+Roll()*.11f),z,.34f+Roll()*.63f,.19f);
            }
            Flowers(rand);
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
                    int k=x+32+(z+32)*64;
                    byte built=(byte)(town.Road(x,z) ? 255 : 0);
                    byte wear=(byte)Max(built,Min(210,town.Worn(x,z)*37));
                    byte links=(byte)town.Edges(x,z);
                    if (mask[k].r==wear && mask[k].g==built && mask[k].b==links) continue;
                    mask[k]=new Color32(wear,built,links,255);
                    dirty=true;
                }
            if (!dirty) return;
            roadChanged=true;
            paths.SetPixels32(mask);
            paths.Apply();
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
                int key=stage+4*(int)site.Kind;
                int x=site.X,z=site.Z;
                if (i<houses.Count)
                {
                    if (stages[i]==key && houses[i].position==Ground(x,z)) continue;
                    Destroy(houses[i].gameObject);
                }
                else { houses.Add(null); stages.Add(-1); }
                changes=true;
                stages[i]=key;
                houses[i]=stage switch {
                    0 => Place("Yard",0,x,z,3.45f,1.38f),
                    1 => Place("Yard",1,x,z,3.48f,1.38f),
                    2 => Place("Nordic",3,x,z,3.56f,1.38f),
                    _ => site.Kind switch {
                        Kind.Hall => Place("Workshops",0,x,z,3.88f,1.47f),
                        Kind.Woodcutter => Place("Nordic",0,x,z,3.15f,1.3f),
                        Kind.Sawmill => Place("Nordic",1,x,z,3.95f,1.48f),
                        Kind.Quarry => Place("Workshops",1,x,z,3.5f,1.33f),
                        Kind.Farm => Place("Workshops",2,x,z,3.67f,1.39f),
                        Kind.Windmill => Place("Workshops",3,x,z,3.92f,1.49f),
                        _ => Place("Nordic",2,x,z,3.58f,1.36f)
                    }
                };
                houses[i].name=site.Kind.ToString();
                Outfit(houses[i],site);
            }
            if (changes || roadChanged)
            {
                foreach (var tree in groves)
                {
                    float x=tree.position.x,z=-tree.position.z;
                    int cellX=RoundToInt(x),cellZ=RoundToInt(z);
                    bool clear=town.Road(cellX,cellZ) || town.Worn(cellX,cellZ)>0;
                    if(tree.name=="Nordic" && (town.Worn(cellX+1,cellZ-1)>0 || x*x+z*z<22)) clear=true;
                    foreach (var site in town.Sites)
                        if (Abs(x-site.X)<1.83f && Abs(z-site.Z)<1.83f) { clear=true; break; }
                    tree.gameObject.SetActive(!clear);
                }
                roadChanged=false;
            }
        }
        bool roadChanged;
    }
}
