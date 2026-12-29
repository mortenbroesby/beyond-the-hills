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
                    rig.Logs[i]=Part(SteamPart.Fuel,new(-.461f,.278f+i*.21f,-.38f));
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
                Span(SteamPart.Pipe,a,b);
                if((a-b).sqrMagnitude<10) return;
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
                if(source!=null) Span(SteamPart.Band,Centre(source)+BuildingModel.PowerTakeoff,top);
            }
            for(int i=used;i<steamLinks.Count;i++) steamLinks[i].gameObject.SetActive(false);
        }
    }
}
