using System;
using Hills;

static class SiteNumberChecks
{
    internal static void Run()
    {
        var t=Town.NewValley(7,Valley.Meadow,Difficulty.Easy);
        t.TakeCharge();
        t.Trees.Clear();
        if(!t.ValidSiteNumbers() || !Town.NewValley(7,Valley.Meadow,Difficulty.Hard).ValidSiteNumbers() ||
            !t.Place(Kind.Bakery,-5,0) || t.Place(Kind.Bakery,-5,0) || !t.Place(Kind.Bakery,0,-5) ||
            t.Sites[2].Number!=3) throw new Exception("Only accepted plans take numbers");
        t.Cancel(1);
        t=BreadRouteChecks.Copy(t);
        if(t.Sites[1].Number!=3 || !t.Place(Kind.Bakery,-5,0) || t.Sites[2].Number!=4)
            throw new Exception("Earlier cancellation changed bakery number");
        t.Sites[2].Complete=true;
        if(!t.Demolish(2)) throw new Exception("Remove latest bakery");
        t=BreadRouteChecks.Copy(t);
        if(!t.Place(Kind.Bakery,-5,-5)) throw new Exception("New plot blocked");
        if(t.Sites[2].Number!=5 || !t.ValidSiteNumbers())
            throw new Exception("Retired number reused after restore");
        t.Sites[2].Number=3;
        if(t.ValidSiteNumbers()) throw new Exception("Duplicate number");
        t.Sites[2].Number=6;
        if(t.ValidSiteNumbers()) throw new Exception("Counter behind newest site");
        Console.WriteLine("Passed permanent workplace numbers");
    }
}
