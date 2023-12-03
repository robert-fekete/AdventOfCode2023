using System.Diagnostics;

namespace adventofcode2023.Day3.Graph
{
    [DebuggerDisplay("{Value}")]
    internal class NumberNode
    {
        private readonly (int, int)[] position;
        private readonly Graph graph;

        public NumberNode(int value, (int, int)[] position, Graph graph)
        {
            Value = value;
            this.position = position;
            this.graph = graph;
        }

        public int Value { get; }
        public bool IsEnginePart => graph.GetNeighbors(this).Any();

        internal bool IsConnectedTo((int Row, int Col) symbolPosition)
        {
            return position.Any(p => Math.Abs(p.Item1 - symbolPosition.Row) <= 1 && Math.Abs(p.Item2 - symbolPosition.Col) <= 1);
        }
    }
}
