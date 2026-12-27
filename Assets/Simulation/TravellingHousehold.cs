namespace Hills
{
    public partial class Worker
    {
        public bool Carpenter;
    }

    public partial class Town
    {
        const int FamilyInterval=4;
        public bool FamilyMorning => Day%FamilyInterval==2;
        public int ApprenticeFace=-1,FamilyDeparture;
        public bool VisitingPair => ApprenticeFace>=0;
        public int PartySize => VisitingPair ? 2 : VisitorWaiting ? 1 : 0;
        public string ApprenticeName => InRoster(ApprenticeFace) ? ResidentName(ApprenticeFace) : "";
        public bool Lodging => VisitingPair && FamilyDeparture%FamilyInterval==1;
        Site SharedHome => Sites.Find(s=>!s.Suspended && s.HomeBeds-s.Occupants>=2);

        void SquareDawn()
        {
            if(!SquareOpen) return;
            bool departed=VisitingPair && Day>=FamilyDeparture;
            if(departed) ClearPair();
            if(VisitorWaiting) return;
            if(!departed && FoundedVillage && FamilyMorning && Villagers>=6 && Villagers+2<=Capacity)
            {
                WaitingFace=NextNeighbour(Day%FaceSlots+3);
                if(VisitorWaiting) ApprenticeFace=NextNeighbour(Day%FaceSlots+3);
                if(VisitingPair)
                {
                    FamilyDeparture=Day+1;
                    return;
                }
                WaitingFace=-1;
            }
            if(WelcomeIssue=="") WaitingFace=NextNeighbour();
        }

        public bool OfferLodging(bool inPerson)
        {
            if(!VisitingPair || !FamilyMorning || FamilyDeparture!=Day+1 || (inPerson && !AtSquare)) return false;
            FamilyDeparture+=2;
            return true;
        }

        void ClearPair()
        {
            WaitingFace=ApprenticeFace=-1;
            FamilyDeparture=0;
        }

        public bool Farewell(bool inPerson)
        {
            if(!VisitingPair || (inPerson && !AtSquare)) return false;
            ClearPair();
            return true;
        }

        public bool SettlePair(bool inPerson)
        {
            if(!VisitingPair || WelcomeIssue!="" || Villagers+2>Capacity || (inPerson && !AtSquare)) return false;
            int carpenter=WaitingFace,apprentice=ApprenticeFace;
            SharedHome.ResidentFaces|=(1L<<carpenter)|(1L<<apprentice);
            ClearPair();
            var lead=JoinVillage(carpenter,atSquare:true);
            lead.Carpenter=true;
            lead.Practice[(int)Gear.Hammer]=Worker.Trained;
            JoinVillage(apprentice,atSquare:true).Practice[(int)Gear.Hammer]=1;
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
