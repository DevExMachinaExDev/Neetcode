# Valid sudoku

## Question
You are given a 9 x 9 Sudoku board board. A Sudoku board is valid if the following rules are followed:

Each row must contain the digits 1-9 without duplicates.
Each column must contain the digits 1-9 without duplicates.
Each of the nine 3 x 3 sub-boxes of the grid must contain the digits 1-9 without duplicates.
Return true if the Sudoku board is valid, otherwise return false

Note: A board does not need to be full or be solvable to be valid.

Example 1:



Input: board =
[["1","2",".",".","3",".",".",".","."],
 ["4",".",".","5",".",".",".",".","."],
 [".","9","8",".",".",".",".",".","3"],
 ["5",".",".",".","6",".",".",".","4"],
 [".",".",".","8",".","3",".",".","5"],
 ["7",".",".",".","2",".",".",".","6"],
 [".",".",".",".",".",".","2",".","."],
 [".",".",".","4","1","9",".",".","8"],
 [".",".",".",".","8",".",".","7","9"]]

Output: true
Example 2:

Input: board =
[["1","2",".",".","3",".",".",".","."],
 ["4",".",".","5",".",".",".",".","."],
 [".","9","1",".",".",".",".",".","3"],
 ["5",".",".",".","6",".",".",".","4"],
 [".",".",".","8",".","3",".",".","5"],
 ["7",".",".",".","2",".",".",".","6"],
 [".",".",".",".",".",".","2",".","."],
 [".",".",".","4","1","9",".",".","8"],
 [".",".",".",".","8",".",".","7","9"]]

Output: false
Explanation: There are two 1's in the top-left 3x3 sub-box.

Constraints:

board.length == 9
board[i].length == 9
board[i][j] is a digit 1-9 or '.'.

## Explanation
This one is all about how much work we can do on a single visit to an element. Getting an O(n) time visiting every array element is not too hard but its tempting to do this by doing three sets of checks, first running through for the horizontal, then the vertical then the box. By trading a little memory we are able to stor values so that we can do all of the checks and/or storage as we visit an element so that we only have to traverse the array once. This solution makes use of that. It traverses horizontally so we only need to store the 9 values to check against for each row then we can check the boxes in rows of 3 so we just store a 3 * 9 array for that and we unfortunately need to store the full 9 * 9 bools to check the columns as we only know them once we reach the end. This solution is technically time complexity O(1) and O(1) space complexity. Mainly due to the sudoku being the same size every time but really we are visiting every element once so its a little deceptive.

## Alternatives
The best alternative to this is that it is begging for some bitmasking instead of using the bool arrays here as it would save more memory, however giving time constraints and the arguable maintainability issues that would arise from this I omitted it from the solution. Additionally versions of this could definitely be made that are more robust and expandable given we know the size of the grid and the boxes etc, but since sudoku is a pretty standardized problem i think the hardcoded variables are fine.