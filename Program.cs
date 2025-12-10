using System;

class TicTacToe
{
    static char[] board = { '0','1','2','3','4','5','6','7','8' };
    static char currentPlayer = 'X';

    static void Main()
    {
        while (true)
        {
            Console.Clear();
            PrintBoard();
            PlayerMove();
            if (CheckWinner())
            {
                Console.Clear();
                PrintBoard();
                Console.WriteLine($"Player {currentPlayer} Wins!");
                break;
            }
            if (Array.IndexOf(board, '0') == -1 && Array.IndexOf(board, '1') == -1 &&
                Array.IndexOf(board, '2') == -1 && Array.IndexOf(board, '3') == -1 &&
                Array.IndexOf(board, '4') == -1 && Array.IndexOf(board, '5') == -1 &&
                Array.IndexOf(board, '6') == -1 && Array.IndexOf(board, '7') == -1 &&
                Array.IndexOf(board, '8') == -1)
            {
                Console.Clear();
                PrintBoard();
                Console.WriteLine("It's a Draw!");
                break;
            }
            currentPlayer = currentPlayer == 'X' ? 'O' : 'X';
        }
    }

    static void PrintBoard()
    {
        Console.WriteLine($"{board[0]} | {board[1]} | {board[2]}");
        Console.WriteLine("--+---+--");
        Console.WriteLine($"{board[3]} | {board[4]} | {board[5]}");
        Console.WriteLine("--+---+--");
        Console.WriteLine($"{board[6]} | {board[7]} | {board[8]}");
        Console.WriteLine();
    }

    static void PlayerMove()
    {
        int move;
        while (true)
        {
            Console.Write($"Player {currentPlayer}, enter position (0-8): ");
            if (int.TryParse(Console.ReadLine(), out move) && move >= 0 && move <= 8 && board[move] != 'X' && board[move] != 'O')
            {
                board[move] = currentPlayer;
                break;
            }
            Console.WriteLine("Invalid move. Try again.");
        }
    }

    static bool CheckWinner()
    {
        int[,] winPatterns = new int[,]
        {
            {0,1,2}, {3,4,5}, {6,7,8},
            {0,3,6}, {1,4,7}, {2,5,8},
            {0,4,8}, {2,4,6}
        };

        for (int i = 0; i < winPatterns.GetLength(0); i++)
        {
            int a = winPatterns[i,0];
            int b = winPatterns[i,1];
            int c = winPatterns[i,2];
            if (board[a] == currentPlayer && board[b] == currentPlayer && board[c] == currentPlayer)
                return true;
        }
        return false;
    }
}
