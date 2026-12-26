#if UNITY_STANDALONE_OSX && !VALLEY_PROFILE
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        ProofAction CheckMetalworking()
        {
            switch(frame)
            {
                case 504:
                    Debug.Log("VALLEY practical studies, cooking and cart restore passed");
                    BeginVillageProof();
                    town.Trees.Clear();
                    SeedStudy(Study.Metalworking);
                    OpenKnowledge();
                    inspected=Study.Metalworking;
                    Shot("MetalStudy");
                    return ProofAction.Hold;
                case 505:
                    Open(Panel.Construct);
                    buildGroup=AllProjects;
                    buildOffset=Mathf.Min(BuildLimit,Array.IndexOf(Projects,(Kind?)Kind.Kiln)/BuildColumns*(CardHeight+CardGap));
                    Shot("MetalBuild");
                    return ProofAction.Hold;
                case 506:
                    Map();
                    Deselect();
                    town.SetStock(Good.Plank,4);
                    if(!town.Place(Kind.Kiln,-5,0) || !town.Place(Kind.Blacksmith,3,0))
                        throw new Exception("Workshop placement");
                    Advance(60);
                    town.SetStock(Good.Log,1);
                    town.Ore=4;
                    if(!town.OrderBatch(1)) throw new Exception("Kiln order");
                    FrameFiring(1);
                    Shot("CharcoalKiln");
                    return ProofAction.Hold;
                case 507:
                    Advance(22);
                    if(town.Charcoal!=2 || !town.OrderBatch(2)) throw new Exception("Blacksmith order");
                    FrameFiring(2);
                    if(!Save() || !saved.Town.Workers.Exists(w=>w.Metal==MetalLoad.Charge))
                        throw new Exception("Smelting checkpoint");
                    Shot("Blacksmith");
                    return ProofAction.Hold;
                case 508:
                    StartValley(saved);
                    Advance(22);
                    if(town.Charcoal!=1 || town.Iron!=1) throw new Exception("Iron delivery");
                    SelectSite(2,true);
                    toast="";
                    Shot("IronOrder");
                    return ProofAction.Hold;
                case 509:
                    if(!town.OrderBatch(2)) throw new Exception("Second smelt");
                    Advance(22);
                    if(town.Charcoal!=0 || town.Iron!=2 || town.Ore!=0) throw new Exception("Fuel economy");
                    Debug.Log("VALLEY paired metalworking and mid-smelt recovery passed");
                    BeginVillageProof();
                    town.Trees.Clear();
                    foreach(var lesson in new[]{Study.Sawing,Study.Nursery,Study.Joinery,Study.Hospitality,Study.Handcarts})
                        SeedStudy(lesson);
                    OpenKnowledge();
                    inspected=Study.Joinery;
                    Shot("VillageTrades");
                    return ProofAction.Hold;
            }
            return ProofAction.Advance;
        }
    }
}
#endif
