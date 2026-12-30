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
        Transform apparatus,drive,flame;
        string activityStatus;
        public string RoomActivity { get; private set; }
        readonly StationActor operatorAtBench=new StationActor(),guest=new StationActor(),thirdScholar=new StationActor();

        sealed class StationActor
        {
            public Worker Person;
            public Transform Body;
            public ResidentRig Rig;
        }

#if VALLEY_PROOF
        public (Vector3 pin,Vector3 flame,bool hot,bool staffed) BenchProof =>
            (drive.localPosition,flame.localScale,flame.gameObject.activeSelf,
             operatorAtBench.Body && operatorAtBench.Body.gameObject.activeInHierarchy);
#endif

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
            SetModel(apparatus,room.HasStation ? new BuildingModel().RoomEquipment(room) : null);
            DisplaySamples(kind==Kind.Hall && !room.Merchant);
            SetModel(drive,new BuildingModel().MovingPart(kind,BuildingModel.Cutaway(room)));
            // Leave standing space within the existing six reserved cells.
            bool bench=kind is Kind.Bakery or Kind.Kiln or
                Kind.Windmill or Kind.Carpenter or Kind.School;
            apparatus.localScale=Vector3.one*(bench ? .77f : kind==Kind.Tavern ? .63f : 1);
            apparatus.localPosition=bench ? Vector3.left*.17f : Vector3.zero;
            if(kind is Kind.Bakery or Kind.Windmill)
            {
                apparatus.localPosition=Vector3.right*.04f;
                apparatus.localScale=new Vector3(.58f,.78f,.82f);
            }
            if(!flame)
                flame=DrawFire(roomWalls[1]).transform;
            flame.localPosition=kind==Kind.Bakery ? new Vector3(0,.69f,-.46f) : new Vector3(0,.50f,-.37f);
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
            if(site.Kind==Kind.Hall && !layout.Merchant) DisplaySamples(true);
            var work=site.Kind is Kind.Bakery or Kind.Windmill ? Workbench(site)?.Work : null;
            ShowRoomStock(site,work?.Step ?? BatchStep.Waiting);
            Worker first=town.InsideAtWork(site);
            bool school=site.Kind==Kind.School;
            Worker second=first?.Task is Work.Gather or Work.Studying ? town.InsideAtWork(site,first) : null;
            Worker third=school && second!=null ? town.InsideAtWork(site,first,second) : null;
            if(first!=operatorAtBench.Person || second!=guest.Person || third!=thirdScholar.Person || activityStatus!=first?.Status)
            {
                activityStatus=first?.Status;
                RoomActivity=first==null ? null : school ?
                    (third!=null ? "3 scholars at work" : second!=null ? "2 scholars at work" : first.Name+" · Studying") :
                    second==null ? $"{first.Name} · {first.Status}" :
                    $"{first.Name} & {second.Name} · Sharing a loaf";
            }
            // The world clock already stops for pause and reduced motion.
            float t=first==null ? 0 : clock;
            float stroke=work?.Stroke ?? Sin(t*6);
            PoseAtBench(operatorAtBench,first,1,work==null ? .69f+.30f*stroke : 0);
            PoseAtBench(guest,second,-1,.44f-.26f*stroke);
            PoseAtBench(thirdScholar,third,1,.53f+.24f*Cos(t*5));
            if(third!=null)
            {
                // Share the long edge of the desk inside the reserved work area.
                operatorAtBench.Body.localPosition+=Vector3.back*.28f;
                thirdScholar.Body.localPosition+=Vector3.forward*.28f;
            }
            bool hot=first!=null && site.Kind is Kind.Kiln or Kind.Bakery;
            if(flame.gameObject.activeSelf!=hot) flame.gameObject.SetActive(hot);
            float heat=hot ? 1+.093f*Sin(t*17)+.067f*Sin(t*29) : 0;
            boards.SetFloat("_Hearth",heat);
            if(hot) flame.localScale=new Vector3(1,.51f*heat,1);
            switch(site.Kind)
            {
                case Kind.Bakery:
                    drive.gameObject.SetActive(work?.Step!=BatchStep.Baking);
                    drive.localPosition=new Vector3(.24f+.115f*stroke,.851f,0);
                    drive.localRotation=Quaternion.Euler(0,-90,0)*Quaternion.Euler(-64*stroke,0,0);
                    break;
                case Kind.Windmill:
                    drive.localPosition=Vector3.up*.486f;
                    drive.localRotation=Quaternion.Euler(0,work?.Turn ?? 0,0);
                    break;
            }
            if(first!=null && work?.Step==BatchStep.Baking)
            {
                var body=operatorAtBench.Body;
                var toward=flame.position-body.position;
                toward.y=0;
                body.rotation=Quaternion.LookRotation(toward);
            }
            if(first!=null && work?.Person==first && (work.Milling || work.Rolling))
            {
                var body=operatorAtBench.Body;
                var point=work.Rolling ? drive.position : apparatus.TransformPoint(new Vector3(.47f,.87f,0));
                var local=body.InverseTransformPoint(point);
                operatorAtBench.Rig.Pose(0,0,Good.None,0,.24f-.11f*stroke,0,0,ResidentRig.Hold.Roll,local);
            }
        }
    }
}
