namespace adventofcode2023.Day3.Graph
{
    internal class Graph
    {
        private readonly HashSet<NumberNode> numberNodes = new();
        private readonly HashSet<SymbolNode> symbolNodes = new();
        private readonly Dictionary<SymbolNode, List<NumberNode>> symbolToNumber = new();
        private readonly Dictionary<NumberNode, List<SymbolNode>> numberToSymbol = new();

        public IEnumerable<NumberNode> GetNumberNodes() => numberNodes;
        public IEnumerable<SymbolNode> GetSymbolNodes() => symbolNodes;

        internal void AddEdge(NumberNode numberNode, SymbolNode symbolNode)
        {
            numberNodes.Add(numberNode);
            symbolNodes.Add(symbolNode);
            
            if (!symbolToNumber.ContainsKey(symbolNode))
            {
                symbolToNumber[symbolNode] = new ();
            }
            symbolToNumber[symbolNode].Add(numberNode);

            if (!numberToSymbol.ContainsKey(numberNode))
            {
                numberToSymbol[numberNode] = new ();
            }
            numberToSymbol[numberNode].Add(symbolNode);
        }

        internal IEnumerable<NumberNode> GetNeighbors(SymbolNode node) => symbolToNumber[node];

        internal IEnumerable<SymbolNode> GetNeighbors(NumberNode node) => numberToSymbol[node];
    }
}
