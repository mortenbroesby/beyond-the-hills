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
                if(Town.Body(building.X,building.Z,building.Facing,building.Kind).Overlaps(Town.StepArea(cell.x,cell.y)))
                    return new Vector2Int(building.GateX,building.GateZ);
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
            Notice("Road laid");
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
                    "Mark a path between buildings.\nVillagers walk just as fast on grass.",16);
                if(Button(x+8,y+3,210,started ? "New start" : "Start at hall gate",true))
                {
                    if(started) RoadMode();
                    else { world.Focus(town.HomeX,town.HomeZ); RoadPoint(new Vector2Int(town.HomeX,town.HomeZ)); }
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
                int rise=town.Rise(b.x,b.y)-town.Rise(a.x,a.y);
                string grade=rise>0 ? "Uphill" : rise<0 ? "Downhill" : "Level";
                Label(x+8,y-57,224,24,$"{grade}  ·  {roadPlan.TripSeconds/SimulationClock.ClockRate:0.#}s at 1×",16,true);
                Label(x+8,y-33,354,28,"Decorative road  ·  Same walking speed",16,true,Gold);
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
