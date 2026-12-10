public class Solution 
{
    public int LongestConsecutiveHashSet(int[] nums)
    {
        if (nums.Length == 0)
            return 0;

        HashSet<int> numsLookupTable = [.. nums];

        int longest = 0;

        foreach (int num in numsLookupTable)
        {
            if (!numsLookupTable.Contains(num - 1))
            {
                int currentNum = num;
                int currentLength = 1;

                while (numsLookupTable.Contains(currentNum + 1))
                {
                    currentNum++;
                    currentLength++;
                }

                longest = Math.Max(longest, currentLength);
            }
        }

        return longest;
    }
}