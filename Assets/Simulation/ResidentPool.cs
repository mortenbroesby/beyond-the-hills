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

        public static Town CrowdedValley()
        {
            var t=NewValley(32,mode:Difficulty.Easy);
            t.StressTest=true;
            t.ReleaseControl();
            t.DayTick=DaySeconds*20/4;
            t.SquareOpen=true;
            t.Reveal(0,0,30);
            t.Trees.RemoveAll(p=>Parent(p.GX)>=-17 && Parent(p.GX)<=6 && Math.Abs(Parent(p.GZ))<=16);
            foreach(var topic in new[]{Study.Practice,Study.Sawing,Study.Joinery})
                t.StudyProgress[(int)topic]=t.StudyCost(topic);
            var trades=new[]{Kind.Carpenter,Kind.Woodcutter,Kind.Sawmill,Kind.Farm,Kind.Windmill,Kind.Bakery,Kind.Farm,Kind.Quarry};
            int trade=0;
            foreach(int z in new[]{-5,5,0,-10,10,-15,15,-20,20})
                foreach(int x in new[]{0,-5,5,-10,-15,-20})
                {
                    if(t.Beds>=StressPopulation) break;
                    bool workshop=trade<trades.Length;
                    if(!t.Place(workshop ? trades[trade] : Kind.Cottage,x,z)) continue;
                    t.Sites[t.Sites.Count-1].Complete=true;
                    t.Sites[t.Sites.Count-1].Furnish();
                    if(workshop) trade++;
                }
            if(t.Beds!=StressPopulation) throw new InvalidOperationException("Missing stress valley cottages");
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
        public const int StressPopulation=32;
        public int Capacity => StressTest ? StressPopulation : PopulationLimit;
        public const int FaceSlots=StressPopulation+3;
        public bool InRoster(int face) => ResidentFace(face) ||
            (StressTest && face>=Residents.Length && face<FaceSlots);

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
            int[] slots=new int[PopulationLimit-1];
            int count=0;
            for(int i=0;i<Residents.Length;i++)
            {
                if(!ResidentFace(i)) continue;
                var choices=Residents[i];
                roster[i]=choices[LayoutSeed==0 ? 0 : random.Next(choices.Length)];
                if(i!=MayorSlot) slots[count++]=i;
            }
            if(LayoutSeed!=0)
            {
                for(int i=count-1;i>0;i--)
                {
                    int a=slots[i], b=slots[random.Next(i+1)];
                    (roster[a],roster[b])=(roster[b],roster[a]);
                }
            }
            // Only the stress valley needs a second pass through the templates.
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
