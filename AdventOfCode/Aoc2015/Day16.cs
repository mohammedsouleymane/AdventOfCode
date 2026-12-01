namespace Aoc2015;

public class Day16
{
    private static  List<List<string>> AuntSues = Util.ReadFile("/day16/input").Select(x=> x.Split(" ")[2..].ToStr(" ").Split(", ").ToList()).ToList() ;
    private static List<string> TickerTape = Util.ReadFile("/day16/ticker");

    public static int FindAunt()
    {
        var z = AuntSues.Select((x,i) => (x.Intersect(TickerTape),i))
      
            .OrderByDescending(x => x.Item1.Select(l => int.Parse(l.Split(": ")[1])).Sum());
        return 0;
    }
}