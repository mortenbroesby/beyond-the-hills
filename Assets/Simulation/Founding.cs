namespace Hills
{
    public partial class Town
    {
        public bool SoloJourney;
        public const int StartingGrain=3;
        public int CarriedGrain, CampGrain, PersonalFish, GrilledFish, Porridge, MealsEaten, Wakes;
        public bool TemporaryFire;
        public int FireX, FireZ;
        public bool HasStop => SoloJourney && (TemporaryFire || Sites.Count>0);
        public int StopX => SoloJourney && Sites.Count>0 ? Sites[0].X : FireX;
        public int StopZ => SoloJourney && Sites.Count>0 ? Sites[0].Z : FireZ;
        public bool NearFire => HasStop && GuidingHero && BuildingDistanceSquared(StopX,StopZ)<=BuildingReachSquared;
        public bool AtFire => NearFire && CanArrangePack;

        public bool SeekingHome => SoloJourney && Sites.Count==0;

        public static Town NewJourney(int seed=0,Difficulty mode=Difficulty.Normal)
        {
            if(mode is not (Difficulty.Easy or Difficulty.Normal))
                throw new System.ArgumentOutOfRangeException(nameof(mode));
            return new Town(seed) { Mode=mode, Snacks=2 };
        }

        // Start without creating any village, even for the first simulation tick.
        Town(int seed)
        {
            SoloJourney=true;
            CarriedGrain=StartingGrain;
            LayoutSeed=Cave.Seed=seed;
            // Leave the western founding shelf clear for the new hall.
            FindAt(-3,-3).Z=4;
            // Keep the two eastern forage patches on the dry floodplain.
            FindAt(12,3).X=16;
            FindAt(19,13).Z=9;
            Map=Valley.Meadow;
            DayTick=DaySeconds*20/4;
            var runa=new Worker { Name="Runa", Face=Worker.HeroFace, X=0, Z=1, Equipped=0 };
            runa.Slots[0]=new PackSlot { Tool=Gear.Axe, Count=1 };
            runa.Add(Good.Log);
            Workers.Add(runa);
            TakeControl(Player);
            OpenDay();
            // Show the open bank on arrival, leaving the far end to discover on foot.
            Reveal(-4,0,20);
            Reveal(11,10,7); // See the fork before choosing a crossing.
            // Follow only the lantern trail beyond the opening bank.
            // Rows 3–6 pass between both bands of seeded finds.
            for(int x=InnX;x<=-22;x++)
            {
                Reveal(x,InnZ-2,1);
                Reveal(x,InnZ-3,1);
            }
            Reveal(InnX-1,InnZ,3);
            Reveal(InnX,InnZ+2,2);
            SpaceWorkers(true);
        }

        public string CampIssue(int x,int z)
        {
            if(!SoloJourney || HasStop) return "Pack up before choosing another spot";
            if(!CanArrangePack) return "Stop walking to choose a site";
            if(!YardInBounds(x,z)) return "Choose ground inside the valley";
            if(BuildingDistanceSquared(x,z)>BuildingReachSquared) return "Walk closer to this spot";
            if(NearBridge(x,z)) return BridgeWarning;
            if(RiverStrip(x,z)) return "Move back from the water";
            if(!LevelYard(x,z)) return "Find level ground";
            var runa=Workers[Player];
            if(!ClearYard(x,z,0,Cell(Parent(Fine(runa.X)),Parent(Fine(runa.Z))),out bool blocked))
                return blocked ? "Leave a path to the entrance" : "Choose clear ground beside Runa";
            return "";
        }

        internal bool FinishCamp(int x,int z)
        {
            bool upgrading=TemporaryFire && AtFire && FireX==x && FireZ==z;
            if(!upgrading && CampIssue(x,z)!="") return false;
            RegisterSite(new Site { Kind=Kind.Hall, X=x, Z=z, Suspended=true, Status="Founding camp" });
            if(upgrading)
            {
                TemporaryFire=false;
                FireX=FireZ=0;
                MapRevision++;
            }
            else UnpackStop();
            return true;
        }

        internal bool FinishFire(int x,int z)
        {
            if(CampIssue(x,z)!="") return false;
            TemporaryFire=true;
            FireX=x;
            FireZ=z;
            UnpackStop();
            return true;
        }

        void UnpackStop()
        {
            CampGrain=CarriedGrain;
            CarriedGrain=0;
            MapRevision++;
        }

        public bool AtTent => AtFire && !SoloCabin && !TemporaryFire && !InvitationSent && !BuildingStop;
        public bool CanPackCamp => AtFire && !SoloCabin && !BuildingStop && !InvitationSent && (TemporaryFire || Workers[Player].Room(Good.Log)>0);

        public bool PackCamp()
        {
            if(!CanPackCamp || !TemporaryFire && !Workers[Player].Add(Good.Log)) return false;
            CarriedGrain=CampGrain;
            CampGrain=0;
            TemporaryFire=false;
            FireX=FireZ=0;
            // A portable shelter leaves no rubble or rebuild delay.
            Sites.Clear();
            MapRevision++;
            return true;
        }

        public bool CookFish()
        {
            if(!AtFire || PersonalFish<=0) return false;
            PersonalFish--;
            GrilledFish++;
            return true;
        }

        public bool CookPorridge()
        {
            if(!AtFire || CampGrain<=0) return false;
            CampGrain--;
            Porridge++;
            return true;
        }

        public bool EatFish() => EatServing(ref GrilledFish);
        public bool EatPorridge() => EatServing(ref Porridge);

        bool EatServing(ref int servings)
        {
            if(!OnFoot || KitchenTicks!=0 || servings<=0) return false;
            TakeServing(ref servings);
            return true;
        }

        void TakeServing(ref int servings)
        {
            servings--;
            EatInnMeal();
        }

        public bool SleepByFire()
        {
            if(!AtFire) return false;
            RestUntilMorning();
            Wakes++;
            return true;
        }

        bool ValidSupplies()
        {
            if(CarriedGrain<0 || CampGrain<0 || PersonalFish<0 || GrilledFish<0 ||
                Porridge<0 || MealsEaten<0 || Wakes<0 || Wakes>=Day) return false;
            int supplied=StartingGrain+(PartyArrived ? PartyGrain : 0);
            long grain=(long)CarriedGrain+CampGrain+Porridge;
            return (HasStop ? CarriedGrain : CampGrain)==0 &&
                grain<=supplied && grain+MealsEaten>=supplied;
        }

        public bool ValidOpening()
        {
            if(VillageStart && !FoundedVillage) return false;
            if(!ValidRunaCare() || !ValidInvitation() || !ValidMill() || !ValidInn()) return false;
            if(!SoloJourney)
            {
                if(TemporaryFire || Adults<1 || Sites.Count==0 || Sites[0].Kind!=Kind.Hall) return false;
                var hall=Sites[0];
                if(!FoundedVillage) return hall.X==0 && hall.Z==0;
                return Map==Valley.Meadow && Mode is Difficulty.Normal or Difficulty.Easy && !PackedSupper && Adults>=2 &&
                    Adventurer==Player && !hall.Suspended && YardInBounds(hall.X,hall.Z,Kind.Hall,hall.Facing) &&
                    Known(hall.X,hall.Z) && !RiverStrip(hall.X,hall.Z) && LevelYard(hall.X,hall.Z,Kind.Hall,hall.Facing) &&
                    CarriedGrain==0 && CampGrain==0 && PersonalFish==0 && GrilledFish>=0 &&
                    Porridge>=0 && Porridge<=StartingGrain+PartyGrain && MealsEaten>=0 && Wakes>=0 && Wakes<Day && ValidFoundingWork() && ValidFavour();
            }
            if(Map!=Valley.Meadow || Mode is not (Difficulty.Easy or Difficulty.Normal) || Workers.Count!=1 || !GuidingHero ||
                Villagers!=0 || Steward!=-1 || Priority!=0 || HaulPriority!=0 || HallReady || PackedSupper ||
                Workers[0].Task is not (Work.Manual or Work.Fishing) || Workers[0].SiteIndex!=-1 || Independent ||
                Tool!=PlotKind.Walk && !((Tool is PlotKind.Fell or PlotKind.Break) && HasTarget && PackHarvest) ||
                Tutorial!=Lesson.Off || Depth!=0 || Cave.Active && (SettlersComing || BuildingStop)) return false;
            if(!ValidFoundingWork() || !ValidFavour() || !ValidSupplies() || !TemporaryFire && (FireX!=0 || FireZ!=0)) return false;
            if(!HasStop) return true;
            if(TemporaryFire)
            {
                if(Sites.Count!=0) return false;
            }
            else if(!SoloCabin && (Sites.Count!=(InvitationSent && Sites.Count==2 && Sites[1].PersonalHome ? 2 : 1) ||
                Sites[0].Kind!=Kind.Hall || !Sites[0].Suspended || Sites[0].Progress!=0)) return false;
            Kind? kind=InvitationSent ? Kind.Hall : null;
            int facing=InvitationSent ? Sites[0].Facing : 0;
            return YardInBounds(StopX,StopZ,kind,facing) && Known(StopX,StopZ) && !RiverStrip(StopX,StopZ) &&
                LevelYard(StopX,StopZ,kind,facing) && !PlotIn(Yard(StopX,StopZ,kind,facing));
        }
    }
}
