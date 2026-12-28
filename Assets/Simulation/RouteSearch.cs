using System;
using System.Collections.Generic;

namespace Hills
{
    public partial class Town
    {
        // Only scratch buffers survive a query. Town is an argument so the next search can safely use a different world.
        sealed class RouteSearch
        {
            readonly RouteFrontier open = new();
            readonly int[] distances = new int[Cells], previous = new int[Cells], stamp = new int[Cells];
            int search;

            void Begin(Town town,GridFootprint? proposed=null,bool replaceStop=false)
            {
                if(++search==0) { Array.Clear(stamp,0,Cells); search=1; }
                void Block(GridFootprint body)
                {
                    for (int z = Parent(body.GZ); z <= Parent(body.MaxGZ); z++)
                        for (int x = Parent(body.GX); x <= Parent(body.MaxGX); x++)
                            { stamp[Cell(x,z)]=search; distances[Cell(x,z)]=-1; }
                }
                if(proposed.HasValue) Block(proposed.Value);
                for(int n=town.FirstSolid(replaceStop);n<town.SolidCount;n++) Block(town.SolidArea(n));
                Block(Body(town.PostX,PostZ));
                for(int i=0;i<town.LeadCount;i++) Block(town.Lead(i).Body);
            }

            // Walking forbids cutting corners, so cardinal steps suffice for connectivity.
            // Search from both doors so an enclosure on either side ends the check early.
            // The two queues share the path scratch array. Each cell enters at most once.
            public bool Connected(Town town,int start,int end,GridFootprint proposed,bool replaceStop,GridFootprint yard,int? cutLevel)
            {
                Begin(town,proposed,replaceStop);
                if(stamp[start]==search || stamp[end]==search ||
                    !town.Inside(CellX(start),CellZ(start)) || !town.Inside(CellX(end),CellZ(end))) return false;
                if(start==end) return true;
                stamp[start]=stamp[end]=search;
                distances[start]=1;
                distances[end]=2;
                previous[0]=start;
                previous[Cells-1]=end;
                int left=0,right=Cells-1,leftTail=1,rightTail=Cells-2;
                bool Expand(int cell)
                {
                    int x=CellX(cell),z=CellZ(cell),side=distances[cell];
                    bool Visit(int nx,int nz)
                    {
                        if(!town.Inside(nx,nz)) return false;
                        // Test the future door row after a cut without mutating shared terrain.
                        if(cutLevel.HasValue)
                        {
                            int Height(int i,int j) => yard.Contains(i*Subdivisions,j*Subdivisions) ?
                                cutLevel.Value : town.Rise(i,j);
                            if(System.Math.Abs(Height(x,z)-Height(nx,nz))>WalkableRise) return false;
                        }
                        else if(!town.Land.CanStep(cell,Cell(nx,nz))) return false;
                        int next=Cell(nx,nz);
                        if(stamp[next]==search) return distances[next]==3-side;
                        stamp[next]=search;
                        distances[next]=side;
                        previous[side==1 ? leftTail++ : rightTail--]=next;
                        return false;
                    }
                    return Visit(x-1,z) || Visit(x+1,z) || Visit(x,z-1) || Visit(x,z+1);
                }
                while(left<leftTail && right>rightTail)
                    if(Expand(previous[left++]) || Expand(previous[right--])) return true;
                return false;
            }

            public int Find(Town town, int start, int end, List<int> path, bool stroll, GridFootprint? proposed=null,int? bridgeRow=null)
            {
                path?.Clear();
                Begin(town,proposed);
                var land=town.Land;
                int deck=bridgeRow is int rowZ ? Cell(land.RiverX(rowZ),rowZ) : -1;
                int radius=bridgeRow.HasValue ? land.HalfWidth(bridgeRow.Value) : 0;
                bool Blocked(int i) => stamp[i]==search ? distances[i]<0 :
                    (i<deck-radius || i>deck+radius) && !town.Inside(CellX(i),CellZ(i));
                if(Blocked(start) || Blocked(end) || (deck<0 && town.Bridges.Count==0 &&
                    (CellX(start)-land.RiverX(CellZ(start)))*(CellX(end)-land.RiverX(CellZ(end)))<0)) return -1;
                stamp[start]=search;
                distances[start] = 0;
                // Keep the original lower bounds for deterministic route ties. On opposite banks
                // include the preview deck only in the hypothetical walk.
                int ex=CellX(end), ez=CellZ(end);
                int endBank=ex-land.RiverX(ez);
                int Estimate(int cell)
                {
                    int x=CellX(cell), z=CellZ(cell);
                    int length=Math.Abs(x-ex)+Math.Abs(z-ez);
                    if((x-land.RiverX(z))*endBank<0)
                    {
                        length=int.MaxValue;
                        if(bridgeRow is int planned)
                        {
                            int bx=land.RiverX(planned);
                            length=Math.Abs(x-bx)+Math.Abs(z-planned)+Math.Abs(ex-bx)+Math.Abs(ez-planned);
                        }
                        foreach(int row in town.Bridges)
                        {
                            int bx=land.RiverX(row);
                            length=Math.Min(length,Math.Abs(x-bx)+Math.Abs(z-row)+Math.Abs(ex-bx)+Math.Abs(ez-row));
                        }
                    }
                    return length*(stroll ? 10 : 4);
                }
                long Key(int cell) => (long)(distances[cell]+Estimate(cell))*Cells+cell;
                open.Reset(Key(start));
                while (open.Count > 0)
                {
                    long entry = open.Pop();
                    int cell = (int)(entry % Cells);
                    if (entry != Key(cell)) continue;
                    if (cell == end)
                    {
                        if (path != null)
                        {
                            for (int i = end; i != start; i = previous[i]) path.Add(i);
                            path.Reverse();
                        }
                        return distances[cell];
                    }
                    int cheapest=distances[cell]+CardinalCost(stroll);
                    foreach (int direction in Directions)
                    {
                        int next = cell + direction;
                        if ((uint)next>=Cells) continue;
                        int dx=CellX(next)-CellX(cell);
                        if(Math.Abs(dx)>1 || Blocked(next)) continue;
                        // All edges cost at least one flat cardinal step, even downhill.
                        if(stamp[next]==search && distances[next]<=cheapest) continue;
                        if(dx!=0 && Math.Abs(direction)!=1 &&
                            (Blocked(cell+dx) || Blocked(next-dx))) continue;
                        if(!land.CanStride(cell,next,dx)) continue;
                        int distance = distances[cell] + Cost(land,cell,next,stroll);
                        if (stamp[next]==search && distance >= distances[next]) continue;
                        stamp[next]=search;
                        previous[next] = cell;
                        distances[next] = distance;
                        open.Push(Key(next));
                    }
                }
                return -1;
            }
        }

        sealed class RouteFrontier
        {
            long[] keys = new long[64];
            public int Count { get; private set; }

            public void Reset(long first)
            {
                keys[0] = first;
                Count = 1;
            }

            public void Push(long key)
            {
                if (Count == keys.Length) Array.Resize(ref keys, keys.Length * 2);
                int i = Count++;
                while (i > 0)
                {
                    int parent = (i - 1) / 2;
                    if (keys[parent] <= key) break;
                    keys[i] = keys[parent];
                    i = parent;
                }
                keys[i] = key;
            }

            public long Pop()
            {
                long first = keys[0], last = keys[--Count];
                int i = 0;
                while (i < Count / 2)
                {
                    int child = 2 * i + 1;
                    if (child + 1 < Count && keys[child + 1] < keys[child]) child++;
                    if (keys[child] >= last) break;
                    keys[i] = keys[child];
                    i = child;
                }
                keys[i] = last;
                return first;
            }
        }
    }
}
