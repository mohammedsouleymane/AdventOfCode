using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aoc2026
{
    internal class Day07
    {
        private static readonly List<string> Locations = Util.ReadFile("/day07/input");

        private static void FindAllConnectionsToX()
        {
            HashSet<string> known = ["X"];
            var c = 0;

            while (known.Count != c)
            {
                c = known.Count;
                foreach (var line in Locations)
                {
                    if(known.Where(x => line.Contains(x)).Any())
                    {
                        var parts = line.Split("is ");
                        if (line.Contains("at"))
                        {
                            var coords = parts[1][3..].Split(",");
                            known.Add(parts[0].Trim());
                        }
                        else if (line.Contains("between"))
                        {
                            var betweenParts = parts[1].Replace("between ", "").Split(" and ");
                            known.Add(parts[0].Trim());
                            known.Add(betweenParts[0]);
                            known.Add(betweenParts[1]);
                        }
                        else if (line.Contains("from"))
                        {
                            var fromParts = parts[1].Split(" from ");
                            known.Add(parts[0].Trim());
                            known.Add(fromParts[1].Trim());
                        }
                    }

                   
                }
               
            }
            
        }

        public static (int,int) ParseLocations()
        {
            Dictionary<string, (int,int)> known = [];
            Dictionary<string, (string,string)> between = [];
            Dictionary<(string,string), (int, int)> from = [];
            FindAllConnectionsToX();
            foreach (var line in Locations)
            {
                var parts = line.Split("is ");
                if (line.Contains("at"))
                {
                    var coords = parts[1][3..].Split(",");
                    known[parts[0].Trim()] = (int.Parse(coords[0]), int.Parse(coords[1]));

                }
                else if (line.Contains("between"))
                {
                    var betweenParts = parts[1].Replace("between ","").Split(" and ");
                    between[parts[0].Trim()] = (betweenParts[0], betweenParts[1]);
                }
                else if (line.Contains("from"))
                {
                    var fromParts = parts[1].Split(" from ");
                    var offset = fromParts[0].Split(",");
                    from[(fromParts[1].Trim(), parts[0].Trim())] = (int.Parse(offset[0]), int.Parse(offset[1]));
                }

            }

            var cc = known.Count;
            while (!known.ContainsKey("X"))
            {
                List<string> bRemove = [];
                foreach (var item in between)
                {
                    var toCal = item.Key;
                    var from1 = item.Value.Item1;
                    var from2 = item.Value.Item2;
                    if (known.ContainsKey(from1) && known.ContainsKey(from2))
                    {
                        var x = (known[from1].Item1 + known[from2].Item1) / 2;
                        var y = (known[from1].Item2 + known[from2].Item2) / 2;
                        known[toCal] = (x, y);
                        bRemove.Add(toCal);
                    }
    
                }
                foreach (var item in bRemove)
                {
                    between.Remove(item);
                }

                List<(string, string)> fRemove = [];
                foreach (var ((A,B), (L,R)) in from)
                {

                    if(known.ContainsKey(A))
                    {
                        var (x, y) = known[A];

                        known[B] = (x+L, y+R);
                        fRemove.Add((A, B));
                    }
                }

                foreach (var item in fRemove)
                {
                    from.Remove(item);
                }

                if (known.Count == cc)
                {
                    var llll = known.OrderBy(x=> x.Key);
                    Console.WriteLine("Stuck");
                    break;
                }

                cc = known.Count;
            }
            return known["X"];
        }
    }
}
