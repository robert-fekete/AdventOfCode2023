using System.Diagnostics;

namespace adventofcode2023.Day3.Graph
{
    [DebuggerDisplay("({position.Item1}, {position.Item2}) - {isGearSymbol}")]
    internal class SymbolNode
    {
        private readonly bool isGearSymbol;
        private readonly (int, int) position;
        private readonly Graph graph;

        public SymbolNode(bool isGearSymbol, (int, int) position, Graph graph)
        {
            this.isGearSymbol = isGearSymbol;
            this.position = position;
            this.graph = graph;
        }

        public bool IsGear => isGearSymbol && graph.GetNeighbors(this).Count() == 2;

        public bool IsConnectedTo(NumberNode node)
        {
            return node.IsConnectedTo(position);
        }

        public int GetGearRatio()
        {
            var neighbors = graph.GetNeighbors(this).ToArray();
            return neighbors[0].Value * neighbors[1].Value;
        }
    }
}
