# Two sum

## The Question

Given an array of integers nums and an integer target, return the indices i and j such that nums[i] + nums[j] == target and i != j.

You may assume that every input has exactly one pair of indices i and j that satisfy the condition.

Return the answer with the smaller index first.

Example 1:

Input: 
nums = [3,4,5,6], target = 7

Output: [0,1]
Explanation: nums[0] + nums[1] == 7, so we return [0, 1].

Example 2:

Input: nums = [4,5,6], target = 10

Output: [0,2]
Example 3:

Input: nums = [5,5], target = 10

Output: [0,1]
Constraints:

2 <= nums.length <= 1000
-10,000,000 <= nums[i] <= 10,000,000
-10,000,000 <= target <= 10,000,000
Only one valid answer exists.

## Explanation

Two sum is a problem that requires understanding of both how a dictionary/map works fundamentally as well as how to do an early return. In this solution we use the fact that we know the end sum we need to pre-emptively put the expected value in the map already so we can quickly look up whether we have found the solution. It passes through the array (or part of the array) once for O(n) time complexity which is necessary when you need to check elements and have unsorted data. It has however a memory complexity also of O(n).

## Alternatives
If we wanted to save on memory complexity we could trade off on time complexity and just do a brute force search checking every element against every other element for O(n^2) time complexity and for O(1) space complexity. If we wanted to reduce time complexity in a real world environment we might already have the data sorted so that we can perform a binary search or similar algorithm.
