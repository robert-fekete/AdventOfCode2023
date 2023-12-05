namespace adventofcode2023.Day5
{
    internal class Map
    {
        private readonly Range[] ranges;

        public Map(IEnumerable<Range> ranges)        {
            this.ranges = ranges.OrderBy(r => r.Start).ToArray();
        }

        internal IEnumerable<Range> GetNextRanges(IEnumerable<Range> ranges)
        {
            var newRanges = new List<Range>();
            foreach (var range in ranges)
            {
                var splits = range.GetSplits(this.ranges);
                newRanges.AddRange(splits);
            }
            return newRanges;
        }

        internal long GetNextValue(long value)
        {

            foreach (var range in ranges)
            {
                if (range.Includes(value))
                {
                    return range.Convert(value);
                }
            }

            return value;
        }
    }
}
