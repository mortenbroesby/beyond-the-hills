using System.Collections.Generic;

namespace Hills
{
    public enum Plate { None, Missed, Packed, Bread, Fish, Smoked, Berries, Roots }

    [System.Serializable]
    public struct MealRecord
    {
        public Plate Earlier, Latest;

        static Plate Group(Plate food) => food==Plate.Smoked ? Plate.Fish : food;
        public bool Varied => (int)Earlier>=(int)Plate.Bread && (int)Latest>=(int)Plate.Bread &&
            Group(Earlier)!=Group(Latest);
        public bool Valid => (uint)Earlier<=(uint)Plate.Roots && (uint)Latest<=(uint)Plate.Roots &&
            (Latest!=Plate.None || Earlier==Plate.None);

        internal void Record(Plate food)
        {
            Earlier=Latest;
            Latest=food;
        }
    }

    internal readonly struct SupperPlan
    {
        public readonly int Fish, Smoked, Fruit, Roots, Loaves, Served;

        readonly bool packed;

        SupperPlan(int fish,int smoked,int fruit,int roots,int loaves,int served,bool packed=false)
        {
            Fish=fish;
            Smoked=smoked;
            Fruit=fruit;
            Roots=roots;
            Loaves=loaves;
            Served=served;
            this.packed=packed;
        }

        // Rotate the portions among diners who were already served. Hunger priority stays intact.
        Plate Portion(int seat,int day)
        {
            if(seat>=Served) return Plate.Missed;
            if(packed) return Plate.Packed;
            int index=(seat+(day-1)%Served)%Served;
            if(index<Fish) return Plate.Fish;
            if(index<Fish+Smoked) return Plate.Smoked;
            if(index<Fish+Smoked+Fruit) return Plate.Berries;
            if(index<Fish+Smoked+Fruit+Roots) return Plate.Roots;
            return Plate.Bread;
        }

        internal static int ChildOrder(Child a,Child b) =>
            a.Missed!=b.Missed ? b.Missed.CompareTo(a.Missed) : a.Face.CompareTo(b.Face);

        // A single seat order determines both the receipt and hunger. Children
        // keep their priority order. The worker list must stay in roster order.
        internal void Distribute(List<Child> children,List<Worker> workers,int adults,int day)
        {
            if(children.Count>1) children.Sort(ChildOrder);
            int seat=0;
            foreach(var child in children)
            {
                var plate=Portion(seat++,day);
                child.Meals.Record(plate);
                child.Fed=plate!=Plate.Missed;
                child.Missed=child.Fed ? 0 : child.Missed+1;
            }

            var diners=workers.GetRange(0,adults);
            diners.Sort((a,b)=>b.MissedMeals.CompareTo(a.MissedMeals));
            foreach(var diner in diners)
            {
                var plate=Portion(seat++,day);
                diner.Meals.Record(plate);
                diner.MissedMeals=plate==Plate.Missed ? diner.MissedMeals+1 : 0;
            }
        }

        public static int Cost(int diners,int fish,int smoked,int fruit,int roots) =>
            System.Math.Max(0,diners-fish-smoked-fruit-roots+1)/2;

        public static SupperPlan Serve(int diners,int fish,int smoked,int fruit,int roots,int bread,bool packed)
        {
            if(packed) return new SupperPlan(0,0,0,0,0,diners,packed:true);
            fish=System.Math.Min(fish,diners);
            smoked=System.Math.Min(smoked,diners-fish);
            fruit=System.Math.Min(fruit,diners-fish-smoked);
            roots=System.Math.Min(roots,diners-fish-smoked-fruit);
            int loaves=System.Math.Min(bread,Cost(diners,fish,smoked,fruit,roots));
            return new SupperPlan(fish,smoked,fruit,roots,loaves,System.Math.Min(diners,fish+smoked+fruit+roots+loaves*2));
        }
    }
}
