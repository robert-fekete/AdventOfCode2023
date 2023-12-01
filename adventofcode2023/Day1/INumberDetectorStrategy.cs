namespace adventofcode2023.Day1
{
    internal interface INumberDetectorStrategy
    {
        PatternMatch Match(string chars, int index);
    }
}