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

    public int LongestConsecutiveSorted(int[] nums)
    {
        if (nums.Length == 0)
            return 0;

        Array.Sort(nums);

        int longest = 1;
        int currentLength = 1;

        for (int i = 1; i < nums.Length; i++)
        {
            if (nums[i] == nums[i - 1])
                continue;

            if (nums[i] == nums[i - 1] + 1)
                currentLength++;
            else
            {
                longest = Math.Max(longest, currentLength);
                currentLength = 1;
            }
        }

        return Math.Max(longest, currentLength);
    }
}