using System;

namespace GameOfLife
{
    /// <summary>
    /// Struct to define the rules of the Game of Life.
    /// 
    /// A rule consists of:
    /// - <see cref="Radius"/>: The distance to check for neighbors.
    /// - <see cref="Birth"/>: A tuple defining the minimum and maximum number of neighbors required for a dead cell to become alive.
    /// - <see cref="Survival"/>: A tuple defining the minimum and maximum number of neighbors required for a live cell to remain alive.
    /// </summary>
    public struct Rule
    {
        public int Radius { get; set; }
        public (int min, int max) Birth { get; set; }
        public (int min, int max) Survival { get; set; }
        public Rule(int radius, (int min, int max) birth, (int min, int max) survival)
        {
            Radius = radius;
            Birth = birth;
            Survival = survival;
        }
    }

    /// <summary>
    /// Represents the game board for Game of Life and similar cellular automaton with configurable rules.
    /// 
    /// Provides functionality for managing cell states, board resizing,
    /// neighbor counting, applying rules, stepping generations, and randomization.
    /// </summary>
    public class GameBoard
    {
        /// <summary>
        /// Gets the current board size (width, height).
        /// </summary>
        public (int Width, int Height) Size { get; private set; }

        /// <summary>
        /// 2D Array storing states of each cell
        /// true = alive, false = dead
        /// </summary>
        public bool[,] Board { get; private set; }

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
        /// Initializes a new instance of the <see cref="GameBoard"/> class with specified size and default rules.
        /// Default rule for GoL is: Radius=1, Birth=(3,3), Survival=(2,3)
        /// </summary>
        /// <param name="size"></param>
        public GameBoard((int w, int h) size)
        {
            Size = size;
            Board = new bool[size.w, size.h];
            Rule = new Rule(1, (3, 3), (2, 3));
        }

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
        /// <param name="x">X coordinate of a on the board</param>
        /// <param name="y">Y coordinate of a on the board</param>
        /// <returns>True if cell is alive, false otherwise</returns>
        public bool IsCellAlive(int x, int y)
        {
            return Board[x, y];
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
        /// <param name="x">X coordinate of the cell.</param>
        /// <param name="y">Y coordinate of the cell.</param>
        /// <param name="radius">Neighbor radius.</param>
        /// <returns>The number of alive neighbors.</returns>
        public int CountNeighbors(int x, int y)
        {
            int count = 0;
            for (int dy = -Rule.Radius; dy <= Rule.Radius; dy++)
            {
                for (int dx = -Rule.Radius; dx <= Rule.Radius; dx++)
                {
                    if (dx == 0 && dy == 0) continue;
                    int nx = x + dx;
                    int ny = y + dy;
                    if (Wrapping)
                    {
                        // Wrap around logic
                        if (nx < 0) nx += Size.Width;
                        else if (nx >= Size.Width) nx -= Size.Width;
                        if (ny < 0) ny += Size.Height;
                        else if (ny >= Size.Height) ny -= Size.Height;
                    }
                    else
                    {
                        // Out of bounds check
                        if (nx < 0 || nx >= Size.Width || ny < 0 || ny >= Size.Height)
                            continue;
                    }
                    if (IsCellAlive(nx, ny))
                        count++;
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
            CopyOldBoard();
        }

        /// <summary>
        /// Updates the board to a new size, copying over existing cell states where possible.
        /// Cells are copied to the top-left corner of the new board.
        /// </summary>
        private void CopyOldBoard()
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
        /// Sets a new rule for the game
        /// See <see cref="Rule"/> for details
        /// </summary>
        public void SetRule(int radius, (int min, int max) birth, (int min, int max) survival)
        {
            Rule = new Rule(radius, birth, survival);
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
        /// aplies the rules to each cell, and then replaces the current board with the new one.
        /// </summary>
        public void NextGeneration()
        {
            var next = new bool[Size.Width, Size.Height];
            for (int y = 0; y < Size.Height; y++)
            {
                for (int x = 0; x < Size.Width; x++)
                {
                    next[x, y] = WillCellSurviveOrBeBorn(x, y);
                }
            }
            Board = next;
            Generation++;
        }

        /// <summary>
        /// Randomly fills the board with alive cells based on the specified fill percentage.
        /// </summary>
        /// <param name="fillPercentage">Chance for each cell to be alive (0.0 to 1.0)</param>
        public void Randomize(float fillPercentage = 0.5f)
        {
            Random rand = new Random();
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
