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
            t.FinishedSite(Kind.Woodcutter,-5,6);
            t.FinishedSite(Kind.Sawmill,0,-6);
            t.JoinVillage(t.NextNeighbour());
            t.JoinVillage(t.NextNeighbour());
            t.FinishedSite(Kind.Cottage,6,-1);
            t.FinishedSite(Kind.FamilyCottage,-6,-6);
            var farm=t.FinishedSite(Kind.Farm,5,6);
            if(!t.BuildSquare(-5,0) || !t.SetBedGoal(32)) throw new InvalidOperationException("Missing village square");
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
            if(!t.BuildSquare(-10,10)) throw new InvalidOperationException("Missing district square");
            t.FinishedSite(Kind.Carpenter,0,-5);
            t.FinishedSite(Kind.Woodcutter,-5,-5);
            t.FinishedSite(Kind.Sawmill,-10,-5);
            t.FinishedSite(Kind.Farm,-10,5);
            t.FinishedSite(Kind.Farm,-5,5);
            t.FinishedSite(Kind.Windmill,0,5);
            t.FinishedSite(Kind.Bakery,5,5);
            t.FinishedSite(Kind.Quarry,-15,5);
            foreach(var (x,z) in new[]{(-20,-5),(-10,0),(-15,0),(-20,0),(0,-10),(-5,-10),(-10,-15),
                (-10,-10),(-20,-10),(0,10),(5,10),(-20,10),(0,-15),(-5,-15),(-20,5),(-15,-15)})
                t.FinishedSite(Kind.Cottage,x,z);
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
            t.Reveal(0,0,36);
            t.SetStock(Good.Plank,44);
            if(!t.BuildSquare(-10,10)) throw new InvalidOperationException("Missing district square");
            t.Trees.RemoveAll(p=>Parent(p.GX)>=-21 && Parent(p.GX)<=5 && Parent(p.GZ)>=-18 && Parent(p.GZ)<=6);
            foreach(var topic in new[]{Study.Practice,Study.Handcarts,Study.Sawing})
                t.StudyProgress[(int)topic]=t.StudyCost(topic);
            var woods=t.FinishedSite(Kind.Woodcutter,-20,-5);
            var automatic=t.FinishedSite(Kind.Sawmill,-10,-5);
            var staffed=t.FinishedSite(Kind.Sawmill,0,-6);
            foreach(var (x,z) in new[]{(-5,1),(-12,1),(1,6)}) t.FinishedSite(Kind.FamilyCottage,x,z);
            t.SetCopper(t.FinishedSite(Kind.Quarry,-18,4),true);
            var hydro=t.FinishedSite(Kind.Sawmill,4,-10);
            hydro.Suspended=true;
            var mill=t.FinishedSite(Kind.Windmill,4,-6);
            var bakery=t.FinishedSite(Kind.Bakery,4,-3);
            var cold=t.FinishedSite(Kind.Warehouse,-7,5);
            t.StartDistrict(hydro,mill,bakery,cold);
            while(t.Villagers<t.Beds) t.JoinVillage(t.NextNeighbour());
            t.FillHomes();
            t.SetHaulers(4);
            // Keep the experiment working beyond the ordinary two-stack stock limit.
            foreach(var site in new[]{woods,automatic,staffed,bakery}) site.StockTarget=site.MaxTarget;
            t.SetStock(Good.Bread,90);
            t.SetStock(Good.Grain,30);
            t.SetStock(Good.Log,6);
            t.SetStock(Good.Zinc,12);
            t.Wire=36;
            t.Gears=16;
            t.BrassIngots=4;
            t.CopperIngots=5;
            foreach(var (kind,x,z) in new[]{(Machine.Workshop,-5,-5),(Machine.Generator,-17,-9),
                (Machine.Battery,-8,-8),(Machine.Battery,-7,-8),(Machine.Battery,-8,-9),(Machine.Battery,-7,-9)})
            {
                if(!t.ChangeMachine(kind,x,z,false)) throw new InvalidOperationException("Missing "+kind);
                var m=t.Machines[t.Machines.Count-1];
                if(kind==Machine.Generator) m.Logs=2;
                if(kind==Machine.Battery)
                {
                    if(!t.StackCell(m)) throw new InvalidOperationException("Missing battery layer");
                    m.Charge=m.Capacity/2;
                    m.Protected=x==-8;
                }
                if(kind==Machine.Workshop) t.OrderMachine(m,HandBatch.Gear);
            }
            foreach(var (x,z) in new[]{(-17,-7),(-11,-8),(-5,-8),(-2,-3),(-11,-14),(-5,-14),(-17,-14),(1,-10),(-9,-1),(-2,4)})
                if(!t.ChangePole(x,z,false)) throw new InvalidOperationException("Missing power pole "+x+","+z);
            foreach(var (x,z) in new[]{(-19,-16),(-12,-17),(-5,-17)})
                if(!t.ChangeTurbine(x,z,false)) throw new InvalidOperationException("Missing turbine "+x+","+z);
            if(!t.ChangeMotor(staffed,false) || !t.ChangeMotor(automatic,false) || !t.ChangeFeeder(automatic,false))
                throw new InvalidOperationException("Missing sawmill drive");
            foreach(var (a,b,c,d) in new[]{(-20,-3,-4,-3),(-20,-3,-20,5),(-12,-3,-12,-1),(-10,-3,-10,-4),(-4,-2,0,-2),(-4,-3,-4,-2)})
                if(!t.BuildRoad(a,b,c,d)) throw new InvalidOperationException("Missing timber road");
            // Leave a working stand at the logging end and small windbreaks among the homes.
            foreach(var (x,z) in new[]{(-21,-10),(-20,-8),(-19,-11),(-21,-7),(-19,-8),(-18,-6),
                (-18,-1),(-17,0),(-18,1),(-15,3),(-14,4),(-10,5),(-8,4),(-5,5),(-3,4)})
                if(t.GardenGround(x,z) && t.PoleGround(x,z)) t.Trees.Add(Fir(x,z,true));
            foreach(var worker in t.Workers)
            {
                if(worker.Adventurer) continue;
                var home=t.HomeOf(worker);
                worker.X=home.GateX;
                worker.Z=home.GateZ;
            }
            t.SpaceWorkers(true);
            woods.Stores[(int)Good.Log]=10;
            automatic.Stores[(int)Good.Log]=5;
            staffed.Stores[(int)Good.Log]=3;
            t.OpenDay();
            t.Tick(.25f);
            return t;
        }

        // The scenarios open mid-season, with work in each stage of the cycle.
        void PrepareHarvest(int hutX,int hutZ)
        {
            var hut=FinishedSite(Kind.Forager,hutX,hutZ);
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
