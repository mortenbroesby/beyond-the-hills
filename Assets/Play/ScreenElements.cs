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
            // A tap may focus a button, but its press rim is already visible.
            // Keep native focus intact so a keyboard can resume from that key.
            void PointerFocus(bool pointerInput)
            {
                var root=document.panel.visualTree;
                if(root.ClassListContains("pointer-focus")==pointerInput) return;
                root.EnableInClassList("pointer-focus",pointerInput);
                if(root.panel.focusController.focusedElement is Control key) key.MarkDirtyRepaint();
            }
            document.RegisterCallback<KeyDownEvent>(_=>PointerFocus(false),TrickleDown.TrickleDown);
            document.RegisterCallback<NavigationMoveEvent>(_=>PointerFocus(false),TrickleDown.TrickleDown);
            // The original target keeps this press. Newly drawn choices only
            // receive a later press, and the speaker keeps its normal click.
            document.RegisterCallback<PointerDownEvent>(e=>
            {
                if(e.button==0) PointerFocus(true);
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
            plate.EnableInClassList("field-command",primary && panel is Panel.Map or Panel.Cave);
            plate.EnableInClassList("quiet",quiet && !hot);
        }

        IStyle Outline(Rect r,Color fill,Color edge,float radius=12,float width=1)
        {
            var style=Visual<OutlinedSurface>(r).style;
            style.borderLeftWidth=style.borderTopWidth=style.borderRightWidth=style.borderBottomWidth=width;
            style.borderTopLeftRadius=style.borderTopRightRadius=radius;
            style.borderBottomLeftRadius=style.borderBottomRightRadius=radius;
            style.backgroundColor=fill;
            style.borderLeftColor=style.borderRightColor=style.borderTopColor=style.borderBottomColor=edge;
            return style;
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

        static Rect SpriteUV(Texture sheet,Rect region) =>
            new Rect(region.x/sheet.width,1-region.yMax/sheet.height,
                region.width/sheet.width,region.height/sheet.height);

        void Sprite(Rect r,Texture sheet,Rect region,Color? tint=null)
        {
            if(!sheet || r.width<=0 || r.height<=0) return;
            var picture=Visual<Image>(r);
            picture.image=sheet;
            picture.scaleMode=ScaleMode.StretchToFill;
            SetRegion(picture,SpriteUV(sheet,region));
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

        sealed class Dial : VisualElement
        {
            public Dial() => AddToClassList("life-dial");
        }

        sealed class Socket : VisualElement
        {
            public Socket() => AddToClassList("life-socket");
        }

        void PlanningSwitch(float x,float y,bool on)
        {
            Visual<Socket>(new Rect(x,y,86,39));
            Label(x+(on ? 3 : 32),y,51,39,on ? "On" : "Off",15,true,on ? Gold : Cream);
            Visual<Dial>(new Rect(x+(on ? 53 : 7),y+6,26,26));
        }

        static string Duration(int halfHours) => halfHours switch {
            0=>"Off", 1=>"30 min", 2=>"1 hour", 3=>"1 h 30 min", _=>"2 hours"
        };

        void FreeTimePanel()
        {
            float x=(W-340)/2,y=(H-480)/2;
            PanelSurface(new Rect(x,y,340,480));
            Label(x+14,y+6,312,34,"Village free time",22,true,Gold);
            bool appointed=town.Steward>=0;
            bool editable=!appointed && town.NeighboursOpen;
            string policy=appointed ? $"Mayor {town.Workers[town.Steward].Name} sets the hours.\n"+
                (town.MayorSavingFood ? "Short break until supper is covered." : "Supper is covered.") :
                editable ? "Spare hands forage by day. Free neighbours meet before supper." :
                "The schedule starts when the hall is ready.";
            Label(x+14,y+42,312,44,policy,16);

            // Noon to supper, with 18:00 fixed at the boundary between the two outings.
            float start=x+26,unit=18;
            float socialStart=start+(12-town.SocialTime)*unit;
            float games=start+12*unit;
            Color chat=new Color32(97,193,166,255);
            Box(new Rect(start,y+121,288,14),Line,5);
            Box(new Rect(start,y+121,socialStart-start,14),new Color32(98,143,184,255),5);
            if(town.SocialTime>0) Box(new Rect(socialStart,y+121,town.SocialTime*unit,14),chat,3);
            if(town.FunTime>0) Box(new Rect(games,y+121,town.FunTime*unit,14),Brass,3);
            Label(start,y+91,96,26,"Work",16,true,Cream);
            Label(games-34,y+91,68,26,"18:00",15,true,Cream);
            Label(start-12,y+137,64,24,"12:00",14);
            Label(x+186,y+137,140,24,"20:00 · Supper",14);
            void Track(float top,bool social,string title,string hint)
            {
                int value=social ? town.SocialTime : town.FunTime;
                if(social) ActionIcon(x+17,top+4,44,MarkArt.Fire);
                else WorkshopPicture(Kind.Tavern,new Rect(x+14,top,50,50));
                Label(x+61,top,268,28,title+"  ·  "+Duration(value),18,true,social ? chat : Gold);
                Label(x+60,top+28,269,26,hint,15);
                float left=x+39,mid=top+80;
                if(!editable)
                {
                    int first=social ? 36-value : 36;
                    string Clock(int half) => $"{half/2:00}:{half%2*30:00}";
                    Label(x+18,top+55,304,36,value==0 ? "No time scheduled" :
                        Clock(first)+" – "+Clock(first+value),19,true,Cream);
                    Rule(x+28,top+100,284);
                    return;
                }
                Outline(new Rect(left-12,mid-10,286,20),Ink,Line,10);
                if(value>0) Box(new Rect(left,mid-3,value*65.5f,6),social ? chat : Brass,3);
                for(int i=0;i<5;i++)
                {
                    float centre=left+i*65.5f;
                    if(i==value) Visual<Dial>(new Rect(centre-15,mid-15,30,30));
                    else Box(new Rect(centre-4,mid-4,8,8),Brass,4);
                }
                var slider=Visual<TimeSlider>(new Rect(left-10,mid-24,282,48));
                slider.pickingMode=PickingMode.Position;
                slider.name=title;
                slider.Village=town;
                slider.Social=social;
                slider.SetValueWithoutNotify(value);
            }
            Track(y+171,true,"Social time","Fire, square or inn before 18:00");
            Track(y+293,false,"Fun","Tavern or games from 18:00");
            if(Button(x+14,y+420,312,"Done",true)) Back();
        }

        // A hit target may span an icon, its caption and extra touch padding.
        // Mark focus inside it without drawing a second, unrelated silhouette.
        static void FocusCue(Control key)
        {
            key.RegisterCallback<FocusEvent>(e=>((Control)e.currentTarget).MarkDirtyRepaint());
            key.RegisterCallback<BlurEvent>(e=>((Control)e.currentTarget).MarkDirtyRepaint());
            key.generateVisualContent+=DrawFocus;
        }

        static void DrawFocus(MeshGenerationContext context)
        {
            var key=context.visualElement;
            if(key.panel?.focusController.focusedElement!=key || key.ClassListContains("role-tab")) return;
            var pen=context.painter2D;
            if(key.panel.visualTree.ClassListContains("pointer-focus")) return;
            bool round=key.ClassListContains("medallion") || key.ClassListContains("dismiss");
            float left=4,top=3,right=key.layout.width-4,bottom=key.layout.height-6;
            if(round)
            {
                float half=key.ClassListContains("dismiss") ? 15 : 33.5f;
                left=key.layout.width/2-half;
                top=key.layout.height/2-half;
                right=left+2*half;
                bottom=top+2*half;
            }
            if(right<=left || bottom<=top) return;
            float radius=Mathf.Min((right-left)/2,(bottom-top)/2);
            if(!round && !key.ClassListContains("close")) radius=Mathf.Min(9,radius);
            pen.BeginPath();
            pen.MoveTo(new Vector2(left+radius,top));
            pen.LineTo(new Vector2(right-radius,top));
            pen.QuadraticCurveTo(new Vector2(right,top),new Vector2(right,top+radius));
            pen.LineTo(new Vector2(right,bottom-radius));
            pen.QuadraticCurveTo(new Vector2(right,bottom),new Vector2(right-radius,bottom));
            pen.LineTo(new Vector2(left+radius,bottom));
            pen.QuadraticCurveTo(new Vector2(left,bottom),new Vector2(left,bottom-radius));
            pen.LineTo(new Vector2(left,top+radius));
            pen.QuadraticCurveTo(new Vector2(left,top),new Vector2(left+radius,top));
            pen.ClosePath();
            pen.strokeColor=Ink;
            pen.lineWidth=3;
            pen.Stroke();
            pen.strokeColor=Gold;
            pen.lineWidth=1.5f;
            pen.Stroke();
        }

        sealed class ScreenAction : Control
        {
            public (Rect,Panel,Tool,int,int,int,bool,string,string,int) key;
            public NearbyActionTarget? subject;
            public int generation;
            public ScreenAction(ValleyGame game,bool insetPress)
            {
                style.position=Position.Absolute;
                AddToClassList("screen-action");
                // Native capture and cancellation drive the inset independently of layout.
                if(insetPress)
                {
                    var inset=new VisualElement { pickingMode=PickingMode.Ignore };
                    inset.AddToClassList("press-inset");
                    Add(inset);
                }
                FocusCue(this);
                clicked+=()=>
                {
                    if(panel!=null && !game.pinching && !game.proof) game.pending=this;
                };
            }
        }

        bool ActionAt(Rect bounds,string caption=null,
            [CallerMemberName] string caller="",[CallerLineNumber] int line=0,NearbyActionTarget? subject=null,bool insetPress=true)
        {
            if(panel is Panel.Map or Panel.Room or Panel.Cave) zones.Add(bounds);
            var key=(bounds,panel,tool,site,follow,page,orders,caption,caller,line);
            int i=actionIndex++;
            var button=i<hitLayer.childCount ? (ScreenAction)hitLayer[i] : null;
            if(button==null || button.key!=key || button.subject!=subject ||
                subject.HasValue && button.generation!=pressGeneration)
            {
                if(button!=null) hitLayer.RemoveAt(i);
                // Scrollable inventory and list rows draw selection on their own surface.
                button=new ScreenAction(this,insetPress && canvas!=viewport)
                    { key=key, name=caption??caller, subject=subject, generation=pressGeneration };
                if(caller==nameof(Dismiss)) button.AddToClassList("dismiss");
                else if(fieldKit && bounds==KitAction) button.AddToClassList("medallion");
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
            panelArt.EnableInClassList("pack-arrival",sheet && panel==Panel.Pack);
            if(title || sheet) visualIndex=backgroundCount;
            canvas=artLayer;
        }

        void Compose()
        {
            canvas=artLayer;
            visualIndex=actionIndex=siteIndex=0;
            fieldKit=showVillage=inlineWork=stackedWork=workTab=false;
            roleKey=null;
            navigationRim=null;
            personalTray=false;
            activityHeight=0;
            drewWork=false;
            ComposeScreen();
            if(!drewWork && (suggestion.HasValue || markedWork.HasValue || choosingTarget)) ClearSuggestion();
        }

        void RefreshScreen()
        {
            if(panel!=Panel.Title || reduced) daylight=MenuSettled;
            LayoutHud();
            if(dialogRoot==null) CreateDialogSurface();
            screen.parent.EnableInClassList("still-controls",reduced);
            // Only the opening needs a hit target behind the controls.
            screen.parent.pickingMode=panel==Panel.Title && daylight<MenuSettled
                ? PickingMode.Position : PickingMode.Ignore;
            pointer=HudPoint(Input.mousePosition);
#if VALLEY_PROOF
            if(kitPress.HasValue) pointer=kitPress.Value;
#endif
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
