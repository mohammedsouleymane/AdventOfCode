using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aoc2026
{
    internal class Day08
    {
        private static List<string> Instructions = Util.ReadFile("/day08/input");

        public static string Password()
        {
            var seed = Instructions[0].Split(" ")[1];
            var start = int.Parse(Instructions[1].Split(" ")[2]);
            var length = int.Parse(Instructions[2].Split(" ")[2]);

            var i = 0;
            while(seed.Length < start + length)
            {
                seed += seed[i..( i +i + 1)].Reverse().ToStr();
                i++;
            }
            start--;
            return seed[start..(start + length)];
        }

        // jumps to the index in the seed string, and returns the character at that index
        private static char CharAt(string seed, long index)
        {
            while (seed.Length < index)
            {
                var (step, end) = Step(index - seed.Length);
                var offset = end - (index - seed.Length);

                index = step + offset ;
            }

            return seed[((int)index) - 1];
        }

        private static (int, long) Step(long index) 
        {
            var n = (long)Math.Ceiling(
                (Math.Sqrt(8.0 * index + 1) - 1) / 2
            );

            long l = n * (n + 1) / 2;

            return ((int)n, l);
        }


        public static string UpdatePassword()
        {
            var add = 100000000000000;
            var seed = Instructions[0].Split(" ")[1];
            var start = int.Parse(Instructions[1].Split(" ")[2]);
            var length = int.Parse(Instructions[2].Split(" ")[2]);



            var pass = "";
            for (long i = start + add ; i < start+ add + length; i++)
            {
                pass += CharAt(seed, i);
            }
 
            return pass;
        }
    }
}
