using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        void RedDoorHud()
        {
            var v=redDoor;
            var mine=v.Mine;
            int gem=v.gem;
            var tale=DoorVisit.Tales[gem];
            string jewel=GemMine.GemNames[gem];
            var crop=Town.RootCrop(gem);
            string stock=crop.Grain() ? "grain" : "mixed";
            var picture=DoorVisit.Painting(fullScreen);
            if(picture.width<fullScreen.width) Box(fullScreen,Binding,0);
            if(shopPainting)
                Sprite(picture,shopPainting,new Rect(v.Left*shopPainting.width,0,
                    v.Span*shopPainting.width,shopPainting.height));
            Outline(new Rect(12,12,128,46),Binding,JournalBrass,23,2);
            GemIcon(gem,37,35,34,true);
            Label(57,12,76,46,playing ? "× "+mine.Gems[gem] : "Preview",16,true,Gold);
            if(v.Exploring)
            {
                if(Button(W-132,12,120,"Outside")) { v.Examine(Shelf.Door); return; }
                bool narrow=v.Span<1;
                float width=Min(narrow ? W-136 : W-24,358);
                if(narrow)
                {
                    if(Button(8,H-70,52,"‹",false,v.Left>0,26,52)) v.Pan(-v.Span*.76f);
                    if(Button(W-60,H-70,52,"›",false,v.Left+v.Span<.999f,26,52)) v.Pan(v.Span*.76f);
                }
                bool solving=v.chat==Chat.Searching;
                if(Button((W-width)/2,H-70,width,solving ? "Hear clue again" : "Talk to Liv",true,true,19,52))
                {
                    v.centre=.5f;
                    v.chat=solving ? Chat.Riddle : Chat.Welcome;
                }
                return;
            }

            float w=Min(W-24,458),x=(W-w)/2,y=H-228;
            Outline(new Rect(x,y,w,216),Binding,JournalBrass,20,2);
            float half=(w-36)/2;
            void Say(string title,string line,string detail)
            {
                Label(x+8,y+7,w-16,38,title,23,true,Gold,titleFont);
                Label(x+8,y+49,w-16,30,line,17,false,Cream);
                Label(x+8,y+79,w-16,30,detail,17,false,Cream);
            }
            bool Left(string s)=>Button(x+12,y+151,half,s,false,true,17,50);
            bool Right(string s,bool enabled=true)=>Button(x+24+half,y+151,half,s,true,enabled,17,50);
            void Receive(bool restock)
            {
                if(!v.visitor.TakeRootSeeds(gem,restock)) return;
                v.saveFailed=playing && !Save();
                v.chat=Chat.Learned;
            }
            switch(v.chat)
            {
                case Chat.Farewell:
                    Say("The red door",playing ? "Return to the mine?" : "Return to the main menu?",
                        !playing ? "Preview gifts stay here." : v.saveFailed ? "Save failed. Try saving again." : "Your seeds travel home with you.");
                    if(Left("Stay")) v.chat=Chat.None;
                    if(Right("Leave")) redDoor=null;
                    break;
                case Chat.Welcome:
                    Say("Liv  ·  Keeper of roots",mine.RootSecrets==0 ? "“You found a stone. Now find what" : "“Back again? I kept the kettle on.",
                        mine.RootSecrets==0 ? "it remembers, and I’ll share my seeds.”" : "Let’s see what you’ve dug up.”");
                    if(Left("Look around")) v.chat=Chat.None;
                    if(Right("Shop")) v.chat=Chat.Offers;
                    break;
                case Chat.Offers:
                    Label(x+6,y+5,w-12,36,tale.name,22,true,Gold,titleFont);
                    for(int i=0;i<GemMine.Levels;i++)
                    {
                        float pitch=(w-20)/GemMine.Levels;
                        float dx=x+10+pitch*i;
                        bool found=mine.Found(i);
                        if(i==gem) Outline(new Rect(dx+2,y+42,pitch-4,50),Pine,Gold,12,2);
                        GemIcon(i,dx+pitch/2,y+67,38,found);
                        if(found && ActionAt(new Rect(dx,y+42,pitch,50),GemMine.GemNames[i])) { v.gem=i; return; }
                    }
                    bool known=mine.Learned(gem);
                    Label(x+8,y+96,w-16,44,known ? jewel+" × "+mine.Gems[gem]+"  ·  "+crop+" starts 25% grown" :
                        jewel+"  ·  Solve a riddle for 3 "+stock+" seeds",16,true,Cream);
                    if(Left("Back")) v.chat=Chat.None;
                    if(Right(known ? "Restock" : "Hear riddle",!known || mine.Gems[gem]>0)) v.chat=known ? Chat.Trade : Chat.Riddle;
                    break;
                case Chat.Riddle:
                    Say(jewel+" riddle",tale.clue,tale.hint);
                    Label(x+8,y+111,w-16,26,"Tap the answer in the painting.",16,true,Gold);
                    if(Left("Back")) v.chat=Chat.Offers;
                    if(Right("Look around")) v.chat=Chat.Searching;
                    break;
                case Chat.Answer:
                    Say(tale.name,"“You have a good ear for roots.”","Take 3 "+stock+" seeds. Keep your gem.");
                    Label(x+8,y+110,w-16,30,"Your "+crop+" will start 25% grown.",16,true,Gold);
                    if(Left("Later")) v.chat=Chat.None;
                    if(Right("Take seeds",v.visitor.Seeds(crop)<=int.MaxValue-3)) Receive(false);
                    break;
                case Chat.Trade:
                    Say(tale.name,"Trade 1 "+jewel+" for 3 "+stock+" seeds?","You have "+mine.Gems[gem]+" "+jewel+".");
                    if(Left("Cancel")) v.chat=Chat.Offers;
                    if(Right("Trade",mine.Gems[gem]>0 && v.visitor.Seeds(crop)<=int.MaxValue-3)) Receive(true);
                    break;
                case Chat.Learned:
                    Say(tale.name,"+3 "+stock+" seeds  ·  "+v.visitor.Seeds(crop)+" in stock",
                        "Plant "+crop+" for a 25% head start.");
                    Label(x+8,y+110,w-16,30,v.saveFailed ? "Could not save. Check local storage." : "Another gem holds another secret.",16,true,Gold);
                    if(Left("Shop")) v.chat=Chat.Offers;
                    if(Right("Done")) v.chat=Chat.None;
                    break;
                case Chat.Inspect:
                    var detail=v.focus switch {
                        Shelf.Stove=>("The copper kettle","A thin whistle slips out of the spout."),
                        Shelf.Lamp=>("The hanging lamp","Stars shine through the copper."),
                        Shelf.Rug=>("The woven birds","Two woollen wings brush your boots."),
                        Shelf.Seeds=>("The seed cabinet","Something stirs beneath the seeds."),
                        Shelf.Scales=>("The scales","One pan holds a single whisker."),
                        _=>("The gem shelf","The quartz feels cold as snow.")
                    };
                    Say(detail.Item1,detail.Item2,v.seeking ? "“Try again,” Liv whispers." : "Liv watches over her spectacles.");
                    if(Left("Ask Liv")) v.chat=v.seeking ? Chat.Riddle : Chat.Welcome;
                    if(Right("Back")) v.chat=v.seeking ? Chat.Searching : Chat.None;
                    break;
            }
        }
    }
}
