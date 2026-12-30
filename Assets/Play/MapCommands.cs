using UnityEngine;
using UnityEngine.UIElements;
using Control = UnityEngine.UIElements.Button;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        enum MapCommand
        {
            None, TraceWork, Daily, Role, Guide, Mayor, Appoint, WorkDetails, NextResident, Pause, Speed, Settings, Overview, Goods, Build, Sculpt, Road, RotatePlan, People, More,
            Orders, DoneOrders, Motor, QuarryMode, Bench, InspectPart, HandOrder, CancelHand, HaulFirst, StockTarget, Priority, BuildPriority, Suspend, Remove, Builders, Crew, Fields, Wheat, Barley, Carrot, Potato, Turnip, Bushes, Planting, Land, DoneFields, Sow, FarmCrew, FarmStaff, WorkshopStaff,
            Knowledge, Batch, QueueIron, LoadOre, TakeIron, FoundHall, Atlas, Workplace, Inside, Enter, Walk, DeliverLog, TakeLog, TakePlank, Close,
            LessHauling, MoreHauling, HaulStaff, PrevCarrier, NextCarrier, AutoCarrier, DoneCarrier,
            PrevWorker, NextWorker, Assign, AutoWorkshop, DoneWorkshop, Smoking,
            Farmer, Harvester, AutoFarm, DoneFarm, BuilderSlot, BuilderLimit, AutoBuilder, DoneBuilder,
            PrevFurniture, NextFurniture, Furnish, ReuseSet, MillRuns, HallFirst, VisitShop, Invite, ReviewGuest, PlantTrees, Cutting, Bell
        }

        Worker SelectedWorker => follow>=0 && follow<town.Workers.Count ? town.Workers[follow] : null;
        Site SelectedSite => site>=0 && site<town.Sites.Count ? town.Sites[site] : null;
        (MapCommand action, Town owner, Site target, Tool tool, bool personal, bool orders, Worker worker, int arg) requested;

        void QueueMap(MapCommand action,int arg=0)
        {
            if(proof || pinching || !MapControls || !playing || requested.action!=MapCommand.None) return;
            requested=(action,town,SelectedSite,tool,Personal,orders,SelectedWorker,arg);
        }

        void ConsumeMapCommand()
        {
            var next=requested;
            requested=default;
            if(next.action==MapCommand.None || next.owner!=town || !MapControls || !playing ||
                pinching || Input.touchCount>1 || next.target!=SelectedSite || next.tool!=tool ||
                next.personal!=Personal || next.orders!=orders || next.worker!=SelectedWorker) return;
            ExecuteMap(next.action,next.arg);
        }

        void ExecuteMap(MapCommand action,int arg)
        {
            var s=SelectedSite;
            switch(action)
            {
                case MapCommand.TraceWork:
                    if(!Personal && ReportsWork(s)) OpenWorkplaceReport(s);
                    break;
                case MapCommand.Daily: Open(Panel.Daily); break;
                case MapCommand.Role:
                    if(Personal) RequestVillage();
                    else { follow=town.Controlled>=0 ? town.Controlled : town.Player; PlayAs(); }
                    break;
                case MapCommand.Guide: PlayAs(); break;
                case MapCommand.Mayor: Open(Panel.Mayor); break;
                case MapCommand.Appoint:
                    Notice(town.Appoint(follow) ? SelectedWorker.Name+" is now mayor." :
                        "Choose another resident.");
                    break;
                case MapCommand.WorkDetails: workerDetails=!workerDetails; break;
                case MapCommand.NextResident: SelectWorker((follow+1)%town.Workers.Count); break;
                case MapCommand.Pause: paused=!paused; break;
                case MapCommand.Speed: speed=speed==1 ? 3 : speed==3 ? 6 : 1; break;
                case MapCommand.Settings: Settings(); break;
                case MapCommand.Overview: Open(Panel.Ledger); break;
                case MapCommand.Goods: Open(Panel.Goods); break;
                case MapCommand.Build:
                    if(MeadowControls && town.FoundedVillage) { Deselect(); Open(Panel.Construct); }
                    else RequestVillage(()=>Open(Panel.Construct));
                    break;
                case MapCommand.Sculpt:
                    if(town.Hillside && !Personal) { Map(); Deselect(); tool=Tool.Landscape; }
                    break;
                case MapCommand.Road: RequestVillage(RoadMode); break;
                case MapCommand.RotatePlan: RotatePlan(); break;
                case MapCommand.People: Open(Panel.People); break;
                case MapCommand.More: orders=true; break;
                case MapCommand.QuarryMode: town.SetCopper(s,arg==1); break;
                case MapCommand.InspectPart: benchPart=arg; break;
                case MapCommand.Bench:
                    benchPart=-1;
                    editingOrders=site==0 && town.HallReady;
                    if(editingOrders) toast="";
                    break;
                case MapCommand.HandOrder: town.OrderBench((HandBatch)arg); break;
                case MapCommand.CancelHand: town.CancelBench(); break;
                case MapCommand.Orders: editingOrders=s.HasOrders; break;
                case MapCommand.DoneOrders: editingOrders=false; break;
                case MapCommand.HaulFirst:
                    if(s.SharedRoute) town.HaulPriority=town.HaulPriority==site ? 0 : site;
                    break;
                case MapCommand.StockTarget:
                    if(s.HasOrders && arg>=0 && arg<=s.MaxTarget) s.StockTarget=arg;
                    break;
                case MapCommand.Priority:
                    if(town.Priority==site) town.Priority=0;
                    else town.Prioritize(site);
                    break;
                case MapCommand.BuildPriority: s.BuildPriority=s.BuildPriority==2 ? -2 : s.BuildPriority+1; break;
                case MapCommand.Suspend: town.Suspend(site); break;
                case MapCommand.Motor:
                    motorPage=s!=null && Town.SupportsAdapter(s.Kind) && s.Complete && !Personal;
                    steamPage=motorPage && (s.Kind is not (Kind.Sawmill or Kind.Blacksmith) || s.Adapter);
                    if(steamPage) FrameWork(s.X,s.Z);
                    break;
                case MapCommand.Remove: Open(Panel.Remove); break;
                case MapCommand.Builders: OpenBuilders(); break;
                case MapCommand.Crew:
                    int count=s.CrewLimit%3+1;
                    town.SetCrew(site,count);
                    Notice($"Up to {count} builders · {town.FreeHammers} hammers free");
                    break;
                case MapCommand.Fields:
                    editingField=true;
                    if(s.Extended) FrameField(s);
                    break;
                case MapCommand.Bushes:
                case MapCommand.Wheat: BeginPaint(s,Crop.Wheat); break;
                case MapCommand.Barley: BeginPaint(s,Crop.Barley); break;
                case MapCommand.Carrot: BeginPaint(s,Crop.Carrot); break;
                case MapCommand.Turnip: if(town.FarmTurnips) BeginPaint(s,Crop.Turnip); break;
                case MapCommand.Potato: BeginPaint(s,Crop.Potato); break;
                case MapCommand.Planting:
                    town.SetPlanting(site,(Planting)(((int)s.Policy+1)%3));
                    Notice(s.Policy==Planting.Once ? "One harvest per plot" :
                        s.Policy==Planting.Finish ? "Tend and harvest without sowing" : "Replant after harvest");
                    break;
                case MapCommand.Land:
                    if(!town.ClearField(site)) Notice("Choose Finish crops and let the field empty");
                    else FrameWork(s.X,s.Z);
                    break;
                case MapCommand.DoneFields: editingField=false; break;
                case MapCommand.Sow: s.SowFirst=!s.SowFirst; break;
                case MapCommand.FarmCrew:
                    if(town.SetFarmCrew(site,s.FieldCrew%Town.MaxFarmCrew+1))
                        Notice($"Crew limit {s.FieldCrew} · Current jobs finish");
                    break;
                case MapCommand.FarmStaff: staffingFarm=true; break;
                case MapCommand.WorkshopStaff: staffingWorkshop=true; break;
                case MapCommand.Knowledge:
                    OpenKnowledge();
                    inspected=s.Kind switch {
                        Kind.Sawmill=>Study.Sawing, Kind.Windmill=>Study.Milling, Kind.Bakery=>Study.BatchBaking,
                        Kind.Fishery=>Study.Smoking, _=>Study.Practice
                    };
                    break;
                case MapCommand.LoadOre: if(Personal) town.LoadForge(s); break;
                case MapCommand.TakeIron: if(Personal) town.TakeForgeIron(s); break;
                case MapCommand.QueueIron:
                    if(s!=null && town.QueueSize(s)==arg) town.QueueForge(site);
                    break;
                case MapCommand.Batch:
                    if(s.BatchOrdered || s.ForgeQueue>0) town.CancelBatch(site);
                    else town.OrderBatch(site);
                    break;
                case MapCommand.Bell:
                    if(site==0 && town.RingBell())
                    {
                        PlayOpeningBell();
                        Notice(Save() ? "Opening bell · Extra 5% saved until dawn" : "Bell rung · Could not save");
                    }
                    break;
                case MapCommand.FoundHall: town.FoundHall(); break;
                case MapCommand.Atlas: OpenAtlas(); break;
                case MapCommand.Workplace: workplacePage=true; break;
                case MapCommand.Inside:
                    if(!Personal && s!=null && s.Enterable) OpenRoom(new RoomVisit(s),true);
                    break;
                case MapCommand.Enter: if(town.AtDoor(s)) EnterRoom(s); break;
                case MapCommand.Walk:
                    var gate=town.VisitorGate(s);
                    Notice(town.MoveTo(gate.X,gate.Z));
                    break;
                case MapCommand.DeliverLog: town.DeliverLog(s); break;
                case MapCommand.TakePlank: town.TakePlank(s); break;
                case MapCommand.TakeLog: town.TakeLog(s); break;
                case MapCommand.Close: Deselect(); break;
                case MapCommand.Smoking: OpenSmoking(); break;
                case MapCommand.MillRuns: s.SupplyHall=false; break;
                case MapCommand.HallFirst: s.SupplyHall=true; break;
                case MapCommand.VisitShop: SelectSite(arg,true); break;
                case MapCommand.ReviewGuest:
                    if(site==0 && town.SquareOpen && (!Personal || town.VisitorWaiting && town.AtSquare))
                        Open(Panel.Square);
                    break;
                case MapCommand.Invite: town.Invite(site); break;
                case MapCommand.Furnish:
                case MapCommand.ReuseSet:
                    if((action==MapCommand.ReuseSet)==(town.SpareFurniture>0) && town.OrderFurniture(site,arg))
                        Notice("Table ordered · Seats arrive on delivery");
                    else Notice("Check the furniture order again");
                    break;
                case MapCommand.PrevFurniture: furnitureTarget=(furnitureTarget+arg-1)%arg; break;
                case MapCommand.NextFurniture: furnitureTarget=(furnitureTarget+1)%arg; break;
                case MapCommand.PlantTrees: BeginWood(WoodOrder.Birch); break;
                case MapCommand.Cutting: BeginWood(WoodOrder.Cut); break;
                default: ExecuteStaffing(action,arg); break;
            }
        }

        sealed class SiteAction : Control
        {
            public readonly MapCommand Command;
            public readonly int Argument;
            public readonly Worker Person;
            public readonly Site Target;
            public readonly Rect Bounds;
            public SiteAction(ValleyGame game,MapCommand command,Rect rect,int arg)
            {
                Argument=arg;
                Command=command;
                Person=game.SelectedWorker;
                Target=game.SelectedSite;
                Bounds=rect;
                name=command.ToString();
                style.position=Position.Absolute;
                style.unityFont=game.lettering;
                PositionAt(this,rect);
                AddToClassList("site-action");
                if(command==MapCommand.Inside)
                {
                    AddToClassList("door-target");
                    tooltip=BuildingModel.HasInterior(Target.Kind) ? "Inside" : "Manage";
                }
                FocusCue(this);
                clicked+=()=>
                {
                    if(panel!=null && game.playing && Target==game.SelectedSite && Person==game.SelectedWorker) game.QueueMap(Command,Argument);
                };
            }
        }

        enum InspectorMark { Orders, Pause, Resume, Drive, Staff, Book, Hammer, Grain, Logs, Fields, Axe, Priority, Wheat, Barley, Carrot, Potato, Turnip, None }
        Texture2D inspectorMarks,managementMarks;
        Texture2D ManagementMarks => managementMarks ? managementMarks : managementMarks=Resources.Load<Texture2D>("ManagementMarks");
        enum ManagementArt { Battery=4, Motor, Bed, Chest, Construction }

        void ManagementIcon(ManagementArt art,float x,float y,float side)
        {
            float pitch=ManagementMarks.width/3f;
            int tile=(int)art;
            Sprite(new Rect(x,y,side,side),ManagementMarks,new Rect(tile%3*pitch,tile/3*pitch,pitch,pitch));
        }

        InspectorMark WorkplaceMark(MapCommand command)
        {
            if(editingField) return command switch {
                MapCommand.Wheat=>InspectorMark.Wheat, MapCommand.Barley=>InspectorMark.Barley,
                MapCommand.Turnip=>InspectorMark.Turnip,
                MapCommand.Carrot=>InspectorMark.Carrot, MapCommand.Potato=>InspectorMark.Potato,
                _=>InspectorMark.None
            };
            if(!WorkplaceOpen) return InspectorMark.None;
            return command switch {
                MapCommand.TraceWork=>BreadStage(SelectedSite.Kind) ? InspectorMark.Grain : InspectorMark.Logs,
                MapCommand.Orders=>InspectorMark.Orders,
                MapCommand.Suspend=>SelectedSite.Suspended ? InspectorMark.Resume : InspectorMark.Pause,
                MapCommand.Motor=>InspectorMark.Drive,
                MapCommand.FarmStaff or MapCommand.WorkshopStaff=>InspectorMark.Staff,
                MapCommand.Knowledge=>InspectorMark.Book,
                MapCommand.Remove=>InspectorMark.Hammer,
                MapCommand.Fields=>InspectorMark.Fields,
                MapCommand.Cutting=>InspectorMark.Axe,
                MapCommand.Priority=>InspectorMark.Priority,
                _=>InspectorMark.None
            };
        }

        void DecorateAction(SiteAction key,InspectorMark mark,bool stacked,string title,int size)
        {
            bool painted=mark!=InspectorMark.None;
            if(!painted)
            {
                key.style.unityFont=WorkplaceOpen ? titleFont : lettering;
                key.style.fontSize=size;
                key.text=title;
                return;
            }
            if(!inspectorMarks) inspectorMarks=Resources.Load<Texture2D>("InspectorMarks");
            bool compact=key.Bounds.width<120;
            float side=stacked ? 39 : compact ? 20 : 32;
            if(key.childCount==0)
            {
                var icon=new Image { image=inspectorMarks, pickingMode=PickingMode.Ignore };
                icon.style.position=Position.Absolute;
                key.Add(icon);
                key.style.unityFont=titleFont;
                if(stacked) key.style.paddingTop=34;
                else key.style.paddingLeft=side+6;
            }
            // Fit the painted symbol and caption together, measuring only when the label changes.
            if(key.text!=title)
            {
                float unit=Measure(title,20,500).x/20;
                float room=key.Bounds.width-(stacked ? 8 : side+(compact ? 12 : 18));
                int preferred=stacked ? 17 : compact ? 14 : key.Command==MapCommand.TraceWork ? 17 : 20;
                int fontSize=Mathf.Clamp(Mathf.FloorToInt(room/Mathf.Max(1,unit)),13,preferred);
                float left=stacked ? (key.Bounds.width-side)/2 :
                    Mathf.Max(3,(key.Bounds.width-side-6-unit*fontSize)/2);
                PositionAt(key[0],new Rect(left,stacked ? 3 : (key.Bounds.height-side)/2-1,side,side));
                key.style.fontSize=fontSize;
                key.text=title;
            }
            var crop=(Image)key[0];
            if(mark is InspectorMark.Logs or InspectorMark.Grain or InspectorMark.Axe or InspectorMark.Book)
            {
                var art=mark switch {
                    InspectorMark.Logs=>MarkArt.Logs, InspectorMark.Grain=>MarkArt.Wheat,
                    InspectorMark.Axe=>MarkArt.Axe, _=>MarkArt.Journal
                };
                crop.image=fjordActions;
                SetRegion(crop,SpriteUV(fjordActions,FjordRegion(art)));
                return;
            }
            if(mark==InspectorMark.Turnip)
            {
                rootDrawers??=Illustration("RootDrawers",t=>rootDrawers=t);
                crop.image=rootDrawers;
                if(rootDrawers) SetRegion(crop,SpriteUV(rootDrawers,ProduceRegion(0)));
                return;
            }
            int i=(int)mark;
            if(i>=(int)InspectorMark.Wheat)
            {
                i-=(int)InspectorMark.Wheat;
                crop.image=ManagementMarks;
                SetRegion(crop,new Rect(i%3/3f,(2-i/3)/3f,1f/3,1f/3));
                return;
            }
            crop.image=inspectorMarks;
            SetRegion(crop,new Rect(i%4*.25f,(2-i/4)/3f,.25f,1f/3));
        }

        VisualElement siteLayer;
        int siteIndex;

        void SiteButton(MapCommand command,float x,float y,float width,string title,
            bool active=false,bool enabled=true,int size=18,int arg=0,bool benchRow=false)
        {
            var mark=WorkplaceMark(command);
            bool stacked=mark is InspectorMark.Wheat or InspectorMark.Barley or InspectorMark.Carrot or InspectorMark.Potato or InspectorMark.Turnip or
                InspectorMark.Drive or InspectorMark.Staff or InspectorMark.Book or
                InspectorMark.Hammer or InspectorMark.Fields or InspectorMark.Axe or InspectorMark.Priority;
            bool mainRow=WorkplaceOpen && command is MapCommand.Orders or MapCommand.Suspend or MapCommand.Batch or MapCommand.QueueIron;
            var r=new Rect(x,y,width,benchRow ? 82 : stacked ? 68 : mainRow ? 48 : 44);
            zones.Add(r);
            int i=siteIndex++;
            var key=i<siteLayer.childCount ? (SiteAction)siteLayer[i] : null;
            if(key==null || key.Command!=command || key.Argument!=arg || key.Target!=SelectedSite || key.Person!=SelectedWorker || key.Bounds!=r)
            {
                if(key!=null) siteLayer.RemoveAt(i);
                key=new SiteAction(this,command,r,arg);
                siteLayer.Insert(i,key);
            }
            DecorateAction(key,mark,stacked,title,size);
            key.EnableInClassList("primary",active);
            key.EnableInClassList("warning",command==MapCommand.Remove);
            key.EnableInClassList("bench-row",benchRow);
            key.EnableInClassList("secondary",!benchRow && !active && command is not (MapCommand.Remove or MapCommand.Inside));
            if(key.enabledSelf!=enabled) key.SetEnabled(enabled);
        }
    }
}
