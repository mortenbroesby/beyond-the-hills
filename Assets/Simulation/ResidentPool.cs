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
            if(roster!=null && rosterSeed==LayoutSeed) return roster[slot];
            rosterSeed=LayoutSeed;
            roster=new string[Residents.Length];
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
            return roster[slot];
        }
    }
}
