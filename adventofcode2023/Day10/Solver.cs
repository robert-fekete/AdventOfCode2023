using AdventOfCode.Framework;
using adventofcode2023.Day10.Pipelines;
using System.Collections.Generic;
using System.Text;

namespace adventofcode2023.Day10
{
    [Solver]
    public class Solver : ISolver
    {
        public Solver(int day) => DayNumber = day;

        public int DayNumber { get; }

        public string FirstExpected => "6947";

        public string SecondExpected => "273";

        public ITestSuite GetFirstTests()
        {
            return new TestBuilder()
                .AddTestCase(new[]
                {
                    "..F7.",
                    ".FJ|.",
                    "SJ.L7",
                    "|F--J",
                    "LJ...",
                }, "8")
                .AddTest(ExecuteFirst)
                .Build();
        }

        public ITestSuite GetSecondTests()
        {
            return new TestBuilder()
                .AddTestCase(new[]
                {
                    "..F--7F----7.",
                    ".FJS7LJF--7|.",
                    ".|FJL-7L7FJL7",
                    "FJL7F-JFJL-7|",
                    "|F-JL7.L7F-J|",
                    "|L7F-JF7|L-7|",
                    "|FJ|F-JLJF-J|",
                    "|L7|L7F-7L7FJ",
                    "L7|L-JL7L-J|.",
                    ".LJ....L---J.",
                }, "1")
                .AddTestCase(new[]
                {
                    "..F7.",
                    ".FJ|.",
                    "SJ.L7",
                    "|F--J",
                    "LJ...",
                }, "1")
                .AddTestCase(new[]
                {
                    ".S-------7.",
                    ".|F-----7|.",
                    ".||.....||.",
                    ".||.....||.",
                    ".|L-7.F-J|.",
                    ".|..|.|..|.",
                    ".L--J.L--J.",
                }, "4")
                .AddTestCase(new[]
                {
                    ".S------7.",
                    ".|F----7|.",
                    ".||....||.",
                    ".||....||.",
                    ".|L-7F-J|.",
                    ".|..||..|.",
                    ".L--JL--J.",
                }, "4")
                .AddTestCase(new[]
                {
                    ".F----7F7F7F7F-7....",
                    ".|F--7||||||||FJ....",
                    ".||.FJ||||||||L7....",
                    "FJL7L7LJLJ||LJ.L-7..",
                    "L--J.L7...LJS7F-7L7.",
                    "....F-J..F7FJ|L7L7L7",
                    "....L7.F7||L7|.L7L7|",
                    ".....|FJLJ|FJ|F7|.LJ",
                    "....FJL-7.||.||||...",
                    "....L---J.LJ.LJLJ...",
                }, "8")
                .AddTestCase(new[]
                {
                    "FF7FSF7F7F7F7F7F---7",
                    "L|LJ||||||||||||F--J",
                    "FL-7LJLJ||||||LJL-77",
                    "F--JF--7||LJLJIF7FJ-",
                    "L---JF-JLJIIIIFJLJJ7",
                    "|F|F-JF---7IIIL7L|7|",
                    "|FFJF7L7F-JF7IIL---7",
                    "7-L-JL7||F7|L7F-7F7|",
                    "L.L7LFJ|||||FJL7||LJ",
                    "L7JLJL-JLJLJL--JLJ.L",
                }, "10")
                .AddTest(ExecuteSecond)
                .Build();
        }

        public string ExecuteFirst(IEnumerable<string> input)
        {
            var pipeline = ParsePipeline(input.ToArray());
            var positions = pipeline.GetPipelineParts();
            var length = positions.Count / 2;

            return length.ToString();
        }
        public string ExecuteSecond(IEnumerable<string> input)
        {
            var pipeline = ParsePipeline(input.ToArray());
            var insidePoints = pipeline.GetInsidePoints();

            //pipeline.Print(input.ToArray());

            return insidePoints.Count.ToString();
        }

        private static Pipeline ParsePipeline(string[] input)
        {
            var pipes = new Dictionary<Vector, Pipe>();
            var startPosition = new Vector(0, 0);
            for (int y = 0; y < input.Length; y++)
            {
                for (int x = 0; x < input[y].Length; x++)
                {
                    Pipe? pipe = input[y][x] switch
                    {
                        'F' => new UpRightTurnPipe(),
                        'L' => new DownRightTurnPipe(),
                        '7' => new UpLeftTurnPipe(),
                        'J' => new DownLeftTurnPipe(),
                        '-' => new HorizontalPipe(),
                        '|' => new VerticalPipe(),
                        _ => null
                    };
                    if (pipe is not null)
                    {
                        pipes[new Vector(x, y)] = pipe;
                    }

                    if (input[y][x] == 'S')
                    {
                        startPosition = new Vector(x, y);
                    }
                }
            }

            var startingPipe = GetStartingPipe(pipes, startPosition);
            pipes[startPosition] = startingPipe;

            return new Pipeline(startPosition, pipes);
        }

        private static Pipe GetStartingPipe(Dictionary<Vector, Pipe> pipes, Vector startPosition)
        {
            var rightVector = new Vector(1, 0);
            var rightPipe = pipes[startPosition.Add(rightVector)];
            var downVector = new Vector(0, 1);
            var bottomPipe = pipes[startPosition.Add(downVector)];

            if (bottomPipe?.CanEnter(downVector) ?? false)
            {
                if (rightPipe?.CanEnter(rightVector) ?? false)
                {
                    return new UpRightTurnPipe();
                }
                else
                {
                    return new UpLeftTurnPipe();
                }
            }
            else
            {
                if (rightPipe?.CanEnter(rightVector) ?? false)
                {
                    return new DownRightTurnPipe();
                }
                else
                {
                    return new DownLeftTurnPipe();
                }
            }
        }
    }
}
