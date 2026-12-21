using UnityEngine;
using UnityEngine.UIElements;
using Control = UnityEngine.UIElements.Button;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        enum MapCommand
        {
            None, Daily, Role, Pause, Speed, Settings, Goods, Bread, Build, Road, People, More,
            Priority, BuildPriority, Suspend, Remove, Builders, Crew, Sow, FarmStaff, WorkshopStaff,
            Biscuits, Knowledge, Batch, FoundHall, Atlas, Enter, Walk, DeliverLog, TakeLog, Close
        }

        Site SelectedSite => site>=0 && site<town.Sites.Count ? town.Sites[site] : null;
        (MapCommand action, Town owner, Site target, Tool tool, bool personal, bool orders, int follow) requested;

        void QueueMap(MapCommand action)
        {
            if(proof || pinching || panel!=Panel.Map || !playing || requested.action!=MapCommand.None) return;
            requested=(action,town,SelectedSite,tool,Personal,orders,follow);
        }

        void ConsumeMapCommand()
        {
            var next=requested;
            requested=default;
            if(next.action==MapCommand.None || next.owner!=town || panel!=Panel.Map || !playing ||
                pinching || Input.touchCount>1 || next.target!=SelectedSite || next.tool!=tool ||
                next.personal!=Personal || next.orders!=orders || next.follow!=follow) return;
            ExecuteMap(next.action);
        }

        void ExecuteMap(MapCommand action)
        {
            var s=SelectedSite;
            switch(action)
            {
                case MapCommand.Daily: Open(Panel.Daily); break;
                case MapCommand.Role:
                    if(Personal) RequestVillage();
                    else { follow=town.Controlled>=0 ? town.Controlled : town.Player; PlayAs(); }
                    break;
                case MapCommand.Pause: paused=!paused; break;
                case MapCommand.Speed: speed=speed==1 ? 3 : speed==3 ? 6 : 1; break;
                case MapCommand.Settings: Settings(); break;
                case MapCommand.Goods: Open(Panel.Goods); break;
                case MapCommand.Bread: OpenBread(); break;
                case MapCommand.Build: RequestVillage(()=>Open(Panel.Construct)); break;
                case MapCommand.Road: RequestVillage(RoadMode); break;
                case MapCommand.People: Open(Panel.People); break;
                case MapCommand.More: orders=true; break;
                case MapCommand.Priority: town.Prioritize(site); break;
                case MapCommand.BuildPriority: s.BuildPriority=s.BuildPriority==2 ? -2 : s.BuildPriority+1; break;
                case MapCommand.Suspend: town.Suspend(site); break;
                case MapCommand.Remove: Open(Panel.Remove); break;
                case MapCommand.Builders: OpenBuilders(); break;
                case MapCommand.Crew:
                    int count=s.CrewLimit%3+1;
                    town.SetCrew(site,count);
                    Notice($"Up to {count} builders · {town.FreeHammers} hammers free");
                    break;
                case MapCommand.Sow: s.SowFirst=!s.SowFirst; break;
                case MapCommand.FarmStaff: staffingFarm=true; break;
                case MapCommand.WorkshopStaff: staffingWorkshop=true; break;
                case MapCommand.Biscuits: if(town.Recipe) town.BakeBiscuits=!town.BakeBiscuits; break;
                case MapCommand.Knowledge: OpenKnowledge(); break;
                case MapCommand.Batch:
                    if(s.BatchOrdered) town.CancelBatch(site);
                    else town.OrderBatch(site);
                    break;
                case MapCommand.FoundHall: town.FoundHall(); break;
                case MapCommand.Atlas: OpenAtlas(); break;
                case MapCommand.Enter: if(town.AtDoor(s)) EnterRoom(s); break;
                case MapCommand.Walk: Notice(town.MoveTo(s.X,s.Z+1)); break;
                case MapCommand.DeliverLog: town.DeliverLog(s); break;
                case MapCommand.TakeLog: town.TakeLog(s); break;
                case MapCommand.Close: Deselect(); break;
            }
        }

        sealed class SiteAction : Control
        {
            public readonly MapCommand Command;
            public readonly Site Target;
            public readonly Rect Bounds;
            public SiteAction(ValleyGame game,MapCommand command,Rect rect)
            {
                Command=command;
                Target=game.SelectedSite;
                Bounds=rect;
                name=command.ToString();
                style.position=Position.Absolute;
                style.unityFont=game.lettering;
                PositionAt(this,rect);
                AddToClassList("site-action");
                clicked+=()=>
                {
                    if(panel!=null && game.playing && Target==game.SelectedSite) game.QueueMap(Command);
                };
            }
        }

        VisualElement siteLayer;
        int siteIndex;

        void SiteButton(MapCommand command,float x,float y,float width,string title,
            bool active=false,bool enabled=true,int size=18)
        {
            var r=new Rect(x,y,width,44);
            zones.Add(r);
            int i=siteIndex++;
            var key=i<siteLayer.childCount ? (SiteAction)siteLayer[i] : null;
            if(key==null || key.Command!=command || key.Target!=SelectedSite || key.Bounds!=r)
            {
                if(key!=null) siteLayer.RemoveAt(i);
                key=new SiteAction(this,command,r);
                siteLayer.Insert(i,key);
            }
            key.text=title;
            key.style.fontSize=size;
            key.EnableInClassList("primary",active);
            key.EnableInClassList("warning",command==MapCommand.Remove);
            key.EnableInClassList("secondary",!active && command!=MapCommand.Remove);
            if(key.enabledSelf!=enabled) key.SetEnabled(enabled);
        }
    }
}
