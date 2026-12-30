#if VALLEY_PROOF
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        ProofAction CheckRedDoor(int step)
        {
            if(step==1) OpenRedDoor();
            var v=redDoor;
            if(v!=null && v.chat!=Chat.None) v.Step(Vector2.zero,.2f,false);
            switch(step)
            {
                case 3: Shot("Visit"); break;
                case 4:
                    VisitPointer(1,VisitStick,true,false);
                    VisitPointer(1,VisitStick+Vector2.right*38,false,false);
                    v.Step(v.stick,.06f,false);
                    if(v.feet.x<=.411f) throw new Exception("Stick did not walk");
                    Shot("Walk");
                    break;
                case 5:
                    VisitPointer(1,VisitStick,false,true);
                    if(v.stick!=Vector2.zero) throw new Exception("Stick held");
                    VisitPointer(1,Rect.NormalizedToPoint(fullScreen,Rect.PointToNormalized(v.view,new Vector2(.5f,.3f))),true,false);
                    Shot("Liv");
                    break;
                case 6: GuestAction("Shop"); Shot("Shop"); break;
                case 7: GuestAction("Moonstone"); Shot("Trade"); break;
                case 8: GuestAction("Cancel"); break;
                case 9:
                    if(v.Bread!=2) throw new Exception("Spent on cancel");
                    GuestAction("Moonstone");
                    break;
                case 10: GuestAction("Give 1 loaf"); break;
                case 11:
                    if(v.Bread!=1 || !v.stone) throw new Exception("Moonstone exchange");
                    v.target=new Vector2(.254f,.71f);
                    for(int i=0;i<30;i++) v.Step(Vector2.zero,.05f,false);
                    GuestAction("Gem shelf");
                    break;
                case 12:
                    v.Step(Vector2.zero,.05f,false);
                    if(v.magic!=1) throw new Exception("Gem shelf unlit");
                    Shot("Moonlight");
                    break;
                case 13: GuestAction("Back"); break;
                case 14:
                    for(int i=0;i<18;i++) v.Step(Vector2.right,.05f,false);
                    GuestAction("Talk to Liv");
                    break;
                case 15: GuestAction("Shop"); break;
                case 16: GuestAction("Midnight seed"); break;
                case 17: GuestAction("Give 1 loaf"); break;
                case 18:
                    for(int i=0;i<20;i++) v.Step(Vector2.right,.05f,false);
                    GuestAction("Seed cabinet");
                    break;
                case 19:
                    if(v.Bread!=0 || v.magic!=2) throw new Exception("Midnight seed exchange");
                    v.Step(Vector2.zero,.05f,false);
                    Shot("Bloom");
                    break;
                case 20: GuestAction("Back"); break;
                case 21: GuestAction("Outside"); Shot("Exit"); break;
                case 22: GuestAction("Stay"); break;
                case 23: GuestAction("Outside"); break;
                case 24: GuestAction("Leave"); break;
                case 25:
                    if(v!=null || playing || panel!=Panel.Title) throw new Exception("Lost title");
                    Shot("Return");
                    break;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
