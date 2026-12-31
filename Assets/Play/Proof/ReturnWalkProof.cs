#if VALLEY_PROOF
using System;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        ProofAction CheckReturnWalk(int step,bool solo)
        {
            if(step<=36) return CheckRiverOrders(step,solo);
            void Check(bool ok,string detail)
            {
                if(!ok) throw new Exception($"Return walk {step} {detail} day {town.Day} tick {town.DayTick}");
            }
            Worker Runa() => town.Workers[town.Player];
            void FramePair()
            {
                world.Size=zoom=narrow ? 4.7f : 3.2f;
                world.Focus(Runa().X,Runa().Z);
                world.Refresh(0,true);
                toast="";
            }
            void Arrive()
            {
                for(int i=0;i<2400 && town.HasTarget;i++) Advance(.05f);
                Check(!town.HasTarget,"arrival");
                FramePair();
            }
            void Travel(int x,int z)
            {
                Map();
                if(town.HelpingVillage) GuestAction("Take over");
                Check(town.MoveTo(x,z)=="","walk "+x+","+z);
                Arrive();
            }
            void Journal()
            {
                GuestAction("Journal");
                GuestAction("River lamp");
                GuestAction("Explore rumours");
                for(int i=0;i<town.LeadCount && CurrentClue.Kind!=Secret.Lookout;i++) GuestAction("›");
                Check(CurrentClue.Kind==Secret.Lookout,"pass page");
            }
            switch(step)
            {
                case 37:
                    Check(Runa().Count(Good.Plank)==2 && Runa().Add(Good.Log),"skiff planks and marker timber");
                    var tower=town.SecretAt(Secret.Lookout);
                    Travel(tower.X,tower.Z+1);
                    Pick(world.SecretPixel(tower));
                    GuestAction("Survey the valley");
                    GuestAction("Walk to Rowan Pass");
                    Arrive();
                    GuestAction("Inspect pass");
                    GuestAction("Mark pass · 1 pack log");
                    GuestAction("Close");
                    Check(town.PassOpen,"marker");
                    if(solo)
                    {
                        Travel(0,1);
                        Check(town.OrderVillage(-5,0,0),"order village "+town.HallIssue(-5,0,0));
                        for(int i=0;i<2400 && !town.HallReady;i++) Advance(.05f);
                    }
                    Check(town.HallReady && town.PassConnected,"hall");
                    Travel(town.InnX,town.InnZ+1);
                    Check(town.AtInn,"inn");
                    ShowInnPage(InnPage.Door);
                    GuestAction("Ask for a bed");
                    Shot("Bed");
                    break;
                case 38:
                    int day=town.Day;
                    GuestAction($"Sleep until {town.WakeHour:00}:00");
                    Check(town.AtInn && town.Day>day,"morning");
                    Travel(town.HomeX,town.HomeZ);
                    Check(town.AtHall,"hall gate");
                    Open(Panel.Pack);
                    GuestAction("Craft");
                    GuestAction("Hammer");
                    Check(recipe.Ready && recipe.PackPlanks==2 && recipe.HallPlanks==0,"skiff recipe");
                    Shot("Hammer");
                    break;
                case 39:
                    int stock=town.Available(Good.Plank);
                    GuestAction("Craft hammer");
                    Check(Runa().Gear==Gear.Hammer && Runa().Count(Good.Plank)==0 &&
                        town.Available(Good.Plank)==stock,"equipment");
                    Map();
                    Journal();
                    Check(town.PassGuest()!=null,"free neighbour "+string.Join(",",town.Workers.ConvertAll(w=>w.Name+" "+w.Task)));
                    Shot("Invite");
                    break;
                case 40:
                    GuestAction("Close");
                    Check(town.PassWalker==null && town.AtHall,"no automatic invitation");
                    Map();
                    Journal();
                    Check(Save(),"before invitation");
                    GuestAction("Walk alone");
                    Check(town.PassWalker==null && town.HasTarget,"unaccompanied");
                    StartValley(saved);
                    Journal();
                    var guest=town.PassGuest();
                    GuestAction("Walk with "+guest.Name);
                    Advance(4);
                    Check(town.PassWalker==guest && town.HasTarget,"departure");
                    FramePair();
                    Shot("Pair");
                    break;
                case 41:
                    int face=town.PassWalker.Face, remaining=town.PassWalker.Timer;
                    ExecuteMap(MapCommand.Role,0);
                    Check(!Personal && Save(),"handoff");
                    StartValley(saved);
                    Check(!Personal && town.PassWalker?.Face==face && town.PassWalker.Timer==remaining,"restore");
                    ExecuteMap(MapCommand.Role,0);
                    Journal();
                    Shot("Recall");
                    break;
                case 42:
                    var original=ValleySave.Parse(UnityEngine.JsonUtility.ToJson(saved));
                    GuestAction("Send "+town.PassWalker.Name+" home");
                    Check(town.PassWalker==null && town.PassSigner==null && !town.HasTarget,"recall");
                    StartValley(original);
                    ExecuteMap(MapCommand.Role,0);
                    if(solo)
                    {
                        // Run ahead using a waypoint so Runa can inspect before the guest arrives.
                        var end=town.PassEnd();
                        Travel(end.x-2*Math.Sign(end.x),end.z);
                    }
                    Journal();
                    GuestAction("Walk to Rowan Pass");
                    Arrive();
                    if(solo) Check(!town.AtMarkerTogether,"early arrival");
                    if(!town.AtMarkerTogether)
                    {
                        GuestAction("Inspect pass");
                        Shot("Wait");
                    }
                    break;
                case 43:
                    if(panel==Panel.Rumour)
                    {
                        GuestAction("Wait on map");
                        Check(panel==Panel.Map && town.PassWalker!=null,"time can advance");
                    }
                    for(int i=0;i<1200 && !town.AtMarkerTogether;i++) Advance(.05f);
                    Check(town.AtMarkerTogether && town.PassSigner==null,"together");
                    FramePair();
                    Shot("Together");
                    break;
                case >=44 and <=50:
                    int angle=(step-43)*45;
                    world.RotateMap(angle-world.Yaw);
                    FramePair();
                    Shot("Together"+angle);
                    break;
                case 51:
                    GuestAction("Inspect pass");
                    Shot("Sign");
                    break;
                case 52:
                    string name=town.PassWalker.Name;
                    GuestAction("Sign and walk home");
                    Check(town.PassSigner==name && town.HasTarget && Save(),"sign");
                    StartValley(saved);
                    Arrive();
                    for(int i=0;i<1200 && town.Workers.Exists(w=>w.Task==Work.PassHome);i++) Advance(.05f);
                    Check(town.AtHall && town.PassSigner==name && Runa().Gear==Gear.Hammer &&
                        !town.Workers.Exists(w=>w.Task==Work.PassHome),"home");
                    Journal();
                    Shot("Signed");
                    break;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
