using AdventOfCode.Framework;

namespace adventofcode2023.Day7
{
    [Solver]
    public class Solver : ISolver
    {
        public Solver(int day) => DayNumber = day;

        public int DayNumber { get; }

        public string FirstExpected => "248113761";

        public string SecondExpected => "246285222";

        public ITestSuite GetFirstTests()
        {
            return new TestBuilder()
                .AddTestCase(new[]
                {
                    "32T3K 765",
                    "T55J5 684",
                    "KK677 28",
                    "KTJJT 220",
                    "QQQJA 483",
                    "JKATQ 10",
                }, "8630")
                .AddTestCase(new[]
                {
                    "77788 10",
                    "77888 100"
                }, "210")
                .AddTestCase(new[]
                {
                    "33332 100",
                    "2AAAA 10"
                }, "210")
                .AddTest(ExecuteFirst)
                .Build();
        }

        public ITestSuite GetSecondTests()
        {
            return new TestBuilder()
                .AddTestCase(new[]
                {
                    "32T3K 765",
                    "T55J5 684",
                    "KK677 28",
                    "KTJJT 220",
                    "QQQJA 483",
                }, "5905")
                .AddTest(ExecuteSecond)
                .Build();
        }

        public string ExecuteFirst(IEnumerable<string> input)
        {
            var classifier = new HandClassifier(false);
            var faceCardValues = new Dictionary<char, int>()
            {
                { 'T', 10 },
                { 'J', 11 },
                { 'Q', 12 },
                { 'K', 13 },
                { 'A', 14 },
            };

            var hands = ParseInput(input, classifier, faceCardValues);
            var total = SolveForHands(hands);

            return total.ToString();
        }

        public string ExecuteSecond(IEnumerable<string> input)
        {
            var classifier = new HandClassifier(true);
            var faceCardValues = new Dictionary<char, int>()
            {
                { 'T', 10 },
                { 'J', 1 },
                { 'Q', 12 },
                { 'K', 13 },
                { 'A', 14 },
            };
            var hands = ParseInput(input, classifier, faceCardValues);
            var total = SolveForHands(hands);

            return total.ToString();
        }

        private static long SolveForHands(IEnumerable<(Hand, long)> hands)
        {
            var sorted = hands.OrderBy(h => h.Item1).ToArray();

            var total = 0L;
            for (int i = 0; i < sorted.Length; i++)
            {
                total += (i + 1) * sorted[i].Item2;
            }

            return total;
        }

        private static IEnumerable<(Hand, long)> ParseInput(IEnumerable<string> input, HandClassifier classifier, Dictionary<char, int> faceCardValues)
        {
            var result = new List<(Hand, long)>();
            foreach (var line in input)
            {
                var parts = line.Split(" ");
                var cards = parts[0];
                var hand = new Hand(cards.Select(c => new CardLabel(c, faceCardValues)), classifier);

                result.Add((hand, long.Parse(parts[1])));
            }

            return result;
        }
    }
}
