namespace Hills
{
    public partial class Town
    {
        public const int MerchantJourney=400, RelayJourney=200;
        public bool PassOpen, ViaPass;
        public (int x,int z) PassEnd()
        {
            var tower=SecretAt(Secret.Lookout);
            return (tower.X+System.Math.Sign(tower.X)*12,tower.Z);
        }

        bool AtPassEnd(Worker w) => LookoutSurveyed && (Parent(Fine(w.X)),Parent(Fine(w.Z)))==PassEnd();
        public bool AtPass => OnFoot && AtPassEnd(Workers[Controlled]);

        public bool MarkPass()
        {
            if(PassOpen || !AtPass || Workers[Controlled].Spend(Good.Log,1)!=0) return false;
            PassOpen=true;
            return true;
        }

        public bool PassConnected
        {
            get
            {
                if(!PassOpen || !OpenMeadow || !HallReady) return false;
                var tower=SecretAt(Secret.Lookout);
                var end=PassEnd();
                return TravelTime(end.x,end.z,tower.X,tower.Z+1)>=0 &&
                    TravelTime(tower.X,tower.Z+1,HomeX,HomeZ)>=0;
            }
        }

        public const int ExportBatch=2;
        public Good Pickup;
        public int PickupTicks, PickupDay;
        public bool PickupWaiting => Pickup!=Good.None && PickupDay==0;
        public int StoredSuppers => FullSuppers(Villagers,false);

        public bool ValidPickup()
        {
            if(PassOpen && (!OpenMeadow || !LookoutSurveyed || !Known(PassEnd().x,PassEnd().z))) return false;
            if(ViaPass && (!PassOpen || PickupTicks>RelayJourney)) return false;
            if(Pickup==Good.None) return PickupTicks==0 && PickupDay==0 && !ViaPass;
            return (Pickup==Good.Plank || Pickup==Good.Stone) && RiverCraft!=RegionalCraft.None &&
                PickupDay>=0 && PickupDay<=Day && PickupTicks>=0 && PickupTicks<=MerchantJourney &&
                (PickupDay==0 || PickupTicks==0);
        }

        static Good ImportFor(Good export) => export==Good.Plank ? Good.Stone : Good.Plank;

        public string PickupIssue(Good export)
        {
            if(export!=Good.Plank && export!=Good.Stone) return "No offer";
            if(RiverCraft==RegionalCraft.None) return "Choose a river craft first";
            if(PickupDay==Day) return "New offers at dawn";
            if(PickupWaiting && Pickup!=export) return "Merchant already called";
            if(!HallReady) return "Finish the hall";
            if(StoredSuppers<2) return "Store two full suppers";
            var left=Projects().Left;
            if(export==Good.Plank ? left.Planks<ExportBatch : left.Stone<ExportBatch)
                return export==Good.Plank ? "Need two spare planks" : "Need two spare stone";
            if(SpaceFor(ImportFor(export))<1) return "Make room in stores";
            return "";
        }

        public bool OrderPickup(Good export)
        {
            if(PickupWaiting || PickupIssue(export)!="") return false;
            Pickup=export;
            PickupDay=0;
            ViaPass=PassConnected;
            PickupTicks=ViaPass ? RelayJourney : MerchantJourney;
            return true;
        }

        public bool CancelPickup()
        {
            if(!PickupWaiting) return false;
            Pickup=Good.None;
            ViaPass=false;
            PickupTicks=0;
            return true;
        }

        void AdvancePickup()
        {
            if(!PickupWaiting || (PickupTicks>0 && --PickupTicks>0)) return;
            // Keep the batch in local stores until both sides can settle together.
            if(PickupIssue(Pickup)!="" || !Take(Pickup,ExportBatch)) return;
            Good import=ImportFor(Pickup);
            Supply.Deposit(import,1);
            Today.Goods[(int)Pickup].Trade-=ExportBatch;
            Today.Goods[(int)import].Trade++;
            PickupDay=Day;
        }
    }
}
