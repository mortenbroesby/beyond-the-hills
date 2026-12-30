#if VALLEY_PROOF
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        internal void CheckModels(string phase,bool expectHall)
        {
            int count=0,vertices=0;
            foreach(var mesh in new[]{hall,cart,wheels,charge,coal,bars,flatPack,freightCrate,axes[1],axes[2],rods[1],rods[2]})
                if(mesh) { count++; vertices+=mesh.vertexCount; }
            Debug.Log($"DEMAND {phase} selected={count} vertices={vertices} structures={structures.Count}");
            if((bool)hall!=expectHall || (!expectHall && count!=0))
                throw new Exception("Unexpected models at "+phase);
        }

        internal void CheckHallPreview()
        {
            var watch=System.Diagnostics.Stopwatch.StartNew();
            var mesh=StructureMesh(Kind.Hall,4);
            double ms=watch.Elapsed.TotalMilliseconds;
            var portrait=BuildPortrait(Kind.Hall);
            if(!mesh || !portrait || mesh!=hall || mesh!=StructureMesh(Kind.Hall,4) ||
                portrait!=BuildPortrait(Kind.Hall) || !owned.Contains(mesh))
                throw new Exception("First hall and repeated preview must share geometry");
            Debug.Log($"DEMAND hall generation {ms:F2}ms");
        }
    }

    public sealed partial class ValleyGame
    {
        ProofAction CheckAssetDemand(int step)
        {
            if(step<=2) return CheckMeadow(step,leaveMail:true);
            switch(step)
            {
                case 3:
                    world.CheckModels("solo",false);
                    world.CheckHallPreview();
                    world.CheckModels("preview",true);
                    break;
                case 4:
                    StartValley(saved);
                    world.CheckModels("restored solo",false);
                    break;
                case 5:
                    StartValley(null,Town.BuildingRush());
                    world.CheckModels("developed",true);
                    if(!Save()) throw new Exception("Missing developed checkpoint");
                    break;
                case 6:
                    StartValley(saved);
                    world.CheckModels("restored village",true);
                    world.CheckHallPreview();
                    Shot("Restored");
                    break;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
