using System;
using System.Linq;
using Hills;

static class FurnishingChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }

    public static void Run()
    {
        foreach(var kind in Enum.GetValues<Kind>())
        {
            var site=new Site { Kind=kind };
            site.Furnish();
            Check(site.Floor.Length==195 && site.Floor.All(f=>f==Furnishing.None) &&
                site.Chests.Count==0 && RoomVisit.Valid(site),"Empty construction "+kind);

            site.Complete=true;
            site.Furnish();
            var beds=kind switch {
                Kind.Cottage => new[]{6,18},
                Kind.FamilyCottage => new[]{0,11,52,63},
                Kind.Longhouse => new[]{1,4,7,10,13,16},
                Kind.LoftHouse => new[]{1,8,100,107,199,206},
                _ => Array.Empty<int>()
            };
            var stores=kind switch {
                Kind.Hall => new[]{20,35,58,73,96,111},
                Kind.Warehouse => new[]{16,27,46,57,76,87},
                Kind.Sawmill => new[]{35},
                Kind.Woodcutter => new[]{19},
                Kind.Cottage => new[]{79},
                Kind.FamilyCottage => new[]{17},
                Kind.Longhouse => new[]{85},
                Kind.LoftHouse => new[]{55,158,261},
                _ => Array.Empty<int>()
            };
            var expected=new Furnishing[kind==Kind.Hall ? 342 : kind==Kind.LoftHouse ? 297 : 195];
            foreach(int cell in beds) expected[cell]=Furnishing.Bed;
            foreach(int cell in stores) expected[cell]=Furnishing.Store;
            Check(site.Floor.SequenceEqual(expected) && site.Chests.Select(c=>c.Cell).SequenceEqual(stores)
                && RoomVisit.Valid(site),"Initial layout "+kind);

            var original=site.Chests.ToArray();
            foreach(var chest in original) chest.Slots[0]=new PackSlot {Good=Good.Log,Count=1};
            site.Furnish();
            Check(site.Floor.SequenceEqual(expected) && site.Chests.SequenceEqual(original) &&
                original.All(c=>c.Slots[0].Good==Good.Log && c.Slots[0].Count==1) &&
                RoomVisit.Valid(site),"Repeat furnishing "+kind);

            if(site.RoomWidth*site.RoomRows*site.Levels<expected.Length)
            {
                site.Floor[^1]=Furnishing.Bed;
                Check(!RoomVisit.Valid(site),"Reject padding "+kind);
            }
        }

        var loft=new Site {Kind=Kind.LoftHouse,Complete=true};
        loft.Furnish();
        loft.Chests.Reverse();
        Check(RoomVisit.Valid(loft),"Chest order is independent of level order");
        loft.Chests[0].Cell=loft.Chests[1].Cell;
        Check(!RoomVisit.Valid(loft),"Duplicate address leaves an upper floor without inventory");
        loft.Chests[0]=null;
        Check(!RoomVisit.Valid(loft),"Missing upper inventory");
        Console.WriteLine("PASS Default furnishings, repeat construction and inventory addresses");
    }
}
