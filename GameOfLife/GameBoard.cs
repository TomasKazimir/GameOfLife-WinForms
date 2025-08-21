using System;

namespace GameOfLife
{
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
    public class GameBoard
    {
        public (int Width, int Height) Size { get; }
        public bool[,] Board { get; private set; }
        public Rule Rule { get; private set; }
        public int Generation { get; private set; } = 0;
        public bool Wrapping { get; set; } = false;

        public GameBoard((int w, int h) size)
        {
            Size = size;
            Board = new bool[size.w, size.h];
            Rule = new Rule(1, (3, 3), (2, 3)); // Default game of life rule
        }

        public void SetCell(int x, int y, bool alive)
        {
            Board[x, y] = alive;
        }

        public int CountNeighbors(int x, int y, int radius)
        {
            int count = 0;
            for (int dy = -radius; dy <= radius; dy++)
            {
                for (int dx = -radius; dx <= radius; dx++)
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
                    if (Board[nx, ny])
                        count++;
                }
            }
            return count;
        }

        public void Clear()
        {
            Board = new bool[Size.Width, Size.Height];
            Generation = 0;
        }

        public void SetRule(int radius, (int min, int max) birth, (int min, int max) survival)
        {
            Rule = new Rule(radius, birth, survival);
        }

        public bool WillCellSurviveOrBeBorn(int x, int y)
        {
            int neighbors = CountNeighbors(x, y, Rule.Radius);
            return Board[x, y] ? neighbors >= Rule.Survival.min && neighbors <= Rule.Survival.max
                               : neighbors >= Rule.Birth.min && neighbors <= Rule.Birth.max;
        }

        public void NextGeneration()
        {
            var next = new bool[Size.Width, Size.Height];
            for (int y = 0; y < Size.Height; y++)
            {
                for (int x = 0; x < Size.Width; x++)
                {
                    int neighbors = CountNeighbors(x, y, Rule.Radius);
                    if (Board[x, y])
                        next[x, y] = neighbors >= Rule.Survival.min && neighbors <= Rule.Survival.max;
                    else
                        next[x, y] = neighbors >= Rule.Birth.min && neighbors <= Rule.Birth.max;
                }
            }
            Board = next;
            Generation++;
        }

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
