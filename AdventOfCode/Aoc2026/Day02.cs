namespace Aoc2026
{
    internal class Day02
    {
        private static readonly string Program = Util.ReadFile("/day02/input").First();
        private static readonly Dictionary<char, int> waypoints = new()
            { { 'r', 0 }, { 'o', 1 }, { 'y', 2 }, { 'g', 3 },{ 'b', 4 }, { 'v',
                5 } };
        public static int Distance()
        {
            var distance = 0;

            var current = 'r';
            for (int i = 0; i < Program.Length; i++)
            {
                distance += CalcDistance(current, Program[i]);
                current = Program[i];
            }

            return distance;
        }

        private static int CalcDistance(char current, char next)
        {
            
            int distance;
            if (waypoints[next] <= waypoints[current])
                distance = 6 - waypoints[current] + waypoints[next];
            else
                distance = waypoints[next] - waypoints[current];

            return distance;
        }
        public static int Rearrange()
        {
            var distinctProgram = Program.GroupBy(x => x).OrderByDescending(x => waypoints[x.Key]).ToDictionary();
            var distance = 0;
            var current = 'r';
            while (distinctProgram.Count > 0)
            {
            
                var next = distinctProgram.OrderByDescending(x => CalcDistance(current, x.Key)).First().Key; // try sorting by index and go left to right(even = last , odd = first)
                distance += CalcDistance(current, next) + (6 * (distinctProgram[next].Count - 1));
                current = next;
                distinctProgram.Remove(next);

            }

            return distance;
        }
    }
}
