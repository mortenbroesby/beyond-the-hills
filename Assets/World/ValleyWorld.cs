using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    // Town coordinates run down the map in +Z. Unity's positive Z points away.
    public sealed partial class ValleyWorld : MonoBehaviour
    {
        public Camera View;
        public Vector2 Centre { get; private set; }
        public float Size { get => View.orthographicSize; set => View.orthographicSize = Clamp(value, .75f, 24); }
        Town town;
        float clock;
        readonly List<Object> owned = new List<Object>();
        readonly Dictionary<string, Texture2D> sheets = new Dictionary<string, Texture2D>();
        Material paint, lowPaint, shade, terrain, grainSoil;
        Material[] materials;
        Mesh quad;
        Transform preview;
        Kind shownKind;
        Vector2Int shownAnchor;
        MaterialPropertyBlock props;

        T Keep<T>(T asset) where T : Object { owned.Add(asset); return asset; }
        void OnDestroy() { foreach (var asset in owned) Destroy(asset); }

        public void Init(Town town)
        {
            props = new MaterialPropertyBlock();
            this.town = town;
            View = Camera.main;
            if (!View)
            {
                View = new GameObject("Valley camera").AddComponent<Camera>();
                View.tag = "MainCamera";
                View.transform.SetParent(transform, false);
            }
            View.orthographic = true;
            View.transform.rotation = Quaternion.LookRotation(new Vector3(1,-1,1));
            View.nearClipPlane = .1f;
            View.farClipPlane = 220;
            View.clearFlags = CameraClearFlags.SolidColor;
            View.backgroundColor = Color.black;
            Size = 7.5f;
            Focus(0,0);
            paint = Keep(new Material(Resources.Load<Shader>("Illustration")));
            shade = Keep(new Material(Resources.Load<Shader>("Patch")));
            grainSoil = Keep(new Material(Resources.Load<Shader>("GrainSoil")));
            terrain = Keep(new Material(Resources.Load<Shader>("Meadow")));
            // Shadows, reeds and stones sit under the mist. Upright paintings
            // keep their silhouettes and take their haze from the ground anchor.
            lowPaint=Keep(new Material(paint) {renderQueue=2015});

            quad = Keep(new Mesh { name = "Illustration" });
            quad.vertices = new[] { Vector3.zero, Vector3.up, Vector3.up + Vector3.right, Vector3.right };
            quad.uv = new[] { Vector2.zero, Vector2.up, Vector2.one, Vector2.right };
            quad.triangles = new[] { 0,1,2,0,2,3 };
            foreach (var key in new[] {"Harvest","Grass","Nordic","Yard","Clover","Riverside"})
                sheets[key] = Resources.Load<Texture2D>(key);
            Landscape();
            var fireShader=Resources.Load<Shader>("LivingFire");
            openFire=Keep(new Material(fireShader));
            openFire.SetFloat("_Open",1);
            enclosedFire=Keep(new Material(fireShader));
            materials = new[] {terrain,paint,shade,lowPaint,openFire,enclosedFire};
            Figures();
            outdoors=new[]{terrain,paint,shade,grainSoil,lowPaint,solidSurface,fog,figureWood,figureKnit};
            Refresh(0);
        }

        public void Focus(float x,float z)
        {
            Centre = new Vector2(Clamp(x,-town.MapRadius,town.MapMaxCoord), Clamp(z,-town.MapRadius,town.MapMaxCoord));
            View.transform.position = Ground(Centre.x,Centre.y) - View.transform.forward * 105;
        }
        int bearing;
        public int Bearing => bearing;
        public void Turn(int steps,bool reduced=false)
        {
            bearing=(bearing+steps%4+4)%4;
            var next=Quaternion.Euler(0,90*bearing,0)*Quaternion.LookRotation(new Vector3(1,-1,1));
            var delta=next*Quaternion.Inverse(View.transform.rotation);
            View.transform.rotation=next;
            Focus(Centre.x,Centre.y);
            // Keep each illustration's local foot fixed to its plot.
            foreach(var part in GetComponentsInChildren<Transform>(true))
            {
                if(part.name is not ("Paint" or "Detail")) continue;
                part.localPosition=delta*part.localPosition;
                part.localRotation=next;
            }
            Refresh(0,reduced);
        }

        public void Pan(Vector2 pixelDelta)
        {
            var next = GroundAt(new Vector2(View.pixelWidth, View.pixelHeight) * .5f - pixelDelta);
            Focus(next.x,next.y);
        }
        public void Zoom(float multiplier) => Size /= Max(.01f,multiplier);

        public Vector2 GroundAt(Vector2 pixelPos)
        {
            var ray = View.ScreenPointToRay(pixelPos);
            // Bisect the ray over the height range. Iteration by projecting
            // vertically can oscillate on ramps facing the camera.
            float low=Town.MinGrade*Town.LevelHeight, high=Town.MaxGrade*Town.LevelHeight;
            Vector3 p=default;
            for(int i=0;i<18;i++)
            {
                float h=(low+high)*.5f;
                p=ray.GetPoint((h-ray.origin.y)/ray.direction.y);
                if(h<Height(p.x,-p.z,true)) low=h;
                else high=h;
            }
            return new Vector2(p.x,-p.z);
        }

        public Vector3 Ground(float x, float z) => new Vector3(x,Height(x,z),-z);

        // Match the exact diagonal and two triangles of each landscape square.
        float Height(float x,float z,bool picking=false)
        {
            int Read(int col,int row) => picking ? town.Rise(col,row) : RenderRise(col,row);
            int a=FloorToInt(x), b=FloorToInt(z);
            float u=x-a, v=z-b;
            int nw=Read(a,b),ne=Read(a+1,b),sw=Read(a,b+1),se=Read(a+1,b+1);
            return Surface(nw,ne,sw,se,u,v,Inset(a,b,nw,ne,picking),Inset(a,b+1,sw,se,picking),
                ChangedCorners(a,b,nw,ne,sw,se));
        }

        partial void BeginResidentSample();
        partial void EndResidentSample();

        public void Refresh(float delta,bool reduced=false)
        {
            if(!reduced) clock += delta;
            foreach (var mat in materials)
                mat.SetFloat("_Clock",clock);
            BeginStreamSample();
            StreamLandscape();
            BeginDiscoverySample();
            Discovery(reduced);
            EndDiscoverySample();
            Roads();
            Crossings();
            BeginGardenSample();
            Gardens(delta,reduced);
            BeginBuildingSample();
            Buildings(reduced);
            EndBuildingSample();
            RefreshPoles();
            if(town.SoloJourney)
            {
                ShowTrailStop();
                ShowInvitedParty();
            }
            StackLogs(delta,reduced);
            ShowBread();
            ShowSecrets();
            UpdateHillLandscape(reduced);
            UpdateHillBaker(reduced);
            ShowHillCut();
            RunMills(reduced ? 0 : delta);
            RunMachines(reduced ? 0 : delta);
            BeginResidentSample();
            Animate(delta,reduced);
            if(layout==null) ShowChildren();
            EndResidentSample();
        }

        MeshRenderer Draw(string label, Mesh mesh, Material material, Transform parent = null)
        {
            var obj = new GameObject(label);
            obj.transform.SetParent(parent ? parent : transform,false);
            obj.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = obj.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return renderer;
        }

        void Frame(MeshRenderer r, string sheet, Rect pixels, float width, Vector2 pivot, bool flip=false, float sway=0, MeshRenderer cast=null, float tone=0)
        {
            var tex = sheets[sheet];
            r.enabled=true;
            var scale = new Vector3(flip ? -width : width, width*pixels.height/pixels.width,1);
            r.transform.localScale = scale;
            r.transform.localRotation = View.transform.rotation;
            r.transform.localPosition = -(View.transform.rotation * Vector3.Scale(pivot,scale));
            props.Clear();
            props.SetTexture("_MainTex", tex);
            props.SetVector("_Rect",new Vector4(pixels.x/tex.width,1-pixels.yMax/tex.height,pixels.width/tex.width,pixels.height/tex.height));
            props.SetFloat("_Sway",sway);
            if(sheet=="Nordic" && sway>0) props.SetFloat("_Canopy",pixels==Nordic[4] ? 2 : 1);
            props.SetFloat("_Tone",tone);
            r.SetPropertyBlock(props);
            if (cast)
            {
                // Both projections use this frame and pivot. Positive Y on the
                // ground patch points up-screen at the fixed isometric bearing.
                props.SetVector("_Cast",new Vector4(flip ? -1 : 1,pixels.width/pixels.height,pivot.y,pivot.x));
                cast.SetPropertyBlock(props);
            }
        }

        internal static readonly Rect[] Nordic = {
            new Rect(42,72,402,378), new Rect(497,24,537,470), new Rect(1040,0,496,496),
            new Rect(27,544,470,455), new Rect(571,516,370,506), new Rect(1100,516,370,508)
        };

        Transform Root(string label, float x, float z)
        {
            var root = new GameObject(label).transform;
            root.SetParent(transform,false);
            root.position = Ground(x,z);
            return root;
        }

        Transform Place(string sheet,int tile,float x,float z,float width,float radius)
        {
            var root = Root(sheet,x,z);
            bool square=sheet=="Yard" || sheet=="Riverside";
            int cell = square ? 627 : 512, columns = square ? 2 : 3;
            var rect = sheet=="Nordic" ? Nordic[tile] : new Rect(tile%columns*cell+2,tile/columns*cell+2,cell-4,cell-4);
            bool tree = sheet=="Nordic" && tile>=4;
            bool rock=square && tile==3;
            var cast=rock ? null : SunShadow(root,width);
            float tone=tree ? PerlinNoise(61+x*.47f,35+z*.47f)*2-1 : 0;
            bool flip=(tree || rock) && Repeat(x*31+z*13,2)>1;
            var pivot=new Vector2(.5f,tree ? .055f : .155f);
            if(tree) { var biome=Habitat(x,z); tone+=biome.g*.55f-biome.r*.52f; }
            Frame(Draw("Paint",quad,rock ? lowPaint : paint,root),sheet,rect,width,
                pivot,flip:flip,
                sway:tree ? .012f : 0,cast:cast,tone:tone);
            if (rock && radius>0) Shadow(root,radius);
            return root;
        }

        MeshRenderer SunShadow(Transform root,float width)
        {
            var patch=Draw("Shadow",quad,shade,root);
            var ground=Quaternion.Euler(0,45,0)*Quaternion.Euler(90,0,0);
            patch.transform.localRotation=ground;
            patch.transform.localPosition=ground*(new Vector3(-.59f,-.87f,0)*width)+Vector3.up*.016f;
            patch.transform.localScale=new Vector3(1.75f*width,1.33f*width,1);
            return patch;
        }

        MeshRenderer Shadow(Transform root,float radius)
        {
            var shadow = Draw("Shadow",quad,shade,root);
            var patch = shadow.transform;
            patch.localRotation = Quaternion.Euler(90,0,0);
            patch.localPosition = new Vector3(-radius,.018f,-radius*.82f);
            patch.localScale = new Vector3(radius*2,radius*1.64f,1);
            return shadow;
        }

        MeshRenderer roadGuide;
        Mesh roadMesh;

        public void ShowRoad(Town.RoadPlan plan) => ShowSquares(plan.Cells,plan.Issue==null,true);

        public void ShowSquares(List<(int X,int Z)> cells,bool valid,bool road,int pending=int.MaxValue)
        {
            HidePreview();
            int count=cells.Count;
            if(count==0) return;
            if(!roadGuide)
            {
                roadMesh=Keep(new Mesh {name="Proposed road"});
                roadGuide=Draw("Proposed road",roadMesh,Guide);
            }
            // One projected step per square. Wider ends identify the two
            // chosen gates even when the middle of the road is obstructed.
            var vertices=new Vector3[4*count];
            var uv=new Vector2[vertices.Length];
            var triangles=new int[6*count];
            for(int i=0;i<count;i++)
            {
                var cell=cells[i];
                float r=i>=pending ? .28f : !road || i==0 || i==count-1 ? .48f : .385f;
                int v=4*i,t=6*i;
                for(int j=0;j<4;j++)
                {
                    float dx=j%2,dz=j/2;
                    uv[v+j]=new Vector2(dx,dz);
                    vertices[v+j]=Ground(cell.X+(2*dx-1)*r,cell.Z+(2*dz-1)*r);
                }
                triangles[t]=v; triangles[t+1]=v+1; triangles[t+2]=v+2;
                triangles[t+3]=v+1; triangles[t+4]=v+3; triangles[t+5]=v+2;
            }
            roadMesh.Clear();
            roadMesh.vertices=vertices;
            roadMesh.uv=uv;
            roadMesh.triangles=triangles;
            props.Clear();
            props.SetFloat("_Invalid",valid ? 0 : 1);
            roadGuide.SetPropertyBlock(props);
            roadGuide.enabled=true;
        }

        public void HidePreview()
        {
            ClearGrade();
            if(roadGuide) roadGuide.enabled=false;
            if(poleChange.HasValue || towerChange.HasValue || machinePlan.HasValue || blockedMachine) ShowPoles(null,true);
            if(preview) preview.gameObject.SetActive(false);
            if(bonfirePreview) bonfirePreview.gameObject.SetActive(false);
            if(squarePreview) squarePreview.gameObject.SetActive(false);
            HideGarden();
        }

        // Village road previews use the hall sentinel. Solo founding previews the full hall.
        public void GroveGuide(int x,int z,bool valid) => GuideArea(Town.Yard(x,z),valid);

        int shownFacing;
        bool shownFoundation;
        public void Preview(int x,int z,Kind kind,bool valid,int facing=0,bool foundation=false)
        {
            bool building=kind!=Kind.Hall || town.SoloJourney;
            var bounds=building ? Town.Yard(x,z,kind,facing) : Town.StepArea(x,z);
            GuideArea(bounds,valid,facing:building ? facing : -1);
            if(!building || !valid || kind!=Kind.Hall && !foundation && NeedsClearing(bounds))
            {
                if(preview) preview.gameObject.SetActive(false);
                return;
            }
            if(!preview || shownFoundation!=foundation || shownFacing!=facing || kind!=shownKind || shownAnchor.x!=x || shownAnchor.y!=z)
            {
                if(preview) Destroy(preview.gameObject);
                shownFacing=facing;
                shownFoundation=foundation;
                preview=Structure(kind,x,z,4,facing,foundation:foundation);
                preview.name="Building preview";
                if(kind==Kind.Hall)
                {
                    var walls=preview.GetChild(0).GetComponent<MeshRenderer>();
                    walls.GetPropertyBlock(props);
                    props.SetFloat("_HallPlan",1);
                    walls.SetPropertyBlock(props);
                }
                shownAnchor=new Vector2Int(x,z);
                shownKind=kind;
            }
            preview.gameObject.SetActive(true);
        }
    }
}
