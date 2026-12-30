#if VALLEY_PROOF
using System;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        ProofAction CheckRiverOrders(int step,bool solo)
        {
            if(step<=10) return CheckHarbour(step,solo);
            const int high=Town.UpperWharf;
            var runa=town.Workers[town.Player];
            void Check(bool ok,string detail)
            {
                if(!ok) throw new Exception($"River orders {step}: {detail}");
            }
            void Orders()
            {
                world.RotateMap(-world.Yaw);
                world.Size=zoom=narrow ? 4.7f : 3.1f;
                GuestAction("Actions");
                GuestAction("Harbour");
                world.Refresh(0,true);
                toast="";
            }
            void ReturnToBend()
            {
                if(town.HelpingVillage) GuestAction("Take over");
                // Runa may already be carrying her own shore catch home.
                for(int i=0;i<800 && runa.Task==Work.Back;i++) Advance(.05f);
                Orders();
                if(!town.AtLanding(high))
                {
                    GuestAction("Walk to Bend");
                    for(int i=0;i<1800 && town.HasTarget;i++) Advance(.05f);
                    Orders();
                }
                Check(town.AtLanding(high) && town.SailingTicks==0,"back to Bend "+runa.Task);
            }
            void Midstream(int angle,bool fish)
            {
                var p=town.SkiffPoint(100);
                world.RotateMap(angle-world.Yaw);
                world.Size=zoom=narrow ? 3.3f : 2.2f;
                world.Focus(p.x,p.z);
                world.Refresh(0,true);
                toast="";
                world.VerifyReturn(fish);
                Shot((fish ? "Fish" : "Boards")+angle);
            }
            switch(step)
            {
                case 11:
                    GuestAction("Take log into pack");
                    GuestAction("Back to shore");
                    Check(town.Voyage==RiverRun.None && runa.Count(Good.Log)==1,"no spend");
                    Orders();
                    Shot("Net");
                    break;
                case 12:
                    GuestAction("Send fishing");
                    Check(town.Voyage==RiverRun.Net && saved.Town.SailingTicks==200,"net out");
                    Advance(5);
                    Orders();
                    Shot("Fishing");
                    break;
                case 13:
                    GuestAction("Back to shore");
                    Advance(10);
                    Check(town.Voyage==RiverRun.Catch && town.SailingTicks==100 && Save(),"catch");
                    StartValley(saved);
                    break;
                case >=14 and <=21:
                    Midstream((step-14)*45,true);
                    break;
                case 22:
                    Advance(5);
                    ReturnToBend();
                    Shot("FishHome");
                    break;
                case 23:
                    int food=town.PersonalFish,made=town.Today.Fresh.Made;
                    GuestAction(solo ? "Take 1 fish" : "Carry fish home");
                    Check(town.Voyage==RiverRun.None && (solo ? town.PersonalFish==food+1 :
                        runa.Catch && runa.Task==Work.Back),"collect");
                    for(int i=0;i<800 && runa.Catch;i++) Advance(.05f);
                    Check(!runa.Catch && (solo || town.Today.Fresh.Made>made),"delivered");
                    town.Tick(2*Town.DaySeconds-town.DayTick*.05f+40,busy:true);
                    Check(town.MarketOpen && Save(),"market morning");
                    StartValley(saved);
                    break;
                case 24:
                    ReturnToBend();
                    Check(town.AtLanding(high) && runa.Count(Good.Log)==1,"trade bank "+runa.Task);
                    GuestAction("Load 1 pack log");
                    Shot("Offer");
                    break;
                case 25:
                    GuestAction("Trade for planks");
                    Check(town.Voyage==RiverRun.Market && town.Sold(0) && town.SkiffLoad.Count==1,"shared sale");
                    Advance(5);
                    Check(Save(),"trade save");
                    StartValley(saved);
                    break;
                case 26:
                    Advance(10);
                    Check(town.Voyage==RiverRun.Boards && town.SailingTicks==100 && town.SkiffLoad.Empty,"exchange");
                    break;
                case >=27 and <=34:
                    Midstream((step-27)*45,false);
                    break;
                case 35:
                    Advance(5);
                    ReturnToBend();
                    Shot("BoardsHome");
                    break;
                case 36:
                    int before=runa.Count(Good.Plank);
                    GuestAction("Take 2 planks");
                    Check(town.Voyage==RiverRun.None && runa.Count(Good.Plank)==before+2 &&
                        town.Sold(0) && Save(),"one lot");
                    StartValley(saved);
                    Check(town.Sold(0) && town.Workers[town.Player].Count(Good.Plank)==before+2,"receipt");
                    break;
                case 37:
                    Check(!town.AtMarket && town.MarketOpen && town.Sold(0),"remote sale");
                    if(solo) GuestAction("Journal");
                    else ShowInnPage(InnPage.Journal);
                    GuestAction("Cart in town");
                    Shot("Sold");
                    break;
            }
            return ProofAction.Hold;
        }
    }

    public sealed partial class ValleyWorld
    {
        internal void VerifyReturn(bool fish)
        {
            VerifyFreight((Town.LowerWharf+Town.UpperWharf)*.5f,false);
            if(freightFish.gameObject.activeInHierarchy!=fish ||
                portBoard.gameObject.activeInHierarchy==fish || starboardBoard.gameObject.activeInHierarchy==fish)
                throw new Exception("Wrong return cargo");
        }
    }
}
#endif
