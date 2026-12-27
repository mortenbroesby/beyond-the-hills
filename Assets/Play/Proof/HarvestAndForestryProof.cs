#if VALLEY_PROOF
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        int startingFirs;

        ProofAction CheckHarvestAndForestry()
        {
            switch(frame)
            {
                case 128:
                    for(int k=0;k<6;k++)
                    {
                        Choose(k==2 ? PlotKind.Stone : k>3 ? PlotKind.Fence : PlotKind.Flowers);
                        Pick(world.View.WorldToScreenPoint(world.Ground(Town.FineCentre(4+k),Town.FineCentre(3))));
                        ConfirmSpot();
                    }
                    if(town.Plots.Count!=6 || town.Controlled>=0) throw new Exception("Decorate");
                    Choose(PlotKind.Flowers);
                    SelectSpot(new Vector2Int(6,4));
                    break;
                case 131: Shot("Decorate"); break;
                case 134:
                    if(!Save() || saved.Town.Plots.Count!=6) throw new Exception("Decoration save");
                    StartSettlementProof();
                    TakeCharge(false);
                    SelectWorker(1);
                    break;
                case 137:
                    Shot("Appoint"); break;
                case 138:
                    if(!town.Appoint(1)) throw new Exception("appoint");
                    SelectWorker(0);
                    PlayAs();
                    Advance(38);
                    if(!Save() || saved.Town.Steward!=1 || saved.Town.PlanningReview!=1 || saved.Town.Sites.Count!=2) throw new Exception("steward save");
                    StartValley(saved);
                    orders=true;
                    break;
                case 140: toast=""; Shot("Steward"); break;
                case 142:
                    Advance(600);
                    if(!town.Sites.Exists(s=>s.Kind==Kind.Bakery && s.Complete) || town.Controlled!=0 || town.Beds!=6) throw new Exception("steward growth");
                    StartSettlementProof();
                    AdvanceFrame(720);
                    if(town.Beds<4 || !town.Sites.Exists(s=>s.Kind==Kind.Bakery && s.Complete)) throw new Exception("Village growth");
                    Village();
                    Centre();
                    toast="";
                    break;
                case 148:
                    CheckVillageMapInput();
                    Shot("Growth");
                    break;
                case 151:
                    StartSettlementProof();
                    startingFirs=town.Trees.Count;
                    TakeCharge(false);
                    SelectWorker(0);
                    PlayAs();
                    Choose(PlotKind.Gather);
                    world.Focus(-3,-3);
                    zoom=world.Size=3;
                    break;
                case 154: Shot("WildSeeds"); break;
                case 155:
                    Pick(world.View.WorldToScreenPoint(world.Ground(-3,-3)));
                    ConfirmSpot();
                    Advance(12);
                    if(town.GrainSeeds!=6 || town.FirSeeds!=4 || town.Finds.Count!=6) throw new Exception("gather");
                    Choose(PlotKind.Fell);
                    world.Focus(-3,3);
                    Pick(world.View.WorldToScreenPoint(world.Ground(-3,3)));
                    ConfirmSpot();
                    for(int i=0;i<200 && town.ChopTicks<8;i++) Advance(.05f);
                    if(town.ChopTicks<8 || !Save()) throw new Exception("chop");
                    StartValley(saved);
                    Choose(PlotKind.Fell);
                    break;
                case 157:
                    reduced=false;
                    Shot("Chopping");
                    break;
                case 158:
                    world.VerifyTimber(Good.Log,town.Controlled);
                    if(!world.transform.Find("Falling fir")) throw new Exception("Missing fall on final axe strike");
                    Shot("TimberLog");
                    break;
                case 159:
                    if(world.transform.Find("Falling fir")) throw new Exception("Lingering fall");
                    Advance(12);
                    world.VerifyTimber(Good.None,town.Controlled);
                    Debug.Log("VALLEY solid plank restore, log pickup and handoff");
                    if(town.Trees.Count!=startingFirs-1 || town.Available(Good.Log)!=1 || town.FirSeeds!=5) throw new Exception("log delivery");
                    world.VerifyGrove();
                    Choose(PlotKind.Sapling);
                    Pick(world.View.WorldToScreenPoint(world.Ground(-3,3)));
                    ConfirmSpot();
                    Advance(10);
                    if(town.Trees.Count!=startingFirs || town.Trees[startingFirs-1].Ripe || town.FirSeeds!=4) throw new Exception("replant");
                    world.VerifyGrove();
                    break;
                case 160:
                    if(!town.Trees[startingFirs-1].Ripe) throw new Exception("regrowth");
                    Debug.Log("VALLEY gathered, restored mid-chop, delivered log and regrew fir");
                    break;
                case 161: Open(Panel.Goods); Shot("Seeds"); break;
            }
            return ProofAction.Advance;
        }
    }
}
#endif
