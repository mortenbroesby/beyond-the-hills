namespace Hills
{
    public readonly struct StudyRules
    {
        readonly int[] progress;
        internal StudyRules(int[] progress) => this.progress=progress;

        internal static int Cost(Study topic) => topic==Study.Practice ? 400 : 800;
        internal bool Learned(Study topic) => progress[(int)topic]==Cost(topic);

        internal const int Count=(int)Study.Rivercraft+1;
        public static Study? Prerequisite(Study topic) => topic switch
        {
            Study.Practice => null,
            Study.Smoking => Study.Milling,
            Study.Nursery or Study.Joinery => Study.Sawing,
            Study.Hospitality => Study.Joinery,
            Study.Rivercraft => Study.Handcarts,
            _ => Study.Practice
        };

        internal bool CanStudy(Study topic) => (uint)topic<Count &&
            (Prerequisite(topic) is not Study required || Learned(required));

        internal bool Follows(Study current,Study next) => (uint)next<Count && next!=current && !Learned(next) &&
            (CanStudy(next) || Prerequisite(next)==current);
    }
}
