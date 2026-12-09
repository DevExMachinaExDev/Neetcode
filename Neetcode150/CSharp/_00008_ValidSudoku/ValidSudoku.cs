public class Solution 
{
    public bool IsValidSudoku(char[][] board)
    {
        bool[] rowSeen = new bool[9];
        bool[,] colSeen = new bool[9, 9];
        bool[,] boxSeen = new bool[3, 9];

        for (int row = 0; row < 9; row++)
        {
            Array.Fill(rowSeen, false); // reset row array every row

            if (row % 3 == 0)
                Array.Clear(boxSeen, 0, boxSeen.Length); // Reset box checking array every 3

            for (int col = 0; col < 9; col++)
            {
                char cell = board[row][col];

                if (cell == '.')
                    continue;

                int digit = cell - '1';
                int box = col / 3;

                if (rowSeen[digit] || colSeen[col, digit] || boxSeen[box, digit])      
                    return false;
                
                rowSeen[digit] = true;
                colSeen[col, digit] = true;
                boxSeen[box, digit] = true;
            }
        }

        return true;
    }
}