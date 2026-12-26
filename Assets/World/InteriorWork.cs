using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        internal Mesh MovingPart(Kind kind)
        {
            switch(kind)
            {
                case Kind.Bakery:
                    Log(Vector3.left*.44f,Vector3.right*.44f,.046f,Bark,Bark);
                    Log(Vector3.left*.29f,Vector3.right*.29f,.094f,Pine,Heart);
                    break;
                case Kind.Sawmill:
                    var steel=Dye(0xb9c9cf);
                    Log(Vector3.back*.031f,Vector3.forward*.031f,.303f,Slate,steel);
                    for(int i=0;i<18;i++)
                    {
                        var turn=Quaternion.Euler(0,0,i*20);
                        Board(turn*Vector3.up*.318f,new Vector3(.067f,.077f,.048f),steel,
                            turn*Quaternion.Euler(0,0,33));
                    }
                    break;
                case Kind.Windmill:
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

        internal Mesh RoomFire()
        {
            for(int i=-2;i<=2;i++)
            {
                float h=.53f-.086f*Abs(i);
                Board(new Vector3(i*.17f,h*.48f,0),new Vector3(.16f,h,.07f),
                    Dye(0xff5d20),Quaternion.Euler(0,0,12*i));
                Board(new Vector3(i*.17f,h*.24f,-.05f),new Vector3(.13f,h*.52f,.045f),
                    Dye(0xffda55),Quaternion.Euler(0,0,-8*i));
            }
            return Join("Hearth flames");
        }
    }

    public sealed partial class ValleyWorld
    {
        Transform apparatus,drive,flame;
        string activityStatus;
        public string RoomActivity { get; private set; }
        readonly StationActor operatorAtBench=new StationActor(),guest=new StationActor();

        sealed class StationActor
        {
            public Worker Person;
            public Transform Body;
            public ResidentRig Rig;
        }

#if UNITY_STANDALONE_OSX && !VALLEY_PROFILE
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

#if UNITY_STANDALONE_OSX && !VALLEY_PROFILE
        internal bool SampleVisible(int i) => hallSamples[i] && hallSamples[i].gameObject.activeInHierarchy;
#endif

        void PrepareWork(RoomVisit room)
        {
            var kind=room.House.Kind;
            SetModel(apparatus,room.HasStation ? new BuildingModel().RoomEquipment(room) : null);
            DisplaySamples(kind==Kind.Hall && !room.Merchant);
            SetModel(drive,new BuildingModel().MovingPart(kind));
            // Leave standing space within the existing six reserved cells.
            bool bench=kind is Kind.Bakery or Kind.Kiln or Kind.Blacksmith or Kind.Sawmill or
                Kind.Windmill or Kind.Quarry or Kind.Carpenter or Kind.School;
            apparatus.localScale=Vector3.one*(bench ? .77f : kind==Kind.Tavern ? .63f : 1);
            apparatus.localPosition=bench ? Vector3.left*.17f : Vector3.zero;
            if(kind is Kind.Bakery or Kind.Windmill or Kind.Sawmill or Kind.Woodcutter)
            {
                apparatus.localPosition=Vector3.right*(kind==Kind.Woodcutter ? .18f : .04f);
                apparatus.localScale=new Vector3(kind==Kind.Woodcutter ? .81f : .58f,.78f,.82f);
            }
            if(!flame)
                flame=Draw("Fire",Keep(new BuildingModel().RoomFire()),equipment,roomWalls[1]).transform;
            flame.localPosition=kind==Kind.Bakery ? new Vector3(0,.69f,-.46f) : new Vector3(0,.50f,-.37f);
        }

        void PoseAtBench(StationActor actor,Worker person,int side,float reach)
        {
            if(actor.Person!=person)
            {
                if(!actor.Body)
                {
                    var material=roomWalker.GetComponent<MeshRenderer>().sharedMaterial;
                    actor.Body=Draw("At work",null,material,station).transform;
                    actor.Body.localScale=Vector3.one*1.16f;
                    actor.Body.localPosition=new Vector3(side*.55f,.038f,0);
                    actor.Body.localRotation=Quaternion.LookRotation(Vector3.left*side);
                }
                actor.Person=person;
                actor.Rig=person==null ? null : new ResidentRig(person.Face,person.Name);
                SetModel(actor.Body,actor.Rig?.Skin);
            }
            actor.Rig?.Pose(0,0,Good.None,reach);
        }

        void ShowWork(Site site)
        {
            if(site.Kind==Kind.Hall && !layout.Merchant) DisplaySamples(true);
            ShowRoomStock(site);
            Worker first=town.InsideAtWork(site);
            Worker second=first?.Task==Work.Gather ? town.InsideAtWork(site,first) : null;
            if(first!=operatorAtBench.Person || second!=guest.Person || activityStatus!=first?.Status)
            {
                activityStatus=first?.Status;
                RoomActivity=first==null ? null : second==null ? $"{first.Name} · {first.Status}" :
                    $"{first.Name} & {second.Name} · Sharing a loaf";
            }
            // The world clock already stops for pause and reduced motion.
            float t=first==null ? 0 : clock;
            float stroke=Sin(t*6);
            PoseAtBench(operatorAtBench,first,1,.69f+.30f*stroke);
            PoseAtBench(guest,second,-1,.44f-.26f*stroke);
            bool hot=first!=null && site.Kind is Kind.Kiln or Kind.Blacksmith or Kind.Bakery;
            if(flame.gameObject.activeSelf!=hot) flame.gameObject.SetActive(hot);
            float heat=hot ? 1+.093f*Sin(t*17)+.067f*Sin(t*29) : 0;
            boards.SetFloat("_Hearth",heat);
            if(hot) flame.localScale=new Vector3(1,heat,1);
            switch(site.Kind)
            {
                case Kind.Bakery:
                    drive.localPosition=new Vector3(.25f,.802f,.17f*stroke);
                    drive.localRotation=Quaternion.Euler(stroke*100,0,0);
                    break;
                case Kind.Sawmill:
                    drive.localPosition=Vector3.up*.645f;
                    drive.localRotation=Quaternion.Euler(0,0,t*-220);
                    break;
                case Kind.Windmill:
                    drive.localPosition=Vector3.up*.486f;
                    drive.localRotation=Quaternion.Euler(0,t*95,0);
                    break;
            }
        }
    }
}
