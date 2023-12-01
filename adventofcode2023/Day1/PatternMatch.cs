namespace adventofcode2023.Day1
{
    internal class PatternMatch
    {
        private PatternMatch() 
        {
            IsMatch = false;
        }

        public PatternMatch(int value)
        {
            Value = value;
            IsMatch = true;
        }

        public bool IsMatch { get; }
        public int Value { get; }

        public static PatternMatch NoMatch { get; } = new PatternMatch();
    }
}
