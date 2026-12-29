using System;
using System.Linq;
using Hills;

static class HillsideChecks
{
    static void Check(bool ok,string detail)
    {
        if(!ok) throw new Exception("Hillside: "+detail);
    }

    public static void Run()
    {
        Check(ValleyDefinition.Count==1,"one map");
        foreach(bool settled in new[]{false,true})
        {
            var meadow=Town.RiverMeadow(9,Difficulty.Normal,settled,highlands:false);
            var flat=BreadRouteChecks.Copy(meadow);
            Check(!flat.Hillside && flat.Rise(-9,-14)==0 && flat.SoloJourney!=settled &&
                SettlementCheckpoint.Accepts(flat,settled),"flat opening and recovery");
        }
        var village=Town.RiverMeadow(9,Difficulty.Easy,true);
        Check(village.Hillside && SettlementCheckpoint.Accepts(village,true),"village opening");
        Check(village.SunlitRidge && village.Rise(-22,-16)>=13,"rounded summit");
        for(int col=-26;col<=-17;col++)
        {
            Check(village.Rise(col,-16)>=8,"connected crest at "+col);
            for(int row=-20;row<=-10;row++)
                Check(Math.Abs(village.Rise(col,row)-village.Rise(col,row+1))<=3,"broken flank at "+col+","+row);
        }
        // A pre-ridge save has no SunlitRidge field. Rebuild its transient
        // height cache on load and retain the original abrupt shelf.
        var old=Town.RiverMeadow(9,Difficulty.Easy,true);
        old.SunlitRidge=false;
        var legacy=BreadRouteChecks.Copy(old);
        Check(legacy.Rise(-21,-15)==10 && legacy.Rise(-21,-14)==5 &&
            SettlementCheckpoint.Accepts(legacy,true),"original highland shelves");
        foreach(var site in village.Sites)
            Check(village.LevelYard(site.X,site.Z,site.Kind,site.Facing),"supported starting "+site.Kind);
        Check(village.ShapeLand(-5,-13,Earthwork.Raise,0)==null,"edit meadow");
        var resume=BreadRouteChecks.Copy(village);
        Check(resume.SunlitRidge && resume.Rise(-22,-16)==village.Rise(-22,-16) &&
            resume.Rise(-5,-13)==village.Rise(-5,-13) && SettlementCheckpoint.Accepts(resume,true),"meadow recovery");
        foreach(bool steer in new[]{true,false})
        {
            var solo=Town.RiverMeadow(9,Difficulty.Normal,false);
            Check(solo.Rise(-9,-11)>solo.Rise(-9,-10) && SettlementCheckpoint.Accepts(solo,false),"solo opening");
            Check(solo.TravelTime(-9,-10,-9,-11)>solo.TravelTime(-9,-11,-9,-10),"workers still climb");
            var runa=solo.Workers[solo.Player];
            runa.X=-9;
            runa.Z=-10;
            if(steer) solo.Tick(.25f,0,-1);
            else
            {
                Check(solo.MoveTo(-9,-11)=="","choose crest");
                solo.Tick(.25f);
            }
            Check(Math.Abs(runa.Z+(steer ? 11.1f : 11f))<.001f,"flat running pace uphill "+steer);
        }
        for(int id=1;id<=3;id++)
        {
            resume.Map=(Valley)id;
            Check(!SettlementCheckpoint.Accepts(resume,true),"retired map "+id);
        }
        var ordinary=Town.NewVillage(9,Difficulty.Easy);
        var t=Town.HillsideVillage();
        Check(t.Hillside && !ordinary.Hillside && t.Rise(-9,-14)>=11 && ordinary.Rise(-9,-14)==0 &&
            ordinary.ShapeLand(-5,-5,Earthwork.Raise,0)!=null,"isolated highlands");
        ordinary.LandEdits=null;
        Check(SettlementCheckpoint.Accepts(ordinary,true),"ordinary save without trial data");
        Check(!t.Planning && t.Steward==-1 && t.Villagers==8,"player controls construction");
        Check(t.Sites.Count(t.InsetHome)==1 && t.Sites.Count(s=>s.IsHome)>=3,"homes");
        foreach(var home in t.Sites.Where(s=>s.IsHome))
            Check(t.Road(home.GateX,home.GateZ) && t.TravelTime(0,1,home.GateX,home.GateZ)>0,"reachable door");
        Check(SettlementCheckpoint.Accepts(t,true),"opening checkpoint");
        OccupiedGround(t);
        BankHouse();
        int stock=t.Available(Good.Stone);
        t.Tick(45);
        Check(t.Available(Good.Stone)>stock,"walking deliveries from the high quarry");
        const int x=-17,z=-7;
        Check(t.Rise(x,z)!=t.Rise(x,z+1) && t.CanPlace(Kind.Cottage,x,z) &&
            !t.CanPlace(Kind.Windmill,x,z),"adaptive housing only");
        Check(t.ShapeLand(x,z,Earthwork.Raise,0)==null && !t.CanPlace(Kind.Cottage,x,z),
            "steep threshold blocks the door");
        Check(t.ShapeLand(x,z,Earthwork.Lower,0)==null && t.Place(Kind.Cottage,x,z),"hillside project");
        var copy=BreadRouteChecks.Copy(t);
        Check(SettlementCheckpoint.Accepts(copy,true) && copy.Rise(x,z)==t.Rise(x,z),"recover sloped project");
        copy.Tick(60);
        Check(copy.Sites.Last().Complete,"construction");
        Check(t.ShapeLand(x,z,Earthwork.Lower,0)!=null && t.ShapeLand(0,0,Earthwork.Raise,0)!=null &&
            t.ShapeLand(t.RiverX(0),0,Earthwork.Raise,0)!=null,"protect sites and water");
        Shape(t);
        Console.WriteLine("Passed hillside siting, earthworks, journeys and recovery.");
    }

    static void BankHouse()
    {
        var t=Town.HillsideVillage();
        const int x=-6,z=-11;
        Check(t.InsetHome(x,z,Kind.FamilyCottage,0) && t.Place(Kind.FamilyCottage,x,z),
            "family cottage above quarry");
        var copy=BreadRouteChecks.Copy(t);
        var house=copy.Sites.Last();
        copy.Tick(90);
        Check(house.Complete && copy.InsetHome(house) && copy.Rise(house.GateX,house.GateZ)<copy.Rise(x,z) &&
            copy.TravelTime(0,1,house.GateX,house.GateZ)>0,"banked home and reachable downhill gate after recovery");
    }

    static void OccupiedGround(Town t)
    {
        var farm=t.Sites.Single(s=>s.Kind==Kind.Farm);
        int rev=t.MapRevision, original=t.Rise(-7,-3);
        var beds=farm.Beds.ToArray();
        Check(t.LandIssue(-7,-3,Earthwork.Level,0)=="Keep the field clear" &&
            t.ShapeLand(-7,-3,Earthwork.Level,0)=="Keep the field clear" &&
            t.Rise(-7,-3)==original && rev==t.MapRevision && t.LandRevision==0 &&
            farm.Beds.SequenceEqual(beds),"protect the entire stroke across sown ground");
        Check(t.ShapeLand(-9,-13,Earthwork.Lower,0)!=null &&
            t.ShapeLand(-8,-5,Earthwork.Raise,0)=="Keep the road clear","gate and road");
        var copy=BreadRouteChecks.Copy(t);
        Check(copy.LandIssue(-17,-7,Earthwork.Lower,0)==null &&
            copy.Place(Kind.Cottage,-17,-7) && copy.ShapeLand(-17,-7,Earthwork.Lower,0)!=null &&
            copy.LandRevision==0,"a new foundation invalidates a preview");
    }

    static void Shape(Town t)
    {
        const int x=-5,z=-13;
        int original=t.Rise(x,z);
        float time=t.TravelTime(x,z+1,x,z);
        void Apply(Earthwork tool,int facing=0)
        {
            int rev=t.LandRevision, map=t.MapRevision;
            string issue=t.LandIssue(x,z,tool,facing);
            Check(issue==null && rev==t.LandRevision && t.ShapeLand(x,z,tool,facing)==null &&
                t.LandRevision==rev+1 && t.MapRevision>map,tool+" "+issue);
        }
        Apply(Earthwork.Raise);
        Check(t.Rise(x,z)==original+1 && t.TravelTime(x,z+1,x,z)>time,"route cost");
        Apply(Earthwork.Lower);
        Apply(Earthwork.Level);
        Check(t.Rise(x,z+1)==original,"level");
        Apply(Earthwork.Lower);
        Apply(Earthwork.Smooth);
        Check(t.Rise(x,z)==original,"smooth hollow");
        Apply(Earthwork.Terrace);
        Check(t.Rise(x,z)%2==0,"terrace");
        int revision=t.LandRevision;
        Check(t.ShapeLand(x,z,Earthwork.Ramp,1)!=null && t.LandRevision==revision && t.Rise(x-1,z)==t.Rise(x+1,z),
            "reject excessive drop without changing terrain");
        Apply(Earthwork.Ramp,3);
        Check(t.Rise(x-1,z)-t.Rise(x+1,z)==2,"rotated ramp");
        var copy=BreadRouteChecks.Copy(t);
        Check(SettlementCheckpoint.Accepts(copy,true) && copy.Rise(x+1,z)==t.Rise(x+1,z),"recover edits");
        copy.LandEdits.Add(copy.LandEdits[0]);
        Check(!SettlementCheckpoint.Accepts(copy,true),"duplicate terrain sample");
        copy.LandEdits.RemoveAt(copy.LandEdits.Count-1);
        copy.LandEdits.Add(new LandHeight{X=-25,Z=-7,Height=1});
        Check(!SettlementCheckpoint.Accepts(copy,true),"out-of-district edit");
        copy.LandEdits.RemoveAt(copy.LandEdits.Count-1);
        copy.Hillside=false;
        Check(!SettlementCheckpoint.Accepts(copy,true),"no edits in ordinary play");
    }
}
