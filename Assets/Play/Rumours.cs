using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        int rumour;
        Worker passInvite;
        bool investigating;
        Clue CurrentClue => town.Lead(rumour);
        static string Mystery(Secret kind) => kind switch {
            Secret.Snowstead=>"Snowstead", Secret.Abbey=>"Birch Abbey", Secret.Ford=>"Alder Ford", Secret.Netters=>"Reedbank", Secret.HerbWood=>"Violet Wood", Secret.Rune=>"The pine stone", Secret.Chest=>"The red coffer", Secret.Ruins=>"Ancient ruins",
            Secret.Orchard=>"Wild orchard", Secret.Falls=>"Silver Falls", Secret.Lookout=>"Ruined watchtower", _=>"The lost cabin" };
        static string ParcelName(Clue clue) => clue.Amount+" "+clue.Loot.ToString().ToLowerInvariant();

        void ReadRumour(Secret kind)
        {
            for(int i=0;i<town.LeadCount;i++)
                if(town.Lead(i).Kind==kind) { ReadRumour(i); return; }
        }

        void ReadRumour(int index=-1)
        {
            if(index<0)
            {
                index=0;
                while(index<town.LeadCount-1 && town.ClaimedSecret(town.Lead(index).Kind)) index++;
            }
            investigating=false;
            relayRevision=null;
            rumour=index;
            passInvite=CurrentClue.Kind==Secret.Lookout && town.PassOpen ? town.PassGuest() : null;
            Open(Panel.Rumour);
        }

        bool PickSecret(Vector2 pixel)
        {
            for(int i=0;i<town.LeadCount;i++)
            {
                var clue=town.Lead(i);
                if(!town.Known(clue.X,clue.Z)) continue;
                float size=clue.Kind is Secret.Chest or Secret.Rune ? .65f : 1.05f;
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
            if(!done && near && town.GuidingHero && investigating)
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
                string story=town.Ruin switch
                {
                    RuinOutcome.Bread=>"You took the two loaves. The vault is sealed.",
                    RuinOutcome.Compass=>"Brass compass found. Runa can see 12 tiles.",
                    RuinOutcome.Empty=>"The vault was empty. Both loaves were lost.",
                    _=>"A sealed vault stands above a passage into the hillside."
                };
                Label(left,y+94,306,58,story,17,true);
                Label(left,y+154,306,30,$"Gem mine · {town.Cave.FoundCount} / {GemMine.Levels} found",17,true,Gold);
                Label(left,y+181,306,30,town.GuidingHero ? "Borrow a pick for gems · Bring one for ore" :
                    "Guide Runa to explore",15);
                if(near && town.GuidingHero)
                {
                    if(!done && Button(left,y+210,306,"Investigate vault",true,size:16)) investigating=true;
                    if(Button(left,y+260,306,"Enter gem mine",true,size:17)) BeginExpedition();
                }
                else if(!near && Button(left,y+247,306,paused ? "Resume first" :
                    town.CanArrangePack ? "Follow the rumour" : "Finish action first",true,!paused && town.CanArrangePack,16))
                    FollowLead();
            }
            if(Button(left,y+312,306,done ? "Close" : "Leave for later",size:16)) Back();
        }

        void OrchardFamily(float x,float y,bool near)
        {
            var pair=town.OrchardPair;
            Label(x+57,y+45,218,46,"Wild orchard",19,true,Gold);
            Label(x+10,y+94,312,30,"Apple seedling · Bake two oatcakes",16,true,Cream);
            Face(x+14,y+127,52,pair.carpenter,pair.lead);
            Face(x+266,y+127,52,pair.apprentice,pair.junior);
            Label(x+69,y+126,194,54,pair.carpenter+" & "+pair.apprentice,17,true,Gold);
            bool help=town.Cousins==CartVisit.Unmet;
            string when=town.DaysToFamilyVisit==1 ? "tomorrow" : $"in {town.DaysToFamilyVisit} days";
            string story=town.Cousins switch {
                CartVisit.OnRoad=>$"“Our cart rolls again!”\nThey can visit {when} at dawn if the square is free and you have six neighbours.",
                CartVisit.AtSquare=>"The cousins reached your square. Meet them there to offer shelter or a home.",
                CartVisit.Settled=>"The carpenter and apprentice you helped here made a home together in your village.",
                CartVisit.Gone=>"The cousins left the square together. Your repair kept their cart rolling.",
                _=>"“Our cart shaft broke. Can you spare a log? My cousin and I could visit your village.”"
            };
            Label(x+14,y+180,304,help ? 71 : 119,story,16);
            if(help)
            {
                bool log=town.Workers[town.Player].Count(Good.Log)>0;
                if(!near)
                {
                    bool ready=town.GuidingHero && town.CanArrangePack && !paused;
                    if(Button(x+13,y+253,306,ready ? "Walk to the cousins" : "Guide Runa when free",true,ready,16)) FollowLead();
                }
                else if(Button(x+13,y+253,306,log ? "Give 1 log from pack" : "Bring 1 log in your pack",true,
                    log && town.GuidingHero && !paused,16) && town.RepairCart() && !Save()) Notice("Could not save the repair");
            }
            if(Button(x+13,y+312,306,help ? "Leave for later" : "Close",size:16)) Back();
        }

        void PassCard(float x,float y)
        {
            bool open=town.PassOpen, here=town.AtPass;
            bool ready=town.CanArrangePack && town.GuidingHero && !town.BuildingStop && !paused;
            bool timber=town.Workers[town.Player].Count(Good.Log)>0;
            int road=SimulationClock.NormalSeconds(Town.MerchantJourney);
            int relay=SimulationClock.NormalSeconds(Town.RelayJourney);
            Label(x+57,y+45,218,46,"Rowan Pass",19,true,Gold);
            string story=open ? !town.HallReady ? "The way is marked. Finish a village hall to receive merchants." :
                MerchantRelay() ? $"The trail to the hall is clear. New merchant trips take {relay} s instead of {road} s." :
                $"The path to the tower or hall is blocked. Merchants take the old road in {road} s." :
                here ? $"Mark the pass with 1 log from your pack. New hall pickups take {relay} s instead of {road} s while the trail is clear." :
                "The watchtower overlooks a mountain trail. Bring 1 log to the far end, then inspect the pass to mark the way.";
            bool inviting=open && passInvite!=null && town.AtHall && town.Workers[town.Player].Gear==Gear.Hammer;
            if(open && town.NeighboursOpen)
            {
                var guest=town.PassWalker;
                bool hammer=town.Workers[town.Player].Gear==Gear.Hammer;
                if(guest!=null)
                {
                    bool together=town.AtMarkerTogether;
                    string how=together ? hammer ? "Sign together and walk home. Keep the hammer." :
                        "Equip your hammer to sign together." :
                        here ? "Return to the map and inspect the pass again when "+guest.Name+" arrives." :
                        guest.Status+". Meet at the marker.";
                    Label(x+15,y+94,302,86,$"{guest.Name} · {SimulationClock.NormalSeconds(guest.Timer)} s left at 1×\n{how}",16);
                    if(Button(x+13,y+188,306,$"Send {guest.Name} home",false,!paused,16) && town.EndPassWalk())
                    {
                        Map();
                        Save();
                        return;
                    }
                    if(here && !together && Button(x+13,y+244,306,"Wait on map",true,ready,16))
                    {
                        Map();
                        return;
                    }
                    if(together && Button(x+13,y+244,306,"Sign and walk home",true,ready && hammer,16) && town.SignPass())
                    {
                        Map();
                        Save();
                        return;
                    }
                }
                else if(inviting)
                {
                    Label(x+15,y+94,302,86,$"{passInvite.Name} can leave work to sign the marker with you. You’ll walk back together.",16);
                    if(Button(x+13,y+188,306,"Walk with "+passInvite.Name,true,ready,16))
                    {
                        if(town.BeginPassWalk(passInvite))
                        {
                            Map();
                            Save();
                        }
                        else
                        {
                            Notice("The invitation has changed.");
                            passInvite=town.PassGuest();
                        }
                        return;
                    }
                }
                else
                {
                    string note=town.PassSigner!=null ? $"Signed by Runa and {town.PassSigner}." :
                        town.AtHall && hammer ? "Try again early with a free neighbour at the hall." :
                        "Equip a hammer at the hall to invite a neighbour to sign the marker.";
                    Label(x+15,y+93,302,142,story+"\n"+note,16);
                }
            }
            else Label(x+15,y+95,302,129,story,17);
            if(!here)
            {
                string walk=paused ? "Resume first" : !ready ? "Finish your current action" :
                    inviting ? "Walk alone" : "Walk to Rowan Pass";
                if(Button(x+13,y+244,306,walk,!inviting,ready,16))
                {
                    Map();
                    Deselect();
                    Choose(PlotKind.Walk);
                    zoom=PersonalZoom;
                    var end=town.PassEnd();
                    Notice(town.MoveTo(end.x,end.z));
                }
            }
            else if(!open && Button(x+13,y+244,306,paused ? "Resume first" :
                timber ? "Mark pass · 1 pack log" : "Bring 1 log in your pack",true,ready && timber,16) &&
                town.MarkPass() && !Save()) Notice("Could not save the pass");
            if(Button(x+13,y+312,306,open ? "Close" : "Leave for later",size:16)) Back();
        }

        void LandmarkCard(float x,float y,Secret kind,bool near,bool done)
        {
            if(kind==Secret.Lookout && done)
            {
                PassCard(x,y);
                return;
            }
            if(kind==Secret.Orchard && done && town.OrchardPair.lead>=0)
            {
                OrchardFamily(x,y,near);
                return;
            }
            bool camp=kind==Secret.Chest;
            var (title,story,action,reward)=kind switch {
                Secret.Orchard => ("A fallen apple","An old apple tree has put down roots along the trail. Take a seedling for your kitchen garden.",
                    "Take apple seedling","Your homestead now bakes two oatcakes at a time."),
                Secret.Falls => ("Running water","A silver fishing fly glints beside a rock pool. Its flash gives you longer to hook a fish.",
                    "Take silver fly","The silver fly widens your catch window."),
                Secret.Lookout => ("A torn pennant","The upper steps are gone. From the stone landing you can still see beyond the hills.",
                    "Survey the valley","The distant hills remain on your map."),
                _ => ("The lumber camp","Behind the empty chest, a brass-bound hammer hangs on the old saw bench.",
                    "Salvage hammer","You took the carpenter’s hammer.")
            };
            Label(x+57,y+45,218,46,camp || !town.Known(CurrentClue.X,CurrentClue.Z) ? title : Mystery(kind),19,true,Gold);
            Label(x+15,y+102,302,107,done ? reward : story,17);
            if(!done && !near)
            {
                bool ready=town.CanArrangePack && !paused;
                if(Button(x+13,y+244,306,ready ? "Follow the rumour" : "Finish your current action",true,ready,16)) FollowLead();
            }
            else if(!done)
            {
                bool space=!camp || town.Workers[town.Controlled].Packed<Town.PackSize;
                if(Button(x+13,y+244,306,space ? action : "Free a pack slot",true,space,16) && town.Discover(kind))
                {
                    world.Refresh(0,true);
                    if(!Save()) Notice("Could not save your discovery");
                }
            }
            if(Button(x+13,y+312,306,done ? "Close" : "Leave for later",size:16)) Back();
        }

        string CircleStory()
        {
            string season=town.CurrentSeason.ToString();
            string memory=town.Rune==RuneGift.None ? "" :
                town.Rune==RuneGift.Sight ? $"{town.RuneSeason} · You lifted the mist." :
                $"{town.RuneSeason} · You took the loose stone.";
            if(town.CircleReading() is not { } reading)
                return memory=="" ? $"{season} · A ring of stones surrounds a carved pine. Read the weather there and choose one gift." :
                    memory+"\nReturn to read the weather.";
            string forecast=reading.days==0 ? "Seven clear days ahead" :
                reading.days==1 ? $"{reading.weather} tomorrow" : $"{reading.weather} in {reading.days} days";
            string tip=reading.weather==Weather.Rain ? "Try for trout at midday in the rain." :
                reading.weather==Weather.Snow ? "Check firewood before the snow." : "Try for trout at dawn.";
            return (memory=="" ? "" : memory+"\n")+$"{season} · {forecast}\n{tip}";
        }

        bool DiscoveryWalk(float left,float y,bool known,bool near)
        {
            bool ready=town.GuidingHero && town.CanArrangePack && !town.BuildingStop && !paused;
            if(!near)
            {
                if(Button(left,y+249,306,ready ? known ? "Walk there" : "Follow the rumour" :
                    !town.GuidingHero ? "Guide Runa first" : paused ? "Resume the clock first" : "Finish your current action",true,ready,16)) FollowLead();
            }
            return ready;
        }

        void SnowCard(float x,float y,bool known,bool near,bool done)
        {
            float left=x+13;
            Label(x+57,y+45,218,46,known ? "Snowstead" : "Straw in the snow",19,true,Gold);
            string story=town.SnowGift switch {
                SnowOffer.Logs=>$"{town.SnowSeason} · The growers gave you two logs for the road. Winter crops grow at {town.WinterRate}% of normal.",
                SnowOffer.Straw=>$"{town.SnowSeason} · You learned to cover beds with straw. Your gardens and farms grow at {town.WinterRate}% of normal each winter.",
                _=>$"The growers offer logs or a straw lesson. Raise winter growth in gardens and farms from {town.WinterBaseRate}% to {town.StrawRate}%."
            };
            Label(left,y+94,306,103,story,16,true);
            bool ready=DiscoveryWalk(left,y,known,near);
            if(near && done && town.FoundedVillage && Button(left,y+225,306,"Snowstead trade",true,ready,16))
            {
                Open(Panel.SnowTrade);
                return;
            }
            if(near && !done)
            {
                bool room=town.Workers[town.Controlled].Room(Good.Log)>=2;
                bool logs=Button(left,y+204,306,room ? "Take 2 logs" : "Make room for 2 logs",true,ready && room,16);
                if((logs || Button(left,y+255,306,"Learn to cover beds",true,ready,16)) &&
                    town.VisitSnowstead(logs ? SnowOffer.Logs : SnowOffer.Straw))
                {
                    Map();
                    Notice(Save() ? logs ? "2 logs in your pack" : $"Winter growth · {town.WinterRate}%" : "Could not save this discovery");
                    return;
                }
            }
            if(Button(left,y+312,306,near && !done ? "Leave for later" : "Close",size:16)) Back();
        }

        void SnowAccount()
        {
            var trade=town.SnowTrade;
            bool pending=trade.Offer!=Good.None, today=trade.LastDay==town.Day;
            float x=(W-332)/2,y=(H-370)/2;
            PanelSurface(new Rect(x,y,332,370));
            x+=12;
            Label(x,y+6,308,34,"Snowstead trade",21,true,Gold);
            void Row(int row,string place,string planks,string stone,string grain,string flour)
            {
                float top=y+42+row*27;
                if(row==1) Box(new Rect(x,top,308,27),Walnut,3);
                Label(x,top,92,27,place,15,true);
                Label(x+92,top,56,27,planks,15,true);
                Label(x+148,top,54,27,stone,15,true);
                Label(x+202,top,54,27,grain,15,true);
                Label(x+256,top,52,27,flour,15,true);
            }
            string Count(Good good) => town.Available(good).ToString();
            Row(0,"Stores","Planks","Stone","Grain","Flour");
            Row(1,"Village",Count(Good.Plank),Count(Good.Stone),Count(Good.Grain),Count(Good.Flour));
            Row(2,"Snowstead",$"{trade.Planks}",$"{trade.Stone}",$"{trade.Grain}",$"{trade.Flour}");
            string specialty=trade.Specialty switch {
                Good.Grain=>"Growers · up to 3 grain + 1 flour at dawn",
                Good.Flour=>"Millers · up to 2 flour + 1 grain at dawn",
                _=>"The first delivery starts daily production"
            };
            Label(x,y+125,308,31,specialty,15,true,Gold);
            string grower=trade.Grower==0 ? "A grower may visit after trade" :
                town.GrowerWaiting ? town.GrowerName+" awaits you at the square" :
                trade.LeftDay>0 ? town.GrowerName+" left on day "+trade.LeftDay :
                town.GrowerName+" · 25% less harvest time";
            Label(x,y+155,308,28,grower,15);
            Rule(x,y+186,308);
            bool propose=Personal && !pending && !today;
            string terms=(pending ? trade.Offer : trade.Last)==Good.Grain ? "2 planks for 3 grain" : "2 stone for 2 flour";
            string issue=pending ? town.SnowTradeIssue() : "";
            string title=pending ? terms : today ? "Delivered · "+terms :
                propose ? "Propose a village exchange" : "No shipment pending";
            string detail=pending ? issue!="" ? issue :
                trade.Dispatched ? "Round trip · "+TripTime(trade.Ticks)+" left at 1×" :
                Personal ? "Village → More → Explore and trade" : "Pay from village stores on arrival" :
                today ? "Trade again tomorrow" : propose ? "Village must approve before sending" : "Visit the growers as Runa to propose";
            Label(x,y+189,308,33,title,17,true,Gold);
            Label(x,y+222,308,32,detail,15,true);
            if(propose)
            {
                bool grain=Button(x,y+259,203,"2 planks for 3 grain",true,size:16);
                if(grain || Button(x,y+312,203,"2 stone for 2 flour",true,size:16))
                {
                    if(town.ProposeSnowTrade(grain ? Good.Grain : Good.Flour) && !Save()) Notice("Could not save proposal");
                    return;
                }
            }
            else if(!Personal && pending)
            {
                if(!trade.Dispatched && Button(x,y+259,308,"Send shipment",true,issue=="",16))
                {
                    if(town.DispatchSnowTrade() && !Save()) Notice("Could not save shipment");
                    return;
                }
                if(Button(x,y+312,203,trade.Dispatched ? "Cancel shipment" : "Decline",size:16))
                {
                    if(town.CancelSnowTrade() && !Save()) Notice("Could not save cancellation");
                    return;
                }
            }
            else if(!Personal && town.GrowerWaiting && Button(x,y+259,308,"Visit square",true,size:16))
            {
                Open(Panel.Square);
                return;
            }
            if(trade.Dispatched && issue!="")
                Label(x,y+259,308,44,trade.Ticks==0 ? "Arrived · waiting to exchange" :
                    "Stock checked again on arrival",15);
            if(Button(x+211,y+312,97,Personal ? "Back" : "Close",size:16)) Back();
        }

        void AbbeyCard(float x,float y,bool known,bool near,bool done)
        {
            float left=x+13;
            Label(x+57,y+45,218,46,known ? "Birch Abbey" : "The abbey bell",19,true,Gold);
            string story=town.AbbeyGift switch {
                AbbeyOffer.Bread=>$"{town.AbbeySeason} · The scribe wrapped two loaves for your journey.",
                AbbeyOffer.Manuscript when town.ManuscriptRead=>$"{town.AbbeySeason} · Your scholar read the abbey copy. The village earned {Town.ManuscriptPoints} Knowledge Points.",
                AbbeyOffer.Manuscript=>$"{town.AbbeySeason} · You copied the manuscript. Put a scholar to work at the House of Learning for {Town.ManuscriptPoints} Knowledge Points.",
                _=>$"The monastery offers bread or a manuscript. A scholar at the House of Learning can read it for {Town.ManuscriptPoints} Knowledge Points."
            };
            Label(left,y+94,306,103,story,16,true);
            bool ready=DiscoveryWalk(left,y,known,near);
            if(near && !done)
            {
                bool room=town.Workers[town.Controlled].Room(Good.Bread)>=2;
                bool bread=Button(left,y+204,306,room ? "Take 2 loaves" : "Make room for 2 loaves",true,ready && room,16);
                if((bread || Button(left,y+255,306,"Copy the manuscript",true,ready,16)) &&
                    town.VisitAbbey(bread ? AbbeyOffer.Bread : AbbeyOffer.Manuscript))
                {
                    Map();
                    Notice(Save() ? bread ? "2 loaves in your pack" : "Manuscript ready for a scholar" : "Could not save this discovery");
                    return;
                }
            }
            if(Button(left,y+312,306,near && !done ? "Leave for later" : "Close",size:16)) Back();
        }

        void FordCard(float x,float y,bool known,bool near,bool done)
        {
            float left=x+13;
            Label(x+57,y+45,218,46,known ? "Alder Ford" : "The broken span",19,true,Gold);
            string story=town.Ford switch {
                FordChoice.Repair=>$"{town.FordSeason} · You used a plank to mend the crossing. The far bank is open.",
                FordChoice.Salvage=>$"{town.FordSeason} · You saved a plank. "+(town.Bridges.Contains(Town.FordRow) ?
                    "The village built a new bridge here." : "The village can build here again."),
                _=>"Only the first boards remain. Spend 1 pack plank to cross, or take 1 plank and leave open water."
            };
            Label(left,y+94,306,103,story,16,true);
            bool ready=DiscoveryWalk(left,y,known,near);
            if(near && !done)
            {
                string issue=town.FordRepairIssue();
                bool repair=Button(left,y+204,306,issue ?? "Repair · 1 pack plank",true,ready && issue==null,16);
                bool room=town.Workers[town.Controlled].Room(Good.Plank)>0;
                if((repair || Button(left,y+255,306,room ? "Salvage 1 plank" : "Make room in your pack",true,ready && room,16)) &&
                    town.DecideFord(repair ? FordChoice.Repair : FordChoice.Salvage))
                {
                    Map();
                    world.Refresh(0,true);
                    Notice(Save() ? repair ? "Alder Ford is open" : "+1 plank in your pack" : "Could not save this discovery");
                    return;
                }
            }
            if(Button(left,y+312,306,near && !done ? "Leave for later" : "Close",size:16)) Back();
        }

        void DiscoveryCard(float x,float y,Secret kind,bool known,bool near,bool done)
        {
            float left=x+13;
            bool nets=kind==Secret.Netters;
            string clue=nets ? "The silver herring" : "Among the firs";
            Label(x+57,y+45,218,46,known ? Mystery(kind) : clue,19,true,Gold);
            string story=nets ? town.NetGift switch {
                NetOffer.Fish=>$"{town.NetSeason} · The Netters shared their catch with you. They still wave you over to fish beside them.",
                NetOffer.Knot=>$"{town.NetSeason} · You learned the Netters’ knot. Runa saves {TripTime(Town.KnotTicks)} at 1× on each shore cast.",
                _=>$"Follow the herring sign. Take a fish for supper or learn a knot. Runa saves {TripTime(Town.KnotTicks)} per shore cast at 1×."
            } : town.HerbLesson switch {
                HerbChoice.Seeds=>$"{town.HerbSeason} · You gathered 3 mixed seeds. The stalks are bare. Each herb harvest still makes 1 remedy.",
                HerbChoice.Study=>$"{town.HerbSeason} · You studied the blooms. Each herb harvest now makes 2 remedies at the hall.",
                _=>"Violet flowers grow beneath the firs. Take seeds now or learn to make 2 remedies from each herb harvest."
            };
            Label(left,y+94,306,103,story,16,true);
            bool ready=DiscoveryWalk(left,y,known,near);
            if(near && !done)
            {
                string take=nets ? town.SoloJourney ? "Take 1 fish" : "Carry 1 fish home" : "Take 3 mixed seeds";
                bool room=nets ? !town.SoloJourney || town.PersonalFish<int.MaxValue : town.MixedSeeds<=int.MaxValue-3;
                bool gift=Button(left,y+204,306,take,true,ready && room,16);
                if(gift || Button(left,y+255,306,nets ? "Learn the knot" : "Study the flowers",true,ready,16))
                {
                    bool accepted=nets ? town.VisitNetters(gift ? NetOffer.Fish : NetOffer.Knot) :
                        town.ChooseHerbs(gift ? HerbChoice.Seeds : HerbChoice.Study);
                    if(!accepted) return;
                    string result=nets ? gift ? town.SoloJourney ? "+1 fish" : "Carrying fish home" : $"Shore casts save {TripTime(Town.KnotTicks)} at 1×" :
                        gift ? "+3 mixed seeds" : "Herbs now give 2 remedies";
                    Map();
                    world.Refresh(0,true);
                    Notice(Save() ? result : "Could not save this discovery");
                    return;
                }
            }
            if(Button(left,y+312,306,near && !done ? "Leave for later" : "Close",size:16)) Back();
        }

        void RumourCard()
        {
            var clue=CurrentClue;
            var kind=clue.Kind;
            bool known=town.Known(clue.X,clue.Z), near=town.AtSecret(kind), done=town.ClaimedSecret(kind);
            float x=(W-332)/2,y=(H-370)/2;
            PanelSurface(new Rect(x,y,332,370));
            Label(x+10,y+8,312,35,$"Valley rumours   ·   {rumour+1} / {town.LeadCount}",17,true,Gold);
            if(Button(x+10,y+47,46,"‹",size:24)) { ReadRumour((rumour+town.LeadCount-1)%town.LeadCount); return; }
            if(Button(x+276,y+47,46,"›",size:24)) { ReadRumour((rumour+1)%town.LeadCount); return; }
            if(kind==Secret.Snowstead)
            {
                SnowCard(x,y,known,near,done);
                return;
            }
            if(kind==Secret.Abbey)
            {
                AbbeyCard(x,y,known,near,done);
                return;
            }
            if(kind==Secret.Ford)
            {
                FordCard(x,y,known,near,done);
                return;
            }
            if(kind is Secret.HerbWood or Secret.Netters)
            {
                DiscoveryCard(x,y,kind,known,near,done);
                return;
            }
            if(kind is Secret.Orchard or Secret.Falls or Secret.Lookout || kind==Secret.Chest && done && town.OpenMeadow)
            {
                LandmarkCard(x,y,kind,near,kind==Secret.Chest ? town.ToolSalvaged : done);
                return;
            }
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
                Secret.Cabin=>town.OpenMeadow ? "Liv the hunter knows a safe way through the dark. Look for her at the cabin." : "No smoke for three winters. Someone nailed the shutters closed, but left the door unlatched.",
                _=>town.OpenMeadow ? "An abandoned lumber camp. Search the red coffer, then return for the carpenter’s hammer." :
                    "A forester tied red wool to a branch. Below it lies a brass-bound chest." };
            if(done) story=kind==Secret.Rune ? town.Rune==RuneGift.Sight ?
                "The carving has faded. The village remembers the land you saw." :
                "The loose stone is gone. The carving has fallen silent." :
                "Already searched. A resident found "+ParcelName(clue)+" here.";
            bool circle=kind==Secret.Rune && town.OpenMeadow;
            if(circle) story=CircleStory();
            Label(x+17,y+97,298,79,story,circle ? 16 : 17);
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
                string origin=town.SoloJourney ? town.HasStop ? "camp" : "the meadow" : "the hall";
                int from=town.SoloJourney ? town.StopX : town.HallX;
                string bearing=clue.X==from ? (clue.Z<(town.SoloJourney ? town.StopZ : town.HallZ) ? "north" : "south") :
                    clue.X<from ? "west" : "east";
                bearing+=" of "+origin;
                Label(left,y+178,306,59,cabin && done && town.LanternCount()==0 ?
                    "A lantern waits inside" : circle && done ? "The stone circle" : done ? "Discovery complete" : near ?
                    cabin ? "The door is open" : "Inside · "+ParcelName(clue) :
                    (known ? "Discovered" : "In the mist")+"  ·  "+bearing,16,true,Gold);
                if(!near && (!done || cabin || circle))
                {
                    bool ready=town.CanArrangePack && !paused;
                    if(Button(left,y+249,306,ready ? known ? "Walk there" : "Follow the rumour" :
                        paused ? "Resume the clock first" : "Finish your current action",true,ready,16)) FollowLead();
                }
                else if(near && cabin)
                {
                    if(Button(left,y+249,306,"Visit cabin",true)) OpenRoom(town.EnterRuin());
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
