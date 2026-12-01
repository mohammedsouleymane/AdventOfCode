using Microsoft.Z3;

namespace Aoc2015;

public class Day15
{
    private static List<string> Ingredients = Util.ReadFile("/day15/input");

    private static long Calculate((int cap, int dur, int fla, int tex, int cal)[] ing, bool two)
    {
        long best = 0;

        for (var i = 0; i <= 100; i++)
        for (var j = 0; j <= 100 - i; j++)
        for (var k = 0; k <= 100 - i - j; k++)
        {
            var l = 100 - i - j - k;

            var capSum = i * ing[0].cap + j * ing[1].cap + k * ing[2].cap + l * ing[3].cap;
            var durSum = i * ing[0].dur + j * ing[1].dur + k * ing[2].dur + l * ing[3].dur;
            var flaSum = i * ing[0].fla + j * ing[1].fla + k * ing[2].fla + l * ing[3].fla;
            var texSum = i * ing[0].tex + j * ing[1].tex + k * ing[2].tex + l * ing[3].tex;
            if (two)
            {
                var cal = i * ing[0].cal + j * ing[1].cal + k * ing[2].cal + l * ing[3].cal;
                if(cal != 500) continue;
            }
            
            if (capSum < 0) capSum = 0;
            if (durSum < 0) durSum = 0;
            if (flaSum < 0) flaSum = 0;
            if (texSum < 0) texSum = 0;

            var score = (long)capSum * durSum * flaSum * texSum;

            if (score > best)
                best = score;
        }

        return best;
    }

    
    public static long TotalScore(bool two = false)
    {
        var parsed = Ingredients.Select(x => x.Split(" "))
            .Select(x => (int.Parse(x[2][..^1]),
            int.Parse(x[4][..^1]), int.Parse(x[6][..^1]), int.Parse(x[8][..^1]), int.Parse(x[10]))).ToArray();

        return Calculate(parsed, two);
    }
    
}