using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        Grade grade;
        int radius;

        static string TileHeight(int level) => (level*Town.LevelHeight).ToString("0.#");

        void EarthMode()
        {
            Map();
            Deselect();
            tool=Tool.Earth;
            grade=Grade.Raise;
            radius=1;
        }

        void PreviewEarth()
        {
            if(target is not Vector2Int p) return;
            var area=Town.Brush(p.x,p.y,radius);
            int level=grade==Grade.Fill ? town.FillHeight(area) : town.Rise(p.x,p.y);
            world.PreviewGrade(area,grade,level,town.GradeIssue(area,grade,level,out _)=="");
        }

        void EarthPanel(float x,float y)
        {
            Card(x,y-190,370,246);
            var p=target.GetValueOrDefault();
            var area=Town.Brush(p.x,p.y,radius);
            int level=grade==Grade.Fill ? town.FillHeight(area) : town.Rise(p.x,p.y);
            int amount=0;
            string issue=!town.CanGrade ? "Pause the mayor’s plans to shape land" :
                !target.HasValue ? "Tap open land to preview the slope" : town.GradeIssue(area,grade,level,out amount);
            int next=town.ProposedHeight(p.x,p.y,grade,level,area);
            Label(x+4,y-190,362,34,issue!="" ? issue : grade==Grade.Ledge ?
                "Shelf · +1 tile with a ramp" : grade==Grade.Level ?
                $"Centre height in tiles · {TileHeight(level)}" : $"Height in tiles · {TileHeight(town.Rise(p.x,p.y))} → {TileHeight(next)}",16,true,Gold);
            for(int i=0;i<5;i++)
            {
                float width=i<3 ? 121 : 181;
                if(Button(x+6+width*(i%3),y-(i<3 ? 151 : 99),width-5,((Grade)i).ToString(),grade==(Grade)i,true,16))
                {
                    grade=(Grade)i;
                    if((grade==Grade.Level || grade==Grade.Ledge) && radius==0) radius=1;
                    PreviewEarth();
                    return;
                }
            }
            for(int i=0;i<3;i++)
            {
                int side=2*i+1;
                if(Button(x+6+121*i,y-48,116,$"{side} × {side}",radius==i,grade!=Grade.Level && grade!=Grade.Ledge || i>0,16))
                {
                    radius=i;
                    PreviewEarth();
                    return;
                }
            }
            if(Button(x+6,y+4,226,"Apply",true,issue=="" && amount>0))
            {
                world.HidePreview();
                if(town.Shape(area,grade,level)) Save();
                target=null;
                return;
            }
            if(Button(x+238,y+4,126,target.HasValue ? "Cancel" : "Done")) Map();
        }

        void LevelPanel(float x,float y,Vector2Int p)
        {
            var area=Town.Yard(p.x,p.y,blueprint,planFacing);
            int level=town.Rise(p.x,p.y);
            Card(x,y-80,370,136);
            Label(x+6,y-78,358,37,$"Level {area.Width/2} × {area.Height/2} · height in tiles {TileHeight(level)}",18,true,Gold);
            Label(x+6,y-44,358,40,"Shape the ground, then confirm construction.",15);
            if(Button(x+6,y+4,148,"Level site",true))
            {
                world.HidePreview();
                if(town.Shape(area,Grade.Level,level)) Save();
                PreviewPlan(p);
                return;
            }
            if(Button(x+160,y+4,110,"Rotate",size:16)) RotatePlan();
            if(Button(x+276,y+4,88,"Cancel",size:16)) Map();
        }
    }
}
