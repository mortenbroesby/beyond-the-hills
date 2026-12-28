namespace Hills
{
    public enum StoneSeam { Plain, Highland, FarBank }
    public enum Ingot { Iron, Copper, Brass, Gold }

    public partial class Town
    {
        public const int RichCuts=8;
        public int HighlandCuts=RichCuts, FarBankCuts=RichCuts;

        public StoneSeam SeamAt(int x,int z) => FarBank(x,z) ? StoneSeam.FarBank :
            (OpenMeadow ? ValleyTerrain.Journey.Value.Rise(x,z) : Rise(x,z))>=3 ? StoneSeam.Highland : StoneSeam.Plain;

        public int CutsLeft(StoneSeam seam) => seam==StoneSeam.Highland ? HighlandCuts :
            seam==StoneSeam.FarBank ? FarBankCuts : 0;

        // Unimpeded walking time in simulation seconds, excluding work and loading.
        public float QuarryWalk(int x,int z,int facing)
        {
            if(Sites.Count==0) return -1;
            var routes=navigation ??= new RouteSearch();
            int door=Cell(GateX(x,facing),GateZ(z,facing)),hall=Cell(HomeX,HomeZ);
            var body=Body(x,z,facing);
            int outward=routes.Find(this,hall,door,null,false,body);
            if(outward<0) return -1;
            return (outward+routes.Find(this,door,hall,null,false,body))/20f;
        }

        bool CutSeam(Site quarry)
        {
            var seam=SeamAt(quarry.X,quarry.Z);
            if(CutsLeft(seam)<=0) return false;
            if(seam==StoneSeam.Highland) HighlandCuts--;
            else FarBankCuts--;
            return true;
        }

        // Every quarry leads into the same underground seams. Rebuilding cannot replenish them.
        public int[] Veins = { 6, 12, 18 };
        public int Depth, MiningTicks, Iron, CopperIngots;
        public Good MiningOre;
        public int GoldIngots, BrassIngots;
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
        public int MiningYield => MineYield(MiningOre);
        public int MineYield(Good ore)
        {
            if(Depth==0 || Controlled<0 || Workers[Controlled].Gear!=Gear.Pickaxe ||
                ore is not (Good.None or Good.Copper or Good.Zinc or Good.Gold) ||
                (ore==Good.Zinc && Depth<2) || (ore==Good.Gold && Depth<3)) return 0;
            Worker w=Workers[Controlled];
            int room=ore==Good.None ? w.OreRoom : w.Room(ore);
            int left=Veins[Depth-1];
            if(room<=0 || left<=0) return 0;
            if(room<Depth || left<Depth) return 1;
            return Depth+(w.Fitted==Fitting.Gold && room>Depth ? 1 : 0);
        }

        public bool CanMine => MiningTicks==0 && Depth>0 && MiningYield>=Depth;
        public bool CanChip => MiningTicks==0 && Depth>1 && MiningYield==1;

        public bool MineOre() => CanMine && StartMining(Good.None);
        public bool ChipOre() => CanChip && StartMining(Good.None);

        public bool StartMining(Good ore)
        {
            if(MiningTicks!=0 || MineYield(ore)==0) return false;
            MiningOre=ore;
            MiningTicks=MiningDuration;
            return true;
        }

        void StepMine(Worker w)
        {
            if(!AtEntrance(w)) { Surface(); return; }
            if(MiningTicks==0 || --MiningTicks>0) return;
            int amount=MiningYield;
            Good ore=MiningOre;
            MiningOre=Good.None;
            if(amount==0 || !(ore==Good.None ? w.AddOre(amount) : w.Add(ore,amount))) return;
            Veins[Depth-1]-=System.Math.Min(Depth,amount);
            w.Learn(Gear.Pickaxe);
        }

        public void Surface()
        {
            HeadingUnderground = false;
            if (Depth == 0) return;
            Workers[Controlled].Status = "Under your control";
            Depth = MiningTicks = 0;
            MiningOre=Good.None;
        }

        public static Good OreFor(Ingot metal) => metal switch
        {
            Ingot.Copper=>Good.Copper, Ingot.Gold=>Good.Gold, Ingot.Brass=>Good.Zinc, _=>Good.None
        };
        public int Bars(Ingot metal) => metal switch
        {
            Ingot.Copper=>CopperIngots, Ingot.Gold=>GoldIngots, Ingot.Brass=>BrassIngots, _=>Iron
        };

        public bool UnloadOre(Ingot metal=Ingot.Iron)
        {
            if(!AtHall) return false;
            Good ore=OreFor(metal);
            bool unloaded=false;
            var slots=Workers[Controlled].Slots;
            for(int i=0;i<slots.Length;i++)
                if(ore==Good.None ? slots[i].IsOre : slots[i].Good==ore) unloaded|=GiveSlot(i,true);
            return unloaded;
        }

        public int SmeltLimit(Ingot metal)
        {
            if(!AtHall || (uint)metal>(uint)Ingot.Gold) return 0;
            int available=Supply.Available(OreFor(metal));
            int batches=metal==Ingot.Brass ? System.Math.Min(CopperIngots,available) : available/2;
            return System.Math.Min(Available(Good.Log),batches);
        }

        public bool Refine(Ingot metal=Ingot.Iron,int amount=1)
        {
            if(amount<=0 || amount>SmeltLimit(metal)) return false;
            PaySmelt(metal,amount);
            FinishSmelt(metal,amount);
            return true;
        }

        void PaySmelt(Ingot metal,int amount)
        {
            Take(Good.Log,amount);
            Good ore=OreFor(metal);
            int units=metal==Ingot.Brass ? amount : 2*amount;
            Supply.Withdraw(ore,units);
            Today.Consume(Good.Log,amount);
            if(ore!=Good.None) Today.Consume(ore,units);
        }

        void FinishSmelt(Ingot metal,int amount)
        {
            switch(metal)
            {
                case Ingot.Brass: CopperIngots-=amount; BrassIngots+=amount; break;
                case Ingot.Gold: GoldIngots+=amount; break;
                case Ingot.Copper: CopperIngots+=amount; break;
                default: Iron+=amount; break;
            }
        }

        public bool CanFit(Fitting fit)
        {
            if(!AtHall) return false;
            Worker w=Workers[Controlled];
            return w.Fitted==Fitting.None && (fit==Fitting.Gold ? GoldIngots>0 && w.Gear==Gear.Pickaxe :
                fit==Fitting.Brass && BrassIngots>0 && w.Gear!=Gear.None && w.Gear!=Gear.Lantern);
        }

        public bool FitTool(Fitting fit)
        {
            if(!CanFit(fit)) return false;
            Worker w=Workers[Controlled];
            if(fit==Fitting.Gold) GoldIngots--;
            else BrassIngots--;
            w.Slots[w.Equipped].Fit=fit;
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
