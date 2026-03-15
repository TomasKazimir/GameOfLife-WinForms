namespace GameOfLife
{
    /// <summary>
    /// Represents the game board for Game of Life and similar cellular automaton with configurable rules.
    ///
    /// Provides functionality for managing cell states, board resizing,
    /// neighbor counting, applying rules, stepping generations, and randomization.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="GameBoard"/> class with specified size and default rules.
    /// Default rule for GoL is: Radius=1, Birth=(3,3), Survival=(2,3)
    /// </remarks>
    /// <param name="size"></param>
    public class GameBoard((int w, int h) size)
    {
        /// <summary>
        /// Gets the current board size (width, height).
        /// </summary>
        public (int Width, int Height) Size { get; private set; } = size;

        /// <summary>
        /// 2D Array storing the count of alive neighbors for each cell.
        /// </summary>
        /// <remarks>
        /// After calling <see cref="NextGeneration()"/>, the values
        /// in this array reflect the neighbor counts for the previous generation.
        /// This is an issue when rendering the neighbor counts in a UI,
        /// as they are always one generation behind the actual cell states.
        ///
        /// For accurate neighbor counts at any time (e.g. UI rendering), use <see cref="CountNeighbors(int, int)"/> instead.
        /// </remarks>
        private int[,] neighborCounts = new int[size.w, size.h];

        /// <summary>
        /// 2D Array storing states of each cell
        /// true = alive, false = dead
        /// </summary>
        private bool[,] Board = new bool[size.w, size.h];

        /// <summary>
        /// The rule set determining birth and survival conditions, and radius for neighbor checks
        /// </summary>
        public Rule Rule { get; private set; }

        /// <summary>
        /// Counter for number of generations that have passed
        /// </summary>
        public int Generation { get; private set; } = 0;

        /// <summary>
        /// Gets or sets whether the board wraps around at edges like on the surface of a donut
        /// If true, cells at edges consider opposite edges as neighbors
        /// </summary>
        public bool Wrapping { get; set; } = false;

        /// <summary>
        /// Indicates whether custom neighbor offsets are being used instead of radius-based offsets.
        /// </summary>
        public bool UsingCustomOffsets { get; private set; } = false;

        /// <summary>
        /// Precomputed list of neighbor offsets based on the current rule's radius or custom offsets.
        /// </summary>
        public IReadOnlyList<(int dx, int dy)> NeighborOffsets { get; private set; } = [];

        /// <summary>
        /// Sets the state of a specific cell.
        /// Does not perform bounds checking.
        /// </summary>
        /// <param name="x">X coordinate of a on the board</param>
        /// <param name="y">Y coordinate of a on the board</param>
        /// <param name="state">State to set</param>
        public void SetCell(int x, int y, bool state)
        {
            Board[x, y] = state;
        }

        /// <summary>
        /// Returns whether a specific cell is alive.
        /// </summary>
        /// <param name="x">X coordinate of a on the board</param>
        /// <param name="y">Y coordinate of a on the board</param>
        /// <returns>True if cell is alive, false otherwise</returns>
        public bool IsCellAlive(int x, int y)
        {
            return Board[x, y];
        }

        /// <summary>
        /// Initializes the neighbor offsets based on the current rule's radius.
        /// </summary>
        public void UseRadiusNeighborOffsets()
        {
            var list = new List<(int dx, int dy)>();
            for (int dy = -Rule.Radius; dy <= Rule.Radius; dy++)
                for (int dx = -Rule.Radius; dx <= Rule.Radius; dx++)
                    if (!(dx == 0 && dy == 0))
                        list.Add((dx, dy));
            NeighborOffsets = [.. list];
            UsingCustomOffsets = false;
        }

        /// <summary>
        /// Sets custom neighbor offsets for the board, replacing the default radius-based offsets.
        /// Offsets should be a list of (dx, dy) tuples representing relative neighbor positions.
        /// The cell itself (0, 0) is excluded automatically.
        /// </summary>
        /// <param name="offsets">List of (dx, dy) tuples for custom neighbor positions.</param>
        public void UseCustomNeighborOffsets(List<(int, int)> offsets)
        {
            NeighborOffsets = [.. offsets.Distinct().Where(o => o != (0, 0))];
            UsingCustomOffsets = true;
        }

        /// <summary>
        /// Counts the number of alive neighbors around a given cell.
        /// Supports variable radius and wrapping behavior.
        ///
        /// Cell neighbors are defined as all cells within the square
        /// centered on (x, y) with side length of (2 * radius + 1),
        /// excluding the cell itself.
        ///
        /// If <see cref="Wrapping"/> is true, the board edges wrap around,
        /// meaning cells on one edge consider cells on the opposite edge as neighbors.
        /// </summary>
        /// <remarks>
        /// This method is not intended to be called frequently in performance-critical paths
        /// (the class maintains <see cref="neighborCounts"/> array to optimize generation updates).
        ///
        /// Instead, it is provided for UI display, debugging, or occasional queries.
        /// </remarks>
        /// <param name="x">X coordinate of the cell.</param>
        /// <param name="y">Y coordinate of the cell.</param>
        /// <returns>The number of alive neighbors.</returns>
        public int CountNeighbors(int x, int y)
        {
            int count = 0;

            if (Wrapping)
            {
                foreach (var (dx, dy) in NeighborOffsets)
                {
                    int nx = (x + dx + Size.Width) % Size.Width;
                    int ny = (y + dy + Size.Height) % Size.Height;
                    if (IsCellAlive(nx, ny)) count++;
                }
            }
            else
            {
                foreach (var (dx, dy) in NeighborOffsets)
                {
                    int nx = x + dx;
                    int ny = y + dy;
                    if (nx < 0 || nx >= Size.Width || ny < 0 || ny >= Size.Height) continue;
                    if (IsCellAlive(nx, ny)) count++;
                }
            }

            return count;
        }


        /// <summary>
        /// Sets a new size for the board and copies over existing cell states where possible.
        /// </summary>
        /// <param name="size">Tuple of width and height</param>
        /// <exception cref="ArgumentException"></exception>
        public void SetSize((int Width, int Height) size)
        {
            if (size.Width < 10 || size.Height < 10)
                throw new ArgumentException("Size must be positive and bigger than 10x10");
            Size = size;
            neighborCounts = new int[size.Width, size.Height];
            ResizeBoardPreserveCells();
        }

        /// <summary>
        /// Updates the board to a new size, copying over existing cell states where possible.
        /// Cells are copied to the top-left corner of the new board.
        /// </summary>
        private void ResizeBoardPreserveCells()
        {
            var newBoard = new bool[Size.Width, Size.Height];
            for (int y = 0; y < Math.Min(Size.Height, Board.GetLength(1)); y++)
            {
                for (int x = 0; x < Math.Min(Size.Width, Board.GetLength(0)); x++)
                {
                    newBoard[x, y] = Board[x, y];
                }
            }
            Board = newBoard;
        }

        /// <summary>
        /// Clears the board by setting all cells to dead and resets the generation counter to zero.
        /// </summary>
        public void Clear()
        {
            Board = new bool[Size.Width, Size.Height];
            Generation = 0;
        }

        /// <summary>
        /// Sets a new rule for the game and reinitializes neighbor offsets for the new rule.
        /// See <see cref="Rule"/> for details.
        /// </summary>
        /// <param name="rule">The new rule to apply</param>
        public void SetRule(Rule rule)
        {
            Rule = rule;
        }

        /// <summary>
        /// Determines if a cell at (x, y) will survive or be born in the next generation
        /// </summary>
        /// <param name="x">X coordinate of the cell</param>
        /// <param name="y">Y coordinate of the cell</param>
        /// <returns>True if it will, false otherwise</returns>
        public bool WillCellSurviveOrBeBorn(int x, int y)
        {
            int neighbors = CountNeighbors(x, y);
            return Board[x, y] ? neighbors >= Rule.Survival.min && neighbors <= Rule.Survival.max
                               : neighbors >= Rule.Birth.min && neighbors <= Rule.Birth.max;
        }

        /// <summary>
        /// Advances the board to the next generation by applying the current rules to all cells.
        ///
        /// Creates a new board array to store the next generation states,
        /// applies the rules to each cell, and then replaces the current board with the new one.
        /// </summary>
        public void NextGeneration()
        {
            neighborCounts = new int[Size.Width, Size.Height];

            var next = new bool[Size.Width, Size.Height];
            Parallel.For(0, Size.Height, y =>
            {
                for (int x = 0; x < Size.Width; x++)
                {
                    if (IsCellAlive(x, y)) IncrementNeighbors(x, y);
                }
            });
            Parallel.For(0, Size.Height, y =>
            {
                for (int x = 0; x < Size.Width; x++)
                {
                    next[x, y] = WillCellSurviveOrBeBorn(x, y);
                }
            });
            Board = next;
            Generation++;
        }

        /// <summary>
        /// Increments the neighbor counts for all neighbors of the cell at (x, y).
        /// </summary>
        /// <param name="x">X coordinate on the board</param>
        /// <param name="y">Y coordinate on the board</param>
        private void IncrementNeighbors(int x, int y)
        {
            int nx, ny;
            if (Wrapping)
                foreach (var (dx, dy) in NeighborOffsets)
                {
                    nx = (x + dx + Size.Width) % Size.Width;
                    ny = (y + dy + Size.Height) % Size.Height;
                    Interlocked.Increment(ref neighborCounts[nx, ny]);
                }
            else
                foreach (var (dx, dy) in NeighborOffsets)
                {
                    nx = x + dx;
                    ny = y + dy;
                    if (nx < 0 || nx >= Size.Width || ny < 0 || ny >= Size.Height)
                        continue;
                    Interlocked.Increment(ref neighborCounts[nx, ny]);
                }
        }

        /// <summary>
        /// Counts the total number of alive cells on the board.
        /// </summary>
        /// <returns>Number of alive cells</returns>
        public int GetAliveCellCount()
        {
            int count = 0;
            for (int y = 0; y < Size.Height; y++)
            {
                for (int x = 0; x < Size.Width; x++)
                {
                    if (IsCellAlive(x, y)) count++;
                }
            }
            return count;
        }

        /// <summary>
        /// Randomly fills the board with alive cells based on the specified fill percentage.
        /// </summary>
        /// <param name="fillPercentage">Chance for each cell to be alive (0.0 to 1.0)</param>
        public void Randomize(float fillPercentage = 0.5f)
        {
            Random rand = new();
            for (int y = 0; y < Size.Height; y++)
            {
                for (int x = 0; x < Size.Width; x++)
                {
                    Board[x, y] = rand.NextDouble() < fillPercentage;
                }
            }
            Generation = 0;
        }
    }
}
