using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aoc2026
{
    internal class Day09
    {
        private static char[,] Mainboard = Util.ReadFile("/day09/input").ToCharMatrix();
        private static Dictionary<char, (int, int)> directions = new()
            {
                {'U',(-1,0)},
                {'D',(1,0)},
                {'L',(0,-1)},
                {'R',(0,1)}
            };
        private static Dictionary<char, List<char>> tiles = new()
            {

                {'|', new List<char>{'U','D'}},
                {'-', new List<char>{'L','R'}},
                {'F', new List<char>{'D','R'}},
                {'J', new List<char>{'U','L'}},
                {'L', new List<char>{'U','R'}},
                {'7', new List<char>{'D','L'}}
            };

        private static Dictionary<char, int> time = new()
        {
            { '|', 2},
            { '-', 3 },
            { 'F', 5 },
            { '7', 7 },
            { 'L', 11 },
            { 'J', 13}



        };
        private static char Options((int row, int col) position)
        {
            var tile = Mainboard[position.row, position.col];
            //var dir = tiles[tile].Select(d => directions[d]);
            var options = new List<char>();
            foreach (var (key, val) in directions)
            {
                var nextTile = position.Add(val);

                if (Mainboard.InBounds(nextTile))
                {
                    var nextTileChar = Mainboard.GetElementAt(nextTile);

                    if (nextTileChar == '#')
                        continue;
                    if (key == 'U' && (nextTileChar == '.' || nextTileChar == '|' || nextTileChar == 'F' || nextTileChar == '7'))
                        options.Add(key);
                    if (key == 'D' && (nextTileChar == '.' || nextTileChar == '|' || nextTileChar == 'J' || nextTileChar == 'L'))
                        options.Add(key);
                    if (key == 'L' && (nextTileChar == '.' || nextTileChar == '-' || nextTileChar == 'F' || nextTileChar == 'L'))
                        options.Add(key);
                    if (key == 'R' && (nextTileChar == '.' || nextTileChar == '-' || nextTileChar == 'J' || nextTileChar == '7'))
                        options.Add(key);
                }
            }

            if (options.Count > 2)
                options = [.. options.Where(x => Mainboard.GetElementAt(position.Add(directions[x])) != '.')];



            if (options.Count != 2)
                return '.';


            foreach (var (key, val) in tiles)
            {
                if (val.ToStr() == options.ToStr())
                    return key;
            }

            return '.';
        }

        public static long Deduce()
        {
            var changed = true;

            while (changed)
            {
                changed = false;
                for (int i = 0; i < Mainboard.GetLength(0); i++)
                {
                    for (int j = 0; j < Mainboard.GetLength(1); j++)
                    {
                        if (Mainboard[i, j] == '.')
                        {
                            var option = Options((i, j));
                            if (option != '.')
                            {
                                Mainboard[i, j] = option;
                                changed = true;
                            }
                        }
                    }
                }

            }

            long printTime = 0;
            for (int i = 0; i < Mainboard.GetLength(0); i++)
            {
                for (int j = 0; j < Mainboard.GetLength(1); j++)
                {
                    var positionFactor = (i + 1L) + (j * 1000L);
                    if (Mainboard[i, j] is '.' or '#')
                        continue;
         
                    printTime += positionFactor * time[Mainboard[i, j]];

                }
            }


            return printTime;
        }

        private static void CreateLoop()
        {

        }
    }
}
