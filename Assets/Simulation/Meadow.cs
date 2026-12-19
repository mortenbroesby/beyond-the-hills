using System;
using System.Collections.Generic;

namespace Hills
{
    public enum PlotKind { Walk, Plant, Harvest, Flowers, Fence, Clear }

    [Serializable]
    public class Plot
    {
        public int GX, GZ;
        public PlotKind Kind;
        public float Growth;
        public bool Ripe;
        public int Age;
    }

    public partial class Town
    {
        public List<Plot> Plots = new List<Plot>();
        public int Controlled = -1;
        public int TargetGX, TargetGZ;
        public PlotKind Tool;
        public bool HasTarget;

        void GrowPlots()
        {
            const int duration = 30 * 20;
            foreach (Plot p in Plots)
            {
                if (p.Kind != PlotKind.Plant || p.Ripe) continue;
                p.Growth = ++p.Age / (float)duration;
                if (p.Age == duration)
                {
                    p.Ripe = true;
                }
            }
        }

        public bool TakeControl(int index)
        {
            if (index < 0 || index >= Workers.Count) return false;
            if (Controlled == index) return true;
            ReleaseControl();
            Controlled = index;
            Worker w = Workers[index];
            // Leave a salvager's pickup intact. Finish custody before accepting a new task.
            if (w.Task == Work.Recover) return true;
            w.GoHome();
            if (w.Cargo == Good.None) BeginManual(w);
            return true;
        }

        static void BeginManual(Worker w)
        {
            w.Task = Work.Manual;
            w.Status = "Under your control";
            w.Revision = -1;
        }

        public void ReleaseControl()
        {
            if (Controlled < 0) return;
            Worker w = Workers[Controlled];
            if (w.Task == Work.Manual) w.GoHome();
            Controlled = -1;
            HasTarget = false;
        }

        public string MoveTo(int x, int z)
        {
            if (!Inside(x, z)) return "Choose land or the bridge";
            return Tend(Fine(x), Fine(z), PlotKind.Walk);
        }

        string Obstacle(int gx, int gz, PlotKind tool, Plot plot)
        {
            int x = Parent(gx), z = Parent(gz);
            if (!Inside(x, z)) return "Choose land or the bridge";
            if (SiteIn(StepArea(x, z), false)) return "Choose ground beside the building";
            if (tool == PlotKind.Walk) return null;
            if (!GardenGround(x,z)) return "Keep building yards, roads and the bridge clear";
            if (tool == PlotKind.Clear) return plot == null ? "Already clear" : null;
            if (tool == PlotKind.Harvest)
            {
                if (plot == null || plot.Kind != PlotKind.Plant) return "Choose a grain crop";
                return plot.Ripe ? null : "Grain is still growing";
            }
            if (tool != PlotKind.Plant && tool != PlotKind.Flowers && tool != PlotKind.Fence) return "Choose a tool";
            return plot == null ? null : "Clear this spot first";
        }

        public string Tend(int gx, int gz, PlotKind tool)
        {
            if (Controlled < 0) return "Take control of a villager first";
            Plot p = Plots.Find(plot => plot.GX == gx && plot.GZ == gz);
            string reason = Obstacle(gx, gz, tool, p);
            if (reason != null) return reason;
            TargetGX = gx;
            TargetGZ = gz;
            Tool = tool;
            HasTarget = true;
            Worker w = Workers[Controlled];
            if (w.Task != Work.Manual) return "Returning goods first";
            w.Revision = -1;
            w.Status = tool == PlotKind.Walk ? "Walking" : "Approaching plot";
            return "";
        }

        void StepControl(Worker w)
        {
            if (!HasTarget)
            {
                // Finish a step interrupted during takeover, then wait on the cell.
                if (w.Steps > 0) Walk(w, CellX(w.Path[w.Cursor]), CellZ(w.Path[w.Cursor]));
                return;
            }
            int x = Parent(TargetGX), z = Parent(TargetGZ);
            if (!Walk(w, x, z))
            {
                if (w.Steps == 0 && w.Path.Count == 0)
                {
                    HasTarget = false;
                    w.Status = "Route blocked";
                }
                return;
            }
            HasTarget = false;
            Plot p = Plots.Find(plot => plot.GX == TargetGX && plot.GZ == TargetGZ);
            string reason = Obstacle(TargetGX, TargetGZ, Tool, p);
            if (reason != null) { w.Status = reason; return; }
            if (Tool == PlotKind.Walk) { w.Status = "Under your control"; return; }
            if (Tool == PlotKind.Harvest)
            {
                Plots.Remove(p);
                w.Cargo = Good.Grain;
                w.GoHome();
            }
            else if (Tool == PlotKind.Clear)
            {
                Plots.Remove(p);
                w.Status = "Cleared";
            }
            else
            {
                Plots.Add(new Plot { GX = TargetGX, GZ = TargetGZ, Kind = Tool });
                w.Status = Tool == PlotKind.Plant ? "Grain planted" : "Placed " + Tool;
            }
        }
    }
}
