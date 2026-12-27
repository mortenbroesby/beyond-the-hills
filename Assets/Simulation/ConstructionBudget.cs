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
                int planks=0, stone=0;
                foreach(var w in Workers)
                    if(w.SiteIndex==i && w.Task==Work.Out)
                    {
                        if(w.Cargo==Good.Plank) planks++;
                        if(w.Cargo==Good.Stone) stone++;
                    }
                var travelling=new BuildingCost(planks,stone);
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
