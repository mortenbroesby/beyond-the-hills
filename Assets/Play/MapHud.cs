using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.Mathf;
using Control = UnityEngine.UIElements.Button;
using TextLabel = UnityEngine.UIElements.Label;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        VisualTreeAsset hudTemplate;
        VisualElement hudLayer;
        MapHud mapHud;
        bool showVillage;

        Rect RoleBounds => new Rect(W-214,14,44,44);

        Rect MapControlBar => narrow ? new Rect(8,8,W-16,58) : new Rect(W-248,8,240,58);

        void BindHud()
        {
            if(panel!=Panel.Map || !playing || town.SoloJourney || MeadowControls)
            {
                hudLayer.style.display=DisplayStyle.None;
                return;
            }
            hudLayer.style.display=DisplayStyle.Flex;
            if(mapHud==null || !mapHud.Fits(this))
            {
                hudLayer.Clear();
                mapHud=new MapHud(this);
            }
            mapHud.Bind(this,showVillage);
        }

        sealed class VillageIcon : VisualElement
        {
            MapCommand command;
            public VillageIcon() => generateVisualContent+=context=>DrawTool(context.painter2D,command);

            public void Show(MapCommand next)
            {
                if(command==next) return;
                command=next;
                MarkDirtyRepaint();
            }

            // Draw at logical size so the brass edges stay sharp at phone scale.
            static void DrawTool(Painter2D pen,MapCommand action)
            {
                Color brass=new Color32(218,160,79,255), oak=new Color32(151,80,43,255),
                    sea=new Color32(99,171,174,255), red=new Color32(199,81,56,255);
                void Shape(Color fill,params Vector2[] points)
                {
                    pen.fillColor=fill;
                    pen.BeginPath();
                    pen.MoveTo(points[0]);
                    for(int i=1;i<points.Length;i++) pen.LineTo(points[i]);
                    pen.ClosePath();
                    pen.Fill();
                }
                void Disk(Color fill,float x,float y,float radius)
                {
                    pen.fillColor=fill;
                    pen.BeginPath();
                    pen.Arc(new Vector2(x,y),radius,0,360);
                    pen.Fill();
                }
                switch(action)
                {
                    case MapCommand.Build:
                        // Toothed blade and a pierced wooden grip.
                        Shape(Cream,new(5,6),new(9,5),new(29,22),new(23,28),new(20,25),
                            new(20,22),new(17,22),new(17,19),new(14,19),new(14,16),
                            new(11,16),new(11,13),new(8,13));
                        Shape(brass,new(21,29),new(30,20),new(35,25),new(35,29),new(30,34),new(26,34));
                        Shape(Pine,new(25,29),new(30,24),new(32,26),new(27,31));
                        Shape(oak,new(4,30),new(25,9),new(30,14),new(9,35),new(5,35));
                        Shape(Gold,new(4,30),new(25,9),new(27,11),new(6,33));
                        Shape(brass,new(17,7),new(23,3),new(28,5),new(36,13),new(30,19));
                        Shape(Cream,new(17,7),new(23,3),new(28,5),new(36,13),new(33,16),new(25,8));
                        break;
                    case MapCommand.People:
                        // Two wool cloaks, a golden braid and a copper beard.
                        Shape(sea,new(16,30),new(18,21),new(25,17),new(34,21),new(37,30));
                        Disk(oak,26,12,8);
                        Disk(Gold,26,13,6);
                        Shape(oak,new(19,12),new(24,16),new(27,15),new(32,12),new(31,19),new(26,23),new(21,19));
                        Shape(brass,new(18,11),new(20,6),new(25,3),new(31,5),new(34,11),new(28,8));
                        Disk(Pine,24,12,1);
                        Disk(Pine,29,12,1);
                        Disk(Cream,26,26,1.8f);
                        Disk(Pine,13,17,10);
                        Shape(red,new(1,34),new(4,26),new(13,21),new(22,26),new(25,34));
                        Disk(brass,13,17,8);
                        Disk(Cream,13,18,6);
                        Shape(Gold,new(5,18),new(6,12),new(13,8),new(18,11),new(22,18),new(14,13));
                        Shape(brass,new(5,16),new(9,17),new(8,28),new(5,31));
                        Disk(Pine,11,18,1);
                        Disk(Pine,16,18,1);
                        Shape(Gold,new(9,24),new(13,26),new(17,24),new(13,31));
                        break;
                    case MapCommand.Overview:
                        Shape(brass,new(1,8),new(18,10),new(20,10),new(37,8),new(37,32),new(24,32),
                            new(19,35),new(14,32),new(1,32));
                        Shape(Cream,new(3,5),new(12,5),new(18,8),new(18,31),new(12,28),new(3,28));
                        Shape(Gold,new(20,8),new(26,5),new(35,5),new(35,28),new(26,28),new(20,31));
                        for(int y=12;y<=22;y+=5)
                            Shape(Moss,new(6,y),new(15,y+1),new(15,y+3),new(6,y+2));
                        for(int x=22;x<=30;x+=4)
                            Shape(Pine,new(x,42-x),new(x+3,42-x),new(x+3,25),new(x,25));
                        Shape(red,new(26,5),new(30,5),new(30,12),new(28,10),new(26,12));
                        break;
                    case MapCommand.More:
                        for(int x=6;x<=32;x+=13)
                        {
                            Disk(brass,x,20,4);
                            Disk(Gold,x,19,3.7f);
                            Disk(Cream,x-1,18,1.5f);
                        }
                        break;
                }
            }
        }

        // Layout is fixed for the lifetime of a role and logical viewport.
        sealed class MapHud
        {
            readonly float width,height;
            readonly int resident;
            readonly VisualElement toolbar,pauseBars;
            readonly Control role,pause,speedKey;
            readonly TextLabel day,time,phase;
            readonly Image dial;
            readonly Rect dayArea,controlArea,toolArea;
            int lastMark=-1,lastDay=-1;
            string focusName;
            bool? paused,visible;
            int rate;

            public bool Fits(ValleyGame g) => width==g.W && height==g.H &&
                resident==(g.Personal ? g.town.Controlled : -1);

            static T Add<T>(VisualElement parent,Rect r) where T:VisualElement,new()
            {
                var item=new T { pickingMode=PickingMode.Ignore };
                item.style.position=Position.Absolute;
                PositionAt(item,r);
                parent.Add(item);
                return item;
            }

            static void Crop(VisualElement parent,Rect r,Texture source,Rect region)
            {
                var image=Add<Image>(parent,r);
                image.scaleMode=ScaleMode.StretchToFill;
                image.image=source;
                image.sourceRect=region;
            }

            static void Bar(VisualElement parent,Rect r)
            {
                var border=Add<OutlinedSurface>(parent,r);
                border.AddToClassList("hud-border");
                border.SendToBack();
            }

            public MapHud(ValleyGame g)
            {
                width=g.W; height=g.H;
                resident=g.Personal ? g.town.Controlled : -1;
                var root=g.hudLayer;
                g.hudTemplate.CloneTree(root);
                root.AddToClassList("map-hud");
                root.style.unityFont=g.lettering;
                VisualElement Section(string name)
                {
                    var section=root.Q(name);
                    section.StretchToParentSize();
                    return section;
                }
                var header=Section("Header");
                toolbar=Section("Toolbar");
                Control Key(string name,Rect r,MapCommand command)
                {
                    var key=root.Q<Control>(name);
                    PositionAt(key,r);
                    key.clicked+=()=>
                    {
                        if(g.mapHud!=this || key.panel==null || !g.playing || !Fits(g)) return;
                        if(key.parent!=header && !g.showVillage) return;
                        g.QueueMap(command);
                    };
                    return key;
                }
                TextLabel Text(VisualElement parent,Rect r,string text,int size,bool gold=false)
                {
                    var label=Add<TextLabel>(parent,r);
                    label.style.fontSize=size;
                    if(gold) label.style.color=Gold;
                    label.text=text;
                    return label;
                }

                bool compact=g.narrow && resident>=0;
                bool returnToRuna=g.town.OpenMeadow && resident<0;
                float end=width-8, switchX=returnToRuna ? g.RoleBounds.x : end-(compact ? 207 : 232);
                dayArea=g.narrow ? g.MapControlBar : new Rect(8,8,198,58);
                controlArea=g.MapControlBar;
                Bar(header,dayArea);
                if(!g.narrow) Bar(header,controlArea);
                float right=g.narrow ? switchX-2 : 194;
                dial=Add<Image>(header,compact ? new Rect(10,14,46,46) : new Rect(10,9,56,56));
                float left=compact ? 56 : 66;
                if(resident>=0)
                {
                    var worker=g.town.Workers[resident];
                    var portrait=g.narrow ? new Rect(switchX-43,18,38,38) : new Rect(150,14,44,44);
                    g.BindFace(Add<Medallion>(header,portrait),portrait.width,worker.Name,worker.Face);
                    right=portrait.x-2;
                }
                day=Text(header,new Rect(left,9,right-left,17),"",14);
                time=Text(header,new Rect(left,24,right-left,24),"",20,true);
                time.style.unityFont=g.titleFont;
                phase=Text(header,new Rect(left,47,right-left,17),"",14);
                Key("Daily",new Rect(12,13,(g.narrow ? switchX-2 : 194)-13,46),MapCommand.Daily);
                role=Key("Role",returnToRuna ? g.RoleBounds : new Rect(switchX,15,end-140-switchX,44),MapCommand.Role);
                if(returnToRuna)
                {
                    role.tooltip="Play as Runa";
                    role.text="";
                    var runa=g.town.Workers[g.town.Player];
                    g.BindFace(Add<Medallion>(role,new Rect(1,1,40,40)),40,runa.Name,runa.Face);
                }
                if(compact) role.style.fontSize=14;
                pause=Key("Pause",new Rect(end-139,15,44,44),MapCommand.Pause);
                pause.style.color=Gold;
                pauseBars=Add<VisualElement>(pause,new Rect(15,11,14,22));
                for(int i=0;i<2;i++) Add<VisualElement>(pauseBars,new Rect(i*9,0,5,22)).style.backgroundColor=Cream;
                speedKey=Key("Speed",new Rect(end-95,15,44,44),MapCommand.Speed);
                Key("Settings",new Rect(end-51,15,44,44),MapCommand.Settings);
                void Icon(VisualElement parent,Rect r,int tile)
                {
                    float pitch=g.tools.width/4f;
                    Crop(parent,r,g.tools,new Rect(tile%4*pitch+2,tile/4*pitch+2,pitch-4,pitch-4));
                }
                Icon(header,new Rect(end-45,20,33,33),14);
                float span=Min(500,width-16),x=(width-span)/2;
                toolArea=new Rect(x,height-86,span,80);
                if(resident>=0) return;
                Bar(toolbar,toolArea);
                void Tile(int index,string name,MapCommand command)
                {
                    float slot=(span-18)/4;
                    var key=Key(name,new Rect(x+10+slot*index,height-78,slot-2,64),command);
                    Add<VillageIcon>(key,new Rect(slot/2-21,2,38,38)).Show(command);
                    Text(key,new Rect(-1,39,slot-2,21),name,slot<85 ? 14 : 15);
                }
                Tile(0,"Build",MapCommand.Build);
                Tile(1,"People",MapCommand.People);
                Tile(2,"Overview",MapCommand.Overview);
                Tile(3,"More",MapCommand.More);
            }

            public void Bind(ValleyGame g,bool village)
            {
                var t=g.town;
                g.zones.Add(dayArea);
                if(!g.narrow) g.zones.Add(controlArea);
                if(lastDay!=t.Day || lastMark!=t.ClockMark)
                {
                    if(lastDay!=t.Day) day.text=$"{t.CurrentSeason} {t.SeasonDay}";
                    lastDay=t.Day;
                    lastMark=t.ClockMark;
                    phase.text=t.MoonUp ? "Night" : t.Phase;
                    time.text=$"{t.Hour:00}:{t.Minute:00}";
                    dial.image=g.world.SkyClock();
                    dial.MarkDirtyRepaint();
                }
                string focus=resident>=0 ? "Village" : t.Workers[t.Controlled>=0 ? t.Controlled : t.Player].Name;
                if(!t.OpenMeadow && focusName!=focus) { focusName=focus; role.text=focus+"  ›"; }
                if(paused!=g.paused)
                {
                    paused=g.paused;
                    pause.text=g.paused ? "Play" : "";
                    pauseBars.style.display=g.paused ? DisplayStyle.None : DisplayStyle.Flex;
                }
                if(rate!=g.speed)
                {
                    rate=g.speed;
                    speedKey.text=rate==1 ? "1x" : rate==3 ? "3x" : "6x";
                }
                if(visible!=village)
                {
                    visible=village;
                    toolbar.style.display=village ? DisplayStyle.Flex : DisplayStyle.None;
                }
                if(village) g.zones.Add(toolArea);
            }
        }
    }
}
