using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        Town.RoadPlan roadPlan;
        bool alternateBend;

        Vector2Int RoadGate(Vector2Int cell)
        {
            if(!town.Known(cell.x,cell.y)) return cell;
            // A carrier arrives at the front gate, never at the centre of a wall.
            foreach(var building in town.Sites)
                if(Town.Body(building.X,building.Z).Overlaps(Town.StepArea(cell.x,cell.y)))
                    return new Vector2Int(building.X,building.Z+1);
            return cell;
        }

        void RoadPoint(Vector2Int cell)
        {
            cell=RoadGate(cell);
            toast="";
            if(!roadStart.HasValue)
            {
                if(!town.CanRoad(cell.x,cell.y)) { Notice("Start on open ground or at a gate."); return; }
                roadStart=cell;
                world.Preview(cell.x,cell.y,Kind.Hall,true);
                return;
            }
            target=cell;
            RefreshRoad();
        }

        void RefreshRoad()
        {
            var a=roadStart.Value;
            var b=target.Value;
            roadPlan=town.PlanRoad(a.x,a.y,b.x,b.y,alternateBend);
            world.ShowRoad(roadPlan);
        }

        void LayRoad()
        {
            if(roadPlan==null || roadPlan.Issue!=null) return;
            var a=roadStart.Value;
            var b=target.Value;
            if(!town.BuildRoad(a.x,a.y,b.x,b.y,alternateBend))
            {
                RefreshRoad();
                return;
            }
            float savedTime=roadPlan.Before-roadPlan.After;
            Notice(savedTime>0 ? $"Road laid  ·  {savedTime:0.##}s faster per trip" : "Road laid  ·  Same fastest trip");
            Map();
        }

        void RoadPanel(float x,float y)
        {
            Card(x,y-94,370,150);
            Emblem(x+12,y-84,40,1);
            if(roadPlan==null)
            {
                bool started=roadStart.HasValue;
                Label(x+57,y-86,300,30,started ? "Choose your destination" : "Where should the road start?",18,true,Gold);
                Label(x+10,y-53,350,48,started ? "Tap open ground or a building’s gate.\nBranch off a road without closing a loop." :
                    "Connect gates to speed up deliveries.\nVillagers can still walk across grass.",16);
                if(Button(x+8,y+3,210,started ? "New start" : "Start at hall gate",true))
                {
                    if(started) RoadMode();
                    else { world.Focus(0,1); RoadPoint(new Vector2Int(0,1)); }
                }
                if(Button(x+222,y+3,140,"Cancel")) Map();
                return;
            }

            var a=roadStart.Value;
            var b=target.Value;
            bool bend=a.x!=b.x && a.y!=b.y;
            bool valid=roadPlan.Issue==null;
            int steps=Max(0,roadPlan.Cells.Count-1);
            Label(x+51,y-85,183,28,$"Road  ·  {steps} "+(steps==1 ? "step" : "steps"),17,true,Gold);
            if(Button(x+238,y-86,124,"New start",size:15)) { RoadMode(); return; }
            if(valid)
            {
                float gain=roadPlan.Before-roadPlan.After;
                Label(x+8,y-57,224,24,$"Trip  {roadPlan.Before:0.##}s  to  {roadPlan.After:0.##}s",16,true);
                int rise=town.Rise(b.x,b.y)-town.Rise(a.x,a.y);
                string grade=rise>0 ? "Uphill" : rise<0 ? "Downhill" : "This way";
                Label(x+8,y-33,354,28,gain>0 ? $"{grade}  ·  Save {gain:0.##}s" : "Already as fast by another route",16,true,Gold);
            }
            else Label(x+8,y-42,354,37,roadPlan.Issue,16,true,Cream);
            if(Button(x+8,y+3,bend ? 132 : 224,"Lay road",true,valid,17)) { LayRoad(); return; }
            if(bend && Button(x+143,y+3,103,"Flip bend",size:15))
            {
                alternateBend=!alternateBend;
                RefreshRoad();
            }
            if(Button(x+249,y+3,113,"Cancel",size:16)) Map();
        }
    }
}
