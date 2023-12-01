namespace adventofcode2023.Day1.Trie
{
    public class Node
    {
        private readonly Dictionary<char, Node> edges = new();
        public Node()
        {
            IsTerminal = false;
        }

        public Node(int value)
        {
            Value = value;
            IsTerminal = true;
        }

        public int Value { get; }
        public bool IsTerminal { get; }

        internal void AddTerminalNode(char letter, int value)
        {
            var newNode = new Node(value);
            edges.Add(letter, newNode);
        }

        internal Node? GetNextNode(char letter)
        {
            if (edges.ContainsKey(letter))
            {
                return edges[letter];
            }
            return null;
        }

        internal Node GetOrAddNextNode(char letter)
        {
            if (edges.ContainsKey(letter))
            {
                return edges[letter];
            }

            return AddNonTerminalNode(letter);
        }

        private Node AddNonTerminalNode(char letter)
        {
            var newNode = new Node();
            edges.Add(letter, newNode);
            return newNode;
        }
    }
}
