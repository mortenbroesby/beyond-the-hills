using System.Collections.Generic;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        Earthwork brush;
        int incline;
        readonly List<(int X,int Z)> brushCells=new(9);
        static readonly string[] ToolsForLand={"Raise","Lower","Level","Smooth","Terrace","Ramp"};

        void MarkLand(Vector2Int cell)
        {
            target=cell;
            brushCells.Clear();
            int r=brush is Earthwork.Raise or Earthwork.Lower ? 0 : 1;
            for(int j=-r;j<=r;j++)
            for(int i=-r;i<=r;i++) brushCells.Add((cell.x+i,cell.y+j));
            world.ShowSquares(brushCells,town.LandIssue(cell.x,cell.y,brush,incline)==null,false);
        }

        void ApplyLand()
        {
            if(target is not Vector2Int p) return;
            var issue=town.ShapeLand(p.x,p.y,brush,incline);
            if(issue!=null) { Notice(issue); return; }
            world.Refresh(0,reduced);
            MarkLand(p);
        }

        void LandPanel(float x,float y)
        {
            Card(x,y-140,370,198);
            string hint=brush switch {
                Earthwork.Level=>"Match the centre height",
                Earthwork.Smooth=>"Soften the slope",
                Earthwork.Terrace=>"Carve shallow steps",
                Earthwork.Ramp=>"Climb "+(incline switch {0=>"north",1=>"east",2=>"south",_=>"west"}),
                _=>ToolsForLand[(int)brush]+" one step"
            };
            var p=target.GetValueOrDefault();
            var issue=target.HasValue ? town.LandIssue(p.x,p.y,brush,incline) : null;
            Label(x+7,y-136,356,28,issue ?? (target.HasValue ? hint+"  ·  Height "+town.Rise(p.x,p.y) : "Tap ground  ·  "+hint),16,true,Gold);
            for(int i=0;i<ToolsForLand.Length;i++)
                if(Button(x+8+i%3*119,y-104+i/3*50,115,ToolsForLand[i],(int)brush==i,size:16))
                {
                    brush=(Earthwork)i;
                    if(target.HasValue) MarkLand(p);
                    return;
                }
            bool ramp=brush==Earthwork.Ramp;
            if(Button(x+8,y,115,world.Sculpted ? "Try classic" : "Try sculpted",size:15))
            {
                world.ToggleRelief();
                world.Refresh(0,reduced);
                if(target.HasValue) MarkLand(p);
                return;
            }
            if(ramp && Button(x+127,y,74,"Turn",size:15))
            {
                incline=(incline+1)%4;
                if(target.HasValue) MarkLand(p);
                return;
            }
            if(Button(x+(ramp ? 205 : 127),y,ramp ? 76 : 154,"Apply",true,target.HasValue && issue==null,16))
                ApplyLand();
            if(Button(x+285,y,76,"Done",size:16)) Map();
        }
    }
}
