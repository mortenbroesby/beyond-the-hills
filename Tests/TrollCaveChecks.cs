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
        void Door()
        {
            Check(t.CaveMove(0,t.Cave.DoorZ),"Walk to arch");
            Step(55);
            Check(t.CaveAction(),"Use arch or chest");
        }
        void Fight()
        {
            for(int i=0;i<120 && t.Cave.Windup==0;i++) Step(1);
            Check(t.Cave.TrollHealth==3 && t.Cave.Windup==14 && t.CaveGuard(),"Guard a warned attack");
            Step(t.Cave.Windup);
            Check(t.Cave.Health==100 && t.Cave.Stamina<100,"Guard absorbs hit");
            for(int i=0;i<3;i++)
            {
                Check(t.CaveAction() && !t.CaveAction(),"Deliberate thrust with cooldown");
                Step(12);
            }
            Check(t.Cave.OreWaiting && !t.Cave.ChestOpen,"Ore drop");
        }
        int before=t.DayTick;
        t.Tick(.1f,1,1);
        Check(t.DayTick>before && t.AtSecret(Secret.Ruins) && t.Cave.X==0,"Live village and safe walk");
        Check(!t.CaveAction() && !t.CaveGuard(),"Approach before interacting");
        Door();
        Step(800);
        Check(!t.Cave.Active && t.Cave.Defeated && t.EnterCave(),"Safe defeat and retry");
        Door();
        Fight();
        t=Restore(t);
        var hero=t.Workers[t.Adventurer];
        Array.Fill(hero.Slots,new PackSlot{Tool=Gear.Axe,Count=1});
        Check(!t.TakeCaveOre() && t.Cave.OreWaiting,"Full pack retains drop");
        var skipped=Restore(t);
        Door();
        Check(t.Cave.Room==TrollCave.Fork,"Fork reached");
        Door();
        Fight();
        Door();
        Check(t.Cave.ChestOpen && t.Cave.OreWaiting && t.Cave.Z>=-2.2f,
            "Direct route and chest with full pack, no clipping");
        int paid=t.Coins;
        t=Restore(t);
        t.LeaveCave();
        t.Workers[t.Adventurer].Slots[0]=default;
        Check(t.EnterCave(),"Return for ore after opening chest");
        Door();
        Check(t.TakeCaveOre() && !t.TakeCaveOre(),"Passage ore after return");
        Door();
        Door();
        Check(t.TakeCaveOre() && !t.TakeCaveOre() && t.Workers[t.Adventurer].Ore==4,"Vault ore after return");
        t.CaveMove(0,t.Cave.DoorZ);
        Step(55);
        Check(!t.CaveAction() && t.Coins==paid,"No repeat coins after returning for ore");
        t=skipped;
        hero=t.Workers[t.Adventurer];
        hero.Slots[0]=default;
        Check(t.TakeCaveOre() && hero.Ore==2 && !t.TakeCaveOre(),"First drop only once");
        t.LeaveCave();
        Check(t.EnterCave(),"Return");
        Door();
        Check(t.Cave.TrollHealth==0 && !t.Cave.OreWaiting,"Cleared room");
        Door();
        void Blue()
        {
            Check(t.CaveMove(-2.5f,0),"Walk to blue arch or water");
            Step(55);
            Check(t.CaveAction(),"Use blue arch or spring");
        }
        t.Cave.Health=75;
        Blue();
        Check(t.Cave.Room==TrollCave.Spring,"Optional spring");
        Blue();
        Check(t.Cave.Health==100 && t.Cave.Stamina==100,"Drink at spring");
        Door();
        Door();
        Fight();
        Check(t.TakeCaveOre() && hero.Ore==4,"Second drop");
        int coins=t.Coins;
        Door();
        Check(t.Coins==coins+12 && t.Cave.ChestOpen && !t.CaveAction(),"Single chest");
        t=Restore(t);
        Check(!t.CaveAction() && t.Coins==coins+12 && t.Workers[t.Adventurer].Ore==4,"Restore rewards");
        t.Cave.Health=101;
        Check(!t.ValidCave(),"Reject invalid health");
        Console.WriteLine("Passed voluntary troll cave, defeat, guard, spear and persistent loot.");
    }
}
