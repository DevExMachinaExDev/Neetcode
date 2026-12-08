# Product of array except self

## Question

Products of Array Except Self
Medium
Topics
Company Tags
Hints
Given an integer array nums, return an array output where output[i] is the product of all the elements of nums except nums[i].

Each product is guaranteed to fit in a 32-bit integer.

Follow-up: Could you solve it in 
O
(
n
)
O(n) time without using the division operation?

Example 1:

Input: nums = [1,2,4,6]

Output: [48,24,12,8]
Example 2:

Input: nums = [-1,0,1,2,3]

Output: [0,-6,0,0,0]
Constraints:

2 <= nums.length <= 100,000
-30 <= nums[i] <= 30
The product of any prefix or suffix of nums is guaranteed to fit in a 32-bit integer.

## Explanation
Full disclosure I already knew this question before answering. It is a good question for teaching you that when all of your values rely and all the other values a left and a right sweep may still be possible to retain O(n) time complexity. It essentally works because all the product of the left and the right are what we need so we can just multiply them by one another from the left then the right. So we just do a normal loop and populate our products as we go and then we do a reverse loop multiplying by the other product. It also has O(n) space complexity as all it creates is the array to return and a few small variables.