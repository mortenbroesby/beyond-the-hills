namespace Hills
{
    public enum CartVisit { Unmet, OnRoad, AtSquare, Settled, Gone }

    public partial class Worker
    {
        public bool Carpenter;
    }

    public partial class Town
    {
        const int FamilyInterval=4;
        public bool FamilyMorning => Day%FamilyInterval==2;
        public int DaysToFamilyVisit => 1+(FamilyInterval+1-Day%FamilyInterval)%FamilyInterval;
        public int ApprenticeFace=-1,FamilyDeparture;
        public bool VisitingPair => ApprenticeFace>=0;
        public int PartySize => VisitingPair ? 2 : VisitorWaiting ? 1 : 0;
        public string ApprenticeName => InRoster(ApprenticeFace) ? ResidentName(ApprenticeFace) : "";
        public bool Lodging => VisitingPair && FamilyDeparture%FamilyInterval==1;
        public Site SharedHome => VisitingPair ? Sites.Find(s=>!s.Suspended && s.HomeBeds-s.Occupants>=2) : null;

        public CartVisit Cousins;
        public int TrailLead=-1,TrailJunior=-1;
        long TrailFaces => (1L<<TrailLead)|(1L<<TrailJunior);

        (int lead,int junior) OrchardFaces
        {
            get
            {
                if(Cousins!=CartVisit.Unmet) return (TrailLead,TrailJunior);
                long taken=OccupiedFaces();
                int lead=-1;
                // Founding reshuffles the original roster, but keeps later variants stable.
                for(int i=0;i<FaceSlots;i++)
                {
                    int face=(Residents.Length+i)%FaceSlots;
                    if(!FoundedVillage && face<Residents.Length) break;
                    if(!InRoster(face) || (taken & (1L<<face))!=0) continue;
                    // Leave Signe and Nils recognisable in their own stories.
                    if(Appearance(ResidentName(face)).template is 3 or 4) continue;
                    if(lead>=0) return (lead,face);
                    lead=face;
                }
                return (-1,-1);
            }
        }

        public (int lead,int junior,string carpenter,string apprentice) OrchardPair
        {
            get
            {
                var (lead,junior)=OrchardFaces;
                return lead<0 ? (-1,-1,"","") : (lead,junior,ResidentName(lead),ResidentName(junior));
            }
        }

        public bool RepairCart()
        {
            if(Cousins!=CartVisit.Unmet || !OpenMeadow || !AppleSeedling || !GuidingHero ||
                !AtSecret(Secret.Orchard)) return false;
            var pair=OrchardFaces;
            if(pair.lead<0 || Workers[Controlled].Spend(Good.Log,1)!=0) return false;
            (TrailLead,TrailJunior)=pair;
            Cousins=CartVisit.OnRoad;
            return true;
        }

        bool ValidCousins(ref long claimed)
        {
            if(Cousins==CartVisit.Unmet) return TrailLead==-1 && TrailJunior==-1;
            if(!OpenMeadow || !AppleSeedling || !InRoster(TrailLead) || !InRoster(TrailJunior) ||
                TrailLead==TrailJunior || !FoundedVillage && (TrailLead<Residents.Length || TrailJunior<Residents.Length))
                return false;
            if(Cousins==CartVisit.OnRoad)
            {
                if((claimed & TrailFaces)!=0) return false;
                claimed|=TrailFaces;
                return true;
            }
            if(!FoundedVillage || !SquareOpen) return false;
            if(Cousins==CartVisit.AtSquare) return WaitingFace==TrailLead && ApprenticeFace==TrailJunior;
            return Cousins==CartVisit.Gone || Cousins==CartVisit.Settled && WelcomedNeighbour;
        }

        partial void ObserveSquare();

        void SquareDawn()
        {
            if(!SquareOpen) return;
            bool departed=VisitingPair && Day>=FamilyDeparture;
            if(departed) ClearPair();
            if(VisitorWaiting) return;
            if(!departed && FoundedVillage && FamilyMorning && Villagers>=6 && Villagers+2<=Capacity)
            {
                if(Cousins==CartVisit.OnRoad)
                {
                    WaitingFace=TrailLead;
                    ApprenticeFace=TrailJunior;
                    Cousins=CartVisit.AtSquare;
                }
                else
                {
                    WaitingFace=NextNeighbour(Day%FaceSlots+3);
                    if(VisitorWaiting) ApprenticeFace=NextNeighbour(Day%FaceSlots+3);
                }
                if(VisitingPair)
                {
                    FamilyDeparture=Day+1;
                    return;
                }
                WaitingFace=-1;
            }
            ObserveSquare();
            if(WelcomeIssue=="") WaitingFace=NextNeighbour();
            if(VisitorWaiting && SnowTrade.Grower==0 && SnowTrade.FirstDay>0 && Day>SnowTrade.FirstDay && SnowJourney()>0)
            {
                SnowTrade.Grower=WaitingFace+1;
                SnowTrade.GrowerDay=Day;
            }
        }

        public bool OfferLodging(bool inPerson)
        {
            if(!VisitingPair || !FamilyMorning || FamilyDeparture!=Day+1 || (inPerson && !AtSquare)) return false;
            FamilyDeparture+=2;
            return true;
        }

        void ClearPair(bool settled=false)
        {
            if(Cousins==CartVisit.AtSquare) Cousins=settled ? CartVisit.Settled : CartVisit.Gone;
            WaitingFace=ApprenticeFace=-1;
            FamilyDeparture=0;
        }

        public bool Farewell(bool inPerson)
        {
            if(!VisitingPair || (inPerson && !AtSquare)) return false;
            ClearPair();
            return true;
        }

        // Local ground coordinates of the two guests beside their cart.
        public static readonly (float x,float z) CarpenterSpot=(.69f,-.14f), ApprenticeSpot=(-.57f,.06f);

        void LeaveSquare(Worker w,(float x,float z) spot)
        {
            var (x,z)=spot;
            for(int i=SquareFacing(SquareX,SquareZ);i>0;i--) (x,z)=(-z,x);
            w.OffsetX=x;
            w.OffsetZ=z;
        }

        public bool SettlePair(bool inPerson)
        {
            if(!VisitingPair || WelcomeIssue!="" || Villagers+2>Capacity || (inPerson && !AtSquare)) return false;
            int carpenter=WaitingFace,apprentice=ApprenticeFace;
            SharedHome.ResidentFaces|=(1L<<carpenter)|(1L<<apprentice);
            ClearPair(settled:true);
            var lead=JoinVillage(carpenter,atSquare:true);
            lead.Carpenter=true;
            lead.Practice[(int)Gear.Hammer]=Worker.Trained;
            var junior=JoinVillage(apprentice,atSquare:true);
            junior.Practice[(int)Gear.Hammer]=1;
            LeaveSquare(lead,CarpenterSpot);
            LeaveSquare(junior,ApprenticeSpot);
            WelcomedNeighbour=true;
            return true;
        }

        bool ValidPair()
        {
            if(!VisitingPair) return ApprenticeFace==-1 && FamilyDeparture==0;
            return FoundedVillage && VisitorWaiting && InRoster(ApprenticeFace) && ApprenticeFace!=WaitingFace &&
                FamilyDeparture>Day && FamilyDeparture-Day<=3 &&
                (FamilyDeparture%FamilyInterval==1 || (FamilyMorning && FamilyDeparture==Day+1));
        }
    }
}
