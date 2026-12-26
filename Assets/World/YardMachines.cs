using System.Collections.Generic;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        sealed class MachineRig
        {
            public Machine Kind;
            public Transform Pad,Drive,Reel,Level;
            public Transform[] Logs,Boards;
        }

        readonly Mesh[] yardPads=new Mesh[4];
        readonly Mesh[,] yardCorners=new Mesh[4,2];
        readonly RenderTexture[] yardPictures=new RenderTexture[4];
        readonly List<MachineRig> machinery=new();
        readonly List<YardMachine> connectedMachines=new();
        Mesh yardLog,yardBoard,fireBed,bankLevel,factoryBlade;
        MachineRig planRig;
        MeshRenderer planCorners;
        (Machine Kind,int X,int Z)? machinePlan;
        bool reclaimMachine,allowMachine,blockedMachine;
        internal int VisibleMachines { get; private set; }

        Vector3 YardCentre(Machine kind,int x,int z)
        {
            float offset=(Town.MachineSize(kind)-1)*.5f;
            return Ground(x+offset,z+offset);
        }

        MachineRig MakeMachine(Machine kind)
        {
            int k=(int)kind;
            if(!yardPads[k]) yardPads[k]=Keep(new BuildingModel().UtilityPad(kind));
            var rig=new MachineRig { Kind=kind, Pad=Draw(kind+" pad",yardPads[k],solidSurface).transform };
            Transform Part(string label,Mesh mesh,Vector3 position,float scale=1)
            {
                var part=Draw(label,mesh,solidSurface,rig.Pad);
                part.transform.localPosition=position;
                part.transform.localScale=Vector3.one*scale;
                props.Clear();
                props.SetFloat("_PivotHeight",position.y);
                part.SetPropertyBlock(props);
                return part.transform;
            }
            Transform Stock(string label,Mesh mesh,Vector3 position)
            {
                var slot=Part(label,mesh,position);
                slot.gameObject.SetActive(false);
                return slot;
            }
            if(kind is Machine.Generator or Machine.Factory && !yardLog) yardLog=Keep(new BuildingModel().YardLog());
            switch(kind)
            {
                case Machine.Workshop:
                    rig.Drive=Part("Winding gear",Sample(3),new Vector3(.33f,1.04f,-.076f),1.53f);
                    rig.Drive.localRotation=Quaternion.Euler(-90,0,0);
                    rig.Reel=Part("Copper reel",Sample(2),new Vector3(-.34f,.80f,.128f),1.23f);
                    break;
                case Machine.Battery:
                    if(!bankLevel) bankLevel=Keep(new BuildingModel().ZincLevel());
                    rig.Level=Stock("Charge",bankLevel,Vector3.up*.296f);
                    break;
                case Machine.Generator:
                    if(!beltWheel) beltWheel=Keep(new BuildingModel().BeltWheel());
                    if(!fireBed) fireBed=Keep(new BuildingModel().FireBed());
                    rig.Drive=Part("Generator pulley",beltWheel,new Vector3(.547f,.804f,-.017f),1.38f);
                    rig.Level=Stock("Furnace",fireBed,new Vector3(-.3f,.42f,-.17f));
                    rig.Logs=new Transform[2];
                    for(int i=0;i<rig.Logs.Length;i++)
                        rig.Logs[i]=Stock("Fuel log",yardLog,new Vector3(.435f,.41f,-.686f+i*.264f));
                    break;
                case Machine.Factory:
                    if(!factoryBlade) factoryBlade=Keep(new BuildingModel().FactoryBlade());
                    if(!yardBoard) yardBoard=Keep(new BuildingModel().YardBoard());
                    rig.Drive=Part("Circular saw",factoryBlade,new Vector3(0,1.46f,-.143f));
                    rig.Logs=new[]{Stock("Factory log",yardLog,new Vector3(-.63f,.99f,.35f))};
                    rig.Boards=new Transform[ProductionCatalog.Batch(Good.Plank).Yield];
                    for(int i=0;i<rig.Boards.Length;i++)
                        rig.Boards[i]=Stock("Finished board",yardBoard,new Vector3(.56f,.362f+i*.105f,-.885f));
                    break;
            }
            return rig;
        }

        internal RenderTexture MachinePicture(Machine kind)
        {
            int k=(int)kind;
            var picture=yardPictures[k];
            if(picture && picture.IsCreated()) return picture;
            var rig=MakeMachine(kind);
            if(kind==Machine.Battery) rig.Level.gameObject.SetActive(true);
            return yardPictures[k]=RenderStudy(rig.Pad,new Vector3(.66f,-.85f,1),PortraitPixels,picture,true);
        }

        static GridFootprint PadBounds(Machine kind,int x,int z)
        {
            int side=Town.MachineSize(kind)*Town.Subdivisions;
            return new GridFootprint(x*Town.Subdivisions,z*Town.Subdivisions,side,side);
        }

        public void ShowMachineBounds(Machine kind,int x,int z)
        {
            GuideArea(PadBounds(kind,x,z),false);
            blockedMachine=true;
        }

        void ClearMachinePlan()
        {
            if(blockedMachine) HideGarden();
            blockedMachine=false;
            if(!machinePlan.HasValue) return;
            drawnGrid=null;
            machinePlan=null;
            HideGarden();
            if(planRig!=null) planRig.Pad.gameObject.SetActive(false);
            if(planCorners) planCorners.enabled=false;
        }

        public void ShowMachine(YardMachine preview,bool valid,bool remove)
        {
            if(preview==null) ClearMachinePlan();
            else
            {
                blockedMachine=false;
                var key=(preview.Kind,preview.X,preview.Z);
                if(machinePlan!=key || allowMachine!=valid || reclaimMachine!=remove)
                {
                    poleChange=towerChange=null;
                    drawnGrid=null;
                    machinePlan=key;
                    allowMachine=valid;
                    reclaimMachine=remove;
                    var centre=YardCentre(key.Kind,key.X,key.Z);
                    int size=Town.MachineSize(key.Kind);
                    GuideArea(PadBounds(key.Kind,key.X,key.Z),valid && !remove);
                    int k=(int)key.Kind, warning=valid && !remove ? 0 : 1;
                    if(!yardCorners[k,warning]) yardCorners[k,warning]=Keep(new BuildingModel().YardCorners(size,warning!=0));
                    if(!planCorners) planCorners=Draw("Pad preview",yardCorners[k,warning],solidSurface);
                    planCorners.GetComponent<MeshFilter>().sharedMesh=yardCorners[k,warning];
                    planCorners.enabled=true;
                    planCorners.transform.position=centre;
                    if(planRig!=null) planRig.Pad.gameObject.SetActive(false);
                    if(!remove)
                    {
                        if(planRig!=null && planRig.Kind!=key.Kind)
                        {
                            Destroy(planRig.Pad.gameObject);
                            planRig=null;
                        }
                        planRig??=MakeMachine(key.Kind);
                        planRig.Pad.position=centre;
                        planRig.Pad.gameObject.SetActive(true);
                    }
                }
            }
            RefreshPoles();
        }

        bool MachinesMatch()
        {
            if(connectedMachines.Count!=town.Machines.Count) return false;
            for(int i=0;i<connectedMachines.Count;i++)
                if(connectedMachines[i]!=town.Machines[i]) return false;
            return true;
        }

        void SyncMachines()
        {
            connectedMachines.Clear();
            connectedMachines.AddRange(town.Machines);
            for(int i=0;i<connectedMachines.Count;i++)
            {
                var m=connectedMachines[i];
                if(i==machinery.Count) machinery.Add(MakeMachine(m.Kind));
                if(machinery[i].Kind!=m.Kind)
                {
                    machinery[i].Pad.gameObject.SetActive(false);
                    Destroy(machinery[i].Pad.gameObject);
                    machinery[i]=MakeMachine(m.Kind);
                }
                machinery[i].Pad.position=YardCentre(m.Kind,m.X,m.Z);
            }
            while(machinery.Count>connectedMachines.Count)
            {
                int i=machinery.Count-1;
                machinery[i].Pad.gameObject.SetActive(false);
                Destroy(machinery[i].Pad.gameObject);
                machinery.RemoveAt(i);
            }
            VisibleMachines=machinery.Count+(machinePlan.HasValue && !reclaimMachine ? 1 : 0);
        }

        void RunMachines(float dt)
        {
            if(machinery.Count==0) return;
            town.ReadPowerState();
            for(int i=0;i<machinery.Count;i++)
            {
                var rig=machinery[i];
                var m=connectedMachines[i];
                bool powered=town.MachinePowered(m);
                if(m.Kind==Machine.Battery)
                {
                    rig.Level.gameObject.SetActive(m.Charge>0);
                    rig.Level.localScale=new Vector3(1,(float)m.Charge/Town.BankCapacity,1);
                    continue;
                }
                if(m.Kind==Machine.Generator)
                {
                    for(int j=0;j<rig.Logs.Length;j++) rig.Logs[j].gameObject.SetActive(j<m.Logs);
                    rig.Level.gameObject.SetActive(powered || m.Fuel>0);
                    rig.Level.localScale=new Vector3(1,powered ? 1 : (float)m.Fuel/Town.LogEnergy,1);
                }
                if(m.Kind==Machine.Factory)
                {
                    rig.Logs[0].gameObject.SetActive(m.Logs>0 || m.Ticks>0);
                    rig.Logs[0].localPosition=new Vector3(m.Ticks>0 ? .62f-m.Ticks*.03125f : -.63f,.99f,.35f);
                    for(int j=0;j<rig.Boards.Length;j++) rig.Boards[j].gameObject.SetActive(j<m.Boards);
                }
                if(dt<=0) continue;
                if(m.Kind==Machine.Workshop)
                {
                    if(!town.NeedsPower(m)) continue;
                    float angle=dt*(powered ? 170 : 85);
                    rig.Drive.Rotate(0,angle,0);
                    rig.Reel.Rotate(0,-angle*1.6f,0);
                }
                else if(powered) rig.Drive.Rotate(0,0,-260*dt);
            }
        }
    }
}
