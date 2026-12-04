namespace Aoc2026
{
    internal class Day03
    {
        private static readonly char[,] Map = Util.ReadFile("/day03/input").ToCharMatrix();

        private static List<((int,int), (int, int))> GetPairs(List<(int, int)> coordinates)
        {
            List<((int, int), (int, int))> pairs = [];
            for (int i = 0; i < coordinates.Count; i++)
            {
                for (int j = i + 1; j < coordinates.Count; j++)
                {
                    pairs.Add(((coordinates[i].Item1, coordinates[i].Item2), (coordinates[j].Item1, coordinates[j].Item2)));
                }
            }
            return pairs;
        }
        
        public static int Squares()
        {
            int squares = 0;
            HashSet<(int x, int y)> coordinates = [];

            for (int x = 0; x < Map.GetLength(0); x++)
            {
                for (int y = 0; y < Map.GetLength(1); y++)
                {
                    if (Map[x, y] == '#')
                    {
                        coordinates.Add((x, y));
                    }
                }
            }

            var horizontals = coordinates.GroupBy(x => x.x).Select(x=> x.ToList()).ToArray(); // group by x coordinate, so we can find horizontal lines



            for (int i = 0; i < horizontals.Length; i++)
            {



                ((int x, int y), (int x, int y))[] pairs = [.. GetPairs(horizontals[i])]; // get all pairs of points in the horizontal line
                for (int j = i+1; j < horizontals.Length; j++)
                {
                    var pairs2 = GetPairs(horizontals[j]);

                    for (int k = 0; k < pairs.Length; k++)
                    {

                        var left = pairs[k].Item1;
                        var right = pairs[k].Item2;
                        var diff = right.y - left.y; // calculate the distance between the two points, this will be the distance between all the adjacent points in the square
                        var left2 = left.Add((diff, 0)); 
                        var right2 = right.Add((diff, 0));

                        if(pairs2.Contains((left2, right2)) )
                        {
                            squares++;
                        }
        
                    }

                }
            }

            return squares;
        }



        public static int RotatedSquares()
        {
            int squares = 0;
            HashSet<(int x, int y)> coordinates = [];

            for (int x = 0; x < Map.GetLength(0); x++)
            {
                for (int y = 0; y < Map.GetLength(1); y++)
                {
                    if (Map[x, y] == '#')
                    {
                        coordinates.Add((x, y));
                    }
                }
            }

            HashSet<((double, double), (double, double), (double, double), (double, double))> visited = [];



            // basically we need to find 2 points, and then check if the other 2 points exist in the set (rotating the current side 90 degrees)
            for (int i = 0; i < coordinates.Count; i++)
            {
                var left = coordinates.ElementAt(i);
                for (int j = i+1; j < coordinates.Count; j++)
                {
                 
                    var right = coordinates.ElementAt(j);
                    var deltax = right.x - left.x;
                    var deltay = right.y - left.y;
                    var left2 = (left.x - deltay, left.y + deltax);
                    var right2 = (right.x - deltay, right.y + deltax);
                    List<(int, int)> square = [left, right, left2, right2];
                    var sorted = square.OrderBy(x => x.Item1).ThenBy(x => x.Item2).ToList();
                
                    if (visited.Contains((sorted[0], sorted[1], sorted[2], sorted[3])))
                        continue;
                    if (coordinates.Contains(left2) && coordinates.Contains(right2) )
                        squares++;
                    
  
                    visited.Add((sorted[0], sorted[1], sorted[2], sorted[3]));

                   
                }
            }
            return squares;
        }
    }
}
