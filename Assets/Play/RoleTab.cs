using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        bool WideControls => !narrow && !Input.touchSupported && !ShowProofStick;
        bool WideDock => WideControls && town.FoundedVillage && MeadowControls;
        float DockLeft => WideDock ? W/2-250 : Max(140,W-302);
        float DockWidth => WideDock ? 500 : W-DockLeft-8;
        float VillageBarTop => H-(town.OpenMeadow && town.FoundedVillage ? 138 : 86);
        Rect RoleBounds;
        ScreenAction roleKey;
        bool framingHall,inlineWork,stackedWork;
        float dockTop,tabOffset;

        bool RoleShortcut()
        {
            if(panel!=Panel.Map || roleKey?.panel==null || pinching || dragging || steering ||
                pending!=null || Input.touchCount>0 || Input.GetMouseButton(0)) return false;
            pending=roleKey;
            return true;
        }

        // Continuous curved shoulders join the switch to the action tray.
        sealed class Mantle : VisualElement
        {
            public Mantle() => generateVisualContent+=context=>
            {
                var pen=context.painter2D;
                float w=contentRect.width;
                pen.fillColor=FjordInk;
                pen.strokeColor=Brass;
                pen.lineWidth=1.5f;
                pen.BeginPath();
                pen.MoveTo(new Vector2(0,45));
                pen.BezierCurveTo(new Vector2(32,45),new Vector2(14,2),new Vector2(45,2));
                pen.LineTo(new Vector2(w-45,2));
                pen.BezierCurveTo(new Vector2(w-14,2),new Vector2(w-32,45),new Vector2(w,45));
                pen.Fill();
                pen.Stroke();
            };
        }

        void RoleTab()
        {
            if(!town.OpenMeadow || !town.FoundedVillage || panel!=Panel.Map || skyMenu ||
                target.HasValue || choosingTarget || choosingWork || neighbourPage>=0 ||
                resourceCell.HasValue || pickedNeighbour!=null ||
                gardenTool!=PlotKind.Walk || (!showVillage && (!MeadowControls || dockTop==0))) return;

            float centre=Personal ? DockLeft+DockWidth/2+tabOffset : W/2;
            float top=Personal ? dockTop : H-86;
            float width=WideControls ? 178 : 150;
            var tab=RoleBounds=new Rect(centre-width/2,top-44,width,44);
            bool hot=tab.Contains(pointer);
            Visual<Mantle>(new Rect(tab.x-18,tab.y,width+36,48));
            if(hot && !Input.touchSupported) Box(new Rect(tab.x+10,tab.y+5,width-20,38),Pine,19);
            float iconX=tab.x+28;
            Outline(new Rect(iconX,tab.y+6,35,35),Ink,Brass,18);
            if(Personal) ActionIcon(iconX+1,tab.y+7,33,MarkArt.Home);
            else Portrait(town.Player,iconX+1,tab.y+7,33);
            string destination=Personal ? "Village view" : "Play as Runa";
            Label(tab.x+63,tab.y+2,width-86,44,WideControls ? destination : Personal ? "Village" : "Runa",15,true,Cream);
            Label(tab.x+8,tab.y,18,44,"‹",23,true,Gold);
            Label(tab.xMax-26,tab.y,18,44,"›",23,true,Gold);
            bool switchNow=ActionAt(tab,destination);
            roleKey=(ScreenAction)hitLayer[actionIndex-1];
            if(!roleKey.ClassListContains("role-tab")) BindTab(roleKey);
            if(switchNow)
            {
                ExecuteMap(MapCommand.Role,0);
                framingHall=!Personal;
            }
        }

        // Accept a tap or a deliberate horizontal sweep beginning on the tab.
        static bool RoleGesture(Vector2 delta) =>
            delta.sqrMagnitude<=12*12 || (Abs(delta.x)>=32 && Abs(delta.x)>2*Abs(delta.y));

        void BindTab(ScreenAction key)
        {
            key.AddToClassList("role-tab");
            int id=-1;
            Vector2 start=default;
            key.RegisterCallback<PointerDownEvent>(e=>
            {
                if(e.button!=0 || !e.isPrimary || pinching) { id=-1; return; }
                id=e.pointerId;
                start=e.position;
                key.CapturePointer(id);
                e.StopImmediatePropagation();
            },TrickleDown.TrickleDown);
            key.RegisterCallback<PointerMoveEvent>(e=>
            {
                if(id==e.pointerId && (pinching || Input.touchCount>1 || Abs(e.position.y-start.y)>28))
                    id=-1;
            });
            key.RegisterCallback<PointerUpEvent>(e=>
            {
                bool accept=id==e.pointerId && RoleGesture((Vector2)e.position-start);
                id=-1;
                if(key.HasPointerCapture(e.pointerId)) key.ReleasePointer(e.pointerId);
                e.StopImmediatePropagation();
                if(accept && !proof && !pinching && Input.touchCount<=1 && roleKey==key) pending=key;
            },TrickleDown.TrickleDown);
            key.RegisterCallback<PointerCancelEvent>(_=>id=-1);
            key.RegisterCallback<PointerCaptureOutEvent>(_=>id=-1);
        }
    }
}
