using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        void TrailBook(float x,float y,string title,string subtitle)
        {
            if(!journalArt) journalArt=Resources.Load<Texture2D>("JournalArt");
            Outline(new Rect(x,y,366,520),Binding,JournalBrass,20,2);
            Label(x,y+9,366,40,title,26,true,Cream,titleFont);
            Label(x,y+48,366,24,subtitle,15,true,Gold);
            JournalPaper(new Rect(x+10,y+82,346,363));
        }

        bool QuestRow(float x,float y,string speaker,string title,string detail)
        {
            var r=new Rect(x+16,y,334,84);
            if(r.Contains(pointer)) Box(r,new Color(.6f,.37f,.12f,.1f),12);
            StoryFace(x+24,y+12,58,speaker);
            var prior=alignment;
            alignment=TextAnchor.MiddleLeft;
            Label(x+94,y+6,248,29,title,18,true,Pen,titleFont);
            Label(x+94,y+34,248,44,detail,15,false,Sepia);
            alignment=prior;
            Rule(x+28,y+83,310);
            return ActionAt(r,title);
        }

        string SupperStep=>town.SupperShared ? "Supper shared · Ask about the mill" :
            town.GrilledFish>0 ? "Take the fish to Signe\nat the trading post" :
            town.PersonalFish==0 ? "Catch a trout at the river" :
            town.HasStop ? "Grill your catch at camp" :
            town.Timber>0 ? "Place a fire or shelter" : "Cut a fir for the fire";

        // A handwritten enclosure points to a true landmark on this seed.
        // Never reveal terrain or send Runa across unexplored ground.
        void Enclosure()
        {
            float x=(W-366)/2,y=(H-520)/2;
            Secret next=!town.CabinSearched ? Secret.Cabin : !town.TreasureTaken ? Secret.Chest : Secret.Ruins;
            var clue=town.SecretAt(next);
            var arrival=town.Workers[town.Player];
            string title=next==Secret.Cabin ? "An empty cabin" : next==Secret.Chest ? "The missing chest" : "The old stone arch";
            string note=next==Secret.Cabin ? "I found a key in the flour bin.\nWho left the cabin in such a hurry?" :
                next==Secret.Chest ? "A chest went missing in the flood.\nLook where I marked the bank." :
                "They say there’s bread under the arch.\nWould you look a little deeper?";
            TrailBook(x,y,title,"A folded sketch in Signe’s letter");
            Label(x+14,y+99,338,62,note,16,true,Pen);
            Vector2 start=new Vector2(arrival.X,arrival.Z),end=new Vector2(clue.X,clue.Z);
            var delta=end-start;
            float scale=Mathf.Min(185/Mathf.Max(1,Mathf.Abs(delta.x)),103/Mathf.Max(1,Mathf.Abs(delta.y)));
            var centre=new Vector2(x+183,y+266);
            var from=centre-delta*scale*.5f;
            var to=centre+delta*scale*.5f;
            Outline(new Rect(x+24,y+167,318,198),new Color(.65f,.4f,.1f,.08f),JournalBrass,12);
            for(int i=1;i<17;i++)
            {
                var dot=Vector2.Lerp(from,to,i/17f);
                Box(new Rect(dot.x-2,dot.y-2,4,4),Sepia,2);
            }
            if(delta.sqrMagnitude>4)
            {
                StoryFace(from.x-22,from.y-22,44,"Runa");
                Label(from.x-44,from.y+20,88,22,"You",14,true,Pen);
            }
            ActionIcon(to.x-20,to.y-20,40,next==Secret.Cabin ? MarkArt.Home : next==Secret.Chest ? MarkArt.Chest : MarkArt.Door);
            Label(to.x-40,to.y+19,80,22,"Here",14,true,Pen);
            string way=Mathf.Abs(delta.x)<2 ? "" : delta.x<0 ? "west" : "east";
            if(Mathf.Abs(delta.y)>=2) way=(delta.y<0 ? "north" : "south")+way;
            Label(x+16,y+373,334,57,town.ClaimedSecret(next) ? "Explored · Keep the sketch" :
                way=="" ? "Look nearby" : "Look "+way+" of Runa\nA bearing, not a walking path",16,true,Sepia);
            if(MailButton(x+16,y+458,164,"Back to letter")) Back();
            else if(MailButton(x+188,y+458,162,"Explore",true)) CloseTrail();
        }

        void Missions()
        {
            float x=(W-366)/2,y=(H-520)/2;
            TrailBook(x,y,"River stories","Choose a mission or take your time");
            bool ready=town.CanArrangePack && !town.BuildingStop && !town.InvitationSent;
            if(QuestRow(x,y+89,"Signe","A traveller’s supper",SupperStep))
            {
                if(town.Unread(Letter.Signe)) { OpenToday(); ReadFrom(Letter.Signe,InnPage.Journal); }
                else if(town.SupperShared) { CloseTrail(); trailPage=TrailPage.Mill; }
                else if(town.GrilledFish>0) { OpenToday(); ReadFrom(Letter.Signe,InnPage.Journal); }
                else if(town.PersonalFish==0) { CloseTrail(); trailPage=TrailPage.Gather; }
                else if(town.AtFire) { CloseTrail(); trailPage=TrailPage.Cook; }
                else OpenToday();
                return;
            }
            if(QuestRow(x,y+175,"Runa","A place of my own",town.Sites.Count>0 ? "Shelter built · Visit camp" :
                town.TemporaryFire ? "Visit camp to add a shelter" : "Choose a site for a shelter\nYou’ll need one log"))
            {
                CloseTrail();
                trailPage=TrailPage.Camp;
                return;
            }
            string step=town.Mill switch
            {
                MillStage.Quiet=>town.SupperShared ? "Get Signe’s letter for Nils" : "Ask Signe after supper",
                MillStage.Letter=>"Take the letter to Nils",
                MillStage.Search=>"Find the missing hub",
                MillStage.Hub=>"Bring the hub and one log",
                _=>"The wheel turns again"
            };
            if(QuestRow(x,y+261,"Nils","The silent wheel",step))
            {
                CloseTrail();
                trailPage=TrailPage.Mill;
                return;
            }
            if(QuestRow(x,y+347,"Edda","Lantern Night",town.VisitDay==town.Day ? "You joined tonight" :
                town.DayTick>=Town.NightTick ? "Visit tomorrow evening" :
                town.InvitedDay==town.Day ? "Seat reserved · 18:00–22:00" : "Light the inn with Edda\n18:00–22:00 at the inn"))
            {
                OpenToday();
                ReadFrom(Letter.Edda,InnPage.Journal);
                return;
            }
            if(MailButton(x+14,y+458,124,"Back")) Map();
            else if(MailButton(x+146,y+458,206,"Go fishing",true,ready))
            {
                CloseTrail();
                if(!town.FishFromShore()) Notice("Walk closer to a riverbank");
            }
        }
    }
}
