using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        readonly Dictionary<(Kind,int,int),Mesh> structures=new();
        Mesh wheelMesh,bladeMesh,sailMesh,treadleMesh;

        // The two outer strips of the river reserve are dry banks. The axle
        // reaches across one of them, leaving both bridge approaches open.
        public int MillBank(int x,int z)
        {
            int dx=town.RiverX(z)-x;
            if(Abs(dx)!=Town.Parcel/2+2+town.HalfWidth(z) || z==town.CrossingZ || z==town.CrossingZ+1 ||
               town.RiverX(z)!=town.RiverX(z-1) || town.HalfWidth(z)!=town.HalfWidth(z-1)) return 0;
            return dx>0 ? 1 : -1;
        }

        Transform FinishedBuilding(Kind kind,int x,int z) => Structure(kind,x,z,4);

        Transform Structure(Kind kind,int x,int z,int stage)
        {
            if(kind==Kind.Hall) return Hall(x,z);
            int style=kind==Kind.Cottage ? CottageStyle(x,z) : kind==Kind.Sawmill ? MillBank(x,z) : 0;
            var key=(kind,stage,style);
            if(!structures.TryGetValue(key,out var model))
            {
                model=Keep(kind==Kind.Fishery ? FisherHutModel.Build(stage) : new BuildingModel().SiteModel(kind,stage,style));
                structures.Add(key,model);
            }
            var root=Root(kind.ToString(),x,z);
            var body=Draw("Structure",model,solidSurface,root);
            props.Clear();
            props.SetFloat("_Hall",1);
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
                if(!bladeMesh) bladeMesh=Keep(new BuildingModel().Blade());
                Machine("Blade",bladeMesh,new Vector3(0,.965f,.04f));
                if(style==0)
                {
                    if(!treadleMesh) treadleMesh=Keep(new BuildingModel().Treadle());
                    Machine("Treadle",treadleMesh,new Vector3(0,.32f,.11f));
                }
                else
                {
                    if(!wheelMesh) wheelMesh=Keep(new BuildingModel().Wheel());
                    Machine("Waterwheel",wheelMesh,new Vector3(style*2.52f,.65f,.5f));
                }
            }
            return root;
        }

        internal void VerifyMillStyles()
        {
            foreach(var cell in new[]{new Vector2Int(5,4),new Vector2Int(11,4),new Vector2Int(-4,-1),new Vector2Int(5,0)})
            {
                var mill=FinishedBuilding(Kind.Sawmill,cell.x,cell.y);
                var wheel=mill.Find("Waterwheel");
                if(cell.y==4)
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
                if(body.position!=Ground(s.X,s.Z) || body.rotation!=Quaternion.identity ||
                   bounds.min.y>.01f || bounds.max.y<1 || bounds.size.z<1 ||
                   bounds.min.z<-.83f || bounds.max.z>1.75f)
                    throw new System.Exception("Misaligned building "+s.Kind+" "+bounds);
            }
            Debug.Log("VALLEY solid workshops at "+Size);
        }
    }
}
