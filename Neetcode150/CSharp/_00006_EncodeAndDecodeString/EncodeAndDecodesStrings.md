# Encode and decode strings

## Question

Design an algorithm to encode a list of strings to a string. The encoded string is then sent over the network and is decoded back to the original list of strings.

Machine 1 (sender) has the function:

String encode(List<String> strs) {
    // ... your code
    return encoded_string;
}
Machine 2 (receiver) has the function:

List<String> decode(String encoded_string) {
    // ... your code
    return decoded_strs;
}
So Machine 1 does:

String encoded_string = encode(strs);
and Machine 2 does:

List<String> decoded_strs = decode(encoded_string);
decoded_strs in Machine 2 should be the same as the input strs in Machine 1.

Implement the encode and decode methods.

Example 1:

Input: strs = ["Hello","World"]

Output: ["Hello","World"]
Explanation:

Solution solution = new Solution();
String encoded_string = solution.encode(strs);

// Machine 1 ---encoded_string---> Machine 2

List<String> decoded_strs = solution.decode(encoded_string);

Example 2:

Input: strs = [""]

Output: [""]

Constraints:

0 <= strs.length < 100
0 <= strs[i].length < 200
strs[i] contains any possible characters out of 256 valid ASCII characters.

Follow up: Could you write a generalized algorithm to work on any possible set of characters?

## Explanation
I was only able in the time frame to answer this with reserving one of the characters for use for encoding and i am sure that there are ways of encoding this that do not require you to have to do that. The way it works is essentially it shifts the chars value by 1 and then when it comes across where another string should be it does the simple thing of leaving the escape character '/0' in the string it creates. That way when we decode the string later we know that when we hit this we are to create a new string in the list. It runs with optimal time and space complexity of O(N) but requires the use of this character which i will have to look into a way of not having to do this but did not have time at the time of answering.