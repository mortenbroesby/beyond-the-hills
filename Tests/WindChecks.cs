using System;
using System.Linq;
using System.Text.Json;
using Hills;

static class WindChecks
{
    static void Check(bool ok,string message)
    {
        if(!ok) throw new Exception(message);
    }

    static Town Cut(bool river,bool craft,bool powered)
    {
        var t=new Town { DayTick=1200 };
        if(craft) t.RiverCraft=RegionalCraft.Millwrights;
        int z=-3;
        int x=river ? t.RiverX(z)-t.HalfWidth(z)-Town.Parcel/2-2 : -4;
        Check((t.MillBank(x,z,1)!=0)==river,"Bank fixture "+x);
        var mill=new Site { Kind=Kind.Sawmill,Complete=true,X=x,Z=z,Facing=1,Motor=powered };
        t.RegisterSite(mill);
        t.Poles.Add(new Pole(x-2,z));
        t.Turbines.Add(new Pole(x-3,z));
        Check(!t.MotorRunning(mill) && t.PowerAt(x,z)==(20,0,0),"Idle system");
        mill.Stores[(int)Good.Log]=1;
        for(int i=0;i<500 && !t.Workers.Any(w=>w.Task==Work.Processing);i++) t.Tick(.05f);
        Check(t.Workers.Any(w=>w.Task==Work.Processing),"Staff the mill");
        return t;
    }

    static int Process(bool river,bool craft,bool powered)
    {
        var t=Cut(river,craft,powered);
        var mill=t.Sites[1];
        Check(t.MotorRunning(mill)==(powered && !craft),"Use only faster drive");
        var operatorAtStart=t.SawOperator(mill);
        float speed=powered && !craft ? (river ? 1.5f : 2f) : 1f;
        Check(operatorAtStart!=null && t.MotorSpeed(mill)==speed,"Current batch speed");
        t.RiverCraft=craft ? RegionalCraft.None : RegionalCraft.Millwrights;
        Check(t.MotorSpeed(mill)==speed && (operatorAtStart.SawBoost==0)==craft,"Keep active drive");
        int tick=0;
        while(mill.MadeToday==0 && tick<120) { t.Tick(.05f); tick++; }
        Check(mill.MadeToday==ProductionCatalog.Batch(Good.Plank).Yield && mill.Logs==0,"One cut");
        return tick;
    }

    static void ForgeChests()
    {
        var t=new Town { DayTick=1200,Charcoal=3,Ore=4 };
        t.Knowledge[(int)Study.Practice]=t.Knowledge[(int)Study.Metalworking]=true;
        var s=new Site { Kind=Kind.Blacksmith,Complete=true,X=-4,Z=0 };
        t.RegisterSite(s);
        var runa=new Worker { Name="Runa",Face=Worker.HeroFace,X=t.HomeX,Z=t.HomeZ };
        t.Player=t.Workers.Count;
        t.Workers.Add(runa);
        Check(t.TakeControl(t.Player) && runa.AddOre(2) && !t.LoadForge(s),"No remote delivery");
        runa.X=s.GateX; runa.Z=s.GateZ;
        Check(t.LoadForge(s) && !t.LoadForge(s) && t.Charcoal==3 && runa.Ore==0 && s.ForgeOre==2,"Shared input");
        Check(t.QueueForge(1) && !t.QueueForge(1),"One three-batch queue");
        for(int i=0;i<1200 && s.ForgeOre<6;i++) t.Tick(.05f);
        Check(s.ForgeOre==6 && t.Ore==0 && t.ValidIndustry(),"Villagers physically stock the queue");
        var json=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
        t=JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,json),json);
        s=t.Sites[1]; runa=t.Workers[t.Player];
        for(int i=0;i<1200 && !s.ForgeOutput;i++) t.Tick(.05f);
        Check(s.ForgeOutput && t.Iron==0 && t.ValidIndustry(),"Shared output");
        t.Suspend(1);
        Check(s.ForgeOutput && t.ValidIndustry(),"Interrupted output stays at site");
        var salvage=JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,json),json);
        Check(salvage.Demolish(1) && salvage.ValidSalvage() &&
            salvage.Recoveries.Sum(r=>r.Freight.IsOre ? r.Freight.Count : 0)==4 &&
            salvage.Recoveries.Sum(r=>r.Freight.IsBar ? r.Freight.Count : 0)==1,"Demolition recovers both stores");
        var old=runa.Slots;
        runa.Slots=Enumerable.Repeat(new PackSlot {Good=Good.Log,Count=1},Town.PackSize).ToArray();
        Check(!t.TakeForgeIron(s) && s.ForgeOutput,"Full pack leaves output alone");
        runa.Slots=old;
        Check(t.TakeForgeIron(s) && !t.TakeForgeIron(s) && runa.ValidPack(),"One collected bar");
        int slot=Array.FindIndex(runa.Slots,item=>item.IsBar);
        runa.X=t.HomeX; runa.Z=t.HomeZ;
        var hall=new RoomVisit(t.Sites[0]);
        hall.SelectChest(hall.House.StoreCell);
        Check(hall.Shared && t.CanOpenChest(hall) && !t.TransferChest(true,slot,true,hall) && runa.Bars==1,
            "Do not strand iron in a public slot");
        Check(slot>=0 && t.GiveSlot(slot) && t.Iron==1 && t.Ore==0 && t.Charcoal==2,"Bar reaches hall once");
        t.Suspend(1);
        Check(t.QueueForge(1),"Restart remaining two smelts");
        for(int i=0;i<2400 && t.Iron<3;i++) t.Tick(.05f);
        Check(t.Iron==3 && !s.ForgeOutput && s.ForgeOre==0 && t.Charcoal==0 && t.ValidIndustry(),"Automatic return");
    }

    static void ForgeDrive()
    {
        foreach(bool water in new[]{false,true})
        {
            var t=new Town { DayTick=1200, Gears=1, Wire=1, Ore=2, Charcoal=1 };
            t.Knowledge[(int)Study.Practice]=t.Knowledge[(int)Study.Metalworking]=true;
            int x=water ? t.RiverX(-3)-t.HalfWidth(-3)-2 : -4;
            var s=new Site { Kind=Kind.Blacksmith,Complete=true,X=x,Z=water ? -3 : 0,Facing=water ? 2 : 0 };
            t.RegisterSite(s);
            Check(t.ForgeWheel(s)==water,"Drive matches river side");
            if(water)
            {
                Check(!t.ForgeWheel(x,-3,0),"Wheel faces inland");
                Check(t.ForgeWheel(x+2,-1,1) && t.ForgeWheel(x+2,-5,3),"Rotated drive faces river");
            }
            else
            {
                t.Poles.Add(new Pole(-4,-2));
                t.Turbines.Add(new Pole(-3,-4));
                Check(t.ChangeMotor(s,false) && t.ValidPower() && t.PowerGrid().Leads.Any(l=>l.Mill==s),"Connect forge motor");
                Check(!t.ChangeFeeder(s,false) && !t.MotorRunning(s),"No automatic or idle forging");
            }
            Check(t.OrderBatch(1),"Order iron");
            for(int i=0;i<600 && !t.Firing(s);i++)
            {
                Check(!t.MotorRunning(s),"Wait for delivery");
                t.Tick(.05f);
            }
            var w=t.FurnaceOperator(s);
            Check(w!=null && w.Metal==MetalLoad.Charge && !t.OrderBatch(1),"Exactly one operator");
            int remaining=w.Timer;
            if(water)
            {
                t.Tick(.15f);
                Check(w.Timer==remaining-4,"Wheel does four work units in three ticks");
            }
            else
            {
                Check(t.MotorRunning(s) && !t.ChangeMotor(s,true),"Staffed forge draws local power");
                var json=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
                t=JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,json),json);
                s=t.Sites[1];
                w=t.FurnaceOperator(s);
                Check(t.ValidPower() && t.MotorRunning(s),"Restored drive");
                t.Tick(.05f);
                Check(w.Timer==remaining-2,"Electric forge advances twice");
                t.Turbines.Clear();
                t.Tick(.05f);
                Check(w.Timer==remaining-3 && !t.MotorRunning(s),"Manual fallback");
            }
            t.Tick(24);
            Check(!t.Firing(s) && t.Ore==0 && t.Charcoal==0 && t.Iron==1,"One returned iron");
            if(!water) Check(t.ChangeMotor(s,true) && t.Gears==1 && t.Wire==1 &&
                !t.PowerGrid().Leads.Any(l=>l.Mill==s),"Recover after work");
        }
    }

    static void Equipment()
    {
        var t=new Town();
        var mill=new Site { Kind=Kind.Sawmill,Complete=true,X=-4,Z=0 };
        t.RegisterSite(mill);
        t.SetStock(Good.Plank,8);
        t.Gears=2;
        t.Wire=1;
        Check(!t.ChangeTurbine(-3,-4,false) && t.Gears==2 && t.Available(Good.Plank)==8,"Missing wire");
        t.Wire=4;
        Check(t.ChangePole(-4,-2,false) && t.ChangeTurbine(-3,-4,false) &&
            t.ChangeMotor(mill,false) && t.ValidPower(),"First circuit");
        Check(!t.PoleGround(-3,-4) && !t.CanRoad(-3,-4) && !t.GardenGround(-3,-4) &&
            !t.TurbineGround(-5,-4) && t.TurbineGround(-6,-4),"Blade clearance");
        Check(t.Available(Good.Plank)==4 && t.Wire==0 && t.Gears==0,"Costs");
        Check(!t.Demolish(1) && t.ChangeMotor(mill,true) && !t.ChangeMotor(mill,true),"Motor recovery");
        t.Turbines.Add(t.Poles[0]);
        Check(!t.ValidPower(),"Reject overlapping tower");
        t.Turbines.RemoveAt(1);
        Check(t.ChangeTurbine(-3,-4,true) && !t.ChangeTurbine(-3,-4,true) &&
            t.ChangePole(-4,-2,true) && t.Available(Good.Plank)==8 && t.Wire==4 && t.Gears==2,"Reclaim once");
        t.Sites[0].Motor=true;
        Check(!t.ValidPower(),"Wrong equipment");
    }

    static void LocalAllocation()
    {
        var t=new Town { DayTick=1800 };
        t.Poles.AddRange(new[]{new Pole(6,0),new Pole(-6,0)});
        t.Turbines.Add(new Pole(0,0));
        Site Connect(int x,int z,int worker)
        {
            var s=new Site { Kind=Kind.Sawmill,Complete=true,Motor=true,X=x,Z=z };
            s.Stores[(int)Good.Log]=1;
            t.RegisterSite(s);
            var w=t.Workers[worker];
            w.SiteIndex=t.Sites.IndexOf(s);
            w.Task=Work.Processing;
            w.Product=Good.Plank;
            w.Timer=30;
            w.SawBoost=2;
            return s;
        }
        // Reverse worker order to ensure a stable result when a single gust is contested.
        var left=Connect(-6,-3,2);
        var other=Connect(-6,3,1);
        var right=Connect(6,3,0);
        Check(t.PowerAt(-6,0)==(10,20,10) && t.PowerAt(6,0)==(0,10,0),"Generator cannot join networks");
        Check(t.MotorRunning(left) && !t.MotorRunning(other) && !t.MotorRunning(right),"First site wins");
        t.Workers[2].Timer=1;
        t.Tick(.05f);
        Check(t.Workers[1].Timer==29 && t.Workers[0].Timer==29,"One consumer per breeze tick");
        t.Tick(.05f);
        Check(t.Workers[1].Timer==27 && t.Workers[0].Timer==28,"Next saw receives released power");
        t.Turbines.Clear();
        Check(t.PowerAt(-6,0)==(0,10,0),"Demand remains on an unpowered network");
        t.Turbines.Add(new Pole(0,1));
        Check(t.PowerAt(-6,0).Generation==0 && t.PowerAt(6,0).Generation==0,"Out of service radius");
    }

    static void Storage()
    {
        var t=new Town { Wire=2,Gears=1 };
        int protectedBoards=ProductionCatalog.Building(Kind.Woodcutter).Planks+
            ProductionCatalog.Building(Kind.Sawmill).Planks;
        t.SetStock(Good.Plank,protectedBoards+2);
        Check(!t.ChangeTurbine(-3,-4,false) && t.Gears==1 && t.Wire==2,"Cannot spend reserved planks");
        t.SetStock(Good.Plank,protectedBoards+3);
        Check(t.ChangeTurbine(-3,-4,false),"Use three spare planks");
        foreach(var chest in t.Sites[0].Chests)
            Array.Fill(chest.Slots,new PackSlot{Good=Good.Stone,Count=20});
        t.Sites[0].Chests[0].Slots[0]=new PackSlot{Good=Good.Plank,Count=18};
        Check(t.SpaceFor(Good.Plank)==2 && !t.ChangeTurbine(-3,-4,true) &&
            t.Wire==0 && t.Gears==0 && t.HasTurbine(-3,-4),"Require room for entire refund");
    }

    public static void Run()
    {
        foreach(bool river in new[]{false,true})
        foreach(bool craft in new[]{false,true})
        {
            int ordinary=Process(river,craft,false),boosted=Process(river,craft,true);
            Check(ordinary==(river ? 60 : 80)/(craft ? 2 : 1) &&
                boosted==Math.Min(40,ordinary),$"Drive {river} {craft}: {ordinary}/{boosted}");
        }
        var t=Cut(true,false,true);
        var mill=t.Sites[1];
        Check(!t.Demolish(1) && !t.ChangeMotor(mill,true),"Keep active drive");
        t.Tick(.05f);
        var json=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
        t=JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,json),json);
        mill=t.Sites[1];
        var saw=t.Workers.Single(w=>w.Task==Work.Processing);
        int timer=saw.Timer;
        t.DayTick=2200;
        Check(t.WindPower==0 && !t.MotorRunning(mill) && t.PowerAt(mill.X,mill.Z)==(0,10,0),"Calm");
        t.Tick(.05f);
        Check(saw.Timer==timer-1 && mill.Logs==1,"Hand fallback");
        t.DayTick=1800;
        t.Tick(.05f);
        Check(saw.Timer==timer-3 && mill.Logs==1,"Recover half tick");
        var pole=t.Poles[0];
        t.Poles.Clear();
        Check(!t.MotorRunning(mill),"Detached");
        t.Tick(.05f);
        Check(saw.Timer==timer-4,"Continue cut");
        t.Poles.Add(pole);
        Check(t.MotorRunning(mill),"Resume cut");
        t.Suspend(1);
        Check(t.PowerAt(mill.X,mill.Z).Demand==0,"Suspended");
        Equipment();
        ForgeDrive();
        ForgeChests();
        Storage();
        LocalAllocation();
        Console.WriteLine("Passed reversible wind equipment, local power, drive comparisons and interrupted cuts.");
    }
}
