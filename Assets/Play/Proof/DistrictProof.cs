#if VALLEY_PROOF
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        string districtFork;

        ProofAction CheckDistricts(int step)
        {
            hints=false;
            if(step<=3) return CheckVillageStart(step,true);
            void Check(bool ok,string reason)
            {
                if(!ok) throw new Exception("District step "+step+" · "+reason);
            }
            void Capture(string name)
            {
                toast="";
                world.Refresh(.3f,true);
                RefreshScreen();
                Shot(name);
            }
            if(step==4)
            {
                ShowPost();
                GuestAction("Districts");
                Check(districtPage && town.Leader==TradeDistrict.None,"opening");
                Capture("Opening");
                return ProofAction.Hold;
            }
            if(step==5)
            {
                var t=Town.RiverMeadow(9,Difficulty.Normal,true);
                foreach(TradeDistrict d in Enum.GetValues(typeof(TradeDistrict)))
                    if(d!=TradeDistrict.None && Town.RequiredStudy(Town.Specialty(d).Anchor) is Study study)
                        t.Knowledge[(int)study]=true;
                t.Knowledge[(int)Study.Smoking]=true;
                t.SetStock(Good.Plank,14);
                t.SetStock(Good.Stone,8);
                t.SetStock(Good.Log,4);
                t.SetStock(Good.Copper,0);
                t.SetStock(Good.Grain,0);
                t.GrainSeeds=6;
                StartValley(null,t);
                Village();
                Check(Save(),"fork");
                districtFork=JsonUtility.ToJson(saved);
                return ProofAction.Hold;
            }
            var district=(TradeDistrict)(1+(step-6)/5);
            var (kind,good,activity)=Town.Specialty(district);
            bool fish=district==TradeDistrict.Fishing;
            int Stock() => fish ? town.SmokedFish : town.Available(good);
            int Price() => fish ? 1 : town.TradePrice(good,false);
            string Sale() => (fish ? "Smoked fish" : good.ToString())+" ×"+Stock()+"\nSell +"+Price();
            switch((step-6)%5)
            {
                case 0:
                    StartValley(ValleySave.Parse(districtFork));
                    PlaceMode(kind);
                    int index=town.Sites.Count;
                    // One riverside plot fits all five footprints with the same approach and bearing.
                    target=new Vector2Int(6,7);
                    PreviewPlan(target.Value);
                    ConfirmTool();
                    Check(town.Sites.Count==index+1,"plan "+kind);
                    var anchor=town.Sites[index];
                    Deselect();
                    for(int i=0;i<1800 && !anchor.Complete;i++) town.Tick(.05f);
                    Check(anchor.X==6 && anchor.Z==7 && anchor.Kind==kind && anchor.Complete && town.HasDistrict(district),"finish "+kind+" "+anchor.Status);
                    if(kind==Kind.Farm) town.PlanGrain(index);
                    if(kind==Kind.Quarry) Check(town.SetCopper(anchor,true),"copper order");
                    int before=fish ? town.Fish : Stock();
                    if(kind!=Kind.Warehouse)
                    {
                        int Produced() => (fish ? town.Fish : Stock())-before;
                        for(int i=0;i<7200 && Produced()<2;i++) town.Tick(.05f);
                        Check(Produced()>=2,"output "+kind+" "+anchor.Status+" "+Produced());
                        Debug.Log($"VALLEY {kind} delivered {before} to {before+Produced()}");
                        if(fish) Check(town.SmokeFish(),"smoke three servings");
                    }
                    Advance(.05f);
                    FrameWorkshop(anchor.X,anchor.Z,3.8f);
                    Capture(district+"Works");
                    break;
                case 1:
                    ShowPost();
                    GuestAction("Visit as "+town.Workers[town.Player].Name);
                    town.Tick(26,busy:true);
                    Check(town.AtPost,"arrive");
                    ShowPost();
                    if(good==Good.Copper) GuestAction("Ores");
                    Capture(district+"Post");
                    break;
                case 2:
                    GuestAction("Districts");
                    int coins=town.Coins,stock=Stock(),price=Price();
                    Check(stock>=2 && town.SalesLeft==4,"stock "+stock);
                    if(fish)
                    {
                        GuestAction("Copper ×"+town.Available(Good.Copper)+"\nSell +"+town.TradePrice(Good.Copper,false));
                        Check(town.Coins==coins && town.SalesLeft==4 && postReceipt.Contains("Quarry"),"missing quarry");
                    }
                    GuestAction(Sale());
                    Check(town.Exports[(int)district]==1 && town.Leader==TradeDistrict.None,"first sale");
                    StartValley(saved);
                    Check(town.AtPost && Stock()==stock-1 && town.Coins==coins+price,"first reload");
                    ShowPost(good==Good.Copper);
                    GuestAction("Districts");
                    GuestAction(Sale());
                    Check(town.Leader==district && town.FairPending && town.SalesLeft==2 &&
                        town.Coins==coins+2*price && Stock()==stock-2,"second sale");
                    Debug.Log($"VALLEY {district} {stock} to {Stock()} · {town.Coins-coins} coins");
                    Capture(district+"Sales");
                    break;
                case 3:
                    if(fish) Back(); else GuestAction("Back");
                    Check(!districtPage && orePage==(good==Good.Copper),"return");
                    StartValley(saved);
                    Check(town.Leader==district && town.FairPending,"invitation");
                    Village();
                    bool Pair()
                    {
                        int guests=0;
                        foreach(var w in town.Workers)
                            if(town.AtFair(w) && w.Status==activity && w.Steps==0 &&
                                w.X==(town.FairAtFire ? town.BonfireX : town.SquareX) &&
                                w.Z==(town.FairAtFire ? town.BonfireZ : town.SquareZ)) guests++;
                        return guests==2;
                    }
                    for(int i=0;i<9600 && !Pair();i++) town.Tick(.05f);
                    Check(Pair() && town.FairHost==district && !town.FairPending,"attendance "+district);
                    town.Tick(1);
                    Check(Pair(),"settled guests");
                    FrameWorkshop(town.FairAtFire ? town.BonfireX : town.SquareX,town.FairAtFire ? town.BonfireZ : town.SquareZ,3.1f);
                    Check(Save(),"save gathering");
                    Debug.Log($"VALLEY {activity} day {town.Day} tick {town.DayTick}");
                    Capture(district+"Fair");
                    break;
                case 4:
                    StartValley(saved);
                    ShowPost();
                    GuestAction("Districts");
                    Check(town.FairHost==district && town.Workers.FindAll(town.AtFair).Count==2,"host after reload");
                    Capture(district+"History");
                    break;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
