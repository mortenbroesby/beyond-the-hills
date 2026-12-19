namespace Hills
{
    public partial class Town
    {
        // Every quarry leads into the same seams. Rebuilding cannot replenish them.
        public int[] Veins = { 6, 12, 18 };
        public int Depth, MiningTicks, Ore, Iron;
        public bool HeadingUnderground;
        public int MiningDuration => Controlled >= 0 && Workers[Controlled].IronTool ? 30 : 60;

        public Site Entrance => Sites.Find(s => s.Kind == Kind.Quarry && s.Complete && !s.Suspended);

        public bool HeadToMine()
        {
            if (Controlled < 0 || Depth > 0) return false;
            Worker w = Workers[Controlled];
            Site gate = Entrance;
            if (w.Gear != Gear.Pickaxe || w.Task != Work.Manual || gate == null) return false;
            if (MoveTo(gate.X,gate.Z+1) != "") return false;
            HeadingUnderground = true;
            w.Status = "Walking to the quarry";
            return true;
        }

        bool AtEntrance(Worker w) => Sites.Exists(s => s.Kind == Kind.Quarry && s.Complete &&
            !s.Suspended && s.X == w.X && s.Z+1 == w.Z);

        void EnterMine(Worker w)
        {
            HeadingUnderground = false;
            if (!AtEntrance(w)) { w.Status = "Quarry closed"; return; }
            Depth = 1;
            w.Status = "Underground";
        }

        public bool Descend()
        {
            if (Depth < 1 || Depth >= Veins.Length || MiningTicks > 0) return false;
            Worker w = Workers[Controlled];
            if (w.Pack[(int)Good.Log] == 0) return false;
            w.Pack[(int)Good.Log]--;
            if (w.FreshLogs > 0) w.FreshLogs--;
            Depth++;
            return true;
        }

        public bool CanMine => Depth > 0 && MiningTicks == 0 && Veins[Depth-1] >= Depth &&
            Workers[Controlled].Gear == Gear.Pickaxe && Workers[Controlled].Packed + Depth <= PackSize;

        public bool MineOre()
        {
            if (!CanMine) return false;
            MiningTicks = MiningDuration;
            return true;
        }

        void StepMine(Worker w)
        {
            if (!AtEntrance(w)) { Surface(); return; }
            if (MiningTicks == 0 || --MiningTicks > 0) return;
            Veins[Depth-1] -= Depth;
            w.Ore += Depth;
        }

        public void Surface()
        {
            HeadingUnderground = false;
            if (Depth == 0) return;
            Workers[Controlled].Status = "Under your control";
            Depth = MiningTicks = 0;
        }

        public bool UnloadOre()
        {
            if (!AtHall || Workers[Controlled].Ore == 0) return false;
            Ore += Workers[Controlled].Ore;
            Workers[Controlled].Ore = 0;
            return true;
        }

        public bool Refine()
        {
            if (!AtHall || Ore < 2 || !Take(Good.Log,1)) return false;
            Ore -= 2;
            Iron++;
            return true;
        }

        public bool Upgrade()
        {
            if (!AtHall || Iron < 1) return false;
            Worker w = Workers[Controlled];
            if (w.Gear == Gear.None || w.IronTool) return false;
            Iron--;
            w.IronTool = true;
            return true;
        }
    }
}
