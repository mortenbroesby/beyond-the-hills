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

    static void WalkToArch(Town t)
    {
        var runa=t.Workers[t.Adventurer];
        float x=runa.X,z=runa.Z;
        int revision=t.DiscoveryRevision;
        Check(t.WalkToDungeon()=="" && t.GuidingHero && t.HasTarget && !t.Cave.Active,"Route to dungeon");
        Check(!t.EnterCave() && runa.X==x && runa.Z==z && t.DiscoveryRevision==revision,"No remote entry or discovery");
        for(int i=0;i<2000 && t.HasTarget;i++) t.Tick(.05f);
        Check(t.AtSecret(Secret.Ruins) && !t.Cave.Active && t.Ruin==RuinOutcome.Open,"Reach arch without entry or loot");
    }

    public static void Run()
    {
        var solo=Town.NewJourney(9);
        Check(solo.WalkToDungeon()=="","Start solo walk");
        solo.Tick(.5f);
        Check(solo.MoveTo(solo.InnX,solo.InnZ+1)=="","Redirect to inn");
        for(int i=0;i<2000 && solo.HasTarget;i++) solo.Tick(.05f);
        Check(!solo.HasTarget && !solo.EnterCave(),"No entry after changing destination");
        solo.Cave.Active=true;
        Check(!solo.ValidCave(),"Reject a remote cave checkpoint");

        var t=Town.NewValley();
        t.ReleaseControl();
        WalkToArch(t);
        Check(t.EnterCave() && t.CaveMove(-3,13),"Approach copper");
        t.Tick(3);
        Check(t.Cave.Outcrop==0 && !t.MineCaveOre(),"Walking or empty hands never mine");
        var caveMiner=t.Workers[t.Adventurer];
        caveMiner.Slots[0]=new PackSlot {Tool=Gear.Pickaxe,Count=1};
        caveMiner.Equipped=0;
        var packed=Restore(t);
        Array.Fill(packed.Workers[packed.Adventurer].Slots,new PackSlot{Tool=Gear.Pickaxe,Count=1});
        Check(!packed.MineCaveOre() && packed.Cave.MinedMask==0,"Full pack");
        var fitted=Restore(t);
        var equipped=fitted.Workers[fitted.Adventurer];
        equipped.Slots[0].Fit=Fitting.Gold;
        Check(fitted.CaveYield==3 && fitted.MineCaveOre(),"Gold bonus at a cave vein");
        fitted.Tick(4);
        Check(equipped.Count(Good.Copper)==3 && !fitted.MineCaveOre(),"Cave bonus paid once");
        Check(t.MineCaveOre() && t.CaveMove(-3,13) && t.Cave.ExtractionTicks==0 && t.Cave.MinedMask==0,"Cancel swing");
        Check(t.MineCaveOre() && !t.MineCaveOre(),"Single swing");
        t.Tick(.5f);
        t=Restore(t);
        t.Tick(4);
        Check(t.Workers[t.Adventurer].Count(Good.Copper)==2 && t.Cave.MinedMask==1 && !t.MineCaveOre(),"Complete once");
        t.LeaveCave();
        Check(t.EnterCave() && t.Cave.MinedMask==1,"Persist depletion");
        t.Cave.X=t.Cave.GoalX=15;
        t.Cave.Z=t.Cave.GoalZ=-9;
        foreach(var guard in t.Cave.Guards) guard.Health=0;
        Check(t.Cave.VeinOre==Good.Gold && t.MineCaveOre(),"Gold in the deep vein");
        t.Tick(4);
        Check(t.Cave.MinedMask==3 && t.Workers[t.Adventurer].Count(Good.Gold)==2,"Gold recovered");
        foreach(var map in Enum.GetValues<Valley>())
        foreach(var mode in Enum.GetValues<Difficulty>())
        {
            t=Town.NewValley(0,map,mode);
            Check(t.HasWoodenSpear && t.ValidCave() && !t.EnterCave() && !t.CaveAction(),"No remote cave");
            var chart=Town.NewValley(0,map,mode);
            chart.ReleaseControl();
            if(map==Valley.Meadow && mode==Difficulty.Easy)
            {
                Check(chart.SendHero(chart.Adventurer,0) && chart.WalkToDungeon()!="" &&
                    chart.Workers[chart.Adventurer].Task==Work.Explore && chart.Destination==0 && chart.Controlled<0,
                    "Protect scouting trip");
                for(int i=0;i<2000 && chart.Hero!=null;i++) chart.Tick(.05f);
            }
            WalkToArch(chart);
            Check(chart.EnterCave(),"Enter after walking");
            chart=Restore(chart);
            chart.LeaveCave();
            Check(chart.GuidingHero && chart.AtSecret(Secret.Ruins),"Retreat at arch");
            void Defeat(Town visit)
            {
                var hero=visit.Workers[visit.Adventurer];
                var hall=visit.Sites[0];
                int purse=visit.Coins;
                hero.Slots[0]=new PackSlot{Tool=Gear.Axe,Count=1};
                Check(visit.CaveMove(0,2),"Approach troll");
                visit.Tick(24);
                Check(visit.Cave.Defeated && hero.FootX==hall.GateX && hero.FootZ==hall.GateZ &&
                    !visit.HasTarget && visit.Coins==purse && hero.Slots[0].Tool==Gear.Axe && Restore(visit).Cave.Defeated,
                    "Defeat at hall with gear");
            }
            Check(chart.EnterCave(),"Revisit");
            Defeat(chart);
            var gate=t.SecretAt(Secret.Ruins);
            t.Tick(1);
            Check(t.MoveTo(gate.X,gate.Z+1)=="","Reach ruins");
            for(int i=0;i<2000 && t.HasTarget;i++) t.Tick(.05f);
            Check(t.EnterCave() && !t.EnterCave(),"Voluntary entrance");
            Defeat(Restore(t));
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
            Check(t.Cave.Danger && t.Cave.Enemy?.Windup>0 && t.Cave.Enemy.Health==3,"Walk safely into warning");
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
        Check(t.Cave.Guards.Length==5 && t.Cave.Enemy==null,"Five encounters and safe arrival");
        var entrance=t;
        t=Restore(t);
        Walk(21,15);
        Walk(21,-18);
        Walk(14,-18);
        Walk(14,-24);
        Check(!t.CaveMove(16,-24) && !t.CaveMove(12,-24),"Narrow warden passage");
        t=Restore(t);
        Walk(CaveTrail.ChestX,CaveTrail.ChestZ+1);
        Check(t.Cave.Health==100 && t.Cave.Cleared==0 && !t.Cave.Danger && t.Cave.Enemy==null && t.Cave.CanChallenge,
            "Walk past all guards to a peaceful warden");
        foreach(var monster in t.Cave.Guards)
            if(monster.Kind!=TrollCave.Species.Warden) Check(monster.Health==monster.Maximum,"No kills required");
        var bypass=Restore(t);
        Check(t.ChallengeVault(),"Challenge without kills");
        t=Restore(t);
        Step(35);
        Check(t.Cave.Enemy?.Quake==true,"Bypass fight resumes");
        t.LeaveCave();
        Check(Restore(t).Cave.Prize==6,"Bypass wager persists");
        t=bypass;
        Check(t.CaveAction() && Restore(t).Cave.ChestOpen && !t.CaveAction(),"Bypass safe prize once");
        t=entrance;
        Check(!t.CaveMove(21,21) && !t.CaveMove(CaveTrail.ChestX,CaveTrail.ChestZ) && !t.CaveAction(),"Walls, chest and safe entrance");
        Check(t.CaveMove(-12,-6),"Start distant tap");
        t.Tick(.05f,1,0);
        float stopped=t.Cave.X;
        Step(4);
        Check(stopped>0 && t.Cave.X==stopped && t.Cave.Z==CaveTrail.StartZ,"Stick overrides tap and release stops");
        Meet(0,2);
        var retry=Restore(t);
        Step(250);
        Check(t.Cave.Defeated && !t.Cave.Active && !t.EnterCave(),"No arch entry from base");
        t=retry;
        Meet(0,2);
        Check(!t.CaveAction(),"Armoured troll");
        var fight=t;
        for(int tier=1;tier<=2;tier++)
        {
            t=Restore(fight);
            t.CoatTier=tier;
            Step(t.Cave.Enemy.Windup);
            Check(t.Cave.Health==75+3*tier,"coat absorbs impact");
            t=Restore(fight);
            t.SpearTier=tier;
            var target=t.Cave.Enemy;
            Step(target.Windup-6);
            Check(t.CaveGuard(),"guard before upgraded counter");
            Step(6);
            Check(t.CaveAction() && target.Health==0,"upgraded spear counter");
        }
        t=Restore(fight);
        for(int i=0;i<7;i++)
        {
            Check(t.CaveGuard() && !t.CaveGuard(),"Repeated guard respects recovery only");
            Step(9);
        }
        t=fight;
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
        Walk(CaveTrail.ChestX,CaveTrail.ChestZ+1);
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
        Check(t.Cave.Guards[2].Health==2,"Bypass the spring spider");
        Walk(0,-9);
        var spider=t.Cave.Guards[3];
        for(int i=0;i<48 && spider.Windup==0;i++) Step(1);
        int purse=t.Coins;
        Check(spider.Windup>0 && t.Cave.Health==100,"Ranged tell");
        var venom=Restore(t);
        venom.Tick(spider.Windup*.05f+.001f);
        venom=Restore(venom);
        Check(venom.Cave.Health==84,"Venom impact");
        var escape=Restore(venom);
        var invalid=Restore(venom);
        invalid.Cave.Guards[3].Recovery=0;
        Check(!invalid.ValidCave(),"No lingering venom outside recovery");
        for(int i=0;i<24;i++) escape.Tick(.05f,1,0);
        venom.Tick(1.2f);
        Check(venom.Cave.Health==68 && escape.Cave.Health==84,"Leave lingering venom");
        Step(Math.Max(0,spider.Windup-6));
        Check(t.CaveGuard(),"Guard venom");
        Step(7);
        Check(t.Cave.Health==100 && t.Cave.VenomPool==null && t.CaveAction() && spider.Health==0 && t.Coins==purse+3,"Counter and collect spider bounty");
        Step(24);
        Meet(10,-10);
        Fight();
        Check(t.TakeCaveOre() && hero.Ore==4,"Second ore");
        Walk(12,-13);
        int coins=t.Coins;
        Check(!t.CaveAction(),"Out of range");
        Walk(CaveTrail.ChestX,CaveTrail.ChestZ+1);
        var choice=Restore(t);
        Check(t.CaveAction() && t.Coins==coins+12 && !t.CaveAction() && !t.ChallengeVault(),"Chest once");
        var safe=t;
        t=Restore(choice);
        Check(t.ChallengeVault() && !t.ChallengeVault() && !t.CaveAction(),"Explicit wager locks chest");
        var broken=Restore(t);
        broken.Cave.ChestOpen=true;
        Check(!broken.ValidCave(),"No paid challenge checkpoint");
        t.LeaveCave();
        Check(t.Coins==coins && t.Cave.Prize==6 && t.EnterCave(),"Retreat costs only unclaimed loot");
        Walk(CaveTrail.ChestX,CaveTrail.ChestZ+1);
        Check(!t.ChallengeVault() && t.CaveAction() && t.Coins==coins+6,"Reduced payout once");
        t=choice;
        Check(t.ChallengeVault(),"Challenge");
        Step(35);
        t=Restore(t);
        var boss=t.Cave.Guards[TrollCave.Warden];
        Check(boss.Windup>0 && boss.Quake && !t.CaveGuard(),"Restored unblockable quake");
        var lose=Restore(t);
        for(int i=0;i<16;i++) t.Tick(.05f,1,0);
        Step(8);
        Check(t.Cave.Health==100,"Run out of quake");
        Check(t.CaveMove(CaveTrail.WardenX,CaveTrail.WardenZ),"Approach guardian");
        for(int i=0;i<120 && boss.Windup==0;i++) Step(1);
        Check(!boss.Quake && boss.Windup>0,"Alternating club");
        Step(boss.Windup-9);
        Check(t.CaveGuard() && t.Cave.GoalX==t.Cave.X && t.Cave.GoalZ==t.Cave.Z,"Guard stops approach");
        Step(9);
        Check(boss.Counter>0,"Parry club");
        for(int i=0;i<2;i++)
        {
            Check(t.CaveAction(),$"Spear {i} hp={boss.Health} distance={boss.Range(t.Cave.X,t.Cave.Z)} hero={t.Cave.Health} counter={boss.Counter}");
            Step(9);
        }
        Check(boss.Health==3 && !t.CaveAction(),"Warden closes armour");
        for(int i=0;i<90 && boss.Windup==0;i++) Step(1);
        Check(boss.Quake && boss.Windup>0,"Second quake");
        for(int i=0;i<20;i++) t.Tick(.05f,1,0);
        Step(4);
        Check(t.Cave.Health==100 && t.CaveMove(CaveTrail.WardenX,CaveTrail.WardenZ),"Evade again");
        for(int i=0;i<120 && boss.Windup==0;i++) Step(1);
        Check(!boss.Quake && boss.Windup>0,"Second club");
        Step(boss.Windup-6);
        Check(t.CaveGuard(),"Second parry");
        Step(6);
        Check(t.CaveAction(),"Second counter");
        Step(8);
        Check(t.CaveAction(),"Final thrust");
        Check(t.Cave.Trial==TrollCave.Challenge.Won && t.Cave.Prize==24,"Victory");
        Walk(CaveTrail.ChestX,CaveTrail.ChestZ+1);
        Check(t.CaveAction() && t.Coins==coins+24 && !t.CaveAction(),"Double payout once");
        t=Restore(t);
        Check(!t.ChallengeVault() && !t.CaveAction() && t.Cave.Guards[3].Health==0 && t.Coins==coins+24,"No repeat challenge or bounty");
        t=lose;
        Step(300);
        Check(t.Cave.Defeated && t.Coins==coins && t.Cave.Prize==6,"Defeat protects purse");
        t=safe;
        t=Restore(t);
        Walk(0,15);
        t.LeaveCave();
        Check(t.EnterCave() && t.Cave.Cleared==2 && t.Cave.ChestOpen,"Persistent rewards");
        t.LeaveCave();
        Check(t.EnterCave() && t.Cave.ChestOpen && t.Cave.Cleared==2 && t.Coins==coins+12,"Share walking entrance progress");
        t.Cave.Health=101;
        Check(!t.ValidCave(),"Invalid health");
        Console.WriteLine("Passed continuous troll cave, dodge, guard, counter and persistent loot.");
    }
}
