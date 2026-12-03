public class Solution 
{
    public bool IsAnagram(string s, string t)
    {
        // Early return if can't be true.
        if (s.Length != t.Length)
            return false;

        int[] alphabetCounts = new int[26];

        // Populate the counter with values
        for (int i = 0; i < s.Length; ++i)
        {
            alphabetCounts[s[i] - 'a']++;
            alphabetCounts[t[i] - 'a']--;
        }

        // Since counter values either add or subtract all values should be 0;
        foreach (int i in alphabetCounts)
        {
            if (i != 0)
                return false;
        }

        return true;
    }

}