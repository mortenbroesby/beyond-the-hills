using System;

namespace Hills
{
    [Serializable]
    public sealed class GemMine
    {
        public const int Levels=6;
        public static readonly string[] GemNames={"Quartz","Amethyst","Garnet","Aquamarine","Emerald","Sapphire"};
        public static readonly int[] Prices={1,2,3,4,5,6};
        static readonly string[] Names={"Copper drift","Violet gallery","Garnet crossing","Gold workings","Greenstone hollow","Crystal chamber"};

        public int Seed,Level,Deepest,ExtractionTicks;
        public bool Active;
        public float X,Z=14;
        [NonSerialized] public float PreviousX,PreviousZ;
        public int[] MinedMasks=new int[Levels],Gems=new int[Levels];
        public int ClearedCovers;
        public int RootSecrets;
        public bool Learned(int gem) => (RootSecrets & (1<<gem))!=0;
        CaveTrail floor;
        public CaveTrail Floor
        {
            get
            {
                if(floor==null || floor.Level!=Level || floor.Seed!=Seed) floor=new CaveTrail(Seed,Level);
                return floor;
            }
        }
        public string Name => Names[Level];
        public bool Ready => Active && ExtractionTicks==0;
        public bool Mined(int index) => (MinedMasks[Level]&(1<<index))!=0;
        // The worked gemstone seams are the journal record, independent of sales.
        public bool Found(int gem) => (MinedMasks[gem]&3)!=0;
        public int FoundCount
        {
            get
            {
                int count=0;
                for(int i=0;i<Levels;i++) if(Found(i)) count++;
                return count;
            }
        }

        bool Near(int x,int z) => (X-x)*(X-x)+(Z-z)*(Z-z)<=4;
        public bool AtShop => Active && Near(CaveTrail.DoorX,CaveTrail.DoorZ);
        public bool CanVisitShop => Ready && AtShop && FoundCount>0;
        public bool AtArrival => X==Floor.UpX && Z==Floor.UpZ-1;
        public bool NearDown => Floor.HasDown && Near(Floor.DownX,Floor.DownZ);
        public bool Covered => Floor.Hidden && (ClearedCovers&(1<<Level))==0;
        public int Outcrop
        {
            get
            {
                var deposits=Floor.Deposits;
                for(int i=0;i<deposits.Length;i++)
                    if(!Mined(i) && Near(deposits[i].x,deposits[i].z)) return i;
                return -1;
            }
        }
        public Good VeinOre => Outcrop<0 ? Good.None : Floor.Deposits[Outcrop].ore;
        public int VeinGem => Outcrop<0 ? -1 : Floor.Deposits[Outcrop].gem;

        internal void Arrive(int level)
        {
            Level=level;
            Deepest=Math.Max(level,Deepest);
            PreviousX=X=Floor.UpX;
            PreviousZ=Z=Floor.UpZ-1;
        }

        public bool Open(float x,float z) => Floor.Open(x,z,MinedMasks[Level]);

        internal void Step(float dx,float dz)
        {
            PreviousX=X; PreviousZ=Z;
            if(dx==0 && dz==0) return;
            ExtractionTicks=0;
            dx*=.15f; dz*=.15f;
            if(Open(X+dx,Z+dz)) { X+=dx; Z+=dz; }
            else if(dx!=0 && Open(X+dx,Z)) X+=dx;
            else if(dz!=0 && Open(X,Z+dz)) Z+=dz;
        }

        internal bool Valid()
        {
            if((uint)RootSecrets>=1<<Levels || (uint)Deepest>=Levels || (uint)Level>Deepest || MinedMasks?.Length!=Levels || Gems?.Length!=Levels ||
               (uint)ClearedCovers>=1<<Levels || ExtractionTicks<0 || !Open(X,Z)) return false;
            for(int i=0;i<Levels;i++)
            {
                int mask=MinedMasks[i];
                bool cleared=(ClearedCovers&(1<<i))!=0;
                if(i>Deepest && (mask!=0 || cleared)) return false;
                int collected=(mask&1)+((mask>>1)&1);
                if((Learned(i) && collected==0) || (uint)Gems[i]>collected) return false;
                if(i>Deepest) continue;
                var level=i==Level ? Floor : new CaveTrail(Seed,i);
                if((uint)mask>=1<<level.Deposits.Length || cleared && !level.Hidden ||
                    i<Deepest && level.Hidden && !cleared) return false;
            }
            return true;
        }
    }

    public partial class Town
    {
        public GemMine Cave=new GemMine();

        // A scout must finish her journey. Taking control mid-trip would recall her.
        public bool CanGuideRunaToLandmark => !Cave.Active && !SettlersComing && !BuildingStop && Adventurer>=0 &&
            (GuidingHero ? CanArrangePack : Controlled<0 && Workers[Adventurer].Task==Work.Standby && Eligible(Workers[Adventurer]));

        public string WalkToDungeon()
        {
            if(!CanGuideRunaToLandmark) return "Runa is busy";
            var arch=SecretAt(Secret.Ruins);
            if(!GuidingHero && !TakeControl(Adventurer)) return "Runa is busy";
            return MoveTo(arch.X,arch.Z+1);
        }

        public bool EnterCave()
        {
            if(!CanGuideRunaToLandmark || !GuidingHero || !AtSecret(Secret.Ruins)) return false;
            Cave.Arrive(0);
            Cave.Active=true;
            return true;
        }
        public bool DescendMine()
        {
            if(!Cave.Ready || !Cave.NearDown || Cave.Covered) return false;
            Cave.Arrive(Cave.Level+1);
            return true;
        }
        public void LeaveCave()
        {
            if(!Cave.Active) return;
            Cave.ExtractionTicks=0;
            Cave.Active=false;
            var runa=Workers[Adventurer];
            runa.X=Sites.Count>0 ? HomeX : HasStop ? StopX : 0;
            runa.Z=Sites.Count>0 ? HomeZ : HasStop ? StopZ+1 : 1;
            runa.ClearPreviousFoot();
        }

        public int CaveYield
        {
            get
            {
                if(!Cave.Active || !GuidingHero) return 0;
                // A borrowed hand pick can uncover shafts and loose crystals.
                // Only an equipped pickaxe can extract metal into the pack.
                if(Cave.Covered && Cave.NearDown || Cave.VeinGem>=0) return 1;
                var w=Workers[Adventurer];
                var ore=Cave.VeinOre;
                if(ore==Good.None || w.Gear!=Gear.Pickaxe || w.Room(ore)<2) return 0;
                return w.Fitted==Fitting.Gold && w.Room(ore)>=3 ? 3 : 2;
            }
        }

        public bool MineCaveOre()
        {
            if(!Cave.Ready || CaveYield==0) return false;
            Cave.ExtractionTicks=MiningDuration;
            return true;
        }
        void StepCave(float x,float z)
        {
            Cave.Step(x,z);
            if(Cave.ExtractionTicks==0) return;
            int count=CaveYield;
            if(count==0) { Cave.ExtractionTicks=0; return; }
            if(--Cave.ExtractionTicks!=0) return;
            if(Cave.NearDown && Cave.Covered)
            {
                Cave.ClearedCovers|=1<<Cave.Level;
                return;
            }
            var w=Workers[Adventurer];
            int index=Cave.Outcrop;
            var seam=Cave.Floor.Deposits[index];
            if(seam.gem>=0) Cave.Gems[seam.gem]++;
            else if(!w.Add(seam.ore,count)) return;
            Cave.MinedMasks[Cave.Level]|=1<<index;
            if(w.Gear==Gear.Pickaxe) w.Learn(Gear.Pickaxe);
        }

        public bool CanSellGem(int gem) => (uint)gem<GemMine.Levels && Cave.Gems[gem]>0 &&
            !Cave.Active && GuidingHero && AtPost && Coins<=int.MaxValue-GemMine.Prices[gem];

        public bool SellGem(int gem)
        {
            if(!CanSellGem(gem)) return false;
            Cave.Gems[gem]--;
            Coins+=GemMine.Prices[gem];
            return true;
        }

        public static Crop RootCrop(int gem) => gem switch {
            0=>Crop.Turnip, 1=>Crop.Flax, 2=>Crop.Carrot, 3=>Crop.Herbs,
            4=>Crop.Potato, 5=>Crop.Barley, _=>Crop.None
        };

        public bool RootStart(Crop crop)
        {
            if(!GuidingHero || crop==Crop.None) return false;
            for(int i=0;i<GemMine.Levels;i++)
                if(Cave.Learned(i) && RootCrop(i)==crop) return true;
            return false;
        }

        static readonly int[] SecretPrices={3,6,10,15,21,28};
        public int RootPrice(int gem) => Cave.Learned(gem) ? GemMine.Prices[gem] : SecretPrices[gem];

        public bool CanBuyRootSeeds(int gem) => (uint)gem<GemMine.Levels && Cave.CanVisitShop && GuidingHero &&
            Cave.Found(gem) && Coins>=RootPrice(gem) && Seeds(RootCrop(gem))<=int.MaxValue-3;

        public bool BuyRootSeeds(int gem)
        {
            if(!CanBuyRootSeeds(gem)) return false;
            Coins-=RootPrice(gem);
            Cave.RootSecrets|=1<<gem;
            if(RootCrop(gem).Grain()) GrainSeeds+=3;
            else MixedSeeds+=3;
            return true;
        }

        public bool ValidCave() => Cave!=null && Cave.Seed==LayoutSeed && Cave.Valid() &&
            (!Cave.Active || GuidingHero && AtSecret(Secret.Ruins)) &&
            (Cave.ExtractionTicks==0 || CaveYield>0 && Cave.ExtractionTicks<=MiningDuration);
    }
}
