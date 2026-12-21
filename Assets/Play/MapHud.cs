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

        void BindHud()
        {
            if(panel!=Panel.Map || !playing)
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
        // Live values are polled from their owners without a second stock ledger.
        sealed class MapHud
        {
            readonly float width,height;
            readonly int resident;
            readonly VisualElement stocks,toolbar,pauseBars;
            readonly Control role,pause,speedKey;
            readonly TextLabel day,time,phase;
            readonly Image dial;
            readonly TextLabel[] amounts=new TextLabel[4];
            readonly int[] last={-1,-1,-1,-1};
            readonly Rect dayArea,controlArea,stockArea,toolArea;
            int lastMark=-1,lastDay=-1,lastPeople=-1;
            string focusName;
            bool? paused,visible,showCounts;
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
                stocks=Section("Stocks");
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

                float end=width-8, switchX=end-232;
                dayArea=new Rect(8,8,g.narrow ? width-16 : 198,58);
                controlArea=new Rect(end-240,8,240,58);
                Bar(header,dayArea);
                if(!g.narrow) Bar(header,controlArea);
                float right=g.narrow ? switchX-2 : 194;
                dial=Add<Image>(header,new Rect(10,9,56,56));
                float left=66;
                if(resident>=0)
                {
                    var worker=g.town.Workers[resident];
                    var portrait=g.narrow ? new Rect(left,8,21,21) : new Rect(150,14,44,44);
                    if(worker.Face>=Worker.AstridFace && !worker.Adventurer) Add<Image>(header,portrait).image=g.world.ResidentPortrait(worker.Face);
                    else if(worker.Face==Worker.HeroFace) Add<Image>(header,portrait).image=g.world.HeroPortrait;
                    else Crop(header,portrait,g.folk[worker.Face/4],ValleyWorld.PortraitRegion(worker.Face));
                    if(!g.narrow) right=150;
                }
                float dayLeft=g.narrow && resident>=0 ? left+19 : left;
                day=Text(header,new Rect(dayLeft,9,right-dayLeft,17),"",g.narrow && resident>=0 ? 12 : 14);
                time=Text(header,new Rect(left,24,right-left,24),"",20,true);
                phase=Text(header,new Rect(left,47,right-left,17),"",14);
                Key("Daily",new Rect(12,13,(g.narrow ? switchX-2 : 194)-13,46),MapCommand.Daily);
                role=Key("Role",new Rect(switchX,15,92,44),MapCommand.Role);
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
                stockArea=width>=874 ? new Rect(212,8,Min(500,width-466),62) : new Rect(x,72,span,62);
                if(resident>=0) return;
                Bar(toolbar,toolArea);
                Bar(stocks,stockArea);
                void Tile(int index,int icon,string name,MapCommand command)
                {
                    float slot=(span-18)/5;
                    var key=Key(name,new Rect(x+10+slot*index,height-78,slot-2,64),command);
                    Icon(key,new Rect((slot-2)/2-20,2,38,38),icon);
                    Text(key,new Rect(-1,39,slot-2,21),name,15);
                }
                Tile(0,0,"Build",MapCommand.Build);
                Tile(1,1,"Road",MapCommand.Road);
                Tile(2,2,"People",MapCommand.People);
                Tile(3,12,"Goods",MapCommand.Goods);
                Tile(4,7,"More",MapCommand.More);
                void Stock(int index,Good good,string title,MapCommand command)
                {
                    float slot=(stockArea.width-20)/4;
                    var key=Key(title,new Rect(stockArea.x+10+slot*index,stockArea.y+8,slot,46),command);
                    if(index>0) Add<VisualElement>(key,new Rect(0,6,1,34)).style.backgroundColor=Brass;
                    var art=new Rect(4,7,32,32);
                    if(good==Good.None) Add<Image>(key,art).image=g.world.BuildPortrait(Kind.Cottage);
                    else Crop(key,art,g.harvest,ValleyWorld.HarvestCell((int)good-1));
                    Text(key,new Rect(34,2,slot-34,18),title,14);
                    amounts[index]=Text(key,new Rect(34,19,slot-34,24),"",18,true);
                    amounts[index].name=good+"Count";
                }
                Stock(0,Good.Plank,"Planks",MapCommand.Goods);
                Stock(1,Good.Stone,"Stone",MapCommand.Goods);
                Stock(2,Good.Bread,"Bread",MapCommand.Bread);
                Stock(3,Good.None,"Beds",MapCommand.Daily);
            }

            void Count(int i,int amount)
            {
                if(last[i]==amount) return;
                last[i]=amount;
                amounts[i].text=amount.ToString();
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
                if(visible!=village)
                {
                    visible=village;
                    toolbar.style.display=village ? DisplayStyle.Flex : DisplayStyle.None;
                }
                bool counts=village && (width>=874 || !g.ShowingNotice);
                if(showCounts!=counts)
                {
                    showCounts=counts;
                    stocks.style.display=counts ? DisplayStyle.Flex : DisplayStyle.None;
                }
                if(village) g.zones.Add(toolArea);
                if(!counts) return;
                g.zones.Add(stockArea);
                Count(0,t.Available(Good.Plank));
                Count(1,t.Available(Good.Stone));
                Count(2,t.Available(Good.Bread));
                int beds=t.Beds, people=t.Villagers;
                if(last[3]!=beds || lastPeople!=people)
                {
                    last[3]=beds;
                    lastPeople=people;
                    amounts[3].text=$"{beds}/{people}";
                }
            }
        }
    }
}
