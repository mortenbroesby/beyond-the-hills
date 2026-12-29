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

        static readonly Color Gneiss=Dye(0x747684);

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
                    int high=inset || !side && z==front ? 1 : Max(1,CeilToInt(Max(a,b)/pitch));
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

            // One dressed threshold. Its back seats in the wall and the toe
            // narrows toward the walking row, even when the door is off-centre.
            float door=small ? -.17f : 0;
            float start=small ? -.31f : -.55f;
            float half=small ? .36f : .28f;
            const float end=-1.05f, toe=.245f;
            float left=soil(-toe,end),right=soil(toe,end);
            // A single cap and two worn flags share the same grade. Sink
            // the skirt past the lowest corner so there is no daylight below.
            float bottom=Min(Min(left,right),Min(soil(door-half,start),soil(door+half,start)))-.15f;
            float lip=start-.14f;
            SplitStone(door,.211f,(start+lip)*.5f,half*2,.211f-bottom,start-lip+.05f,Ash);
            for(int side=-1;side<=1;side+=2)
            {
                int first=vertices.Count;
                SplitStone(side*half*.5f,0,(lip+end)*.5f,half,.4f,lip-end,Weather(Stone));
                for(int i=first;i<vertices.Count;i++)
                {
                    var p=vertices[i];
                    float across=p.x/half;
                    float t=InverseLerp(lip,end,p.z);
                    p.x=Lerp(door+half*across,toe*across,t);
                    float path=Lerp(left,right,(across+1)*.5f);
                    p.y=p.y<-.2f ? bottom : p.y+Lerp(.207f,path+.029f,t);
                    vertices[i]=p;
                }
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
            // Set the sill at the gate. The rising ground meets the sides
            // and rear while the entrance faces the open walking row.
            float floor=inset ? gate : Max(root.position.y,gate);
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
            new BuildingModel().Masonry(mesh,kind==Kind.Cottage,inset,gate-floor,Soil);
            var wall=Draw("Stone courses",mesh,solidSurface,root);
            wall.transform.localPosition=frame.localPosition;
            frame.GetComponent<MeshRenderer>().GetPropertyBlock(props);
            wall.SetPropertyBlock(props);
        }

#if VALLEY_PROOF
        public void VerifyThresholds()
        {
            for(int i=0;i<town.Sites.Count;i++)
            {
                var site=town.Sites[i];
                if(!site.Complete || site.Kind is not (Kind.Cottage or Kind.FamilyCottage)) continue;
                var foot=houses[i].Find("Stone courses");
                foreach(int side in new[]{-1,1})
                {
                    bool seated=false;
                    foreach(var vertex in foot.GetComponent<MeshFilter>().sharedMesh.vertices)
                    {
                        if(vertex.z>-.92f || side*vertex.x<.16f) continue;
                        var p=foot.TransformPoint(vertex);
                        if(p.y<Height(p.x,-p.z)-.04f) seated=true;
                    }
                    if(!seated) throw new System.Exception("Exposed threshold at "+site.X+","+site.Z+" side "+side);
                }
            }
        }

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
                       Abs(frame.position.y-gate.y)>.001f ||
                       foot.GetComponent<MeshRenderer>().bounds.max.y>frame.position.y+.32f)
                        throw new System.Exception("Family cottage must sit at the approach without a rock shell");
                    inset=true;
                }
                else if(foot.GetComponent<MeshRenderer>().bounds.min.y<frame.position.y-.3f) supported=true;
            }
            if(!inset || !supported) throw new System.Exception("Incomplete hillside approach");
        }
#endif
    }
}
