#if VALLEY_PROOF
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        ProofAction CheckRedDoor(int step)
        {
            void Tap(float x,float y)
            {
                var v=redDoor;
                var point=Rect.NormalizedToPoint(DoorVisit.Painting(fullScreen),new Vector2((x-v.Left)/v.Span,y));
                VisitPointer(1,point,true,false);
                VisitPointer(1,point,false,true);
            }
            switch(step)
            {
                case 1:
                    var wide=DoorVisit.Painting(new Rect(0,0,3840,1080));
                    var rug=Rect.PointToNormalized(wide,new Vector2(1920,840));
                    if(wide!=new Rect(960,0,1920,1080) || DoorVisit.ObjectAt(rug)!=Shelf.Rug)
                        throw new Exception("Ultrawide rug inaccessible");
                    StartValley(null,Town.NewJourney(9));
                    WalkIntoCave();
                    var d=town.Cave.Floor.Deposits[0];
                    MinePosition(d.x+1,d.z);
                    GuestAction("Mine quartz");
                    Advance(4);
                    MinePosition(0,town.Cave.Floor.UpZ-1);
                    Shot("Cave");
                    break;
                case 2: GuestAction("Red door"); break;
                case 3: Shot("Visit"); break;
                case 4: Tap(.5f,.26f); Shot("Liv"); break;
                case 5: GuestAction("Shop"); Shot("Shop"); break;
                case 6: GuestAction("Hear riddle"); Shot("Riddle"); break;
                case 7: GuestAction("Look around"); break;
                case 8:
                    Tap(.5f,.68f);
                    if(redDoor.chat!=Chat.Inspect || redDoor.focus!=Shelf.Rug || town.Cave.Learned(0)) throw new Exception("Wrong answer awarded");
                    GuestAction("Back");
                    var start=new Vector2(W*.9f,H*.4f);
                    VisitPointer(1,start,true,false);
                    VisitPointer(1,start-Vector2.right*W*.8f,false,true);
                    if(redDoor.chat!=Chat.Searching) throw new Exception("Pan selected a shelf");
                    redDoor.Pan(1);
                    Shot("Kettle");
                    break;
                case 9: Tap(.94f,.35f); Shot("Answer"); break;
                case 10:
                    int seeds=town.MixedSeeds;
                    GuestAction("Take seeds");
                    if(!town.Cave.Learned(0) || town.MixedSeeds!=seeds+3 || town.Cave.Gems[0]!=1 ||
                        redDoor.saveFailed) throw new Exception("Gift or checkpoint");
                    Shot("Gift");
                    break;
                case 11: GuestAction("Shop"); break;
                case 12: GuestAction("Restock"); Shot("Trade"); break;
                case 13:
                    GuestAction("Cancel");
                    if(town.Cave.Gems[0]!=1) throw new Exception("Spent on cancel");
                    break;
                case 14: GuestAction("Restock"); break;
                case 15:
                    GuestAction("Trade");
                    if(town.Cave.Gems[0]!=0 || redDoor.saveFailed) throw new Exception("Barter");
                    break;
                case 16: GuestAction("Done"); break;
                case 17:
                    redDoor.Pan(-1);
                    Tap(.1f,.32f);
                    Shot("Exit");
                    break;
                case 18: GuestAction("Stay"); break;
                case 19: GuestAction("Outside"); break;
                case 20: GuestAction("Leave"); break;
                case 21:
                    if(redDoor!=null || panel!=Panel.Cave || !town.Cave.Active) throw new Exception("Lost expedition");
                    GuestAction("Red door");
                    GuestAction("Talk to Liv");
                    GuestAction("Shop");
                    Shot("Revisit");
                    break;
                case 22: GuestAction("Back"); GuestAction("Outside"); GuestAction("Leave"); break;
                case 23: GuestAction("Return home"); break;
                case 24:
                    if(!town.RootStart(Crop.Turnip) || town.Cave.Active) throw new Exception("Lost seeds");
                    Shot("Return");
                    break;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
