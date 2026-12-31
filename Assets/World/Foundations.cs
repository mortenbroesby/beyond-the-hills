using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        readonly Dictionary<(Kind,int,bool,bool),Mesh> structures=new();
        Mesh wheelMesh,feedMesh,bladeMesh,sailMesh,treadleMesh;
        readonly Mesh[] axles=new Mesh[4];
        static Quaternion FacingRotation(int facing) => Quaternion.Euler(0,90*facing,0);

        public enum MapPlace { None, Site, Camp, Post, Mill, Inn, Discovery, Clearance }

        // Test a tap against the visible surfaces, not a circle around the door.
        // Reuse buffers and reject distant meshes before reading any triangles.
        readonly List<Vector3> pickVertices=new();
        readonly List<int> pickIndices=new();

        bool HitSurface(Transform part,Ray ray,ref float nearest)
        {
            if(!part.gameObject.activeInHierarchy || !part.TryGetComponent<MeshRenderer>(out var renderer) ||
                !renderer.enabled || (renderer.sharedMaterial!=solidSurface && renderer.sharedMaterial!=figureKnit && renderer.sharedMaterial!=reservationGuide) ||
                !renderer.bounds.IntersectRay(ray,out float start) || start>=nearest)
                return false;
            var mesh=part.GetComponent<MeshFilter>().sharedMesh;
            if(!mesh) return false;
            var origin=part.InverseTransformPoint(ray.origin);
            var direction=part.InverseTransformVector(ray.direction);
            mesh.GetVertices(pickVertices);
            bool hit=false;
            for(int partIndex=0;partIndex<mesh.subMeshCount;partIndex++)
            {
                mesh.GetTriangles(pickIndices,partIndex);
                hit|=HitTriangles(origin,direction,ref nearest);
            }
            return hit;
        }

        bool HitTriangles(Vector3 origin,Vector3 direction,ref float nearest)
        {
            bool hit=false;
            for(int i=0;i<pickIndices.Count;i+=3)
            {
                // Two-sided ray/triangle intersection. Preserve world distance through scaling.
                var a=pickVertices[pickIndices[i]];
                var b=pickVertices[pickIndices[i+1]]-a;
                var c=pickVertices[pickIndices[i+2]]-a;
                var normal=Vector3.Cross(direction,c);
                float determinant=Vector3.Dot(b,normal);
                if(Mathf.Abs(determinant)<1e-8f) continue;
                float u=Vector3.Dot(origin-a,normal)/determinant;
                if(u<0 || u>1) continue;
                var q=Vector3.Cross(origin-a,b);
                float v=Vector3.Dot(direction,q)/determinant;
                if(v<0 || u+v>1) continue;
                float distance=Vector3.Dot(c,q)/determinant;
                if(distance<0 || distance>=nearest) continue;
                nearest=distance;
                hit=true;
            }
            return hit;
        }

        public (MapPlace place,int index) BuildingAt(Vector2 pixel)
        {
            var ray=View.ScreenPointToRay(pixel);
            float nearest=float.MaxValue;
            var result=(MapPlace.None,-1);
            void Test(Transform root,MapPlace place,int index=-1)
            {
                if(!root || !root.gameObject.activeInHierarchy) return;
                // Structures and their attached parts, never shadows, fields or UI.
                for(int j=0;j<root.childCount;j++)
                {
                    if(HitSurface(root.GetChild(j),ray,ref nearest)) result=(place,index);
                }
            }
            for(int i=0;i<houses.Count;i++)
                Test(houses[i],town.SoloJourney ? MapPlace.Camp : MapPlace.Site,i);
            for(int i=0;i<shells.Count;i++) Test(shells[i].root,MapPlace.Clearance,i);
            Test(hearth,MapPlace.Camp);
            Test(post,MapPlace.Post);
            Test(meadowMill,MapPlace.Mill);
            Test(lanternInn,MapPlace.Inn);
            for(int i=0;i<town.LeadCount;i++)
                if(town.Lead(i).Kind is not (Secret.Chest or Secret.Rune)) Test(secrets[i],MapPlace.Discovery,i);
            return result;
        }

        Transform FinishedBuilding(Kind kind,int x,int z) => Structure(kind,x,z,4);

        Mesh personalCabin;

        Transform Structure(Kind kind,int x,int z,int stage,int facing=0,bool flourMill=false,bool personal=false,bool greenShingles=false)
        {
            if(kind==Kind.Hall && stage==4) return Hall(x,z,facing);
            if(personal && !personalCabin) personalCabin=Keep(new BuildingModel().PersonalCabin());
            var model=personal ? personalCabin : StructureMesh(kind,stage,flourMill,greenShingles);
            var root=Root(kind.ToString(),x,z);
            if(kind==Kind.Forager) root.localScale=Vector3.one*.8f;
            root.localRotation=FacingRotation(facing);
            var body=DrawStructure("Structure",model,root);
            props.Clear();
            props.SetFloat("_Hall",1);
            if(kind==Kind.Tavern) props.SetFloat("_Inn",1);
            if(kind==Kind.Sauna) props.SetFloat("_Sauna",1);
            if(kind==Kind.Longhouse) props.SetVector("_LonghouseRoof",BuildingModel.LonghouseRoof);
            body.SetPropertyBlock(props);
            Transform Machine(string label,Mesh mesh,Vector3 position)
            {
                var part=Draw(label,mesh,solidSurface,root);
                props.SetFloat("_PivotHeight",position.y);
                part.SetPropertyBlock(props);
                part.transform.localPosition=position;
                return part.transform;
            }
            if(kind==Kind.Quarry && stage>=3)
            {
                if(!quarryJib) quarryJib=Keep(new BuildingModel().QuarryJib());
                Machine("Jib",quarryJib,BuildingModel.JibPivot);
            }
            if(stage!=4) return root;
            if(kind==Kind.Windmill)
            {
                if(!sailMesh) sailMesh=Keep(new BuildingModel().Sails());
                Machine("Sails",sailMesh,new Vector3(0,1.96f,-.58f)).localRotation=Quaternion.Euler(0,0,27);
            }
            if(kind==Kind.Sawmill)
            {
                int style=flourMill ? town.FrontierBank : town.MillBank(x,z,facing);
                if(!flourMill)
                {
                    if(!feedMesh) feedMesh=Keep(new BuildingModel().FeedLever());
                    Machine("Feed lever",feedMesh,BuildingModel.FeedPivot);
                    if(!bladeMesh) bladeMesh=Keep(new BuildingModel().Blade());
                    Machine("Blade",bladeMesh,new Vector3(0,.965f,.04f));
                }
                if(style==0)
                {
                    if(!treadleMesh) treadleMesh=Keep(new BuildingModel().Treadle());
                    Machine("Treadle",treadleMesh,new Vector3(0,.32f,.11f));
                }
                else
                {
                    if(!wheelMesh) wheelMesh=Keep(new BuildingModel().Wheel());
                    // The mill turns on its yard. The axle and wheel stay on the riverbank.
                    int extra=!flourMill && (facing&1)==0 ? 1 : 0;
                    int side=extra*2+(style<0 ? 0 : 1);
                    if(!axles[side]) axles[side]=Keep(new BuildingModel().MillAxle(style,extra));
                    var inverse=Quaternion.Inverse(root.rotation);
                    Machine("Axle",axles[side],Vector3.zero).localRotation=inverse;
                    var wheel=Machine("Waterwheel",wheelMesh,inverse*new Vector3(style*(2.76f+extra),.65f,.5f));
                    // Keep the hub on the existing axle, extending the paddles
                    // radially to meet the lower current through a full turn.
                    wheel.localScale=new Vector3(1,1.34f,1.34f);
                    wheel.localRotation=inverse;
                }
            }
            return root;
        }

        MeshRenderer DrawStructure(string label,Mesh model,Transform parent)
        {
            var body=Draw(label,model,solidSurface,parent);
            if(model.subMeshCount==2) body.sharedMaterials=new[]{solidSurface,ovenPlaster};
            return body;
        }

#if VALLEY_PROOF
        internal void CheckHallFrame()
        {
            for(int stage=0;stage<4;stage++)
            {
                var bounds=StructureMesh(Kind.Hall,stage).bounds;
                if(bounds.size.x<BuildingModel.HallSpan || bounds.min.z>BuildingModel.HallSill+.05f ||
                    bounds.max.z<BuildingModel.HallCentre+BuildingModel.HallSpan*.45f)
                    throw new System.Exception($"Undersized hall stage {stage}: {bounds}");
            }
        }
#endif

        Mesh StructureMesh(Kind kind,int stage,bool flourMill=false,bool greenShingles=false)
        {
            if(kind==Kind.Hall && stage==4) return HallMesh;
            var key=(kind,stage,flourMill,greenShingles);
            if(!structures.TryGetValue(key,out var model))
            {
                var builder=new BuildingModel();
                if(stage==2) builder.installation=new List<Vector2>();
                model=Keep(kind==Kind.Fishery ? builder.FisherHut(stage) : builder.SiteModel(kind,stage,flourMill,greenShingles));
                structures.Add(key,model);
            }
            return model;
        }

        // Two complementary planes keep the existing frame behind the new boards.
        // Only sites with construction progress need a second renderer. Use the same meshes
        // as a completed stage so suspension and restore require no animation state.
        readonly List<(MeshRenderer current,MeshRenderer next,Bounds bounds)> assembly=new();
        static readonly int buildPlane=Shader.PropertyToID("_BuildPlane");

        Material reservationGuide;
        Transform Reservation(Site site)
        {
            if(!reservationGuide)
            {
                reservationGuide=Keep(new Material(Guide));
                reservationGuide.SetInt("_DepthTest",(int)UnityEngine.Rendering.CompareFunction.LessEqual);
                reservationGuide.SetFloat("_Reservation",1);
            }
            var root=Root("Clearing "+site.Kind,site.X,site.Z);
            var area=Town.Yard(site.X,site.Z,site.Kind,site.Facing);
            var rim=Draw("Structure",quad,reservationGuide,root).transform;
            rim.position=Ground(area.GX*Width-.5f,area.GZ*Width-.5f)+Vector3.up*.034f;
            rim.localRotation=Quaternion.Euler(-90,0,0);
            rim.localScale=new Vector3(area.Width*Width,area.Height*Width,1);
            return root;
        }

        void BeginAssembly(int i,Site site)
        {
            assembly[i]=default;
            if(town.Hillside && site.Stage>0)
                FitSlope(houses[i],site.Kind,site.X,site.Z,site.Facing,site.Stage,town.InsetHome(site));
            if(town.SoloJourney || site.Stage is 0 or 4) return;
            var model=town.Hillside && site.Kind==Kind.FamilyCottage && site.Stage==3
                ? HillGable(town.InsetHome(site)) : StructureMesh(site.Kind,site.Stage+1);
            var current=houses[i].Find("Structure").GetComponent<MeshRenderer>();
            var next=DrawStructure("Incoming construction",model,houses[i]);
            next.transform.localPosition=current.transform.localPosition;
            current.GetPropertyBlock(props);
            next.SetPropertyBlock(props);
            assembly[i]=(current,next,model.bounds);
            Assemble(i,site);
        }

        void Assemble(int i,Site site)
        {
            var (current,next,bounds)=assembly[i];
            if(!next) return;
            float fraction=Clamp01(site.Progress*3-(site.Stage-1));
            // The first fifth of framing lays the sill from the working edge.
            // Use the full sill mesh until the frame takes it over.
            bool footing=site.Stage==1 && fraction<FootingShare;
            current.enabled=footing || site.Stage!=1;
            next.enabled=!footing;
            Vector4 plane;
            if(footing || site.Stage==2)
            {
                // In house space the builders face +Z. Start at the front left
                // and turn the corner towards the opposite bench.
                float progress=footing ? fraction/FootingShare :
                    site.Planks>0 ? CladdingProgress(site) : fraction;
                float span=bounds.size.z+.42f*bounds.size.x;
                float edge=bounds.min.z+.42f*bounds.min.x+span*progress;
                plane=new Vector4(.42f,0,1,-edge);
                if(footing) plane=-plane;
            }
            else if(site.Stage==1)
            {
                float frame=InverseLerp(FootingShare,1,fraction);
                plane=new Vector4(0,1,0,-Lerp(.25f,bounds.max.y+.24f,frame));
            }
            else
            {
                // A short hold between courses keeps the roof from rising
                // continuously like a curtain. Finish exactly at the ridge.
                float rows=Ceil(bounds.size.y/.19f);
                float course=fraction*rows;
                float laid=Floor(course)+SmoothStep(0,1,Repeat(course,1)/.72f);
                plane=new Vector4(0,1,0,-bounds.max.y*laid/rows);
            }
            current.GetPropertyBlock(props);
            props.SetVector(buildPlane,plane);
            current.SetPropertyBlock(props);
            props.SetVector(buildPlane,-plane);
            next.SetPropertyBlock(props);
        }

        internal void VerifyMillStyles()
        {
            for(int facing=0;facing<4;facing++)
            foreach(int bank in new[]{-1,1,0})
            {
                // Row four bends in the open meadow. Use a straight pair
                // of rows and measure from the nearest wet cell.
                int row=town.OpenMeadow ? -8 : 4;
                int reach=((facing&1)==0 ? 4 : 3)+town.HalfWidth(row);
                var cell=new Vector2Int(bank==0 ? -5 : town.RiverX(row)-bank*reach,row);
                var mill=Structure(Kind.Sawmill,cell.x,cell.y,4,facing);
                var wheel=mill.Find("Waterwheel");
                if(bank!=0)
                {
                    if(!wheel || Abs(wheel.position.x-town.RiverX(row)+bank*town.HalfWidth(row))>.3f ||
                       wheel.GetComponent<MeshRenderer>().bounds.min.y>-.28f)
                        throw new System.Exception("Wheel misses river "+cell);
                }
                else if(wheel || !mill.Find("Treadle")) throw new System.Exception("Dry saw shed "+cell);
                Destroy(mill.gameObject);
            }
        }

        internal void VerifyStage(int index)
        {
            var site=town.Sites[index];
            var body=houses[index].Find("Structure");
            if(!body.gameObject.activeInHierarchy ||
               body.GetComponent<MeshFilter>().sharedMesh.name!=site.Kind+" stage "+site.Stage)
                throw new System.Exception("Missing "+site.Kind+" geometry "+site.Stage);
            if(site.Kind==Kind.FamilyCottage)
            {
                var bounds=body.GetComponent<MeshFilter>().sharedMesh.bounds;
                if(bounds.size.z<2.75f || bounds.max.z>2.5f || bounds.min.z< -1.05f)
                    throw new System.Exception("Family cottage length at stage "+site.Stage+" "+bounds);
            }
        }

        public void VerifyFoundations()
        {
            for(int i=1;i<houses.Count;i++)
            {
                var s=town.Sites[i];
                var body=houses[i].Find("Structure");
                var bounds=body.GetComponent<MeshFilter>().sharedMesh.bounds;
                // The granary steps stop short of the gate.
                float front=s.Kind switch { Kind.Farm=>-.90f, Kind.Warehouse or Kind.FamilyCottage=>-1.05f, _=>-.83f };
                float back=s.Kind switch { Kind.Farm=>.90f, Kind.Warehouse or Kind.FamilyCottage=>2.5f, _=>1.75f };
                float height=s.Stage<2 ? .18f : 1;
                var basePoint=Ground(s.X,s.Z);
                if(town.Hillside && s.Stage>0 && s.Kind is Kind.Cottage or Kind.FamilyCottage)
                    basePoint.y=Max(basePoint.y,Height(s.GateX,s.GateZ));
                if(body.position!=basePoint || body.rotation!=FacingRotation(s.Facing) ||
                   bounds.min.y>.01f || bounds.max.y<height || bounds.size.z<1 ||
                   bounds.min.z<front || bounds.max.z>back)
                    throw new System.Exception("Misaligned building "+s.Kind+" "+bounds);
            }
            Debug.Log("VALLEY solid workshops at "+Size);
        }
    }
}
