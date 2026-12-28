namespace Hills
{
    public sealed partial class ValleyGame
    {
        Valley chosenValley;
        const string HighlandsName="Grassy Highlands";
        string LandscapeName => town.Hillside ? HighlandsName : ValleyName(town.Map);
        static string ValleyName(Valley map) => ValleyDefinition.For(map).Name;
    }
}
