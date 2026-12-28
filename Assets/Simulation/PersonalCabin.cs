namespace Hills
{
    public enum CabinStyle { None, Timber, Pine, Fjord }

    public partial class Site
    {
        public CabinStyle Cabin;
        public int GardenDay;
        public bool Homestead => GardenDay>0;
        public bool GardenReady(int day) => Homestead && GardenDay<day;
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
            CompleteCabin(home);
            return true;
        }

        void CompleteCabin(Site home)
        {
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
        }

        public bool AtCabin(Site house) => GuidingHero && house!=null && house.PersonalHome && AtDoor(house);

        public bool DressCabin(Site house,CabinStyle style)
        {
            if(!AtCabin(house) || style is not (CabinStyle.Pine or CabinStyle.Fjord) || house.Cabin==style)
                return false;
            var runa=Workers[Player];
            if(FurnitureKit) FurnitureKit=false;
            else if(!house.CabinFurnished)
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

        public const int GardenBoards=2;
        public bool StartHomestead(Site home)
        {
            if(!AtCabin(home) || !home.CabinFurnished || home.Homestead) return false;
            var runa=Workers[Player];
            if(HenKit) HenKit=false;
            else
            {
                if(runa.Count(Good.Plank)<GardenBoards) return false;
                runa.Spend(Good.Plank,GardenBoards);
            }
            home.GardenDay=Day;
            return true;
        }

        public bool BakeFromGarden(Site home)
        {
            if(!AtCabin(home) || !home.GardenReady(Day) || Snacks>=SnackLimit) return false;
            Snacks=System.Math.Min(SnackLimit,Snacks+(AppleSeedling ? 2 : 1));
            if(Care==CareAction.Snack) Care=CareAction.None;
            home.GardenDay=Day;
            return true;
        }

        internal bool ValidCabin()
        {
            int number=0;
            foreach(var home in Sites)
            {
                if(home.Hillside && (!OpenMeadow || !home.PersonalHome || home.X!=HillX || home.Z!=HillZ || home.Facing!=0)) return false;
                if(home.GardenDay<0 || home.GardenDay>Day || home.Homestead && !home.CabinFurnished) return false;
                if(home.PersonalHome && (++number>1 || !home.Complete || home.Suspended ||
                    home.Kind!=Kind.Cottage || home.Progress!=1 || home.ResidentFaces!=0 ||
                    !System.Enum.IsDefined(typeof(CabinStyle),home.Cabin) || home.Floor[18]!=Furnishing.Bed ||
                    home.Floor[79]!=Furnishing.Chest || home.Chests.Count!=1 || home.HasStore)) return false;
            }
            return number==0 || SoloCabin && !InvitationSent || InvitationSent && Sites.Count>=2 && Sites[1].PersonalHome &&
                !Yard(HallX,HallZ,Kind.Hall,Sites[0].Facing).Overlaps(Yard(Sites[1].X,Sites[1].Z,Kind.Cottage));
        }
    }
}
