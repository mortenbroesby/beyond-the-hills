using System;

namespace Hills
{
    public partial class Town
    {
        // Slots identify villagers in work assignments, homes and saves. The
        // seed decides which person occupies each slot, including future arrivals.
        internal const int MayorSlot=1;
        static readonly string[][] Residents={
            new[]{"Marta"}, new[]{"Liv"}, new[]{"Erik"},
            new[]{"Signe","Asta","Hedda","Tove","Kaja"},
            new[]{"Nils","Gunnar","Sten","Arne","Bo"},
            new[]{"Ida","Alma","Frida","Lykke","Maja"},
            new[]{"Oskar","Emil","Asger","Johan","Viggo"},
            new[]{"Freja","Inga","Saga","Eira","Karin"},
            new[]{"Astrid"},
            null,null,null, // Runa and the two hosts are outside the village draw.
            new[]{"Tor","Mads","Knud","Magnus","Anders"},
            new[]{"Ingrid","Sigrid","Birgit","Greta","Elin"},
            new[]{"Leif","Ebbe","Ivar","Finn","Kasper"},
            new[]{"Solveig","Ragnhild","Ylva","Agnes","Linnea"},
            new[]{"Birk","Svend","Lars","Bjarne","Jens"},
            new[]{"Alva","Tyra","Selma","Kirsten","Dagny"},
            new[]{"Rune","Kaj","Harald","Olav","Hakon"}
        };

        static Town TrialHomes(int west=7,bool family=false)
        {
            var t=NewValley(7,mode:Difficulty.Easy);
            t.ReleaseControl();
            t.SetPlanning(false);
            t.SquareOpen=true;
            t.SquareX=3;
            t.SquareZ=1;
            t.Recipe=true;
            t.Trees.RemoveAll(p=>Parent(p.GX)>=-west && Parent(p.GX)<=7 && Math.Abs(Parent(p.GZ))<=7);
            foreach(var (x,z) in new[]{(-5,-5),(0,-5),(5,-5),(-5,0)})
            {
                if(!t.Place(family && t.Sites.Count==1 ? Kind.FamilyCottage : Kind.Cottage,x,z)) throw new InvalidOperationException("Missing family cottage");
                var home=t.Sites[t.Sites.Count-1];
                home.Complete=true;
                home.Furnish();
            }
            if(family)
                for(int i=0;i<8;i++) t.Sites[1+i/2].ResidentFaces|=1L<<t.Workers[i].Face;
            else t.FillHomes();
            return t;
        }

        Site TrialWorkshop(Kind kind,int x,int z)
        {
            if(!Place(kind,x,z)) throw new InvalidOperationException("Missing trial workshop "+kind);
            var site=Sites[Sites.Count-1];
            site.Complete=true;
            site.Furnish();
            return site;
        }

        public static Town GuestValley()
        {
            var t=SpaceValley(4);
            while(t.Villagers<t.Beds) t.JoinVillage(t.NextNeighbour());
            t.SpaceWorkers(true);
            t.SetStock(Good.Bread,20);
            t.SetStock(Good.Flour,12);
            t.OpenDay();
            t.BuildBridge(t.SuggestBridge());
            for(int i=0;i<100 && t.Beds==28;i++) t.Tick(1);
            return t;
        }

        public static Town SpaceValley(int familyHomes=0)
        {
            // Starting-bank layout from the seed 7 Crown growth comparison.
            var t=NewValley(7,Valley.Crown,Difficulty.Easy);
            t.ReleaseControl();
            t.Bridges.Clear();
            t.Mode=Difficulty.Normal;
            t.PackedSupper=false;
            t.Day=20;
            t.Reveal(0,0,15);
            foreach(var w in t.Workers) w.OffsetX=w.OffsetZ=0;
            t.DayTick=1200;
            t.SquareOpen=true;
            t.SquareX=-5;
            t.SquareZ=-2;
            t.Recipe=true;
            t.Trees.RemoveAll(p=>Math.Abs(Parent(p.GX))<=10 && Math.Abs(Parent(p.GZ))<=11);
            t.TrialWorkshop(Kind.Woodcutter,-5,5);
            t.TrialWorkshop(Kind.Sawmill,-5,-6);
            t.TrialWorkshop(Kind.Farm,-5,0);
            t.TrialWorkshop(Kind.Quarry,0,-4);
            t.TrialWorkshop(Kind.Windmill,2,3);
            t.TrialWorkshop(Kind.Bakery,-2,5);
            foreach(var (x,z) in new[]{(1,6),(-4,9),(-4,-9),(-8,-9),(-8,9),(-8,-5),(-8,-1),(-8,6),(0,9),(-8,3)})
                t.TrialWorkshop(familyHomes-- > 0 ? Kind.FamilyCottage : Kind.Cottage,x,z);
            t.FillHomes();
            while(t.Villagers<t.Beds) t.JoinVillage(t.NextNeighbour());
            t.SpaceWorkers(true);
            // The smaller turf plan can fit the former side gardens. Keep this
            // bridge exercise full by retaining firs in the unused strips.
            foreach(var (x,z) in new[]{(-6,-1),(-5,-1),(-4,-1),(-6,-9),(-6,-4),(-4,-4),(-2,-7),(-2,-5),(3,-1),(-2,-1),(-6,9),(2,9)})
                if(!t.InSquare(x,z) && !t.Sites.Exists(site=>Yard(site.X,site.Z,site.Kind).Overlaps(StepArea(x,z))))
                    t.Trees.Add(Fir(x,z,true));
            t.SetStock(Good.Plank,12);
            t.SetStock(Good.Bread,32);
            t.SetBedGoal(32);
            t.OpenDay();
            return t;
        }

        public static Town FishingValley(Valley map=Valley.Crown)
        {
            var t=NewValley(7,map,Difficulty.Easy);
            t.ReleaseControl();
            t.SetPlanning(false);
            t.Mode=Difficulty.Normal;
            t.PackedSupper=false;
            t.DayTick=1200;
            t.SetStock(Good.Plank,5);
            t.SetStock(Good.Bread,3);
            t.StudyProgress[(int)Study.Practice]=t.StudyCost(Study.Practice);
            t.Reveal(0,0,30);
            t.Trees.RemoveAll(p=>Math.Abs(Parent(p.GX))<=6 && Math.Abs(Parent(p.GZ))<=6 ||
                Math.Abs(Parent(p.GX)-12)<=3 && Math.Abs(Parent(p.GZ)+13)<=3 ||
                Math.Abs(Parent(p.GX))<=3 && Math.Abs(Parent(p.GZ)+18)<=3);
            t.OpenDay();
            return t;
        }

        public static Town JoineryValley()
        {
            var t=TrialHomes(12);
            foreach(var topic in new[]{Study.Practice,Study.Sawing,Study.Joinery})
                t.StudyProgress[(int)topic]=t.StudyCost(topic);
            t.TrialWorkshop(Kind.Carpenter,-5,5);
            t.TrialWorkshop(Kind.Sawmill,-9,-5).Suspended=true;
            t.TrialWorkshop(Kind.Woodcutter,-10,0).Suspended=true;
            t.DayTick=1200;
            t.SetStock(Good.Plank,1);
            t.SetStock(Good.Bread,20);
            t.OpenDay();
            t.Tick(.05f);
            return t;
        }

        public static Town BreadValley(bool needsFlour)
        {
            var t=TrialHomes(12);
            t.Mode=Difficulty.Normal;
            t.PackedSupper=false;
            t.Day=5;
            t.DayTick=1200;
            t.TrialWorkshop(Kind.Bakery,-5,5);
            t.TrialWorkshop(Kind.Windmill,2,5).Suspended=true;
            var quarry=t.TrialWorkshop(Kind.Quarry,-10,5);
            t.TrialWorkshop(Kind.Sawmill,-9,-5);
            t.TrialWorkshop(Kind.Woodcutter,-10,0);
            t.Prioritize(t.Sites.IndexOf(quarry));
            t.SetHaulers(needsFlour ? 1 : t.HaulerLimit);
            t.SetStock(Good.Grain,4);
            t.SetStock(Good.Flour,needsFlour ? 0 : 4);
            t.SetStock(Good.Bread,4);
            t.OpenDay();
            t.Tick(2);
            return t;
        }

        public static Town CrossingValley()
        {
            var t=TrialHomes(12);
            t.Mode=Difficulty.Normal;
            t.Bridges.Clear();
            t.PackedSupper=false;
            t.Day=6;
            t.DayTick=600;
            t.TrialWorkshop(Kind.School,-5,5);
            t.TrialWorkshop(Kind.Quarry,2,5);
            t.TrialWorkshop(Kind.Sawmill,-9,-5);
            t.TrialWorkshop(Kind.Woodcutter,-10,0).Stores[(int)Good.Log]=10;
            foreach(var topic in new[]{Study.Practice,Study.Handcarts})
                t.StudyProgress[(int)topic]=t.StudyCost(topic);
            t.SetStock(Good.Plank,8);
            t.SetStock(Good.Bread,16);
            t.OpenDay();
            return t;
        }

        public static Town OpeningValley()
        {
            var t=TrialHomes();
            t.Mode=Difficulty.Normal;
            t.PackedSupper=false;
            t.Day=29;
            t.DayTick=1200;
            t.Reveal(0,0,30);
            t.RiverSource=t.RiverDestination;
            foreach(var topic in new[]{Study.Practice,Study.Handcarts,Study.Rivercraft})
                t.StudyProgress[(int)topic]=t.StudyCost(topic);
            t.RiverCraft=RegionalCraft.Stonecutters;
            t.CraftDay=6;
            t.FootingDay=7;
            t.FrameDay=15;
            t.TrialWorkshop(Kind.School,-5,5);
            t.TrialWorkshop(Kind.Quarry,2,5).StockTarget=4;
            t.SetStock(Good.Plank,20);
            t.SetStock(Good.Stone,6);
            t.SetStock(Good.Bread,16);
            t.SetStock(Good.Biscuit,OpeningBiscuits);
            t.OpenDay();
            return t;
        }

        public static Town WinterValley()
        {
            var t=TrialHomes();
            t.Mode=Difficulty.Normal;
            t.PackedSupper=false;
            t.Day=42;
            t.DayTick=1200;
            t.HeatingTrial=true;
            t.SetHaulers(0);
            t.SetStock(Good.Log,0);
            t.SetStock(Good.Bread,16);
            var rack=t.TrialWorkshop(Kind.Woodcutter,-5,5);
            rack.Forester=false;
            rack.Stores[(int)Good.Log]=8;
            t.OpenDay();
            return t;
        }

        public static Town HouseholdValley()
        {
            var t=TrialHomes(family:true);
            t.SetStock(Good.Bread,20);
            t.SetFamilyTrial(true);
            t.OpenDay();
            // Let the usual supper and dawn rules reserve the visitor's place.
            t.DayTick=SupperTick-1;
            t.Tick(.05f);
            t.DayTick=DaySeconds*20-1;
            t.Tick(.05f);
            t.DayTick=SupperTick-1;
            while(t.DayTick<(DaySeconds-15)*20) t.Tick(.05f);
            return t;
        }

        public static Town CrowdedValley(bool farmSpace=false)
        {
            var t=NewValley(32,mode:Difficulty.Easy);
            t.StressTest=true;
            t.ReleaseControl();
            t.DayTick=DaySeconds*20/4;
            t.SquareOpen=true;
            t.SquareX=3;
            t.SquareZ=1;
            t.Reveal(0,0,30);
            t.Trees.RemoveAll(p=>Parent(p.GX)>=-17 && Parent(p.GX)<=6 && Math.Abs(Parent(p.GZ))<=16);
            foreach(var topic in new[]{Study.Practice,Study.Sawing,Study.Joinery})
                t.StudyProgress[(int)topic]=t.StudyCost(topic);
            var trades=new[]{Kind.Carpenter,Kind.Woodcutter,Kind.Sawmill,Kind.Farm,Kind.Windmill,Kind.Bakery,Kind.Farm,Kind.Quarry};
            int trade=0;
            foreach(int z in new[]{-5,5,0,-10,10,-15,15,-20,20})
                foreach(int x in new[]{0,-5,5,-10,-15,-20})
                {
                    if(t.Beds>=PopulationLimit) break;
                    // In the playable demos, move three cottages out of the grain and berry strip.
                    if(farmSpace && z==10 && x is -5 or -10 or -15) continue;
                    bool workshop=trade<trades.Length;
                    if(!t.Place(workshop ? trades[trade] : Kind.Cottage,x,z)) continue;
                    t.Sites[t.Sites.Count-1].Complete=true;
                    t.Sites[t.Sites.Count-1].Furnish();
                    if(workshop) trade++;
                }
            if(t.Beds!=PopulationLimit) throw new InvalidOperationException("Missing stress valley cottages");
            for(int face=Worker.AstridFace;face<FaceSlots;face++)
            {
                if(!t.InRoster(face)) continue;
                t.Workers.Insert(t.Player,new Worker { Face=face,Name=t.ResidentName(face) });
                t.Player++;
            }
            t.FillHomes();
            foreach(var w in t.Workers)
            {
                if(w.Adventurer) continue;
                var home=t.HomeOf(w);
                w.X=home.GateX;
                w.Z=home.GateZ;
            }
            t.SpaceWorkers(true);
            t.SetStock(Good.Bread,64);
            t.GrainSeeds=32;
            t.SetStock(Good.Plank,12);
            t.SetStock(Good.Log,12);
            t.OpenDay();
            return t;
        }

        public bool StressTest;
        public const int BaseResidents=16;
        public int Capacity => PopulationLimit;
        public const int FaceSlots=PopulationLimit+3;
        public bool InRoster(int face) => ResidentFace(face) ||
            (face>=Residents.Length && face<FaceSlots);

        public static bool ResidentFace(int face) =>
            (uint)face<Residents.Length && Residents[face]!=null;

        public static System.Collections.Generic.IEnumerable<string> Neighbours(int slot)
        {
            foreach(string name in Residents[slot]) yield return name;
        }

        public static (int template,int variant) Appearance(string name)
        {
            for(int i=0;i<Residents.Length;i++)
            {
                if(Residents[i]==null) continue;
                int variant=Array.IndexOf(Residents[i],name);
                if(variant>=0) return (i,variant);
            }
            throw new ArgumentException("Unknown resident "+name);
        }

        // Draw once per settlement, without consuming any simulation randomness.
        // Seed zero is the authored settlement used in the original player proofs.
        [NonSerialized] string[] roster;
        [NonSerialized] int rosterSeed;
        internal string ResidentName(int slot)
        {
            if(roster!=null && rosterSeed==LayoutSeed && roster.Length==Capacity+3) return roster[slot];
            rosterSeed=LayoutSeed;
            roster=new string[Capacity+3];
            var random=new Random(LayoutSeed);
            int[] slots=new int[BaseResidents-1];
            int count=0;
            for(int i=0;i<Residents.Length;i++)
            {
                if(!ResidentFace(i)) continue;
                var choices=Residents[i];
                roster[i]=choices[LayoutSeed==0 ? 0 : random.Next(choices.Length)];
                // The two named founders must still occupy their own slots
                // when a relocated village is restored with a nonzero seed.
                if(i!=MayorSlot && !(FoundedVillage && (i==0 || i==2))) slots[count++]=i;
            }
            if(LayoutSeed!=0)
            {
                for(int i=count-1;i>0;i--)
                {
                    int a=slots[i], b=slots[random.Next(i+1)];
                    (roster[a],roster[b])=(roster[b],roster[a]);
                }
            }
            // Fill later homes with unused variants of the same cast.
            int next=Residents.Length;
            for(int offset=1;offset<5 && next<roster.Length;offset++)
                for(int template=0;template<Residents.Length && next<roster.Length;template++)
                {
                    var choices=Residents[template];
                    if(choices==null || choices.Length<=offset) continue;
                    int first=Array.FindIndex(choices,n=>Array.IndexOf(roster,n,0,Residents.Length)>=0);
                    roster[next++]=choices[(first+offset)%choices.Length];
                }
            return roster[slot];
        }
    }
}
