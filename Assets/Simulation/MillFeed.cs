namespace Hills
{
    public partial class Site
    {
        public bool Feeder;
        public int FeedTicks; // Elapsed powered work. The cutting position still owns the log.
    }

    public partial class Town
    {
        public const int FeedDuration=40;
        const int FeedYield=2;

        public string FeederIssue(Site mill,bool remove)
        {
            if(!HallReady || mill==null || mill.Kind!=Kind.Sawmill || !mill.Complete || !Sites.Contains(mill))
                return "Select a finished sawmill";
            if(!mill.Motor) return "Fit a motor first";
            if(mill.Feeder!=remove) return remove ? "No feeder fitted" : "Feeder already fitted";
            if(mill.FeedTicks!=0) return "Finish the cut first";
            if(mill.Ready!=Good.None) return "Collect the boards first";
            int index=Sites.IndexOf(mill);
            foreach(var w in Workers)
                if(w.SiteIndex==index && w.Task is Work.Out or Work.Processing or Work.FetchLog or Work.HaulLog)
                    return "Finish the current job first";
            if(remove)
                return Wire==int.MaxValue || Gears>int.MaxValue-2 || BrassIngots==int.MaxValue ?
                    "Make room in public stores" : null;
            if(Gears<2) return "Carve 2 gears";
            if(BrassIngots<1) return "Smelt 1 brass ingot";
            if(Wire<1) return "Draw wire at the hall";
            return null;
        }

        public bool ChangeFeeder(Site mill,bool remove)
        {
            if(FeederIssue(mill,remove)!=null) return false;
            mill.Feeder=!remove;
            int sign=remove ? 1 : -1;
            Gears+=2*sign;
            Wire+=sign;
            BrassIngots+=sign;
            MapRevision++;
            return true;
        }

        public bool NeedsFeederPower(Site mill) => mill.Feeder && !mill.Suspended &&
            mill.Ready==Good.None && mill.Logs>0 &&
            (mill.FeedTicks!=0 || !Stocked(Sites.IndexOf(mill),Good.Plank) && DeliveryRoom(Good.Plank)>=FeedYield);

        void Feed(Site mill)
        {
            mill.Observation=SiteActivity.Sawing;
            mill.Status="Feeding saw";
            if(++mill.FeedTicks<FeedDuration) return;
            mill.FeedTicks=0;
            mill.Stores[(int)Good.Log]--;
            mill.Ready=Good.Plank;
            mill.ReadyCount=FeedYield;
            mill.MadeToday+=FeedYield;
            Today.Consume(Good.Log);
            Today.Produce(Good.Plank,FeedYield);
        }

        // A booked pickup owns one slot. A cart can claim a second only at the rack.
        int MillRoom(int index)
        {
            int room=MillCapacity-Sites[index].Logs;
            foreach(var w in Workers)
            {
                if(w.SiteIndex!=index) continue;
                if(w.Task==Work.FetchLog) room--;
                else if(w.Cargo==Good.Log) room-=w.LoadCount;
            }
            return room;
        }

        bool ValidMills()
        {
            int feeders=0;
            for(int i=0;i<Sites.Count;i++)
            {
                var s=Sites[i];
                if(s.Feeder)
                {
                    if(!s.Motor || s.Kind!=Kind.Sawmill || !s.Complete || (uint)s.FeedTicks>=FeedDuration ||
                        s.FeedTicks!=0 && (s.Logs==0 || s.Ready!=Good.None)) return false;
                    feeders++;
                }
                else if(s.FeedTicks!=0) return false;
                if(s.Kind!=Kind.Sawmill) continue;
                int limit=s.Feeder ? FeedYield : ProductionCatalog.Batch(Good.Plank).Yield+2;
                if(s.Logs<0 || MillRoom(i)<0 || s.ReadyCount<0 || s.ReadyCount>limit ||
                    s.Ready!=(s.ReadyCount>0 ? Good.Plank : Good.None) ||
                    !s.Complete && (s.Logs!=0 || s.ReadyCount!=0)) return false;
                int deliveries=0,pickups=0;
                foreach(var w in Workers)
                {
                    if(w.SiteIndex!=i || !s.Complete) continue;
                    if(w.Task is Work.FetchLog or Work.HaulLog)
                    {
                        if(++deliveries>1 || s.Suspended) return false;
                        if(w.Task==Work.FetchLog && (LogSource(w) is not Site source || FreeLogs(source)<0)) return false;
                    }
                    if(!s.Feeder) continue;
                    if(w.Task==Work.Processing) return false;
                    if(w.Task==Work.Out && (s.Suspended || w.Cargo!=Good.None || w.Product!=Good.Plank ||
                        w.HaulTrip==0 || s.ReadyCount==0 || ++pickups>1)) return false;
                }
            }
            return BrassIngots<=int.MaxValue-feeders;
        }
    }
}
