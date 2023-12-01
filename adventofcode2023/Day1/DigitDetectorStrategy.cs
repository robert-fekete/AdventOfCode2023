namespace adventofcode2023.Day1
{
    internal class DigitDetectorStrategy : INumberDetectorStrategy
    {
        public PatternMatch Match(string chars, int index)
        {
            if (char.IsDigit(chars[index]))
            {
                return new PatternMatch(chars[index] - '0');
            }
            else
            {
                return PatternMatch.NoMatch;
            }
        }
    }
}