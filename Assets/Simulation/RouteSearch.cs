using System;
using System.Collections.Generic;

namespace Hills
{
    public partial class Town
    {
        // Only scratch buffers survive a query. Town and preview roads are
        // arguments so the next search can safely use a different world.
        sealed class RouteSearch
        {
            readonly RouteFrontier open = new();
            readonly int[] distances = new int[Cells], previous = new int[Cells], stamp = new int[Cells];
            int search;

            public int Find(Town town, int start, int end, List<int> path, bool stroll, int[] roads)
            {
                path?.Clear();
                if(++search==0) { Array.Clear(stamp,0,Cells); search=1; }
                bool Blocked(int i) => (stamp[i]==search && distances[i]<0) || !town.Inside(CellX(i),CellZ(i));
                void Block(GridFootprint body)
                {
                    for (int z = Parent(body.GZ); z <= Parent(body.MaxGZ); z++)
                        for (int x = Parent(body.GX); x <= Parent(body.MaxGX); x++)
                            { stamp[Cell(x,z)]=search; distances[Cell(x,z)]=-1; }
                }
                foreach(var site in town.Sites) Block(Body(site.X,site.Z));
                Block(Body(town.PostX,PostZ));
                for(int i=0;i<LeadCount;i++) Block(town.Lead(i).Body);
                if(Blocked(start) || Blocked(end) || (town.Bridges.Count==0 &&
                    (CellX(start)-town.RiverX(CellZ(start)))*(CellX(end)-town.RiverX(CellZ(end)))<0)) return -1;
                stamp[start]=search;
                distances[start] = 0;
                // A paved step is the lowest possible cost. On opposite banks
                // use the cheapest lower bound over all finished decks.
                int ex=CellX(end), ez=CellZ(end);
                int Estimate(int cell)
                {
                    int x=CellX(cell), z=CellZ(cell);
                    int length=Math.Abs(x-ex)+Math.Abs(z-ez);
                    if((x-town.RiverX(z))*(ex-town.RiverX(ez))<0)
                    {
                        length=int.MaxValue;
                        foreach(int row in town.Bridges)
                        {
                            int bx=town.RiverX(row);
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
                    foreach (int direction in Directions)
                    {
                        int next = cell + direction;
                        if (next < 0 || next >= Cells || Math.Abs(CellX(next) - CellX(cell)) > 1) continue;
                        if(Blocked(next)) continue;
                        int dx=CellX(next)-CellX(cell);
                        if(dx!=0 && Math.Abs(direction)!=1 &&
                            (Blocked(cell+dx) || Blocked(next-dx))) continue;
                        int distance = distances[cell] + town.Cost(cell,next,stroll,roads);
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
