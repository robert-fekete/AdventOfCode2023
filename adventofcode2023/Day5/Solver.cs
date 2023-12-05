using AdventOfCode.Framework;
using System.Collections.Generic;
using System.Diagnostics.Metrics;

namespace adventofcode2023.Day5
{
    [Solver]
    public class Solver : ISolver
    {
        public Solver(int day) => DayNumber = day;

        public int DayNumber { get; }

        public string FirstExpected => "535088217";

        public string SecondExpected => "51399228";

        public ITestSuite GetFirstTests()
        {
            return new TestBuilder()
                .AddTestCase(new[]
                {
                    "seeds: 79 14 55 13",
                    "",
                    "seed-to-soil map:",
                    "50 98 2",
                    "52 50 48",
                    "",
                    "soil-to-fertilizer map:",
                    "0 15 37",
                    "37 52 2",
                    "39 0 15",
                    "",
                    "fertilizer-to-water map:",
                    "49 53 8",
                    "0 11 42",
                    "42 0 7",
                    "57 7 4",
                    "",
                    "water-to-light map:",
                    "88 18 7",
                    "18 25 70",
                    "",
                    "light-to-temperature map:",
                    "45 77 23",
                    "81 45 19",
                    "68 64 13",
                    "",
                    "temperature-to-humidity map:",
                    "0 69 1",
                    "1 0 69",
                    "",
                    "humidity-to-location map:",
                    "60 56 37",
                    "56 93 4",
                }, "35")
                .AddTest(ExecuteFirst)
                .Build();
        }

        public ITestSuite GetSecondTests()
        {
            return new TestBuilder()
                .AddTestCase(new[]
                {
                    "seeds: 82 11 55 13",
                    "",
                    "seed-to-soil map:",
                    "50 98 2",
                    "52 50 48",
                    "",
                    "soil-to-fertilizer map:",
                    "0 15 37",
                    "37 52 2",
                    "39 0 15",
                    "",
                    "fertilizer-to-water map:",
                    "49 53 8",
                    "0 11 42",
                    "42 0 7",
                    "57 7 4",
                    "",
                    "water-to-light map:",
                    "88 18 7",
                    "18 25 70",
                    "",
                    "light-to-temperature map:",
                    "45 77 23",
                    "81 45 19",
                    "68 64 13",
                    "",
                    "temperature-to-humidity map:",
                    "0 69 1",
                    "1 0 69",
                    "",
                    "humidity-to-location map:",
                    "60 56 37",
                    "56 93 4",
                }, "46")
                .AddTest(ExecuteSecond)
                .Build();
        }

        public string ExecuteFirst(IEnumerable<string> input)
        {
            var seeds = ParseSeedNumbers(input.First());
            var maps = ParseMaps(input.Skip(2));
            
            var minLocation = long.MaxValue;
            foreach(var seed in seeds)
            {
                var iterValue = seed;
                foreach(var map in maps)
                {
                    iterValue = map.GetNextValue(iterValue);
                }

                if (iterValue < minLocation)
                {
                    minLocation = iterValue;
                }
            }

            return minLocation.ToString();
        }

        public string ExecuteSecond(IEnumerable<string> input)
        {
            var seedRanges = ParseSeedRanges(input.First());
            var maps = ParseMaps(input.Skip(2));

            var iterRanges = seedRanges;
            foreach(var map in maps)
            {
                iterRanges = map.GetNextRanges(iterRanges);
            }

            var minLocation = iterRanges.Min(r => r.Start);

            return minLocation.ToString();
        }

        private IEnumerable<long> ParseSeedNumbers(string input)
        {
            var seedNumbers = input.Split(":")[1].Trim().Split(" ").Select(long.Parse);
            return seedNumbers;
        }

        private IEnumerable<Range> ParseSeedRanges(string input)
        {
            var seedNumbers = ParseSeedNumbers(input).ToArray();
            var seeds = new List<Range>();
            for (int i = 0; i < seedNumbers.Length; i += 2)
            {
                seeds.Add(new Range(seedNumbers[i], seedNumbers[i] + seedNumbers[i + 1] - 1, 0));
            }

            return seeds;
        }

        private IEnumerable<Map> ParseMaps(IEnumerable<string> input)
        {
            var maps = new List<Map>();
            var ranges = new List<Range>();
            foreach(var line in input)
            {
                if (string.IsNullOrEmpty(line))
                {
                    maps.Add(new Map(ranges));
                    ranges = new List<Range>();
                    continue;
                }
                if (line.Contains("map"))
                {
                    continue;
                }

                var parts = line.Split(" ");
                var destinationStart = long.Parse(parts[0]);
                var sourceStart = long.Parse(parts[1]);
                var length = long.Parse(parts[2]);
                ranges.Add(new Range(sourceStart, sourceStart + length - 1, destinationStart - sourceStart));
            }
            maps.Add(new Map(ranges));

            return maps;
        }
    }
}
