using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        static readonly string[] GardenTools={"Walk","Plant","Harvest","Flowers","Fence","Clear","Stone"};
        static readonly int[] GardenIcons={4,5,6,8,9,10};
        static readonly PlotKind[] Decorations={PlotKind.Flowers,PlotKind.Fence,PlotKind.Stone,PlotKind.Clear};
        string spotIssue;

        void Choose(PlotKind kind)
        {
            orders=false;
            gardenTool=kind;
            gardenCell=null;
            world.HideGarden();
            toast="";
        }

        void DecorateMode()
        {
            Map();
            Deselect();
            tool=Tool.Decorate;
            Choose(PlotKind.Flowers);
            zoom=Mathf.Min(zoom,PersonalZoom);
        }

        void SelectSpot(Vector2Int spot)
        {
            gardenCell=spot;
            spotIssue=Personal ? null : town.DecorationIssue(spot.x,spot.y,gardenTool);
            world.ShowSpot(spot.x,spot.y,gardenTool,spotIssue==null);
        }

        void ConfirmSpot()
        {
            if(!gardenCell.HasValue || spotIssue!=null) return;
            var cell=gardenCell.Value;
            if(Personal) Notice(town.Tend(cell.x,cell.y,gardenTool));
            else if(!town.Decorate(cell.x,cell.y,gardenTool)) return;
            gardenCell=null;
            world.HideGarden();
        }

        void GardenBar()
        {
            bool direct=!Personal;
            float x=W/2-164,y=H-(direct?154:98);
            Card(x-10,y-6,348,direct?146:90);
            if(direct)
            {
                for(int i=0;i<Decorations.Length;i++)
                {
                    var kind=Decorations[i];
                    float left=x+i*82;
                    var r=new Rect(left,y+1,80,54);
                    if(kind==gardenTool) Inset(r,Moss);
                    if(kind==PlotKind.Stone) Icon(left+24,y+1,32,10);
                    else Emblem(left+25,y+1,30,GardenIcons[(int)kind]);
                    Label(left,y+29,80,25,GardenTools[(int)kind],14,true);
                    if(GUI.Button(r,GUIContent.none,GUIStyle.none)) Choose(kind);
                }
                y+=56;
            }
            bool ready=gardenCell.HasValue && spotIssue==null;
            string action=gardenTool==PlotKind.Clear?"Clear":direct?"Place":GardenTools[(int)gardenTool];
            string detail=spotIssue ?? (ready?"Tap another spot to move": "Tap the ground to choose a spot");
            Label(x,y,328,30,detail,14,true,spotIssue==null ? Cream : Gold);
            if(Button(x+3,y+31,196,action,true,ready)) ConfirmSpot();
            if(Button(x+205,y+31,120,"Done"))
            {
                Choose(PlotKind.Walk);
                if(direct) Map();
            }
        }
    }
}
