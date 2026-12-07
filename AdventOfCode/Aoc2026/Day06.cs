namespace Aoc2026
{
    internal class Day06
    {

        private static readonly List<string> Manual = Util.ReadFile("/day06/input");

        private static Dictionary<string, HashSet<string>> ParseManual()
        {
            var dict = new Dictionary<string, HashSet<string>>();
            foreach (var line in Manual)
            {
                var parts = line.Split("-");
                if (!dict.ContainsKey(parts[0]))
                    dict[parts[0]] = [];

                foreach (var part in parts[1].Split(","))
                {
                    dict[parts[0]].Add(part);
                    if (!dict.ContainsKey(part))
                        dict[part] = [];
                    dict[part].Add(parts[0]);
                }

            }
            return dict;
        }

        public static string? CentralLight()
        {

            var dict = ParseManual().OrderBy(x => x.Value.Count).ToDictionary(x => x.Key, x => x.Value);
            var corners = dict.Take(4);

            foreach (var item in dict.Skip(4)) // light with the same distance to all corners is the central light
            {
                var shortest = Dijkstra(dict, item.Key, corners.ElementAt(0).Key);
                var shortest2 = Dijkstra(dict, item.Key, corners.ElementAt(1).Key);
                var shortest3 = Dijkstra(dict, item.Key, corners.ElementAt(2).Key);
                var shortest4 = Dijkstra(dict, item.Key, corners.ElementAt(3).Key);

                if (shortest == shortest2 && shortest2 == shortest3 && shortest3 == shortest4)
                    return item.Key;
            }


            return default;
        }

        public static (int   ,int) Coordinates()
        {

            var dict = ParseManual().OrderBy(x => x.Value.Count).ToDictionary(x => x.Key, x => x.Value);


            (int x, int y) one = (47, 30);
            (int x, int y) two = (29, 59);
            (int x, int y) three = (56, 35);

            var distance1 = Dijkstra(dict, "2026", "1");
            var distance2 = Dijkstra(dict, "2026", "2");
            var distance3 = Dijkstra(dict, "2026", "3");

            var possibleCoor = new HashSet<(int, int)>();
            for (int i = 0; i < 100; i++)
            {
                for (int j = 0; j < 100; j++)
                {
                    if (ManhattanDistance((i, j), one) == distance1 && 
                        ManhattanDistance((i, j), two) == distance2 && 
                        ManhattanDistance((i, j), three) == distance3)
                    {
                        possibleCoor.Add((i, j));
                    }
                }
            }


            Console.WriteLine(possibleCoor.ToStr()); // multiple solutions so try each one and see which one is correct

            return (-1, -1);
        }

        private static int ManhattanDistance((int x, int y) a, (int x, int y) b)
        {
            return Math.Abs(a.x - b.x) + Math.Abs(a.y - b.y);
        }
        private static int Dijkstra(Dictionary<string, HashSet<string>> graph, string start, string end)
        {

            SortedSet<(int, string)> queue = new();
            HashSet<string> visited = new();

            queue.Add((0, start));
            if (start == end)
                return 0;

            while (start != end)
            {
                var (cost, curr) = queue.First();


                if (curr == end)
                    return cost;

                queue.Remove((cost, curr));
                visited.Add(curr);

                var neighbours = graph[curr];

                foreach (var neighbour in neighbours)
                {
                    if (visited.Contains(neighbour))
                        continue;
                    queue.Add((cost + 1, neighbour));
                }
                start = curr;
            }


            return -1;

        }
    }
}
