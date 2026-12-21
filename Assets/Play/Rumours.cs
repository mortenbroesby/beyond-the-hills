using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        int rumour;
        bool investigating;
        Clue CurrentClue => town.Lead(rumour);
        static string Mystery(Secret kind) => kind switch {
            Secret.Rune=>"The pine stone", Secret.Chest=>"The red coffer", Secret.Ruins=>"Ancient ruins", _=>"The lost cabin" };
        static string ParcelName(Clue clue) => clue.Amount+" "+clue.Loot.ToString().ToLowerInvariant();

        void ReadRumour(int index=-1)
        {
            if(index<0)
            {
                index=0;
                while(index<Town.LeadCount-1 && town.ClaimedSecret(town.Lead(index).Kind)) index++;
            }
            investigating=false;
            rumour=index;
            Open(Panel.Rumour);
        }

        bool PickSecret(Vector2 pixel)
        {
            for(int i=0;i<Town.LeadCount;i++)
            {
                var clue=town.Lead(i);
                if(!town.Known(clue.X,clue.Z)) continue;
                float size=clue.Kind is Secret.Cabin or Secret.Ruins ? 1.05f : .65f;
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

        void ResolveRuins(bool risk)
        {
            if(!investigating || !town.ExploreRuins(risk)) return;
            investigating=false;
            if(!Save()) Notice("Could not save this discovery");
        }

        void RuinCard(float x,float y,bool near,bool done)
        {
            float left=x+13;
            if(done)
            {
                string result=town.Ruin switch
                {
                    RuinOutcome.Bread=>"Runa took both loaves. The passage has fallen shut.",
                    RuinOutcome.Compass=>"A brass compass lay beneath the stones. Runa can see 12 tiles when you guide her.",
                    _=>"The passage collapsed. The bread was lost and the vault was empty."
                };
                Label(left,y+106,306,95,result,18,true);
                Label(left,y+208,306,70,town.HasCompass ? "Compass  ·  Bound to Runa" : "The ruin is silent",17,true,Gold);
            }
            else if(near && town.GuidingHero && investigating)
            {
                Label(left,y+96,306,70,"A satchel holds two loaves. To reach the vault, leave it behind.",17);
                Label(left,y+164,306,44,"Compass · Runa sees 12 tiles",16,true,Gold);
                bool space=town.Workers[town.Controlled].Room(Good.Bread)>=2;
                if(Button(left,y+210,306,space ? "Take 2 bread safely" : "Make room for 2 bread",true,space,16))
                    ResolveRuins(false);
                if(Button(left,y+260,306,"Risk both · 50% compass or nothing",false,true,15))
                    ResolveRuins(true);
            }
            else
            {
                Label(left,y+105,306,80,near ? "Under the arch, a cold draught rises from a crack in the stone." :
                    "Beyond the old paths a stone arch still stands. Gold gleams on its lintel.",17);
                Label(left,y+185,306,55,!town.GuidingHero ? "Only Runa can investigate." :
                    near ? "Inspecting costs nothing" : "Walk to the broken arch",16,true,Gold);
                if(near && town.GuidingHero)
                {
                    if(Button(left,y+250,306,"Investigate",true)) investigating=true;
                }
                else if(!near && Button(left,y+250,306,paused ? "Resume first" :
                    town.CanArrangePack ? "Follow the rumour" : "Finish action first",true,!paused && town.CanArrangePack,16))
                    FollowLead();
            }
            if(Button(left,y+312,306,done ? "Close" : "Leave for later",size:16)) Back();
        }

        void RumourCard()
        {
            var clue=CurrentClue;
            var kind=clue.Kind;
            bool known=town.Known(clue.X,clue.Z), near=town.AtSecret(kind), done=town.ClaimedSecret(kind);
            float x=(W-332)/2,y=(H-370)/2;
            PanelSurface(new Rect(x,y,332,370));
            Label(x+10,y+8,312,35,$"Valley rumours   ·   {rumour+1} / {Town.LeadCount}",17,true,Gold);
            if(Button(x+10,y+47,46,"‹",size:24)) { ReadRumour((rumour+Town.LeadCount-1)%Town.LeadCount); return; }
            if(Button(x+276,y+47,46,"›",size:24)) { ReadRumour((rumour+1)%Town.LeadCount); return; }
            if(kind==Secret.Ruins)
            {
                Label(x+57,y+45,218,46,known ? Mystery(kind) : "A broken arch",20,true);
                RuinCard(x,y,near,done);
                return;
            }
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
