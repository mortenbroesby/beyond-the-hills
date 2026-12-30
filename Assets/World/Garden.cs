using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        const float Width=1f/Town.Subdivisions;
        readonly Dictionary<Vector2Int,(Transform root,PlotKind kind,MeshFilter crop,int joins)> beds = new();
        readonly Mesh[,] crops=new Mesh[System.Enum.GetValues(typeof(Crop)).Length,3];
        Mesh PlantMesh(Crop crop,int stage)
        {
            ref Mesh mesh=ref crops[(int)crop,stage];
            if(!mesh) mesh=Keep(crop.Grain() ? GrainModel.Crop(stage,false,crop==Crop.Barley) : GrainModel.GardenPlant(crop,stage));
            return mesh;
        }
        readonly HashSet<Vector2Int> occupied = new HashSet<Vector2Int>();
        readonly HashSet<Vector2Int> gardenTiles = new HashSet<Vector2Int>();
        readonly List<Vector2Int> removed = new List<Vector2Int>();
        MeshRenderer gardenGrid;
        Material guide,placementGuide;
        Mesh lattice;
        GridFootprint guideBounds;
        Vector3[] nodes;

        static Vector2Int Tile(int gx,int gz) => new Vector2Int(Town.Parent(gx),Town.Parent(gz));

        readonly Dictionary<Vector2Int,Transform> woodland = new Dictionary<Vector2Int,Transform>();
        readonly Dictionary<Plot,(Transform root,int stage,bool limbed)> managed=new();
        readonly HashSet<Plot> workingFirs=new();
        readonly Mesh[] limbedFirs=new Mesh[3];
        readonly Dictionary<Vector2Int,Plot> firTiles=new();
        readonly List<Plot> cut=new();
        readonly Mesh[] youngFirs=new Mesh[3];
        readonly Mesh[,] crowns=new Mesh[(int)WoodOrder.Release,5];

        Mesh Crown(WoodOrder species,int stage)
        {
            if(species==WoodOrder.Fir) return firs[0];
            ref Mesh crown=ref crowns[(int)species,stage];
            if(!crown) crown=Keep(FirModel.Crown(species,stage));
            return crown;
        }

        readonly Texture2D[] profiles=new Texture2D[(int)WoodOrder.Release];
        public Texture2D TreeProfile(WoodOrder species)
        {
            ref Texture2D icon=ref profiles[(int)species];
            if(!icon) icon=Keep(FirModel.Profile(Crown(species,3)));
            return icon;
        }

        Material treePlan;
        readonly List<MeshRenderer> plans=new();
        int planned;
        internal int PlannedTrees => planned;
        public void PreviewTrees(List<(int X,int Z)> cells,WoodOrder species)
        {
            if(species>=WoodOrder.Release) return;
            foreach(var p in cells)
            {
                if(firTiles.ContainsKey(new Vector2Int(p.X,p.Z))) continue;
                var mesh=Crown(species,3);
                if(planned==plans.Count)
                {
                    if(!treePlan) treePlan=Keep(new Material(Resources.Load<Shader>("TreePlan")));
                    plans.Add(Draw("Planned tree",mesh,treePlan));
                }
                var tree=plans[planned++];
                tree.GetComponent<MeshFilter>().sharedMesh=mesh;
                tree.transform.position=Ground(p.X,p.Z);
                tree.transform.localScale=Vector3.one*.61f;
                tree.enabled=true;
            }
        }

        int FirStage(Plot tree) => tree.Ripe ?
            tree.Species==WoodOrder.Apple && (town.CurrentSeason==Season.Winter || tree.PickedDay==town.Day) ? 4 : 3 : tree.Growth>=2f/3 ? 2 : tree.Growth>=1f/3 ? 1 : 0;
        static float FirSize(int stage) => stage switch { 0=>.29f, 1=>.47f, 2=>.69f, _=>1 };

        internal void VerifyGrove(Plot growing=null,int expected=-1)
        {
            if(managed.Count!=town.Trees.Count) throw new System.Exception("Stale fir");
            foreach(var tree in town.Trees)
            {
                var cell=Tile(tree.GX,tree.GZ);
                var (root,stage,limbed)=managed[tree];
                if(tree==growing && stage!=expected) throw new System.Exception("Expected fir stage "+expected);
                var shape=root.Find("Boughs").GetComponent<MeshFilter>().sharedMesh;
                if((tree.Species!=WoodOrder.Fir ? crowns[(int)tree.Species,stage]!=shape : tree.Ripe ? System.Array.IndexOf(limbed ? limbedFirs : firs,shape)<0 || shape.bounds.size.z<.7f : youngFirs[stage]!=shape) ||
                    root.position!=Ground(cell.x,cell.y) || !Approximately(root.localScale.y,FirSize(stage)))
                    throw new System.Exception("Fir shape or growth "+cell);
            }
        }

        void SetLowerBranches(Transform root,bool limbed)
        {
            var boughs=root.Find("Boughs").GetComponent<MeshFilter>();
            int i=System.Array.IndexOf(limbed ? firs : limbedFirs,boughs.sharedMesh);
            if(!limbedFirs[i]) limbedFirs[i]=Keep(FirModel.Build(325+i,limbed:true));
            boughs.sharedMesh=limbed ? limbedFirs[i] : firs[i];
        }

        void ManagedFirs(float delta,bool reduced)
        {
            // Plot identity survives a cut even when the same cell is replanted.
            firTiles.Clear();
            foreach(var tree in town.Trees) firTiles.Add(Tile(tree.GX,tree.GZ),tree);
            cut.Clear();
            foreach(var tree in managed.Keys)
                if(!firTiles.TryGetValue(Tile(tree.GX,tree.GZ),out var current) || current!=tree) cut.Add(tree);
            foreach(var tree in cut)
            {
                var root=managed[tree].root;
                managed.Remove(tree);
                if(tree.Ripe && !reduced) StartFall(root);
                else Destroy(root.gameObject);
                roadChanged=true;
            }
            UpdateFalls(delta,reduced);
            workingFirs.Clear();
            foreach(var w in town.Workers)
                if(w.Task==Work.Chop && w.X==w.PickupX && w.Z==w.PickupZ &&
                    firTiles.TryGetValue(new Vector2Int(w.PickupX,w.PickupZ),out var fir) &&
                    fir.Ripe && fir.Species==WoodOrder.Fir) workingFirs.Add(fir);
            foreach(var tree in town.Trees)
            {
                int stage=FirStage(tree);
                bool limbed=workingFirs.Contains(tree);
                if(managed.TryGetValue(tree,out var previous))
                {
                    if(stage==previous.stage)
                    {
                        if(limbed!=previous.limbed)
                        {
                            SetLowerBranches(previous.root,limbed);
                            managed[tree]=(previous.root,stage,limbed);
                        }
                        continue;
                    }
                    Destroy(previous.root.gameObject);
                }
                else roadChanged=true;
                var cell=Tile(tree.GX,tree.GZ);
                var root=Fir(cell.x,cell.y,FirSize(stage));
                if(tree.Species!=WoodOrder.Fir)
                {
                    var boughs=root.Find("Boughs");
                    boughs.GetComponent<MeshFilter>().sharedMesh=Crown(tree.Species,stage);
                    props.Clear();
                    props.SetFloat("_Canopy",tree.Species==WoodOrder.Pine ? 1 : 2);
                    boughs.GetComponent<MeshRenderer>().SetPropertyBlock(props);
                }
                else if(stage<3)
                {
                    if(!youngFirs[stage]) youngFirs[stage]=Keep(FirModel.Build(325+stage,2+stage*2));
                    root.Find("Boughs").GetComponent<MeshFilter>().sharedMesh=youngFirs[stage];
                }
                if(limbed) SetLowerBranches(root,true);
                managed[tree]=(root,stage,limbed);
            }
        }

        void WoodlandPlots()
        {
            occupied.Clear();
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

        Mesh boulderMesh;
        readonly Dictionary<Vector2Int,Transform> boulders=new();

        void SurfaceStone()
        {
            occupied.Clear();
            int range=CeilToInt(Size*(View.aspect+2))+2;
            foreach(var rock in town.BouldersNear(RoundToInt(Centre.x),RoundToInt(Centre.y),range))
            {
                var cell=new Vector2Int(rock.x,rock.z);
                occupied.Add(cell);
                if(boulders.ContainsKey(cell)) continue;
                if(!boulderMesh) boulderMesh=Keep(new BuildingModel().Boulder());
                var root=Root("Boulder",cell.x,cell.y);
                root.localRotation=Quaternion.Euler(0,cell.x*73+cell.y*27,0);
                Draw("Granite",boulderMesh,solidSurface,root);
                boulders.Add(cell,root);
            }
            removed.Clear();
            foreach(var pair in boulders)
                if(!occupied.Contains(pair.Key)) removed.Add(pair.Key);
            foreach(var cell in removed)
            {
                Destroy(boulders[cell].gameObject);
                boulders.Remove(cell);
            }
        }

        public Vector2Int BoulderCell(Vector2 point,Vector2Int ground)
        {
            var ray=View.ScreenPointToRay(point);
            float nearest=float.PositiveInfinity;
            foreach(var pair in boulders)
                if(HitSurface(pair.Value.GetChild(0),ray,ref nearest)) ground=pair.Key;
            return ground;
        }

        readonly Dictionary<(PlotKind,int,bool),Mesh> ornaments=new();
        readonly Dictionary<Vector2Int,PlotKind> borders=new();

        int Joins(Vector2Int cell,PlotKind kind)
        {
            if(kind!=PlotKind.Hedge && kind!=PlotKind.StoneWall) return 0;
            int Match(Vector2Int step,int bit) => borders.TryGetValue(cell+step,out var next) && next==kind ? bit : 0;
            return Match(Vector2Int.right,1)|Match(Vector2Int.left,2)|Match(Vector2Int.up,4)|Match(Vector2Int.down,8);
        }

        Mesh OrnamentMesh(PlotKind kind,int joins,bool preview=false)
        {
            if(!ornaments.TryGetValue((kind,joins,preview),out var mesh))
                ornaments[(kind,joins,preview)]=mesh=Keep(new BuildingModel().Ornament(kind,joins,preview));
            return mesh;
        }

        void Gardens(float delta,bool reduced)
        {
            SurfaceStone();
            ManagedFirs(delta,reduced);
            WoodlandPlots();
            BerryBeds();
            borders.Clear();
            foreach(var p in town.Plots)
                if(p.Kind is PlotKind.Hedge or PlotKind.StoneWall) borders[new(p.GX,p.GZ)]=p.Kind;
            occupied.Clear();
            foreach (var plot in town.Plots)
            {
                var cell=new Vector2Int(plot.GX,plot.GZ);
                occupied.Add(cell);
                int joins=Joins(cell,plot.Kind);
                if (!beds.TryGetValue(cell,out var bed) || bed.kind!=plot.Kind || bed.joins!=joins)
                {
                    if (bed.root) Destroy(bed.root.gameObject);
                    float x=Town.FineCentre(cell.x), z=Town.FineCentre(cell.y);
                    bool fence=plot.Kind==PlotKind.Fence;
                    var root=Root(plot.Kind.ToString(),x,z);
                    MeshFilter crop=null;
                    if (plot.Kind==PlotKind.Plant)
                    {
                        crop=Draw("Plant",PlantMesh(plot.Crop,0),plantSurface,root).GetComponent<MeshFilter>();
                        crop.transform.localRotation=Quaternion.Euler(0,90*((cell.x+cell.y)&3),0);
                    }
                    else if(plot.Kind>=PlotKind.Scarecrow)
                        Draw(plot.Kind.ToString(),OrnamentMesh(plot.Kind,joins),solidSurface,root);
                    else if(plot.Kind!=PlotKind.Hoe) Detail(PlotTile(plot.Kind,cell.x,cell.y),x,z,Width*(fence ? .91f : .93f),root);
                    var soil=Draw("Bed",quad,shade,root);
                    soil.transform.localRotation=Quaternion.Euler(90,0,0);
                    soil.transform.localPosition=new Vector3(-Width*.5f,.01f,-Width*.5f);
                    soil.transform.localScale=new Vector3(Width,Width,1);
                    props.Clear();
                    props.SetFloat("_Bed",plot.Kind is PlotKind.Plant or PlotKind.Hoe ? 2 : 1);
                    soil.SetPropertyBlock(props);
                    bed=(root,plot.Kind,crop,joins);
                    beds[cell]=bed;
                    gardenTiles.Add(Tile(cell.x,cell.y));
                    roadChanged=true;
                }
                if (bed.crop)
                {
                    int stage=plot.Ripe ? 2 : plot.Growth<.35f ? 0 : 1;
                    var mesh=PlantMesh(plot.Crop,stage);
                    if(bed.crop.sharedMesh!=mesh) bed.crop.sharedMesh=mesh;
                    float height=stage==0 ? Lerp(.8f,1.35f,plot.Growth/.35f) :
                        stage==1 ? Lerp(.57f,1,InverseLerp(.35f,1,plot.Growth)) : 1;
                    bed.crop.transform.localScale=new Vector3(1,plot.Crop==Crop.Barley ? height*.78f : height,1);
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

        // The tall ears can project outside the half-step ground diamond.
        // Screen bounds from the current stage track growth, zoom and bearing.
        internal Vector2Int? GrainAt(Vector2 point,Vector2Int ground,float tolerance)
        {
            if(beds.TryGetValue(ground,out var exact) && exact.crop) return ground;
            Vector2Int? closest=null;
            float best=tolerance*tolerance;
            foreach(var pair in beds)
            {
                var crop=pair.Value.crop;
                if(!crop) continue;
                var bounds=crop.GetComponent<MeshRenderer>().bounds;
                Vector2 bottom=View.WorldToScreenPoint(crop.transform.position);
                Vector2 top=View.WorldToScreenPoint(bounds.center+Vector3.up*bounds.extents.y);
                var onStem=new Vector2(bottom.x,Clamp(point.y,bottom.y,top.y));
                float distance=(point-onStem).sqrMagnitude;
                if(distance>=best) continue;
                best=distance;
                closest=pair.Key;
            }
            return closest;
        }

        Material Guide => guide ? guide : (guide=Keep(new Material(Resources.Load<Shader>("GardenGuide"))));

        static int PlotTile(PlotKind kind,int gx,int gz) =>
            kind==PlotKind.Flowers ? ((gx+gz)%2!=0 ? 8 : 9) :
            kind==PlotKind.Fence ? 12 : kind==PlotKind.Stone ? 10 : 11;

        Transform sample;
        int sampleTile;
        void FieldOpening(Vector4 spot)
        {
            solidSurface.SetVector("_FieldSpot",spot);
            paint.SetVector("_FieldSpot",spot);
        }

        public void HideGarden()
        {
            while(planned>0) plans[--planned].enabled=false;
            FieldOpening(Vector4.zero);
            if(gardenGrid) gardenGrid.enabled=false;
            if(sample) sample.gameObject.SetActive(false);
        }

        public void ShowSpot(int gx,int gz,PlotKind kind,bool valid,Crop seed=Crop.Wheat)
        {
            bool forest=kind==PlotKind.Break || kind==PlotKind.Fell || kind==PlotKind.Gather || kind==PlotKind.Sapling;
            bool crop=kind==PlotKind.Harvest && beds.TryGetValue(new Vector2Int(gx,gz),out var bed) && bed.crop;
            var centre=Ground(Town.FineCentre(gx),Town.FineCentre(gz));
            bool inspect=crop || kind==PlotKind.Plant && valid;
            FieldOpening(inspect ? new Vector4(centre.x,centre.y+.24f,centre.z,1) : Vector4.zero);
            GuideArea(forest ? Town.StepArea(Town.Parent(gx),Town.Parent(gz)) :
                new GridFootprint(gx,gz,kind==PlotKind.Hoe && valid ? Max(1,town.RowLength(gx,gz,kind,seed)) : 1,1),valid,crop && !valid);
            bool show=valid && kind!=PlotKind.Hoe && !forest && kind!=PlotKind.Clear && kind!=PlotKind.Harvest;
            if(!show)
            {
                if(sample) sample.gameObject.SetActive(false);
                return;
            }
            int joins=Joins(new(gx,gz),kind);
            int tile=kind>=PlotKind.Scarecrow ? (int)kind*16+joins : kind==PlotKind.Plant ? -(int)seed : PlotTile(kind,gx,gz);
            float x=Town.FineCentre(gx),z=Town.FineCentre(gz);
            if(!sample || tile!=sampleTile)
            {
                if(sample) Destroy(sample.gameObject);
                sampleTile=tile;
                if(kind==PlotKind.Plant)
                {
                    sample=Root("Grain preview",x,z);
                    Draw("Wheat",PlantMesh(seed,0),solidSurface,sample).transform.localScale=new Vector3(1,.8f,1);
                }
                else if(kind>=PlotKind.Scarecrow)
                {
                    sample=Root("Decoration preview",x,z);
                    Draw(kind.ToString(),OrnamentMesh(kind,joins,joins!=0),solidSurface,sample);
                }
                else sample=Detail(tile,x,z,Width*(kind==PlotKind.Fence ? .91f : .93f));
            }
            sample.position=Ground(x,z);
            sample.gameObject.SetActive(true);
        }

        // Subdivide the ground mesh only so the single outline follows elevation.
        public void FarmRange(Site farm)
        {
            int left=Mathf.Max(-town.MapRadius,farm.GateX-Town.FieldRange);
            int bottom=Mathf.Max(-town.MapRadius,farm.GateZ-Town.FieldRange);
            int width=Mathf.Min(town.MapMaxCoord,farm.GateX+Town.FieldRange)-left+1;
            int height=Mathf.Min(town.MapMaxCoord,farm.GateZ+Town.FieldRange)-bottom+1;
            const int scale=Town.Subdivisions;
            GuideArea(new GridFootprint(left*scale,bottom*scale,width*scale,height*scale),true,true,farm:farm);
        }

        void GuideArea(GridFootprint area,bool valid,bool growing=false,int facing=-1,Site farm=null)
        {
            bool range=farm!=null;
            int cells=range ? 2*(Town.FieldRange*2+1) : Town.GardenSide;
            int stride=cells+1;
            if (!gardenGrid || nodes.Length!=stride*stride)
            {
                if(!lattice) lattice=Keep(new Mesh {name="Garden lattice"});
                else lattice.Clear();
                nodes=new Vector3[stride*stride];
                var uv=new Vector2[nodes.Length];
                var indices=new int[cells*cells*6];
                for(int j=0;j<=cells;j++)
                    for(int i=0;i<=cells;i++)
                    {
                        int n=j*stride+i;
                        uv[n]=new Vector2((float)i/cells,(float)j/cells);
                        if(i==cells || j==cells) continue;
                        int k=(cells*j+i)*6;
                        indices[k]=n; indices[k+1]=n+1; indices[k+2]=n+stride;
                        indices[k+3]=n+1; indices[k+4]=n+stride+1; indices[k+5]=n+stride;
                    }
                lattice.vertices=nodes;
                lattice.uv=uv;
                lattice.triangles=indices;
                if(!gardenGrid) gardenGrid=Draw("Garden lattice",lattice,Guide);
                guideBounds=default;
            }
            // Depth-test a valid yard so its rim never crosses the model. Blocked sites
            // and other tools still need their outline over obstructions.
            if((range || facing>=0) && valid && !placementGuide)
            {
                placementGuide=Keep(new Material(Guide));
                placementGuide.SetInt("_DepthTest",(int)UnityEngine.Rendering.CompareFunction.LessEqual);
            }
            gardenGrid.sharedMaterial=(range || facing>=0) && valid ? placementGuide : Guide;
            if (area.GX!=guideBounds.GX || area.GZ!=guideBounds.GZ || area.Width!=guideBounds.Width || area.Height!=guideBounds.Height)
            {
                guideBounds=area;
                float step=area.Width*Width/cells;
                for(int j=0;j<=cells;j++)
                    for(int i=0;i<=cells;i++)
                        nodes[j*stride+i]=Ground(area.GX*Width-.5f+i*step,area.GZ*Width-.5f+j*area.Height*Width/cells);
                lattice.vertices=nodes;
                lattice.RecalculateBounds();
            }
            gardenGrid.enabled=true;
            props.Clear();
            props.SetFloat("_Invalid",valid || growing ? 0 : 1);
            props.SetFloat("_Growing",growing ? 1 : 0);
            if(range)
            {
                // Keep the door at the origin even if the map boundary clips the guide.
                props.SetVector("_Range",new Vector4(area.Width*Width,area.Height*Width,
                    farm.GateX-area.GX*Width+.5f,farm.GateZ-area.GZ*Width+.5f));
                props.SetFloat("_Radius",Town.FieldRange);
            }
            int frontCells=((facing&1)==0 ? area.Width : area.Height)/Town.Subdivisions;
            // Even frontages put the door half a cell to the right of centre.
            props.SetVector("_Gate",facing<0 ? Vector4.zero :
                new Vector4(Town.GateX(0,facing),Town.GateZ(0,facing),
                    frontCells%2==0 ? .5f/frontCells : 0,0));
            gardenGrid.SetPropertyBlock(props);
        }
    }
}
