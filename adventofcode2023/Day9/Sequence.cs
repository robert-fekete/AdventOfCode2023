namespace adventofcode2023.Day9
{
    internal class Sequence
    {
        private readonly List<long> numbers;

        public Sequence(IEnumerable<long> numbers)
        {
            this.numbers = numbers.ToList();
        }

        public bool IsAllZeros => numbers.All(n => n == 0);
        public long Last => numbers[^1];

        public void AddNumberWithDiff(long diff)
        {
            numbers.Add(numbers[^1] + diff);
        }

        public Sequence GenerateDiffSequence()
        {
            var prev = numbers[0];
            var newSequence = new List<long>();
            for(int i = 1; i < numbers.Count; i++)
            {
                newSequence.Add(numbers[i] - prev);
                prev = numbers[i];
            }

            return new Sequence(newSequence);
        }
    }
}
