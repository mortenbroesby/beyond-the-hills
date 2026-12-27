namespace Hills
{
    public readonly struct StudyRules
    {
        internal const int Count=(int)Study.TimberFraming+1;
        readonly bool[] learned;
        internal StudyRules(bool[] learned) => this.learned=learned;
        internal bool Learned(Study topic) => (uint)topic<Count && learned[(int)topic];
    }
}
