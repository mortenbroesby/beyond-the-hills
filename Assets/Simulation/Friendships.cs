using System;
using System.Collections.Generic;

namespace Hills
{
    [Serializable]
    public sealed class Friendship
    {
        public int First, Second, Times, LastDay, TogetherTicks, GateNumber;
        public Kind Place;
        public const int Fire=-1, Square=-2, Lantern=-3;
        public int PublicPlace;
        public bool ByFire => PublicPlace==Fire;
        [NonSerialized] internal bool Present;
        public bool Includes(int face) => First==face || Second==face;
    }

    public partial class Worker
    {
        public int Talks, TalkDay;
    }

    public partial class Town
    {
        public List<Friendship> Friendships=new List<Friendship>();
        const int ConversationTicks=2*20;

        public Friendship Memory(Worker a,Worker b)
        {
            if(a==null || b==null || a==b) return null;
            foreach(var pair in Friendships)
                if(pair.Includes(a.Face) && pair.Includes(b.Face)) return pair;
            return null;
        }

        public int Meetings(Worker a,Worker b) => Memory(a,b)?.Times ?? 0;

        public Worker Closest(Worker w)
        {
            Friendship best=null;
            foreach(var pair in Friendships)
                if(pair.Includes(w.Face) && pair.Times>0 && (best==null || pair.Times>best.Times ||
                    pair.Times==best.Times && pair.LastDay>best.LastDay)) best=pair;
            if(best!=null)
                foreach(var other in Workers) if(other!=w && best.Includes(other.Face)) return other;
            return null;
        }

        public bool NeighboursOpen => FoundedVillage && HallReady;
        public bool CanGreet(Worker w)
        {
            if(!NeighboursOpen || !OnFoot || w==null || w.Adventurer || !Workers.Contains(w) ||
                w.TalkDay==Day || w.Steps!=0 || w.Cargo!=Good.None ||
                !(w.Task==Work.Idle || w.Task is Work.Square or Work.Bonfire or Work.Recreation || w.Task==Work.Visit && w.Timer>0)) return false;
            return BuildingDistanceSquared(Parent(Fine(w.X)),Parent(Fine(w.Z)))<=BuildingReachSquared;
        }

        public bool Greet(Worker w)
        {
            if(!CanGreet(w)) return false;
            w.TalkDay=Day;
            w.Talks++;
            return true;
        }

        public Worker Companion(Worker w)
        {
            if(!NeighboursOpen || w.Adventurer) return null;
            if(w.Task is Work.Bonfire or Work.Square or Work.Recreation) return Workers.Find(other=>other!=w && other.Task==w.Task);
            if(w.Task==Work.Visit && w.SiteIndex>0)
            {
                foreach(var other in Workers)
                    if(w!=other && other.Task==Work.Visit && w.SiteIndex==other.SiteIndex) return other;
            }
            if(w.Task==Work.Idle && DayTick>=SupperTick && DayTick<NightTick)
                foreach(var pair in Friendships)
                    if(pair.Present && pair.Includes(w.Face))
                        foreach(var other in Workers)
                            if(other!=w && other.Task==Work.Idle && pair.Includes(other.Face)) return other;
            return null;
        }

        void RememberCompany(Worker a,Worker b,Site gate,int publicPlace=0)
        {
            var pair=Memory(a,b);
            if(pair==null)
            {
                pair=new Friendship { First=Math.Min(a.Face,b.Face),Second=Math.Max(a.Face,b.Face) };
                Friendships.Add(pair);
            }
            pair.Present=true;
            if(pair.LastDay==Day) return;
            // Negative numbers identify public places without a production site.
            int number=gate?.Number ?? publicPlace;
            if(pair.GateNumber!=number) pair.TogetherTicks=0;
            pair.GateNumber=number;
            if(++pair.TogetherTicks<ConversationTicks) return;
            pair.TogetherTicks=pair.GateNumber=0;
            pair.Times++;
            pair.LastDay=Day;
            pair.PublicPlace=publicPlace;
            pair.Place=gate?.Kind ?? default;
            if(gate!=null && a.Task==Work.Visit && b.Task==Work.Visit)
            {
                RememberVisit(a,b,gate);
                RememberVisit(b,a,gate);
            }
        }

        // Two visitors may rest at a gate. After supper, idle neighbours can
        // talk in pairs at the hall without being reserved for a social task.
        void MeetNeighbours()
        {
            if(!NeighboursOpen) return;
            foreach(var pair in Friendships) pair.Present=false;
            bool supper=DayTick>=SupperTick && DayTick<NightTick;
            Worker first=null;
            for(int i=0;i<Adults;i++)
            {
                var w=Workers[(i+Day%Adults)%Adults];
                if(w.Steps!=0 || w.Cargo!=Good.None) continue;
                if(supper && w.Task==Work.Idle && w.X==HomeX && w.Z==HomeZ)
                {
                    if(first==null) first=w;
                    else { RememberCompany(first,w,Sites[0]); first=null; }
                }
                else if(w.Task==Work.Bonfire && w.X==BonfireX && w.Z==BonfireZ ||
                        w.Task==Work.Square && w.X==SquareX && w.Z==SquareZ ||
                        w.Task==Work.Recreation && w.X==w.PickupX && w.Z==w.PickupZ)
                {
                    if(first==null) { first=w; continue; }
                    if(first.Task!=w.Task || first.X!=w.X || first.Z!=w.Z) continue;
                    if(w.Task==Work.Bonfire) RememberCompany(first,w,null,Friendship.Fire);
                    else if(w.Task==Work.Square) RememberCompany(first,w,null,Friendship.Square);
                    else if(w.X==InnX && w.Z==InnZ+1) RememberCompany(first,w,null,Friendship.Lantern);
                    else
                    {
                        // A predicate capturing w would allocate for every adult on every step.
                        foreach(var venue in Sites)
                        {
                            if(venue.Kind is not (Kind.Tavern or Kind.Sauna) || venue.GateX!=w.X || venue.GateZ!=w.Z) continue;
                            RememberCompany(first,w,venue);
                            break;
                        }
                    }
                    first=null;
                }
                else if(w.Task==Work.Visit && w.SiteIndex>0 && w.Timer>0)
                {
                    var site=Sites[w.SiteIndex];
                    if(!site.Complete || site.Suspended || w.X!=site.GateX || w.Z!=site.GateZ) continue;
                    foreach(var other in Workers)
                        if(other.Face>w.Face && other.Task==Work.Visit && other.Timer>0 &&
                            other.SiteIndex==w.SiteIndex && other.Steps==0 && other.Cargo==Good.None &&
                            other.X==w.X && other.Z==w.Z)
                            RememberCompany(w,other,site);
                }
            }
            for(int i=Friendships.Count-1;i>=0;i--)
            {
                var pair=Friendships[i];
                if(pair.Present || pair.TogetherTicks==0) continue;
                pair.TogetherTicks=pair.GateNumber=0;
                if(pair.Times==0) Friendships.RemoveAt(i);
            }
        }

        void EndVisitAt(int number)
        {
            for(int i=Friendships.Count-1;i>=0;i--)
            {
                var pair=Friendships[i];
                if(pair.GateNumber!=number) continue;
                pair.GateNumber=pair.TogetherTicks=0;
                pair.Present=false;
                if(pair.Times==0) Friendships.RemoveAt(i);
            }
        }

        public bool ValidFriendships()
        {
            if(Friendships==null || Friendships.Count>Adults*(Adults-1)/2) return false;
            long faces=0;
            foreach(var w in Workers)
            {
                if(!ValidWish(w) || w.TalkDay<0 || w.TalkDay>Day || w.Talks<0 || w.Talks>w.TalkDay ||
                    (w.TalkDay==0)!=(w.Talks==0) || w.Talks>0 && (!NeighboursOpen || w.Adventurer)) return false;
                if(!w.Adventurer) faces|=1L<<w.Face;
            }
            if(!NeighboursOpen) return Friendships.Count==0;
            var seen=new HashSet<(int,int)>();
            foreach(var p in Friendships)
            {
                if(p==null || !InRoster(p.First) || !InRoster(p.Second) || p.First>=p.Second ||
                    (faces & (1L<<p.First))==0 || (faces & (1L<<p.Second))==0 ||
                    !seen.Add((p.First,p.Second)) || p.Times<0 || p.Times>p.LastDay || p.LastDay>Day ||
                    (p.Times==0)!=(p.LastDay==0) || !Enum.IsDefined(typeof(Kind),p.Place) ||
                    p.TogetherTicks<0 || p.TogetherTicks>=ConversationTicks || p.GateNumber<Friendship.Lantern ||
                    p.PublicPlace<Friendship.Lantern || p.PublicPlace>0 || p.PublicPlace!=0 && p.Times==0 ||
                    (p.ByFire || p.GateNumber==Friendship.Fire) && !BonfireOpen ||
                    (p.PublicPlace==Friendship.Square || p.GateNumber==Friendship.Square) && !SquareOpen ||
                    p.GateNumber>LastSiteNumber ||
                    p.GateNumber>0 && !Sites.Exists(s=>s.Number==p.GateNumber && s.Complete && !s.Suspended) || (p.TogetherTicks==0)!=(p.GateNumber==0) ||
                    (p.TogetherTicks==0 ? p.Times==0 : p.LastDay==Day)) return false;
            }
            return true;
        }
    }
}
