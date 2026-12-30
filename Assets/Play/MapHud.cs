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

        Rect MapControlBar => narrow ? new Rect(8,8,W-16,58) : new Rect(W-248,8,240,58);

        void BindHud()
        {
            if(!MapControls || !playing || town.SoloJourney || MeadowControls)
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

        // Layout is fixed for the lifetime of a role and logical viewport.
        sealed class MapHud
        {
            readonly float width,height,barBottom;
            readonly Texture2D toolbarSheet;
            readonly int resident;
            readonly bool hillside;
            readonly VisualElement header,toolbar,pauseBars;
            readonly Control role,pause,speedKey;
            readonly TextLabel day,time,phase;
            readonly Image dial;
            readonly Rect dayArea,controlArea,toolArea;
            int lastMark=-1,lastDay=-1;
            string focusName;
            bool? paused,visible;
            int rate;

            public bool Fits(ValleyGame g) => toolbarSheet==g.tools && width==g.W && height==g.H && barBottom==g.FooterBacking(toolArea).yMax &&
                hillside==g.town.Hillside && resident==(g.Personal ? g.town.Controlled : -1);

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
                var border=Add<GameFrame>(parent,r);
                border.AddToClassList("compact");
                border.SendToBack();
            }

            public MapHud(ValleyGame g)
            {
                width=g.W; height=g.H;
                toolbarSheet=g.tools;
                hillside=g.town.Hillside;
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
                header=Section("Header");
                toolbar=root.Q("Toolbar");
                Control Key(string name,Rect? r,MapCommand command)
                {
                    var key=root.Q<Control>(name);
                    if(r.HasValue) PositionAt(key,r.Value);
                    if(r.HasValue) FocusCue(key);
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
                float end=width-8, switchX=end-(compact ? 207 : 232);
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
                role=Key("Role",new Rect(switchX,15,end-140-switchX,44),MapCommand.Role);
                if(compact) role.style.fontSize=14;
                pause=Key("Pause",new Rect(end-139,15,44,44),MapCommand.Pause);
                pause.style.color=Gold;
                pauseBars=Add<VisualElement>(pause,new Rect(15,11,14,22));
                for(int i=0;i<2;i++) Add<VisualElement>(pauseBars,new Rect(i*9,0,5,22)).style.backgroundColor=Cream;
                speedKey=Key("Speed",new Rect(end-95,15,44,44),MapCommand.Speed);
                Key("Settings",new Rect(end-51,15,44,44),MapCommand.Settings);
                Crop(header,new Rect(end-45,20,33,33),g.tools,g.EmblemRegion(14));
                float span=Min(500,width-16),x=(width-span)/2;
                toolArea=new Rect(x,height-86,span,80);
                barBottom=g.FooterBacking(toolArea).yMax;
                if(resident>=0) return;
                PositionAt(toolbar,toolArea);
                float top=g.town.OpenMeadow ? 0 : 17;
                Bar(toolbar,new Rect(0,top,span,barBottom-toolArea.y-top));
                if(hillside)
                {
                    var land=new Control {name="Land"};
                    land.AddToClassList("hud-key");
                    toolbar.Insert(toolbar.IndexOf(toolbar.Q<Control>("More")),land);
                }
                void Tile(string name,MapCommand command)
                {
                    var key=Key(name,null,command);
                    key.AddToClassList("village-action");
                    var plate=new GamePlate { pickingMode=PickingMode.Ignore };
                    plate.AddToClassList("quiet");
                    key.Add(plate);
                    key.Add(new Image {
                        image=g.tools, sourceRect=g.EmblemRegion(VillageTile(command)),
                        scaleMode=ScaleMode.ScaleToFit, pickingMode=PickingMode.Ignore
                    });
                    key.Add(new TextLabel(name) { pickingMode=PickingMode.Ignore });
                }
                Tile("Build",MapCommand.Build);
                Tile("People",MapCommand.People);
                Tile("Overview",MapCommand.Overview);
                if(hillside) Tile("Land",MapCommand.Sculpt);
                Tile("More",MapCommand.More);
            }

            public void Bind(ValleyGame g,bool village)
            {
                header.style.display=g.town.OpenMeadow ? DisplayStyle.None : DisplayStyle.Flex;
                if(visible!=village)
                {
                    visible=village;
                    toolbar.style.display=village ? DisplayStyle.Flex : DisplayStyle.None;
                }
                if(village) g.zones.Add(g.FooterBacking(toolArea));
                if(g.town.OpenMeadow) return;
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
                if(focusName!=focus) { focusName=focus; role.text=focus+"  ›"; }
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
            }
        }
    }
}
