namespace adventofcode2023.Day1
{
    internal class WordNumberDetectorStrategy : INumberDetectorStrategy
    {
        private readonly Trie.Trie trie = new();
        public WordNumberDetectorStrategy()
        {
            trie.AddWord("one", 1);
            trie.AddWord("two", 2);
            trie.AddWord("three", 3);
            trie.AddWord("four", 4);
            trie.AddWord("five", 5);
            trie.AddWord("six", 6);
            trie.AddWord("seven", 7);
            trie.AddWord("eight", 8);
            trie.AddWord("nine", 9);
            trie.AddWord("1", 1);
            trie.AddWord("2", 2);
            trie.AddWord("3", 3);
            trie.AddWord("4", 4);
            trie.AddWord("5", 5);
            trie.AddWord("6", 6);
            trie.AddWord("7", 7);
            trie.AddWord("8", 8);
            trie.AddWord("9", 9);
        }

        public PatternMatch Match(string chars, int index)
        {
            var number = MatchWords(chars, index);
            if(number == -1)
            {
                return PatternMatch.NoMatch;
            }

            return new PatternMatch(number);
        }

        private int MatchWords(string chars, int index)
        {
            return trie.Lookup(chars, index);
        }
    }
}