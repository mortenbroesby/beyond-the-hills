#if VALLEY_PROOF
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        ProofAction CheckFireAssembly(int step)
        {
            void Capture(int pieces,string name)
            {
                world.Focus(town.BuildingStop ? town.BuildX : town.FireX,town.BuildingStop ? town.BuildZ : town.FireZ);
                world.Size=narrow ? 2.45f : 1.54f;
                world.Refresh(.05f,reduced);
                world.CheckHearth(pieces);
                toast="";
                Shot(name);
            }
            switch(step)
            {
                case 1:
                    StartValley(null,Town.NewJourney(9));
                    GuestAction(FieldBook);
                    GuestAction("Build");
                    GuestAction("Campfire");
                    GuestAction("Light fire");
                    if(!town.BuildingStop || town.Timber!=1) throw new Exception("Start campfire");
                    Capture(1,"FirstStone");
                    break;
                case 2:
                    town.Tick(.5f);
                    Capture(6,"HalfRing");
                    break;
                case 3:
                    int x=town.BuildX,z=town.BuildZ;
                    town.CancelBuilding();
                    world.Refresh(0);
                    world.CheckHearth(0);
                    if(town.Timber!=1 || !town.LightFire(x,z)) throw new Exception("Restart campfire");
                    town.Tick(1.45f);
                    if(!Save()) throw new Exception("Save partial ring");
                    Capture(11,"Ring");
                    break;
                case 4:
                    StartValley(saved);
                    world.CheckHearth(11);
                    reduced=true;
                    town.Tick(.5f);
                    Capture(12,"Kindling");
                    break;
                case 5:
                    reduced=false;
                    town.Tick(.45f);
                    Capture(14,"Stacked");
                    break;
                case 6:
                    town.Tick(.15f);
                    if(!town.TemporaryFire || town.Timber!=0) throw new Exception("Finish campfire");
                    Capture(15,"Lit");
                    break;
                default: return ProofAction.Finish;
            }
            return ProofAction.Hold;
        }
    }

    public sealed partial class ValleyWorld
    {
        internal void CheckHearth(int pieces)
        {
            if(!hearth || hearth.gameObject.activeSelf!=(pieces>0))
                throw new Exception("Hearth visibility");
            if(pieces==0) return;
            if(kindling.localScale!=Vector3.one || blaze.gameObject.activeSelf!=(pieces==15) ||
               hearthMesh.GetIndexCount(0)!=hearthEnds[pieces-1])
                throw new Exception($"Hearth at {town.StopProgress} expected {pieces} pieces");
        }
    }
}
#endif
