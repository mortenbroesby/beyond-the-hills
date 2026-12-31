#if VALLEY_PROOF
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        ProofAction CheckSuccession(int step)
        {
            hints=false;
            if(step<=3) return CheckVillageStart(step,true);
            void Check(bool ok,string detail)
            {
                if(!ok) throw new Exception($"Succession {step} day {town.Day} · {detail}");
            }
            void Capture(string name)
            {
                toast="";
                world.Refresh(.3f,true);
                RefreshScreen();
                Shot(name);
            }
            void Families()
            {
                if(Personal)
                {
                    GuestAction("Sky clock");
                    GuestAction("Daily report");
                }
                else
                {
                    SelectSite(0,true);
                    PressOrder(MapCommand.Daily);
                }
                GuestAction("Families");
            }
            void History()
            {
                Families();
                GuestAction("Households");
                GuestAction("Generations");
            }
            void Dawn()
            {
                town.SetStock(Good.Bread,20);
                town.Tick(Town.DaySeconds-town.DayTick*.05f);
            }
            void Plan(Kind kind)
            {
                int count=town.Sites.Count;
                PlaceMode(kind);
                for(int r=0;r<=12 && town.Sites.Count==count;r++)
                for(int dz=-r;dz<=r && town.Sites.Count==count;dz++)
                for(int dx=-r;dx<=r && town.Sites.Count==count;dx++)
                {
                    if(Math.Max(Math.Abs(dx),Math.Abs(dz))!=r || !town.CanPlace(kind,6+dx,7+dz)) continue;
                    target=new Vector2Int(6+dx,7+dz);
                    PreviewPlan(target.Value);
                    ConfirmTool();
                }
                Check(town.Sites.Count==count+1 && site==count,"place "+kind);
            }
            void Assign(int i)
            {
                PressOrder(MapCommand.Builders);
                PressOrder(MapCommand.BuilderSlot,town.Builder(2)?.Name ?? "Auto 2");
                for(int j=0;j<town.Workers.Count && CandidateIndex()!=i;j++) PressOrder(MapCommand.NextWorker);
                PressOrder(MapCommand.Assign,"Assign "+town.Workers[i].Name);
                PressOrder(MapCommand.DoneBuilder);
                Deselect();
            }
            Worker Elder()=>town.Workers[0];
            Worker Heir()=>town.Workers[11];
            (int home,int practice,Gear gear,int logs,Plate last) Record(Worker w) =>
                (town.HomeOf(w).Number,w.Practice[(int)Gear.Hammer],w.Gear,w.Chest[0].Count,w.Meals.Latest);
            void Finish(Worker graduate)
            {
                var job=town.Sites[^1];
                bool worked=false;
                for(int i=0;i<2400 && !job.Complete;i++)
                {
                    town.Tick(.05f);
                    worked|=graduate.Task==Work.Processing && graduate.SiteIndex==town.Sites.Count-1;
                }
                Check(worked && job.Complete,"graduate at work · "+job.Status+" "+graduate.Status);
            }
            switch(step)
            {
                case 4:
                    History();
                    Check(page==2 && hitLayer.Q<ScreenAction>("Hand over")==null,"unassigned");
                    Back();
                    Capture("Directory");
                    break;
                case 5:
                    GuestAction("Back to families");
                    Check(panel==Panel.Families && page==0,"directory back");
                    var t=Town.RiverMeadow(9,Difficulty.Normal,true);
                    t.SetPlanning(false);
                    t.SetHaulers(0);
                    t.SetStock(Good.Plank,12);
                    t.SetStock(Good.Stone,4);
                    if(Town.RequiredStudy(Kind.FamilyCottage) is Study study) t.Knowledge[(int)study]=true;
                    StartValley(null,t);
                    Village();
                    Plan(Kind.FamilyCottage);
                    Deselect();
                    for(int i=0;i<9 && town.Adults<10;i++)
                    {
                        Dawn();
                        town.SetStock(Good.Bread,20);
                        town.WelcomeVisitor(false);
                    }
                    Check(town.Adults==10 && town.Beds==12,"family home");
                    Families();
                    GuestAction("Allow births");
                    Map();
                    Dawn(); Dawn();
                    Check(town.Children.Count==1 && Save(),"birth");
                    StartValley(saved);
                    Plan(Kind.Cottage);
                    Deselect();
                    Dawn(); Dawn();
                    Check(town.Children.Count==2,"second birth");
                    Families();
                    GuestAction("Pause births");
                    Capture("Child");
                    break;
                case 6:
                    Map();
                    Dawn(); Dawn();
                    Check(town.Children.Count==1 && town.Workers[10].Born==town.Day-Town.GrowingNights,"grown");
                    town.Tick(30);
                    History();
                    GuestAction("Previous");
                    Capture("Grown");
                    break;
                case 7:
                    Map();
                    Plan(Kind.Cottage);
                    Assign(10);
                    Finish(town.Workers[10]);
                    Check(town.Workers[10].FirstBuildDay==town.Day,"first job");
                    SelectSite(0,false);
                    Assign(0);
                    History();
                    Check(hitLayer.Q<ScreenAction>("Hand over")==null,"early");
                    Capture("Early");
                    break;
                case 8:
                    Map();
                    Dawn(); Dawn();
                    Check(town.Children.Count==0 && Heir().Born==town.Day-Town.GrowingNights,"second graduate");
                    town.Tick(30);
                    Plan(Kind.Cottage);
                    Assign(11);
                    Finish(Heir());
                    SelectSite(0,false);
                    Assign(0);
                    town.Tick(6);
                    Elder().Slots[0]=new PackSlot{Tool=Gear.Hammer,Count=1};
                    Elder().Equipped=0;
                    Heir().Chest[0]=new PackSlot{Good=Good.Log,Count=2};
                    Check(town.HandoverIssue(Elder(),Heir())=="",town.HandoverIssue(Elder(),Heir()));
                    History();
                    GuestAction("Hand over");
                    Check(successorIndex==10,"first graduate");
                    GuestAction("Another successor");
                    Check(successorIndex==11,"choose second graduate");
                    Capture("Choice");
                    break;
                case 9:
                    GuestAction("Review");
                    Capture("Confirm");
                    break;
                case 10:
                    GuestAction("Cancel");
                    Check(page==3 && !Elder().Retired && town.Builder(2)==Elder(),"cancel");
                    Back();
                    Check(page==2 && !Elder().Retired,"leave selection");
                    GuestAction("Hand over");
                    GuestAction("Another successor");
                    GuestAction("Review");
                    int bread=town.Available(Good.Bread);
                    int experience=Heir().Practice[(int)Gear.Hammer];
                    var home=town.HomeOf(Elder());
                    var childHome=town.HomeOf(Heir());
                    GuestAction("Retire now");
                    Check(Elder().Retired && town.Builder(2)==Heir() && town.HomeOf(Elder())==home &&
                        town.HomeOf(Heir())==childHome && town.Available(Good.Bread)==bread &&
                        Heir().Practice[(int)Gear.Hammer]==experience &&
                        hitLayer.Q<ScreenAction>("Retire now")==null,"handover");
                    Capture("Retired");
                    break;
                case 11:
                    Map();
                    var senior=Record(Elder());
                    var junior=Record(Heir());
                    Check(Save(),"handover save");
                    StartValley(saved);
                    Check(Record(Elder())==senior && Record(Heir())==junior &&
                        Elder().Gear==Gear.Hammer && Heir().Chest[0].Count==2 && town.Builder(1)==null,"custody");
                    Check(Elder().Successor==Heir().Face+1 && Heir().Predecessor==Elder().Face+1 &&
                        town.SuccessorName(Elder())==Heir().Name && town.PredecessorName(Heir())==Elder().Name,"restore");
                    History();
                    GuestAction("Previous");
                    Capture("Heir");
                    break;
                case 12:
                    Map();
                    Plan(Kind.Cottage);
                    Deselect();
                    Finish(Heir());
                    Debug.Log($"VALLEY succession {Elder().Name} to {Heir().Name} · born {Heir().Born}, adult {Heir().AdultSince}, built {Heir().FirstBuildDay}, inherited {Heir().InheritedDay}");
                    FrameWorkshop(town.Sites[^1].X,town.Sites[^1].Z,3.3f);
                    Capture("Later");
                    break;
                case 13:
                    town.SetStock(Good.Bread,20);
                    town.Tick((Town.SupperTick-town.DayTick)*.05f+.1f);
                    Check(town.LastSupper==12 && town.LastDiners==12 && town.Builder(2)==Heir() &&
                        Elder().Meals.Latest!=Plate.Missed && Heir().Meals.Latest!=Plate.Missed && Save(),"supper");
                    StartValley(saved);
                    GuideRuna();
                    History();
                    Check(Personal && hitLayer.Q<ScreenAction>("Hand over")==null,"read only");
                    Capture("Personal");
                    break;
                case 14:
                    GuestAction("Previous");
                    Check(hitLayer.Q<ScreenAction>("Hand over")==null && town.LastDiners==12,"personal heir");
                    Capture("PersonalHeir");
                    break;
                case 15:
                    Back(); Back();
                    Check(page==0 && panel==Panel.Families,"back");
                    break;
                case 16:
                    Map();
                    Check(town.Builder(2)==Heir() && Elder().Retired,"final");
                    Capture("Return");
                    break;
                case 17:
                    Check(town.ValidHomes() && town.ValidSquare() && town.LastSupper==12 &&
                        town.LastDiners==12 && Heir().Practice[(int)Gear.Hammer]>=2,"home and practice");
                    break;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
