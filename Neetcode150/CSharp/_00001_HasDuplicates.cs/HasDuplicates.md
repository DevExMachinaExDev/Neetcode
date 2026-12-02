# Has duplicates Explanation

## The question

Given an integer array nums, return true if any value appears more than once in the array, otherwise return false.

Example 1:

Input: nums = [1, 2, 3, 3]

Output: true

Example 2:

Input: nums = [1, 2, 3, 4]

Output: false
Constraints:

0 <= nums.length <= 10^5
-10^9 <= nums[i] <= 10^9


## Explanation
The given answer was given as the fastest possible time complexity using a hash set to store the values we already have. The has set stores the values in a hash lookup tables that uses math to look up the element that the given item has in the array. A Set will only allow one type of each value within it in this case an integer. Therefore we can check every time if the value already exists within the set and if it does we can say that there are duplicates. It runs at O(n) time complexity as it runs through the array once and has O(n) space complexity.

## Alternatives
If space was more of a concern than time complexity we could also run a generic sort and then run through checking if any where the same next to eachother, there is also the fact that we could write a custom sort algorithm that as it sorts checks what is around it for O(nlogn) worst case scenario and an earlier exit some of the time and we could also go the full brute force approach and have it check the entire array for every element for O(N ^ 2) time complexity. All of these could provide O(1) space complexity at the cost of time complexity.