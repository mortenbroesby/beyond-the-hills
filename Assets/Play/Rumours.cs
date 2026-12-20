using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        int rumour;
        Clue CurrentClue => town.Lead(rumour);
        static string Mystery(Secret kind) => kind switch {
            Secret.Rune=>"The pine stone", Secret.Chest=>"The red coffer", _=>"The lost cabin" };
        static string ParcelName(Clue clue) => clue.Amount+" "+clue.Loot.ToString().ToLowerInvariant();

        void ReadRumour(int index=-1)
        {
            if(index<0)
            {
                index=0;
                while(index<2 && town.ClaimedSecret(town.Lead(index).Kind)) index++;
            }
            rumour=index;
            Open(Panel.Rumour);
        }

        bool PickSecret(Vector2 pixel)
        {
            for(int i=0;i<3;i++)
            {
                var clue=town.Lead(i);
                if(!town.Known(clue.X,clue.Z)) continue;
                float size=clue.Kind==Secret.Cabin ? 1.05f : .65f;
                if(Vector2.Distance(pixel,world.SecretPixel(clue))>Max(20*scale,size*Screen.height/(2*world.Size))) continue;
                ReadRumour(i);
                return true;
            }
            return false;
        }

        void FollowLead()
        {
            var clue=CurrentClue;
            Map();
            Deselect();
            Choose(PlotKind.Walk);
            zoom=PersonalZoom;
            string issue=town.MoveTo(clue.X,clue.Z+1);
            Notice(issue=="" ? "Following the trail…" : issue);
        }

        void FinishFind(Secret kind,RuneGift gift=RuneGift.None)
        {
            var clue=town.SecretAt(kind);
            if(!(kind==Secret.Rune ? town.ChooseRune(gift) : town.SearchSecret(kind,visit))) return;
            string receipt=gift==RuneGift.Sight ? "The mist lifts beyond the carving" :
                "In your pack · "+ParcelName(clue);
            if(kind==Secret.Cabin) roomHint=receipt;
            else { Map(); Notice(receipt); }
            world.Refresh(0,true);
            if(!Save()) Notice("Could not save this discovery");
        }

        void RumourCard()
        {
            var clue=CurrentClue;
            var kind=clue.Kind;
            bool known=town.Known(clue.X,clue.Z), near=town.AtSecret(kind), done=town.ClaimedSecret(kind);
            float x=(W-332)/2,y=(H-370)/2;
            StonePanel(new Rect(x,y,332,370));
            Label(x+10,y+8,312,35,$"Valley rumours   ·   {rumour+1} / 3",17,true,Gold);
            if(Button(x+10,y+47,46,"‹",size:24)) { rumour=(rumour+2)%3; return; }
            if(Button(x+276,y+47,46,"›",size:24)) { rumour=(rumour+1)%3; return; }
            Label(x+57,y+45,218,46,known ? Mystery(kind) : kind switch {
                Secret.Rune=>"A golden mark", Secret.Cabin=>"A cold chimney", _=>"A flash of red" },20,true);
            string story=kind switch {
                Secret.Rune=>"A pine carved in stone points into the mist. A loose stone covers the roots.",
                Secret.Cabin=>"No smoke for three winters. Someone nailed the shutters closed, but left the door unlatched.",
                _=>"A forester tied red wool to a branch. Below it lies a brass-bound chest." };
            if(done) story=kind==Secret.Rune ? town.Rune==RuneGift.Sight ?
                "The carving has faded. The village remembers the land you saw." :
                "The loose stone is gone. The carving has fallen silent." :
                "Already searched. A resident found "+ParcelName(clue)+" here.";
            Label(x+17,y+97,298,79,story,17);
            float left=x+13;
            if(near && !done && kind==Secret.Rune)
            {
                bool room=town.Workers[town.Controlled].Room(Good.Stone)>0;
                bool sight=town.CanReadHorizon;
                Label(left,y+176,306,35,"Choose one gift for this valley",16,true,Gold);
                if(Button(left,y+213,306,sight ? "Reveal land beyond" : "Land already known",true,sight,16))
                    FinishFind(kind,RuneGift.Sight);
                if(Button(left,y+262,306,room ? "Take 1 stone" : "Pack full",false,room,16))
                    FinishFind(kind,RuneGift.Cache);
            }
            else
            {
                bool cabin=kind==Secret.Cabin;
                string bearing=(clue.X<0 ? "west" : "east")+" of the hall";
                Label(left,y+178,306,59,cabin && done && town.LanternCount()==0 ?
                    "A lantern waits inside" : done ? "Discovery complete" : near ?
                    cabin ? "The door is open" : "Inside · "+ParcelName(clue) :
                    (known ? "Discovered" : "In the mist")+"  ·  "+bearing,16,true,Gold);
                if(!near && (!done || cabin))
                {
                    bool ready=town.CanArrangePack && !paused;
                    if(Button(left,y+249,306,ready ? known ? "Walk there" : "Follow the rumour" :
                        paused ? "Resume the clock first" : "Finish your current action",true,ready,16)) FollowLead();
                }
                else if(near && cabin)
                {
                    if(Button(left,y+249,306,"Enter cabin",true)) OpenRoom(town.EnterRuin());
                }
                else if(near && !done)
                {
                    bool room=town.Workers[town.Controlled].Room(clue.Loot)>=clue.Amount;
                    if(Button(left,y+249,306,room ? "Take "+ParcelName(clue) : "Make room in your pack",true,room,16))
                        FinishFind(kind);
                }
            }
            if(Button(left,y+312,306,near && !done ? "Leave for later" : "Close",size:16)) Back();
        }
    }
}
