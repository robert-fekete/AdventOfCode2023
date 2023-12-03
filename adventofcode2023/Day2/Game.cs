namespace adventofcode2023.Day2
{
    internal class Game
    {
        private readonly IEnumerable<CubeSet> reveals;

        public Game(int id, IEnumerable<CubeSet> reveals)
        {
            Id = id;
            this.reveals = reveals;
        }
        public int Id { get; }

        public bool IsPossibleGame(CubeSet maximumCubes)
        {
            var minCoverage = GetMinimumCoverage();
            return minCoverage.SmallerThanEqualTo(maximumCubes);
        }

        public CubeSet GetMinimumCoverage()
        {
            return reveals.Aggregate((acc, next) => next.GetMinimumReveal(acc));
        }
    }
}
