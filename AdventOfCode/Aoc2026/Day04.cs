namespace Aoc2026
{
    internal class Day04
    {
        private static readonly List<string> Barcodes = Util.ReadFile("/day04/input");

        private static bool Match(string barcode, string prefix)
        {
            var min = Math.Min(barcode.Length, prefix.Length);
            for (int i = 0; i < min; i++)
            {
                if (prefix[i] == '?' || barcode[i] == '?') continue;
                if (barcode[i] != prefix[i]) return false;
            }
            return true;
        }

        private static bool Check(List<char[]> chunks)  // compares each substring with each other, if they all match, then the barcode is valid
        {
            for (int i = 0; i < chunks.Count; i++)
            {
                for (int j = 0; j < chunks.Count; j++)
                {
                    if (!Match(chunks[i].ToStr(), chunks[j].ToStr()))
                        return false;
                }
            }
            return true;
        }
        public static int FewestInstructions()
        {
            var total = 0;

            foreach (var barcode in Barcodes)
            {
                for (int i = 1; i <= barcode.Length; i++)
                {
                    var chunks = barcode.Chunk(i).ToList();
                    if (Check(chunks))
                    {
                        total += i;
                        break;
                    }

                }
            }
            return total;
        }

        public static int FewestInstructionsOneBarcode()
        {
            var total = 0;
            var barcode = Barcodes.ToStr();

            for (int i = 1; i <= barcode.Length; i++)
            {
                var chunks = barcode.Chunk(i).ToList();
                if (Check(chunks))
                {
                    total += i;
                    break;
                }

            }


            return total;
        }
    }
}
