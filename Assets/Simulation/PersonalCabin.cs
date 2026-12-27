namespace Hills
{
    public enum CabinStyle { None, Timber, Pine, Fjord }

    public partial class Site
    {
        public CabinStyle Cabin;
        public bool PersonalHome => Cabin!=CabinStyle.None;
        public bool CabinFurnished => Cabin is CabinStyle.Pine or CabinStyle.Fjord;
    }

    public partial class Town
    {
        public const int CabinLogs=4, FurnishLogs=2;
        public bool SoloCabin => SoloJourney && Sites.Count==1 && Sites[0].PersonalHome;
        public bool BuildCabin()
        {
            if(!AtTent || Timber<CabinLogs) return false;
            var home=Sites[0];
            Workers[Player].Spend(Good.Log,CabinLogs);
            home.Kind=Kind.Cottage;
            home.Cabin=CabinStyle.Timber;
            home.Complete=true;
            home.Suspended=false;
            home.Progress=1;
            home.Status="Runa’s cabin";
            home.Floor[18]=Furnishing.Bed;
            home.Floor[79]=Furnishing.Chest;
            var owner=Workers[Player];
            home.Chests.Add(new RoomChest {Cell=79,Slots=owner.Chest});
            owner.Chest=new PackSlot[PackSize];
            MapRevision++;
            return true;
        }

        public bool AtCabin(Site house) => GuidingHero && house!=null && house.PersonalHome && AtDoor(house);

        public bool DressCabin(Site house,CabinStyle style)
        {
            if(!AtCabin(house) || style is not (CabinStyle.Pine or CabinStyle.Fjord) || house.Cabin==style)
                return false;
            var runa=Workers[Player];
            if(!house.CabinFurnished)
            {
                if(runa.Count(Good.Log)<FurnishLogs) return false;
                runa.Spend(Good.Log,FurnishLogs);
            }
            house.Cabin=style;
            return true;
        }

        public bool PlaneBoard(Site house)
        {
            if(!AtCabin(house) || !house.CabinFurnished) return false;
            var runa=Workers[Player];
            if(runa.Count(Good.Log)<1 || !runa.Add(Good.Plank)) return false;
            runa.Spend(Good.Log,1);
            return true;
        }

        internal bool ValidCabin()
        {
            int number=0;
            foreach(var home in Sites)
                if(home.PersonalHome && (++number>1 || !home.Complete || home.Suspended ||
                    home.Kind!=Kind.Cottage || home.Progress!=1 || home.ResidentFaces!=0 ||
                    !System.Enum.IsDefined(typeof(CabinStyle),home.Cabin) || home.Floor[18]!=Furnishing.Bed ||
                    home.Floor[79]!=Furnishing.Chest || home.Chests.Count!=1 || home.HasStore)) return false;
            return number==0 || SoloCabin && !InvitationSent || InvitationSent && Sites.Count>=2 && Sites[1].PersonalHome &&
                !Yard(HallX,HallZ,Kind.Hall,Sites[0].Facing).Overlaps(Yard(Sites[1].X,Sites[1].Z,Kind.Cottage));
        }
    }
}
