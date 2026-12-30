using UnityEngine;
using UnityEngine.UIElements;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        enum GestureType { MouseDown, MouseDrag, MouseUp, ScrollWheel }
        struct ListGesture
        {
            public GestureType type;
            public Vector2 mousePosition,delta;
        }

        Rect listArea;
        float listLimit;
        Panel listOwner;
        int capturedPointer=-1;

        void BeginList(Rect area,float limit)
        {
            if(viewport==null)
            {
                viewport=new VisualElement();
                viewport.style.position=Position.Absolute;
                viewport.style.overflow=Overflow.Hidden;
                viewport.RegisterCallback<DetachFromPanelEvent>(_=>ResetList());
                viewport.RegisterCallback<PointerDownEvent>(e=>
                {
                    if(e.button!=0 || capturedPointer!=-1 || !e.isPrimary || proof) return;
                    capturedPointer=e.pointerId;
                    viewport.CapturePointer(e.pointerId);
                    ListInput(GestureType.MouseDown,e.position);
                });
                viewport.RegisterCallback<PointerMoveEvent>(e=>
                {
                    if(e.pointerId==capturedPointer) ListInput(GestureType.MouseDrag,e.position);
                });
                viewport.RegisterCallback<PointerUpEvent>(e=>
                {
                    if(e.pointerId!=capturedPointer) return;
                    ListInput(GestureType.MouseUp,e.position);
                    ResetList();
                });
                viewport.RegisterCallback<PointerCancelEvent>(_=>ResetList());
                viewport.RegisterCallback<PointerCaptureOutEvent>(_=>ResetList());
                viewport.RegisterCallback<WheelEvent>(e=>ListInput(GestureType.ScrollWheel,e.mousePosition,e.delta));
            }
            if(listOwner!=panel || listArea!=area) ResetList();
            listOwner=panel;
            listArea=area;
            listLimit=limit;
            if(visualIndex>=canvas.childCount || canvas[visualIndex]!=viewport)
            {
                viewport.RemoveFromHierarchy();
                canvas.Insert(visualIndex,viewport);
            }
            PositionAt(viewport,area);
            outsideIndex=visualIndex+1;
            visualIndex=0;
            canvas=viewport;
        }

        void EndList()
        {
            Trim(viewport,visualIndex);
            canvas=viewport.parent;
            visualIndex=outsideIndex;
        }

        void ResetList()
        {
            if(capturedPointer>=0 && viewport.HasPointerCapture(capturedPointer)) viewport.ReleasePointer(capturedPointer);
            capturedPointer=-1;
            draggingList=draggingThumb=false;
        }

        void ListInput(GestureType type,Vector2 position,Vector2 delta=default)
        {
            if(proof || panel!=listOwner || pinching) return;
            var gesture=new ListGesture {type=type,mousePosition=position-hudOrigin/scale,delta=delta};
            if(panel==Panel.Lantern && LetterFolder) LetterInput(gesture);
            else if(panel==Panel.Knowledge && page==0) StudyInput(gesture);
            else if(panel==Panel.Pack) PackInput(gesture);
            else if(panel==Panel.Map) StaffInput(gesture);
            else if(panel==Panel.Families && page==1) ScrollInput(listArea,listLimit,ref householdOffset,gesture);
            else if(panel==Panel.People) PeopleInput(gesture);
            else if(panel==Panel.Construct) BuildInput(listArea,gesture);
            else if(panel==Panel.Roadmap && !contents) ScrollInput(listArea,listLimit,ref readOffset,gesture);
        }
    }
}
