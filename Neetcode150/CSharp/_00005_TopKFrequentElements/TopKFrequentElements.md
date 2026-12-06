# Top K elements

## The Question
Given an integer array nums and an integer k, return the k most frequent elements within the array.

The test cases are generated such that the answer is always unique.

You may return the output in any order.

Example 1:

Input: nums = [1,2,2,3,3,3], k = 2

Output: [2,3]
Example 2:

Input: nums = [7,7], k = 1

Output: [7]
Constraints:

1 <= nums.length <= 10^4.
-1000 <= nums[i] <= 1000
1 <= k <= number of distinct elements in nums.

## Top K Frequent Elements
The key to this one is a bucket sort. Whilst it used the most memory we have a relatively small range of values so that we can get away with it. The algorithm runs through the list making a dictionary representative of frequencies and makes not of the highest one. It then makes a list of int arrays which store those dictionary values by their frequency. The arrays position mirrors that of a frequency so we know the higher ones are at the end of the array and the lower ones at the start. We then reverse traverse from the end populating our array of values to return as we go and keeping count of how many we have added. It runs at O(n) time since k will be a fraction of n and O(n) space complexity due to creating the dictionary (for the most part the frequency array will be smaller but will in worse case scenarios also be n size).