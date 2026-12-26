using System;
using Hills;

static class CrownAccessChecks
{
    public static void Run()
    {
        var t=Town.NewValley(17,Valley.Crown,Difficulty.Easy);
        t.SetPlanning(false);
        t.ReleaseControl();
        t.Trees.Clear();
        Array.Fill(t.Discovered,-1);
        void Built(Kind kind,int x,int z) => t.Sites.Add(new Site {Kind=kind,X=x,Z=z,Complete=true});
        Built(Kind.Sawmill,-5,5);
        Built(Kind.FamilyCottage,1,6);
        Built(Kind.FamilyCottage,-2,4);
        if(t.CanPlace(Kind.FamilyCottage,-2,7) || t.Place(Kind.FamilyCottage,-2,7))
            throw new Exception("Fourth cottage would seal the door at -2,5");
        if(t.CanPlace(Kind.FamilyCottage,-2,7,0,out bool sealedDoor) || !sealedDoor || t.Sites.Count!=4)
            throw new Exception("Explain blocked access and leave the plan unchanged");
        var old=t.Sites[3];
        t.Sites.RemoveAt(3);
        if(!t.CanPlace(Kind.FamilyCottage,-2,7)) throw new Exception("Recheck after removal");
        t.Sites.Add(old);
        if(!t.Place(Kind.FamilyCottage,-2,7,2) || t.TravelTime(0,1,-2,5)<0)
            throw new Exception("Rotating must preserve a walkable passage");
        Console.WriteLine("Passed Stone Crown gate access");
    }
}
