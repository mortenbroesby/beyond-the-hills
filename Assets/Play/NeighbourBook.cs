using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        int bookIndex;
        (Worker Friend,Site Place,string Issue) outing;
        string CompanyLine(Worker w,Worker other)
        {
            if(w.Task==Work.Idle) return "Chatting with "+other.Name;
            if(w.Task==Work.Visit)
            {
                var site=town.Sites[w.SiteIndex];
                string destination=site==town.HomeOf(w) ? SiteName(site) : BuildingName(site.Kind);
                return (w.Timer>0 ? "With " : "Walking with ")+other.Name+" · "+destination;
            }
            var (x,z,place)=w.Task switch {
                Work.Bonfire=>(town.BonfireX,town.BonfireZ,"Bonfire"),
                Work.Square=>(town.SquareX,town.SquareZ,"Square"),
                _=>(w.PickupX,w.PickupZ,w.PickupX==town.InnX && w.PickupZ==town.InnZ+1 ? "Lantern Inn" : "Tavern")
            };
            bool arrived=w.Steps==0 && w.X==x && w.Z==z;
            return (arrived ? "With " : "Walking with ")+other.Name+" · "+place;
        }

        Worker pickedNeighbour;

        bool PickNeighbour(Vector2 point)
        {
            if(paused || !town.NeighboursOpen || !town.GuidingHero || !town.CanArrangePack) return false;
            float radius=Mathf.Max(12*scale,Screen.height*.18f/world.Size);
            for(int i=0;i<town.Adults;i++)
            {
                var person=town.Workers[i];
                if(person.Adventurer || person.Task==Work.Sleeping ||
                    !town.Known(Town.Parent(Town.Fine(person.X)),Town.Parent(Town.Fine(person.Z)))) continue;
                float distance=world.WorkerDistance(i,point);
                if(distance>=radius) continue;
                radius=distance;
                pickedNeighbour=person;
            }
            if(pickedNeighbour==null) return false;
            neighbourPage=-1;
            choosingWork=false;
            return true;
        }

        bool NeighbourChoice()
        {
            if(pickedNeighbour==null) return false;
            int index=town.Workers.IndexOf(pickedNeighbour);
            if(index<0 || !town.CanArrangePack || pickedNeighbour.Task==Work.Sleeping ||
                !town.GuidingHero || !town.NeighboursOpen)
            { pickedNeighbour=null; return false; }
            float x=MeadowControls ? DockLeft : W-244,y=WalkingRow;
            float width=MeadowControls ? DockWidth-90 : 146,height=54;
            if(MeadowControls)
            {
                stackedWork=true;
                if(PhoneField)
                {
                    HudPanel(DockLeft,H-150,DockWidth,70);
                    var row=FieldRow(DockLeft,H-150,DockWidth);
                    x=row.x;
                    y=row.y;
                    height=row.height;
                    width=row.width-4-83;
                }
                else KitFrame();
            }
            string name=pickedNeighbour.Name;
            var hit=new Rect(x,y,width,height);
            ActionPlate(hit,hit.Contains(pointer));
            Portrait(index,x+(PhoneField ? 7 : 4),y+(PhoneField ? 5 : 4),46);
            Label(x+51,y+1,width-54,29,name,17,true,Gold,titleFont);
            Label(x+51,y+27,width-54,24,"View",15,true,Cream);
            if(ActionAt(hit,"View "+name)) OpenNeighbour(index);
            else if(Button(hit.xMax+(PhoneField ? 4 : 5),y,83,"Cancel",size:16,h:height)) pickedNeighbour=null;
            return true;
        }

        void OpenNeighbour(int index)
        {
            bookIndex=index;
            outing=town.WalkOffer(town.Workers[index]);
            Open(Panel.Friends);
        }

        string BondLabel(Worker resident,Worker friend,int meetings)
        {
            if(meetings>1) return meetings<4 ? "Friends" : "Close friends";
            return town.HomeOf(resident) is Site home && home==town.HomeOf(friend) ? "Housemates" : "Acquaintances";
        }

        void NeighbourBook()
        {
            float height=Mathf.Min(H-16,680),x=(W-370)/2,top=(H-height)/2;
            HudPanel(x,top,370,height);
            var w=town.Workers[bookIndex];
            var friend=town.Closest(w);
            var memory=town.Memory(w,friend);
            bool here=town.CanGreet(w);
            bool spoken=w.TalkDay==town.Day;
            float y=top+height-492;
            void Line(float offset,float h,string text,int size=16,bool gold=false) =>
                Label(x+9,y+offset,352,h,text,size,true,gold ? Gold : Cream);
            float banner=height-458;
            Panorama(Vista.Inn,new Rect(x+10,top+10,350,banner));
            float size=Mathf.Min(148,banner+14);
            StoryFace(x+185-size/2,top+banner+17-size,size,w.Name,w.Face);
            Line(52,30,w.Name,23);
            if(!journalArt) journalArt=Resources.Load<Texture2D>("JournalArt");
            var message=new Rect(x+10,y+84,350,spoken ? 76 : 58);
            JournalPaper(message);
            string words=spoken ? town.ConversationWith(w).Trim('“','”').Replace("\n"," ") : town.Wish(w);
            Label(x+22,message.y+4,326,message.height-8,spoken ? "“"+words+"”" : words,16,true,Pen);
            string home=town.Housemate(w) is string mate ? "Lives with "+mate : null;
            string company=town.Companion(w) is Worker other ? CompanyLine(w,other) : home ?? w.Status;
            var trip=DeliveryLines(w);
            Line(spoken ? 160 : 142,38,trip.HasValue ? trip.Value.action+"\n"+trip.Value.route :
                $"{town.Interest(w)} · {town.VisitHour(w):00}:00   ·   {bookIndex+1} of {town.Adults}\n"+company,14);
            if(!spoken) Line(180,20,$"Talks {w.Talks} · "+(here ? "Close enough for a chat" : "Meet during a break or at the hall"),14,true);
            if(friend==null)
            {
                ValleyItem(3,3,x+22,y+207,50);
                Label(x+78,y+201,276,62,"Still getting to know the village\nNeighbours chat after supper or on walks.",15,true,Cream);
            }
            else
            {
                StoryFace(x+21,y+207,50,friend.Name,friend.Face);
                string bond=BondLabel(w,friend,memory.Times);
                Label(x+77,y+201,276,23,$"{friend.Name} · {bond}",16,true,Gold);
                Label(x+77,y+224,276,39,(memory.Times==1 ? "First meeting" : $"{memory.Times} days together")+
                    $"\nDay {memory.LastDay} · {(memory.ByFire ? "Bonfire" : memory.PublicPlace==Friendship.Square ? "Square" : memory.PublicPlace==Friendship.Lantern ? "Lantern Inn" : BuildingName(memory.Place))}",15,true,Cream);
            }
            bool resting=w.Task==Work.Idle || w.Task is Work.Square or Work.Bonfire or Work.Recreation || w.Task==Work.Visit && w.Timer>0;
            if(Button(x+10,y+270,172,"Follow "+w.Name,false,size:16))
            {
                SelectWorker(bookIndex);
                zoom=PersonalZoom;
                return;
            }
            if(Button(x+188,y+270,172,spoken ? "Spoke today" : here ? "Say hello" : "Walk over",
                here,!spoken && (here || Personal && town.CanArrangePack && resting),16))
            {
                if(here) town.Greet(w);
                else
                {
                    Deselect();
                    WalkFromLetter(Town.Parent(Town.Fine(w.X)),Town.Parent(Town.Fine(w.Z)));
                    return;
                }
            }

            bool available=outing.Issue==null;
            Line(319,56,available ?
                $"With {outing.Friend.Name} · {BuildingName(outing.Place.Kind)}\nBoth take a break from work." :
                outing.Issue,16,available);
            if(Button(x+10,y+378,350,"Suggest a walk",spoken || !here,available,17) && town.InviteWalk(w))
            {
                SelectWorker(bookIndex);
                zoom=PersonalZoom;
                return;
            }
            if(Button(x+10,y+435,110,"Previous",size:15))
                OpenNeighbour((bookIndex+town.Adults-1)%town.Adults);
            if(Button(x+130,y+435,110,"Close",size:15)) Map();
            if(Button(x+250,y+435,110,"Next",size:15))
                OpenNeighbour((bookIndex+1)%town.Adults);
        }
    }
}
