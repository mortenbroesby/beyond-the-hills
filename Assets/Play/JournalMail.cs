using UnityEngine;
using UnityEngine.UIElements;

namespace Hills
{
    public sealed partial class ValleyGame
    {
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
            Label(x,y,width,42,text,size,true,primary ? Ink : hot ? Gold : Cream);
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
            float height=PhoneField ? 66 : 126;
            var bounds=new Rect(x,y,370,height);
            foreach(var zone in zones) if(zone.Overlaps(bounds)) return;
            HudPanel(x,y,370,height);
            if(PhoneField)
            {
                StoryFace(x+8,y+8,50,"Signe");
                var prior=alignment;
                alignment=TextAnchor.MiddleLeft;
                Label(x+68,y+8,136,26,"Signe’s letter",18,true,Gold,titleFont);
                Label(x+68,y+32,136,23,"A place at supper",15,true,Cream);
                alignment=prior;
                if(Button(SatinTarget(x+206,y+8,74,50),"Later",size:16)) town.AcknowledgeMail();
                else if(Button(SatinTarget(x+288,y+8,74,50),"Today",size:16)) OpenToday();
                return;
            }
            Panorama(Vista.Meadow,new Rect(x+10,y+11,96,104));
            StoryFace(x+16,y+21,84,"Signe");
            Label(x+112,y+7,246,30,"A letter from Signe",21,true,Gold,titleFont);
            Label(x+112,y+36,246,25,"A place at supper",16,true,Cream);
            if(Button(x+116,y+69,110,"Later",size:16,h:46)) town.AcknowledgeMail();
            else if(Button(x+234,y+69,124,"Today",true,size:16,h:46)) OpenToday();
        }

        void LetterHeading(float x,float y)
        {
            bool hall=reading==Letter.Village;
            Panorama(reading==Letter.Edda ? Vista.Inn : Vista.Meadow,new Rect(x+12,y,346,45));
            Box(new Rect(x+83,y+5,204,35),Binding,17);
            if(hall) ActionIcon(x+91,y+6,33,MarkArt.Hall);
            else StoryFace(x+87,y+2,41,reading.ToString());
            Label(x+128,y+4,150,36,hall ? "From the hall" : "From "+reading,19,true,Gold,titleFont);
        }

        bool SigneMissions => reading==Letter.Signe && town.SoloJourney;
        float MailHeight() => !Personal ? 242 : SigneMissions ? 398 : reading==Letter.Edda ? 346 : 298;
    }
}
