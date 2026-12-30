namespace Hills
{
    public partial class Worker
    {
        public int WishDay, WishCompanion; // Roster face plus one, zero for solo achievements.
    }

    public partial class Town
    {
        static bool SharedWish(Worker w) => w.Name is not ("Liv" or "Erik" or "Nils" or "Oskar");

        public string Wish(Worker w)
        {
            if(!WalkResident(w)) return "";
            string wish=w.Name switch {
                "Marta"=>"Share a woodland walk", "Liv"=>"Bake my first loaves",
                "Erik"=>"Saw my first boards", "Signe"=>"Meet a friend at the farm",
                "Nils"=>"Mill my first flour", "Ida"=>"Share a break at the berry hut",
                "Oskar"=>"Help build a home", "Freja"=>"Host a housemate at our door",
                _=>"Visit together · "+ProductionCatalog.Building(Stories[w.Name].First).Name
            };
            return w.WishDay==0 ? "Wish · "+wish : $"Day {w.WishDay} ✓ · {wish}";
        }

        string RecallWish(Worker w)
        {
            if(w.WishDay==0) return w.Name switch {
                "Marta"=>"I’d love some company on the woodland path.",
                "Liv"=>"I want to take a warm loaf out of the oven myself.",
                "Erik"=>"I’d like to saw the boards for my next boat.",
                "Signe"=>"I’d love a chat by the farm. Come smell the mint.",
                "Nils"=>"I want to feel my own flour between my fingers.",
                "Ida"=>"I’d like company by the forager’s hut. We could talk pies.",
                "Oskar"=>"One day I’ll help put a roof over somebody’s head.",
                "Freja"=>"I’d like to sit at our door with someone I live with.",
                _=>$"Come to the {ProductionCatalog.Building(Stories[w.Name].First).Name.ToLowerInvariant()} with me sometime."
            };
            string who=w.WishCompanion==0 ? "" : ResidentName(w.WishCompanion-1);
            string story=w.Name switch {
                "Marta"=>$"{who} walked the woodland path with me",
                "Liv"=>"I baked my first loaves", "Erik"=>"I sawed my first boards",
                "Nils"=>"I ground my first flour", "Oskar"=>"I helped finish a home",
                "Signe"=>$"{who} and I talked by the farm",
                "Ida"=>$"{who} joined me at the forager’s hut",
                "Freja"=>$"{who} and I sat by our own door",
                _=>$"{who} and I met at the {ProductionCatalog.Building(Stories[w.Name].First).Name.ToLowerInvariant()}"
            };
            return $"On day {w.WishDay}, {story}.";
        }

        bool WishVisit(Worker guest,Worker companion,Site gate)
        {
            if(guest.WishDay!=0 || !SharedWish(guest)) return false;
            if(guest.Name=="Freja") return gate.IsHome && HomeOf(guest)==gate && HomeOf(companion)==gate;
            return gate.Kind==(guest.Name=="Ida" ? Kind.Forager : Stories[guest.Name].First) ||
                guest.Name=="Marta" && gate.Kind==Kind.Forester;
        }

        void RememberVisit(Worker guest,Worker companion,Site gate)
        {
            if(!WishVisit(guest,companion,gate)) return;
            guest.WishDay=Day;
            guest.WishCompanion=companion.Face+1;
        }

        void RememberBatch(Worker w)
        {
            if(NeighboursOpen && w.WishDay==0 && (w.Name,w.Product) is
                ("Liv",Good.Bread) or ("Erik",Good.Plank) or ("Nils",Good.Flour)) w.WishDay=Day;
        }

        bool ValidWish(Worker w)
        {
            if(w.WishDay==0) return w.WishCompanion==0;
            if(!NeighboursOpen || w.Adventurer || w.WishDay<1 || w.WishDay>Day) return false;
            return SharedWish(w) ? InRoster(w.WishCompanion-1) && w.WishCompanion-1!=w.Face :
                w.WishCompanion==0;
        }
    }
}
