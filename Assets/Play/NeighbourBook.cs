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
            return (w.Timer>0 ? "With " : "Walking with ")+other.Name+" · "+BuildingName(town.Sites[w.SiteIndex].Kind);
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
                float distance=Vector2.Distance(point,world.WorkerPoint(i));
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
            float x=W-244,y=WalkingRow;
            string name=pickedNeighbour.Name;
            if(NearbyAction(x,y,146,name,"View","View "+name,2,index)) OpenNeighbour(index);
            else if(Button(x+151,y,83,"Cancel",size:16,h:54)) pickedNeighbour=null;
            return true;
        }

        void OpenNeighbour(int index)
        {
            bookIndex=index;
            outing=town.WalkOffer(town.Workers[index]);
            Open(Panel.Friends);
        }

        string Greeting(Worker w,Worker friend)
        {
            if(w.Talks>=2 && friend!=null && town.Meetings(w,friend)>=2)
                return "“Runa! When "+friend.Name+" comes by,\nlet’s make room for three.”";
            if(w.Talks>=2)
                return (w.Face%4) switch
                {
                    0 => "“There you are! I found a trail where\nthe pines grow right down to the bank.”",
                    1 => "“I saved you a seat. Tell me, Runa,\ndo you prefer the heel or the middle?”",
                    2 => "“I’ve been saving those offcuts, Runa.\nEnough for a little boat, I think.”",
                    _ => "“You came back! I’ve been meaning\nto show you where the mint grows.”"
                };
            return (w.Face%4) switch
            {
                0 => "“I get my bearings from the trees.\nMy favourite paths smell of pine.”",
                1 => "“I can tell when a loaf is done from\nacross the yard. Can you?”",
                2 => "“See the grain in that timber? I can’t\nput even the smallest offcuts on the fire.”",
                _ => "“I like a garden you can nibble at\non the way home. Peas, maybe.”"
            };
        }

        void NeighbourBook()
        {
            float x=(W-370)/2,y=(H-492)/2;
            HudPanel(x,y,370,492);
            var w=town.Workers[bookIndex];
            var friend=town.Closest(w);
            var memory=town.Memory(w,friend);
            bool here=town.CanGreet(w);
            bool spoken=w.TalkDay==town.Day;
            void Line(float top,float height,string text,int size=16,bool gold=false) =>
                Label(x+9,y+top,352,height,text,size,true,gold ? Gold : Cream);
            if(spoken)
                Speech(x,y+10,w.Name,Greeting(w,friend),world.ResidentPortrait(w.Face),height:110);
            else
            {
                Line(7,28,$"Neighbour book   ·   {bookIndex+1} of {town.Adults}",17,true);
                Portrait(bookIndex,x+20,y+44,70);
                Label(x+94,y+39,255,36,w.Name,23,true,Cream);
                Label(x+90,y+72,270,24,$"{town.Interest(w)} · {town.VisitHour(w):00}:00",16,true,Gold);
                Label(x+90,y+96,270,23,town.Companion(w) is Worker other ? CompanyLine(w,other) : w.Status,15,true,Cream);
            }

            Inset(new Rect(x+10,y+126,350,85),Walnut);
            if(friend==null)
            {
                Line(135,28,"Still getting to know the village",16,true);
                Line(163,39,"Free neighbours chat at the hall after supper.\nA walk together counts too.",15);
            }
            else
            {
                Portrait(town.Workers.IndexOf(friend),x+21,y+143,50);
                string bond=memory.Times==1 ? "Acquaintances" : memory.Times<4 ? "Friends" : "Close friends";
                Label(x+77,y+134,270,30,$"{friend.Name} · {bond}",17,true,Gold);
                Label(x+77,y+164,270,40,(memory.Times==1 ? "First meeting" : $"{memory.Times} days together")+
                    $"\nDay {memory.LastDay} · {BuildingName(memory.Place)}",15,true,Cream);
            }
            if(spoken) Line(215,51,$"{town.Interest(w)} · {town.VisitHour(w):00}:00   ·   {bookIndex+1} of {town.Adults}\n"+
                (town.Companion(w) is Worker companion ? CompanyLine(w,companion) : w.Status),15);
            else Line(215,51,(w.Talks==0 ? "You haven’t spoken yet" : $"Days talking with Runa · {w.Talks}")+
                (here ? "\nClose enough for a chat" : "\nMeet during a break or at the hall"),15);
            bool resting=w.Task==Work.Idle || w.Task==Work.Square || w.Task==Work.Visit && w.Timer>0;
            if(Button(x+10,y+270,172,"Follow "+w.Name,true,size:16))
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
            if(Button(x+10,y+378,350,"Suggest a walk",true,available,17) && town.InviteWalk(w))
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
