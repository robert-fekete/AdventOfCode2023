namespace adventofcode2023.Day10.Pipelines
{
    internal class Pipeline
    {
        private readonly Vector startingPosition;
        private readonly Dictionary<Vector, Pipe> pipes;

        public Pipeline(Vector startingPosition, Dictionary<Vector, Pipe> pipes)
        {
            this.startingPosition = startingPosition;
            this.pipes = pipes;
        }

        public HashSet<Vector> GetPipelineParts()
        {
            var startingPosition = this.startingPosition;
            var startingDirection = pipes[startingPosition].DefaultOutflow;

            var positions = new HashSet<Vector>();

            RunPipes(startingPosition, startingDirection, (p, _) => positions.Add(p));

            return positions;
        }

        public HashSet<Vector> GetInsidePoints()
        {
            var pipelineParts = GetPipelineParts();
            var startingPosition = pipelineParts.OrderBy(p => p.X).OrderBy(p => p.Y).First();
            var startingDirection = pipes[startingPosition].DefaultOutflow;

            var guidingPoints = new HashSet<Vector>();

            var offset = new Vector(0, 1);
            RunPipes(startingPosition, startingDirection, (pos, rotate) =>
            {
                var guidingPoint = pos.Add(offset);
                guidingPoints.Add(guidingPoint);

                rotate(offset);

                guidingPoint = pos.Add(offset);
                guidingPoints.Add(guidingPoint);
            });

            var insidePoints = new HashSet<Vector>();
            foreach (var point in guidingPoints)
            {
                if (!pipelineParts.Contains(point))
                {
                    Dfs.FillTheGap(point, p => pipelineParts.Contains(p), insidePoints);
                }
            }

            return insidePoints;
        }

        private void RunPipes(Vector startingPosition, Vector startingDirection, Action<Vector, Action<Vector>> callback)
        {
            var position = startingPosition;
            var direction = startingDirection;
            do
            {
                position = position.Add(direction);
                var nextPipe = pipes[position];

                callback(position, offset => nextPipe.Rotate(direction, offset));

                direction = nextPipe.GetNewDirection(direction);
            }
            while (position != startingPosition);
        }

        public void Print(string[] input)
        {
            var pipelineParts = GetPipelineParts();
            var insidePoints = GetInsidePoints();
            for (int y = 0; y < input.Length; y++)
            {
                for (int x = 0; x < input[y].Length; x++)
                {
                    var pos = new Vector(x, y);
                    if (pipelineParts.Contains(pos))
                    {
                        Console.Write(input[pos.Y][pos.X]);
                    }
                    else if (insidePoints.Contains(pos))
                    {
                        Console.Write("I");
                    }
                    else
                    {
                        Console.Write("O");
                    }
                }
                Console.WriteLine();
            }
        }
    }
}
