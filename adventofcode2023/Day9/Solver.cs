using AdventOfCode.Framework;
using System.Collections.Generic;

namespace adventofcode2023.Day9
{
    [Solver]
    public class Solver : ISolver
    {
        public Solver(int day) => DayNumber = day;

        public int DayNumber { get; }

        public string FirstExpected => "2038472161";

        public string SecondExpected => "1091";

        public ITestSuite GetFirstTests()
        {
            return new TestBuilder()
                .AddTestCase(new[]
                {
                    "0 3 6 9 12 15",
                    "1 3 6 10 15 21",
                    "10 13 16 21 30 45",
                }, "114")
                .AddTest(ExecuteFirst)
                .Build();
        }

        public ITestSuite GetSecondTests()
        {
            return new TestBuilder()
                .AddTestCase(new[]
                {
                    "0 3 6 9 12 15",
                    "1 3 6 10 15 21",
                    "10 13 16 21 30 45",
                }, "2")
                .AddTest(ExecuteSecond)
                .Build();
        }

        public string ExecuteFirst(IEnumerable<string> input)
        {
            var sequences = ParseSequences(input, false);
            var total = 0L;
            foreach(var sequence in sequences)
            {
                total += FindNext(sequence);
            }

            return total.ToString();
        }

        public string ExecuteSecond(IEnumerable<string> input)
        {
            var sequences = ParseSequences(input, true);
            var total = 0L;
            foreach (var sequence in sequences)
            {
                total += FindNext(sequence);
            }

            return total.ToString();
        }

        private static long FindNext(Sequence sequence)
        {
            var sequences = new Stack<Sequence>();
            var current = sequence;
            while (!current.IsAllZeros)
            {
                sequences.Push(current);
                current = current.GenerateDiffSequence();
            }

            var diff = 0L;
            while (sequences.Any())
            {
                current = sequences.Pop();
                current.AddNumberWithDiff(diff);
                diff = current.Last;
            }

            return diff;
        }

        private static IEnumerable<Sequence> ParseSequences(IEnumerable<string> input, bool isReverse)
        {
            var sequences = new List<Sequence>();
            foreach (var line in input)
            {
                var numbers = line.Split(' ').Select(long.Parse);
                if (isReverse)
                {
                    numbers = numbers.Reverse();
                }
                sequences.Add(new Sequence(numbers));
            }

            return sequences;
        }
    }
}
