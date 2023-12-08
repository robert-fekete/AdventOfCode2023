namespace adventofcode2023.Day8
{
    internal class Map
    {
        private readonly Dictionary<string, Node> nodes = new();
        public Map(IEnumerable<Node> nodes)
        {
            foreach(var node in nodes)
            {
                this.nodes[node.Id] = node;
            }
        }

        public Node GetNode(string id) => nodes[id];

        internal Node GetHumanStartingNode()
        {
            return nodes.Values.First(n => n.IsHumanStartingNode);
        }
        internal IEnumerable<Node> GetGhostStartingNodes()
        {
            return nodes.Values.Where(n => n.IsGhostStartingNode);
        }
    }
}
