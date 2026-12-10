# Longest consecutive sequence

## Question

Longest Consecutive Sequence
Medium
Topics
Company Tags
Hints
Given an array of integers nums, return the length of the longest consecutive sequence of elements that can be formed.

A consecutive sequence is a sequence of elements in which each element is exactly 1 greater than the previous element. The elements do not have to be consecutive in the original array.

You must write an algorithm that runs in O(n) time.

Example 1:

Input: nums = [2,20,4,10,3,4,5]

Output: 4
Explanation: The longest consecutive sequence is [2, 3, 4, 5].

Example 2:

Input: nums = [0,3,2,5,4,6,1,1]

Output: 7
Constraints:

0 <= nums.length <= 100,000
-10^9 <= nums[i] <= 10^9

## Longest consecutive solution
Full disclosure I already knew the answer to this before starting and thus i did two different solutions with the time that i had.

### HashSet
This version essentially turns the list into a hashset then goes through every value in the hashset adding 1 and checking if that new value is in the hashset. It would do a lot of repeated work except that it also checks if it is at the start of a sequence by checking what is before it. It runs at O(n) time complexity as it only actually visits each value once and technically only runs through the hashset values twice, once when they are checked to see if they are at the start of a sequence and once to check whether they are in the current sequence. it does however have O(n) space complexity as it needs to recreate the entire array again as a hashset.

### Sorting
Yes its much slower at O(nlogn) for large data sets but it does have two advantages. In smaller data sets it might be faster purely because of the lack of need for repeated hash lookups and 2 it is done in place so if you are allowed to reorganise the array then you would be able to do this at O(1) space complexity where all you are really storing is the value of the previous char. I thought it was worth a mention as in specialised circumstances this can be the better of the two.

