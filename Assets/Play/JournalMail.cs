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
            // Signe writes once. Later deliveries update the book badge quietly.
            if(!town.NewLetter(Letter.Signe)) return;

            // Reserve the strip only when the book is available and the space is clear.
            float x=W-382;
            float y=roleKey==null ? 72 : BelowRole(x+370);
            var bounds=new Rect(x,y,370,126);
            foreach(var zone in zones) if(zone.Overlaps(bounds)) return;
            zones.Add(bounds);
            Box(new Rect(W-91,y-6,3,7),Brass,1);
            if(!journalArt) journalArt=Resources.Load<Texture2D>("JournalArt");
            JournalPaper(bounds);
            StoryFace(x+12,y+15,88,"Signe");
            Label(x+96,y+10,260,32,"A letter from Signe",22,true,Pen,titleFont);
            Label(x+98,y+42,258,25,"A place at supper",17,true,Sepia,titleFont);
            if(MailButton(x+107,y+70,111,"Later",false)) town.AcknowledgeMail();
            else if(MailButton(x+226,y+70,130,"Today",true)) OpenToday();
        }

        bool SigneMissions => reading==Letter.Signe && town.SoloJourney;
        float MailHeight() => !Personal ? 242 : SigneMissions ? 398 : reading==Letter.Edda ? 346 : 298;
    }
}
