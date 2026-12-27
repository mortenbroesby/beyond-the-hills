using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;
using Control = UnityEngine.UIElements.Button;
using TextLabel = UnityEngine.UIElements.Label;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        // Reconcile in paint order. Keep the hit layer separate so changes to a
        // highlight or an icon never interrupt a held button's pointer capture.
        VisualElement screen, artLayer, hitLayer, viewport, canvas;
        TextLabel measure;
        int visualIndex, actionIndex, outsideIndex;
        TextAnchor alignment=TextAnchor.MiddleCenter;
        ScreenAction pending;
        Vector2 pointer;
        bool ScreenActionFocused => screen?.panel?.focusController.focusedElement is Control;

        static VisualElement Layer(VisualElement parent)
        {
            var layer=new VisualElement { pickingMode=PickingMode.Ignore };
            parent.Add(layer);
            layer.StretchToParentSize();
            return layer;
        }

        void CreateScreen(VisualElement document)
        {
            // The original target keeps this press. Newly drawn choices only
            // receive a later press, and the speaker keeps its normal click.
            document.RegisterCallback<PointerDownEvent>(e=>
            {
                if(e.button!=0 || panel!=Panel.Title || daylight>=MenuSettled) return;
#if UNITY_WEBGL && !UNITY_EDITOR
                if(awaitingOpening) return;
#endif
                daylight=MenuSettled;
            },TrickleDown.TrickleDown);
            screen=Layer(document);
            hudTemplate=Resources.Load<VisualTreeAsset>("MapHud");
            hudLayer=Layer(screen);
            artLayer=Layer(screen);
            titleArt=Layer(screen);
            panelArt=Layer(screen);
            panelArt.AddToClassList("arrival");
            siteLayer=Layer(screen);
            hitLayer=Layer(screen);
            measure=new TextLabel { pickingMode=PickingMode.Ignore };
            measure.style.position=Position.Absolute;
            measure.style.visibility=Visibility.Hidden;
            measure.style.unityFont=lettering;
            measure.style.whiteSpace=WhiteSpace.Normal;
            document.Add(measure);
        }

        static void PositionAt(VisualElement element,Rect rect)
        {
            var style=element.style;
            style.left=rect.x;
            style.top=rect.y;
            style.width=rect.width;
            style.height=rect.height;
        }

        static void Trim(VisualElement parent,int count)
        {
            while(parent.childCount>count) parent.RemoveAt(parent.childCount-1);
        }

        T Visual<T>(Rect bounds) where T:VisualElement,new()
        {
            int index=visualIndex++;
            var item=index<canvas.childCount ? canvas[index] : null;
            if(item==null || item.GetType()!=typeof(T) || item==viewport)
            {
                if(item!=null) canvas.RemoveAt(index);
                item=new T { pickingMode=PickingMode.Ignore };
                item.style.position=Position.Absolute;
                if(item is TextLabel label)
                {
                    label.enableRichText=false;
                    label.style.unityFont=lettering;
                    label.style.whiteSpace=WhiteSpace.Normal;
                }
                canvas.Insert(index,item);
            }
            PositionAt(item,bounds);
            return (T)item;
        }

        sealed class OutlinedSurface : VisualElement { }

        sealed class GameFrame : VisualElement
        {
            public GameFrame() => AddToClassList("game-frame");
        }

        sealed class GamePlate : VisualElement
        {
            public GamePlate() => AddToClassList("game-plate");
        }

        void PanelBorder(Rect bounds) =>
            Visual<GameFrame>(bounds).EnableInClassList("compact",bounds.height<90);

        void ActionPlate(Rect bounds,bool hot,bool primary=false,bool quiet=false)
        {
            var plate=Visual<GamePlate>(bounds);
            plate.EnableInClassList("honey",primary);
            plate.EnableInClassList("quiet",quiet && !hot);
            plate.EnableInClassList("held",hot && Input.GetMouseButton(0));
        }

        void Outline(Rect r,Color fill,Color edge,float radius=12,float width=1)
        {
            var style=Visual<OutlinedSurface>(r).style;
            style.borderLeftWidth=style.borderTopWidth=style.borderRightWidth=style.borderBottomWidth=width;
            style.borderTopLeftRadius=style.borderTopRightRadius=radius;
            style.borderBottomLeftRadius=style.borderBottomRightRadius=radius;
            style.backgroundColor=fill;
            style.borderLeftColor=style.borderRightColor=style.borderTopColor=style.borderBottomColor=edge;
        }

        void Box(Rect r,Color color,float radius=10)
        {
            if(r.width<=0 || r.height<=0) return;
            var style=Visual<VisualElement>(r).style;
            style.backgroundColor=color;
            style.borderTopLeftRadius=style.borderTopRightRadius=radius;
            style.borderBottomLeftRadius=style.borderBottomRightRadius=radius;
        }

        // Reusing a same-size image for a different atlas tile can leave
        // the previous mesh intact when only its texture coordinates change.
        static void SetRegion(Image picture,Rect uv)
        {
            if(picture.uv==uv) return;
            picture.uv=uv;
            picture.MarkDirtyRepaint();
        }

        void PaintOpening(Rect area,VisualElement parent=null)
        {
            var scene=TitlePainting;
            if(!scene) return;
            void Slice(Rect bounds,Rect uv)
            {
                var view=parent==null ? Visual<Image>(bounds) : new Image { pickingMode=PickingMode.Ignore };
                if(parent!=null)
                {
                    parent.Add(view);
                    view.style.position=Position.Absolute;
                    PositionAt(view,bounds);
                }
                view.image=scene;
                view.scaleMode=ScaleMode.StretchToFill;
                SetRegion(view,uv);
                view.tintColor=Color.white;
            }

            // Use the centred cover crop, extending only the sky when we
            // need more headroom. Runa and the bridge keep their proportions.
            float cover=Mathf.Max(area.width/scene.width,area.height/scene.height);
            float w=area.width/(cover*scene.width), h=area.height/(cover*scene.height);
            float u=(1-w)/2, v=(1-h)/2;
            float drop=Screen.height>Screen.width ? PortraitDrop : 0;
            if(drop<=0)
            {
                Slice(area,new Rect(u,v+drop*h,w,h));
                return;
            }
            float sky=area.height*(.2f+drop);
            Slice(new Rect(area.x,area.y,area.width,sky),new Rect(u,v+.8f*h,w,.2f*h));
            Slice(new Rect(area.x,area.y+sky,area.width,area.height-sky),new Rect(u,v+drop*h,w,(.8f-drop)*h));
        }

        void Picture(Rect r,Texture source,ScaleMode mode=ScaleMode.StretchToFill)
        {
            if(!source || r.width<=0 || r.height<=0) return;
            var picture=Visual<Image>(r);
            picture.image=source;
            picture.scaleMode=mode;
            SetRegion(picture,new Rect(0,0,1,1));
            picture.tintColor=Color.white;
        }

        void Sprite(Rect r,Texture sheet,Rect region,Color? tint=null)
        {
            if(!sheet || r.width<=0 || r.height<=0) return;
            var picture=Visual<Image>(r);
            picture.image=sheet;
            picture.scaleMode=ScaleMode.StretchToFill;
            SetRegion(picture,new Rect(region.x/sheet.width,1-region.yMax/sheet.height,
                region.width/sheet.width,region.height/sheet.height));
            picture.tintColor=tint??Color.white;
        }

        void Label(float x,float y,float w,float h,string s,int size=18,bool bold=false,Color? c=null,Font font=null)
        {
            var label=Visual<TextLabel>(new Rect(x,y,w,h));
            label.style.unityFont=font ?? (bold && size>=20 ? titleFont : lettering);
            label.style.unityTextAlign=alignment;
            label.style.fontSize=size;
            label.style.color=c??Cream;
            label.text=s;
        }

        Vector2 Measure(string text,int size,float width)
        {
            measure.style.fontSize=size;
            measure.style.unityFont=size>=20 ? titleFont : lettering;
            return measure.MeasureTextSize(text,width,VisualElement.MeasureMode.AtMost,0,VisualElement.MeasureMode.Undefined);
        }

        sealed class TimeSlider : SliderInt
        {
            public Town Village;
            public bool Social;
            public TimeSlider() : base(0,4)
            {
                // Keep native pointer capture and keyboard increments under the painted track.
                style.opacity=0;
                this.RegisterValueChangedCallback(e=>
                {
                    Village.SetFreeTime(Social,e.newValue);
                });
            }
        }

        void FreeTimePanel()
        {
            float x=(W-340)/2,y=(H-390)/2;
            PanelSurface(new Rect(x,y,340,390));
            Label(x+14,y+6,312,34,"Village free time",21,true,Gold);
            bool appointed=town.Steward>=0;
            string policy=appointed ? $"Mayor {town.Workers[town.Steward].Name} sets the hours.\n"+
                (town.MayorSavingFood ? "Short break until supper is covered." : "Supper is covered.") :
                "Spare hands forage by day. Free neighbours meet before supper.";
            Label(x+14,y+44,312,44,policy,16);
            void Track(float top,bool social,string title,string hint)
            {
                int value=social ? town.SocialTime : town.FunTime;
                string duration=value==0 ? "Off" : value==1 ? "30 min" : value==2 ? "1 hour" : value==3 ? "1 h 30 min" : "2 hours";
                Label(x+14,top,312,28,title+"  ·  "+duration,18,true,Gold);
                Label(x+14,top+28,312,26,hint,15);
                if(appointed)
                {
                    Rule(x+28,top+76,284);
                    return;
                }
                float left=x+39, mid=top+79;
                Box(new Rect(left,mid-3,262,6),Line,3);
                if(value>0) Box(new Rect(left,mid-3,value*65.5f,6),Brass,3);
                for(int i=0;i<5;i++)
                {
                    float centre=left+i*65.5f;
                    Box(new Rect(centre-5,mid-5,10,10),Brass,5);
                    if(i==value) Outline(new Rect(centre-13,mid-13,26,26),Gold,Ink,13);
                }
                var slider=Visual<TimeSlider>(new Rect(left-10,mid-24,282,48));
                slider.pickingMode=PickingMode.Position;
                slider.name=title;
                slider.Village=town;
                slider.Social=social;
                slider.SetValueWithoutNotify(value);
            }
            Track(y+98,true,"Social time","Before 18:00 · Fire, square or inn");
            Track(y+214,false,"Fun","From 18:00 · Tavern or outdoor games");
            if(Button(x+14,y+332,312,"Done",true)) Map();
        }

        sealed class ScreenAction : Control
        {
            public (Rect,Panel,Tool,int,int,int,bool,string,string,int) key;
            public ScreenAction(ValleyGame game)
            {
                style.position=Position.Absolute;
                AddToClassList("screen-action");
                clicked+=()=>
                {
                    if(panel!=null && !game.pinching && !game.proof) game.pending=this;
                };
            }
        }

        bool ActionAt(Rect bounds,string caption=null,
            [CallerMemberName] string caller="",[CallerLineNumber] int line=0)
        {
            if(panel is Panel.Map or Panel.Room or Panel.Cave) zones.Add(bounds);
            var key=(bounds,panel,tool,site,follow,page,orders,caption,caller,line);
            int i=actionIndex++;
            var button=i<hitLayer.childCount ? (ScreenAction)hitLayer[i] : null;
            if(button==null || button.key!=key)
            {
                if(button!=null) hitLayer.RemoveAt(i);
                button=new ScreenAction(this) { key=key, name=caption??caller };
                PositionAt(button,bounds);
                hitLayer.Insert(i,button);
            }
            if(pending!=button || pinching) return false;
            pending=null;
            return true;
        }

        VisualElement titleArt,panelArt;
        int backgroundCount;
        float daylight;
        const float LandscapeHold=1f, LogoFade=.8f;
        const float ButtonsAt=LandscapeHold+LogoFade+1.2f, ButtonFade=.6f;
        const float MenuSettled=ButtonsAt+ButtonFade;

        // Only the final group of artwork moves. Actions stay in the fixed hit layer.
        void BeginArrival(VisualElement layer)
        {
            backgroundCount=visualIndex;
            visualIndex=0;
            canvas=layer;
        }

        void FinishArrival()
        {
            bool title=canvas==titleArt, sheet=canvas==panelArt;
            Trim(titleArt,title ? visualIndex : 0);
            Trim(panelArt,sheet ? visualIndex : 0);
            panelArt.EnableInClassList("arrived",sheet);
            panelArt.EnableInClassList("bound-journal",sheet && panel==Panel.Lantern);
            panelArt.EnableInClassList("instant",reduced);
            if(title || sheet) visualIndex=backgroundCount;
            canvas=artLayer;
        }

        void Compose()
        {
            canvas=artLayer;
            visualIndex=actionIndex=siteIndex=0;
            showVillage=false;
            activityHeight=0;
            ComposeScreen();
        }

        void RefreshScreen()
        {
            if(panel!=Panel.Title || reduced) daylight=MenuSettled;
            LayoutHud();
            if(dialogRoot==null) CreateDialogSurface();
            // Only the opening needs a hit target behind the controls.
            screen.parent.pickingMode=panel==Panel.Title && daylight<MenuSettled
                ? PickingMode.Position : PickingMode.Ignore;
            pointer=HudPoint(Input.mousePosition);
            bool skip=false;
            FilterProfileInput(ref skip);
            zones.Clear();
            if(!skip && !GroupedPanel)
            {
                dialogSettings.scale=scale;
                screen.style.display=DisplayStyle.Flex;
                screen.style.left=hudOrigin.x/scale;
                screen.style.top=hudOrigin.y/scale;
                bool activated=pending!=null;
                Compose();
                // A command may replace the screen halfway through traversal.
                // Publish the resulting layout before the next input event.
                if(activated && pending==null && !GroupedPanel)
                {
                    zones.Clear();
                    Compose();
                }
                BindHud();
                Trim(siteLayer,siteIndex);
                FinishArrival();
                Trim(artLayer,visualIndex);
                Trim(hitLayer,actionIndex);
            }
            if(skip || GroupedPanel)
            {
                screen.style.display=DisplayStyle.None;
                canvas=artLayer;
                FinishArrival();
                hitLayer.Clear();
                siteLayer.Clear();
            }
            pending=null;
            SyncDialog();
        }
    }
}
