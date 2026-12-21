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
        public bool KeeperWoke { get; internal set; }
        public bool OfferingMade { get; internal set; }
        public bool ParcelExpired { get; internal set; }
        public bool RecipeUnlocked { get; internal set; }
        public int? JourneyDestination { get; internal set; }
        public bool ScoutReturned { get; internal set; }
        public bool BroughtFind { get; internal set; }
    }
}
