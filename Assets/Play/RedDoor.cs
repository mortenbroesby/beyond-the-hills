using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        DoorVisit redDoor;
        Texture2D shopPainting;

        void OpenRedDoor()
        {
            if(!playing) daylight=MenuSettled;
            shopPainting??=Illustration("RedDoor",t=>shopPainting=t);
            var visitor=playing ? town : Town.NewJourney(9);
            if(!playing)
            {
                // A direct preview has no checkpoint and never replaces the live town.
                visitor.Cave.Active=true;
                for(int i=0;i<GemMine.Levels;i++)
                    visitor.Cave.Gems[i]=visitor.Cave.MinedMasks[i]=1;
            }
            redDoor=new DoorVisit(visitor);
        }

        enum Shelf { Door, Stones, Liv, Seeds, Stove, Lamp, Scales, Rug }
        enum Chat { None, Welcome, Offers, Riddle, Searching, Answer, Trade, Learned, Inspect, Farewell }
        sealed class DoorVisit
        {
            internal readonly Town visitor;
            internal GemMine Mine=>visitor.Cave;
            internal Chat chat;
            internal Shelf focus;
            internal int gem, finger=-2;
            internal float centre=.5f, origin;
            internal Vector2 press;
            internal bool dragged, saveFailed, seeking;

            internal DoorVisit(Town visitor)
            {
                this.visitor=visitor;
                for(int i=0;i<GemMine.Levels;i++)
                    if(Mine.Found(i) && !Mine.Learned(i)) { gem=i; return; }
                for(int i=0;i<GemMine.Levels;i++)
                    if(Mine.Found(i)) { gem=i; return; }
            }

            internal static readonly (Shelf answer,string clue,string hint,string name)[] Tales={
                (Shelf.Stove,"I sing when I’m full of water.","Find my copper hat above the fire.","Ember turnips"),
                (Shelf.Rug,"Two birds that never leave the floor.","They nest in a circle of red wool.","Songbird flax"),
                (Shelf.Scales,"A pair of bowls that never feed me.","A feather tips the balance.","Brass carrots"),
                (Shelf.Lamp,"I wear a skirt of copper and stars.","I hang above Liv’s ears.","Starlit herbs"),
                (Shelf.Seeds,"Nine little beds without a quilt.","Look beneath the painted flowers.","Dusk potatoes"),
                (Shelf.Stones,"I keep a piece of winter all summer.","Find the ice that never melts.","Frost barley")
            };

            internal static Shelf ObjectAt(Vector2 p)
            {
                if(p.y>.545f) return Shelf.Rug;
                if(p.x<.17f) return Shelf.Door;
                if(p.x<.35f) return Shelf.Stones;
                if(p.x>.87f) return Shelf.Stove;
                if(p.x>.65f) return Shelf.Seeds;
                if(p.y<.14f) return Shelf.Lamp;
                if(p.x>.565f && p.y>.23f) return Shelf.Scales;
                return Shelf.Liv;
            }

            internal void Examine(Shelf place)
            {
                seeking=chat==Chat.Searching;
                focus=place;
                chat=place switch {
                    Shelf.Door=>Chat.Farewell, Shelf.Liv=>Chat.Welcome,
                    _ when chat==Chat.Searching && Tales[gem].answer==place=>Chat.Answer,
                    _=>Chat.Inspect
                };
            }
            internal bool Exploring=>chat is Chat.None or Chat.Searching;
            internal float Span=>Min(1,Screen.width*9f/(Screen.height*16));
            // The amethyst answer is on the floor. Keep the entire height
            // and centre the artwork when a wider screen would crop the rug.
            internal static Rect Painting(Rect screen)
            {
                float width=Min(screen.width,screen.height*16/9);
                return new Rect(screen.center.x-width/2,screen.y,width,screen.height);
            }
            internal float Left=>Clamp(centre-Span/2,0,1-Span);
            internal void Pan(float delta)=>centre=Clamp(Left+Span/2+delta,Span/2,1-Span/2);
        }

        void VisitInput()
        {
            LayoutHud();
            var v=redDoor;
            if(!playing) daylight=MenuSettled;
            if(Input.GetKeyDown(KeyCode.Escape))
            {
                if(v.chat==Chat.None) v.Examine(Shelf.Door);
                else v.chat=Chat.None;
                return;
            }
            if(!v.Exploring) { v.finger=-2; return; }
            if(Input.GetKeyDown(KeyCode.LeftArrow)) v.Pan(-.2f);
            if(Input.GetKeyDown(KeyCode.RightArrow)) v.Pan(.2f);
            if(Input.touchCount==0)
            {
                if(v.finger>=0) v.finger=-2;
                VisitPointer(-1,HudPoint(Input.mousePosition),Input.GetMouseButtonDown(0),Input.GetMouseButtonUp(0));
            }
            for(int i=0;i<Input.touchCount;i++)
            {
                var t=Input.GetTouch(i);
                if(t.phase==TouchPhase.Canceled)
                {
                    if(t.fingerId==v.finger) v.finger=-2;
                    continue;
                }
                VisitPointer(t.fingerId,HudPoint(t.position),t.phase==TouchPhase.Began,t.phase==TouchPhase.Ended);
            }
        }

        void VisitPointer(int id,Vector2 p,bool down,bool up)
        {
            var v=redDoor;
            if(down && v.finger==-2 && v.Exploring)
            {
                if(p.y>H-86 || p.y<65 && (p.x<142 || p.x>W-142)) return;
                v.press=p;
                v.origin=v.Left;
                v.finger=id;
                v.dragged=false;
            }
            if(v.finger!=id) return;
            if(Vector2.Distance(v.press,p)>8) v.dragged=true;
            if(v.dragged) v.Pan(v.origin-v.Left+(v.press.x-p.x)*v.Span/fullScreen.width);
            if(!up) return;
            v.finger=-2;
            if(v.dragged) return;
            var picture=DoorVisit.Painting(fullScreen);
            if(!picture.Contains(p)) return;
            var at=Rect.PointToNormalized(picture,p);
            v.Examine(DoorVisit.ObjectAt(new Vector2(v.Left+at.x*v.Span,at.y)));
        }
    }
}
