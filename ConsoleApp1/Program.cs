using System;
using System.Collections.Generic;

namespace ChessMovesApp
{
    public class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Введите шахматную фигуру и её положение (например: King e4 или Queen d1 или Rook a1 или Bishop c4).");
                Console.WriteLine("Поддерживаемые фигуры: King, Queen, Rook, Bishop.");
                Console.WriteLine("Для выхода введите 'exit'.");
                string input = Console.ReadLine();

                if (input.ToLower() == "exit") break;

                try
                {
                    var (piece, position) = ParseInput(input);
                    if (piece == null || position == null)
                    {
                        Console.WriteLine("Неверный ввод. Попробуйте снова.");
                        continue;
                    }

                    List<string> moves = GetPossibleMoves(piece, position);
                    if (moves.Count == 0)
                    {
                        Console.WriteLine("Нет возможных ходов или фигура не поддерживается.");
                    }
                    else
                    {
                        Console.WriteLine($"Возможные ходы для {piece} на {position}:");
                        foreach (var move in moves)
                        {
                            Console.WriteLine(move);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}. Попробуйте снова.");
                }
            }
        }

        public static (string piece, string position) ParseInput(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return (null, null);

            string[] parts = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 2) return (null, null);

            string piece = parts[0];
            string position = parts[1];

            if (position.Length != 2 || !char.IsLetter(position[0]) || !char.IsDigit(position[1])) return (null, null);
            char file = char.ToLower(position[0]);
            int rank;
            if (!int.TryParse(position[1].ToString(), out rank)) return (null, null);
            if (file < 'a' || file > 'h' || rank < 1 || rank > 8) return (null, null);

            return (piece, position);
        }

        public static List<string> GetPossibleMoves(string piece, string position)
        {
            switch (piece.ToLower())
            {
                case "king":
                    return GetKingMoves(position);
                case "queen":
                    return GetQueenMoves(position);
                case "rook":
                    return GetRookMoves(position);
                case "bishop":
                    return GetBishopMoves(position);
                default:
                    return new List<string>();
            }
        }

        public static List<string> GetKingMoves(string position)
        {
            List<string> moves = new List<string>();
            char file = position[0];
            int rank = int.Parse(position[1].ToString());

            int[] dFiles = { -1, 0, 1, -1, 1, -1, 0, 1 };
            int[] dRanks = { -1, -1, -1, 0, 0, 1, 1, 1 };


            for (int i = 0; i < 8; i++)
            {
                char newFile = (char)(file + dFiles[i]);
                int newRank = rank + dRanks[i];
                if (IsValidPosition(newFile, newRank))
                {
                    moves.Add($"{newFile}{newRank}");
                }
            }
            return moves;
        }

        public static List<string> GetQueenMoves(string position)
        {
            List<string> moves = new List<string>();
            moves.AddRange(GetRookMoves(position));
            moves.AddRange(GetBishopMoves(position));
            return moves;
        }

        public static List<string> GetRookMoves(string position)
        {
            List<string> moves = new List<string>();
            char file = position[0];
            int rank = int.Parse(position[1].ToString());

            for (char f = 'a'; f <= 'h'; f++)
            {
                if (f != file) moves.Add($"{f}{rank}");
            }
            for (int r = 1; r <= 8; r++)
            {
                if (r != rank) moves.Add($"{file}{r}");
            }
            return moves;
        }

        public static List<string> GetBishopMoves(string position)
        {
            List<string> moves = new List<string>();
            char file = position[0];
            int rank = int.Parse(position[1].ToString());

            for (int d = 1; d <= 7; d++)
            {
                if (IsValidPosition((char)(file + d), rank + d)) moves.Add($"{(char)(file + d)}{rank + d}");
                if (IsValidPosition((char)(file + d), rank - d)) moves.Add($"{(char)(file + d)}{rank - d}");
                if (IsValidPosition((char)(file - d), rank + d)) moves.Add($"{(char)(file - d)}{rank + d}");
                if (IsValidPosition((char)(file - d), rank - d)) moves.Add($"{(char)(file - d)}{rank - d}");
            }
            return moves;
        }

        static bool IsValidPosition(char file, int rank)
        {
            return file >= 'a' && file <= 'h' && rank >= 1 && rank <= 8;
        }
    }
}
