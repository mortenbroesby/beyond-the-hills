using System.Collections.Generic;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        sealed class MachineRig
        {
            public Machine Kind;
            public bool Twin;
            public Transform SecondGrate;
            public Transform Pad,Drive,Reel,Level,Reserve;
            public Transform[] Logs,Gauges;
            public Transform[,] Rails;
            public Transform Piston,Rod;
            public MeshRenderer Exhaust,Stack,SecondStack;
            public float Angle;
            public MeshFilter Stand;
            public YardMachine Order;
            public int Remaining;
            public HandBatch Batch;
            public WorkshopStop Stop;
            public bool Steady,Turning;
            public bool Matches(YardMachine m) =>
                Kind==m.Kind && Twin==m.Twin && (Kind!=Machine.Battery || Gauges.Length==m.Cells);
        }

        const int YardKinds=(int)Machine.Engine+1;
        readonly Mesh[] yardPads=new Mesh[YardKinds+1]; // Last slot is the twin boiler.
        readonly Mesh[,] yardCorners=new Mesh[YardKinds,2];
        readonly RenderTexture[] yardPictures=new RenderTexture[YardKinds];
        readonly List<MachineRig> machinery=new();
        readonly List<YardMachine> connectedMachines=new();
        Mesh yardLog,fireBed,bankCell,bankLid,bankRails,bankLevel,bankReserve;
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

        MachineRig MakeMachine(Machine kind,int cells=1,bool twin=false)
        {
            int k=twin ? YardKinds : (int)kind;
            if(!yardPads[k]) yardPads[k]=Keep(new BuildingModel().UtilityPad(kind,twin));
            var rig=new MachineRig { Kind=kind, Twin=twin, Pad=Draw(kind+" pad",yardPads[k],solidSurface).transform };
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
            switch(kind)
            {
                case Machine.Boiler:
                case Machine.Engine:
                case Machine.Dynamo:
                    FitSteam(rig);
                    break;
                case Machine.Workshop:
                    rig.Drive=Part("Winding gear",Sample(3),new Vector3(.33f,1.04f,-.076f),1.53f);
                    rig.Drive.localRotation=Quaternion.Euler(-90,0,0);
                    rig.Reel=Part("Copper reel",Sample(2),new Vector3(-.34f,.80f,.128f),1.23f);
                    break;
                case Machine.Battery:
                    if(!bankCell) bankCell=Keep(new BuildingModel().ZincCell());
                    if(!bankLid) bankLid=Keep(new BuildingModel().BatteryLid());
                    if(!bankRails) bankRails=Keep(new BuildingModel().BatteryRails());
                    if(!bankLevel) bankLevel=Keep(new BuildingModel().ZincLevel());
                    if(!bankReserve) bankReserve=Keep(new BuildingModel().ReserveMark());
                    rig.Gauges=new Transform[cells];
                    rig.Rails=new Transform[cells,2];
                    for(int i=0;i<cells;i++)
                    {
                        float y=BuildingModel.BankBase+i*BuildingModel.CellPitch;
                        Part("Zinc cell",bankCell,Vector3.up*y);
                        rig.Gauges[i]=Stock("Cell charge",bankLevel,Vector3.up*(y+BuildingModel.GaugeBase));
                    }
                    Part("Terminal cap",bankLid,Vector3.up*(BuildingModel.BankBase+cells*BuildingModel.CellPitch));
                    float threshold=BuildingModel.BankBase+BuildingModel.GaugeBase+cells*BuildingModel.GaugeHeight/4;
                    rig.Reserve=Stock("Protected quarter",bankReserve,Vector3.up*threshold);
                    break;
                case Machine.Generator:
                    if(!yardLog) yardLog=Keep(new BuildingModel().YardLog());
                    if(!beltWheel) beltWheel=Keep(new BuildingModel().BeltWheel());
                    if(!fireBed) fireBed=Keep(new BuildingModel().FireBed());
                    rig.Drive=Part("Generator pulley",beltWheel,new Vector3(.547f,.804f,-.017f),1.38f);
                    rig.Level=Stock("Furnace",fireBed,new Vector3(-.3f,.42f,-.17f));
                    rig.Logs=new Transform[2];
                    for(int i=0;i<rig.Logs.Length;i++)
                        rig.Logs[i]=Stock("Fuel log",yardLog,new Vector3(.435f,.41f,-.686f+i*.264f));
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
            if(kind==Machine.Battery) rig.Gauges[0].gameObject.SetActive(true);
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
            steamPlan=null;
            steamDirty=true;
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
                    steamPlan=remove ? null : preview;
                    steamDirty=true;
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
                if(connectedMachines[i]!=town.Machines[i] || !machinery[i].Matches(town.Machines[i])) return false;
            return true;
        }

        void SyncMachines()
        {
            connectedMachines.Clear();
            connectedMachines.AddRange(town.Machines);
            for(int i=0;i<connectedMachines.Count;i++)
            {
                var m=connectedMachines[i];
                if(i==machinery.Count) machinery.Add(MakeMachine(m.Kind,m.Cells,m.Twin));
                if(!machinery[i].Matches(m))
                {
                    machinery[i].Pad.gameObject.SetActive(false);
                    Destroy(machinery[i].Pad.gameObject);
                    machinery[i]=MakeMachine(m.Kind,m.Cells,m.Twin);
                }
                machinery[i].Pad.position=YardCentre(m.Kind,m.X,m.Z);
                if(m.Kind==Machine.Battery)
                {
                    // Each pair has one owner. Positive map Z points back in world space.
                    LinkBank(machinery[i],m,0,1,0);
                    LinkBank(machinery[i],m,1,0,1);
                }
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

        void LinkBank(MachineRig rig,YardMachine bank,int axis,int dx,int dz)
        {
            int linked=town.LinkedCells(bank,dx,dz);
            var step=Ground(bank.X+dx,bank.Z+dz)-rig.Pad.position;
            var span=new Vector3(.20f,step.y,0);
            for(int i=0;i<bank.Cells;i++)
            {
                var rail=rig.Rails[i,axis];
                if(i>=linked)
                {
                    if(rail) rail.gameObject.SetActive(false);
                    continue;
                }
                if(!rail) rig.Rails[i,axis]=rail=Draw("Cell link",bankRails,solidSurface,rig.Pad).transform;
                rail.gameObject.SetActive(true);
                rail.localPosition=step*.5f+Vector3.up*(BuildingModel.BankBase+BuildingModel.CellPitch*i+.755f);
                rail.localRotation=Quaternion.Euler(0,90*axis,0)*Quaternion.FromToRotation(Vector3.right,span);
                rail.localScale=new Vector3(span.magnitude,1,1);
            }
        }

        public YardMachine MachineAtPixel(Vector2 point)
        {
            var ray=View.ScreenPointToRay(point);
            float nearest=float.MaxValue;
            YardMachine hit=null;
            for(int i=0;i<machinery.Count;i++)
            {
                var pad=machinery[i].Pad;
                if(HitSurface(pad,ray,ref nearest)) hit=connectedMachines[i];
                for(int j=0;j<pad.childCount;j++)
                    if(HitSurface(pad.GetChild(j),ray,ref nearest)) hit=connectedMachines[i];
            }
            return hit;
        }

#if VALLEY_PROOF
        public void VerifyBanks()
        {
            if(!MachinesMatch()) throw new System.Exception("Stale utility equipment");
            for(int i=0;i<machinery.Count;i++)
            {
                var bank=town.Machines[i];
                if(bank.Kind!=Machine.Battery) continue;
                var rig=machinery[i];
                int cells=0,rails=0;
                foreach(var part in rig.Pad.GetComponentsInChildren<MeshFilter>())
                {
                    if(part.sharedMesh==bankCell) cells++;
                    if(part.sharedMesh==bankRails) rails++;
                }
                if(cells!=bank.Cells || rig.Reserve.gameObject.activeInHierarchy!=bank.Protected)
                    throw new System.Exception("Incorrect battery stack");
                for(int level=0;level<cells;level++)
                {
                    var gauge=rig.Gauges[level];
                    float expected=Mathf.Clamp01((float)bank.Charge/Town.BankCapacity-level);
                    float actual=gauge.gameObject.activeInHierarchy ? gauge.localScale.y : 0;
                    if(Mathf.Abs(expected-actual)>.0001f) throw new System.Exception("Incorrect charge level");
                }
                var grid=town.PowerGrid();
                int group=grid.GroupAt(bank.X,bank.Z);
                for(int axis=0;axis<2;axis++)
                {
                    int dx=1-axis,dz=axis;
                    var other=town.MachineAt(bank.X+dx,bank.Z+dz);
                    int count=group>=0 && other?.Kind==Machine.Battery && grid.GroupAt(other.X,other.Z)==group
                        ? Mathf.Min(cells,other.Cells) : 0;
                    rails-=count;
                    for(int level=0;level<cells;level++)
                    {
                        var rail=rig.Rails[level,axis];
                        bool visible=rail && rail.gameObject.activeInHierarchy;
                        if(visible!=(level<count)) throw new System.Exception("Mismatched battery links");
                        if(!visible) continue;
                        var expected=(Ground(bank.X,bank.Z)+Ground(bank.X+dx,bank.Z+dz))*.5f+
                            Vector3.up*(BuildingModel.BankBase+BuildingModel.CellPitch*level+.755f);
                        if((rail.position-expected).sqrMagnitude>.0001f) throw new System.Exception("Shifted battery link");
                    }
                }
                if(rails!=0) throw new System.Exception("Unexpected copper rails");
            }
        }
#endif

#if VALLEY_PROOF
        internal int DriveSounds => tradeVoices[(int)TradeSound.Clutch].Played;

        internal float CheckDrive(YardMachine m,WorkshopStop stop,bool active)
        {
            var rig=machinery[connectedMachines.IndexOf(m)];
            bool bank=m.Kind==Machine.Battery;
            bool stand=rig.Stand && rig.Stand.gameObject.activeInHierarchy;
            if(stand!=(stop!=WorkshopStop.None) || stand && rig.Stand.sharedMesh!=
                (bank ? (stop==WorkshopStop.Suspended ? rackClosed : rackBlocked) : StandMesh(stop)))
                throw new System.Exception("Drive rail "+m.Kind+" "+stop);
            if(bank) VerifyBanks();
            else if(town.MachinePowered(m)!=active || rig.Exhaust.enabled!=active)
                throw new System.Exception("Drive power "+m.Kind+" "+stop);
            return rig.Angle;
        }

        internal int FuelSounds => tradeVoices[(int)TradeSound.Fuel].Played;

        internal void CheckFuelRack(YardMachine m,WorkshopStop stop)
        {
            var rig=machinery[connectedMachines.IndexOf(m)];
            bool stand=rig.Stand && rig.Stand.gameObject.activeInHierarchy;
            if(stand!=(stop!=WorkshopStop.None) || stand && rig.Stand.sharedMesh!=
                (stop==WorkshopStop.Suspended ? rackClosed : rackBlocked) || rig.Logs.Length!=m.LogLimit)
                throw new System.Exception("Rack state "+m.Kind+" "+stop);
            for(int i=0;i<rig.Logs.Length;i++)
                if(rig.Logs[i].gameObject.activeInHierarchy!=(i<m.Logs))
                    throw new System.Exception("Rack count "+m.Logs);
            if(stand)
            {
                var t=rig.Stand.transform;
                var b=rig.Stand.sharedMesh.bounds;
                var edge=t.localPosition+Vector3.Scale(t.localScale,b.max);
                var front=t.localPosition+Vector3.Scale(t.localScale,b.min);
                if(edge.x>1 || front.x< -1 || front.z< -1 || front.y<0)
                    throw new System.Exception("Rail outside rack "+front+" "+edge);
            }
        }

        internal (int wire,int gear,int release) WindingSounds =>
            (tradeVoices[(int)TradeSound.Ratchet].Played,tradeVoices[(int)TradeSound.Plane].Played,
                tradeVoices[(int)TradeSound.Release].Played);

        internal Quaternion Spindle(YardMachine m)
        {
            var rig=machinery[connectedMachines.IndexOf(m)];
            return (m.Batch==HandBatch.Wire ? rig.Reel : rig.Drive).localRotation;
        }

        internal void CheckSpindles(YardMachine m,WorkshopStop stop)
        {
            var rig=machinery[connectedMachines.IndexOf(m)];
            bool stand=rig.Stand && rig.Stand.gameObject.activeInHierarchy;
            if(stand!=(stop!=WorkshopStop.None) || stand && rig.Stand.sharedMesh!=StandMesh(stop) ||
                rig.Drive.gameObject.activeInHierarchy!=(m.Batch!=HandBatch.Wire) ||
                rig.Reel.gameObject.activeInHierarchy!=(m.Batch!=HandBatch.Gear))
                throw new System.Exception("Workshop "+stop+" "+m.Batch+" "+m.Ticks);
        }
#endif

        Mesh rackClosed,rackBlocked;

        void ShowMachineStop(MachineRig rig,WorkshopStop stop)
        {
            if(stop==WorkshopStop.None)
            {
                if(rig.Stand) rig.Stand.gameObject.SetActive(false);
                return;
            }
            bool drive=rig.Kind is Machine.Engine or Machine.Dynamo;
            var mesh=drive || rig.Kind==Machine.Workshop ? StandMesh(stop) : stop==WorkshopStop.Suspended ?
                (rackClosed??=Keep(new BuildingModel().StopStand(true,true))) :
                (rackBlocked??=Keep(new BuildingModel().StopStand(false,true)));
            if(!rig.Stand)
            {
                rig.Stand=Draw("Equipment rail",mesh,figureWood,rig.Pad).GetComponent<MeshFilter>();
                var t=rig.Stand.transform;
                if(drive)
                {
                    // Plant the feet on the front sill, outboard of the crank pin.
                    t.localPosition=new Vector3(BuildingModel.FlywheelCentre.x,.203f,-.65f);
                    t.localScale=new Vector3(.9f,.86f,.36f);
                }
                else if(rig.Kind==Machine.Battery)
                {
                    // Bolt the rail to the inspection hatch, in front of the terminals.
                    float lid=BuildingModel.BankBase+rig.Gauges.Length*BuildingModel.CellPitch;
                    t.localPosition=new Vector3(0,lid+.15f,-.36f);
                    t.localRotation=Quaternion.Euler(90,0,0);
                    t.localScale=new Vector3(.74f,.64f,.4f);
                }
                else if(rig.Kind==Machine.Workshop) t.localPosition=new Vector3(.43f,.104f,-.68f);
                else
                {
                    bool boiler=rig.Kind==Machine.Boiler;
                    t.localPosition=new Vector3(boiler ? BuildingModel.RackX(rig.Twin) : .435f,
                        rig.Twin ? .34f : .064f,-.969f);
                    t.localScale=new Vector3((boiler ? .183f : .31f)/.244f,.72f,.28f);
                }
            }
            else
            {
                if(rig.Stand.sharedMesh!=mesh) rig.Stand.sharedMesh=mesh;
                rig.Stand.gameObject.SetActive(true);
            }
        }

        void FuelRack(MachineRig rig,YardMachine m)
        {
            var stop=town.FuelStop(m);
            if(rig.Stop!=stop) ShowMachineStop(rig,stop);
            rig.Stop=stop;
            // A cold generator can burn the new log before the next frame.
            int energy=m.Fuel+m.Logs*Town.LogEnergy;
            if(rig.Order==m && energy>rig.Remaining)
                TradeContact(TradeSound.Fuel,new Vector2(m.X+.5f,m.Z+1),null);
            rig.Order=m;
            rig.Remaining=energy;
            for(int i=0;i<rig.Logs.Length;i++) rig.Logs[i].gameObject.SetActive(i<m.Logs);
        }

        void WindBatch(MachineRig rig,YardMachine m,bool reduced)
        {
            var stop=town.EngineeringStop(m);
            if(rig.Order==m && rig.Remaining==m.Ticks && rig.Batch==m.Batch &&
                rig.Stop==stop && rig.Steady==reduced) return;
            rig.Steady=reduced;
            rig.Stop=stop;
            ShowMachineStop(rig,stop);

            // Set up the requested spindle while waiting. Only paid work advances it.
            bool wire=m.Batch==HandBatch.Wire;
            rig.Drive.gameObject.SetActive(!wire);
            rig.Reel.gameObject.SetActive(m.Batch!=HandBatch.Gear);
            if(!reduced)
            {
                int progress=m.Ticks==0 ? 0 : Town.EngineeringTicks-m.Ticks;
                rig.Drive.localRotation=Quaternion.Euler(-90,0,0)*Quaternion.Euler(0,wire ? 0 : progress*4.25f,0);
                rig.Reel.localRotation=Quaternion.Euler(0,wire ? -progress*6.8f : 0,0);
            }

            // A paid batch cannot be cancelled. Completion clears its batch and ticks together.
            if(rig.Order==m && m.Ticks<rig.Remaining)
            {
                var point=new Vector2(m.X+.5f,m.Z+.5f);
                if(m.Batch==HandBatch.None) TradeContact(TradeSound.Release,point,null);
                else if(rig.Batch==m.Batch && (m.Ticks-1)/10!=(rig.Remaining-1)/10)
                    TradeContact(wire ? TradeSound.Ratchet : TradeSound.Plane,point,null);
            }
            rig.Order=m;
            rig.Remaining=m.Ticks;
            rig.Batch=m.Batch;
        }

        void RunMachines(float dt,bool reduced)
        {
            if(machinery.Count==0 && !town.District) return;
            if(vapour) vapour.SetFloat("_Clock",clock);
            if(soot) soot.SetFloat("_Clock",clock);
            town.ReadPowerState();
            if(town.District) RunDistrict(dt);
            foreach(var (site,pulley) in steamAdapters)
                if(dt>0 && town.AdapterPowered(site)) pulley.Rotate(0,-224*dt,0);
            for(int i=0;i<machinery.Count;i++)
            {
                var rig=machinery[i];
                var m=connectedMachines[i];
                bool powered=town.MachinePowered(m);
                if(rig.Logs!=null) FuelRack(rig,m);
                if(m.Kind is Machine.Engine or Machine.Dynamo or Machine.Battery)
                {
                    var stop=town.PowerStop(m);
                    if(rig.Stop!=stop) ShowMachineStop(rig,stop);
                    rig.Stop=stop;
                }
                if(m.Kind is Machine.Boiler or Machine.Engine or Machine.Dynamo)
                {
                    RunSteam(rig,m,powered,dt,reduced);
                    continue;
                }
                if(m.Kind==Machine.Battery)
                {
                    float fill=(float)m.Charge*m.Cells/m.Capacity;
                    for(int j=0;j<m.Cells;j++)
                    {
                        var gauge=rig.Gauges[j];
                        float amount=Mathf.Clamp01(fill-j);
                        gauge.gameObject.SetActive(amount>0);
                        if(amount>0) gauge.localScale=new Vector3(1,amount,1);
                    }
                    rig.Reserve.gameObject.SetActive(m.Protected);
                    continue;
                }
                if(m.Kind==Machine.Generator)
                {
                    rig.Level.gameObject.SetActive(powered || m.Fuel>0);
                    rig.Level.localScale=new Vector3(1,powered ? 1 : (float)m.Fuel/Town.LogEnergy,1);
                }
                if(m.Kind==Machine.Workshop) WindBatch(rig,m,reduced);
                else if(dt>0 && powered) rig.Drive.Rotate(0,0,-260*dt);
            }
        }
    }
}
