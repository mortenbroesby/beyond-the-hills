namespace Hills
{
    public partial class Town
    {
        // Every quarry leads into the same seams. Rebuilding cannot replenish them.
        public int[] Veins = { 6, 12, 18 };
        public int Depth, MiningTicks, Iron, CopperIngots;
        public bool MiningCopper;
        public int Ore { get => Supply.Available(Good.None); set => SetStock(Good.None,value); }
        public bool HeadingUnderground;
        public int MiningDuration => Controlled < 0 ? 60 :
            Workers[Controlled].WorkTicks(Gear.Pickaxe,Workers[Controlled].PickTicks(60));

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
        public int MiningYield => MineYield(MiningCopper);
        public int CopperYield => MineYield(true);
        int MineYield(bool copper)
        {
            if (Depth == 0 || Controlled < 0 || Workers[Controlled].Gear != Gear.Pickaxe) return 0;
            int room = copper ? Workers[Controlled].Room(Good.Copper) : Workers[Controlled].OreRoom;
            int left = Veins[Depth-1];
            if (room <= 0 || left <= 0) return 0;
            return room >= Depth && left >= Depth ? Depth : 1;
        }

        public bool MineCopper()
        {
            if(MiningTicks!=0 || CopperYield==0) return false;
            MiningCopper=true;
            MiningTicks=MiningDuration;
            return true;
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
            bool copper=MiningCopper;
            MiningCopper=false;
            if (amount==0 || !(copper ? w.Add(Good.Copper,amount) : w.AddOre(amount))) return;
            Veins[Depth-1] -= amount;
            w.Learn(Gear.Pickaxe);
        }

        public void Surface()
        {
            HeadingUnderground = false;
            if (Depth == 0) return;
            Workers[Controlled].Status = "Under your control";
            Depth = MiningTicks = 0;
            MiningCopper=false;
        }

        public bool UnloadOre(bool copper=false)
        {
            if(!AtHall) return false;
            bool unloaded=false;
            var slots=Workers[Controlled].Slots;
            for(int i=0;i<slots.Length;i++)
                if(copper ? slots[i].Good==Good.Copper : slots[i].IsOre) unloaded|=GiveSlot(i,true);
            return unloaded;
        }

        public int SmeltLimit(bool copper) => !AtHall ? 0 : System.Math.Min(
            Available(Good.Log), (copper ? Available(Good.Copper) : Ore)/2);

        public bool Refine(bool copper=false,int amount=1)
        {
            if(amount<=0 || amount>SmeltLimit(copper)) return false;
            Take(Good.Log,amount);
            Today.Consume(Good.Log,amount);
            if(copper) Today.Consume(Good.Copper,2*amount);
            Supply.Withdraw(copper ? Good.Copper : Good.None,2*amount);
            if(copper) CopperIngots+=amount;
            else Iron+=amount;
            return true;
        }

        public bool CanUpgradeCopper => AtHall && CopperIngots>0 &&
            Workers[Controlled].Gear==Gear.Pickaxe && !Workers[Controlled].IronTool && !Workers[Controlled].CopperTool;

        public bool UpgradeCopper()
        {
            if(!CanUpgradeCopper) return false;
            CopperIngots--;
            Worker w=Workers[Controlled];
            w.Slots[w.Equipped].Copper=true;
            return true;
        }

        public bool Upgrade()
        {
            if (!AtHall || Iron < 1) return false;
            Worker w = Workers[Controlled];
            if (w.Gear == Gear.None || w.Gear==Gear.Lantern || w.IronTool) return false;
            Iron--;
            if(w.CopperTool)
            {
                CopperIngots++;
                w.Slots[w.Equipped].Copper=false;
            }
            w.Slots[w.Equipped].Iron = true;
            return true;
        }
    }
}
