namespace Hills
{
    public sealed partial class ValleyGame
    {
        Valley chosenValley;
        static string ValleyName(Valley map) => ValleyDefinition.For(map).Name;
    }
}
