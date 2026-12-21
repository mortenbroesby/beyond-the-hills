namespace Hills
{
    public partial class Town
    {
        // Every quarry leads into the same seams. Rebuilding cannot replenish them.
        public int[] Veins = { 6, 12, 18 };
        public int Depth, MiningTicks, Iron;
        public int Ore { get => Supply.Available(Good.None); set => SetStock(Good.None,value); }
        public bool HeadingUnderground;
        public int MiningDuration => Controlled < 0 ? 60 :
            Workers[Controlled].WorkTicks(Gear.Pickaxe,Workers[Controlled].IronTool ? 30 : 60);

        public Site Entrance => Sites.Find(s => s.Kind == Kind.Quarry && s.Complete && !s.Suspended);

        public bool HeadToMine()
        {
            if (Controlled < 0 || Depth > 0) return false;
            Worker w = Workers[Controlled];
            Site gate = Entrance;
            if (w.Gear != Gear.Pickaxe || w.Task != Work.Manual || gate == null) return false;
            if (MoveTo(gate.GateX,gate.GateZ) != "") return false;
            HeadingUnderground = true;
            w.Status = "Walking to the quarry";
            return true;
        }

        bool AtEntrance(Worker w) => Sites.Exists(s => s.Kind == Kind.Quarry && s.Complete &&
            !s.Suspended && s.GateX == w.X && s.GateZ == w.Z);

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
            if (w.Spend(Good.Log,1)!=0) return false;
            Depth++;
            return true;
        }

        // Pack contents and seam stock stay fixed during a swing, including across saves.
        public int MiningYield
        {
            get
            {
                if (Depth == 0 || Controlled < 0 || Workers[Controlled].Gear != Gear.Pickaxe) return 0;
                int room = Workers[Controlled].OreRoom;
                int left = Veins[Depth-1];
                if (room <= 0 || left <= 0) return 0;
                return room >= Depth && left >= Depth ? Depth : 1;
            }
        }

        public bool CanMine => MiningTicks == 0 && Depth > 0 && MiningYield == Depth;
        public bool CanChip => MiningTicks == 0 && Depth > 1 && MiningYield == 1;

        public bool MineOre()
        {
            if (!CanMine) return false;
            MiningTicks = MiningDuration;
            return true;
        }

        public bool ChipOre()
        {
            if (!CanChip) return false;
            MiningTicks = MiningDuration;
            return true;
        }

        void StepMine(Worker w)
        {
            if (!AtEntrance(w)) { Surface(); return; }
            if (MiningTicks == 0 || --MiningTicks > 0) return;
            int amount = MiningYield;
            if (!w.AddOre(amount)) return;
            Veins[Depth-1] -= amount;
            w.Learn(Gear.Pickaxe);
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
            for(int i=0;i<PackSize;i++) if(Workers[Controlled].Slots[i].IsOre) GiveSlot(i,true);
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
            if (w.Gear == Gear.None || w.Gear==Gear.Lantern || w.IronTool) return false;
            Iron--;
            w.Slots[w.Equipped].Iron = true;
            return true;
        }
    }
}
