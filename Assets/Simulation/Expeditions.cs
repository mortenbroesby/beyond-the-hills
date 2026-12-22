namespace Hills
{
    public readonly struct Landmark
    {
        public readonly int X,Z;
        public readonly string Name, Rumour, Reward;
        public readonly Good Price;
        public Landmark(int x,int z,string name,string rumour,Good price,string reward)
        {
            X=x; Z=z; Name=name; Rumour=rumour; Price=price; Reward=reward;
        }
    }

    public partial class Town
    {
        public static readonly Landmark[] Places={
            new Landmark(-17,5,"Slate ridge","Cliffs in the west",Good.None,"1 stone"),
            new Landmark(16,-9,"Whispering grove","Singing trees",Good.Bread,"+1 plank on 3 mill loads"),
            new Landmark(27,14,"Iron tor","Rust-red peaks",Good.Biscuit,"2 ore")
        };
        // A visible landmark is only a lead. Notes arrive with the first find from across the river.
        public int RiverSource=-1;
        public bool BeyondRiver(int id) => (uint)id<Places.Length && FarBank(Places[id].X,Places[id].Z);
        public int RiverDestination
        {
            get
            {
                int first=-1;
                for(int i=0;i<Places.Length;i++)
                {
                    if(!BeyondRiver(i)) continue;
                    if(BlockedJourney(i)=="") return i;
                    if(first<0) first=i;
                }
                return first;
            }
        }

        public int Destination=-1, Slate=3, IronSeams=3, MillGifts;
        public bool FindInTransit;
        public static bool Travelling(Worker w) => w.Task==Work.Explore || w.Task==Work.Homeward;
        public Worker Hero => Workers.Find(Travelling);
        public bool Eligible(Worker w) => (w.Task==Work.Idle || w.Task==Work.Standby) && w.Cargo==Good.None &&
            (Steward<0 || Workers[Steward]!=w);

        public string BlockedJourney(int id)
        {
            if(Destination!=-1) return "A scout is away";
            if(id==0 && Slate==0 || id==2 && IronSeams==0) return "Deposit exhausted";
            if(id==1 && MillGifts>0) return "Blessed mill loads left · "+MillGifts;
            if(AcrossRiver(Places[id].X,Places[id].Z)) return "Build a bridge first";
            Good price=Places[id].Price;
            if(price!=Good.None && Available(price)==0)
                return price==Good.Bread ? "Bake bread first" : "Bake biscuits first";
            return "";
        }

        public bool SendHero(int index,int id)
        {
            if(index<0 || index>=Workers.Count || id<0 || id>=Places.Length ||
                !Eligible(Workers[index]) || BlockedJourney(id)!="") return false;
            var w=Workers[index];
            var place=Places[id];
            if(place.Price!=Good.None && !Take(place.Price,1)) return false;
            Destination=id;
            w.Task=Work.Explore;
            w.Cargo=place.Price;
            w.Status="Scouting · "+(Known(place.X,place.Z) ? place.Name : place.Rumour);
            w.Revision=-1;
            return true;
        }

        public bool RecallHero()
        {
            var w=Hero;
            if(w==null || w.Task!=Work.Explore) return false;
            w.Task=Work.Homeward;
            w.Revision=-1;
            w.Status="Recalled to hall";
            return true;
        }

        void ExploreValley(Worker w)
        {
            var place=Places[Destination];
            if(!Walk(w,place.X,place.Z)) return;
            if(Destination==0) Slate--;
            if(Destination==2) IronSeams--;
            if(w.Cargo!=Good.None) Today.Consume(w.Cargo);
            if(Destination==0) Today.Produce(Good.Stone);
            w.Cargo=Destination==0 ? Good.Stone : Good.None;
            FindInTransit=true;
            w.Task=Work.Homeward;
            w.Revision=-1;
            w.Status=Destination==1 ? "Bringing mill magic" : "Bringing "+place.Reward;
        }

        // Ordinary cargo (stone or a recalled provision) uses the common handoff.
        void DeliverFind()
        {
            if(FindInTransit && RiverSource<0 && BeyondRiver(Destination)) RiverSource=Destination;
            if(FindInTransit && Destination==1) MillGifts=3;
            if(FindInTransit && Destination==2) Ore+=2;
            FindInTransit=false;
            Destination=-1;
        }

        public bool ValidJourney()
        {
            if(Slate<0 || Slate>3 || IronSeams<0 || IronSeams>3 || MillGifts<0 || MillGifts>3) return false;
            var w=Hero;
            if(w==null) return Destination==-1 && !FindInTransit;
            if(Destination<0 || Destination>=Places.Length || Workers.FindLast(Travelling)!=w ||
                w.SiteIndex!=-1 || (Steward>=0 && Workers[Steward]==w) ||
                (Controlled>=0 && Workers[Controlled]==w && w.Task==Work.Explore) ||
                (Destination==1 && MillGifts!=0)) return false;
            var place=Places[Destination];
            int seams=Destination==0 ? Slate : IronSeams;
            if(!FindInTransit) return w.Cargo==place.Price && (Destination==1 || seams>0);
            return w.Task==Work.Homeward && Known(place.X,place.Z) &&
                (Destination==1 || seams<3) && w.Cargo==(Destination==0 ? Good.Stone : Good.None);
        }
    }
}
