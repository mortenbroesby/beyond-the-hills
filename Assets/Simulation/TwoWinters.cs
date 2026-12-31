#if VALLEY_PROOF || VALLEY_PROFILE || !UNITY_5_3_OR_NEWER
using System;

namespace Hills
{
    public static class TwoWinters
    {
        public static void Prepare(Town t)
        {
            t.Suspend(t.Sites.FindIndex(s=>!s.Complete && s.Kind==Kind.Cottage));
            // Exclude garden harvests and spare-time wild berries from the shared supply.
            t.Plots.Clear();
            t.Trees.Clear();
            t.Day=42;
            t.DayTick=0;
            t.PackedSupper=false;
            t.HeatingTrial=true;
            t.Coins=1;
            t.SetStock(Good.Log,14);
            t.SetStock(Good.Bread,29); // Three shore fish each day leave three diners needing two loaves.
            t.OpenDay();
            if(!t.TakeControl(t.Player)) throw new Exception("Guide Runa through winter");
            if(t.Mode!=Difficulty.Normal || t.HeatDemand!=1 || t.Villagers!=6 || t.WinterOutlook().Warm!=14)
                throw new Exception($"Winter opening {t.Mode} {t.HeatDemand} logs, {t.Villagers} diners, {t.Available(Good.Bread)} bread, {t.WinterOutlook().Warm} warm");
        }

        public static void Post(Town t,int sold,bool bought)
        {
            if(t.LastSupper!=6 || t.LastDiners!=6 || t.LastHeatNeed!=1 || t.LastHeatUsed!=1 ||
                t.Day!=45 || !t.AtPost || t.OrderGood!=Good.Log || t.OrderLeft!=2-sold ||
                t.TradePrice(Good.Log,false)!=(sold==2 ? 1 : 2) || t.TradePrice(Good.Bread,true)!=5 ||
                t.SalesLeft!=4-sold || t.Coins!=1+2*sold-(bought ? 5 : 0) ||
                t.Available(Good.Log)!=12-sold || t.Available(Good.Bread)!=(bought ? 24 : 23))
                throw new Exception($"Winter post {sold} sold, bought {bought}, day {t.Day}, {t.Coins} coins, {t.Available(Good.Log)} logs, {t.Available(Good.Bread)} bread");
        }

        public static void ToSupper(Town t)
        {
            // A walk to the post ends between whole seconds. Avoid a fractional tick just before supper.
            if(t.DayTick>=Town.SupperTick) throw new Exception("Already served");
            t.Tick((Town.SupperTick-t.DayTick)/20,busy:true);
            for(int i=0;i<20 && t.DayTick<Town.SupperTick;i++) t.Tick(.05f,busy:true);
        }

        public static void Supper(Town t,int day,bool trade)
        {
            int nights=day-42;
            int missing=day==56 && !trade ? 1 : 0;
            int hungry=0;
            foreach(var w in t.Workers) hungry+=w.MissedMeals;
            int logs=14-(trade ? 2 : 0)-nights;
            int bread=27+(trade ? 1 : 0)-2*nights;
            if(day==56 && (t.SalesLeft!=4 || t.OrderLeft!=2 || t.OrderGood!=Good.Flour ||
                t.TradePrice(Good.Flour,false)!=4 || t.TradePrice(Good.Log,false)!=1))
                throw new Exception("Last winter bid");
            if(t.Day!=day || t.DayTick!=Town.SupperTick || t.Today.Fresh.Used!=3 || t.Today.Supper!=(missing>0 ? 1 : 2) ||
                t.LastDiners!=6 || t.LastSupper!=6-missing || hungry!=missing ||
                t.LastHeatNeed!=(nights==0 ? 0 : 1) || t.LastHeatUsed!=(nights==0 || logs<0 ? 0 : 1) ||
                t.ColdWork!=(logs<0) || t.Available(Good.Log)!=Math.Max(0,logs) ||
                t.Available(Good.Bread)!=Math.Max(0,bread) || t.Coins!=(trade ? 0 : 1))
                throw new Exception($"Supper {day}, actual {t.Day}/{t.DayTick}, {t.Today.Fresh.Used} fresh, {t.LastSupper}/{t.LastDiners}, {hungry} missed, {t.LastHeatUsed}/{t.LastHeatNeed} burnt, {t.Available(Good.Log)} logs, {t.Available(Good.Bread)} bread");
        }

        public static void Thaw(Town t,bool trade)
        {
            if(t.Day!=57 || t.CurrentSeason!=Season.Spring || t.ColdWork || t.HeatTarget!=0 ||
                t.SalesLeft!=4 || t.Coins!=(trade ? 0 : 1) || t.Available(Good.Log)!=0 || t.Available(Good.Bread)!=0)
                throw new Exception("Winter thaw");
        }
    }
}
#endif
