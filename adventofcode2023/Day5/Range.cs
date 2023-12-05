using System.Diagnostics;

namespace adventofcode2023.Day5
{
    [DebuggerDisplay("{Start}->{end} +{offset}")]
    internal class Range
    {
        private readonly long offset;
        private readonly long end;

        public Range(long start, long end, long offset)
        {
            this.Start = start;
            this.offset = offset;
            this.end = end;
        }

        public long Start { get; }

        public bool Intersects(Range other)
        {
            return (Start < other.Start && end >= other.Start) ||
                (Start <= other.end && end > other.end) ||
                (other.Start <= Start && end <= other.end) ||
                (Start <= other.end &&  other.end <= end);
        }

        public bool Includes(long value)
        {
            return Start <= value && value <= end;
        }

        public IEnumerable<Range> GetSplits(Range[] others)
        {
            var splits = new List<Range>();
            var overlapStart = 0;
            var hadOverlap = false;
            for (int i = 0; i < others.Length; i++)
            {
                if (others[i].Intersects(this))
                {
                    hadOverlap = true;
                    overlapStart = i;
                    break;
                }
            }

            if (!hadOverlap)
            {
                splits.Add(this);
                return splits;
            }

            var position = Start;
            var otherIndex = overlapStart;
            while (position <= end)
            {
                if (otherIndex >= others.Length)
                {
                    splits.Add(new Range(position, end, offset));
                    position = end + 1;
                    continue;
                }

                var other = others[otherIndex];
                if (position < other.Start)
                {
                    splits.Add(new Range(position, other.Start - 1, offset));
                    position = other.Start;
                    continue;
                }
                else
                {
                    var splitEnd = Math.Min(end, other.end);
                    var newStart = other.Convert(position);
                    var newEnd = other.Convert(splitEnd);
                    splits.Add(new Range(newStart, newEnd, offset));

                    position = splitEnd + 1;
                    otherIndex++;
                }
            }

            return splits;
        }

        public long Convert(long value)
        {
            return value + offset;
        }
    }
}
