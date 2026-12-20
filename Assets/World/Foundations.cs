using UnityEngine;
using System.Collections.Generic;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        // Surveyed points on each illustration, left → near corner → right,
        // in top-left pixel coordinates of a 1050 x 700 atlas preview.
        static readonly Dictionary<(string,int),Vector2[]> Baselines=new Dictionary<(string,int),Vector2[]> {
            [("Riverside",0)]=Edge(30,384,252,503,505,385),
            [("Riverside",1)]=Edge(552,391,777,507,1025,386),
            [("Nordic",0)]=Edge(55,256,145,294,274,232),
            [("Nordic",1)]=Edge(383,247,513,310,692,220),
            [("Nordic",2)]=Edge(745,271,843,314,993,255),
            [("Nordic",3)]=Edge(28,595,173,670,330,588),
            [("Workshops",1)]=Edge(558,258,607,279,687,251),
            [("Workshops",2)]=Edge(707,235,925,337,1044,283)
        };
        static Vector2[] Edge(int ax,int ay,int bx,int by,int cx,int cy) =>
            new[]{new Vector2(ax,ay),new Vector2(bx,by),new Vector2(cx,cy)};
        readonly Dictionary<(string,int),Mesh> aligned=new Dictionary<(string,int),Mesh>();

        // The farm wall starts well behind the fence corner. Survey the
        // eaves independently, from the gable to the far post.
        static readonly Dictionary<(string,int),Vector4> Eaves=new Dictionary<(string,int),Vector4> {
            [("Nordic",1)]=new Vector4(490,176,660,103),
            [("Nordic",2)]=new Vector4(843,213,944,168),
            [("Workshops",2)]=new Vector4(855,175,1010,123)
        };

        // Centre the measured floor, not the transparent margins, on the
        // 3 by 2 body. The last row of the parcel is the entrance apron.
        Vector2 FloorPivot(string sheet,int tile,Rect crop,float width,bool flip)
        {
            var edge=Baselines[(sheet,tile)];
            float factor=sheets[sheet].width/1050f;
            float middle=(edge[0].x+edge[2].x)*.5f;
            float depth=(edge[2].x-edge[0].x)*.5f/Mathf.Sqrt(3);
            // Leave room to catch the falling water on the wheel side.
            float apron=(sheet=="Nordic" && tile==1 ? .24f : .5f)/Mathf.Sqrt(2);
            return new Vector2((middle*factor-crop.x)/crop.width+(flip?-1:1)*apron/width,
                1-((edge[1].y-depth)*factor-crop.y)/crop.height-apron/Mathf.Sqrt(3)/width*crop.width/crop.height);
        }

        // Fit both faces to the ground axes and carry the long eave angle
        // through the roof. Keeping each post in a single column avoids lean.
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
            bool fitted=Eaves.TryGetValue(key,out var eave);
            float start=fitted ? (eave.x*factor-crop.x)/crop.width : centre.x;
            float[] columns=start<centre.x ? new[]{0,left.x,start,centre.x,right.x,1} : new[]{0,left.x,centre.x,right.x,1};
            var vertices=new Vector3[columns.Length*4];
            var texcoords=new Vector2[vertices.Length];
            var indices=new int[(columns.Length-1)*18];
            for(int col=0;col<columns.Length;col++)
            {
                float u=columns[col];
                var end=u<centre.x ? left : right;
                float t=Mathf.Clamp01((u-centre.x)/(end.x-centre.x));
                float sill=Mathf.Lerp(centre.y,end.y,t);
                float rise=t*(Mathf.Abs(end.x-centre.x)*slope-(end.y-centre.y));
                float[] rows={0,sill,Mathf.Lerp(sill,1,.65f),1};
                float roofRise=0;
                if(fitted)
                {
                    float run=Mathf.Max(0,(u-start)*crop.width/factor);
                    float painted=(eave.y-eave.w)/(eave.z-eave.x);
                    rows[2]=1-((eave.y-run*painted)*factor-crop.y)/crop.height;
                    roofRise=(run-(eave.z-eave.x)*.35f)*(1/Mathf.Sqrt(3)-painted)*factor/crop.height;
                }
                for(int row=0;row<4;row++)
                {
                    int i=col*4+row;
                    texcoords[i]=new Vector2(u,rows[row]);
                    vertices[i]=new Vector3(u,rows[row]+(row<2 ? rise : roofRise),0);
                    if(col==columns.Length-1 || row==3) continue;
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
            int checkedFaces=0,checkedRoofs=0;
            foreach(var house in houses)
            {
                if(house.name=="Hall")
                {
                    if(house.Find("Timber hall").GetComponent<MeshFilter>().sharedMesh!=hall ||
                        hall.bounds.size.y<2 || hall.bounds.size.z<2) throw new System.Exception("Flat hall");
                    continue;
                }
                var filter=house.Find("Paint").GetComponent<MeshFilter>();
                if(filter.sharedMesh==quad) continue;
                var vertices=filter.sharedMesh.vertices;
                Vector3 Screen(int i) => View.WorldToScreenPoint(filter.transform.TransformPoint(vertices[i]));
                int far=vertices.Length-7;
                if(filter.sharedMesh.name=="Nordic1" || filter.sharedMesh.name=="Nordic2" || filter.sharedMesh.name=="Workshops2")
                {
                    var eave=Screen(far+1)-Screen(10);
                    if(Mathf.Abs(Mathf.Atan2(eave.y,Mathf.Abs(eave.x))*Mathf.Rad2Deg-30)>.02f)
                        throw new System.Exception("Roof angle: "+house.name);
                    checkedRoofs++;
                }
                foreach(int end in new[]{5,far})
                {
                    var v=Screen(end)-Screen(far-4);
                    if(Mathf.Abs(Mathf.Atan2(v.y,Mathf.Abs(v.x))*Mathf.Rad2Deg-30)>.02f)
                        throw new System.Exception("Foundation angle: "+house.name);
                    checkedFaces++;
                }
            }
            if(checkedFaces!=10 || checkedRoofs!=3) throw new System.Exception("Missing workshop faces");
            Debug.Log($"VALLEY foundations {checkedFaces} faces and {checkedRoofs} eaves at {Size}");
        }
    }
}
