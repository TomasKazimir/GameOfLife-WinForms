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
    public struct Rule(int radius, (int min, int max) birth, (int min, int max) survival)
    {
        /// <summary>
        /// The distance to check for neighbors.
        /// </summary>
        public int Radius { get; set; } = radius;

        /// <summary>
        /// The minimum and maximum number of neighbors required for a dead cell to become alive.
        /// </summary>
        public (int min, int max) Birth { get; set; } = birth;

        /// <summary>
        /// The minimum and maximum number of neighbors required for a live cell to remain alive.
        /// </summary>
        public (int min, int max) Survival { get; set; } = survival;
    }
}
