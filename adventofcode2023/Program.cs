using AdventOfCode.Framework;

namespace AdventOfCode2023
{
    class Program
    {
        static void Main(string[] args)
        {
            var runner = RunnerFactory.Create(typeof(Program).Assembly);

            var report = new Report();
            report.Start();

            runner.RunLast(withPerformance: true);
            //runner.RunAll(withPerformance: true);

            report.Stop();
            report.Print();
        }
    }
}
