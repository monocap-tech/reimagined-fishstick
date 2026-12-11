using System.Collections.Generic;
using UnityEngine;
using Unity.Profiling;

namespace GridEscape
{
    // Four-connected grid, unit edge costs, Manhattan heuristic.
    public sealed class GridPathfinder
    {
        static readonly ProfilerMarker SearchMarker = new ProfilerMarker("GridEscape.AStar");
        static readonly Vector2Int[] Directions = { Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left };
        readonly bool[,] walkable;
        public int Width => walkable.GetLength(0);
        public int Height => walkable.GetLength(1);

        public GridPathfinder(bool[,] walkable) { this.walkable = walkable; }
        public bool IsWalkable(Vector2Int p) => p.x >= 0 && p.y >= 0 && p.x < Width && p.y < Height && walkable[p.x,p.y];
        public static int Distance(Vector2Int a, Vector2Int b) => Mathf.Abs(a.x-b.x) + Mathf.Abs(a.y-b.y);

        public List<Vector2Int> FindPath(Vector2Int start, Vector2Int goal)
        {
            using (SearchMarker.Auto())
            {
                if (!IsWalkable(start) || !IsWalkable(goal)) return null;
                var open = new List<Vector2Int> { start };
                var closed = new HashSet<Vector2Int>();
                var g = new Dictionary<Vector2Int,int> { [start] = 0 };
                var parent = new Dictionary<Vector2Int,Vector2Int>();
                while (open.Count > 0)
                {
                    int best = 0;
                    for (int i = 1; i < open.Count; i++)
                    {
                        int h = Distance(open[i],goal);
                        int bh = Distance(open[best],goal);
                        int f = g[open[i]] + h;
                        int bf = g[open[best]] + bh;
                        if (f < bf || (f == bf && h < bh)) best = i;
                    }
                    Vector2Int current = open[best];
                    if (current == goal)
                    {
                        var result = new List<Vector2Int>();
                        while (current != start)
                        {
                            result.Add(current);
                            current = parent[current];
                        }
                        result.Reverse();
                        return result; // excludes start, includes goal; empty if already there
                    }
                    open.RemoveAt(best);
                    closed.Add(current);
                    foreach (var d in Directions)
                    {
                        var next = current + d;
                        if (!IsWalkable(next) || closed.Contains(next)) continue;
                        int cost = g[current] + 1;
                        if (g.TryGetValue(next, out int old) && old <= cost) continue;
                        g[next] = cost;
                        parent[next] = current;
                        if (!open.Contains(next)) open.Add(next);
                    }
                }
                return null; // unreachable
            }
        }
    }
}
