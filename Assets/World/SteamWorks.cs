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

        void FitSteam(MachineRig rig)
        {
            Transform Part(SteamPart part,Vector3 position)
            {
                var t=Draw(part.ToString(),SteamMesh(part),solidSurface,rig.Pad).transform;
                t.localPosition=position;
                return t;
            }
            if(rig.Kind==Machine.Boiler)
            {
                rig.Level=Part(SteamPart.Grate,new(.133f,.707f,-.574f));
                rig.Logs=new Transform[2];
                for(int i=0;i<2;i++)
                    rig.Logs[i]=Part(SteamPart.Fuel,new(.492f,.241f+i*.164f,-.591f));
                rig.Smoke=new Transform[3];
                for(int i=0;i<3;i++)
                {
                    rig.Smoke[i]=Part(SteamPart.Smoke,BuildingModel.SteamStack);
                    rig.Smoke[i].gameObject.SetActive(false);
                }
                return;
            }
            rig.Drive=Part(SteamPart.Wheel,BuildingModel.FlywheelCentre);
            rig.Rod=Part(SteamPart.Rod,Vector3.zero);
            rig.Piston=Part(SteamPart.Piston,Vector3.zero);
            if(rig.Kind==Machine.Engine)
                rig.Reel=Part(SteamPart.Pulley,BuildingModel.PowerTakeoff);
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
            if(rig.Reel) rig.Reel.localRotation=Quaternion.Euler(0,rig.Angle,0);
        }

        static void RunSteam(MachineRig rig,YardMachine m,bool active,float dt,bool reduced)
        {
            if(m.Kind!=Machine.Boiler)
            {
                if(!active || dt<=0) return;
                rig.Angle=Repeat(rig.Angle-224*dt,360);
                PoseSteamEngine(rig);
                return;
            }
            for(int i=0;i<rig.Logs.Length;i++) rig.Logs[i].gameObject.SetActive(i<m.Logs);
            rig.Level.gameObject.SetActive(active);
            if(active) rig.Angle=Repeat(rig.Angle+dt*.57f,1);
            for(int i=0;i<rig.Smoke.Length;i++)
            {
                var puff=rig.Smoke[i];
                puff.gameObject.SetActive(active && !reduced);
                if(!active || reduced) continue;
                float age=Repeat(rig.Angle+i/3f,1);
                puff.localPosition=BuildingModel.SteamStack+new Vector3(age*age*.29f,.035f+age*.81f,0);
                puff.localScale=Vector3.one*(.48f+age*.99f)*(1-SmoothStep(0,1,InverseLerp(.72f,1,age)));
            }
        }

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
                var angle=Quaternion.FromToRotation(Vector3.right,delta);
                Link(part,a,angle).localScale=new(delta.magnitude,1,1);
            }
            Vector3 Centre(YardMachine m) => YardCentre(m.Kind,m.X,m.Z);
            void Supply(YardMachine m)
            {
                var source=town.BoilerFor(m,steamPlan);
                if(source==null) return;
                var a=Centre(source)+BuildingModel.SteamOutlet;
                var b=Centre(m)+BuildingModel.SteamInlet;
                // When a route would strike the chimney, clutch or pole, use a
                // square elbow on the open side of the roof instead.
                bool Clips(Vector3 start,Vector3 end)
                {
                    bool Near(Vector3 point,float radius)
                    {
                        Vector3 d=end-start;
                        float t=Clamp01(Vector3.Dot(point-start,d)/Max(.001f,d.sqrMagnitude));
                        return (point-start-t*d).sqrMagnitude<radius*radius;
                    }
                    var stack=Centre(source)+BuildingModel.SteamStack;
                    stack.y=a.y;
                    var shaft=Centre(m)+(m.Kind==Machine.Engine ? BuildingModel.PowerTakeoff : BuildingModel.YardSocket(m.Kind));
                    shaft.y=b.y;
                    return Near(stack,.335f) || Near(shaft,.157f);
                }
                var bend=new Vector3(a.x,a.y,b.z);
                bool elbow=Clips(a,b);
                if(elbow && (Clips(a,bend) || Clips(bend,b))) bend=new(b.x,b.y,a.z);
                float rise=elbow ? Max(CrossedRoof(a,bend,source,m),CrossedRoof(bend,b,source,m)) :
                    CrossedRoof(a,b,source,m);
                if(rise>Max(a.y,b.y))
                {
                    void Riser(ref Vector3 joint)
                    {
                        var foot=joint;
                        joint.y=rise;
                        Span(SteamPart.Pipe,foot,joint);
                        Link(SteamPart.Elbow,joint,Quaternion.identity);
                    }
                    Riser(ref a);
                    Riser(ref b);
                    elbow=false;
                }
                if(elbow)
                {
                    Span(SteamPart.Pipe,a,bend);
                    Link(SteamPart.Elbow,bend,Quaternion.identity);
                    a=bend;
                }
                Span(SteamPart.Pipe,a,b);
                if((a-b).sqrMagnitude<10 || rise>0) return;
                var middle=(a+b)*.5f;
                int x=RoundToInt(middle.x),z=RoundToInt(-middle.z);
                if(!town.PoleGround(x,z)) return;
                var basePoint=Ground(middle.x,-middle.z);
                var post=Link(SteamPart.Pier,basePoint,Quaternion.LookRotation(Vector3.ProjectOnPlane(b-a,Vector3.up)));
                post.localScale=new(1,(middle.y-basePoint.y)/BuildingModel.SteamHeight,1);
            }
            foreach(var m in town.Machines) Supply(m);
            if(steamPlan!=null) Supply(steamPlan);
            foreach(var s in town.Sites)
            {
                if(!s.Adapter) continue;
                var turn=FacingRotation(s.Facing);
                var origin=Ground(s.X,s.Z);
                bool mill=s.Kind==Kind.Sawmill;
                Link(mill ? SteamPart.MillClutch : SteamPart.WinchClutch,origin,turn);
                var axle=BuildingModel.ClutchBase(mill);
                axle.y=BuildingModel.BandHeight;
                var top=origin+turn*axle;
                var pulley=Link(SteamPart.Pulley,top,turn);
                steamAdapters.Add((s,pulley));
                var source=town.EngineFor(s,steamPlan);
                if(source==null) continue;
                var start=Centre(source)+BuildingModel.PowerTakeoff;
                float clearance=CrossedRoof(start,top,source,null,s)+.34f;
                if(clearance>Max(start.y,top.y))
                {
                    void Extend(ref Vector3 point)
                    {
                        var lower=point;
                        point.y=clearance;
                        Span(SteamPart.Shaft,lower,point);
                        steamAdapters.Add((s,Link(SteamPart.Pulley,point,turn)));
                    }
                    Extend(ref start);
                    Extend(ref top);
                }
                Span(SteamPart.Band,start,top);
            }
            for(int i=used;i<steamLinks.Count;i++) steamLinks[i].gameObject.SetActive(false);
        }
    }
}
