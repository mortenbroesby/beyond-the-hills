using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        internal Mesh StopStand(bool closed,bool rack=false)
        {
            // One pair of oak trestle feet. Iron shoes and braces hold the
            // posts clear of wet ground. Both sides have painted end bands.
            for(int side=-1;side<=1;side+=2)
            {
                float x=.244f*side;
                if(rack)
                {
                    // The existing rack uprights take the bolts in place of the trestle feet.
                    for(int i=closed ? -1 : 0;i<=1;i+=2)
                        Post(x,.388f+i*x*Tan(32*Deg2Rad),.142f,.034f,.038f,.29f,Iron);
                    continue;
                }
                Post(x,.033f,0,.097f,.066f,.32f,Bark);
                Post(x,.32f,0,.067f,.56f,.071f,Weather(Pine));
                Post(x,.096f,0,.076f,.065f,.08f,Iron);
                Post(x,.591f,0,.076f,.043f,.081f,Iron);
                Post(x,.623f,0,.082f,.025f,.085f,Heart);
                for(int face=-1;face<=1;face+=2)
                {
                    Beam(new Vector3(x,.065f,face*.133f),new Vector3(x,.19f,face*.022f),.032f,Ochre);
                    Post(x,.035f,.138f*face,.10f,.071f,.031f,Iron);
                }
            }
            void Rail(int slope,float z)
            {
                var turn=Quaternion.Euler(0,0,slope*32);
                var centre=new Vector3(0,.388f,z);
                void Part(float x,float y,float depth,float width,float height,float thick,Color tone) =>
                    Board(centre+turn*new Vector3(x,y,depth),new Vector3(width,height,thick),tone,turn);
                float width=closed ? .8f : .694f;
                var colour=closed ? Red : Ochre;
                Part(0,0,0,width,.124f,.043f,colour);
                for(int sign=-1;sign<=1;sign+=2)
                {
                    Part(0,sign*.063f,0,width-.006f,.009f,.034f,sign>0 ? Heart : IronOxide);
                    for(int face=-1;face<=1;face+=2)
                    {
                        Part(sign*(width/2-.043f),0,face*.022f,.05f,.122f,.005f,Trim);
                        float pin=sign*.244f/Cos(slope*32*Deg2Rad);
                        var bolt=centre+turn*new Vector3(pin,0,.024f*face);
                        Nodule(bolt,new Vector3(.02f,.02f,.008f),Iron);
                        Nodule(bolt+Vector3.forward*(face*.006f),new Vector3(.012f,.012f,.007f),Gold);
                    }
                }
            }
            Rail(closed ? 1 : 0,-.055f);
            if(closed) Rail(-1,.055f);
            return Join(closed ? "Crossed rails" : "Supply rail");
        }
    }

    public sealed partial class ValleyWorld
    {
        readonly List<(WorkshopStop state,MeshFilter rail,Transform parked)> stops=new();
        Mesh crossedRails,supplyRail;

        Mesh StandMesh(WorkshopStop state) => state==WorkshopStop.Suspended ?
            (crossedRails ??= Keep(new BuildingModel().StopStand(true))) :
            (supplyRail ??= Keep(new BuildingModel().StopStand(false)));

        Transform ParkHandcart(Transform house)
        {
            // Centre the axle on the apron, leaving the gate and the spare wheel clear.
            var bay=new GameObject("Ready handcart").transform;
            bay.SetParent(house,false);
            bay.localPosition=new Vector3(-.96f,0,-1.06f);
            bay.localRotation=Quaternion.Euler(0,90,0);
            if(!foodCartFrame) foodCartFrame=Keep(new BuildingModel().Handcart(false));
            if(!wheels) wheels=Keep(new BuildingModel().CartWheels());
            Draw("Empty bed",foodCartFrame,figureWood,bay).transform.localPosition=Vector3.back*.54f;
            Draw("Wheels",wheels,figureWood,bay).transform.localPosition=Vector3.up*.18f;
            Shadow(bay,.28f);
            return bay;
        }

        void ShowStop(int index,Site site)
        {
            var state=!site.Complete ? town.ConstructionStop(index) :
                site.Suspended && site.Kind is (Kind.School or Kind.Tavern or Kind.Carpenter or Kind.Sauna)
                ? WorkshopStop.Suspended : Town.StopAt(site);
            var (previous,rail,parked)=stops[index];
            if(site.Complete && site.Kind==Kind.HaulingPost)
            {
                var crew=town.PostCrew(site);
                state=crew switch {
                    CrewState.Suspended => WorkshopStop.Suspended,
                    CrewState.Unavailable => WorkshopStop.Blocked,
                    _ => WorkshopStop.None
                };
                bool ready=crew==CrewState.Ready && town.Learned(Study.Handcarts);
                if(ready && !parked)
                {
                    parked=ParkHandcart(houses[index]);
                    stops[index]=(previous,rail,parked);
                }
                if(parked && parked.gameObject.activeSelf!=ready) parked.gameObject.SetActive(ready);
            }
            if(previous==state) return;
            if(state==WorkshopStop.None) rail.gameObject.SetActive(false);
            else
            {
                var mesh=StandMesh(state);
                if(!rail)
                {
                    // The gate is on the centre line. Keep the two feet on
                    // the front row, away from the workbench and the lane.
                    rail=Draw("Work stand",mesh,figureWood,houses[index]).GetComponent<MeshFilter>();
                    if(!site.Complete)
                    {
                        // Clearing guides face north and the forager's root is scaled.
                        // Locate the stand from the gate in world units in both cases.
                        var facing=FacingRotation(site.Facing);
                        var offset=facing*new Vector3(site.Kind==Kind.Cottage ? -.96f : .96f,0,-.288f);
                        rail.transform.position=Ground(site.GateX+offset.x,site.GateZ-offset.z);
                        rail.transform.rotation=facing;
                        rail.transform.localScale=Vector3.one/houses[index].localScale.x;
                    }
                    else
                    {
                        float x=site.Kind switch {
                            Kind.Sawmill => -1.24f,
                            Kind.Quarry or Kind.Windmill => -.97f,
                            _ => .96f
                        };
                        rail.transform.localPosition=new Vector3(x,site.Kind==Kind.Sauna ? .124f : 0,-1.288f);
                    }
                    Shadow(rail.transform,.2f);
                }
                else
                {
                    rail.sharedMesh=mesh;
                    rail.gameObject.SetActive(true);
                }
            }
            stops[index]=(state,rail,parked);
        }

#if VALLEY_PROOF
        internal void CheckPost(int index,WorkshopStop expected,bool ready)
        {
            CheckStand(index,expected);
            var bay=stops[index].parked;
            if((bay && bay.gameObject.activeInHierarchy)!=ready)
                throw new System.Exception("Unexpected parked handcart");
            if(!ready) return;
            var house=houses[index];
            var rim=bay.Find("Wheels").GetComponent<MeshFilter>();
            if(rim.sharedMesh!=wheels || bay.Find("Empty bed").GetComponent<MeshFilter>().sharedMesh!=foodCartFrame ||
                Abs(rim.transform.localPosition.y+wheels.bounds.min.y)>.01f)
                throw new System.Exception("Parked handcart wheels or load");
            foreach(var part in bay.GetComponentsInChildren<MeshFilter>())
            {
                var bounds=part.sharedMesh.bounds;
                for(int i=0;i<8;i++)
                {
                    var corner=bounds.center+Vector3.Scale(bounds.extents,
                        new Vector3((i&1)==0 ? -1 : 1,(i&2)==0 ? -1 : 1,(i&4)==0 ? -1 : 1));
                    var local=house.InverseTransformPoint(part.transform.TransformPoint(corner));
                    if(local.x>-.5f || local.x< -1.5f || local.z< -1.5f || local.z>-.62f)
                        throw new System.Exception("Cart outside bay "+local);
                }
            }
        }

        internal void CheckStand(int index,WorkshopStop expected)
        {
            var (state,rail,_)=stops[index];
            bool visible=rail && rail.gameObject.activeInHierarchy;
            if(state!=expected || visible!=(expected!=WorkshopStop.None))
                throw new System.Exception($"Site {index} expected {expected}, saw {state} ({town.Sites[index].Status})");
            if(!visible) return;
            var house=houses[index];
            var site=town.Sites[index];
            var bounds=rail.sharedMesh.bounds;
            if(!site.Complete)
            {
                var yard=Town.Yard(site.X,site.Z,site.Kind,site.Facing);
                var foot=rail.transform.position;
                var facing=FacingRotation(site.Facing);
                var offset=Quaternion.Inverse(facing)*(foot-Ground(site.GateX,site.GateZ));
                if(rail.transform.parent!=house || rail.transform.rotation!=facing ||
                    rail.transform.lossyScale!=Vector3.one || Abs(foot.y+bounds.min.y-Height(foot.x,-foot.z))>.005f ||
                    Abs(offset.x)-bounds.extents.x<.5f || Abs(offset.z)+bounds.extents.z>.5f ||
                    rail.sharedMesh!=(state==WorkshopStop.Suspended ? crossedRails : supplyRail))
                    throw new System.Exception("Yard stand off ground or across gate at "+site.Kind);
                for(int x=-1;x<=1;x+=2)
                    for(int z=-1;z<=1;z+=2)
                    {
                        var corner=rail.transform.TransformPoint(bounds.center+new Vector3(x*bounds.extents.x,0,z*bounds.extents.z));
                        if(!yard.Contains(Town.Fine(corner.x),Town.Fine(-corner.z)))
                            throw new System.Exception("Stand outside yard at "+site.Kind+" "+site.Facing);
                    }
                return;
            }
            var pos=rail.transform.localPosition;
            if(rail.transform.parent!=house || Abs(pos.y+bounds.min.y)>.005f ||
                Abs(pos.x)-bounds.extents.x<.5f || Abs(pos.x)+bounds.extents.x>Town.Dimensions(site.Kind).Width*.5f ||
                pos.z+bounds.min.z< -1.5f ||
                rail.sharedMesh!=(state==WorkshopStop.Suspended ? crossedRails : supplyRail))
                throw new System.Exception("Stand outside yard or across gate at "+site.Kind);
        }
#endif
    }
}
