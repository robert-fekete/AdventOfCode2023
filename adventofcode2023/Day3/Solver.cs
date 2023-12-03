using AdventOfCode.Framework;
using adventofcode2023.Day3.Graph;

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
            var graph = ParseGraph(input);
            var numberNodes = graph.GetNumberNodes();

            var total = 0;
            foreach (var node in numberNodes)
            {
                if (node.IsEnginePart)
                {
                    total += node.Value;
                }
            }

            return total.ToString();
        }

        public string ExecuteSecond(IEnumerable<string> input)
        {
            var graph = ParseGraph(input);
            var symbolNodes = graph.GetSymbolNodes();

            var total = 0;
            foreach (var node in symbolNodes)
            {
                if (node.IsGear)
                {
                    total += node.GetGearRatio();
                }
            }

            return total.ToString();
        }

        private static Graph.Graph ParseGraph(IEnumerable<string> input)
        {
            var isNumber = false;
            var graph = new Graph.Graph();
            var numberNodes = new List<NumberNode>();
            var symbolNodes = new List<SymbolNode>();
            var digits = new Stack<(int, (int, int))>();
            var row = 0;
            foreach(var line in input)
            {
                for (int col = 0; col < line.Length; col++)
                {
                    var value = line[col];
                    if (char.IsDigit(value))
                    {
                        isNumber = true;
                        digits.Push((value - '0', (row, col)));
                    }
                    else
                    {
                        if (isNumber)
                        {
                            var position = digits.Select(t => t.Item2).ToArray();
                            var number = GetNumber(digits);

                            var node = new NumberNode(number, position, graph);
                            numberNodes.Add(node);

                            digits.Clear();
                            isNumber = false;
                        }

                        if (value != '.')
                        {
                            var isGearSymbol = value == '*';
                            var node = new SymbolNode(isGearSymbol, (row, col), graph);
                            symbolNodes.Add(node);
                        }
                    }
                }

                row++;
            }

            foreach(var symbolNode in symbolNodes)
            {
                foreach(var numberNode in numberNodes)
                {
                    if (symbolNode.IsConnectedTo(numberNode))
                    {
                        graph.AddEdge(numberNode, symbolNode);
                    }
                }
            }

            return graph;
        }

        private static int GetNumber(Stack<(int, (int, int))> digits)
        {
            var number = 0;
            var factor = 1;
            while (digits.Any())
            {
                number += digits.Pop().Item1 * factor;
                factor *= 10;
            }

            return number;
        }
    }
}
