using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        static readonly string[] GardenTools={"Walk","Plant","Harvest","Flowers","Fence","Clear"};

        void Choose(PlotKind kind)
        {
            more=false;
            gardenTool=kind;
            if(!gardenCell.HasValue) Notice("Choose a patch of open ground.");
        }

        void GardenBar(float x,float y)
        {
            var w=town.Workers[town.Controlled];
            Card(x,y,370,54);
            if(Tab(x+4,y+5,62,"Walk",gardenTool==PlotKind.Walk))
            {
                gardenTool=PlotKind.Walk;
                gardenCell=null;
                world.GardenCursor(0,0,false);
                more=false;
            }
            if(Tab(x+66,y+5,62,"Plant",gardenTool==PlotKind.Plant)) Choose(PlotKind.Plant);
            if(Tab(x+128,y+5,83,"Harvest",gardenTool==PlotKind.Harvest)) Choose(PlotKind.Harvest);
            if(Tab(x+211,y+5,67,"More",more)) more=!more;
            if(Button(x+278,y+5,87,"Village",true,true,15)) { Village(); return; }
            if(more)
            {
                Card(x,y-59,370,54);
                if(Tab(x+4,y-54,96,"Flowers")) Choose(PlotKind.Flowers);
                if(Tab(x+100,y-54,80,"Fence")) Choose(PlotKind.Fence);
                if(Tab(x+180,y-54,80,"Clear")) Choose(PlotKind.Clear);
                if(Tab(x+260,y-54,105,w.Name))
                {
                    world.Focus(w.X+.55f,w.Z-.55f);
                    zoom=PersonalZoom;
                    more=false;
                }
                return;
            }
            if(!gardenCell.HasValue)
            {
                if(w.Cargo!=Good.None || gardenTool!=PlotKind.Walk)
                {
                    Card(x+30,y-50,310,44);
                    Label(x+32,y-50,306,44,w.Name+"   /   "+(w.Cargo!=Good.None ? w.Status : GardenTools[(int)gardenTool]),16,true);
                }
                return;
            }

            // Enlarged tile for touch. Columns run northeast, rows southeast on the map.
            var cell=gardenCell.Value;
            const int n=Town.GardenSide;
            int step=narrow ? 42 : 46;
            int left=Town.GardenStart(cell.x), top=Town.GardenStart(cell.y);
            float a=narrow?W/2-n*step/2:24,b=y-n*step-54;
            Card(a-10,b-54,n*step+18,n*step+98);
            Label(a,b-51,n*step,44,"Garden   /   "+GardenTools[(int)gardenTool],20,true);
            for(int row=0;row<n;row++)
            for(int col=0;col<n;col++)
            {
                int gx=left+col,gz=top+row;
                Rect r=new Rect(a+col*step,b+row*step,step-3,step-3);
                if(!town.GardenGround(Town.Parent(gx),Town.Parent(gz)))
                {
                    Box(r,new Color32(148,151,134,255),7);
                    Label(r.x,r.y,r.width,r.height,"×",18,true);
                    continue;
                }
                bool chosen=gx==cell.x && gz==cell.y;
                Box(r,chosen ? Gold : new Color32(193,209,161,255),7);
                foreach(var plot in town.Plots)
                {
                    if(plot.GX!=gx || plot.GZ!=gz) continue;
                    Icon(r.x+3,r.y+3,step-9,plot.Kind==PlotKind.Fence ? 12 : plot.Kind==PlotKind.Flowers ? 8 : plot.Ripe ? 3 : 11);
                    if(plot.Kind==PlotKind.Plant && !plot.Ripe) Box(new Rect(r.x+2,r.y+step-9,(step-7)*plot.Growth,4),Pine,2);
                    break;
                }
                if(GUI.Button(r,GUIContent.none,GUIStyle.none)) Tend(new Vector2Int(gx,gz));
            }
            Label(a,b+n*step,n*step,46,w.Name+"   /   "+w.Status,16,true);
        }
    }
}
