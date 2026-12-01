namespace Aoc2015;


public static class Day13
{
    private static readonly List<string> Rules = Util.ReadFile("/day13/input");

    private static int Optimal(int curr , int[][] happinesses, int happiness, HashSet<int> done)
    {
        if (done.Count == happinesses.Length-1) 
            return happiness  + happinesses[curr][0] + happinesses[0][curr -1]; // because we start from 0 so we just take O numbers 
        
        var max = int.MinValue;
        done.Add(curr);
        for (var i = 0; i < happinesses.Length; i++)
        {
            if(done.Contains(i)) continue;
            var idx = i > curr ? curr : curr - 1;
            var ii = curr > i ? i : i - 1;
            var tempHappiness = happiness + happinesses[curr][ii] + happinesses[i][idx];
            max = Math.Max(max, Optimal(i , happinesses, tempHappiness, [..done]));
        }

        return max;
    }

    public static int OptimalHappiness(bool two = false)
    {
        var values = Rules.Select(x => x.Split(" "))
            .Select(x => x[2] == "lose" ? -1 * int.Parse(x[3]) : int.Parse(x[3]))
            .Chunk(7).Select(x=> x.ToList()).ToList();
        if (!two) return Optimal(0, values.Select(x => x.ToArray()).ToArray(), 0, []);
        List<int> me = [];
        foreach (var value in values)
        {
            value.Add(0);
            me.Add(0);
        }
        values.Add(me);

        return Optimal(0, values.Select(x=>x.ToArray()).ToArray(), 0, []);
    }
}