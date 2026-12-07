public class Solution
{
    private static char splitChar = '\0';

    public string Encode(IList<string> strs)
    {
        StringBuilder toReturn = new();

        foreach (string s in strs)
        {
            foreach (char c in s)
            {
                toReturn.Append((char)(c + 1));
            }

            toReturn.Append(splitChar);
        }

        return toReturn.ToString();
    }

    public List<string> Decode(string s)
    {
        List<StringBuilder> builders = [ new StringBuilder() ];

        int currentString = 0;

        foreach (char c in s)
        {
            if (c == splitChar)
            {
                currentString++;
                builders.Add(new StringBuilder());
                continue;
            }

            builders[currentString].Append((char)(c - 1));
        }

        builders.RemoveAt(builders.Count - 1);

        List<string> toReturn = [];

        foreach (StringBuilder sb in builders)
        {
            toReturn.Add(sb.ToString());
        }

        return toReturn;
    }
}
