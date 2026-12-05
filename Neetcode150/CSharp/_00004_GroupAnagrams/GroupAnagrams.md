# Group anagrams

## The question
Given an array of strings strs, group all anagrams together into sublists. You may return the output in any order.

An anagram is a string that contains the exact same characters as another string, but the order of the characters can be different.

Example 1:

Input: strs = ["act","pots","tops","cat","stop","hat"]

Output: [["hat"],["act", "cat"],["stop", "pots", "tops"]]
Example 2:

Input: strs = ["x"]

Output: [["x"]]
Example 3:

Input: strs = [""]

Output: [[""]]
Constraints:

1 <= strs.length <= 10000.
0 <= strs[i].length <= 100
strs[i] is made up of lowercase English letters.

## Explanation
This is a little bit of a tricky one and I was torn between a simpler version using sorting and a version working on a similar principle to hashing. I'm sure there is also a better solutions using better hash mathematics than this one as well, but i choce the one using a unique signature.
The basics of it are that it goes through each string and gets the char counts of each type of char. From this we need unique values to add to a map so we build a string using the numbers of chars with # between to prevent the chars interfering with eachother. We then have a string that is unique to that char count to add to a dictionary to group the anagrams together. Its then simply a matter of just taking all the elements in each dictionary place and putting it into a list of string lists. It runs at O(nk) and has space complexity O(nk).

## Alternatives
As mentioned the simpler version of this would be to do something similar but instead of using counts and a unique identifier in a map we could just use the string sorted as a unique identifier. However the problem is that sorting every string every time would mean that every string would be O(k log k) to first sort before using as the key. However it would arguably more understandable and maintainable.