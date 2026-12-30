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
        Material paint, lowPaint, shade, terrain, grainSoil, plantSurface;
        Material[] materials;
        Mesh quad;
        Transform preview;
        Kind shownKind;
        Vector2Int shownAnchor;
        MaterialPropertyBlock props;

        T Keep<T>(T asset) where T : Object { owned.Add(asset); return asset; }
        void OnDestroy() { ReleaseHallImage(); foreach (var asset in owned) Destroy(asset); }

        public void Init(Town town)
        {
            props = new MaterialPropertyBlock();
            sillProps = new MaterialPropertyBlock();
            this.town = town;
            View = Camera.main;
            if (!View)
            {
                View = new GameObject("Valley camera").AddComponent<Camera>();
                View.tag = "MainCamera";
                View.transform.SetParent(transform, false);
            }
            View.orthographic = true;
            View.transform.rotation = Projection(0);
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
            foreach (var key in new[] {"Grass","Clover"})
                sheets[key] = Resources.Load<Texture2D>(key);
            Landscape();
            var fireShader=Resources.Load<Shader>("LivingFire");
            openFire=Keep(new Material(fireShader));
            openFire.SetFloat("_Open",1);
            enclosedFire=Keep(new Material(fireShader));
            materials = new[] {terrain,paint,shade,lowPaint,openFire,enclosedFire,plantSurface};
            Figures();
            outdoors=new[]{terrain,paint,shade,grainSoil,lowPaint,plantSurface,solidSurface,ovenPlaster,fog,figureWood,figureKnit};
            Refresh(0);
        }

        public void Focus(float x,float z)
        {
            Centre = new Vector2(Clamp(x,-town.MapRadius,town.MapMaxCoord), Clamp(z,-town.MapRadius,town.MapMaxCoord));
            View.transform.position = Ground(Centre.x,Centre.y) - View.transform.forward * 105;
        }
        readonly List<(Transform part,Vector3 offset)> illustrations=new();
        int nextSweep=512;
        public float Yaw { get; private set; }
        public int Bearing => RoundToInt(Yaw/90f)%4; // Reference views for captures.
        static Quaternion Projection(float yaw) =>
            Quaternion.Euler(0,yaw,0)*Quaternion.LookRotation(new Vector3(1,-1,1));

        public void Turn(int steps,bool reduced=false)
        {
            RotateMap(90f*steps);
            Refresh(0,reduced);
        }

        // Live input is followed by the ordinary frame refresh.
        public void RotateMap(float degrees)
        {
            Yaw=Repeat(Yaw+degrees,360);
            var next=Projection(Yaw);
            View.transform.rotation=next;
            Focus(Centre.x,Centre.y);
            // Reproject from authored offsets so repeated turns never move a foot.
            for(int i=illustrations.Count-1;i>=0;i--)
            {
                var (part,offset)=illustrations[i];
                if(!part)
                {
                    illustrations[i]=illustrations[^1];
                    illustrations.RemoveAt(illustrations.Count-1);
                    continue;
                }
                part.SetLocalPositionAndRotation(next*offset,next);
            }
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
            float low=0, high=20;
            // On a steep face the ray can meet the ground several times.
            // Bracket the visible crossing first, then refine as usual.
            if(town.Hillside)
            {
                for(float h=high;h>=0;h-=.125f)
                {
                    var q=ray.GetPoint((h-ray.origin.y)/ray.direction.y);
                    if(h>Height(q.x,-q.z)) continue;
                    low=h;
                    high=h+.125f;
                    break;
                }
            }
            Vector3 p=default;
            for(int i=0;i<18;i++)
            {
                float h=(low+high)*.5f;
                p=ray.GetPoint((h-ray.origin.y)/ray.direction.y);
                if(h<Height(p.x,-p.z)) low=h;
                else high=h;
            }
            return new Vector2(p.x,-p.z);
        }

        public Vector3 Ground(float x, float z) => new Vector3(x,Height(x,z),-z);

        // Match the exact diagonal and two triangles of each landscape square.
        float Height(float x,float z)
        {
            if(Sculpted && InUplands(x,z)) return HighlandHeight(x,z);
            int a=FloorToInt(x), b=FloorToInt(z);
            float u=x-a, v=z-b;
            int left=town.Rise(a,b+1), right=town.Rise(a+1,b);
            return .4f*(u+v<=1 ? (1-u-v)*town.Rise(a,b)+u*right+v*left
                : (u+v-1)*town.Rise(a+1,b+1)+(1-u)*left+(1-v)*right);
        }

        partial void BeginResidentSample();
        partial void EndResidentSample();

        // Work tied to a route must keep up with fast-forward. Water,
        // idle poses and other ambient motion still use presentation time.
        float workDelta;

        public void Refresh(float delta,bool reduced=false,float? simulationSeconds=null)
        {
            workDelta=simulationSeconds ?? delta;
            if(!reduced) { clock+=delta; AdvanceWater(delta); }
            foreach (var mat in materials)
                mat.SetFloat("_Clock",clock);
            emerge=Max(0,emerge-delta*1.6f);
            BeginStreamSample();
            StreamLandscape();
            BeginDiscoverySample();
            Discovery(reduced);
            EndDiscoverySample();
            Roads();
            Crossings();
            ShowSkiff();
            ShowHarbour();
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
            ShowBread(reduced);
            ShowSecrets(reduced);
            RunMachines(reduced ? 0 : delta,reduced);
            RunMills(reduced ? 0 : delta);
            RunQuarries(delta,reduced);
            BeginResidentSample();
            Animate(delta,reduced);
            if(layout==null)
            {
                ShowChildren();
                FinishSupperFrame();
            }
            EndResidentSample();
            PlayTradeSounds();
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

        // Source coordinates stay fixed while Web previews and full sheets differ.
        internal const float SquareAtlas=1254;

        internal Texture2D ScenerySheet(string key)
        {
            if(sheets.TryGetValue(key,out var image)) return image;
#if UNITY_WEBGL && !UNITY_EDITOR
            if(RequestScenery!=null) image=RequestScenery(key);
            if(!image && RequestScenery!=null) waiting[key]=new List<MeshRenderer>();
#endif
            return sheets[key]=image ? image : Resources.Load<Texture2D>(key);
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        internal System.Func<string,Texture2D> RequestScenery;
        readonly Dictionary<string,List<MeshRenderer>> waiting=new();

        internal void FinishScenery(string key,Texture2D image)
        {
            if(!waiting.TryGetValue(key,out var frames)) return;
            waiting.Remove(key);
            if(!image) return;
            sheets[key]=image;
            // Actors refresh their bundles each frame. Stationary objects and
            // their projected shadows keep the original atlas until rebound.
            foreach(var frame in frames)
            {
                if(!frame) continue;
                frame.GetPropertyBlock(props);
                props.SetTexture("_MainTex",image);
                frame.SetPropertyBlock(props);
            }
        }
#endif

        void Frame(MeshRenderer r, string sheet, Rect pixels, float width, Vector2 pivot, bool flip=false, float sway=0, MeshRenderer cast=null, float tone=0,bool scenery=false)
        {
            var tex = ScenerySheet(sheet);
            r.enabled=true;
            var scale = new Vector3(flip ? -width : width, width*pixels.height/pixels.width,1);
            r.transform.localScale = scale;
            r.transform.localRotation = View.transform.rotation;
            var offset=-Vector3.Scale(pivot,scale);
            r.transform.localPosition = View.transform.rotation*offset;
            if(scenery)
            {
                // Streaming can retire scenery even when the camera never turns.
                if(illustrations.Count>=nextSweep)
                {
                    illustrations.RemoveAll(item=>!item.part);
                    nextSweep=illustrations.Count+512;
                }
                illustrations.Add((r.transform,offset));
#if UNITY_WEBGL && !UNITY_EDITOR
                if(waiting.TryGetValue(sheet,out var frames))
                {
                    frames.Add(r);
                    if(cast) frames.Add(cast);
                }
#endif
            }
            props.Clear();
            props.SetTexture("_MainTex", tex);
            float w=sheet=="Nordic" ? 1536 : SquareAtlas,h=sheet=="Nordic" ? 1024 : SquareAtlas;
            props.SetVector("_Rect",new Vector4(pixels.x/w,1-pixels.yMax/h,pixels.width/w,pixels.height/h));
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
                sway:tree ? .012f : 0,cast:cast,tone:tone,scenery:true);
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
        public void Preview(int x,int z,Kind kind,bool valid,int facing=0)
        {
            bool building=kind!=Kind.Hall || town.SoloJourney;
            var bounds=building ? Town.Yard(x,z,kind,facing) : Town.StepArea(x,z);
            GuideArea(bounds,valid,facing:building ? facing : -1);
            if(!building || !valid || kind!=Kind.Hall && NeedsClearing(bounds))
            {
                if(preview) preview.gameObject.SetActive(false);
                return;
            }
            if(!preview || shownFacing!=facing || kind!=shownKind || shownAnchor.x!=x || shownAnchor.y!=z)
            {
                if(preview) Destroy(preview.gameObject);
                shownFacing=facing;
                preview=Structure(kind,x,z,4,facing);
                if(town.Hillside) FitSlope(preview,kind,x,z,facing,4,town.InsetHome(x,z,kind,facing));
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
