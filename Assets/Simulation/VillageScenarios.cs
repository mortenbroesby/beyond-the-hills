using System;

namespace Hills
{
    public partial class Town
    {
        public static Town EstablishedVillage()
        {
            var t=NewVillage(9,Difficulty.Normal);
            t.SetStock(Good.Plank,12);
            t.SetStock(Good.Bread,8);
            t.TrialWorkshop(Kind.Woodcutter,-5,6);
            t.TrialWorkshop(Kind.Sawmill,0,-6);
            t.JoinVillage(t.NextNeighbour());
            t.JoinVillage(t.NextNeighbour());
            t.TrialWorkshop(Kind.Cottage,6,-1);
            t.TrialWorkshop(Kind.FamilyCottage,-6,-6);
            var farm=t.TrialWorkshop(Kind.Farm,5,6);
            if(!t.BuildSquare(3,1) || !t.SetBedGoal(32)) throw new InvalidOperationException("Missing village square");
            t.FillHomes();
            t.PrepareHarvest(0,5);
            int index=t.Sites.IndexOf(farm);
            if(!t.AssignHut(index,1) || !t.AssignHut(index,2,true))
                throw new InvalidOperationException("Missing field crew");
            t.OpenDay();
            t.Tick(13);
            return t;
        }

        public static Town BuildingRush()
        {
            var t=NewVillage(9,Difficulty.Easy,appointMayor:true);
            t.Reveal(0,0,30);
            t.Trees.RemoveAll(p=>Parent(p.GX)>=-17 && Parent(p.GX)<=6 && Math.Abs(Parent(p.GZ))<=16);
            foreach(var topic in new[]{Study.Practice,Study.Sawing,Study.Joinery})
                t.StudyProgress[(int)topic]=t.StudyCost(topic);
            t.SetStock(Good.Plank,33);
            if(!t.BuildSquare(3,1)) throw new InvalidOperationException("Missing district square");
            t.TrialWorkshop(Kind.Carpenter,0,-5);
            t.TrialWorkshop(Kind.Woodcutter,-5,-5);
            t.TrialWorkshop(Kind.Sawmill,-10,-5);
            t.TrialWorkshop(Kind.Farm,-10,5);
            t.TrialWorkshop(Kind.Farm,-5,5);
            t.TrialWorkshop(Kind.Windmill,0,5);
            t.TrialWorkshop(Kind.Bakery,5,5);
            t.TrialWorkshop(Kind.Quarry,-15,5);
            foreach(var (x,z) in new[]{(-20,-5),(-10,0),(-15,0),(-20,0),(0,-10),(-5,-10),(-10,-15),
                (-10,-10),(-20,-10),(0,10),(5,10),(-20,10),(0,-15),(-5,-15),(-20,5),(-15,-15)})
                t.TrialWorkshop(Kind.Cottage,x,z);
            while(t.Villagers<t.Beds) t.JoinVillage(t.NextNeighbour());
            foreach(var w in t.Workers)
            {
                if(w.Adventurer) continue;
                var home=t.HomeOf(w);
                w.X=home.GateX;
                w.Z=home.GateZ;
            }
            t.SpaceWorkers(true);
            t.SetStock(Good.Bread,64);
            t.GrainSeeds=32;
            t.SetStock(Good.Log,12);
            t.SetStock(Good.Stone,24);
            foreach(var (kind,x,z) in new[]{(Kind.Sawmill,4,-6),(Kind.Quarry,-3,-1),(Kind.Bakery,-6,0),
                (Kind.Woodcutter,3,-3),(Kind.Windmill,4,-10),(Kind.Farm,-15,11),
                (Kind.Woodcutter,-8,-8),(Kind.Quarry,-3,-8),(Kind.Bakery,-13,-13),
                (Kind.Carpenter,-8,-13),(Kind.Windmill,-3,-13),(Kind.Woodcutter,2,-13)})
                if(!t.Place(kind,x,z)) throw new InvalidOperationException("Missing building project "+kind);
            t.PrepareHarvest(-3,9);
            t.OpenDay();
            t.Tick(6);
            return t;
        }

        public static Town ElectricVillage()
        {
            var t=NewVillage(9,Difficulty.Easy,appointMayor:true);
            t.PausePlanning();
            t.SetStock(Good.Plank,37);
            if(!t.BuildSquare(3,1)) throw new InvalidOperationException("Missing district square");
            t.Trees.RemoveAll(p=>Parent(p.GX)>=-14 && Parent(p.GX)<=0 && Parent(p.GZ)>=-11 && Parent(p.GZ)<=0);
            t.TrialWorkshop(Kind.Sawmill,-10,-5);
            t.TrialWorkshop(Kind.FamilyCottage,-5,0);
            while(t.Villagers<t.Beds) t.JoinVillage(t.NextNeighbour());
            t.SetStock(Good.Bread,12);
            t.SetStock(Good.Log,12);
            t.SetStock(Good.Zinc,4);
            t.Wire=20;
            t.Gears=12;
            t.BrassIngots=4;
            foreach(var (kind,x,z) in new[]{(Machine.Factory,-9,-9),(Machine.Generator,-5,-8),
                (Machine.Battery,-7,-4),(Machine.Workshop,-12,-8)})
            {
                if(!t.ChangeMachine(kind,x,z,false)) throw new InvalidOperationException("Missing "+kind);
                var m=t.Machines[t.Machines.Count-1];
                if(kind==Machine.Factory) m.Logs=1;
                if(kind==Machine.Generator) m.Logs=2;
                if(kind==Machine.Battery) m.Charge=BankCapacity/2;
                if(kind==Machine.Workshop) t.OrderMachine(m,HandBatch.Gear);
            }
            foreach(var (x,z) in new[]{(-7,-5),(-13,-5),(-3,-6),(-1,-3)})
                if(!t.ChangePole(x,z,false)) throw new InvalidOperationException("Missing power pole "+x+","+z);
            foreach(var (x,z) in new[]{(-7,-10),(-13,-8),(-3,-8)})
                if(!t.ChangeTurbine(x,z,false)) throw new InvalidOperationException("Missing turbine "+x+","+z);
            if(!t.ChangeMotor(t.Sites.Find(s=>s.Kind==Kind.Sawmill),false))
                throw new InvalidOperationException("Missing sawmill motor");
            t.OpenDay();
            t.Tick(.25f);
            return t;
        }

        // The scenarios open mid-season, with work in each stage of the cycle.
        void PrepareHarvest(int hutX,int hutZ)
        {
            var hut=TrialWorkshop(Kind.Forager,hutX,hutZ);
            foreach(var farm in Sites)
            {
                if(farm.Kind!=Kind.Farm) continue;
                if(!ReserveGrain(farm)) throw new InvalidOperationException("Missing demo field");
                if(!farm.Complete) continue;
                farm.SowFirst=true;
                for(int i=0;i<farm.Beds.Length;i++)
                {
                    farm.Field[i].Tilled=true;
                    farm.Beds[i]=(i%6) switch {
                        0 or 1 => Site.Ripe, 2 => Site.Ripe-40, 3 => Site.NeedsCare,
                        4 => Site.NeedsCare/2, _ => 0
                    };
                }
            }
            var cells=FoodPlot(hut);
            if(cells==null || !MarkBushes(Sites.IndexOf(hut),cells))
                throw new InvalidOperationException("Missing berry patch");
            for(int i=0;i<hut.Patches.Count;i++)
            {
                hut.Patches[i].Pending=false;
                hut.Patches[i].Age=BerryPatch.Ripen-Math.Max(0,i-3)*700;
            }
        }
    }
}
