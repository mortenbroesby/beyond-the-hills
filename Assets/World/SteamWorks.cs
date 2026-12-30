using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        readonly Dictionary<SteamPart,Mesh> steamMeshes=new();

        Mesh SteamMesh(SteamPart part)
        {
            if(!steamMeshes.TryGetValue(part,out var mesh))
                steamMeshes.Add(part,mesh=Keep(new BuildingModel().SteamPiece(part)));
            return mesh;
        }

        Material vapour,soot;

        void FitSteam(MachineRig rig)
        {
            Transform Part(SteamPart part,Vector3 position)
            {
                var t=Draw(part.ToString(),SteamMesh(part),solidSurface,rig.Pad).transform;
                t.localPosition=position;
                return t;
            }
            if(!vapour)
            {
                var shader=Resources.Load<Shader>("Hearth");
                vapour=Keep(new Material(shader));
                vapour.EnableKeyword("PRESSURE_STEAM");
                soot=Keep(new Material(shader));
                soot.EnableKeyword("STACK_SMOKE");
            }
            MeshRenderer Plume(Material material)
            {
                var r=Draw("Exhaust",quad,material,rig.Pad);
                r.enabled=false;
                return r;
            }
            rig.Exhaust=Plume(vapour);
            if(rig.Kind==Machine.Boiler)
            {
                rig.Level=Part(SteamPart.Grate,BuildingModel.GrateCentre(rig.Twin ? -1 : 0));
                if(rig.Twin)
                {
                    rig.SecondGrate=Part(SteamPart.Grate,BuildingModel.GrateCentre(1));
                    rig.Level.localScale=rig.SecondGrate.localScale=BuildingModel.TwinScale;
                }
                rig.Logs=new Transform[rig.Twin ? 4 : 2];
                for(int i=0;i<rig.Logs.Length;i++)
                    rig.Logs[i]=Part(SteamPart.Fuel,new(BuildingModel.RackX(rig.Twin),.241f+i*.164f,-.591f));
                rig.Stack=Plume(soot);
                if(rig.Twin) rig.SecondStack=Plume(soot);
                return;
            }
            rig.Drive=Part(SteamPart.Wheel,BuildingModel.FlywheelCentre);
            rig.Rod=Part(SteamPart.Rod,Vector3.zero);
            rig.Piston=Part(SteamPart.Piston,Vector3.zero);
            rig.Angle=132;
            PoseSteamEngine(rig);
        }

        static void PoseSteamEngine(MachineRig rig)
        {
            // Derive piston travel from the offset crank pin. The rod has a fixed
            // length, and the slide always stays on the cylinder axis.
            var rotation=Quaternion.Euler(0,0,rig.Angle);
            rig.Drive.localRotation=rotation;
            var crank=rotation*Vector3.right*BuildingModel.StrokeRadius;
            float run=Sqrt(BuildingModel.RodLength*BuildingModel.RodLength-crank.y*crank.y);
            var slide=BuildingModel.FlywheelCentre+new Vector3(crank.x-run,0,-.12f);
            rig.Piston.localPosition=rig.Rod.localPosition=slide;
            rig.Rod.localRotation=Quaternion.Euler(0,0,Atan2(crank.y,run)*Rad2Deg);
        }

        void RunSteam(MachineRig rig,YardMachine m,bool active,float dt,bool reduced)
        {
            void Plume(MeshRenderer r,Vector3 tip,float width,float height)
            {
                r.enabled=active && !reduced;
                if(!r.enabled) return;
                var t=r.transform;
                t.rotation=View.transform.rotation;
                t.localScale=new(width,height,1);
                t.localPosition=tip-View.transform.right*(width*.31f);
            }
            Plume(rig.Exhaust,BuildingModel.Vent(m.Kind==Machine.Boiler,m.Twin),1.26f,m.Twin ? 1.65f : 1.24f);
            if(m.Kind!=Machine.Boiler)
            {
                if(rig.Order==m && active && !rig.Turning && !reduced)
                    TradeContact(TradeSound.Clutch,new Vector2(m.X+.5f,m.Z+.5f),null);
                rig.Order=m;
                rig.Turning=active;
                if(!active || dt<=0) return;
                rig.Angle=Repeat(rig.Angle-224*dt,360);
                PoseSteamEngine(rig);
                return;
            }
            rig.Level.gameObject.SetActive(active);
            if(rig.Twin) rig.SecondGrate.gameObject.SetActive(active);
            Plume(rig.Stack,BuildingModel.SmokeOrigin(rig.Twin ? -1 : 0),1.15f,1.52f);
            if(rig.Twin) Plume(rig.SecondStack,BuildingModel.SmokeOrigin(1),1.15f,1.52f);
        }

#if VALLEY_PROOF
        internal void CheckSteamExhaust(bool visible)
        {
            int count=0;
            foreach(var r in machinery)
                if(r.Exhaust && r.Exhaust.enabled) count++;
            if(visible ? count<2 : count!=0) throw new System.Exception("Active steam vents: "+count);
        }
#endif

        // Links live outside the selectable pads. Reuse renderers while a placement
        // preview moves between tiles. Both preview and live routes use the simulation.
        readonly List<MeshFilter> steamLinks=new();
        readonly List<(Site site,Transform pulley)> steamAdapters=new();
        int steamRevision=-1;
        bool steamDirty=true;
        YardMachine steamPlan;

        // Compute clearance only on topology changes. Project the span into the
        // horizontal footprint so it cannot disappear through an intervening roof.
        float CrossedRoof(Vector3 a,Vector3 b,YardMachine source,YardMachine target,Site workshop=null)
        {
            var delta=b-a;
            var ray=new Ray(a,delta);
            float length=delta.magnitude, height=0;
            void Check(GridFootprint area,float roof)
            {
                var bounds=new Bounds(new(area.CentreX,a.y,-area.CentreZ),
                    new(2*area.ClearX,100,2*area.ClearZ));
                if(bounds.IntersectRay(ray,out float distance) && distance<length)
                    height=Max(height,Height(area.CentreX,area.CentreZ)+roof);
            }
            foreach(var s in town.Sites)
                if(s!=workshop) Check(Town.Body(s.X,s.Z,s.Facing,s.Kind),4.3f);
            void Other(YardMachine m)
            {
                if(m!=null && m!=source && m!=target)
                    Check(PadBounds(m.Kind,m.X,m.Z),3f);
            }
            foreach(var m in town.Machines) Other(m);
            Other(steamPlan);
            return height;
        }

        void SyncSteam()
        {
            if(!steamDirty && steamRevision==town.MapRevision) return;
            steamRevision=town.MapRevision;
            steamDirty=false;
            steamAdapters.Clear();
            int used=0;
            Transform Link(SteamPart part,Vector3 point,Quaternion turn)
            {
                var mesh=SteamMesh(part);
                if(used==steamLinks.Count)
                    steamLinks.Add(Draw("Steam connection",mesh,solidSurface).GetComponent<MeshFilter>());
                var item=steamLinks[used++];
                item.sharedMesh=mesh;
                item.gameObject.SetActive(true);
                item.transform.SetPositionAndRotation(point,turn);
                item.transform.localScale=Vector3.one;
                return item.transform;
            }
            void Span(SteamPart part,Vector3 a,Vector3 b)
            {
                var delta=b-a;
                if(delta.sqrMagnitude<.000001f) return;
                var angle=Quaternion.FromToRotation(Vector3.right,delta);
                Link(part,a,angle).localScale=new(delta.magnitude,1,1);
            }
            Vector3 Centre(YardMachine m) => YardCentre(m.Kind,m.X,m.Z);
            // Keep the side windows and the open work bay clear. The steam
            // socket and the drive bearing occupy opposite ends of each wall.
            (Vector3 wall,Vector3 axis) Port(YardMachine m,Vector3 other,bool drive)
            {
                var centre=Centre(m);
                var d=other-centre;
                bool boiler=m.Kind==Machine.Boiler;
                float w=m.Twin ? BuildingModel.TwinWidth : boiler ? BuildingModel.BoilerWidth : BuildingModel.EngineWidth;
                float depth=boiler ? BuildingModel.BoilerDepth : BuildingModel.EngineDepth;
                if(Abs(d.x)>=Abs(d.z))
                    return (centre+new Vector3(Sign(d.x)*w,1.08f,drive ? -.43f : .43f),Vector3.right*Sign(d.x));
                // Keep the front relief valve clear. A rear drive can use
                // either corner so neighbouring workshops need not share one belt.
                float corner=drive && d.z>0 && d.x>=0 ? w : -w;
                return (centre+new Vector3(corner,1.08f,Sign(d.z)*depth),Vector3.forward*Sign(d.z));
            }
            void Connect(YardMachine source,YardMachine target,Site workshop,
                (Vector3 wall,Vector3 axis) from,(Vector3 wall,Vector3 axis) to)
            {
                bool drive=workshop!=null;
                var stem=drive ? SteamPart.Shaft : SteamPart.Pipe;
                float gap=Vector3.Distance(from.wall,to.wall);
                float reach=Min(drive ? .34f : .29f,gap*.30f);
                var a=from.wall+from.axis*reach;
                var b=to.wall+to.axis*reach;
                float roof=CrossedRoof(a,b,source,target,workshop);
                float level=Max(a.y,b.y)-1.08f+(drive ? BuildingModel.BandHeight : BuildingModel.SteamHeight);
                if(roof>0) level=Max(level,roof+(drive ? .34f : 0));
                Vector3 Riser((Vector3 wall,Vector3 axis) port,Vector3 joint)
                {
                    Link(drive ? SteamPart.Bearing : SteamPart.Flange,port.wall,
                        Quaternion.FromToRotation(Vector3.right,port.axis));
                    Span(stem,port.wall,joint);
                    Link(SteamPart.Elbow,joint,Quaternion.identity);
                    var top=new Vector3(joint.x,level,joint.z);
                    Span(stem,joint,top);
                    if(drive) steamAdapters.Add((workshop,Link(SteamPart.Pulley,top,Quaternion.identity)));
                    else Link(SteamPart.Elbow,top,Quaternion.identity);
                    return top;
                }
                // Touching walls have no space for two external pulley wheels.
                if(gap<.92f && roof==0 && Vector3.Dot(from.axis,to.axis)<-.99f)
                {
                    foreach(var port in new[]{from,to})
                        Link(drive ? SteamPart.Bearing : SteamPart.Flange,port.wall,
                            Quaternion.FromToRotation(Vector3.right,port.axis));
                    Span(stem,from.wall,to.wall);
                    return;
                }
                a=Riser(from,a);
                b=Riser(to,b);
                Span(drive ? SteamPart.Band : SteamPart.Pipe,a,b);
                if(drive || (a-b).sqrMagnitude<10 || roof>0) return;
                var middle=(a+b)*.5f;
                if(!town.PoleGround(RoundToInt(middle.x),RoundToInt(-middle.z))) return;
                var basePoint=Ground(middle.x,-middle.z);
                var post=Link(SteamPart.Pier,basePoint,Quaternion.LookRotation(b-a));
                post.localScale=new(1,(middle.y-basePoint.y)/BuildingModel.SteamHeight,1);
            }
            void Supply(YardMachine m)
            {
                var source=town.BoilerFor(m,steamPlan);
                if(source!=null) Connect(source,m,null,Port(source,Centre(m),false),Port(m,Centre(source),false));
            }
            foreach(var m in town.Machines) Supply(m);
            if(steamPlan!=null) Supply(steamPlan);
            foreach(var s in town.Sites)
            {
                if(!s.Adapter) continue;
                var turn=FacingRotation(s.Facing);
                var origin=Ground(s.X,s.Z);
                bool mill=s.Kind==Kind.Sawmill;
                var source=town.EngineFor(s,steamPlan);
                // Both ends of the saw shaft and the quarry drum turn together.
                var local=source==null ? Vector3.one : Quaternion.Inverse(turn)*(Centre(source)-origin);
                Vector3 axle,axis;
                if(mill || s.Kind==Kind.Quarry)
                {
                    axle=BuildingModel.ClutchBase(mill);
                    if(mill) axle.x*=Sign(local.x);
                    else if(local.z<BuildingModel.DrumCentre.z) axle.z=2*BuildingModel.DrumCentre.z-axle.z;
                    axis=turn*(mill ? Vector3.right*Sign(axle.x) : Vector3.forward*Sign(axle.z-BuildingModel.DrumCentre.z));
                }
                else
                {
                    // A forge uses the round corner post. The other workshops
                    // carry the bearing on the nearer side of the timber frame.
                    float side=Sign(local.x);
                    axle=s.Kind switch
                    {
                        // Clear the side oven and meet the rear corner of the bakehouse.
                        Kind.Bakery=>new(.26f+.91f*side,1.08f,1.18f),
                        Kind.Blacksmith=>new(1.30f*side,1.08f,local.z<.5f ? -.166f : 1.14f),
                        _=>new(1.17f*side,1.08f,.96f)
                    };
                    axis=turn*Vector3.right*side;
                }
                var end=origin+turn*axle;
                Span(SteamPart.Shaft,end-axis*(s.Kind==Kind.Quarry ? .412f : .165f),end);
                if(source==null)
                    Link(SteamPart.Bearing,end,Quaternion.FromToRotation(Vector3.right,axis));
                else Connect(source,null,s,Port(source,end,true),(end,axis));
            }
            for(int i=used;i<steamLinks.Count;i++) steamLinks[i].gameObject.SetActive(false);
        }
    }
}
