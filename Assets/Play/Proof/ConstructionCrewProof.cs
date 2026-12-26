#if UNITY_STANDALONE_OSX && !VALLEY_PROFILE
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        void OrderWarehouse()
        {
            Advance(4);
            town.SetStock(Good.Plank,6);
            town.SetStock(Good.Stone,2);
            SeedStudy(Study.Sawing);
            if(!town.HallReady || town.FreeHammers!=2 || !town.Place(Kind.Warehouse,-5,0))
                throw new Exception("Return loans and order warehouse");
        }

        ProofAction CheckConstructionCrew()
        {
            switch(frame)
            {
                case 390:
                    difficulty=Difficulty.Normal;
                    BeginVillageProof();
                    if(!town.AssignBuilder(1,0) || !town.SetBuilderLimit(3)) throw new Exception("Preferred builder");
                    if(!town.FoundHall() || !town.SetCrew(0,3)) throw new Exception("Crew order");
                    Advance(.25f);
                    FrameWorkshop(0,1.8f,1.95f);
                    if(!town.Workers.Exists(w=>w.HammerPickup>0)) throw new Exception("Pickup");
                    toast="";
                    Shot("ToolPickup");
                    return ProofAction.Hold;
                case 391:
                    Advance(1.35f);
                    if(town.FreeHammers!=0 || town.Crew(0)!=3 || !Save()) throw new Exception("Hall crew");
                    StartValley(saved);
                    if(town.Sites[0].CrewLimit!=3 || town.FreeHammers!=0 || town.Builder(1)!=town.Workers[0] || town.BuilderLimit!=3) throw new Exception("Restore loans");
                    paused=true;
                    float heldFrame=town.Sites[0].Progress;
                    Advance(3);
                    if(town.Sites[0].Progress!=heldFrame || town.FreeHammers!=0) throw new Exception("Paused crew");
                    paused=false;
                    FrameWorkshop(0,1,1.8f);
                    toast="";
                    if(scenario=="crew")
                    {
                        SelectSite(0,false);
                        OpenBuilders();
                        Shot("VillageBuilders");
                    }
                    else Shot("HammerLift");
                    return ProofAction.Hold;
                case 392:
                    Advance(.3f);
                    if(scenario=="crew")
                    {
                        OrderWarehouse();
                        SelectSite(1,true);
                        town.Sites[1].BuildPriority=2;
                        if(!Save() || saved.Town.Sites[1].BuildPriority!=2) throw new Exception("Priority restore");
                        Shot("BuildOrder");
                    }
                    else Shot("HammerStrike");
                    return ProofAction.Hold;
                case 393:
                    if(scenario!="crew") OrderWarehouse();
                    Deselect();
                    for(int i=0;i<120 && town.Sites[1].Progress==0;i++) Advance(.5f);
                    if(!town.Workers.Exists(w=>w.SiteIndex==1 && w.BuildTicks>360) || !Save())
                        throw new Exception("Save warehouse construction");
                    StartValley(saved);
                    if(town.Sites[1].Planks!=4 || town.Sites[1].Stones!=2 || town.Sites[1].Progress<=0)
                        throw new Exception("Restore warehouse deliveries and labour");
                    paused=false;
                    Advance(90);
                    if(town.PublicSlots!=288) throw new Exception("Warehouse capacity");
                    FrameWorkshop(-5,0,2.4f);
                    toast="";
                    Shot("Warehouse");
                    return ProofAction.Hold;
            }
            return ProofAction.Advance;
        }
    }
}
#endif
