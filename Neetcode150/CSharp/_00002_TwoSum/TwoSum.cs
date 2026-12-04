public class Solution 
{
    public static int[] TwoSum(int[] nums, int target) 
    {
      Dictionary<int, int> found = [with(nums.Length)];

      for (int i = 0; i < nums.Length; i++)
      {
        int complement = target - nums[i];
        if (found.TryGetValue(complement, out int index))
          return [index, i];
     
        else
          found[nums[i]] = i;
      }

      return [-1, -1];
    }
}