using AdventOfCode.Framework;
using System.Collections.Generic;

namespace adventofcode2023.Day2
{
    [Solver]
    public class Solver : ISolver
    {
        public Solver(int day) => DayNumber = day;

        public int DayNumber { get; }

        public string FirstExpected => "1867";

        public string SecondExpected => "84538";

        public ITestSuite GetFirstTests()
        {
            return new TestBuilder()
                .AddTestCase(new[]
                {
                    "Game 1: 3 blue, 4 red; 1 red, 2 green, 6 blue; 2 green",
                    "Game 2: 1 blue, 2 green; 3 green, 4 blue, 1 red; 1 green, 1 blue",
                    "Game 3: 8 green, 6 blue, 20 red; 5 blue, 4 red, 13 green; 5 green, 1 red",
                    "Game 4: 1 green, 3 red, 6 blue; 3 green, 6 red; 3 green, 15 blue, 14 red",
                    "Game 5: 6 red, 1 blue, 3 green; 2 blue, 1 red, 2 green",
                }, "8")
                .AddTest(ExecuteFirst)
                .Build();
        }

        public ITestSuite GetSecondTests()
        {
            return new TestBuilder()
                .AddTestCase(new[]
                {
                    "Game 1: 3 blue, 4 red; 1 red, 2 green, 6 blue; 2 green",
                    "Game 2: 1 blue, 2 green; 3 green, 4 blue, 1 red; 1 green, 1 blue",
                    "Game 3: 8 green, 6 blue, 20 red; 5 blue, 4 red, 13 green; 5 green, 1 red",
                    "Game 4: 1 green, 3 red, 6 blue; 3 green, 6 red; 3 green, 15 blue, 14 red",
                    "Game 5: 6 red, 1 blue, 3 green; 2 blue, 1 red, 2 green",
                }, "2286")
                .AddTest(ExecuteSecond)
                .Build();
        }

        public string ExecuteFirst(IEnumerable<string> input)
        {
            var games = Parse(input);
            var maxCubes = new Dictionary<string, int>()
            {
                {"red", 12},
                {"green", 13},
                {"blue", 14},
            };

            var result = 0;
            foreach (var id in games.Keys)
            {
                var isValid = true;
                foreach (var reveal in games[id]) 
                {
                    foreach(var color in reveal.Keys)
                    {
                        if (reveal[color] > maxCubes[color])
                        {
                            isValid = false;
                            break;
                        }
                    }
                }
                if (isValid)
                {
                    result += id;
                }
            }

            return result.ToString();
        }

        public string ExecuteSecond(IEnumerable<string> input)
        {
            var games = Parse(input);
            var result = 0;
            foreach (var id in games.Keys)
            {
                var maxCubes = new Dictionary<string, int>()
                {
                    {"red", 0},
                    {"green", 0},
                    {"blue", 0},
                };
                foreach (var reveal in games[id])
                {
                    foreach (var color in reveal.Keys)
                    {
                        if (reveal[color] > maxCubes[color])
                        {
                            maxCubes[color] = reveal[color];
                        }
                    }
                }
                result += maxCubes.Values.Aggregate(1, (acc, current) => acc * current);
            }
            return result.ToString();
        }

        private static Dictionary<int, IEnumerable<Dictionary<string, int>>> Parse(IEnumerable<string> input)
        {
            var result = new Dictionary<int, IEnumerable<Dictionary<string, int>>>();
            foreach (var line in input)
            {
                var lineParts = line.Split(":");
                var id = int.Parse(lineParts[0].Split(" ")[1]);
                var gameParts = lineParts[1].Trim().Split(";");
                var games = new List<Dictionary<string, int>>();
                foreach (var game in gameParts)
                {
                    var cubeParts = game.Trim().Split(",");
                    var cubes = new Dictionary<string, int>();
                    foreach (var cube in cubeParts)
                    {
                        var parts = cube.Trim().Split(" ");
                        cubes[parts[1]] = int.Parse(parts[0]);
                    }
                    games.Add(cubes);
                }
                result.Add(id, games);
            }

            return result;
        }
    }
}
