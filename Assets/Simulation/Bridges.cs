using System;
using System.Collections.Generic;

namespace Hills
{
    public enum FordChoice { None, Repair, Salvage }

    public partial class Town
    {
        public const int FordRow=-41;
        public FordChoice Ford;
        public int FordDay;
        public Season FordSeason => SeasonOn(FordDay);
        public bool FordBroken => OpenMeadow && Ford==FordChoice.None;

        public bool ReservedDeck(int row) => FordBroken && row==FordRow || Bridges.Contains(row) || BridgeBuilder?.PickupZ==row;

        public string FordRepairIssue()
        {
            if(!FordBroken || !OnFoot || !AtSecret(Secret.Ford)) return "Visit Alder Ford as Runa";
            if(Workers[Controlled].Count(Good.Plank)==0) return "Need 1 plank in your pack";
            return DeckIssue(FordRow);
        }

        public bool DecideFord(FordChoice choice)
        {
            if(!FordBroken || !OnFoot || !AtSecret(Secret.Ford)) return false;
            var w=Workers[Controlled];
            if(choice==FordChoice.Repair)
            {
                if(FordRepairIssue()!=null) return false;
                w.Spend(Good.Plank,1);
                OpenDeck(FordRow);
            }
            else if(choice!=FordChoice.Salvage || !w.Add(Good.Plank)) return false;
            Ford=choice;
            FordDay=Day;
            return true;
        }

        public List<int> Bridges=new();
        public const int BridgeTicks=80;
        public Worker BridgeBuilder => Workers.Find(w=>w.Task==Work.Bridge);
        bool FarBank(int x,int z) => (x-RiverX(z))*RiverX(0)>0;
        public bool AcrossRiver(int x,int z)
        {
            if(!FarBank(x,z)) return false;
            if(Bridges.Count==0) return true;
            if(!OpenMeadow || Water(x,z)) return false;
            return !Linked(Land.Upper(x,z),null);
        }

        bool Linked(bool upper,int? preview)
        {
            bool Serves(int row) => Land.Upper(RiverX(row)+HalfWidth(row)+1,row)==upper;
            if(preview.HasValue && Serves(preview.Value)) return true;
            foreach(int row in Bridges) if(Serves(row)) return true;
            return false;
        }
        // Centre to outermost ramp. The builder works on the first dry tile.
        public int DeckReach(int z) => HalfWidth(z)+2;
        int BridgeLanding(int z) => RiverX(z)-Math.Sign(RiverX(0))*(HalfWidth(z)+1);

        public bool BridgeChannel(int z)
        {
            if(z<=-MapRadius || z>=MapMaxCoord || !Known(RiverX(z),z)) return false;
            for(int j=z-1;j<=z+1;j++)
                if(!Land.Symmetric(j) || HalfWidth(j)!=HalfWidth(z) || RiverX(j)!=RiverX(z) || SeaDistance(RiverX(j),j)<3) return false;
            int centre=RiverX(z), reach=DeckReach(z);
            for(int side=-1;side<=1;side+=2)
                if(Water(centre+side*(reach-1),z) || Water(centre+side*reach,z)) return false;
            return true;
        }

        // The axle and wheel occupy the row at the mill and the row immediately south.
        public int FrontierBank => BankDrive(MillX,MillZ,Parcel);
        public int MillBank(int x,int z,int facing=0) =>
            BankDrive(x,z,(facing&1)==0 ? Dimensions(Kind.Sawmill).Width : Dimensions(Kind.Sawmill).Depth);

        int BankDrive(int x,int z,int span)
        {
            int dx=RiverX(z)-x;
            if(!Land.Symmetric(z) || !Land.Symmetric(z-1) || Math.Abs(dx)!=span/2+2+HalfWidth(z) || z==CrossingZ || z==CrossingZ+1 ||
               RiverX(z)!=RiverX(z-1) || HalfWidth(z)!=HalfWidth(z-1) ||
               Bridges.Contains(z) || Bridges.Contains(z-1) ||
               BridgeBuilder?.PickupZ==z || BridgeBuilder?.PickupZ==z-1) return 0;
            return Math.Sign(dx);
        }

        // Reserve whole tiles beyond both ramps and along the sides, including corners.
        const int BridgeGap=2;
        public const string BridgeWarning="Leave 2 tiles by the bridge";
        GridFootprint BridgeApproach(int row)
        {
            int extent=DeckReach(row)+BridgeGap;
            return new GridFootprint((RiverX(row)-extent)*Subdivisions,(row-BridgeGap)*Subdivisions,
                (2*extent+1)*Subdivisions,(2*BridgeGap+1)*Subdivisions);
        }

        public bool NearBridge(int x,int z,Kind? kind=null,int facing=0) =>
            NearBridge(Yard(x,z,kind,facing));

        bool NearBridge(GridFootprint area)
        {
            if(FordBroken && area.Overlaps(BridgeApproach(FordRow))) return true;
            foreach(int row in Bridges) if(area.Overlaps(BridgeApproach(row))) return true;
            return BridgeBuilder is Worker builder && area.Overlaps(BridgeApproach(builder.PickupZ));
        }

        bool NearYard(int row)
        {
            var approach=BridgeApproach(row);
            return TemporaryFire && approach.Overlaps(Yard(FireX,FireZ)) ||
                BuildingStop && approach.Overlaps(Yard(BuildX,BuildZ)) ||
                SquareOpen && approach.Overlaps(Yard(SquareX,SquareZ)) ||
                BonfireOpen && approach.Overlaps(Yard(BonfireX,BonfireZ)) ||
                OpenMeadow && (approach.Overlaps(Yard(NettersX,NettersZ,Kind.Fishery)) ||
                    approach.Overlaps(Yard(MillX,MillZ)) ||
                    !PartRecovered && approach.Overlaps(Yard(PartX,PartZ))) ||
                Sites.Exists(s=>approach.Overlaps(Yard(s.X,s.Z,PlotKindFor(s),s.Facing))) ||
                Dismantling.Exists(s=>approach.Overlaps(Yard(s.X,s.Z,s.Kind,s.Facing))) ||
                Machines.Exists(m=>MachineSize(m.Kind)>1 && approach.Overlaps(m.Area));
        }

        public int SuggestBridge()
        {
            int? fallback=null;
            for(int i=0;i<2*Width;i++)
            {
                int z=CrossingZ+(i%2==0 ? i/2 : -(i+1)/2);
                if(!BridgeChannel(z) || Bridges.Exists(b=>Math.Abs(b-z)<2)) continue;
                fallback??=z;
                // Timber and a free builder apply to every row. Preview the
                // first legal site even while the crew is occupied.
                if(BridgeSiteIssue(z)==null) return z;
            }
            return fallback??CrossingZ;
        }

        public string BridgeSiteIssue(int z)
        {
            if(!HallReady) return "Build the village hall first";
            if(FordBroken && z>=FordRow-1 && z<=FordRow+1) return "Inspect Alder Ford first";
            return DeckIssue(z);
        }

        string DeckIssue(int z)
        {
            if(!BridgeChannel(z)) return "Choose a straight reach with dry banks";
            if(Bridges.Exists(row=>Math.Abs(row-z)<2)) return "Too close to a bridge";
            if(Poles.Exists(p=>p.Z==z && Math.Abs(p.X-RiverX(z))<=DeckReach(z))) return "Move the pole off the deck";
            if(Turbines.Exists(p=>p.Z==z && Math.Abs(p.X-RiverX(z))<=DeckReach(z))) return "Move the turbine off the deck";
            for(int i=-DeckReach(z);i<=DeckReach(z);i++) if(MachineAt(RiverX(z)+i,z)!=null) return "Move equipment off the deck";
            if(HarbourStarted && CutsChannel(z)) return "Keep the harbour route clear";
            if(NearYard(z)) return "Leave 2 tiles beside buildings";
            if(Workers.Exists(w=>w.Task==Work.Fishing && w.PickupZ==z)) return "A fisher is using this bank";
            if(BridgeBuilder!=null) return "Finish the current bridge first";
            return null;
        }

        public string BridgeIssue(int z)
        {
            string issue=BridgeSiteIssue(z);
            if(issue!=null) return issue;
            if(!CanSpendPlank(Kind.Hall)) return "Need 1 spare plank";
            if(!Workers.Exists(ReadyBuilder)) return "Waiting for a worker at the hall";
            return null;
        }

        // A climb costs more in one direction than the other. Keep both walks
        // hypothetical until the player orders and finishes the deck.
        int HallTrip(int door,int? deck)
        {
            var routes=navigation ??= new RouteSearch();
            int hall=Cell(HomeX,HomeZ);
            int outward=routes.Find(this,hall,door,null,false,bridgeRow:deck);
            if(outward<0) return -1;
            int back=routes.Find(this,door,hall,null,false,bridgeRow:deck);
            return back<0 ? -1 : outward+back;
        }

        public int DiscoveryWalk(int row,int id)
        {
            if(Bridges.Count!=0 || !BeyondRiver(id) || BridgeSiteIssue(row)!=null) return -1;
            var lead=Places[id];
            return HallTrip(Cell(lead.X,lead.Z),row);
        }

        public (Site Site,float Before,float After) BridgeGain(int row)
        {
            if(Bridges.Count==0 || BridgeIssue(row)!=null) return default;
            (Site Site,float Before,float After) best=default;
            int saving=0;
            foreach(var site in Sites)
            {
                if(!FarBank(site.X,site.Z)) continue;
                int door=Cell(site.GateX,site.GateZ);
                int before=HallTrip(door,null),after=HallTrip(door,row);
                if(after>=0 && before-after>saving)
                {
                    saving=before-after;
                    best=(site,before/20f,after/20f);
                }
            }
            return best;
        }

        bool ReadyBuilder(Worker w) => !w.Adventurer && Eligible(w) && w.X==HomeX && w.Z==HomeZ;

        public bool BuildBridge(int z)
        {
            if(BridgeIssue(z)!=null) return false;
            var w=Workers.Find(ReadyBuilder);
            var trial=PreviewDelivery(z);
            if(!Take(Good.Plank,1)) return false;
            Shortcut=trial;
            DispatchBridge(z,w);
            return true;
        }

        void DispatchBridge(int z,Worker w)
        {
            w.PickupX=BridgeLanding(z);
            w.PickupZ=z;
            w.Task=Work.Bridge;
            w.Cargo=Good.Plank;
            w.Timer=BridgeTicks;
            w.Status="Carrying a plank to the river";
            w.Revision=-1;
        }

        void OpenDeck(int row)
        {
            Bridges.Add(row);
            if(OpenMeadow) Reveal(RiverX(row),row,DeckReach(row)+1);
            MapRevision++;
        }

        void FitBridge(Worker w,ref TickChanges changes)
        {
            if(!Walk(w,w.PickupX,w.PickupZ)) return;
            w.Status="Building the bridge";
            if(--w.Timer>0) return;
            OpenDeck(w.PickupZ);
            changes.BridgeCompleted=true;
            w.Cargo=Good.None;
            Today.Consume(Good.Plank);
            w.GoHome();
        }

        public bool ValidBridges()
        {
            if(Bridges==null || Bridges.Count>Width) return false;
            if(!Enum.IsDefined(typeof(FordChoice),Ford) ||
                (Ford==FordChoice.None ? FordDay!=0 : !OpenMeadow || FordDay<1 || FordDay>Day) ||
                Ford==FordChoice.Repair && !Bridges.Contains(FordRow) ||
                FordBroken && NearYard(FordRow)) return false;
            var rows=new HashSet<int>();
            bool Add(int z) => BridgeChannel(z) && (!FordBroken || Math.Abs(z-FordRow)>=2) && !NearYard(z) &&
                (!HarbourStarted || !CutsChannel(z)) && rows.Add(z) && !rows.Contains(z-1) && !rows.Contains(z+1);
            foreach(int z in Bridges) if(!Add(z)) return false;
            int builders=0;
            foreach(var w in Workers)
                if(w.Task==Work.Bridge && (++builders>1 || !Add(w.PickupZ) ||
                    w.PickupX!=BridgeLanding(w.PickupZ) || w.Timer<1 || w.Timer>BridgeTicks ||
                    w.SiteIndex!=-1 || w.Cargo!=Good.Plank)) return false;
            return true;
        }
    }
}
