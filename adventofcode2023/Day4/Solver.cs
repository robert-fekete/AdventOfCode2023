using AdventOfCode.Framework;
using System.Collections.Generic;

namespace adventofcode2023.Day4
{
    [Solver]
    public class Solver : ISolver
    {
        public Solver(int day) => DayNumber = day;

        public int DayNumber { get; }

        public string FirstExpected => "18619";

        public string SecondExpected => "8063216";

        public ITestSuite GetFirstTests()
        {
            return new TestBuilder()
                .AddTestCase(new[]
                {
                    "Card 1: 41 48 83 86 17 | 83 86  6 31 17  9 48 53",
                    "Card 2: 13 32 20 16 61 | 61 30 68 82 17 32 24 19",
                    "Card 3:  1 21 53 59 44 | 69 82 63 72 16 21 14  1",
                    "Card 4: 41 92 73 84 69 | 59 84 76 51 58  5 54 83",
                    "Card 5: 87 83 26 28 32 | 88 30 70 12 93 22 82 36",
                    "Card 6: 31 18 13 56 72 | 74 77 10 23 35 67 36 11",
                }, "13")
                .AddTest(ExecuteFirst)
                .Build();
        }

        public ITestSuite GetSecondTests()
        {
            return new TestBuilder()
                .AddTestCase(new[]
                {
                    "Card 1: 41 48 83 86 17 | 83 86  6 31 17  9 48 53",
                    "Card 2: 13 32 20 16 61 | 61 30 68 82 17 32 24 19",
                    "Card 3:  1 21 53 59 44 | 69 82 63 72 16 21 14  1",
                    "Card 4: 41 92 73 84 69 | 59 84 76 51 58  5 54 83",
                    "Card 5: 87 83 26 28 32 | 88 30 70 12 93 22 82 36",
                    "Card 6: 31 18 13 56 72 | 74 77 10 23 35 67 36 11",
                }, "30")
                .AddTest(ExecuteSecond)
                .Build();
        }

        public string ExecuteFirst(IEnumerable<string> input)
        {
            var cards = ParseInput(input);
            var score = 0;
            foreach((var _, var winning, var have) in cards)
            {
                var cardScore = 0;
                foreach (var number in have)
                {
                    if (winning.Contains(number))
                    {
                        if (cardScore == 0)
                        {
                            cardScore = 1;
                        }
                        else
                        {
                            cardScore *= 2;
                        }
                    }
                }
                score += cardScore;
            }
            return score.ToString();
        }

        public string ExecuteSecond(IEnumerable<string> input)
        {
            var cards = ParseInput(input);
            var cardAmounts = new Dictionary<int, int>();
            foreach((var id, var _, var _) in cards)
            {
                cardAmounts[id] = 1;
            }

            foreach ((var id, var winning, var have) in cards)
            {
                var cardScore = 0;
                foreach (var number in have)
                {
                    if (winning.Contains(number))
                    {
                        cardScore++;
                    }
                }
                if (cardScore == 0)
                {
                }
                else
                {
                    for(int i = 0; i < cardScore; i++)
                    {
                        var key = id + i + 1;
                        if (cardAmounts.ContainsKey(key))
                        {
                            cardAmounts[key] += cardAmounts[id];
                        }
                    }
                }
            }
            return cardAmounts.Values.Sum().ToString();
        }

        private static IEnumerable<(int, List<int>, List<int>)> ParseInput(IEnumerable<string> input)
        {
            var result = new List<(int, List<int>, List<int>)>();
            foreach(var line in input)
            {
                var numbers = line.Split(":");
                var id = int.Parse(numbers[0].Split(" ")[^1].Trim());
                var numberParts = numbers[1].Trim().Split("|");
                var winning = numberParts[0].Trim().Split(" ").Where(n => !string.IsNullOrEmpty(n)).Select(int.Parse);
                var have = numberParts[1].Trim().Split(" ").Where(n => !string.IsNullOrEmpty(n)).Select(int.Parse);
                result.Add((id, new List<int>(winning), new List<int>(have)));
            }

            return result;
        }
    }
}
