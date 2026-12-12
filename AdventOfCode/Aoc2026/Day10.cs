using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aoc2026
{
    internal class Day10
    {
        private static readonly List<List<string>> Regions = Util.ReadFile("/day10/input").SplitToChucks("");
        private static List<(int, int)> Find(char[,] matrix, char element)
        {
            var coordinates = new List<(int, int)>();
            for (var i = 0; i < matrix.GetLength(0); i++)
            {
                for (var j = 0; j < matrix.GetLength(1); j++)
                {
                    if (matrix[i, j] == element)
                        coordinates.Add((i, j));
                }
            }
            return coordinates;
        }
        public static long MinimumInstructions()
        {
            long minimum = 1;
            foreach (var region in Regions)
            {
                var matrix = region.ToCharMatrix();
                var starts = Find(matrix, 'S');
                var ends = Find(matrix, '@');
                var cost = 0;
                for (int i = 0; i < starts.Count; i++)
                {
                    cost += Dijkstra(matrix, starts[i], ends[i]);
                }

                minimum *= cost;

            }

            return minimum;
        }

        public static long BroadcastMode()
        {
            long minimum = 1;
            foreach (var region in Regions)
            {
                var matrix = region.ToCharMatrix();
                var starts = Find(matrix, 'S');
                var ends = Find(matrix, '@');

                minimum *= Astar(matrix, ends, starts);
            }
            return minimum;
        }

        private static int Dijkstra(char[,] graph, (int i, int j) start, (int i, int j) end)
        {
            var directions = new List<(int, int)> { (1, 0), (0, 1), (-1, 0), (0, -1) };
            SortedSet<(int, (int i, int j))> queue = [];
            HashSet<(int i, int j)> visited = [];

            queue.Add((0, start));

            while (start != end)
            {
                var (cost, curr) = queue.First();


                if (curr == end)
                    return cost;

                queue.Remove((cost, curr));
                visited.Add(curr);

                var neighbours = directions.Select(x => x.Add(curr));

                foreach (var neighbour in neighbours)
                {
                    if (visited.Contains(neighbour) || !graph.InBounds(neighbour) || graph.GetElementAt(neighbour) == '#')
                        continue;
                    queue.Add((cost + 1, neighbour));
                }
                start = curr;
            }


            return -1;

        }




        private static int Astar(char[,] graph, List<(int i, int j)> starts, List<(int i, int j)> ends)
        {
            var directions = new List<(int, int)> { (0, 1), (1, 0), (0, -1), (-1, 0) };
            PriorityQueue<List<(int i, int j)>, (int f, int h)> pq = new();
            HashSet<string> visited = [];
            Dictionary<string, int> done = [];

            var h = starts.Zip(ends).Max(x => Util.ManhattanDistance(x.First, x.Second));

            pq.Enqueue(starts, (h, h));



            while (true)
            {
                pq.TryDequeue(out var curr, out var cost);

                if (curr.Zip(ends).All(x => x.First == x.Second))
                    return cost.f - cost.h;

                //visited.Add(curr.ToStr());
                if (done.ContainsKey(curr.ToStr()) && done[curr.ToStr()] <= cost.f)
                    continue;
                else if (done.ContainsKey(curr.ToStr()))
                    done[curr.ToStr()] = cost.f;
                else
                    done.Add(curr.ToStr(), cost.f);



                foreach (var dir in directions)
                {
                    List<(int i, int j)> newCurr = [];
                    foreach (var point in curr)
                    {
                        var newPoint = dir.Add(point);
                        if (!graph.InBounds(newPoint) || graph.GetElementAt(newPoint) == '#')
                            newCurr.Add(point);
                        else
                            newCurr.Add(newPoint);

                    }

                    //if (visited.Contains(newCurr.ToStr()))
                    //    continue;
                    h = newCurr.Zip(ends).Max(x => Util.ManhattanDistance(x.First, x.Second));
                    var newF = (cost.f - cost.h + 1 + h);
                    if (done.ContainsKey(newCurr.ToStr()) && done[newCurr.ToStr()] <= newF)
                        continue;
                    else if (done.ContainsKey(newCurr.ToStr()))
                        done[newCurr.ToStr()] = newF;
                    //h = newCurr.Zip(ends).Max(x=> Util.ManhattanDistance(x.First, x.Second));
                    pq.Enqueue(newCurr, (cost.f - cost.h + 1 + h, h));
                }



            }

        }
    }
}
