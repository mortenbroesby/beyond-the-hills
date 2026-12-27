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
            screen=Layer(document);
            hudTemplate=Resources.Load<VisualTreeAsset>("MapHud");
            hudLayer=Layer(screen);
            artLayer=Layer(screen);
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

        void PanelBorder(Rect bounds) => Outline(bounds,Surface,Brass,18,1);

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
            LayoutHud();
            if(dialogRoot==null) CreateDialogSurface();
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
                Trim(artLayer,visualIndex);
                Trim(hitLayer,actionIndex);
            }
            if(skip || GroupedPanel)
            {
                screen.style.display=DisplayStyle.None;
                hitLayer.Clear();
                siteLayer.Clear();
            }
            pending=null;
            SyncDialog();
        }
    }
}
