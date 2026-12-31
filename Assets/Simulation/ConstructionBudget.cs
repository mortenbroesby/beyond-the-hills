namespace Hills
{
    public readonly struct BuildingCost
    {
        public readonly int Planks, Stone;
        public BuildingCost(int planks,int stone) { Planks=planks; Stone=stone; }
        public BuildingCost(Kind kind)
        {
            var definition=ProductionCatalog.Building(kind);
            Planks=definition.Planks;
            Stone=definition.Stone;
        }
        public override string ToString() => (Planks==1 ? "1 plank" : $"{Planks} planks") +
            (Stone==0 ? "" : $" · {Stone} stone");
        public static BuildingCost operator +(BuildingCost a,BuildingCost b) => new BuildingCost(a.Planks+b.Planks,a.Stone+b.Stone);
        public static BuildingCost operator -(BuildingCost a,BuildingCost b) => new BuildingCost(a.Planks-b.Planks,a.Stone-b.Stone);
    }

    // Snapshot for inspection only. No forecast of deliveries, harvests or dispatch order.
    public struct ConstructionBudget
    {
        public BuildingCost Stock, Delivered, Travelling, ToSend, Timber, Proposal;
        public BuildingCost Left => Stock-ToSend-Timber-Proposal;
        public int Count, Active, Index;
        public BuildingCost SiteDelivered, SiteTravelling, SiteToSend;
    }

    public partial class Town
    {
        // Each option starts from the same stores. A forecast never books the crew
        // or borrows supplies still in transit, in a rack or in a personal pack.
        public readonly struct TimberBudget
        {
            public readonly BuildingCost Stock, CottageLeft, MillLeft, BridgeLeft;
            public readonly int Logs, BoardsPerLog, WorkLogs, WorkWithHeat, WorkWithoutHeat, Demand, Nights, Warm, AfterSale;
            public readonly int Price, Sales;
            public readonly bool SpareBridgePlank;

            internal TimberBudget(Town t)
            {
                var current=t.Projects();
                Stock=current.Stock;
                CottageLeft=t.Projects(Kind.Cottage).Left;
                MillLeft=t.Projects(Kind.Sawmill).Left;
                BridgeLeft=current.Left-new BuildingCost(1,0);
                SpareBridgePlank=t.CanSpendPlank(Kind.Hall);
                Logs=t.Available(Good.Log);
                WorkLogs=t.WorkshopLogs;
                BoardsPerLog=ProductionWork.PlankYield(t.Studies,t.MillGifts);
                Demand=t.HeatDemand;
                WorkWithoutHeat=t.LogsForWork(Logs,0);
                WorkWithHeat=t.LogsForWork(Logs,t.ReserveNights*Demand);
                int remaining=t.SuppersUntilSpring;
                Nights=t.WinterNights(remaining,remaining);
                Warm=Demand==0 ? 0 : System.Math.Min(Nights,Logs/Demand);
                AfterSale=Demand==0 ? 0 : System.Math.Min(Nights,System.Math.Max(0,Logs-1)/Demand);
                Sales=t.SalesLeft;
                Price=t.TradePrice(Good.Log,false);
            }
        }

        public TimberBudget TimberPlan() => new TimberBudget(this);

        public readonly struct CottageOutlook
        {
            public readonly int Ready,Queued,Total,Margin,Diners,Missing;

            internal CottageOutlook(Town town,Kind kind)
            {
                Ready=town.Beds;
                Queued=town.PlannedBeds();
                Total=Ready+Queued+Site.CapacityOf(kind);
                Margin=System.Math.Min(Total,town.Capacity)-town.Villagers;
                Diners=town.Villagers+System.Math.Max(0,Margin);
                Missing=town.SupperGap(Diners,town.DayTick<SupperTick ? town.NextSupper() : default);
            }
        }

        public CottageOutlook CottagePlan(Kind kind=Kind.Cottage) => new CottageOutlook(this,kind);

        public BuildingCost ProjectIncoming(int index) => Claims.Materials(index);

        public ConstructionBudget Projects(Kind? proposal=null,int selected=0)
        {
            var report=new ConstructionBudget {
                Stock=new BuildingCost(Available(Good.Plank),Available(Good.Stone)),
                Proposal=proposal.HasValue ? new BuildingCost(proposal.Value) : default,
                Index=-1
            };
            bool wood=proposal==Kind.Woodcutter, mill=proposal==Kind.Sawmill;
            for(int i=0;i<Sites.Count;i++)
            {
                var s=Sites[i];
                if(s.Complete || (i==0 && s.Suspended)) continue;
                var delivered=new BuildingCost(s.Planks,s.Stones);
                var travelling=ProjectIncoming(i);
                var remaining=new BuildingCost(s.Kind)-delivered-travelling;
                if(report.Count==selected)
                {
                    report.Index=i;
                    report.SiteDelivered=delivered;
                    report.SiteTravelling=travelling;
                    report.SiteToSend=remaining;
                }
                report.Count++;
                if(s.Suspended) continue;
                report.Active++;
                report.Delivered+=delivered;
                report.Travelling+=travelling;
                report.ToSend+=remaining;
                // The first outstanding order for each supplier already covers its safeguard.
                wood|=s.Kind==Kind.Woodcutter;
                mill|=s.Kind==Kind.Sawmill;
            }
            report.Timber=Supply.TimberReserve(wood,mill);
            return report;
        }
    }
}
