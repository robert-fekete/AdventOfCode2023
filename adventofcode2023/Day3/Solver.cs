using AdventOfCode.Framework;

namespace adventofcode2023.Day3
{
    [Solver]
    public class Solver : ISolver
    {
        public Solver(int day) => DayNumber = day;

        public int DayNumber { get; }

        public string FirstExpected => "532428";

        public string SecondExpected => "84051670";

        public ITestSuite GetFirstTests()
        {
            return new TestBuilder()
                .AddTestCase(new[]
                {
                    "467..114..",
                    "...*......",
                    "..35..633.",
                    "......#...",
                    "617*......",
                    ".....+.58.",
                    "..592.....",
                    "......755.",
                    "...$.*....",
                    ".664.598..",
                }, "4361")
                .AddTest(ExecuteFirst)
                .Build();
        }

        public ITestSuite GetSecondTests()
        {
            return new TestBuilder()
                .AddTestCase(new[]
                {
                    "467..114..",
                    "...*......",
                    "..35..633.",
                    "......#...",
                    "617*......",
                    ".....+.58.",
                    "..592.....",
                    "......755.",
                    "...$.*....",
                    ".664.598..",
                }, "467835")
                .AddTest(ExecuteSecond)
                .Build();
        }

        public string ExecuteFirst(IEnumerable<string> input)
        {
            var schematic = new List<string>(input);
            var deltas = new[] { (0, 1), (0, -1), (1, 0), (-1, 0), (1, 1), (-1, 1), (1, -1), (-1, -1) };
            var engineParts = new List<int>();
            var digits = new Stack<int>();
            var isNumber = false;
            var isEnginePart = false;
            for (int row = 0; row < schematic.Count; row++)
            {
                for (int col = 0; col < schematic[row].Length; col++)
                {
                    if (char.IsDigit(schematic[row][col]))
                    {
                        isNumber = true;
                        digits.Push(schematic[row][col] - '0');
                        foreach((var dr, var dc) in deltas)
                        {
                            if (row + dr >= schematic.Count || row + dr < 0 || col + dc >= schematic[row + dr].Length || col + dc < 0)
                            {
                                // Out of bounds
                            }
                            else
                            {
                                var value = schematic[row + dr][col + dc];
                                if (IsSymbol(value))
                                {
                                    isEnginePart = true;
                                }
                            }
                        }
                    }
                    else
                    {
                        if (isNumber)
                        {
                            if (isEnginePart)
                            {
                                var engineNumber = 0;
                                var factor = 1;
                                while (digits.Any())
                                {
                                    engineNumber += digits.Pop() * factor;
                                    factor *= 10;
                                }
                                engineParts.Add(engineNumber);
                            }
                            isNumber = false;
                            isEnginePart = false;
                            digits.Clear();
                        }
                        else
                        {
                            // No op
                        }
                    }
                }
            }

            return engineParts.Sum().ToString();
        }

        private bool IsSymbol(char value)
        {
            return value != '.' && !char.IsDigit(value) && !char.IsLetter(value);
        }

        public string ExecuteSecond(IEnumerable<string> input)
        {
            var schematics = new List<string>(input);
            var deltas = new[] { (0, 1), (0, -1), (1, 0), (-1, 0), (1, 1), (-1, 1), (1, -1), (-1, -1) };
            var gears = new Dictionary<(int, int), List<int>>();
            var digits = new Stack<int>();
            var isNumber = false;
            var isGearAdjacent = false;
            var gearPosition = (0, 0);
            for (int row = 0; row < schematics.Count; row++)
            {
                for (int col = 0; col < schematics[row].Length; col++)
                {
                    if (char.IsDigit(schematics[row][col]))
                    {
                        isNumber = true;
                        digits.Push(schematics[row][col] - '0');
                        foreach ((var dr, var dc) in deltas)
                        {
                            if (row + dr >= schematics.Count || row + dr < 0 || col + dc >= schematics[row + dr].Length || col + dc < 0)
                            {
                                // Out of bounds
                            }
                            else
                            {
                                var value = schematics[row + dr][col + dc];
                                if (IsGear(value))
                                {
                                    isGearAdjacent = true;
                                    gearPosition = (row + dr, col + dc);
                                }
                            }
                        }
                    }
                    else
                    {
                        if (isNumber)
                        {
                            if (isGearAdjacent)
                            {
                                var partNumber = 0;
                                var factor = 1;
                                while (digits.Any())
                                {
                                    partNumber += digits.Pop() * factor;
                                    factor *= 10;
                                }
                                if (!gears.ContainsKey(gearPosition))
                                {
                                    gears[gearPosition] = new List<int>();
                                }
                                gears[gearPosition].Add(partNumber);
                            }
                            isNumber = false;
                            isGearAdjacent = false;
                            gearPosition = (0, 0);
                            digits.Clear();
                        }
                        else
                        {
                            // No op
                        }
                    }
                }
            }

            return gears.Where(g => g.Value.Count == 2).Sum(g => g.Value[0] * g.Value[1]).ToString();
        }

        private bool IsGear(char value)
        {
            return value == '*';
        }
    }
}
