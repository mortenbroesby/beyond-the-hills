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

        bool MailButton(float x,float y,float width,string text,bool primary=false,bool enabled=true,int size=16)
        {
            var bounds=new Rect(x,y,width,46);
            bool pressed=enabled && ActionAt(bounds,text);
            bool hot=enabled && bounds.Contains(pointer);
            var plate=Visual<MailPlate>(bounds);
            plate.EnableInClassList("honey",primary);
            plate.style.opacity=enabled ? 1f : .52f;
            bool held=hot && Input.GetMouseButton(0);
            plate.style.unityBackgroundImageTintColor=held ? new Color(.86f,.86f,.86f) : Color.white;
            Label(x,y+(held && !reduced ? 1 : 0),width,42,text,size,true,primary ? Ink : hot ? Gold : Cream);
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

        float MailHeight() => !Personal ? 242 : reading==Letter.Edda ? 346 : 298;
    }
}
