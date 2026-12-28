#if VALLEY_PROOF
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        float savedRegisterOffset;

        // Pick the rendered element on the panel, including the scrollbar.
        // Leave capture, bubbling and conversion to HUD coordinates to Toolkit.
        void RegisterPointer(EventType type,Vector2 point,float wheel=0)
        {
            var target=screen.panel.Pick(point) ?? throw new Exception("Register pick missed");
            var mouse=new Event {type=type,button=0,mousePosition=point,delta=new Vector2(0,wheel)};
            using EventBase ev=type switch {
                EventType.MouseDown=>PointerDownEvent.GetPooled(mouse),
                EventType.MouseDrag=>PointerMoveEvent.GetPooled(mouse),
                EventType.MouseUp=>PointerUpEvent.GetPooled(mouse),
                EventType.ScrollWheel=>WheelEvent.GetPooled(mouse),
                _=>throw new ArgumentException()
            };
            ev.target=target;
            proof=false;
            try { target.SendEvent(ev); }
            finally { proof=true; }
        }

        ProofAction CheckRegister(int step)
        {
            Vector2 point=listArea.center+hudOrigin/scale;
            switch(step)
            {
                case 1:
                    StartValley(null,Town.BuildingRush());
                    ExecuteMap(MapCommand.People,0);
                    break;
                case 5:
                    if(panel!=Panel.People || roster.Count<32 || listLimit<=0)
                        throw new Exception("Expected a busy register");
                    Shot("First");
                    break;
                case 6: RegisterPointer(EventType.ScrollWheel,point,3); break;
                case 9:
                    if(peopleOffset<=0 || profile>=0) throw new Exception("Wheel failed");
                    savedRegisterOffset=peopleOffset;
                    GuestAction("Free time");
                    break;
                case 11: GuestAction("Done"); break;
                case 15:
                    if(panel!=Panel.People || Mathf.Abs(savedRegisterOffset-peopleOffset)>1)
                        throw new Exception($"Free time lost position {savedRegisterOffset} -> {peopleOffset}");
                    RegisterPointer(EventType.ScrollWheel,point,1000);
                    break;
                case 19:
                    if(Mathf.Abs(peopleOffset-listLimit)>1 || profile>=0)
                        throw new Exception($"Cannot reach last row {peopleOffset}/{listLimit}");
                    Shot("Last");
                    break;
                case 20: case 21: case 30: case 31:
                    point.y+=(listArea.height-PersonStride)/2;
                    RegisterPointer(step%2==0 ? EventType.MouseDown : EventType.MouseUp,point);
                    break;
                case 23: case 33:
                    int last=town.Workers.Count-1;
                    if(profile!=last) throw new Exception($"Expected worker {last}, opened {profile}");
                    if(step==23) Shot("Profile");
                    else GuestAction("Find "+town.Workers[last].Name);
                    break;
                case 24: GuestAction("Back"); break;
                case 28:
                    if(profile>=0 || Mathf.Abs(peopleOffset-listLimit)>1) throw new Exception("Back lost last row");
                    Shot("Returned");
                    break;
                case 36:
                    if(panel!=Panel.Map || follow!=town.Workers.Count-1) throw new Exception("Find lost worker");
                    Shot("Follow");
                    Debug.Log($"REGISTER followed {follow} of {town.Workers.Count}, offset {savedRegisterOffset}");
                    break;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
