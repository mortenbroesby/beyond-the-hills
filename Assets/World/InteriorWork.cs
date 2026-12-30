using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        internal Mesh MovingPart(Kind kind,bool spindle=false)
        {
            switch(kind)
            {
                case Kind.Bakery:
                    Log(Vector3.left*.44f,Vector3.right*.44f,.046f,Bark,Bark);
                    Log(Vector3.left*.29f,Vector3.right*.29f,.094f,Pine,Heart);
                    break;
                case Kind.Windmill:
                    if(spindle) MillSpindle();
                    Log(Vector3.zero,Vector3.up*.111f,.394f,Stone,Dye(0xc9bb9a));
                    for(int i=0;i<6;i++)
                    {
                        var turn=Quaternion.Euler(0,i*60,0);
                        Board(turn*new Vector3(.27f,.112f,0),new Vector3(.21f,.01f,.033f),Slate,turn);
                    }
                    break;
                default: return null;
            }
            return Join("Workshop drive");
        }
    }

    public sealed partial class ValleyWorld
    {
        Transform apparatus,drive;
        string activityStatus;
        public string RoomActivity { get; private set; }
        readonly StationActor operatorAtBench=new StationActor();

        sealed class StationActor
        {
            public Worker Person;
            public Transform Body;
            public ResidentRig Rig;
        }

        readonly Transform[] hallSamples=new Transform[4];

        internal int SampleCount(int i) => i switch
        {
            0=>town.Available(Good.Copper), 1=>town.CopperIngots, 2=>town.Wire, _=>town.Gears
        };

        void DisplaySamples(bool hall)
        {
            for(int i=0;i<4;i++)
            {
                bool stocked=hall && SampleCount(i)>0;
                if(stocked && !hallSamples[i])
                {
                    var mesh=Sample(i);
                    var sample=hallSamples[i]=Draw(mesh.name,mesh,equipment,apparatus).transform;
                    float size=.29f/Max(mesh.bounds.size.x,mesh.bounds.size.z);
                    sample.localScale=Vector3.one*size;
                    sample.localPosition=new Vector3((i-1.5f)*.334f,1.072f,.29f)-
                        new Vector3(mesh.bounds.center.x,mesh.bounds.min.y,mesh.bounds.center.z)*size;
                }
                if(hallSamples[i] && hallSamples[i].gameObject.activeSelf!=stocked)
                    hallSamples[i].gameObject.SetActive(stocked);
            }
        }

#if VALLEY_PROOF
        internal bool SampleVisible(int i) => hallSamples[i] && hallSamples[i].gameObject.activeInHierarchy;
#endif

        void PrepareWork(RoomVisit room)
        {
            var kind=room.House.Kind;
            SetModel(apparatus,new BuildingModel().RoomEquipment(room));
            DisplaySamples(kind==Kind.Hall);
            SetModel(drive,new BuildingModel().MovingPart(kind,true));
            bool mill=kind==Kind.Windmill;
            apparatus.localScale=mill ? new Vector3(.58f,.78f,.82f) : Vector3.one;
            apparatus.localPosition=mill ? Vector3.right*.04f : Vector3.zero;
        }

        void PoseWorker(StationActor actor,Worker person,Transform parent,float reach)
        {
            if(actor.Person!=person)
            {
                if(!actor.Body)
                {
                    var material=roomWalker.GetComponent<MeshRenderer>().sharedMaterial;
                    actor.Body=Draw("At work",null,material,parent).transform;
                    actor.Body.localScale=Vector3.one*1.16f;
                }
                actor.Person=person;
                actor.Rig=person==null ? null : new ResidentRig(person.Face,person.Name);
                SetModel(actor.Body,actor.Rig?.Skin);
            }
            actor.Rig?.Pose(0,0,Good.None,reach);
        }

        void PoseAtBench(StationActor actor,Worker person,int side,float reach)
        {
            PoseWorker(actor,person,station,reach);
            if(person==null) return;
            actor.Body.localScale=BuildingModel.Cutaway(layout) && layout.House.Kind==Kind.Windmill ? roomWalker.localScale : Vector3.one*1.16f;
            actor.Body.localPosition=new Vector3(side*.55f,.038f,0);
            actor.Body.localRotation=Quaternion.LookRotation(Vector3.left*side);
        }

        readonly StationActor fitter=new StationActor();

        void ShowFitter(RoomVisit room,bool reduced)
        {
            var s=room.House;
            var worker=s.RoomOrder!=Furnishing.None && s.RoomCell/room.Cells==room.Level ? town.RoomBuilder(s) : null;
            if(worker!=null && (worker.X!=s.GateX || worker.Z!=s.GateZ || worker.Steps!=0)) worker=null;
            PoseWorker(fitter,worker,interior,reduced || worker==null ? .5f : .6f+.35f*Sin(worker.Timer*.4f));
            if(worker==null) return;
            fitter.Body.localScale=BuildingModel.Cutaway(room) ? roomWalker.localScale : Vector3.one*1.16f;
            var centre=CentreOfPiece(s.RoomCell%room.Cells,s.RoomOrder);
            float closest=float.MaxValue;
            for(int i=0;i<room.Cells;i++)
            {
                if(!room.Open(i) || room.Planned(i) || (roomRig!=null && i==room.Feet)) continue;
                var point=RoomPoint(i);
                float distance=(centre-point).sqrMagnitude;
                if(distance>=closest) continue;
                closest=distance;
                fitter.Body.localPosition=point;
                fitter.Body.localRotation=Quaternion.LookRotation(centre-point);
            }
        }

        void ShowWork(Site site)
        {
            if(site.Kind==Kind.Hall) DisplaySamples(true);
            var work=site.Kind==Kind.Windmill ? Workbench(site)?.Work : null;
            ShowRoomStock(site,work?.Step ?? BatchStep.Waiting);
            Worker first=town.InsideAtWork(site);
            if(first!=operatorAtBench.Person || activityStatus!=first?.Status)
            {
                activityStatus=first?.Status;
                RoomActivity=first==null ? null : $"{first.Name} · {first.Status}";
            }
            PoseAtBench(operatorAtBench,first,1,0);
            drive.localPosition=Vector3.up*.486f;
            drive.localRotation=Quaternion.Euler(0,work?.Turn ?? 0,0);
            if(first!=null && work?.Person==first && work.Milling)
            {
                float stroke=work.Stroke;
                var body=operatorAtBench.Body;
                var point=apparatus.TransformPoint(new Vector3(.47f,.87f,0));
                var local=body.InverseTransformPoint(point);
                operatorAtBench.Rig.Pose(0,0,Good.None,0,.24f-.11f*stroke,0,0,ResidentRig.Hold.Roll,local);
            }
        }
    }
}
