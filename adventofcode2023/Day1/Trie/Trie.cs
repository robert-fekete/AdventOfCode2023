namespace adventofcode2023.Day1.Trie
{
    class Trie
    {
        public Node Root = new();

        public void AddWord(string word, int value)
        {
            var node = Root;
            for (int i = 0; i < word.Length - 1; i++)
            {
                var letter = word[i];
                node = node.GetOrAddNextNode(letter);
            }
            node.AddTerminalNode(word[^1], value);
        }

        public int Lookup(string characters, int index)
        {
            var node = Root;
            for(int iterator = 0; index + iterator < characters.Length; iterator++)
            {
                node = node.GetNextNode(characters[index + iterator]);
                if (node is null)
                {
                    return -1;
                }

                if (node.IsTerminal)
                {
                    return node.Value;
                }
            }

            return -1;
        }
    }
}
