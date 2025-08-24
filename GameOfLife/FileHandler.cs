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

        /// <summary>
        /// Reads a file and returns its content as a string, ignoring lines that start with '#'.
        /// Returns an empty string if an error occurs.
        /// </summary>
        /// <param name="filePath"> The path to the file to read.</param>
        /// <returns>String containing file contents</returns>
        public static string ReadFile(string filePath)
        {
            try
            {
                var lines = System.IO.File.ReadLines(filePath)
                    .Where(line => !line.TrimStart().StartsWith('#'));
                return string.Join(Environment.NewLine, lines);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading file: {ex.Message}");
                return string.Empty;
            }
        }

        /// <summary>
        /// Writes the specified content to a file at the given path.
        /// </summary>
        /// <param name="filePath"> The path to the file to write.</param>
        /// <param name="content"> The content to write to the file.</param>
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

        /// <summary>
        /// Saves the current state of the GameBoard to a file.
        /// Can overwrite existing files.
        /// 
        /// Format:
        /// line 1: [Width] [Height]
        /// line 2: [Radius] [BirthMin] [BirthMax] [SurvivalMin] [SurvivalMax]
        /// lines 3 to Height+2: Board rows with <see cref="AliveCell"/> for alive cells and <see cref="DeadCell"/> for dead cells, no separators
        /// </summary>
        /// <param name="gameBoard"> The GameBoard instance to save.</param>
        /// <param name="filePath"> The path to the file to save the game state.</param>
        public static void SaveGame(GameBoard gameBoard, string filePath)
        {
            StringBuilder sb = new();
            sb.AppendLine($"{gameBoard.Size.Width} {gameBoard.Size.Height}");
            sb.AppendLine($"{gameBoard.Rule.Radius} {gameBoard.Rule.Birth.min} {gameBoard.Rule.Birth.max} {gameBoard.Rule.Survival.min} {gameBoard.Rule.Survival.max}");
            for (int y = 0; y < gameBoard.Size.Height; y++)
            {
                for (int x = 0; x < gameBoard.Size.Width; x++)
                {
                    sb.Append(gameBoard.IsCellAlive(x, y) ? AliveCell : DeadCell);
                }
                sb.AppendLine();
            }
            if (gameBoard.usingCustomOffsets)
            {
                var offsets = gameBoard.NeighborOffsets.Aggregate("", (acc, offset) => acc + $"{offset.dx},{offset.dy} ").Trim();
                sb.AppendLine(offsets);
            }
            WriteFile(filePath, sb.ToString());
        }

        /// <summary>
        /// Loads a GameBoard from a file.
        /// Parses the file format as described in <see cref="SaveGame(GameBoard, string)"/>.
        /// If the file is invalid or an error occurs, returns null.
        /// </summary>
        /// <param name="filePath">Path to the file to load</param>
        /// <returns><see cref="GameBoard"/> instance of the loaded board, null if errors occur</returns>
        public static GameBoard? LoadGame(string filePath)
        {
            try
            {
                string[] lines = ReadFile(filePath).Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);

                var sizeParts = lines[0].Split(' ').Select(int.Parse).ToArray();
                var ruleParts = lines[1].Split(' ').Select(int.Parse).ToArray();
                if (sizeParts.Length != 2 || ruleParts.Length != 5) throw new Exception("Invalid file format - Rule and Size");

                var size = (sizeParts[0], sizeParts[1]);
                GameBoard loadedGameBoard = new(size);
                loadedGameBoard.SetRule(
                    ruleParts[0], // Radius
                    (ruleParts[1], ruleParts[2]), // Birth (min, max)
                    (ruleParts[3], ruleParts[4])  // Survival (min, max
                    );

                for (int y = 0; y < size.Item2; y++)
                {
                    if (y + 2 >= lines.Length) throw new Exception("Invalid file format - Board lines count");
                    string line = lines[y + 2];
                    if (line.Length != size.Item1) throw new Exception("Invalid file format - Board lines length");
                    for (int x = 0; x < size.Item1; x++)
                    {
                        loadedGameBoard.SetCell(x, y, line[x] == AliveCell);
                    }
                }
                if (lines.Length > size.Item2 + 2)
                {
                    var offsetParts = lines[size.Item2 + 2].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    var offsets = new List<(int dx, int dy)>();
                    foreach (var part in offsetParts)
                    {
                        var coords = part.Split(',').Select(int.Parse).ToArray();
                        if (coords.Length != 2) throw new Exception("Invalid file format - Offset coordinates");
                        offsets.Add((coords[0], coords[1]));
                    }
                    loadedGameBoard.UseCustomNeighborOffsets(offsets);
                }
                else
                {
                    loadedGameBoard.UseRadiusNeighborOffsets();
                }
                return loadedGameBoard;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading game: {ex.Message}");
                return null;
            }
        }
    }
}
