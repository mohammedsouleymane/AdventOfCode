namespace Aoc2025;

public class Day12
{
    private static readonly List<List<string>> Info = Util.ReadFile("/day12/input").SplitToChucks("");


    public static int Parse()
    {
        var regions = Info[^1];
        var count = 0;
        foreach (var region in regions.Select(x=> x.Split(": ")))
        {
            var grid = region[0].Split("x").Select(int.Parse).Aggregate(1, (acc, val) => acc * val);
            var c = region[1].Split(" ").Select(int.Parse).Sum();
            if (c <= grid/9) count++;

        }
        return count;
    }
}