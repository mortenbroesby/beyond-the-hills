#if VALLEY_PROOF || !UNITY_5_3_OR_NEWER
using System;

namespace Hills
{
    // Prepare once. Both runs begin before work on the same market morning.
    public sealed class MarketDayTrial
    {
        public static void Require(bool ok,string detail)
        {
            if(!ok) throw new Exception("Market day · "+detail);
        }

        public static Site Farm(Town t) => t.Sites.Find(s=>s.Kind==Kind.Farm);

        public const int RoadEnd=2,Dawn=600,Leave=1000,Invite=1750,Evening=2800,Night=4650;
        public readonly Worker[] Residents;
        public readonly int Visitor;
        public Worker Harvester { get; private set; }
        public bool Sheaf { get; private set; }
        public bool MovedIn { get; private set; }
        public bool Together { get; private set; }
        readonly Town town;
        readonly (float x,float z)[] standing=new (float,float)[8];
        readonly int grain,seeds;
        readonly Site[] homes=new Site[8];

        public MarketDayTrial(Town t)
        {
            town=t;
            Require(t.Adults==8 && t.Day==3 && t.DayTick==Dawn && t.VisitorWaiting,"dawn");
            Residents=t.Workers.GetRange(0,8).ToArray();
            for(int i=0;i<8;i++)
            {
                homes[i]=t.HomeOf(Residents[i]);
                standing[i]=(Residents[i].FootX,Residents[i].FootZ);
            }
            Visitor=t.WaitingFace;
            grain=t.Available(Good.Grain);
            seeds=t.GrainSeeds;
        }

        public Worker Guest => town.Workers.Find(w=>w.Face==Visitor);

        public void Observe()
        {
            var t=town;
            bool AtFire(Worker w) => w.Task==Work.Bonfire && w.Steps==0 && w.X==t.BonfireX && w.Z==t.BonfireZ;
            if(t.DayTick==2880) Together=AtFire(Residents[4]) && AtFire(Residents[5]);
            for(int i=0;i<t.Adults;i++)
            {
                var w=t.Workers[i];
                if(w.Task==Work.Harvest) Harvester=w;
                if(t.DayTick<=Dawn+100 && w!=Harvester)
                    Require((w.FootX,w.FootZ)==standing[i],"moved bystander "+w.Name);
                if(w==Harvester && t.DayTick<=Dawn+100)
                {
                    float dx=w.FootX-w.PreviousFootX,dz=w.FootZ-w.PreviousFootZ;
                    Require(dx*dx+dz*dz<=.18f*.18f,"departure step "+t.DayTick+" "+MathF.Sqrt(dx*dx+dz*dz));
                    var plot=Farm(t).Field[0];
                    float x=w.FootX-plot.X,z=w.FootZ-plot.Z;
                    if(t.DayTick==675) Require(w.Task==Work.Harvest && x*x+z*z<.25f*.25f,"visible harvest "+x+" "+z);
                    if(t.DayTick==700) Require(w.Task==Work.CarrySheaf && x*x+z*z>.5f*.5f,"visible sheaf");
                }
                if(w==Harvester && w.Task==Work.CarrySheaf && w.Cargo==Good.Grain) Sheaf=true;
                if(w.Face==Visitor && w.Task==Work.Visit && w.SiteIndex>0 && w.Timer>0 &&
                    t.Sites[w.SiteIndex]==t.HomeOf(w)) MovedIn=true;
            }
        }

        public void CheckRecovery(Town copy)
        {
            Require(copy.Day==town.Day && copy.DayTick==Night && copy.Adults==town.Adults &&
                copy.VisitorWaiting==town.VisitorWaiting && copy.WaitingFace==town.WaitingFace &&
                copy.LastSupper==town.LastSupper && copy.Sold(0)==town.Sold(0) &&
                copy.LowerRepaired==town.LowerRepaired,"night recovery");
            for(int i=0;i<town.Adults;i++)
            {
                var before=town.Workers[i];
                var after=copy.Workers[i];
                Require(after.Face==before.Face && after.Name==before.Name && after.Task==before.Task &&
                    after.SiteIndex==before.SiteIndex && after.Meals.Latest==before.Meals.Latest &&
                    copy.Sites.IndexOf(copy.HomeOf(after))==town.Sites.IndexOf(town.HomeOf(before)),"recovered "+before.Name);
            }
            var runa=copy.Workers[copy.Player];
            foreach(var good in new[]{Good.Log,Good.Plank})
                Require(runa.Count(good)==town.Workers[town.Player].Count(good),"recovered pack "+good);
            var farm=Farm(town);
            for(int x=RoadEnd;x<=farm.GateX;x++) Require(copy.Road(x,farm.GateZ)==town.Road(x,farm.GateZ),"recovered road");
        }

        public void CheckHarvest()
        {
            Require(Sheaf && town.Available(Good.Grain)==grain+1 && town.GrainSeeds==seeds+1 &&
                Farm(town).MadeToday==1,"one sheaf, grain and seed");
        }

        public void CheckNight(bool active)
        {
            var t=town;
            Require(t.Day==3 && t.DayTick==Night && Together,"evening together");
            for(int i=0;i<8;i++)
                Require(t.Workers[i]==Residents[i] && homes[i]!=null && t.HomeOf(Residents[i])==homes[i],"household "+i);
            Require(t.VisitorWaiting!=active && MovedIn==active && (active ? Guest!=null && t.HomeOf(Guest)!=null :
                t.WaitingFace==Visitor && Guest==null),"invitation");
            int diners=active ? 9 : 8;
            Require(t.LastDiners==diners && t.LastSupper==diners && t.Adults==diners,"shared supper");
            int asleep=0;
            for(int i=0;i<t.Adults;i++)
            {
                var w=t.Workers[i];
                Require(w.Meals.Latest is not (Plate.None or Plate.Missed) && w.MissedMeals==0,w.Name+" hungry");
                if(w.Task!=Work.Sleeping) continue;
                Require(t.Sites[w.SiteIndex]==t.HomeOf(w),w.Name+" away");
                asleep++;
            }
            Require(asleep==diners-2,"two on duty");
            var runa=t.Workers[t.Player];
            Require(t.LowerRepaired==active && !t.UpperRepaired && t.Sold(0)==active &&
                runa.Count(Good.Log)==(active ? 0 : 2) && runa.Count(Good.Plank)==(active ? 2 : 0),"personal costs");
            var farm=Farm(t);
            for(int x=RoadEnd;x<=farm.GateX;x++) Require(t.Road(x,farm.GateZ)==active,"farm road "+x);
            CheckHarvest();
        }

        public static Town Morning()
        {
            var t=Town.RiverMeadow(9,Difficulty.Normal,true);
            t.SetPlanning(false);
            t.SetStock(Good.Plank,12);
            t.SetStock(Good.Bread,20);
            Require(t.Place(Kind.Farm,6,7),"commission farm");
            var farm=Farm(t);
            farm.Policy=Planting.Finish;
            Require(t.Place(Kind.Cottage,-5,0),"commission home");
            Require(t.TakeControl(t.Player),"guide");
            void Scout(int x,int z)
            {
                Require(t.MoveTo(x,z)=="","survey");
                for(int i=0;i<1800 && t.HasTarget;i++) t.Tick(.05f);
                Require(!t.HasTarget,"arrival");
            }
            Scout(t.LandingX(Town.LowerWharf),Town.LowerWharf);
            Scout(t.LandingX(Town.UpperWharf),Town.UpperWharf);
            Scout(t.HomeX,t.HomeZ);
            t.ReleaseControl();
            Require(t.ClearHarbour() && t.Day==1,"surveyed both banks");
            // The survey ends between clock marks. Step exactly to the family morning.
            while(t.Day==1) t.Tick(.05f);
            Require(t.SettlePair(false),$"settle household {t.Day}/{t.DayTick} {t.VisitorName} {t.WelcomeIssue}");
            t.SetStock(Good.Bread,20);
            t.Tick(Town.DaySeconds+Dawn*.05f);
            Require(t.Day==3 && t.DayTick==Dawn && t.Adults==8 && t.VisitorWaiting && !t.VisitingPair &&
                t.WelcomeIssue=="" && farm.Complete,"morning "+t.Day+" "+t.Adults+" "+t.Beds+" "+t.WelcomeIssue);
            t.AcknowledgeMail();
            Require(t.Workers[t.Player].Add(Good.Log),"second log");
            int index=t.Sites.IndexOf(farm);
            for(int x=2;x<=10 && farm.Field.Length==0;x++)
            for(int z=3;z<=11 && farm.Field.Length==0;z++) t.MarkField(index,new CropSquare(x,z));
            Require(farm.Field.Length==1,"ready field");
            farm.Field[0].Tilled=true;
            farm.Beds[0]=Site.Ripe;
            return t;
        }
    }
}
#endif
