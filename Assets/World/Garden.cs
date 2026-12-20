using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        const int Cells=Town.GardenSide;
        const int Stride=Cells+1;
        const float Width=1f/Town.Subdivisions;
        readonly Dictionary<Vector2Int,(Transform root,PlotKind kind,bool ripe)> beds = new Dictionary<Vector2Int,(Transform,PlotKind,bool)>();
        readonly HashSet<Vector2Int> occupied = new HashSet<Vector2Int>();
        readonly HashSet<Vector2Int> gardenTiles = new HashSet<Vector2Int>();
        readonly List<Vector2Int> removed = new List<Vector2Int>();
        MeshRenderer gardenGrid, marker;
        Material guide;
        Mesh lattice;
        GridFootprint guideBounds;
        readonly Vector3[] nodes = new Vector3[Stride*Stride];

        static Vector2Int Tile(int gx,int gz) => new Vector2Int(Town.Parent(gx),Town.Parent(gz));

        readonly Dictionary<Vector2Int,Transform> woodland = new Dictionary<Vector2Int,Transform>();

        void WoodlandPlots()
        {
            occupied.Clear();
            foreach (Plot tree in town.Trees)
            {
                var cell=Tile(tree.GX,tree.GZ);
                occupied.Add(cell);
                if(!woodland.TryGetValue(cell,out var root))
                {
                    root=Place("Nordic",5,cell.x,cell.y,1.22f,0);
                    woodland.Add(cell,root);
                    roadChanged=true;
                }
                root.localScale=Vector3.one*Lerp(.25f,1,tree.Growth);
            }
            foreach (var find in town.Finds)
            {
                if(!town.Known(find.X,find.Z)) continue;
                var cell=new Vector2Int(find.X,find.Z);
                occupied.Add(cell);
                if(woodland.ContainsKey(cell)) continue;
                var root=Detail(11,find.X,find.Z,.88f);
                Detail(8,find.X-.3f,find.Z+.22f,.48f,root);
                Detail(9,find.X+.24f,find.Z+.28f,.42f,root);
                woodland.Add(cell,root);
                roadChanged=true;
            }
            if(woodland.Count==occupied.Count) return;
            removed.Clear();
            foreach(var pair in woodland)
                if(!occupied.Contains(pair.Key)) removed.Add(pair.Key);
            foreach(var cell in removed)
            {
                Destroy(woodland[cell].gameObject);
                woodland.Remove(cell);
            }
            roadChanged=true;
        }

        void Gardens()
        {
            WoodlandPlots();
            occupied.Clear();
            foreach (var plot in town.Plots)
            {
                var cell=new Vector2Int(plot.GX,plot.GZ);
                occupied.Add(cell);
                if (!beds.TryGetValue(cell,out var bed) || bed.kind!=plot.Kind || bed.ripe!=plot.Ripe)
                {
                    if (bed.root) Destroy(bed.root.gameObject);
                    float x=Town.FineCentre(cell.x), z=Town.FineCentre(cell.y);
                    bool odd=((cell.x+cell.y)&1)!=0;
                    bool fence=plot.Kind==PlotKind.Fence;
                    int tile=PlotTile(plot.Kind,cell.x,cell.y);
                    var root=Root(plot.Kind.ToString(),x,z);
                    if (plot.Kind==PlotKind.Plant && plot.Ripe)
                    {
                        // Leave the binding and bundled stems for the carried sheaf.
                        Rect grain=HarvestCell(3);
                        grain.height*=.55f;
                        float width=Width*(odd ? 1.13f : 1.21f);
                        Frame(Draw("Wheat",quad,paint,root),"Harvest",grain,width,
                            new Vector2(.5f,.05f),flip:odd,sway:.025f);
                    }
                    else Detail(tile,x,z,Width*(fence ? .91f : .93f),root);
                    var soil=Draw("Bed",quad,shade,root);
                    soil.transform.localRotation=Quaternion.Euler(90,0,0);
                    soil.transform.localPosition=new Vector3(-Width*.5f,.01f,-Width*.5f);
                    soil.transform.localScale=new Vector3(Width,Width,1);
                    props.Clear();
                    props.SetFloat("_Bed",plot.Kind==PlotKind.Plant ? 2 : 1);
                    soil.SetPropertyBlock(props);
                    bed=(root,plot.Kind,plot.Ripe);
                    beds[cell]=bed;
                    gardenTiles.Add(Tile(cell.x,cell.y));
                    roadChanged=true;
                }
                if (plot.Kind==PlotKind.Plant && !plot.Ripe)
                {
                    var plant=bed.root.GetChild(0);
                    float size=Lerp(.35f,.86f,plot.Growth);
                    plant.localScale=Vector3.one*size;
                }
            }
            if (beds.Count==occupied.Count) return;
            removed.Clear();
            gardenTiles.Clear();
            foreach (var pair in beds)
            {
                if (occupied.Contains(pair.Key)) gardenTiles.Add(Tile(pair.Key.x,pair.Key.y));
                else
                {
                    Destroy(pair.Value.root.gameObject);
                    removed.Add(pair.Key);
                }
            }
            foreach (var cell in removed) beds.Remove(cell);
            roadChanged=true;
        }

        Material Guide => guide ? guide : (guide=Keep(new Material(Resources.Load<Shader>("GardenGuide"))));

        static int PlotTile(PlotKind kind,int gx,int gz) =>
            kind==PlotKind.Flowers ? ((gx+gz)%2!=0 ? 8 : 9) :
            kind==PlotKind.Fence ? 12 : kind==PlotKind.Stone ? 10 : 11;

        Transform sample;
        int sampleTile;
        public void HideGarden()
        {
            if(gardenGrid) gardenGrid.enabled=false;
            if(sample) sample.gameObject.SetActive(false);
        }

        public void ShowSpot(int gx,int gz,PlotKind kind,bool valid)
        {
            bool forest=kind==PlotKind.Fell || kind==PlotKind.Gather || kind==PlotKind.Sapling;
            GuideArea(forest ? Town.StepArea(Town.Parent(gx),Town.Parent(gz)) : new GridFootprint(gx,gz,1,1),valid);
            bool show=valid && !forest && kind!=PlotKind.Clear && kind!=PlotKind.Harvest;
            if(!show)
            {
                if(sample) sample.gameObject.SetActive(false);
                return;
            }
            int tile=PlotTile(kind,gx,gz);
            float x=Town.FineCentre(gx),z=Town.FineCentre(gz);
            if(!sample || tile!=sampleTile)
            {
                if(sample) Destroy(sample.gameObject);
                sampleTile=tile;
                sample=Detail(tile,x,z,Width*(kind==PlotKind.Fence ? .91f : .93f));
            }
            sample.position=Ground(x,z);
            sample.gameObject.SetActive(true);
        }

        // Subdivide the ground mesh only so the single outline follows elevation.
        void GuideArea(GridFootprint area,bool valid)
        {
            if (!gardenGrid)
            {
                lattice=Keep(new Mesh {name="Garden lattice"});
                var uv=new Vector2[nodes.Length];
                var indices=new int[Cells*Cells*6];
                for(int j=0;j<=Cells;j++)
                    for(int i=0;i<=Cells;i++)
                    {
                        int n=j*Stride+i;
                        uv[n]=new Vector2((float)i/Cells,(float)j/Cells);
                        if(i==Cells || j==Cells) continue;
                        int k=(Cells*j+i)*6;
                        indices[k]=n; indices[k+1]=n+1; indices[k+2]=n+Stride;
                        indices[k+3]=n+1; indices[k+4]=n+Stride+1; indices[k+5]=n+Stride;
                    }
                lattice.vertices=nodes;
                lattice.uv=uv;
                lattice.triangles=indices;
                gardenGrid=Draw("Garden lattice",lattice,Guide);
                gardenGrid.enabled=false;
            }
            if (!gardenGrid.enabled || area.GX!=guideBounds.GX || area.GZ!=guideBounds.GZ || area.Width!=guideBounds.Width)
            {
                guideBounds=area;
                float step=area.Width*Width/Cells;
                for(int j=0;j<=Cells;j++)
                    for(int i=0;i<=Cells;i++)
                        nodes[j*Stride+i]=Ground(area.GX*Width-.5f+i*step,area.GZ*Width-.5f+j*step);
                lattice.vertices=nodes;
                lattice.RecalculateBounds();
                gardenGrid.enabled=true;
            }
            props.Clear();
            props.SetFloat("_Invalid",valid?0:1);
            gardenGrid.SetPropertyBlock(props);
        }

        void VillagerMarker()
        {
            int index=town.Controlled;
            if(index<0 || index>=walkers.Count)
            {
                if(marker) marker.enabled=false;
                return;
            }
            if(!marker)
            {
                marker=Draw("Controlled villager",quad,Guide);
                props.Clear();
                props.SetFloat("_Marker",1);
                marker.SetPropertyBlock(props);
            }
            marker.enabled=true;
            float size=Clamp(Size*.054f,.135f,.78f);
            var camera=View.transform;
            marker.transform.rotation=camera.rotation;
            marker.transform.localScale=new Vector3(size,size,1);
            var feet=walkers[index].Root.position;
            float offset=1.025f+.023f*Sin(clock*3);
            // At garden zoom the cap can be above the visible frame.
            if (View.WorldToViewportPoint(feet+camera.up*(offset+size)).y>.92f)
                offset=-size-.10f;
            marker.transform.position=feet-camera.right*(size*.5f)+camera.up*offset;
        }
    }
}
