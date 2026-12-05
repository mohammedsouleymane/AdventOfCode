namespace Aoc2026
{
    internal class Day05
    {

        private static readonly List<string> Buttons = [.. Util.ReadFile("/day05/input").First().Split(" ")];

        private static long Microwave(string button, string start = "0")
        {
     
                var prev = start;
                if (button.Length == 3)
                {
                    if (start == "0")
                    {
                        start = button[1].ToString();
                    }
                    else
                    {
                        start += button[1];
                    }
                }

                else if (button[1] == '*')
                {
                    start = (long.Parse(start) * long.Parse(button[2].ToString())).ToString();

                }
                else if (button[1] == '/')
                {

                    start = (long.Parse(start) / long.Parse(button[2].ToString())).ToString();

                }
                else if (button[1] == 'o' && start != "0")
                {
                    start = Convert.ToString(long.Parse(start), 8);
                }
                else if (button[1] == 'b' && start != "0")
                {
                    start = start[..^1];
                }
                else
                {
                    start = start.Replace(button[1], button[4]);
                }

                if (start.Length > 4)
                    return long.Parse(prev);

            if (start == "") return 0;
            

            return long.Parse(start);
        }

        public static long MaxThreePresses()
        {
            HashSet<long> numbers = [];
            foreach (var button in Buttons)
            {
                var result = Microwave(button);
                numbers.Add(result);
                foreach (var button2 in Buttons)
                {
                    var result2 = Microwave(button2, result.ToString());
                    numbers.Add(result2);
                    foreach (var button3 in Buttons)
                    {
                        var result3 = Microwave(button3, result2.ToString());
                        numbers.Add(result3);
                    }
                }
            }
            return numbers.Sum();
        }

        // Tried DFS but could't figure out the base case, so Switch to a BFS approach.
        // The idea is to keep track of all the numbers we can reach with a certain amount of presses,
        // and then for each number, we can press any button and get a new number.
        // We keep doing this until we reach a point where we can't reach any new numbers.
        public static long AnyAmountOfPresses()
        {
            HashSet<long> numbers = [0];
            var previousCount = 0;
            var count = 0;
            while (previousCount < numbers.Count)
            {
                previousCount = numbers.Count;

                for (var i = count; i < numbers.Count; i++)
                {
                   
                    foreach (var btn in Buttons)
                    {
                        numbers.Add(Microwave(btn, numbers.ElementAt(i).ToString()));
                    }
                }
                
                count = previousCount;

            }
            return numbers.Sum();
        }
    }
}
