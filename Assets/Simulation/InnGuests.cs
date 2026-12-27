using System;
using System.Collections.Generic;

namespace Hills
{
    public partial class Worker
    {
        public int InnTalkDay, InnTalks;
        public bool ReturningFromInn;
    }

    public partial class Town
    {
        // The Lantern is independent. A visit with no village site walks to its own gate.
        public int InnGuestDay;
        public Worker InnGuest => Workers.Find(w=>w.Task==Work.Visit && w.SiteIndex==-1);
        public Worker SeatedGuest => InnGuest is Worker w && w.Timer>0 ? w : null;
        int InnGate => Cell(InnX,InnZ+1);

        int InnPause(int from)
        {
            int walk=from==InnGate ? 0 : Route(from,InnGate,null);
            int back=Route(InnGate,Cell(HomeX,HomeZ),null);
            if(walk<0 || back<0) return 0;
            return Math.Min(FullRest,NightTick-DayTick-walk-back-1);
        }

        public string InnInviteIssue(Worker w)
        {
            if(!WalkResident(w)) return "Wait for the village hall";
            if(!InnEvening) return "The Lantern opens at 18:00";
            if(InnGuest!=null || InnGuestDay==Day) return "The guest seat is taken tonight";
            if(!FreeForWalk(w,DispatchRoster())) return "Wait until "+w.Name+" is free at the hall";
            if(InnPause(Cell(HomeX,HomeZ))<ShortRest) return "No round trip fits before closing";
            return null;
        }

        public bool InviteToInn(Worker w)
        {
            if(InnInviteIssue(w)!=null) return false;
            BeginVisit(w,-1);
            return true;
        }

        // Run after work is assigned. Small crews can join Runa but never leave the hall empty.
        void StartInnVisit(WorkerScheduler scheduler)
        {
            if(!NeighboursOpen || !InnEvening || DayTick%40!=0 || InnGuestDay==Day || InnGuest!=null) return;
            int free=0;
            long waiting=0;
            for(int i=0;i<Adults;i++)
            {
                var w=Workers[i];
                if(!FreeForWalk(w,scheduler)) continue;
                free++;
                waiting|=1L<<w.Face;
            }
            if(free<(AtTable ? 2 : 3)) return;
            // Keep Erik's opening visits while the founders are the only pair.
            InviteToInn(Adults==2 ? Workers.Find(w=>w.Face==2) ?? NextVisitor(waiting,free) :
                NextVisitor(waiting,free));
        }

        void VisitInn(Worker w)
        {
            bool changed=w.Revision!=MapRevision;
            if(InnEvening && w.Timer>0)
            {
                if(changed)
                {
                    w.Timer=Math.Min(w.Timer,InnPause(InnGate));
                    w.Revision=MapRevision;
                }
                if(--w.Timer>0) return;
            }
            else if(InnEvening && (w.Steps>0 || !changed || InnPause(Cell((int)w.X,(int)w.Z))>=ShortRest))
            {
                if(Walk(w,InnX,InnZ+1))
                {
                    int pause=InnPause(InnGate);
                    if(pause>=ShortRest)
                    {
                        InnGuestDay=Day;
                        w.Timer=pause;
                        w.Status="At the Lantern Inn";
                        return;
                    }
                }
                else if(w.Steps>0 || w.Path.Count>0) return;
            }
            w.GoHome();
            w.Task=Work.StrollHome;
            w.ReturningFromInn=true;
            w.Status="Walking home from the Lantern";
        }

        public bool TalkToGuest()
        {
            var w=SeatedGuest;
            if(!AtTable || w==null || w.InnTalkDay==Day) return false;
            w.InnTalkDay=Day;
            w.InnTalks++;
            return true;
        }

        public string GuestReply
        {
            get
            {
                var w=SeatedGuest;
                if(w==null || w.InnTalkDay!=Day) return "";
                return ConversationWith(w);
            }
        }

        public bool ValidInnGuests()
        {
            if(InnGuestDay<0 || InnGuestDay>Day || InnGuestDay>0 && !NeighboursOpen ||
                InnGuestDay==Day && DayTick<DoorsOpen) return false;
            var guest=InnGuest;
            var evenings=new HashSet<int>();
            int talks=0;
            foreach(var w in Workers)
            {
                if(w.InnTalkDay<0 || w.InnTalkDay>InnGuestDay || w.InnTalkDay>VisitDay ||
                    w.InnTalks<0 || w.InnTalks>w.InnTalkDay || (w.InnTalkDay==0)!=(w.InnTalks==0) ||
                    w.InnTalks>Visits-talks) return false;
                if(w.InnTalks>0 && (w.Adventurer || !evenings.Add(w.InnTalkDay) ||
                    w.InnTalkDay==Day && guest!=null && guest!=w)) return false;
                talks+=w.InnTalks;
                if(w.Task!=Work.Visit || w.SiteIndex!=-1) continue;
                if(guest!=w || !NeighboursOpen || !InnEvening || w.Adventurer || w.Cargo!=Good.None ||
                    w.Timer<0 || w.Timer>FullRest || Controlled>=0 && Workers[Controlled]==w) return false;
                if(w.Timer>0)
                {
                    if(InnGuestDay!=Day || w.X!=InnX || w.Z!=InnZ+1 || w.Steps!=0) return false;
                }
                else if(InnGuestDay==Day || (w.Path.Count==0 ? w.X!=HomeX || w.Z!=HomeZ :
                    w.Path[w.Path.Count-1]!=InnGate)) return false;
            }
            return true;
        }
    }
}
