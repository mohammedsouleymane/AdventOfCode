using System.Text.Json;
using System.Text.RegularExpressions;

namespace Aoc2015;

public static class Day12
{
    private static string input = Util.ReadFile("/day12/input").First();

    public static int SumNumbers(string inn = "")
    {
        return inn == "" ? Regex.Matches(input, @"-?\d+").Sum(x=> int.Parse(x.Value)) : Regex.Matches(inn, @"-?\d+").Sum(x=> int.Parse(x.Value));
    }

    public static int SumNumbersNoRed()
    {


        Stack<char> brackets = [];
        
        HashSet<string> rest = [];
        while (input.Contains(@":""red"""))
        {
            var i = input.IndexOf(@":""red""");
            var open = i;
            brackets.Push('}');
            while (brackets.Any()) // looks the the objects open bracket
            {
                open--;
                if (input[open] == '{')
                    brackets.Pop();
                if(input[open] == '}')
                    brackets.Push('}');
            }

            var close = i;
            brackets.Push('{');
            while (brackets.Any()) // looks for the objects closing bracket
            {
                close++;
                if (input[close] == '}')
                    brackets.Pop();
                if(input[close] == '{')
                    brackets.Push('{');
            }
            
            input = input.Replace(input[open..(close+1)], "");
        }

        return SumNumbers(input);
    }
    
}