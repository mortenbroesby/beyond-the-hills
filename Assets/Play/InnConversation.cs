using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        Texture2D innShade,tableShade;
        Rect replies;
        int replyRow;

        static Texture2D DialogueShade(bool table)
        {
            // Feather both edges where the wide layout leaves the mat exposed.
            int width=table ? 128 : 1;
            var shade=new Texture2D(width,64,TextureFormat.RGBA32,false) { wrapMode=TextureWrapMode.Clamp };
            for(int x=0;x<width;x++)
            {
                float ink=table ? SmoothStep(.18f,.98f,InverseLerp(8,21,Abs(x-63.5f))) : .98f;
                for(int y=0;y<64;y++)
                    shade.SetPixel(x,y,new Color(.022f,.075f,.13f,ink*(1-SmoothStep(0,1,InverseLerp(39,63,y)))));
            }
            shade.Apply(false,true);
            return shade;
        }

        void EddaLine(string line,int count=3)
        {
            bool split=W>=700;
            float width=Min(W-36,1150),x=(W-width)/2;
            float row=H<480 ? 45 : 50;
            float height=count*row+(split ? 0 : 104)+14;
            float y=H-height;
            bool around=innPage==InnPage.Table && W>=900;
            float side=(W-306)/2;
            if(!innShade) innShade=DialogueShade(false);
            if(around && !tableShade) tableShade=DialogueShade(true);
            // Shade the entire canvas. Replies stay inside the safe area.
            Picture(Rect.MinMaxRect(fullScreen.xMin,y-88,fullScreen.xMax,fullScreen.yMax),around ? tableShade : innShade);
            float speech=around ? side-x-8 : split ? width*.46f : width;
            float top=split ? y+(height-114)/2 : y;
            var prior=alignment;
            alignment=split ? TextAnchor.MiddleLeft : TextAnchor.MiddleCenter;
            Label(x,top,speech,30,"Edda",22,true,Gold);
            Label(x,top+30,speech,split ? 84 : 72,line,W>=1020 ? 20 : 17,false,Cream);
            alignment=prior;
            replies=new Rect(split ? x+width*.50f : x,y+(split ? 3 : 104),split ? width*.50f : width,row);
            if(around) replies=new Rect(W-side+5,y+3,side-x-5,row);
            replyRow=0;
        }

        bool Reply(string words,string key=null,bool enabled=true)
        {
            var r=replies;
            r.y+=replyRow++*r.height;
            bool hot=enabled && r.Contains(pointer);
            if(hot || replyRow==1 && enabled)
                Box(new Rect(r.x,r.y+2,r.width,r.height-4),hot ? new Color32(38,102,105,235) : new Color32(36,85,90,186),12);
            else Box(new Rect(r.x+10,r.y,r.width-20,1),new Color32(236,199,139,46),0);
            var prior=alignment;
            alignment=TextAnchor.MiddleLeft;
            Label(r.x+12,r.y,20,r.height,enabled ? "›" : "–",20,false,Gold);
            Label(r.x+32,r.y,r.width-40,r.height,words,W>=1020 ? 19 : 16,false,
                !enabled ? new Color32(169,182,193,255) : hot ? Gold : Cream);
            alignment=prior;
            return enabled && ActionAt(r,key??words);
        }

        void InnConversation(Rect frame,bool tall)
        {
            bool invited=town.InvitedDay==town.Day,closed=town.DayTick>=Town.NightTick;
            bool festival=town.SoloJourney && town.InnEvening && invited && !town.CourtyardLit;
            bool clue=town.StairsGiftDay>0 && town.Day>town.StairsGiftDay && town.LoftKeyDay==0;
            bool lockReady=town.LoftKeyDay>0 && town.LoftKeyDay<town.Day && !town.MusicBoxOpen;
            string mystery=town.MusicBoxOpen ? "Tell me about the music box." :
                lockReady ? "Did the little key fit anything?" : town.LoftKeyDay>0 ? "What could the key open?" :
                clue ? "What did you find under the stairs?" : town.StairsGiftDay>0 ? "Has anyone taken our gift?" :
                "What’s that tapping under the stairs?";
            string join=!invited ? "May I read tonight’s invitation?" : !town.InnEvening ? "I’ll wait until 18:00. Time passes." :
                town.AtTable ? "I’ll return to the table." : "May I join you at the table?";
            string action=!invited ? "Read tonight’s invitation" : !town.InnEvening ? "Wait until 18:00 · Time passes" :
                town.AtTable ? "Return to table" : "Join the table";

            void Join()
            {
                if(!invited) ReadFrom(Letter.Edda,InnPage.Door);
                else if(!town.InnEvening)
                {
                    if(town.WaitForInn()) { world.Refresh(0,true); Save(); }
                }
                else if(town.AtTable || town.JoinEvening()) innPage=InnPage.Table;
            }
            void Discover()
            {
                if(town.CheckStairs()) Save();
                innPage=InnPage.Stairs;
            }

            switch(innPage)
            {
                case InnPage.Door:
                    if(Button(W-194,12,82,"Explore",size:16)) { innPage=InnPage.Explore; return; }
                    EddaLine(clue ? "Runa! Come see what was left under the stairs." :
                        lockReady ? "I found a lock for our little key. You’ll never guess where." :
                        closed ? "The table’s quiet now. Shall I turn down a quilt?" :
                        festival ? "Have you heard, Runa? Tonight we light three lanterns with a song." :
                        town.Wins>0 ? "I’ve been practising, champion. How about another round?" :
                        town.LanternNightDay>0 ? "Signe taught the baker our song. Now half the valley knows it." :
                        town.Visits>0 ? "Your cup’s still here, Runa. Come warm your hands." :
                        "Cold hands? Come in, Runa. We sit down together at six.");
                    if(clue || lockReady)
                    {
                        if(Reply(mystery)) { Discover(); return; }
                    }
                    else if(festival)
                    {
                        if(Reply("How does Lantern Night work?")) { innPage=InnPage.Invitation; return; }
                    }
                    else if(Reply("Do you have a spare bed?","Ask for a bed")) { innPage=InnPage.Bed; return; }
                    if(!closed && Reply(join,action)) { Join(); return; }
                    if(closed && Reply("Is there anything to eat?","Food & work")) { innPage=InnPage.Kitchen; return; }
                    if(Reply("Could we talk for a while?")) { innPage=InnPage.Chat; return; }
                    RoomTargets(frame,tall,false);
                    break;
                case InnPage.Explore:
                    RoomTargets(frame,tall,true);
                    break;
                case InnPage.Chat:
                    EddaLine("Of course. Give me a moment to move the kettle. What’s on your mind?");
                    if(Reply(mystery)) Discover();
                    else if(festival && Reply("How does Lantern Night work?")) innPage=InnPage.Invitation;
                    else if(!festival && Reply("Who taught you the lantern song?")) innPage=InnPage.Song;
                    else if(Reply("Is there supper or work tonight?","Food & work")) innPage=InnPage.Kitchen;
                    break;
                case InnPage.Invitation:
                    EddaLine("Call Signe and Nils over. We’ll each sing a verse. Light the lantern that matches it.");
                    if(Reply("Let’s go out to the courtyard.",enabled:festival)) BeginLanternNight();
                    else if(Reply("Where did the song come from?")) innPage=InnPage.Song;
                    else if(Reply("I’ll stay inside for now.")) innPage=InnPage.Door;
                    break;
                case InnPage.Song:
                    EddaLine("Mother sang it on the walk home from the boats. I added the verse about honey.",2);
                    if(festival && Reply("How does Lantern Night work?")) innPage=InnPage.Invitation;
                    else if(Reply("Let’s talk about something else.")) innPage=InnPage.Door;
                    break;
                case InnPage.Mittens:
                    EddaLine("Tiny mittens, perhaps. When the wool cart comes, remind me to ask for a scrap of red.",2);
                    if(Reply("Who taught you the lantern song?")) innPage=InnPage.Song;
                    else if(Reply("Let’s talk about something else.")) innPage=InnPage.Door;
                    break;
                case InnPage.Stairs:
                    StairsStory();
                    break;
                case InnPage.Table:
                    TableReplies(frame,tall);
                    break;
                case InnPage.Company:
                    EddaLine("Pull up a chair. Who shall we make room for?");
                    if(Reply("Can I invite a neighbour?","Company")) { inviteIndex=0; innPage=InnPage.Guest; }
                    else if(Reply("Heard any rumours lately?","Rumours")) innPage=InnPage.Beacon;
                    else if(Reply("What’s the news over supper?","Tonight’s news & supper")) innPage=InnPage.News;
                    break;
                case InnPage.Bed:
                    EddaLine("The little room upstairs is free. The whole valley will sleep until morning.",2);
                    if(Reply($"I’ll sleep until {town.WakeHour:00}:00.",$"Sleep until {town.WakeHour:00}:00") && town.SleepAtInn())
                    {
                        CloseTrail();
                        if(Save()) Notice("Morning at the Lantern Inn");
                    }
                    else if(Reply("I’ll stay up a little longer.")) innPage=InnPage.Door;
                    break;
                case InnPage.Kitchen:
                    EddaLine($"{town.StewLeft} bowls left. You have {CoinCount(town.Purse)}. "+
                        (town.KitchenDay==town.Day ? "You’ve earned your pay today." : "Stay by the fire until you’re paid."));
                    string price=CoinCount(town.StewPrice);
                    if(Reply($"I’ll buy stew for {price}.","Stew · "+price,town.Purse>=town.StewPrice && town.StewLeft>0)) town.BuyStew(false);
                    else if(Reply("I’ll trade a grilled fish for stew.","Trade grilled fish",town.GrilledFish>0 && town.StewLeft>0)) town.BuyStew(true);
                    else if(Reply($"Cook · {(town.SlowWork ? 12 : 6)}s for {town.KitchenPay} coins",enabled:town.CanWorkKitchen && !paused)
                        && town.StartKitchen()) CloseTrail();
                    break;
                case InnPage.Edda:
                    HostReplies();
                    break;
            }
        }

        void RoomTargets(Rect frame,bool tall,bool explore)
        {
            bool Spot(float u,float v,string title,float wide=84)
            {
                float cx=Clamp(frame.x+frame.width*u,wide/2+6,W-wide/2-6);
                float cy=Clamp(frame.y+frame.height*v,96,explore ? H-32 : replies.y-(W>=700 ? 26 : 130));
                var rect=new Rect(cx-wide/2,cy-23,wide,46);
                if(explore)
                {
                    Outline(rect,FjordInk,Brass,20);
                    Label(rect.x,rect.y,wide,46,title,16,true,Cream);
                }
                return ActionAt(rect,title);
            }
            if(Spot(.08f,.38f,"Leave inn",88)) CloseJournal();
            else if(Spot(.74f,.31f,"Stairs",70)) innPage=InnPage.Bed;
            else if(Spot(.92f,.51f,"Hearth",76)) innPage=InnPage.Kitchen;
            else if(Spot(.5f,.43f,"Edda")) innPage=InnPage.Chat;
            else if(explore && Spot(.51f,tall ? .7f : .84f,"Table"))
            {
                if(town.DayTick<Town.NightTick && town.InvitedDay!=town.Day) ReadFrom(Letter.Edda,InnPage.Door);
                else innPage=town.AtTable ? InnPage.Table : InnPage.Door;
            }
        }

        void StairsStory()
        {
            if(town.StairsGiftDay==0)
            {
                EddaLine("Three taps, then my spoon goes missing. Gran would say we have a nisse. Shall we leave a gift from the inn?");
                var gift=Reply("A bowl of your porridge.") ? InnOffering.Porridge :
                    Reply("A smooth stone from the windowsill.") ? InnOffering.Pebble :
                    Reply("A piece of honey cake.") ? InnOffering.Cake : InnOffering.None;
                if(gift!=InnOffering.None && town.LeaveOffering(gift)) Save();
                return;
            }
            EddaLine(town.MusicBoxOpen ? "It winds a music box! A little man in a red cap turns to the tune of our lantern song." :
                town.LoftKeyDay==0 ? "It’s tucked under the bottom step. Let’s see what’s there in the morning." :
                town.Offering==InnOffering.Pebble ? "The stone came back polished, tied to a tiny key! I’ll try it in the loft tonight." :
                town.Offering==InnOffering.Cake ? "A trail of sticky crumbs led to a brass key. I’ll try it in the loft tonight." :
                "A clean bowl, my spoon and a tiny brass key! I’ll try it in the loft tonight.",2);
            if(town.MusicBoxOpen && Reply("What should we leave him next?")) innPage=InnPage.Mittens;
            else if(!town.MusicBoxOpen && Reply("Do you have a spare bed?")) innPage=InnPage.Bed;
            else if(Reply("Let’s talk about something else.")) innPage=InnPage.Door;
        }

        void HostReplies()
        {
            EddaLine(town.Welcome==InnWelcome.Supper ? "A hot bowl for one coin. Nobody walks away hungry now." :
                town.Welcome==InnWelcome.Wages ? "Four coins a shift. My helpers can finally save a little." :
                town.EddaFriend ? "You’ve been a good friend. Can I ask your advice about the kitchen?" :
                town.EddaDay==town.Day ? "Father grilled fish on a stick. I still love the crisp, smoky edges." :
                "That smell from the fire takes me right back to the riverbank.");
            if(town.EddaDay!=town.Day && Reply("What do you remember about the river?","Ask about the river")) town.AskEdda();
            else if(town.EddaFriend && town.Welcome==InnWelcome.Undecided && Reply("Tell me about your plans.","Listen to Edda’s plans"))
                innPage=InnPage.Welcome;
            else if(!town.EddaFriend && town.EddaDay==town.Day && Reply("I’ll give you a grilled fish.","Give a grilled fish",town.GrilledFish>0))
                town.OfferEddaFish();
            else if(replyRow<2 && Reply("Who taught you the lantern song?")) innPage=InnPage.Song;
            else if(Reply("Let’s go back to the table.")) innPage=InnPage.Table;
        }

        void TableReplies(Rect frame,bool tall)
        {
            EddaLine(town.CourtyardLit ? "Hear that? Nils is still humming our tune." :
                town.TaleDay==0 ? "What have you seen on the road, Runa?" : TaleReply(town.LastTale));
            var mat=Mat(frame,tall);
            float top=replies.y-(W>=700 ? 4 : 104);
            bool board=town.StonesLeft>0 && (W>=900 || mat.yMax<=top);
            if(board) DrawStones(mat);
            if(Button(W-194,12,82,"Edda",size:16)) { innPage=InnPage.Edda; return; }
            if(board && ActionAt(mat,"Stones on the mat",insetPress:false) ||
                Reply(town.StonesLeft==0 ? "Who won tonight’s game?" : "Shall we play Last Stone?","Play Last Stone"))
            {
                selectedStones=0;
                replyUntil=0;
                innPage=InnPage.Stones;
                return;
            }
            if(Reply(town.TaleDay==town.Day ? "Remember my story?" : "May I tell you a story?","Tell a story")) innPage=InnPage.Stories;
            else if(Reply("Who’s here? Any news or rumours?")) innPage=InnPage.Company;
            else if(ActionAt(new Rect(W*.35f,80,W*.3f,Max(0,Min(top,mat.y)-80)),"Talk to Edda",insetPress:false)) innPage=InnPage.Edda;
        }
    }
}
