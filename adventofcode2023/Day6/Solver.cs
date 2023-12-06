using AdventOfCode.Framework;
using System.Collections.Generic;

namespace adventofcode2023.Day6
{
    [Solver]
    public class Solver : ISolver
    {
        public Solver(int day) => DayNumber = day;

        public int DayNumber { get; }

        public string FirstExpected => "275724";

        public string SecondExpected => "37286485";

        public ITestSuite GetFirstTests()
        {
            return new TestBuilder()
                .AddTestCase(new[]
                {
                    "Time:      7  15   30",
                    "Distance:  9  40  200",
                }, "288")
                .AddTest(ExecuteFirst)
                .Build();
        }

        public ITestSuite GetSecondTests()
        {
            return new TestBuilder()
                .AddTestCase(new[]
                {
                    "Time:      7  15   30",
                    "Distance:  9  40  200",
                }, "71503")
                .AddTest(ExecuteSecond)
                .Build();
        }

        public string ExecuteFirst(IEnumerable<string> input)
        {
            var races = ParseRaces(input);
            var total = 1L;
            foreach (var race in races)
            {
                var score = race.CalculateScore();
                if (score > 0)
                {
                    total *= score;
                }
            }

            return total.ToString();
        }

        public string ExecuteSecond(IEnumerable<string> input)
        {
            var race = ParseRacesWithKerning(input);
            var score = race.CalculateScore();
            return score.ToString();
        }

        private IEnumerable<Race> ParseRaces(IEnumerable<string> input)
        {
            var times = input.First().Split(":")[1].Trim().Split(" ").Where(s => s != "").Select(int.Parse).ToArray();
            var distances = input.Last().Split(":")[1].Trim().Split(" ").Where(s => s != "").Select(int.Parse).ToArray();

            return Enumerable.Range(0, times.Length).Select(i => new Race(times[i], distances[i]));
        }

        private Race ParseRacesWithKerning(IEnumerable<string> input)
        {
            var time = long.Parse(input.First().Split(":")[1].Replace(" ", ""));
            var distance = long.Parse(input.Last().Split(":")[1].Replace(" ", ""));

            return new Race(time, distance);
        }
    }
}
