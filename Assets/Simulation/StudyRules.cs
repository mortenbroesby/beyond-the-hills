namespace Hills
{
    public readonly struct StudyRules
    {
        readonly int[] progress;
        internal StudyRules(int[] progress) => this.progress=progress;

        internal static int Cost(Study topic) => ResearchCatalog.Cost(topic);
        internal bool Learned(Study topic) => progress[(int)topic]==Cost(topic);

        internal const int Count=(int)Study.TimberFraming+1;
        public static Study? Prerequisite(Study topic) => ResearchCatalog.Prerequisite(topic);

        internal Study? Next(Study goal)
        {
            if(Learned(goal)) return null;
            while(Prerequisite(goal) is Study prior && !Learned(prior)) goal=prior;
            return goal;
        }

        public static bool OnPath(Study goal,Study candidate)
        {
            for(Study? step=goal;step.HasValue;step=Prerequisite(step.Value))
                if(step.Value==candidate) return true;
            return false;
        }

        internal bool CanStudy(Study topic) => (uint)topic<Count &&
            (Prerequisite(topic) is not Study required || Learned(required));

        internal bool Follows(Study current,Study next) => (uint)next<Count && next!=current && !Learned(next) &&
            (CanStudy(next) || Prerequisite(next)==current);
    }
}
