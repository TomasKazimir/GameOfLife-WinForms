using System.Diagnostics;
using System.Text;

namespace GameOfLife
{
    /// <summary>
    /// Exception thrown when a game file format is invalid.
    /// </summary>
    public class GameFileFormatException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GameFileFormatException"/> class with a specified error message.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public GameFileFormatException(string message) : base(message) { }
    }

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
            if (gameBoard.UsingCustomOffsets)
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

                if (lines.Length < 2)
                    throw new GameFileFormatException("File does not contain enough lines for size and rule.");

                var sizeParts = lines[0].Trim().Split(' ').Select(int.Parse).ToArray();
                var ruleParts = lines[1].Trim().Split(' ').Select(int.Parse).ToArray();
                if (sizeParts.Length != 2)
                    throw new GameFileFormatException("First line must contain exactly two numbers (width and height).");
                if (ruleParts.Length != 5)
                    throw new GameFileFormatException("Second line must contain exactly five numbers (rule parameters).");

                var size = (sizeParts[0], sizeParts[1]);
                if (lines.Length < size.Item2 + 2)
                    throw new GameFileFormatException("File does not contain enough lines for the board grid.");

                GameBoard loadedGameBoard = new(size);
                Rule rule = new(ruleParts[0], (ruleParts[1], ruleParts[2]), (ruleParts[3], ruleParts[4]));
                loadedGameBoard.SetRule(rule);

                for (int y = 0; y < size.Item2; y++)
                {
                    string line = lines[y + 2];
                    if (line.Length != size.Item1)
                        throw new GameFileFormatException($"Line {y + 3} does not match expected width ({size.Item1}).");
                    for (int x = 0; x < size.Item1; x++)
                    {
                        if (line[x] != DeadCell && line[x] != AliveCell)
                            throw new GameFileFormatException($"Invalid cell character '{line[x]}' at ({x},{y}).");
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
                        if (coords.Length != 2) throw new GameFileFormatException("Invalid file format - Offset coordinates");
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
            catch (GameFileFormatException ex)
            {
                Debug.WriteLine($"File format error: {ex.Message}");
                return null;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error loading game: {ex.Message}");
                return null;
            }
        }
    }
}
