using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        DoorVisit redDoor;
        Texture2D shopPainting,rootDrawers;

        void OpenRedDoor()
        {
            if(playing && (paused || !town.Cave.CanVisitShop)) return;
            steering=false;
            stickInput=Vector2.zero;
            shopPainting??=Illustration("RedDoor",t=>shopPainting=t);
            rootDrawers??=Illustration("RootDrawers",t=>rootDrawers=t);
            var visitor=playing ? town : Town.NewJourney(9);
            if(!playing)
            {
                // A direct preview has no checkpoint and never replaces the live town.
                daylight=MenuSettled;
                visitor.Cave.Active=true;
                visitor.Cave.X=CaveTrail.DoorX-1;
                visitor.Cave.Z=CaveTrail.DoorZ-1;
                visitor.Coins=12;
                for(int i=0;i<4;i++) visitor.Cave.MinedMasks[i]=1;
            }
            redDoor=new DoorVisit(visitor);
        }

        enum CounterPage { Browse, Inspect, Receipt, Leave }
        sealed class DoorVisit
        {
            internal static readonly string[] Names={"Ember turnips","Songbird flax","Brass carrots",
                "Starlit herbs","Dusk potatoes","Frost barley"};
            internal readonly Town visitor;
            internal CounterPage page;
            internal int first,selected;
            internal bool saveFailed;

            internal DoorVisit(Town visitor)
            {
                this.visitor=visitor;
                for(int i=0;i<GemMine.Levels;i++)
                    if(visitor.Cave.Found(i) && !visitor.Cave.Learned(i)) { first=i/3*3; break; }
            }

            internal static Rect Painting(Rect screen)
            {
                float width=Min(screen.width,screen.height*16/9);
                return new Rect(screen.center.x-width/2,screen.y,width,screen.height);
            }

            internal void Inspect(int gem)
            {
                selected=gem;
                page=CounterPage.Inspect;
            }
        }

        void VisitInput()
        {
            if(!playing) daylight=MenuSettled;
            if(Input.GetKeyDown(KeyCode.Escape))
                redDoor.page=redDoor.page==CounterPage.Browse ? CounterPage.Leave : CounterPage.Browse;
        }
    }
}
