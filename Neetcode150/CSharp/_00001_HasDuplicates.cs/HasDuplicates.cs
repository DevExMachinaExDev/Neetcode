using System;
using System.Collections.Generic;

public class Solution 
{
    public bool hasDuplicateFastestWithHashSet(int[] nums) 
    {
        HashSet<int> found = [with(nums.Length)];

        foreach (int i in nums)
        {
            if(found.Contains(i))
                return true;
            
            found.Add(i);
        }

        return false;
    }

}