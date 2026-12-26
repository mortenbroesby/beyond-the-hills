using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        readonly Dictionary<(Kind,int,bool),Mesh> structures=new();
        Mesh wheelMesh,feedMesh,bladeMesh,sailMesh,treadleMesh;
        readonly Mesh[] axles=new Mesh[4];
        static Quaternion FacingRotation(int facing) => Quaternion.Euler(0,90*facing,0);

        Transform FinishedBuilding(Kind kind,int x,int z) => Structure(kind,x,z,4);

        Transform Structure(Kind kind,int x,int z,int stage,int facing=0,bool flourMill=false)
        {
            if(kind==Kind.Hall && stage==4) return Hall(x,z,facing);
            var model=StructureMesh(kind,stage,flourMill);
            var root=Root(kind.ToString(),x,z);
            root.localRotation=FacingRotation(facing);
            var body=Draw("Structure",model,solidSurface,root);
            props.Clear();
            props.SetFloat("_Hall",1);
            if(kind==Kind.Tavern) props.SetFloat("_Inn",1);
            body.SetPropertyBlock(props);
            if(stage!=4) return root;

            Transform Machine(string label,Mesh mesh,Vector3 position)
            {
                var part=Draw(label,mesh,solidSurface,root);
                props.SetFloat("_PivotHeight",position.y);
                part.SetPropertyBlock(props);
                part.transform.localPosition=position;
                return part.transform;
            }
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
                    var wheel=Machine("Waterwheel",wheelMesh,inverse*new Vector3(style*(2.52f+extra),.65f,.5f));
                    wheel.localRotation=inverse;
                }
            }
            return root;
        }

        Mesh StructureMesh(Kind kind,int stage,bool flourMill=false)
        {
            if(kind==Kind.Hall && stage==4) return hall;
            var key=(kind,stage,flourMill);
            if(!structures.TryGetValue(key,out var model))
            {
                var builder=new BuildingModel();
                if(stage==2) builder.installation=new List<Vector2>();
                model=Keep(kind==Kind.Fishery ? builder.FisherHut(stage) : builder.SiteModel(kind,stage,flourMill));
                structures.Add(key,model);
            }
            return model;
        }

        // Two complementary planes keep the existing frame behind the new boards.
        // Only sites with construction progress need a second renderer. Use the same meshes
        // as a completed stage so suspension and restore require no animation state.
        readonly List<(MeshRenderer current,MeshRenderer next,Bounds bounds)> assembly=new();
        static readonly int buildPlane=Shader.PropertyToID("_BuildPlane");

        void BeginAssembly(int i,Site site)
        {
            assembly[i]=default;
            if(town.SoloJourney || site.Stage is 0 or 4) return;
            var model=StructureMesh(site.Kind,site.Stage+1);
            var current=houses[i].Find("Structure").GetComponent<MeshRenderer>();
            var next=Draw("Incoming construction",model,solidSurface,houses[i]);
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
            // Raise posts, fit siding across the frame, then shingle up to the ridge.
            bool across=site.Stage==2;
            float edge=across ? Lerp(bounds.min.x,bounds.max.x,fraction) :
                Lerp(site.Stage==1 ? .25f : 0,bounds.max.y+(site.Stage==1 ? .24f : 0),fraction);
            var plane=across ? new Vector4(1,0,0,-edge) : new Vector4(0,1,0,-edge);
            current.GetPropertyBlock(props);
            // The frame already contains its own foundation.
            current.enabled=site.Stage!=1;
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
                int reach=(facing&1)==0 ? 4 : 3;
                var cell=new Vector2Int(bank==0 ? -5 : town.RiverX(4)-bank*reach,4);
                var mill=Structure(Kind.Sawmill,cell.x,cell.y,4,facing);
                var wheel=mill.Find("Waterwheel");
                if(bank!=0)
                {
                    if(!wheel || Abs(wheel.position.x-town.RiverX(cell.y))>.6f ||
                       wheel.GetComponent<MeshRenderer>().bounds.min.y>0)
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
        }

        public void VerifyFoundations()
        {
            for(int i=1;i<houses.Count;i++)
            {
                var s=town.Sites[i];
                var body=houses[i].Find("Structure");
                var bounds=body.GetComponent<MeshFilter>().sharedMesh.bounds;
                if(body.position!=Ground(s.X,s.Z) || body.rotation!=FacingRotation(s.Facing) ||
                   bounds.min.y>.01f || bounds.max.y<1 || bounds.size.z<1 ||
                   bounds.min.z<(s.Kind==Kind.Warehouse ? -1.05f : -.83f) ||
                   bounds.max.z>(s.Kind==Kind.Warehouse ? 2.5f : 1.75f))
                    throw new System.Exception("Misaligned building "+s.Kind+" "+bounds);
            }
            Debug.Log("VALLEY solid workshops at "+Size);
        }
    }
}
