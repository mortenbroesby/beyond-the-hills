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

        void RegisterTouch(TouchPhase phase,Vector2 point)
        {
            var touch=new Touch {phase=phase,fingerId=0,position=point,tapCount=1,pressure=1};
            using EventBase ev=phase switch {
                TouchPhase.Began=>PointerDownEvent.GetPooled(touch,EventModifiers.None),
                TouchPhase.Moved=>PointerMoveEvent.GetPooled(touch,EventModifiers.None),
                TouchPhase.Canceled=>PointerCancelEvent.GetPooled(touch,EventModifiers.None),
                _=>PointerUpEvent.GetPooled(touch,EventModifiers.None)
            };
            var target=screen.panel.Pick(point) ?? throw new Exception("Touch missed");
            ev.target=target;
            proof=false;
            try { target.SendEvent(ev); }
            finally { proof=true; }
        }

        ProofAction CheckRegister(int step)
        {
            Vector2 point=listArea.center+hudOrigin/scale;
            if(scenario=="register-drag" && step>=6)
            {
                if(step==6) RegisterPointer(EventType.MouseDown,point+Vector2.up*60);
                if(step==7) RegisterPointer(EventType.MouseDrag,point-Vector2.up*60);
                if(step==8) RegisterPointer(EventType.MouseUp,point-Vector2.up*60);
                if(step==10)
                {
                    if(profile>=0 || panel!=Panel.People) throw new Exception("Mouse drag activated a row");
                    Debug.Log($"REGISTER mouse drag {peopleOffset} selected {profile}");
                    Shot("Dragged");
                }
                return ProofAction.Hold;
            }
            if(scenario=="register-keys" && step>=6) return CheckRegisterKeys(step,point);
            if(scenario=="register-touch" && step>=6) return CheckRegisterTouch(step,point);
            switch(step)
            {
                case 1:
                    nativeRegister=scenario=="register-keys" || Environment.GetEnvironmentVariable("VALLEY_LISTVIEW")=="1";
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
                    Debug.Log($"REGISTER followed {follow} of {town.Workers.Count}, offset {savedRegisterOffset} made {rowsMade} bound {rowsBound}");
                    break;
                case 37:
                    SubmitButton(siteLayer.Q<SiteAction>("Guide"));
                    ConsumeMapCommand();
                    break;
                case 40:
                    if(!Personal || !town.GuidingHero) throw new Exception("Return to Runa");
                    CheckDock();
                    if(StickCentre!=new Vector2(70,H-70)) throw new Exception("Detached joystick on return");
                    Shot("Guide");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckRegisterKeys(int step,Vector2 point)
        {
            point.y=listArea.y+hudOrigin.y/scale+PersonStride/2;
            switch(step)
            {
                case 6: RegisterPointer(EventType.MouseDown,point); break;
                case 7: RegisterPointer(EventType.ScrollWheel,point,1000); break;
                case 10: RegisterPointer(EventType.MouseUp,point); break;
                case 12:
                    if(profile>=0 || peopleOffset<=0) throw new Exception("Recycled row activated");
                    RegisterPointer(EventType.ScrollWheel,point,-1000);
                    break;
                case 15: RegisterPointer(EventType.MouseDown,point); break;
                case 16: RegisterPointer(EventType.MouseUp,point); break;
                case 18:
                    if(profile!=0) throw new Exception("First profile");
                    GuestAction("Back");
                    break;
                case 22: Shot("Focused"); break;
                case 23:
                    // A composite ListView can be the public focus owner. Verify the
                    // inner row actually received focus before dispatching submit.
                    var focus=focusedRow;
                    if(focus==null || focus.userData!=town.Workers[0])
                        throw new Exception($"Lost row focus {focus?.name} {focus?.GetType()}");
                    using(var submit=NavigationSubmitEvent.GetPooled())
                    {
                        submit.target=focus;
                        focus.SendEvent(submit);
                    }
                    break;
                case 25:
                    if(profile!=0) throw new Exception("Keyboard activation");
                    GuestAction("Back");
                    break;
                case 28: GuestAction("Everyone"); break;
                case 29: GuestAction("Active"); break;
                case 32:
                    if(focusedRow!=null) throw new Exception("Stale focus after filter change");
                    Shot("Free");
                    if(rosterFilter!=2 || roster.Exists(i=>!FreeWorker(town.Workers[i])))
                        throw new Exception("Wrong filter");
                    break;
                case 33:
                    // Only the proof fixture changes. All workers leave the free list.
                    foreach(var worker in town.Workers) if(FreeWorker(worker)) worker.Task=Work.Back;
                    break;
                case 35:
                    if(roster.Count!=0 || registerList.panel!=null) throw new Exception("Empty filter retained a row");
                    Shot("Empty");
                    break;
                case 36: GuestAction("Free"); break;
                case 39:
                    if(peopleOffset!=0 || roster.Count!=town.Workers.Count) throw new Exception("Filter reset");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckRegisterTouch(int step,Vector2 point)
        {
            point.y=listArea.y+hudOrigin.y/scale+PersonStride/2;
            var rail=new Vector2(listArea.xMax-10+hudOrigin.x/scale,listArea.y+hudOrigin.y/scale+12);
            switch(step)
            {
                case 6: RegisterTouch(TouchPhase.Began,point); break;
                case 7: RegisterTouch(TouchPhase.Canceled,point); break;
                case 8:
                    if(profile>=0) throw new Exception("Cancel selected a person");
                    RegisterTouch(TouchPhase.Began,point);
                    break;
                case 9: RegisterTouch(TouchPhase.Ended,point); break;
                case 11:
                    if(profile!=0) throw new Exception("Touch did not select the first person");
                    GuestAction("Back");
                    break;
                case 15: RegisterPointer(EventType.MouseDown,rail); break;
                case 16: case 17:
                    rail.y+=listArea.height-20;
                    RegisterPointer(step==16 ? EventType.MouseDrag : EventType.MouseUp,rail);
                    break;
                case 20:
                    Shot("Rail");
                    if(profile>=0 || Mathf.Abs(peopleOffset-listLimit)>1) throw new Exception("Rail missed last person");
                    Debug.Log($"REGISTER rail {peopleOffset}/{listLimit}");
                    break;
                case 21: RegisterPointer(EventType.ScrollWheel,point,-1000); break;
                case 25: RegisterTouch(TouchPhase.Began,point+Vector2.up*140); break;
                case 26: RegisterTouch(TouchPhase.Moved,point+Vector2.up*80); break;
                case 27: RegisterTouch(TouchPhase.Moved,point); break;
                case 28: RegisterTouch(TouchPhase.Ended,point); break;
                case 32:
                    Shot("Drag");
                    Debug.Log($"REGISTER drag {peopleOffset} selected {profile}");
                    if(peopleOffset<=0 || profile>=0) throw new Exception("Touch drag failed");
                    break;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
