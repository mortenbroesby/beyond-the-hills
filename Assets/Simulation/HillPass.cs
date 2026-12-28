namespace Hills
{
    public partial class Site
    {
        public bool Hillside;
    }

    public partial class Town
    {
        public const int HillX=-13,HillZ=-12,BakerX=-17,BakerZ=-18;
        public const int HillLogs=3,HillStone=2,DigTicks=300;
        public int BakerDay;
        public bool DiggingHill;
        public bool CanWalkToPass => CanWalkToLandmark ||
            (HelpingVillage && (Controlled<0 || GuidingHero) && !Workers[Player].Catch &&
             Workers[Player].Cargo==Good.None && Workers[Player].Task is Work.Fishing or Work.Chop);
        public bool AtHill => OnFoot && BuildingDistanceSquared(HillX,HillZ)<=BuildingReachSquared;
        public bool AtBaker => OnFoot && BuildingDistanceSquared(BakerX,BakerZ)<=BuildingReachSquared;
        static GridFootprint Bakery(bool yard) => new GridFootprint((BakerX-1)*Subdivisions,
            (BakerZ-2)*Subdivisions,3*Subdivisions,(yard ? 4 : 3)*Subdivisions);
        static GridFootprint Shelf(int x,int z,int width,int depth) =>
            new GridFootprint(x*Subdivisions,z*Subdivisions,width*Subdivisions,depth*Subdivisions);

        // These are solid in the same world coordinates as the cliff meshes.
        static readonly GridFootprint[] NorthRocks={
            Shelf(-15,-16,6,1), Shelf(-15,-20,3,4), Shelf(-19,-22,7,2),
            Shelf(-9,-16,3,5), Shelf(-13,-19,12,3), Shelf(-6,-16,5,3), Shelf(-15,-15,5,2)
        };

        public bool OnCliff(int x,int z) => OpenMeadow && OnCliff(StepArea(x,z));

        static bool OnCliff(GridFootprint ground)
        {
            foreach(var rock in NorthRocks) if(rock.Overlaps(ground)) return true;
            return false;
        }

        internal bool ValidPass()
        {
            if(!OpenMeadow) return BakerDay==0 && !DiggingHill;
            if(BakerDay<0 || BakerDay>Day || !Unclaimed(Bakery(true))) return false;
            foreach(var rock in NorthRocks) if(!Unclaimed(rock)) return false;
            return true;
        }

        public string HillIssue()
        {
            string issue=CampIssue(HillX,HillZ);
            if(issue!="") return issue;
            if(Timber<HillLogs) return $"Bring {HillLogs-Timber} more "+(Timber==HillLogs-1 ? "log" : "logs");
            return Workers[Player].Room(Good.Stone)<HillStone ? "Make room for 2 stone" : "";
        }

        public bool Excavate()
        {
            if(!AtHill || HillIssue()!="") return false;
            DiggingHill=BuildingHome=true;
            BuildX=HillX;
            BuildZ=HillZ;
            StopTicks=DigTicks;
            return true;
        }

        void FinishExcavation()
        {
            if(HillIssue()!="" || !FinishCamp(HillX,HillZ)) return;
            var runa=Workers[Player];
            runa.Spend(Good.Log,HillLogs);
            runa.Add(Good.Stone,HillStone);
            Sites[0].Hillside=true;
            CompleteCabin(Sites[0]);
        }

        public int BakerLoaves(Good offer) => offer==Good.Log ? 1 : offer==Good.Stone ? 2 : 0;
        public string BakerIssue(Good offer)
        {
            if(!AtBaker || KitchenTicks>0) return "Meet me at the oven";
            if(BakerDay==Day) return "Next batch tomorrow";
            var runa=Workers[Player];
            if(BakerLoaves(offer)==0 || runa.Count(offer)==0)
                return offer==Good.Log ? "Bring a log" : "Bring a stone";
            return runa.Room(Good.Bread)<BakerLoaves(offer) ? "Make room for bread" : "";
        }

        public bool TradeWithBaker(Good offer)
        {
            if(BakerIssue(offer)!="") return false;
            var runa=Workers[Player];
            if(!runa.Add(Good.Bread,BakerLoaves(offer))) return false;
            runa.Spend(offer,1);
            EatInnMeal();
            BakerDay=Day;
            return true;
        }
    }
}
