#if VALLEY_PROOF || !UNITY_5_3_OR_NEWER
using System;

namespace Hills
{
    public static class SawyerTrial
    {
        public const int TowerX=-6,TowerZ=12;
        public static Site Mill(Town t) => t.Sites.Find(s=>s.Kind==Kind.Sawmill);
        public static Site Frame(Town t) => t.Sites.Find(s=>s.Kind==Kind.Cottage && s.X==4 && s.Z==1);
        public static Worker Operator(Town t) => t.Workers.Find(w=>w.SiteIndex==t.Sites.IndexOf(Mill(t)) &&
            w.Task==Work.Processing && w.Product==Good.Plank);

        public static void RequireSaw(bool ok,string detail)
        {
            if(!ok) throw new Exception("Sawyer "+detail);
        }

        public static Town Start()
        {
            var t=Town.RiverMeadow(9,Difficulty.Normal,true);
            t.PrepareMillQueue();
            t.Trees.Clear();
            RequireSaw(t.AutomaticWorkshop(t.Sites.FindIndex(s=>s.Kind==Kind.Woodcutter)),"release cutter");
            t.Sites.Find(s=>s.Kind==Kind.Woodcutter).Stores[(int)Good.Log]=0;
            Mill(t).Stores[(int)Good.Log]=2;
            t.SetStock(Good.Plank,9);
            t.Gears=4;
            t.Wire=5;
            t.BrassIngots=1;
            RequireSaw(t.ChangePole(-3,11,false) && t.ChangeTurbine(TowerX,TowerZ,false),"wind grid");
            t.OpenDay();
            RequireSaw(t.WindPower>0 && Frame(t).Suspended && t.Available(Good.Plank)==5,"start");
            return t;
        }

        public static void Count(Town t)
        {
            var mill=Mill(t);
            int turbine=t.Turbines.Count,motor=mill.Motor ? 1 : 0,feeder=mill.Feeder ? 1 : 0;
            int boards=mill.MadeToday;
            RequireSaw(t.Poles.Count==1 && t.Gears+turbine+motor+2*feeder==4 &&
                t.Wire+1+2*turbine+motor+feeder==5 && t.BrassIngots+feeder==1,"equipment");
            RequireSaw(mill.Logs*2+boards==4 && t.Inventory(Good.Log)==mill.Logs &&
                t.Flow(0,Good.Log).Used*2==boards && t.Flow(0,Good.Plank).Made==boards,"logs");
            int staged=Frame(t).Complete ? 0 : 1;
            RequireSaw(t.Flow(0,Good.Plank).Used==1-staged && t.Inventory(Good.Plank)+3*turbine==8+boards+staged,
                "frame and public inventory");
            RequireSaw(t.Available(Good.Plank)+t.Carried(Good.Plank)+mill.ReadyCount+3*turbine==8+boards,
                $"planks {t.Available(Good.Plank)} stored {t.Carried(Good.Plank)} carried {mill.ReadyCount} ready, made {boards}");
        }

        public static void Wait(Town t,Func<bool> done,string reason)
        {
            for(int i=0;i<1800 && !done();i++)
            {
                t.Tick(.05f,busy:true);
                Count(t);
            }
            RequireSaw(done(),reason+" at "+t.DayTick+" "+Mill(t).Status);
        }
    }
}
#endif
