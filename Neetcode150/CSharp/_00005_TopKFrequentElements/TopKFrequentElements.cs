public class Solution 
{
  public int[] TopKFrequent(int[] nums, int k)
  {
      // Populate count dictionary and find highest frequency
      Dictionary<int, int> counts = [];
      int maxFrequency = 0;

      foreach (int i in nums)
      {
          counts[i] = counts.TryGetValue(i, out int value) ? value + 1 : 1;

          if (counts[i] > maxFrequency)
              maxFrequency = counts[i];
      }

      // Create a bucket of frequencies and add the values to the frequency array.
      List<int>[] buckets = new List<int>[maxFrequency + 1];

      foreach (var pair in counts)
      {
          int frequency = pair.Value;

          if (buckets[frequency] == null)
              buckets[frequency] = [];

          buckets[frequency].Add(pair.Key);
      }

      // Traverse the bucket array finding the top k values.
      int[] toReturn = new int[k];
      int index = 0;

      for (int i = maxFrequency; i >= 0 && index < k; i--)
      {
          if (buckets[i] == null)
              continue;

          foreach (int num in buckets[i])
          {
              toReturn[index] = num;
              index++;

              if (index == k)
                  break;
          }
      }

      return toReturn;
  }
}
