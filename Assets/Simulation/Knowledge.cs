namespace Hills
{
    public enum AbbeyOffer { None, Bread, Manuscript }
    public enum Study { Practice, Milling, Sawing, Smoking, Nursery, Handcarts, Metalworking, Joinery, Hospitality, Rivercraft, BatchBaking, TimberFraming, Sauna }
    public enum RegionalCraft { None, Stonecutters, Millwrights }

    public partial class Town
    {
        public const int ManuscriptPoints=20;
        public AbbeyOffer AbbeyGift;
        public int AbbeyDay;
        public Season AbbeySeason => SeasonOn(AbbeyDay);
        public bool ManuscriptRead;

        public bool VisitAbbey(AbbeyOffer offer)
        {
            if(!OnFoot || !AtSecret(Secret.Abbey) || AbbeyGift!=AbbeyOffer.None ||
                offer is not (AbbeyOffer.Bread or AbbeyOffer.Manuscript)) return false;
            if(offer==AbbeyOffer.Bread && !Workers[Controlled].Add(Good.Bread,2)) return false;
            AbbeyGift=offer;
            AbbeyDay=Day;
            return true;
        }

        public RegionalCraft RiverCraft;
        public int CraftDay;

        public bool AdoptCraft(RegionalCraft craft)
        {
            if(craft is not (RegionalCraft.Stonecutters or RegionalCraft.Millwrights) || RiverCraft==craft ||
                !Learned(Study.Rivercraft) || CraftDay>=Day) return false;
            RiverCraft=craft;
            CraftDay=Day;
            return true;
        }

        int CraftTicks(RegionalCraft craft,int ticks) => RiverCraft==craft ? (ticks+1)/2 : ticks;

        public const int ScholarLimit=3, TicksPerPoint=10;
        public int KnowledgeTicks;
        public bool ManualLearning;
        public bool[] Knowledge=new bool[StudyRules.Count];
        public int KnowledgePoints => KnowledgeTicks/TicksPerPoint;
        StudyRules Studies => new StudyRules(Knowledge);
        public bool Learned(Study topic) => Studies.Learned(topic);
        public static Study? RequiredStudy(Kind kind) => ResearchCatalog.RequiredStudy(kind);
        public bool Unlocked(Kind kind) => RequiredStudy(kind) is not Study required || Learned(required);
        public int StudyCost(Study topic) => ResearchCatalog.Cost(topic);
        public int RemainingStudy(Study topic) => Learned(topic) ? 0 :
            System.Math.Max(0,StudyCost(topic)*TicksPerPoint-KnowledgeTicks);

        public Kind? MissingWorkshop(Study topic)
        {
            Kind? kind=topic switch { Study.Joinery=>Kind.Sawmill, Study.Hospitality=>Kind.Carpenter, _=>(Kind?)null };
            return kind.HasValue && !Sites.Exists(s=>s.Kind==kind && s.Complete) ? kind : null;
        }

        public bool CanBuyKnowledge(Study topic) =>
            HallReady && (uint)topic<StudyRules.Count && !Learned(topic) &&
            KnowledgePoints>=StudyCost(topic) && (topic!=Study.Rivercraft || RiverSource>=0) &&
            !MissingWorkshop(topic).HasValue;

        public bool BuyKnowledge(Study topic)
        {
            if(!CanBuyKnowledge(topic)) return false;
            KnowledgeTicks-=StudyCost(topic)*TicksPerPoint;
            Knowledge[(int)topic]=true;
            return true;
        }

        public int Scholar => Workers.FindIndex(w=>w.Task==Work.Studying);
        public int SchoolIndex => Sites.FindIndex(s=>s.Kind==Kind.School);
        public int Scholars
        {
            get
            {
                int count=0;
                foreach(var w in Workers) if(w.Task==Work.Studying) count++;
                return count;
            }
        }

        public int AvailableScholar
        {
            get
            {
                for(int i=0;i<Workers.Count;i++)
                    if(Workers[i].Task==Work.Idle && CanStaffHut(i)) return i;
                return -1;
            }
        }
        public int Attending
        {
            get
            {
                int i=SchoolIndex;
                if(i<0 || !Sites[i].Complete || Sites[i].Suspended) return 0;
                var school=Sites[i];
                int count=0;
                foreach(var w in Workers)
                    if(w.Task==Work.Studying && w.SiteIndex==i && w.Steps==0 && w.X==school.GateX && w.Z==school.GateZ) count++;
                return count;
            }
        }
        public bool ScholarPresent => Attending>0;

        public bool AssignScholar() => StaffSchool(false);

        bool StaffSchool(bool automatic)
        {
            int school=SchoolIndex;
            if(!HallReady || school<0 || !Sites[school].Complete || Sites[school].Suspended ||
                Scholars>=ScholarLimit) return false;
            int index=AvailableScholar;
            if(index<0) return false;
            if(!automatic) ManualLearning=true;
            var w=Workers[index];
            w.Task=Work.Studying;
            w.SiteIndex=school;
            w.Revision=-1;
            w.Status="Walking to school";
            return true;
        }

        public void PauseStudy()
        {
            int index=Workers.FindLastIndex(w=>w.Task==Work.Studying);
            if(index<0) return;
            ManualLearning=true;
            Workers[index].GoHome();
        }

        public bool ValidStudy()
        {
            if((uint)AbbeyGift>(uint)AbbeyOffer.Manuscript ||
                (AbbeyGift==AbbeyOffer.None ? AbbeyDay!=0 : !OpenMeadow || AbbeyDay<1 || AbbeyDay>Day) ||
                ManuscriptRead && (AbbeyGift!=AbbeyOffer.Manuscript || !HallReady)) return false;
            if(RiverSource!=-1 && (!BeyondRiver(RiverSource) || Bridges.Count==0 ||
                !Known(Places[RiverSource].X,Places[RiverSource].Z))) return false;
            if(Knowledge?.Length!=StudyRules.Count || KnowledgeTicks<0 ||
                (!HallReady && (KnowledgeTicks!=0 || System.Array.Exists(Knowledge,v=>v))) ||
                (Learned(Study.Rivercraft) && RiverSource<0)) return false;
            if(ManuscriptRead)
            {
                long earned=KnowledgeTicks;
                for(int i=0;i<Knowledge.Length;i++)
                    if(Knowledge[i]) earned+=StudyCost((Study)i)*TicksPerPoint;
                if(earned<ManuscriptPoints*TicksPerPoint+1) return false;
            }
            if((uint)RiverCraft>(uint)RegionalCraft.Millwrights || CraftDay<0 || CraftDay>Day ||
                (RiverCraft==RegionalCraft.None ? CraftDay!=0 : CraftDay==0 || !Learned(Study.Rivercraft))) return false;
            if(SmokedFish<0 || (SmokedFish>0 && !Learned(Study.Smoking))) return false;
            foreach(var carrier in Workers)
                if(carrier.CartLog && (!Learned(Study.Handcarts) || carrier.Cargo!=Good.Log ||
                    carrier.CarriesSeed || (carrier.Task!=Work.HaulLog && carrier.Task!=Work.Back))) return false;
            int school=SchoolIndex;
            if(Sites.Exists(s=>!Unlocked(s.Kind)) || (school>=0 &&
                Sites.FindIndex(school+1,s=>s.Kind==Kind.School)>=0)) return false;
            if(Scholars>ScholarLimit) return false;
            for(int i=0;i<Workers.Count;i++)
            {
                Worker w=Workers[i];
                if(w.Task!=Work.Studying) continue;
                if(!HallReady || i==Controlled || w.Adventurer || school<0 || !Sites[school].Complete ||
                    Sites[school].Suspended || w.SiteIndex!=school || w.Cargo!=Good.None) return false;
            }
            return true;
        }
    }
}
