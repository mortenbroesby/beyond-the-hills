using System;
using Hills;

static class BuildingRuleChecks
{
    public static void Run()
    {
        foreach(var kind in Enum.GetValues<Kind>())
        {
            // Approved yard, room, storeys, beds, outdoor access and price before extraction.
            var expected=kind switch
            {
                Kind.Hall          => (5,6,17,16,1,0,false,1,0),
                Kind.Woodcutter    => (3,3,11, 9,1,0,true, 1,0),
                Kind.Sawmill       => (5,3,19, 9,1,0,true, 3,1),
                Kind.Quarry        => (3,3,11, 9,1,0,true, 1,0),
                Kind.Farm          => (3,2,13, 9,1,0,false,1,0),
                Kind.Windmill      => (3,3, 7, 9,1,0,false,1,2),
                Kind.Bakery        => (3,3,11, 9,1,0,false,1,2),
                Kind.Cottage       => (2,3, 9, 9,1,2,false,1,0),
                Kind.Fishery       => (3,3, 7, 7,1,0,true, 1,0),
                Kind.Warehouse     => (4,4,15,13,1,0,false,4,2),
                Kind.School        => (3,3,11, 9,1,0,false,1,0),
                Kind.Kiln          => (3,3, 9, 7,1,0,false,1,1),
                Kind.Blacksmith    => (3,3,11, 9,1,0,true ,1,1),
                Kind.Carpenter     => (3,3,11, 9,1,0,false,1,0),
                Kind.HaulingPost   => (3,3,11, 7,1,0,true, 1,0),
                Kind.Tavern        => (3,3,13, 9,1,0,false,1,1),
                Kind.Forester      => (3,3, 9, 9,1,0,true, 1,0),
                Kind.FamilyCottage => (3,4,13, 9,1,4,false,2,1),
                Kind.Longhouse     => (5,3,19, 9,1,6,false,3,1),
                Kind.LoftHouse     => (3,3,11, 9,3,6,false,4,2),
                Kind.Forager       => (3,3, 7, 7,1,0,false,1,0),
                Kind.Sauna         => (3,3,11, 9,1,0,true, 1,1),
                _ => throw new Exception("Missing rules for "+kind)
            };
            var site=new Site { Kind=kind };
            if(site.Enterable || site.HomeBeds!=0) throw new Exception("Unfinished "+kind);
            site.Complete=true;
            var (width,depth)=Town.Dimensions(kind);
            var cost=new BuildingCost(kind);
            var actual=(width,depth,site.RoomWidth,site.RoomRows,site.Levels,site.HomeBeds,site.Outdoor,cost.Planks,cost.Stone);
            if(actual!=expected || site.Enterable==site.Outdoor || Town.StoneCost(kind)!=cost.Stone)
                throw new Exception($"Building rules for {kind}: {actual} expected {expected}");
            for(int facing=0;facing<4;facing++)
            {
                var yard=Town.Yard(0,0,kind,facing);
                if(yard.Width!=width*Town.Subdivisions || yard.Height!=depth*Town.Subdivisions)
                    throw new Exception($"Rotated yard {kind} {facing}");
                if(kind is Kind.FamilyCottage or Kind.Hall)
                {
                    int x=Town.GateX(0,facing,kind), z=Town.GateZ(0,facing,kind);
                    var body=Town.Body(0,0,facing,kind);
                    if(Math.Abs(x)+Math.Abs(z)!=1 || body.Contains(Town.Fine(x),Town.Fine(z)) ||
                        !body.Contains(Town.Fine(-2*x),Town.Fine(-2*z)))
                        throw new Exception($"{kind} rear row or open gate {facing}");
                }
                (width,depth)=(depth,width);
            }
        }
        Console.WriteLine("Passed building rules across all kinds and bearings.");
    }
}
