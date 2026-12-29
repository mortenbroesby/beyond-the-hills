namespace Hills
{
    // One result per advance, even when a frame contains several simulation steps.
    public struct TickChanges
    {
        public bool HallOrdered { get; internal set; }
        public bool HallCompleted { get; internal set; }
        public bool BridgeCompleted { get; internal set; }
        public Kind? FirstProject { get; internal set; }
        public Study? LearnedStudy { get; internal set; }
        public bool NewDay { get; internal set; }
        public bool SupperServed { get; internal set; }
        public bool NeedsSeed { get; internal set; }
        public bool ParcelExpired { get; internal set; }
        public int? JourneyDestination { get; internal set; }
        public bool ScoutReturned { get; internal set; }
        public bool BroughtFind { get; internal set; }
    }

    // Notices describe the endpoints of the whole advance. Events such as
    // building completion are recorded by the individual steps themselves.
    internal readonly struct TickStart
    {
        readonly int day,tick,route;
        readonly bool shortage,carrying,returning;

        internal TickStart(Town town)
        {
            day=town.Day;
            tick=town.DayTick;
            route=town.Destination;
            shortage=town.FarmNeedsSeed;
            carrying=town.Contract==ContractState.Carrying;
            returning=town.FindInTransit;
        }

        internal void Finish(Town town,ref TickChanges changes)
        {
            changes.NewDay=day!=town.Day;
            changes.SupperServed=tick<Town.SupperTick && town.DayTick>=Town.SupperTick;
            changes.NeedsSeed=!shortage && town.FarmNeedsSeed;
            changes.ParcelExpired=carrying && changes.NewDay;
            if(route>=0 && (town.Destination<0 || (!returning && town.FindInTransit)))
            {
                changes.JourneyDestination=route;
                changes.ScoutReturned=town.Destination<0;
                changes.BroughtFind=returning;
            }
        }
    }
}
