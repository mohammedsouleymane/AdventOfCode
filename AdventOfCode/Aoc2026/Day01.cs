namespace Aoc2026;

public static class Day01
{
    private static readonly List<int> containers = [.. Util.ReadFile("/day01/input").Select(int.Parse)];

    public static int MostCommon => containers.GroupBy(x => x).OrderByDescending(x => x.Count()).Take(3).Aggregate(1, (acc, x) => acc* x.Key);

    


    public static int LeastCommon => containers.GroupBy(x => x).OrderBy(x => x.Count()).Take(3).Aggregate(1, (acc, x) => acc * x.Key);


}