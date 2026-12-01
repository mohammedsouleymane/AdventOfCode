namespace Aoc2015;

public class Day11
{
    private static readonly char[] Password = "vzbxxzaa".ToCharArray(); // initial input vzbxkghb gives vzbxxyzz 
    //part two was to give second password which has to start from vzbxxzaa 

    public static string NewPassword()
    {

        while (!Check(Password.ToStr()))
        {
            var i = Password.Length - 1;
            var curr = Password[i] == 'z' ? 'a': (char) (Password[i] + 1);
            Password[i] = curr;
            while (curr == 'a')
            {
                i--;
                curr = Password[i] == 'z' ? 'a': (char) (Password[i] + 1);
                Password[i] = curr;
            }
        }
      
        

        return Password.ToStr();
    }
    
    
    private static bool Check(string password)
    {
        const string alphabet = "abcdefghijklmnopqrstuvwxyz";
        var seq = false;
        if (password.Contains('i') || password.Contains('o') || password.Contains('l')) return false;
        for (var i = 0; i < password.Length - 3; i++)
        {
            if (!alphabet.Contains(password[i .. (i + 3)])) continue;
            seq = true;
            break;
        }

        if (!seq) return false;
        HashSet<int> z = [];
        foreach (var c in alphabet)
        {
            if (!password.Contains($"{c}{c}")) continue;
            var l = password.IndexOf($"{c}{c}", StringComparison.Ordinal);
            z.Add(l);
            z.Add(l + 1);
            if (z.Count > 3) return true;
        }

        return false;
    }
}