using System;
using System.IO;
using System.Runtime.InteropServices;

namespace TicTacToeApp
{
    // 1. STRUCTURE: Represents a simple point on the board
    public struct Move
    {
        public int Row;
        public int Col;

        public Move(int r, int c) { Row = r; Col = c; }
    }

    // 2. UNION: Using FieldOffset to mimic a Union (shared memory)
    // Here, PlayerID and PlayerValue share the same memory space.
    [StructLayout(LayoutKind.Explicit)]
    public class PlayerData
    {
        [FieldOffset(0)] public int PlayerID;
        [FieldOffset(0)] public int PlayerValue; // Overlays the same bits
    }

    class TicTacToe
    {
        // 3. VARIABLES
        private char[,] board = new char[3, 3];
        private char currentPlayer = 'X';
        private string filePath = "game_history.txt";

        public TicTacToe()
        {
            InitializeBoard();
        }

        // 4. FUNCTIONS: Setup the board
        private void InitializeBoard()
        {
            // 5. LOOPS: Nested for-loops to fill the 2D array
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                    board[i, j] = ' ';
            }
        }

        public void Play()
        {
            int turns = 0;
            bool gameOver = false;

            while (!gameOver && turns < 9)
            {
                Console.Clear();
                DrawBoard();
                Console.WriteLine($"Player {currentPlayer}, enter row and col (0-2) separated by space:");

                // 6. EXPRESSIONS & Input
                string input = Console.ReadLine();
                string[] parts = input.Split(' ');

                if (parts.Length == 2 && int.TryParse(parts[0], out int r) && int.TryParse(parts[1], out int c))
                {
                    // 7. CONDITIONALS: Validation
                    if (r >= 0 && r < 3 && c >= 0 && c < 3 && board[r, c] == ' ')
                    {
                        board[r, c] = currentPlayer;
                        turns++;

                        if (CheckWin())
                        {
                            Console.Clear();
                            DrawBoard();
                            string msg = $"Player {currentPlayer} wins!";
                            Console.WriteLine(msg);
                            SaveResult(msg);
                            gameOver = true;
                        }
                        else
                        {
                            // Switch player
                            currentPlayer = (currentPlayer == 'X') ? 'O' : 'X';
                        }
                    }
                    else { Console.WriteLine("Invalid move! Press any key..."); Console.ReadKey(); }
                }
            }

            if (!gameOver)
            {
                Console.WriteLine("It's a draw!");
                SaveResult("Draw");
            }
        }

        private void DrawBoard()
        {
            Console.WriteLine("  0 1 2");
            for (int i = 0; i < 3; i++)
            {
                Console.Write(i + " ");
                for (int j = 0; j < 3; j++)
                {
                    Console.Write(board[i, j] + (j < 2 ? "|" : ""));
                }
                Console.WriteLine(i < 2 ? "\n  -----" : "");
            }
        }

        private bool CheckWin()
        {
            // Check rows, columns, and diagonals
            for (int i = 0; i < 3; i++)
            {
                if (board[i, 0] != ' ' && board[i, 0] == board[i, 1] && board[i, 1] == board[i, 2]) return true;
                if (board[0, i] != ' ' && board[0, i] == board[1, i] && board[1, i] == board[2, i]) return true;
            }
            if (board[0, 0] != ' ' && board[0, 0] == board[1, 1] && board[1, 1] == board[2, 2]) return true;
            if (board[0, 2] != ' ' && board[0, 2] == board[1, 1] && board[1, 1] == board[2, 0]) return true;
            return false;
        }

        // 8. FILE I/O: Writing to a file
        private void SaveResult(string result)
        {
            try
            {
                File.AppendAllText(filePath, $"{DateTime.Now}: {result}\n");
                Console.WriteLine($"Result saved to {filePath}");
                
                // Reading back the history
                Console.WriteLine("\n--- Game History ---");
                string history = File.ReadAllText(filePath);
                Console.WriteLine(history);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error saving to file: " + ex.Message);
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            TicTacToe game = new TicTacToe();
            game.Play();
        }
    }
}