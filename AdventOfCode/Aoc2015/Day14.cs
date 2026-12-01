namespace Aoc2015;

public class Day14
{
    private static readonly List<(int,int,int)> Reindeers = Util.ReadFile("/day14/input").Select(x=> x.Split(" ")).Select(x=> (int.Parse(x[3]), int.Parse(x[6]), int.Parse(x[^2]) ) ) .ToList();
    private static int Calculate((int,int,int) info, int seconds = 2503)
    {
        var (distance, distanceTime, rest) = info;
        var divider = rest + distanceTime;
        var totalDistance = distance * distanceTime;
        var reindeer = (seconds/divider) * totalDistance ;
        if (seconds % divider != 0)
        {
            if (seconds % divider > distanceTime)
                reindeer += totalDistance;
            else
                reindeer += seconds % divider * distance;
        }
        return reindeer;
    }
    public static int WinningDistance()
    {
        
        return Reindeers.Max(x=> Calculate(x));
    }

    public static int WinningPoints()
    {
        var points = new int[Reindeers.Count];
        for (var i = 1; i <= 2503; i++)
        {
            var kms = Reindeers.Select(x => Calculate(x, i)).ToArray(); // checks every distance on each seconds
            var max = kms.Max();
            for (var j = 0; j < kms.Length; j++)
            {
                if (kms[j] == max) points[j]++;
            }
        }

        return points.Max();
    }
}