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
    }
}
