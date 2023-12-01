using AdventOfCode.Framework;

namespace adventofcode2023.Day1
{
    [Solver]
    public class Solver : ISolver
    {
        public Solver(int day) => DayNumber = day;

        public int DayNumber { get; }

        public string FirstExpected => "54644";

        public string SecondExpected => "53348";

        public ITestSuite GetFirstTests()
        {
            return new TestBuilder()
                .AddTestCase(new[]
                {
                    "1abc2",
                    "pqr3stu8vwx",
                    "a1b2c3d4e5f",
                    "treb7uchet",
                }, "142")
                .AddTest(ExecuteFirst)
                .Build();
        }

        public ITestSuite GetSecondTests()
        {
            return new TestBuilder()
                .AddTestCase(new[]
                {
                    "two1nine",
                    "eightwothree",
                    "abcone2threexyz",
                    "xtwone3four",
                    "4nineeightseven2",
                    "zoneight234",
                    "zoneight",
                    "7pqrstsixteen",
                }, "299")
                .AddTest(ExecuteSecond)
                .Build();
        }

        public string ExecuteFirst(IEnumerable<string> input)
        {
            var numberDecetorStrategy = new DigitDetectorStrategy();
            var calculator = new CalibrationValueCalculator(numberDecetorStrategy);
            return SumCalibrationValues(input, calculator);
        }

        public string ExecuteSecond(IEnumerable<string> input)
        {
            var numberDecetorStrategy = new WordNumberDetectorStrategy();
            var calculator = new CalibrationValueCalculator(numberDecetorStrategy);
            return SumCalibrationValues(input, calculator);
        }

        private static string SumCalibrationValues(IEnumerable<string> input, CalibrationValueCalculator calculator)
        {
            var total = 0;
            foreach (var l in input)
            {
                total += calculator.GetCalibrationValue(l);
            }

            return total.ToString();
        }
    }
}
