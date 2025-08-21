using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GameOfLife
{
    internal class FileHandler
    {
        private static readonly char DeadCell = '0';
        private static readonly char AliveCell = '1';

        public static string ReadFile(string filePath)
        {
            try
            {
                var lines = System.IO.File.ReadLines(filePath)
                    .Where(line => !line.TrimStart().StartsWith("#"));
                return string.Join(Environment.NewLine, lines);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading file: {ex.Message}");
                return string.Empty;
            }
        }
        public static void WriteFile(string filePath, string content)
        {
            try
            {
                System.IO.File.WriteAllText(filePath, content);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error writing to file: {ex.Message}");
            }
        }

        public static void SaveGame(GameBoard gameBoard, string filePath)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"{gameBoard.Size.Width} {gameBoard.Size.Height}");
            sb.AppendLine($"{gameBoard.Rule.Radius} {gameBoard.Rule.Birth.min} {gameBoard.Rule.Birth.max} {gameBoard.Rule.Survival.min} {gameBoard.Rule.Survival.max}");
            for (int y = 0; y < gameBoard.Size.Height; y++)
            {
                for (int x = 0; x < gameBoard.Size.Width; x++)
                {
                    sb.Append(gameBoard.Board[x, y] ? AliveCell : DeadCell);
                }
                sb.AppendLine();
            }
            WriteFile(filePath, sb.ToString());
        }

        public static GameBoard? LoadGame(string filePath)
        {
            try
            {
                string[] lines = ReadFile(filePath).Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

                var sizeParts = lines[0].Split(' ').Select(int.Parse).ToArray();
                var ruleParts = lines[1].Split(' ').Select(int.Parse).ToArray();
                if (sizeParts.Length != 2 || ruleParts.Length != 5) throw new Exception("Invalid file format - Rule and Size");

                var size = (sizeParts[0], sizeParts[1]);
                GameBoard gameBoard = new GameBoard(size);
                gameBoard.SetRule(ruleParts[0], (ruleParts[1], ruleParts[2]), (ruleParts[3], ruleParts[4]));

                for (int y = 0; y < size.Item2; y++)
                {
                    if (y + 2 >= lines.Length) throw new Exception("Invalid file format - Board lines count");
                    string line = lines[y + 2];
                    if (line.Length != size.Item1) throw new Exception("Invalid file format - Board lines length");
                    for (int x = 0; x < size.Item1; x++)
                    {
                        gameBoard.SetCell(x, y, line[x] == AliveCell);
                    }
                }
                return gameBoard;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading game: {ex.Message}");
                return null;
            }
        }
    }
}
