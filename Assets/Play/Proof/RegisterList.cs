#if VALLEY_PROOF || REGISTER_PROFILE
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        bool nativeRegister;
        ListView registerList;
        ScrollView registerScroll;
        readonly List<Worker> peopleSource=new();
        int rowsMade,rowsBound;
        Worker pressedPerson,returnPerson,focusedPerson;
        VisualElement focusedRow;
        Vector2 pressPoint;
        float registerWidth;
        int lastFilter=-1;

        VisualElement MakePerson()
        {
            rowsMade++;
            var row=new VisualElement {focusable=true};
            row.AddToClassList("resident-row");
            row.style.flexGrow=1;
            row.RegisterCallback<FocusEvent>(_=>
            {
                focusedPerson=row.userData as Worker;
                focusedRow=row;
                row.style.backgroundColor=new Color(1,.82f,.42f,.44f);
            });
            row.RegisterCallback<BlurEvent>(_=>
            {
                if(focusedRow==row) focusedRow=null;
                row.style.backgroundColor=Color.clear;
            });
            row.RegisterCallback<PointerDownEvent>(e=>
            {
                if(!e.isPrimary || e.button!=0) return;
                pressedPerson=row.userData as Worker;
                pressPoint=e.position;
            });
            row.RegisterCallback<PointerMoveEvent>(e=>
            {
                if(((Vector2)e.position-pressPoint).sqrMagnitude>36) pressedPerson=null;
            });
            row.RegisterCallback<PointerCancelEvent>(_=>pressedPerson=null);
            row.RegisterCallback<PointerUpEvent>(e=>
            {
                if(!e.isPrimary || e.button!=0) return;
                if(pressedPerson!=null && pressedPerson==row.userData &&
                   ((Vector2)e.position-pressPoint).sqrMagnitude<=36) OpenPerson(pressedPerson);
                pressedPerson=null;
            });
            row.RegisterCallback<NavigationSubmitEvent>(e=>
            {
                OpenPerson(row.userData as Worker);
                e.StopPropagation();
            });
            return row;
        }

        void OpenPerson(Worker person)
        {
            if(person==null || panel!=Panel.People || profile>=0) return;
            int index=town.Workers.IndexOf(person);
            if(index<0 || !roster.Contains(index)) return;
            profile=index;
            returnPerson=person;
        }

        void BindPerson(VisualElement row,int i)
        {
            rowsBound++;
            var worker=peopleSource[i];
            if(focusedRow==row && focusedPerson!=worker) row.Blur();
            if(focusedRow!=row) row.style.backgroundColor=Color.clear;
            row.userData=worker;
            // Reuse the same portrait, typography and separators as the paper list.
            var parent=canvas;
            int next=visualIndex;
            canvas=row;
            visualIndex=0;
            try
            {
                var rect=new Rect(0,0,registerWidth,registerList.fixedItemHeight);
                StoryFace(9,rect.center.y-34,68,worker.Name,worker.Face);
                EntryText(rect,ResidentName(town.Workers.IndexOf(worker)),Activity(worker));
                if(i+1<peopleSource.Count) LedgerLine(2,rect.yMax-1,rect.width-6);
                Trim(row,visualIndex);
            }
            finally { canvas=parent; visualIndex=next; }
        }

        // The game supplies its own theme. Give the native viewport and slider
        // the clipping and geometry normally supplied by Unity's default USS.
        void StyleRegister()
        {
            registerList.style.overflow=Overflow.Hidden;
            registerScroll.StretchToParentSize();
            registerScroll.contentViewport.parent.StretchToParentSize();
            registerScroll.contentViewport.StretchToParentSize();
            registerScroll.contentContainer.style.flexShrink=0;
            registerScroll.contentViewport.style.overflow=Overflow.Hidden;
            registerScroll.contentViewport.style.flexGrow=1;
            var rail=registerScroll.verticalScroller;
            rail.style.position=Position.Absolute;
            rail.style.top=rail.style.bottom=0;
            rail.style.right=2;
            rail.style.width=15;
            rail.lowButton.style.display=rail.highButton.style.display=DisplayStyle.None;
            var slider=rail.slider;
            slider.style.flexGrow=1;
            slider.Q(className:Slider.inputUssClassName).style.flexGrow=1;
            slider.Q(className:Slider.dragContainerUssClassName).style.flexGrow=1;
            var thumb=slider.Q(className:Slider.draggerUssClassName);
            thumb.style.position=Position.Absolute;
            thumb.style.left=thumb.style.right=1;
            thumb.style.minHeight=28;
            foreach(var element in new VisualElement[]{rail,thumb})
            {
                var style=element.style;
                style.borderTopLeftRadius=style.borderTopRightRadius=style.borderBottomLeftRadius=style.borderBottomRightRadius=7;
                style.backgroundColor=element==rail ? (Color)new Color32(231,195,143,255) : Sepia;
            }
        }

        void DrawRegisterList(Rect area,float limit)
        {
            listArea=area;
            listLimit=limit;
            listOwner=panel;
            float height=RowHeight(area);
            float width=area.width-(limit>0 ? 20 : 0);
            bool changed=registerWidth!=width || lastFilter!=rosterFilter || roster.Count!=peopleSource.Count;
            registerWidth=width;
            lastFilter=rosterFilter;
            if(!changed)
                for(int i=0;i<roster.Count;i++)
                    if(peopleSource[i]!=town.Workers[roster[i]]) { changed=true; break; }
            if(changed)
            {
                focusedRow?.Blur();
                pressedPerson=null;
                peopleSource.Clear();
                foreach(int index in roster) peopleSource.Add(town.Workers[index]);
            }
            if(registerList==null)
            {
                registerList=new ListView(peopleSource,height,MakePerson,BindPerson)
                {
                    selectionType=SelectionType.None,
                    virtualizationMethod=CollectionVirtualizationMethod.FixedHeight,
                    unbindItem=(row,i)=>row.userData=null
                };
                registerList.style.position=Position.Absolute;
                registerScroll=registerList.Q<ScrollView>();
                StyleRegister();
                registerScroll.verticalScroller.valueChanged+=offset=>
                {
                    if(registerList.panel!=null && panel==Panel.People && profile<0) peopleOffset=offset;
                };
                registerList.RegisterCallback<DetachFromPanelEvent>(_=>pressedPerson=null);
            }
            bool attach=registerList.parent!=canvas || canvas.IndexOf(registerList)!=visualIndex;
            float saved=peopleOffset;
            if(attach)
            {
                registerList.RemoveFromHierarchy();
                canvas.Insert(visualIndex,registerList);
            }
            visualIndex++;
            PositionAt(registerList,area);
            registerScroll.verticalScrollerVisibility=limit>0 ? ScrollerVisibility.AlwaysVisible : ScrollerVisibility.Hidden;
            if(registerList.fixedItemHeight!=height) registerList.fixedItemHeight=height;
            if(changed) registerList.RefreshItems();
            if(attach || changed)
            {
                registerList.schedule.Execute(()=>
                {
                    registerScroll.scrollOffset=new Vector2(0,saved);
                    if(returnPerson!=null)
                    {
                        int index=peopleSource.IndexOf(returnPerson);
                        if(index>=0)
                        {
                            var root=registerList.GetRootElementForIndex(index);
                            var row=root?.userData==returnPerson ? root : root?.Q<VisualElement>(className:"resident-row");
                            if(row?.userData==returnPerson) row.Focus();
                        }
                        returnPerson=null;
                    }
                });
            }
        }
    }
}
#endif
