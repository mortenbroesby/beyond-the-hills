using System;
using System.Linq;
using Hills;

static class PoleChecks
{
    static void Check(bool ok,string message)
    {
        if(!ok) throw new Exception(message);
    }

    public static void Run()
    {
        var t=new Town();
        t.Poles.AddRange(new[]{new Pole(0,0),new Pole(8,0),new Pole(0,8),new Pole(8,8)});
        var a=t.PowerGrid();
        Check(a.Groups==1 && a.Spans.Count==3,"Eight-tile tree");
        t.Poles.Reverse();
        Check(a.Spans.SequenceEqual(t.PowerGrid().Spans),"Equal distances use stable coordinates");
        t.Poles.Clear();
        t.Poles.AddRange(new[]{new Pole(-6,0),new Pole(6,0)});
        var mill=new Site { Kind=Kind.Sawmill };
        t.RegisterSite(mill);
        Check(t.PowerGrid().Leads.Count==0,"No lead before completion");
        mill.Complete=true;
        var split=t.PowerGrid();
        Check(split.Groups==2 && split.Leads.Single().Post.X==-6,"Six-tile lead cannot bridge groups");
        Check(t.PowerGrid(new Pole(0,2)).Groups==1 && split==t.PowerGrid(),"Preview does not commit");
        t.Poles.RemoveAt(0);
        Check(t.PowerGrid().Leads.Single().Post.X==6,"Reattach");
        t.Poles[0]=new Pole(6,1);
        Check(t.PowerGrid().Leads.Count==0,"Outside circular range");
        t.Poles.Add(new Pole(-2,0));
        Check(t.PowerGrid().Groups==2,"Outside pole range");

        t.Poles.Clear();
        t.Poles.AddRange(new[]{new Pole(0,4),new Pole(-8,4),new Pole(8,4)});
        var linked=t.PowerGrid();
        var remove=t.PowerGrid(new Pole(0,4));
        Check(linked.Groups==1 && linked.Leads.Count==1 && remove.Groups==2 && remove.Leads.Count==0,
            "Preview removal splits a group and drops a lead");
        Check(remove==t.PowerGrid(new Pole(0,4)) && linked==t.PowerGrid(),"Repeated previews preserve the current layout");
        t.Sites.Remove(mill);
        Check(t.PowerGrid().Leads.Count==0,"Demolition removes service");

        foreach(var map in Enum.GetValues<Valley>())
        {
            var v=Town.NewSettlement(0,map,Difficulty.Easy);
            v.ReleaseControl();
            var pos=(from i in Enumerable.Range(-7,15) from j in Enumerable.Range(-7,15)
                where v.PoleGround(i,j) select (i,j)).First();
            int x=pos.i,z=pos.j;
            int reserve=ProductionCatalog.Building(Kind.Woodcutter).Planks+ProductionCatalog.Building(Kind.Sawmill).Planks;
            v.SetStock(Good.Plank,reserve+1);
            Check(!v.ChangePole(x,z,false) && v.SparePlanks==1,"Missing wire");
            v.SetStock(Good.Plank,reserve);
            v.Wire=1;
            Check(!v.ChangePole(x,z,false) && v.Wire==1,"Protected timber");
            v.SetStock(Good.Plank,reserve+1);
            Check(!v.ChangePole(v.Sites[0].X,v.Sites[0].Z,false) && !v.ChangePole(int.MaxValue,z,false),"Occupied or invalid");
            Check(v.ChangePole(x,z,false) && !v.ChangePole(x,z,false) && v.Wire==0 && v.SparePlanks==0,"Pay once");
            Check(!v.CanRoad(x,z) && !v.GardenGround(x,z) && !v.CanPlace(Kind.Cottage,x,z) && v.ValidPoles(),"Footprint");
            v.Poles.Add(new Pole(x,z));
            Check(!v.ValidPoles(),"Reject duplicate");
            v.Poles[1]=new Pole(v.Sites[0].X,v.Sites[0].Z);
            Check(!v.ValidPoles(),"Reject occupied post");
            v.Poles.RemoveAt(1);
            Check(v.ChangePole(x,z,true) && !v.ChangePole(x,z,true) && v.Wire==1 && v.SparePlanks==1,"Return once");
            Check(v.ChangePole(x,z,false),"Rebuild");
            foreach(var chest in v.Sites[0].Chests)
                Array.Fill(chest.Slots,new PackSlot{Good=Good.Stone,Count=20});
            Check(!v.ChangePole(x,z,true) && v.Wire==0 && v.HasPole(x,z),"No room for refund");
        }
        Console.WriteLine("Passed reversible poles, stable spans, isolated networks and sawmill leads.");
    }
}
