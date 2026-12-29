using System;
using System.Collections.Generic;

namespace Hills
{
    // A transient offer. Never store this on the town or track a subject by its list index.
    public readonly struct NearbyActionTarget : IEquatable<NearbyActionTarget>
    {
        readonly Worker owner;
        readonly (WoodOrder Species,int Logs) timber;
        readonly (int GX,int GZ,Crop Crop,bool Communal,bool Tended) harvest;
        public readonly int X,Z;
        public readonly Plot CropPlot;
        public readonly WildFind Patch;
        public readonly Plot Tree;
        public readonly bool ToPack;
        public readonly string Issue;
        public bool IsFish => Tree==null && CropPlot==null && Patch==null;
        public bool Ready => owner!=null && Issue==null;

        internal NearbyActionTarget(Worker owner,int x,int z,Plot tree,bool toPack,string issue,
            Plot crop=null,WildFind patch=null)
        {
            this.owner=owner;
            X=x;
            Z=z;
            Tree=tree;
            timber=tree==null ? default : (tree.Species,tree.Logs);
            CropPlot=crop;
            Patch=patch;
            harvest=crop==null ? default : (crop.GX,crop.GZ,crop.Crop,crop.Communal,crop.Tended);
            ToPack=toPack;
            Issue=issue;
        }

        public bool Equals(NearbyActionTarget other) => owner==other.owner && Tree==other.Tree &&
            CropPlot==other.CropPlot && Patch==other.Patch && harvest==other.harvest &&
            X==other.X && Z==other.Z && timber==other.timber && ToPack==other.ToPack && Issue==other.Issue;
        public override bool Equals(object obj) => obj is NearbyActionTarget other && Equals(other);
        public override int GetHashCode() => (owner,Tree,CropPlot,Patch,X,Z,timber,harvest,ToPack,Issue).GetHashCode();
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

        // The garden is available after founding. As in the manual garden,
        // harvests travel home and wild seed goes to the common seed stocks.
        public NearbyActionTarget PreviewCrop(Plot crop) => PreviewGarden(crop,null);
        public NearbyActionTarget PreviewPatch(WildFind patch) => PreviewGarden(null,patch);

        NearbyActionTarget PreviewGarden(Plot crop,WildFind patch)
        {
            if(crop==null && patch==null) return new NearbyActionTarget(null,0,0,null,false,"Choose a crop or seeds");
            int gx=crop?.GX ?? Fine(patch.X),gz=crop?.GZ ?? Fine(patch.Z);
            int x=Parent(gx),z=Parent(gz);
            var w=FreeRuna;
            string issue=!FoundedVillage ? "Found a village first" : w==null ? "Guide Runa first" :
                crop!=null && PlotAt(gx,gz)!=crop ? "Choose a visible crop" :
                patch!=null && FindAt(x,z)!=patch ? "Choose a wild seed patch" :
                SpotIssue(gx,gz,crop!=null ? PlotKind.Harvest : PlotKind.Gather);
            if(issue==null && (TravelTime(Parent(Fine(w.X)),Parent(Fine(w.Z)),x,z)<0 ||
                (crop!=null && TravelTime(x,z,HomeX,HomeZ)<0))) issue="No path to gather here";
            return new NearbyActionTarget(w,x,z,null,false,issue,crop,patch);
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
            bool InView(int x,int z) => BuildingDistanceSquared(x,z)<=BuildingReachSquared &&
                Known(x,z) && (visible==null || visible(x,z));
            foreach(var tree in Trees)
                if(InView(Parent(tree.GX),Parent(tree.GZ))) Offer(PreviewTree(tree));
            if(FoundedVillage)
            {
                foreach(var crop in Plots)
                    if(crop.Kind==PlotKind.Plant && crop.Ripe && InView(Parent(crop.GX),Parent(crop.GZ)))
                        Offer(PreviewCrop(crop));
                foreach(var patch in Finds)
                    if(InView(patch.X,patch.Z)) Offer(PreviewPatch(patch));
            }
            var bank=LocalBank(Parent(Fine(w.X)),Parent(Fine(w.Z)),false,visible);
            if(bank.HasValue) Offer(bank.Value);
        }

        public string StartNearbyAction(NearbyActionTarget target,bool explicitSelection,Func<int,int,bool> visible=null)
        {
            const string changed="Choose again";
            if(!target.Ready) return target.Issue ?? changed;
            if(visible!=null && !visible(target.X,target.Z)) return changed;
            var current=target.CropPlot!=null ? PreviewCrop(target.CropPlot) :
                target.Patch!=null ? PreviewPatch(target.Patch) :
                target.IsFish ? PreviewBank(target.X,target.Z) : PreviewTree(target.Tree);
            if(current!=target) return current.Issue ?? changed;
            if(!explicitSelection)
            {
                var options=new List<NearbyActionTarget>();
                NearbyActions(options,visible);
                if(options.Count!=1 || options[0]!=target) return changed;
            }
            if(target.CropPlot!=null) return Tend(target.CropPlot.GX,target.CropPlot.GZ,PlotKind.Harvest);
            if(target.Patch!=null) return Tend(Fine(target.X),Fine(target.Z),PlotKind.Gather);
            if(target.Tree!=null) return Tend(target.Tree.GX,target.Tree.GZ,PlotKind.Fell,true);
            BeginShoreCast(Workers[Controlled],target.X,target.Z);
            return "";
        }
    }
}
