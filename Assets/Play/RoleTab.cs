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
        float VillageBarTop => H-86;
        bool SplitHeader => WideControls || W>=600;
        Rect RoleBounds => new Rect(W-(SplitHeader ? 6 : 8)-144,66,144,44);
        float Shoulder => SplitHeader ? 10 : 30;
        float BelowRole(float xMax) => town.OpenMeadow && town.FoundedVillage && xMax>RoleBounds.x-Shoulder ? RoleBounds.yMax+6 : 72;
        ScreenAction roleKey;
        bool framingHall,inlineWork,stackedWork;
        bool personalTray;

        bool RoleShortcut()
        {
            if(panel!=Panel.Map || roleKey?.panel==null || pinching || dragging || steering ||
                pending!=null || Input.touchCount>0 || Input.GetMouseButton(0)) return false;
            pending=roleKey;
            return true;
        }

        // A single curved shoulder leaves the header rim and returns at its right edge.
        sealed class HeaderTab : VisualElement
        {
            public HeaderTab() => generateVisualContent+=context=>
            {
                var pen=context.painter2D;
                float w=contentRect.width-1;
                pen.fillColor=FjordInk;
                pen.strokeColor=Brass;
                pen.lineWidth=1.4f;
                pen.BeginPath();
                pen.MoveTo(new Vector2(0,1));
                pen.BezierCurveTo(new Vector2(24,1),new Vector2(w-145,44),new Vector2(w-121,44));
                pen.LineTo(new Vector2(w-15,44));
                pen.BezierCurveTo(new Vector2(w-5,44),new Vector2(w,39),new Vector2(w,29));
                pen.LineTo(new Vector2(w,15));
                pen.BezierCurveTo(new Vector2(w,6),new Vector2(w-5,1),new Vector2(w-15,1));
                pen.ClosePath();
                pen.Fill();
                pen.Stroke();

                pen.strokeColor=pen.fillColor=Gold;
                pen.lineWidth=2;
                for(int d=-1;d<=1;d+=2)
                {
                    float y=22-4*d,x=w-21;
                    pen.BeginPath();
                    pen.MoveTo(new Vector2(x-8*d,y));
                    pen.LineTo(new Vector2(x+4*d,y));
                    pen.Stroke();
                    pen.BeginPath();
                    pen.MoveTo(new Vector2(x+9*d,y));
                    pen.LineTo(new Vector2(x+3*d,y-4));
                    pen.LineTo(new Vector2(x+3*d,y+4));
                    pen.ClosePath();
                    pen.Fill();
                }
            };
        }

        void RoleTab()
        {
            if(!journalVisible || !town.OpenMeadow || !town.FoundedVillage || panel!=Panel.Map || skyMenu ||
                target.HasValue || choosingTarget || choosingWork || neighbourPage>=0 ||
                resourceCell.HasValue || pickedNeighbour!=null ||
                gardenTool!=PlotKind.Walk || (!showVillage && (!MeadowControls || !personalTray))) return;

            var tab=RoleBounds;
            Visual<HeaderTab>(new Rect(tab.x-Shoulder,tab.y-1,tab.width+Shoulder,45));
            float iconX=tab.x+12;
            Outline(new Rect(iconX,tab.y+4,35,35),Ink,Brass,18);
            if(Personal) ActionIcon(iconX+1,tab.y+5,33,MarkArt.Home);
            else Portrait(town.Player,iconX+1,tab.y+5,33);
            string destination=Personal ? "Village view" : "Play as Runa";
            Label(tab.x+48,tab.y,62,43,Personal ? "Village" : "Runa",16,true,tab.Contains(pointer) ? Gold : Cream);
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
