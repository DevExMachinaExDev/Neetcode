# Is Anagram

## Question
Given two strings s and t, return true if the two strings are anagrams of each other, otherwise return false.

Two strings are anagrams if they contain the same characters, with each character appearing the same number of times, regardless of order.


Example 1:

Input: s = "racecar", t = "carrace"

Output: true

Example 2:

Input: s = "jar", t = "jam"

Output: false

Example 3:

Input: s = "x", t = "x"

Output: true

Constraints:

1 <= s.length, t.length <= 5 * 10^4
s and t consist of lowercase English letters.

## Solution Explanation

The solution uses the standard method of having some sort of tracker which can track how many seen values there are. Typically in unknown input situations this value would be a map of some kind but given the constraints we know that there can only be 26 values and therefore we can get O(1) space complexity by just using an integer array. We only need to have one array because we can just use addition and subtraction to do the tracking since we are checking if they are all the same. Additionally the fact we are using an array means we avoid potentially expensive hash lookups for this. It runs at O(n) space complexity because all we need do is traverse the array once and the char array once.