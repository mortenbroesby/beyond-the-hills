using System;
using System.Collections.Generic;

namespace Hills
{
    [Serializable]
    public sealed class WildFind
    {
        public int X, Z;

        // Longer walks yield more grain.
        public int GrainSeeds => 2 + Math.Min(6,(Math.Abs(X) + Math.Abs(Z)) / 10);
        public int FirSeeds => 1;
    }

    public enum Secret { Rune, Cabin, Chest, Ruins, Orchard, Falls, Lookout, HerbWood, Netters, Ford, Abbey, Snowstead }
    public enum HerbChoice { None, Seeds, Study }
    public enum RuinOutcome { Open, Bread, Empty, Compass }
    public readonly struct Clue
    {
        public readonly Secret Kind;
        public readonly int X,Z,Amount;
        public readonly Good Loot;
        public Clue(Secret kind,int x,int z,Good loot,int amount)
        {
            Kind=kind; X=x; Z=z; Loot=loot; Amount=amount;
        }
        // The two cottages and central tavern share one open frontage.
        public GridFootprint SnowRow(bool frontage) => new GridFootprint(
            (X-3)*Town.Subdivisions,(Z-1)*Town.Subdivisions,7*Town.Subdivisions,(frontage ? 3 : 2)*Town.Subdivisions);
        public GridFootprint Body => Kind==Secret.Snowstead ? SnowRow(false) : Kind is Secret.Cabin or Secret.Ruins or Secret.Orchard or Secret.Falls or Secret.Lookout or Secret.HerbWood or Secret.Netters or Secret.Abbey ? Town.Body(X,Z) : Town.StepArea(X,Z);
    }

    public enum RuneGift { None, Cache, Sight }

    public partial class Town
    {
        public const int MaxLeads=12;
        public const int AbbeyX=-27,AbbeyZ=-33;
        public int LeadCount => OpenMeadow ? MaxLeads : 4;
        public bool AppleSeedling,SilverFly,LookoutSurveyed,ToolSalvaged;
        public RuinOutcome Ruin;
        public bool HasCompass => Ruin==RuinOutcome.Compass;
        // A separate roll keeps the wager stable if placement needs another attempt.
        RuinOutcome Vault => new Random(LayoutSeed ^ (int)Map*7919 ^ 173).Next(2)==0 ?
            RuinOutcome.Compass : RuinOutcome.Empty;
        public bool ValidRuin() => Ruin==RuinOutcome.Open ||
            (Adventurer>=0 && (Ruin==RuinOutcome.Bread || Ruin==Vault));

        public bool ExploreRuins(bool risk)
        {
            if(!GuidingHero || Ruin!=RuinOutcome.Open || !AtSecret(Secret.Ruins)) return false;
            if(!risk && !Workers[Controlled].Add(Good.Bread,2)) return false;
            Ruin=risk ? Vault : RuinOutcome.Bread;
            return true;
        }

        public HerbChoice HerbLesson;
        public int HerbDay;
        public Season HerbSeason => SeasonOn(HerbDay);
        public bool ChooseHerbs(HerbChoice choice)
        {
            if(!OnFoot || !AtSecret(Secret.HerbWood) || HerbLesson!=HerbChoice.None ||
                choice is not (HerbChoice.Seeds or HerbChoice.Study)) return false;
            if(choice==HerbChoice.Seeds)
            {
                if(MixedSeeds>int.MaxValue-3) return false;
                MixedSeeds+=3;
            }
            HerbLesson=choice;
            HerbDay=Day;
            return true;
        }

        public RuneGift Rune;
        public int RuneDay;
        public Season RuneSeason => SeasonOn(RuneDay);

        public (int days,Weather weather)? CircleReading()
        {
            if(!OpenMeadow || !AtRune) return null;
            for(int offset=1;offset<=7;offset++)
            {
                var weather=WeatherOn(Day+offset);
                if(weather!=Weather.Clear) return (offset,weather);
            }
            return (0,Weather.Clear);
        }
        public bool CabinSearched,TreasureTaken;
        Clue[] leads;
        int trailSeed;
        Valley trailMap;

        // Separate random stream. The three bands stay on the home bank, outside
        // opening sight and away from every authored landmark, even before a bridge.
        public Clue Lead(int index)
        {
            if(leads!=null && leads.Length==LeadCount && trailSeed==LayoutSeed && trailMap==Map) return leads[index];
            trailSeed=LayoutSeed;
            trailMap=Map;
            var random=new Random(LayoutSeed ^ ((int)Map+1)*7919);
            var kinds=new[]{Secret.Rune,Secret.Cabin,Secret.Chest};
            var goods=new[]{Good.Bread,Good.Grain,Good.Plank,Good.Stone};
            leads=new Clue[LeadCount];
            for(int i=0;i<LeadCount;i++)
            {
                if(i==11)
                {
                    leads[i]=new Clue(Secret.Snowstead,-24,32,Good.None,0);
                    continue;
                }
                if(i==10)
                {
                    leads[i]=new Clue(Secret.Abbey,AbbeyX,AbbeyZ,Good.None,0);
                    continue;
                }
                if(i==9)
                {
                    leads[i]=new Clue(Secret.Ford,RiverX(FordRow)-DeckReach(FordRow),FordRow-1,Good.None,0);
                    continue;
                }
                if(i==8)
                {
                    leads[i]=new Clue(Secret.Netters,NettersX,NettersZ,Good.None,0);
                    continue;
                }
                if(i>=4)
                {
                    var landmark=i switch {
                        4 => (Secret.Orchard,24,18),
                        5 => (Secret.Falls,34,24),
                        6 => (Secret.Lookout,46,19),
                        _ => (Secret.HerbWood,38,-19)
                    };
                    int lx=-Math.Sign(CrossingX)*(landmark.Item2+random.Next(-1,2));
                    int lz=landmark.Item3+random.Next(-1,2);
                    leads[i]=new Clue(landmark.Item1,lx,lz,Good.None,0);
                    continue;
                }
                // Shuffle the first three only. The ruins occupy the outer band.
                bool outer=i==kinds.Length;
                if(!outer)
                {
                    int j=random.Next(i,kinds.Length);
                    (kinds[i],kinds[j])=(kinds[j],kinds[i]);
                }
                var kind=outer ? Secret.Ruins : kinds[i];
                int x=0,z=0,best=int.MaxValue;
                for(int attempt=0;attempt<24 && best>0;attempt++)
                {
                    int col=-Math.Sign(CrossingX)*(outer ? random.Next(39,51) : random.Next(21,32));
                    int row=outer ? random.Next(-8,13) : (i-1)*9+random.Next(-2,3);
                    int low=Rise(col,row),high=low;
                    if(kind is Secret.Cabin or Secret.Ruins)
                        for(int dz=-1;dz<=1;dz++)
                            for(int dx=-1;dx<=1;dx++)
                            {
                                int height=Rise(col+dx,row+dz);
                                low=Math.Min(low,height);
                                high=Math.Max(high,height);
                            }
                    if(high-low>=best) continue;
                    x=col; z=row; best=high-low;
                }
                var loot=outer ? Good.Bread : kind==Secret.Rune ? Good.Stone : goods[random.Next(goods.Length)];
                leads[i]=new Clue(kind,x,z,loot,outer ? 2 : loot==Good.Grain ? 3 : 1);
            }
            return leads[index];
        }

        public Clue SecretAt(Secret kind)
        {
            for(int i=0;i<LeadCount;i++) if(Lead(i).Kind==kind) return leads[i];
            throw new ArgumentOutOfRangeException(nameof(kind));
        }

        public bool ClaimedSecret(Secret kind) => kind switch {
            Secret.Rune => Rune!=RuneGift.None, Secret.Cabin => CabinSearched,
            Secret.Ruins => Ruin!=RuinOutcome.Open, Secret.Chest => TreasureTaken,
            Secret.Orchard => AppleSeedling, Secret.Falls => SilverFly,
            Secret.Lookout => LookoutSurveyed, Secret.HerbWood => HerbLesson!=HerbChoice.None,
            Secret.Snowstead => SnowGift!=SnowOffer.None,
            Secret.Abbey => AbbeyGift!=AbbeyOffer.None,
            Secret.Netters => NetGift!=NetOffer.None, Secret.Ford => Ford!=FordChoice.None, _ => false
        };

        public bool Discover(Secret kind)
        {
            if(!OpenMeadow || (uint)kind>=MaxLeads || !CanArrangePack || !AtSecret(kind)) return false;
            if(kind==Secret.Chest && TreasureTaken && !ToolSalvaged)
            {
                var slots=Workers[Controlled].Slots;
                int index=Array.FindIndex(slots,s=>s.Empty);
                if(index<0) return false;
                slots[index]=new PackSlot {Tool=Gear.Hammer,Fit=Fitting.Brass,Count=1};
                ToolSalvaged=true;
                return true;
            }
            if(ClaimedSecret(kind)) return false;
            switch(kind)
            {
                case Secret.Orchard: AppleSeedling=true; break;
                case Secret.Falls: SilverFly=true; break;
                case Secret.Lookout:
                    var end=PassEnd();
                    Reveal(end.x,end.z,15);
                    LookoutSurveyed=true;
                    break;
                default: return false;
            }
            return true;
        }
        public int RuneX => SecretAt(Secret.Rune).X;
        public int RuneZ => SecretAt(Secret.Rune).Z;
        public bool AtRune => AtSecret(Secret.Rune);
        public bool AtSecret(Secret kind)
        {
            if(!CanArrangePack) return false;
            var clue=SecretAt(kind);
            var w=Workers[Controlled];
            if(!Known(clue.X,clue.Z)) return false;
            return kind switch
            {
                Secret.Snowstead => BuildingDistanceSquared(Math.Clamp(Parent(Fine(w.X)),clue.X-3,clue.X+3),clue.Z)<=BuildingReachSquared,
                Secret.Ruins => Parent(Fine(w.X))==clue.X && Parent(Fine(w.Z))==clue.Z+1,
                Secret.Cabin or Secret.Orchard or Secret.Falls or Secret.Lookout or Secret.HerbWood or Secret.Netters or Secret.Abbey => BuildingDistanceSquared(clue.X,clue.Z)<=BuildingReachSquared,
                _ => Math.Abs(w.X-clue.X)+Math.Abs(w.Z-clue.Z)<=1.1f
            };
        }

        public RoomVisit EnterRuin() => AtSecret(Secret.Cabin) ? new RoomVisit(this) : null;

        public bool SearchSecret(Secret kind,RoomVisit room)
        {
            if(kind!=Secret.Cabin && kind!=Secret.Chest || !AtSecret(kind) || ClaimedSecret(kind)) return false;
            if(kind==Secret.Cabin ? room?.Ruin!=this : room!=null) return false;
            var clue=SecretAt(kind);
            if(!Workers[Controlled].Add(clue.Loot,clue.Amount)) return false;
            if(kind==Secret.Cabin) CabinSearched=true;
            else TreasureTaken=true;
            return true;
        }

        public int LanternCount()
        {
            int count=0;
            foreach(var w in Workers)
            {
                foreach(var slot in w.Slots) if(slot.Tool==Gear.Lantern) count++;
                foreach(var slot in w.Chest) if(slot.Tool==Gear.Lantern) count++;
            }
            foreach(var r in Recoveries) if(r.Freight.Tool==Gear.Lantern) count++;
            foreach(var w in Workers) if(w.Freight.Tool==Gear.Lantern) count++;
            foreach(var site in Sites)
                foreach(var chest in site.Chests)
                    foreach(var slot in chest.Slots) if(slot.Tool==Gear.Lantern) count++;
            return count;
        }

        public bool TakeLantern(RoomVisit room)
        {
            if(room?.Ruin!=this || !CabinSearched || !AtSecret(Secret.Cabin) || LanternCount()!=0) return false;
            var w=Workers[Controlled];
            int index=Array.FindIndex(w.Slots,s=>s.Empty);
            if(index<0) return false;
            w.Slots[index]=new PackSlot {Tool=Gear.Lantern,Count=1};
            w.Selected=index;
            return true;
        }

        public bool PutAwayLantern()
        {
            if(!CanArrangePack || Workers[Controlled].Gear!=Gear.Lantern) return false;
            Workers[Controlled].Equipped=-1;
            return true;
        }

        int VistaX => RuneX+Math.Sign(RuneX)*9;
        public bool CanReadHorizon
        {
            get
            {
                if(!AtRune || Rune!=RuneGift.None) return false;
                for(int dz=-10;dz<=10;dz++)
                    for(int dx=-10;dx<=10;dx++)
                        if(dx*dx+dz*dz<=100 && !Known(VistaX+dx,RuneZ+dz)) return true;
                return false;
            }
        }

        public bool ChooseRune(RuneGift gift)
        {
            if(!AtRune || Rune!=RuneGift.None) return false;
            if(gift==RuneGift.Cache)
            {
                if(!Workers[Controlled].Add(Good.Stone)) return false;
            }
            else if(gift==RuneGift.Sight && CanReadHorizon) Reveal(VistaX,RuneZ,10);
            else return false;
            Rune=gift;
            RuneDay=Day;
            return true;
        }

        // The remaining finds are part of the checkpoint, including an empty valley.
        public List<WildFind> Finds = new List<WildFind>
        {
            new WildFind { X = -3, Z = -3 },
            new WildFind { X = 3, Z = 7 },
            new WildFind { X = -12, Z = 6 },
            new WildFind { X = -15, Z = -10 },
            new WildFind { X = 12, Z = 3 },
            new WildFind { X = 15, Z = -9 },
            new WildFind { X = 19, Z = 13 }
        };

        // Only a picked-clean valley gets a new patch at dawn. The stride is
        // coprime to Width², so each day's search visits every cell at most once.
        void RenewWildSeeds()
        {
            if (Finds.Count != 0) return;
            int fromX=Sites.Count>0 ? HomeX : Parent(Fine(Workers[Player].X));
            int fromZ=Sites.Count>0 ? HomeZ : Parent(Fine(Workers[Player].Z));
            int stride = Width * 17 + 13;
            int cell = (int)((long)Day * stride % Cells);
            for (int i = 0; i < Cells; i++, cell = (cell + stride) % Cells)
            {
                int x = CellX(cell), z = CellZ(cell);
                var area = StepArea(x, z);
                if (Sites.Count>0 && Math.Abs(x-HallX)+Math.Abs(z-HallZ)<6) continue;
                if (Occupied(area) || Claimed(x, z)) continue;
                if (Recoveries.Exists(r => r.X == x && r.Z == z)) continue;
                if (Workers.Exists(w => area.Contains(Fine(w.X), Fine(w.Z)) ||
                    area.Contains(Fine(w.FootX), Fine(w.FootZ)) ||
                    (w.Steps > 0 && w.Path[w.Cursor] == cell) ||
                    (w.Task == Work.Recover && w.PickupX == x && w.PickupZ == z))) continue;
                if (TravelTime(fromX,fromZ,x,z) < 0) continue;
                Finds.Add(new WildFind { X = x, Z = z });
                return;
            }
        }

        public WildFind FindAt(int x, int z)
        {
            foreach (WildFind find in Finds)
                if (find.X == x && find.Z == z) return find;
            return null;
        }

        public void Gather(Worker w, WildFind find)
        {
            if (find == null || Controlled < 0 || Workers[Controlled] != w || w.Task != Work.Manual ||
                w.X != find.X || w.Z != find.Z) return;
            CollectSeeds(w,find);
        }

        void CollectSeeds(Worker w,WildFind find)
        {
            if(!Finds.Remove(find)) return;
            FoundSeeds = true;
            if (Independent) GardenSeeds += find.GrainSeeds;
            MixedSeeds+=2;
            GrainSeeds += find.GrainSeeds;
            FirSeeds += find.FirSeeds;
            w.Status = $"Found {find.GrainSeeds} grain, 2 mixed and {find.FirSeeds} fir";
        }
    }
}
