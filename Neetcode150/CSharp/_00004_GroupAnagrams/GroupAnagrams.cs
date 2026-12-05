public class Solution 
{
    public List<List<string>> GroupAnagramsSortVersion(string[] strs) 
    {
        // create a dictionary where the left value is the sorted version of a string and the right is unsorted
        // go through the array as you find elements, sort them and add them to the dictionary (multiple will be in the same value).
        // build a list of list string for the final values
        // Do a nested loop that goes through the dictionary and adds all the values to a inner list
        // return the list
    }

    public List<List<string>> GroupAnagramsHashVersion(string[] strs) 
    {
        // create a dictionary where the left value is the hash of an array of ints
        // Go through array and find elements for each one have an array of ints 26 long and run through and do the counts
        // Have a method that converts the counts into a cannonical signature (The tricky part!) either through building a string from the numbers with hashes between for each or a unique hash calculation.
        // Once you have this you use a try
        // Do a loop on this dictionary
    }

}