using AdventOfCode.Framework;
using System.Collections.Generic;

namespace adventofcode2023.Day8
{
    [Solver]
    public class Solver : ISolver
    {
        public Solver(int day) => DayNumber = day;

        public int DayNumber { get; }

        public string FirstExpected => "20659";

        public string SecondExpected => "15690466351717";

        public ITestSuite GetFirstTests()
        {
            return new TestBuilder()
                .AddTestCase(new[]
                {
                    "LLR",
                    "",
                    "AAA = (BBB, BBB)",
                    "BBB = (AAA, ZZZ)",
                    "ZZZ = (ZZZ, ZZZ)",
                }, "6")
                .AddTest(ExecuteFirst)
                .Build();
        }

        public ITestSuite GetSecondTests()
        {
            return new TestBuilder()
                .AddTestCase(new[]
                {
                    "LR",
                    "",
                    "11A = (11B, XXX)",
                    "11B = (XXX, 11Z)",
                    "11Z = (11B, XXX)",
                    "22A = (22B, XXX)",
                    "22B = (22C, 22C)",
                    "22C = (22Z, 22Z)",
                    "22Z = (22B, 22B)",
                    "XXX = (XXX, XXX)",
                }, "6")
                .AddTest(ExecuteSecond)
                .Build();
        }

        public string ExecuteFirst(IEnumerable<string> input)
        {
            (var instructions, var map) = ParseInput(input);
            var steps = GetSteps(instructions, map, map.GetHumanStartingNode(), n => n.IsHumanTargetNode);

            return steps.ToString();
        }

        public string ExecuteSecond(IEnumerable<string> input)
        {
            (var instructions, var map) = ParseInput(input);
            var startingNodes = map.GetGhostStartingNodes();
            var periods = new List<long>();
            foreach(var node in startingNodes)
            {
                var steps = GetSteps(instructions, map, node, n => n.IsGhostTargetNode);
                periods.Add(steps);
            }

            var lowerCommonMultiple = periods.Aggregate(1L, (acc, current) => Math.FindLeastCommonMultiple(acc, current));

            return lowerCommonMultiple.ToString();
        }

        private static long GetSteps(Instructions instructions, Map map, Node startingNode, Predicate<Node> endCondition)
        {
            var currentNode = startingNode;
            var steps = 0L;
            while (!endCondition(currentNode))
            {
                steps++;
                var nextNodeId = instructions.SelectNext(currentNode);
                currentNode = map.GetNode(nextNodeId);
            }

            return steps;
        }

        private (Instructions, Map) ParseInput(IEnumerable<string> input)
        {
            var instructions = new List<bool>();
            foreach(var character in input.First())
            {
                instructions.Add(character == 'L');
            }

            var nodes = new List<Node>();
            foreach(var line in input.Skip(2))
            {
                var parts = line.Split(" = ");
                var nextNodes = parts[1].Trim('(').Trim(')').Split(", ");
                nodes.Add(new Node(parts[0], nextNodes[0], nextNodes[1]));
            }

            return (new Instructions(instructions), new Map(nodes));
        }
    }
}
