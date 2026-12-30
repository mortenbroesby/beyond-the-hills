namespace Hills
{
    internal static class SiteWork
    {
        // Preserve roster order within both groups. An appointment is a preference, not a veto.
        public static Worker Available(Town town,Work job)
        {
            Worker appointed=null;
            foreach(var worker in town.Workers)
            {
                if(worker.Task!=Work.Idle || job==Work.FitRoom && worker.Adventurer) continue;
                if(!town.HasHut(worker)) return worker;
                appointed??=worker;
            }
            return appointed;
        }

        // A shell is identified by its gate, a room by the centre of its building.
        public static void StartTrip(Worker worker,Work job,int x,int z,int ticks)
        {
            worker.Task=job;
            worker.SiteIndex=-1;
            worker.PickupX=x;
            worker.PickupZ=z;
            worker.Timer=ticks;
            worker.Revision=-1;
        }

        internal static bool NeedsLoan(Town town,Worker worker) =>
            worker.Gear!=Gear.Hammer && town.FreeHammers>0;

        public static void BorrowHammer(Town town,Worker worker)
        {
            worker.BorrowedHammer=NeedsLoan(town,worker);
            if(worker.BorrowedHammer) worker.HammerPickup=Worker.PickupDuration;
        }
    }
}
