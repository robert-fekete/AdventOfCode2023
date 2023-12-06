namespace adventofcode2023.Day6
{
    internal class Race
    {
        private readonly long time;
        private readonly long distance;

        public Race(long time, long distance)
        {
            this.time = time;
            this.distance = distance;
        }

        public long CalculateScore()
        {
            (var x1, var x2) = SolveQuadratic(-1, time, -distance);
            var score = x2 - x1;  // The range between the two x-intercepts/roots
            return score;
        }

        private (long, long) SolveQuadratic(long a, long b, long c)
        {
            var d = b * b - 4 * a * c;
            var dRoot = Math.Sqrt(d);
            var x1 = (long)Math.Floor((-b + dRoot) / 2 / a) + 1;
            var x2 = (long)Math.Ceiling((-b - dRoot) / 2 / a);


            return (x1, x2);
        }
    }
}
