using System;
using System.Text.Json;
using Hills;

static class TrollCaveChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }

    static Town Restore(Town town)
    {
        var options=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
        var restored=JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(town,options),options);
        Check(restored.ValidCave(),"Restore cave");
        return restored;
    }

    public static void Run()
    {
        var t=Town.NewValley();
        foreach(var map in Enum.GetValues<Valley>())
        foreach(var mode in Enum.GetValues<Difficulty>())
        {
            t=Town.NewValley(0,map,mode);
            Check(t.HasWoodenSpear && t.ValidCave() && !t.EnterCave() && !t.CaveAction(),"No remote cave");
            var gate=t.SecretAt(Secret.Ruins);
            t.Tick(1);
            Check(t.MoveTo(gate.X,gate.Z+1)=="","Reach ruins");
            for(int i=0;i<2000 && t.HasTarget;i++) t.Tick(.05f);
            Check(t.EnterCave() && !t.EnterCave(),"Voluntary entrance");
        }
        void Step(int ticks)
        {
            for(int i=0;i<ticks;i++) t.Tick(.05f);
            Check(t.ValidCave(),"Consistent encounter");
        }
        void Walk(int x,int z)
        {
            Check(t.CaveMove(x,z),"Floor target");
            for(int i=0;i<600 && (Math.Abs(t.Cave.X-x)>.05 || Math.Abs(t.Cave.Z-z)>.05);i++) Step(1);
            Check(Math.Abs(t.Cave.X-x)<.06 && Math.Abs(t.Cave.Z-z)<.06,$"Route to {x},{z} stopped at {t.Cave.X},{t.Cave.Z}");
        }
        void Meet(int x,int z)
        {
            Check(t.CaveMove(x,z),"Pursue");
            for(int i=0;i<300 && !(t.Cave.Enemy?.Windup>0);i++) Step(1);
            Check(t.Cave.Enemy?.Windup>0 && t.Cave.Enemy.Health==3,"Walk safely into warning");
        }
        void Fight()
        {
            var c=t.Cave;
            var g=c.Enemy;
            Step(g.Windup-6);
            Check(t.CaveGuard(),"Guard");
            Step(6);
            Check(c.Health==100 && g.Counter>0 && t.CaveAction() && g.Health==1 && !t.CaveAction(),"Timed counter");
            Step(9);
            Check(t.CaveAction(),"Finish");
            Step(9);
            Check(c.Ore!=null && !c.ChestOpen,"Drop");
        }
        Check(!t.CaveMove(21,21) && !t.CaveMove(12,-15) && !t.CaveAction(),"Walls, chest and safe entrance");
        Check(t.CaveMove(-12,-6),"Start distant tap");
        t.Tick(.05f,1,0);
        float stopped=t.Cave.X;
        Step(4);
        Check(stopped>0 && t.Cave.X==stopped && t.Cave.Z==CaveTrail.StartZ,"Stick overrides tap and release stops");
        Meet(0,2);
        Step(250);
        Check(t.Cave.Defeated && !t.Cave.Active && t.EnterCave(),"Defeat");
        Meet(0,2);
        var foe=t.Cave.Enemy;
        float dx=t.Cave.X-foe.X,dz=t.Cave.Z-foe.Z;
        float length=MathF.Sqrt(dx*dx+dz*dz);
        for(int i=0;i<15;i++) t.Tick(.05f,dx/length,dz/length);
        Check(t.Cave.Health==100 && foe.Recovery>0,"Dodge committed strike");
        Meet(0,2);
        t=Restore(t);
        Fight();
        var hero=t.Workers[t.Adventurer];
        Array.Fill(hero.Slots,new PackSlot{Tool=Gear.Axe,Count=1});
        Check(!t.TakeCaveOre() && t.Cave.Ore!=null,"Full pack");
        var springRoute=t;
        t=Restore(t);
        t.LeaveCave();
        Check(t.EnterCave(),"Return for missed ore");
        Walk(0,2);
        Meet(10,-10);
        Fight();
        Walk(12,-14);
        Check(t.CaveAction() && !t.Cave.Guards[0].Taken && !t.Cave.Guards[1].Taken,"Direct route with full pack");
        t=Restore(t);
        t.Workers[t.Adventurer].Slots[0]=default;
        Walk(0,2);
        Walk((int)Math.Round(t.Cave.Guards[0].X),(int)Math.Round(t.Cave.Guards[0].Z));
        Check(t.TakeCaveOre() && !t.TakeCaveOre(),"Collect missed drop after chest");
        t=springRoute;
        hero.Slots[0]=default;
        Check(t.TakeCaveOre() && !t.TakeCaveOre(),"Single drop");
        t.Cave.Health=75;
        Walk(-12,-6);
        Check(t.CaveAction() && t.Cave.Health==100,"Drink");
        Walk(0,-9);
        Meet(10,-10);
        Fight();
        Check(t.TakeCaveOre() && hero.Ore==4,"Second ore");
        Walk(12,-13);
        int coins=t.Coins;
        Check(!t.CaveAction(),"Out of range");
        Walk(12,-14);
        Check(t.CaveAction() && t.Coins==coins+12 && !t.CaveAction(),"Chest once");
        t=Restore(t);
        Walk(0,15);
        t.LeaveCave();
        Check(t.EnterCave() && t.Cave.Cleared==2 && t.Cave.ChestOpen,"Persistent rewards");
        t.Cave.Health=101;
        Check(!t.ValidCave(),"Invalid health");
        Console.WriteLine("Passed continuous troll cave, dodge, guard, counter and persistent loot.");
    }
}
