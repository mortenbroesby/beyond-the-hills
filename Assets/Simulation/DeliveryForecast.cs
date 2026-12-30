using System;

namespace Hills
{
    internal enum BatchStatus { Unknown, Blocked, Conditional }
    internal enum BatchLimit { Crew, Input, Route, Station, Storage, Power, Return, Builder }
    internal enum BatchDrive { Hand, Motor, Uncertain }

    // One dispatch alternative. The operator carries the first unit home.
    // The helper collects extra bread or takes one plank from Hall to site.
    internal readonly struct BatchCrew
    {
        internal readonly Worker Carrier,Operator,Helper;
        internal readonly int OperatorReady,HelperReady;
        internal BatchCrew(Worker carrier,Worker maker,Worker helper=null,int operatorReady=0,int helperReady=0)
        {
            Carrier=carrier;
            Operator=maker;
            Helper=helper;
            OperatorReady=operatorReady;
            HelperReady=helperReady;
        }
        bool Includes(Worker w) => w!=null && (Carrier==w || Operator==w || Helper==w);
        internal bool Shares(BatchCrew other) => Includes(other.Carrier) || Includes(other.Operator) || Includes(other.Helper);
    }

    internal readonly struct BatchForecast
    {
        internal readonly BatchStatus Status;
        internal readonly BatchLimit Limit;
        internal readonly int Pickup,Input,Finish,First,Last,Units,Load,Yield;
        readonly Site source,station,site;
        readonly int room;
        readonly BatchCrew crew;
        internal BatchForecast(BatchStatus status,BatchLimit limit) : this()
        {
            Status=status;
            Limit=limit;
        }

        internal BatchForecast(Site source,Site station,Site site,BatchCrew crew,BatchLimit limit,
            int pickup,int input,int finish,int first,int last,int units,int load,int yield,int room)
        {
            Status=BatchStatus.Conditional;
            Limit=limit;
            this.source=source;
            this.station=station;
            this.site=site;
            this.crew=crew;
            Pickup=pickup;
            Input=input;
            Finish=finish;
            First=first;
            Last=last;
            Units=units;
            Load=load;
            Yield=yield;
            this.room=room;
        }

        // Alternatives sharing a resource require another query after release.
        internal bool IndependentOf(BatchForecast other) =>
            Status==BatchStatus.Conditional && other.Status==BatchStatus.Conditional &&
            source!=other.source && station!=other.station && !crew.Shares(other.crew) &&
            // Different goods can compete for the same empty slot. Defer mixed offers.
            (site==null ? other.site==null && Yield+other.Yield<=Math.Min(room,other.room) :
                other.site!=null && site!=other.site && Math.Min(room,other.room)>=2);
    }

    // Keep comparisons local to the dispatch call. Empty means retain the current decision.
    internal struct BatchOptions
    {
        internal const int Limit=4;
        internal int Count { get; private set; }
        BatchForecast first,second,third,fourth;

        internal BatchForecast this[int index] => index<0 || index>=Count
            ? throw new ArgumentOutOfRangeException(nameof(index))
            : index switch { 0=>first, 1=>second, 2=>third, _=>fourth };

        internal void Add(BatchForecast option)
        {
            switch(Count)
            {
                case 0: first=option; break;
                case 1: second=option; break;
                case 2: third=option; break;
                case 3: fourth=option; break;
                default: throw new InvalidOperationException();
            }
            Count++;
        }
    }

    public partial class Town
    {
        // Even a worker standing at the gate takes one Step to change tasks.
        int Leg(int x,int z,int toX,int toZ)
        {
            if(!Inside(x,z) || !Inside(toX,toZ)) return -1;
            int ticks=Route(Cell(x,z),Cell(toX,toZ),null);
            return ticks==0 ? 1 : ticks;
        }

        // A call fixes source, product, crew and deadline. Only projects share the
        // receiver as well. No reuse across calls, even in the same simulation tick.
        struct CommonTrip
        {
            internal int Room,Fetch,Carry,Outward,Back;
        }

        internal BatchOptions CompareOvens(int mill,ReadOnlySpan<int> ovens,BatchCrew crew,int deadline)
        {
            if(ovens.Length>BatchOptions.Limit) return default;
            CommonTrip trip=default;
            BatchOptions result=default;
            foreach(int oven in ovens)
                result.Add(ForecastBatch(mill,oven,-1,crew,deadline,BatchDrive.Hand,ref trip));
            return result;
        }

        internal BatchOptions CompareProjects(int shed,int saw,ReadOnlySpan<int> projects,BatchCrew crew,int deadline,BatchDrive drive)
        {
            if(projects.Length>BatchOptions.Limit) return default;
            CommonTrip trip=default;
            BatchOptions result=default;
            foreach(int site in projects)
                result.Add(site<=0 ? BlockedBatch(BatchLimit.Station) : ForecastBatch(shed,saw,site,crew,deadline,drive,ref trip));
            return result;
        }

        internal BatchForecast ForecastBread(int mill,int oven,BatchCrew crew,int deadline)
        {
            CommonTrip trip=default;
            return ForecastBatch(mill,oven,-1,crew,deadline,BatchDrive.Hand,ref trip);
        }

        internal BatchForecast ForecastPlank(int shed,int saw,int site,BatchCrew crew,int deadline,BatchDrive drive)
        {
            CommonTrip trip=default;
            return site<=0 ? BlockedBatch(BatchLimit.Station) : ForecastBatch(shed,saw,site,crew,deadline,drive,ref trip);
        }

        static BatchForecast BlockedBatch(BatchLimit limit) => new BatchForecast(BatchStatus.Blocked,limit);
        static BatchForecast UnknownBatch(BatchLimit limit) => new BatchForecast(BatchStatus.Unknown,limit);

        bool AtHallForBatch(Worker w) => w!=null && w.Task==Work.Idle && w.X==HomeX && w.Z==HomeZ &&
            w.Cargo==Good.None && Workers.Contains(w);

        // Query at end-of-step dispatch. The caller supplies eligible workers and
        // fixed release times. No competing jobs, drive changes or shift changes.
        BatchForecast ForecastBatch(int from,int to,int project,BatchCrew crew,int deadline,BatchDrive drive,ref CommonTrip trip)
        {
            if(from<=0 || from>=Sites.Count || to<=0 || to>=Sites.Count || project>=Sites.Count)
                return BlockedBatch(BatchLimit.Station);
            var source=Sites[from];
            var station=Sites[to];
            bool food=project<0;
            var site=food ? null : Sites[project];
            var carrier=crew.Carrier;
            var maker=crew.Operator;
            var helper=crew.Helper ?? maker;
            if(!source.Complete || source.Suspended || !station.Complete || station.Suspended ||
                station.Ready!=Good.None) return BlockedBatch(BatchLimit.Station);
            if(!AtHallForBatch(maker) || (helper!=carrier && !AtHallForBatch(helper)) || carrier==null || !Workers.Contains(carrier) ||
                carrier.Task!=Work.Idle || carrier.Cargo!=Good.None || carrier.X!=(int)carrier.X || carrier.Z!=(int)carrier.Z ||
                (!food && crew.Helper==null)) return UnknownBatch(BatchLimit.Crew);
            int load=1;
            if(food)
            {
                if(source.Kind!=Kind.Windmill || source.Ready!=Good.Flour || source.ReadyCount<1 || BeingFetched(source))
                    return BlockedBatch(BatchLimit.Input);
                if(!FoodDelivery.Accepts(station,Good.Flour) || Claims.FoodReceiverBusy(to))
                    return BlockedBatch(BatchLimit.Station);
                if(station.Adapter || station.DistrictKit) return UnknownBatch(BatchLimit.Power);
            }
            else
            {
                if(source.Kind!=Kind.Woodcutter || NeedsHeatDelivery || FreeLogs(source)<1)
                    return BlockedBatch(BatchLimit.Input);
                if(Stocked(to,Good.Plank) || station.Kind!=Kind.Sawmill || station.Feeder || station.Logs!=0 || Claims.TimberStopBusy(to) ||
                    site.Complete || site.Suspended || site.Clearing ||
                    site.Planks+Claims.Materials(project).Planks>=new BuildingCost(site.Kind).Planks)
                    return BlockedBatch(BatchLimit.Station);
                foreach(var worker in Workers)
                    if(worker.SiteIndex==to && worker.Task==Work.Processing) return UnknownBatch(BatchLimit.Station);
                if(drive==BatchDrive.Uncertain || station.DistrictKit) return UnknownBatch(BatchLimit.Power);
                if(Learned(Study.Handcarts) && FreeLogs(source)>1 && MillRoom(to)>1) load=2;
            }
            var product=food ? Good.Bread : Good.Plank;
            // Zero distinguishes an unevaluated leg from a failed path (-1).
            if(trip.Room==0) trip.Room=DeliveryRoom(product);
            int room=trip.Room;
            if(room<1) return BlockedBatch(BatchLimit.Storage);
            if(trip.Fetch==0) trip.Fetch=Leg((int)carrier.X,(int)carrier.Z,source.GateX,source.GateZ);
            if(food || trip.Carry==0)
            {
                trip.Carry=Leg(source.GateX,source.GateZ,station.GateX,station.GateZ);
                trip.Outward=Leg(HomeX,HomeZ,station.GateX,station.GateZ);
                trip.Back=Leg(station.GateX,station.GateZ,HomeX,HomeZ);
            }
            int fetch=trip.Fetch,carry=trip.Carry,outward=trip.Outward,back=trip.Back;
            if(fetch<0 || carry<0 || outward<0 || back<0) return BlockedBatch(BatchLimit.Route);

            int pickup=DayTick+fetch;
            int input=pickup+carry;
            int free=input+back;
            int start=Math.Max(crew.OperatorReady,carrier==maker ? free : input)+outward;
            int ticks=food ? ProductionCatalog.Batch(product).Ticks : SawTicks(station.X,station.Z,station.Facing);
            int work=VillageWork(maker,ticks);
            if(drive==BatchDrive.Motor)
            {
                int rate=2+ProductionWork.SawBoost(ticks);
                work=(2*work+rate-1)/rate;
            }
            int finish=start+work;
            int hall=finish+back;
            int ready=Math.Max(crew.HelperReady,helper==maker ? hall : helper==carrier ? free : 0);
            int yield=ProductionWork.Output(station,product,Studies,MillGifts,maker.Fitted,false);
            if(!food)
            {
                int build=Leg(HomeX,HomeZ,site.GateX,site.GateZ);
                if(build<0) return BlockedBatch(BatchLimit.Route);
                int loan=ConstructionWork.Staged(site,Good.Plank) && SiteWork.NeedsLoan(this,helper)
                    ? Worker.PickupDuration : 0;
                int receipt=Math.Max(ready,hall)+loan+build;
                return new BatchForecast(source,station,site,crew,ready>hall ? BatchLimit.Builder : BatchLimit.Return,
                    pickup,input,finish,receipt,receipt,receipt<deadline ? 1 : 0,load,yield,room);
            }

            int last=hall,units=hall<deadline ? 1 : 0;
            for(int n=1;n<Math.Min(room,yield);n++)
            {
                last=Math.Max(finish,ready)+outward+back;
                if(last<deadline) units++;
                ready=last;
            }
            var limit=room<yield ? BatchLimit.Storage : start>input+outward ? BatchLimit.Crew : BatchLimit.Return;
            return new BatchForecast(source,station,null,crew,limit,pickup,input,finish,hall,last,units,load,yield,room);
        }
    }
}
