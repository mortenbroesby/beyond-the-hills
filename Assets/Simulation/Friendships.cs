using System;
using System.Collections.Generic;

namespace Hills
{
    [Serializable]
    public sealed class Friendship
    {
        public int First, Second, Times, LastDay, TogetherTicks, GateNumber;
        public Kind Place;
        public bool ByFire;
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
                !(w.Task==Work.Idle || w.Task is Work.Square or Work.Bonfire || w.Task==Work.Visit && w.Timer>0)) return false;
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
            if(w.Task==Work.Bonfire) return Workers.Find(other=>other!=w && other.Task==Work.Bonfire);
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

        void RememberCompany(Worker a,Worker b,Site gate)
        {
            var pair=Memory(a,b);
            if(pair==null)
            {
                pair=new Friendship { First=Math.Min(a.Face,b.Face),Second=Math.Max(a.Face,b.Face) };
                Friendships.Add(pair);
            }
            pair.Present=true;
            if(pair.LastDay==Day) return;
            // The public fire has no production site number. Zero still means no conversation.
            int number=gate?.Number ?? -1;
            if(pair.GateNumber!=number) pair.TogetherTicks=0;
            pair.GateNumber=number;
            if(++pair.TogetherTicks<ConversationTicks) return;
            pair.TogetherTicks=pair.GateNumber=0;
            pair.Times++;
            pair.LastDay=Day;
            pair.ByFire=gate==null;
            pair.Place=gate?.Kind ?? default;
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
                else if(w.Task==Work.Bonfire && w.X==BonfireX && w.Z==BonfireZ)
                {
                    if(first==null) first=w;
                    else { RememberCompany(first,w,null); first=null; }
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
                if(w.TalkDay<0 || w.TalkDay>Day || w.Talks<0 || w.Talks>w.TalkDay ||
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
                    p.TogetherTicks<0 || p.TogetherTicks>=ConversationTicks || p.GateNumber< -1 ||
                    (p.ByFire || p.GateNumber==-1) && !BonfireOpen || p.ByFire && p.Times==0 ||
                    p.GateNumber>LastSiteNumber ||
                    p.GateNumber>0 && !Sites.Exists(s=>s.Number==p.GateNumber && s.Complete && !s.Suspended) || (p.TogetherTicks==0)!=(p.GateNumber==0) ||
                    (p.TogetherTicks==0 ? p.Times==0 : p.LastDay==Day)) return false;
            }
            return true;
        }
    }
}
