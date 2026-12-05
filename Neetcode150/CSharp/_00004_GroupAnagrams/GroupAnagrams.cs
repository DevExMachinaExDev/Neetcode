public class Solution 
{
  public List<List<string>> GroupAnagramsHashVersion(string[] strs)
  {
      Dictionary<string, List<string>> uniqueStrings = new();

      int[] charCounts = new int[26];

      for (int i = 0; i < strs.Length; ++i)
      {
          // get char counts
          for (int j = 0; j < strs[i].Length; ++j)
          {
              charCounts[strs[i][j] - 'a']++;
          }

          // build unique signature Value.
          StringBuilder sb = new();

          for (int j = 0; j < charCounts.Length; ++j)
          {
              sb.Append(charCounts[j]);
              sb.Append('#');

              charCounts[j] = 0; // Saves having to reset separately
          }

          string uniqueValue = sb.ToString();

          // add to dictionary
          if (!uniqueStrings.ContainsKey(uniqueValue))
              uniqueStrings.Add(uniqueValue, []);       

          uniqueStrings[uniqueValue].Add(strs[i]);
      }

      // Add dictionary to list
      List<List<string>> result = [];

      foreach (var pair in uniqueStrings)
      {
          result.Add(pair.Value);
      }

      return result;
  }
}