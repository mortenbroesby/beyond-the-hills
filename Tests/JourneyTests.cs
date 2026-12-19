using Hills;
using System;
public static class JourneyTests
{
    static void Check(bool ok) { if (!ok) throw new Exception("Journey state invalid"); }
    public static void Run()
    {
        var t = new Town();
        Check(!t.Depart(true) && !t.DepartFar());
        t.Stock[(int)Good.Bread] = 2;
        Check(!t.Depart(true) && t.Available(Good.Bread) == 2);
        Check(t.Depart(false));
        t.Tick(7);
        Check(t.Journey == Journey.Fight);
        t.Tick(24);
        Check(t.Journey == Journey.Home && !t.Passage && !t.Recipe);
        t.Stock[(int)Good.Bread] = 2;
        Check(t.Depart(false));
        for (int i=0; i<480 && !t.Passage; ++i) {
            if (t.Journey == Journey.Fight) { if (t.BlowIn < .65f) t.Dodge(); else t.Strike(); }
            t.Tick(.05f);
        }
        Check(t.Passage && !t.Recipe);
        t.Tick(12);
        Check(t.Journey == Journey.Mill && !t.Recipe);
        t.ReturnHome(); t.Tick(22);
        Check(t.Recipe && t.Journey == Journey.Home);
        var r = new Town();
        r.Scout(); r.Tick(2); r.ReturnHome(); r.Tick(8);
        Check(r.Journey == Journey.Home && !r.Recipe);
        Console.WriteLine("Passed guardian, recovery, tactical combat, discovery and recall.");
    }
}
