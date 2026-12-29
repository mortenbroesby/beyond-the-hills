using System;
using System.Collections.Generic;

namespace Hills
{
    [Serializable]
    public struct Pole
    {
        public int X,Z;
        public Pole(int x,int z) { X=x; Z=z; }
        internal int Distance(int x,int z) => (X-x)*(X-x)+(Z-z)*(Z-z);
    }

    // Only the posts are saved. The same forest serves preview, rendering and future power flow.
    public sealed class PoleGrid
    {
        public readonly List<Pole> Poles;
        public readonly List<(Pole A,Pole B)> Spans=new();
        public readonly List<(Pole Post,Site Mill)> Leads=new();
        public int Groups { get; private set; }

        readonly List<(Site mill,int x,int z)> mills=new();
        readonly Pole[] original;
        static bool NeedsLead(Town town,Site s) => s.Complete &&
            (s.Kind==Kind.Sawmill || (s.Kind==Kind.Blacksmith && s.Motor) || town.District && (s.DistrictKit || s.Kind==Kind.FamilyCottage));

        internal bool Matches(Town town)
        {
            if(original.Length!=town.Poles.Count) return false;
            for(int i=0;i<original.Length;i++)
                if(original[i].X!=town.Poles[i].X || original[i].Z!=town.Poles[i].Z) return false;
            int k=0;
            foreach(var s in town.Sites)
                if(NeedsLead(town,s) &&
                    (k>=mills.Count || mills[k++]!=(s,s.X,s.Z))) return false;
            return k==mills.Count;
        }

        readonly int[] groups;
        int Closest(int x,int z)
        {
            int best=Town.LeadRange*Town.LeadRange+1,nearest=-1;
            for(int i=0;i<Poles.Count;i++)
            {
                int d=Poles[i].Distance(x,z);
                if(d>=best) continue;
                best=d;
                nearest=i;
            }
            return nearest;
        }

        public Pole? Nearest(int x,int z)
        {
            int i=Closest(x,z);
            return i<0 ? (Pole?)null : Poles[i];
        }

        public int GroupAt(int x,int z)
        {
            int i=Closest(x,z);
            return i<0 ? -1 : groups[i];
        }

        internal PoleGrid(Town town,Pole? change)
        {
            original=town.Poles.ToArray();
            Poles=new List<Pole>(original);
            if(change is Pole p && !Poles.Remove(p)) Poles.Add(p);
            Poles.Sort((a,b)=>a.X!=b.X ? a.X.CompareTo(b.X) : a.Z.CompareTo(b.Z));

            // Kruskal's algorithm. Sorted endpoint indices settle every distance tie.
            var edges=new List<(int length,int a,int b)>();
            var parent=new int[Poles.Count];
            int Root(int node)
            {
                while(parent[node]!=node) node=parent[node]=parent[parent[node]];
                return node;
            }
            Groups=Poles.Count;
            for(int i=0;i<Poles.Count;i++)
            {
                parent[i]=i;
                var a=Poles[i];
                for(int j=i+1;j<Poles.Count && Poles[j].X-a.X<=Town.PoleRange;j++)
                {
                    int d=a.Distance(Poles[j].X,Poles[j].Z);
                    if(d<=Town.PoleRange*Town.PoleRange) edges.Add((d,i,j));
                }
            }
            edges.Sort();
            foreach(var edge in edges)
            {
                int a=Root(edge.a),b=Root(edge.b);
                if(a==b) continue;
                parent[b]=a;
                Spans.Add((Poles[edge.a],Poles[edge.b]));
                Groups--;
            }
            groups=new int[Poles.Count];
            for(int i=0;i<groups.Length;i++) groups[i]=Root(i);
            foreach(var s in town.Sites)
            {
                if(!NeedsLead(town,s)) continue;
                mills.Add((s,s.X,s.Z));
                if(Nearest(s.X,s.Z) is Pole post) Leads.Add((post,s));
            }
        }
    }

    public partial class Town
    {
        public const int PoleRange=8, LeadRange=6;
        public List<Pole> Poles=new();
        [NonSerialized] PoleGrid grid,proposedGrid;
        [NonSerialized] Pole previewPost;

        public PoleGrid PowerGrid(Pole? change=null)
        {
            if(grid==null || !grid.Matches(this))
            {
                grid=new PoleGrid(this,null);
                proposedGrid=null;
            }
            if(!change.HasValue) return grid;
            var p=change.Value;
            if(proposedGrid==null || previewPost.X!=p.X || previewPost.Z!=p.Z)
            {
                previewPost=p;
                proposedGrid=new PoleGrid(this,p);
            }
            return proposedGrid;
        }

        public bool HasPole(int x,int z)
        {
            foreach(var p in Poles) if(p.X==x && p.Z==z) return true;
            return false;
        }

        bool PoleIn(GridFootprint area)
        {
            foreach(var p in Poles) if(area.Overlaps(StepArea(p.X,p.Z))) return true;
            foreach(var p in Turbines) if(area.Overlaps(StepArea(p.X,p.Z))) return true;
            return false;
        }

        bool ClearPoleCell(int x,int z)
        {
            if(!HallReady || !Known(x,z) || !Inside(x,z) || AcrossRiver(x,z) || RiverStrip(x,z) || Road(x,z))
                return false;
            if(Math.Abs(x-RiverX(z))<=DeckReach(z) && (Bridges.Contains(z) || BridgeBuilder?.PickupZ==z)) return false;
            var area=StepArea(x,z);
            if(SiteIn(area,true) || PlotIn(area) || PatchIn(area)) return false;
            foreach(var place in Places) if(place.X==x && place.Z==z) return false;
            return true;
        }

        public bool PoleGround(int x,int z) => ClearPoleCell(x,z) && !HasPole(x,z) && !HasTurbine(x,z) && MachineAt(x,z)==null && !Claimed(x,z);

        public string PoleIssue(int x,int z,bool remove)
        {
            if(!HallReady) return "Build the village hall first";
            if(remove)
            {
                if(!HasPole(x,z)) return "Select a pole";
                if(Wire==int.MaxValue || !Supply.HasSpace(Good.Plank)) return "Make room in public stores";
                return null;
            }
            if(!PoleGround(x,z)) return "Choose clear explored land";
            if(Wire<1) return "Draw wire at the hall bench";
            if(SparePlanks<1) return "Need 1 spare plank";
            return null;
        }

        public bool ChangePole(int x,int z,bool remove)
        {
            if(PoleIssue(x,z,remove)!=null) return false;
            var p=new Pole(x,z);
            if(remove)
            {
                Poles.Remove(p);
                Supply.Deposit(Good.Plank,1);
                Wire++;
            }
            else
            {
                Supply.Withdraw(Good.Plank,1);
                Wire--;
                Poles.Add(p);
            }
            MapRevision++;
            return true;
        }

        public bool ValidPoles()
        {
            if(Poles==null || Poles.Count>Cells || Wire>int.MaxValue-Poles.Count) return false;
            var seen=new HashSet<int>();
            foreach(var p in Poles)
                if(!ClearPoleCell(p.X,p.Z) || !seen.Add(Cell(p.X,p.Z))) return false;
            return true;
        }
    }
}
