using UnityEngine;
using UnityEngine.UIElements;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        Texture2D meadowView,highlandsView;
        Valley chosenValley;
        const string HighlandsName="Grassy Highlands";
        string LandscapeName => town.Hillside ? HighlandsName : ValleyName(town.Map);
        static string ValleyName(Valley map) => ValleyDefinition.For(map).Name;

        sealed class LandscapeArt : VisualElement
        {
            public readonly Image View=new Image { scaleMode=ScaleMode.ScaleAndCrop, pickingMode=PickingMode.Ignore };

            public LandscapeArt()
            {
                style.borderTopLeftRadius=style.borderTopRightRadius=10;
                style.overflow=Overflow.Hidden;
                View.style.flexGrow=1;
                Add(View);
            }
        }

        void ChooseLandscape()
        {
            meadowView??=Resources.Load<Texture2D>("MeadowView");
            highlandsView??=Resources.Load<Texture2D>("HighlandsView");
            bool stack=W<700;
            float width=stack ? 358 : 668;
            float height=stack ? Mathf.Min(H-28,598) : 392;
            float x=(W-width)/2, y=(H-height)/2;
            float cardWidth=stack ? width-32 : (width-46)/2;
            float cardHeight=stack ? (height-148)/2 : height-136;
            Box(new Rect(x,y+4,width,height),Ink,19);
            Outline(new Rect(x,y,width,height),new Color32(22,42,60,243),Brass,19);
            Rule(x+18,y+34,(width-262)/2);
            Rule(x+width/2+113,y+34,(width-262)/2);
            Label(x,y+10,width,46,"Choose a map",29,true,Cream);

            bool Card(float left,float top,bool hills)
            {
                var hit=new Rect(left,top,cardWidth,cardHeight);
                bool hot=hit.Contains(pointer);
                string name=hills ? HighlandsName : ValleyName(Valley.Meadow);
                if(hot && Input.GetMouseButton(0) && !reduced) top+=2;
                Outline(new Rect(left,top,cardWidth,cardHeight),hot ? Moss : Pine,hot ? Gold : Brass,12);
                var art=Visual<LandscapeArt>(new Rect(left+2,top+2,cardWidth-4,cardHeight-72));
                art.View.image=hills ? highlandsView : meadowView;
                float bottom=top+cardHeight;
                var prior=alignment;
                alignment=TextAnchor.MiddleLeft;
                Label(left+14,bottom-66,cardWidth-52,30,name,22,true,Cream);
                Label(left+14,bottom-37,cardWidth-40,29,hills ? "Shape slopes and build into hills." :
                    "Build on level ground by the river.",15,false,new Color32(219,230,235,255));
                alignment=prior;
                Label(left+cardWidth-37,bottom-60,28,44,"›",32,true,Gold);
                return ActionAt(hit,name);
            }

            bool flat=Card(x+16,y+60,false);
            if(flat || Card(stack ? x+16 : x+30+cardWidth,stack ? y+72+cardHeight : y+60,true))
            {
                highlands=!flat;
                Open(Panel.Journey);
                return;
            }
            if(LandingButton(new Rect(x+width/2-108,y+height-62,216,48),"Back",false)) Back();
        }
    }
}
