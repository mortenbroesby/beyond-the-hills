#if VALLEY_PROFILE || !UNITY_5_3_OR_NEWER
using System;

namespace Hills
{
    public partial class Town
    {
        static void Require(bool ok,string reason)
        {
            if(!ok) throw new InvalidOperationException(reason);
        }

        void FillTrial(int count)
        {
            while(Villagers<count)
            {
                int face=NextNeighbour();
                Require(face>=0,"No more neighbours");
                JoinVillage(face,settled:true);
            }
        }

        public static Town FlourTrial(int count)
        {
            var t=NewValley(0,Valley.Meadow,Difficulty.Easy);
            t.SetPlanning(true);
            t.PrepareFlour(count);
            return t;
        }

        internal void PrepareFlour(int count)
        {
            var t=this;
            t.Mode=Difficulty.Normal;
            t.Bridges[0]=-9; // Leave the eastern bakery lane clear.
            t.Trees.Clear();
            t.PackedSupper=false;
            t.SetStock(Good.Bread,(count-4)/2);
            t.SetStock(Good.Grain,0);
            t.SetStock(Good.Flour,0);
            // A single late batch can feed the four remaining diners. The first
            // bakery is nearer the mill but its return journey is much longer.
            t.DayTick=Town.SupperTick-390;
            // Turn the eastern oven west so its gate stays at (3,1) beside the larger hall.
            foreach(var (kind,x,z,facing) in new[]{(Kind.Windmill,-7,4,0),(Kind.Bakery,-11,4,0),(Kind.Bakery,4,1,1)})
            {
                Require(t.Place(kind,x,z,facing),"Place comparison workshop "+x);
                t.Sites[^1].Complete=true;
            }
            t.Sites[1].Ready=Good.Flour;
            t.Sites[1].ReadyCount=1;
            if(count>8)
            {
                for(int z=-8;z<=8 && !t.SquareOpen;z++)
                    for(int x=-8;x<=8 && !t.SquareOpen;x++)
                        if(t.PublicGround(x,z,false))
                        {
                            t.SquareOpen=true;
                            t.SquareX=x;
                            t.SquareZ=z;
                        }
                Require(t.SquareOpen,"No public yard");
            }
            t.FillTrial(count);
            t.OpenDay();
        }

        public static Town MayorTrial(int count,int start)
        {
            var t=Town.RiverMeadow(1,Difficulty.Easy,true);
            t.SetPlanning(true);
            var frame=t.Sites[^1];
            frame.Complete=true;
            frame.Progress=1;
            frame.Furnish();
            t.SetStock(Good.Plank,16);
            t.SetStock(Good.Stone,8);
            foreach(var kind in new[]{Kind.Woodcutter,Kind.Sawmill,Kind.Farm,Kind.Windmill})
                Require(t.TryTrialSite(kind,true),"Missing workshop "+kind);
            t.Reveal(0,0,30);
            while(t.Beds<count)
            {
                Require(t.TryTrialSite(Kind.FamilyCottage,true),"Missing home");
                t.SetStock(Good.Plank,16);
                t.SetStock(Good.Stone,8);
            }
            t.FillTrial(count);
            t.SetStock(Good.Flour,8);
            t.SetStock(Good.Bread,(count-6)/2);
            t.Plots.Clear();
            t.PackedSupper=false;
            Require(t.TakeControl(t.Player),"Reserve Runa");
            t.DayTick=start;
            t.PlanningTicks=t.PlanningInterval-1;
            t.OpenDay();
            return t;
        }

        internal bool TryTrialSite(Kind kind,bool finished)
        {
            var yard=new ConstructionPlanner(LayoutSeed,PlanningRound,Supply)
                .FindYard(kind,Definition.Spacing+1,Sites,ClearForSteward,null,NeighbourhoodCost);
            if(!yard.HasValue) return false;
            var (x,z)=yard.Value;
            if(!Place(kind,x,z,StewardFacing(kind,x,z))) return false;
            if(finished) { Sites[^1].Complete=true; Sites[^1].Furnish(); }
            return true;
        }
    }

    // Identical steps across the console and both profile players. Only the
    // checkpoint transport and presentation belong to the host.
    public sealed class VillageRun
    {
        public Town Current { get; private set; }
        readonly int count,priority;
        readonly bool mayor;

        public VillageRun(int count,int route)
        {
            this.count=count;
            mayor=route<0;
            priority=mayor ? 0 : route;
            Current=mayor ? Town.MayorTrial(count,2200) : Town.FlourTrial(count);
            Current.HaulPriority=priority;
            Check(Current.Villagers==count && SettlementCheckpoint.Accepts(Current,false),"initial save");
            if(mayor) Current.ReleaseControl();
        }

        void Check(bool ok,string step)
        {
            if(!ok) throw new InvalidOperationException($"Village {count} mayor {mayor} priority {priority} tick {Current.DayTick} failed {step}");
        }

        public System.Collections.Generic.IEnumerable<string> Steps(Func<Town,Town> restore)
        {
            var t=Current;
            int opening=t.Available(Good.Bread);
            t.Tick(.05f,busy:mayor);
            int index=t.Sites.Count-1;
            string label=mayor ? "mayor" : priority==0 ? "auto" : "ordered";
            string prefix=$"PROFILE village {count} {label}";
            if(mayor)
            {
                Check(t.Sites[index].Kind==Kind.Bakery && t.Claims.Materials(index).Planks==1,"bakery order");
                Check(t.PausePlanning() && t.TakeControl(t.Player),"pause and take control");
                yield return $"{prefix} paused {t.DayTick} bakery {index} at {t.Sites[index].X},{t.Sites[index].Z} plank 1";
            }
            else
            {
                int oven=priority==2 ? 2 : 3;
                Check(t.Workers.Exists(w=>w.Task==Work.FetchFood && w.SiteIndex==oven),"oven");
                while(t.DayTick<Town.SupperTick && t.Carried(Good.Flour)==0) t.Tick(.05f);
                Check(t.Carried(Good.Flour)==1,"flour pickup");
                yield return $"{prefix} pickup {t.DayTick} oven {oven}";
            }
            Check(SettlementCheckpoint.Accepts(t,false),"checkpoint");
            if(restore!=null) Current=t=restore(t);
            Check(SettlementCheckpoint.Accepts(t,false) && t.GuidingHero && t.HaulPriority==priority,"control");
            if(mayor)
            {
                Check(t.Temporary && t.Claims.Materials(index).Planks==1,"paused claim");
                t.Tick(5,busy:true);
                Check(t.Sites[index].Planks==1 && t.Claims.Materials(index).Planks==0,"one receipt");
                t.SetPlanning(false);
                yield return $"{prefix} dismissed {t.DayTick} plank received";
            }
            else Check(t.Carried(Good.Flour)==1 && t.ValidBreadRoutes(),"custody");
            int received=0;
            while(t.DayTick<Town.SupperTick)
            {
                t.Tick(.05f,busy:mayor);
                if(received==0 && t.Available(Good.Bread)>opening) received=t.DayTick;
            }
            Check((received!=0)==(priority!=2),"receipt before service");
            int served=count-(priority==2 ? 4 : 0);
            Check(t.DayTick==Town.SupperTick && t.LastSupper==served && t.Today.Diners==count && t.ValidEconomy(),"supper");
            if(mayor) Check(t.GuidingHero && t.Steward<0 && t.PlanningReview==1 && t.PlanningRound==1 && t.Sites.Count==index+1,"authority");
            yield return $"{prefix} supper {t.LastSupper}/{count} baked {t.Today.Baked} flour wait {t.Today.Ticks(SiteActivity.Flour)}";
            while(t.Day==1 && received==0)
            {
                t.Tick(.05f,busy:mayor);
                if(t.Available(Good.Bread)>0) received=t.DayTick;
            }
            Check(received>0,"bread reached the Hall");
            // A rounded fractional second batch can end one step short on Mono.
            int remaining=Town.DaySeconds*20-t.DayTick;
            for(int step=0;step<remaining;step++) t.Tick(.05f,busy:mayor);
            Check(t.Day==2 && t.DayTick==0 && t.Yesterday.Fed==served && t.ValidEconomy(),"dawn");
            if(!mayor) Check(t.Yesterday.Baked==2 && t.Available(Good.Bread)==(priority==2 ? 2 : 0),"late stock");
            yield return $"{prefix} dawn {t.Day} population {t.Villagers} bread {t.Available(Good.Bread)} first receipt {received} fed {t.Yesterday.Fed}";
        }
    }
}
#endif
