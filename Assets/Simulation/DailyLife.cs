using System;

namespace Hills
{
    public enum Furnishing { None, Bed, Chest }

    // Only the furnishing persists. The walker remains at the gate in world space.
    public sealed class RoomVisit
    {
        public const int Door=7;
        public readonly Site House;
        public int Feet { get; private set; } = Door;
        public RoomVisit(Site house) { House=house; }
        public readonly Town Ruin;
        internal RoomVisit(Town town)
        {
            Ruin=town;
            House=new Site { Kind=Kind.Cottage };
            House.Floor[1]=Furnishing.Chest;
        }
        public bool Open(int cell) => cell>=0 && cell<9 && House.Floor[cell]==Furnishing.None;
        public static bool Valid(Site house)
        {
            var floor=house.Floor;
            if(floor?.Length!=9 || floor[Door]!=Furnishing.None) return false;
            int beds=0,chests=0;
            foreach(var item in floor)
            {
                if(item==Furnishing.None) continue;
                if(!house.Enterable) return false;
                if(item==Furnishing.Chest) { if(++chests>1) return false; }
                else if(item!=Furnishing.Bed || house.Kind!=Kind.Cottage || ++beds>2) return false;
            }
            if(beds+chests==0) return true;
            var room=new RoomVisit(house);
            for(int i=0;i<9;i++)
            {
                if(room.Open(i))
                {
                    if(i!=Door && room.NextStep(i)<0) return false;
                }
                else if(!(i%3>0 && room.Open(i-1)) && !(i%3<2 && room.Open(i+1)) &&
                    !room.Open(i-3) && !room.Open(i+3)) return false;
            }
            return true;
        }
        public bool CanStep(int cell) => Open(cell) &&
            Math.Abs(cell%3-Feet%3)+Math.Abs(cell/3-Feet/3)==1;
        // Walk from the destination back to the visitor, one open neighbour at a time.
        public int NextStep(int destination)
        {
            if(!Open(destination) || destination==Feet) return -1;
            var queue=new int[9];
            queue[0]=destination;
            int count=1, seen=1<<destination;
            for(int i=0;i<count;i++)
            {
                int cell=queue[i];
                if(CanStep(cell)) return cell;
                for(int n=0;n<9;n++)
                {
                    if((seen & (1<<n))!=0 || !Open(n) ||
                       Math.Abs(cell%3-n%3)+Math.Abs(cell/3-n/3)!=1) continue;
                    queue[count++]=n;
                    seen|=1<<n;
                }
            }
            return -1;
        }
        public bool Step(int cell)
        {
            if(!CanStep(cell)) return false;
            Feet=cell;
            return true;
        }
        public bool Place(int cell,Furnishing item)
        {
            if(Ruin!=null || !Open(cell) || cell==Door || cell==Feet || item==Furnishing.None) return false;
            House.Floor[cell]=item;
            if(Valid(House)) return true;
            House.Floor[cell]=Furnishing.None;
            return false;
        }
        public void Remove(int cell)
        {
            if(Ruin==null && cell>=0 && cell<9) House.Floor[cell]=Furnishing.None;
        }
    }
    public enum Lesson { Off, Resident, Village, Harvest, Iron }

    public partial class Town
    {
        public bool AtDoor(Site house) => house.Enterable && AtGate(house);

        public bool SleepUntilMorning(RoomVisit room,int cell)
        {
            if(room==null || !AtDoor(room.House) || room.House.Kind!=Kind.Cottage ||
                cell<0 || cell>=9 || room.House.Floor[cell]!=Furnishing.Bed) return false;
            int day=Day;
            while(Day==day) Tick(.05f);
            return true;
        }

        public bool AtGate(Site house)
        {
            if(!CanArrangePack ||
                !house.Complete || !Sites.Contains(house)) return false;
            var w=Workers[Controlled];
            return w.X==house.X && w.Z==house.Z+1;
        }

        public const int DaySeconds = 240, SupperTick = 170*20, NightTick = 190*20;
        public int Day = 1, DayTick, MealsServed, LastSupper;
        public bool PackedSupper;
        public bool FoundSeeds, DeliveredGrain;
        public Lesson Tutorial;
        public int LessonPage;
        public const int RolePages=5;
        public void SetLesson(Lesson lesson)
        {
            Tutorial=lesson;
            LessonPage=0;
        }
        public bool FarmNeedsSeed => GrainSeeds == 0 &&
            Sites.Exists(s => s.Kind == Kind.Farm && s.Complete && !s.Suspended && !s.Sown) &&
            !Workers.Exists(w => w.CarriesSeed && w.Cargo == Good.Grain);
        public string Phase => DayTick < 60*20 ? "Morning" : DayTick < 120*20 ? "Midday" :
            DayTick < NightTick ? "Evening" : "Night";
        public int SupperCost => Math.Max(0,Workers.Count-Fish+1)/2;
        public int Beds
        {
            get
            {
                int beds = 0;
                foreach (Site s in Sites) if (s.Kind == Kind.Cottage && s.Complete) beds += 2;
                return beds;
            }
        }

        public Site HomeOf(Worker w)
        {
            int resident = Workers.IndexOf(w);
            if (resident < 0) return null;
            foreach (Site s in Sites)
            {
                if (s.Kind != Kind.Cottage || !s.Complete) continue;
                if (resident < 2) return s;
                resident -= 2;
            }
            return null;
        }

        public const int WarningLimit=3;
        public string LastDeparture="";
        public int DepartureDay, LastDiners;
        public int Happiness(Worker w) => (HomeOf(w)!=null ? 50 : 0) + (w.MissedMeals==0 ? 50 : 0);
        public string Mood(Worker w) => Happiness(w)==100 ? "Happy" :
            w.MissedMeals==0 ? "No bed" : HomeOf(w)==null ? "Cold & hungry" : "Hungry";
        int VillageWork(Worker w,int ticks) => Happiness(w)==100 ? ticks-ticks*15/100 : ticks;

        // A warning is a whole dawn of notice. Only one person can leave at
        // the next review, and nobody abandons a job or a load in transit.
        void ReviewHomes()
        {
            int leaving=-1;
            uint best=uint.MaxValue;
            for(int i=0;i<Workers.Count;i++)
            {
                Worker w=Workers[i];
                if(Happiness(w)==100 || i==Controlled || i==Player || Workers.Count<=2)
                {
                    w.Warnings=0;
                    continue;
                }
                if(w.Warnings<WarningLimit) { w.Warnings++; continue; }
                if((w.Task!=Work.Sleeping && w.Task!=Work.Idle) || w.Cargo!=Good.None) continue;
                uint rank=SettlementOrder.Preference(LayoutSeed,PlanningRound,Day*17+w.Face);
                if(leaving<0 || rank<best) { best=rank; leaving=i; }
            }
            if(leaving<0) return;
            Worker guest=Workers[leaving];
            LastDeparture=guest.Name+" left · "+Mood(guest);
            DepartureDay=Day;
            foreach(var slot in guest.Slots) if(!slot.Empty) Receive(slot);
            foreach(var slot in guest.Chest) if(!slot.Empty) Receive(slot);
            Workers.RemoveAt(leaving);
            if(Player>leaving) Player--;
            if(Controlled>leaving) Controlled--;
            if(Steward==leaving)
            {
                Steward=Workers.FindIndex(w=>!Travelling(w) && (Controlled<0 || Workers[Controlled]!=w));
                if(Steward<0) Temporary=false;
            }
            else if(Steward>leaving) Steward--;
        }

        // Offer a single short outing after deliveries and construction have picked
        // their workers. Leave at least two people at the hall for new orders.
        void StartVisit()
        {
            const int interval = 12*20, margin = 20*20;
            if (DayTick < margin || DayTick >= SupperTick-ShortRest || DayTick%interval != 0 || Sites.Count<2) return;
            int turn = DayTick/interval + Day*3;
            int idle = 0, visiting = 0;
            Worker guest = null;
            for (int i=0; i<Workers.Count; i++)
            {
                Worker w = Workers[(i+turn)%Workers.Count];
                if (w.Task==Work.Visit || w.Task==Work.StrollHome) visiting++;
                if (w.Task!=Work.Idle || (reserveCrew && IsHauler(w))) continue;
                idle++;
                if (guest==null) guest=w;
            }
            if (idle<3 || visiting>=2) return;
            ChooseVisit(guest);
        }

        bool ChooseVisit(Worker w)
        {
            Outing plan = PlanVisit(w);
            if (plan.Gate == 0) return false;
            w.Task = Work.Visit;
            w.SiteIndex = plan.Gate;
            w.Path.Clear();
            w.Cursor = 0;
            w.Revision = MapRevision;
            w.Status = "Visiting the " + Sites[plan.Gate].Kind.ToString().ToLowerInvariant();
            return true;
        }

        void Visit(Worker w)
        {
            if (DayTick >= SupperTick)
            {
                w.GoHome();
                return;
            }
            Site destination = Sites[w.SiteIndex];
            bool changed = w.Revision != MapRevision;
            if (w.Timer > 0)
            {
                if (changed)
                {
                    int back = ReturnTicks(destination);
                    w.Revision = MapRevision;
                    w.Timer = back < 0 ? 0 : Math.Min(w.Timer,SupperTick-DayTick-back);
                }
                if (--w.Timer <= 0)
                {
                    w.GoHome();
                    w.Task=Work.StrollHome;
                    w.Status="Strolling home";
                }
                return;
            }
            // Finish the current step before reconsidering the route. Work
            // and player takeovers use their existing interruption paths.
            if (changed && w.Steps == 0)
            {
                if (!ChooseVisit(w)) { w.GoHome(); return; }
                destination = Sites[w.SiteIndex];
            }
            if (Walk(w,destination.X,destination.Z+1))
            {
                // Reconstruct the remaining actions from the gate facts.
                // No speculative plan is stored in the save.
                w.Timer = PlanVisit(w,w.SiteIndex).Pause;
                if (w.Timer == 0) { w.GoHome(); return; }
                w.Revision = MapRevision;
                w.Status = (w.Timer == FullRest ? "Resting at the " : "Brief visit to the ") +
                    destination.Kind.ToString().ToLowerInvariant();
            }
            else if (w.Steps == 0 && w.Path.Count == 0) w.GoHome();
        }

        void DailyLife()
        {
            if (++DayTick == DaySeconds*20)
            {
                DayTick = 0;
                Day++;
                ReviewHomes();
                RenewWildSeeds();
                foreach (Worker w in Workers)
                    if (w.Task == Work.Rest || w.Task == Work.Sleeping) w.GoHome();
            }
            if (DayTick == SupperTick)
            {
                LastDiners=Workers.Count;
                int loaves = PackedSupper ? 0 : Math.Min(Available(Good.Bread), SupperCost);
                int portions=PackedSupper ? 0 : Math.Min(Fish,Workers.Count);
                Fish-=portions;
                Take(Good.Bread, loaves);
                LastSupper = PackedSupper ? Workers.Count : Math.Min(Workers.Count, portions+loaves*2);
                PackedSupper = false;
                MealsServed += LastSupper;
                // Prioritise anyone who went without last night.
                var diners = new System.Collections.Generic.List<Worker>(Workers);
                diners.Sort((a,b) => b.MissedMeals.CompareTo(a.MissedMeals));
                for (int i=0; i<diners.Count; i++)
                    diners[i].MissedMeals = i < LastSupper ? 0 : diners[i].MissedMeals+1;
            }
        }

        // Check after arrivals so someone finishing a late load can go home
        // before another assignment takes them straight out of the hall.
        void EndShift()
        {
            if (DayTick < NightTick) return;
            // Keep two rotating night workers available. Finish existing loads first.
            for (int i=0; i<Workers.Count; i++)
            {
                Worker w = Workers[i];
                if (w.Task != Work.Idle || (i+Day)%Workers.Count < 2) continue;
                Site home = HomeOf(w);
                w.SiteIndex = home == null ? 0 : Sites.IndexOf(home);
                w.Revision = -1;
                w.Task = Work.Rest;
                w.Status = home == null ? "To the hall floor" : "Walking home";
            }
        }
    }
}
