using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        Vector2 VisitStick=>new Vector2(74,H-76);
        void VisitInput()
        {
            LayoutHud();
            daylight=MenuSettled;
            var v=redDoor;
            if(Input.GetKeyDown(KeyCode.Escape))
            {
                if(v.chat==Chat.None) v.Examine(Shelf.Door);
                else v.chat=Chat.None;
            }
            if(v.chat==Chat.None)
            {
                if(Input.touchCount>0)
                {
                    for(int i=0;i<Input.touchCount;i++)
                    {
                        var t=Input.GetTouch(i);
                        VisitPointer(t.fingerId,HudPoint(t.position),t.phase==TouchPhase.Began,
                            t.phase==TouchPhase.Ended || t.phase==TouchPhase.Canceled);
                    }
                }
                else
                {
                    if(v.finger>=0) VisitPointer(v.finger,VisitStick,false,true);
                    VisitPointer(-1,HudPoint(Input.mousePosition),Input.GetMouseButtonDown(0),!Input.GetMouseButton(0));
                }
                if(Input.GetKeyDown(KeyCode.E)) v.Examine(DoorVisit.Station(v.feet.x));
            }
            int Key(KeyCode arrow,KeyCode letter)=>Input.GetKey(arrow)||Input.GetKey(letter)?1:0;
            var direction=new Vector2(Key(KeyCode.RightArrow,KeyCode.D)-Key(KeyCode.LeftArrow,KeyCode.A),
                Key(KeyCode.DownArrow,KeyCode.S)-Key(KeyCode.UpArrow,KeyCode.W));
            v.Step(v.chat!=Chat.None ? Vector2.zero : v.stick!=Vector2.zero ? v.stick : direction,
                Min(.06f,Time.unscaledDeltaTime),reduced);
        }

        void VisitPointer(int id,Vector2 p,bool down,bool up)
        {
            var v=redDoor;
            if(v.finger==id)
            {
                var delta=p-VisitStick;
                v.stick=up || delta.magnitude<5 ? Vector2.zero : Vector2.ClampMagnitude(delta/40,1);
                if(up) v.finger=-2;
                return;
            }
            if(!down || v.finger!=-2 || v.chat!=Chat.None || p.y<65 || (p.x>W-194 && p.y>H-94)) return;
            if(Vector2.Distance(p,VisitStick)<65) { v.finger=id; v.target=null; return; }
            var at=Rect.NormalizedToPoint(v.view,Rect.PointToNormalized(fullScreen,p));
            if(at.y<.53f) v.Examine(DoorVisit.Station(at.x));
            else v.target=new Vector2(Clamp(at.x,.064f,.936f),Clamp(at.y,.617f,.85f));
        }

        void RedDoorHud()
        {
            var v=redDoor;
            Outline(new Rect(14,14,140,46),Binding,JournalBrass,23,2);
            ActionIcon(22,18,38,MarkArt.Bread);
            Label(60,14,85,46,v.Bread==1 ? "1 loaf" : v.Bread+" loaves",18,true,Cream);
            if(v.chat==Chat.None)
            {
                if(Button(W-142,14,128,"Outside")) v.Examine(Shelf.Door);
                var c=VisitStick;
                Outline(new Rect(c.x-57,c.y-57,114,114),new Color32(33,24,21,154),JournalBrass,57,2);
                c+=v.stick*31;
                Outline(new Rect(c.x-26,c.y-26,52,52),Binding,JournalBrass,26,2);
                ActionIcon(c.x-20,c.y-20,40,MarkArt.Boot);
                var place=DoorVisit.Station(v.feet.x);
                string text=place switch { Shelf.Liv=>"Talk to Liv",Shelf.Stones=>"Gem shelf",
                    Shelf.Seeds=>"Seed cabinet",Shelf.Door=>"Open door",_=>"Warm up" };
                if(Button(W-180,H-76,164,text,true,true,19,54)) v.Examine(place);
                return;
            }

            float w=Min(W-24,468),x=(W-w)/2,y=H-206;
            Outline(new Rect(x,y,w,194),Binding,JournalBrass,20,2);
            float half=(w-36)/2;
            void Say(string title,string line,string detail)
            {
                Label(x+8,y+7,w-16,38,title,23,true,Gold,titleFont);
                Label(x+8,y+46,w-16,28,line,17,false,Cream);
                Label(x+8,y+74,w-16,28,detail,17,false,Cream);
            }
            bool Left(string s,bool enabled=true)=>Button(x+12,y+125,half,s,false,enabled,17,50);
            bool Right(string s,bool enabled=true)=>Button(x+24+half,y+125,half,s,true,enabled,17,50);
            void Done()
            {
                if(Button(x+w/2-82,y+125,164,"Back",true)) v.chat=Chat.None;
            }

            switch(v.chat)
            {
                case Chat.Farewell:
                    Say("The red door","Return to the main menu?","Your valley stays as you left it.");
                    if(Left("Stay")) v.chat=Chat.None;
                    if(Right("Leave")) CloseRedDoor();
                    break;
                case Chat.Welcome:
                    if(v.Bread==0)
                    {
                        Say("Liv","“Two loaves! One for me, one for","whoever keeps stealing my butter.”");
                        Done();
                        break;
                    }
                    Say("Liv","“Oh, fresh bread! All I grow down","here are things that glow.”");
                    if(Left("Goodbye")) v.chat=Chat.None;
                    if(Right("Shop")) v.chat=Chat.Offers;
                    break;
                case Chat.Offers:
                    Say("Liv’s curiosities","One loaf apiece. Choose one to inspect.","");
                    if(Button(x+w/2-59,y+75,118,"Back",false,true,16,42)) v.chat=Chat.Welcome;
                    if(Left(v.stone?"Taken":"Moonstone",!v.stone)) v.chat=Chat.Stone;
                    if(Right(v.seed?"Taken":"Midnight seed",!v.seed)) v.chat=Chat.Seed;
                    break;
                case Chat.Stone:
                case Chat.Seed:
                    bool stone=v.chat==Chat.Stone;
                    Say(stone?"Moonstone":"Midnight seed",stone?"Wake the gems on the left shelf.":"Light the seeds in the right cabinet.",
                        "Trade one loaf for this keepsake?");
                    if(Left("Cancel")) v.chat=Chat.Offers;
                    if(Right("Give 1 loaf",v.Bread>0 && !(stone?v.stone:v.seed)))
                    {
                        if(stone) v.stone=true;
                        else v.seed=true;
                        v.chat=Chat.None;
                    }
                    break;
                default:
                    bool gems=v.focus==Shelf.Stones;
                    if(v.focus==Shelf.Stove) Say("By the stove","The kettle whistles three notes.","Something under the floor answers.");
                    else if(gems?v.stone:v.seed)
                    {
                        v.magic=gems ? 1:2;
                        Say(gems?"Moonlight":"Midnight bloom",gems?"The stones fill with northern light.":"A green light stirs in the drawers.",
                            "Liv smiles. “Now you know my secret.”");
                    }
                    else if(gems) Say("The gem shelf","One hollow in the velvet is empty.","It’s just the size of Liv’s moonstone.");
                    else Say("The seed cabinet","Each drawer bears a season’s name.","The last one reads ‘Midnight’.");
                    Done();
                    break;
            }
        }
    }
}
