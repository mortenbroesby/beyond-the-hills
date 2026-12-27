using UnityEngine;
using UnityEngine.UIElements;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        sealed class MailFrame : VisualElement
        {
            public MailFrame() => AddToClassList("mail-frame");
        }

        sealed class MailPlate : VisualElement
        {
            public MailPlate() => AddToClassList("mail-plate");
        }

        bool MailButton(float x,float y,float width,string text,bool primary=false,bool enabled=true,bool quiet=false)
        {
            var bounds=new Rect(x,y,width,46);
            bool pressed=enabled && ActionAt(bounds,text);
            bool hot=enabled && bounds.Contains(pointer);
            var plate=Visual<MailPlate>(bounds);
            plate.EnableInClassList("honey",primary);
            plate.EnableInClassList("quiet",quiet);
            plate.style.opacity=enabled ? 1f : .52f;
            bool held=hot && Input.GetMouseButton(0);
            plate.style.unityBackgroundImageTintColor=held ? new Color(.86f,.86f,.86f) : Color.white;
            Label(x,y+(held && !reduced ? 1 : 0),width,42,text,16,true,primary ? Ink : hot ? Gold : Cream);
            return pressed;
        }

        bool journalVisible;

        void MailArrival()
        {
            if(!journalVisible || skyMenu || ShowingNotice || trailPage!=TrailPage.Walk ||
                town.KitchenTicks>0 || town.PersonalCast || atlas) return;
            int count=0;
            Letter first=default,second=default;
            for(var from=Letter.Edda;from<=Letter.Village;from++)
            {
                if(!town.NewLetter(from)) continue;
                if(count==0) first=from;
                if(count==1) second=from;
                count++;
            }
            if(count==0) return;

            // Reserve the strip only when the book is available and the space is clear.
            float x=W-382;
            var bounds=new Rect(x,72,370,60);
            foreach(var zone in zones) if(zone.Overlaps(bounds)) return;
            zones.Add(bounds);
            Box(new Rect(W-91,59,3,14),Brass,1);
            Outline(bounds,Ink,Brass,16);
            Label(x+8,78,180,24,count==1 ? "New letter" : $"{count} new letters",18,true,Gold);
            string senders=count==1 ? (first==Letter.Village ? "From the hall" : $"From {first}") : count==2 ? $"{first} and {second}" : $"{first} and {count-1} others";
            Label(x+8,102,180,21,senders,15,true,Cream);
            if(MailButton(x+191,80,89,count==1 ? "Read" : "Open",true))
            {
                ShowInnPage(InnPage.Inbox);
                town.AcknowledgeMail();
                if(count==1) ReadFrom(first,InnPage.Inbox);
            }
            else if(MailButton(x+285,80,76,"Later")) town.AcknowledgeMail();
        }

        void JournalPage(float x,float y)
        {
            bool cart=town.OpenMeadow;
            Label(x,y+12,370,34,"Runa’s journal",24,true,Cream);
            Rule(x+18,y+54,334);
            Label(x,y+62,370,24,"LETTERS",15,true,Gold);
            if(MailButton(x+14,y+94,168,MailLabel,town.UnreadLetters>0))
            {
                town.AcknowledgeMail();
                innPage=InnPage.Inbox;
            }
            if(MailButton(x+188,y+94,168,"Archive")) innPage=InnPage.Archive;
            Label(x,y+151,370,24,"ACTIVITIES",15,true,Gold);
            bool Activity(float left,float top,float width,string text,bool enabled=true) =>
                MailButton(left,top,width,text,enabled:enabled,quiet:true);
            if(!Personal)
            {
                Label(x+12,y+180,346,40,"Guide Runa to reply or start an activity.",16,true,Cream);
                if(MailButton(x+14,y+226,342,"Play as Runa"))
                {
                    ExecuteMap(MapCommand.Role,0);
                    if(Personal) ShowInnPage(InnPage.Journal);
                }
                if(cart && Activity(x+14,y+276,342,town.MarketOpen ? "Cart in town" : "Market days",town.MarketOpen))
                    innPage=InnPage.Market;
                return;
            }
            if(Activity(x+14,y+182,342,town.SupperShared ? "Mill story" : SupperLabel))
            {
                if(!town.SupperShared) ReadFrom(Letter.Signe,InnPage.Journal);
                else
                {
                    if(town.SoloJourney) Map(); else Open(Panel.PersonalMeals);
                    trailPage=TrailPage.Mill;
                }
            }
            if(Activity(x+14,y+232,342,LampLabel)) innPage=InnPage.Beacon;
            if(Activity(x+14,y+282,168,"Runa’s day")) innPage=InnPage.Care;
            if(Activity(x+188,y+282,168,"Last Stone")) ReadFrom(Letter.Edda,InnPage.Journal);
            if(cart && Activity(x+14,y+332,168,"Fish log")) innPage=InnPage.Angling;
            if(Activity(x+(cart ? 188 : 14),y+332,cart ? 168 : 342,"Explore rumours",
                enabled:!town.SettlersComing && !town.BuildingStop)) ReadRumour();
            if(cart && Activity(x+14,y+382,342,town.MarketOpen ? "Cart in town" : "Market days",town.MarketOpen))
                innPage=InnPage.Market;
        }

        float MailHeight()
        {
            if(innPage==InnPage.Journal) return Personal ? 506 : 400;
            if(innPage==InnPage.Read) return !Personal ? 242 : reading==Letter.Edda ? 346 : 298;
            int rows=0;
            for(var from=Letter.Edda;from<=Letter.Village;from++)
                if(InFolder(from)) rows++;
            return 156+50*Mathf.Max(2,rows);
        }

        bool InFolder(Letter from) => town.HasLetter(from) && town.Unread(from)==(innPage==InnPage.Inbox);

        void LetterList(float x,float y)
        {
            bool archive=innPage==InnPage.Archive;
            Label(x,y+12,370,32,archive ? "Archived letters" : "Unread letters",23,true,Cream);
            Label(x+12,y+46,346,26,archive ? "Read again whenever you like." : "Reading a letter doesn’t commit you.",15,true,Gold);
            int row=0;
            for(var from=Letter.Edda;from<=Letter.Village;from++)
            {
                if(!InFolder(from)) continue;
                string subject=from switch
                {
                    Letter.Edda => "Tonight at the Lantern",
                    Letter.Signe => "A place at supper",
                    Letter.Nils => "The first flour",
                    Letter.Marta => "The cart is ready",
                    _ => "Meet your neighbours"
                };
                if(MailButton(x+14,y+81+row++*50,342,from+" · "+subject))
                {
                    ReadFrom(from,innPage);
                    return;
                }
            }
            if(row==0) Label(x+16,y+84,338,70,archive ? "Letters you open will appear here." :
                "You’re caught up. Find past letters in Archive.",16,true,Cream);
        }
    }
}
