namespace Hills
{
    internal readonly struct SupperPlan
    {
        public readonly int Fish, Smoked, Fruit, Roots, Loaves, Served;

        SupperPlan(int fish,int smoked,int fruit,int roots,int loaves,int served)
        {
            Fish=fish;
            Smoked=smoked;
            Fruit=fruit;
            Roots=roots;
            Loaves=loaves;
            Served=served;
        }

        public static int Cost(int diners,int fish,int smoked,int fruit,int roots) =>
            System.Math.Max(0,diners-fish-smoked-fruit-roots+1)/2;

        public static SupperPlan Serve(int diners,int fish,int smoked,int fruit,int roots,int bread,bool packed)
        {
            if(packed) return new SupperPlan(0,0,0,0,0,diners);
            fish=System.Math.Min(fish,diners);
            smoked=System.Math.Min(smoked,diners-fish);
            fruit=System.Math.Min(fruit,diners-fish-smoked);
            roots=System.Math.Min(roots,diners-fish-smoked-fruit);
            int loaves=System.Math.Min(bread,Cost(diners,fish,smoked,fruit,roots));
            return new SupperPlan(fish,smoked,fruit,roots,loaves,System.Math.Min(diners,fish+smoked+fruit+roots+loaves*2));
        }
    }
}
