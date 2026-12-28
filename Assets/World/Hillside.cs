using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        internal Mesh HillCottage() => CottageShell(true,4,"Hillside cottage",hillside:true);

        internal Mesh HillHouse(bool inset) =>
            CottageShell(false,4,Kind.FamilyCottage+" stage 4",inset:inset,hillside:true);

        void FinishStone(Mesh mesh)
        {
            mesh.Clear();
            mesh.SetVertices(vertices);
            mesh.SetColors(colours);
            mesh.SetTriangles(triangles,0);
            mesh.RecalculateNormals();
        }

        static readonly Color Gneiss=Dye(0x747684), Lichen=Dye(0x7d9160);

        // Staple the masonry into the bank course by course. Each run of
        // dressed stone reaches below both ends of the sloping turf.
        internal void Masonry(Mesh mesh,bool small,bool inset,float gate,System.Func<float,float,float> soil)
        {
            float centre=small ? -.5f : 0, width=small ? .79f : 1.26f;
            float front=small ? -.24f : -.49f, rear=small ? 1.24f : 2.27f;
            void Wall(float x,float z,float length,bool side)
            {
                const float pitch=.155f;
                int count=CeilToInt(length/.42f);
                float span=length/count;
                float Grade(float t) => side ? soil(x,z+t) : soil(x+t,z);
                for(int i=0;i<count;i++)
                {
                    float t=i*span;
                    float a=Grade(t),b=Grade(t+span);
                    int low=FloorToInt(Min(0,a,b)/pitch)-1;
                    int high=Max(1,CeilToInt(Max(a,b)/pitch));
                    if(!side && z==front) high=1;
                    for(int row=low;row<=high;row++)
                    {
                        float start=t+(i==0 || (row&1)==0 ? 0 : .095f);
                        float end=t+span+(i==count-1 || (row&1)==0 ? 0 : .095f);
                        float u=(start+end)*.5f;
                        float depth=.186f+.046f*Roll(), run=end-start-.007f;
                        var tone=Weather(row==high ? Ash : Color.Lerp(Gneiss,Stone,Roll()));
                        Block(side ? x : x+u,row*pitch-.028f,side ? z+u : z,
                            side ? depth : run,pitch-.004f,side ? run : depth,tone);
                    }
                }
            }
            Wall(centre-width,front,2*width,false);
            Wall(centre-width,rear,2*width,false);
            for(int side=-1;side<=1;side+=2)
                Wall(centre+side*width,front,rear-front,true);

            // The threshold is offset on the two-bed cottage. Keep the final
            // riser short of the walking row, even on a full rise.
            float top=small ? .092f : .204f;
            float door=small ? -.17f : 0;
            int steps=Max(1,CeilToInt((top-gate)/.17f));
            float startZ=small ? -.45f : -.54f;
            float tread=(.966f+startZ)/steps;
            for(int i=0;i<steps;i++)
            {
                float t=(float)i/steps;
                float y=Lerp(top,gate,t);
                float z=startZ-(i+.5f)*tread;
                float baseY=Min(gate,soil(door,z))-.095f;
                float widthStep=(small ? .64f : .805f)+t*.091f;
                Block(door,(y+baseY)/2,z,widthStep,y-baseY,tread-.004f,Weather(Stone));
                Block(door,y,z,widthStep+.025f,.043f,tread+.008f,Weather(Ash));
            }
            // The family porch extends beyond the body. Seat its oak posts on
            // separate plinths, leaving a clear passage down the middle.
            if(!small)
            {
                for(int side=-1;side<=1;side+=2)
                {
                    float x=side*.382f;
                    float low=Min(gate,soil(x,-.83f))-.085f;
                    Block(x,(low+.185f)/2,-.829f,.162f,.185f-low,.204f,Weather(Gneiss));
                    Block(x,.187f,-.829f,.188f,.073f,.232f,Ash);
                }
            }
            if(inset) GraniteBank();
            FinishStone(mesh);
        }

        // Fit a split outcrop over the rear bays. The front gable, flue and
        // both sides of the porch remain clear from the downhill bearings.
        void GraniteBank()
        {
            void Shelf(float x,float y,float z,float w,float h,float d)
            {
                var grey=Color.Lerp(Gneiss,Ash,Roll());
                Nodule(new Vector3(x,y,z),new Vector3(w,h,d),grey,Quaternion.identity,true);
                for(int j=0;j<4;j++)
                {
                    float u=Roll()-.5f,v=Roll()-.5f;
                    var point=new Vector3(x+u*w,y+h*(.952f-.56f*(u*u+v*v)),z+v*d);
                    Nodule(point,new Vector3(w*.42f,.08f,d*.46f),Weather(Lichen),true);
                }
            }
            for(int side=-1;side<=1;side+=2)
            {
                Shelf(side*1.14f,.62f,.35f,.31f,.71f,.49f);
                Shelf(side*1.10f,.98f,1.21f,.36f,1.11f,.86f);
                Shelf(side*.94f,1.12f,1.91f,.52f,1.20f,.57f);
                Shelf(side*.51f,1.45f,2.01f,.56f,1.12f,.44f);
                // Split posts and an oak arch carry the heavy turf over the porch.
                Block(side*.386f,.745f,-.827f,.109f,1.139f,.118f,Bark);
                Block(side*.386f,.264f,-.827f,.153f,.083f,.147f,Iron);
                Beam(new Vector3(side*.39f,1.034f,-.875f),new Vector3(side*.146f,1.314f,-.875f),.081f,Heart);
            }
            Block(0,1.336f,-.893f,.97f,.106f,.092f,Heart);
            Block(0,1.348f,-.946f,.172f,.139f,.031f,Red);
            Board(new Vector3(0,1.348f,-.973f),new Vector3(.081f,.081f,.025f),Gold,Quaternion.Euler(0,0,45));
        }

        // Four shallow nosings follow the same quarter-cell samples as the route.
        internal void StonePath(Mesh mesh,Vector3 start,Vector3 axis,System.Func<float,float,float> ground)
        {
            vertices.Clear();
            colours.Clear();
            triangles.Clear();
            float last=0;
            for(int i=0;i<4;i++)
            {
                var p=start+axis*((i+1)*.25f);
                float next=ground(p.x,-p.z)-start.y;
                float top=(next+last)*.5f+.031f;
                float width=.505f+Roll()*.066f;
                float z=i*.25f+.125f;
                float bottom=last-.173f;
                Block(0,(top+bottom)/2,z,width,top-bottom,.249f,Weather(Gneiss));
                Block(0,top,z,width+.025f,.037f,.246f,Weather(Ash));
                last=next;
            }
            FinishStone(mesh);
        }
    }

    public sealed partial class ValleyWorld
    {
        Mesh turfGable, hillGable, hillCottage;
        Mesh HillGable(bool inset)
        {
            ref Mesh model=ref (inset ? ref turfGable : ref hillGable);
            if(!model) model=Keep(new BuildingModel().HillHouse(inset));
            return model;
        }

        // Reuse a footing once its building or placement preview has gone away.
        readonly List<(Transform owner,Mesh mesh)> footings=new();

        void FitSlope(Transform root,Kind kind,int x,int z,int facing,int stage,bool inset)
        {
            if(kind is not (Kind.Cottage or Kind.FamilyCottage)) return;
            var frame=root.Find("Structure");
            if(stage==4 && kind==Kind.Cottage)
            {
                if(!hillCottage) hillCottage=Keep(new BuildingModel().HillCottage());
                frame.GetComponent<MeshFilter>().sharedMesh=hillCottage;
            }
            if(stage==4 && kind==Kind.FamilyCottage)
                frame.GetComponent<MeshFilter>().sharedMesh=HillGable(inset);
            float gate=Height(Town.GateX(x,facing,kind),Town.GateZ(z,facing,kind));
            float floor=Max(root.position.y,gate);
            frame.localPosition=Vector3.up*(floor-root.position.y);

            int index=footings.FindIndex(pair=>!pair.owner);
            if(index<0)
            {
                index=footings.Count;
                footings.Add((null,Keep(new Mesh {name="Dry stone foundations"})));
            }
            var mesh=footings[index].mesh;
            footings[index]=(root,mesh);
            float Soil(float u,float v)
            {
                var point=frame.TransformPoint(u,0,v);
                return Height(point.x,-point.z)-floor;
            }
            new BuildingModel().Masonry(mesh,kind==Kind.Cottage,inset && stage==4,gate-floor,Soil);
            var wall=Draw("Stone courses",mesh,solidSurface,root);
            wall.transform.localPosition=frame.localPosition;
            frame.GetComponent<MeshRenderer>().GetPropertyBlock(props);
            wall.SetPropertyBlock(props);
        }

        readonly List<MeshFilter> flights=new();
        readonly BuildingModel stairBuilder=new();
        int stairCount;
        (int map,int land,int x,int z) stairStamp=(-1,-1,0,0);
        void InvalidateSlopePaths() => stairStamp=(-1,-1,0,0);

        void RefreshHillside()
        {
            var stamp=(town.MapRevision,town.LandRevision,originX,originZ);
            if(stamp==stairStamp) return;
            stairStamp=stamp;
            stairCount=0;
            // Roads() has already resolved the visible cardinal edges. Visit
            // only east and south so an edge produces exactly one flight.
            int left=Max(-town.MapRadius,originX-n/2),right=Min(town.MapMaxCoord,originX+n/2);
            int top=Max(-town.MapRadius,originZ-n/2),bottom=Min(town.MapMaxCoord,originZ+n/2);
            for(int z=top;z<=bottom;z++)
            for(int x=left;x<=right;x++)
            {
                byte edges=mask[x+MapSide/2+(z+MapSide/2)*MapSide].g;
                if((edges&1)!=0) Flight(x,z,x+1,z);
                if((edges&4)!=0) Flight(x,z,x,z+1);
            }
            for(int i=stairCount;i<flights.Count;i++) flights[i].gameObject.SetActive(false);
        }

        void Flight(int x,int z,int u,int v)
        {
            var start=Ground(x,z);
            var end=Ground(u,v);
            if(start.y==end.y) return;
            if(start.y>end.y) (start,end)=(end,start);
            if(stairCount==flights.Count)
            {
                var mesh=Keep(new Mesh {name="Granite treads"});
                flights.Add(Draw("Stepped road",mesh,solidSurface).GetComponent<MeshFilter>());
            }
            var part=flights[stairCount++];
            var axis=new Vector3(end.x-start.x,0,end.z-start.z);
            part.gameObject.SetActive(true);
            part.transform.SetPositionAndRotation(start,Quaternion.LookRotation(axis));
            stairBuilder.StonePath(part.sharedMesh,start,axis,Height);
        }

#if VALLEY_PROOF
        public void VerifyHillside()
        {
            bool inset=false, supported=false;
            for(int i=0;i<town.Sites.Count;i++)
            {
                var s=town.Sites[i];
                if(!s.Complete || s.Kind is not (Kind.Cottage or Kind.FamilyCottage)) continue;
                var frame=houses[i].Find("Structure");
                var foot=houses[i].Find("Stone courses");
                var gate=Ground(s.GateX,s.GateZ);
                if(!foot || frame.position.y<gate.y-.001f || frame.up!=Vector3.up ||
                    foot.GetComponent<MeshRenderer>().bounds.min.y>gate.y+.001f)
                    throw new System.Exception("Unsupported hillside gate at "+s.X+", "+s.Z);
                if(town.InsetHome(s))
                {
                    if(frame.GetComponent<MeshFilter>().sharedMesh!=turfGable ||
                       foot.GetComponent<MeshRenderer>().bounds.max.y<frame.position.y+2)
                        throw new System.Exception("Missing granite shoulder or turf gable");
                    inset=true;
                }
                else if(foot.GetComponent<MeshRenderer>().bounds.min.y<frame.position.y-.3f) supported=true;
            }
            if(!inset || !supported || stairCount==0) throw new System.Exception("Incomplete hillside approach");
            for(int i=0;i<stairCount;i++)
            {
                var flight=flights[i];
                var start=flight.transform.position;
                var end=start+flight.transform.forward;
                if(!flight.gameObject.activeInHierarchy || flight.sharedMesh.vertexCount==0 ||
                   Abs(Height(start.x,-start.z)-start.y)>.001f || Height(end.x,-end.z)<=start.y)
                    throw new System.Exception("Misaligned stone flight at "+start);
            }
        }
#endif
    }
}
