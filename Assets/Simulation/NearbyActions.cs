using System;
using System.Collections.Generic;

namespace Hills
{
    // A transient offer. Never store this on the town or track a subject by its list index.
    public readonly struct NearbyActionTarget : IEquatable<NearbyActionTarget>
    {
        readonly Worker owner;
        readonly (WoodOrder Species,int Logs) timber;
        public readonly int X,Z;
        public readonly Plot Tree;
        public readonly bool ToPack;
        public readonly string Issue;
        public bool IsFish => Tree==null;
        public bool Ready => owner!=null && Issue==null;

        internal NearbyActionTarget(Worker owner,int x,int z,Plot tree,bool toPack,string issue)
        {
            this.owner=owner;
            X=x;
            Z=z;
            Tree=tree;
            timber=tree==null ? default : (tree.Species,tree.Logs);
            ToPack=toPack;
            Issue=issue;
        }

        public bool Equals(NearbyActionTarget other) => owner==other.owner && Tree==other.Tree &&
            X==other.X && Z==other.Z && timber==other.timber && ToPack==other.ToPack && Issue==other.Issue;
        public override bool Equals(object obj) => obj is NearbyActionTarget other && Equals(other);
        public override int GetHashCode() => (owner,Tree,X,Z,timber,ToPack,Issue).GetHashCode();
        public static bool operator ==(NearbyActionTarget a,NearbyActionTarget b) => a.Equals(b);
        public static bool operator !=(NearbyActionTarget a,NearbyActionTarget b) => !a.Equals(b);
    }

    public partial class Town
    {
        Worker FreeRuna => OnFoot && !Independent && !HelpingVillage && !HeadingUnderground &&
            !SettlersComing && !FightingFish ? Workers[Controlled] : null;

        public NearbyActionTarget PreviewTree(Plot tree)
        {
            if(tree==null) return new NearbyActionTarget(null,0,0,null,true,"Choose a tree");
            int x=Parent(tree.GX),z=Parent(tree.GZ);
            var w=FreeRuna;
            string issue=w==null ? "Guide Runa first" :
                !Known(x,z) || TreeAt(x,z)!=tree ? "Choose a visible tree" :
                SpotIssue(tree.GX,tree.GZ,PlotKind.Fell);
            if(issue==null && w.Room(Good.Log)==0) issue="Pack full";
            if(issue==null && TravelTime(Parent(Fine(w.X)),Parent(Fine(w.Z)),x,z)<0) issue="No path to this tree";
            return new NearbyActionTarget(w,x,z,tree,true,issue);
        }

        public NearbyActionTarget PreviewBank(int x,int z)
        {
            var w=FreeRuna;
            string issue=w==null ? "Guide Runa first" : !FishingSpot(x,z) ? "Choose a dry fishing bank" : null;
            if(issue==null)
            {
                int a=Parent(Fine(w.X)),b=Parent(Fine(w.Z));
                if((x-a)*(x-a)+(z-b)*(z-b)>PersonalShoreRange*PersonalShoreRange) issue="Walk closer to this bank";
                else if(TravelTime(a,b,x,z)<0 || (!SoloJourney && TravelTime(x,z,HomeX,HomeZ)<0))
                    issue="No path to this bank";
            }
            return new NearbyActionTarget(w,x,z,null,SoloJourney,issue);
        }

        public NearbyActionTarget? BankByWater(int x,int z,Func<int,int,bool> visible=null) =>
            FreeRuna!=null && Known(x,z) && Water(x,z) ? LocalBank(x,z,true,visible) : null;

        // A stretch of shoreline is one choice. Water taps prefer the bank nearest
        // the tap, breaking ties towards Runa. Never search the entire travel radius.
        NearbyActionTarget? LocalBank(int x,int z,bool waterTap,Func<int,int,bool> visible)
        {
            int radius=waterTap ? HalfWidth(z)+2 : 3;
            NearbyActionTarget? best=null;
            float bestDistance=float.MaxValue, bestWalk=float.MaxValue;
            for(int j=z-radius;j<=z+radius;j++)
            for(int i=x-radius;i<=x+radius;i++)
            {
                float walk=BuildingDistanceSquared(i,j);
                float distance=waterTap ? (i-x)*(i-x)+(j-z)*(j-z) : walk;
                if(distance>(waterTap ? radius*radius : BuildingReachSquared) ||
                    !Known(i,j) || Water(i,j) || (RiverDistance(i,j)!=1 && SeaDistance(i,j)!=1) ||
                    AcrossRiver(i,j) || (visible!=null && !visible(i,j))) continue;
                bool nearer=distance<bestDistance || (distance==bestDistance && walk<bestWalk);
                if(!nearer && best?.Ready==true) continue;
                var candidate=PreviewBank(i,j);
                if(!candidate.Ready && (waterTap || !nearer || best?.Ready==true)) continue;
                best=candidate;
                bestDistance=distance;
                bestWalk=walk;
            }
            return best;
        }

        public void NearbyActions(List<NearbyActionTarget> result,Func<int,int,bool> visible=null)
        {
            result.Clear();
            var w=FreeRuna;
            if(w==null) return;
            void Offer(NearbyActionTarget candidate)
            {
                // A blocker explains recovery only when nothing here can be done.
                if(result.Count>0 && candidate.Ready!=result[0].Ready)
                {
                    if(!candidate.Ready) return;
                    result.Clear();
                }
                result.Add(candidate);
            }
            foreach(var tree in Trees)
            {
                int x=Parent(tree.GX),z=Parent(tree.GZ);
                if(BuildingDistanceSquared(x,z)<=BuildingReachSquared && Known(x,z) &&
                    (visible==null || visible(x,z))) Offer(PreviewTree(tree));
            }
            var bank=LocalBank(Parent(Fine(w.X)),Parent(Fine(w.Z)),false,visible);
            if(bank.HasValue) Offer(bank.Value);
        }

        public string StartNearbyAction(NearbyActionTarget target,bool explicitSelection,Func<int,int,bool> visible=null)
        {
            const string changed="Choose again";
            if(!target.Ready) return target.Issue ?? changed;
            if(visible!=null && !visible(target.X,target.Z)) return changed;
            var current=target.IsFish ? PreviewBank(target.X,target.Z) : PreviewTree(target.Tree);
            if(current!=target) return current.Issue ?? changed;
            if(!explicitSelection)
            {
                var options=new List<NearbyActionTarget>();
                NearbyActions(options,visible);
                if(options.Count!=1 || options[0]!=target) return changed;
            }
            if(!target.IsFish) return Tend(target.Tree.GX,target.Tree.GZ,PlotKind.Fell,true);
            BeginShoreCast(Workers[Controlled],target.X,target.Z);
            return "";
        }
    }
}
