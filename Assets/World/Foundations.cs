using UnityEngine;
using System.Collections.Generic;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        // Surveyed points on each illustration, left → near corner → right,
        // in top-left pixel coordinates of a 1050 x 700 atlas preview.
        static readonly Dictionary<(string,int),Vector2[]> Baselines=new Dictionary<(string,int),Vector2[]> {
            [("Nordic",0)]=Edge(55,256,145,294,274,232),
            [("Nordic",1)]=Edge(474,294,513,310,692,220),
            [("Nordic",2)]=Edge(745,271,843,314,993,255),
            [("Nordic",3)]=Edge(28,595,173,670,330,588),
            [("Workshops",0)]=Edge(29,266,119,300,311,244),
            [("Workshops",1)]=Edge(558,258,607,279,687,251),
            [("Workshops",2)]=Edge(707,235,925,337,1044,283)
        };
        static Vector2[] Edge(int ax,int ay,int bx,int by,int cx,int cy) =>
            new[]{new Vector2(ax,ay),new Vector2(bx,by),new Vector2(cx,cy)};
        readonly Dictionary<(string,int),Mesh> aligned=new Dictionary<(string,int),Mesh>();

        // Split the two painted faces at the corner. Keep posts vertical, leave
        // the roofline intact and fit the sill to the camera's ground axes.
        Mesh Foundation(string sheet,int tile,Rect crop)
        {
            var key=(sheet,tile);
            if(!Baselines.TryGetValue(key,out var edge)) return quad;
            if(aligned.TryGetValue(key,out var ready)) return ready;
            float factor=sheets[sheet].width/1050f;
            float ratio=crop.width/crop.height;
            Vector2 UV(Vector2 point) => new Vector2((point.x*factor-crop.x)/crop.width,
                1-(point.y*factor-crop.y)/crop.height);
            var centre=UV(edge[1]);
            var left=UV(edge[0]);
            var right=UV(edge[2]);
            float slope=ratio/Mathf.Sqrt(3);
            var vertices=new Vector3[20];
            var texcoords=new Vector2[20];
            var indices=new int[72];
            float[] columns={0,left.x,centre.x,right.x,1};
            for(int col=0;col<columns.Length;col++)
            {
                float u=columns[col];
                var end=u<centre.x ? left : right;
                float t=Mathf.Clamp01((u-centre.x)/(end.x-centre.x));
                float sill=Mathf.Lerp(centre.y,end.y,t);
                float rise=t*(Mathf.Abs(end.x-centre.x)*slope-(end.y-centre.y));
                float[] rows={0,sill,Mathf.Lerp(sill,1,.65f),1};
                for(int row=0;row<4;row++)
                {
                    int i=col*4+row;
                    texcoords[i]=new Vector2(u,rows[row]);
                    vertices[i]=new Vector3(u,rows[row]+(row<2 ? rise : 0),0);
                    if(col==4 || row==3) continue;
                    int k=6*(col*3+row);
                    indices[k]=i; indices[k+1]=i+1; indices[k+2]=i+5;
                    indices[k+3]=i; indices[k+4]=i+5; indices[k+5]=i+4;
                }
            }
            var mesh=Keep(new Mesh {name=sheet+tile,vertices=vertices,uv=texcoords,triangles=indices});
            aligned.Add(key,mesh);
            return mesh;
        }

        public void VerifyFoundations()
        {
            int checkedFaces=0;
            foreach(var house in houses)
            {
                var filter=house.Find("Paint").GetComponent<MeshFilter>();
                if(filter.sharedMesh==quad) continue;
                var vertices=filter.sharedMesh.vertices;
                Vector3 Screen(int i) => View.WorldToScreenPoint(filter.transform.TransformPoint(vertices[i]));
                foreach(int end in new[]{5,13})
                {
                    var v=Screen(end)-Screen(9);
                    if(Mathf.Abs(Mathf.Atan2(v.y,Mathf.Abs(v.x))*Mathf.Rad2Deg-30)>.02f)
                        throw new System.Exception("Foundation angle: "+house.name);
                    checkedFaces++;
                }
            }
            if(checkedFaces!=12) throw new System.Exception("Missing workshop faces");
            Debug.Log($"VALLEY foundations {checkedFaces} faces at {Size}");
        }
    }
}
