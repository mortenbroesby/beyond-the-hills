using System;

namespace Hills
{
    public partial class Town
    {
        public Worker GreetingPartner(Worker w)
        {
            if(w.Adventurer || w.Steps!=0 || w.Timer<=0 || w.Cargo!=Good.None) return null;
            if(w.Task==Work.Square)
            {
                if(!SquareOpen || Gathering || w.X!=SquareX || w.Z!=SquareZ) return null;
            }
            else
            {
                if(w.Task!=Work.Visit || w.SiteIndex<=0 || w.SiteIndex>=Sites.Count) return null;
                var home=Sites[w.SiteIndex];
                if(home.Kind!=Kind.Cottage || w.X!=home.GateX || w.Z!=home.GateZ) return null;
            }
            foreach(var other in Workers)
                if(other!=w && !other.Adventurer && other.Task==w.Task && other.Steps==0 &&
                    other.Timer>0 && other.Cargo==Good.None && other.X==w.X && other.Z==w.Z &&
                    (w.Task==Work.Square || w.SiteIndex==other.SiteIndex)) return other;
            return null;
        }

        // Read the shorter remaining stay so a late arrival shares the same beat.
        // Each three-second turn leaves both hands at rest before the next reply.
        public (float hand,float nod) GreetingPose(Worker w,Worker other)
        {
            int remaining=Math.Min(w.Timer,other.Timer);
            int turn=(remaining-1)/60;
            float tick=60-(remaining-turn*60)+(float)Fraction;
            bool speaking=(w.Face<other.Face)==((turn+Day)%2==0);
            float Pulse(float start,float length)
            {
                if(tick<=start || tick>=start+length) return 0;
                float s=MathF.Sin(MathF.PI*(tick-start)/length);
                return s*s;
            }
            return speaking ? (Pulse(6,28),0f) : (0f,Pulse(24,16));
        }
    }
}
