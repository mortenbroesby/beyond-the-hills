using System;
using System.Linq;
using System.Text.Json;
using Hills;

static class Growth
{
    static void Check(bool ok,string detail)
    {
        if(!ok) throw new Exception(detail);
    }

    static readonly JsonSerializerOptions Fields=new() { IncludeFields=true,IgnoreReadOnlyProperties=true };
    static Town Restore(Town town)
    {
        var copy=JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(town,Fields),Fields);
        Check(SettlementCheckpoint.Accepts(copy,false),"Invalid restored settlement");
        return copy;
    }

    static int Bakery(int period,bool reload)
    {
        var t=Town.NewVillage(9,Difficulty.Normal);
        t.SetPlanning(false);
        t.SetStock(Good.Plank,8);
        t.Trees.Clear();
        t.BonusPeriod=period;
        t.SetStock(Good.Bread,0);
        t.SetStock(Good.Flour,4);
        t.BakeBiscuits=false;
        t.SetStock(Good.Stone,6);
        foreach(var study in new[]{Study.Practice,Study.Handcarts,Study.Milling})
            t.StudyProgress[(int)study]=t.StudyCost(study);
        Check(t.Place(Kind.HaulingPost,5,0),"Place post");
        for(int i=0;i<800 && !t.Sites[1].Complete;i++) t.Tick(.05f);
        Check(t.Sites[1].Complete && t.SetHaulers(t.HaulerLimit),"Staff post");
        Check(t.Place(Kind.Bakery,-5,0),"Place bakery");
        int batches=0,loads=0,previous=0,maxRack=0,transits=0;
        bool inFlight=false;
        for(int tick=1;tick<Town.SupperTick;tick++)
        {
            t.Tick(.05f);
            var oven=t.Sites[2];
            if(oven.TrialBatches>batches)
            {
                batches++;
                int expected=2+(period>0 && batches%period==0 ? 1 : 0);
                Check(t.Today.Baked==2*batches+(period>0 ? batches/period : 0),"Wrong cadence");
                maxRack=Math.Max(maxRack,oven.ReadyCount);
                if(reload)
                {
                    int held=oven.ReadyCount;
                    oven.ReadyCount=expected+1;
                    Check(!SettlementCheckpoint.Accepts(t,false),"Overfilled rack accepted");
                    oven.ReadyCount=held;
                    t=Restore(t);
                }
            }
            int carried=t.Workers.Count(w=>w.Cargo==Good.Bread);
            int hall=t.Available(Good.Bread);
            Check(t.Today.Baked==hall+carried+t.Sites[2].ReadyCount,"Lost or repeated bread");
            if(carried>0 && !inFlight && reload)
            {
                t=Restore(t);
                inFlight=true;
                transits++;
            }
            if(carried==0) inFlight=false;
            if(hall>previous) loads+=hall-previous;
            previous=hall;
            if(batches==4 && loads==t.Today.Baked)
            {
                Check((!reload || transits>0) && (period!=1 || maxRack==3),"Expected full rack and live hauling");
                Check(loads==(period==0 ? 8 : period==2 ? 10 : 12) && t.Available(Good.Flour)==0,"Delivery totals");
                Console.WriteLine($"period={period} restore={reload} loaves={loads} ticks={tick} maxRack={maxRack} transits={transits}");
                return tick;
            }
        }
        throw new Exception($"Bakery stalled after {batches} batches, {loads} delivered, {t.Sites[2].Status}");
    }

    static void Village(int seed,int crew,bool framing)
    {
        var t=Town.NewVillage(seed,Difficulty.Normal);
        t.Framing=framing;
        t.SetBuilderLimit(crew);
        int start=t.Villagers,last=t.Sites.Count,peak=0,firstHome=0,labour=0,supply=0;
        int carried=0,firstProject=0;
        for(int tick=1;tick<=Town.DaySeconds*20*8;tick++)
        {
            t.Tick(.05f);
            while(last<t.Sites.Count) Check(t.SetCrew(last++,crew),"Set crew");
            int active=0;
            foreach(var w in t.Workers)
            {
                if(w.Task==Work.Processing && w.BuildTicks>0) active++;
                if(w.Task==Work.Out && (w.Cargo is Good.Plank or Good.Stone) && w.SiteIndex>0 && !t.Sites[w.SiteIndex].Complete) carried++;
            }
            peak=Math.Max(peak,active);
            labour+=active;
            foreach(var site in t.Sites)
            {
                if(site.Kind==Kind.Hall) continue;
                if(!site.Complete && !ConstructionWork.Staged(site)) supply++;
                if(site.Complete && firstProject==0) firstProject=tick;
                if(site.Complete && site.Kind==Kind.Longhouse && firstHome==0) firstHome=tick;
            }
        }
        int planks=0,stone=0;
        foreach(var site in t.Sites.Where(s=>s.Complete && s.Kind!=Kind.Hall))
        {
            var cost=new BuildingCost(site.Kind);
            Check(site.Planks==cost.Planks && site.Stones==cost.Stone,"Material mismatch "+site.Kind);
            planks+=site.Planks;
            stone+=site.Stones;
        }
        Console.WriteLine($"seed={seed} crew={crew} framing={framing} residents={start}->{t.Villagers} beds={t.Beds} completed={t.Sites.Count(s=>s.Complete)} peak={peak} labour={labour} supply={supply} carrying={carried} first={firstProject} firstLonghouse={firstHome} planks={planks} stone={stone}");
        Check(peak>=Math.Min(crew,2) && peak<=crew && carried>0 && t.Villagers>start && planks>0 && stone>0,"Expected real growth, deliveries and crew");
    }

    static void Main()
    {
        foreach(int period in new[]{0,2,1})
            Check(Bakery(period,false)==Bakery(period,true),"Reload changed completion");
        foreach(int seed in new[]{9,17})
        foreach(int crew in new[]{1,3})
        foreach(bool bonus in new[]{false,true}) Village(seed,crew,bonus);
    }
}

namespace Hills
{
    public partial class Site { public int TrialBatches; }
    public partial class Town
    {
        public int BonusPeriod;
        public bool Framing;
        int TrialDuration(int ticks) => Framing ? (ticks*4+4)/5 : ticks;
        bool ExtraLoaf(Site s) => s.Kind==Kind.Bakery && s.Ready==Good.Bread &&
            BonusPeriod>0 && s.TrialBatches>0 && s.TrialBatches%BonusPeriod==0;
        void TrialBatch(Site s)
        {
            if(s.Ready!=Good.Bread) return;
            s.TrialBatches++;
            if(!ExtraLoaf(s)) return;
            s.ReadyCount++;
            s.MadeToday++;
            Today.Baked++;
            Today.Produce(Good.Bread);
        }
    }
}
