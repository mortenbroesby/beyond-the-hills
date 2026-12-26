using System;
using System.Linq;
using Hills;

static class CopperSupplyChecks
{
    static void Check(bool ok,string message)
    {
        if(!ok) throw new Exception(message);
    }

    static void Wait(Town t,Func<bool> done)
    {
        for(int i=0;i<5000;i++)
        {
            if(done()) return;
            t.Tick(.05f);
        }
        throw new Exception($"Bench {t.Bench} {t.BenchStatus} · "+string.Join(", ",t.Sites.Select(s=>s.Status))+" · "+string.Join(", ",t.Workers.Select(w=>w.Status))+" · "+t.Day+" day "+t.Available(Good.Plank)+" planks");
    }

    public static void Run()
    {
        var t0=new Town();
        int reserve=ProductionCatalog.Building(Kind.Woodcutter).Planks+ProductionCatalog.Building(Kind.Sawmill).Planks;
        t0.SetStock(Good.Plank,reserve);
        Check(t0.OrderBench(HandBatch.Gear),"Queue while protected");
        t0.Tick(6);
        Check(t0.Gears==0 && t0.CancelBench(),"Starter planks protected");
        t0.SetStock(Good.Plank,reserve+1);
        t0.OrderBench(HandBatch.Gear);
        Wait(t0,()=>t0.BenchTicks>0);
        t0.Workers.Single(w=>w.Task==Work.Bench).GoHome();
        Wait(t0,()=>t0.Gears==1);
        Check(t0.Available(Good.Plank)==reserve,"Interrupted worker does not spend twice");

        var mine=new Town();
        var pit=new Site{Kind=Kind.Quarry,Complete=true,X=-4,Z=-1};
        mine.RegisterSite(pit);
        mine.Veins[0]=1;
        Check(mine.SetCopper(pit,true),"Shared last unit");
        // Fill the hall with only a partial stack of copper left.
        foreach(var chest in mine.Sites[0].Chests)
        {
            Array.Fill(chest.Slots,new PackSlot{Good=Good.Stone,Count=20});
        }
        mine.Sites[0].Chests[0].Slots[0]=new PackSlot{Good=Good.Copper,Count=1};
        Check(mine.SpaceFor(Good.Stone)==0 && mine.SpaceFor(Good.Copper)>0,"Separate chest capacities");
        Wait(mine,()=>mine.Workers.Any(w=>w.Product==Good.Copper && w.Task==Work.Processing));
        var cutter=mine.Workers.First(w=>w.Product==Good.Copper);
        cutter.Timer=1;
        Check(mine.TakeControl(mine.Workers.FindIndex(w=>w.Task==Work.Idle)),"Personal miner");
        var miner=mine.Workers[mine.Controlled];
        miner.Slots[0]=new PackSlot{Tool=Gear.Pickaxe,Count=1};
        miner.Equipped=0;
        miner.X=pit.GateX;
        miner.Z=pit.GateZ;
        mine.Depth=1;
        Check(mine.StartMining(Good.Copper),"Start personal swing");
        mine.Tick(.05f);
        Check(mine.Veins[0]==1 && mine.Carried(Good.Copper)==0,"Respect last personal swing");
        mine.ReleaseControl();
        Wait(mine,()=>mine.Carried(Good.Copper)==1);
        Check(mine.Veins[0]==0 && mine.Available(Good.Copper)==1,"Only extracted load is in transit");
        mine.SetCopper(pit,false);
        Wait(mine,()=>mine.Available(Good.Copper)==2);
        mine.SetCopper(pit,true);
        pit.StockTarget=0;
        mine.Tick(10);
        Check(mine.Available(Good.Copper)==2 && mine.Veins[0]==0,"No copper regenerated");
        var founded=CommunityChecks.Arrived();
        Check(founded.FoundVillage(false),"Found the first village");
        founded.ReleaseControl();
        Wait(founded,()=>founded.HallReady);
        Check(founded.Place(Kind.Woodcutter,-17,0) && founded.Place(Kind.Sawmill,-7,0),"Timber near the new hall");
        Wait(founded,()=>founded.SparePlanks>=2 && founded.Sites[2].Complete);
        Check(founded.Place(Kind.Quarry,-12,-5),"Founders place quarry");
        founded.Prioritize(3);
        Wait(founded,()=>founded.Sites[3].Complete);
        Check(founded.SetCopper(founded.Sites[3],true),"Founders mine copper");
        founded.Priority=3;
        Wait(founded,()=>founded.Available(Good.Copper)==2);
        founded.SetCopper(founded.Sites[3],false);
        founded.Priority=0;
        foreach(var part in new[]{HandBatch.Ingot,HandBatch.Wire,HandBatch.Gear})
        {
            Check(founded.OrderBench(part),"Founders order "+part);
            Wait(founded,()=>founded.Bench==HandBatch.None);
        }
        Check(founded.Wire==4 && founded.Gears==1 && founded.Controlled<0,"Founders supply parts in Village");

        foreach(var map in Enum.GetValues<Valley>())
        {
            var t=Town.NewSettlement(0,map,Difficulty.Easy);
            t.ReleaseControl();
            t.SetPlanning(false);
            foreach(var kind in new[]{Kind.Woodcutter,Kind.Sawmill,Kind.Quarry})
            {
                bool placed=false;
                for(int r=2;r<=10 && !placed;r++)
                for(int x=-r;x<=r && !placed;x++)
                for(int z=-r;z<=r && !placed;z++)
                    if(Math.Max(Math.Abs(x),Math.Abs(z))==r && (kind!=Kind.Woodcutter || t.TreeDistance(x,z,0)>=0))
                        placed=t.Place(kind,x,z);
                Check(placed,"Place "+kind+" on "+map);
                Wait(t,()=>t.Sites[^1].Complete);
            }
            var quarry=t.Sites[^1];
            quarry.StockTarget=8;
            Check(t.SetCopper(quarry,true) && quarry.StockTarget==2,"Copper target");
            Wait(t,()=>t.Available(Good.Copper)==2);
            t.Tick(6);
            Check(t.Available(Good.Copper)==2 && t.Carried(Good.Copper)==0,"No overshoot in transit");
            Check(t.Veins[0]==4 && t.SetCopper(quarry,false) && quarry.StockTarget==8,"Shared seam and stone target");
            Check(t.OrderBench(HandBatch.Ingot) && t.CancelBench(),"Cancel unpaid order");
            Check(t.Available(Good.Copper)==2 && t.OrderBench(HandBatch.Ingot),"Order smelt");
            Wait(t,()=>t.BenchTicks>0);
            Check(!t.CancelBench() && t.Available(Good.Copper)==0,"Charge once");
            Wait(t,()=>t.CopperIngots==1);
            Check(t.OrderBench(HandBatch.Wire),"Order wire");
            Wait(t,()=>t.Wire==4);
            Check(t.OrderBench(HandBatch.Gear),"Order gear");
            Wait(t,()=>t.Gears==1);
            Check(t.CopperIngots==0 && t.ValidBench() && t.Controlled<0,"Complete Village chain");
        }
        Console.WriteLine("Passed Village copper to wire and gears on every map.");
    }
}
