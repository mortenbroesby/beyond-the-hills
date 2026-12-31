using System;
using System.Collections.Generic;

namespace Hills
{
    [Serializable]
    public struct BrushCell
    {
        public int X,Z;
        public BrushCell(int x,int z) { X=x; Z=z; }
    }

    public partial class Site
    {
        // Face plus one preserves the finished roof's credit when either builder moves away.
        public int RoofBuilder,RoofTeacher;
        public bool GreenShingles => RoofBuilder!=0;

        public List<BrushCell> Brush=new List<BrushCell>();
        public int ClearingTicks;
        public bool Clearing => Brush.Count>0;
        public bool Awaiting(int x,int z)
        {
            foreach(var cell in Brush) if(cell.X==x && cell.Z==z) return true;
            return false;
        }
    }

    public partial class Worker
    {
        public int ShingleTeacher; // The visiting carpenter may differ from the first hammer mentor.
        public int BuildingTeacher; // First mentor's face plus one, zero until taught.
    }

    public partial class Town
    {
        void BuildAtSite(Worker w,Site s,ref TickChanges changes)
        {
            if (s.Suspended || !ConstructionWork.Staged(s)) return;
            if (!Walk(w,s.GateX,s.GateZ)) return;
            if(!ConstructionWork.Advance(s,w)) return;
            Today.Consume(Good.Plank,s.Planks);
            Today.Consume(Good.Stone,s.Stones);
            if(s.IsHome)
            {
                FillHomes();
                if(NeighboursOpen)
                    foreach(var builder in Workers)
                        if(builder.Name=="Oskar" && builder.WishDay==0 && builder.Task==Work.Processing &&
                            builder.SiteIndex==w.SiteIndex) builder.WishDay=Day;
            }
            if(s.HasStore) Supply.Shelve();
            if(s.Kind==Kind.Hall)
            {
                s.Status="Headquarters";
                changes.HallCompleted=true;
            }
            ConstructionWork.Release(Workers,w.SiteIndex,Day,OpenMeadow && FoundedVillage ? s : null);
        }

        public string ShingleLesson(Worker builder) => builder.ShingleTeacher!=0 ?
            "Green shingles · Taught by "+ResidentName(builder.ShingleTeacher-1) :
            builder.Carpenter ? "Teaches green shingles on a shared build" : "";

        public string RoofCredit(Site bakery) => bakery.GreenShingles ?
            ResidentName(bakery.RoofBuilder-1)+" learnt from "+ResidentName(bakery.RoofTeacher-1) : "";

        internal bool ValidRoof(Site site) => !site.GreenShingles ? site.RoofTeacher==0 :
            FoundedVillage && OpenMeadow && WelcomedNeighbour && site.Complete && site.Kind==Kind.Bakery &&
            InRoster(site.RoofBuilder-1) && InRoster(site.RoofTeacher-1) && site.RoofBuilder!=site.RoofTeacher;

        public bool PendingClear(int x,int z)
        {
            foreach(var site in Sites) if(site.Clearing && site.Awaiting(x,z)) return true;
            return false;
        }

        public bool TimberIn(GridFootprint yard)
        {
            foreach(var tree in Trees) if(yard.Contains(tree.GX,tree.GZ)) return true;
            return false;
        }

        public const int ClearDuration=60;
        public int ClearingDuration(Site site)
        {
            if(!site.Clearing) return ClearDuration;
            var p=site.Brush[0];
            return ClearDuration+(TreeAt(p.X,p.Z)?.ExtraStrikes ?? 0)*StrikeTicks;
        }

        internal bool ValidClearing(Site site)
        {
            if(site.Brush==null || site.ClearingTicks<0 || site.ClearingTicks>=ClearingDuration(site)) return false;
            if(!site.Clearing) return site.ClearingTicks==0;
            if(site.Complete || site.Kind==Kind.Hall || site.Progress!=0 || site.Planks!=0 || site.Stones!=0) return false;
            var yard=Yard(site.X,site.Z,site.Kind,site.Facing);
            var seen=new HashSet<int>();
            foreach(var p in site.Brush)
                if(!Inside(p.X,p.Z) || !yard.Contains(Fine(p.X),Fine(p.Z)) || !seen.Add(Cell(p.X,p.Z))) return false;
            return true;
        }

        void ClearPlant(Site site,Worker worker)
        {
            var p=site.Brush[0];
            var tree=TreeAt(p.X,p.Z);
            worker.Status=site.Status=tree==null ? "Clearing brush" : "Felling timber";
            if(++site.ClearingTicks<ClearingDuration(site)) return;
            site.ClearingTicks=0;
            site.Brush.RemoveAt(0);
            if(tree!=null)
            {
                if(tree.Ripe)
                {
                    // Salvage additional sections at the accessible gate, outside the future walls.
                    FellFir(worker,p.X,p.Z,site);
                }
                else { Trees.Remove(tree); forestryRevision++; }
            }
            if(!site.Clearing) site.Status="Awaiting supplies";
            if(!site.Clearing || worker.Cargo!=Good.None) worker.GoHome();
        }
    }

    internal static class ConstructionWork
    {
        public static bool Staged(Site site,Good arriving=Good.None)
        {
            var cost=new BuildingCost(site.Kind);
            return !site.Complete && site.Planks+(arriving==Good.Plank ? 1 : 0)>=cost.Planks &&
                site.Stones+(arriving==Good.Stone ? 1 : 0)>=cost.Stone;
        }

        public static bool Deliver(Site site,Worker worker)
        {
            if(worker.Cargo==Good.Plank) site.Planks++;
            if(worker.Cargo==Good.Stone) site.Stones++;
            worker.Cargo=Good.None;
            if(Staged(site)) return true;
            worker.GoHome();
            return false;
        }

        // The bill still controls deliveries. Even a one-plank home needs
        // time for its walls and roof, as does the founding hall.
        static int LabourUnits(Kind kind,bool founded) => kind switch
        {
            Kind.Hall => founded ? 3 : 1, // The cart party builds from scratch.
            Kind.Cottage => 4,
            Kind.FamilyCottage => 5,
            Kind.Sawmill => 4,
            _ => 2*new BuildingCost(kind).Planks
        };

        const int HandTicks=360;
        public static int MaximumDuration(Kind kind,bool founded) => LabourUnits(kind,founded)*HandTicks;

        public static int Duration(Site site,Worker worker,bool founded=false) => Duration(site.Kind,worker,worker.BorrowedHammer,founded);

        internal static int Duration(Kind kind,Worker worker,bool borrowed,bool founded=false)
        {
            int ticks=worker.Gear==Gear.Hammer ? (worker.IronTool ? 60 : 80) :
                borrowed ? 120 : HandTicks;
            return LabourUnits(kind,founded)*worker.WorkTicks(Gear.Hammer,ticks);
        }

        public static void Start(Site site,Worker worker,int duration,bool framing=false)
        {
            // Freeze the discount after tool, training and village adjustments.
            if(framing) duration=Math.Max(1,duration-duration/5);
            worker.Task=Work.Processing;
            worker.BuildTicks=duration;
            worker.Timer=Math.Max(1,(int)Math.Round(duration*(1-site.Progress)));
            worker.Status=worker.HasHammer ? "Hammering · "+site.Kind : "By hand · slow";
            site.Status=worker.Name+" building";
        }

        public static void Release(List<Worker> workers,int finished,int day,Site meadowSite=null)
        {
            // Snapshot skill before anyone learns or leaves this crew.
            Worker teacher=null;
            foreach(var w in workers)
            {
                if(w.SiteIndex!=finished || w.Task!=Work.Processing || w.Adventurer) continue;
                if(w.Practice[(int)Gear.Hammer]==Worker.Trained && (teacher==null || w.Face<teacher.Face))
                    teacher=w;
                if(meadowSite?.Kind==Kind.Bakery && w.ShingleTeacher!=0 &&
                    (!meadowSite.GreenShingles || w.Face+1<meadowSite.RoofBuilder))
                {
                    meadowSite.RoofBuilder=w.Face+1;
                    meadowSite.RoofTeacher=w.ShingleTeacher;
                }
            }

            foreach(var builder in workers)
            {
                if(builder.SiteIndex!=finished) continue;
                if(builder.Task==Work.Processing)
                {
                    if(builder.Born!=0 && builder.FirstBuildDay==0) builder.FirstBuildDay=day;
                    if(teacher!=null && !builder.Adventurer && builder.Practice[(int)Gear.Hammer]<Worker.Trained)
                    {
                        if(meadowSite!=null && teacher.Carpenter && builder.ShingleTeacher==0)
                            builder.ShingleTeacher=teacher.Face+1;
                        if(builder.BuildingTeacher==0) builder.BuildingTeacher=teacher.Face+1;
                        builder.Learn(Gear.Hammer);
                    }
                    builder.Learn(Gear.Hammer);
                }
                if(builder.Task==Work.Processing || builder.Task==Work.Out) builder.GoHome();
            }
        }

        // Only called after arrival. Finishing a site can release other builders in the same step.
        public static bool Advance(Site s,Worker w)
        {
            s.Progress+=1f/w.BuildTicks;
            w.Timer--;
            // The crew can finish early. A solo builder must finish on time
            // even when thousands of small float increments round down.
            if(w.Timer>0 && s.Progress<.99999f) return false;
            s.Progress=1;
            s.Complete=true;
            s.BuildPriority=0;
            s.Furnish();
            return true;
        }
    }
}
