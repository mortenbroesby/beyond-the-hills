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

        void Gardens()
        {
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
                    int tile=fence ? 12 : plot.Kind==PlotKind.Flowers ? (odd ? 8 : 9) : plot.Ripe ? 3 : 11;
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
                    props.SetFloat("_Bed",fence ? 1 : 2);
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

        // Follow the terrain at every crossing, including negative map coordinates.
        public void GardenCursor(int gx,int gz,bool show)
        {
            if (!show)
            {
                if (gardenGrid) gardenGrid.enabled=false;
                return;
            }
            GuideArea(new GridFootprint(Town.GardenStart(gx),Town.GardenStart(gz),Cells,Cells),gx,gz,0);
        }

        void GuideArea(GridFootprint area,int gx,int gz,int previewState)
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
                        uv[n]=new Vector2(i,j);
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
            props.SetVector("_Cell",new Vector4(gx-area.GX,gz-area.GZ,Cells,previewState));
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
